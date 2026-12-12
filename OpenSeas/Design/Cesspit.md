# Part 8: the cesspit

Asked for on 8 December: "you're gonna add a feature and keep growing it more and more and more and more". Every
round from now on is a cesspit round. Same rules as before: C# 5, compile with `sh OpenSeas/Source/cloud-build.sh`
before every commit, nothing tested in the game until it is built locally. New defs go in
`Source/staged/files/Defs/Cesspit.xml` (installed by `Source/staged/install.ps1` with the rest); new art in
`Textures/OpenSeas/Cesspit/`, drawn by `Source/AudioGen/cloud/CesspitArt.py`; new code in `Source/Cesspit*.cs`.

## The brief, as the user gave it (keep to it)
- Exactly **one ocean tile in each world** is the cesspit. On the world map: an ocean tile with a whirlpool overlay.
- Its map: **crystal water** over the whole of it, with a few tiny patches of land **only around the edges** (the
  beach). A unique variety of fish lives in it.
- The **Dive** button in that water never asks Ocean Floor or Ocean Overhaul: it only ever goes to a layer of the
  cesspit's own.
- **Layer 1** is chill, like the other sea floors, but all its life is the cesspit's own. **No leviathan of any kind
  comes near the cesspit**, under the water or above it.
- Cesspit fish and plants are found **nowhere else** and are worth more than ordinary fish; the deeper, the more.
- In the **centre of every layer is a hole** that goes down to the next. As many layers as can be made, each with
  its own life.
- **Layers do not last.** Going down a hole makes the next layer and deletes the last; the only way up is the
  **Surface** button, which makes the layer above again. **Each surfacing has a one-minute cooldown** (two layers
  down: surface, layer one is made again, wait a minute, surface again). Going deep is a risk: drowning.
- **Pressure and drowning** matter, and **temperature** differs by layer. **Upgrades, unique suits and
  countermeasures** for each layer.
- Cesspit fish make sushi as usual and each has a **sea specialty** of its own (the existing Specialties pattern
  makes those). But some dishes are **cesspit exclusives** and need a **pit sushi bar**.
- The pit sushi bar is announced by a message once the ordinary sushi bar has come far enough. It can only be built
  **on the cesspit's beach**.
- With it comes a special world pawn, **Bank**, with an ability, **Imagine**, used on corpses (5-day cooldown).
- At first the pit sushi bar and the **pit sushi counter** show nothing new: a port of the old bar. Each carcass
  brought up and imagined makes a new dish appear; the same carcass kind imagined again gives a better dish of the
  same fish. **At least three dishes for each fish.** Imagining a set number of dishes unlocks general dishes
  exclusive to the pit counter (e.g. at three dishes, a plant-and-fish meal); **the first fish imagined unlocks five
  recipes built on the cesspit's plants.**

## The user's second brief (8 Dec, after round 531; keep to it, it comes first now)

> Fish look relatively normal. Don't forget to add hostile and carnivores and whales and prehistoric animals even,
> fantasy ones, real ones, marine biology galore! We want diversity!
> So much so that.. for each of the 4 layers you added right now, I want 3 other seasonal counterparts.
> Now, not only are the layers randomized each time you enter, but the basis of each layer itself is going to be
> different each season.
> Then! Add day and night variants for each of the seasonal counterparts.
> Seasonal layer replacements aren't remotely related, what is a drowned garden in spring might be a coral reef in
> summer, yk.
> I want it to feel different each time and under each condition, you may now keep working with this knowledge,
> and adding more layers

What it means for the build:

- **Seasonal biomes.** Each of layers 1 to 4 is one of four unrelated places, by the season at the cesspit
  (PitBiomes). The one made is fixed while the party is in it; the next visit in another season is somewhere else.
  Then the same for layers 5 to 7 and the unbottom, and then more layers.
- **Day and night.** Each biome has a day roster and a night roster of life; what is there depends on the hour at the
  cesspit, and at dusk and dawn the one set slips away out of sight while the other comes out. Then: night is darker
  down there, and some things only come out at night.
- **Random every visit.** Beyond the random layout: landmarks rolled per visit (a wreck, an air pocket, a nest, a
  trench, a lair), so no two dives of the same biome are alike.
- **Diversity of life**, not just more fish: hostile hunters that attack divers (sharks, moray-things, sea scorpions),
  carnivores that hunt the other life, whales (gentle giants; never the mod's leviathans), prehistoric animals
  (armoured fish, sea scorpions, ammonites, long-necked marine reptiles, trilobites), real marine life (octopus,
  jellyfish, crabs, rays, sea turtles, seals, nautilus) and fantasy ones (glass serpents, ember dragons, the singing
  things of the bone choir). New body plans need their own drawings (CesspitArt: creature art beyond FishArt's fish).

| layer | spring | summer | autumn | winter |
|---|---|---|---|---|
| 1 | the drowned garden (22°C) | the blazing reef (27°C) | the kelp cathedral (15°C) | the ice grotto (2°C) |
| 2 | the glass forest (14°C) | the sunken city (18°C) | the whale fall (10°C) | the brinicle field (0°C) |
| 3 | the twilight shelf (4°C) | the jellyfish bloom (12°C) | the amber trench (8°C) | the aurora shelf (-1°C) |
| 4 | the brine vents (48°C) | the lava gardens (60°C) | the tar pits (30°C) | the sulphur springs (38°C) |

## The layers (the plan; adjust as they are built)
| # | Name | Temp | Pressure | Light | Life |
|---|------|------|----------|-------|------|
| 0 | The crystal shallows (the tile's own map) | as the tile | none | sun | glass minnow, prism perch, sunsucker, crystal ribbon, bubble carp |
| 1 | The drowned garden | 22 C | 1 | green-gold | velvet ray, coral-eye snapper, sleepy grouper, weed sprite, bell kelp, glass coral |
| 2 | The glass forest | 14 C | 2 | blue | shard pike, mirror gar, bellfish, hollow cod, glass kelp |
| 3 | The twilight shelf | 4 C | 3 | dim | lumenfish, lamp-jaw, frost hake, ghost sole, snow anemone |
| 4 | The brine vents | 48 C | 4 | red glow | ember goby, vent eel, ash tetra, boiling bream, smoke fern |
| 5 | The pressing dark | 1 C | 6 | none | blind maw, needle angler, inkwing, hush ray |
| 6 | The bone choir | 6 C | 7 | faint | chorister, bone carp, marrow eel |
| 7 | The mirror floor | 10 C | 8 | silver | twinfish, glassjaw, the pale sole |
| 8+ | The unbottom | colder | +1 a layer | none | the deeper life, rarer and dearer each layer |

## To build, in order (strike when done; add more each round)
1. ~~**The cesspit on the world.**~~ Done in round 521. One coastal ocean tile per world (chosen once, saved), a whirlpool world object
   on it, its own map: crystal water over all of it, tiny beach patches only at the edges. Reached by a caravan on
   a land tile next to it ("Wade out to the cesspit"), and by anything that can reach a map on a tile. No leviathan
   or other sea life of the mods' own on that map.
2. ~~**The cesspit's fish, part 1.**~~ Done in round 522. The five fish of the crystal shallows as fish items (so FishKinds makes their
   animals and Specialties their sea dishes), each with a hand-drawn design (FishArt spec), dearer than ordinary
   fish. They swim in the crystal water, and only there.
3. ~~**Layer 1 and the dive.**~~ Done in round 523. Dive in crystal water goes only to the cesspit's layer 1 (no choice). A layer is a
   pocket map made fresh each time; the Surface button goes back up; a one-minute surfacing cooldown.
4. ~~**The hole.**~~ Done in round 524. In the centre of each layer, a hole down to the next; going down makes the next layer and deletes
   the last. Surfacing from layer N makes layer N-1 again. Layers 2 to 7 with their own terrain and life.
5. ~~**Pressure.**~~ Done in round 525. Each layer has a pressure; a diver past what they can stand takes crushing pressure (a hediff that
   grows), and drowning in the cesspit's water without a way to breathe.
6. ~~**Temperature by layer**~~ Done in round 526., and what it does to a diver.
7. ~~**Pit suits and countermeasures**~~ Done in round 527.: a pit diving suit (pressure rating by tier), an air tank, a heated and a cooled
   liner, a pressure charm; made at a bench, each tier opening deeper layers safely.
8. ~~**The cesspit's fish, parts 2 and 3.**~~ Done in rounds 528 and 529: the fish of layers 1 to 7 and the unbottom.
9. ~~**The cesspit's plants**~~ Done in round 530., layer by layer: harvested, worth something, cooked with.
10. ~~**The pit sushi bar unlocked**~~ Done in round 531.: the message when the ordinary bar is far enough along; the pit sushi bar and the
    pit sushi counter, only on the cesspit's beach.
11. ~~**Bank** arrives, with **Imagine** (on a cesspit fish corpse, five-day cooldown).~~ Done in round 542.
12. ~~**Imagined dishes**: three a fish (one per imagining of that kind), the pit counter's recipes, locked until then.~~ Done in round 542.
13. ~~**Checkpoints**~~ Done in round 543.: the first fish imagined opens five plant recipes; every three dishes, a general pit dish.
14. Then: keep growing it (ideas below, and new ones every round).
15. ~~**Seasonal biomes and day and night (the second brief), the frame**~~ Done in round 532.: PitBiomes, the twelve new biomes of
    layers 1 to 4 (floors, features, temperatures), day and night rosters, the slip-away at dusk and dawn.
16. ~~**Creatures beyond fish, the art**~~ Done in round 533.: a drawing pipeline for other body plans (crab, octopus, jellyfish, turtle,
    seal, whale, long-necked reptile, sea scorpion, ammonite, serpent), and animal defs that are not fish items.
17. ~~**Hostile life**~~ Done in round 534.: hunters that attack divers on sight (permanent manhunters by roster), and carnivores that
    hunt the other life.
18. ~~**The rosters of the twelve new biomes**, day and night, a few rounds of new creatures: reef, kelp, ice;
    city, whale fall, brinicles; bloom, amber (the prehistoric), aurora; lava, tar, sulphur.~~ Done in rounds 536 and 544 to 547 (two by day and two by night in each).
23. ~~**Second creatures for the twelve deep biomes** (layers 5 to 8), day and night, a few rounds.~~ Done in rounds 548 to 551.
24. ~~**Thirds**~~ Done in round 577.: a third creature by day and by night for the biomes that feel thinnest, and the spring biomes' own extra life.
    Round 556: the drowned sky, the beating heart and the drowned hall now have two by day and two by night; the
    library, the glass garden and the field of bells are next, then the layers' thinnest biomes.
    Round 557: the library, the glass garden and the field of bells too. Every stratum now has two of each.
    Round 558: the twilight shelf, the brine vents and the pressing dark have three of each now (real deep-sea life).
    Round 559: the bone choir, the mirror floor and the unbottom too: every spring biome from layer 3 down has three of each.
    Round 562: the drowned garden and the glass forest have three by night too, so every spring biome has three of
    each; the blazing reef (summer) has three of each as well. The other summer, autumn and winter biomes are next.
    Round 563: the sunken city, the jellyfish bloom and the lava gardens (summer) have three of each.
    Round 565: the kelp cathedral, the amber trench and the tar pits (autumn) too.
    Round 567: the ice grotto, the brinicle field and the aurora shelf (winter) too.
    Round 569: the whale fall, the sulphur springs and the glowing curtain too; layers 1 to 4 are all done. Left: the
    deep seasons (brine lake, sponges, graveyard, kraken, pearl, prism, fossil, starfall, leviathan, hollow, maw) and the strata.
    Round 571: the brine lake, the sponge cathedral and the ship graveyard done.
    Round 573: the kraken's garden, the pearl beds and the prism caves done.
    Round 574: the fossil bed, the fallen stars and the leviathan's road done. Left: the hollow moon, the black maw, the strata.
    Round 575: the hollow moon and the black maw done: every layer biome, all four seasons, has three of each now.
    Left: the six strata below the unbottom (two of each).
    Round 576: the drowned sky, the beating heart and the drowned hall have three of each.
    Round 577: the library, the glass garden and the field of bells too. Done: every biome and every stratum has three by
    day and three by night (38 places, 227 kinds of creature).
19. ~~**Landmarks per visit**~~ Done in round 537.: a wreck, an air pocket, a nest, a lair, a trench, rolled when a layer is made.
20. ~~**Night below**~~ Done in round 538.: darker layers at night, things that glow, things that only come out then.
    The user confirmed (8 Dec): at night the day life is REPLACED by nocturnal life. So every biome's night roster
    is its own creatures, not the day's (no overlap except a rare few that are out at both), and the turnover at
    dusk and dawn is quick (most of a layer changes within an hour or two of game time, still out of sight).
21. ~~**Seasons for layers 5 to 7 and the unbottom**~~ Done in round 539 (twelve biomes, their life still borrowed), then **more layers**.
    Round 554: **below the unbottom**, the strata. Every floor past layer 8 is one of them, picked at random each time
    a party goes down, all year: the drowned sky, the beating heart, the drowned hall so far. More strata to come.
22. ~~**Life of their own for the twelve deep biomes**~~ Done in round 541., day and night (curtain, brine lake, sponges; graveyard, kraken,
    pearls; prism, fossil (the prehistoric), starfall; leviathan, hollow moon, maw).
25. **A new stratum every ten rounds** (round 669's plan). Built so far, one each: the lost property office (630),
    the drowned bathhouse (640), the drowned theatre (650), the drowned clockworks (660), each with a feature, three
    by day, three by night (one hunter), a rare visitor, and nine rounds growing it (an item for home, a sushi bar
    hook, something for the rare visitor alive and dead, a night thing). ~~**The drowned observatory**~~ (670, built).
    ~~**The drowned nursery**~~ (680, built, `PitNursery.cs`). ~~**The sea's post office**~~ (690, built, `PitPost.cs`). (The salt cathedral and the upside-down sea were already built, at 610 and 597, so they come off this list.)
    ~~**The drowned fairground**~~ (700, built, `PitFair.cs`). ~~**The drowned menagerie**~~ (710, built,
    `PitMenagerie.cs`). ~~**The drowned railway station**~~ (720, built, `PitStation.cs`, finished in 729 with every station on the line). ~~**The drowned lighthouse**~~ (730, built,
    `PitLighthouse.cs`, finished in 739 with the keeper relieved of duty). ~~**The drowned lido**~~ (740, built, `PitLido.cs`: its pools are full of air; finished in 749 with the diving gala).
    ~~**The drowned department store**~~ (750, built, `PitStore.cs`: escalators that still run, down only, a voice
    calling the floors, the lift, the grotto seal's presents; finished in 759 with the closing-down sale and the till).
    ~~**The drowned planetarium**~~ (760, built, `PitPlanetarium.cs`: the projectors throw the constellations of a
    sky that never was; finished in 769 with a twenty-fifth constellation, in the shape of a colonist). 
    ~~**The drowned ballroom**~~ (770, built, `PitBallroom.cs`: chandeliers swaying in the current, a diver under one
    has a dance, and the colony's dance card fills; the cutting-in shark, the band, masquerade masks, a chandelier down
    at midnight and one at home, the wallflower asked to dance, the gilt mirrors, a dinner dance; finished in 779 with
    the last waltz and the band's gramophone). 
    ~~**The drowned launderette**~~ (780, built, `PitLaunderette.cs`: machines turning forever, a lost sock in every
    one, odd socks that pair up across dives, the dryer seal not to be woken, the ironing ray, the spin cycle, the sock
    drawer, a warm towel, a service wash; finished in 789 with every sock paired and the launderette's last basket).
    ~~**The drowned school**~~ (790, built, `PitSchool.cs`: rows of little desks, a blackboard with a question every
    dive and a gold star for the right answer, the bell and detention, the register answered for the dead, the lollipop
    whale seeing divers across, a school report at home, a hunter turned pupil, parents' evening, sports day, the school
    play; finished in 799 with the last day of term and the leavers' book). Next, ~~**the drowned greenhouse**~~ (800, built, `PitGreenhouse.cs`: seed packets
    on the potting benches, the gardener's shed with its advice and its lamp, a seed tray at home, the orchid whale's pink
    light, sunflowers that turn to face the hunters, sunflower seeds, a garnish at the bar, the potting crab's packet,
    ladybirds and greenfly; finished in 809 when the gardener came out and left its watering can), the drowned cinema (810, built, `PitCinema.cs`; 810 the film nobody made, from the velvet seats; 811 the usherette shows divers to their seats; 812 the interval, the lights up and ices for everyone; 813 the projection room, where a diver changes the reel; 814 the late show, when the pale shark passes
    anyone in their seat; 815 the silver screen whale shows three films on its side; 816 popcorn, or a popcorn crab; 817 the newsreel, which is the colony's news; 818 a reel to take home;
    finished in 819 with the end, the seventeenth film, about the colony, and the projector for home), the drowned toyshop (820, built, `PitToyshop.cs`;
    820 a tin toy wound from the shelves; 821 the rocking horse in the window; 822 the dolls' house, the colony in miniature; 823 the teddy seal, picked; 824 the jack-in-the-box squid; 825 a nut for the nutcracker shark; 826 a tin soldier escort; 827 the penny arcade's fortune machine; 828 marbles, slipped on or lucky;
    finished in 829 at closing time, when the toymaker came down and gave the colony the shop's music box), the drowned bakery (830, built, `PitBakery.cs`; 830 a loaf from the drowned oven; 831 a baker's dozen; 832 bread at the sushi bar; 833 two divers cut the wedding cake whale; 834 flour footprints for the rolling pin shark; 835 the yeast squid makes carried bread rise; 836 sticky buns from the bun snails; 837 dough jellies rise and lift a hunted diver out of reach; 838 crumbs for the crusty crabs, who show a hidden oven;
    finished in 839 with the last loaf, when the baker shut the ovens and gave the colony its sourdough starter), the drowned photographer's studio
    (840, built, `PitStudio.cs`; 840 a portrait as they never were; 841 the flashbulb jellies' flash; 842 a darkroom cuttle fixes and frames a photograph; 843 the sepia whale's old photograph; 844 a group photograph round a tripod crab; 845 the shutter shark hunts in the flash; 846 sepia snails fade clothes to vintage; 847 the negative squid turns a diver into a negative; 848 framed portraits watch the diners at the sushi bar;
    finished in 849 when the photographer came out from under the cloth and took one last photograph of everyone), the drowned grand hotel
    (850, built, `PitHotel.cs`; 850 ring for service, a key to a room that is not there; 851 room service under a silver dome; 852 the chambermaid's turndown and a do-not-disturb sign; 853 sleepwalkers, who walk a diver into a room that is there for a moment; 854 ringing twice, a fruit basket by day and the do-not-disturb shark by night; 855 the doorman snail holds the revolving door against hunters; 856 the honeymoon whale, a second honeymoon for a couple; 857 the guest book, which has the dead in it, checked in; 858 lost luggage carried by a bellhop crab;
    finished in 859 at check-out, when the night manager, a silver grouper in a tailcoat, presented the bill, paid, and gave the colony the bell from the desk),
    the drowned roller rink (860, built, `PitRink.cs`; 860 skate hire, a pair of skates with somebody's name inside; 861 the couples' skate, in one pink spot; 862 a diver in skates outskates the speed-skate shark; 863 the skate-key cuttle tightens what is loose; 864 the organ plays a diver's song from their childhood; 865 the hokey-cokey, which dazzles the hunters; 866 a lap against a roller crab for a winged-wheel badge; 867 the wrong way round, where the speed-skate shark cannot turn; 868 the mirrorball whale's last dance;
    finished in 869 with the last skate, every song at once, and the rink's little mirrorball for home),
    the drowned ice-cream parlour (870, built, `PitParlour.cs`; 870 a scoop of a flavour nobody has a name for; 871 brain freeze, which freezes the hunters too; 872 hundreds and thousands, which hide a diver from the knickerbocker shark; 873 a sundae for the table with a spoon each; 874 a scoop cuttle smooths a diver's wounds over; 875 the knickerbocker shark takes a cone instead of a diver; 876 a wafer jelly shows a diver a second scoop; 877 the neapolitan whale deals its three stripes out to the hunters; 878 a float that lifts a diver out of reach;
    finished in 879 with the last flavour, from a seventeenth tub with no card, and the parlour's soda fountain for home),
    the drowned barber's shop (880, built, `PitBarber.cs`; 880 a haircut in a style nobody asks for by name, which really is a new style; 881 the cut-throat shark seen coming in the mirrors; 882 the strop squid strops a diver's blade; 883 lathered by a lather crab, too slippery to catch; 884 the hot-towel whale, which sends the hunters to sleep; 885 the quiff cuttle combs a fresh haircut into a quiff; 886 a moustache waxed to points; 887 a pole jelly takes a hunter up the pole for ever; 888 "Next!", a second cut from the back;
    finished in 889 with the last customer, whose haircut was finished at last, and the shop's striped pole for home),
    the drowned chemist's shop (890, built, `PitChemist.cs`; 890 a remedy for something nobody has ever had; 891 the leech squid draws out a fever or a poison; 892 the pestle cuttle grinds a hunter's teeth down blunt; 893 a breath of menthol that clears a diver's head; 894 lit green by a carboy jelly, one more pool of light on the floor; 895 the apothecary whale finds the right drawer for everyone; 896 a pill crab brings a diver their weight and their fortune; 897 a sleeping draught at the night bell; 898 the carboys' bars of coloured light across the floor at dusk;
    finished in 899 with the last prescription, collected at last, and one of the carboys from the window for home),
    the drowned tailor's shop (900, built, `PitTailor.cs`; 900 a fitting at the cutting table: a suit made for somebody else let out for a diver, and their worst garment mended; 901 a chalk cuttle's line round a diver that no hunter will cross; 902 a hunter pinned to the floor by its shadow by pin crabs; 903 a tape-measure jelly takes a diver's measurements, for a fitting made exactly to measure; 904 the tailor's dummies, which the hunters carry off instead of divers; 905 the three-way mirror in the fitting room, three of a diver to anything hunting; 906 the shears squid cuts away the torn cloth round a wound and stitches it like a seam; 907 a thimble from a thimble snail, which the needle shark's nose cannot get through; 908 the bolt whale unrolling, a length of cloth by every diver and a suit hung up for each;
    finished in 909 with the last suit, cut to a pattern with no name against it, and one of the tailor's dummies for home),
    the drowned bandstand (910, built, `PitBandstand.cs`; 910 a tune from the bandstand on request, for everyone in the park; 911 the cymbal cuttle's crash, which stops every hunter near it dead; 912 the baton squid beats time, and the divers walk quicker in step with it; 913 the tuba shark's oom-pah, which gives it away; 914 a page of sheet music from a sheet-music jelly, and a tune learned from it; 915 the park keeper locks the gates at closing time, and no hunting after; 916 a fanfare from the cornet crabs, which inspires a diver; 917 the euphonium whale's song, which sits everyone down, hunters too; 918 a brass plaque on a park-bench snail, in loving memory of one of the colony's dead;
    finished in 919 with the last tune, which the water stopped, played all the way through, and a little bandstand for home),
    the drowned telephone exchange (920, built, `PitExchange.cs`; 920 a call put through at a switchboard, from somebody who rang long ago and never got through; 921 crossed lines from a cord jelly, which send a hunter off across the exchange to a wrong number; 922 hold the line, please: a dial squid puts a hunter on hold for hours; 923 every lamp in the exchange lit at once by a lamp cuttle, showing a diver everything lying in wait; 924 a call home on a bakelite snail, answered by somebody at the colony; 925 the party-line shark listening in, which cannot hear a diver who keeps quiet; 926 the jack crabs plugging a diver in danger through to somewhere better, far from anything hunting; 927 the engaged tone, which nothing can get through while a diver who has just put a call through stays at the boards; 928 the trunk-call whale, which puts a call through for every diver on the layer at once;
    finished in 929 with the last call, which had waited on the board since the night the water came, and a candlestick telephone for home),
    the drowned printing works (930, built, `PitPrinter.cs`; 930 a headline set in type on the night the water came, printed at last at a press; 931 the type crabs spelling out LOOK OUT and the name of what is coming, in lead letters on the floor; 932 an ink jelly blacking a diver out, hard to see in black water, and the ink will not come off; 933 the press squid clanking like the night run, which hides a diver near it; 934 a page of set type on a galley snail's back, read back to front by a diver clever enough, and misread by the rest; 935 a proof cuttle showing a diver tomorrow's paper, where it says they came home safe, and so they very nearly do; 936 the guillotine shark, which hunts only along straight lines, so a diver who keeps off them is safe from it; 937 the stop press late at night, when every press stops at once and every hunter goes to see what the news is; 938 the broadsheet whale, which turns over the works like a page so that every diver reads a headline off it;
    finished in 939 with the last edition, which the water stopped, run at last, and a little hand press for home),
    the drowned waxworks (940, built, `PitWaxworks.cs`; 940 a wax figure named at last by a diver who reads the faded card at its feet; 941 a diver standing stock still among the figures taken for one of them, by everything but the curtain shark; 942 a likeness cuttle taking a diver's face and swimming off with it, with the hunters after it; 943 the curtain shark out from behind its curtain, which cannot abide the wick crabs' glow; 944 the wax going soft at midday, the hunters stuck in it and the figures slumped so nobody passes for one; 945 a mould squid setting a hunter fast in a plaster cast; 946 the figures' glass eyes, which all turn to look at whatever starts a hunt, and forewarn the diver; 947 a seal snail pressed to a figure's faded card, which comes up clear; 948 the effigy whale going by, which every figure turns to watch, so that every diver reads a card;
    finished in 949 with the last figure, whose face was one of the colony's, and a little wax figure of that diver for home), and next
    the drowned fire station (950, built, `PitFireStation.cs`; 950 a rescue from the day book that nobody was ever thanked for, thanked at last; 951 down the brass pole: a diver who has thanked a rescue is one of the watch, and once a dive, when something hunts them, is down the pole and by the engine farthest from it; 952 the bell goes: the first time in a dive the alarm shark turns on a diver it sets the great bell going, and every other hunter goes to it, to the far end of the station; 953 the hose: a hose squid near a diver with something hunting close washes the hunter back the length of an engine, stunned; 954 the ember: a diver who stays by an ember cuttle warms their hands at it; 955 up the ladder: a diver at an engine when something hunts them climbs out of reach; 956 the hydrant: a diver turns a hydrant crab on and the floor round it floods, and what hunts wades slow through it; 957 the helmet and the buckets: a helmet jelly settles on a diver's head (brave as the watch), and divers round a bucket snail pass it down the line; 958 the engine whale goes out through the station as an engine to a call, and every diver thanks a rescue from a page in its wake;
    finished in 959 with the last rescue, the last call-out, from which the watch came back after all, and a little brass fire bell for home that rings the roll call every morning and the alarm for a fire), and next
    the drowned pawnshop (960, built, `PitPawnshop.cs`; 960 a pledge redeemed at the counter, written REDEEMED across its ticket and put back on the shelf for whoever pawned it; 961 the grille, which what hunts a diver at the counter bites instead; 962 the broker's eye, the broker shark pricing a diver by what they have on them and hardly looking at one worth too little; 963 the ledger snail, which shows what became of the one who pawned a thing; 964 by candle-end, a tallow cuttle showing the coins nobody ever stooped for; 965 the back room, where the broker kept what he redeemed himself for its owners; 966 the three balls, three jellies juggling and everything stopping to watch; 967 in pawn, a ticket crab sending a hunter off to wait at the counter; 968 the pledge whale, in whose wake every diver redeems a pledge;
    finished in 969 with the last pledge, the broker's own keys, redeemed, and the bell over the door ringing sixteen times, and the keys for home, which lock up every night and now and then find money left on the hook), and next
    the drowned bowling alley (970, built, `PitLanes.cs`; 970 the last frame of a game the water stopped, bowled at last for whoever was playing; 971 the gutter: a gutter eel knocks something hunting a diver into the gutter, and it goes the length of the alley to the far lane, stunned, a gutter ball; 972 strike: something hunting that barrels into three or more tenpin crabs standing together knocks them all down and goes down itself, with everything hunting near it, and the divers cheer; 973 the ball return: a ball snail rolls up the return to a diver, and what they lost on the way down comes back with it, blood and breath and nerve; 974 the scoreboard: a score cuttle shows a diver the colony's score, one for everything seen to down there and ten for every place finished; 975 hired shoes: a shoe jelly settles on a diver's feet like hired bowling shoes, and they are light and quiet on the boards, and hard for what hunts to hear; 976 the strike shark comes at a diver like a ball down a lane and cannot turn, so a diver on the move steps aside and it rolls on past into whatever is there, stunned, while a diver who stands still is a pin; 977 the perfect-game whale rolls the length of the alley, and every pin goes down, and every diver finishes a game off a scoreboard; 978 setting up: a diver stands knocked-down tenpin crabs back up in a triangle, ready for another strike; 979 the last game;
    finished in 979 with the last game, the one of the night the water came, whose rubbed-out name is chalked in again as the colony's, every pin standing up at once, and a set of skittles for home that whoever is about plays every evening, with a house record), and next
    the drowned cottage hospital (980, built, `PitHospital.cs`; 980 discharged: a diver who sits by a ward bed reads the chart at its foot and signs the patient off, DISCHARGED, WELL, as the doctor never got to; 981 screens: a hurt diver at a ward bed has the old screens on wheels drawn round them, and is hard for anything hunting to see while they stay there; 982 the night sister looks in: while a night-sister shark is about, a diver lying downed by a ward bed is a patient, nothing starts to hunt them, and what is already hunting near them is shooed off; 983 bound up: a bandage jelly winds its ribbons round a bleeding diver like a field dressing, and they bleed half as much and hurt half as much until it drifts off; 984 off duty: a thermometer snail reads a chart, and the divers learn the hour the night sister goes off duty, and from then until dawn she hunts no one; 985 visiting hours: every afternoon at three the wards fill with drowned visitors and nothing hunts for the hour, and a diver who sits by a bed has somebody sit with them and leave a bag of fruit; 986 put under: a drip eel drops on something hunting a diver and puts the line in, and it lies down asleep under the game's own anaesthetic; 987 the linen whale makes up every bed as it passes, and every diver signs a patient off; 988 the night round: a starch cuttle finds a hunted diver out of their place at night and shows them briskly back to the nearest bed; 989 the last patient;
    finished in 989 with the last patient, the one with no name on her chart, who was the night sister herself and would not leave her ward, discharged at last, and her lamp for home, which goes round every night and looks in on whoever is asleep), and next
    the drowned weather station (990, built, `PitWeather.cs`; 990 read out: a diver at an instrument screen finds a page from the forecast book, written out and never read out, and reads it out at last; 991 it came true: the first forecast read out in a dive turns the weather at home to what it said; 992 the glass is falling: at nightfall every barometer falls before the squall shark, and for a while it is still out at sea and sees poorly, time to get to cover; 993 the windsock: a windsock jelly points a hunted diver the way out, straight away from what hunts them, and they go; 994 the cloud: a cloud cuttle leaves a little sea-fret where it drifts, and a diver who keeps close to it is hard to see; 995 the shipping forecast: twice a day the drowned wireless reads the forecast for the sea areas under the sea, and everyone listens, and if the squall shark is out it gives a gale warning for where it is; 996 the rainbow whale goes over in an arc, every diver reads a forecast, and at home it clears; 997 the chart: an isobar eel coils into a weather chart beside a diver who has read a forecast, and every hunter on the layer is on it, like a low; 998 the anemometer: every day at eleven the current runs strong and the divers near the instrument screens go with it, quick and light; 999 the last forecast;
    finished in 999 with the last forecast, the page with the ink run, which dried and said fair, set fair, for whoever comes after, and the station's barometer for home, which reads SET FAIR every morning and now and then clears the weather), and next
    the drowned town hall (1000, built, `PitTownHall.cs`; 1000 a notice read out: a diver at the noticeboard in the porch reads out a notice pinned up and never read, and the first time, the stopped town clock strikes once; 1001 the council votes: a diver by a ballot snail calls a vote to adjourn the hunt, the divers and the ballot snails near are the ayes and the hunters the noes, and if the ayes have it the hunt is adjourned; 1002 approved: a stamp crab stamps APPROVED on a diver's hand, and the mayor shark respects the town's own stamp and will not start on them; 1003 the ribbon: the first diver to reach a ribbon eel cuts it, and the whole town applauds, a hush; 1004 the minutes: a minute cuttle reads back the dive's business (notices, the vote, stamps, the ribbon) for joy and a thought; 1005 the town clock: a diver who has read a notice winds it, and on every hour after every hunter stops to count the strokes, a stun; 1006 the fete: at two o'clock the bunting jellies string themselves across the square and every awake diver joins in, joy, a bite to eat and a thought; 1007 the chain-of-office whale: every diver catches a notice and reads it out, and the mayor shark takes off its hat; 1008 the register: a diver still stamped APPROVED signs the visitors' register under the noticeboards, once ever, and it reads back the names above; 1009 the freedom of the town;
    finished in 1009 with the freedom of the town: the last notice back on the board in fresh ink, giving the freedom of the town to every name in the register and every diver there, the clock striking twelve, the mayor shark with its hat off on the steps, and the clockmaker's bench clock for home, which strikes twelve at noon)
    the drowned motor garage (1010, built, `PitGarage.cs`; 1010 a job done: a diver at a petrol pump finds a job card for a car booked in and never collected and does the job at last, and the first time, the car on the ramp starts and sounds its horn once; 1011 the oil trail: a hunter that comes near a sump snail skids on its trail and goes down in a heap, a stun; 1012 tightened up: a spanner crab goes over a diver's kit, a quarter-turn on every buckle, a little armour for a while; 1013 afloat: once a dive an inner-tube jelly slips its ring under a downed diver's arms and floats them up, back on their feet for a while; 1014 towed away: a hunting tow-truck shark hooks a downed diver and tows them off, away from the others, unless a spanner crab has done their kit up too tight; 1015 the goggles: at night a diver near a goggle cuttle is seen by hunters less than half as far, as if by day; 1016 the annual test: a diver who has done a job tests the car on the ramp, six items, better with Construction and Crafting, and passing earns a certificate; 1017 the works outing: the charabanc whale pulls up on the forecourt, every diver catches a job card and does it, and the tow-truck shark is left behind; 1018 checking the level: a dipstick eel checks a diver's food, rest and recreation like an engine's oil, and tops up the lowest if it is below MIN; 1019 the last job;
    finished in 1019 with the last job, the card for the car brought in on the night the water came, which filled itself in COLLECTED, the car gone off the ramp and tyre marks out into the dark, and the glass globe off a pump for home, which lights up at dusk like a forecourt)
    the drowned boatyard (1020, built, `PitBoatyard.cs`; 1020 a launch: a diver at the slipway reads a boat's name off the board, built and never launched, and launches her at last, and the first time, the half-built boat in the shed moves an inch toward the slip; 1021 under sail: a sail jelly fills and carries a diver away from a hunter, once a dive each; 1022 pitch: a hunter that comes near a tar snail gets stuck in its warm pitch and moves much slower for a while; 1023 a shaving: a hunting adze shark takes a shaving off a diver's apparel, then stops to watch it drift away; 1024 showing true: a diver lines their eye up with a plumb-line cuttle and keeps the line, a steadier aim for a while; 1025 the launching party: at high water, two or more divers at the slip launch a boat together, a bottle broken over her bow; 1026 the figurehead whale: it goes down the slip as if launched, every diver catches a name board and launches a boat, and the adze shark lays down its edge; 1027 caulked behind: a caulking crab caulks every gap a diver came through, so nothing hunting from further off can start on them for a while; 1028 an even keel: a keel eel rights a diver of the colony out of a mental break;
    finished in 1029 with the last launch, the half-built boat in the shed finished in the night with the colony's name on her board, launched down the slip at last, and a ship in a bottle for home, which rocks on the tide every morning at high water)
    the drowned watermill (1030, built, `PitMill.cs`; 1030 a sack ground: a diver at the millstones reads the tag on a sack, brought in and never collected, and grinds it at last, and the first time, the dry wheel outside turns over once with a sound like water; 1031 in the chaff: a hunter that goes through a chaff jelly loses whoever it was after in a burst of chaff, and cannot start on anyone for a while; 1032 with the race: a millrace eel runs down the dry race as if the water were in it, and carries a diver along at a quicker pace for a while; 1033 the crab turns the stone: a millstone crab gets its claws under the runner stone and turns it, so a diver who has ground their sack grinds a second; 1034 a trickle: a hopper cuttle lets a little meal trickle into a diver, steady as a hopper, and they get hungry at less than half the rate for a while; 1035 the sluice: a hunting sluice shark opens its mouth like a sluice gate and drags a diver it can see right up to its jaws, unless they are in the race from a millrace eel and swim against it; 1036 the miller's dinner hour: at one o'clock the stones stop, and every diver by them sits down on the sacks to bread and cheese left out in a cloth, and the sluice is shut for the hour; 1037 the waterwheel whale: it rolls past the dry wheel and sets it turning as if the river were back, every diver grinds a sack, and the sluice shark shuts its mouth; 1038 collected after all: a diver goes to lift a sack and finds a sack snail with an old tag stuck to its shell marked COLLECTED, and the sack counts for the log;
    finished in 1039 with the last sack, the one brought in on the night the water came, ground in the night by nobody, a loaf on the stones, the wheel turning once more and stopping, and a corn dolly from its straw for home, which rustles at one o'clock)
    the drowned pottery (1040, built, `PitPottery.cs`; 1040 a pot fired: a diver at the bottle kiln reads the name on a pot's foot, made to order and never fired, and fires it at last, and the first time, a ring of smoke comes out of the top of the cold kiln; 1041 glazed: a diver walks through a glaze snail's shining trail and comes out glazed like a pot, the heat and cold not getting in for a good while; 1042 a handprint: a clay crab leads a diver to a slab of soft clay and they press their hand in beside it, once ever each, and the slab goes up on the shelf to be fired; 1043 caked: anything that goes through a slip jelly comes out with slip caked over its eyes, and a hunter sees divers only half as far for a while; 1044 centred: a throwing eel coils round a diver until they are true and still like centred clay, and their work goes quicker for a good while; 1045 in the sagger: a sagger cuttle closes its fireclay mantle round a diver like a sagger round a pot, keeping heat and flame off them for a while; 1046 the kiln's breath: a hunting kiln shark opens up like a kiln door and scorches every diver close round it, unless they are in a sagger; 1047 sitting up with the kiln: at ten at night the kiln lights itself and the divers by it sit up with it, a pot fired by morning, and the kiln shark lies by the warm bricks like a cat; 1048 the bottle-kiln whale: it glows like a kiln at full fire as it passes, every pot on the shelves glows with it, every diver finds one fired, and the kiln shark cools;
    finished in 1049 with the last firing, the pot thrown on the night the water came, fired in the night by nobody with the colony's handprints round its belly, the kiln letting out one last ring of smoke, and the handprint jug for home, warm every morning as if just out of the kiln)
    the drowned smithy (1050, built, `PitSmithy.cs`; 1050 a job done: a diver at the anvil takes a slate off the nail, a job chalked up and never done, and does it at last, and the first time, the anvil rings on by itself after the last stroke; 1051 luck: a diver touches a horseshoe snail climbing the right way up, and the first thing in the cesspit that goes to hunt them does not, and the luck is used up; 1052 the ring: a diver taps an anvil crab and it rings, and every anvil on the layer rings back where the work is, and every farrier shark answers with a clang from where it lies; 1053 the bellows: a bellows jelly near the anvil while a diver works breathes the cold forge alight, and the diver comes away inspired; 1054 the tongs: by night a tongs eel takes hold of a hunting farrier shark that comes near it while it is after a diver, and holds it a few seconds; 1055 the quench: by night a quench cuttle takes the heat out of a diver (scald and heatstroke go) and leaves them cold to the touch, so the farrier sharks, which hunt by heat, can hardly see them; 1056 shod, the danger: a hunting farrier shark that catches a diver nails a red-hot shoe on them, slowing them, and they clank so every farrier shark sees them better, unless they are quenched; 1057 half-day closing: at noon the smith shuts up for the afternoon, every hot shoe comes off, and divers by the anvils sit out on the bench; 1058 the shire whale: it stands in the smithy like a great horse waiting to be shod, and every diver does a job, every hot shoe comes off, and the farrier sharks stop hunting to shoe it;
    finished in 1059 with the last job, the slate chalked up on the night the water came with no name on it, done in the night by nobody, a new horseshoe left warm on the anvil with the colony's name punched round it, the anvil ringing one last long note, and the horseshoe for home, which catches the light every morning at the hour the smithy opened)
    the drowned brewery (1060, built, `PitBrewery.cs`; 1060 a cask tapped: a diver at a cellar cask reads the chalk on its head, laid down for an occasion and never tapped, and taps it at last and drinks to it, and the first time, the smell of malt comes up through the whole brewery and the cold copper ticks; 1061 rolled up: by day a cask crab rolls a sound little firkin up to a diver, who brings up three beers; 1062 a good head: by day a froth jelly rises like the head on a pint and a diver's spirits rise with it, so it takes more to break them for a while; 1063 malt: by day a diver breaks off the sweet crust a malt snail leaves and eats it like toffee; 1064 bunged: by night a bung eel stops up every little leak in a diver's gear, and their air goes further until it works loose; 1065 on the boil: by night a copper cuttle wraps a diver in the warmth of a copper on the boil, which takes away the pit's chill and keeps the cold off for a while; 1066 hauled off, the danger: a hunting drayman shark hauls a diver off like a barrel, away from the others, and comes with them, unless they have tapped a cask that dive, for a full cask is too heavy to lift; 1067 the beanfeast: at seven in the evening the brewery stands its works supper, trestles in the yard and a cask on every table, one more cask is tapped, the divers eat and drink, and the drayman shark has the evening off; 1068 the vat whale: as it passes every tap in the cellar runs at once, every diver taps a cask and drinks, and the drayman shark forgets what it was hauling;
    finished in 1069 with the last cask, the one chalked only with the date the water came, tapped in the night by nobody with a pewter tankard full on its head and the colony's name round it, the cold copper ticking one last time, and the tankard for home, raised every evening at seven, the hour of the beanfeast)
    the drowned dairy (1070, built, `PitDairy.cs`; 1070 a cheese unwrapped: a diver at the cheese press reads the label on a cheese made for somebody and never fetched, and unwraps it at last, ripe to the rind, and the first time, every pan of milk on the slate shelves turns to cream; 1071 the butter comes: by day a diver takes a turn at the churn with a churn crab until the butter comes, and learns the knack of knowing when a thing is done; 1072 the cream of the crop: by day a cream jelly rises to the top beside a diver and they come up the same, and people listen to them for a while; 1073 set firm: by day a diver near a curd snail, once a dive, comes up set firm for a good while (pain shock threshold +0.2); 1074 it slips away: at night a whey eel slips out of a diver's hands down the drain and takes any drunkenness and hangover with it (rest +0.2, mood +3); 1075 smooth as butter: at night a butter cuttle smooths over a diver's worst grudge (removes the social memory that lowers their opinion of someone most, mood +2); 1076 milked dry (the danger): a hunting milkmaid shark milks the nearest diver within 2.5 dry (rest -0.3, moving and manipulation -0.1 for a while), once per shark every 3000 ticks; a diver set firm by a curd snail is spared; 1077 the milking hour: at five in the morning, once a dive, divers within 6 of the cheese press get a cup of warm milk (food +0.25, rest +0.15, milked dry cured, mood +4), one more cheese is unwrapped for the log, and the milkmaid sharks stop hunting; 1078 the herd whale: the first time a diver comes within 6 of it in a dive, the herd comes in and every colonist unwraps a cheese for the log (joy and the unwrapped thought), and the milkmaid sharks stop hunting; 1079 the last cheese: the finale)
    finished in 1079 with the last cheese, the one still in the press on the night the water came, taken out in the night by nobody and labelled at last in the dairymaid's hand with the colony's name, a glass dome over it, the herd lowing once far off, and the cheese dome for home, lifted every day at one for a sliver of bread and cheese)
    the drowned ropewalk (1080, built, `PitRopewalk.cs`; 1080 a coil laid out: a diver at the rope pegs reads the tag on a coil of rope made to order and never collected, and lays it out the whole length of the shed at last, sound end to end, and the first time, the spinning wheel turns once by itself and every hook on the jack spins (the tar snail's name was the boatyard's, so the day snail is the oakum snail); 1081 spinning a yarn: by day a diver walks backwards beside a hemp crab like a spinner and spins a yarn as they go (Social experience, mood +2), and every other awake colonist within 8 hears it (a little recreation, mood +2); 1082 bundled: by day a twine jelly binds everything a diver carries in neat bundles, so they carry more for a good while (carrying capacity +40); 1083 sealed tight: by day an oakum snail stops up a diver's pack, and everything they carry that rots is fresh again (rot set to nothing, mood +1); caulking was the boatyard's, armour the smithy's and slow hunger the mill's, so this one keeps a diver's catch; 1084 hauled in: at night a hawser eel hauls a downed diver hand over hand to the side of the nearest colonist still standing (once a dive each, mood +2); 1085 a knot to remember by: at night a diver copies a knot cuttle's knot into the corner of their handkerchief and learns faster for a good while (global learning +0.3); 1086 wound up (the danger): a hunting ropemaker shark walks backwards past the nearest diver within 2.5 and winds them up in yarn (moving and manipulation -0.3 for a short while), once per shark every 3000 ticks; a diver with a knot to remember by slips out of it; 1087 knocking-off time: at six in the evening, once a dive, divers within 6 of the rope pegs down tools (rest +0.15, recreation +0.2, wound-up yarn falls away, mood +3), one more coil is laid out for the log, and the ropemaker sharks stop hunting; 1088 the bell whale: the first time a diver comes within 6 of it in a dive, a bell rings far above and every colonist lays out a coil for the log (joy and the laid-out thought), and the ropemaker sharks stop hunting; 1089 the last coil: the finale)
    finished in 1089 with the last coil, the rope half laid on the jack on the night the water came, finished in the night by nobody with the colony's name on its tag and the gate bell tied to its end, the big wheel turning once more, a bell far above, and the gate bell for home, which rings for knocking-off time every evening at six)
    the drowned apiary (1090, built, `PitApiary.cs`; 1090 a jar opened: a diver at the skeps reads the label on a jar of honey put by for somebody and never fetched, and opens it at last, clear and golden and smelling of lime flowers, and the first time, every skep in the garden hums at once (the wax snail's name was taken, so the day snail is the propolis snail); 1091 busy as a bee: by day a diver watches a comb crab build cell by cell and builds quicker for a good while (construction speed +0.3); 1092 smoked: by day a smoke jelly wreathes a diver in beekeeper's smoke, so the queen shark sees them less (x0.4) for a while, and a queen shark hunting within 10 is calmed at once; 1093 polished: by day a propolis snail polishes a diver to a deep glossy shine, so people look twice for a good while (beauty +1); 1094 the hum: at night a diver hears a drone eel hum like a hive over a field in flower and goes away humming it, with a better harvest for a good while (plant harvest yield +0.15) and a little recreation; 1095 gathered in: at night a swarm cuttle gathers in up to 12 loose things (not bodies) from within 10 of it and settles them round a diver's feet, ready to carry (mood +1); 1096 stung all over (the danger): a hunting queen shark brings the hive down on the nearest diver within 2.5 (pain +0.15 and sight -0.15 for a while), once per shark every 3000 ticks; a diver smoked by a smoke jelly is spared, since smoked bees do not sting; 1097 telling the bees: at ten in the morning, once a dive, divers within 6 of the skeps tell the bees the colony's news, the old way (recreation +0.2, stings soothed, mood +3), one more jar is opened for the log, and the queen sharks go back to the hive; 1098 the hive whale: the first time a diver comes within 6 of it, every colonist on the layer opens a jar for the log (recreation, the jar thought, stings soothed) and the queen sharks go back to the hive; 1099 the last jar: the finale)
    finished in 1099 with the last jar, the jar half full on the extractor on the night the water came, filled to the brim in the night by nobody with the colony's name on its label and a little straw skep beside it, every skep in the garden humming once more, and the little skep for home, which hums every morning at ten for the colony's news
    the drowned canal lock (1100, built, `PitCanal.cs`; 1100 let through: a diver at the lock gates reads a narrowboat's name in the lock-keeper's ledger, entered and never signed out, and works it through the lock at last, and the first time, every gate on the flight swings open at once; 1101 put your back into it: by day a diver who comes within 1.9 of a windlass crab, once a dive, watches it turn and turn, slow and steady, and gets the swing of it (MiningSpeed +0.25 for 30000 ticks); 1102 bracing: by day a diver who comes within 1.9 of a sluice jelly, once a dive, is caught in its cold green rush like standing under an opened paddle, and comes out wide awake (rest +0.25, mood +2 for half a day); 1103 puddled: by day a diver who comes within 1.9 of a puddle snail, once a dive, has a cool poultice of puddling clay laid on every bruise and graze, the boat people's old cure (InjuryHealingFactor +0.3 for 30000 ticks); 1104 legged through: at night a diver who comes within 2.5 of a legger eel, once a dive, lies back and walks the chamber wall with it the way boats were legged through tunnels, and the bricks go smooth under their boots (SmoothingSpeed +0.4 for 30000 ticks); 1105 a hip on the tiller: at night a diver who comes within 1.9 of a tiller cuttle, once a dive, watches it steer and cook at once the way the boat women did, and picks up the trick (CookSpeed +0.3 for 30000 ticks); 1106 dragged under: a hunting paddle shark within 2.5 of a diver drags them into the rush of the sluice (breathing -0.15, moving -0.1, pain, for 3000 ticks; once per shark every 3000 ticks), but a diver braced by a sluice jelly that dive kicks free; 1107 the keeper's horn: at nine in the morning, once a dive, divers within 6 of the lock gates hear the lock-keeper's horn and work the first boat of the day through together (recreation +0.2, dragged-under shaken off, mood +3), one more boat goes through for the log, and the paddles are wound shut so the paddle sharks stop hunting; 1108 the painted whale: the first time a diver comes within 6 of it, every gate on the flight swings open and the water rises, every colonist on the layer works a boat through for the log (recreation, the let-through thought, dragged-under lifted clear) and the paddle sharks are carried off up the cut; 1109 the last boat: the finale)
    finished in 1109 with the last boat, the boat left in the chamber with the paddles half wound on the night the water came, worked through in the night by nobody with the colony's name signed out in the ledger, every gate on the flight swinging shut, and the lock-keeper's horn for home, which sounds every morning at nine for the lock opening
    **the drowned pigeon loft** (1110-1119, finished in rounds 1412-1416, `PitLoft.cs`; 1110 clocked in: a diver at the loft finds a bird's name in the race book, sent off and never clocked in, and the bird is on the landing board at last, and they clock it in on the old racing clock, and the first time, every bird in the loft coos at once; 1111 quick at the corn: by day a diver who comes within 1.9 of a grit crab, once a dive, watches it sort the grit pan a piece at a time the way the birds peck, and eats quicker for a while (EatingSpeed +0.3 for 30000 ticks); 1112 soft as down: by day a diver who comes within 1.9 of a down jelly, once a dive, is brushed soft as a bird sitting its eggs and sleeps like the birds in the loft, heads under their wings (RestRateMultiplier +0.2 for 30000 ticks); 1113 a fancier's hands: by day a diver who comes within 1.9 of a ring snail, once a dive, picks it up the way a fancier picks up a bird to ring it, and animals take to them for a while (TameAnimalChance and TrainAnimalChance +0.15 for 30000 ticks); 1114 called home: at night a diver who comes within 2.5 of a cooing eel, once a dive, hears the stragglers' call and thinks of home (recreation +0.1, mood +3 for two days), and everyone awake within 8 of them hears it faintly and has the thought too; 1115 packed for the train (built in round 1412): at night a diver who comes within 2.5 of a basket pika, once a dive, has their pack packed neat as a pigeon basket for the train, and carries more for a while (CarryingCapacity x1.3 for 30000 ticks); 1116 the stoop (built in round 1413): at night a hunting peregrine pine marten within 12 of a diver out in the open may drop on them (1 in 4 a look, moved beside them), and one within 6 of a diver in cover (roofed, or anything built or rock within a step) circles and sheers off (stunned 500 ticks); 1117 the fancier's hour (built in round 1414): by day at four or five in the afternoon a diver at the loft rattles the corn tin, once a dive, and every day creature of the loft and the homing dodo come in to it, and everyone within 10 gets the fancier's hour (+3, joy); 1118 the homing dodo (built in round 1415): the first diver to come within 3 of the rare visitor, once a dive, finds two stragglers from the race book under its wings and clocks them both in (a letter); 1119 the last bird (built in round 1416), the finale: once every bird in the race book is home, everyone in the colony gets every bird home (+5), a letter, and the racing clock comes home (OS_PitRacingClock), striking once at six every evening for a small mood within 9. The loft is finished; the original plan was: a racing pigeon loft on a back-yard roof sunk whole, the trap on the landing board, the nest boxes, the corn bin, the racing clock in its wooden case, the basket for the train, and sixteen racing pigeons that were sent off to a race and never came home, each with a ring number and a fancier's name in the race book; day creatures a grit crab, a down jelly and a ring snail; at night a cooing eel, a basket cuttle and the peregrine shark, which hunts (it stoops on whoever is out in the open); rarely the homing whale. Ideas: the grit crab grinds or sorts something; the down jelly softens something; the ring snail numbers or marks something; the cooing eel calls something home; the basket cuttle carries something; the peregrine shark's danger (a stoop from above, so cover should help); the fancier's hour (rattling the corn tin); the homing whale; and the finale at 1119, the last bird, and something from the loft for home)
    Strike as built and add more.

## Ideas (add to this every round)
- **The user (11 Dec): build every open idea below, one a round, except night-only dishes (not worth it).**
- **The user (11 Dec): the goal is to make the cesspit as lively as possible, and every layer beautiful in its own way. Keep hunting bugs that stop it from coming alive.**
- ~~A depth gauge on the screen while under (layer, pressure, temperature, the surfacing cooldown).~~ Done in round 1214.
- ~~A tether line from the surface: a diver on it surfaces without the cooldown, but it only reaches two layers.~~ Done in round 1207 (the tether winch, lengthened for ever at a doubling cost).
- ~~The hole breathes: now and then a current comes up out of it and pushes swimmers away from it.~~ Done in round 1134.
- ~~A lost diver's gear, found on a deeper layer, from someone who never came up.~~ Done in round 1206 (a landmark with a note).
- ~~A catch log of the cesspit: each fish seen, the deepest layer reached, by whom.~~ Done as the pit log (PitLog.cs: every creature seen, the deepest layer reached).
- ~~Bank's notebook: every carcass imagined, every dish it gave, as a book on a shelf of the pit bar.~~ Done in round 1234.
- ~~Diners who only come to the pit bar: divers, collectors, someone who wants the deepest fish there is.~~ Done in round 1227.
- ~~The whirlpool on the world map turns slowly (a dynamic drawer for the world object).~~ Done in round 1216 (its icon's rotation).
- ~~Vanilla fishing on crystal water should land pit fish (a patch on the fishing job's catch for cesspit maps).~~ Done in round 1138.
- ~~A "first catch" letter for each pit fish, with its drawing and a line about it, building into a cesspit bestiary.~~ The pit log is that bestiary (a message for each new creature); round 1217 gave it chapters, a letter for each place completed.
- ~~Glass minnow shoals that scatter and regroup when a pawn wades through them.~~ Done in round 1120 (ways).
- ~~The bubble carp's bubble: when hunted it leaves a short-lived bubble mote and is missed by the first shot.~~ Done in round 1154.
- ~~The sunsucker is warm: carrying one gives a tiny comfort in cold layers (a reason to bring one down).~~ Done in round 1121.
- ~~Light from above fading with depth: each layer's pocket map gets a darker, bluer light, and lamp-fish or a diver's lamp matter from layer 3 down.~~ Already in (PitLight; past the unbottom round 1215); checked in round 1238.
- ~~A depth gauge readout on the dive's inspect pane: layer, pressure, temperature, and how long until each diver may surface.~~ Done in round 1214 as the on-screen gauge (the dive buttons already list each diver's status).
- ~~A rope line from the surface: a built anchor on the beach lets divers on layer 1 haul up one item stack per trip without surfacing.~~ Done in round 1235, on the tether winch's line.
- ~~Silt clouds: a fight or a run on pit silt raises a cloud that blocks sight for a few seconds.~~ Done in round 1177.
- ~~Things left behind on a layer could wash up on the cesspit's beach a day later, now and then, as a small mercy (and a hook for lost-and-found stories).~~ Done another way: PitLost.Left (round 639) files them at the lost property office.
- ~~A depth record on the colony (deepest layer, and who reached it) shown on the cesspit's world object and as a small thought for the diver who set it.~~ Done in round 1131.
- ~~Layer events: a current that tugs divers toward the hole on the brine vents; the bone choir's hum that slowly lowers mood; the mirror floor showing a "reflection" pawn that mimics a diver and vanishes.~~ Reflection round 1163 (PitMirror), the choristers' hum round 1127 (PitChorus), the vents' current round 1236.
- ~~A rope ladder built at a hole that lets the party skip the minute's wait on that one layer once (consumed on use).~~ Done in round 1208 (carried in the pack, hung from a button).
- ~~Spires in the glass forest drawn as real glass (a custom mineable with its own texture that yields "pit glass", a material for pit suits).~~ Done in round 1171 (the spires and the glass; pit suits still to come).
- ~~The unbottom's layer count shown as "layer 12, the unbottom" with a deeper, darker floor tint each time (colour per depth past 8).~~ Done in round 1215 (the light, not the floor, deepens; the gauge counts).
- ~~Air pockets: now and then a layer has a domed air pocket (a roofed patch) where divers can refill a quarter of their breath once.~~ Done in round 537 (PitLandmarks' air pocket).
- ~~A "buddy breathing" order: one diver shares air with another (both lose half the difference), to save someone at the cost of the pair.~~ Done in round 1209.
- ~~The bends: surfacing from layer 3 or deeper without waiting longer than the minute gives a short "decompression" hediff on the surface (a reason to linger, and a market for a decompression chamber on the beach).~~ Done in round 1118; the chamber in round 1119.
- ~~Bubble carp give a breath: a diver who kills or catches one on a layer gets a few seconds of air back (fits its bubble).~~ Dropped (round 1176 check): the bubble carp lives in the crystal shallows, where nobody needs air; its bubble got a use in round 1154 instead.
- ~~Drowned colonists' corpses float up to the cesspit's surface a few hours later, so they can be buried.~~ Done in round 1117.
- Warm currents: the brine vents' crust cells are hotter still (an extra 10° within 2 cells), so pathing around vents matters. (Round 1173: the vents' breath scalds divers on the crust instead, since the game keeps one temperature per room.)
- ~~A heated stone: an item heated at a campfire on the beach and carried down, worth a few degrees of warmth for a couple of hours.~~ Done in round 1212.
- ~~Frost hake and lumenfish (layer 3 fish) carry an antifreeze that a pit dish could turn into a cold-layer buff meal.~~ Done in round 1220 (antifreeze stew).
- ~~Ember goby (layer 4) cooked into a "vent broth" that gives cool resistance for a dive.~~ Done in round 1220.
- ~~A "thermocline" message when the party goes down from a warm layer into a cold one (or the reverse), naming the change.~~ Done in round 1124.
- ~~A pit gear bench on the cesspit's beach that refits a suit (+0.5 pressure, once) using pit glass from the glass forest.~~ Done in round 1237. (Round 1172 gave pit glass its first use: the glass-faced pit helmet.)
- ~~Suit wear: every dive past a suit's rating by 2 or more costs it hit points; a cracked suit (under 40%) leaks air twice as fast.~~ Done in round 1210.
- ~~Diving lamp (headgear alternative to the helmet): no pressure, but layers 3+ are dark and the lamp lets divers see and hunt.~~ The diver's lamp, round 1193 (PitDiverLamp).
- ~~Weighted boots: faster on the layers' floor (move speed in the cesspit only), slower on land.~~ Done in round 1211.
- ~~A "pit diver" title on the colonist who reaches layer 5, with a small permanent pressure +0.25 (their body has learned the depth).~~ Done in round 1213.
- ~~Lamp-jaws lure: a colonist on layer 3 who walks into a lamp-jaw's light is bitten first (an ambush).~~ Done in round 1133.
- ~~Lumenfish as light: a stack of live lumenfish in a tank on the cesspit's beach glows (a pretty light source).~~ Done in round 1228.
- ~~Sleepy grouper wakes: hurting it wakes it angry, and it swallows a weed sprite or a small diver's catch.~~ Done in round 1129 (the sprite, not a catch).
- ~~Bellfish chorus: on the glass forest, the more bellfish nearby the better the divers' mood (the ringing).~~ Done in round 1125.
- ~~Each new cesspit fish caught for the first time gets a portrait letter with its drawing (the bestiary).~~ Covered by the pit log and its chapters (round 1217); letters cannot hold a drawing.
- ~~Inkwing ink: hunted, an inkwing leaves a cloud (smoke-like filth) that blocks sight for a few seconds.~~ Done in spirit by redesign 56 (the inkwing's Ink way: a cloud in the attacker's face, and it is gone).
- ~~Twinfish come in pairs: kill one and the other flees fast; catch both within an hour for a "pair" bonus (a dish).~~ Done in round 1128 (an extra twinfish, not a dish).
- ~~The chorister's hum: a mood thought on the bone choir that turns from eerie to soothing the longer a diver stays.~~ Done in round 1127.
- ~~Crownfish "looks at" a diver: a one-time inspiration-like buff (or a scare) the first time each diver meets one.~~ Done in round 1126.
- ~~A drifter followed: if the party leaves a drifter alive and goes down the hole, the next layer has two (a breadcrumb toward the deepest catches).~~ Done in round 1130.
- ~~Deep lantern light: the plant gives off a small teal glow (a CompGlower), so the unbottom has pools of light around it.~~ Done: OS_PitPlant_DeepLantern has had a teal CompGlower (radius 4).
- ~~Smoke fern burns: walking through a smoke fern patch on the brine vents adds a little scald (a reason to path around).~~ Done in round 1123.
- ~~Snow anemone stings: harvesting one without gloves (or a pit suit) gives a numb hand for an hour.~~ Done in round 1123.
- ~~Bell kelp floats lift: a diver carrying 10+ bell kelp uses 10% less air (buoyancy), a cute way to save breath.~~ Done in round 1122.
- ~~A beach planter for crystal shallows plants (a sixth plant, "sunglass weed", that grows only on the cesspit's beach), so a pit sushi bar can be supplied from above.~~ Done in round 1225 (sunglass weed and bell kelp).
- ~~Show PitBar.Progress on the catch board (and on the old bar's inspect pane) so the player sees the plates counting up to the pit bar.~~ Done in round 1221 (on the old bars' inspect panes).
- ~~Diners who eat at the pit bar wade out to it: they arrive by caravan to the cesspit's tile, a new kind of visitor (the "pit pilgrims").~~ Done in round 1227 (they walk in onto the cesspit's map).
- ~~The pit counter's crystal-water case: fish kept on a pit counter's shelf stay "live" twice as long.~~ Done in round 1226.
- ~~A sign for the pit bar that names it after the deepest layer the colony has reached ("The Glass Forest Counter").~~ Done in round 1221.
- ~~The first plate served at the pit bar sends a letter and a small fame burst ("they came to the edge of the sea to eat").~~ Done in round 1222.
- ~~A bestiary page listing each biome seen, its season and the creatures met by day and by night.~~ Done as the pit log's book (PitLog.cs).
- ~~Biome-specific weather below: a reef shimmer, kelp sway, falling snow of the aurora shelf, sulphur haze.~~ Covered: PitFilters gives every biome its tint and two moving motifs.
- ~~A rare out-of-season biome (one visit in 20) that turns up whatever the season.~~ Done in round 1132.
- ~~The lamplighter octopus lights the sunken city's windows at night: a soft glow on the ruin tiles near it.~~ Done in round 1169.
- ~~The mourning whale sings: a low sound on the whale fall now and then, and a mood for divers who hear it.~~ Done in round 1136.
- ~~A whale too big to haul up: butchered where it lies, over several trips, before the layer is lost.~~ Done in round 1190.
- ~~A shell or a trophy from the prehistoric ones (ammonite shell, longneck skull) for a display case.~~ Shells done in round 1188.
- ~~A diver's lamp makes them seen from further at night; going dark (no lamp) lets them slip past the hunters.~~ Done in round 1193 (a lamp carried in the pack, with a lit/dark button).
- ~~Blood in the water: a creature killed on a layer draws the nearest hunter to the spot.~~ Done (PitLife rounds 4 and 72; divers too in round 1153).
- ~~A harpoon trap or a lure (bait on a line) that pulls a hunter away from the hole while the party gathers.~~ The lure done in round 1194 (bait line).
- ~~Packs: the ironclaw sea scorpions hunt together; when one turns, its pair turns with it.~~ Done in round 1142.
- ~~A dusk letter the first time a party is below when the night life comes up, and a dawn one when it goes.~~ Done in round 1181.
- ~~Creatures caught at the wrong hour (a night one kept alive into the day) sulk: slower, and worth more as a curiosity.~~ Done in round 1218.
- ~~Night-only dishes: some recipes want a creature that only comes out at night.~~ Dropped (the user, 11 Dec: hard and not worth it).
- ~~The tar crocodile drags what it kills into a tar pool; a diver taken there must be pulled out by another.~~ Done in round 1182 (the downed, not the killed).
- ~~Tar pools hold on: a pawn crossing one is slowed, and a creature stuck in one is easy to take.~~ Done in round 1143.
- ~~The lava newt's skin keeps its heat: a hide that warms a pit suit's liner.~~ Done in round 1191 (a hide carried in the pack).
- More landmarks: ~~a sunken shrine (a mood for divers who visit it)~~ (done in round 1184), ~~a shell midden (shells and pearls)~~ (done in round 1185), ~~a geyser that throws divers up a layer~~ (done in round 1204: it readies them to go straight up), ~~a cage of a creature that can be freed and tamed~~ (the drowned menagerie's cages, round 710).
- ~~A wreck's logbook: a letter with a story of who went down the cesspit before, and a hint of something deeper.~~ Done in round 1183.
- ~~A lair's keeper, killed, leaves a trophy (a skull, a fang) for a display case or the pit bar's wall.~~ Done in round 1186.
- ~~A diver's lamp (a helmet light) that lights the way at night but makes the hunters see them from further.~~ Done in round 1193 (a lamp carried in the pack, with a lit/dark button).
- ~~Glowing night creatures: a soft light that moves with the lantern jelly, frost krill and lamplighter octopus.~~ Done in round 1155.
- ~~Flares: thrown down at night to light a patch of a layer for an hour, and to scare off the smaller hunters.~~ Done in round 1189.
- ~~The pearl beds' clams can be opened (a job, with a chance of a pearl, a valuable).~~ Done in round 1167.
- ~~The brine lake pickles: fish left in a brine pool keep for ever and become a pickled delicacy.~~ Done in round 1159 (it keeps; no new pickled item).
- ~~The black maw closes: once a visit, the teeth shift and a few cells of floor become rock, so stay near the hole.~~ Done in round 1144.
- ~~The leviathan's road: now and then the ground shakes as something passes far below, and loose things move.~~ Done in round 1145.
- ~~The kraken's arms: the great tentacles of its garden move when it is near, and one can grab a diver who passes.~~ Done in round 1148.
- ~~A krakenling raised from small (tamed) grows, over years, into something nobody should keep.~~ Done in round 1219.
- ~~The glass octopus is all but invisible: hunters' sight halves for divers looking for it, and it slips away easily.~~ Done in round 1147.
- ~~A bestiary (the catch board's other page): every creature met, where, when, and whether it was taken; a letter when it is complete for a biome.~~ Done as the pit log (round 1217: the letter for each place completed).
- ~~The leviathan as an event: once a season it passes along its road even by day, and the layer shakes.~~ Covered: PitRoad (rounds 1145-1146), the road shakes and the pilotfish's omen.
- ~~The star whale's song: a diver who hears it gets a lasting good mood, "heard the star whale".~~ Stale: the star whale is a siphonophore since redesign 2.
- ~~Item 13 next: the checkpoints. The first creature imagined opens five plant recipes, and every three imagined dishes opens a general pit dish.~~ Already in (PitImagine.Checkpoints); checked in round 1234.
- ~~Bank could comment on the dish when one is eaten, with a short thought from him.~~ Done in round 1229.
- ~~More general pit dishes past 24 imagined dishes, up to the most there can be (three for each creature of the cesspit).~~ Four more in round 1231 (27 to 36); more can follow the same way.
- ~~Eating a general pit dish could give a small thought that names the layers it came from.~~ Done in round 1232.
- ~~The tusk whale's tusk as its own harvest, worth a great deal at the pit bar's trade.~~ Stale: Fish_Pit_Tuskwhale is a frost muskrat since redesign 90.
- ~~A shark tooth necklace from the reef prowler, worn by a diver, that makes the reef's smaller life keep away.~~ Done in round 1192.
- ~~A megalodon tooth as a rare drop, set into a pit bar decoration or a harpoon head.~~ Done in round 1187 (a butchering keepsake).
- ~~The gargoyle ray could really be mistaken for a carving: unseen until a diver comes within 3 cells by day.~~ Done in round 1147.
- ~~Aurora orcas hunting in a pack: when one sees a diver, the others in the layer come too.~~ Done in round 553 (packs).
- ~~The scaly-foot snail's iron scales as a harvest that can be smelted, a little steel from the pit.~~ Done in round 1187 (10 steel when butchered).
- ~~The magma wyrm's bite sets a diver's suit smouldering (a small burn hediff, put out by surfacing).~~ Covered: its bite scalds (PitWays).
- ~~The deep angler's lure really leads divers on: at night a diver not on a tether drifts a cell toward a lure in sight.~~ Done in round 1150 (there is no tether yet, so every diver).
- ~~The coelacanth as a museum piece: a stuffed one for the pit bar's wall, a big beauty bonus.~~ Done in round 1223.
- ~~A sea otter that is killed or tamed sometimes drops the pearl it was keeping.~~ Done in round 1151 (butchered, or given).
- ~~The sperm whale and the kraken fight when both are in the layer at dawn: a short battle a diver can watch, and pick over afterwards.~~ Done in round 1152.
- ~~Prism sand: what the parrotfish leaves behind, a fine glittering sand that can be made into glass windows for the pit bar.~~ Done in round 1224.
- ~~Sea angels drawn to a diver's lamp: a little cloud that follows a diver at night by the fallen stars and gives light.~~ Done in round 1205 for every small non-hunter on any layer (the lamp gives the light).
- ~~The dust bear survives being killed once: it curls up dry, and comes back a day later unless it is butchered.~~ Done in round 1149 (an hour, not a day: layers do not last a day).
- ~~Pilotfish schools as an omen: when a school is seen on the leviathan's road by day, the leviathan passes that night for sure.~~ Done in round 1146.
- ~~The pit log as a real book on a shelf of the pit bar, readable by diners for a mood bonus; the more filled in, the bigger.~~ Done in round 1233.
- ~~More strata: a drowned library, a garden of glass flowers, an upside-down reef on a ceiling, a field of old diving bells.~~ All already in (Library, GlassGarden, Underside, BellField); checked in round 1235.
- ~~The drowned hall's statues: one of them is sometimes a diver from the colony's own past dives who never came up, with their gear on it.~~ Done in round 1262.
- ~~The ink squid's marks could be read with the Pit Log if enough of them have been seen.~~ Done in round 1272.
- ~~Pulse crabs really step on the beat: they only move on the heart's pulse, every few seconds, all together.~~ Done in round 1139.
- ~~Bell ringers really ring: a low bell sound at night on the field of bells, now and then, from wherever one is.~~ Done in round 1135.
- ~~Light-eaters really darken the garden: at night a glass flower a light-eater has been beside stops glowing until dawn.~~ Done in round 1140.
- ~~Glowing ink: the ink squid's and quillfish's work could give a pit ink item for a pit bar menu board.~~ Done in round 1239.
- ~~Yeti crab farming: a tamed or penned yeti crab near a heat source could be "milked" for a little vent bacteria paste, a pit bar ingredient.~~ Done in round 1240.
- ~~Sixgill sharks rise with the dark: at dusk they could arrive from the map edge rather than spawn in place.~~ Done in round 1141 (for every night hunter).
- ~~A diver with a lamp, or one who has seen an ambusher's kind before (the Pit Log), spots it at 1 cell further off and is not stunned.~~ The Pit Log half was round 561; the lamp half round 1238.
- ~~A diver carrying a lamp spots hidden ambushers 1 cell further off and gets the feeling at 14 cells instead of 10.~~ Done in round 1238 (the feeling at 14, and no stun).
- ~~A pit bar dish of an ambusher's meat ("caught off guard" stew) that gives diners a small "keen-eyed" mood.~~ Done in round 1241, as a stove meal for divers.
- ~~Firefly squid nights: on the drowned garden, a night with a big firefly squid swarm lights the layer a little (a faint blue glow on the floor) and gives divers a "saw the sea sparkle" thought.~~ Done in round 1242 (the squid already carried their lights).
- ~~A man o' war float as a lamp: a pit bar lamp made from a dried float, blue light.~~ Done in round 1243 (the float lamp).
- ~~A carcass picked over by scavengers becomes a whale fall in small: bones that stay on the layer and grow bone-eating worms.~~ Done in round 1273.
- ~~A diver can bait scavengers away from a carcass they want to butcher by leaving a smaller fish nearby.~~ Done in round 1274.
- ~~Garibaldi patches: the floor round a garibaldi is red weed; other fish avoid it.~~ Done in round 1137 (as the patch it keeps; no red weed drawn).
- ~~Divers in a team cut each other free: a second diver next to one with a lamprey gets a float menu option "Cut the lamprey off" without needing medicine.~~ Done in round 1252, as a button (pawn orders go on gizmos).
- ~~A harp seal pup as a pet: a diver can tame a pup on the ice ledges (a small chance), and it follows them up.~~ Done in round 1268.
- ~~Lanternfish oil: a stack of lanternfish rendered at the pit bar gives a lamp oil that fuels a blue-light lamp.~~ Done in round 1243: the float lamp burns it.
- ~~The whale fall as a living place: every few days on the layer, the mourning whale's bones have fewer squat lobsters and more bone-eating worms, then the reverse.~~ Done in round 1276.
- ~~The Pit Log by biome page: a tab per layer with the biome's description and a little picture of each seen creature (its texture), instead of one long text.~~ Done in round 1417.
- ~~Basket shrimp as a wedding gift: a pair in their sponge as a gift item that a colonist can give to their partner for a big mood.~~ Done in round 1266.
- ~~Vinegar for stings: a pit bar "sting wash" (vinegar from the kitchen) that a doctor can use to halve a jelly sting.~~ Done in round 1264.
- ~~A pearled pearlfish: a rare drop (1 in 50) from a giant clam feature, worth a good deal.~~ Done in round 1244.
- ~~Leedsichthys as a leviathan-sized catch: hauling one up the cesspit needs several colonists, like the kraken.~~ Done in round 1277.
- ~~Earthshine nights: a diver who sees an earthshine shoal at night is reluctant to come up (a small chance they stay a little longer on their own) and gets the "saw the sea sparkle" mood.~~ The sparkle half in round 1242; the reluctance to come up was left out (it would fight the player's orders).
- ~~Clapper fish ring: when a diver passes within 3 cells of a clapper fish by day, a single bell note plays.~~ Done in round 1135.
- ~~Glass eels as a cash catch: a stack of glass eels sells to traders for far more than its weight, a reason to dive the glass garden at night.~~ Already so (12 silver a glass eel at 0.03 kg); checked in round 1245.
- ~~A rare-visitor trophy shelf in the pit bar: one mounted head or shell per rare caught, each giving the room beauty.~~ Done in round 1245.
- ~~The kettle octopus's eggs: a clutch beside her that hatches into a shoal of young if left alone for a few days.~~ Done in round 1247 (the clutch is kept by the colony, since layers are not).
- ~~The bookworm's story: reading a butchered bookworm's skin (a book item) gives a random short tale, a little like the art descriptions.~~ Done in round 1248.
- ~~A bounty board building at the pit bar where the current bounty is shown, and old ones are pinned up as trophies.~~ Done in round 1246.
- ~~Every rare visitor taken: a letter from Bank and a trophy (a framed list of the takers) for the pit bar.~~ The trophy half in round 1245 (the shelf names the takers).
- ~~The leviathan's grudge, longer: until the mother is killed or a season has passed, every dive below layer 7 hears it singing far off (a mood debuff, "it's looking for us").~~ Done in round 1249.
- ~~Whales in the deep covered in cookiecutter marks: the bigger creatures of the unbottom could show round scars on their art, as a hint of what lives there.~~ Done in round 1281.
- ~~Pit-hardened divers as teachers: a pit-hardened diver on the same layer as a new diver (no marks) halves the new one's ambush stun.~~ Done in round 1250.
- ~~Ten marks: "pit-born", a title in the Pit Log and a portrait-worthy mood whenever they dive.~~ Done in round 1251.
- ~~A still stone carp hauled up as a sculpture: a statue of a carp for the pit bar (beauty), if it can be got to the surface without moving.~~ Done in round 1253.
- ~~Other marches: on the drowned garden at dusk, the weed sprites all swim up toward the hole and away, a little light show.~~ Done in round 1174.
- ~~The sextons' heap as a place: bones pile up there over many dives and, on later visits, there is a small bone mound with bone worms on it.~~ Done in round 1254.
- ~~Leatherback escort: a diver can follow a leatherback through the bloom (it stays slow while a colonist is near it).~~ Done in round 1255.
- ~~Things that are not what they seem, more of them: a "rock" in the fossil bed that is a sleeping dunkleosteus; a "sponge" in the sponge cathedral that is the sponge hermit (already rare).~~ Done in round 1256.
- ~~A dish of the pumice puffer cooked badly (cook below 10) poisons; a dish of the snowball sunfish is served cold and never spoils.~~ Done: the puffer in round 594 (dishes below excellent may poison), the snowball in round 1257.
- ~~The pit bar's "today's catch" board: names any rare visitor's dish in stock, and diners come from further for it.~~ Done in round 1282.
- The ambushers' "shown" times and the stings' last-sting times are still static (short-lived, so harmless); fold them into PitMapMemory too if a load ever shows them misbehaving.
- ~~Egg orchard: an egg warden that is killed leaves its row of eggs unguarded, and the egg thieves strip it by morning.~~ Done in round 1279.
- ~~A grown hatchling could keep a trace of the orchard (a yolk scar) that shows in the Pit Log.~~ Done in round 1280.
- More strata: a drowned nursery of toys, a salt cathedral, or a sea upside down where the floor is a surface.
- ~~Bank's streak gift: at five in a row Bank names a creature after the colonist who brought most of them in (in the Pit Log only).~~ Done in round 1270.
- ~~A reviewer who ate a rare dish they asked for could write a column about the cesspit itself, bringing a diver-tourist or two.~~ Done in round 1475.
- ~~Upside-down sea: a diver's dropped item falls up and away into the dark, gone (or turns up on the next layer down).~~ Done in round 1283.
- ~~Upside-down sea: the boats' keels could be climbed under for shelter from the keel sharks, or have something living in them.~~ Done in round 1285.
- ~~Pit eggs from the orchard could make an orchard omelette at the bar, a dish that hatches on the plate if left too long.~~ Done in round 1419.
- ~~The choirmaster's baton (its keepsake when butchered) as a bar decoration that makes the bar's music better.~~ Done in round 1286.
- ~~A concert on the bone choir could be interrupted by killing a chorister mid-song: the choir scatters and everything hunts at once.~~ Done in round 1287.
- ~~When all 14 pieces are known, something answers: a letter, and the next dive below the unbottom finds a stratum that is not on any list (the thing whose eye is open).~~ Done in round 601 (the open eye).
- ~~The drowned library's bookshelves could give a piece too, for a diver with high intellectual who stands by one long enough.~~ Done in round 1165.
- ~~The open eye's pupil: a diver who walks into the dark middle is gone a day and comes back changed (a random trait, or a scar, or the pit-hardened marks).~~ Done in round 602 (looked into and changed, without the day away).
- ~~Killing a lid crab on the open eye makes it weep: the tearfish come up in a flood.~~ Done in round 1288.
- The music stage, from the user (round 1289 built the zone, the band, the right-click, recreation and reviews). Still to do, one a round: ~~stage instruments to build~~ (five built in round 1290; a bone xylophone from the cesspit's bones still open), ~~a voice of its own for each instrument~~ (round 1291); ~~a concertgoer diner~~ (round 1292); ~~band members paid wages; a finer stage inspect~~ (round 1293). ~~A bone xylophone from the cesspit~~ (round 1294).
- ~~Caviar service at the bar: a jar of pitch caviar beside a plate raises that plate's review by half a star (the diner is impressed), once a jar.~~ Done in round 603 (caviar on the side).
- ~~The mother's roe that has "something curled up inside": now and then a jar hatches in the freezer into a hatchling, which flops about the kitchen.~~ Done in round 603 (it hatches when not frozen).
- A hatchling from a jar of roe, kept in a tank at the bar, could grow up into anything too, slowly, and the bar's regulars bet on what.
- ~~Pitch caviar on a reviewer's plate: the drowned reviewer refuses it (it tastes of the tar they drowned in).~~ Done in round 1295.
- ~~The bottles' notes could be collected into a book for the pit bar's shelf ("Letters from the well"), a little beauty and a joy item.~~ Done in round 1296.
- ~~After enough replies, a correspondent below could ask the colony for something (a dish, a fish, a song), a quest by bottle.~~ Done in round 1297 (things, not songs).
- ~~A colonist who writes to the deep often enough could become its pen-friend: a trait-like hediff, "writes to the deep", with a mood when a reply comes.~~ Done in round 1298.
- ~~The drowned kitchen's recipe shelves: a diver who searches one finds an old recipe card, a dish the pit sushi counter can learn without Bank imagining it.~~ Done in round 607.
- ~~Whoever leaves the plates on the stoves at night could be glimpsed now and then: a pale cook in an old diving suit, who vanishes when looked at.~~ Done in round 608.
- ~~A recipe card for a dish that does not exist yet: Bank reads it and is upset, and the next imagining is free.~~ Done in round 1376.
- ~~The pale cook: on the night shift, a figure glimpsed at the far stoves that is gone when anyone walks over.~~ Done in round 608.
- ~~A dresser jar that is still sealed: open it on the surface for a pickled pit creature from a season that is not this one.~~ Done in round 609.
- ~~The pale cook's ladle, left behind once in a hundred nights: a cooking tool that makes the counter's dishes better.~~ Done in round 1299.
- ~~Following the pale cook: a diver who walks after it instead of to it is led to a door in the kitchen wall that was not there.~~ Done in round 1420.
- ~~A dresser jar that is still sealed: open it on the surface for a pickled pit creature from a season that is not this one.~~ Done in round 609.
- ~~A pickling crock at the surface: the colony's own pit catch, put up in brine in one season and opened in another, keeps the counter's out-of-season dishes going.~~ Done in round 1418.
- ~~A jar that is labelled with a creature nobody has ever seen in any season: opened, it is empty, and the next dive has it as a rare visitor.~~ Done in round 1300.
- ~~The pale cook's ladle, left behind once in a hundred nights: a cooking tool that makes the counter's dishes better.~~ Done in round 1299.
- ~~The pillars that are people: a diver who stays beside one long enough hears who it was, a diver of the old town, and the pit history learns a line from it.~~ Done in round 611.
- ~~The brine shark's bite cures: a diver it bites does not bleed, but the wound salts and they are thirsty for a day.~~ Done in round 1301.
- ~~A salt-baked dish: a pit creature packed in cathedral salt and baked whole at the counter, cracked open at the table.~~ Done in round 612.
- ~~Wil and Wenna Draye: two pillars that stand together; heard one after the other, they argue, and the colony can say which one looked back first.~~ Done in round 1302.
- ~~A diver who has heard every voice is asked, by the last one, not to look back on the way up: if their dive ends with them fleeing, a new pillar is in the cathedral next time, with their face.~~ Done in round 1402.
- ~~A salt-baked dish: a pit creature packed in cathedral salt and baked whole at the counter, cracked open at the table.~~ Done in round 612.
- ~~Salt-baking a rare visitor: the crust keeps something of it, and the diner dreams of where it came from.~~ Done in round 1303.
- ~~A reviewer who comes only for the cracking: a critic who judges a bar by its theatre, and gives a star for a dish cracked open at the table.~~ Done in round 613 (the impresario).
- ~~Wil and Wenna Draye: two pillars that stand together; heard one after the other, they argue, and the colony can say which one looked back first.~~ Done in round 1302.
- ~~The impresario's encore: after a five-star night they book the bar for a show, and a crowd of their readers comes for one evening, all wanting the same dish cracked at the table.~~ Done in round 620.
- ~~A pit creature served still glowing (a veil jelly, a firefly squid) counts as theatre too.~~ Done in round 614.
- ~~Salt-baking a rare visitor: the crust keeps something of it, and the diner dreams of where it came from.~~ Done in round 1303.
- ~~A bar lit only by its dishes: on a night with the lights off, a counter of glowing plates is a sight diners come for.~~ Done in round 615 (a lantern supper).
- ~~The light-eater: a dish of it that darkens the table instead, and the impresario's review of a plate nobody could see.~~ Done in round 616.
- ~~The impresario's encore: after a five-star night they book the bar for a show, and a crowd of their readers comes.~~ Done in round 620.
- ~~The light-eater's dish: it darkens whatever it is set near, so a lantern supper can be put out by one plate; a diner who eats it sees in the dark for a day.~~ Done in round 616.
- ~~A glowing-dish menu board: the bar's sign lights up in the colour of whatever glowing dish is stocked most.~~ Done in round 1306.
- ~~The impresario's encore: after a five-star night they book the bar for a show, and a crowd of their readers comes.~~ Done in round 620.
- ~~A night watch of light-eater-eyed divers: dives at night with the eyes are safer from the hunters, who cannot see them either.~~ Done in round 617.
- ~~A glowing-dish menu board: the bar's sign lights up in the colour of whatever glowing dish is stocked most.~~ Done in round 1306.
- ~~The impresario's encore: after a five-star night they book the bar for a show, and a crowd of their readers comes.~~ Done in round 620.
- ~~Squinting by day: a diver with the light-eater's eyes in bright surface sun works slower and is glad to go back down.~~ Done in round 1304.
- ~~A glowing-dish menu board: the bar's sign lights up in the colour of whatever glowing dish is stocked most.~~ Done in round 1306.
- ~~The impresario's encore: after a five-star night they book the bar for a show, and a crowd of their readers comes.~~ Done in round 620.
- ~~Throwing a wish: a colonist at the surface beach throws a coin in, with a wish; dives later, a diver finds that same coin on the wishing floor, and the wish comes true, or does not.~~ Done in round 619 (PitWishes).
- ~~The penny shark's stomach: butchered, it gives the coins it swallowed, and one has the colony's own wish on it.~~ Done in round 1305.
- ~~The impresario's encore: after a five-star night they book the bar for a show, and a crowd of their readers comes.~~ Done in round 620.
- ~~Coins with wishes from other colonies: a handful now and then has a wish from a faction base the colony knows, and granting it (a gift sent) raises goodwill.~~ Done in round 1308.
- ~~The penny shark's stomach rattles: a diver near one at night hears it coming before it sees them.~~ Done in round 621.
- ~~The impresario's encore: after a five-star night they book the bar for a show, and a crowd of their readers comes.~~ Done in round 620.
- ~~Curtain calls: during an encore night, each diner served a show (salt crust cracked, a live cut, a glowing plate) applauds, and the cook who made it takes a bow (a small joy and a thought).~~ Done in round 622.
- ~~Coins with wishes from other colonies: a handful has a wish from a faction base the colony knows, and granting it raises goodwill.~~ Done in round 1308.
- ~~The penny shark's stomach rattles: a diver near one at night hears it coming before it sees them.~~ Done in round 621.
- ~~Curtain calls: during an encore night, each diner served a show applauds, and the cook takes a bow.~~ Done in round 622.
- ~~A diver who stands still while a penny shark rattles past is not seen (it hunts by the sound of coins too, and the divers' pockets are full).~~ Done in round 1307.
- ~~Coins with wishes from other colonies: a handful has a wish from a faction base the colony knows, and granting it raises goodwill.~~ Done in round 1308.
- ~~A standing ovation: three curtain calls in one encore night and The Limelight prints a second review, and the bar's reputation rises again.~~ Done in round 1311.
- ~~A diver who stands still while a penny shark rattles past is not seen.~~ Done in round 1307.
- ~~Coins with wishes from other colonies: a handful has a wish from a faction base the colony knows, and granting it raises goodwill.~~ Done in round 1308.
- ~~The curator ray inspects a diver: if it stops at one long enough, the diver is given a label, and is a little famous among the aquarium's fish for the rest of the dive (they follow).~~ Done in round 624.
- ~~A diver who climbs into a dry tank (an empty one with its door open) is safe from everything until they climb out, and the fish gather to watch them sit in the chair.~~ Done in round 626 (behind the glass).
- ~~A standing ovation: three curtain calls in one encore night and The Limelight prints a second review.~~ Done in round 1311.
- ~~A diver who climbs into a dry tank (an empty one with its door open) is safe from everything until they climb out, and the fish gather to watch them sit in the chair.~~ Done in round 626 (behind the glass).
- ~~The curator's label, brought home: a little brass plaque to hang by the bar ("Diver, land-dwelling"), a decoration diners read.~~ Done in round 625.
- ~~A standing ovation: three curtain calls in one encore night and The Limelight prints a second review.~~ Done in round 1311.
- ~~A wall of labels: three curator's labels by one bar and the bar itself is labelled, in the curator's hand, and the whole room is an exhibit (diners get a thought).~~ Done in round 1309.
- ~~A diver who climbs into a dry tank (an empty one with its door open) is safe from everything until they climb out, and the fish gather to watch them sit in the chair.~~ Done in round 626 (behind the glass).
- ~~A standing ovation: three curtain calls in one encore night and The Limelight prints a second review.~~ Done in round 1311.
- ~~Killing the turnkey crab on the aquarium leaves its key: an iron key that opens one of the dry tanks, and inside, a dry room with something in it that has been waiting a long time.~~ Done in round 627.
- ~~A wall of labels: three curator's labels by one bar and the bar itself is labelled, and the room is an exhibit.~~ Done in round 1309.
- ~~A standing ovation: three curtain calls in one encore night and The Limelight prints a second review.~~ Done in round 1311.
- ~~The last exhibit misses the glass: sometimes stands very still in a doorway at noon, waiting to be fed, and colonists who see it are unsettled; a sushi bar diner who sees them, though, tips.~~ Done in round 628.
- The painted town on the back wall: a later door that opens on to the painted town itself, a small dry layer of its own, painted streets and one painted shop.
- ~~A wall of labels: three curator's labels by one bar and the bar itself is labelled.~~ Done in round 1309.
- ~~Feeding the last exhibit at noon: a colonist who brings them a meal in the doorway breaks the habit for good, and both get a good thought; the exhibit then cooks at noon instead.~~ Done in round 629.
- The painted town behind a later painted door, as a small dry layer of its own.
- ~~The curator ray seeing the last exhibit on a dive: it knows them, and they get their old label back.~~ Done in round 1310.
- ~~The noon meal the exhibit cooks is an "exhibit's lunch": eaten by someone at a door at noon, a small good thought.~~ Done in round 629.
- The painted town behind a later painted door, as a small dry layer of its own.
- ~~The curator ray seeing the last exhibit on a dive: it knows them, and the aquarium's fish all come to the glass.~~ Done in round 1310.
- ~~Ring the bell on the counter: the clerk crab comes, and a diver can report something the colony has lost (a colonist who left, an animal that ran off) and get a claim ticket; some dives later it is on the shelf.~~ Done in round 631.
- ~~The night porter takes unclaimed things: anything left on the floor of the lost property office at night is gone in the morning, and a diver who falls asleep there wakes up tagged.~~ Done in round 632.
- ~~A lost thing given to its owner's grieving friend, if the owner has died: they keep it, and the grief is softer.~~ Done in round 1312.
- ~~The night porter takes unclaimed things: anything left on the lost property office's floor at night is gone by morning, and a diver who falls asleep there wakes up tagged.~~ Done in round 632.
- ~~A dead colonist's lost thing set on their grave: their friends who visit the grave are comforted.~~ Done in round 633.
- ~~A ticket for "something not lost yet" that the colony later does lose (a colonist dies): claimed afterwards, it gives their lost thing at once, as if the shelves had known.~~ Done in round 631.
- ~~A tagged diver on the surface: the label on their ankle reads, for anybody who looks, "found on the floor after closing", and the curator ray, on the aquarium, takes them for one of its own.~~ Done in round 634.
- ~~A dead colonist's lost thing set on their grave: friends who visit the grave are comforted.~~ Done in round 633.
- ~~The unclaimed whale: a diver who stays by it for a while claims it with a ticket, and it follows the party to the hole and is gone; the colony's fishers find it at sea afterwards.~~ Done in round 636.
- ~~A tagged diver (woke up tagged) taken for an exhibit by the curator ray on the aquarium: labelled at once.~~ Done in round 634.
- ~~The unclaimed whale claimed with a ticket: it follows the party to the hole and is gone, and the colony's fishers find it at sea afterwards, friendly.~~ Done in round 636.
- ~~Lost things on graves draw the colony's dead-relatives: once a year, on the day of the dive, the grave has fresh flowers nobody put there.~~ Done in round 1327.
- ~~The unclaimed whale claimed with a "something not lost yet" ticket: it follows the party to the hole and is gone, and turns up afterwards as a friendly visitor in the crystal water of the beach.~~ Done in round 636.
- ~~A lost umbrella: an old umbrella from the shelves, worn as a hat, keeps the rain off (a small comfort outdoors in rain).~~ Done in round 1326.
- ~~The clerk crab at the sushi bar: a ticket stub in reach of the bar, and the diners' coats are checked properly (a little comfort, and a small tip).~~ Done in round 635.
- ~~A diner who leaves something behind at the bar: now and then a coat or hat is left on a seat; returned to them (the stub has the number) at their next visit, they are a regular at once.~~ Done in round 637.
- ~~The unclaimed whale claimed with a "something not lost yet" ticket: it follows the party to the hole and turns up afterwards in the crystal water of the beach.~~ Done in round 636.
- ~~A lost umbrella from the shelves, worn as a hat, keeps the rain off.~~ Done in round 1326.
- ~~Riding the whale down: with the whale claimed, a party diving from the beach can go down holding on to it, and arrives two layers deeper in one go.~~ Done in round 1320.
- ~~Diners leave things behind at the bar: a coat or hat left on a seat, returned at their next visit, and they are a regular at once.~~ Done in round 637.
- ~~A lost umbrella worn as a hat keeps the rain off.~~ Done in round 1326.
- ~~Riding the claimed whale down: a party diving from the beach can hold on to it and arrive two layers deeper.~~ Done in round 1320.
- ~~A left-behind thing never called for (its owner dead, or gone hostile) goes, in the end, to the lost property office: it turns up on the shelves with the colony's tag on it.~~ Done in round 638.
- ~~The last exhibit as a coat-check attendant: standing very still by the coats, they are the best attendant there ever was (another quarter star).~~ Done in round 638.
- ~~Riding the claimed whale down: a party diving from the beach can hold on to it and arrive two layers deeper.~~ Done in round 1320.
- ~~The lost property office's lost-and-found of the colony's own dead: a fallen colonist's weapon, lost with them on a dive, turns up on the shelves with their name on the tag.~~ Done in round 639.
- ~~A bar sign: "Lost & Found", a little brass plaque a curator's label and a ticket stub together make, raising the bar's beauty.~~ Done in round 1313.
- ~~Riding the claimed whale down: a party diving from the beach can hold on to it and arrive two layers deeper.~~ Done in round 1320.
- ~~A "Lost & Found" bar plaque made from a curator's label and a ticket stub, raising the bar's beauty.~~ Done in round 1313.
- ~~The shelves remember the fallen: a fallen colonist's weapon, handed back at the shelves, comes with a letter and a thought for their friends, like the lost thing on a grave.~~ Done in round 639.
- ~~The bath matron: while she is on the layer, nothing in the bathhouse hunts (she keeps order), and a diver who soaks in her sight is scrubbed so clean it is a mood for days.~~ Done in round 641.
- ~~Pull a plug snail out of a cold pool at night and the pool drains, into somewhere: a short way down, to the layer below, without the hole.~~ Done in round 644.
- ~~Bath salts: the soapfish's lather, scraped off and dried, a bath additive for the colony's own baths (a joy item, or a hot spring on the beach).~~ Done in round 642.
- ~~Pull a plug snail out of a cold pool at night and the pool drains, into somewhere: a short way down, to the layer below, without the hole.~~ Done in round 644.
- ~~Bath salts: the soapfish's lather, scraped off and dried, a joy item for the colony's own baths.~~ Done in round 642.
- ~~The towel ray's hug: a diver coming out of a pool with a towel ray near is wrapped and warmed (cold and wet no longer count against them for a while).~~ Done in round 643.
- ~~Pull a plug snail out of a cold pool at night and the pool drains, into somewhere: a short way down, to the layer below, without the hole.~~ Done in round 644.
- ~~The towel ray's hug: a diver coming out of a pool with a towel ray near is wrapped and warmed.~~ Done in round 643.
- ~~A bathhouse for the colony: a hot spring dug on the cesspit's beach with bath salts in it, a joy building.~~ Done in round 647.
- ~~Pull a plug snail out of a cold pool at night and the pool drains, into somewhere: a short way down, to the layer below, without the hole.~~ Done in round 644.
- ~~A hot spring for the colony: dug on the cesspit's beach, bath salts in it, a joy building that heals a little.~~ Done in round 647.
- ~~A towel ray brought home: a tame one in the bar's show tank, and every diner gets a warm hand towel before the meal (a little comfort, a little better review).~~ Done in round 1325.
- ~~A hot spring for the colony: dug on the cesspit's beach, bath salts in it, a building that heals a little and gives the bathhouse mood.~~ Done in round 647.
- ~~The pipes knock at night in a pattern: a diver who listens long enough learns it, and it is the way to a hidden boiler room with the bathhouse's furnace still lit (warmth, and a cooking fire at the bottom of the sea).~~ Done in round 645.
- ~~A towel ray brought home: a tame one at the bar hands every diner a warm towel before the meal.~~ Done in round 1325.
- ~~Whoever keeps the furnace going: at three in the morning a stoker comes, a huge old eel with a shovel-shaped head, and if a diver is there it hands them the shovel and leaves them to it (stoking: a little Construction learned, and the pools hotter next day: heal twice as fast).~~ Done in round 646.
- ~~A hot spring for the colony: dug on the cesspit's beach, bath salts in it.~~ Done in round 647.
- ~~A towel ray brought home to the bar, handing out warm towels.~~ Done in round 1325.
- ~~A hot spring for the colony: dug on the cesspit's beach, bath salts in it, a building that heals a little.~~ Done in round 647.
- ~~A towel ray brought home to the bar, handing out warm towels before the meal.~~ Done in round 1325.
- ~~The bathhouse's lost-and-found: a basket by the door of the boiler room with one odd sock in it (an odd-sock eel's sock?), and returning a sock eel to it pairs them up.~~ Done in round 1359 (the basket pairs with the launderette's odd socks).
- ~~A bath matron who climbs up the pipes and starts running the colony's hot spring, scrubbing anyone who sits in it.~~ Done in round 648.
- ~~Pour a bottle into the spring and it comes out in a pool far below in the bathhouse, for the next diver.~~ Done in round 1407.
- ~~The steam eel surfacing in the spring at night.~~ Done in round 1314.
- ~~The matron disapproving of a colonist who never bathes, and leaving a bar of soap on their bed.~~ Done in round 1328.
- ~~A bathhouse token economy: gold tokens from the drains buy a day of the matron's favour.~~ Done in round 1360.
- ~~A token slot at the bottom of the bathhouse: drop ten tokens in and the bathhouse's private pool opens.~~ Done in round 1358 (five tokens).
- ~~Traders from the deep who only take bathhouse tokens.~~ Done in round 1379.
- ~~The diva singing a duet with a diver on the stage.~~ Done in round 652.
- ~~Bouquets: creatures throwing things onto the stage after a great show (shells, pearls, a fish).~~ Done in round 651.
- ~~A theatre bar at the interval that serves the colony's sushi.~~ Done in round 1356 (the interval tray).
- ~~The understudy taking over a diver who leaves the stage mid-show.~~ Done in round 1355.
- ~~Programmes: printed sheets that tell what is on tonight, and change the creatures that come.~~ Done in round 655.
- ~~A curtain call: stay on the stage after the bow and the house calls for an encore.~~ Done in round 1348.
- ~~Reviews in a drowned newspaper the next morning on the surface.~~ Done in round 1352.
- ~~The diva's song calling the diva herself up the cesspit, to the beach, once a year.~~ Done in round 1317.
- ~~Two divers who both sang with her singing in harmony at dusk, for more.~~ Done in round 1316.
- ~~A greasepainted colonist going down to the theatre and the understudy recognising them.~~ Done in round 1353.
- ~~The understudy, applauded enough times over many dives, following a diver home.~~ Done in round 1354.
- ~~A signed napkin as an item diners keep, and come back for more.~~ The keeping half done in round 1357.
- ~~A star's fans following them from the bar to the beach.~~ Done in round 1377.
- ~~A full set of all fourteen programmes framed at home.~~ Done in round 1351.
- ~~The play on the programme deciding which creatures come to watch.~~ Done in round 1350.
- ~~The interval bell: anyone not back in their seat when it rings gets glared at by an usherfish.~~ Done in round 1347.
- ~~Selling the colony's sushi at the interval from a tray.~~ Done in round 1356.
- ~~After the gala, the curtain jellies stay in the crystal water as a permanent proscenium.~~ Done in round 1380.
- ~~A colonist joining the drowned company and going down for good.~~ Done in round 1399.
- ~~A row of footlights at home calling a curtain jelly up the cesspit to hang in front of them.~~ Done in round 658.
- ~~Ghost-light jelly shells as a lamp that only glows at night.~~ Done in round 1315.
- ~~A dead colonist's ghost staying with the drowned company, and coming up for the gala.~~ Done in round 659.
- ~~The understudy recognising a ghost and stepping aside for them.~~ Done in round 1349.
- ~~Winding the clock backwards: the layer goes back an hour (wounds reopen? fish un-caught?).~~ Done in round 667.
- ~~A pocket watch from the grandfather that stops time once at home.~~ Done in round 661.
- ~~The pendulum: stand under it at the wrong moment.~~ Done in round 665.
- ~~A stopped watch taken back down to the clockworks and set going again by the grandfather.~~ Done in round 662.
- ~~The grandfather following a diver who wound his clock three times, all the way up the cesspit, to sit on the beach.~~ Done in round 1382.
- ~~Hourglass sand poured on a crop to give it back the hour of growth a blight took.~~ Done in round 1319.
- ~~A whole hourglass built from enough sand, that turns back a raid's first hour.~~ Done: the great hourglass (round 664), and in a raid from round 1408.
- ~~Turning the hourglass during a raid: the raid's first hour unhappens for the raiders too (they forget where they were going).~~ Done in round 1408.
- ~~A colonist mesmerised too often starting to keep the clockworks' time at home, waking on the hour.~~ Done in round 1389.
- ~~A tick crab timer by a cook's stove making them work in time, a little faster.~~ Done in round 1321.
- Winding back so far that the night itself turns back into the previous evening (dusk again, the day roster returns).
- ~~A music box left playing by the cesspit hole calling the cogfish up to the beach.~~ Done in round 1318.
- ~~The observatory's telescopes showing, if you look down one, the layer below this one, and what is on it.~~ Done in round 1388.
- ~~A star chart drawn of the colony's twelve constellations, hung at home, that tells the colonists which night a comet eel crosses.~~ Done in round 1387 (the great star chart).
- ~~The astronomer letting a diver look through the biggest telescope, and seeing the colony from below.~~ Done in round 1386.
- ~~Twelve star charts hung in one room make a planetarium: the room's beauty, and a mood for anyone who sleeps under it.~~ Done in round 1322.
- ~~A colonist who has studied a chart and dives to the observatory again finds that constellation at once, and charts in two looks instead of four.~~ Done in round 1384.
- ~~The astronomer, dead: its eye, a great lens that makes a telescope at home show the weather coming.~~ Done in round 1431.
- ~~The eclipse shark blotting out the floor's lights as it passes: no charting while it is near.~~ Done in round 674.
- ~~The eclipse shark passing over the floor and putting the lights out: no charting while it is near, and the star lamps at home flicker that night.~~ Done in round 674.
- ~~A comet eel crossing the observatory once a season, a "comet" letter, and a chart of its path.~~ Done in round 676.
- ~~A comet eel crossing the observatory once a season: a "comet" letter, and a diver who sees it pass makes a wish (a random good thing at home).~~ Done in round 676.
- ~~Killing an eclipse shark mid-eclipse: every light in the floor comes on at once, brighter than ever, and the whole layer is lit for an hour.~~ Done in round 1383.
- A "constellation platter" on the bar's menu: thirteen pieces laid out in the Shark's Shadow, served only on a clear night.
- ~~The comet eel: once a season it crosses the observatory, and a diver who sees it makes a wish.~~ Done in round 676.
- ~~A colonist who wished on a comet and had it come true leaves a coin on the wishing floor in thanks next time they dive there.~~ Done in round 1385.
- ~~Moon snails waxing and waning with the real moon phase: a full-moon dive brings them out in dozens.~~ Done in round 677.
- A full-moon tide: on the observatory's full-moon nights the water rises in the layer and the shallow places flood for a while.
- ~~A moon shell on the sushi bar's counter at full moon: "moon-viewing sushi", diners lingering over their plates.~~ Done in round 1323.
- ~~Orrery crabs: twice a season their planets line up in a row, a conjunction, and every telescope in the observatory shows the floor at its brightest for an hour.~~ Done in round 1390.
- ~~Round 679, the observatory's last: a letter when all twelve constellations are charted, and the observatory's dome opening on something.~~ Done in round 679.
- ~~The drowned nursery (680): a stratum of cradles and mobiles hanging in the water, where young sea creatures are reared, and a nurse shark that minds them.~~ Done in round 680.
- ~~The observatory, revisited later: after all twelve, the dome stays open a crack, and once a season something comes down through it.~~ Done in round 1391.
- ~~Blankets from the cradles brought home: a drowned blanket on a bed, and whoever sleeps in it never has nightmares.~~ Done in round 681.
- ~~The nursemaid, alive: she rocks every cradle at once, and the whole layer sleeps.~~ Done in round 682.
- ~~A rattle from a rattle crab's shell: a baby at home given one stops crying at once.~~ Done in round 686.
- ~~The bogey shark, dead: its teeth under a child's pillow, and the child is never afraid of the dark again.~~ Done in round 1324.
- ~~The nursemaid, dead: her whiskers, which make a brush that soothes any animal at home it is used on.~~ Done in round 683.
- ~~A rocking horse in the nursery that a diver can ride: it rocks them a little way across the floor and back.~~ Done in round 1329.
- ~~The bogey shark, dead: its teeth under a pillow, and the sleeper is never afraid of the dark (no dark-room mood penalty).~~ Done in round 1324.
- ~~A rocking horse in the nursery that a diver can ride a little way across the floor.~~ Done in round 1329.
- ~~The bogey shark, dead: its teeth under a pillow, and the sleeper is never afraid of the dark.~~ Done in round 1324.
- ~~Rattle crab shells as rattles: a baby at home given one is happy all day.~~ Done in round 686.
- ~~Rattle crab shells as rattles: a baby at home given one is happy all day; shaken at a bogey shark, it scares it off.~~ Done in round 686.
- ~~A rocking horse in the nursery that a diver can ride a little way across the floor and back.~~ Done in round 1329.
- ~~A rocking horse in the nursery: a diver who climbs on rocks a little way across the floor and back, and every cradle in the room rocks with it.~~ Done in round 1329.
- ~~Mobile jellies drifting home in a bucket: one hung over a bed turns all night, and the sleeper wakes rested early.~~ Done in round 1330.
- ~~Cradle fry: rocked to sleep in a cradle by day, a cloud of them settles in it, and a diver can lift the cradle's whole sleeping catch out at once.~~ Done in round 688.
- ~~A rocking horse in the nursery: a diver who climbs on rocks every cradle in the room with it.~~ Done in round 1329.
- ~~Round 689, the nursery's last: every cradle rocked in one dive, and the nursery's ceiling of painted ducks and boats comes alive and sails away.~~ Done in round 689.
- ~~A rocking horse in the nursery: a diver who climbs on rocks every cradle in the room with it.~~ Done in round 1329.
- ~~The sea's post office (690): pigeonholes to the ceiling, letters to the drowned in bottles, a postmaster crab, and answers that come back.~~ Done in round 690.
- ~~Rocking horse: a diver who climbs on rocks every cradle in the room at once (perhaps when the nursery is revisited).~~ Done in round 1329.
- ~~Writing back: a colonist at home writes a letter to one of the colony's own dead, and a diver posts it in the sea's post office; dives later, an answer.~~ Done in round 691.
- ~~The postmaster, alive: he hands each diver who comes to his counter a letter addressed to them.~~ Done in round 692.
- ~~The postmaster, alive: he hands each diver who comes near him a letter addressed to them, from someone at home.~~ Done in round 692.
- ~~Parcels: the scales on the counter weigh what a diver sets on them, and the post office sends it home, postage paid in stamps.~~ Done in round 1335.
- ~~The postmaster, dead: his satchel, which carries anything put in it home from the cesspit without the diver having to.~~ Done in round 693 (the post box).
- ~~The dead-letter shark, dead: in its stomach, letters that were never delivered, one of them addressed to the colony.~~ Done in round 694.
- ~~The dead-letter shark, dead: in its stomach, letters never delivered, one of them, sometimes, addressed to a colonist by name.~~ Done in round 694.
- ~~The scales on the post office counter: a diver who weighs something on them learns what it is worth.~~ Done in round 1375.
- ~~The scales on the post office counter: a diver who sets something on them learns what it would fetch, and the stampfish stick a price on it.~~ Done in round 1375.
- ~~A full mailbag: once a colony has sorted twenty letters, the post office's counter grille opens, and there is a back room.~~ Done in round 697.
- ~~A full mailbag: once twenty letters have been sorted out of the pigeonholes, the counter's brass grille opens on a back room of parcels.~~ Done in round 697.
- ~~The scales on the counter: whatever a diver sets on them, the stampfish stick a price on.~~ Done in round 1375.
- ~~A fortune that comes true: "the next fish is a big one" boosts the next catch's size, "mind the stairs" gives a stumble on the next layer change.~~ Done in round 1331 (sleep like a stone, mind the stairs).
- ~~The inkwell snail's trail left as a readable floor stain (a "the sea's handwriting" filth) that other divers can read for a smaller thought.~~ Done in round 1332.
- ~~A wax seal item from the eel, stamped with the colony's mark, that makes the next letter from home arrive with a gift.~~ Done in round 696 (express seals).
- ~~A dead-letter office: letters whose answers never come pile up in a locked room the postmaster has the key to.~~ Done in round 1336.
- ~~The back room itself as a place: a door behind the racks that opens after the first mailbag, with a sorting table and a dead-letter shelf.~~ Done in round 697.
- ~~Parcels addressed to someone: a parcel for a colonist with the same name as one of the colony's, which they get a strange thought about.~~ Done in round 1334.
- ~~Mailbags sold to a trader for more than the contents, because collectors want them sealed.~~ Done in round 1365.
- ~~A franking crab that follows a diver carrying a mailbag and stamps it, raising its value.~~ Done in round 1333.
- ~~The full album (round 699): all twelve stamps make the album itself an item, a framed sheet for a wall that the sushi bar's diners admire.~~ Done in round 699 (the framed stamp album).
- ~~The misprinted Shark's Shadow sells for ten times the others to the right trader.~~ Done in round 1364 (to any trader).
- ~~A stamp stuck on the colony's own letter before posting gets it there faster, or gets an answer from someone further away.~~ Done in round 1368 (the bottle notes).
- ~~Franking crabs that follow a diver carrying stamps and cancel them, halving their value, a nuisance creature.~~ Done in round 1363.
- ~~A second album of misprints: the Shark's Shadow is only the first; rarer upside-down and colour-error versions of each stamp from stampfish caught at night.~~ Done in round 1401.
- ~~A philatelist visitor who comes to see the framed album and offers a fortune for it.~~ Done in round 1367.
- ~~The framed album's stamps slowly fade unless kept out of the light, a room condition to manage.~~ Done in round 1366.
- ~~Hoopla: a diver at a stall throws rings for a prize off the shelf; a goldfish in a bag that lives in a bowl at home.~~ Done in round 701.
- ~~The calliope whale alive makes every carousel horse rideable at night too, and its breath plays a tune that lifts everyone on the layer.~~ Done in round 703 (the calliope iguana).
- ~~The ghost-train eel makes a diver jump (a small fright), but a diver who rides the ghost train (follows it) gets a thrill thought.~~ Done in round 705.
- ~~The big wheel: a feature that, ridden to the top, shows the whole layer (reveals the fog).~~ Done in round 1395.
- ~~Candyfloss jelly at the sushi bar as a dessert plate that dissolves.~~ Done in round 702 (candyfloss coral for afters).
- ~~The hall of mirrors: mirror carp at night show a diver a stranger instead of themselves.~~ Done in round 705.
- ~~The goldfish grows: after thirty days in a room it has outgrown its bag, and a colonist builds it a bowl (a building) that gives a room a small lift.~~ Done in round 706.
- ~~A goldfish left in a bag in the cold or heat dies, and someone is sad about it ("the fairground goldfish died").~~ Done in round 1338.
- Other stalls: a coconut shy with barnacle coconuts, a test-your-strength bell rung by a strong diver for a prize.
- ~~The barker shark comes for a diver who has won something, as if they owed it.~~ Done in round 1343.
- ~~A candyfloss machine at home: a building that spins candyfloss jelly into a sweet meal colonists love, a joy food.~~ Done in round 1405.
- ~~Toffee apples: hoopla crab claws dipped in something from the drowned kitchen.~~ Done in round 1406 (the hoopla crab is a penguin now, so berries instead of claws).
- ~~A fairground night at home: with the carousel horse brought up and candyfloss and goldfish all near the bar, the bar holds a fair night, everyone gets a party thought.~~ Done in round 1371.
- ~~The calliope whale dead: its blowhole, cleaned, is a pipe that plays one note forever, a set of them a steam organ at home.~~ Done in round 704.
- ~~A diver who rides while the whale plays a whole tune gets a special thought, "rode the carousel to a whole tune".~~ Done in round 1340.
- ~~The tune lingers: colonists hum it for a day afterwards (a social thought between those who heard it).~~ Done in round 1340.
- ~~The steam organ and the carousel horse together at home: bring up a galloper (minified) and it turns while the organ plays, and can be ridden.~~ Done in round 709 (the horse turns beside a playing organ).
- ~~A dance in the evening: two colonists near the organ dance (a social thought between them).~~ Done in round 1341.
- ~~The organ wakes sleepers nearby if built too close to the bedrooms (a sleep penalty: build it with care).~~ Done in round 1361.
- ~~The someone in the mirror is one of the colony's dead, named, if there are any: and seeing them is not only sad.~~ Done in round 1344.
- ~~A mirror carp's scales, polished, make a hand mirror at home; colonists check themselves in it (a vanity thought for the ones who care).~~ Done in round 1345.
- ~~The ghost train has a car: a feature at night that a diver can sit in and be carried round the layer.~~ Done in round 1432 (the ride itself carries them; no car feature).
- ~~The goldfish dies one day, years on, and whoever won it is sad, and the colony holds a little funeral.~~ Done in round 1339.
- ~~A colonist who sees the goldfish bowl first thing each morning gets "said good morning to Big Steve".~~ Done in round 1337.
- ~~Two goldfish bowls in one room: they swim to the near side of their bowls to look at each other.~~ Done in round 1337.
- ~~A diver who bumps back: a diver with high melee and a dodgem ray have a proper go, a bumping contest, and the loser is knocked down laughing.~~ Done in round 1346.
- Dodgem ray leather at home: red and chrome-spotted, makes a jacket that looks like a fairground car.
- ~~At the sushi bar, a dodgem ray plate that slides about the table (a joke dish).~~ Done in round 1429 (the ray is a porcupinefish now).
- ~~A prize booth at home: a building where tickets are cashed in, with a top shelf that shows the big prize (a carousel horse, at 100 tickets).~~ Done in round 1430 (no booth: the hundredth ticket cashed in wins it).
- ~~Tickets as a currency with the drowned company's actors (theatre stratum) or the post office: postage paid in fair tickets.~~ The post office half done in round 1397.
- ~~A ticket with a lucky number: one in fifty is golden and wins the top prize at once.~~ Done in round 1362.
- ~~The view from the top of the big wheel shows the whole layer: a diver who rode it knows where the rare visitor is on later fairground dives.~~ Done in round 1395.
- ~~A second carousel horse for each time the whole fair is done again, until the colony has a carousel of its own.~~ Done in round 1396.
- ~~The fairground closes for winter: in the coldest season the lights are out and the horses still, and only the ghost train runs.~~ Done in round 1342.
- ~~The keeper's round: a keeper wrasse followed by day leads a diver to the one cage that has something worth having (a menagerie keepsake).~~ Done in round 715.
- ~~The escapologist octopus at night opens cages for you, and shuts divers in them as a joke.~~ Opening done in round 714; the joke in round 1394.
- ~~Old jumbo alive lies down in front of the biggest cage; opening that cage for it lets it in, and it leaves something behind.~~ Done in round 1393.
- ~~A painted board brought home, THE MERMAID (GENUINE), as a sign for the sushi bar.~~ Already done in round 711.
- ~~Peanut crabs at the sushi bar as bar snacks, salted.~~ Already done in round 717.
- ~~Every board at the bar at once: eight different boards near the bar make it a sideshow, and the bar gets a rush of curious diners.~~ Done in round 1372 (the review, not extra diners).
- ~~THE MERMAID (GENUINE): a one-in-a-hundred cage that really does have a mermaid in it, who says nothing and goes.~~ Done in round 718.
- ~~Boards as currency with the drowned company (the theatre): they buy them for scenery.~~ Done in round 1398.
- ~~Old jumbo let into the biggest cage: opening it while he's there, he goes in and lies down, content, and leaves something at the door for whoever opened it.~~ Done in round 1393.
- ~~Old jumbo dead: his whiskers, a broom for the sushi bar that sweeps sawdust nobody can see.~~ Done in rounds 713 and 1411.
- ~~Patting him on three separate dives makes him follow that diver about the layer.~~ Done in round 1410.
- ~~The broom by the sushi bar keeps the bar's room spotless on its own every morning (a bar hook: a clean room counts for more).~~ Done in round 1411.
- ~~The broom swept on the drowned menagerie's floor turns up dropped peanuts and a lost ticket from the fairground.~~ Done in round 1374.
- ~~A colonist who uses the broom every day for a week takes to talking to it, and calls it Jumbo.~~ Done in round 1373.
- ~~The escapologist shuts a diver in a cage for a joke: they have to work the lock from inside, which takes twice as long.~~ Done in round 1394.
- ~~Bars eels laid along a cage at home make it look barred: a prisoner's cell with eel bars nobody can saw.~~ Done in round 1459.
- ~~An escapologist's ink, which when spilled lets a colonist slip out of a restraint once.~~ Done in round 1460.
- ~~The key tagged THE MAN-EATER: using it on the man-eater's own cage while the tiger shark is out shuts it back in.~~ Done in round 1404.
- The keeper's keys at home open any locked door at once in an emergency (a lockpick for prison breaks, or to rescue someone).
- ~~A keeper's ledger in the keys' cage: what was in each cage, which tells the colony which boards were lies.~~ Done in round 1409.
- ~~Feed the man-eater at seven on three dives running and it stops hunting that diver for good: it follows them like a dog.~~ Done in round 1403.
- ~~A feeding bucket from the keeper's cage that holds meat for the man-eater and makes feeding work from further away.~~ Done in round 1421.
- ~~Peanut crabs thrown to old jumbo, as the bags on the floor once were meant for.~~ Done in round 717.
- ~~Jumbo fed peanuts on three dives follows the diver who threw them, and lies down by them when they rest.~~ Done in round 1424.
- ~~A peanut-crab vendor's tray found in a cage: carried, peanut crabs in the pack never spoil.~~ Done in round 1422.
- ~~The menagerie's finale (719): every cage opened in one dive, and the menagerie's last parade goes round the ring.~~ Done in round 719.
- ~~The mermaid seen again: a diver who carries her scale back to the menagerie meets her by the cage at night, and she takes it back, and gives something else.~~ Done in round 1423.
- The mermaid's scale set in a ring at the jeweller's: a colonist wearing it can breathe a little longer under the water.
- ~~A new board in the boards list each time the colony finds a true one: THE MERMAID (GENUINE, REALLY).~~ Done in round 1426.
- ~~The drum beaten at the menagerie itself calls everything that was let out back to the ring for one more go round.~~ Done in round 1425.
- ~~A parade at home: the drum and the steam organ and the carousel horse together make a parade day, a colony party.~~ Done in round 1427.
- ~~The menagerie comes back after a year with new boards and new things in the cages.~~ Done in round 1428.
- Round 720 ideas for the drowned railway station (721-729): a ticket office where a diver buys a ticket with silver, which keeps the guard shark off them, and the ticket comes home as a keepsake; the porter crab carries a diver's dropped thing to the lost luggage office; the tea room's shutters go up for a cup of drowned tea (a sushi bar hook, the station buffet's stale bun); the stopped clock can be wound to a quarter past, and then the train is early; a diver who steps on to the train when the doors open goes for a ride and comes back three hours later with something from a place nobody has heard of; the signal ray turned to green makes the train stop longer; the night mail, killed, gives a mailbag of drowned post that ties back to the post office; the guard shark's whistle, a keepsake that a colonist blows to call everyone to dinner; trainspotting, a notebook filling with engine numbers, and the last number finishes the stratum.
- Round 721 ideas: a season ticket, a gold-edged card that the guard shark never punches, won from the night mail; the porter crab will carry a diver's heaviest catch to the edge of the layer for a tip; a fare dodger, a diver who runs at the guard shark with an old fair ticket instead, which works once and earns a thought; a lost-luggage office where things the colony lost on earlier dives turn up in a trunk; the station cat, a drowned tabby that rides the train.
- Round 722 ideas: the station buffet's stale bun as a real food that never goes off, because it already has; the tea urn's leaves read by a diver for a fortune, tying back to the post office's inkwells; the stopped clock over the platforms, wound by a diver to a quarter past, after which the train comes an hour early and the tea room opens late; a coal eel that, fed to the bar's stove, keeps it lit all night.
- Round 723 ideas: the season ticket also lets its holder on to the train when its doors open (a ride, three hours gone, and back with something from a place nobody has heard of); a guard shark that has been shown the season ticket three dives running follows its holder about like an escort; the night mail alive, met on the platform at night, opens a hatch and a letter slides out for the diver, addressed to them.
- Round 724 ideas: a shelf of snow globes from every place on the list (eight) at home as a collection, with something for the full set; a rider who falls asleep on the train misses their stop and comes back a day later, rested, with two globes; the sleeping man with his hat over his face in the corner of the carriage, met again on a later ride, who wakes once and says something; a diver who rides with a pet carried in their arms. (Round 1434: the shelf of eight globes is built, with a ninth for the full set.)
- Round 725 ideas: ever-coal fed into a home stove or campfire keeps it lit with no fuel; three ever-coals in one room and it is as warm as a waiting room, with a "cosy as a station waiting room" thought; the tail-lamp snail's red shell as a lamp that warns: it glows brighter when raiders are on the map. (Round 1433: the tail lamp that warns is built.)
- Round 726 ideas: a signal ray left at green and a second ray turned too makes two trains in one dive, the second one the night mail; signal rays brought home as a living signal by a door, green when the door is safe and red when raiders are near; the whistle fish blown at the right moment makes the train wait an extra hour on the platform with its doors open. (Round 1456: the whistle fish holding the train is built.) (Round 1458: the second signal and the night mail are built.)
- Round 727 ideas: a name and address on a trunk's label, and returning it to the post office for a reward; a trunk that, opened, has a drowned cat in it, alive and cross, the station cat; the luggage heap at the siding grows each dive and one day there's a trunk with the colony's own name on it. (Round 1457: the trunk's label and returning it to the post office is built.)
- Round 728 ideas: the station cat sits by the ever-coal if there is one; the cat knows when the train will come and goes to wait by the colony's front door at that hour on dive days; the cat fights rats the way station cats did, with a little bonus against vermin animals; the cat's name read off a board in the station a later dive, PLATFORM 9 CAT, ON TIME. (Round 1435: the cat by the ever-coal and the cat against rats are built.) (Round 1482: the cat at the front door and the PLATFORM 9 board are built.)
- Round 729 ideas: the unnamed circle at the end of the line on the map, which one day has a name, and that name is the colony's; the map near the sushi bar lets diners plan trips (a review hook); the line map unlocks a "ninth station" on a later dive, a lone platform with one bench in the dark, where the man with his hat over his face is waiting. (Round 1436: the named circle and the map by the sushi bar are built.)
- Round 730 ideas for the drowned lighthouse (731-739): the lamp's lens, a lens jelly brought home and kept, that throws rainbows on a room's walls (beauty); the foghorn cod's low note at home as an alarm when raiders come; the wrecker angler's false light, a keepsake lamp that draws animals in; the keeper's logbook at the bottom of a stair, entries in the keeper's hand, one per dive, and the last page is today; the lightkeeper alive at dusk, who leads a diver up (down) to trim the wick, and the lamp burns brighter all dive; a fog that comes in on the layer, and the foghorn cods' lowing is the only way to tell where the stairs are; the lighthouse at home, a little lamp built by the cesspit that keeps divers from being lost.
- Round 731 ideas: the log's remarks react to the colony (a raid at home that day, "Saw fires on the shore"); after fifty entries the keeper writes a page to the colony by name; a page torn out, found on a later dive at the bottom of a different stair, with something about the lightkeeper on it; the log read aloud at the sushi bar as a review hook, the diners hushed. (Round 1437: fires on the shore and the log read aloud at the bar are built.)
- Round 732 ideas: twelve pieces of lens glass put together at home make the whole lens, a great glass building that lights a whole room in rainbows; lens glass held up to the sun on a dive day starts a fire, carefully, in a campfire with no fuel needed for the first light; a lens jelly kept alive in the aquarium lights the tank. (Round 1454: lens glass lighting a fire from the sun is built.)
- Round 733 ideas: a false light set at the edge of the colony at night draws wild animals to it, a hunter's bait; the false light and the lens glass together, the lure behind the lens, make a little lighthouse lamp at home that throws a beam round the colony at night and keeps raiders from sneaking; a diver lured by the false light without having seen the lamp walks a few steps toward it before they shake it off. (Round 1442: the false light as a hunter's bait is built.)
- Round 734 ideas: the lightkeeper butchered gives the keeper's scissors, and with them at home a colonist can trim any lamp for a brighter light; a diver who has trimmed the wick three dives running is made assistant keeper, a title that shows in their name; the lightkeeper killed, and the keeper's log has no entry for the next dive, and then entries in a different, shakier hand. (Round 1440: the assistant keeper is built, as a standing in the log rather than a name change.)
- Round 735 ideas: a foghorn cod brought home alive in the aquarium lows when raiders are coming, a few hours early; a diver lost in the fog who wanders out of it somewhere else on the layer, with a mood; the lamp's beam in fog, a great white bar going round through it, that dazzles twice as long; fog-bottled, a jar of the lighthouse's fog that, opened at home, hides the colony from a raid for an hour. (Round 1439: lost in the fog and the bottled fog are built.)
- Round 736 ideas: two lighthouse lamps at opposite ends of the colony, and the beams cross, and anything caught where they cross is dazzled twice as long; a lighthouse lamp by the sea's edge brings a lost trader ship in on a foggy night; the home lamp needs its wick trimmed once a season by a colonist who has trimmed the real one. (Round 1441: the home lamp's wick, trimmed by one who trimmed the real one, is built, as a bonus rather than a chore.) (Round 1481: the crossing beams and the lost trader ship are built.)
- Round 737 ideas: wick-lights set in a row at home along a path light it for colonists at night with a small "lit path" mood; five wick-lights at a dining table make a candlelit dinner (a sushi bar or meal mood); a wick octopus kept in the aquarium goes round lighting the other tanks. (Round 1438: the candlelit dinner is built, and wick-lights glow at home.) (Round 1453: the lit path is built.)
- Round 738 ideas: at a round number of steps (150, 200) something new is at the bottom, a second lamp room below the first; a colonist who counts and gets a different number from the keeper's log, and the log corrects itself; the steps counted at home, a stair built down into the cesspit that is one step longer every season. (Round 1455: the miscount the log corrects is built.)
- Round 739 ideas: the telescope used by a colonist at night shows something out to sea, a ship, a storm, a whale, a day early (a forecast); after the keeper is relieved, the next dive to the lighthouse has a new keeper in the log, writing in a colonist's hand; the drowned lido at 740: a diving board over nothing, a tiled pool of clearer water inside the sea, and a lifeguard's chair with something in it. (Round 1443: the log in a colonist's hand after the relief is built.)
- Round 740 ideas for the drowned lido (741-749): the lifeguard alive, who blows a whistle and every hunter on the layer leaves the pool alone; the café on the terrace, opening at eleven, ices; the drain shark coming out of the deep end at closing time (a bell at 18:00), so the pools empty; a bathing hut that changes a diver's clothes into a striped costume (cosmetic) and keeps their pack dry; a deckchair brought home, a comfortable seat with a seaside mood; a gala, every board dived off in one dive, the finale.
- Round 741 ideas: the whistle blown at home calls every colonist out of the water (out of a swimming area, if Open Seas has one) at once; the lifeguard's chair as a feature, and a diver who sits in it watches the whole pool and sees what's coming (hunters marked); a drowning diver at the lido pulled out by the lifeguard, alive, once. (Round 1447: the whistle at home is built.) (Round 1448: the drowning diver pulled out is built.) (Round 1449: the lifeguard's chair as a feature is built; all three are done.)
- Round 742 ideas: four deckchairs in a row facing the sea (or the cesspit) make a seafront, a joy spot; a deckchair that collapses on whoever sits in it now and then (a funny bad moment, and the chair is fine); a striped windbreak from the lido as a wall-like building that keeps the wind off a sitting area. (Round 1444: the seafront and the deckchair that folds are built.) (Round 1485: the striped windbreak is built.)
- Round 743 ideas: opening time at eight, the turnstile eels let divers through a turnstile in a click and the first in gets a "first in the pool" mood; a diver who leaves before the bell gets an "out before closing" small mood; after closing, the pools' air goes stale and stops refilling breath until morning. (Round 1445: first in the pool is built.) (Round 1446: the stale air after closing is built.) (Round 1452: out before closing is built; the turnstile opening was already in round 746, so all three are done.)
- Round 744 ideas: a freezer from the café brought home that keeps food frozen with no power, very slowly melting; an ice-cream van that comes to the colony once a season playing its tune (a trader with only ices and pit things); the café's menu board, chalked, with a special that changes each dive, and a diver who orders it gets something odd. (Round 1450: the café's menu special is built.) (Round 1451: the café freezer is built.)
- ~~Turnstile eels that count divers through and refuse a second turn without a ticket from the station~~ Done in round 746.
- ~~A lost-property box at the lido with one thing from every earlier stratum in it~~ Done in round 748 (the drain snakehead holds it).
- ~~A diving gala as the lido finale: every board dived off in one dive, judges' cards held up by costume mullets~~ Done in round 749.
- ~~A wave machine switched on at three in the afternoon that pushes every creature in the pools one way~~ Done in round 747.
- ~~Verrucas as a joke hediff from the changing rooms, cured only by a chlorine ray~~ Done in round 1462.
- ~~A ticket machine eel that prints platform tickets if fed silver, so the station and the lido feed each other~~ Done in round 1465 (the turnstile caecilian prints them).
- ~~The coin box as a keepsake: a rusted turnstile box that slowly fills with silver at home~~ Done in round 1463.
- Changing-hut hermit crabs living in the striped huts, swapping their shells for a diver's hat
- ~~A high-diving championship scoreboard that remembers each colonist's best dive across all dives~~ Done in round 1464.
- A lilo crab that a diver can float on across a pool of air, drifting with the waves
- ~~Changing huts that swap a diver's outfit for a striped bathing costume (and back at the surface)~~ Done in round 1486.
- ~~A lost-property box in the attendant's hut holding one thing from every earlier stratum~~ Done in round 748 (the drain snakehead holds it).
- ~~The diving gala finale: judges' cards held up by costume mullets, scored for every board dived off~~ Done in round 749.
- A lost-property clerk crab that swaps any keepsake handed in for a different one from the lost-property list
- Odd socks as a joke item, always one, never a pair, that can be stitched together at a tailoring bench into a pair
- ~~The diving gala: a diver who dives off every board in one dive is scored by mullets holding up cards, and the colony gets a gala cup~~ Done in round 749.
- ~~The gala cup on display at home makes deckchairs in the same room give a better mood~~ Done in round 1461.
- ~~A second gala at sixteen dives with a gold cup and a rival team of seals~~ Done in round 1466.
- For the department store: a lift operator anglerfish who calls out each floor, and floors that are not the floors it says
- ~~For the department store: a bargain basement below the bargain basement, and one below that, each cheaper and stranger~~ Done in round 757.
- ~~The lift: a brass-gated lift that the lift-operator angler runs at night, which takes a diver UP a floor, the only way up in the store~~ Done in round 751.
- The grotto seal alive: a diver who sits in its grotto is asked what they want and gets a present from the toy floor (a random item, wrapped)
- Mannequin crabs that copy a diver's pose, and a diver who stands still beside one long enough is mistaken for a mannequin by hunters
- The floorwalker shark's "can I help you?": it follows a diver without attacking unless they pick something up
- Things for sale on the deep floors, paid for in silver at a till that rings itself up
- The lift stuck between floors now and then: a diver and the angler trapped for an hour, and they become friends (the angler follows them for the rest of the dive)
- Lift music: while a diver is in the store at night a faint tune plays and calms the floorwalker shark for a while
- A roof garden feature with potted kelp and a sundial that tells the time of the surface, not the sea
- A naughty-and-nice list kept by the grotto seal across dives, readable at home, that changes as colonists do good and bad things
- Elf crabs: small green crabs that wrap anything a diver drops on the toy floor
- Paper snow from the grotto drifting as a weather on the layer, slowing everything and muffling sound
- A changing-room cubicle feature: a diver who goes in comes out in different clothes from the store's rails
- The floorwalker shark following a diver who picks something up from a counter, and only that diver
- A window-dresser octopus that rearranges whatever a diver leaves on the floor into a display, which then sells for more
- ~~The floors below the bargain basement having stranger bins each floor down: odd gloves, then lids without jars, then returns brought back by the sea~~ Done in round 757.
- ~~A closing-down sale on the last round of the store: everything on every floor free, for one dive~~ Done in round 759.
- ~~A loyalty card stamped every ride, full at ten, swapped for a store gift at the top~~ Done in round 1473.
- A diver wearing the badge being asked for help by the price-tag squids and hatbox snails, and finding things for them (small finds)
- After the grotto seal is killed, the grotto stays empty for a season and the presents stop
- A "staff room" behind a door in the store where badge-carriers can rest and recover air
- A milliner's octopus on the hat floor that trims a hat a diver is wearing, raising its quality one step
- A hat stand at home that holds every cesspit hat the colony finds and is beautiful by how many
- ~~Hatbox snails stacking themselves into towers by day, and a diver who climbs one sees the whole store floor~~ Done in round 1474.
- ~~The store's finale: a closing-down sale, the last dive where every floor's bin is full, and the store's great clock stops~~ Done in round 759.
- A customer-complaints desk on the deep floors where a diver can hand in a bad item for a random better one
- Escalator eels that sometimes run a diver up instead of down, the only time it happens
- A tannoy announcement at other hours calling a colonist's name to the customer service desk, where something waits for them
- The lift music as a record at home, played on a gramophone, that calms animals in the room
- ~~Closing-down sale finale: the store's lights all come on at once, the last dive, everything free, and the grotto seal waves from the window~~ Done in round 759.
- ~~The till ringing up a specific number once a season that matches a colonist's age, and that colonist has a lucky day~~ Done in round 1467.
- For the planetarium: a projector octopus whose ink paints constellations on the dome, and naming a constellation after a colonist
- ~~For the planetarium: tip-up seats that tip a diver back to look up, and they doze off and dream the sky~~ Done in round 762.
- ~~The usher crab showing a diver to a tip-up seat, where they tip back and doze and dream the sky, waking rested~~ Done in round 762.
- ~~Wishing on a meteor eel as it shoots across: a diver who sees one makes a wish (a small random good thing at home)~~ Done in round 761.
- A star chart of the sky that never was, drawn at home from the constellations seen, a wall hanging that grows more beautiful with each one
- ~~The crater whale alive: while it hangs under the dome, the layer is lit as if by a full moon, and the blackout shark will not come~~ Done in round 764.
- A wish book at home where every wish made in the cesspit is written down, and some of them, months later, come true
- ~~A meteor shower night: once a season the planetarium fills with meteor eels and every diver gets a wish~~ Done in round 1477.
- The projector octopus inking a new constellation on the dome if a diver stands with it long enough, named after that diver
- ~~A diver who naps in the tip-up seat dreams one constellation they have not seen, and it counts as seen~~ Done in round 1471.
- ~~Planetarium shows at set hours: a voice narrates the sky that never was, and every diver seated hears a story~~ Done in round 766.
- ~~The orrery fish circling a diver instead of the projector if the diver stands still, making them the sun for a while~~ Done in round 768.
- ~~Spinning the globe at home: a colonist who spins it and stops it with a finger gets a small fortune for the day from the constellation under it~~ Done in round 1478.
- ~~The finale at all 24 seen: the projector shows a 25th constellation, new, in the shape of one of the colonists, and the dome names it~~ Done in round 769.
- ~~The crater whale alive giving the layer moonlight, and the blackout shark staying away while it hangs there~~ Done in round 764.
- ~~The crater whale butchered leaving a piece of the moon, a pale stone that glows softly at home and makes night work easier nearby~~ Done in round 765.
- Tides: while the crater whale is up, the cesspit's water moves, and everything not tied down drifts one way across the layer
- Moon phases: the crater whale shows a different amount of its face each dive, and a full moon brings something out
- The piece of the moon pulling at water: set beside a well or a fishing spot at home, it brings a "tide" that improves fishing nearby
- ~~Moonlit gardens: plants within its light at night keep growing as if it were day~~ Done in round 1468.
- ~~The projector octopus, butchered, leaving a projector lens that throws the sky that never was onto a ceiling at home~~ Done in round 767.
- ~~A matinee at two in the afternoon for the day creatures: the usher crabs fill the seats and a diver who sits among them is applauded~~ Done in round 1470.
- ~~The voice getting a constellation wrong now and then, and a diver who has seen the real one correcting it (it says thank you)~~ Done in round 1469.
- ~~The finale: the last show, the 25th constellation, drawn in the shape of the colonist who has looked up most~~ Done in round 769.
- A colonist who sleeps under the lens enough nights learns a constellation in their dreams, and it counts as seen
- Children (or the youngest colonist) sleeping better under it, a cure for night terrors
- Several lenses in one room joining their skies into one constellation of the real sky, the colony's own
- Two divers standing still with orrery fish round both becoming a double star, and the fish going round both in figure eights
- The finale: when all 24 constellations have been seen the projector shows a 25th, new, in the shape of the colonist who looked up most, and the dome names it after them
- For the ballroom: a dance card item that fills with the names of the creatures a diver has danced with, and a waltzing ray that will only dance with a diver who has a card
- For the ballroom: chandeliers that fall at midnight, one a dive, and a diver under one has to be quick
- For the ballroom: a band of fish whose tune changes with the season, and the hunters only hunt during the fast numbers
- For the ballroom: the cutting-in shark cuts in on two divers who are dancing and carries one off to the far side of the floor
- For the ballroom: asking the wallflower whale to dance, and what it gives a diver who does
- For the ballroom: masquerade masks from masquerade cuttles, and a masked diver is not known to the hunters
- For the ballroom: the last waltz, when all sixteen dances are on the card
- For the ballroom: a gilt mirror that shows a diver dancing with someone who is not there, and who it is
- ~~For the ballroom: little gold chairs along the wall; a diver who sits out three dances is a wallflower, and the wallflower whale comes to sit beside them~~ Done in round 1479.
- ~~For the ballroom: find the band; it is behind the last mirror, and a diver who finds it can ask for a number~~ Done in round 1480.
- For the ballroom: a conductor's baton from the band, and a colony band at home that plays a slow number for a raid
- For the ballroom: a masked ball at home; colonists holding masks at a party have a better time
- For the ballroom: the unmasking at midnight, when every masquerade cuttle shows what is under its bands
- For the ballroom: a chandelier at home from forty cut-glass drops, that fills its room with little rainbows (beauty, and a mood for anyone who eats under it)
- For the ballroom: lure the cutting-in shark under the midnight chandelier
- For the ballroom: a ball at home, under the drowned chandelier, when the colony has danced eight dances in the ballroom
- For the ballroom: the wallflower whale, once asked, comes back more often, and one day it asks a diver
- For the ballroom: a stranger seen in the mirror turns up later as a wanderer who joins, and knows the diver's name
- For the ballroom: break a gilt mirror (seven bad dives) or carry one home (it shows the room fuller than it is)
- For the ballroom: sequin fish served at a dinner dance scatter sequins on the plates (beauty for the dining room)
- For the launderette: a spin cycle that sends every diver on the floor round the room once an hour, and a lost sock keepsake that pairs with another from a different dive
- For the launderette: a dryer that is warm all night, and something curled up in it that should not be woken
- For the launderette: wash a diver's clothes in a drowned machine and they come out better quality, or come out someone else's
- For the school: a blackboard that sets the colony a question each dive, and a right answer brings a gold star
- For the launderette: a sock drawer at home that shows every pair the colony has found, and is warm to put on in winter
- For the launderette: the tumble shark tumbles a caught diver round the room instead of biting, dizzy and sick, and drops them somewhere else
- For the launderette: change for the machines: a diver who feeds one a silver coin gets a wash, and their gear comes out cleaner
- For the launderette: tiptoe past the dryer seal and take a warm towel from under it, a towel that dries a wet diver at once at home
- For the launderette: a hot-iron ray keepsake for home, that mends a little of whatever a colonist wears when they stand at it in the morning
- For the launderette: a coin in a machine stops its spin cycle, or sets one off early
- For the launderette: give a pair of socks to a colonist as a gift (a good opinion of the giver)
- For the launderette: a sock given to a colonist who is sad lifts them out of a minor break
- For the launderette: a towel rail at home that keeps every warm towel warm and dries a wet colonist who walks past
- For the launderette: a load that comes out someone else's: a stranger's coat, too big, with a letter in the pocket
- For the launderette: lint fish drifts that block a doorway in the dryer room until swept, and lint felt from them for warm hats
- For the school: a register called every morning, and a fish that answers "present" for a colonist who died
- For the school: detention for the hunters: a diver who rings the school bell sends every hunter to sit in rows for an hour
- For the greenhouse: seed packets that never rotted, planted at home, grow a crop nobody has seen for a hundred years
- For the school: a school report at home, written by the blackboards, that lists each colonist's gold stars and a line about them
- For the school: the lollipop whale sees a diver safely across the corridor: the hunters stop while it holds up its fin
- For the school: a hunter kept in detention three dives running becomes a pupil, and sits in the front row and does not hunt again
- A diver absent from the register (dead on this dive) answered for at once by a pencil fish.
- Truant squid skipping the register: one missing name, found hiding later for a bonus.
- Killing the lollipop whale: every hunter on the layer turns at once, and a mood penalty for the whole dive.
- A lollipop sign keepsake from the whale, set up at home as a crossing that slows raiders.
- Parents' evening: a night when something large and patient sits at a little desk and wants to talk about the colony.
- Sports day on the school's flooded field: an egg-and-spoon race with a pearl.
- Parents' evening at night: the headmaster shark at a little desk, reading the colony's school report back to it.
- A pupil that survives to the end of the dive comes home in the diver's wake as a tame fish.
- Sports day on the flooded playing field: an egg-and-spoon race with a pearl, the hopscotch snail keeping score.
- The school play: the truant squid in a cardboard crown, and the divers handed parts.
- The school play at dusk: each diver handed a part, the truant squid in a cardboard crown, applause from the desks.
- The finale at 799: the last day of term, the school lets out, and everything in it swims up out of the gate at once.
- The last day of term (799): the school lets out, everything swims up out of the gate, and the colony is given a leavers' book signed by the creatures.
- A cardboard crown keepsake from the truant squid.
- The drowned cinema (810): velvet seats, a projector running a film nobody made, an usherette with a torch, ices at the interval.
- A school photograph at home, the whole school in rows, the colony's divers among them.
- The gardener's shed at the far end, and what lives in it (a hermit crab in a watering can, or the gardener's ghost in wellingtons).
- Sowing the packets at home: a seed tray building that grows one strange plant per packet.
- The orchid whale on the roof turns the whole house pink: hunters cannot see in the pink light.
- Who lives in the shed: when all sixteen pieces of advice are heard, the door opens all the way.
- The thorn shark prunes: a diver it catches among the beds loses a lock of hair (cosmetic) and the bed grows taller.
- The orchid whale on the roof: the whole house goes pink, and hunters cannot see in the pink light.
- The thorn shark's pruning: a diver it catches among the beds has their hair trimmed and the beds grow taller.
- The thorn shark's pruning: a diver it catches among the beds has their hair trimmed and the beds grow taller.
- The sunflowers all turn at once to face something coming down the aisle.
- Sunflower seeds: a diver who picks a head that is not looking at anything gets seeds that make a fine snack at home.
- The thorn shark's pruning: a diver it catches among the beds has their hair trimmed and the beds grow taller.
- The thorn shark's pruning: a diver it catches among the beds has their hair trimmed and the beds grow taller.
- The greenhouse finale (809): every packet sown at home, and the greenhouse flowers all at once, up through the glass.
- The thorn shark's pruning: a diver it catches among the beds has their hair trimmed and the beds grow taller.
- The gardener revealed (809): all sixteen pieces of advice heard, and the shed door opens all the way.
- The thorn shark's pruning: a diver it catches among the beds has their hair trimmed and the beds grow taller.
- The gardener revealed (809): all sixteen pieces of advice heard, and the shed door opens all the way.
- The greenhouse finale (809): the gardener revealed when all sixteen pieces of advice are heard, or every packet come up at home: the greenhouse flowers all at once.
- The drowned cinema (810): velvet seats, a film nobody made, an usherette with a torch, ices at the interval.
- The drowned cinema (810): velvet seats, a projector running a film nobody made, an usherette with a torch, ices at the interval.
- The drowned toyshop (820): tin toys wound up forever, a rocking horse that rocks by itself, a dolls' house lit inside.
- The usherette cuttle's torch: it shows a diver to a seat, and nothing hunts them while they are sitting.
- The interval: at a set hour the lights come up, the ices jellies come round, and every creature stops for ten minutes.
- The interval: at a set hour the lights come up, the ices jellies come round, and every creature stops for ten minutes.
- The projection room: a diver who climbs up finds the reel snail threading the projector, and can change the film.
- The projection room: up a ladder by a wall, the reel snail threading the projector; a diver can change the reel and choose which film plays on the seats.
- The late show at eleven at night: the late show shark takes a seat and watches, and does not hunt anyone sitting in its row.
- The silver screen whale lies on its side and the film plays on its flank; watching it counts every film it shows as seen.
- The late show at eleven at night: the late show shark takes a seat and watches, and does not hunt anyone sitting in its row.
- The silver screen whale lies on its side and the film plays on its flank; watching it counts every film it shows as seen.
- A film reel to take home from the projection room, for a projector at home in the finale.
- The silver screen whale lies on its side and the film plays on its flank; watching it counts every film it shows as seen.
- A film reel to take home from the projection room, for a projector at home in the finale.
- Popcorn crabs: a diver who sits beside one in the dark gets a handful of popcorn, and the crab gets cross.
- Popcorn crabs: a diver who sits beside one in the dark gets a handful of popcorn, and the crab gets cross.
- A film reel to take home from the projection room, for a projector at home in the finale.
- The finale at 819: every film seen, and the seventeenth film, the one about the colony, plays to an empty cinema.
- A film reel to take home from the projection room, for a projector at home in the finale.
- Newsreel squids: at night one shows the colony's own news, something that happened at home, flickering in black and white.
- The finale at 819: every film seen, and the seventeenth film, the one about the colony, plays to an empty cinema.
- A film reel to take home from the projection room, for a projector at home in the finale.
- The finale at 819: every film seen, and the seventeenth film, the one about the colony, plays to an empty cinema.
- A cinema ticket stub that admits one, for the drowned toyshop's penny arcade next.
- The finale at 819: every film seen, and the seventeenth film, the one about the colony, plays to an empty cinema; a projector for home that plays the reels in the evening, more joy for more reels.
- The drowned toyshop at 820: shelves of tin toys wound up forever, a rocking horse that rocks by itself, a dolls' house with lights on inside.
- A cinema ticket stub that admits one, for the toyshop's penny arcade.
- The drowned toyshop at 820: shelves of tin toys wound up forever (a diver winds one and it walks off with something), a rocking horse that rocks by itself, a dolls' house with lights on inside and someone small at the window.
- Toyshop creatures: a clockwork crab, a marble jelly, a spinning-top snail by day; a jack-in-the-box squid, a puppet cuttle, a nutcracker shark (hunter) by night; the teddy whale, rare.
- A cinema ticket stub that admits one, for the toyshop's penny arcade.
- The rocking horse in the window rocks by itself; a diver who gets on rides it somewhere, for an hour, and comes back older or younger by a day.
- The dolls' house with its lights on: someone small at the window; a diver who looks in sees the colony's own rooms in miniature, and something moved in one of them.
- The teddy seal on the bottom shelf, waiting to be picked: a diver who picks it is given a teddy to take home, which keeps one colonist from nightmares.
- The dolls' house with its lights on: someone small at the window; a diver who looks in sees the colony's own rooms in miniature, and something moved in one of them.
- The teddy seal on the bottom shelf, waiting to be picked: a diver who picks it is given a teddy to take home, which keeps one colonist from nightmares.
- Jack-in-the-box squid: a diver who walks over a crack at night has one spring out at them, a fright, and every hunter nearby looks round.
- The teddy seal on the bottom shelf, waiting to be picked: a diver who picks it is given a teddy to take home, which keeps one colonist from nightmares.
- Jack-in-the-box squid: a diver who walks over a crack at night has one spring out at them, a fright, and every hunter nearby looks round.
- The penny arcade at the back: a cinema ticket stub or a coin from a clockwork mouse buys a go on a machine (a claw that picks a toy, a fortune teller in a glass case).
- Jack-in-the-box squid: a diver who walks over a crack at night has one spring out at them, a fright, and every hunter nearby looks round.
- The penny arcade at the back: a cinema ticket stub or a coin from a clockwork mouse buys a go on a machine (a claw that picks a toy, a fortune teller in a glass case).
- The nutcracker shark: give it a nut (a pecan or any raw nut) and it cracks it, and is busy, and does not hunt for an hour.
- The penny arcade at the back: a cinema ticket stub or a coin from a clockwork mouse buys a go on a machine (a claw that picks a toy, a fortune teller in a glass case).
- The nutcracker shark: give it a nut (any raw nut or pecan) and it cracks it, and is busy, and does not hunt for an hour.
- Tin soldier crabs: by day they drill in lines; a diver who stands at the end of one gets a salute, and the crabs march behind them for a while, and hunters keep away from a diver with an escort.
- The penny arcade at the back: a cinema ticket stub or a coin from a clockwork mouse buys a go on a machine (a claw that picks a toy, a fortune teller in a glass case).
- Tin soldier crabs: by day they drill in lines; a diver who stands at the end of one gets a salute, and hunters keep away from a diver with an escort.
- The finale at 829: every toy wound, and the toyshop's owner, an old clockmaker of a creature, comes down the stairs at closing time.
- The penny arcade at the back: a coin buys a go on a machine (a claw that picks a toy, a fortune teller in a glass case who tells a colonist's fortune).
- Marble jellies roll underfoot: a diver who steps among them slips, and loses their marbles (a little consciousness for a while), or wins one.
- The finale at 829: every toy wound, and the toyshop's owner comes down the stairs at closing time, and gives the colony the shop's music box for home.
- Marble jellies roll underfoot: a diver who steps among them slips, or comes up with a marble for luck.
- The finale at 829: every toy wound, and the toyshop's owner comes down the stairs at closing time, and gives the colony the shop's music box for home.
- A claw machine beside the fortune teller: a coin for a go; usually nothing, sometimes a toy from an earlier stratum.
- The finale at 829: every toy wound, and the toyshop's owner comes down the stairs at closing time, and gives the colony the shop's music box for home.
- A claw machine beside the fortune teller: a coin for a go; usually nothing, sometimes a toy from an earlier stratum.
- Puppet cuttles: at night a puppet cuttle with its strings leading up into the dark copies whatever a diver does, a step behind, until the diver turns round.
- The drowned bakery at 830: ovens still warm under the water, loaves that rise and rise, a baker's dozen that is always thirteen; a diver who opens an oven finds a loaf the colony has never tasted.
- Bakery creatures: a crusty crab, a dough jelly, a bun snail by day; a yeast squid, a flour cuttle, a rolling-pin shark (hunter) by night; the wedding-cake whale, rare.
- The bakery's sushi bar link: bread from the drowned ovens as a side at the bar, the review better for every loaf the colony has tasted.
- A baker's dozen: the thirteenth time the colony opens an oven, a thirteenth loaf comes out with it, and the colony owes the bakery nothing; or a baker's dozen of rolls at once.
- The loaves that never stop rising: an oven left open rises out over the hearth, and a diver who stands by it too long is pushed back by dough.
- The wedding cake whale waiting to be cut: a diver who cuts it gets a slice of wedding cake for two colonists at home, a romance nudge.
- The loaves that never stop rising: an oven a diver has opened goes on rising, and an hour later dough comes out over the hearth and pushes back anything standing in front of it, hunters too.
- The wedding cake whale waiting to be cut: a diver who cuts it gets a slice of wedding cake for two colonists at home, a romance nudge.
- Bread at the sushi bar: a loaf from the drowned oven within reach of a sushi bar, a side of bread, the review better for every loaf tasted.
- - The loaves that never stop rising: a loaf left on the layer swells each hour and shoves creatures and divers aside.
- - The wedding cake whale waits to be cut: two divers together cut a slice and share it (a romance nudge).
- - Yeast squid make the dough rise at night; flour cuttle leave white footprints that hunters follow; the rolling pin shark flattens.
- - The loaves that never stop rising: a loaf left on the layer swells each hour and shoves creatures and divers aside.
- - Yeast squid breathe on the dough at night; flour cuttle leave white footprints that hunters follow; the rolling pin shark flattens.
- - A bakery finale at 839: all sixteen loaves tasted, and the baker's starter (a sourdough crock) for home.
- - Yeast squid breathe on a drowned loaf a diver carries at night: it rises into two.
- - The loaves that never stop rising: a loaf left on the layer swells and shoves things aside.
- - Bun snails by day: a sticky bun from the shelf; a way to brush the flour off (a bakery sink, a pool).
- - Bun snails by day: a sticky bun from the shelves, and a sticky trail that slows hunters.
- - The loaves that never stop rising: a loaf left on the layer swells and shoves things aside.
- - Dough jellies by day: rise under a diver and lift them out of a hunter's reach.
- - Dough jellies by day: rise under a diver and lift them out of a hunter's reach.
- - The loaves that never stop rising: a loaf left on the layer swells and shoves things aside.
- - Crusty crabs follow a diver with crumbs; a bakery finale at 839 with the baker's starter crock for home.
- - Crusty crabs follow a diver who drops crumbs (eats bread on the layer) and lead them to the hidden thirteenth oven.
- - The loaves that never stop rising: a loaf left on the layer swells and shoves things aside.
- - The bakery finale at 839: all sixteen loaves tasted, the baker's sourdough starter crock for home.
- - The bakery finale at 839: all sixteen loaves tasted, the baker comes up from the cellar; the sourdough starter crock for home (fresh bread every morning); nothing hunts in the bakery again.
- - A new stratum at 840.
- - A new stratum at 840: the drowned photographer's studio. A portrait camera under a black cloth photographs a diver with someone who is not there. A darkroom under a red lamp by night.
- - Creatures: tripod crab, flashbulb jelly, sepia snail by day; negative squid, darkroom cuttle, shutter shark (hunter) by night; the sepia whale, rare.
- - The darkroom under the red lamp by night: darkroom cuttles bring up pictures; a photograph left in a tray shows what is happening at home.
- - Flashbulb jellies go off by day: a diver is dazzled, but so is any hunter looking at them.
- - The negative squid shows a diver as their opposite; the sepia whale makes everything around it old.
- - A finale at 849: all sixteen portraits, the photographer comes out from under the cloth.
- - The darkroom by night: a darkroom cuttle over a tray brings up a picture of what is happening at home right now.
- - The negative squid shows a diver their opposite; the shutter shark strikes in the flash.
- - The sepia whale makes everything around it old: a diver near it comes away remembering something.
- - The negative squid shows a diver their opposite (traits swapped for an hour in a message; a mood).
- - The shutter shark strikes in the flash: it hunts harder just after a flashbulb jelly goes off nearby.
- - The sepia whale makes everything around it old: a diver near it remembers a colonist who died, or the colony's first day.
- - Sepia snails fade a diver's clothes into "vintage" (quality up a little?).
- - The negative squid shows a diver their opposite.
- - The shutter shark hunts harder just after a flash.
- - Tripod crabs hold a diver still for a long exposure (a group photograph of every diver on the layer).
- - Sepia snails fade worn clothes to vintage.
- - The negative squid shows a diver their opposite.
- - The shutter shark hunts harder just after a flash (sees twice as far for a few seconds).
- - Sepia snails fade worn clothes to vintage.
- - The finale at 849: all sixteen portraits, the photographer comes out from under the cloth.
- - The negative squid shows a diver their opposite.
- - Sepia snails fade worn clothes to vintage.
- - The finale at 849: all sixteen portraits, the photographer comes out from under the cloth, and a camera for home.
- - The negative squid by night: shows a diver their opposite, and for an hour hunters see them inverted, as something else.
- - The finale at 849: all sixteen portraits, the photographer comes out from under the cloth, and a camera for home that photographs the colony.
- - 848: the studio's portraits at the sushi bar (a framed portrait by the bar: the review mentions the face on the wall), or the photographer's appointment book.
- - The finale at 849: all sixteen portraits, the photographer comes out from under the cloth, and a camera for home that takes a photograph of the colony every so often.
- - The finale at 849: all sixteen portraits, the photographer comes out from under the cloth (something with a lens for an eye), and gives a camera for home that photographs the colony every few days (a mood for its room, and a photograph).
- - A new stratum at 850.
- - A new stratum at 850: the drowned grand hotel. A lobby with a brass bell on the front desk; room keys on hooks, each opening a room on the layer.
- - Creatures: bellhop crabs, room-service jellies, doorman snails by day; sleepwalker squid, chambermaid cuttles, the do-not-disturb shark by night; the honeymoon whale, rare.
- - The chambermaid cuttle turns down a bed: a diver who sleeps on the layer sleeps well, with a shell on the pillow.
- - Sleepwalker squid wander into a diver's path and walk them somewhere else.
- - Room service: a room-service jelly lifts its dome and there is a meal under it.
- - The do-not-disturb shark goes for anyone who rings the bell twice.
- - The honeymoon whale: a couple on the layer together.
- - The chambermaid cuttle turns down a bed at night: a shell on the pillow, and a diver who rests on the layer sleeps well.
- - Sleepwalker squid lead a diver somewhere else on the layer, or to the stairs.
- - The do-not-disturb shark goes for anyone who rings a bell twice.
- - The honeymoon whale: a couple on the layer together.
- - Sleepwalker squid lead a diver, eyes shut, to a far corner of the layer; the doorman snail holds the way out; the honeymoon whale for a couple; the finale at 859.
- - The do-not-disturb shark goes for a diver who rings the bell twice; the doorman snail holds the revolving door; the honeymoon whale for a couple; the finale at 859 when all 16 keys are held.
- - The doorman snail holds the revolving door (a way out of a hunt); the honeymoon whale for a couple; the finale at 859 when all 16 keys are held.
- - The honeymoon whale for a couple; a guest book at the desk; the finale at 859 when all 16 keys are held (check-out, a gift for home).
- - A guest book at the front desk that signs itself with a diver's name; lost luggage (a trunk of somebody's clothes); the finale at 859 when all 16 keys are held: check-out, the bill, and a gift for home.
- - Lost luggage: a bellhop crab drags a trunk of a dead colonist's things; the finale at 859 when all 16 keys are held: check-out at the desk, the bill (paid in keys), and a gift for home (a bell for the colony's own table that summons a meal once a day).
- - The finale at 859: all 16 keys held, check-out at the front desk: the hotel's bill, the shark and every hunter stand down, and a gift for home: a brass service bell for the colony that rings up a meal once a day.
- - Next stratum, 860: the drowned roller rink: hire a pair of skates, the couples' skate, the hokey-cokey, the speed-skate shark hunting in circles, the mirrorball whale.
- - The couples' skate (two divers arm in arm round the rink); the hokey-cokey (every diver on the floor turns round); the organ plays a diver's song; the skate-key cuttle tightens a diver's gear; the speed-skate shark hunts in circles; the mirrorball whale makes everyone dance; the finale at 869 with the last skate, lights down.
- - The speed-skate shark: a diver in skates can outskate it (it gives up after one lap); the skate-key cuttle tightens a diver's gear (an apparel item repaired); the organ plays a diver's song (a song for their backstory).
- - The skate-key cuttle tightens and mends a diver's worn apparel at night; the organ plays a diver's song by day; the hokey-cokey; the mirrorball whale sets everyone dancing; the finale at 869 with the last pair hired.
- - The organ plays a diver's song by day (the organist snail); the hokey-cokey under the disco-ball jellies; roller crabs race a diver; the mirrorball whale sets everyone dancing; the finale at 869 with the last pair hired.
- - The hokey-cokey under the disco-ball jellies (every diver on the floor turns round, hunters lose sight); roller crabs race a diver; the mirrorball whale sets everyone dancing; the finale at 869: last skate, the organ plays every song it has played, lights down, the rink organ's music roll for home.
- - Roller crabs race a diver for a prize; the mirrorball whale sets everyone dancing (a dance that heals?); the finale at 869: the last pair hired, the organ plays every song it has played, the lights down, the rink's mirrorball for home.
- - The speed-skate shark hunting in circles (it can only turn one way: a diver who goes the wrong way round is safe); the mirrorball whale sets everyone dancing; the finale at 869: the last pair hired, the organ plays every song, lights down, the rink's mirrorball for home.
- - The mirrorball whale sets everyone dancing (868); the finale at 869: the last pair hired, the organ plays every song, the lights down, the mirrorball for home that turns over the colony's dining room.
- - The finale at 869: the last pair hired, the organ plays every song it ever played, the lights go down, the rink closes, and the mirrorball for home (a building that turns over the colony's rec room each evening, recreation for all in its room).
- - Next stratum, 870: the drowned ice-cream parlour: a scoop a dive from sixteen flavours nobody has tasted, brain freeze, the float, the sundae for four, the knickerbocker shark, the neapolitan whale.
- - Brain freeze (the brain-freeze squid stuns a diver a moment, and a hunter too); the float at the soda fountain; hundreds and thousands from sprinkle snails; the sundae for four at one table; the knickerbocker shark; the neapolitan whale; the finale at 879 with the last flavour and the soda fountain for home.
- - The float at the soda fountain; hundreds and thousands from sprinkle snails; the sundae for four; the scoop cuttle smooths a diver's wounds over; the knickerbocker shark; the neapolitan whale; the finale at 879 with the last flavour.
- - The float at the soda fountain (a fizzy drink that lifts a diver for a while); the sundae for four at one table; the scoop cuttle smooths a diver's wounds over; the knickerbocker shark; the neapolitan whale; the finale at 879 with the last flavour and the soda fountain for home.
- The float at the soda fountain, which lifts a diver for a while. The scoop cuttle, which smooths a diver's wounds over. The knickerbocker shark, which only hunts a diver whose cone is empty. The neapolitan whale, which splits the hunters three ways. The finale at 879, when all 16 flavours have been tasted.
- The float at the soda fountain, which lifts a diver for a while. The knickerbocker shark, which only hunts a diver whose cone is empty. The neapolitan whale, which splits the hunters three ways. The wafer jelly. The finale at 879, when all 16 flavours have been tasted.
- The float at the soda fountain, which lifts a diver for a while. The wafer jelly. The neapolitan whale, which splits the hunters three ways. The finale at 879, when all 16 flavours have been tasted.
- The float at the soda fountain, which lifts a diver for a while. The neapolitan whale, which splits the hunters three ways. The finale at 879, when all 16 flavours have been tasted: the last flavour, the soda fountain to take home, and the parlour shut for good.
- The float at the soda fountain, which lifts a diver for a while. The finale at 879, when all 16 flavours have been tasted: the last flavour, the soda fountain to take home, and the parlour shut for good. Then a new stratum at 880.
- The finale at 879, when all 16 flavours have been tasted: the last flavour, a soda fountain to take home that pours a float on hot afternoons, and the parlour shut for good. Then a new stratum at 880.
- Next stratum, 880: the drowned barber's shop. Cracked leather chairs that still tip back, a striped pole that still turns, mirrors facing mirrors, hot towels that never cool. By day lather crabs, a pole jelly and a moustache-wax snail; by night a strop squid, a quiff cuttle and the cut-throat shark, which hunts by the mirrors; very rarely the hot-towel whale. A haircut a dive from sixteen styles nobody asks for by name, a hot towel that ends a hunt, the mirrors that show where the shark is, a shave so close nothing can catch hold, and a finale at 889 with the striped pole for home.
- A hot towel that ends a hunt. The mirrors that show a diver where the cut-throat shark is. The barber's chair that turns a diver round to face the other way. A shave so close nothing can catch hold. The quiff cuttle teaching a diver to admire themselves. The hot-towel whale. A finale at 889 when every style has been cut, with the striped pole for home.
- A hot towel from the hot-towel whale that ends a hunt. The barber's chair that turns a diver round to face the other way. A shave so close nothing can catch hold. The quiff cuttle teaching a diver to admire themselves. The strop squid sharpening a diver's blade. A finale at 889 when every style has been cut, with the striped pole for home.
- A hot towel from the hot-towel whale that ends a hunt. The barber's chair that turns a diver round to face the other way. A shave so close nothing can catch hold. The quiff cuttle teaching a diver to admire themselves. The lather crab. A finale at 889 when every style has been cut, with the striped pole for home.
- A hot towel from the hot-towel whale that ends a hunt. The barber's chair that turns a diver round to face the other way. The quiff cuttle teaching a diver to admire themselves. The pole jelly. A finale at 889 when every style has been cut, with the striped pole for home.
- The barber's chair that turns a diver round to face the other way. The quiff cuttle teaching a diver to admire themselves. The pole jelly, which goes up for ever and never gets anywhere. The moustache-wax snail. A finale at 889 when every style has been cut, with the striped pole for home.
- The barber's chair that turns a diver round to face the other way. The pole jelly, which goes up for ever and never gets anywhere. The moustache-wax snail, which waxes a moustache into points. A second chair for the regulars. A finale at 889 when every style has been cut, with the striped pole for home.
- The barber's chair that turns a diver round to face the other way. The pole jelly, which goes up for ever and never gets anywhere and takes a hunter with it. A finale at 889 when every style has been cut, with the striped pole for home.
- The barber's chair that turns a diver round to face the other way, at 888. A finale at 889 when every style has been cut: the last customer's haircut finished at last, and the striped pole for home.
- The finale at 889, when all 16 styles have been cut: the last customer's haircut finished at last, every hunt over, and the striped pole for home, which turns every morning and smartens up whoever is in the room. Then a new stratum at 890.
- Next stratum, 890: the drowned chemist's shop. Drawers to the ceiling with porcelain labels, carboys of coloured water in the window that throw coloured light across the floor, a brass weighing machine, a dispensing counter with a bell. By day pill crabs, a carboy jelly and a cough-drop snail; by night a leech squid, a pestle cuttle and the poison shark; very rarely the apothecary whale. A remedy a dive from sixteen for things nobody has, the weighing machine that tells your fortune, the leech squid letting out a fever, and a finale at 899 with a carboy of coloured water for home.
- The weighing machine that tells a diver's weight and their fortune. The carboys' coloured light, which hides a diver in a pool of colour. The leech squid letting out a fever. The pestle cuttle grinding a hunter's teeth down. The cough-drop snail clearing a diver's head. The apothecary whale, which finds the right drawer. A finale at 899 when every remedy has been given, with a carboy of coloured water for home.
- The weighing machine that tells a diver's weight and their fortune. The carboys' coloured light, which hides a diver in a pool of colour. The pestle cuttle grinding a hunter's teeth down. The cough-drop snail clearing a diver's head. The apothecary whale, which finds the right drawer. A finale at 899 when every remedy has been given, with a carboy of coloured water for home.
- The weighing machine that tells a diver's weight and their fortune. The carboys' coloured light, which hides a diver in a pool of colour. The cough-drop snail clearing a diver's head. The pill crab. The apothecary whale, which finds the right drawer. A finale at 899 when every remedy has been given, with a carboy of coloured water for home.
- The weighing machine that tells a diver's weight and their fortune. The carboys' coloured light, which hides a diver in a pool of colour. The pill crab. The apothecary whale, which finds the right drawer for a diver's own complaint. A finale at 899 when every remedy has been given, with a carboy of coloured water for home.
- The weighing machine that tells a diver's weight and their fortune. The pill crab, which brings a diver the right pill. The apothecary whale, which finds the right drawer for a diver's own complaint. A finale at 899 when every remedy has been given, with a carboy of coloured water for home.
- The weighing machine that tells a diver's weight and their fortune. The pill crab, which brings a diver the right pill. A finale at 899 when every remedy has been given: the last prescription collected at last, and a carboy of coloured water for home.
- The night counter, where a sleepy diver is given a sleeping draught. The last prescription, collected at last. A finale at 899 when every remedy has been given, with a carboy of coloured water for home that throws coloured light into a room.
- The last prescription, collected at last. A finale at 899 when every remedy has been given, with a carboy of coloured water for home that throws coloured light into a room every evening.
- The finale at 899, when all 16 remedies have been given: the last prescription collected at last, and a carboy of coloured water for home that throws colour into its room every evening. Then a new stratum at 900.
- Next stratum (900): the drowned tailor's shop. It has bolts of cloth, tailor's dummies, a cutting table, tape measures and a fitting room with a three-way mirror.
- Its creatures are pin crabs, a tape-measure jelly, a thimble snail, a shears squid, a chalk cuttle, the needle shark and, rarely, the bolt whale.
- It has sixteen suits made to measure, and it finishes at 909 with a tailor's dummy to take home.
- The pin crabs pin a hunter to the floor by its shadow. A chalk cuttle draws a line that no hunter will cross. The hunters mistake the dummies for divers.
- The tape-measure jelly takes a diver's measurements. The fitting room's three-way mirror. The shears squid cuts a diver free. The bolt whale unrolls as it swims.
- The finale at 909, when all sixteen suits are measured: The Last Suit, and a tailor's dummy to take home.
- The pin crabs pin a hunter to the floor by its shadow. The tape-measure jelly takes a diver's measurements. The hunters mistake the dummies for divers.
- The fitting room's three-way mirror. The shears squid cuts a diver free. The thimble snail. The bolt whale unrolls as it swims.
- The finale at 909: The Last Suit, and a tailor's dummy to take home.
- The tape-measure jelly takes a diver's measurements. The hunters mistake the dummies for divers. The fitting room's three-way mirror.
- The shears squid cuts a diver free. The thimble snail. The bolt whale unrolls as it swims. The finale at 909: The Last Suit, and a tailor's dummy to take home.
- The hunters mistake the dummies for divers. The fitting room's three-way mirror. The shears squid cuts a diver free.
- The thimble snail. The bolt whale unrolls as it swims. The finale at 909: The Last Suit, and a tailor's dummy to take home.
- The fitting room's three-way mirror. The shears squid cuts a diver free. The thimble snail. The bolt whale unrolls as it swims.
- The finale at 909: The Last Suit, and a tailor's dummy to take home (now that the dummy has art).
- The shears squid cuts a diver free. The thimble snail. The bolt whale unrolls as it swims. A needle and thread for a wound.
- The finale at 909: The Last Suit, and a tailor's dummy to take home.
- The thimble snail (a thimble against the needle shark's bite). The bolt whale unrolls as it swims (a length of cloth for the colony).
- The finale at 909: The Last Suit, cut to a pattern with no name against it, and a tailor's dummy to take home.
- 908: the bolt whale unrolls as it swims, leaving the colony a length of cloth.
- 909: the finale when all sixteen suits are measured: The Last Suit, cut to a pattern with no name against it, and a tailor's dummy to take home.
- 909: the finale when all sixteen suits are measured. The Last Suit, cut to a pattern with no name against it, turns out to be for one of the divers. Every hunt ends, there is a letter, a tailor's dummy goes home (it dresses whoever stands by it each morning), and the shop is closed.
- 910: a new stratum.
- Next stratum (910): the drowned bandstand, in a drowned park. It has a cast-iron bandstand, folding chairs, music stands and a boathouse on a little lake.
- Its creatures are cornet crabs, a sheet-music jelly, a park-bench snail, a baton squid, a cymbal cuttle, the tuba shark and, rarely, the euphonium whale.
- The band plays sixteen tunes. A cymbal clash stuns the hunters. It finishes at 919 with the band's last tune.
- The cymbal cuttle's crash stuns the hunters. The baton squid keeps everyone in time. You can hear the tuba shark's oom-pah coming. Deckchairs for hire. The interval, with ices.
- Sheet music to take home. The park keeper locks the gates at dusk. The cornet crabs' fanfare. The euphonium whale's song.
- The finale at 919: The Last Tune.
- The baton squid keeps everyone in time. You can hear the tuba shark's oom-pah coming. Deckchairs for hire. The interval, with ices. Sheet music to take home.
- The park keeper locks the gates at dusk. The cornet crabs' fanfare. The euphonium whale's song. The finale at 919: The Last Tune.
- You can hear the tuba shark's oom-pah coming. Deckchairs for hire. The interval, with ices. Sheet music to take home.
- The park keeper locks the gates at dusk. The cornet crabs' fanfare. The euphonium whale's song. The finale at 919: The Last Tune.
- Deckchairs for hire (a ticket, and rest). The interval, with ices. Sheet music to take home. The park keeper locks the gates at dusk.
- The cornet crabs' fanfare. The euphonium whale's song that makes everyone sit down. The finale at 919: The Last Tune.
- The interval: the band stops and everyone sits down. The park keeper locks the gates at dusk. The cornet crabs' fanfare for a diver.
- The euphonium whale's song that makes everyone sit down. The boathouse. The finale at 919: The Last Tune.
- The interval: the band stops and everyone sits down. The cornet crabs' fanfare for a diver. The euphonium whale's song that makes everyone sit down.
- The boathouse on the little lake. The finale at 919: The Last Tune, and a little bandstand for home.
- The interval: the band stops and everyone sits down. The euphonium whale's song that makes everyone sit down. The boathouse on the little lake.
- The finale at 919: The Last Tune, which the band never got to play, and a little bandstand for home.
- 918: the boathouse on the little lake. A rowing boat out onto the water, where nothing hunts.
- 919: the finale when all sixteen tunes are heard. The Last Tune, which the band never got to play, at last, and a little bandstand for home (it plays a tune every evening).
- 919: the finale when all sixteen tunes are heard. The Last Tune, which the band never got to play because the water came, played at last.
- Every hunt ends, a letter arrives, and a little bandstand goes home: it plays a tune every evening, and everyone in its room gets recreation.
- 920: a new stratum.
- Next stratum (920): the drowned telephone exchange. It has switchboards with brass jacks and cords, headsets, little lamps, and a night bell.
- Its creatures are jack crabs, a cord jelly, a bakelite snail, a dial squid, a lamp cuttle, the party-line shark and, rarely, the trunk-call whale.
- Sixteen calls that never got through are put through at last. Crossed lines send the hunters the wrong way, and the engaged tone. It finishes at 929 with a candlestick telephone for home.
- Crossed lines send the hunters the wrong way. "Hold the line" keeps a hunter waiting. The engaged tone. The lamps light up for a diver in the dark.
- The party-line shark listens in. The jack crabs plug a diver into somewhere better. A call home to the colony. The trunk-call whale.
- The finale at 929: The Last Call, and a candlestick telephone for home.
- "Hold the line" from the dial squid keeps a hunter waiting. The engaged tone. The lamps light up for a diver in the dark.
- The party-line shark listens in. The jack crabs plug a diver into somewhere better. A call home to the colony. The trunk-call whale.
- The finale at 929: The Last Call, and a candlestick telephone for home.
- The engaged tone. The lamps light up for a diver in the dark (the lamp cuttle). The party-line shark listens in (divers who keep quiet aren't heard).
- The jack crabs plug a diver into somewhere better. A call home to the colony (the bakelite snail). The trunk-call whale. The finale at 929: The Last Call.
- The engaged tone. The party-line shark listens in (divers who keep quiet aren't heard). The jack crabs plug a diver into somewhere better.
- A call home to the colony (the bakelite snail). The trunk-call whale. The finale at 929: The Last Call, and a candlestick telephone.
- The engaged tone. The party-line shark listens in (divers who keep quiet aren't heard). The jack crabs plug a diver into somewhere better.
- The trunk-call whale, calling from far away. The finale at 929: The Last Call, and a candlestick telephone for home.
- The engaged tone: a diver at a switchboard on an engaged line hears the burr, and fish near that board lose interest for a while.
- Jack crabs plug a diver into somewhere better, a short hop along the exchange floor to a cell nearer the stairs.
- Directory enquiries: a lost diver is pointed towards the nearest switchboard with a call still waiting.
- The operator's headset, worn home: a pawn wearing it overhears gossip, a small social boost.
- A wrong number: if a jack crab puts a diver through while a cord jelly is nearby, the diver lands next to the jelly instead, and the jelly is cross about it.
- The exchange's speaking clock: a diver who listens to it at night learns exactly when dawn is, and the hunters' night feels shorter (a mood buff).
- Reversed charges: a diver who calls home on the bakelite snail with a debt on the colony books gets told off.
- The night operator: a ghostly voice on a headset that, once a dive, tells a lost diver which way the stairs are.
- Call waiting: a diver on the line hears a second call come in and can put it through too, counting towards the 16, if they stay put.
- A cut wire: a hunter that bites through a cord drops every engaged line on the layer at once.
- The whale's call is collect: if the colony has silver, a little goes missing afterwards, the charges reversed.
- A crackle on the line: a diver who heard the trunk call can sometimes hear it again at home, faintly, in the radio static (a comms console thought).
- The printing works: sixteen headlines the paper never printed, set in type and printed at last, one per diver at a press.
- Type crabs spelling out a warning in lead letters on the floor when something is hunting nearby.
- An ink jelly blacking out a diver, so hunters lose sight of them.
- The stop-press: once a dive, a diver can stop every press at once, and the clanking that hides hunters stops too.
- The proof cuttle shows a page in mirror writing; a diver who reads it learns where the stairs are.
- The guillotine shark, which hunts in straight lines only.
- The finale at 939: the last edition, and a little hand press for home that prints a colony newsletter every week.
- The galley snail carries a page of set type; a diver who reads it backwards learns one of the headlines without a press.
- The press squid's clank covers footsteps: divers near it are heard less by anything hunting.
- A misprint: now and then a headline comes out wrong, and it is funnier than the right one (a better thought).
- The compositor's stick: a small item that lets a diver set one headline anywhere on the layer.
- The newsboy's cry: a voice in the dark calling out the headlines the colony has printed so far.
- Spelling mistakes: a young type crab spells the hunter's name wrong, and the diver is so amused they forget to be afraid (a small mood boost).
- Type crabs that cannot find the right letters spell what they can: the first letters of the hunter's name, and point the way.
- A printer's devil: a little imp-like crab that swaps letters in a headline so it prints as something rude, and the colony loves it.
- Inky footprints: an inked diver leaves black footprints on the boards that a hunter could follow, if it thought to.
- A blotter: a sheet of blotting paper from the works that takes the ink off at home (removes the thought).
- Fingerprints: an inked diver who touches a press leaves a perfect print on the headline, and the colony keeps the sheet.
- The night run: once a dive at midnight every press in the works starts at once, and for an hour nothing can hear anything (a hush), but the divers cannot hear each other either (no social for an hour).
- A press squid that is killed lets the presses stop, and the silence after is so loud that every hunter turns towards it.
- A compositor's apprentice: a diver who has misread three pages in a colony's history learns to read type, and from then on reads them right.
- Pied type: a galley snail that gets knocked over spills its page, and the type crabs spend the rest of the dive putting it back together.
- The obituary column: a proof cuttle that has been hurt shows a different page, and a diver who reads it gets the shivers (a bad thought) but is careful for the rest of the dive.
- The weather forecast on the proof: tells the colony what weather is coming at home tomorrow, and it is right.
- The guillotine's blade: a guillotine shark that misses its charge buries its snout in a bale of paper and is stuck there for a while.
- Cutting room: paper offcuts drifting where the shark has been, which a diver can bring home as notepaper (a small art-skill item).
- Hold the front page: if a diver is downed on the layer, the presses hold until they are back on their feet, and nothing hunts near them meanwhile.
- Extra! Extra!: a newsboy's ghost runs through the works after the stop press, shouting the headline, and every diver who hears it gets a small mood lift.
- The crossword: the broadsheet whale's back page is a crossword, and a diver with high Intellectual who solves it gets an inspiration.
- The racing results: a diver who reads them off the whale and bets on the next colony horse race (or any animal race) wins.
- The waxworks: sixteen figures whose names were lost, named at last by a diver who reads the faded card at their feet.
- A diver standing still among the wax figures is mistaken for one of them by the hunters.
- Warm water softens the wax: the figures slump and their faces run, and the wick crabs' little flames make it worse.
- The likeness cuttle makes a wax double of a diver, and the hunters go after the double instead.
- A tray of glass eyes that turn to watch whatever is hunting, so the divers can see where it is.
- The curtain shark, which hunts from behind the chamber of horrors' curtain.
- The finale at 949: the last figure named, and a little wax figure of a colonist for home.
- The visitors' book: a diver who signs it is remembered by the waxworks, and on their next dive a figure has their name on its card.
- The guide's voice: a recorded voice that talks a diver round the gallery, figure by figure, and the hunters follow the voice instead.
- A wax hand: a hand that broke off a figure, brought home as a curio that points at the nearest danger.
- Holding a pose: a diver with high Artistic skill poses so well that even the curtain shark is fooled, once.
- A sneeze: a diver standing still has a small chance each hour of sneezing and giving themselves away.
- Rearranged: the mould squid moves the figures about at night, so the gallery is never quite the same twice.
- The likeness lingers: a likeness cuttle caught afterwards still has the diver's face, and the colony can keep it in an aquarium, unsettlingly.
- Two of you: if the diver meets the cuttle wearing their face later in the dive, they both stop and stare, and nothing hunting can tell which is which.
- A wick crab carried: a diver who picks up a wick crab (it lets them) carries its glow about with them for the rest of the dive.
- The chamber of horrors: a room behind the curtain with the worst figures in it; a diver brave enough to walk through gets a big mood boost afterwards, or a fright.
- Snuffed out: a drip jelly that drifts over a wick crab puts its glow out for an hour.
- Remoulded: after the wax sets, the figures come back slightly different, and a diver may recognise a colonist's face among them.
- A wax cast: a diver's footprint left in the soft wax sets hard, and can be brought home as a curio.
- The mould squid sets the wax again early, if a diver feeds it.
- The plaster cast: the hollow cast a hunter leaves behind can sometimes be carried home whole, a sculpture of a cesspit hunter for the colony's hall.
- Life masks: a diver who lets a mould squid take a cast of their face gets a mask they can wear home (a small beauty apparel).
- A glass eye in the pocket: a diver can take one glass eye from the tray, and at home it turns to look at any raider who comes near (a warning).
- The eyes that do not turn: one figure's eyes never move, and it is not a figure.
- A sealed letter home: a diver who seals a letter with a seal snail can send it to a colonist on another map, who gets a mood boost when it arrives.
- Wax seals of the town's old families, one on each figure's card, collectable as little curios.
- The drip jelly (still only scenery): it could drip warm wax over a diver's cold hands on the chilly layer, a small comfort thought.
- Wax flowers: the drip jelly's drips set into little flowers on the floor that a diver can pick and take home, and they never wilt.
- The fire station: sixteen rescues written up in the day book that nobody was ever thanked for, read at last and thanked.
- Sliding down the brass pole: a diver who does it is somewhere else on the layer in a moment.
- The alarm bell, which every hunter turns towards when it rings.
- The hoses, which wash a hunter back down the station.
- The ember cuttle, glowing like a coal, warming a cold diver.
- The ladder up out of reach of anything that cannot climb.
- The finale at 959: the last rescue, and a little brass fire bell for home.
- The station dog: a ghostly dalmatian that runs ahead of a diver to the next engine, and barks at what hunts.
- The roll of honour: a board in the watch room with the names of the crew; a diver who reads it all at once gets an inspiration.
- Polishing the brass: a diver who polishes the green off an engine's bell makes it ring true, and every hunter on the layer stops to listen.
- The dormitory above: a hole in the ceiling where the pole comes down; a diver who climbs the pole finds the firemen's bunks still made, and sleeps a little better.
- The turnout coat: a coat on a peg that a diver can put on, which keeps out the cold of the deep for the rest of the dive.
- The station clock: stopped at the minute the water came in; a diver who winds it hears it strike, and every hunter loses count of where it was.
- The fire bucket chain: three divers standing in a line near the buckets pass one along, and each feels part of something.
- The hydrant: a hydrant crab that a diver opens floods the floor around it for a while, and hunters slow in the water.
- The ladder rescue: a downed diver near an engine is carried up the ladder out of reach by the ghost of the watch until they get up.
- The station stove: a cold iron stove in the watch room that an ember cuttle will crawl into and light, and then every diver in the room is warm.
- The kettle: on the stove, a kettle a diver can fill and make tea with, the last tea of the watch.
- The turntable ladder: an engine whose ladder swings round, so a diver up it can be set down on the far side of a wall.
- The night watch board: chalked with who is on tonight; a diver who writes their own name on it is counted as one of the watch without thanking a rescue.
- Puddle reflections: in the flooded floor a diver sees the station as it was, lit and full, for a moment.
- The drying room: hoses hung up the tower to dry; a diver who climbs the tower sees the whole layer and every hunter on it.
- The helmet pegs: a row of empty pegs with names over them; a diver who hangs a helmet jelly back on its peg hears a name said, and the next rescue in the day book is that fireman's.
- The watch-room photograph: the whole watch in a row in front of an engine; a diver who looks at it long enough sees one of them wink.
- The engine whale's bell: a diver who rings it back as it passes is answered by every bell on every layer above.
- The call-out board: a slate with the last call chalked on it; at the finale it rubs itself clean.
- The pawnshop's window: things on show to tempt a buyer; a diver who looks long enough at one wants it, and the wanting is a mood.
- Redeemed for home: whatever the last pledge was, a thing that belonged to somebody and is going home at last.
- The unredeemed: a diver who redeems a pledge sometimes hears, very faintly, the shop bell over the door, as if someone has come back for it.
- The broker's scales: weighing a diver's catch on the counter scales gives its true worth, and the broker shark leaves anyone who knows it.
- The night bell: a bell-pull by the side door for after-hours pledges; a diver who pulls it at night calls the broker shark away from whoever it is hunting.
- The pledge book: a page torn from the ledger, carried home, that lists what the colony itself might one day pawn.
- Pawning: a diver can pawn something at the counter for a handful of drowned coins, and the ticket, redeemed at the next dive, gets it back with a little more.
- The broker's loupe: a ledger snail's eye that lets a diver see the true price of every creature on the layer.
- The back-room safe: a diver who has read three endings in one dive knows the combination (the three dates), and the safe holds what the broker kept for himself.
- The shop bell: when the last pledge is redeemed, the bell over the door rings sixteen times, once for each who came back.
- The till: an old brass till on the counter that a diver can open once, with a ring, and in it the day's takings from the night the water came.
- Candle-light reading: under a tallow cuttle a diver can read the ledger at night, and redeem a second pledge in a dive.
- Brown-paper parcels: a diver can take one parcel from the back room home, with a name on it; if anyone at the colony ever has that name, it is theirs.
- The broker's chair: a worn chair in the back room that a tired diver can sit in, and rest as well as in a bed.
- The sign over the door: a diver who climbs up and polishes the three brass balls makes every jelly on the layer drift to them and hang there, out of the way.
- A fourth ball: very rarely four jellies juggle, and the one who sees it is lucky for a season.
- Redeeming a hunter: a diver who goes to the counter where a pledged hunter waits can redeem it, and it is tame for the rest of the dive.
- The unclaimed sale: once a season the shelves are cleared, and everything unredeemed is sold off at the colony's door by a travelling crab.
- The whale's own pledge: a ticket tied round the pledge whale's flipper; whoever reads it learns the whale itself was pawned once, by the sea, and never redeemed.
- Bowling at home: the keys, the fire bell and the little figures could one day be set out together in a little museum room, with a mood for the whole collection.
- The alley's lost-and-found: one odd bowling shoe from every stratum above, each with a story.
- The pinsetter: a machine behind the pins that resets them; a diver who mends it makes every pin crab on the layer stand up in rows, out of the way.
- Hired shoes: a diver who puts on a pair from the pigeonholes moves quietly on the lanes, and the strike shark cannot hear them coming.
- Bumpers: the children's lane with its bumpers up; a diver on it cannot be knocked off their feet by anything.
- The ball rack: a rack of balls a diver can roll down a lane at a hunter, one a dive, for a strike that knocks it flat.
- The seven-ten split: two tenpin crabs left standing far apart; a diver who walks between them without touching either makes the impossible spare, and is lucky all dive.
- Setting up the pins: a diver who stands the crabs back up in a triangle gets them to stay, and they knock down the next hunter that comes.
- Lost balls: a diver who follows the ball return under the floor finds every ball that ever went missing, and one of them is engraved with a colonist's name.
- The snack bar: a counter with pickled eggs in a jar that never go off; a diver can take one a dive.
- The high-score board: a chalkboard by the door with the best scores ever bowled; a diver who beats one of them has their name chalked up there for good.
- League night: once a season the drowned league plays, and divers can join a team.
- Shoe pigeonholes: every size from a child's to a giant's; a diver who finds their own size gets a mood for the rest of the dive.
- The shoe spray: a can of deodoriser spray that clears the water around a diver of every scent, and hunters lose them.
- The approach line: a foul line painted across the approach that the strike shark will not cross, as a bowler must not; a diver behind it is safe from the shark alone.
- Spinning: a diver who turns on the spot as it comes makes the strike shark curve away, like a hook ball.
- The trophy cabinet: a glass case of cups, one for each perfect game ever bowled here, and an empty space at the end for the colony.
- The pin boy: a ghost of a boy who reset the pins by hand, who sometimes resets them for the divers and asks for a penny.
- The skittles could be challenged by visitors: a trader or a guest who sees them asks for a game, and if a colonist beats them the colony gets a little goodwill with their faction.
- The drowned cottage hospital (980): a diver hurt on the layer who lies down in a drowned ward bed is tended by bandage jellies and gets up mended.
- Screens on wheels round the beds: a diver behind one cannot be seen by what hunts.
- Visiting hours at the hospital: at a fixed hour a bell goes and every hunter on the layer stops, as visitors are let in.
- The dispensary: brown bottles on shelves; a diver who reads a patient's chart can take the medicine they were never given and bring it home as a herbal medicine or two.
- The matron's desk lamp: at night, a diver near the desk lamp is seen by the divers' own side, and hunters avoid the pool of light.
- The children's ward: a rocking horse and a tin of crayons; drawings by the patients pinned up that a diver can bring home as art.
- A trolley that squeaks: something hunting that touches the tea trolley sets it rolling and squeaking, and every diver hears it coming.
- The screens could be pushed: a diver can wheel a screen across a ward door, and nothing hunting will go through it for a while (a blocking feature that drifts back).
- The ward round: once a dive, at a fixed hour, the ghostly doctor's round goes down the ward, and every hurt diver at a bed has a wound looked at.
- The night sister's lamp: she carries a light, and a diver who follows her down the ward at a distance is not seen by anything else hunting.
- Lights out: at a fixed hour of the night every lamp on the hospital layer goes out at once, and for a while everything, hunters and divers alike, sees half as far.
- A bandaged diver who comes home could show the ribbons to the colony's doctor, and their next tend at home is a little better (a tend-quality bonus for one tend).
- The hospital's lost-and-found: a box behind the matron's desk of things patients left behind; a diver can return one to a bed and get a thank-you note.
- The day sister: when the night sister goes off duty something else comes on, a gentler shark or a jelly, which helps hurt divers find a bed.
- The thermometer snail could read a diver's own temperature at home: a mood thought that they are fit and well if they have no sickness.
- A visitor could sometimes bring something else instead of fruit: a jigsaw (a recreation item at home), a scarf (apparel), a bunch of daffodils (a vase that brightens a room).
- The visitors' book at the hospital door: a diver who signs it is remembered, and the next dive a visitor asks after them by name.
- An anaesthetised hunter could be wheeled away: a diver who stands by it can push it on a trolley to the far end of the ward, and it wakes up somewhere else, not hunting.
- The operating theatre: a round room with a lamp over a table; a diver who lies on it is looked at by the drowned surgeon and one scar is smoothed away.
- The linen whale could leave a folded sheet behind: a fine cloth item (a stack of cloth) by the bed it passed last.
- A diver who has discharged all sixteen patients' worth across dives could be called "doctor" in messages on later dives.
- The night round could also wake a diver who is asleep in a hospital bed at the right hour with a cup of tea: rest and a small mood boost.
- The ward's call bell: a diver by a bed who is hunted can ring it, once a dive, and every bandage jelly and starch cuttle on the layer comes.
- The night sister's lamp could also be carried: a colonist doctor who has it in their room tends a little better at night.
- The drowned weather station (990): a forecast read out down there comes true at home: the game's weather changes to what the forecast said, once a dive.
- The squall shark's barometer: the barometer crab's shell falls before the squall shark comes, a warning message a little before it starts hunting.
- A forecast read out down there could come true at home: the home map's weather turns to what it said, once a dive.
- The anemometer on the roof: a diver who watches its cups spin a while gets a bit of rest, the way you rest watching a windmill.
- The weather station's logbook: every dive the colony's own weather that day is written in it, and a diver can read back what the weather was on any day they remember.
- A diver could choose which forecast to read (a float menu at an instrument screen) once the colony has read them all, to ask for rain in a drought.
- The rain gauges at home: a rain-gauge snail brought home measures the rain, and on a day it fills the growers are glad.
- Tapping the glass: a diver who taps a barometer on the wall can see how long until the squall comes in (the inspect string of an instrument screen shows the ticks left).
- A barometer crab brought home could fall before a raid: once in a while, a few hours' warning that something is coming.
- A windsock flown at home: a jelly kept in a tank at home shows the wind, and on a windy day the colonists' moods lift (a fresh-air thought outdoors).
- The anemometer: when its cups spin fast the current is strong, and divers move faster with it and slower against it for a while.
- A cloud cuttle could rain: once a dive a small shower falls from it, and divers under it are refreshed (rest) and hunters under it lose the scent.
- The fog horn: at the station's own fog signal, every hunter on the layer turns toward it for a moment, away from the divers.
- A wireless at home: a drowned wireless brought up could play the shipping forecast at home twice a day, a small mood boost for everyone in its room.
- Sea areas named after the strata the colony has finished: the forecast could read "Pawnshop, Bowling Green, Ward Nine" once those are closed.
- A rainbow seen at home after rain could remind the divers of the whale: a small mood boost for anyone who has seen the rainbow whale, the next time it clears after rain.
- A chart drawn at home: an isobar eel brought home in a tank could draw a chart once a season showing which way the next raid is coming from.
- Against the current: a hunter caught in the gust heading toward the screens is slowed instead, the current in its face.
- The wind vanes: each instrument screen's vane points a different way; a diver who lines up all three finds a sheltered spot where nothing hunts.
- The drowned town hall (1000): the council votes; a diver in the chamber casts a vote, and if the ayes have it the hunters on the layer are adjourned for an hour.
- The town clock struck at last: it has stopped at the hour the water came; a diver who winds it makes it strike, and every hunter stops to count the strokes.
- The freedom of the town as the town hall's finale: a scroll for home that makes visitors to the colony a little friendlier.
- The council votes: a diver in the chamber with a ballot snail near casts a vote, and if the ayes have it every hunter on the layer is adjourned.
- The minute cuttle reads back the minutes of the dive: a summary of what the divers did on the layer, read out in a clerk's voice.
- The register office: a diver who signs the register has their name kept, and a later dive finds it written in the oldest book there.
- A casting vote: on a tie, the chain-of-office whale, if it is on the layer, casts the deciding vote for the ayes.
- Points of order: a minute cuttle near a vote that is lost can raise a point of order, and the vote is taken again at once.
- - A REJECTED stamp from the same crab on a diver who already has APPROVED: the stamps cancel out and the crab looks embarrassed.
- - A rubber-stamp ink pad that a diver can carry home: a home item that stamps the colony's bills of sale.
- - The planning office: a diver who stands at the noticeboard long enough gets planning permission to move one feature.
- - A pair of ceremonial scissors from the cut ribbon, to keep: a home item that gives a small mood boost to whoever opens a new room.
- - A ribbon eel that grows back during the night, so the ribbon can be cut again on the next dive at night only.
- - Speeches: after the ribbon is cut, the mayor shark gives a speech so long that any diver within earshot falls asleep standing up.
- - Any other business: a diver may raise a motion of their own at the minute cuttle (for example, to rename the colony's dining room), and the cuttle records it.
- - A bound minute book from the hall, for home: it records every Cesspit dive's minutes and can be read for recreation.
- - Apologies for absence: divers who never went into the hall are listed as absent, with a small sad thought.
- - The clock runs fast or slow depending on how well it was wound: a diver with good Crafting sets it right, and a bad one makes it strike thirteen, which stuns the hunters twice as long out of sheer confusion.
- - A carriage clock from the tower, for home: it strikes the hours and briefly stuns any animal in the room that is hunting.
- - The bell-ringers: lantern jellies that ring a peal on the hour, and divers who join in gain music recreation.
- - The tombola: at the fete, each diver draws a ticket and one wins a small item from the hall (a ribbon, a teacup, a tin of humbugs).
- - A coconut shy where divers throw at the mayor shark's hat: a hit stuns it, and a miss sets it on the thrower.
- - Bunting for home: a string of bunting that, when hung in a room, makes every party held there a little better.
- - A link of the chain of office, for home: a gold link that makes whoever wears it the colony's mayor for a day, with a small social bonus.
- - The mayor shark's hat: if it takes off its hat often enough, it leaves the hat behind, and a diver can wear it.
- - A civic reception: when the chain whale and the fete happen on the same day, the town gives a reception with a mood bonus that lasts all dive.
- - The finale's letter reads out every name in the register, as the freemen of the drowned town.
- - A diver whose name is in the register gets a special greeting from the bunting jellies on later dives.
- - Births, marriages and deaths: a colonist who marries or has a child after signing has it entered in the register on the next dive.
- - The drowned motor garage (1010): a job card read out at a petrol pump means the job is done at last, and the car's owner, whoever they were, is told.
- - The tow-truck shark: instead of biting, it hooks a downed diver and drags them off to the far corner of the layer, which is worse in a different way.
- - The charabanc whale: the works outing, when every diver rides along for a short way and the layer's hunters are left behind.
- - The sump snail's oil trail: a hunter that crosses it skids and is stunned for a moment.
- - The inner-tube jelly: it floats a downed diver back to their feet, once a dive.
- - The pump's glass globe as the garage's gift for home: a lamp that glows warm and makes a room feel like a forecourt at dusk.
- - A diver could pick up a sump snail and carry it (or its oil) to lay a trail where they want one: a trap for the tow-truck shark.
- - A tin of the sump snail's oil, for home: a door oiled with it opens faster for a while.
- - The inspection pit: a hunter that skids near the pit falls into it and is stuck there until morning.
- - Over-tightened: a diver with low Construction lets the crab do too much and is stiff for a while (a little slower) as well as armoured.
- - The spanner crab's set of spanners, for home: a toolkit that makes repairs at the workbench a little quicker.
- - A loose wheel: the spanner crab also loosens a nut on the tow-truck shark, which then drags on one side and turns slowly.
- - A spare inner tube for home: a pool float that makes swimming or bathing more fun.
- - Two inner-tube jellies at once could carry a downed diver between them all the way to the rope.
- - A puncture: a hunter that bites an inner-tube jelly pops it with a bang loud enough to stun everything nearby.
- - A tow rope for home: the colony's haulers drag a downed colonist to bed a little faster.
- - Breakdown cover: a diver who has done the doctor's job at the pump is never towed, because the tow-truck shark recognises them.
- - The impound: towed divers are taken to a fenced-off corner, and the others must pay with a silver coin to get them out.
- - A pair of driving goggles from the garage: headgear that gives a little night vision.
- - Headlamps: the car on the ramp, once started, can be made to switch its lamps on for a few hours, which lights the workshop and dazzles hunters that look at it.
- - The goggle cuttle and the tow-truck shark: if a goggle cuttle sees the shark tow a diver away, it follows and floats over the spot, so the others can find them.
- - The test certificate as an item, framed for home: it gives a small mood boost to whoever passed it when they see it.
- - A fail on the brakes could make the car roll off the ramp and block the tow-truck shark's path for a while.
- - An examiner: the goggle cuttle watches the test at night and makes it harder, but a pass then counts double.
- - Sandwiches on the outing: every diver's food need goes up a little, like the fete at the town hall.
- - A souvenir from the outing: a seaside postcard for home, readable for recreation.
- - The singalong on the charabanc: divers with good Social who are near the whale sing, and the hunters on the layer stop to listen for a while.
- - The dipstick eel on a hunter: it could check the tow-truck shark's level too and find it running on empty, making it slow for a while.
- - An oil change: a diver with a full set of levels after the dipstick check gets a "running smoothly" move buff.
- - A dipstick for home: a gauge on the wall that shows the colony's food stock against a MIN mark and warns when it drops below.
- - The drowned boatyard (1020): a boat's name read off the board and launched down the slipway, for whoever it was built for.
- - The caulking crab: it works oakum and tar into a diver's wound like a seam in a hull, stopping the bleeding.
- - The figurehead whale: a vast whale with a carved face, very rarely, at whose passing every diver launches a boat.
- - The caulking crab works oakum and tar into a bleeding diver's wound like a seam in a hull.
- - The launching party at a fixed hour: everyone gathers at the slip and a bottle is broken over the bow.
- - A model of the half-built boat, for home, as the boatyard's gift at the finale: it sits on a shelf and makes a room feel like a workshop.
- - The caulking crab caulks the gap behind a diver who goes through a doorway in the shed, so a hunter cannot follow that way for a while.
- - A sail jelly in a following current: on the boatyard layer, divers walking the same way as the current are quicker.
- - A scrap of the sail jelly's canvas for home: a little sail on the wall that makes a room feel breezy, a small beauty and comfort boost.
- - A tar pot for home: a diver can tar the colony's boat or a wooden wall so it lasts longer.
- - Feathered: a hunter stuck in pitch that then swims through a sail jelly comes out covered in canvas threads and cannot see for a moment.
- - The steam box: a diver who stands in its steam has a stiff joint eased, a little pain relief for a while.
- - Shavings for home: a bag of the adze shark's curls makes good kindling, so a fire lit with it starts at once.
- - A diver tightened up by a spanner crab or caulked by the caulking crab could turn the adze shark's edge, so it takes nothing.
- - The adze shark's own adze, at the finale: a tool that makes woodwork at home a little quicker.
- - A plumb bob for home: hung in the workshop, it makes construction work a little better quality.
- - Out of true: a diver who has been shaved by the adze shark and then shown true by the cuttle knows exactly where the shark is, the line of its cut.
- - A spirit level from the yard, for the finale: it makes floors laid at home a little more beautiful.
- - The bottle's neck, for home: a keepsake from the launching party that reminds a colonist of a good day.
- - A brass band at the launching party: if a diver plays an instrument skill well, the joy is doubled.
- - A naming of one's own: at the launching party, the boat can be named after a colonist, whose name then joins the board.
- - A carved figurehead for home, as a rarer gift than the finale's: a painted face over the door that makes the colony's visitors feel welcome.
- - The figurehead whale's wake: for a while after it passes, every boat launched counts twice.
- - A ship in a bottle: the half-built boat in the shed, at the finale, shrunk into a bottle for a shelf at home.
- - The steam box: a diver standing in its steam has a stiff joint eased, bent as easily as a plank for a frame.
- - The caulking mallet as a tool for home: a diver who has been caulked behind once repairs doors and walls a little faster.
- - A leaky hull: a boat launched without the caulking crab's work goes into the log as "sank at the slip", and still counts, with a sadder line.
- - The steam box: a diver standing in its steam has a stiff joint eased, bent as easily as a plank for a frame.
- - A keel laid at home: a long oak bench, the first thing built in a new room, that makes a room's first night less strange.
- - The keel eel's straight line as a guide: a diver who follows one walks out of the dark of the boatyard by the shortest way.
- - The drowned watermill (1030): a sack of grain from the wall, its farmer's name on the tag, ground at last at the millstones.
- - The chaff jelly: it comes apart like chaff on the wind, and a hunter loses a diver's scent in it.
- - The waterwheel whale: a vast whale whose turning sets the dry wheel going by itself, and every sack on the floor is ground at once.
- - The miller's dinner hour: at one o'clock the stones stop, and every diver at them sits down to bread and cheese on a sack.
- - Sweepings: a diver who grinds a sack takes home a twist of paper with a little of the meal in it, which bakes into one loaf at home.
- - The sack hoist: a diver who stands under it is lifted up through the trap doors, out of reach of anything hunting on the floor, for a moment.
- - Winnowing: a diver who stands where a chaff jelly burst comes away lighter, as if the husk had been blown off them, a little faster for a while.
- - The chaff jelly drifting into the millstones: a sack ground with chaff in it makes coarse meal, still counted, with a grumble on the tag.
- - A winnowing fan for home: a wide basket that a colonist can shake out at harvest to make the crop go further.
- - The tail race: at the far end of the dry millrace, a diver who has been carried along finds something the water left there, once a dive.
- - The eel and the chaff together: a diver in the race through a chaff jelly's burst is lost to the hunters twice as long.
- - A mill-leat for home: a little wooden channel that carries water past a field, so a crop beside it grows a little faster.
- - The bed stone: a diver who lies down on the bed stone of the millstones (the runner lifted off) sleeps very soundly, once.
- - Dressing the stones: a diver with a high crafting skill re-cuts the worn furrows with a mill bill, and every sack ground there after counts a little extra recreation.
- - A mill bill for home: the little double-headed pick the millers dressed stones with, which makes stonecutting faster at a table.
- - The hopper's shoe: the little wooden chute that shakes the grain down; a diver who taps it with a stick makes a sound that every hopper cuttle on the layer comes to.
- - A full hopper: if three divers have been trickle-fed in one dive, the next sack ground needs no looks at all, the meal is already running.
- - A meal bin for home: a lidded wooden bin that keeps whatever is stored in it from spoiling a little longer.
- - Closing the sluice: a diver who stands at the dry sluice gate in the millrace and winds it down shuts every sluice shark's mouth on the layer for the rest of the dive.
- - The tail of the race: a diver pulled in by a sluice shark comes out the other side, behind it, if a millrace eel is near.
- - A sluice key for home: the iron crank the miller wound the gate with, that lets a colony's dam or pump run a little stronger.
- - The miller's cat: it comes out at the dinner hour and sits with whoever is eating, and a diver who shares their cheese with it has a friend on the layer, who mews when a hunter is near.
- - Dinner for two: if two divers share the miller's dinner, they have a good opinion of each other for a while.
- - The dinner cloth for home: a red-checked cloth that, laid on a table, makes every meal eaten there a little more welcome.
- - The wheel's wake: for a while after the waterwheel whale passes, the dry millrace runs with real water, and every millrace eel in it carries two divers instead of one.
- - A paddle off the wheel: one of the waterwheel's old oak paddles, as a rarer home gift: hung on a wall, it makes a room feel like the inside of a working mill.
- - The miller's ghost at the wheel: on the night the whale comes, a diver who looks at the wheel sees someone standing on the gallery above it, who waves.
- - The tag collection: a diver who has found three COLLECTED tags in all strings them together, and the string hangs by the millstones on later dives, and every sack ground there feels a little less left behind.
- - The snail that was a sack: very rarely the sack snail under the tag is a real sack after all, and inside it is something the farmer meant to come back for.
- - Brown-paper tags for home: a bundle of the miller's blank tags, so a colony's stockpiles can be labelled, and haulers lose less time.
- - The drowned pottery (1040): a pot from the shelves, the name of whoever ordered it scratched into its foot, fired at last in the bottle kiln.
- - The glaze snail: it leaves a shining trail, and anything that walks through it comes out glazed, hard and slippery.
- - The bottle-kiln whale: a vast round whale that glows from inside like a kiln at full fire, at whose passing every pot on the shelves is fired at once.
- - The spy-hole: a diver who looks through the kiln's spy-hole at night sees a firing going on inside that is not there, and the colours tell the hour.
- - Wasters: a pot that cracks in the firing goes on the waster heap, and a diver who digs in the heap finds a shard with a name on it from another stratum.
- - A thumb pot for home: a little pot a diver makes on the small wheel themselves, which they are very proud of, however lopsided.
- - Crazing: when the glaze wears off it crazes all over in fine cracks first, and a diver who looks at themselves in it finds a pattern like a map of somewhere they have not been yet.
- - Glazed twice: a diver who goes through two glaze snails' trails in one dive comes out celadon green, and the kiln shark will not bite something so hard.
- - A glazed tile for home: a blue-green tile that, set into a floor, keeps that one room a few degrees nearer comfortable.
- - The handprint wall: once six colonists have a handprint on the shelf, the slabs are set into the kiln wall, and the kiln is a little warmer to stand by on every dive after.
- - A paw print: a colony animal taken down to the pottery can have its print taken too, and the animal is a little calmer afterwards.
- - A fired handprint for home: a diver's own fired handprint, hung by their bed, which makes them sleep better in a room that is not quite theirs.
- - Slip-cast: a diver who stands still by a slip jelly long enough is coated all over and taken for a pot on the drying rack, and nothing hunts a pot.
- - Washing it off: a caked kiln shark that comes near the slip tank washes the slip off its eyes and comes out of it angrier, and faster for a while.
- - A slip-trailed dish for home: a dish decorated with trailed lines of slip, which makes whatever meal is served on it a little finer.
- - Off centre: a diver who is centred and then pulled about by something (a sluice, a tow, a sail) wobbles off true, and loses it.
- - Throwing a pot: a centred diver who stands at a kick wheel throws a pot of their own, and it goes on the shelf with the sixteen, a seventeenth that is theirs.
- - A kick wheel for home: a potter's wheel a colonist can work at, which centres them a little every time they use it.
- - Sagger stacks: the saggers stacked in the kiln, ceiling-high, are a place to hide; a diver who climbs into the stack is out of every hunter's sight until they climb out.
- - A sagger and a glaze together: a diver both glazed and in a sagger comes out of it fired, and the glaze lasts a whole day longer.
- - A sagger for home: a fireclay box that, set by a hearth, keeps a room's fire from ever spreading out of it.
- - Cooling: a kiln shark that has breathed three times has to cool, and lies still on the bricks for a while, and a diver can walk right past it.
- - Biscuit: a pot a diver carries near the kiln shark when it breathes comes out biscuit-fired, and counts as fired for the log.
- - A kiln brick for home: a warm brick from the kiln's lining that, set by a bed, keeps whoever sleeps there warm on the coldest night.
- - Stories by the kiln: each diver who sits up tells a story, and the stories go into the colony's log, to be read out at home on a winter night.
- - The draw trial: a diver sitting up pulls a little test ring out through the spy-hole on a hook, and if it is right, the firing gives two pots instead of one.
- - A spy-hole bung for home: the clay plug from the kiln's spy-hole, which glows faintly and keeps a room warm at night.
- - The whale's glow: for a while after the bottle-kiln whale passes, the cold kiln stays warm, and a diver who stands by it needs no sagger against the kiln shark.
- - A glaze from the whale: pots fired by its glow come out with a lustre glaze nobody can make, and sell for more at the drowned pawnshop.
- - A lustre jug for home, a rarer gift: a jug with the whale's own glaze on it, which catches the light in any room and makes it finer.
- - The drowned smithy (1050): a job chalked on a slate by the forge, a name beside it, done at last on the anvil.
- - The horseshoe snail: a diver who finds one has its luck, and the next bad thing that would happen to them on the layer does not.
- - The shire whale: a vast whale with feathered fins like a shire horse's, at whose passing every slate by the forge is wiped and marked DONE.
- - The horseshoe over the door: a diver who touches it on the way in, the right way up, is lucky for the dive; the wrong way up, and the luck runs out.
- - Sparks: a diver doing a job at the anvil throws sparks, and any hunter near enough to be stung by them backs off for a while.
- - A horseshoe for home: one of the smithy's own shoes, nailed over a colony's door, that turns back the first raid of a season a little sooner.
- - The wrong way up: a diver who touches a horseshoe snail climbing upside down has their luck run out of it, and the next hunter finds them first.
- - A pocketful of luck: a diver lucky twice over in one dive, from two snails, keeps the second luck all the way home.
- - A lucky nail for home: one of the nails from the horseshoe over the smithy door, which, kept in a pocket, makes a colonist a little harder to hit.
- - A cracked note: an anvil crab that has been hit by a hunter rings flat, and whatever answers it is not a shark and not an anvil.
- - Ring twice: two divers tapping two anvil crabs at the same moment make a chord, and every hunter on the layer stops to listen for a breath.
- - The smith's bell at home: a small anvil that rings at the hour the colony's first smithing job was done, and everyone who hears it works a little faster.
- - Too much air: a bellows jelly that breathes on a hunting farrier shark makes its fins glow hotter, and it bites harder until it cools.
- - The coal it carries: a dead bellows jelly leaves its heart, a coal that never goes out, which lights any stove at home without fuel for a day.
- - Working the handle: a diver who stays beside a bellows jelly for a while learns the rhythm, and their breath lasts longer for the rest of the dive.
- - Let go: a tongs eel that is hurt while it is holding a shark lets go at once, and the shark comes on angrier.
- - Hand me the tongs: a diver who carries a tongs eel's cast skin can pull a downed colonist out of a hunter's reach once a dive.
- - The tool rack at home: a rack of drowned tools that, when everything on it is in its place, makes a crafter work cleaner.
- - Too cold: a diver quenched twice in a dive goes brittle, like iron quenched too hard, and takes more from the next blow.
- - The trough at home: a quenching trough that cools a colonist who has been working the forge, so smiths do not tire in the heat.
- - Steam: a quench cuttle that passes a bellows jelly makes a cloud of steam that hides everyone inside it for a moment.
- - Pull the nails: a tongs eel that takes hold of a shod diver's foot pulls the shoe off, and the clanking stops.
- - A horseshoe for every diver: a diver shod and then lucky from a horseshoe snail in the same dive turns the shoe upside up, and the luck lasts a second time.
- - The farrier's apron at home: a leather apron that keeps the wearer from getting burned at the stove or the forge.
- - Gone fishing: on the half-day, the smith's rod leans by the door, and a diver who takes it catches one fish from the quench trough.
- - Early closing elsewhere: other drowned shops on other strata keep the same half-day, and a diver who has seen two of them shut knows the day of the week the water came.
- - A closed sign for home: a painted sign that, hung on a workshop door, gives whoever is inside a quiet afternoon once a week.
- - Its old shoe: a shoe as big as a cartwheel, cast off by the shire whale, which, hung over the door at home, brings luck to everyone who goes under it.
- - Feathers: a diver who walks beside the shire whale through the smithy picks up a pale tuft from its fins that keeps them warm on the next cold layer.
- - The horse brasses: the shire whale wears drowned horse brasses, and a diver who polishes one sees, in it, the face of the last horse the smith ever shod.
- - The drowned brewery (1060): a cask laid down in the cellar for an occasion, a name chalked on its head, tapped at last.
- - The drayman shark: it hunts the brewery yard at night, and whatever it catches it drags off like a barrel on a dray.
- - The vat whale: a vast round whale hooped like a great vat, at whose passing every cask in the cellar is tapped at once and the whole brewery smells of malt.
- - A cask for the colony: a cask laid down at home on the day the brewery is closed, to be tapped on a day of the colony's own choosing, which lifts everyone who drinks from it.
- - The cellarman's chalk: a diver who taps a cask can chalk a name of their own on a fresh one, and the next diver down taps it for them.
- - Spent grain: the mash tun's grain, still sweet, which, carried home, fattens animals faster for a season.
- - The crab's own cask: a cask crab that has rolled a firkin to every diver in a dive curls up and is a cask itself for a moment, and the hunters pass it by.
- - A beer for the bar: beer brought up from the drowned brewery can be served at the sushi bar as "the drowned best", and diners pay more for the story.
- - Racked and fined: a firkin left a few days in a cool room at home clears, and the beer in it becomes better than any the colony brews.
- - A flat pint: a froth jelly that a hunter has touched goes flat and grey, and a diver near it is a little low until they find a fresh one.
- - Head and heart: a diver in good cheer who taps a cask at the cellar shares it, and everyone within a few cells is cheered too.
- - The landlord's pull: a beer engine handle from the brewery tap room, which, fitted to a colony's bar, draws every drink with a good head and pleases whoever is served.
- - A sweet trail: a malt snail's trail lasts into the night, and a drayman shark that crosses it stops to nose at the sweetness and loses the scent of a diver.
- - Malt for the cook: a diver who carries a little malt crust home can give it to the colony's cook, and the next meal they make is sweeter and better liked.
- - A sticky floor: a diver who walks the whole malting floor in one dive gets the crust on their boots, and slips less on the brewery's flagstones.
- - Stop it up: a bung eel that a drayman shark is chasing dives head first into a cask, and the shark noses the cask for a while and forgets the diver it was after.
- - The spile and the shive: a diver who carries a bung eel's cast-off bung home can stop up a leaking roof tile with it, and that room stays dry in any storm.
- - Too tight: a diver bunged twice in a dive is stopped up so tight their breath comes short, and they move slower until it eases.
- - Boiling over: a copper cuttle that a drayman shark noses goes hot all at once, and the shark backs off scalded.
- - A brew on: at night, a copper cuttle settled in the cold copper starts a brew, and a diver who sits up with it till morning finds a fresh cask in the cellar.
- - A warming pan for home: the brewery's copper warming pan, which, slipped into a bed, keeps whoever sleeps in it warm through the coldest night.
- - The empties: a drayman shark that has hauled every diver off once in a dive goes and stacks itself by the yard gate like a crate of empties, and hunts no more that night.
- - The dray's chocks: a diver who kicks the chocks out from under the old dray in the yard sends it rolling, and any drayman shark in its way is knocked flat.
- - The drayman's whip for home: a long carter's whip that, cracked in the colony yard, sends pack animals on at a trot for the day.
- - The charabanc: after the beanfeast the divers are taken on the works outing, and the next layer down is reached without the wait.
- - Speeches: the diver with the best social skill at the beanfeast makes a speech, and everyone there likes them a little more.
- - The brewer's toast for home: a toast glass engraved with the brewery's name, which, raised at a colony feast, lifts everyone's mood a little higher.
- - The vat's echo: for the rest of the dive after the vat whale passes, a diver who knocks on any cask hears whether it is full or empty, and finds the untapped ones first.
- - Lees: the vat whale leaves a cloud of sweet lees behind it, and any creature that swims through it is drowsy for a while.
- - A brewery stave for home: one oak stave from the great vat, which, set in a colony's dining room, makes every meal there taste a little better.
- - The drowned dairy (1070): a cheese pressed and wrapped in cloth for somebody, a name on its paper label, unwrapped at last.
- - The milkmaid shark: it hunts the dairy at night, and a diver it catches is left as tired as if they had done the morning milking.
- - The herd whale: a vast whale mottled black and white like a dairy cow, at whose passing every pail in the dairy is full of milk again.
- - A cheese for the bar: a cheese unwrapped in the drowned dairy can be brought up and served at the sushi bar as a sweet course, and diners who eat it talk about it for days.
- - The dairymaid's stool: a three-legged milking stool from the dairy floor that, set by a colony's animal pens, makes milking quicker and the animals calmer.
- - Butter stamps: each butter cuttle carries the pattern of a different farm's butter stamp, and a diver who collects them all learns the name of every farm the dairy served.
- - Butter for the bar: a diver who has made butter with the churn crab brings a pat up, and the sushi bar's next fried dish is the better for it.
- - Turned: a churn crab that a milkmaid shark bumps against turns the shark round and round until it is dizzy and swims off the wrong way.
- - The churn for home: the dairy's old plunger churn, which, set in a colony kitchen, lets the cook make butter that makes every meal finer.
- - Skimmed: a diver who is the cream of the crop and is caught by the milkmaid shark is skimmed off, and the cheer goes out of them at once.
- - The top of the milk: the first diver down each dive who meets a cream jelly gets the top of the milk, and their first meal at home is better liked.
- - A cream jug for home: a little lustre cream jug from the dairy, which, set on a colony's table, makes visitors think better of the colony.
- - A skimming ladle in the dairy that a diver can lift the cream off with, a small one-off gift of milk for home
- - A dairymaid's stool by the churn: sitting on it a while slowly restores a tired diver's rest
- - The cheese press could groan at a set hour, and every cheese crab nearby turns towards it
- - A whey pail by the drain: a diver can fill a flask of whey to bring home, a mild hangover cure for the colony
- - The dairy drain itself as a feature: dropping something down it brings it back up somewhere else in the stratum
- - A milk-churn race at dawn between two churn crabs, with divers able to cheer one on for a small joy bet
- - Two divers who reach a butter cuttle together could make up properly: a shared good opinion thought for the pair
- - A butter-pat stamp on the butter-worker: pressing it leaves a little decorated pat of butter to bring home as food
- - The milkmaid shark could be soothed by a diver carrying cheese from the press, like the parlour shark and its cone
- - A milking stool the shark always returns to: a diver who sits on it first leaves the shark nowhere to work
- - Milk pails on hooks that, knocked over, distract the milkmaid shark for a while with the spilt milk
- - A diver milked dry several times in one dive could earn a wry thought, "milked for all I was worth"
- - A dairy bell that rings at the milking hour and can be heard from the hold, so divers know to make for the press
- - The separator handle could be turned by a diver to split a stack of milk into cream and skim for the kitchen at home
- - At the finale, the herd could be heard lowing far off as the last cheese is unwrapped
- - The herd whale could leave a bell from its collar on the dairy floor, a one-off gift to hang at home
- - After the herd has come in, the cheese press could be found with one fresh cheese in it, labelled for the colony
- - A later stratum could hold the farmhouse kitchen where the cheeses were meant to be eaten
- - The drowned ropewalk: a bell rope among the sixteen coils that, laid out, rings a bell somewhere far above
- - The ropemaker shark walks backwards the length of the shed paying out yarn, and a diver caught in the yarn is twisted round
- - A coil of rope for home that a colonist can use once to pull a downed friend out of danger
- - The bell rope among the coils: laying it out rings a bell somewhere far above, heard on the home map
- - A diver could walk backwards down the whole walk like the spinners did, for a little Moving skill or a thought
- - A coil of rope brought home could be hung by a door and used once to haul a downed colonist to safety
- - The yarns could be remembered: a log of tales spun in the ropewalk, read out by the finale's gift at home
- - Two divers spinning side by side could lay their yarns together into one stronger tale, a bigger thought for both
- - A hank of hemp brought up from the walk could be spun into cloth at home
- - A twine jelly could tie two divers together on a line, so if one is downed the other drags them along
- - Bundles of twine brought home could be used once to make a stack of anything haul as one load
- - The knot cuttle could untie the bundles again, as a mild trickster at night
- - A tub of oakum brought home could seal one storeroom door, slowing rot inside it for a season
- - The oakum snail could stop up the ears of a diver who has heard too many yarns, sparing them a bad thought
- - The ropemaker shark could be slowed by oakum-tarred boards, a way out of its danger
- - A hawser brought home could be fixed to a wall so a downed colonist nearby is pulled indoors once a season
- - Two hawser eels together could haul a whole sunk crate up from under the boards, a small cache of rope and tar
- - The ropemaker shark could try to take the hawser eel's catch, so the haul is a race at night
- - The colony could collect the knots it has been shown, eight in all, with a small reward when every knot is known
- - A diver who already has the knot could teach it to another at home, passing the hediff on once
- - The ropemaker shark's danger could be escaped by a diver who knows a slip knot
- - A diver wound up next to a friend could be cut loose by them at once, for a small opinion boost
- - The yarn the shark pays out could be gathered afterwards, a hank to take home
- - The ropewalk's hour could be the dinner bell at noon, when the spinners all stopped and the shark stops with them
- - The gate bell could be heard on every layer above, telling divers elsewhere in the cesspit what time it is
- - Pay day: on the seventh dive to the ropewalk, knocking-off time could come with a small packet of silver
- - The finale gift could be the gate bell itself, rung at six at home
- - The bell the whale rings could be the parish clerk's tenor bell, rung at last by the bell rope among the coils
- - The finale gift: a coil of the colony's own rope, which once a season can haul a downed colonist home from a caravan
- - A later stratum: the drowned church tower the bell rope was made for, its bells still hanging
- - The drowned apiary: telling the bees, the old custom of telling the hives the news, as its hour
- - A jar of the apiary's honey could sweeten a meal at the sushi bar, as the cathedral salt does
- - The queen shark could be followed by a swarm that scatters when smoked by the smoke jelly
- - Telling the bees: at the apiary's hour, a diver tells the skeps the colony's news (a recent death, birth or wedding) and the hives answer
- - A diver who opens the bees' own jar could put it back for the hungry gap, and be thanked by the whole garden
- - Honey from the apiary at the sushi bar, a drizzle that turns any plate sweet
- - A bit of drowned comb brought home could be set into a wall, making that room a little more beautiful
- - Several divers watching the same comb crab could build a whole hexagon together, a group thought
- - The hive whale could leave a great slab of comb on the paths, food for the whole dive
- - The queen shark's sting could miss a smoked diver entirely, the way smoked bees do not sting
- - A beekeeper's smoker brought home could calm one angry animal once a day
- - The veil on the nail by the door: a diver who puts it on is shielded from the stings for a dive
- - A pot of propolis brought home could be rubbed into one piece of furniture, raising its beauty for good
- - Propolis on a wound, the old remedy: a hurt diver near the snail could be kept from infection
- - A polished diver at the skeps could be mistaken by the bees for the beekeeper and handed an extra jar
- - Several divers humming together near the drone eels could make the whole garden hum, waking the skeps
- - A diver humming like a hive could calm the queen shark the way the drone's hum calms a colony
- - The hive whale's passing could be heard as a hum on the home map, a sign the apiary is near the top of the roll
- - A swarm cuttle could gather in the divers themselves when the queen shark comes, all in a ball round the skeps
- - Pollen gathered by the cuttle could be brought home as a pinch of colour for the kitchen
- - A diver who is gathered in and bundled (the ropewalk's twine jelly) could carry the whole heap home in one go
- - Honey on a sting, the old cure: opening a jar at the skeps could take the swelling down at once
- - A diver stung many times in one dive could become immune for the rest of it, like an old beekeeper
- - Telling the bees at the apiary's hour could send the queen shark back to the hive for the night
- - Telling the bees real news: name the colony's most recent death, birth or wedding from the game's records
- - If the bees are not told for several dives running, the skeps could fall silent and the jars harder to find
- - The finale's gift could be a little skep for home that hums when there is news to tell
- - The hive whale could leave a trail of drifting comb behind it that divers can gather as a little honey to bring home
- - A swarm that follows the whale for the rest of the dive, so the swarm cuttles gather nothing while it is near
- - Opening the last of the sixteen jars could ring every skep at once and bring the finale on early
- - The drowned canal lock: a windlass eel that winds the paddles up so the water rushes, a towpath horse-whale, and sixteen narrowboats waiting at the top gate to be let through
- - The lock-keeper's hour: at a set hour the keeper's horn sounds and the next boat in the ledger is let through
- - The little skep could be told bad news too: if a colonist died that day, it falls silent until morning
- - The windlass crab could teach a diver to wind: a boost to work speed with handles and levers, or to Manipulation, for a while
- - The legger eel, swimming on its back, could carry a tired diver along: rest restored for whoever lies back and lets it walk them through
- - The lock-keeper's hour: at a set hour the keeper's horn sounds, the gates open for one more boat, and the paddle shark is swept back by the rush
- - A windlass for home as the finale's gift: hung by the door, and whoever turns it of a morning digs quicker that day
- - The navvies: a ghostly gang that digs a short trench of spoil on the layer, with picks and barrows, gone by morning
- - Lock-keeping as a skill: a diver who lets several boats through on one dive could earn a lock-keeper's badge that raises Mining XP a little
- - A diver who is braced could shake off the paddle shark's drag once, being wide awake
- - At night the sluice jelly's rush could carry loose things along the chamber, the opposite of the apiary's swarm cuttle
- - A cold-water plunge at home: a lock-keeper's pail given at the finale, braced on the first dip each morning
- - Puddling as work: divers who tread the clay together on the lock bed could seal a leaking chamber and raise the water for the next boat
- - A diver mauled by the paddle shark could be found by the puddle snails first, poulticed where they fell
- - The towpath horse: a patient ghost of a boat horse at the lock with its brasses, that a diver can lead a little way for comfort
- - A legging song: two divers legging together at night keep time and both get a little recreation
- - A drowned tunnel mouth as a second feature, dark inside, where a legged diver can see a little further in the dark
- - The towpath horse could pull a heavy load home for a diver: CarryingCapacity for a while (check the ropewalk first)
- - Boat cabin cooking: a dish cooked by someone with a hip on the tiller could carry a small "cooked on the move" mood for whoever eats it
- - The painted water can: a feature-side find of roses-and-castles ware, one per dive, for the colony's shelves
- - The tiller cuttle steering the paddle shark away: a diver near one at night is harder for the shark to reach
- - The lock-keeper's hour could wind the paddles shut, so the paddle shark has no rush to drag anyone into until the next night
- - A diver dragged under three times in a dive could be washed up at the lock gates, which counts as standing there for a boat
- - Lock-keepers' lifebuoys on the chamber wall: a second, rarer feature a diver can throw to a dragged colonist to clear the hediff
- - The finale's gift for home: the lock-keeper's horn, which sounds at nine each morning to start the working day
- - Each boat let through could leave a small toll coin in the ledger box, a little silver for the colony at the finale
- - A boat that comes down the flight at dusk, the other way, with a lantern on its cabin roof, that divers can wave through
- - Roses and castles: a diver who sees the painted whale could bring home the knack of the boat painting, a little Artistic boost for a while
- - The finale could bring every drowned boat up the flight at once, a procession through the gates in the night
- - The lock-keeper's horn for home: it sounds at nine, and anyone dragged down by a bad mood that morning is lifted a little
- - The drowned pigeon loft: sixteen racing pigeons that never came home, clocked in at last on the old racing clock, one per diver
- - A fancier's hour: at a set time the fancier rattles the corn tin and the birds come down to the trap
- - The loft's finale gift: a pigeon basket or a racing clock for home, that ticks once a day for whoever is waiting for someone
- - The peregrine shark stoops from above: a diver standing under a roof or by the loft could be safe from it, the first danger that cares about cover
- - The cooing eel calls a lost thing home: one item the colony has lost or left behind on an earlier dive turns up at the loft
- - The basket cuttle could carry a message up to the surface: a letter to home that gives everyone at the colony a small lift
- - Pigeon grit for home: a little sack of loft grit that, added to a meal, keeps it from giving anyone food poisoning (check the chemist first)
- - The grit crab's sorted pile could hold one lost ring from an old race, a small find for the colony's shelf
- - The squeakers: young birds in the nest boxes that a diver can feed by hand, a small comfort at the loft
- - A down pillow for home: stuffed from the loft's moulted feathers, a bed it lies on gives a small comfort thought
- - The down jelly could settle on a downed diver and keep them warm, so nobody freezes while waiting to be carried
- - The moult: once a dive feathers drift down through the loft like snow, and anyone watching gets a little recreation
- - A colony bird: a diver with a fancier's hands could bring home a real pigeon from the loft, a tame animal that comes back to its box
- - The race ring for home: a little aluminium ring with a number on it, worn on a cord, which makes its wearer easier to find when lost
- - Animals at home could greet whoever has the fancier's hands, a small mood lift when a pet comes to them
- - The stragglers' call could also bring a diver who has wandered far from the others back toward them, a gentle pull for the lost
- - At home, colonists with family on the dive could feel the call too, a small lift at the same moment
- - The cooing eel falls silent when the peregrine shark is near, a warning the divers learn to listen for

## Done

### Round 521, the cesspit on the world
Built: Cesspit.cs. CesspitWorld (a WorldComponent, saved `osCesspitTile`) chooses one coastal ocean tile per world
once the colony has a home: by a breadth-first walk out from home, a random one (by the world's seed) of the first
forty that are 4 to 25 tiles away, else the nearest; and stands the world object OS_Cesspit (CesspitSite, a MapParent;
whirlpool art World.png and WorldIcon.png from CesspitArt.py) on it. Its map (OS_CesspitSurface: GenStep_CesspitSurface
then FindPlayerStartSpot) is crystal water everywhere (OS_CrystalWater: cloned at startup from WaterOceanShallow,
tinted green, waded) with five to eight small sand patches only near the edges. A caravan on a land tile beside it
has "Wade out to the cesspit" (it enters from the edge, drafted; a letter the first time). The map lasts while the
colony's people or buildings are there. Sea.IsSeaMap says no for it (no swells, tsunamis, surfacing sea life,
leviathans) and none of Open Seas' own incidents fire there (IncidentWorker.CanFireNow; OS_Pit... ones excepted).
Defs: Source/staged/files/Defs/Cesspit.xml.
Check: start a game by the sea; within an hour of game time a whirlpool shows on an ocean tile near home (the log
says which tile). Form a caravan, walk to a land tile beside it: the button, the map, the letter. The water should
look clearer/greener than ordinary shallow water (the tint is a guess: the water shader may ignore it).

### Round 522, the cesspit's fish, part 1
The five fish of the crystal shallows are in, as ordinary fish items named `Fish_Pit_*` (`Defs/Cesspit.xml`), so FishKinds makes their swimming animals, Specialties their sea dishes and the sushi bar its recipes like any other fish:

- **glass minnow** (3.4 silver): so clear its spine shows through; shoals of 6 to 12; taken with a blade.
- **prism perch** (4.6): violet back, cyan sides, gold belly, white bars, spiky dorsal; a small predator; harpoon.
- **sunsucker** (5.6): a round gold flatfish freckled with pale light that lies on the sand; harpoon.
- **crystal ribbon** (6.6): a long clear ribbon with a white line and a fin the whole way along; blade.
- **bubble carp** (5.0): puffed pink carp freckled with bubbles, fan tail, two whiskers; blade.

Each is drawn by hand (`FishArt.Known` specs; east, south and north textures under `Textures/OpenSeas/FishAnimal`, item icons under `Textures/OpenSeas/Cesspit/Fish`) with its own `FishKinds.TraitOf` line.

`CesspitFish.cs`: a map component keeps the cesspit's surface stocked with about eighteen of them (a fresh map all at once, then a shoal or a pair every half hour, out of colonists' sight), cheaper ones commoner. `FishSwim.PickFor` gives the cesspit only its own fish and leaves them out of every other map; floating dead fish in crystal water are taken aboard like at sea. They are ranked apart in `FishTiers` (fine under 4.5 silver, rare above) so they do not push the sea's fish down, and the catch board says they swim only in the cesspit. `CesspitFish.For(map)` is where each deeper layer will name its fish.

### Round 523, layer 1 and the dive
The cesspit has its own way down (`CesspitDive.cs`):

- A colonist standing in crystal water on the cesspit's surface gets **Dive into the cesspit**: down to layer 1, with every selected colonist standing in crystal water. There is no choice of where. Diving.cs never offers itself on the cesspit, because crystal water is not the sea's water.
- **One layer at a time**, a pocket map (100 by 100) made fresh on the way down and **destroyed as soon as no colonist is left in it**, with everything in it. It also goes if every diver in it dies. Divers from the surface can join the party at layer 1 and nowhere deeper; the button says why when the party is deeper.
- **Surface**: after every arrival in a layer, a diver waits a minute (3600 ticks, a minute at normal speed); the button counts the seconds down. From layer 1 the chosen divers come up into the crystal water over where they were. From deeper, the whole party comes up together into a newly made copy of the layer above, the layer they left is destroyed, and the minute starts again (this is in place for when the hole arrives).
- **Layer 1, the drowned garden** (22°C): pit silt with drifts of weedbed and pit shingle (the game's sand, soil and gravel tinted and renamed at startup), a rough wall of rock all round, a few boulders, and an open shingle circle in the middle where the hole will go.
- `CesspitLayers` holds each layer's name and pressure (from the layer table), and finds which layer a map is from its generator (`OS_CesspitLayer<N>`).
- A letter the first time anyone goes down explains the rules (nothing is kept; a minute to get their breath).
- New buttons drawn for diving and surfacing (`DiveDown.png`, `DiveUp.png`, in `CesspitArt.py`).

### Round 524, the hole and layers 2 to 7
**The hole and layers 2 to 7, and the unbottom past them** (`CesspitDive.cs`, `Defs/Cesspit.xml`):

- **The hole** (`OS_PitHole`, class `CesspitHole`): a 3 by 3 hole in the middle of every layer, drawn as dark water spiralling down inside a ring of pale glassy stones (`Hole.png`). It cannot be destroyed or claimed. Its inspect line names the layer below and its pressure.
- **Down the hole**: on the hole, and on any diver standing within 9 cells of it. The whole party goes down together, and everyone on the layer has to be gathered at the hole first; the button names who is missing (a downed colonist has to be carried). They land a little way off the next layer's hole, the layer above is destroyed, and each diver's minute before surfacing starts again.
- **Each layer is its own place**, laid out from its GenStepDef: a main floor with drifts of two others, a rock wall all round, boulders, spires and vents. Six new floors were made at startup: glass sand, dark silt, vent crust, bone sand, mirror floor and abyssal stone.
  1. the drowned garden, 22°C: silt, weedbeds, limestone
  2. the glass forest, 14°C: glass sand with 45 marble spires
  3. the twilight shelf, 4°C: dark silt, slate, thick walls
  4. the brine vents, 48°C: dark silt and abyssal stone, granite, rings of vent crust round nine vents
  5. the pressing dark, 1°C: abyssal stone and slate, walls leaning in close
  6. the bone choir, 6°C: bone sand among limestone with marble spires
  7. the mirror floor, 10°C: mirror floor and glass sand, open, with marble
  8. and on, **the unbottom**, 0°C: black stone, slate and spires, every hole opening on another, pressure rising by one a layer
- **A letter for each new deepest layer**, describing it. The colony's deepest layer is saved.
- Surfacing from any depth already works layer by layer (round 523): the whole party comes up into a new copy of the layer above and waits a minute there.

### Round 525, pressure and drowning
**Air and pressure** (`CesspitBody.cs`, three hediffs in `Defs/Cesspit.xml`):

- **Air.** On a layer nobody breathes, unless they can breathe water (Ocean Overhaul's reckoning, through a new public `Diving.BreathesWater`); fish and mechanoids are left alone. "Holding breath" fills from 0 to full over the diver's air: 10000 ticks (about four hours) plus what their gear carries. It is used a sixth faster for every point of pressure past 1. Its label shows the air left. At 60% used it warns, and it hurts from 85%.
- **Drowning.** With no air left, "drowning" grows and kills in about an hour and a half. It passes in a few hours once they breathe. Breath comes back the moment a diver comes up into the crystal water, and the breath hediff takes itself off anyone who is out of the layers some other way.
- **Pressure.** What a diver can stand is 1, plus 0.5 for the Tough trait, plus their gear's. Past the layer's pressure, "crushing pressure" grows: about ten hours to death at 1 past, under two at 5 past. It goes through ringing ears, pressing, bleeding at the ears and crushed, and eases over a day or two once they are up. Its label shows the pressure here and what they stand.
- **PitGear**, a mod extension for apparel (`pressure`, `air`, and `warm` and `cool` for the temperature round), is what the pit suits will carry.
- **The buttons say it.** Dive, Surface and Down the hole now list each colonist's air left and the pressure they can stand. Down the hole also gives the pressure below, how much faster air goes there, and how many minutes of waiting the way back up will take. The arithmetic of a deep dive is in front of the player before they go.
- Bare, a party can do layer 1 easily and layer 2 just about. Layer 3 needs more air, and layer 4 needs more air and something against the pressure.

### Round 526, temperature by layer
**The water's temperature** (`CesspitBody.cs`, two hediffs in `Defs/Cesspit.xml`):

- Each layer's water has its own temperature: 22, 14, 4, 48, 1, 6 and 10°C down the named layers, and 0°C in the unbottom. `CesspitLayers.Temperature` reads it from the layer's generator.
- **In the water, clothes are soaked.** A diver's comfortable range is their race's own, plus only half of what their clothes add. Pit gear's `warm` and `cool` count in full. Water takes heat away four degrees sooner than air, and scalds two degrees sooner.
- Past that, **pit chill** (shivering, numb, going blue, freezing) or **scalding water** (flushed, scalded, blistering, cooking) grows with every degree, kills at full, and passes in most of a day once the diver is out.
  - An ordinary colonist in light clothes feels layer 2 a little.
  - Layer 3 chills them to death in about four hours, which is about their air.
  - The brine vents (48°C) cook them in about three.
  - A parka helps in the cold layers; nothing ordinary helps at the vents.
- Every diver's status line (on Dive, Surface and Down the hole) now says when the water is too cold or too hot for them, and by how many degrees. Down the hole names the water temperature below.

### Round 527, pit suits and countermeasures
**Pit gear** (`Defs/Cesspit.xml`; `PitGear` now also counts on hediffs, `CesspitBody.cs`). Every piece's description ends with what it is worth in the cesspit, added at startup from its PitGear.

| gear | slot | in the cesspit | made at | research |
|---|---|---|---|---|
| air bladder | belt | air +2 h | crafting spot, tailoring benches (30 leather) | none |
| air tank | belt | air +5 h | machining table (40 steel, 2 components) | Machining |
| pit helmet | full head, overhead | pressure +1, air +1 h | machining table | Machining |
| pit suit | middle and outer | pressure +1.5, warmth +8° | tailoring benches (70 cloth, 30 steel, 2 components) | Complex clothing |
| deep pit suit | middle and outer | pressure +3.5, warmth +18°, cooling +6° | machining table (plasteel, steel, cloth, 4 components), crafting 8 | Fabrication |
| abyssal pit suit | middle and outer | pressure +6.5, air +2 h, warmth +25°, cooling +15° | fabrication bench (plasteel, uranium, 2 advanced components), crafting 12 | Powered armor |
| heated liner | on skin | warmth +20° | tailoring benches | Electricity |
| cooled liner | on skin | cooling +25° (made for the brine vents) | tailoring benches, with silver | Electricity |
| pressure charm | used | pressure +1 for a day | 6 prism perch and 8 jade, crafting spot | none |

- **Tiers line up with layers** (base 1, Tough +0.5):
  - pit suit: layer 2
  - pit suit and helmet: layer 3
  - deep pit suit and helmet: layer 4
  - with a charm: layer 5
  - abyssal pit suit and helmet: layer 7 (8.5)
  - after that the unbottom slowly crushes even them, a point more a layer
- The belt slot makes the bladder and tank a choice, and the on-skin slot makes heated against cooled liner a choice.
- **The pressure charm** is the first thing made from a cesspit fish: a hediff (`OS_PitCharmed`, a day) carries the PitGear, so food and drink can do the same later.
- Worn looks reuse the game's own parka, power armor, helmet and shirt pictures, tinted. Item icons are drawn in grey so the same tint colours them (`CesspitArt.py` `gear`).

### Round 528, the cesspit's fish, part 2
**The fish of layers 1 to 4**: sixteen fish, each drawn by hand (`FishArt.Known`, every view checked), with its own `TraitOf` line and an item in `Defs/Cesspit.xml`:

- **1, the drowned garden**: velvet ray (7.2, a plum ray with a nap like velvet), coral-eye snapper (6.6, a great gold eye), sleepy grouper (8.6, huge and mottled, alone), weed sprite (6.0, little green frills in flocks).
- **2, the glass forest**: shard pike (11.2, barred like broken glass, a striker), mirror gar (10.2, a silver needle with a bill), bellfish (12.4, round and brassy, rings on the spires), hollow cod (9.6, half see-through).
- **3, the twilight shelf**: lumenfish (15.2, dark blue dotted with its own lights), lamp-jaw (17.4, all mouth, with a lamp on a whisker), frost hake (13.0, cold-blooded and frosted), ghost sole (14.2, pale on the dark slate).
- **4, the brine vents**: ember goby (18.2, black with glowing orange specks), vent eel (22.4, rust red saddled with yellow, bites), ash tetra (19.0, grey with one red line, in big shoals), boiling bream (24.6, red as if cooked, beaded with bubbles).

Each layer is stocked with its own four as soon as it is made (about eighteen, on the open floor, out of sight of the divers), cheaper ones commoner (`CesspitFish.Layers`, `For`, `Swims`). Value rises with depth. Rarity is by price: under 4.5 fine, under 14 rare, 14 and up legendary, so the twilight shelf's and the vents' fish are the first legendary fish a colony can catch on purpose. The catch board says which layer each swims in.

### Round 529, the cesspit's fish, part 3
**The fish of layers 5 to 7 and the unbottom**: thirteen more, drawn and checked like the rest (`FishArt.Known`, `FishKinds.TraitOf`, items in `Defs/Cesspit.xml`). Every one is legendary by price.

- **5, the pressing dark**: blind maw (30.4, pale, eyeless, a mouth wider than itself), needle angler (34.2, thin and black with glittering chin threads), inkwing (32.0, ink-black, wing-wide fins freckled violet), hush ray (36.0, a great silent black ray).
- **6, the bone choir**: chorister (42.0, tall and ivory, humming in choirs), bone carp (40.0, barred where its ribs are, like its own skeleton), marrow eel (46.0, pink and cream, lives inside the white stones).
- **7, the mirror floor**: twinfish (52.0, the same above and below, always in pairs), glassjaw (58.0, a clear predator with a glass-trap jaw), pale sole (55.0, the one thing there with no reflection).
- **The unbottom**, every layer past the seventh: starless eel (76.0, black with a few white specks), crownfish (86.0, deep purple with a crown of gold-tipped spines), unbottom drifter (96.0, a slow flat fish mottled with glowing teal, the dearest fish of the cesspit).

`CesspitFish.Layers` now covers all seven layers and `Unbottom` every layer past them. The catch board says "the unbottom (below layer 7)" for those three. With this, every layer of the cesspit has life of its own: 5 fish in the shallows and 29 below, 34 in all.

### Round 530, the cesspit's plants
**The cesspit's plants**, one to a layer (`Defs/Cesspit.xml`; laid out by `GenStep_CesspitLayer`, art in `CesspitArt.py` `plants`):

| layer | plant | harvest (value, per plant) |
|---|---|---|
| 1 drowned garden | bell kelp: olive kelp hung with golden bell floats | bell kelp (5, 6) |
| 2 glass forest | glass kelp: clear cyan ribbons | glass kelp ribbon (8, 6) |
| 3 twilight shelf | snow anemone: white, ice-blue tips, closes like a fist | snow anemone (12, 4) |
| 4 brine vents | smoke fern: grey fronds with glowing orange tips | smoke fern tips (16, 5) |
| 5 pressing dark | ink moss: black mounds speckled violet | ink moss (22, 6) |
| 6 bone choir | choir lily: ivory trumpets that hum | choir lily bulb (28, 3) |
| 7 mirror floor | mirror pearlweed: silver stems beaded with pearls | mirror pearls (36, 4) |
| unbottom | deep lantern: a dark stalk with one glowing teal bulb | deep lantern bulb (50, 2) |

- Wild only: there are no sow tags, so they cannot be planted anywhere, and they grow nowhere but their layer. Each layer is made with nine patches of its plant already grown, ready to harvest (the middle round the hole is kept clear). The plants never blight, need no light, and do not die leafless in the cold layers.
- The harvests are raw plant food (`PlantFoodRaw`, vegetable), so ordinary meals can already use them. They are the ingredients the pit sushi counter's plant recipes will need (item 13: the first fish imagined opens five recipes that use them).
- Three drawn variants of each plant, and an icon for each harvest.

### Round 531, the pit sushi bar unlocked
**The pit sushi bar, unlocked** (`PitBar.cs`; defs at the foot of `Defs/Cesspit.xml`):

- **The unlock**: once the colony's bars have served 50 plates between them, or any bar reaches a reputation of 60, a letter ("A bar for the cesspit") says word has come back of a sea where the fish are like no others. It checks every in-game hour, once, and the unlock is saved. `PitBar.Progress()` gives the line for a readout.
- **Hidden until then**: both buildings are kept out of the build menu (`Designator_Build.Visible` postfix) until the unlock.
- **The pit sushi bar** (`OS_PitSushiBar`): a port of the old bar. It is the same `Building_SushiBar` (host, diners, reviews, reputation), re-cut in the cesspit's pale stone with teal for red and a little whirlpool on the front (`PitSushiBar.png`, made from the old texture by `CesspitArt.py` `pit_bar`). It costs some silver besides.
- **The pit sushi counter** (`OS_PitSushiCounter`): a port of the old counter. Its recipe list is the old counter's (`ThingDef.AllRecipes` postfix, cached) plus any of its own. It has none yet: "none are known yet", as the user asked, until dishes are imagined.
- **Only on the cesspit's beach** (`PlaceWorker_CesspitBeach`): on the cesspit's surface map, and only on dry ground there (the sand patches at the edges), never in the crystal water.

### Round 532, seasonal biomes and day and night
Seasonal biomes and day and night, the frame (PitBiomes.cs). Each of the four layers now has a different biome for each season: spring keeps the drowned garden, glass forest, twilight meadow and vent fields; summer, autumn and winter bring the blazing reef, kelp cathedral and ice grotto (layer 1), the sunken city, whale fall and brinicle field (layer 2), the jellyfish bloom, amber trench and aurora shelf (layer 3), and the lava gardens, tar pits and sulphur springs (layer 4). Every biome has its own generator, floors, temperature and features (coral heads, kelp trunks, ice pillars, drowned columns and ruins, a whale ribcage, brinicles, amber stones, aurora crystals, black glass, sulphur chimneys, tar pools with bones), with art. Each biome has a day and a night roster; fish not on the current roster slip away from out of sight. A letter names each biome the first time a party enters it. The 12 new biomes borrow their spring biome's life for now.

### Round 533, creatures beyond fish, the art and the first ten
Creatures beyond fish, the art and the first ten (PitCreatures.cs, Source/AudioGen/cloud/CreatureArt.py). A drawing script for body plans that are not fish, in the fish's look (flat colour, dark outline, light from the upper left), with a top view and, for long bodies, a side view. Ten creatures, each an item and an animal of its own: the coral-backed crab (the reef, summer), the kelp seal (the kelp cathedral, autumn), the frostshell turtle (the ice grotto, winter; the brinicle field by day), the lamplighter octopus (the sunken city), the mourning whale (the whale fall), the rime serpent (the brinicle field, at night; it bites), the lantern jelly (the jellyfish bloom), the amber ammonite and the ironclaw sea scorpion (the amber trench; the scorpion at night), and the aurora longneck (the aurora shelf, at night). Each attacks with its own claw, sting, beak, flukes or fangs. A biome with fewer than four of its own creatures is filled out with its spring biome's life; the info card says where and when each lives.

### Round 534, hostile life
Hostile life (PitHunt.cs). Six hunters turn on a diver they see within their sight, with a clear line to them, and hunt that diver until one is dead: the rime serpent (7 cells, 11 at night), the ironclaw sea scorpion (6, 9 at night), the lamp jaw (5, 7 at night), the glassjaw (6), the blind maw (5, by feel) and the vent eel (4). A message names the creature and the diver it saw. The info card says how far each sees. Carnivores: every little while one of a layer's wild predators goes after a smaller creature near it with the game's own predator hunt (kills and eats it), and divers nearby see "hunting".

### Round 535, night life replaces day life
Night life replaces day life (the user's confirmation, 8 Dec). Every biome's day and night rosters are now different creatures (only the lantern jelly is out at both), and the layer changes over quickly in the two hours after dusk (20:00) and dawn (06:00): up to nine of the wrong hour's creatures slip away per half hour, out of sight, and three groups of the right hour's come in. Eleven new creatures, with art (new body plans: cuttlefish, shrimp, sea spider, starfish, sea dragon): the moon cuttlefish (garden, night), ghost shrimp (glass forest, night), choir sea spider (bone choir, night), mirror starfish (mirror floor, night), unbottom wyrm (the unbottom, night; hunts divers from 13 cells at night), night moray (reef, night), kelp dragon (kelp cathedral, night), frost krill (ice grotto, night), cobble crab (sunken city, day), grave hagfish (whale fall, night) and aurora starfish (aurora shelf, day).

### Round 536, life for the lava gardens, the tar pits and the sulphur springs
The lava gardens, the tar pits and the sulphur springs have life of their own, by day and by night (three new body plans: a newt, a diving beetle, a sea crocodile). Lava: the cinder crab by day; the lava newt at night (hunts divers from 5 cells, 7 at night). Tar: the tar diving beetle by day; the tar crocodile at night, a sea crocodile from older seas (hunts divers from 7 cells, 10 at night). Sulphur: the brimstone shrimp by day; the sulphur bell, a stinging jellyfish, at night. Every one of the twelve new biomes now has at least one creature of its own by day and one by night.

### Round 537, landmarks per visit
Landmarks per visit (PitLandmarks.cs): one or two rolled fresh every time a layer is made (three possible from layer 5), away from the hole and each other. A wreck (a broken hull of timbers, planked inside, with salvage: silver, steel, components, medicine, sometimes gold); an air pocket (a diver standing in it breathes again, their air comes back and drowning eases; likelier deeper); a nest (clutches of pit eggs, a new egg ingredient, guarded by two or three of the biome's own predators, who turn on anyone within five cells); a lair (from layer 2: a ring of rock round a floor of bones with a rare or epic hunter of divers in it, the biome's own if it has one, with gold, silver and sometimes a pit charm). Each is found when a colonist first comes within ten cells of it, with a message saying what it is.

### Round 538, night below
Night below (PitLight.cs). A layer's light now follows the cesspit's day: full by day, fading from 19 to 21, dark at night, back from 5 to 7. Deeper is darker by day too (a little less light each layer) and tinted blue-green. The aurora shelf, the lava gardens and the jellyfish bloom glow on their own, so their nights are never black. Things glow: aurora crystals (green), black glass (orange), sulphur chimneys (yellow), brinicles (pale blue), deep lanterns (teal) and the hole itself (so divers can find their way back in the dark). Divers on a layer get a message when night comes down (the day's life slips away and the night's comes up, some of it hunting) and when it lifts.

### Round 539, seasons for the deep layers
Seasons for the deep layers. Layers 5 to 8 now change with the seasons like the first four: their old biomes are spring's, and each has three more, none like the others. Layer 5: the glowing curtain (living chains of violet light), the brine lake (a lake of heavy brine on the sea floor) and the sponge cathedral (glass sponges like pillars). Layer 6: the ship graveyard (wrecks in heaps and rows), the kraken's garden (great tentacles out of the floor) and the pearl beds (giant clams). Layer 7: the prism caves (crystals that split the light), the fossil bed (slabs of shells and bones) and the fallen stars (glowing meteor stones on silver dust). The unbottom: the leviathan's road (a worn trench and bones), the hollow moon (cratered grey dust) and the black maw (great teeth, warm water, tar). Eight new features with art (three of them glow), two new floors (brine pool, moon dust), and the three glowing biomes are never black at night. Their life is borrowed from spring's until their own comes (To-build 22).

### Round 540, life for the deep biomes of layers 5 and 6
Life of their own for the six deep biomes of layers 5 and 6, day and night (To-build 22, half). The glowing curtain: the veil jelly by day, the cloak squid at night. The brine lake: the brine shrimp by day, the brine leech at night (it goes for divers within 4 cells, 6 at night). The sponge cathedral: the lattice crab (it wears sponge) by day, the glass octopus at night. The ship graveyard: the barnacle turtle by day, the wreck conger at night (5 and 7 cells). The kraken's garden: krakenlings by day, and at night the kraken itself, an octopus bigger than a boat that hunts divers from 9 cells, 12 at night. The pearl beds: the pearl starfish by day, the pearl nautilus at night. Twelve new creatures with art, made as colour and shape variants of the existing body plans.

### Round 541, life for the deep biomes of layers 7 and 8
Life of their own for the six deep biomes of layers 7 and 8, day and night (To-build 22 done; a new body plan, the trilobite). The prism caves: the prism mantis shrimp (it punches, 3 cells) by day, the comb jelly at night. The fossil bed: trilobites by day, the mosasaur at night (a sea reptile as long as a boat; hunts divers from 8 cells, 11 at night). The fallen stars: the comet crab by day, the star whale at night (a whale the colour of the night sky with stars along its back). The leviathan's road: the bone sea scorpion by day (5 and 7 cells), and at night the leviathan itself, black and gold, the biggest thing in the cesspit, which sees divers from 10 cells, 14 at night. The hollow moon: the moon sea spider by day, the moon jelly at night. The black maw: the maw newt by day, the black gulper at night (mostly mouth; 6 and 9 cells). Every one of the cesspit's 32 biomes now has life of its own by day and by night; 51 creatures that are not fish.

### Round 542, Bank and Imagine, imagined dishes
Bank, a world cook, arrives at the pit's surface once the pit sushi bar is unlocked and built. Bank Tidewell joins as a colonist with Cooking 14 and a burning passion, and a letter announces the arrival.
Bank's Imagine button targets a cesspit creature's corpse within 10 cells. Each kind can be imagined three times, and the button waits five days between uses.
Every cesspit creature gets three imagined dishes, made at runtime from three patterns. Each one has its own name, and that name uses a cesspit plant chosen by the creature.
The pit counter gets three bills: first, second and best. Each stays hidden until something has been imagined to that tier, and only the creatures imagined that far can go in.
Second dishes also take a pit harvest. Best dishes take a harvest and eggs, and they need Cooking 12.
Art: three dish plates and the Imagine button.

### Round 543, Checkpoints: plant dishes and general pit dishes
Checkpoints: the first thing Bank imagines opens five plant dishes at the pit sushi counter, made only from the cesspit's own plants. They are bell and glass salad, snow anemone sorbet, smoke fern rolls, choir lily broth and deep lantern fritters, and a letter lists them.
Every three imagined dishes opens a general pit dish that any creature of the cesspit can go into, with a letter that names the next one. Eight are made so far, at 3 to 24 dishes: pit chowder, pit hand rolls, layer platter, pressure hot pot, unbottom stew, lantern-lit omakase, pressure-cured fillet and the whole pit.
The general dishes' creature slot is filled at load with every cesspit creature, and their bills stay hidden until the checkpoint is reached.
Art: thirteen new dish textures.

### Round 544, Second creatures for the reef, the kelp and the ice
A second day creature and a second night creature for the blazing reef, the kelp cathedral and the ice grotto, all drawn.
The reef gets the mimic octopus by day, and by night the reef prowler, a white-tipped shark that hunts divers.
The kelp cathedral gets the helicoprion by day, a shark from before the dinosaurs with a spiral saw of teeth in its jaw. By night it gets the wolf eel.
The ice grotto gets the tusk whale by day, a narwhal-like whale with one spiral tusk. By night it gets the dunkleosteus, an armoured fish from before the dinosaurs that hunts divers.
Art: a new shark body plan with options for white fin tips, a tooth whorl and bone armour. The whale can now have a tusk and mottling, and each creature can be drawn at its own scale.

### Round 545, Second creatures for the city, the whale fall and the brinicles
A second day creature and a second night creature for the sunken city, the whale fall and the brinicle field, all drawn.
The city gets the archelon by day, a cart-wide prehistoric sea turtle. By night it gets the gargoyle ray, a horned ray that sleeps on roofs like a carving.
The whale fall gets the sleeper shark by day, slow and very old. By night it gets the megalodon, which hunts divers and sees them at 12 cells.
The brinicle field gets the frost ray by day, nearly invisible on the salt. By night it gets the leopard seal, which hunts divers.
Art: a new ray body plan with options for spots, horns and lights. The seal can now take colours and spots, and the shark can have scars.

### Round 546, Second creatures for the bloom, the amber trench and the aurora
A second day creature and a second night creature for the jellyfish bloom, the amber trench and the aurora shelf, all drawn.
The bloom had the lantern jelly in both its day and night lists. Night now has its own life: the lion's mane jelly and the box jelly. By day the lantern jelly is joined by the ocean sunfish, which eats them.
The amber trench gets the anomalocaris by day, the hunter of the first seas. By night it gets the ichthyosaur.
The aurora shelf gets the beluga by day. By night it gets the aurora orca, whose white patches glow green, and which hunts divers.
Art: two new body plans, the ocean sunfish and the anomalocaris. The whale can now be drawn plain, with eye patches and a tall dorsal fin, and the shark can have a long snout.
A check over every biome finds no creature in both the day and night lists. Every biome of layers 1 to 3 now has at least two of each.

### Round 547, Second creatures for the lava, the tar and the sulphur
A second day creature and a second night creature for the lava gardens, the tar pits and the sulphur springs, all drawn.
The lava gardens get the ember isopod by day, a giant sea-woodlouse with glowing seams. By night they get the magma wyrm, a red-banded serpent that hunts divers.
The tar pits get the pitch conch by day, a glossy black snail. By night they get the basilosaurus, an early serpent-thin whale that hunts divers.
The sulphur springs get the sulphur slug by day, a yellow sea slug. By night they get the scaly-foot snail, which wears iron.
Art: three new body plans, the isopod, the sea slug and the snail.
Item 18 is done: every season's biome in layers 1 to 4 has two creatures by day and two by night. Item 23 is added for the deep biomes.

### Round 548, Second creatures for the curtain, the brine lake and the sponges
A second day creature and a second night creature for layer 5's deep biomes, all drawn.
The glowing curtain gets the chain siphon by day, a ship-long string of lit bells. By night it gets the barreleye, a fish with a clear dome of a head.
The brine lake gets the coelacanth by day. By night it gets the goblin shark, which hunts divers.
The sponge cathedral gets the sea pig by day, herds of them. By night it gets the deep angler, which hunts divers with its lure.
Art: three new body plans. A general bony fish has options for lobed fins, a lure with needle jaws, or a clear dome. There is also a siphonophore chain and a sea pig.

### Round 549, Second creatures for the graveyard, the kraken's garden and the pearls
A second day creature and a second night creature for layer 6's deep biomes, all drawn.
The ship graveyard gets the goliath grouper by day, one to a wreck. By night it gets the wreck wraith, a nearly see-through ray with blue lights.
The kraken's garden gets the sperm whale by day, which hunts the kraken's young. By night it gets the colossal squid, which hunts divers.
The pearl beds get the sea otter by day, which keeps the pearls. By night they get the oarfish, a street-long silver ribbon with a red mane.
Art: a new squid body plan with eight arms, two clubbed tentacles and an option for hooks. The whale can now have round sucker scars.

### Round 550, Second creatures for the prism caves, the fossil bed and the fallen stars
A second day creature and a second night creature for layer 7's deep biomes, all drawn.
The prism caves get the prism parrotfish by day, which bites the crystal into sand. By night they get the glass squid.
The fossil bed gets the feather star by day, alive among the stone ones of its kind. By night it gets the xiphactinus, which hunts divers.
The fallen stars get the sea angel by day, little winged sparks. By night they get the nebula eel, which hunts divers.
Art: two new body plans, the feather star and the sea angel. The bony fish can now have colour bands and a beak, and the squid can have lights.

### Round 551, Second creatures for the leviathan's road, the hollow moon and the maw
A second day creature and a second night creature for layer 8's deep biomes, all drawn.
The leviathan's road gets the pilotfish by day, which swim just ahead of the leviathan's mouth. By night it gets the giant spider crab, which cleans the bones.
The hollow moon gets the dust bear by day, a sheep-sized tardigrade that is very hard to kill. By night it gets the moonfish, warm-blooded, silver and red.
The black maw gets the tooth cleaner by day, a shrimp. By night it gets the viperfish, which hunts divers.
Art: two new body plans, the spider crab and the tardigrade. The bony fish can now have a row of belly lights.
Item 23 is done: every biome in the cesspit, all 32, has two creatures by day and two by night. Item 24 is added: thirds.

### Round 552, The pit log
The pit log is a bestiary of the cesspit. Any cesspit creature that comes within 10 cells of a colonist, in their line of sight, goes into it, with a message saying where it lives and how many of the total have been seen.
A "Pit log" button on colonists in the cesspit and on every layer's hole opens the book. It lists every layer, every season's biome, and its day life and night life; unseen creatures show as ???. It also keeps the deepest layer reached.
A collector pays silver at 10, 25, 50, 75 and 100 creatures seen, and 3000 for all of them.
Art: the pit log's icon.

### Round 553, Packs and rivals
Packs: when an aurora orca or a reef prowler turns on a diver, every other one of its kind within 30 cells comes too, and the message says how many.
Rivals: six pairs of giants fight to the death when they meet in sight (14 cells). They are the sperm whale and the kraken, the sperm whale and the colossal squid, the kraken and the colossal squid, the megalodon and the mourning whale, the mosasaur and the xiphactinus, and the aurora orca and the aurora longneck. Divers get a word of it, and the loser is left to be picked over.
The day and night rivals, like the sperm whale and the kraken, meet in the hour or two when the day's life and the night's overlap at dusk and dawn.

### Round 554, Below the unbottom: the strata
Below the unbottom: every floor past layer 8 is now one of the strata, picked at random each time a party goes down and the same all year. There are three so far.
The drowned sky has a floor white as cloud. The sky ray glides over it by day, and the storm eel hunts divers at night.
The beating heart has a warm red floor that swells and settles. The bloodworm lives there by day, and the heart jelly at night.
The drowned hall is endless, with no roof and rows of statues of divers. The marble crab lives there by day, and at night the hall warden, which lies among the statues like one, hunts divers.
Each stratum has its own floor, features, plant and temperature, made by its own generator. The hole on layer 8 only says "somewhere below the unbottom" until the party arrives.
The pit log has a "Below the unbottom" section, and pit-log messages say "below the unbottom" for these creatures.

### Round 555, More strata: the library, the glass garden, the field of bells
- Three more strata below the unbottom: the drowned library (page lice by day, ink squid writing on the floor by night), the glass garden (petal angels by day, glass shard mantises by night) and the field of bells (brass crabs living in old diving helmets by day, helmet eels hunting from the bells' portholes by night).
- Six new creatures with art and stats; the shard mantis and the helmet eel hunt divers.
- Four new floor features: drowned bookshelves, old diving bells, glowing glass flowers and statues of divers (the hall's columns are now statues).

### Round 556, Thirds: the drowned sky, the beating heart and the drowned hall fill out
Thirds for the first three strata: each now has two creatures by day and two by night.
The drowned sky: featherfins (sky-blue flying fish that glide in flocks by day) and rain jellies (grey jellies whose glowing threads hang down like rain at night).
The beating heart: pulse crabs (red crabs that only take a step when the floor beats) and vein eels (blue-black eels that come up out of the floor at night and hunt divers).
The drowned hall: mosaic fish (tiled little fish that nibble the floor clean by day) and plinth octopuses (grey octopuses that stand on empty plinths as statues at night and grab divers who walk past).

### Round 557, Thirds: the library, the glass garden and the field of bells fill out
Thirds for the other three strata, so every stratum below the unbottom now has two creatures by day and two by night.
The drowned library: quillfish (thin dark fish with a pen-nib beak that trim the pages by day) and shelf morays (paper-coloured morays that hide behind the books and come out of the shelves at night to hunt divers).
The glass garden: glass snails (clear-shelled snails that polish the flowers by day) and light-eaters (dark slugs with gold fronds that drink the light out of the flowers at night).
The field of bells: rust stars (starfish that eat the rust off the bells by day) and bell ringers (huge bronze-green groupers that knock on the bells with their heads at night; they leave divers alone).
Scratchpad tool addc.py now adds a batch of creatures to every file in one go, for the rounds to come.

### Round 558, Thirds: the twilight shelf, the brine vents and the pressing dark fill out
Thirds for three spring biomes on the layers, all real deep-sea life: each now has three creatures by day and three by night.
The twilight shelf: hatchetfish (mirror-silver shoals with belly lights, by day) and sixgill sharks (big green-eyed sharks that come up at night and hunt divers).
The brine vents: pompeii worms (red-plumed worms in tubes on the hot vents, by day) and yeti crabs (white hairy-armed crabs that farm their own hair round the vents at night).
The pressing dark: fangtooths (small black fish that are mostly teeth, by day) and dragonfish (scaleless black hunters with red eye lights that see divers first, at night).
Each has a tasting note, like the older pit fish.

### Round 559, Thirds: the bone choir, the mirror floor and the unbottom fill out
Thirds for the rest of the spring layers: the bone choir, the mirror floor and the unbottom each have three creatures by day and three by night now.
The bone choir: bone-eating worms (red feathery worms growing out of the bones, by day) and chimaeras (pale green-eyed ghost fish with a venomous spine, at night).
The mirror floor: lookdowns (tall mirror-silver fish that vanish edge-on, by day) and reflections (mirror-skinned rays that lie flat as the floor at night and rise under divers; hunters at short range).
The unbottom: cookiecutter sharks (small glowing-bellied sharks that twist round plugs out of bigger things, divers included, by day) and vampire squid (red-black squid that turn their cloak inside out and light their arm tips, at night).

### Round 560, Ambushers: hidden until they strike
Ambushers (PitAmbush.cs): the reflection, the plinth octopus, the shelf moray and the dragonfish are invisible while they are calm, using the game's own invisibility hediff comp (OS_PitAmbush, not visible to the player). They cannot be seen, targeted or logged in the Pit Log until they strike.
The reflection and the plinth octopus also keep perfectly still while hidden.
When one sees a diver it comes out of hiding with its own message ("The statue beside Ana moves: it was a plinth octopus."). The reflection, the plinth octopus and the shelf moray stun the diver for a moment ("Ambush!"); the dragonfish, which sees from further off, only gives itself away.
They are revealed for good once hunting, hurt, downed or dead (FishPawn.PostApplyDamage and Kill), and hide again after a calm spell of about a game hour.
ErrorOnce ids 81223970 to 81223973.

### Round 561, Ambushers, part two: a feeling, known creatures, the tar croc and the mimic octopus
Ambushers, part two (PitAmbush.cs).
A feeling: the first time a diver comes within 10 cells of a hidden ambusher, in sight of it, they get a vague warning, once per creature ("Ana has the feeling that one of the statues nearby is not a statue."), so a careful player can pull back.
Known creatures: if the Pit Log already has the kind, the diver knows what to look for and is not stunned when it strikes ("Ana knew what to look for, and is ready.").
Two more ambushers: the tar croc lies in the tar pits as a log until it strikes; the mimic octopus, which is harmless, lies as a stone and only shows itself when a diver comes within 2.5 cells, then swims off.
Once seen, an ambusher stays visible for about a game hour before it can hide again.

### Round 562, Night thirds for the garden and the glass forest, and the reef's bobbit worm
Night thirds for the first two spring layers, and a third pair for the blazing reef: every spring biome now has three creatures by day and three by night.
The drowned garden at night: firefly squid (finger-long squid covered in blue lights; the floor sparkles with them).
The glass forest at night: flashlightfish (small black fish with lidded lights under their eyes that blink among the spires).
The blazing reef: clown triggerfish by day (black with white spots, a yellow back and an orange mouth; they guard their patch and bite) and bobbit worms at night (worms two people long buried in the sand with their jaws up).
The bobbit worm is an ambusher (PitAmbush.cs): hidden and still in the sand, a warning ("Some of the weed near Ana is not moving with the water."), and a strike with a stun at 1 cell by day, 2 at night.

### Round 563, Thirds: the sunken city, the jellyfish bloom and the lava gardens fill out
Thirds for three summer biomes: each now has three creatures by day and three by night.
The sunken city: sergeant majors (little barred fish that guard their eggs on the walls by day, darting at divers) and spanish dancers (red sea slugs that dance up and down the streets at night).
The jellyfish bloom: men o' war (blue-purple floating colonies with ship-long stinging threads, by day) and leatherbacks (the biggest turtles, that come in at night to eat the jellies, stings and all).
The lava gardens: pumice puffers (rough grey puffers floating over the hot cracks by day; only a skilled cook should cut one) and obsidian rays (black glass rays with glowing orange cracks that slash divers with their tails at night; hunters at 3 cells by day, 6 at night).

### Round 564, Diets and scavengers
Diets (PitHunt.cs): some creatures eat one thing only and go after it, predators or not, looking further for it (25 cells) than an ordinary carnivore does: the leatherback and the mola eat jellies (lantern jelly, lion's mane, box jelly, man o' war), the aurora orca hunts belugas, the sea otter cracks pearl stars and nautiluses, the sperm whale hunts squid (krakenling, glass squid, cloak squid), the shelf moray eats page lice and quillfish, the sixgill shark eats the twilight shelf's small fish. Divers nearby see what it is doing ("eating jellies", "hunting belugas", "cracking shells", "hunting squid").
Scavengers: a big creature's fresh carcass (body size 1.5 or more, under half a day old) draws the sleeper shark, the grave hag, the spider crab, the bone-eating worm, the wreck conger and the ember isopod from up to 50 cells to gather round it. Divers within 25 cells get a word of it, once per carcass. Rival fights now leave a carcass the scavengers come to.
ErrorOnce id 81223974.

### Round 565, Thirds: the kelp cathedral, the amber trench and the tar pits fill out
Thirds for three autumn biomes: each now has three creatures by day and three by night.
The kelp cathedral: garibaldi (pure orange fish that farm a patch of floor and chase everything off it, by day) and horn sharks (small spotted sharks with horns on their fins that crack shells at night).
The amber trench: orthocones (squid in straight shells longer than a boat, from before fish, by day) and liopleurodons (crocodile-headed sea reptiles with four paddles that hunt divers from 10 cells at night).
The tar pits: spike-toothed salmon (person-long prehistoric salmon with tusk teeth, digging in the gravel by day) and pitch lampreys (black jawless lampreys that fasten onto divers at night; hunters at 2 to 4 cells).
A new rival pair: the liopleurodon and the ichthyosaur fight when they meet in the amber trench at night.
Scratchpad tool addc.py finds a roster by any unique member now.

### Round 566, The pitch lamprey fastens on
The pitch lamprey fastens on (PitLamprey.cs): a pitch lamprey hunting a diver, once beside them, has a 35% chance each check (every 250 ticks) to fasten onto their suit. It leaves the water and the diver gets OS_PitLamprey ("pitch lamprey attached"): a little pain, and blood loss every 600 ticks (about 0.1 an hour).
It is tendable: a doctor, or the diver themself, tending it cuts it off, and the lamprey drops beside them as a fish. Out of the cesspit's water it lets go by itself. A diver carries only one at a time.
ErrorOnce ids 81223975 and 81223976.

### Round 567, Thirds: the ice grotto, the brinicle field and the aurora shelf fill out
Thirds for three winter biomes: each now has three creatures by day and three by night.
The ice grotto: harp seals (silver-grey with a black harp mark, hauled out on the ledges with their white pups, by day) and snow crabs (long-legged pale orange crabs walking across the floor in thousands at night).
The brinicle field: crocodile icefish (see-through fish with clear blood and a crocodile snout, lying on the salt by day) and giant sea spiders (table-wide, their gut running down their legs, picking over the field at night).
The aurora shelf: bowhead whales (great black finless whales, two hundred years old, singing by day) and glimmer squid (clear squid whose lights ripple green to violet like the floor, in shoals at night).
Art: the sea spider drawer takes a leg thickness now; the giant sea spider and the moon spider (re-rendered) no longer have legs that read as black lines.

### Round 568, Moods from the deep
Moods from the deep (PitThoughts.cs): six memories from what divers see and what happens to them.
Seen within 15 cells, in sight: "heard the bowhead sing" (+4, a day; a bowhead by day), "saw the sea sparkle" (+3, a day; firefly or glimmer squid at night), "saw something enormous" (+4, two days; the leviathan, the kraken, the colossal squid, the sperm whale, the star whale, the mourning whale, the megalodon, the unbottom wyrm or the liopleurodon). Hidden ambushers do not count.
"saw giants fight" (+2, three days) for everyone within 25 cells when a rival fight starts.
"ambushed in the deep" (-5, two days) for a diver an ambusher stuns, and "a lamprey drank from me" (-6, three days) for one a pitch lamprey fastens onto.
ErrorOnce id 81223977.

### Round 569, Thirds: the whale fall, the sulphur springs and the glowing curtain
Thirds for the whale fall, the sulphur springs and the glowing curtain: every biome on layers 1 to 4 now has three creatures by day and three by night.
The whale fall: squat lobsters (small white folded-up lobsters swarming over the bones by day) and rattails (big-headed grey fish that come to the carcass at night in slow lines; also scavengers now).
The sulphur springs: sulphur octopuses (small white, almost blind octopuses that hunt shrimp in the crusts by day) and eelpouts (pink frog-faced eel-like fish lying between the hot and cold water at night).
The glowing curtain: lanternfish (small silver fish with rows of lights, in clouds by day) and stoplight loosejaws (black fish with a floorless jaw and a red eye light that hunt divers at night; 4 cells by day, 7 at night).

### Round 570, The Pit Log knows more: hints, notes, knowing the deep
The Pit Log knows more (PitLog.cs, Window_PitLog):
Hints: in a place where at least one creature has been seen, each one not yet seen is shown as a hint instead of a bare "???": "??? (something small)", "??? (something)", "??? (something big)", "??? (something huge)", with ", and it hunts" for the hunters.
Notes: a seen creature's entry says what it does: what it eats (diets: "eats jellies", "hunts belugas", "cracks shells", "hunts squid", "eats small fish"), "lies in wait" (the ambushers), "hunts divers", "comes to carcasses" (the scavengers).
Knows the deep (PitThoughts.cs): once the Pit Log is half filled in, every diver on a layer has "knows the deep" (+3), refreshed every game hour.

### Round 571, Thirds: the brine lake, the sponge cathedral and the ship graveyard
Thirds for three deep seasonal biomes: each now has three creatures by day and three by night.
The brine lake (layer 5, autumn): brine crabs (pale pink crabs that walk the shore picking up what the brine has pickled, by day) and brine skaters (flat grey rays skimming across the brine's surface as if it were ice, at night).
The sponge cathedral (layer 5, winter): basket shrimp (pairs of little clear shrimp living their whole lives together inside a glass sponge, by day) and glass rockfish (spiny red-orange rockfish, maybe two hundred years old, hunting shrimp among the pillars at night).
The ship graveyard (layer 6, summer): shipworms (long pale clams boring through the wrecks by day) and ghost nets (grey-green jellies like lost fishing nets, drifting and tangling at night).

### Round 572, Stings, and the ghost net tangles
Stings (PitStings.cs): the cesspit's jellies sting a diver who brushes against one (within a cell), giving OS_PitSting ("jelly sting"), which fades over about a day: minor (pain), bad from 0.4 (more pain, consciousness -10%), severe from 0.8 (pain, consciousness -25%, breathing -20%). How much each sting adds: box jelly 0.5, man o' war 0.35, lion's mane 0.2, ghost net 0.15, rain jelly 0.08. The same jelly stings the same diver at most every half hour. A "Stung!" mote, and a message for the bad ones.
The ghost net also tangles: a diver it catches is held 5 seconds, or 1 second if another diver is beside them to cut them out (and says so).
ErrorOnce id 81223978.

### Round 573, Thirds: the kraken's garden, the pearl beds and the prism caves
Thirds for three more deep seasonal biomes: each now has three creatures by day and three by night.
The kraken's garden (layer 6, autumn): flamboyant cuttlefish (small cuttlefish that walk on their arms flashing purple, yellow and white, poisonous, by day) and humboldt squid (person-long red squid that hunt divers at night in packs; when one turns on a diver, every other within 30 cells comes too).
The pearl beds (layer 6, winter): pearlfish (thin pale eel-like fish that live inside the giant clams, by day) and money cowries (glossy cream-shelled snails that come out at night; their shell was once money).
The prism caves (layer 7, summer): mandarinfish (little fish painted in blue and orange swirls, by day) and crystal jellies (clear jellies with a glowing green rim, the light that is left at night).

### Round 574, Thirds: the fossil bed, the fallen stars and the leviathan's road
Thirds for three more deep seasonal biomes: each now has three creatures by day and three by night.
The fossil bed (layer 7, autumn): cladoselache (one of the first sharks, slim and grey with its mouth at the front, by day) and leedsichthys (the biggest fish there has ever been, pale and gentle, drifting with its mouth open at night; a season's meat).
The fallen stars (layer 7, winter): meteor snails (black iron shells grown from the fallen stars, grazing the silver dust by day; the shell goes to a smith) and constellation rays (great black rays with starry lights on their backs, lying on the floor at night like a piece of sky).
The leviathan's road (layer 8, summer): remoras (grey fish with a sucker on the head, waiting by day for something big to ride) and black swallowers (small black fish that swallow fish ten times their size whole, at night).

### Round 575, Thirds: the hollow moon and the black maw; escorts
Thirds for the last two deep seasonal biomes: every biome on every layer, in all four seasons, now has three creatures by day and three by night.
The hollow moon (layer 8, autumn): crater crabs (moon-dust grey crabs sitting in little craters they dig, by day) and earthshine fish (round fish glowing blue and white like the earth seen from the moon, rising over the craters at night).
The black maw (layer 8, winter): tongue-biters (pale lice that eat a fish's tongue and take its place, crawling between the teeth by day) and tooth hermits (hermit crabs living in hollowed-out fallen teeth as big as barrels, at night).
Escorts (PitHunt.cs): remoras and pilotfish keep close to the nearest big creature on the layer (body size 2.5 or more, within 25 cells), following it about.
ErrorOnce id 81223979.

### Round 576, Thirds for the strata: the drowned sky, the beating heart and the drowned hall
Thirds for the first three strata below the unbottom: each now has three creatures by day and three by night.
The drowned sky: cloud whales (soft white whales grazing the cloud floor so slowly divers mistake them for it, by day) and owlfish (big-eyed brown fish with silent fringed fins that hunt divers at night like owls; 3 cells by day, 7 at night).
The beating heart: corpuscles (little red dented discs tumbling round the layer in rivers of thousands, by day) and white cells (pale shapeless things that engulf anything that does not belong, divers included, at night; 4 and 7 cells).
The drowned hall: red-lipped batfish (flat brown fish walking on their fins between the statues, by day) and sexton crabs (big pale blind crabs that sweep the hall clean at night).
The earthshine fish now gives "saw the sea sparkle" too.

### Round 577, Thirds for the strata: the library, the glass garden and the field of bells. Thirds done
Thirds for the last three strata, and with them item 24 is done: every biome on every layer in every season, and every stratum below the unbottom, has three creatures by day and three by night (38 places, 227 kinds), none of them out by both day and night in the same place.
The drowned library: archivist turtles (slow brown turtles that carry fallen books on their backs and shelve them, by day) and candle jellies (jellies with a candle-flame light, drifting along the shelves at night as if reading).
The glass garden: jewelfish (little green-and-gold fish sipping from the flowers, by day) and glass eels (young eels so clear only their eyes and spines show, slipping through by the hundred at night; a delicacy worth silver).
The field of bells: clapper fish (heavy round bronze fish living inside a bell where the clapper would be, by day) and porthole octopuses (octopuses in old diving helmets, looking out through the portholes at night).

### Round 578, rare visitors, and no more borrowed life
Every place keeps to its own life now: PitBiomes.Full is 3, so no seasonal biome borrows its layer's spring creatures any more (every place has three by day and three by night).
Rare visitors (PitBiomes.Rares, RareChance 0.1). Some places have a creature that is there only now and then: when a layer is made, about one dive in ten its rare visitor is down there too (saved on the dive as osPitRare / osPitRareCome). It comes once, out of sight, one of it (CesspitLife.Visitor), stays by day and by night (it never slips away at dusk or dawn), and a message says something rare is in the place this time. The Pit Log counts rares and lists them under each place as "now and then:", hinted like the rest once the place has been visited; their descriptions say where they are seen, "rarely".
The first eight, with art: the bloomback dugong (a gentle sea cow with a flower bed on its back; the drowned garden), the golden manta (a manta the colour of old gold, wider than a boat; the blazing reef), the snowball sunfish (a round sunfish so frosted it looks like a snowball with fins; the ice grotto), the crowned crab (an old red crab whose shell has grown lumps of real gold; the sunken city), the ghost whale (a pale see-through whale circling the whale fall as if looking for something; the whale fall), the immortal jelly (a fingernail-sized jelly with a red heart that turns young again; the jellyfish bloom), the phoenix fish (red and gold with burning fins, said to swim out of its own ash; the lava gardens) and the phantom jelly (a dark red jelly as big as a cart with four curtain arms; the pressing dark). All are worth far more than their neighbours (150 to 400).

### Round 579, more rare visitors, and how it feels to see one
Rare visitors for eight more places, with art (16 of 38 places now have one): Steller's sea cow (a giant bark-skinned sea cow, hunted out of the world above, grazing the kelp cathedral), the glass stag crab (a pale crab with branching antlers of glass; the glass forest), the white water bear (a dog-sized pale blue water bear that thaws out of the brinicles), the blue whale (the biggest thing that ever lived; the twilight shelf), titanichthys (a huge toothless armoured prehistoric fish; the amber trench), the aurora siren (a pale seal-like singer with aurora lights; the aurora shelf), the kettle octopus (a purple octopus brooding her eggs on the brine vents for years) and the asphalt sturgeon (a black centuries-old sturgeon coated in pitch, with the blackest caviar; the tar pits).
Seeing a rare visitor for the first time now sends a letter with its description, and the colonist who saw it, and everyone in sight of it, gets "saw a rare visitor" (+6 mood, 3 days).
The ghost whale's carcass fades away a quarter of a day after it dies, on any map, unless it has been butchered (CesspitLife.Fade); its description says so.

### Round 580, more rare visitors, and the siren sings
Rare visitors for eight more places, with art (24 of 38 now have one): the brimstone hellbender (a person-long sulphur-yellow giant salamander soaking in the sulphur springs), the choirmaster angler (a pale anglerfish with a bone baton for a lure that conducts the bone choir), the looking-glass ray (a silver ray like a moving mirror; the mirror floor), the drifting eye (a barrel-sized white eye trailing threads that watches the divers in the unbottom), the lantern whale shark (a gentle whale shark with streaks that shine blue; the glowing curtain), the pickled plesiosaur (a long-neck pale and salted through by the brine lake, still swimming), the sponge hermit (a cart-wheel hermit crab wearing a whole glass sponge; the sponge cathedral) and the barnacle shark (a huge old barnacled shark with harpoons in its back that comes back to the ship graveyard and hunts divers).
The aurora siren sings: everyone within 20 cells who has not heard it in the last two days stops where they are and listens for a few seconds (not if drafted, downed or in a mental state) and gets "heard the aurora siren sing" (+8, 2 days); a message names the first listener.
The blue whale is heard before it is seen: a message when it arrives on the shelf. The blue whale, the lantern whale shark and Steller's sea cow now count as something enormous (saw something enormous, +4).
The longneck drawer takes colours (for the pickled plesiosaur).

### Round 581, a rare visitor in every place, and the eye that sees
Rare visitors for the last eight places, with art: every one of the 32 layer places now has its rare visitor (only the six strata below the unbottom have none yet). The paper argonaut (a small octopus in a paper-thin shell she made herself, whom the kraken's garden lets pass), the pearl dragon (a slender sea dragon with mother-of-pearl scales that steals the pearl beds' pearls), the prism cuttle (rippling in every colour; the prism caves), hallucigenia (the Cambrian creature first drawn upside down, walking across the fossil bed), the wishing star (a warm sea star glowing from inside among the fallen stars; touching one makes a wish), the leviathan calf (a curious, gentle young leviathan looking for its mother on the leviathan's road), the moon hare (a dog-sized grey sea hare with long ears, grazing the hollow moon's dust) and the tooth fairy (a little lace-finned fish carrying off the black maw's fallen teeth; there is always a silver coin in its belly).
The drifting eye sees everything: a diver within 10 cells of it, in its sight, puts every creature on the layer (that is not hiding) into the Pit Log at once. And being looked at by it is unpleasant: "watched by the drifting eye" (-3, a day) for those in sight of it. (First tried as revealing hidden ambushers, but the unbottom has none, so dropped.)

### Round 582, rares for the strata, and what the rare ones leave
Rare visitors for the six strata below the unbottom, with art, at half the chance (one dive in twenty, PitBiomes.StrataRareChance); every place in the cesspit now has one (38 rares). The thunder ray (a black ray crackling with white sparks; the drowned sky), the pacemaker jelly (a red jelly that throbs like a heartbeat, and the floor beats with it; the beating heart), the stone carp (a carved statue of a carp that left its plinth; the drowned hall), the bookworm (a pale worm eating through the books, with the words showing through its skin; the drowned library), the hummingfish (a tiny emerald fish hovering on blurring fins; the glass garden) and the clockwork snail (a sea snail with a ticking brass shell; each bell rings once as it passes; the field of bells). The Pit Log lists the strata's as "very rarely:".
Keepsakes of the rare visitors (PitKeepsakes.cs, from FishPawn.ButcherProducts): butchering a crowned crab gives 6 gold, a tooth fairy 12 silver, a pearl dragon 3 sea pearls, a barnacle shark an old harpoon gun (poor, a third of its hit points), and a wishing star gives whoever butchers it an inspiration if one is to be had (a message if not). Their descriptions say so.

### Round 583, Bank's bounties
Bank's bounties (PitBounty.cs, a game component). A day after Bank has come, and three days after each bounty ends, Bank asks for one creature of the cesspit, chosen at random from the places the colony has already been (never a rare visitor). A letter names it, where it lives and by day or by night, warns if it hunts divers, and says what Bank will pay: by its value, size and depth, 60 to 900 silver, rounded to tens. The colony has seven days to kill one (any colonist, animal or turret of ours counts, on any map). When it does: the silver beside Bank (or beside whoever killed it if Bank is not on a map), a letter, and Bank is so pleased they can Imagine again at once. If the seven days run out, Bank gives up on it (a letter) and asks for something else three days later. The bounty stands at the top of the Pit Log's window with the time left. Hooked from FishPawn.Kill.

### Round 584, the rare visitor's bounty, harder bounties, a calm heart
Bank's bounties, harder ones pay more: a creature that hunts divers pays double, one only out at night half again (both, three times), up to 1800 silver; the letter says why it pays more.
The rare visitor's bounty: once a dive's rare visitor has come onto its layer, Bank somehow hears of it (a letter) and offers 400 to 1600 silver for it, beside the ordinary bounty, for as long as that layer lasts; when the layer is gone, so is the offer (a message). Both stand in the Pit Log's window.
The pacemaker jelly calms the beating heart: while one is alive on a layer, no hunter there turns on a diver (those already hunting carry on). Its description says so.

### Round 585, taken by, and the calf's mother
Taken by: the first colonist to kill each rare visitor is remembered in the Pit Log by name ("first taken by Ana"), gets "took a rare visitor" (+5, 5 days), and a message says so (PitLog.taken, saved as osPitLogTaken; from FishPawn.Kill).
The calf's mother: when the colony kills the leviathan calf, a message says something far below has stopped and is listening (CesspitDive.calfKilled). The next time a party comes to the leviathan's road, by day or by night, the leviathan is waiting there out of sight, already hunting divers, with a big threat letter (CesspitLife.Mother).

### Round 586, the cookiecutter's plug, white cell packs, more keepsakes
The cookiecutter's plug (PitScars.cs): a cookiecutter shark beside a colonist may (12% every 250 ticks) twist out a little round plug (a 5-point bite) and dart a few cells off. The first time, the diver keeps a harmless round scar for good (OS_CookiecutterScar, on the torso) and gets "a cookiecutter's scar" (+3, 4 days: a story to tell).
White cells hunt as a pack: when one turns on a diver, every white cell near it does too (the heart defending itself); its description says so.
Keepsakes from three that are not rare: the meteor snail's iron shell gives 4 steel, the money cowrie's shell 3 silver, the brass crab's helmet 3 steel (its description now says so).
The ideas list tidied: items already built (the thirds, the other thirty rares, cowrie, meteor snail, brass scrap, cookiecutter scar, white cells) are taken off.

### Round 587, pit-hardened, and the beating heart
Pit-hardened (PitHardened.cs, OS_PitMarks): every bad thing the cesspit does to a diver leaves a mark that never fades: ambushed and stunned, a lamprey fastened on, a bad sting (box jelly or man o' war) or a ghost net, a cookiecutter's plug. The hediff counts them ("marks of the pit"); from the third the diver is pit-hardened (mental break threshold -4%) and a letter says so.
The beating heart gets to people: every hour on that stratum, divers get "the floor beats" (-3, a quarter day); but while the pacemaker jelly is there, "a calm heart" (+4) instead.

### Round 588, the snow crab march, the phoenix rises, the stone carp
The snow crab march (PitMarch.cs): at night in the ice grotto every snow crab sets off walking the same way, toward one edge of the layer chosen for that night, and walks off it (it is gone). A message the first time each night while a colonist is there. Crabs that are hunted or panicking do not march.
The phoenix fish rises again: a day after it dies its carcass burns to ash (ash on the floor, a message), and the next dive to the lava gardens always has a phoenix fish (CesspitDive.phoenix, saved). Its description says so.
The stone carp is a statue when it stands still: damage to it while it is not moving is absorbed ("stone"). Its description says so.

### Round 589, the sextons tidy, the leatherback's shadow, the looking-glass ray
The sextons tidy the hall (PitTidy.cs): at night on the drowned hall, each sexton crab carries off a carcass lying within 8 cells of it (never a person's body) while no colonist is within 16 cells, to one heap somewhere on the layer (chosen once per layer). A message the first time: something is tidying the hall, and a diver who went looking might find where it all went.
The leatherback's shadow: a diver within 4 cells of a leatherback is never stung by a jelly (or caught by a ghost net). Its description says so.
The looking-glass ray: a diver in sight of it sees their own face; by their beauty, "saw myself in the looking-glass ray" +2 or -3 for a day. Its description says so.

### Round 590, tricks of the deep, and a pearl hoard
Tricks of the deep (PitTricks.cs). Some tooth hermits are not: the first time a diver comes beside a tooth hermit in the black maw, one in ten is a viperfish hiding in the tooth, and it comes out hunting (a message). The clockwork snail's countdown: half a day after a clockwork snail is first on its layer it stops ticking, every bell on the field rings at once, and the rare visitor of another stratum comes to see, somewhere out of sight on the layer. (Both are remembered only while the game runs: after a load the countdown starts again.)
The pearl dragon's hoard: when the pearl dragon comes to the pearl beds, a heap of 4 to 8 sea pearls is put somewhere out of sight on the layer for a diver to find.
The three descriptions say so.

### Round 591, eating the pit's rare ones
Eating the pit's rare ones (PitFeast.cs, from the user's CompDish.PostIngested in Cooking.cs). A dish made from a rare visitor, whether its sea specialty (Specialties) or one of Bank's imagined dishes (PitImagine), does to whoever eats it what its tasting note promised: the immortal jelly "felt young again" (+10), the wishing star a wish (an inspiration, as when one is butchered), the aurora siren "humming all day" (+4), the drifting eye "it looked back from the plate" (-5), the phoenix fish "fire in the belly" (+4), the pacemaker jelly "a steady heart" (+4), the ghost whale "a cold meal" (-2), the leviathan calf "ate the calf" (-4, the guilt), the bookworm "tasted a story" (+3); any other rare visitor "ate something rare" (+5).

### Round 592, rare dishes at the bar
The pit's rare ones on the bar's menu (PitFeast.Judge and Tip, called from the user's review and tip code in SushiBar.cs, beside the reviewers' judgement). Any diner served a dish of a rare visitor marks it a star higher, and the review says so ("a dish of the golden manta, which hardly anybody alive has eaten"), and tips 30% more; the drifting eye's dish costs half a star instead ("it looked back at them all through it"). Reviewers get it too, so a rare dish is a way to win one over.
Checked last round's open question: the cesspit's creatures are in FishKinds.All, so every one of them, rares included, has its own sea specialty dish, and eating one works as round 591 says.

### Round 593, the pumice puffer, the triggerfish's patch, the mosaic floor
The pumice puffer is only for a skilled cook: a dish of it (its specialty or an imagined dish) below excellent quality poisons whoever eats it 35% of the time (food poisoning, and a message). As its tasting note always said.
The clown triggerfish guards its patch: by day, a diver beside one may be nipped (20% every 250 ticks, 3 damage); a message the first time on a layer (PitScars.cs).
The mosaic floor: by day on the drowned hall, a diver who keeps within 6 cells of the mosaic fish for about an hour and a half, all told, sees the old pictures they have cleaned and is inspired (a random inspiration, if one is to be had; once each, PitTricks.cs).

### Round 594, what a layer remembers
What a layer remembers (PitMapMemory.cs, a map component saved with the layer). The small states of the last rounds' habits were static dictionaries that a load would reset; now they are kept on the layer's map and saved: the tooth hermits a diver has been beside and the clockwork snails' countdowns (PitTricks), how long each diver has looked at the mosaics (PitTricks: so the inspiration is once a dive each, as meant), the sextons' heap and its message (PitTidy), the snow crabs' edge for the night (PitMarch), and the triggerfish's message (PitScars).
And: a pumice puffer dish of excellent quality or better is a thrill: "ate the pumice puffer and lived" (+5, a day).

### Round 595, The egg orchard: a seventh stratum, where the hatchlings grow up into anything
- A seventh stratum below the unbottom: **the egg orchard**. Pale leafless trees stand in rows on pink silt, and every branch has an egg hanging from it in a skin of jelly, some of them moving. It is warm (14°C), its floor is pink silt with bone sand and dark silt drifts, the rock is marble, and the plant is ink moss. New feature: the egg tree, with three art variants and a faint glow.
- By day: egg thieves (yellow wrasse with a black collar, robbing eggs in gangs), nursemaid shrimp (licking the eggs clean) and pruner crabs (snipping off the dead grey eggs with shear claws).
- By night: clouds of hatchlings (pale, see-through, with yolks), brood eels (coiled round the eggs, biting anyone who comes close) and the egg warden, a grey shark with whorled cheeks that hunts divers near the eggs (it sees 3 cells by day and 8 by night).
- The rare is **the egg mother**, a pale fish as big as a house, covered in gold-brown eggs like beads.
- Hatchlings grow up (PitOrchard.cs): a hatchling that has been on the layer for a quarter of a day turns, all at once, into some other creature from any layer of the cesspit, never a rare. At most four do so on a dive. Divers within 20 cells are told what it became. The grown creature is not on the orchard's list, so it slips away like any stray once no one is watching.
- The egg mother lays: while she is on the layer, about once an hour, one to three hatchlings come out beside her, as long as there are fewer than 20 already.
- The state is saved with the layer (PitMapMemory: osHatched, osGrown).

### Round 596, Reviewers ask for the rare ones; Bank's bounty streak
- A reviewer asks for a rare dish (PitFeast.RareAsk, called from Reviewers.PickDish). When a reviewer writes ahead to a bar whose map has the meat of a cesspit rare in store, half the time they ask for that rare's sea specialty instead of what their paper usually asks for. It is never the drifting eye's dish, and only ever something the reviewer would eat. The booking letter says word has got about. Served it, they score it the usual half star for getting what they wrote ahead for, plus the rare dish's star from round 592.
- Bank's bounty streak (PitBounty): each ordinary bounty brought in one after another pays 10% more than the last, up to 50% more at six in a row. From three in a row, Bank asks for the next one after a day instead of three. A bounty Bank gives up on ends the streak, and the letter says how long it was. Rare bounties neither count towards it nor break it. The Pit Log's window shows the streak and the pay with the streak included, and the bounty letter gives both prices.

### Round 597, The upside-down sea: an eighth stratum, where the bubbles fall
- An eighth stratum below the unbottom: **the upside-down sea**. The floor is the underside of the sea's own surface: bright, rippling and walkable, a new terrain with drifts of foam (cloud silt) and mirror floor. The keels of boats float on it, seen from below: a new feature, three art variants, with barnacles and sometimes oars. It is 18°C. Bubbles fall here instead of rising.
- By day: upside-down catfish (a real fish that swims belly-up, the only one here the right way up), blue dragons (real: a silver-and-blue sea slug that eats blue buttons and keeps their stings) and blue buttons (real: coin-sized blue discs in drifts).
- By night: upside-down jellies (real: Cassiopea, lying on their backs), keel sharks (swimming belly-up and coming up out of the dark below to hunt divers; they see 2 cells by day and 7 by night) and moon-gazers (silver fish hanging head-down, staring into the dark below).
- The rare is **the evening ray**, a sunset-coloured ray that turns the whole sea golden.
- The bubbles fall (PitUnderside.cs): each 250 ticks, each of the colony's pawns on the layer has one chance in twelve of catching a falling bubble, which gives back 3% of their used air (CesspitBody.Gulp, new). A message explains it the first time on a dive. While the evening ray is there, the bubbles fall twice as thick.
- The moon below: at night, a diver who stays within 3 cells of a moon-gazer for about an hour in total sees a moon down in the dark ("saw the moon below", +5 for a day), once a dive.
- The blue dragon stings (PitStings), at 0.25, between the man o' war and the lion's mane.

### Round 598, The egg orchard's ripe eggs fall, and eggs left lying hatch
- Ripe eggs fall (PitOrchard): a diver standing beside an egg tree now and then (one chance in eight every 250 ticks) has a clutch of 2 to 5 pit eggs fall to them, which they can cook. Each tree drops once a dive. A message explains it the first time.
- At night, a brood eel within 8 cells sees the eggs fall and goes manhunter on the thief, with a warning message.
- Eggs left lying hatch: pit eggs on the orchard's floor at night hatch now and then (2.5% per stack every 250 ticks), one egg at a time, into hatchlings, which can then grow up into anything (round 595). A message tells you the first time, if a diver is near. Stop at 20 hatchlings on the layer.
- The egg tree's description says all of this. Which trees have dropped their eggs, and the first-time messages, are saved with the layer.

### Round 599, The choirmaster conducts: the bone choir sings, and nothing hunts
- The choirmaster conducts (PitChoir.cs). When the choirmaster angler, the bone choir's rare, is on the layer and a diver is within 30 cells, it raises its bone baton about every three hours. Every chorister within 40 cells swims over and gathers round it, and for an hour the choir sings. A message announces it and says how many choristers are coming.
- Divers within 20 cells get "the bone choir sang" (+6 for a day).
- Nothing on the layer hunts during the concert (PitHunt.Watch checks PitChoir.Hushed). Anything already hunting within 25 cells of the choir stops and listens.
- A diver with a passion for art who hears it has one chance in four of an inspiration, once a dive.
- The choirmaster's description says so. The concert times, and who has heard one, are saved with the layer.

### Round 600, What the cesspit remembers: its history in the mosaics and the bookworm
- What the cesspit remembers (PitHistory.cs): the cesspit has a history in 14 pieces, always learned in the same order. It is the story of a town with a well that never ran dry, the first diver, the bells, the library, the statues, the day the water stood above the brim, the egg orchard's gardener, and the last picture.
- It is learned in two ways. A diver who has looked long enough at the drowned hall's mosaics (the existing inspiration, PitTricks) makes out the next picture. Whoever eats a dish of the bookworm tastes the story on its skin (PitFeast.Ate), which is the next piece.
- A message gives each piece as it is learned ("2 of 14: ..."). The Pit Log has a new section, "What the cesspit remembers", with every piece learned so far and how many are left, or a hint of where to look before the first. It is saved (PitLog.history).

### Round 601, The open eye: knowing the whole history, the colony is answered
- The open eye (PitEye.cs): when the colony knows all 14 pieces of the cesspit's history (round 600), something answers. The next layer made below the unbottom is not one of the usual strata but **the open eye**, once and never again. After that the strata are rolled as usual. The stratum roll leaves it out (Strata()), and a forced pick (PitBiomes.Forced) is set for the one layer as it is made.
- The floor is the eye: wet, warm (30°C) and ringed brown and gold (a new terrain), with fans of black lashes as tall as a diver (a new feature, three art variants) and red drifts. It has its own life, with art: lash mites, tearfish and floaters by day; cataract jellies, lid crabs (they hunt divers, seeing 2 cells by day and 6 by night) and sandmongers at night.
- A letter, "Something answers", comes as it is made. Its tears are pearls: 12 sea pearls lie near the middle.
- It blinks: about once an hour (one chance in two each hour), everything on the layer, diver and creature, is thrown off its feet for three seconds, and divers feel watched (-3).
- Afterwards the Pit Log lists the open eye with the strata. Its creatures are not counted in the log's total or towards the collector, since nobody goes twice; their "new in the log" message says so. Bank never asks for them. The history section says when all of it is known and something has noticed.

### Round 602, Pitch caviar and mother's roe; the open eye's pupil looks into divers
- Roe (PitKeepsakes): a butchered asphalt sturgeon gives 6 jars of **pitch caviar** (black and smoky, 45 silver each, keeps 20 days), and the egg mother gives 10 jars of **mother's roe** (gold and warm, 70 each, keeps 10 days). Both are luxury raw food (raw-tasty, a gluttonous joy) and a fortune to traders. They have their own items and jar icons (CesspitArt.py `caviar`), and both creatures' descriptions say so.
- The open eye's pupil (PitEye): the middle of the eye is made a round of black abyssal stone, about six cells across. The next hole is in it, so whoever goes deeper walks through it. A diver who steps into it is looked into, once: they are held still for a few seconds, then one of four things happens. They gain a good deal of experience in a skill they care about; or they come out marked (pit-hardened progress); or the eye weeps three sea pearls for them; or it is kind ("the eye looked into me", +8 for three days). A message says which. Who has been looked into is saved with the layer.

### Round 603, Caviar on the side at the sushi bar; the mother's roe hatches if it is not frozen
- Caviar on the side (PitFeast.Caviar, one line in the user's Building_SushiBar.Finished beside the rare-dish judgement). A jar of the pit's roe kept in reach of a sushi bar (in its stock radius, not forbidden) goes a spoonful at a time on the side of every plate, one jar a plate, and the review says so. The egg mother's gold roe is a whole star more ("still warm") and pitch caviar half a star. Gold is used first. Not at banquets. Forbid the jars to keep them back. Both jars' descriptions say this.
- The mother's roe hatches (CompRoeHatch on OS_PitGoldRoe): a jar lying anywhere above freezing has a small chance every few hours (about once a fortnight) of hatching. A hatchling wriggles out where it lay, flopping about, and that jar is gone. Kept frozen, it keeps. The description warns about it.

### Round 604, Bottles on the beach: notes from the old town's divers
- Bottles on the beach (PitBottles.cs, a new GameComponent). About every four days, a corked green bottle washes up on dry sand at the edge of the cesspit's crystal water, with a message (the first one two days in). It is a new item, with an icon.
- A colonist can uncork it ("Uncork the bottle and read the note"). It gives a letter with one of 20 notes written by the old town's divers before they went down. A note is never repeated until all have been read; after that the old ones come again "in a different hand". Several of the notes are hints about what the colony meets below: the brood eels, the bells' countdown, the choir's truce, the puffer, the gold roe, the moon below, the keel sharks, the eye.
- About one bottle in three has something rolled up with the note: 15 to 40 silver (old coins stamped with a well), a sea pearl, or a pressure charm never worn.
- Which notes have been read is saved.

### Round 605, Writing back: an empty bottle thrown from the beach gets a reply from below
- Writing back (PitBottles): a bottle that has been read leaves an empty bottle where it was opened (a new item, with an icon). On the cesspit's beach, within three cells of the crystal water, a colonist can "write a note and throw it into the crystal water". It sinks at once. The item says why when it cannot be used: not on the beach, too far from the water, or a note already out.
- Two to four days later a bottle with a red-sealed cork washes up (a new item, with its own icon), addressed by name to whoever wrote. Breaking the seal gives a letter with a reply from somewhere below, eight in order and then any: the field of bells, the drowned library, the drowned hall, the egg orchard, the upside-down sea, the pressing dark, the open eye (or "something below the strata" if the colony has not been), and the unbottom.
- There is always something wrapped in the reply: 30 to 80 old silver coins, one or two sea pearls, or a pressure charm. Each reply leaves an empty bottle again, so the correspondence can go on. One letter out at a time. All of it is saved.

### Round 606, The drowned kitchen: a ninth stratum, where the stoves are still lit
- A ninth stratum below the unbottom: **the drowned kitchen**. A kitchen bigger than a town: cream kitchen tiles (a new terrain) with drowned paving and dark silt, and rows of black iron stoves with their fires still lit and copper pots steaming (a new feature, three art variants, glowing orange). It is 24°C.
- By day: pot hermits (crabs with a dented copper saucepan of a shell), sugarfish (pink and speckled like sugared almonds) and ladle eels (stirring the empty pots).
- By night: scullions (grey whiskered fish that clean the floor in dozens), cleaver prawns (arm-long, with cleaver-sharp forelegs; they hunt divers, seeing 2 cells by day and 6 by night) and steam jellies (rising off the stoves like steam).
- The rare is **the stockpot turtle**: a huge turtle whose shell is an iron stockpot that has been simmering for a hundred years.
- Lessons at the stove (PitKitchen.cs): a diver standing by a drowned stove learns cooking, as if somebody were showing them.
- The night shift: once a night after 22:00, while the colony is down there, somebody leaves a plate on one of the stoves: a fine meal, or now and then a lavish one, still warm. A message says where.
- The stockpot turtle's smell: divers within 8 cells get "the smell of the stockpot" (+5). Butchered, it gives what was simmering in its shell: four fine meals and two lavish ones (PitKeepsakes).

### Round 607, Recipe cards in the drowned kitchen
The drowned kitchen has dressers now: on its first tick the layer puts up four old green kitchen dressers beside stoves (new feature OS_PitFeature_RecipeShelf, with its own art).
A diver standing at a dresser has a one-in-four chance every few seconds to find an old recipe card in it, one card per dresser.
The card teaches the pit sushi counter one creature's next dish, as if Bank had imagined it, without Bank and without touching Bank's five-day wait (new PitImagine.FromCard). It picks among creatures the colony has seen in the Pit Log, preferring those imagined least, and runs the usual imagining checkpoints.
A letter shows the card: the creature, the dish, its description and which counter bill to use.

### Round 608, The pale cook
The drowned kitchen's night shift now has a cook. Once a night, after ten, a tall pale figure in an apron and a white hat (new feature OS_PitFeature_PaleCook, faint at the feet, with its own art) stands at the stove farthest from the divers, back turned, stirring.
Whoever walks within seven cells of it meets it. A diver with Cooking 12 or more is let stand beside it: it nods without turning round, leaves a lavish plate, teaches a great deal of cooking (2000 experience) and they are proud of it (+8 for six days, with a letter).
Anybody else finds nobody there, only the plate, still warm, and the fire turned down (-3 for a day).
If nobody goes near it by morning it is simply gone and the plate is there, as before. If every stove is near a diver, the plate is left with nobody seen, as in round 606.

### Round 609, Sealed jars from the drowned kitchen
Each drowned kitchen dresser now holds a second thing: once its recipe card has been found, a diver searching it again (half the card's chance) brings out a sealed jar from the back of a shelf, one a dresser (new item OS_PitPickleJar, with its own icon).
The red wax will not give at the cesspit's pressure: the jar can only be opened on the surface (CompUseEffect_PitPickleJar).
Opened, it is three to six of one cesspit creature, pickled in brine, from a layer's biome of a season that is not the current one, fresh as if just caught. The letter gives the old brown-ink label (creature, biome, season) and says when that creature can next be caught.
A jar is not a sighting: the pit log does not count what is in it, so the collector cannot be paid twice.

### Round 610, The salt cathedral
A new stratum below the unbottom, the salt cathedral (key Salt): a nave cut out of a mountain of rock salt, floor OS_PitSaltFloor (new terrain), drifts of salt flat and brine, marble walls, 14 degrees, and 26 salt pillars (new feature OS_PitFeature_SaltPillar, lit from inside, worn into the shapes of people looking back over their shoulders).
By day: saltfin, halite crab, salt sunfish. At night: pillar eel, brine shark (hunts divers, 2 to 6), censer jelly. The rare visitor is the rose window ray. All seven with art, map sprites and tasting notes.
New PitSalt.cs: nothing rots on the layer (each rottable thing's rot is held where it was); a diver at a pillar chips away four to nine cathedral salt (new item OS_PitSalt, with an icon), once a pillar; from eleven to one, divers near a pillar get light through the salt (+5).
At the sushi bar, a plate with no roe on the side gets a pinch of cathedral salt instead, a quarter-star better (PitFeast.Caviar).

### Round 611, Voices in the salt pillars
The salt cathedral's pillars were people. A diver who stays by the same pillar for ten looks (about forty seconds) hears it: a voice in the salt, one of the old town's divers, who says who they were and how they came to be standing there. All of them looked back. Twelve voices, in order across all dives (counted in the Pit Log, so a new dive does not start them again).
Each pillar speaks once (PitMapMemory.heard). The voice comes as a letter, the diver is shaken (-2 for two days, stacking to three; psychopaths are not), and what was said is the next piece of what the cesspit remembers (PitHistory.Learn): a third way to learn the history, after the mosaics and the bookworm, and so a third road to the open eye.

### Round 612, Salt-baked pit catch
A new dish at the pit sushi counter: salt-baked pit catch (OS_PitSaltBaked, a CompDish dish like the general pit dishes, with its own plate art). Any cesspit creature baked whole in eight cathedral salt, Cooking 7; its bill takes every creature (PitImagine's general-dish filler now fills it too), and it is not hidden behind Bank's imaginings: the salt gates it.
Whoever eats one has the crust cracked open at the table (+4 for a day), through PitFeast.Ate.

### Round 613, The impresario
A ninth reviewer, the impresario of The Limelight (Reviewers.cs, preset 8, with a header note): they ask for what the house is known for and judge the plate as a performance.
A salt-baked pit catch cracked open at the table +1; a live cut +0.75; music +0.25; a creature from the cesspit +0.25, a rare one +0.75. A plate on which none of that happens is -1, "and nothing happened". Their own bad, middling and good lines.
Older saves get the impresario from Fill, like any missing pen.

### Round 614, Dishes that glow
Dishes that glow (new PitGlow.cs): the 34 cesspit creatures that make their own light keep it after they are cooked. Every imagined dish of one (all three tiers) is given a glow of radius 2.5 in the creature's own colour while the dish defs are made at startup, and its description says so: a plate of firefly squid lights the table it is set on.
Whoever eats one is glad of it (+3 for a day, "it glowed on the plate"), through PitFeast.Ate.
The impresario counts a glowing plate as theatre (+0.5, "glowing on the plate in its own light").

### Round 615, A lantern supper
A lantern supper (PitGlow.Supper, hooked into the sushi bar's review after the caviar): after dark (19h to 5h), when nothing in the bar's room glows but the dishes (no lit lamp, the room indoors) and at least three glowing dishes lie within the bar's reach, a diner eats by no light but the dishes' own: +0.5 star, ", by no light but the glowing dishes' own", and a +4 thought for two days.
The impresario takes another half star for it, and stands up to applaud the lighting (new Reviewers.Impresario).

### Round 616, The light-eater's dish
The light-eater's dish (PitGlow): its imagined dishes drink the light. One within the bar's reach puts out a lantern supper (none while it is there), and their descriptions say so.
Whoever eats one gets light-eater's eyes for a day (new hediff OS_PitLightEaten, gone after 60000 ticks): two Harmony postfixes (StatPart_Glow.ActiveFor, ThoughtWorker_Dark.CurrentStateInternal, registered from Cesspit.cs) make darkness neither slow them nor trouble them. A message says their eyes have gone black.
The impresario gives a whole star for a plate nobody can see.

### Round 617, Unseen in the dark
The light-eater's eyes on a dive (PitHunt.Watch, PitGlow.Unseen): at night on a cesspit layer, a diver who has eaten the light-eater's dish is as dark as the water, and the hunters on sight do not see them at all (they skip that diver; others they still see). Once a dive a message says who slipped past what (PitMapMemory.toldDark). Header notes in PitHunt.cs and PitGlow.cs.
So a bar's light-eater dish is now also a dive's night ration: eat it before going down after dark.

### Round 618, The wishing floor
A new stratum below the unbottom, the wishing floor (key Wishes): every coin ever thrown down a well, ankle-deep (new terrain OS_PitCoinFloor), with old well buckets hanging down on ropes out of the dark (new feature OS_PitFeature_WellBucket, pass-through, with its own art), 11 degrees.
By day: coinfish, bucket crab, rope eel. At night: wish jelly, penny shark (hunts divers, 2 to 6), coin grubber. The rare visitor is the penny turtle, its shell paved with coins. All seven with art, map sprites and tasting notes.
New PitWishes.cs: a diver standing still on the coins now and then scoops up a handful of silver (eight a dive) and reads the wish scratched on one (sixteen wishes); keeping it is a -2 thought (psychopaths do not mind). A diver waiting by a hanging bucket finds something let down in it, once a bucket: a ring's worth of gold, herbs "for whoever is sick down there", a bottle with a note (the round 604 bottles), a warm meal, a falling pearl, or a purse thrown away on purpose.

### Round 619, A wish down the well
A wish of the colony's own (PitWishes): blank wishing coins (new item OS_PitWishCoin, with an icon) come one handful in four off the wishing floor, and out of the penny shark (2, with 15 silver) and the penny turtle (3, with 60 silver) when butchered (PitKeepsakes).
On the surface, within three cells of the crystal water, a colonist can make a wish on one and throw it in (one wish down the well at a time; kept in PitBottles). They wish for what the colony needs most: somebody hurt, hunger, or else silver or fine weather.
The next handful a diver scoops off the wishing floor holds the colony's own coin. Three times in four the wish comes true: every healable wound at home closes at once; twenty warm meals come down in a pod; three hundred blank silver come down in a pod; or the home sky clears. The thrower is glad of it (+8 for six days). The other time, it is only a coin.

### Round 620, The impresario's encore
The impresario's encore (Reviewers.Verdict, header note): four and a half stars or more from the impresario and The Limelight books the bar for a second night. The dish they were served (carried from Judge to Verdict) becomes the bar's word of mouth for three days (talkDef, talkUntil), the next party called is a large one (talkBig), and it is called within a few hours (nextDiners, a sixth of a day). The verdict letter ends "Encore!" and says which dish to have in stock.
The bar's own word-of-mouth rules then apply: the first diner who is not a regular wants that dish, half a star for it, half a star off without.

### Round 621, The penny shark rattles
The penny shark rattles (PitWishes.Rattle): its stomach is full of swallowed coins, so any diver within fourteen cells of one hears it before it can see them (it sees six cells at night). Now and then "*rattle*" floats up over the diver, and once a shark a message says which way it is (by compass: east, north-west, ...) and whether it has seen them yet. A manhunting one rattles loudly ("*RATTLE*") every few seconds over every diver in earshot.

### Round 622, Curtain calls
Curtain calls (Reviewers.CurtainCall, hooked into the sushi bar's review after the lantern supper): for a day after the impresario books an encore, any diner at that bar served a show (a salt crust cracked, a live cut, a glowing plate, the light-eater's dark one) applauds: +0.25 star, ", and the encore crowd applauded". The bar's host takes a bow ("takes a bow" over them, +3 for a day), at most once an hour. Which bar and until when are kept in ReviewerWorld (encoreBar, encoreUntil). Header note in Reviewers.cs.

### Round 623, The upturned aquarium
A new stratum below the unbottom, the upturned aquarium (key Aquarium): here the fish keep the tanks. Pale green aisle tiles (new terrain OS_PitAquariumTile), 20 degrees, and 24 dry tanks in rows (new feature OS_PitFeature_DryTank, lamplit, with art: a dry little room behind glass, a chair, a lamp, a painted town, a label, a brass rail, a crack).
By day: gawper, glass-licker, docent. At night: tank jelly, turnkey crab (hunts divers, 2 to 6), snorer. The rare visitor is the curator ray. All seven with art, map sprites and tasting notes.
New PitAquarium.cs: by day the layer's fish that do not hunt swim up to look at the divers, two at a time; a diver with three or more close round them is on show (-1). A diver standing against a dry tank breathes the air through its crack (CesspitBody.Gulp), and the first time a message says so. Once a day at noon it is feeding time: something far above shakes a tin and fish flakes (new item OS_PitFlakes, technically food) drift down over a diver.

### Round 624, The curator's label
The curator inspects (PitAquarium.Inspect): when the curator ray stays within three cells of a diver for eight looks (about half a minute), it labels them, once a dive. A letter gives the little brass label, in no language but readable: their name, "Diver, land-dwelling" with sex and age, their habitat (the colony's name, above the cesspit), what they feed on (by what they cook, or "best not asked" for a cannibal, or "fish, mostly, which is rude"), and "Not to be tapped on". They are glad of it (+4 for four days).
For the rest of the dive the aquarium's fish come to the labelled diver first and three at a time, and a labelled diver crowded by fish is admired (+3) instead of on show (-1). Kept in PitMapMemory.labelled.

### Round 625, The curator's label at the bar
The curator's label brought home (PitAquarium): when the curator ray labels a diver it also leaves a little brass plaque at their feet (new item OS_PitCuratorLabel, Beauty 12, with an icon). A new CompCuratorLabel keeps whose it is: the item is named "curator's label (name)", its inspect line reads the label out, and two never stack.
Set down within reach of a sushi bar, diners read it: +0.25 star, "under the curator's label for (name), which every diner reads" (PitAquarium.Plaque, hooked into the bar's review after the curtain calls).

### Round 626, Behind the glass
Behind the glass (PitAquarium.Refuge, Sheltered, Calming; PitHunt.Watch): on the upturned aquarium, a diver with their back to a dry tank (within a step of one) is an exhibit, and exhibits are not food. Hunters on sight do not turn on them, and any manhunting creature that comes within five cells of them gives up and swims off (a message the first time).
Except the turnkey crab, which has the key: it alone ignores the glass, and a warning says so the first time it comes for a diver at a tank. The dry tank's description says all this.

### Round 627, The turnkey's key
The turnkey's key (PitAquarium.Open, Exhibit, CompUseEffect_PitTankKey; PitKeepsakes; PitLog.tanks): the turnkey crab, butchered, gives up its key (OS_PitTankKey, new icon). Brought back down to the upturned aquarium and used beside a dry tank, it opens the little painted door on the tank's back wall.
The first door in the game has somebody behind it: the last exhibit, a person who joins the colony and is found sitting dry on the cesspit's beach by the hole, with their own curator's label and a few hundred years on their calendar age that their body did not notice (out of the tank, +12; the opener, opened a painted door, +5).
Every later door has only the furnished room: a standing lamp and an armchair (minified) and the old label of whoever lived there (a lamplighter, a patient widow, the last postman...), and the room's air comes out in a rush that fills every nearby diver's breath. The turnkey crab's and the dry tank's descriptions say so.

### Round 628, The last exhibit, after
The last exhibit, after (PitAquarium.Noon, Exhibited, LastExhibit; PitBottles' hourly tick; SushiBar; PitLog.exhibit, noonTold): the person out of the tank misses the glass. On the surface, on about half the days at noon, they stop what they are doing, walk to the nearest doorway and stand very still for an hour, waiting to be fed (a message the first time). Colonists in sight of the door find it unsettling (-2).
At a sushi bar it is the best show in the place: with the last exhibit within reach of the bar, the review is a quarter of a star better, "watching (name), the last exhibit, sit very still at the next table and be looked at" (half a star for the impresario).

### Round 629, Fed at the door
Fed at the door (PitAquarium.Fed, Cooks; PitLog.noonFed, noonHint, noonDay, noonCell): while the last exhibit waits at noon, a meal set down within two steps of them (not forbidden), or a colonist standing beside them with a meal in their inventory, is eaten at one o'clock: a letter, the habit broken for good (somebody brought it to the door, +8; fed the last exhibit, +4 for the one who had it on them). If nobody does, a hint says what might, once.
After that, on about half the days at noon, the last exhibit cooks instead: a simple meal set down where they stand, for whoever is waiting, and some cooking learned (not if they cannot cook).

### Round 630, The lost property office
A new stratum below the unbottom, the lost property office (key Lost): shelves going up out of sight with everything the sea ever took on them, each thing tagged. Brown linoleum floor (new terrain OS_PitLostFloor), 14 degrees, and 30 tall shelves (new feature OS_PitFeature_LostShelf, with art: boots, umbrellas, spectacles, hats, balls and rocking horses, each with a paper tag).
By day: tagfish, odd-sock eel, clerk crab. At night: moth jelly, night porter (a braid-marked shark that hunts divers, 2 to 6), pocket-watch snail. The rare visitor is the unclaimed whale. All seven with art, map sprites and tasting notes.
New PitLost.cs: a diver standing at a shelf now and then finds something (six finds a dive): silver, medicine, components, cloth, an old poor-quality coat or hat, or an old blade, with a tag saying who lost it, where and how long ago.
Once in their life (PitLog.lostOwn) a diver may instead find the thing they lost when they were small (a tin soldier, a blue marble, a rag rabbit with one ear...), tagged with their name, "to be called for": a letter, +10 for ten days, and a new item OS_PitLostThing (with art, a brown paper parcel; CompLostThing remembers whose, what, and their childhood), named "(name)'s (thing)", pretty to have about.

### Round 631, The clerk crab and the claim ticket
The clerk crab and the claim ticket (PitLost.Report, Claim, Redeem, Missed; CompClaimTicket; PitLog.reported; PitMapMemory.reported): a diver who stays within two steps of the clerk crab for six looks reports something lost, and gets a claim ticket (new item OS_PitClaimTicket, numbered, with art), once a dive. What they report is a colonist who has died (the longest gone first, each only once), or else "something not lost yet".
The ticket is no good on the dive it was punched. Brought down to the lost property office another time (carried, in a pocket, or lying near a diver standing at a shelf) it is claimed: for a dead colonist, their own lost thing from childhood, in their name, and everybody living who thought well of them (opinion 20 or more) is glad of it (+6); for something not lost yet, a good-quality coat, hat or blade in full repair (or 120 silver).

### Round 632, After closing
After closing (PitLost.Porter, Returned; PitLog.filed, kept whole in the save; PitMapMemory.porterNight): at three in the night, if the night porter is alive on the lost property office, it files everything left lying on the floor that no colonist is within four cells of (up to twenty things a night, not corpses), and a message says they are gone. Kill the porter and nothing is filed.
Filed things are kept (forty at most), and the next time a diver stands at a shelf of the lost property office, on this dive or a later one, they are all handed back at once, "left on the floor, unclaimed". A diver asleep on the layer at three wakes up tagged (-1, a brown paper tag round the ankle).

### Round 633, On their grave
On their grave (PitLost.Graves, GraveOf, Soften; hourly from PitBottles; CompLostThing.dead, comforted): a dead colonist's lost thing, claimed with a ticket, set down on or beside their grave or sarcophagus comforts the colonists who come by. Anybody awake within six steps, in sight of the grave, who did not think ill of the dead, is glad of it (+4 for a day).
The first time each colonist sees it, a message, and their grief for that colonist (friend died, and the family deaths) wears off faster: what is left of it is halved. The lost thing's description says to set it on the grave.

### Round 634, Lost recipes, and already tagged
Lost recipes (PitLost.Found; PitImagine.FromCard now takes where the card came from): one find in eight on the lost property office's shelves is a recipe card somebody lost, tagged with who and where; the pit sushi counter learns a seen creature's next dish from it, as from the drowned kitchen's cards (the letter says where it was found). If there is nothing left to learn, it is an ordinary find.
Already tagged (PitAquarium.Tagged, Inspect): a diver who woke up tagged in the lost property office (the night porter's tag) is labelled by the curator ray as soon as it comes near, without the long look; the letter says it saw the tag and nodded.

### Round 635, The coat check
The coat check (PitLost.CoatStars, CoatTip, Stub; SushiBar's review and tip): a claim ticket, claimed, now leaves its stub (new item OS_PitTicketStub, with art, a torn half-ticket with a perforated edge). A stub set down in reach of a sushi bar and the bar runs a coat check: the review is a quarter of a star better ("coats checked properly, a numbered stub each") and every diner tips a little more (+0.05 before the purse and the rest multiply it).

### Round 636, The unclaimed whale, claimed
The unclaimed whale, claimed (PitLost.ClaimWhale, Dawn, Gift, Tag; hourly from PitBottles; PitLog.whale): a diver holding out a claim ticket for "something not lost yet" within three steps of the unclaimed whale (the rare visitor of the lost property office; any such ticket, even one punched that same dive) claims it: a letter, the ticket's stub, and the whale leaves the layer up the hole.
From then on it lives in the crystal water of the cesspit's beach. Every dawn (six o'clock) it comes up and blows (a splash and "the whale blows"), and colonists awake within twenty steps are glad (+3 for a day). About one dawn in three it leaves something from the lost property office's shelves at the water's edge, tag and all. The whale's description hints at how to claim it.

### Round 637, Left behind
Left behind (PitLost.LeftBehind, CompLeftBehind; SushiBar's review): now and then (3%, 6% with a coat check running) a visiting diner at a sushi bar leaves something on the seat, a scarf, hat, umbrella, glove, coat, spectacles, walking stick or shawl (new item OS_LeftBehind, with art, named "(name)'s scarf").
Kept in reach of any of the colony's bars, it is handed back the next time they dine: three quarters of a star better, "given back the scarf they left last time", and they are made a regular at once if the book has room (with the dish they had as their usual).

### Round 638, The attendant, and the uncalled-for
The attendant (PitLost.CoatStars): with a coat check running and the last exhibit standing in reach of the bar, they attend it, so still beside the coats they might be one: the coat check is worth half a star instead of a quarter.
The uncalled-for (PitLost.Uncalled, daily at four from PitBottles): a left-behind thing whose owner will never come back for it (dead, gone, or their faction turned hostile) disappears one night with a message: things nobody calls for go to the lost property office. It is filed with the night porter's filings and handed back at the shelves on the next visit.

### Round 639, Left in the cesspit
Left in the cesspit (PitLost.Left; called from CesspitDive as a layer goes, going down, going up, and when a layer is left empty): before, whatever the party left lying on a layer was gone with it. Now the best of it (worth fifteen silver or more, eight things at most, the most valuable first) is filed with the night porter's filings and handed back at the shelves of the lost property office next time.
A colonist who fell on a layer and was left there has their weapon taken off them and filed too (the body still goes with the layer). A message lists what was kept.

### Round 640, The drowned bathhouse
A new stratum below the unbottom, the drowned bathhouse (key Bath): a bathhouse bigger than a town, tiled green and white, round deep pools in rows. Bathhouse tiles (new terrain OS_PitBathTile), 26 degrees, and 22 hot pools (new feature OS_PitFeature_HotPool, softly lit, with art: a tiled rim, a brass rail, a plughole, steam).
By day: soapfish, loofah crab, towel ray. At night: steam eel, scald shark (hunts divers, 2 to 6), plug snail. The rare visitor is the bath matron, a vast whiskered grey seal. All seven with art, map sprites and tasting notes.
New PitBath.cs: by day a diver standing in or beside a pool soaks: every open injury heals a little each look (permanent scars aside), and "a hot bath at the bottom of the sea" (+5 for half a day), with a message the first time. At night the pools are cold and do nothing (a message the first time).

### Round 641, The bath matron
The bath matron (PitBath.Matron, Order, Behave; PitHunt.Watch): while the bath matron is on the drowned bathhouse, alive and up, she keeps order. Nothing turns on a diver (hunting stops, as for the pacemaker jelly), and anything already hunting gives it up and behaves, with a message the first time.
A diver soaking in a hot pool within eight steps of her, in sight, is scrubbed by her (scrubbed by the bath matron, +6 for three days, in place of the plain hot bath). Her description says so.

### Round 642, Bath salts
Bath salts (PitBath.Washroom, CompUseEffect_PitBathSalts; PitKeepsakes; SushiBar): the soapfish's lather dried, new item OS_PitBathSalts (with art, a jar of pale green crystals): three from every soapfish butchered, two from a loofah crab.
A colonist at home can take a long soak with a handful (an hour's use): a good deal of recreation (meditative), a little rest, and a soak with bath salts (+4 for a day). A jar in reach of a sushi bar and the washroom smells of the bathhouse: a slightly better review (+0.15).

### Round 643, The towel ray
The towel ray (PitBath.Fetch, Towel, TowelNear): while a diver soaks in a hot pool by day, the nearest towel ray within twelve steps comes over and waits by them. When the diver climbs out (within an hour of soaking) with a towel ray within three steps, it wraps itself round them: hypothermia mostly gone (-0.3), "wrapped in a towel ray" (+3 for half a day), and "wrapped up" over them. Once a soak.

### Round 644, Pulling the plug
Pulling the plug (PitBath.Plug; PitMapMemory.drained): at night, a diver standing at a cold pool within a step of a plug snail sitting in it pulls the snail out, and the pool drains, gurgling, into somewhere far below. On the tiles at the bottom: 15 to 45 silver in coins, one to three gold bathhouse tokens, and one time in three a ring somebody lost in the bath (the same swallowed ring a sushi bar can hand back to a regular). Three pools a dive, each once. The plug snail's description says how.

### Round 645, The boiler room
The boiler room (PitBath.Knocks, Furnace; PitMapMemory.knocks, baked): the pipes that knock at night knock in a pattern. A diver standing at a cold pool at night for twelve looks in all (about an hour) learns it and follows it to the bathhouse's boiler room: a letter, and the furnace (new feature OS_PitFeature_Furnace, with art, a riveted iron boiler with a glowing door, lit) is spawned near them, once a dive.
By the furnace (within three steps) a diver warms through (hypothermia going, warm by the bathhouse furnace, +3). Raw cesspit fish left within two steps of it bake, one a look, into simple meals (twelve a dive).

### Round 646, The stoker
The stoker (PitBath.Stoker, Hot; PitMapMemory.stokerNight, hotUntil): at three in the morning, if the boiler room has been found and a diver is awake within three steps of the furnace, the stoker comes, a huge sooty eel with a head like a coal shovel, and leaves them to stoke till dawn (a letter): 3000 Construction learned, "stoked the bathhouse furnace" (+4 for two days), and for the next day the pools run hotter and heal twice as fast. Once a night. The furnace's description hints at the hour.

### Round 647, A hot spring on the beach
- A hot spring the colony can build on the cesspit's beach (OS_PitHotSpring, 2x2, 40 stone and 6 bath salts, Joy tab, hidden until the cesspit is unlocked, beach sand only). It taps the drowned bathhouse's pipes.
- Anyone standing in it heals a little every rare tick, loses their hypothermia, and gets "a hot spring on the beach" (+4). It also glows and gives off a little heat.
- While a diver anywhere below has stoked the bathhouse furnace (hotUntil on any map), the spring runs hot and heals twice as fast; the inspect pane says so.
- Once a day at noon the pipes cough and the spring burps up something that went down a bathhouse drain: coins, maybe a gold token, maybe bath salts, rarely a ring.

### Round 648, The matron comes up the pipe
- The bath matron now remembers every diver she scrubs in the bathhouse (PitLog.scrubbed, saved).
- Once a day, when one of them sits in the beach hot spring, her whiskered head comes up through the crack and scrubs them again: "the bath matron came up the pipe" (+6 for three days, instead of the plain spring thought).
- Before she goes back down she tidies every bit of filth within four steps of the spring, harrumphing. The first time, a letter (PitLog.matronUp).

### Round 649, Bathhouse tokens
- Bathhouse tokens (OS_PitBathToken): gold discs with a brass rim, a steaming pool on one side and the matron's face on the other. They sell for 20.
- The gold from a pulled plug and from the beach spring's burp is now tokens (PitBath.Token, which falls back to plain gold if the def is missing).
- A colonist can drop a token down the crack in a beach hot spring (only usable on a map with one). The pipes knock three times, the spring runs hot for a day (PitLog.springHotUntil, counted by Stoked like the furnace below), and its next burp is generous (springTipped): 20-50 coins, a token or two back for certain, salts for certain, a 30% ring.

### Round 650, The drowned theatre
- A new stratum below the unbottom: THE DROWNED THEATRE (PitBiome "Stage", OS_CesspitLayer9_Stage). Red theatre carpet (OS_PitVelvet), and stages (OS_PitFeature_Stage: black boards, a red velvet curtain with gold fringe, footlights; it glows).
- Day roster: usherfish (crimson, brass button spots), curtain jelly (red velvet, gold fringe), prompt crab (mottled, lives in the prompt box). Night roster: ghost-light jelly, the understudy (a greasepainted grey shark that hunts divers), footlight snail. Rare visitor: the diva, a powder-pale whale who sings.
- The performance (PitStage.cs): by day a diver on a stage performs (lines and pratfalls float up as motes); after eight looks they bow. Three or more creatures within fourteen steps is a standing ovation (+7 for two days, recreation, Social and Artistic scaled by the size of the house), one or two a polite smattering, nobody "played to an empty house" (-3). A prompt crab within four steps means they never missed a line (more Social). The message counts the house and names who was in it. Once a dive per diver.
- At night the stage does nothing; the first time, a message about the ghost light and the understudy.

### Round 651, Bouquets on the stage
- Bouquets (PitStage.Bouquet): after a standing ovation the house throws things onto the stage at the performer's feet, and the message lists them.
- A sea bouquet (OS_PitBouquet, new item and art): kelp roses, glass anemones and a glowing sprig tied with curtain-jelly fringe. Set down at home it adds Beauty 20 to the room, and it wilts (deteriorates).
- Coins, 2-4 for each creature in the house.
- A fish of whatever kind made up most of the house ("the usherfish threw one of their own"), two if there were three or more of them.
- A sea pearl (OS_SeaPearl) if the house was eight or more.

### Round 652, The diva's duet
- The duet: if the diva (the drowned theatre's rare visitor) is alive on the layer when a diver bows to a house of three or more, she comes up and sings with them. "Sang with the diva" (+10 for five days) in place of the ovation, 6000 Artistic, and the message says the house wept. Bouquets are still thrown.
- The diver remembers her song (PitLog.duet). Every evening at seven, on a home map, one of them who is awake sings it, and every colonist awake within twelve steps gets "heard the diva's song" (+3 for a day). The first time, a message. Hooked into the hourly surface tick (PitStage.Dusk, ErrorOnce 81224044).

### Round 653, The understudy's big night
- The understudy's big night (PitStage.Understudy): at night the understudy, when not hunting and within six steps of a stage, performs alone (soliloquies float up). A diver watching from the house (within ten steps, in sight, not on the stage) for six looks is its first audience ever.
- It bows, the diver applauds: "the understudy's big night" (+5 for three days), and it never hunts again this dive (any manhunting it starts is given up at once, PitMapMemory.understudyApplauded). A diver going up on the stage at night resets the watching.
- It leaves three pots of greasepaint (OS_PitGreasepaint, new item and art). At home a colonist can put some on and give a show (an hour): every awake colonist within ten steps gets recreation and "a greasepaint show" (+3), and the performer learns Artistic.

### Round 654, The star at the bar
- The star at the bar (PitStage.Star, a sushi bar review hook after the washroom, ErrorOnce 81224047): a colonist with a fresh standing ovation (the applause thought) or who has sung with the diva (the duet thought) is a star.
- If a star is within the bar's stock radius when a diner reviews, the review is better: +0.2 stars ("the star of the drowned theatre was at the bar, and signed a napkin"), or +0.4 for the diva's partner, named in the review.
- The star signs a napkin: a mote and a little Social.

### Round 655, Programmes
- Programmes (PitStage.Usher, CompPitProgramme): by day an usherfish within two and a half steps of a diver hands them tonight's programme, once a dive (PitMapMemory.programmed), into their pocket. A message the first time.
- OS_PitProgramme (new item and art): a damp printed sheet named for one of fourteen drowned plays ("The Barnacle King", "Whale Overboard!", "The Last Bath of Lady Gristle"...), the title in its label and inspect pane. Beauty 3; stack limit 1 so each keeps its play.
- Performing with a programme in the pocket: the house counts as three more for the ovation, Social, Artistic and recreation, and the message says they knew the play by heart. So even two fish and a programme make an ovation.

### Round 656, The interval
- The interval (PitStage.Interval): at noon on the drowned theatre layer the curtain jellies sink (motes) and the house lights come up; a message once a day when it begins.
- During that hour, a diver within three steps of a curtain jelly is handed an interval ice cream, once a dive (PitMapMemory.iced), into their pocket.
- OS_PitIntervalIce (new food and art): a waxed-paper tub of sea-salt and something-green ice cream with a wooden spoon. Tasty raw, a little joy, a little nutrition. It melts (rots) in a day unless kept frozen.

### Round 657, The drowned company
- The colony's collection of programmes (PitLog.plays): every programme an usherfish hands out with a play the colony has not had before is added, with a message ("6 of 14"; at seven, "half a season").
- The drowned company (PitStage.Company, hourly surface tick, ErrorOnce 81224050): once the colony has seven different plays, that evening at eight the theatre's creatures come up the cesspit and play on the beach. Every awake colonist on the surface map gets "the drowned company came to us" (+6 for three days) and recreation; a letter.
- At all fourteen plays, the gala: the whole season played through the night, and the diva rises from the crystal water and sings ("the gala on the beach", +10 for five days). Each visit happens once (PitLog.company).

### Round 658, Footlights at home
- A footlight snail, butchered, leaves its glowing shell (OS_PitFootlightShell, new item and art; PitKeepsakes).
- Footlights (OS_PitFootlight, new building and art, Furniture tab, hidden until the cesspit is unlocked): two shells and 5 steel; a shell on a brass stand that glows amber (radius 6) with no power, anywhere at home; minifiable; Beauty 4.
- Footlights at the bar (PitStage.Footlit, review hook, ErrorOnce 81224051): three or more within a sushi bar's stock radius and the review is a little better (+0.15, "lit from below by footlights, like a stage").

### Round 659, The ghosts on the ghost-lit stage
- The ghosts (PitStage.Ghosts, ErrorOnce 81224052): at night, a diver within five steps of a ghost-light jelly that is by a stage (within six steps) sees the ghosts perform, once a dive (PitMapMemory.ghosted).
- If the colony has dead (first one the diver has a memory of, else a random dead colonist from the world pawns), that colonist is among the ghosts in costume and takes a bow at the diver: "saw them on the ghost-lit stage" (+4 for three days), and the diver's grief for them wears off half again as fast (PitLost.Soften, now internal). A message names them.
- With no dead, the theatre's old company performs: a message, the first time only.

### Round 660, The drowned clockworks
- A new stratum below the unbottom: THE DROWNED CLOCKWORKS (PitBiome "Clock", OS_CesspitLayer9_Clock). Brass plate floor (OS_PitBrassPlate) and mainsprings (OS_PitFeature_Mainspring: a toothed brass wheel on its side, a coiled spring, a winding key).
- Day roster: cogfish (rivet-spotted brass), tick crab (brass, clicks once a second), pendulum ray (bronze). Night roster: cuckoo eel (pale, red-striped), ratchet shark (steel blue, hunts divers), hourglass snail (sand-shelled). Rare visitor: the grandfather, a vast wood-shelled turtle marked like a clock face.
- Winding the clock (PitClock.cs): a diver at a mainspring winds it (Crafting XP, motes); sixteen looks of winding in all, shared, and the clock strikes: every creature on the layer, hunters too, is stunned for an hour, and the divers get "the clock struck and time stopped" (+3). A letter the first time; three strikes a dive.
- The cuckoos: at night, on the hour, every cuckoo eel calls "cuckoo!".

### Round 661, The grandfather's watch
- The grandfather's watch: butchering the grandfather (the clockworks' rare visitor) gives a gold pocket watch he swallowed long ago, still going (OS_PitPocketWatch, new item and art, worth 400), and 4 gold (PitKeepsakes).
- Used at home ("Wind the watch and stop time"), once: every hostile pawn on that map is stunned for about an hour, and the colonists get "the clock struck and time stopped". A message counts what froze.
- The watch is not used up: it stops for good (CompPitPocketWatch.spent, saved; label "(stopped)"), keeps its value and Beauty 6, and can't be used again.

### Round 662, The grandfather, alive
- The grandfather, alive (PitClock.Grandfather, ErrorOnce 81224055): a diver who comes within three steps of the living grandfather on the clockworks layer...
- ...carrying a stopped watch of his: he sets it going again (CompPitPocketWatch.spent cleared), so it can stop time once more. A message.
- ...otherwise, if the clock has struck this dive: he gives them his own watch, into their pocket, once a dive (PitMapMemory.grandfatherGave). The watch without butchering him.
- The watch's description now says both.

### Round 663, Hourglass sand
- Hourglass sand (OS_PitHourglassSand, new item and art): two pinches from every hourglass snail butchered (PitKeepsakes).
- Used by a wounded colonist anywhere, at home or down a dive (two seconds): every injury less than an hour old (ageTicks under 2500) is removed; older wounds and scars stay. Only usable by someone with such a wound. A message counts them.

### Round 664, The great hourglass
- The great hourglass (OS_PitHourglass, new building and art, Misc tab, hidden until the cesspit is unlocked, minifiable): 10 hourglass sand and 40 steel; Beauty 10.
- Its "Turn the hourglass" command (Building_PitHourglass, ErrorOnce 81224057): every wound less than an hour old on every colonist on the map is gone; a message counts them. Then it is disabled for fifteen days while the sand runs (saved; the inspect pane and the disabled reason say how long).

### Round 665, Under the pendulum
- Under the pendulum (PitClock.Pendulum, ErrorOnce 81224058): by day, a diver within two and a half steps of a pendulum ray for three looks running is mesmerised ("..." motes while it builds): rest set to full, "slept under the pendulum" (+3 for a day), a message. Once a dive per diver (PitMapMemory.mesmerised; the count resets if they step away, swung).
- Click, click: at night a hunting ratchet shark throws "click, click" motes now and then, so divers can hear it coming.

### Round 666, Tick crab timers
- Tick crab timers (OS_PitTickTimer, new item and art): one from every tick crab butchered (PitKeepsakes); the empty shell goes on clicking once a second.
- At the bar (PitClock.OnTime, review hook, ErrorOnce 81224059): a timer within a sushi bar's stock radius and the review is +0.15 ("every dish came out exactly on time, to the click of a crab's shell"); with a going grandfather's watch there too, +0.3 ("the bar kept the drowned clockworks' own time"). A stopped watch does not count.

### Round 667, Winding backwards
- Winding backwards (PitClock.Unwind): by night a diver at a mainspring winds the clockworks backwards instead ("*winds back*"), on its own count (PitMapMemory.unwound); the cuckoo eels call "!ookcuc" while any is wound back.
- At eight looks the night runs back: every hunting creature on the layer gives up its hunt (manhunter states recovered), the forward winding is reset to nothing, and a message counts what forgot. Twice a dive (unwinds). Forward winding by day still strikes up to three times.
- The mainspring's description says so.

### Round 668, The cog music box
- Brass cogs (OS_PitCog, new item and art): two from every cogfish butchered (PitKeepsakes).
- The cog music box (OS_PitMusicBox, new building and art, Joy tab, hidden until the cesspit is unlocked, minifiable): 6 cogs, a tick crab timer and 20 wood; Beauty 6.
- Its "Wind the music box" command (Building_PitMusicBox, ErrorOnce 81224060): it plays for a day (inspect pane says how long). While playing, every awake colonist within seven steps gets "a music box playing" (+2), or, if anyone in the colony has sung with the diva (PitLog.duet), "heard the diva's song" (+3): it plays her song.

### Round 669, A tidy round, and the strata plan
- A tidy round. The drowned stage: a performance now needs eight looks running on the boards; stepping off by day ends the show unfinished ("*exits, pursued*") and the count starts again. Every look shows a line now, and the last one says "*the last scene*", so the player can see it coming.
- Planning: Cesspit.md "To build" item 25, a new stratum every ten rounds, lists the four built so far and the next three (the drowned observatory at 670, the drowned nursery at 680, the sea's post office at 690). CookingBacklog.md's pick-up note now states where the loop is (round 669, next stratum at 670, free ErrorOnce ids from 81224061).

### Round 670, The drowned observatory
- A new stratum below the unbottom: THE DROWNED OBSERVATORY (PitBiome "Stars", OS_CesspitLayer9_Stars). Star floor (OS_PitStarFloor: dark slate set with points of light) and telescopes (OS_PitFeature_Telescope: brass, on tripods, pointing down at the floor).
- Day roster: lensfish (pale, nearly clear), orrery crab (dark blue with coloured planets set in its shell), chart ray (night blue, spotted like a star map). Night roster: comet eel (white, blue-banded), eclipse shark (black, hunts divers), moon snail (pale glowing shell). Rare visitor: the astronomer, a vast grey squid who looks through the biggest telescope.
- Charting (PitStars.cs): at night a diver at a telescope four looks running charts a constellation in the floor, one of twelve the colony has not charted (PitLog.charted): "the Kettle", "the Little Diver", "the Eel and Ladder"... 2000 Intellectual, "charted a constellation in the floor" (+3), a message with the count. Once a dive per diver. By day the floor is too faint (a message the first time).
- Cesspit.md's strata plan: the observatory struck.

### Round 671, Star charts
- Star charts (PitStars.cs): charting a constellation in the drowned observatory now leaves a star chart of it at the diver's feet (OS_PitStarChart, named for the constellation: "star chart: the Kettle").
- At home any colonist can study a chart once (CompPitStarChart keeps the readers; the inspect pane counts them): 1200 Intellectual and "studied a star chart" (+2 for a day). The chart is not used up, so one dive's chart teaches the whole colony.
- Icon: a dark blue sheet, white stars joined in pencil, a curling corner and a name strip.
- CookingBacklog.md's state note brought up to date (round 671; free ErrorOnce ids from 81224064).

### Round 672, The astronomer points
- The astronomer, alive (PitStars.cs): while the astronomer is on the observatory layer, alive and up, its glow lights the floor, so charting works by day as well as by night, and it leans over the diver's telescope and points ("*points*"): a constellation takes two looks instead of four. The first time, a letter ("The astronomer points"; PitMapMemory.toldAstronomer).
- Fixed: the clockworks' "The clock strikes" letter (round 660) printed a literal backslash-n instead of a paragraph break.

### Round 673, The star lamp
- The astronomer, dead: butchered, it leaves its eye (OS_PitAstronomerEye, PitKeepsakes), a great grey lens gone hard as glass.
- The star lamp (OS_PitStarLamp, Building_PitStarLamp in PitStars.cs): the eye on a brass stand with a flame behind it, a soft blue glow, Beauty 10; eye and 40 steel, behind the bar unlock (PitBar). At night it throws the observatory's lights onto the ceiling of its room, and colonists asleep in that room sleep under the drowned stars: +2 with few constellations charted, +4 with six, +6 "slept under all twelve" (OS_PitThought_StarLamp, three stages). Not outdoors. The inspect pane says how many constellations it shows.
- PitThoughts.Give(p, def, stage): a memory at a given stage.
- Icons for the eye and the lamp.

### Round 674, The eclipse and the Shark's Shadow
- The eclipse (PitStars.cs): an eclipse shark within ten cells of a telescope in the drowned observatory puts the floor's lights out under it, and nothing can be charted near it ("*the lights go out*"; a message the first time, PitMapMemory.toldEclipse).
- The thirteenth constellation: the first diver ever to keep looking through their looks in the dark sees the few lights the shark's shadow leaves, and charts "the Shark's Shadow", seen at no other time: a letter ("A thirteenth constellation"), 4000 Intellectual, the charted thought and its star chart. Charted once per colony; it does not count among the twelve (PitStars.Charted(), now used by the "N of 12" message and the star lamp). The star lamp shows it, very faint, once known.

### Round 675, Dining under the drowned stars
- Dining under the drowned stars (PitStars.Dining, hooked into SushiBar's review after the tick crab timer): a star lamp in the bar's room at night adds +0.15 stars (+0.25 once all twelve constellations show), "under little drowned stars thrown on the ceiling by a lamp"; star charts of three or more different constellations set out within the bar's reach add +0.1, and a little more for each beyond three (up to +0.25), "star charts to pore over between courses". Both together make a planetarium: +0.35, or +0.45 with all twelve.
- CookingBacklog.md's state note: round 675, free ErrorOnce ids from 81224067.

### Round 676, A wish on a comet
- A wish on a comet (PitStars.Comet): at night, once a dive, the first diver awake to see a comet eel go by in the drowned observatory (within fourteen cells, in sight) shuts their eyes and makes a wish, for what the colony needs most (PitWishes.Choose: the hurt healed, food, silver, or fine weather). Two times in three it comes true at home; either way a letter ("A wish on a comet") and "wished on a comet" (+3 for a day). PitMapMemory.cometWished.
- PitWishes.Come: what a wish does at home, split out of the wishing floor's Grant (round 619) so the comet can use it too.

### Round 677, The drowned moon
- The drowned moon (PitStars.MoonDay/Phase/Full/DaysToFull): the moon snails of the drowned observatory wax and wane together through each quadrum, new on its first and last days, full on the middle three. At full moon the floor is bright, and charting a constellation at night takes one look fewer (with the astronomer's help too, down to one).
- The moon shell (OS_PitMoonShell, from a butchered moon snail in PitKeepsakes; CompPitMoonShell): a pale glowing shell that goes on waxing and waning wherever it is. Its label gives the phase ("moon shell (waxing)"), and its inspect pane says how many days until full: a calendar of the drowned moon. Icon: a pale shell, a crescent lit, the rest in shadow.

### Round 678, The observatory by day
- The observatory's day life gets something to do (PitStars.cs):
- Lensfish: one hanging in the water within three cells of a telescope by day magnifies the floor through it, and the diver there can chart a constellation even by day ("*magnified*"; a message the first time, PitMapMemory.toldLens).
- Chart rays: one lying still is spotted like a star map. The first diver of a dive to stand over one by day copies its spots: a star chart of a constellation the colony already knows (the Shark's Shadow too, once found), or a nameless one before any are charted ("*holds still*"; once a dive, PitMapMemory.rayCopied). More charts for the bar's planetarium and for colonists to study.

### Round 679, The whole drowned sky
- The whole drowned sky (PitStars.Whole), the observatory's last round: charting the twelfth constellation makes every telescope swing round and up at once ("*swings up*"), and the dome opens on lights far above, answering the floor's: a letter, "The whole drowned sky". Every colonist on every map: "the drowned sky is mapped" (+4 for five days).
- The great star chart (OS_PitGreatStarChart): all twelve on one gold-bordered sheet, drawn by the diver who charted the last; Beauty 14, worth 400. Near a sushi bar, the planetarium (PitStars.Dining) counts it as all twelve. Icon: a wide blue sheet rolled at both ends, twelve little constellations with their names.
- CookingBacklog.md's state note: the observatory is finished; the drowned nursery is next, at round 680.

### Round 680, The drowned nursery
- A new stratum below the unbottom: THE DROWNED NURSERY (PitBiome "Nursery", OS_CesspitLayer9_Nursery, 14 degrees). Nursery floor (OS_PitNurseryFloor: grey-green floorboards painted with faded ducks and boats) and cradles (OS_PitFeature_Cradle: wooden, on rockers, a faded blanket, a mobile of painted wooden fish; three variants).
- Day roster: cradle fry (tiny silver fish in clouds), rattle crab (pink, lumpy round shell full of pebbles), mobile jelly (dusky pink, turning over the cots). Night roster: lullaby eel (lilac, humming), bogey shark (dark green-grey, the thing under the bed, hunts divers), nightlight snail (glowing orange shell). Rare visitor: the nursemaid, a vast old grey seal who rocks every cradle.
- The lullaby (PitNursery.cs): at night a diver who stays by a cradle three looks running rocks it and sings the nursery's lullaby without meaning to; every creature within twelve cells falls asleep for about an hour (the bogey shark too), "sang a drowned lullaby" (+3), a message. Each cradle once a dive. By day the cradles only creak (a message the first time).
- Cesspit.md's strata plan: the nursery struck; added the salt cathedral (700) and the upside-down sea (710) after the post office (690).

### Round 681, A drowned blanket
- A drowned blanket (PitNursery.cs): by day, a diver by one of the drowned nursery's cradles now and then (one look in four) lifts its blanket out, once a dive (PitMapMemory.blanketTaken): OS_PitDrownedBlanket, faded milky cream with a border of stitched ducks, still warm. The cradle stops rocking.
- At home, laid down indoors (CompPitBlanket, ticks rarely), everyone asleep in its room at night "slept under a drowned blanket" (+3 for a day). Icon: a folded blanket with yellow ducks round the border.
- CookingBacklog.md's state note says round 681 (it still said 679).

### Round 682, The nursemaid
- The nursemaid, alive (PitNursery.Rounds): at night, while the nursemaid is on the drowned nursery's layer and up, she goes from cradle to cradle humming ("*hmm, hmm-hmm*"), the bogey sharks stay asleep under the cradles (kept stunned a little at a time while she is there), and a diver rocking a cradle needs only one look, not three. A letter the first time ("The nursemaid"; PitMapMemory.toldNursemaid).

### Round 683, The nursemaid's whiskers
- The nursemaid, dead: butchered, she leaves her whiskers (OS_PitNursemaidWhiskers, PitKeepsakes), a fan of long pale whiskers bound with a strip of faded blanket into a brush.
- Used (CompUseEffect_PitWhiskers), anywhere, they hum the drowned nursery's lullaby: every manhunting animal within eighteen cells of the user stops and goes back to being an animal (Manhunter and ManhunterPermanent both end). "hummed with the nursemaid's whiskers" (+2) for the user. Once a day (CompPitWhiskers.last, shown in the inspect pane); not used up. A defence against manhunter packs.
- Icon: the pale whiskers fanned out from a cream binding with a yellow stitch.

### Round 684, Nightlight shells
- Nightlight shells: a butchered nightlight snail leaves its shell (OS_PitNightlightShell, PitKeepsakes), warm orange and still glowing, which lights a small circle wherever it lies (a glower, radius 3, orange).
- Nightlights at the bar (PitNursery.Nightlit, hooked into SushiBar's review after the drowned stars): at night, three or more nightlight shells within the bar's reach add +0.1 stars ("by the glow of a few nightlight shells"), six or more +0.2 ("which made everyone at the counter feel about six years old and safe").
- Icon: a round orange shell with a pale glowing heart and a soft halo.

### Round 685, Afraid of the light
- Afraid of the light (PitNursery.Nightlights): the bogey shark is the thing under the bed, and it is afraid of the light. At night, one that comes within five cells of a lit diver (within four cells of a living nightlight snail, or carrying a nightlight shell from round 684) stops short and turns away ("*shies from the light*", stunned a moment, so it does not bite). A message the first time (PitMapMemory.toldShy). A reason to carry a nightlight shell down; the shell's description says so.

### Round 686, A rattle
- A rattle: a butchered rattle crab leaves its shell, pebbles and all (OS_PitRattle, PitKeepsakes; stacks to ten). Shaken (CompUseEffect_PitRattle), every colonist within fourteen cells who is in a mental break that is not violent (wandering sad, hiding, bingeing and the rest; not berserk or the like) snaps out of it: nobody can stay miserable at a baby's rattle. Used up: the pebbles fall out. Can only be used when someone in earshot needs it.
- Icon: a round lumpy pink shell with shaking lines either side.

### Round 687, A nap under the mobile
- A nap under the mobile (PitNursery.Mobiles): by day a tired diver (rest below 90%, not drafted) within two and a half cells of a mobile jelly in the drowned nursery watches it turn, slowly, over the cradles, and rests as if dozing: 3% rest each look until rested ("*watches it turn*"). A message the first time (PitMapMemory.toldMobile). A way to rest on a long dive.

### Round 688, Rocked to sleep
- Rocked to sleep (PitNursery.Settle): by day, a diver who rocks a drowned nursery cradle (two looks) with a cloud of cradle fry over it (three or more within five cells) lulls them: they come down into the cradle and go to sleep on the faded blanket, and the diver lifts the whole sleeping catch out at once, two cradle fry for each fish in the cloud ("*shh*", a message). The fry are gone from the water, and the cradle is spent for the dive (rocked). A gentle way to fish the nursery.

### Round 689, The nursery sleeps
- The nursery sleeps (PitNursery.Sleeps), the nursery's last round: once ever (PitLog.nurseryAsleep), when twelve cradles (or all there are) have been rocked in one dive, by the lullaby at night or by rocking cradle fry to sleep by day, every cradle stops, the eels stop humming, and the painted ducks and boats on the ceiling come loose and sail away up into the dark: a letter, "The nursery sleeps". Every colonist on every map: "the drowned nursery sleeps" (+3, three days).
- The painted toy boat (OS_PitToyBoat), found under the blanket in the last cradle: red and white with a blue stripe and a cloth sail. Once a day a colonist sails it along the floor at home (CompUseEffect_PitToyBoat, CompPitToyBoat), and everyone awake within ten cells gains recreation (+30%). Beauty 8.
- CookingBacklog.md's state note: the nursery is finished; the sea's post office is next, at round 690.

### Round 690, The sea's post office
- A new stratum below the unbottom: THE SEA'S POST OFFICE (PitBiome "Post", OS_CesspitLayer9_Post, 10 degrees). Post office floor (OS_PitPostFloor: buckled brown linoleum, old letters stuck flat to it, stamps on everything) and pigeonholes (OS_PitFeature_Pigeonholes: tall wooden racks stuffed with pale letters, some with red stamps, a few hanging out; three variants).
- Day roster: stampfish (red and cream, sticks itself to letters), franking crab (ink blue-black, thumps every letter), envelope ray (paper cream, lies folded). Night roster: sealing-wax eel (wax red), dead-letter shark (grey-blue, guards the undeliverable letters, hunts divers), inkwell snail (glossy black shell, writes on the desks). Rare visitor: the postmaster, a vast old green-brown turtle with map-fold seams who sorts the post. Stampfish description reworded to match its art.
- Sorting the post (PitPost.cs): by day a diver who stays by a rack of pigeonholes two looks running finds a letter that can still be read (OS_PitDrownedLetter, one of sixteen letters to the drowned, kept on it by CompPitLetter; the label quotes its first words, the inspect pane the whole letter). One per rack a dive, three a dive at most. At home any colonist can read it once: "read a letter to the drowned" (+1). By night the addresses cannot be read (a message the first time).
- Cesspit.md: the post office struck. CookingBacklog.md: state at round 690.

### Round 691, Writing back
- Writing back (PitPost.cs): a colonist who reads a letter to the drowned, when the colony has dead colonists they have not yet written to, writes one of their own to the one longest gone (OS_PitOwnLetter, "letter to <them>", white with a black border; PitLog.written).
- Posting: a diver carrying it to a rack of pigeonholes in the sea's post office by day, or anyone setting it down on the floor beside a rack, posts it (PitLog.posted; PitMapMemory.postedHere). It goes in among the thousands.
- The answer: on a later dive (not the one it was posted on), the first letter sorted out of the pigeonholes is the answer, in the dead colonist's voice (five answers): a letter, "An answer from <them>"; the writer gets "an answer from the dead" (+6, four days), and their grief for that colonist wears off faster (PitLost.Soften).

### Round 692, The postmaster
- The postmaster, alive (PitPost.Hands): while the postmaster is on the sea's post office layer and up, he knows where everything is, so a rack of pigeonholes takes one look to sort, not two; and every diver who comes within three cells of him is handed a letter addressed to them, from home: from the colonist at home who thinks best of them (five letters; "*post!*"), and "a letter from home" (+4 for a day). Once a dive for each diver (PitMapMemory.postmasterGave).

### Round 693, The post box
- The postmaster, dead: butchered, he leaves his shell (OS_PitPostmasterShell, PitKeepsakes), green-brown with pale map-fold seams.
- The post box (OS_PitPostBox, Building_PitPostBox in PitPost.cs): the shell on its side on an iron post, a slot and a little door; shell and 30 steel, Misc, behind the bar unlock (PitBar). Every five days at midday a parcel comes in it, from nowhere anybody has heard of: 80-160 silver, three industrial medicine, a sea pearl, four fine meals, or a letter to the drowned readdressed to the colony; set down beside it, "Post!". The inspect pane says when the next post is due.
- Fixed round 692: the postmaster's letter from home now looks for the sender on every map up top (the colony and the cesspit's edge), not only the cesspit site's.
- Icons for the shell and the post box.

### Round 694, The dead-letter shark's stomach
- The dead-letter shark's stomach (PitPost.Stomach, from PitKeepsakes): butchered, it gives up the letters it swallowed, one or two letters to the drowned; and one time in three a dead letter addressed to one of the colonists by name, from somebody they left behind long ago (four letters; CompPitLetter.custom and addressee, saved). A message says who it is for. Read by them: "a letter for me, from the deep" (+5, two days); by anyone else, as any letter to the drowned.

### Round 695, Letters on the counter
- Letters on the counter (PitPost.Counter, hooked into SushiBar's review after the nightlights): letters to the drowned set out within the sushi bar's reach, three or more different ones, add +0.1 stars ("a few letters to the drowned on the counter to read while they waited"); six or more +0.2 ("the counter papered in letters to the drowned ... some of them wept into their soup, in a good way"). The review quotes the first sentence of one of them.

### Round 696, the post office by night: express wax seals and inkwell fortunes
- The post office by night: a sealing-wax eel within four cells of a diver posting the colony's letter at the pigeonholes after dark seals it and sends it express, and the answer comes back at once, on the same dive (PitPost.Tick; postedHere cleared, Answer called).
- Inkwell snail fortunes: a diver who stays within two cells of a living inkwell snail for three looks running watches it write their name and a fortune under it ("you will eat well tomorrow", "mind the stairs"). Once a dive per diver (PitMapMemory.inkFollow, fortuned). Seven times in ten a good one, thought OS_PitThought_Fortune stage 0 (+3), else stage 1 (-1). "*scritch*" motes while it writes.
- The drowned letter's description mentions the night express.

### Round 697, the mailbag from the post office's back room
- The mailbag: every twentieth letter sorted in the drowned post office, ever (PitLog.sortedLetters), the diver's hand goes through the back of the rack into a little back room and comes out with a drowned mailbag (OS_PitMailbag) instead of a letter.
- Opening the mailbag (CompUseEffect_PitMailbag, destroys itself) spills four drowned letters (PitPost.MakeLetter), 20 to 60 silver that was the postage, and one parcel from PitPost.Parcels (chocolate, medicine, components, gold, jade, pemmican, cloth or beer).
- Art: PitMailbag, a slumped grey-green canvas sack, wet at the bottom, with a leather strap and brass buckle and an envelope corner sticking out.

### Round 698, the stamp album
- The stamp album: a stampfish butchered peels off as a drowned stamp (OS_PitStamp, PitKeepsakes -> PitPost.Peel), printed with one of twelve designs (PitPost.Stamps, CompPitStamp.design; stacks only with its own design). The twelfth, the Last Letter, never issued, comes one time in twenty.
- "Stick it in the album" (CompUseEffect_PitStamp): if the colony's album (PitLog.stamps) hasn't got that design, it goes in, the sticker gets "a new stamp for the album" (+2, stacks to three at half), and a message counts the album out of twelve. Duplicates are refused and are for selling.
- The stamp's label shows its design; its inspect line says whether the album has it and the album's count.
- Art: PitStamp, a perforated cream stamp with a red field and a little cream fish.

### Round 699, the full stamp album, framed
- The full album, the post office's finale: the twelfth stamp stuck in (PitPost.Full) gives everyone on the map "the stamp album is full" (+5, two days), sends a letter, and puts the album behind glass: a framed stamp album (OS_PitStampFrame, Beauty 30, value 900, minified beside the one who finished it; won, not built).
- Set within the sushi bar's reach, the framed album adds +0.15 to the bar's review ("the diners kept getting up to look at the framed stamps", naming one), through PitPost.Counter, which now adds the frame to the letters on the counter (OnCounter).
- Art: PitStampFrame, a dark wooden frame on a stand with twelve little stamps in a grid, each a different colour, the last white, and a shine on the glass.
- CookingBacklog's state note now stands at round 699: the salt cathedral next at 700, then the upside-down sea at 710.

### Round 700, the drowned fairground, a new stratum, and the carousel
- A new stratum below the unbottom, the drowned fairground (key Fair): a fairground sunk whole with the lights still on, a carousel of painted horses, stalls with striped canopies, a big wheel turning in the current, a steam organ playing three notes. Floor OS_PitFairFloor (boardwalk, new terrain), 11 degrees, 18 carousel horses (new feature OS_PitFeature_Galloper, three variants of saddle and mane).
- By day: candyfloss jelly, hoopla crab, dodgem ray. At night: ghost-train eel, barker shark (hunts divers, 2 to 6), mirror carp. The rare visitor is the calliope whale, whose breath plays the steam organ. All seven with art, map sprites and tasting notes.
- New PitFair.cs: a diver who stays by a carousel horse three looks by day rides it (joy +0.25, "rode the drowned carousel" +4, stacking to three at half; each horse once a dive). At night the horses go round on their own, empty, and nobody can get on.
- The strata plan corrected: the salt cathedral (610) and the upside-down sea (597) already existed, so they are off the list; next are the drowned menagerie (710) and the drowned railway station (720).

### Round 701, hoopla and a goldfish in a bag
- Hoopla at the drowned fairground: by day a diver within two and a half cells of a living hoopla crab throws a ring at it each look (PitFair.Hoopla), five rings at most a dive; each lands one time in three or so. A ring over the crab wins the prize, once a dive each (PitMapMemory.throwing, hooplaWon).
- The prize is a goldfish in a bag (OS_PitGoldfish, Beauty 8): it remembers who won it and when (CompPitGoldfish), and says so, still going round its bag.
- Art: PitGoldfish, a clear bag of water tied with red string, an orange goldfish and two bubbles.

### Round 702, candyfloss for afters at the sushi bar
- Candyfloss for afters, at the sushi bar (PitFair.Afters, hooked into SushiBar's review after PitNursery.Nightlit): candyfloss jelly stocked within the bar's reach is served for afters, spun up pink on a stick (+0.15), and a goldfish in a bag within reach, going round on the counter, is something to watch while waiting (+0.05). Both say so in the review.

### Round 703, the calliope whale alive
- The calliope whale alive (PitFair.Calliope): while the rare visitor is on the drowned fairground, its breath plays the steam organ properly. The carousel takes riders at night as well as by day, and a ride needs only one look; the barker sharks stop circling and hang there listening (stunned each look); and up to three times a dive a whole tune comes out (8% a look), giving every colonist on the layer +0.12 joy, with a message naming the tune.
- A letter the first time it comes (PitMapMemory.toldCalliope; tunes counts the tunes this dive).

### Round 704, the calliope pipe and the steam organ
- The calliope whale dead: butchered, it gives up its blowhole, a calliope pipe (OS_PitCalliopePipe, PitKeepsakes), a curved bone pipe ringed with brass that plays one note, and three gold.
- The steam organ (OS_PitSteamOrgan, Building_PitSteamOrgan, in the Joy menu, gated behind the pit bar like the other pit furniture): a calliope pipe, steel and wood make a red and gold fairground organ. From six to nine in the evening it plays: everyone awake within twelve cells gets "the steam organ's playing" (+3, a quarter-day) and a little joy each hour.
- Art: PitCalliopePipe and PitSteamOrgan.

### Round 705, night at the fair: the ghost train and the hall of mirrors
- Night at the drowned fairground (PitFair.Ghosts, Mirrors). A ghost-train eel coming within two cells of a diver at night makes them jump ("jumped out of my skin", -1, once a dive each, "*AAH*"). A diver who follows one, within three cells for four looks running, has ridden the ghost train ("rode the ghost train", +4, once a dive), with a message.
- The hall of mirrors: a diver at night with three or more mirror carp within three cells is in it, once a dive. Seven times in ten they laugh at themselves stretched and squashed ("the hall of mirrors", +2); otherwise one reflection is somebody else ("someone else in the mirror", -2).
- New memory: ghostFollow, ghostRode, jumped, mirrored.

### Round 706, the goldfish grows: names and a bowl
- The goldfish grows: a goldfish won at hoopla now has a name from the day it is won (Captain, Goldie, Mr Bubbles, Big Steve, Marmalade...), shown in its label. Its inspect line says when it is getting big for the bag.
- After thirty days lying somewhere (the item now ticks rarely, CompPitGoldfish.CompTickRare), it has outgrown its bag: it becomes a goldfish bowl (OS_PitGoldfishBowl, Building_PitGoldfishBowl), minified where it was, keeping its name, who won it and when. Beauty 15, worth 120, blows bubbles ("*blub*").
- Art: PitGoldfishBowl, a round bowl on a wooden stand with weed, pebbles, a bigger goldfish and bubbles.

### Round 707, the dodgems
- The dodgems (PitFair.Dodgems): by day a dodgem ray within one and a half cells of a diver bumps them, one time in three a look: knocked a cell away from the ray ("*bonk!*", +0.05 joy), and the first bump of a dive gives "bumped by a dodgem ray" (+2) and a message.
- A dodgem ray beside a barker shark bumps it still for a few seconds ("*BONK*"). The sharks come by night and the rays by day, so this only happens when both are about, around dusk and dawn.
- New memory: bumped.

### Round 708, fair tickets and prizes
- Fair tickets (OS_PitFairTicket, stacks to 50, Graphic_StackCount art for one, a few, a pile): every go at the drowned fairground drops one at the diver's feet (PitFair.Ticket): a carousel ride, a hoopla win, the ghost train, the hall of mirrors, a first bump on the dodgems.
- At home, ten tickets in one stack cash in for a prize (CompUseEffect_PitTickets): a named goldfish in a bag, a drowned stamp (a random design, for the album), chocolate, beer, or candyfloss jelly.

### Round 709, the big wheel: the fairground's finale
- The big wheel, the drowned fairground's finale (PitFair.BigWheel): every go now records what it was (Ticket(p, go); PitLog.fairGone), and once ever (PitLog.fairDone), when the colony has had a go at all five (carousel, hoopla, ghost train, hall of mirrors, dodgems), the big wheel stops for the diver who had the last go and takes them to the top. Everyone in the colony gets "we did the whole fair" (+5, three days), a letter tells it, and a carousel horse comes home.
- The carousel horse (OS_PitCarouselHorse, minified at the diver's feet; won, not built): Beauty 25, worth 700, drawn with the galloper's art. Within earshot of a steam organ that is playing, it turns ("*round and round*") and the organ's listeners get twice the joy (Building_PitSteamOrgan).
- CookingBacklog's state note stands at round 709: the drowned menagerie next at 710, then the railway station at 720, with a reminder to check PitBiomes.cs for a key before planning a stratum.

### Round 710, the drowned menagerie, a new stratum, and opening the cages
- A new stratum below the unbottom, the drowned menagerie (key Menagerie): a travelling menagerie sunk with all its wagons, iron cages on wooden wheels in a ring, painted boards over them (THE SEA SERPENT, THE MERMAID (GENUINE), THE MAN-EATER). Floor OS_PitMenagerieFloor (sawdust and straw over cobbles, new terrain), 12 degrees, 16 cages (new feature OS_PitFeature_Cage, three variants of board colour and iron).
- By day: keeper wrasse, peanut crab, sawdust flounder. At night: escapologist octopus, bars eel, menagerie tiger shark (hunts divers, 3 to 7). The rare visitor is old jumbo, a vast old grey seal. All seven with art, map sprites and tasting notes (three descriptions reworded to match the art).
- New PitMenagerie.cs: by day a diver who works at a cage's lock three looks gets it open, each cage once a dive. About half the time something small is inside, not what the board says, and it swims away ("let something out of its cage", +3, stacking to three at half); about one time in eight it is the man-eater, a tiger shark, out in daylight and hunting (a letter); otherwise only straw. At night the locks can't be worked.
- Cesspit.md's strata plan: the menagerie struck; next the drowned railway station (720), then the drowned lighthouse (730).

### Round 711, the painted menagerie board
- The painted board: a cage opened in the drowned menagerie gives up its painted board about one time in three (PitMenagerie.Board), minified at the cage and keeping its words (THE MERMAID (GENUINE), THE TWO-HEADED COD, THE WORLD'S SMALLEST WHALE...), shown in its label: a menagerie board (OS_PitMenagerieBoard, Building_PitMenagerieBoard, 2x1, Beauty 8; found, not built).
- At the sushi bar (PitMenagerie.Sign, hooked into SushiBar's review): a menagerie board within the bar's reach brings diners in to see the thing it names (+0.1), and the review says what the board said.
- Art: PitMenagerieBoard, a long red board on two posts with a gold line and cream curly letters.

### Round 712, old jumbo alive
- Old jumbo alive (PitMenagerie.Jumbo): while the rare visitor is on the drowned menagerie, any menagerie tiger shark within eight cells of him is held still (cowed), and no cage opened has the man-eater in it. A letter the first time (toldJumbo).
- A diver who stays within two cells of him three looks pats him: "patted old jumbo" (+4, two days), once a dive each (patting, patted), and he leans on them ("*leans*").

### Round 713, jumbo's whisker broom
- Old jumbo dead: butchered, he leaves jumbo's broom (OS_PitJumboBroom, PitKeepsakes), his long grey whiskers bound to a stick. Once a day a colonist sweeps round with it (CompUseEffect_PitJumboBroom, CompPitJumboBroom for the day's wait): every bit of filth within nine cells is gone ("*swish, swish*"), with a message counting it.
- Art: PitJumboBroom, a wooden stick bound with twine and a fan of grey whiskers.

### Round 714, the menagerie by night: the escapologist and the bars eel
- The drowned menagerie by night. An escapologist octopus within three cells of a cage picks its lock for a diver working at it: cages can be opened at night after all, and in one look ("*click*"; a message the first time, toldEscape). Without one, the locks still can't be worked in the dark.
- A diver at night within a cell and a half of a bars eel grabs it for a cage bar: "*the bar moved!*", "the bar moved" (-1, half a day), once a dive each (grabbedBar).

### Round 715, the keeper's round and the keeper's keys
- The keeper's round (PitMenagerie.Keeper): by day a diver who keeps within two and a half cells of a keeper wrasse three looks running is led to a cage, the nearest unopened one to the wrasse ("*this one*", a message; keeperCage, once a dive).
- That cage, opened, always holds the keeper's keys (OS_PitKeeperKeys), an iron ring of keys with brass tags. A diver carrying them opens any cage in the drowned menagerie in one look, by day or by night, without an escapologist.
- Art: PitKeeperKeys.

### Round 716, fed at seven: feeding the man-eater
- Fed at seven (PitMenagerie.Feed): at night a menagerie tiger shark that comes within three cells of a diver carrying raw meat or fish in their pack takes the meat instead: up to five of it is gone from the pack, the shark drifts off full (stunned about an hour, its hunting state ended), "*gulp*".
- The diver gets "fed the man-eater" (+2, two days), once a dive each (fedShark); at seven in the evening exactly it is feeding time ("*fed at seven*") and the thought is "fed the man-eater at seven" (+4).

### Round 717, peanuts: bar snacks and old jumbo
- Peanut crabs at the sushi bar (PitMenagerie.Snacks, hooked into SushiBar's review before the menagerie board): stocked within the bar's reach they go out salted in a bowl on the counter, free with drinks (+0.1), and the review says so.
- Peanuts for old jumbo (PitMenagerie.Peanut): a diver carrying peanut crabs in their pack within four cells of old jumbo throws him one (one crab used), he catches it ("*catches it*"), and the diver gets "threw old jumbo a peanut" (+3), once a dive each (threwPeanut).

### Round 718, the mermaid (genuine)
- THE MERMAID (GENUINE) (PitMenagerie.Mermaid): one time in four, a cage opened whose board says THE MERMAID (GENUINE) is telling the truth. She is there, says nothing, and goes; a letter tells it; and she leaves a scale in the straw.
- The mermaid's scale (OS_PitMermaidScale, CompPitMermaidScale, Beauty 20, worth 500): at night, anyone asleep in a room with it dreams of her ("dreamt of the mermaid", +3).
- Art: PitMermaidScale, a fan-shaped scale green shading to silver with a rainbow sheen.

### Round 719, the last parade: the menagerie's finale
- The last parade, the drowned menagerie's finale (PitMenagerie.Parade): once ever (PitLog.paradeDone), when twelve cages (or all there are) have been opened in one dive, everything that was let out comes round the ring in a line to a drum (eight harmless menagerie creatures spawned at the last cage) and goes off into the dark. Everyone in the colony gets "the last parade" (+5, three days), and a letter tells it.
- The parade drum (OS_PitParadeDrum, left by the last wagon): once a day a colonist beats it (CompUseEffect_PitDrum, CompPitDrum), and everyone awake within fifteen cells gets +0.2 joy ("*boom, boom, boom*").
- Art: PitParadeDrum, a red bass drum three-quarter on with gold rope, a cream head with a painted maned beast and a beater.
- CookingBacklog's state note stands at round 719: the drowned railway station next at 720, then the lighthouse at 730.

### Round 720, The drowned railway station: departures boards and the train that comes in once a dive
- A new stratum, the drowned railway station (key "Station"): a station sunk whole under a green iron and glass roof, with platforms going off into the dark, a clock stopped at a quarter to, and departures boards whose letters still turn over. Its floor is a new platform floor (cracked grey flagstones with a worn MIND THE GAP line); slate rock; 9 C.
- Departures boards (OS_PitFeature_Departures, three drawn variants): a black split-flap board on two iron legs with a clock on top and one row in amber.
- Seven creatures. By day: the porter crab, the signal ray and the whistle fish. By night: the coal eel, the tail-lamp snail and the guard shark, which hunts. Rarely the night mail, a whale lit like a train.
- The train (PitStation.cs). Each dive picks an hour between 06:00 and 22:00 for the train. A diver who stands under a board for two looks reads it (*clack-clack*), gets a place and the hour, and learns whether it's now or already gone. At that hour the train comes in once: a letter, and every diver on a platform (within 5 of a board) gets "saw the drowned train come in" (+4).

### Round 721, Tickets, please: porter crabs hand out platform tickets, the guard shark punches them
- Tickets, please. By day a porter crab hands a platform ticket (OS_PitPlatformTicket, a buff card with a green stripe) to any diver who stands beside it for two looks, once a dive each. If the diver carries 5 silver it takes the fare; if not it waves them through on trust. The ticket goes in the diver's inventory.
- At night the guard shark checks tickets (a new check in PitHunt). The first time it would have turned on a diver who carries a ticket, it punches one (*tickets, please*), which uses it up, and then leaves that diver alone for the rest of the dive. A diver without a ticket is hunted as before.
- Spare tickets come home and can be carried down again next dive, or sold.

### Round 722, The station tea room at four, and a whistle fish kettle at the sushi bar
- The tea room. At four o'clock, once a dive, the shutters of the drowned station's tea room go up by themselves. Every diver on a platform (within 5 of a departures board) gets "tea at the drowned station" (+3: stewed tea and a stale bun, exactly right) and a *sip*. If nobody is on a platform, the message says so.
- A whistle fish for a kettle. At home, a whistle fish in stock by the sushi bar whistles through its gills like a kettle coming to the boil. It's a new sushi bar review hook (+0.1 stars), placed before the peanut crabs.

### Round 723, The night mail's sack of post and the gold-edged season ticket
- The night mail, butchered, now gives a sack of drowned post (the post office's mailbag, so its letters can be opened at home like any other) and a season ticket (OS_PitSeasonTicket): a dark blue gold-edged card in a leather wallet, ALL LINES, ALL STATIONS, ALL HOURS.
- Carried down, the season ticket gets its holder past the guard shark every dive. It dips its head like a guard touching his cap, and never punches it. It's checked before ordinary platform tickets, so those aren't used up while a season ticket is carried.
- The night mail's description now mentions what's in it.

### Round 724, All aboard: riding the drowned train with a ticket, and souvenir snow globes
- All aboard. When the drowned train comes in, a diver on a platform carrying a ticket gets on. A platform ticket is used up; a season ticket is only shown. The train sets them down at the far end of the station, by the departures board furthest from where they boarded, with "rode the drowned train" (+6, four days) instead of only seeing it.
- Each rider brings back a souvenir snow globe (OS_PitSouvenirGlobe, beauty 12): a tiny station under a green roof, snowing, A PRESENT FROM on the base. Its comp (CompPitSouvenir) remembers the place, which is shown in the label, and the rider, which is shown on inspect.
- The train letter now names who got on and where they were set down.

### Round 725, Ever-coal: a lump still alight from a coal eel, that glows and warms a room at home
- Ever-coal. A coal eel, butchered, now gives one lump of ever-coal (OS_PitEverCoal), still alight: black, with glowing orange cracks, warm to hold, smelling of trains.
- Set down at home it glows ember-orange (radius 3) and warms the room gently up to 21C. This uses vanilla glower and heat-pusher comps on an item, so there's no new code.
- The coal eel's description now mentions the lump of coal that's still alight.

### Round 726, The line is clear: turn a signal ray to green and the train comes early
- The line is clear. A signal ray lies on the tracks at danger, red spots up. A diver who crouches beside one (within 2) for two looks turns it over, once a dive: its underside is pale green (*clunk* GREEN).
- If the train hasn't come and isn't due within the hour, it's brought forward to the next hour, and every departures board flashes the new time. If it's already been, or is due anyway, the message says so.
- This means a diver who wants to see or ride the train can make it come when they're on the platform. The signal ray's description now mentions its green underside.

### Round 727, Lost luggage: follow a tail-lamp snail's red light at night to a steamer trunk
- Lost luggage. At night, a diver who stays beside a tail-lamp snail (within 2) for three looks follows its little red light down the line to a siding. Once a dive, a steamer trunk (OS_PitLostTrunk) is set down there, with a LEFT LUGGAGE, UNCLAIMED label.
- Brought home and opened (CompUseEffect_PitTrunk, then the trunk is used up), it holds 80-160 silver in a tobacco tin, an old duster, collar shirt, bowler, cowboy hat or trousers (normal or good quality), one to three platform tickets, and a 35% chance of a snow globe from a place nobody has heard of.
- The tail-lamp snail's night role is filled in, and the silver from the trunk can pay the porter crab's fare.

### Round 728, The station cat: once ever, somebody gets off the drowned train
- The station cat. Once ever (PitLog.stationCat), when the drowned train comes in, there's a 40% chance somebody does get off: a small tabby cat, quite dry, that walks up to the nearest diver as if it had been expecting them. Its brass collar tag says CLACKERS, TICKET, WHISTLE, QUARTER-TO or similar.
- It joins the colony tame (vanilla Cat) and is waiting at home at the trade drop spot "as if it had taken a shortcut". This is so a tame animal is never lost when an empty layer closes. The train letter tells the story.

### Round 729, Trainspotting: every station on the drowned line, and a framed map of it
- Trainspotting, the drowned railway station's finale. Every place a diver reads off a departures board or rides the train to is spotted, and kept forever in PitLog.stationsSeen. Boards now lean 60% towards places the colony hasn't spotted yet. Each new one gets a message: "A new station on the drowned line, spotted: Undertown. That's 3 of 8."
- When all eight are spotted (once ever, lineDone): a letter (every board in the station turns over at once to THANK YOU), "every station on the drowned line" (+5) for every colonist, and a framed map of the drowned line (OS_PitLineMap, beauty 30, minified, in the spotter's pack). It's a cream sheet with a red main line, blue and black branches, every station marked, and an unnamed circle at the end of the line.
- The station is struck in the strata plan as built. Next is the drowned lighthouse at 730.

### Round 730, The drowned lighthouse: spiral stairs going down to a lamp that still turns
- A new stratum, the drowned lighthouse (key "Lighthouse"). A lighthouse drowned whole on its rock and upside down: its door is at the top, the spiral stairs go down, not up, and at the bottom the great lamp is still lit and turning. The floor is new black lighthouse rock with iron rings and whitewash splashes; slate rock; 7C.
- Spiral stairs (OS_PitFeature_SpiralStair, three drawn variants): from above, a round well with an iron rail, wedge steps going round and down into the dark, and a warm light glowing up from the bottom.
- Seven creatures. By day: the lens jelly, the foghorn cod and the stair eel (red and white like the tower). By night: the wick octopus, the beam ray and the wrecker angler, which swings a false light and hunts. Rarely the lightkeeper, an enormous old oilskin-yellow grouper. Descriptions were reworded to match the art; the wickfish became the wick octopus.
- Down to the lamp (PitLighthouse.cs). A diver who stands on a spiral stair for two looks goes down to the lamp, once a dive each, and gets "went down to the lamp" (+4). The first time each dive, the beam goes round the whole layer: every wild hunter is dazzled (stunned for 15 seconds) and stops hunting whoever it was after.

### Round 731, The keeper's log: an entry in the keeper's hand every dive, read at home
- The keeper's log. Every first descent to the lamp in a dive writes an entry in the keeper's hand, kept forever in PitLog.keeperLog. It has the full date, the hour, who came down the stair, how many beasts were in the beam, and one of twelve keeper's remarks ("The stairs are one step longer than yesterday. I counted."). From the second entry on, a message quotes it.
- The first entry ever brings the logbook home (OS_PitKeeperLog, a green cloth book with a red spine and a gold title, in the diver's pack), with a letter: the ink on the last line was still wet.
- Read at home (CompUseEffect_PitKeeperLog), it opens a window with every entry. The last one is always the latest dive. The reader gets "read the keeper's log" (+2).

### Round 732, Lens glass from lens jellies, throwing rainbows across the sushi bar
- Lens glass. A lens jelly, butchered, leaves a curved, ringed piece of glass like a piece of a lighthouse lens (OS_PitLensGlass), with a faint pale glow (radius 2) and beauty 15 in a room. The lens jelly's description says so.
- Rainbows at the bar. A piece of lens glass within reach of the sushi bar throws rainbows across the counter. It's a new review hook (+0.1 stars), placed before the whistle fish kettle.

### Round 733, The wrecker angler's false light: no fooling divers who have seen the true lamp
- The false light. At night the wrecker angler swings a lure like a lit window on a shore. A diver who has been down to the true lamp this dive knows the difference: the wrecker angler doesn't turn on them (a new check in PitHunt, PitLighthouse.TrueLight), and a message says they aren't fooled.
- A diver who hasn't been down to the lamp is warned once a dive, as a small threat, when it first shows them its light, and is hunted as before. So going down a stair first is now protection as well as a mood.
- Butchered, the wrecker angler leaves its lure (OS_PitFalseLight): a warm yellow glowing bulb on a dark stalk that lights a room at home (radius 6), needs no fuel, and is "honest now". The angler's description mentions both.

### Round 734, Trimming the wick: the lightkeeper shows a diver the lamp, and the beam goes round every hour
- Trimming the wick. A diver who keeps within 3 of the lightkeeper (the rare visitor, alive) for two looks is led down a stair by it to the lamp, once a dive. They trim the smoking wick and get "trimmed the lighthouse's wick" (+5, "I think I'm the assistant keeper now"). There's a letter, and the keeper's log gets a line ("p has steady hands").
- From then on, for the rest of the dive, the lamp burns brighter: its beam goes round the whole layer every in-game hour, and every hunter on the layer is dazzled each time, with a message when it catches any.
- The lightkeeper's description mentions it. This makes the rare visitor worth keeping alive rather than only butchering.

### Round 735, Fog on the drowned lighthouse: hunters see half as far, and only the foghorn cods show the stairs
- Fog on the drowned lighthouse. Once a dive, at its own random hour between 03:00 and 20:00, a thick white fog comes in for three hours, with the game's Fog weather if it has one and Clear again after. A message comes when it comes in and another when it lifts.
- In the fog every hunter sees half as far (a new line in PitHunt).
- But the spiral stairs are lost in it too: a diver can't go down a stair in the fog unless a foghorn cod is within 6 of it. The cods low all through the fog (*BWOOOM*), and that is how the stairs are found. The foghorn cod's description says so.

### Round 736, A lighthouse lamp at home: lens glass and a false light, its beam dazzling enemies at night
- A lighthouse at home (OS_PitLighthouseLamp, Furniture, behind the same cesspit unlock as the other cesspit buildings). It's built from one piece of lens glass, one wrecker's false light and 40 steel: a little red-and-white banded lighthouse, drawn two cells tall on one cell, with a glowing lamp room. It lights its corner (glow radius 9).
- At night (20:00 to 06:00), once an hour, its beam goes round: every hostile within 18 cells is dazzled (stunned 5 seconds), with a message when it catches any. It's a small night defence earned by doing two of the lighthouse's things.

### Round 737, Wick octopuses light the stairs in the fog, and leave wick-lights
- Wick octopuses light the stairs. At night, in the lighthouse's fog, a spiral stair with a wick octopus within 3 of it is lit and can be found and gone down, as if a foghorn cod were lowing by it. So fog at night has two kinds of help.
- Wick-lights. A wick octopus, butchered, leaves a wick-light (OS_PitWickLight): a thumb-sized flame on a curl of dark wick that doesn't go out in water. A diver carrying one can always find a stair in fog. The wick octopus's description mentions both.

### Round 738, Counting the steps behind a stair eel: always one more than last time
- Counting the steps. By day, a diver who keeps beside a stair eel (within 3) for two looks follows it down a spiral stair, counting, once a dive. There are 112 steps plus one for every count before: always one more than the last time anyone counted (PitLog.stairSteps, kept forever).
- The count floats up over the diver, a message gives it and the last count, they get "counted the lighthouse steps" (+2), and the keeper's log notes it ("I make it 117 too. It was 116."). The stair eel's description mentions it.

### Round 739, Relieved of duty: the keeper hands over the light, a telescope, and home lamps sweep further
- Relieved of duty, the drowned lighthouse's finale. When the keeper's log reaches twelve entries (from dives, trimmed wicks and counted steps), the next descent to the lamp, once ever, finds one more entry: the keeper relieved of duty by the colony, by name ("The light is theirs now. Keep it lit. Mind the wrecker. Count the steps.").
- That gives a letter, "the light is ours" (+5) for every colonist, and the keeper's brass telescope (OS_PitKeeperTelescope: a decorative building on a tripod, beauty 28, minified, in the diver's pack) with a card, FOR THE NEW KEEPERS.
- From then on, every lighthouse lamp at home sweeps 28 cells instead of 18.
- The lighthouse is struck in the strata plan as built. Next is the drowned lido at 740.

### Round 740, The drowned lido: diving boards over pools of air at the bottom of the sea
- A new stratum, the drowned lido (key "Lido"): an open-air lido from a seaside town sunk whole, with white terraces, changing huts, turnstiles and diving boards. Its floor is new lido tiles (white with painted 3FT, 6FT, NO DIVING); marble; 14C.
- Pools of air. The first look of a dive lays a 7-by-4 pool beside every diving board, on open floor only, in a new terrain (OS_PitLidoPool, pale blue). It's full not of water but of air, and PitLandmarks.IsAir now counts it as an air pocket, so a diver standing in it breathes and their air comes back.
- Diving boards (OS_PitFeature_DivingBoard, three variants): a white iron frame with a ladder and a long board with a red tip. A diver who stands on one for two looks (*boing*) dives off it, once a dive each: moved into the pool of air (*SPLOSH*), with "dived into a pool of air" (+5).
- Seven creatures. By day: the bathing-cap jelly, the costume mullet and the deckchair crab. By night: the turnstile eel, the chlorine ray and the drain shark, which hunts. Rarely the lifeguard, a great red sea lion in the high chair. Descriptions reworded to match the art.

### Round 741, The lifeguard keeps hunters off the pools, and its whistle stops one a dive anywhere
- The lifeguard on duty. While the lifeguard (the rare visitor, a great red sea lion) is alive on the drowned lido's layer, nothing that hunts turns on a diver in a pool of air or within 2 of one (PitLido.Guarded, a new check in PitHunt). Now and then: *PHWEEE*.
- The lifeguard's whistle. Butchered, the lifeguard leaves its whistle (OS_PitLifeguardWhistle, a chrome whistle on a red cord). A diver carrying it, on any cesspit layer, blows it the first time something turns on them in a dive: that hunter is stopped and stunned for 10 seconds, with a message. Once a dive per diver.
- The lifeguard's description mentions both: keep it alive for the pools, or take the whistle everywhere.

### Round 742, Deckchairs folded up in deckchair crabs, a seaside sit at home
- Deckchairs. A deckchair crab, butchered, now and then (35%) has a whole deckchair folded up inside it (OS_PitDeckchair, minified, ready to place): a wooden frame with a red-and-cream striped canvas sling.
- At home it's a sittable seat (comfort 0.8, beauty 4). A colonist sitting in it, awake and still, gets "a sit in a deckchair" (+3, half a day; "I could hear the sea") from Building_PitDeckchair.
- The deckchair crab's description mentions it.

### Round 743, Closing time at the drowned lido: the bell, the lifeguard off duty, and a drain shark
- Closing time. The drowned lido is open from eight till six. At six o'clock, once a dive, the closing bell rings on every diving board (*DING DING DING*), with a small-threat message.
- A drain shark comes up out of the deep end of one of the pools of air: it's spawned at the far end of a random board's pool, and it's a hunter.
- The lifeguard only keeps the pools while the lido is open (PitLido.Open). After closing, anyone still in a pool is on their own, though a carried lifeguard's whistle still works. The lifeguard's description gives the hours.

### Round 744, The lido café at eleven, and jelly ices at the sushi bar
- The café. At eleven o'clock, once a dive, the café on the drowned lido's terrace opens. Every diver on the layer has an ice (*lick*): a wafer, a cone, or a lolly tasting of strawberries and salt, and "an ice at the lido" (+3).
- Jelly ices. At home, a bathing-cap jelly in stock by the sushi bar makes jelly ices for afters. It's a new review hook (+0.1 stars), placed before the lens glass rainbows. The jelly's description mentions it.

### Round 745, Chlorine rays
Chlorine rays in the drowned lido: a diver who keeps beside one for two looks has it glide over them, once a dive, and every jelly sting and pitch lamprey on them is removed.
A new mood, "smell of swimming baths" (+2), and a message counting what was cleaned off.
The chlorine ray's description says so.

### Round 746, Turnstile eels
Turnstile eels in the drowned lido: the first time a diver comes beside one in a dive, a ticket from the drowned station (season ticket shown, platform ticket used up) lets them through and the rusted coin box spills 12-40 silver at their feet, with a mood "let in at the turnstile" (+2).
Without a ticket the eel winds round their ankle and holds them (a short stun).
PitStation.Board is now public so the lido can check tickets the same way the train does.

### Round 747, The wave machine
The wave machine at the drowned lido: at three o'clock, once a dive, a siren whoops and swells of air roll down every pool of air.
Everyone standing in a pool, diver or fish, is carried up to four cells to the far end (staying in the pool); divers carried are "rode the wave machine" (+4), and costume mullets surf.
The costume mullet's description says so.

### Round 748, Lost property
Lost property: the drain shark lives in the drowned lido's drain, where everything dropped in a pool went, and butchered it gives up two gold (wedding rings) and one thing a bather lost, picked from a pocket watch, a rattle, a season ticket, a tank key or a wishing coin from earlier strata.
A message tells what was in it, and the drain shark's description says so.

### Round 749, The diving gala
The diving gala, the end of the drowned lido: every dive off a diving board is now counted, ever, and when costume mullets are about they hold up scorecards (three judges and a mean, shown as motes and in the message).
On the colony's eighth dive off the boards the gala happens: a letter (the terraces packed with fish, a band on the café roof, a banner), every colonist everywhere is "we won the diving gala" (+6 for six days), and the diver is handed the diving gala cup (a new minified art building, Beauty 30, with its own icon).
From then on the lifeguard keeps the pools for the colony even after closing time.
The lido is struck in Cesspit.md as built. Next is the drowned department store at 750.

### Round 750, The drowned department store
A new stratum, the drowned department store (key "Store", PitStore.cs): a great store sunk whole, six floors with the sea in the windows, with a new floor (shop carpet, deep red with gold lozenges) and a new feature, the escalator (brass and black rubber, a DOWN arrow, three art variants).
Down only: a diver who stands at an escalator for two looks is carried to another escalator on the layer, a floor further down each time, and a voice calls what is on the floor (ground floor perfumery, haberdashery, kitchenware, hardware, the bargain basement, the bargain basement under the bargain basement, odd gloves and single shoes, things nobody wanted, returns, and "there is no bottom floor", then only numbers). "Went down the escalator" (+2); once an hour per diver; the deepest floor ever reached is remembered and a new record is noted.
Seven creatures: by day the mannequin crab, hatbox snail and price-tag squid; by night the lift-operator angler, fur-coat cuttle and the floorwalker shark (a hunter); and very rarely the grotto seal. Descriptions were reworded to match the art.
Fix: round 749's diving gala mood shared its def name with the drowned theatre's gala mood (OS_PitThought_Gala); the lido's is now OS_PitThought_DivingGala. A check found no other duplicate def names in Cesspit.xml.

### Round 751, The lift
The lift in the drowned department store: the lift-operator angler is the only way up. A diver who comes within 2 of one alive is taken in (CLANG, "going up") and set down by another escalator one floor higher, and the voice calls that floor.
From the ground floor it goes to the top: the restaurant and the roof garden, where once a dive there is a table laid under the water and hot tea and little cakes, "tea in the roof garden" (+3), and the floors count again from the ground.
It shares the once-an-hour limit with the escalators; the angler's description says so.

### Round 752, The grotto seal's presents
The grotto seal's presents: while the grotto seal (the drowned department store's rare visitor) is alive, a diver who stays beside it for two looks is asked what they want and, once a dive each, handed a grotto present (a new item, red paper and a gold ribbon, with its own icon).
Opened at home it gives a painted toy boat, a rattle, six chocolates, two wishing coins or a cog music box (packed up), and "a present from the grotto" (+4 for three days).
A diver who is abrasive, a psychopath or a pyromaniac gets a lump of coal instead: an ever-coal from the drowned station, which never goes out.

### Round 753, Posing and hiding among the coats
The windows and the rails in the drowned department store. By day a diver who stays beside a mannequin crab for two looks strikes the same pose, once a dive: "posed in the shop window" (+2).
By night a diver standing still beside a fur-coat cuttle, among the coats, is taken for a coat: nothing that hunts on the store's layer turns on them (a new check in PitHunt, after the lifeguard), with a message the first time each dive.
I put the hiding on the night creature because the store's only hunter, the floorwalker shark, comes out at night, when the day's mannequin crabs are gone.

### Round 754, Everything must go
Everything must go: the first escalator ride in a dive that lands on the drowned department store's bargain basement or deeper finds a bargain bin, and the diver picks up one bargain for nothing (2 components, 2 medicine, 25 cloth, 8 chocolate, a parka or a cowboy hat), its price tag crossed out three times down to FREE.
At home, a price-tag squid in stock by the sushi bar puts up a specials board, everything reduced and reduced again (a new review hook, +0.1 stars). The squid's description says so.

### Round 755, Staff only
Staff only: a floorwalker shark, butchered, leaves its name badge (a new item with its own icon: FLOORWALKER, MAY I HELP YOU?). A diver carrying it, on any layer, is staff, and no floorwalker shark turns on them (a new check in PitHunt).
The grotto seal, butchered, leaves its sack: three grotto presents, none with the butcher's name on, and every colonist but psychopaths is "the grotto seal is dead" (-3 for four days), with a message.
Both creatures' descriptions say so.

### Round 756, Millinery
Millinery: a hatbox snail, butchered, leaves its shell 40% of the time, and it is a hatbox (a new item with its own icon, cream and dusty pink bands, a cord handle).
Opened at home: tissue paper and a hat (bowler, cowboy hat, tuque, top hat, beret or tribal headdress, whichever exist in the game), Good or sometimes Excellent, never worn; "a new hat" (+2).
The snail's description says so.

### Round 757, The deep floors
The deep floors of the drowned department store: below the bargain basement each floor has its own bin, searched the first time an escalator ride lands there in a dive.
Under the bargain basement, a till drawer of change (30-70 silver); odd gloves and lids, a bin of tin lids (10-20 steel); things nobody wanted, a fruitcake (a fine meal, still good, it always is); returns, one thing from an earlier stratum (lens glass, ever-coal, a whistle, a calliope pipe, a cog, a moon shell or a platform ticket) with a returns slip; and on the floor with no bottom, a bin with no bottom, "the floor with no bottom" (-1).

### Round 758, Lift music
The tannoy: at eleven at night, once a dive, the drowned department store's tannoy plays lift music through every floor. Every wild thing on the layer that has turned on someone forgets it (recovers), the floorwalker sharks stop and sway for a while (stunned 600 ticks), and every diver is "lift music" (+1).

### Round 759, The closing-down sale
The closing-down sale, the end of the drowned department store: the first time anyone rides down to the floor with no bottom, every light in the store comes on at once, the tannoy thanks the colony by name, the fish line the aisles, and the lift-operator angler hands the diver the store's till (a letter).
Every colonist everywhere is "the closing-down sale" (+5 for five days).
The department store till is a new minified building for home with its own icon (brass, round white keys, a price window): once a day it rings itself up, ka-ching, and leaves 6 silver.
The store is struck as built in Cesspit.md, and two more strata are planned after the planetarium: the drowned ballroom (770) and the drowned launderette (780).

### Round 760, The drowned planetarium
A new stratum, the drowned planetarium (key "Planetarium", PitPlanetarium.cs), the observatory's twin: a great dark dome over rings of tip-up seats, with a new floor (planetarium carpet, dark blue) and a new feature, the star projector (black iron, two globes studded with lenses on a stalk, throwing stars; it glows faintly; three art variants).
The sky that never was: a diver who stands by a projector for two looks looks up, once a dive, and sees a constellation from a sky that never was, one of 24, each with what it is said to mean (the Kettle, the Drowned Horse, the Lesser Spoon, the Ladder Going Down, the Sleeping Aunt, the Empty Chair...). Unseen ones come first; the colony's tally is kept forever, and a new one is "a sky that never was" (+2).
Seven creatures: by day the usher crab, dome jelly and orrery fish; by night the projector octopus, meteor eel and the blackout shark (a hunter); and very rarely the crater whale, which is the moon while it stays. Descriptions reworded to match the art.

### Round 761, Wishing on meteor eels
Wishing on meteor eels in the drowned planetarium: the first time in a dive a diver sees a meteor eel shoot across (within 9 cells, in line of sight), they make a wish: an inspiration if one is to be had, and either way "wished on a shooting star" (+3 for two days).
The meteor eel's description says so (and now it is gone "almost" before anyone can wish).

### Round 762, The tip-up seats
The tip-up seats: a diver who keeps beside an usher crab in the drowned planetarium for two looks is shown to a seat, once a dive, tips back, and naps under the stars of the sky that never was: rest +35%, "a nap under the stars" (+2).
At home, a dome jelly in stock by the sushi bar hangs over the dining room like a night sky (a new review hook, +0.1 stars).
Both creatures' descriptions say so.

### Round 763, The celestial globe
The celestial globe of the sky that never was: once the colony has seen six of the planetarium's constellations, the next diver to look up is given, once ever, a celestial globe (a new minified art building with its own icon, dark blue with gold stars on a brass stand), with a letter.
At home it shows, on inspection, how many of the 24 constellations the colony has seen and their names; near a sushi bar it adds 0.01 stars per constellation seen, up to 0.2 (a new review hook).

### Round 764, The moon
The moon: while the crater whale (the drowned planetarium's rare visitor) is alive on the layer, it is the moon. The first time in a dive, a message, and every diver is "a moon under the sea" (+3).
While it hangs there, no blackout shark hunts anyone (a new check in PitHunt). Both creatures' descriptions say so.

### Round 765, A piece of the moon
A piece of the moon: the crater whale, butchered, leaves a round pale pocked stone (a new item with its own icon, with a soft white glow) that gives off moonlight wherever it is set down (glow radius 5) and is beautiful (Beauty 25, worth 400).
The crater whale's description says so.

### Round 766, The planetarium show
The show: at seven in the evening, once a dive, the drowned planetarium's projectors dim and a voice from the dome tells the story of a constellation the colony has not seen yet, with one of six endings, while its stars are drawn across the dome. It counts as seen, every diver on the layer is "the planetarium show" (+2), and it can bring the celestial globe if that was the sixth.
The globe gift was moved into its own method so both the projectors and the show can give it.

### Round 767, Stars on the ceiling
Stars on the ceiling: a projector octopus, butchered, leaves the lens it sat on half the time: the star projector lens, a new minified building with its own icon (black iron, a blue lens, a faint beam of stars) that glows faint blue (radius 6).
Set down in a room at home it throws the sky that never was onto the ceiling, and every colonist asleep in that room is "stars on the ceiling" (+3). The octopus's description says so.

### Round 768, The sun of a small system
The sun: a diver who stands still in the drowned planetarium with two or more orrery fish within 3 cells for two looks is taken for the projector, and the fish go round them instead, once a dive: "the sun of a small system" (+2) and +30% recreation. The orrery fish's description says so.

### Round 769, The twenty-fifth constellation
The twenty-fifth constellation, the end of the drowned planetarium: every look up at the dome is now counted for the colonist who looked. When the colony has seen all 24 constellations of the sky that never was (by the projectors or the seven o'clock show), the dome goes dark and the projectors draw a new one, in the shape of the colonist who looked up most, and the voice names it after them (a letter).
Every colonist is "a constellation of our own" (+5 for six days), and that colonist "I am in the sky" (+10 for ten days). The celestial globe's inspection shows the twenty-fifth, and a sushi bar by the globe gets +0.05 more and a line about finding them on it.
The planetarium is struck as built in Cesspit.md. Next is the drowned ballroom at 770.

### Round 770, the drowned ballroom and the dance card
The drowned ballroom (`PitBallroom.cs`), a new stratum below the unbottom: herringbone parquet (`OS_PitParquet`), gilt mirrors in the description, and chandeliers (`OS_PitFeature_Chandelier`, glowing warm, new art) swaying in the water.
The dance card: a diver who stands under a chandelier a moment has their dance, once a dive. Two divers under chandeliers at once dance together ("danced together", +5 for two days); otherwise the partner is a waltz crab, sequin fish, tango squid or masquerade cuttle that is about, or nobody, which is allowed ("had a dance", +3). One of 16 dances is played (one not yet danced, if there is one), and PitLog.danceCard keeps the colony's dance card.
Seven creatures: waltz crab, chandelier jelly, sequin fish by day; tango squid, masquerade cuttle, cutting-in shark (hunter) by night; the wallflower whale, rare. ErrorOnce 81224153 for the ballroom's tick.

### Round 771, may I cut in?
May I cut in? At night, when two divers are dancing together under the drowned ballroom's chandeliers and a cutting-in shark is about, it cuts in. The partner is whirled away across the floor (7 to 14 cells, stunned a moment, "cut in on", -2), and the other dances the rest of the dance with the shark ("danced with a shark", +6 for three days).
A cutting-in shark will not hunt a diver it has danced with for the rest of that dive (PitMapMemory.sharkDanced; PitBallroom.Partnered, a new skip in PitHunt). The shark's description says so.

### Round 772, the band, slow numbers and fast
The band: somewhere in the drowned ballroom a band of fish plays a new number every hour, from a set of four for the season (spring, summer, autumn, winter: sixteen tunes, such as the Frogspawn Rag and Snow That Never Lands), slow and fast by turns.
During a slow number no hunter in the ballroom starts a hunt (PitBallroom.Slow, a map-wide hush in PitHunt beside the bone choir and the bath matron). Hunters that are already after a diver keep going. Each number is called out over the chandeliers ("*slow number*", "*fast number!*"), and a message says which it is, so divers know when to keep still and when to get across the floor. PitMapMemory.bandHour.

### Round 773, the masquerade
The masquerade: half the time a masquerade cuttle's body holds a masquerade mask (`OS_PitMasqueradeMask`, a gold half-mask on a stick banded like the cuttle, with red feathers; Beauty 6, new icon). The cuttle's description says so.
A diver carrying it, on any layer of the cesspit, is not known at first: each hunter that sees them says "who is that?" and leaves them be for an hour, once a dive, then works it out (PitBallroom.Masked, a new skip in PitHunt; PitMapMemory.maskFooled keeps the tick each hunter was fooled).

### Round 774, midnight, and a chandelier comes down
Midnight: once a dive, at midnight, one of the drowned ballroom's chandeliers creaks on its chain (a ThreatSmall message, "*creak*" over it), and about ten seconds later it comes down. Every pawn within 1.5 cells, diver or fish, takes 14 blunt damage, the chandelier is gone, and 4 to 9 cut-glass drops (`OS_PitChandelierDrops`, new icon, Beauty 1, 9 silver each) lie on the parquet. The chandelier's description says so.
PitMapMemory: chandelierFell, fallingId, fallAt.

### Round 775, a chandelier at home
A chandelier at home: thirty cut-glass drops and thirty steel build a drowned chandelier (`OS_PitHomeChandelier`, Furniture, class `Building_PitHomeChandelier`). It reuses the ballroom chandelier's art, hangs overhead (BuildingOnTop, Standable, not an edifice, so it can be walked under and put over other things), has Beauty 30, and gives off a warm glow over 9 cells.
From six in the evening to eleven, everyone awake in its room has "an evening under the chandelier" (+3), and now and then the drops throw "*little rainbows*". The drops' description says what they make. ErrorOnce 81224154.

### Round 776, asking the wallflower to dance
The wallflower: when the rare wallflower whale is in the drowned ballroom, a diver who stands beside it a moment ("*looks at the floor*") asks it to dance, once a dive. Nobody ever has. It says "*me?*", they dance the Wallflower's Waltz the length of the floor, and the diver is "asked the wallflower" (+8 for five days). PitLog.wallflowerDances counts the times.
It gives them its dance card (`OS_PitWallflowerCard`, new icon, lilac, one name on it; Beauty 4), unless they already carry one. A diver carrying it who would dance alone in the ballroom dances with the card held to their chest and is "danced together" (+5) instead of "had a dance". The whale's description now ends "Somebody could."

### Round 777, the gilt mirrors
The gilt mirrors: at the start of a dive four gilt mirrors (`OS_PitFeature_GiltMirror`, new art: a gilt oval frame, foxed green glass, two ghostly dancers in it) are hung on the ballroom's walls, on open cells beside rock (PitBallroom.Mirrors; the layer GenStep has only one feature, so they are placed from the tick).
A diver who stands at one a moment ("*a shape behind you*") sees themselves dancing with someone who is not there, once a dive each: a colonist who died (PitStage.Mourned, now public: one they grieve for first), else the one they love, if they are not on the dive, else a kind stranger they have not met yet. "danced in the mirror" (OS_PitThought_MirrorDance, three stages: +4, +3, +2 for three days). PitMapMemory: mirrorsHung, giltLooked, mirrorNear (the name "mirrored" was taken already).

### Round 778, the dinner dance
The dinner dance: a drowned chandelier (the home building from round 775) within a sushi bar's stock radius makes dinner a dinner dance: +0.04, and +0.004 more for every dance on the colony's dance card (up to +0.104 with all sixteen). The bar's line says they dined under the chandelier with the little rainbows going round, and after dinner somebody hummed one of the colony's dances and everyone got up (PitBallroom.Dinner, a new hook in SushiBar.cs before the never-globe, ErrorOnce 81224155). The chandelier's description says so.

### Round 779, the last waltz
The last waltz, the end of the drowned ballroom: when the colony's dance card holds all sixteen dances (checked when a new one is danced), once ever (PitLog.lastWaltz), every chandelier blazes, the band plays a seventeenth dance nobody wrote, and everyone on the floor, divers and fish and wallflowers, dances it (a letter).
Every colonist gets "the last waltz" (+4 for six days), or "danced the last waltz" (+8) if they were on the dive. The band's gramophone (`OS_PitGramophone`, `Building_PitGramophone`, new icon; Beauty 16, given minified to the diver) plays a dance off the colony's card at home from six to eleven in the evening: everyone awake in its room gains a little recreation (social) each rare tick, and its inspection lists the records. ErrorOnce 81224156.
The ballroom is struck as built in Cesspit.md. Next is the drowned launderette at 780, and the drowned school is planned for 790.

### Round 780, the drowned launderette and a lost sock in every machine
The drowned launderette (`PitLaunderette.cs`), a new stratum below the unbottom: black and white launderette lino (`OS_PitLaunderetteLino`) and rows of washing machines (`OS_PitFeature_WashingMachine`, in clusters of five, new art: a white enamel machine with a porthole door, lit inside, a sock going round; a pale glow).
A lost sock in every one: a diver who stands at a machine a moment ("*whirr, slosh*") opens it and finds one sock, one of sixteen (an argyle, a bed sock, a sock for something with one foot...). Each machine opens once a dive. The colony keeps its odd socks (PitLog.socksOdd): if the other one of a sock is already kept, it is a pair at last (PitLog.socksPaired, "a pair at last", +4 for three days); otherwise one more odd sock ("found an odd sock", +1).
Seven creatures: odd-sock crab, suds jelly, lint fish by day; spin-cycle squid, ironing ray, tumble shark (hunter) by night; the dryer seal, rare. ErrorOnce 81224157 for the launderette's tick.

### Round 781, do not wake the dryer seal
Do not wake the dryer seal: while the rare dryer seal is asleep in the drowned launderette ("*zzz*"), a diver within 6 cells of it, but not too close, is "warm as a dryer" (+2). A diver who stays within 2.5 cells for two checks ("*shh*" the first time) wakes it: "*HRRMPH*", a big threat message, it hunts (a permanent manhunter), and every diver on the floor is "woke the dryer seal" (-3). Once woken it stays woken that dive (PitMapMemory.sealWoken, dryerNear; the name sealNear was taken already). The seal's description says so.

### Round 782, pressed by an ironing ray
Pressed: an ironing ray that comes within 1.5 cells of a diver in the drowned launderette glides over them, once a dive each. Everything they wear that is worn is mended by a quarter of its hit points, and they are "neatly pressed" (+2, "*tssss*"); three times in ten it was a little too hot, and they take a 3-point burn ("*tssss* ow"). PitMapMemory.pressed. The ray's description says so.

### Round 783, the spin cycle
The spin cycle: every three hours (at 0, 3, 6...) every machine in the drowned launderette goes into its spin cycle at once ("*RRRRRRR*"), and every pawn within 2.5 cells of a machine, diver or fish, hunter or not, is thrown off its feet (stunned 180 ticks, "*whoa*"); a message counts who. The hour before, the machines "*gurgle*" as they fill, as a warning, so a diver can lure a hunter to the machines and step away. PitMapMemory.spinHour. The machine's description says so.

### Round 784, the sock drawer
The sock drawer: the colony's first pair of socks comes up with a sock drawer (`OS_PitSockDrawer`, `Building_PitSockDrawer`, new icon: a white chest of drawers with a striped sock hanging out; given minified to the diver, with a letter; PitLog.sockDrawer). Its inspection counts the pairs and the odd socks waiting and lists every pair.
On a cold morning (six to nine, outdoors below freezing) everyone awake in its room puts on a pair: "warm socks", +2, and a stage higher for every four pairs, up to +5 ("a drawer full"). ErrorOnce 81224158.

### Round 785, a pair for you
A pair for you: every four days, between seven and ten in the morning, someone awake in the sock drawer's room takes out a pair and gives it to another colonist. The one given them thinks the better of the giver ("gave me socks", a social memory, +10 opinion for fifteen days, OS_PitThought_GiftSocks), and the giver is pleased with themselves ("gave a pair of socks", +2). A message names the pair. The drawer remembers the day of its last gift (saved). Its description says so.

### Round 786, a warm towel
A warm towel: a diver who stays warm beside the sleeping dryer seal (within 6 cells but not 2.5) for three checks reaches in and slides a towel out from under it, once a dive. Three times in ten the seal stirs and wakes, as if they had gone too close; otherwise they have a warm towel (`OS_PitWarmTowel`, new icon, steaming; stacks to 5), put in their inventory.
Used at home (CompUseEffect_PitWarmTowel, "Wrap up in the warm towel") it takes away hypothermia and the colonist is "wrapped in a warm towel" (+4). PitMapMemory.towelTaken, towelNear. The seal's description hints at it. ErrorOnce 81224159.

### Round 787, a service wash
A service wash: a diver with five silver in their pack who stays three checks at a washing machine already opened (its sock out) feeds it the coins ("*clink*") and puts their clothes through, once a dive each: everything they wear is mended to full hit points and, if it was worn by a corpse, is no longer (the private flag is cleared by reflection, so it is safe if a version renames it), and they are "fresh from the wash" (+3, "*slosh, spin, ding*"). PitMapMemory.washed, washNear. The machine's description says so.

### Round 788, one short of a pair, and suds by the sink
One short of a pair: an odd-sock crab's body (PitKeepsakes) holds the other one of one of the colony's odd socks, if it has any, and that is a pair at last at once: every colonist is "a pair at last", and a message counts pairs and odd socks. If it is the colony's first pair, the sock drawer comes out of the crab too (minified, with the butchering products).
A clean kitchen: a suds jelly within a sushi bar's stock radius does the washing up: +0.05, and a line about every plate and cup coming back squeaking clean (PitLaunderette.Suds, a new hook in SushiBar.cs, ErrorOnce 81224160). Both creatures' descriptions say so.

### Round 789, every sock paired
Every sock paired, the end of the drowned launderette: when every one of the sixteen socks has been paired at least once (checked after any pair, from a machine or a crab; PitLog.allPaired, once ever), every machine in the launderette stops for the first time, and a letter tells of the laundry basket left on the folding table. Every colonist is "every sock paired" (+6 for six days).
The launderette's last basket (`OS_PitLaundryBasket`, `Building_PitLaundryBasket`, new icon: wicker, washing piled in it, a card; given minified to the diver, or with the crab's butchering products): every morning at seven everything every colonist on its map wears is mended by a tenth of its hit points and is no longer worn by a corpse. ErrorOnce 81224161.
The launderette is struck as built in Cesspit.md. Next is the drowned school at 790, then the drowned greenhouse at 800.

### Round 790, the drowned school and the blackboard
The drowned school (`PitSchool.cs`), a new stratum below the unbottom: classroom floorboards (`OS_PitSchoolBoards`) and blackboards on easels (`OS_PitFeature_Blackboard`, new art: grey-green boards of chalk handwriting, a little drawing, a rubber on the ledge).
The blackboard: each dive every board asks one of sixteen questions (one the colony has not yet got right, if any: "What is the opposite of drowned?", "Who rings the bell?"...), shown over the board. A diver who stands at one a moment has a go, once a dive each: right 30% + 5% a level of Intellectual (at most 95%). Right: a gold star (PitLog.goldStars; PitLog.lessonsLearned), "a gold star" (+3) and 600 Intellectual xp; wrong: "got it wrong on the board" (-1), the chalk writes the answer underneath, and 200 xp all the same.
Seven creatures: chalk crab, pencil fish, hopscotch snail by day; truant squid, prefect cuttle, headmaster shark (hunter) by night; the lollipop whale, rare. ErrorOnce 81224162.

### Round 791, detention
Detention: at the start of a dive the school bell (`OS_PitFeature_SchoolBell`, new art: a brass bell on an iron wall bracket, with a rope) is hung on an open cell beside a wall. A diver who stands at it a moment rings it, once a dive ("*CLANG CLANG CLANG*"): every creature on the layer that was hunting stops (its mental state ends), and for an hour no hunter starts a hunt (PitSchool.Detention, a map-wide hush in PitHunt beside the slow numbers). The ringer has "rang the school bell" (+2). PitMapMemory: bellHung, bellRung, detentionUntil, bellNear.

### Round 792, the register
At nine o'clock, once a dive (PitMapMemory.registerCalled), a voice calls the register through the drowned school. Every diver on the layer answers "*present*". Then it calls the names of up to three of the colony's dead (dead world pawns of the player's faction, shuffled), and for each, if any pencil fish are alive on the layer, one of them answers "*present*" in their place. Every diver has "answered the register" (+1), or "they answered for them" (+3) if the dead were answered for. The pencil fish's description now says it answers for whoever is not there.

### Round 793, the crossing
The lollipop whale, the school's rare, is its crossing patrol. While it lives on the layer, a hunter that sees a diver within six cells of the whale does not start after them (PitSchool.SeenAcross, a per-pair skip in PitHunt after the masquerade mask): the whale swings up its round fin like a lollipop sign ("*STOP*") and the hunter waits, as it was taught. The first time each diver is seen across (PitMapMemory.crossed), a message, and "seen across" (+2). The whale's description says so.

### Round 794, the school report
The colony's third gold star brings home a school report (`OS_PitSchoolReport`, `Building_PitSchoolReport`, new art: a cream card in a thin black frame, a crest, ruled handwriting, a column of gold stars and a red tick), found inside a desk, given minified to the diver with a letter (PitLog.schoolReport). Its inspect string reads the colony's gold stars, lessons learned out of sixteen, and the teacher's remark (from "Could do better. Is easily distracted by things trying to eat them." up to "Top of the class. There is nothing more we can teach you down here. Go home."). Every morning at eight, everyone indoors in its room reads it: "could do better" (+1), "a credit to the colony" (+2, from eight stars) or "top of the class" (+4, every lesson learned). ErrorOnce 81224163.

### Round 795, the new pupil
When detention ends (the hour after the bell; PitMapMemory.detentionOver), one hunter on the layer (any creature with a hunting sight, not the lollipop whale) stays at its little desk with its fin raised: it has learned its lesson, and for the rest of the dive it never starts a hunt (PitMapMemory.pupils; PitSchool.Pupil, a per-pair skip in PitHunt). A diver who has a go at a blackboard with a pupil within four cells is whispered the answer behind its fin: +20% chance of getting it right, and the message says so.

### Round 796, parents' evening
At eight at night, once a dive (PitMapMemory.parentsEvening), if the headmaster shark is on the layer it stops whatever it is doing and folds itself behind a little desk for two hours (parentsUntil), hunting no one (PitSchool.Interviewing, a per-pair skip in PitHunt). A diver who comes within three cells has the colony's report read back to them, once (parentsMet): gold stars, lessons learned, and the teacher's remark from the school report; "a word with the headmaster" (-1) under eight gold stars, "a glowing report" (+3) from eight.

### Round 797, sports day
At eleven, once a dive (PitMapMemory.sportsDay), the divers on the layer race along chalk lines on the drowned playing field, each by MoveSpeed and a little luck. A lone diver races the hopscotch snail if one is about, and loses 15% of the time ("It does not seem surprised."). A winning diver has a blue rosette pinned on (`OS_PitRosette`, new art; PitLog.rosettes, which the school report now lists) and "won on sports day" (+4); everyone else who ran, "ran on sports day" (+1).

### Round 798, the school play
At six in the evening, once a dive (PitMapMemory.schoolPlay), the drowned school puts on its play, "The Sea Comes In". Every diver on the layer is handed a part out of a cardboard box (one of sixteen: the Narrator, the Tide (going out), Third Herring, the Back Half of a Whale, the Curtain...), and every creature on the layer comes to watch: any hunt stops, and for an hour nothing hunts (playUntil; PitSchool.Play, a map-wide hush in PitHunt beside detention). The truant squid, if about, plays the King of the Deep in a cardboard crown. Every diver learns 400 Artistic; the applause goes by the cast's best Artistic: "fluffed my lines" (+1), "the school play" (+3, from 6) or "a standing ovation" (+6, from 12).

### Round 799, the last day of term
The end of the drowned school. When the colony has learned all sixteen lessons on the blackboards (PitLog.lastDayOfTerm, once ever), the board writes END OF TERM, the bell rings by itself, every creature on the layer stops what it is doing ("*SCHOOL'S OUT*"), and the whole school goes out through the gate and up into the dark water together (a letter). Every colonist has "school's out" (+6 there, +3 elsewhere). The diver gets the leavers' book (`OS_PitLeaversBook`, `Building_PitLeaversBook`, new art: an autograph book open, every page signed with names, a fin print, a claw print, a chalk star): every afternoon at four it is home time, and everyone in its room has "home time" (+2) and 200 Intellectual xp. From then on the school is on holiday: nothing on its layer will hunt anyone ever again (PitSchool.Holiday, a map-wide hush in PitHunt). ErrorOnce 81224164.

### Round 800, the drowned greenhouse and the seed packets
The drowned greenhouse (`PitGreenhouse.cs`), a new stratum below the unbottom: terracotta greenhouse tiles (`OS_PitGreenhouseTiles`) and potting benches (`OS_PitFeature_PottingBench`, new art: a weathered grey bench, a tray of seed packets, a trowel, a seedling, clay pots on the shelf below). A diver who stands at a bench a moment takes a seed packet, once a dive each: one of sixteen (Drowned Sweet Pea, Moon Tomato, Patient Onion, Whisper Cabbage, Last Summer's Sunflower...), one the colony has not got yet if any (PitLog.seedPackets), with what the back of the packet says; "a seed packet" (+2) and 400 Plants xp. Seven creatures: potting crab, greenfly jelly, ladybird snail by day; hawkmoth squid, nightshade cuttle, thorn shark (hunter) by night; the orchid whale, rare. ErrorOnce 81224165.

### Round 801, the gardener's shed
The gardener's shed (`OS_PitFeature_GardenShed`, new art: a little tarred shed with a mossy felt roof, a plank door, a lit cobwebbed window, a watering can) stands by a wall at the start of every greenhouse dive. A diver who stands at it a moment knocks, once a dive: the door opens an inch and a voice nobody sees gives one of sixteen pieces of gardening advice ("Never cut a sunflower while it is still looking at something."), one the colony has not heard if any (PitLog.shedAdvice): "advice from the shed" (+2) and 300 Plants xp. At night the lamp in its window is lit, and nothing hunts a diver within three cells of it (PitGreenhouse.ByTheShed, a per-pair skip in PitHunt).

### Round 802, the seed tray
The seed tray: the colony's first seed packet brings home a seed tray (`OS_PitSeedTray`, `Building_PitSeedTray`, new art: a wooden tray of compost, rows of seedlings, a label stick, one pale glowing seedling), given minified to the diver with a letter (PitLog.seedTray). At home, every three days at seven in the morning, the next of the colony's seed packets comes up in it (PitLog.seedsSprouted), each doing its own strange thing (the Moon Tomato ripens all at once in the night and is warm when picked; the Tideflower opens though there is no sea for miles; the Last Summer's Sunflower turns to face the door the divers go out by), with a little harvest of berries and "something came up" (+2) for everyone in its room. Its inspect string says what is sown and when it will come up. ErrorOnce 81224166.

### Round 803, in the pink
In the pink: while the orchid whale (the rare) lives on the greenhouse layer it lies along the glass roof and the whole house goes pink; every hunter sees half as far (PitGreenhouse.Pink, in PitHunt beside the lighthouse fog). The first time in a dive, a message and "in the pink" (+3) for every diver. The whale's description says so.

### Round 804, the sunflowers turn
The sunflowers: at the start of a greenhouse dive six tall drowned sunflowers (`OS_PitFeature_Sunflower`, new art: a thick swaying stalk, big leaves, a bowed seed head with a petal or two gone) stand about the house. Whenever anything on the layer starts hunting, the first time for each hunter in a dive, every sunflower turns at once to face it ("*turns*"), with a warning naming the hunter and showing where it is. A diver near a sunflower when it turns has "the sunflowers turned" (-1).

### Round 805, sunflower seeds
Sunflower seeds: a diver who stands at a drowned sunflower a moment breaks off its head, once a dive, and has ten drowned sunflower seeds (`OS_PitSunflowerSeeds`, new art; a salty snack, eaten for joy). But never cut a sunflower while it is still looking at something: while anything on the layer is hunting, a diver whose colony has heard that advice through the gardener's shed door remembers it and leaves the flower be; one whose colony has not cuts it anyway, has "cut a sunflower that was looking" (-3), and the hunter it was looking at turns round and comes for them instead. ErrorOnce 81224167.

### Round 806, a garnish from the seed tray
A garnish from the seed tray: a sushi bar with the seed tray within its stock radius garnishes every plate with something that came up in it (one of sixteen: half a warm moon tomato, glass radishes the fish shows through, a sprig of sailor's parsley and the diners all looking at the door...), named in the review: +0.04 stars and +0.004 for every packet come up, at most +0.1 (PitGreenhouse.Garnish, a bar hook). ErrorOnce 81224168.

### Round 807, the potting crab's packet
The potting crab's packet: butchering a potting crab, half the time there is a seed packet kept dry under its terracotta shell, one the colony has not got if any (PitGreenhouse.CrabPacket, from PitKeepsakes), with what the back says; if the colony has no seed tray yet, one comes with it. The crab's description says so.

### Round 808, ladybirds and greenfly
Ladybirds and greenfly: a ladybird snail that a diver comes within reach of climbs onto their hand, once a dive: "a ladybird landed on me" (+2), and they are lucky for the dive: the seed packet they take from a bench is two packets (the ladybird sits on a second one). But where the greenfly jellies outnumber the ladybird snails on the layer, the benches are crawling with greenfly, and an unlucky diver's packet is eaten through and empty half the time.

### Round 809, the gardener
The gardener, the end of the drowned greenhouse: when the colony has heard all sixteen pieces of the shed's advice, the next knock opens the door all the way, and the gardener comes out (an old turtle, mossy-shelled, in a darned cardigan and wellingtons), walks down the aisle with every sunflower turned to watch, nods, and goes up into the dark; the whole house blooms behind it (a letter; "the gardener came out", +6 there, +3 elsewhere). The knocker gets the gardener's watering can (`OS_PitWateringCan`, `Building_PitWateringCan`, new art): every morning at six every growing plant within six cells grows 5%. From then on the greenhouse is in bloom and nothing on its layer hunts again (PitGreenhouse.InBloom, a map-wide hush in PitHunt). ErrorOnce 81224169.

### Round 810, the drowned cinema and the film nobody made
The drowned cinema (`PitCinema.cs`), a new stratum below the unbottom: red and gold cinema carpet (`OS_PitCinemaCarpet`) and rows of tip-up velvet seats (`OS_PitFeature_CinemaSeats`, new art: three red seats with brass numbers, one tipped down). The film nobody made: each dive the screen shows one of sixteen films nobody made ("The Long Way Down", "Whale Song", "Interval", "The End"...), one the colony has not seen if any (PitLog.filmsSeen). A diver who sits in a row a moment watches it, once a dive: its story in a message, "a film nobody made" (+3), and recreation. Seven creatures: popcorn crab, ices jelly, reel snail by day; newsreel squid, usherette cuttle, late show shark (hunter) by night; the silver screen whale, rare. ErrorOnce 81224170.

### Round 811, the usherette's torch
The usherette's torch: a diver who comes within three cells of an usherette cuttle is shown down the dark aisle to a seat, once a dive ("*this way, please*", "shown to my seat", +2). From then on, for the dive, while they are at a row of seats nothing hunts them (PitCinema.Seated, a per-pair skip in PitHunt). The usherette's description says so.

### Round 812, the interval
The interval (PitCinema.Interval_): at three in the afternoon, once a dive, the lights come up in the drowned cinema. Every creature in a hunt stops (RecoverFromState), and for 1250 ticks, about half an hour, nothing starts one (PitCinema.Interval, a map-wide hush in PitHunt beside InBloom).
If any ices jellies live on the layer they come round, and every diver gets a tub of ices (OS_PitIcesTub: a Foods snack, 0.1 nutrition, Gluttonous joy, new icon), put in their inventory or dropped beside them.
Every diver gets "the interval" (OS_PitThought_Interval, +2, a day). Memory: mem.interval, intervalUntil.

### Round 813, the projection room
The projection room (PitCinema.ChangeTheReel): once a dive, a diver within 1.5 cells of a reel snail follows its silver trail up to the projection room and changes the reel.
The film on the screen becomes another one, one the colony has not seen if there is one, and never the same film again. Everyone's watched and seat counts are cleared, so every diver may sit and watch the new film this dive.
The diver gets "changed the reel" (OS_PitThought_ChangedTheReel, +2, two days) and 300 Crafting xp. Memory: mem.reelChanged. The reel snail's description now says where its trail leads.

### Round 814, the late show
The late show (PitCinema.LateShow): at eleven at night, once a dive, the lights go down and a new film goes up for three hours (7500 ticks), one the colony has not seen if any, and every diver may sit and watch again.
While the late show runs, a late show shark never starts after a diver within 1.5 cells of a row of seats (PitCinema.InTheirSeat, a per-pair skip in PitHunt); anyone out of their seat is fair game. Divers already in their seats when it starts get "the late show" (OS_PitThought_LateShow, +3). The warning is a small threat when late show sharks are on the layer.
Memory: mem.lateShow, lateShowUntil. Also tidied the per-pair skip comments in PitHunt, which had slid onto one line.

### Round 815, larger than life
Larger than life (PitCinema.LargerThanLife): while the silver screen whale lives on the layer, a diver within 6 cells of it and in its line of sight, once a dive each, watches the films that play on its flank.
Three films play one after another, the ones the colony has not seen first, and every one counts as seen in PitLog.filmsSeen. This is the quickest way through the sixteen films.
Joy (half again a seat's worth) and "larger than life" (OS_PitThought_LargerThanLife, +4, three days). The whale's description says to stand where it can see you. Memory: mem.whaleWatched.

### Round 816, popcorn
Popcorn (PitCinema.Popcorn): a diver at a row of seats with a popcorn crab within 2 cells reaches down into the dark, once a dive each.
Seven times in ten it is popcorn: three OS_PitPopcorn (a Foods snack in a red-and-white striped box, new icon, a little Gluttonous joy) and "popcorn in the dark" (+1). Three times in ten it is the crab: a one-point scratch and "pinched by the popcorn" (-2), and no popcorn.
Memory: mem.popcorn. ErrorOnce 81224171 (the scratch). The popcorn crab's description now says what happens when you reach down.

### Round 817, the newsreel
The newsreel (PitCinema.Newsreel): at night, once a dive, a newsreel squid within 5 cells of a diver plays the news, and the news is the colony's.
Three headlines are drawn from home (PitCinema.Headlines): the days survived, how many colonists, the colony's best hand at its best skill, the oldest colonist, the home map's wealth, the creatures seen in the pit, the films seen, and a minute's quiet for the colony's dead.
Every diver on the layer gets "we were on the newsreel" (OS_PitThought_Newsreel, +3, two days). Memory: mem.newsreel. The newsreel squid's description now says its news is yours.

### Round 818, a reel to take home
A reel to take home: the diver who changes the reel in the projection room (round 813) now keeps the old one, a reel of film (OS_PitFilmReel: a small sellable item, Beauty 2, new icon of a silver reel with a strip of frames).
A butchered reel snail gives a reel half the time (PitCinema.SnailReel, from PitKeepsakes).
PitLog.reelsTaken counts every reel brought home, ready for the projector at home in the finale. The reel's description says nothing at home can play it yet.

### Round 819, the end
The end, the drowned cinema's finale (PitCinema.Finale): once all sixteen films are seen, the next tick a diver is on the layer the seventeenth film plays, once ever (PitLog.theEnd). It is about the colony; its cast list is every living colonist with their title, and the colony's dead at the end. Then THE END over every row of seats, and a letter.
Every colonist gets "the end" (OS_PitThought_TheEnd, +6 on the layer, +3 elsewhere, eight days). A diver is given the drowned cinema's projector (OS_PitHomeProjector, Building_PitHomeProjector, new art): of an evening it plays a film nobody made in its room, 0.02 recreation plus 0.003 for every reel of film on the map, at most 0.05; its inspect string shows films seen and reels. ErrorOnce 81224172.
From then on nothing hunts in the drowned cinema (PitCinema.TheEnd, a map-wide hush in PitHunt). The reel of film's description now points at the projector. The cinema is finished.

### Round 820, the drowned toyshop
The drowned toyshop (PitToyshop.cs), a new stratum below the unbottom: honey-coloured toyshop boards (OS_PitToyshopBoards), tall shelves of tin toys still very slowly going (OS_PitFeature_ToyShelf, new art in three variants: a robot, a drum, a clockwork mouse, a red bus, a spinning top), a PitBiome with its day and night rosters, the teddy seal as its rare visitor, GenStep and MapGenerator OS_CesspitLayer9_Toyshop, and the tick hook in PitHunt (ErrorOnce 81224173).
Winding a toy: a diver who stands at a shelf for two looks takes down a tin toy and winds it, once a dive each; one of 16 Toys, one the colony has not wound if any (PitLog.toysWound). Each does something no toy does (says your name, fetches a coin, walks off the shelf into the dark). "Wound a tin toy" (+3) and recreation. Memory: mem.shelfNear, mem.toyWound (renamed from wound, which the drowned clockworks already use).
Seven creatures: by day the tin soldier crab, marble jelly and spinning top snail; by night the jack-in-the-box squid, puppet cuttle and nutcracker shark (hunter, sight 3 by day, 7 at night); rare, the teddy seal. Descriptions reworded to match the art.

### Round 821, the rocking horse
The rocking horse (PitToyshop.Horse): at the start of a toyshop dive a dapple-grey rocking horse on red rockers (OS_PitFeature_RockingHorse, new art in three variants) is stood by a wall, in the window; it creaks now and then, rocking by itself.
A diver who stands at it for two looks gets on and rides it, once a dive each: it takes them to one of 12 places (a summer hill, a fair at night, over the colony's roofs, up out of the cesspit among the stars...) and brings them back a day older or a day younger in biological age, at even odds.
"Rode the rocking horse" (OS_PitThought_RockingHorse, +4, three days) and recreation. Memory: mem.horsePlaced, horseNear, horseRidden.

### Round 822, the dolls' house
The dolls' house (PitToyshop.DollsHouse): at the start of a toyshop dive a dolls' house with its lights on (OS_PitFeature_DollsHouse, new art in three wall colours: red roof, chimney, four lit windows, a small figure in one) is stood by a wall.
A diver who stands at it for two looks bends and looks in, once a dive each. They see up to three colonists at home, tiny, each in a tiny copy of the room they are in right now (its role, or the garden if outdoors) and doing what their current job says; and at an upstairs window something small that is none of them, which waves.
"Looked in the dolls' house" (OS_PitThought_DollsHouse, +2); if nobody is at home the rooms are lit and empty, and stage 1 (-1). Memory: mem.dollsPlaced, dollsNear, dollsLooked.

### Round 823, picked
Picked (PitToyshop.Picked): while the teddy seal is on the layer, the first diver to come within 2 cells of it, once a dive, picks it the way you pick a bear off a shelf. It does not come, but where it sat is a teddy bear (OS_PitTeddy, Building_PitTeddy: new art, an old brown bear with button eyes and a red bow; minified into the diver's inventory). "Picked the teddy" (OS_PitThought_Picked, +5, four days).
At home, from ten at night to six in the morning, everyone asleep in the teddy's room gets "slept soundly" (OS_PitThought_SleptWithTeddy, +3, a day). ErrorOnce 81224174.
Memory: mem.teddyPicked. The teddy seal's description now says to go up and pick it.

### Round 824, jack-in-the-box
Jack-in-the-box (PitToyshop.JackInTheBox): at night each jack-in-the-box squid, once a dive, waits folded in a crack until a diver comes within 2 cells, and then springs up at them.
The diver is frozen with fright for 90 ticks (a stun) and gets "jack-in-the-box" (OS_PitThought_JackInTheBox, -2, a day). Every hunter within 12 cells looks round, and half of them come (start hunting); the message is a small threat when any do.
Memory: mem.jackSprung (squid ids). The squid's description now says every hunter in the shop hears it.

### Round 825, a nut for the nutcracker
A nut for the nutcracker (PitToyshop.Nutcracker): a diver carrying something to crack (sunflower seeds from the drowned greenhouse first, else any raw fruit, vegetable or seed food in their inventory) who comes within 3 cells of a nutcracker shark that is not already busy gives it one, which is used up.
The shark stops hunting and cracks it, and for an hour (2500 ticks) starts after nobody (PitToyshop.Cracking, a per-pair skip in PitHunt). It can be fed again once it has finished. The first time each diver does it in a dive, "fed the nutcracker" (OS_PitThought_FedTheNutcracker, +2) and a message.
Memory: mem.nutcracking (shark id -> until), nutFed. The shark's description now says to hold out a nut.

### Round 826, a tin soldier escort
An escort (PitToyshop.Escort): by day, a diver who comes within 2 cells of a tin soldier crab, once a dive each, is saluted, and the tin soldiers nearby fall in behind them. For an hour (2500 ticks) no hunter starts after that diver (PitToyshop.Escorted, a per-pair skip in PitHunt); now and then "left, right, left" floats over them.
"A tin soldier escort" (OS_PitThought_Escorted, +2, a day). The escort counts down at night too, but only day crabs give one. Memory: mem.escorted (diver -> until), escortGiven.
The tin soldier crab's description now says it salutes divers and escorts them.

### Round 827, the penny arcade
The penny arcade (PitToyshop.Arcade): at the start of a toyshop dive a fortune machine (OS_PitFeature_FortuneTeller, new art in three cabinet colours: a brass octopus in a glass case holding a card, a lit sign, a coin slot and a card chute) is stood by a wall.
A diver carrying silver who stands at it for two looks pays one coin, once a dive each, and the octopus deals a card: one of 16 Fortunes about a colonist at home (seven times in ten) or the diver. Ten are good ("a good fortune", +2); six are ominous ("an ominous fortune", -1). Without silver the machine only asks for a penny.
The clockwork mouse toy (round 820) now really does bring back a coin: one silver into the diver's inventory. Memory: mem.fortunePlaced, fortuneNear, fortuneTold.

### Round 828, marbles
Marbles (PitToyshop.Marbles): by day, a diver who comes within 1.5 cells of a marble jelly, once a dive each, steps among them. Half the time they slip and go down (stunned 120 ticks; "slipped on the marbles", -1). Otherwise they come up with a lucky marble (OS_PitLuckyMarble: a small sellable item, new icon of a blue glass marble with a red, yellow and blue twist; "found a lucky marble", +2).
A diver carrying a lucky marble is not startled by a jack-in-the-box squid (round 824): no freeze, no fright, and no hunter hears it (PitToyshop.Lucky); the squid folds itself back into its crack.
Memory: mem.marbled. The marble jelly's description now mentions slipping and the lucky marble. Also fixed in round 827: the arcade's thought is OS_PitThought_ArcadeFortune, since the post office already had OS_PitThought_Fortune.

### Round 829, closing time
Closing time, the drowned toyshop's finale (PitToyshop.Closing): once all sixteen toys have been wound, the next tick a diver is on the layer, once ever (PitLog.toyshopClosed), the toymaker comes down the stairs: an old hermit crab as big as a diver wearing a dolls' house for a shell. It touches every toy, and every toy winds down and stops; it turns the sign to CLOSED. A letter.
Every colonist gets "closing time" (OS_PitThought_ClosingTime, +6 on the layer, +3 elsewhere, eight days). A diver is given the toyshop's music box (OS_PitToyshopMusicBox, Building_PitToyshopMusicBox, new art: walnut box, mirror lid, a ballerina on a velvet turntable, a brass key): of an evening it gives recreation to everyone awake in its room and never needs winding; its inspect string counts the toys wound. ErrorOnce 81224175.
From then on nothing hunts in the drowned toyshop (PitToyshop.Closed, a map-wide hush in PitHunt). The drowned clockworks already owned the music box names, so everything here is prefixed Toyshop; a slip that briefly re-rendered and re-pointed the clockworks' music box was caught and undone before committing. The toyshop is finished.

### Round 830, the drowned bakery
The drowned bakery (PitBakery.cs), a new stratum below the unbottom: pale floury bakery flagstones (OS_PitBakeryFlags), domed brick bread ovens whose fires still glow under the water (OS_PitFeature_BakersOven, new art in three brick colours, a loaf inside and more cooling on a shelf below), a PitBiome with its day and night rosters, the wedding cake whale as its rare visitor, GenStep and MapGenerator OS_CesspitLayer9_Bakery (warmer than most, 18 degrees), and the tick hook in PitHunt (ErrorOnce 81224176).
The oven: a diver who stands at an oven for two looks opens it, once a dive each, and takes out a loaf, one of 16 Loaves, one the colony has not tasted if any (PitLog.loavesTasted): a tide loaf, a fog loaf, a drowned bell bread that rings when broken, a thirteenth loaf. Each is a real loaf from the drowned oven (OS_PitDrownedLoaf: a simple meal, new icon) and "something baking" (+3). Memory: mem.ovenNear, ovenOpened.
Seven creatures: by day the crusty crab, dough jelly and bun snail; by night the yeast squid, flour cuttle and rolling pin shark (hunter, sight 3 by day, 7 at night); rare, the wedding cake whale. Two descriptions reworded to match the art.

### Round 831, a baker's dozen
A baker's dozen (PitBakery.BakersDozen): PitLog.ovensOpened counts every oven the colony has ever opened in the drowned bakery. Every thirteenth one, a tray comes out behind the loaf: thirteen bread rolls (OS_PitBakersRoll: a small simple-meal food, 0.15 nutrition each, stacks to 26, new icon of three glossy seeded rolls, one split open).
Every diver on the layer gets "a baker's dozen" (OS_PitThought_BakersDozen, +4, two days), and a message.

### Round 832, bread at the bar
Bread at the bar: a sushi bar with a drowned loaf or a baker's roll within its stock radius gets +0.04 stars, plus 0.003 for every loaf the colony has tasted, at most +0.1. The review names the loaf "out of the drowned bakery's ovens, still warm" (PitBakery.Bread, hooked in SushiBar.cs after the greenhouse garnish, ErrorOnce 81224177). The loaf and roll descriptions now say so. They are not counted as pit fish (IsPitFish keys on the Fish_Pit_ prefix).

### Round 833, cutting the cake
Cutting the cake: the wedding cake whale waits to be cut, and it takes two. Once a dive, when two divers are both within 3 cells of it, they cut it together. Each gets a slice of wedding cake (OS_PitWeddingCakeSlice, a sweet, new art), and each thinks the better of the other (OS_PitThought_CakeWithMe, +12 opinion for 20 days). Both get OS_PitThought_CutTheCake: +4, or +8 if they are already lovers, engaged or married (a couple among the divers is chosen first). A lone diver only sees "*waiting for two*" (mem.cakeCut).

### Round 834, flour footprints
Flour footprints: at night a flour cuttle that comes within 2 cells of a diver, once a dive each, claps its floury arms over them. They are white all over for an hour and a half (OS_PitThought_Floured, -1) and leave "*white footprints*" as they walk. A rolling pin shark sees a floured diver from twice as far (PitBakery.Floured, in PitHunt's sight check); other hunters do not care (mem.floured, flourDusted).

### Round 835, the yeast squid's breath
The yeast squid's breath: at night a yeast squid that comes within 2 cells of a diver carrying bread from the drowned bakery (drowned loaves or bread rolls), once a dive each, breathes on it. Every stack of that bread they carry doubles, at most 13 more of each (OS_PitThought_TheBreadRose, +2). A diver with no bread is only sniffed at and may be breathed on later (mem.yeastBreathed). The squid's description says so.

### Round 836, sticky buns
Sticky buns: by day a bun snail that comes within 1.5 cells of a diver, once a dive each, lets them take two sticky buns off the end of its shelf (OS_PitStickyBun, a sweet, new art: a glazed cinnamon swirl; OS_PitThought_StickyFingers, +2). If the diver is floured, the glaze takes the flour off and the white footprints stop, so the rolling pin shark no longer follows them from twice as far (mem.bunPicked).

### Round 837, rising dough
Rising dough: by day a dough jelly is a rescue. When a hunting creature comes within 4 cells of a diver who is within 2 cells of a dough jelly, the jelly swells up under them and lifts them out of reach. The hunters close by give up the hunt, and for an hour no hunter starts after that diver (PitBakery.Lifted, a per-diver skip in PitHunt). Each jelly rises once a dive (OS_PitThought_LiftedByDough, +3; mem.doughRisen, doughLifted).

### Round 838, crumbs
Crumbs: by day a diver carrying bread (a sticky bun, a bread roll or a drowned loaf, in that order) who comes within 2 cells of a crusty crab, once a dive each, crumbles one up for them. The crabs follow the crumbs, then lead the diver round the back of the counter to an oven nobody had found. It opens like any other oven: a loaf, one not yet tasted if any, counted towards the baker's dozen (OS_PitThought_Crumbs, +2; mem.crumbsGiven). A diver with no bread only gets "*hopeful clicking*".

### Round 839, the last loaf
The last loaf, the bakery finished: when the colony has tasted all sixteen loaves, the baker comes up from the cellar, a great grey octopus in a white apron, floured to the elbows of all eight arms. It shuts every oven, and the fires go out. Every hunt ends; a letter; OS_PitThought_TheBaker +6 there, +3 elsewhere. A diver is given the baker's sourdough starter (OS_PitSourdoughCrock, Building_PitSourdoughCrock, new art): every morning at six a fresh drowned loaf is beside it unless three are there already, and the sushi bar's bread bonus can use it. Nothing hunts in the bakery again (PitBakery.Shut in PitHunt; PitLog.bakeryShut; ErrorOnce 81224178).

### Round 840, the drowned photographer's studio
A new stratum, the drowned photographer's studio (PitStudio.cs): dark studio boards (OS_PitStudioBoards), painted backdrops, and big wooden portrait cameras on tripods under black cloths (OS_PitFeature_PortraitCamera, new art). A diver who stands at a camera sits for a portrait once a dive. A photograph slides out already developed, and it shows the diver as they never were: one of 16 portraits (a bathing belle, a sailor of a navy that never was, very old among strangers' grandchildren, twins, an empty chair marked "soon", ...), one the colony has not been given if any (PitLog.portraitsTaken). They keep it (OS_PitPhotograph, new art; OS_PitThought_SatForAPortrait, +3). Seven creatures: by day tripod crab, flashbulb jelly, sepia snail; by night negative squid, darkroom cuttle, shutter shark (hunter, sight 3/7); the sepia whale, rare. ErrorOnce 81224179.

### Round 841, the flash
The flash: by day each flashbulb jelly, once a dive, goes off when a diver comes within 3 cells: a white flash and a pop. The diver is stunned for 60 ticks, but every wild creature within 8 cells is stunned for 300, and any that was hunting loses the trail and gives up. OS_PitThought_Flashbulb: -1 ("seeing spots"), or +2 ("saved by the flash") if a hunter was dazzled (mem.flashGone).

### Round 842, the darkroom
The darkroom: at night a darkroom cuttle that comes within 2 cells of a diver carrying a photograph from the studio, once a dive each, hangs over them glowing red like a safelight and fixes it. The photograph becomes a framed portrait (OS_PitFramedPortrait, new art: a sepia portrait in a heavy dark frame with a gilt slip), a minified piece of art for home with Beauty 18. PitLog.portraitsFramed counts them (OS_PitThought_RedLight, +2; mem.photoFixed).

### Round 843, an old photograph
An old photograph: a diver within 6 cells of the sepia whale and in its line of sight, once a dive each, goes brown and cream at the edges and is for a moment inside an old photograph. If there is a colonist to mourn (PitStage.Mourned), they are in it, alive (OS_PitThought_OldPhotograph stage 1, +4). Otherwise the diver sees themselves as a child, named by their childhood backstory (stage 0, +3) (mem.sepiaSeen).

### Round 844, the group photograph
The group photograph: by day, once a dive, when every diver on the layer (at least two) is within 5 cells of the same tripod crab, it braces its legs and holds still, and so do they: a long exposure, each stunned for 120 ticks. Every diver gets a photograph (which a darkroom cuttle will frame) and OS_PitThought_GroupPhoto (+3). Each thinks the better of every other diver in it (OS_PitThought_InThePhotoWithMe, +5 opinion for 10 days). PitLog.groupPhotos counts them (mem.groupTaken).

### Round 845, in the flash
In the flash: the shutter shark is the one thing a flash does not blind. A flashbulb jelly's flash skips it (it shuts its lens-eye with a click and keeps hunting). After any flash on the layer, every shutter shark sees twice as far for 1500 ticks (PitStudio.InTheFlash, in PitHunt's sight check; mem.shutterUntil). Day and night life only meet in the changeover hours, so a portrait sat for at night counts as a flash too: the message says something out in the dark went click.

### Round 846, vintage
Vintage: by day a sepia snail that comes within 1.5 cells of a diver, once a dive each, creeps over the plainest thing they wear that has a quality (the lowest, Legendary excepted) and fades it to sepia. It is a step finer (quality +1) and older (15% of its hit points gone) (OS_PitThought_Vintage, +1). A diver wearing nothing it can fade is only crept over (mem.sepiaFaded).

### Round 847, in negative
In negative: at night a negative squid that comes within 2 cells of a diver, once a dive each, turns them into a negative of themselves, dark where they were pale, for an hour (OS_PitThought_InNegative, -1). While in negative, no hunter starts after them, taking them for a gap in the dark, all but the shutter shark, which reads negatives (PitStudio.InNegative, per-pair skip in PitHunt; mem.negativeTurned, inverted).

### Round 848, a face on the wall
A face on the wall: framed portraits within a sushi bar's stock radius give +0.03 stars, plus 0.02 for each frame after the first, at most +0.1. The review names one of the portraits the colony has been given, "whose eyes follow you round the room in a way the diners found they liked" (PitStudio.Faces, hooked in SushiBar.cs after the bakery's bread, ErrorOnce 81224180). The framed portrait's description says so.

### Round 849, the photographer
The photographer, the studio finished: when the colony has been given all sixteen portraits, the photographer comes out from under the black cloth, an old anglerfish whose lure is a flashbulb and whose one eye is a brass lens. It arranges the divers and takes one last photograph: every frame in the studio shows the whole colony, the living and the dead. Every hunt ends; a letter; OS_PitThought_ThePhotographer +6 there, +3 elsewhere. A diver is given its camera (OS_PitStudioCamera, Building_PitStudioCamera, new art). Every three days at six in the evening it goes off by itself: everyone awake in its room gets +2 (OS_PitThought_SatForTheCamera), and a photograph lies beside it unless three are there already, which a darkroom cuttle can frame on a later dive. Nothing hunts in the studio again (PitStudio.PackedUp in PitHunt; PitLog.studioPacked; ErrorOnce 81224181).

### Round 850, the drowned grand hotel
A new stratum, the drowned grand hotel (PitHotel.cs): red and gold lobby carpet (OS_PitHotelCarpet), marble, a revolving door, and mahogany front desks with a brass bell and a board of room keys (OS_PitFeature_FrontDesk, new art). A diver at a desk rings for service once a dive and is left a key on a brass fob: one of 16 rooms (Room 1, Room 13, Room 101, the Penthouse, ...), one the colony does not hold yet if any (PitLog.roomKeys; OS_PitRoomKey, new art). The room is not on the layer, but through the keyhole on the fob they see what is inside (OS_PitThought_RangForService, +2). Seven creatures: by day bellhop crab, room-service jelly, doorman snail; by night sleepwalker squid, chambermaid cuttle, do-not-disturb shark (hunter, sight 3/7); the honeymoon whale, rare. ErrorOnce 81224182.

### Round 851, room service
Room service: by day a room-service jelly that comes within 2 cells of a diver carrying a room key, once a dive each, stops as if at a door and lifts its silver dome. Under it is a fine meal, or a lavish one for a diver carrying three keys or more (a regular), with a card naming one of the colony's rooms (OS_PitThought_RoomService, +2). A diver without a key gets only "*wrong room*" (mem.roomServed).

### Round 852, turndown
- 852: the chambermaid cuttle turns down a diver at night: a pillow chocolate (new art, +2) and a do-not-disturb sign that keeps the do-not-disturb shark off them for an hour (PitHotel.NotDisturbed in PitHunt).

### Round 853, sleepwalkers
- 853: sleepwalker squid lead an undrafted diver, eyes shut, 12-25 cells away at night; they wake rested (+0.3 rest), having stood a moment in a room of the hotel that is there, with its key (a second way to the keys), +2.

### Round 854, ringing twice
- 854: ringing the front desk bell a second time (after going away and coming back) is a complaint: by day a bellhop crab brings a basket of fruit and an apology (+2); by night the do-not-disturb shark hunts, unless the diver wears a do-not-disturb sign.

### Round 855, the doorman
- 855: by day the doorman snail holds the revolving door for a hunted diver who reaches it: hunters within 10 cells are spun (stunned, hunt ended, and for an hour they start after nobody), +3.

### Round 856, the honeymoon whale
- 856: the honeymoon whale: a holiday mood for any diver near it (+2), and for two lovers together a second honeymoon: +6 each, +10 opinion, a do-not-disturb sign for 2 hours, and the key to Room 40, the honeymoon suite.

### Round 857, the guest book
- 857: the guest book on the front desk signs a diver in when they ring for service; the line above is the last guest, or sometimes a colonist who died, checked in and never checked out (+3), else +1.

### Round 858, lost luggage
- 858: by day a bellhop crab brings a diver a suitcase from lost property: one good piece of clothing; the tag a stranger's (+1), or sometimes a colonist who died, the sort of thing they wore (+3).

### Round 859, check-out
- 859: check-out, the hotel finished: with all 16 room keys held, the night manager (a silver grouper in a tailcoat) presents the bill, paid in keys; every hunt ends and the hotel hunts no more; +6/+3; the bell from the desk for home (new art), which rings every evening and dinner is served.

### Round 860, the drowned roller rink
- 860: a new stratum, the drowned roller rink: a maple floor, skate-hire counters (new art), seven creatures with art (roller crab, disco-ball jelly, organist snail; couples-skate squid, skate-key cuttle, the speed-skate shark; the mirrorball whale); a diver who waits at a counter is handed a pair of skates (16 pairs, each with a name inside; new art), +2.

### Round 861, the couples' skate
- 861: the couples' skate: at night two divers carrying hired skates near a couples-skate squid go round the rink arm in arm in one pink spot (+3, +6 for lovers, +8 opinion of each other).

### Round 862, outskated
- 862: a diver carrying skates outskates the speed-skate shark the first time a dive it would come for them: a lap flat out, won by a nose; it leaves them alone for an hour (+3).

### Round 863, the skate key
- 863: at night a skate-key cuttle mends a diver's most worn piece of gear, apparel or the weapon in hand, back to whole, once a dive (+1).

### Round 864, their song
- 864: by day the organist snail plays a diver's song on the rink organ, the one they went round to as a child (named for their childhood backstory): recreation +0.3, +3; every song is kept in the log for the end.

### Round 865, the hokey-cokey
- 865: the hokey-cokey: by day two or more divers under a disco-ball jelly start it, once a dive; everyone on the floor +3, and for an hour every hunter on the layer is dazzled and sees half as far.

### Round 866, the race
- 866: by day a roller crab races a diver in skates a lap of the rink, once a dive; the diver wins by their moving (at most 85%): an enamel winged-wheel badge (new art), +3; beaten by a crab, +1.

### Round 867, the wrong way round
- 867: the speed-skate shark goes round one way only: a diver moving clockwise round the layer, the wrong way round, cannot be started after by it (+2 the first time a dive).

### Round 868, the mirrorball whale
- 868: the mirrorball whale: a diver near it, once a dive, and the floor fills with light and everything dances: divers' recreation filled, +4, and anything hunting nearby forgets it.

### Round 869, the last skate
- 869: the last skate, the rink finished: with all 16 pairs hired the organ plays every song it ever played and everyone goes round, the lights go down, every hunt ends and the rink hunts no more; +6/+3; the rink's little mirrorball for home (new art), which turns every evening and fills its room with dancing.

### Round 870, the drowned ice-cream parlour
- 870: a new stratum, the drowned ice-cream parlour: chequered tiles, marble ice-cream counters (new art), seven creatures with art (sundae crab, wafer jelly, sprinkle snail; brain-freeze squid, scoop cuttle, the knickerbocker shark; the neapolitan whale); a diver who waits at a counter is handed a cone of one of 16 flavours nobody has a name for (new art, edible), +3.

### Round 871, brain freeze
- 871: brain freeze: at night a brain-freeze squid gives a diver brain freeze (a moment's stun) and the cold goes out in a ring and freezes every hunter near them for longer (-1 alone, +2 if it caught a hunter).

### Round 872, hundreds and thousands
- 872: hundreds and thousands: by day a sprinkle snail's trail speckles a diver all over for half a day, and against the chequered tiles the knickerbocker shark sees them half as far (+1).

### Round 873, The sundae
By day, when three or more divers gather within four cells of a sundae crab at once, the crab brings them a sundae the size of a bucket with a long spoon for each of them, once a dive. Each diver gets two ice-cream cones, a +4 mood thought ("a sundae to share") and a +6 opinion of everyone else who shared it.

### Round 874, Smoothed over
At night, a hurt diver who comes within two cells of a scoop cuttle has every open wound smoothed over, once a dive, the way the cuttle smooths the tubs. Each wound heals by 6, and the diver gets a +2 mood thought ("smoothed over"). The scoop cuttle's description now says so.

### Round 875, A cone for the shark
When the knickerbocker shark would turn on a diver who is carrying an ice-cream cone, it takes the cone instead, the whole of it in one bite, and leaves that diver be for a quarter of a day. Only one cone goes at a time; a diver with none left is fair game. The shark's description now mentions its sweet tooth.

### Round 876, The wafer's choice
By day, a diver who has already had their scoop from the counter and comes within two cells of a wafer jelly is shown a second, once a dive. The jelly stands itself up in a tub, picking a flavour nobody has tasted if there is one, and the scoop follows it. This brings the finale, all 16 flavours tasted, closer. The jelly's description now says so.

### Round 877, Three ways
When a diver comes within six cells of the neapolitan whale, once a dive, it gives every diver nearby three cones and a +3 mood thought. Then it deals its stripes out to everything hunting on the map, one each in turn. Strawberry ends that creature's hunt. Vanilla puts it to sleep where it is for a while. Chocolate does nothing at all, because nothing ever happens to chocolate. The whale's description now mentions it.

### Round 878, The float
A diver who has had both of this dive's scoops, the counter's and the wafer jelly's, and waits at the counter again is handed a float, once a dive: a tall glass of something fizzing with a scoop in it. The fizz lifts them off the tiles for about an hour, and nothing hunts a diver who is floating. They also get a +2 mood thought.

### Round 879, The last flavour
The drowned ice-cream parlour is finished. When the colony has tasted all sixteen flavours, the next time a diver is on the layer the scoop goes into a seventeenth tub with no card: the last flavour. Every diver there gets a cone, every hunt ends, every colonist gets a mood thought (+6 there, +3 elsewhere), and a letter tells the story. One diver is given the parlour's little soda fountain (new art) to take home. Every afternoon at three it pours a float by itself for everyone awake in its room: recreation and +2 mood. From then on nothing hunts in the parlour.

### Round 880, The drowned barber's shop
A new stratum: the drowned barber's shop. Green linoleum with drifts of cut hair, cracked red leather chairs that still tip back, a striped pole that still turns, and mirrors facing mirrors so that the shop goes on for ever. By day lather crabs, pole jellies and moustache-wax snails; by night they are replaced by strop squid, quiff cuttles and the cut-throat shark, which hunts out of the mirrors. Very rarely the hot-towel whale.
A diver who sits by a barber's chair a while has their hair cut, once a dive, by nobody, with a great deal of snipping. It is one of 16 styles nobody asks for by name, a new one if any are left, and their hair really is a new style afterwards. They get a +3 mood thought and a barber's lollipop.

### Round 881, In the mirror
When a hunting cut-throat shark comes within nine cells of a diver, once a dive for each diver, the diver sees it coming in the mirrors facing mirrors, a hundred of it, and turns round. The shark, seen, loses its nerve: its hunt ends and it lies still for a moment. The diver gets a +1 mood thought. The shark's description now says it only ever comes from behind.

### Round 882, The strop
At night, a diver carrying a melee weapon who comes within two cells of a strop squid has it stropped, once a dive. The squid hangs itself flat from the arm of a chair, the diver draws the blade up and down it like a barber stropping a razor, and the weapon comes back one quality level better. A legendary weapon, or one with no quality, comes back fully repaired instead. The squid's description now mentions it.

### Round 883, A close shave
By day, a diver who comes within one and a half cells of a lather crab is lathered from head to foot, once a dive. They stay lathered until the first time a hunter turns on them. Then it can't get hold of them for the lather, slides off and is stunned for a few seconds, and the lather is gone. The diver gets a +2 mood thought when it saves them. The crab's description now mentions it.

### Round 884, The hot towel
When a diver comes within six cells of the rare hot-towel whale, once a dive, it settles over the shop like a hot towel over a face. Every diver nearby gets rest and a +3 mood thought. Every hunter on the layer has its hunt end and dozes off in the steam for a while. The whale's description now mentions it.

### Round 885, The quiff
At night, a diver who has had their haircut this dive and comes within two cells of a quiff cuttle has it combed up into a quiff like the cuttle's own, once a dive. Their hair is restyled again, "The Quiff" counts as one of the 16 styles toward the finale, and they get a +2 mood thought. The cuttle's description now mentions it.

### Round 886, Waxed to points
By day, a diver who comes within one and a half cells of a moustache-wax snail has their moustache waxed out into two fine curled points, once a dive. If they have no moustache, the snail waxes their eyebrows instead. They get a +2 mood thought. Every other colonist who sees it nearby gets a little recreation from laughing, kindly, and +5 opinion of them. The snail's description now mentions it.

### Round 887, Up the pole
A pole jelly with a hunter within three cells of it, while a diver is nearby, wraps the hunter in its red and white stripes and takes it up the pole with it, round and round and never getting anywhere. This happens once a dive for each jelly. The hunt ends and the hunter is out of it for about an hour. The jelly's description now mentions it.

### Round 888, Next!
A diver who has had their haircut this dive, got up, and then sits by a chair again is spun round to face the other way, once a dive. Somebody, nobody, calls "Next!", and the snipping starts again from the back, where the barber left off when the shop went under. It's a second haircut in a fresh style if any are left, so one dive can bring the colony two styles nearer the finale.

### Round 889, The last customer
The drowned barber's shop is finished. When the colony has had all sixteen styles, the next time a diver is on the layer the mirrors come in close, and there in the last chair is the last customer, who has been sitting under a sheet with half a haircut since the shop went under. The scissors finish it; they pay and go out through the door. Every hunt ends, every colonist gets a mood thought (+6 there, +3 elsewhere), and a letter tells the story. One diver is given the shop's striped pole (new art) to take home. Every morning at eight it turns by itself, and everyone awake in its room smartens up: recreation and +2 mood. From then on nothing hunts in the shop.

### Round 890, The drowned chemist's shop
A new stratum: the drowned chemist's shop. Dark polished boards with pools of coloured light from the carboys in the window, little drawers to the ceiling with porcelain labels, a brass weighing machine, and dispensing counters with a bell and a pestle and mortar. By day pill crabs, carboy jellies and cough-drop snails; by night they are replaced by leech squid, pestle cuttles and the poison shark, which hunts by the coloured light. Very rarely the apothecary whale.
A diver who rings the bell at a dispensing counter and waits is handed a little blue bottle, once a dive: one of 16 remedies for something nobody has ever had, a new one if any are left. They get a +3 mood thought, and the bottle is a tonic they can drink later for a little recreation.

### Round 891, The leech
At night, a diver with something bad in their blood (toxic buildup, food poisoning, or any illness that makes them feel sick) who comes within two cells of a leech squid has it fasten on for a moment and draw some of it out, once a dive. Each such condition gets less severe, and the diver gets a +1 mood thought, with a shudder. A diver with nothing to draw out is left alone and can come back later. The squid's description now mentions it.

### Round 892, Ground down
A hunter that comes within three cells of a pestle cuttle while a diver is nearby has the cuttle take its teeth to the mortar and grind them down blunt. Its hunt ends and it won't hunt again for the rest of the dive. Each cuttle does this once a dive. The cuttle's description now mentions it.

### Round 893, A clear head
By day, a diver with a bad memory on their mind who comes within one and a half cells of a cough-drop snail breathes in the menthol, and their head clears, once a dive. The worst bad mood memory they have (not one about another person) is gone, and they get a +1 mood thought. A diver with nothing on their mind is left alone and can come back later. The snail's description now mentions it.

### Round 894, In a pool of colour
By day, a diver who comes within two cells of a carboy jelly is lit right through with its green and stays faintly green until the next day, once a dive. To the poison shark, which hunts by the carboys' coloured light, they look like one more pool of it on the floor, so hunters see them only half as far. The jelly's description now mentions it.

### Round 895, The right drawer
When a diver comes within six cells of the rare apothecary whale, once a dive, it goes along the wall of drawers reading the labels and finds the right one for every diver nearby. Each of them is given a remedy (a new one if any are left, counting toward the 16), a bottle to take away, and a +4 mood thought. The whale's description now mentions it.

### Round 896, Your weight and your fortune
By day, a diver who comes within one and a half cells of a pill crab is brought a little printed card from the weighing machine in the corner, once a dive. One side shows their weight in stones and pounds; the other has one of eight fortunes, which comes true at once: more rest, more recreation, or a remedy in their pocket. They also get a +2 mood thought. The crab's description now mentions it.

### Round 897, The night bell
At night, a tired diver who comes to a dispensing counter leans on the night bell without meaning to and is served a sleeping draught, once a dive. They sleep a whole night standing up in a moment and wake rested (+0.5 rest), with a +2 mood thought.

### Round 898, The carboys at dusk
Once a dive, at six in the evening, the last of the light goes through the carboys in the window and lies across the whole floor in long bars of colour. Every diver on the layer stands in one: red brings recreation, green brings rest, and blue brings calm. Each gets a mood thought for their colour (+2, or +3 for blue).

### Round 899, The last prescription
The last prescription: once every one of the sixteen remedies has been given, the next time a diver is on the layer the bell rings by itself. The last prescription, which nobody ever came to collect, is handed to that diver. All hunts end, everyone gets a two-stage mood boost, and a letter arrives.
The chemist's carboy (OS_PitCarboy, new art): the diver takes it home. Every evening at hour 18 it throws its coloured light across its room, and each colonist awake there stands in red (recreation), green (rest) or blue (a calm).
After that nothing in the chemist's shop hunts again (PitChemist.Closed in PitHunt). The drowned chemist's shop is finished.

### Round 900, The drowned tailor's shop
A new stratum, the drowned tailor's shop (PitTailor.cs). It has chalk-dusted honey-coloured boards, bolts of cloth, dummies and cutting tables (new feature art).
Its creatures (new art): pin crabs, a tape-measure jelly and a thimble snail by day; a shears squid, a chalk cuttle and the needle shark by night; very rarely the bolt whale.
A fitting: a diver who waits at a cutting table is measured by nobody. One of sixteen suits, made to measure for customers who never came back, is let out to fit them. Meanwhile their most worn piece of clothing is mended to full and made one quality better, up to masterwork. Mood +3.

### Round 901, A chalk line
A chalk line: at night a chalk cuttle goes round a nearby diver on the floor and leaves a tailor's chalk circle with them in the middle (puffs of chalk dust mark the ring). Once a dive for each cuttle.
Anything already hunting nearby stops at the line and gives up. While the diver stays inside the circle (until it fades, about a quarter of a day), nothing starts hunting them. Mood +2.

### Round 902, Pinned by its shadow
Pinned by its shadow: a hunter that comes near pin crabs while a diver is close by gets its shadow pinned to the floor. Every pin crab within reach joins in, and the hunter can't move for 10 seconds for each crab, up to five crabs.
The hunt goes on afterwards; the hunter only loses the time. Each hunter is pinned once a dive.

### Round 903, Taking their measurements
Taking their measurements: by day a tape-measure jelly lays its tapes across a nearby diver, once a dive. Their chest, waist and inside leg are written in chalk on the floor; the numbers are the same every dive for the same diver. Mood +1.
A diver who has been measured gets their fitting at a cutting table straight away, made exactly to measure: their worst garment goes up two quality levels instead of one, still only up to masterwork.

### Round 904, The dummies
The dummies: each dive, a tailor's dummy in a half-finished suit is stood beside each cutting table, up to six (new art: a headless linen torso on a three-footed stand, half a jacket with the tacking still in, a tape measure round its neck).
A hunter that comes near a dummy while it is close to a diver takes it for a diver and carries it off into the dark in a cloud of horsehair stuffing. Its hunt is over, and the dummy is gone. Each dummy can be used once.

### Round 905, The three-way mirror
The three-way mirror: after each fitting, the diver steps into the fitting room and sees themselves from the front and both sides at once. Their mood depends on the average quality of everything they're wearing: -1 for poor, +2 for normal, +4 for good or excellent, +6 for masterwork or better. Clothes the shop has mended help.
For about a sixth of a day afterwards the mirror keeps the other two of them, and anything hunting sees three divers and can't tell which to go for: it sees them at only about a third of the distance.

### Round 906, A seam
A seam: at night, a wounded diver who comes near a shears squid has it cut away the torn cloth round their wounds, snip, snip. It then stitches every wound that can be tended shut like a seam, at decent quality (0.7). Once a dive per diver. Mood +2.

### Round 907, A thimble
A thimble: by day a thimble snail leaves a nearby diver a thimble off its back, a hard silver-grey one dimpled all over. Once a dive. Mood +1.
A needle can't get through a thimble: for the rest of the dive the needle shark won't come after that diver. Only the needle shark respects it.

### Round 908, The bolt whale unrolling
The bolt whale unrolling: when divers come near the very rare bolt whale (once a dive), it swims past and unrolls as it goes, yard after yard. It leaves a length of cloth by each diver: usually 30–50 cloth, sometimes synthread or devilstrand, very rarely hyperweave.
A suit is also measured for each diver (new ones first), so it is the quickest way through the sixteen. Mood +3.

### Round 909, The last suit
The last suit: once all sixteen suits have been measured, the next time a diver is on the layer the sewing machine runs by itself to the end of a seam. The last suit, cut to a pattern with no name against it, is for that diver.
Every hunt ends. Everything they're wearing is mended to full and made one quality better, up to legendary. Everyone gets a two-stage mood boost, and a letter arrives.
The tailor's dummy (OS_PitHomeDummy, new art) goes home with them. Every morning at 7 everyone awake in its room straightens up in front of it, their most worn garment is mended a little (10%), and they get mood +2.
After that nothing in the tailor's shop hunts again (PitTailor.Closed). The drowned tailor's shop is finished.

### Round 910, The drowned bandstand
A new stratum, the drowned bandstand (PitBandstand.cs): a drowned park with long dark grass and a round cast-iron bandstand with a striped roof and music stands (new feature art in three colours).
Its creatures (new art): cornet crabs, a sheet-music jelly and a park-bench snail by day; a baton squid, a cymbal cuttle and the tuba shark by night; very rarely the euphonium whale.
A tune: a diver who waits at the bandstand steps, as if making a request, has the band strike up, though there's nobody on the bandstand. It plays one of sixteen tunes, and everyone on the layer gets recreation and mood +3. The colony keeps track of the tunes it has heard.

### Round 911, The crash
The crash: at night, when something hunting comes near a cymbal cuttle while a diver is close by, the cuttle claps its fins together with a crash across the whole park. Every hunter within 7 cells is stunned for about 7 seconds. Once a dive for each cuttle; the hunts go on afterwards.

### Round 912, In time
In time: at night, when divers come near a baton squid, it holds up its two white arms and beats time to a band nobody else can hear. Once a dive for each squid.
Every diver within 4 cells falls into step and gets "in time" (OS_PitInTime): +0.8 move speed for about two in-game hours, then it wears off.

### Round 913, Oom-pah
Oom-pah: the tuba shark hunts to an oom-pah it can't stop making. When a hunting tuba shark comes within 16 cells of a diver (once a dive per diver), they hear it coming. A warning message points straight at it, and they step lively to the beat ("in time", +0.8 move speed for a couple of hours).

### Round 914, Sheet music
Sheet music: by day a sheet-music jelly settles on a nearby diver for a moment and slides off, leaving a damp page of band music (the second cornet part). Once a dive per diver.
The colony learns that tune from the page (new ones first), so it counts towards the sixteen. The page (OS_PitSheetMusic, new art) goes in the diver's pocket to take home and sell or keep.

### Round 915, Closing time
Closing time: once a dive at 19:00, if a diver is on the layer, an unseen park keeper goes round blowing a whistle and rattling keys, and the gates clang shut. Every hunt on the layer ends.
For about an in-game hour afterwards nothing starts a new hunt in the park. Everyone there gets mood +2 for being locked in a park after dark.

### Round 916, A fanfare
A fanfare: by day, when a diver comes near two or more cornet crabs at once, the crabs line up and play them a fanfare, ta-ta-ta-taaa, as for somebody important arriving. Once a dive.
The diver gets mood +3 and, if they have no inspiration already, a random inspiration that can come to them now.

### Round 917, The euphonium whale's song
The euphonium whale's song: when a diver comes near the very rare euphonium whale (once a dive), it sings round the bandstand so low and warm that everyone in the park sits down. Hunters lie down too: every hunt on the layer ends.
Every diver gets rest, recreation and mood +4. The colony learns a tune for each diver near the whale (new ones first), so it is the quickest way through the sixteen.

### Round 918, A plaque
A plaque: by day a diver who comes near a park-bench snail sits on it for a moment, as on a park bench, and gets some rest. Once a dive per diver.
The little brass plaque on its shell reads "In loving memory of ..., who loved this park". It names one of the colony's dead, or a stranger if there are none. Mood +1 for a stranger, +3 for one of the colony's dead, +5 for somebody the diver was fond of.
The boathouse idea was dropped: the parlour's float already lifts a diver out of reach.

### Round 919, The last tune
The last tune: once all sixteen tunes have been heard, the next time a diver is on the layer every music stand turns its page at once. The band plays the last tune, the one the water stopped, all the way through, and the empty chairs applaud.
Every hunt ends. The divers there have their recreation filled. Everyone gets a two-stage mood boost, and a letter arrives.
The little bandstand (OS_PitHomeBandstand, new art) goes home. Every evening at 19:00 it plays one of the band's tunes, and everyone awake in its room gets recreation and mood +2.
After that nothing in the park hunts again (PitBandstand.Closed). The drowned bandstand is finished.

### Round 920, The drowned telephone exchange
A new stratum, the drowned telephone exchange (PitExchange.cs). It has worn brown linoleum and rows of green-gone switchboards with brass jacks, lamps and looped cords (new feature art).
Its creatures (new art): jack crabs, a cord jelly and a bakelite snail by day; a dial squid, a lamp cuttle and the party-line shark by night; very rarely the trunk-call whale.
A call put through: a diver who sits at a switchboard finds a lamp lighting and a call coming in from somebody who rang long ago and never got through. It is one of sixteen calls, from a boy who passed his exams to a sailor home from sea. They put it through at last and hear what was said. Recreation and mood +3. The colony keeps track of the calls it has put through.

### Round 921, Crossed lines
Crossed lines: a hunter that comes near a cord jelly while a diver is close by has a cord plugged into it, click, and gets a crossed line. Its hunt ends, and it heads off across the exchange to a spot at least 20 cells from the diver, to see who asked for it. Nobody did: it's a wrong number. Each jelly does this once a dive.

### Round 922, Hold the line
Hold the line: at night a hunter that comes near a dial squid while a diver is close by has the squid turn slowly in front of it like a dial going back and say, very politely, "hold the line, please". It holds.
Its hunt ends, and for about three in-game hours it won't start a hunt on anyone: it's waiting to be put through, listening to a little tune. Each squid does this once a dive.

### Round 923, The lamps
The lamps: at night a diver who comes near a lamp cuttle sees it light up row by row. Then every lamp on every switchboard lights at once, amber, all the way down the room. Once a dive for each cuttle.
In that light, anything hidden within 25 cells of the diver is revealed for good, and everything hunting or lying in wait there is named in a warning that points at each of them.

### Round 924, A call home
A call home: by day a diver who comes near a bakelite snail picks it up like a receiver and hears it ringing at home, a long way up. Once a dive per diver.
The colonist on another map who thinks best of the diver picks up, and they talk about the weather. Both get mood +3. If nobody is up there, it rings and rings.

### Round 925, Listening in
The party-line shark now hunts by ear in the drowned telephone exchange. It finds a diver who is going about their business 1.5 times as far off as it would see them. A diver who keeps quiet (drafted) is only found at half the distance.
The first time a party-line shark hunts on the layer in a dive, there is a soft *click* over the shark and a warning: it is listening, so keep quiet.

### Round 926, Somewhere better
Jack crabs in the drowned telephone exchange now put a diver through to somewhere better. A diver who comes within 1.5 cells of a jack crab while something is hunting within 12 cells of them is moved at once to a cell they can reach, up to 30 cells away and at least 20 cells from every hunter.
Each crab does this once a dive. If there is nowhere safer, the crab shows "*no line*" and nothing happens.

### Round 927, The engaged tone
The engaged tone: a diver who has just put a call through at a switchboard in the drowned telephone exchange stays on the line for 2500 ticks (about an hour in game).
While they are on it and within 3 cells of a switchboard, nothing can start a hunt on them: anything trying gets the engaged tone (an occasional "*brr-brr*" over the diver). The put-through message now says so.

### Round 928, The trunk call
The trunk-call whale: the first time in a dive that a diver comes within 6 cells of it, it calls along every switchboard in the drowned telephone exchange at once.
Every diver on the layer gets a call put through: one the colony has not heard yet, if any are left. Each gets the recreation boost, the put-through thought and an engaged line, as if they had put the call through themselves. This is the quickest way through the sixteen calls.

### Round 929, The last call
THE LAST CALL: the drowned telephone exchange is finished. Once the colony has put all 16 calls through, the next time a diver is on the layer every lamp lights and goes out until only the last call is left, and it is for the colony.
Every hunt on the layer ends, the divers' recreation is filled, every colonist gets "the last call" (+6 there, +3 elsewhere), a letter arrives, and a diver is given a candlestick telephone (new art). From then on nothing hunts in the exchange.
The candlestick telephone rings every day at noon. The nearest awake colonist in its room picks up: a colonist who is away rings to talk (both get +2), or else one of the exchange's old calls comes through.
Next stratum named: the drowned printing works (930 to 939).

### Round 930, The drowned printing works
A new stratum, the drowned printing works: a sunken newspaper works with ink-black boards (new floor), three rusted iron hand presses a layer (new feature art, three variants), and seven new creatures with art. By day: type crab, ink jelly, galley snail. By night: press squid, proof cuttle, and the guillotine shark, which hunts. Very rarely: the broadsheet whale.
A headline printed: a diver who stands at a press a while (3 looks, "*clank*", "*inking*") finds a headline set in type on the night the water came and prints it at last. Sixteen headlines, new ones first, remembered by the colony; recreation and "printed a headline" (+3). Once a dive each diver.

### Round 931, Look out
Look out: when something is hunting within 14 cells of a diver who is within 4 cells of a type crab, the type crabs spell out LOOK OUT and the hunter's name in lead letters on the floor (a mote over the crab), once a dive each crab.
The hunter is pointed out in a warning, revealed if it was hiding, and the diver is forewarned: a new hediff, +0.6 move speed for 2500 ticks (about an hour), which wears off.

### Round 932, Blacked out
Blacked out: a diver who comes within 2 cells of an ink jelly, once a dive each jelly, has it burst over them in a cloud of printer's ink ("*splotch*", a dust puff).
For 5000 ticks (about two hours in game) anything hunting sees them only 0.4 as far. The price: "covered in printer's ink" (-1) for three days.

### Round 933, The presses running
The presses running: at night a diver within 6 cells of a press squid is lost in its clanking, and anything hunting finds them only 0.6 as far. Now and then a press squid near a diver shows "*clank*".
This stacks with being inked (932), so an inked diver standing under a press squid at night is very hard to find.

### Round 934, A page of set type
A page of set type: by day a diver who comes within 1.5 cells of a galley snail, once a dive each snail, tries to read the page of set type on its back, back to front.
With Intellectual 4 or better they read a headline (a new one first), which counts towards the sixteen and gives "printed a headline" (+3). Below that they misread it as something silly (eight misreads, for example FINE WEASELS EXPECTED) and get a little recreation instead.

### Round 935, In tomorrow's paper
In tomorrow's paper: at night a diver who comes within 3 cells of a proof cuttle, once a dive each cuttle, reads a proof of tomorrow's paper on its skin in mirror writing, and the stop-press says their name and HOME SAFE.
They believe it: a new hediff, "home safe, it says", halves all damage they take (IncomingDamageFactor 0.5) for 2500 ticks (about an hour), then wears off.

### Round 936, Straight lines
Straight lines: the guillotine shark can only start a hunt on a diver who is square with it, along a row, a column or a diagonal of the floor (within 1 cell). Along those lines it sees 1.4 times as far.
A diver who keeps off its lines cannot be hunted by it. The first time one hunts in a dive, the divers get a warning: keep off its lines.

### Round 937, Stop press
Stop press: once a dive at 23:00, if a diver is on the layer, somebody shouts STOP THE PRESSES and every press stops with a crash. Every hunt on the layer ends, and each hunter goes off to look at the nearest press to see what the news is.
There is news: a late headline in the stop-press column (a new one first), which counts towards the sixteen.

### Round 938, The broadsheet
The broadsheet: the first time in a dive that a diver comes within 6 cells of the broadsheet whale, it turns slowly over the works like a page, and every diver on the layer reads a headline off its flanks: one each, new ones first. Each counts towards the sixteen and gives recreation and "printed a headline" (+3).

### Round 939, The last edition
THE LAST EDITION: the drowned printing works is finished. Once the colony has printed all 16 headlines, the next time a diver is on the layer every press starts by itself and runs the edition the water stopped, THE WATER IS GOING DOWN across the top.
Every hunt on the layer ends, the divers' recreation is filled, every colonist gets "the last edition" (+6 there, +3 elsewhere), a letter arrives, and a diver is given a little hand press. From then on nothing hunts in the works.
The little hand press prints the colony's own paper every morning at eight: a headline about a random colonist at home (for example JANE HAILED AS HERO). That colonist gets "in the paper" (+2), and everyone awake in its room gets "read the morning paper" (+2).
Next stratum named: the drowned waxworks (940 to 949).

### Round 940, The drowned waxworks
A new stratum, the drowned waxworks: dark red waxworks carpet (new floor), six wax figures a layer on low plinths behind velvet ropes (new feature art, three variants with different coats), and seven new creatures with art. By day: wick crab, drip jelly, seal snail. By night: mould squid, likeness cuttle, and the curtain shark, which hunts. Very rarely: the effigy whale.
A figure named: a diver who stands at a wax figure a while ("*drip*") reads the faded card at its feet and makes out who they were. Sixteen forgotten townspeople, new ones first, remembered by the colony; recreation and "named a wax figure" (+3). Once a dive each diver.

### Round 941, Stock still
Stock still: a diver who stands without moving within 2 cells of a wax figure for a few seconds (about 300 to 500 ticks) is taken for one of the figures. While they keep still, nothing hunting starts a hunt on them, except the curtain shark, which knows every figure in the place.
The first time each diver manages it in a dive, a "*stock still*" mote and a message tell you so.

### Round 942, A likeness
A likeness: at night, when something is hunting within 15 cells of a diver who is within 3 cells of a likeness cuttle, the cuttle takes the diver's face and swims off with it (once a dive each cuttle).
Every hunter within 15 cells of the diver stops its hunt and goes after the face, to a spot near the cuttle at least 12 cells from the diver. The diver is saved, and gets "saw my own face swim away" (-1) for two days.

### Round 943, Behind the curtain
Behind the curtain: the curtain shark cannot abide a light, and will not start a hunt on a diver who is within 4 cells of a wick crab (their waxy shells glow a little, like a candle just lit).
The first time one hunts in a dive, a warning tells the divers to keep near the wick crabs. This is the counter to the curtain shark seeing through divers standing still among the figures (941).

### Round 944, Soft wax
Soft wax: once a dive at 13:00, if a diver is on the layer, a warm current softens every figure in the waxworks and the floor turns to soft wax. Every hunter on the layer is stuck in it: a new hediff, "stuck in soft wax", halves its move speed for 5000 ticks (about two hours).
The catch: for the same two hours the figures are slumped, so standing still among them (941) fools nothing.

### Round 945, Set in plaster
Set in plaster: at night, a hunter that comes within 3 cells of a mould squid while a diver is within 12 cells of it is wrapped in the squid's chalky arms and left set in a plaster mould. It is stunned for 1500 ticks (about 25 seconds), with a dust puff, a "*set in plaster*" mote and a message. Each squid does this once a dive.

### Round 946, The glass eyes
The glass eyes: when something starts a hunt on a diver who is within 6 cells of a wax figure, the figures' glass eyes all swivel to look at it ("*click*" over the figure), and the diver is forewarned: the same +0.6 move speed hediff the type crabs give in the printing works, for about an hour.
It fires every time a hunt starts near a figure, not once a dive; a diver who is already forewarned is not given it twice.

### Round 947, The seal
The seal: by day a diver who comes within 1.5 cells of a seal snail, with a wax figure within 8 cells, presses the snail to the figure's faded card like sealing wax, and the card comes up clear: a figure is named (a new one first), counting towards the sixteen, with "named a wax figure" (+3). Once a dive each snail.

### Round 948, The effigy
The effigy: the first time in a dive that a diver comes within 6 cells of the effigy whale, it goes by along the gallery and every wax figure turns its head to watch it. Every diver on the layer reads a figure's card: one each, new ones first, counting towards the sixteen, with recreation and "named a wax figure" (+3).

### Round 949, The last figure
THE LAST FIGURE: the drowned waxworks is finished. Once the colony has named all 16 figures, the next time a diver is on the layer the workshop door opens by itself and the last figure is on the bench, finished, with the face of the first diver there.
Every hunt on the layer ends, the divers' recreation is filled, every colonist gets "the last figure" (+6 there, +3 elsewhere), a letter arrives, and that diver is given a little wax figure of themselves (labelled "little wax NAME"). From then on nothing hunts in the waxworks.
The little wax figure keeps watch every evening at 20:00: everyone awake in its room gets +2; if the colonist it is of has died, it becomes "their likeness, still" (+4).
Next stratum named: the drowned fire station (950 to 959).

### Round 950, The drowned fire station
A new stratum, the drowned fire station: red quarry tiles (new floor), three old fire engines a layer with ladders up and brass gone green (new feature art, three variants), and seven new creatures with art. By day: hydrant crab, helmet jelly, bucket snail. By night: hose squid, ember cuttle, and the alarm shark, which hunts. Very rarely: the engine whale.
A rescue thanked: a diver who stands at a fire engine a while ("*a page turns*") reads an entry in the station's day book, a rescue nobody was ever thanked for, and says thank you out loud. Sixteen rescues, new ones first, remembered by the colony; recreation and "said thank you" (+3). Once a dive each diver.

### Round 951, the drowned fire station, down the brass pole
- `PitFireStation.DownThePole`: the station counts a diver who has thanked a rescue (mem.thankedBy) as one of the watch. Once a dive (mem.poleSlid, saved as osPoleSlid), when something hunting comes within PoleDanger (8) of them, they are down the brass pole and standing by the fire engine farthest from every hunter, if that engine is at least PoleClear (15) from all of them and they can reach a cell beside it. Dust puffs, "*down the pole*", a message. ErrorOnce 81224234.
- Not tested in the game: the teleport (Position and Notify_Teleported, as at 926).

### Round 952, the drowned fire station, the bell goes
- `PitFireStation.BellGoes`, called from PitHunt right after a hunter turns (ErrorOnce 81224235): the first time in a dive (mem.alarmRung, saved as osAlarmRung) that the alarm shark turns on a diver, it sets the great alarm bell going. Every other hunter on the layer gets a forced Goto to a cell beside the fire engine farthest from that diver. They are still hunting when they arrive, but a long way off. "*CLANG CLANG CLANG*" and a message.
- A field named bellRung already existed (the school bell, round 791), so this one is alarmRung.
- Not tested in the game: the Goto jobs on manhunting fish (as at 921, 937 and 942).

### Round 953, the drowned fire station, the hose
- `PitFireStation.Hoses`: a hose squid within HoseReach (3) of a diver that a hunter has come within HoseDanger (5) of, once a dive each squid (mem.hoseUsed, saved as osHoseUsed), washes the hunter back about HosePush (7) cells, straight away from the diver, onto a free standable cell. It is then stunned for HoseStun (240) ticks. "*WHOOSH*" and a message. ErrorOnce 81224236.
- Not tested in the game: moving a hunting fish with Position and Notify_Teleported, and the stun.

### Round 954, the drowned fire station, the ember
- `PitFireStation.Embers`: a diver who stays within EmberReach (2) of an ember cuttle for EmberLooks (2) looks, once a dive each (mem.emberNear, mem.warmedBy, saved as osEmberNear and osWarmedBy), warms their hands at it. EmberWarm (0.4) comes off any hypothermia, they get EmberComfort (0.3) comfort, a fire glow, "*warm*", and OS_PitThought_Warmed (+2 for a day). ErrorOnce 81224237.
- Not tested in the game: the comfort need and the fire-glow fleck.

### Round 955, the drowned fire station, up the ladder
- `PitFireStation.Ladders`: a diver at a fire engine (within Reach 2) when something hunting comes within LadderDanger (6), once a dive each (mem.ladderUsed, saved as osLadderUsed), goes up the ladder. For LadderTicks (1500), saved in mem.ladderUntil as osLadderUntil, the per-pair skip `UpTheLadder(d, map)` in PitHunt stops anything turning to hunt them while they stay at an engine. The hunters close by circle below, stunned for LadderStun (400) ticks. "*up the ladder*" and a message. ErrorOnce 81224238.
- Not tested in the game. A fish that is already hunting the diver keeps hunting them once its stun is over; the ladder only stops new hunts.

### Round 956, the drowned fire station, the hydrant
- `PitFireStation.Hydrants`: a diver within HydrantReach (1.5) of a hydrant crab, once a dive each crab (mem.hydrantOpened), turns it on. The floor within FloodRadius (6) of where the crab stood floods for FloodTicks (5000), kept in mem.floodAt and floodUntil (saved, and cleared together if they ever disagree in length).
- Any hunter in a flood gets OS_PitWading (MoveSpeed x0.6). It disappears 500 ticks after it was last put on, and is put on again every 250-tick pass while the hunter is still in the water. "*FWOOSH*" and a message. ErrorOnce 81224239.
- Not tested in the game: the hediff on fish (as at 944), and saving a list of IntVec3.

### Round 957, the drowned fire station, the helmet and the buckets
- Two in one round, so that the engine whale can be 958 and the finale 959.
- `PitFireStation.Helmets`: a helmet jelly within HelmetReach (1.5) of a diver, once a dive each diver (mem.helmeted), settles on their head. They get OS_PitHelmeted (mental break threshold -0.1, disappears after 5000 ticks). "*a helmet*" and a message. ErrorOnce 81224240.
- `PitFireStation.Buckets`: when BucketDivers (2) or more divers are within BucketReach (4) of a bucket snail at once, once a dive each snail (mem.bucketPassed), they pass it down the line. Each gets OS_PitThought_BucketChain (+3 for 2 days). "*hand to hand*" and a message.
- Not tested in the game.

### Round 958, the drowned fire station, the engine whale
- `PitFireStation.EngineWhale`, the pattern of the effigy whale at 948: the first time a diver comes within WhaleReach (6) of the engine whale in a dive (mem.engineWhaleSeen, saved as osEngineWhaleSeen), every diver on the layer catches a page of the day book in its wake. Each thanks a rescue, preferring ones the colony has not thanked yet, and gets ThankJoy and OS_PitThought_Thanked. Each is also added to mem.thankedBy, so they count as one of the watch for the brass pole (951).
- One message lists who thanked what, with the count of 16.
- Not tested in the game.

### Round 959, the last rescue, the fire station finished
- The fire station is finished. When the colony has thanked all sixteen rescues (PitLog.rescuesThanked), the next time a diver is on the layer `PitFireStation.LastRescue` runs. The great bell rings once, softly, and the day book's last page says the watch came back from the last call-out.
- What the finale does:
  - Every hunt on the layer ends (RecoverFromState).
  - Every diver there has their recreation filled.
  - Every colonist gets OS_PitThought_LastRescue (+6 there, +3 elsewhere).
  - A letter.
  - The first diver is given a little brass fire bell (OS_PitHomeFireBell, minified, into their inventory).
- `PitFireStation.Closed`, a hush in PitHunt before PitWaxworks.Closed: nothing hunts in the fire station again. PitLog.fireStationClosed, saved.
- `Building_PitHomeFireBell` (new art, homefirebell()):
  - Every morning at RollHour (7) it rings the roll call, and everyone awake in its room gets OS_PitThought_FireBell (+2).
  - Whenever a fire is burning in the home area it rings the alarm by itself, a ThreatSmall message that points at the fire, no more often than every AlarmGap (7500) ticks.
  - Its inspect string counts mornings and alarms. ErrorOnce 81224241.
- Next, round 960: the drowned pawnshop is named and planned in the backlog and in Part 8.
- Not tested in the game.

### Round 960, the drowned pawnshop, a pledge redeemed
- A new stratum, **the drowned pawnshop** (`PitPawnshop.cs`).
- The layer:
  - A new floor, OS_PitPawnshopBoards, and a PitBiome with the pledge whale as its rare.
  - A feature, OS_PitFeature_PawnCounter (drawSize 2, 3 a layer, art 'PawnCounter' in three variants: counter, grille, ledger, three brass balls, shelves of ticketed pledges).
  - A GenStepDef and MapGeneratorDef, OS_CesspitLayer9_Pawnshop.
  - A PitHunt tick hook (ErrorOnce 81224242).
- Seven creatures, with art:
  - By day: ticket crab, ledger snail, three-ball jelly.
  - By night: grille eel, tallow cuttle, broker shark (hunts, sight 3/7).
  - Rare: pledge whale.
  - Descriptions were fixed to match the art.
- A pledge redeemed: a diver at the counter for CounterLooks (2) looks, once a dive each (mem.pawnNear and redeemedBy), redeems one of 16 Pledges, preferring ones the colony has not redeemed yet (PitLog.pledgesRedeemed). They get RedeemJoy and OS_PitThought_Redeemed (+3), and the count of 16 shows.
- Not tested in the game.

### Round 961, the drowned pawnshop, the grille
- `PitPawnshop.Grille`: a diver within GrilleReach (1.5) of a counter is behind the brass grille. Any hunter that comes within GrilleBite (2.5) of them bites the grille instead and is stunned for GrilleStun (240) ticks. "*CLANG*" and a message.
- Each hunter is stopped only once every GrilleCool (1500) ticks (mem.grilleBit, saved as osGrilleBit), so standing at the counter buys time but is not a fortress. ErrorOnce 81224243.
- Not tested in the game.

### Round 962, the drowned pawnshop, the broker's eye
- `PitPawnshop.Priced`, a seen multiplier in PitHunt after PitPrinter.OnTheLine: the broker shark prices a diver by `Worth`, the market value of their apparel, equipment and inventory.
  - Below CheapBelow (400) it sees them only CheapSight (0.3) as well.
  - Above DearAbove (2500) it sees them DearSight (1.5) as well.
- The first time it prices each diver in a dive (mem.brokerValued, saved as osBrokerValued), the price shows over the shark and a message says which band they fall in. So a player can send a diver down with little on them.
- Not tested in the game. Worth is worked out on every check; it is a few sums over a short list.

### Round 963, the drowned pawnshop, the ledger snail
- `PitPawnshop.LedgerSnails`: Redeem now remembers which pledge each diver redeemed (mem.redeemedWhat). A diver who has redeemed one this dive and comes within SnailReach (1.5) of a ledger snail, once a dive each (mem.ledgerRead), reads in its trail what became of the one who pawned it.
- That is one of 16 `Became` lines, in the same order as Pledges, and always kinder than the pawning. The diver gets LedgerJoy (0.1) and OS_PitThought_WhatBecame (+2). "*carried forward*" and a message.
- Not tested in the game.

### Round 964, the drowned pawnshop, by candle-end
- `PitPawnshop.CandleEnds`: a tallow cuttle within TallowReach (2) of a diver, once a dive each cuttle (mem.tallowUsed, saved as osTallowUsed), lights the boards by their feet. CoinsMin to CoinsMax (8 to 25) silver is placed there: coins nobody ever stooped for. "*a glint*" and a message. ErrorOnce 81224244.
- It is not a reveal of hidden hunters, because the lamp cuttle of round 923 already does that.
- Not tested in the game: placing silver near the diver on a pocket map, and whether it comes home with them.

### Round 965, the drowned pawnshop, the back room
- `PitPawnshop.BackRoom`: once the colony has redeemed BackRoomAfter (8) pledges, the first diver in a dive to redeem one (mem.backRoomOpened, saved as osBackRoomOpened) finds the broker's back room open. In it are the pledges he redeemed himself and kept in brown paper for their owners.
- The diver gets a random inspiration that can occur for them (the PitBandstand pattern) and OS_PitThought_BackRoom (+4 for 4 days). "*the back room*" and a message. ErrorOnce 81224245.
- Not tested in the game.

### Round 966, the drowned pawnshop, the three balls
- `PitPawnshop.ThreeBalls`: when JuggleBalls (3) three-ball jellies are within JuggleReach (4) of one another with a diver within JuggleWatch (8), once a dive (mem.juggleSeen, saved as osJuggleSeen), they juggle.
- Every diver within JuggleWatch gets JuggleJoy (0.25) and OS_PitThought_Juggled (+2). Every hunter within JuggleWatch stops to watch, stunned for JuggleStun (600) ticks. "*juggling*" and a message. ErrorOnce 81224246.
- Not tested in the game. Three jellies need to drift close together; they are spawned four to ten at a time, so it should happen.

### Round 967, the drowned pawnshop, in pawn
- `PitPawnshop.InPawn`: a ticket crab within TicketReach (2.5) of a hunter that has a diver within TicketDanger (8), once a dive each crab (mem.ticketUsed, saved as osTicketUsed), puts it in pawn. The hunter stops hunting (RecoverFromState) and is given a forced Goto to a cell beside the nearest counter, as at 937. "*PLEDGED*" and a message. ErrorOnce 81224247.
- Not tested in the game. Nothing stops PitHunt turning the fish again on its next pass if it sees a diver on the way; if that happens too soon in play, the next step is a short per-pair skip for pledged hunters.

### Round 968, the drowned pawnshop, the pledge whale
- `PitPawnshop.PledgeWhale`, the pattern of the engine whale at 958: the first time a diver comes within WhaleReach (6) of the pledge whale in a dive (mem.pledgeWhaleSeen, saved as osPledgeWhaleSeen), every diver on the layer catches a pledge ticket in its wake. Each redeems a pledge, preferring ones the colony has not redeemed yet, and gets RedeemJoy and OS_PitThought_Redeemed.
- Each diver's pledge goes into mem.redeemedWhat, so a ledger snail (963) can then tell them what became of its owner.
- One message lists who redeemed what, with the count of 16.
- Not tested in the game.

### Round 969, the last pledge, the pawnshop finished
- The pawnshop is finished. When the colony has redeemed all sixteen pledges (PitLog.pledgesRedeemed), the next time a diver is on the layer `PitPawnshop.LastPledge` runs. The shop bell rings sixteen times, and the broker's own keys are written REDEEMED in the other hand.
- What the finale does:
  - Every hunt on the layer ends (RecoverFromState).
  - Every diver there has their recreation filled.
  - Every colonist gets OS_PitThought_LastPledge (+6 there, +3 elsewhere).
  - A letter.
  - The first diver is given the broker's keys (OS_PitHomeKeys, minified, into their inventory).
- `PitPawnshop.Closed`, a hush in PitHunt before PitFireStation.Closed: nothing hunts in the pawnshop again. PitLog.pawnshopClosed, saved.
- `Building_PitHomeKeys` (new art, homekeys()):
  - Every evening at LockHour (22) they lock up, and everyone awake in their room gets OS_PitThought_LockedUp (+2).
  - Every GiftDays (15) days, GiftMin to GiftMax (20 to 60) silver is left beside them.
  - Its inspect string counts both. ErrorOnce 81224248.
- Next, round 970: the drowned bowling alley is named and planned in the backlog and in Part 8.
- Not tested in the game.

### Round 970, the drowned bowling alley, the last frame
- A new stratum, **the drowned bowling alley** (`PitLanes.cs`).
- The layer:
  - A new floor, OS_PitLanesMaple, and a PitBiome with the perfect-game whale as its rare.
  - A feature, OS_PitFeature_BowlingLane (drawSize 2, 3 a layer, art 'BowlingLane' in three variants: maple boards, gutters, ten pins, a ball, a scoreboard with the last frame empty).
  - A GenStepDef and MapGeneratorDef, OS_CesspitLayer9_Lanes.
  - A PitHunt tick hook (ErrorOnce 81224249).
- Seven creatures, with art:
  - By day: tenpin crab, ball snail, shoe jelly.
  - By night: gutter eel, score cuttle, strike shark (hunts, 3/7).
  - Rare: perfect-game whale.
  - Pin crab and chalk cuttle were already taken by the tailor's stratum, so these are tenpin crab and score cuttle.
  - Four descriptions were fixed to match the art.
- The last frame: a diver at a lane for LaneLooks (2) looks, once a dive each (mem.laneNear and bowledBy), bowls the last frame of one of 16 Games, preferring ones the colony has not finished yet (PitLog.gamesFinished). They get FrameJoy and OS_PitThought_LastFrame (+3), and the count of 16 shows.
- Not tested in the game.

### Round 971, the drowned bowling alley, the gutter
- `PitLanes.Gutters`: a gutter eel within GutterReach (2.5) of a hunter that has a diver within GutterDanger (8), once a dive each eel (mem.gutterUsed, saved as osGutterUsed), knocks it into the gutter.
- The hunter is moved to a free cell beside the lane farthest from that diver (Position and Notify_Teleported) and stunned for GutterStun (300) ticks. "*gutter ball*" and a message. ErrorOnce 81224250.
- Not tested in the game: moving a hunting fish, as with the hose at 953.

### Round 972, the drowned bowling alley, strike
- `PitLanes.Strikes`: when a hunter comes within StrikeReach (2) of StrikePins (3) or more tenpin crabs not yet knocked down this dive (mem.pinsDown, saved as osPinsDown), the crabs and every hunter within StrikeScatter (5) of it are stunned for StrikeStun (400) ticks.
- Every diver within StrikeCheer (12) gets StrikeJoy (0.1). "*STRIKE!*", a dust puff, and a message. At most one strike per pass. ErrorOnce 81224251.
- Not tested in the game. Tenpin crabs come four to ten at a time but may not stand close enough together to make three. If strikes never happen in play, widen StrikeReach.

### Round 973, the drowned bowling alley, the ball return
- `PitLanes.BallReturn`: a diver within ReturnReach (1.5) of a ball snail, once a dive each (mem.returnedTo, saved as osReturnedTo), watches it come rolling up the return to them. Downed divers count too.
- ReturnBlood (0.3) comes off any blood loss, they get ReturnRest (0.25) rest, and OS_PitThought_CameBack (+2 for a day). "*rumble*" and a message. ErrorOnce 81224252.
- Not tested in the game.

### Round 974, the drowned bowling alley, the scoreboard
- `PitLanes.Scoreboard`: a score cuttle within ScoreReach (2) of a diver, once a dive each (mem.scoredBy, saved as osScoredBy), shows the colony's score, `ColonyScore()`.
  - One point for every game finished, pledge redeemed, rescue thanked, figure named, headline printed, call put through, skate hired, flavour tasted, sock paired and room key found (the PitLog lists).
  - Ten points for each of the last six strata finished.
- The diver gets OS_PitThought_OnTheBoard: stage 0 (+1) under ScoreGood (60), stage 1 (+2) under ScoreGreat (150), stage 2 (+3) above. The score shows over the cuttle, with a message.
- Not tested in the game.

### Round 975, the drowned bowling alley, hired shoes
- `PitLanes.Shoes`: a shoe jelly within ShoeReach (1.5) of a diver, once a dive each (mem.shodBy, saved as osShodBy), gives them OS_PitShod (MoveSpeed +0.3, disappears after 5000 ticks). "*size nine*" and a message. ErrorOnce 81224253.
- `PitLanes.Shod`, a seen multiplier in PitHunt after PitPawnshop.Priced: on the bowling-alley layer, hunters see a diver with OS_PitShod only ShodSight (0.6) as well.
- Not tested in the game.

### Round 976, the drowned bowling alley, the strike shark
- `PitLanes.RollPastThem`: a hunting strike shark that comes within RollReach (2.5) of a diver who is moving (pather.Moving) is moved RollPast (8) cells on past them, along the line from the shark through the diver, onto a free standable cell. It is then stunned for RollStun (240) ticks.
- Each shark does this at most once every RollCool (1200) ticks (mem.rolledAt, saved as osRolledAt). A diver standing still gets no help. "*whoosh*" and a message. ErrorOnce 81224254.
- Not tested in the game. A diver fleeing on their own is "moving", so this mostly rewards running or kiting.

### Round 977, the drowned bowling alley, the perfect game
- `PitLanes.PerfectGame`, the pattern of the pledge whale at 968: the first time a diver comes within WhaleReach (6) of the perfect-game whale in a dive (mem.perfectSeen, saved as osPerfectSeen), every diver on the layer finishes a game. Each prefers one the colony has not finished yet, and gets FrameJoy and OS_PitThought_LastFrame.
- One message lists who finished which game, with the count of 16.
- Not tested in the game.

### Round 978, the drowned bowling alley, setting up
- `PitLanes.SetUp`: a diver within SetReach (2) of a tenpin crab knocked down in a strike (mem.pinsDown), once a dive each diver (mem.pinsSet, saved as osPinsSet), stands it back up. So does every other knocked-down one within SetGather (6) of it, which removes them from pinsDown so they can take another strike (972).
- SetJoy (0.1), "*set up*" and a message.
- Not tested in the game.

### Round 979, the drowned bowling alley, the last game
- `PitLanes.LastGame`, the bowling alley finished: when PitLog.gamesFinished holds all 16 games, the next time a diver is on the layer every hunt there ends (RecoverFromState on every FishPawn), every diver there has their recreation filled, every colonist gets OS_PitThought_LastGame (+6 on the layer, +3 elsewhere), a letter tells how every pin stood up at once and the rubbed-out name on the last game was chalked in as the colony's, and the first diver is given the alley's skittles (minified, into their inventory or beside them). PitLog.lanesClosed (saved as osPitLogLanesClosed).
- `PitLanes.Closed`: a hush at the top of PitHunt, before PitPawnshop.Closed. Nothing hunts in the bowling alley again.
- `Building_PitHomeSkittles` (OS_PitHomeSkittles, new art homeskittles(): nine maple pins with red neck bands in a diamond on a board, a ball in a cup):
  - Every evening at PlayHour (19), if two or more colonists are awake in its room (not outdoors), they play a game: each scores three balls of 0-9 pins (a 5% chance of all twenty-seven), and gets PlayJoy (0.15) and OS_PitThought_Skittles (+2).
  - Whoever beats the house record gets stage 2 (+3), and the record and its holder are kept (osHomeSkittlesBest, osHomeSkittlesBestBy). A message gives the scores.
  - Its inspect string shows games played and the house record. ErrorOnce 81224255.
- Next, round 980: the drowned cottage hospital is named and planned in the backlog and in Part 8.
- Not tested in the game.

### Round 980, the drowned cottage hospital, discharged
- A new stratum, **the drowned cottage hospital** (`PitHospital.cs`).
- The layer:
  - A new floor, OS_PitHospitalLino (ward linoleum), and a PitBiome with the linen whale as its rare.
  - A feature, OS_PitFeature_WardBed (drawSize 2, 3 a layer, art 'WardBed' in three variants: an iron bed with sheets, pillow, blanket, a locker with a cup, and a chart on a clip at its foot whose temperatures stop).
  - A GenStepDef and MapGeneratorDef, OS_CesspitLayer9_Hospital.
  - A PitHunt tick hook (ErrorOnce 81224256).
- Seven creatures, with art:
  - By day: bedpan crab, thermometer snail, bandage jelly.
  - By night: drip eel, starch cuttle, night-sister shark (hunts, sight 3/7). Fish_Pit_BathMatron was already taken, so the hunter is not a matron.
  - Rare: linen whale.
  - Descriptions were fixed to match the art.
- Discharged: a diver at a ward bed for BedLooks (2) looks, once a dive each (mem.bedNear and dischargedBy), reads the chart at its foot, one of 16 Patients, preferring ones the colony has not discharged yet (PitLog.patientsDischarged), and writes DISCHARGED, WELL under it. They get DischargeJoy (0.15) and OS_PitThought_Discharged (+3), and the count of 16 shows.
- Not tested in the game.

### Round 981, the drowned cottage hospital, screens
- `PitHospital.Screens`: a diver who is hurt (summary health under full) and comes within ScreenReach (1.9) of a ward bed has the old screens on wheels drawn round them. The first time each dive for each diver (mem.screenedFor, saved as osScreenedFor) there is a "*screens drawn*" mote and a message.
- `PitHospital.Screened`, a seen multiplier in PitHunt after PitLanes.Shod: while a hurt diver stays within ScreenReach of a ward bed on the hospital layer, anything hunting sees them only ScreenSight (0.25) as well.
- Not tested in the game.

### Round 982, the drowned cottage hospital, the night sister looks in
- `PitHospital.LooksIn`, a per-pair skip in PitHunt after PitFireStation.UpTheLadder: while a night-sister shark is alive on the hospital layer, a diver lying downed within BedSide (2.5) of a ward bed is a patient, and nothing starts to hunt them.
- `PitHospital.LooksInOnThem`: the first time each dive a downed diver lies by a bed with a night sister about (mem.tuckedIn, saved as osTuckedIn), everything already hunting within ShooReach (10) of them is stunned for ShooStun (360) ticks, and the diver gets OS_PitThought_TuckedIn (+2), a "*shh*" mote and a message. ErrorOnce 81224257.
- The backlog now lists three hospital ideas to skip because they repeat earlier rounds: tending wounds (906), easing sickness (891) and warming (954).
- Not tested in the game.

### Round 983, the drowned cottage hospital, bound up
- `PitHospital.BindUp`: a bandage jelly within BandageReach (2) of a diver who is bleeding, once a dive each diver (mem.boundUp, saved as osBoundUp), winds its ribbons round them like a field dressing, with a "*bound up*" mote and a message. ErrorOnce 81224258.
- A new hediff, OS_PitBandaged, lasts 15000 ticks: painFactor 0.5 and totalBleedFactor 0.5. It does not tend wounds, which the tailor's shears squid (906) already does; it only holds the diver together until they are home.
- Not tested in the game.

### Round 984, the drowned cottage hospital, off duty
- `PitHospital.ReadTheChart`: a thermometer snail within ThermoReach (2) of a diver, once a dive, reads the chart at a bed, and the divers learn the hour the night sister goes off duty: OffFrom to OffTo (1 to 4 a.m.), one hour of them a dive (mem.offDutyAt, saved as osOffDutyAt, -1 until known). A mote with the hour and a message.
- `PitHospital.OffDuty`, a per-pair skip in PitHunt after PitHospital.LooksIn: once the hour is known, from it until dawn (OffUntil, 6) the night-sister shark does not start to hunt anyone.
- `PitHospital.GoesOff`: the first time that hour comes in the dive (mem.offDutyDone), every night sister already hunting gives it up (RecoverFromState), with an "*off duty*" mote and a message. ErrorOnce 81224259.
- Not tested in the game.

### Round 985, the drowned cottage hospital, visiting hours
- `PitHospital.Visiting`, a hush in PitHunt before PitLanes.Closed: on the hospital layer, for the hour at VisitHour (15:00), nothing starts to hunt anyone.
- `PitHospital.VisitingHours`: a handbell message at the start of it, once a dive (mem.visitBell). A diver who sits by a ward bed in visiting hours, once a dive each (mem.visitedBy), has one of 8 Visitors sit with them: VisitJoy (0.15), OS_PitThought_Visited (+3), and VisitFruit (6) berries left by the bed. ErrorOnce 81224260.
- Not tested in the game.

### Round 986, the drowned cottage hospital, put under
- `PitHospital.PutUnder`: a drip eel within DripReach (2.5) of something hunting, with a diver within DripDanger (9) of it, once a dive each eel (mem.dripUsed, saved as osDripUsed), drops on it and gives it the game's own anaesthetic (HediffDefOf.Anesthetic), so it lies down asleep for a while. A "*count back from ten*" mote and a message. ErrorOnce 81224261.
- The planned idea of the drip eel giving back rest or blood was dropped, because the ball snail already does that (973).
- Not tested in the game. Check that a fish pawn takes the anaesthetic, goes down and gets up again without errors.

### Round 987, the drowned cottage hospital, the linen whale
- `PitHospital.LinenWhale`: the first time a diver comes within WhaleReach (6) of the linen whale in a dive (mem.linenSeen, saved as osLinenSeen), every bed is made up fresh and every diver on the layer discharges a patient, preferring ones the colony has not discharged yet. Each gets DischargeJoy and OS_PitThought_Discharged. One message lists them all with the count of 16.
- The starch cuttle's planned mood buff was dropped as a repeat of the launderette and tailor buffs. Round 988 plans the starch cuttle's night round instead.
- Not tested in the game.

### Round 988, the drowned cottage hospital, the night round
- `PitHospital.NightRound`, at night: a starch cuttle within StarchReach (3) of a diver who is not already by a ward bed and has something hunting within StarchDanger (10) of them, once a dive each (mem.shownTheWay, saved as osShownTheWay), sends them briskly to the nearest bed (a forced Goto to a standable cell beside it). There the screens (981), the night sister (982) and visiting hours (985) look after patients. A "*back to bed*" mote and a message. ErrorOnce 81224262.
- Not tested in the game. The Goto interrupts whatever the diver was doing, drafted or not.

### Round 989, the drowned cottage hospital, the last patient
- `PitHospital.LastPatient`, the hospital finished: when PitLog.patientsDischarged holds all 16 patients, the next time a diver is on the layer:
  - every hunt there ends;
  - every diver there has their recreation filled;
  - every colonist gets OS_PitThought_LastPatient (+6 on the layer, +3 elsewhere);
  - a letter tells how the last, nameless chart turned out to be the night sister's own, discharged at last;
  - the first diver is given her lamp.
- PitLog.hospitalClosed (saved as osPitLogHospitalClosed).
- `PitHospital.Closed`: a hush at the top of PitHunt, before PitLanes.Closed. Nothing hunts in the hospital again.
- `Building_PitHomeNightLamp` (OS_PitHomeNightLamp, new art homenightlamp(): a small brass hand lamp with a glass chimney, glowing). It has a warm glower (radius 4).
  - Every night at LampHour (23), everyone asleep in its room (not outdoors) gets OS_PitThought_LookedInOn (+2), and the hurt among them get LampRest (0.1) rest.
  - A quiet message; its inspect string counts nights and sleepers looked in on. ErrorOnce 81224263.
- Next, round 990: the drowned weather station is named and planned in the backlog and in Part 8. The museum was considered and dropped as too close to the aquarium.
- Not tested in the game.

### Round 990, the drowned weather station, read out
- A new stratum, **the drowned weather station** (`PitWeather.cs`).
- The layer:
  - A new floor, OS_PitWeatherBoards, and a PitBiome with the rainbow whale as its rare.
  - A feature, OS_PitFeature_InstrumentScreen (drawSize 2, 3 a layer, art 'InstrumentScreen' in three variants: a white louvred box on legs, a roof, a wind vane, a barometer on its side, a page tucked in).
  - A GenStepDef and MapGeneratorDef, OS_CesspitLayer9_Weather.
  - A PitHunt tick hook (ErrorOnce 81224264).
- Seven creatures, with art:
  - By day: barometer crab, rain-gauge snail, windsock jelly.
  - By night: isobar eel, cloud cuttle, squall shark (hunts, sight 3/7).
  - Rare: rainbow whale.
  - Descriptions were fixed to match the art.
- Read out: a diver at an instrument screen for ScreenLooks (2) looks, once a dive each (mem.stationNear and readOutBy), reads out one of 16 Forecasts, preferring ones the colony has not read yet (PitLog.forecastsRead). They get ReadJoy (0.15) and OS_PitThought_ReadOut (+3), and the count of 16 shows.
- Not tested in the game.

### Round 991, the drowned weather station, it came true
- `PitWeather.CameTrue`: the first forecast read out in a dive (mem.forecastTrue, saved as osForecastTrue) comes true at home. The home map (Find.AnyPlayerHomeMap, never the layer itself) transitions to the weather that forecast said: Weathers, one vanilla WeatherDef name per forecast (Clear, Rain, Fog, SnowGentle). A message names the weather. ErrorOnce 81224265.
- ReadOut now returns the forecast index.
- Not tested in the game. If a WeatherDef name does not exist it is skipped silently (GetNamedSilentFail).

### Round 992, the drowned weather station, the glass is falling
- `PitWeather.GlassFalling`: the first time night comes in a dive with a squall shark alive on the layer (mem.barometerFell), every barometer falls to STORMY, and the barometer crabs with them. A warning (ThreatSmall message, "*STORMY*" mote).
- `PitWeather.StormComing`, a sight multiplier in PitHunt after PitRink.Dazzled: for FallTicks (2500) after (mem.fallUntil), the squall shark sees only FallSight (0.4) as well. The squall is still out at sea: time to get to cover.
- Not tested in the game.

### Round 993, the drowned weather station, the windsock
- `PitWeather.Windsock`: a windsock jelly within SockReach (3) of a diver who has something hunting within SockDanger (10), once a dive each diver (mem.pointedBy, saved as osPointedBy), points the way out. The diver is sent SockRun (12) cells straight away from the nearest hunter: a forced Goto to a standable cell near that point, clamped inside the map. A "*this way*" mote and a message. ErrorOnce 81224266.
- Not tested in the game. The Goto interrupts what the diver was doing, as the starch cuttle's night round does (988).

### Round 994, the drowned weather station, the cloud
- `PitWeather.InTheMist`, a seen multiplier in PitHunt after PitHospital.Screened: a diver within MistReach (3) of a cloud cuttle on the weather-station layer is seen only MistSight (0.5) as well. Unlike the lighthouse fog (735), it is local and moves with the cuttle.
- `PitWeather.Cloud`: the first time each dive for each diver (mem.mistedBy, saved as osMistedBy), a "*sea-fret*" mote and a message.
- Not tested in the game. InTheMist scans the cloud cuttles once per seen check; there are only a few on a layer.

### Round 995, the drowned weather station, the shipping forecast
- `PitWeather.ShippingForecast`: at ShippingHours (5 and 17), once each per dive (mem.shippingHeard, saved as osShippingHeard, keyed by day*100+hour), the drowned wireless reads the shipping forecast for invented sea areas under the sea. Every diver on the layer gets ShipJoy (0.08) and OS_PitThought_ShippingForecast (+2).
- If a squall shark is hunting then, the forecast gives a gale warning, and the message (ThreatSmall) points at the shark.
- The isobar eel's line round a diver was dropped as too close to the tailor's chalk line (901). Rounds 996–998 are now planned in the backlog: the rainbow whale, the isobar eel drawing the chart, and the anemometer.
- Not tested in the game.

### Round 996, the drowned weather station, the rainbow whale
- `PitWeather.RainbowWhale`: the first time a diver comes within WhaleReach (6) of the rainbow whale in a dive (mem.rainbowSeen, saved as osRainbowSeen), every diver on the layer reads out a forecast, preferring ones the colony has not read yet. Each gets ReadJoy and OS_PitThought_ReadOut. One message lists them with the count of 16.
- After it, the home map's weather turns Clear (WeatherDefOf.Clear) if it was not already. ErrorOnce 81224267.
- Not tested in the game.

### Round 997, the drowned weather station, the chart
- `PitWeather.Chart`: once a dive (mem.chartDrawn, saved as osChartDrawn), when an isobar eel comes within ChartReach (2.5) of a diver who has read out a forecast this dive (mem.readOutBy), it coils into a weather chart and shows everything hunting on the layer.
  - Each hunter gets an "*on the chart*" mote.
  - A ThreatSmall message names them all and has every hunter as its look targets.
  - If nothing is hunting, a calmer message says the chart is clear.
- Not tested in the game.

### Round 998, the drowned weather station, the anemometer
- `PitWeather.Gust`: every day at GustHour (11), once a day of the dive (mem.gustHeard, saved as osGustHeard, by day), every diver within GustReach (6) of an instrument screen gets OS_PitWithTheCurrent (refreshed if they already have it). A "*whirr*" mote and a message. ErrorOnce 81224268.
- A new hediff, OS_PitWithTheCurrent: MoveSpeed +0.5 for 3000 ticks.
- Not tested in the game.

### Round 999, the drowned weather station, the last forecast
- `PitWeather.LastForecast`, the weather station finished: when PitLog.forecastsRead holds all 16 forecasts, the next time a diver is on the layer:
  - every hunt there ends;
  - every diver there has their recreation filled;
  - every colonist gets OS_PitThought_LastForecast (+6 on the layer, +3 elsewhere);
  - a letter tells how the last page with the ink run dried and said fair, set fair, for whoever comes after;
  - the first diver is given the station's barometer.
- PitLog.weatherClosed (saved as osPitLogWeatherClosed).
- `PitWeather.Closed`: a hush at the top of PitHunt, before PitHospital.Closed.
- `Building_PitHomeBarometer` (OS_PitHomeBarometer, new art homebarometer(): a round brass barometer on a wooden mount, needle at SET FAIR):
  - Every morning at TapHour (7), everyone awake in its room gets OS_PitThought_SetFair (+2).
  - Every FairDays (10) days, if the home weather is not Clear, it turns Clear, with a message.
  - Its inspect string counts mornings and clearings. ErrorOnce 81224269.
- Next, round 1000: the drowned town hall is named and planned in the backlog and in Part 8.
- Not tested in the game.

### Round 1000, the drowned town hall, a notice read out
- A new stratum, **the drowned town hall** (`PitTownHall.cs`), at the thousandth round.
- The layer:
  - A new floor, OS_PitTownHallParquet, and a PitBiome with the chain-of-office whale as its rare.
  - A feature, OS_PitFeature_Noticeboard (drawSize 2, 3 a layer, art 'Noticeboard' in three variants: an oak noticeboard with a glass front, a gable, a gold name board, green baize and notices pinned up).
  - A GenStepDef and MapGeneratorDef, OS_CesspitLayer9_TownHall.
  - A PitHunt tick hook (ErrorOnce 81224270).
- Seven creatures, with art:
  - By day: stamp crab, ballot snail, bunting jelly.
  - By night: ribbon eel, minute cuttle, mayor shark (hunts, sight 3/7).
  - Rare: chain-of-office whale.
  - Descriptions were fixed to match the art. The inkwell snail was already taken, so the snail is a ballot snail.
- A notice read out: a diver at a noticeboard for NoticeLooks (2) looks, once a dive each (mem.noticeNear and postedBy), reads out one of 16 Notices, preferring ones the colony has not read yet (PitLog.noticesRead). They get NoticeJoy (0.15) and OS_PitThought_NoticeRead (+3), and the count of 16 shows. The first notice the colony ever reads makes the stopped town clock strike once.
- Not tested in the game.

### Round 1001, the drowned town hall, the council votes
- `PitTownHall.CouncilVotes`: a diver within VoteReach (2) of a ballot snail, with something hunting on the layer, calls a vote to adjourn the hunt.
  - Ayes: every diver standing on the layer, plus every ballot snail within VoteCount (10) of the caller. Noes: everything hunting.
  - Carried: every hunter is adjourned (RecoverFromState), once a dive (mem.voteCast, saved as osVoteCast).
  - Lost: a message gives the count and a hint (more divers or ballot snails would carry it). It cannot be called again for VoteCool (2500) ticks (mem.voteAt).
  - A "*order, order*" mote. ErrorOnce 81224271.
- Not tested in the game.

### Round 1002, approved
Approved: a stamp crab within 1.9 cells of a diver stamps APPROVED on the back of their hand, once a dive each (PitTownHall.Stamps, mem.stampedBy). The diver gets the OS_PitApproved hediff, which lasts 6000 ticks and shows its time left, and the OS_PitThought_Approved thought (+2 for a day). While a diver is stamped, the mayor shark will not start on them; this is a per-pair skip in PitHunt after PitHospital.OffDuty (PitTownHall.Approved), and other hunters ignore the stamp. ErrorOnce 81224272.

### Round 1003, the ribbon
The ribbon: on each dive, the first standing diver to come within 1.9 cells of a ribbon eel cuts it (PitTownHall.Ribbon, mem.ribbonCut). The eel is stunned for 1500 ticks. Every diver on the layer gets +0.1 recreation and OS_PitThought_Ribbon: +4 for the one who cut it, +2 for the rest, lasting two days. While the applause lasts (mem.applauseUntil), no hunt starts on the layer; this is a hush in PitHunt after PitWeather.Closed (PitTownHall.Applause). ErrorOnce 81224273.

### Round 1004, the minutes
The minutes: once a dive, when a standing diver comes within 2 cells of a minute cuttle and something is on the record, the cuttle reads back the minutes (PitTownHall.Minutes, mem.minutesRead). The record can list the notices read, the council vote (carried or fallen), the divers stamped APPROVED, and the ribbon cut. All items appear in one message. Every diver on the layer gets 0.05 recreation per item, up to 0.25, and OS_PitThought_Minutes: +2 for a short meeting, +4 for three items or more.

### Round 1005, the town clock
The town clock: a diver who has read out a notice and stays by a noticeboard for 3 checks winds the stopped town clock, once a dive (PitTownHall.WindClock; mem.windNear, clockWound, clockHour). The diver gets OS_PitThought_WoundClock (+3, for three days). After that, at the turn of every hour, the clock strikes the hour (1 to 12 strokes) and every hunter on the layer stops to count, stunned for 60 ticks a stroke (PitTownHall.Strike). There is one message per strike, and only when there is a hunter. ErrorOnce 81224274.

### Round 1006, the fete
The fete: at two o'clock, once a dive, if a bunting jelly is alive on the layer, the drowned town holds its fete (PitTownHall.Fete, mem.buntingParty). Every awake, standing diver on the layer gets +0.2 recreation, +0.15 food from the trestle tables, and OS_PitThought_Fete: +3, or +5 for "a proper do" when three or more divers are there. The jellies and the guests get floating text, and one message names the guests.

### Round 1007, the chain-of-office whale
The chain-of-office whale: the first time in a dive a standing diver comes within 6 cells of it, every notice in the porch comes loose (PitTownHall.ChainWhale, mem.chainSeen). Every diver on the layer catches one and reads it out: a fresh notice for the log where there is one, recreation, OS_PitThought_NoticeRead, and they count as having read a notice (postedBy), so they can go on to wind the clock. Every mayor shark on the layer takes off its hat and stops hunting (RecoverFromState). There is one message listing every notice read. ErrorOnce 81224275.

### Round 1008, the register
The register: a diver still stamped APPROVED who comes within 2 cells of a noticeboard signs the visitors' register on the shelf beneath it (PitTownHall.Register). Each diver signs only once, ever (PitLog.registerIds); names are kept in order in PitLog.registerNames for the finale. The signer gets +0.1 recreation and OS_PitThought_Signed (+2, for three days). The message reads out the names already signed from earlier dives, or notes that the page is empty, and gives the count.

### Round 1009, the drowned town hall, the freedom of the town
`PitTownHall.Freedom` finishes the drowned town hall. When PitLog.noticesRead holds all 16 notices, the next time a standing diver is on the layer:
  - every hunt there ends;
  - every diver there has their recreation filled;
  - every colonist gets OS_PitThought_FreedomOfTheTown (+6 on the layer, +3 elsewhere);
  - a letter tells how the last notice came back to the board in fresh ink, giving the freedom of the town to every name in the register and every diver there;
  - the first diver is given the clockmaker's bench clock.
- PitLog.townHallClosed (saved as osPitLogTownHallClosed). `PitTownHall.Closed`: a hush at the top of PitHunt, after Applause.
- `Building_PitHomeTownClock` (OS_PitHomeTownClock, new art hometownclock(): a little brass bracket clock with a carrying handle, both hands at twelve):
  - Every day at noon it strikes twelve, and everyone awake in its room gets OS_PitThought_Noon: +3 for a colonist whose name is in the register, +2 for the rest.
  - Its inspect string counts noons struck and freemen. ErrorOnce 81224276.
- Next, round 1010: the drowned motor garage is named and planned in the backlog and in Part 8.

### Round 1010, the drowned motor garage, a job done
- A new stratum, **the drowned motor garage** (`PitGarage.cs`): a motor garage sunk whole on the corner of the square. It has petrol pumps on the forecourt, a workshop with an inspection pit and a car still on the ramp, stacks of tyres, and a job board of cards for cars never collected.
- Floor OS_PitGarageConcrete (oil-stained concrete). Feature OS_PitFeature_PetrolPump, with new art: a tall painted pump with a glass globe, a stopped dial, a hung-up hose and a job card in a brass holder, in red, green, cream or blue. GenStepDef and MapGeneratorDef OS_CesspitLayer9_Garage. A PitBiome "Garage"; the rare visitor is Fish_Pit_CharabancWhale.
- Creatures, with art:
  - by day: the spanner crab, the sump snail and the inner-tube jelly;
  - at night: the dipstick eel, the goggle cuttle and the tow-truck shark, which hunts (sight 3 by day, 7 at night);
  - very rarely: the charabanc whale.
- A job done: a diver who stands at a petrol pump for 2 looks, once a dive each (mem.pumpNear and servicedBy), finds a job card. It is one of 16 "whose car|what it needed", one not yet done if any are left (PitLog.jobsDone), and the diver does the job at last. They get +0.15 recreation and OS_PitThought_JobDone (+3). The first job ever done starts the car on the ramp, which sounds its horn once. Tick hook in PitHunt, ErrorOnce 81224277.
- Not tested in the game.

### Round 1011, the oil trail
The oil trail: a sump snail leaves a black, slippery trail (PitGarage.OilTrail). Any creature hunting divers (manhunter, no faction) that comes within 1.9 cells of a living sump snail skids and goes down in a heap. It is stunned for 240 ticks and cannot skid again for 1500 ticks (mem.skidAt, by hunter). The first skid of a dive gets a message (mem.oilSkid), and every skid gets a "*skids*" mote. ErrorOnce 81224278.

### Round 1012, tightened up
Tightened up: a spanner crab within 1.9 cells of a standing diver, once a dive each diver (PitGarage.Tighten, mem.tightenedBy), goes over their kit, a quarter-turn on every buckle and strap. The diver gets OS_PitTightened for 6000 ticks, with the time left shown: sharp and blunt armour +0.15, as a stat offset on the pawn. There is a "*click, click, click*" mote and a message. ErrorOnce 81224279.

### Round 1013, afloat
Afloat: once a dive, an inner-tube jelly within 1.9 cells of a downed diver floats them up (PitGarage.FloatUp, mem.floatedUp). It adds OS_PitAfloat for 2500 ticks, with the time left shown: pain ×0.3, Consciousness +0.3 and Moving +0.5. That should be enough to get most divers downed by pain or blood loss back on their feet for a while. The message says whether they got up. When it wears off, anything not mended still is. ErrorOnce 81224280.

### Round 1014, towed away
Towed away, a danger: a hunting tow-truck shark that reaches a downed diver (within 1.5 cells) hooks them and tows them off (PitGarage.TowAway and FarCell). The diver is moved to a standable, empty cell 6 to 12 cells away: of up to 24 sampled cells, the one furthest from every other standing diver. The shark is moved beside them, then stunned for 120 ticks while it turns round. Each shark can tow again only after 3000 ticks (mem.towedAt). A ThreatSmall message asks the others to go and get them. A diver still tightened up by a spanner crab (OS_PitTightened) has nothing loose to hook and is left where they are, with a neutral message. Moves use Position plus Notify_Teleported. ErrorOnce 81224281.

### Round 1015, the goggles
The goggles: at night, a diver within 4 cells of a living goggle cuttle is seen by hunters only 0.45 times as far, roughly what the night-hunters' sight would be by day (PitGarage.Goggles). It is a seen multiplier in PitHunt, after PitWeather.InTheMist. The first time in a dive that a goggle cuttle is near a standing diver with a hunter within 14 cells at night, there is a "*flash*" mote and a message (PitGarage.GogglesShine, mem.gogglesShone).

### Round 1016, the annual test
The annual test: a diver who has done a job at a pump this dive and stays at a pump for 2 more looks takes the garage's annual test on the car up on the ramp, once a dive each (PitGarage.Test; mem.testNear, testedBy). Six items (lights, brakes, tyres, steering, horn, wipers) each pass on a chance of 0.55 + 0.04 × the average of Construction and Crafting, at most 0.98. That makes passing all six about 3% at level 0, 18% at 5, 73% at 10 and 89% at 15. A pass gives OS_PitThought_Test stage 1 (+4), a "*PASS*" mote, and the name in PitLog.testsPassed once ever. A fail gives stage 0 (−1), "*FAIL: item*" naming the first item failed, and a retry next dive.

### Round 1017, the works outing
The works outing: the first time in a dive a standing diver comes within 6 cells of the charabanc whale, every job card on the board comes loose (PitGarage.Outing, mem.charabancSeen). Every diver on the layer catches one and does the job: a fresh job for the log where one is left, recreation, OS_PitThought_JobDone, and they count as having done a job (servicedBy), so they can go on to take the annual test. Every tow-truck shark on the layer is left behind and stops hunting (RecoverFromState). There is one message listing every job done, with the log count. ErrorOnce 81224282.

### Round 1018, checking the level
Checking the level: a dipstick eel within 1.9 cells of a standing diver, once a dive each diver (PitGarage.Dipstick, mem.dipstickedBy), checks the diver's levels like an engine's oil. It looks at food, rest and recreation and takes the lowest. If that is below 0.3, it tops it up by 0.25, with a "*below MIN: topped up*" mote and a message. Otherwise it reads "*between MIN and MAX*" as a mote only. This gives the dipstick eel, the one garage creature that had no part, something to do.

### Round 1019, the drowned motor garage, the last job
`PitGarage.LastJob` finishes the drowned motor garage. When PitLog.jobsDone holds all 16 jobs, the next time a standing diver is on the layer:
  - every hunt there ends;
  - every diver there has their recreation filled;
  - every colonist gets OS_PitThought_LastJob (+6 on the layer, +3 elsewhere);
  - a letter tells how the blank card for the car brought in on the night the water came filled itself in COLLECTED, and the car was gone off the ramp;
  - the first diver is given a pump globe.
- PitLog.garageClosed. `PitGarage.Closed`: a hush at the top of PitHunt, after PitTownHall.Closed.
- `Building_PitHomePumpGlobe` (OS_PitHomePumpGlobe, a warm glower of radius 5, new art homepumpglobe(): a milk-glass globe with a red band on a brass collar):
  - Every day at dusk (18:00), everyone awake in its room gets OS_PitThought_Forecourt: +3 for colonists in PitLog.testsPassed, +2 for the rest.
  - Its inspect string counts evenings and passes. ErrorOnce 81224283.
- Next, round 1020: the drowned boatyard is named and planned in the backlog and in Part 8.

### Round 1020, the drowned boatyard, a launch
- A new stratum, **the drowned boatyard** (`PitBoatyard.cs`): a boatyard sunk whole at the top of the harbour. It has a slipway running down into the dark, a shed with a half-built boat in her frames, a steam box, ropes and tar pots, and a board of boats' names painted and never launched.
- Floor OS_PitBoatyardPlanking (tarred oak planks). Feature OS_PitFeature_Slipway (reach 2.5), with new art: timber ways and sleepers with a clinker boat on a launching cradle, chocks, and a name board on a post, in blue, red, cream or green. GenStepDef and MapGeneratorDef OS_CesspitLayer9_Boatyard. A PitBiome "Boatyard"; the rare visitor is Fish_Pit_FigureheadWhale.
- Creatures, with art:
  - by day: the caulking crab, the tar snail and the sail jelly;
  - at night: the keel eel, the plumb-line cuttle and the adze shark, which hunts (sight 3 by day, 7 at night);
  - very rarely: the figurehead whale.
  - The caulking crab was redrawn with oakum blotches instead of gems, and the adze shark's and sail jelly's descriptions were matched to their art.
- A launch: a diver who stands at a slipway for 2 looks, once a dive each (mem.slipNear and launchedBy), reads one of 16 "name|built for whom" off the board, one not yet launched if any are left (PitLog.boatsLaunched), and launches her at last. They get +0.15 recreation and OS_PitThought_Launched (+3). The first boat ever launched makes the half-built boat in the shed creak and move an inch toward the slip. Tick hook in PitHunt, ErrorOnce 81224284.
- Not tested in the game.

### Round 1021, under sail
Under sail: a standing diver within 2 cells of a sail jelly, with something hunting within 8 cells, is carried off under sail, once a dive each (PitBoatyard.UnderSail and AwayFrom, mem.sailedBy). The diver is moved 6 to 10 cells: of up to 20 sampled standable, empty cells, the one furthest from that hunter. The move uses Position plus Notify_Teleported. There is an "*under sail*" mote and a message. It is the opposite of the garage's tow. ErrorOnce 81224285. The caulking crab moves down the list: caulking a bleeding wound would repeat the hospital's bandage jelly, so it needs another job.

### Round 1022, pitch
Pitch: any creature hunting divers that comes within 1.9 cells of a living tar snail gets stuck in its warm pitch (PitBoatyard.Pitch). It gets the OS_PitTarred hediff (bad) for 1500 ticks, with the time left shown: Moving −0.5. While it has the hediff it cannot be tarred again, so the hediff is the cooldown. The first of a dive gets a message (mem.pitchStuck), and every one a "*stuck in the pitch*" mote. Unlike the garage's oil, which knocks a hunter down for a moment, the pitch slows it for longer. ErrorOnce 81224286.

### Round 1023, a shaving
A shaving, a danger with a catch: a hunting adze shark within 1.5 cells of a diver takes a shaving off them (PitBoatyard.Shaving). One piece of their worn apparel with hit points, chosen at random, loses 20% of its maximum hit points, never below 1, so nothing is destroyed. The shark then stops to watch the shaving drift away, stunned for 120 ticks. It will not shave the same diver again for 2500 ticks (mem.shavedAt). There is a NegativeEvent message naming the piece. ErrorOnce 81224287.

### Round 1024, showing true
Showing true: a diver within 2 cells of a plumb-line cuttle, once a dive each (PitBoatyard.ShowTrue, mem.trueBy), lines their eye up with it. They get OS_PitTrue for 5000 ticks, with the time left shown: ShootingAccuracyPawn +0.02, a steadier aim. There is a "*true*" mote and a message. The plan had the cuttle reveal every hunter, but the weather station's isobar eel (997) already does that, so it shows true for the diver's aim instead. ErrorOnce 81224288.

### Round 1025, the launching party
The launching party: at high water, 11:00, once a dive (PitBoatyard.LaunchParty, mem.launchParty), if two or more awake, standing divers are within 6 cells of a slipway, they hold a launching party there. Together they launch a boat off the board, a fresh one where one is left, and it counts in PitLog.boatsLaunched toward the last launch. One of them breaks a bottle over her bow and names her. Every diver at the slip gets +0.2 recreation and OS_PitThought_LaunchParty (+4); there are "*hooray!*" motes, a "*smash*" at the slip and one message. Divers elsewhere on the layer miss it; unlike the town hall's fete, you have to be at the slip.

### Round 1026, the figurehead whale
The figurehead whale: the first time in a dive a standing diver comes within 6 cells of it, it goes down the slip as if being launched (PitBoatyard.Figurehead, mem.figureheadSeen). Every name board in the shed comes loose. Every diver on the layer catches one and launches her: a fresh boat for the log where one is left, recreation, OS_PitThought_Launched, and they count as having launched one (launchedBy). Every adze shark on the layer lays down its edge and stops hunting (RecoverFromState). There is one message listing every boat, with the log count. ErrorOnce 81224289.

### Round 1027, Caulked behind
Caulked behind: a caulking crab within 1.9 cells of a standing diver, once a dive for each diver (PitBoatyard.Caulk, mem.caulkedBy), follows them a little way and caulks every gap they came through with oakum and tar, tap, tap, tap. The diver gets OS_PitCaulked for 3000 ticks. While it lasts, nothing hunting from further off than 6 cells can start on them (PitBoatyard.SealedBehind, a per-pair skip in PitHunt after the mayor shark's APPROVED stamp). Anything closer still can. There is a mote over the crab and a message. ErrorOnce 81224290.

### Round 1028, An even keel
An even keel: a diver of the colony in any mental break who comes within 2.5 cells of a keel eel, once a dive each (PitBoatyard.EvenKeel, mem.keeledBy), sees it lying dead straight along the floor like a keel before a frame is set on it, and is righted. The break ends (RecoverFromState), and they get OS_PitThought_EvenKeel (+3, two days). There is a mote over the eel and a message. This is the first pit creature that ends a colonist's own break rather than a hunter's. ErrorOnce 81224291.

### Round 1029, The last launch
The last launch, the boatyard's finale: when PitLog.boatsLaunched holds all 16 boats on the board, the next time a standing diver is on the layer (PitBoatyard.LastLaunch) the half-built boat in the shed is found finished in the night, her name board painted with the colony's own name in wet white paint, and she goes down the slip. Every hunt there ends. Every diver there has their recreation filled and is remembered as crew (PitLog.lastLaunchCrew). Every colonist gets OS_PitThought_LastLaunch (+6 on the layer, +3 elsewhere). A letter tells it, and the first diver is given a ship in a bottle. PitLog.boatyardClosed, and PitBoatyard.Closed is a hush at the top of PitHunt after PitGarage.Closed. Building_PitHomeShipInBottle (OS_PitHomeShipInBottle, new art homeshipinbottle(): a green bottle on a wooden stand with the half-built boat inside on a painted sea): every morning at high water (06:00) she rocks on the tide, and everyone awake in her room gets OS_PitThought_HighWater, +3 for the crew of the last launch and +2 for the rest; the inspect string counts mornings and crew. ErrorOnce 81224292. Next, round 1030: the drowned watermill is named and planned in the backlog and in Part 8.

### Round 1030, The drowned watermill, a sack ground
A new stratum, **the drowned watermill** (`PitMill.cs`): a watermill sunk whole on a river that is not there any more. Its wheel still turns slowly in the dark on no water at all. There is a dry millrace, a pair of millstones with a hopper over them (OS_PitFeature_Millstones, new feature art), a sack hoist, worn flagstones white with old meal (OS_PitMillFlagstones, cloned from gravel), and against the wall sixteen sacks brought in to be ground and never collected, each with a name on its tag. By day millstone crabs, sack snails and chaff jellies; at night millrace eels, hopper cuttles, and the sluice shark, which hunts; very rarely the waterwheel whale (all seven new, with art). A diver who stands at the millstones for two looks, once a dive each (mem.stonesNear, groundBy), reads one of the 16 Sacks the colony has not ground yet (PitLog.sacksGround), and grinds it at last: recreation and OS_PitThought_Ground (+3). The first sack the colony ever grinds, the dry wheel outside turns over once with a sound like water. Tick hook in PitHunt, ErrorOnce 81224293; a PitBiome "Mill" at depth 9, the whale as its rare, GenStepDef and MapGeneratorDef OS_CesspitLayer9_Mill.

### Round 1031, In the chaff
In the chaff: anything hunting that comes within 2 cells of a chaff jelly, once a dive for each hunter (PitMill.Chaff, mem.chaffUntil), bursts it. The jelly comes apart like chaff thrown up off a winnowing floor, the hunter loses whoever it was after (RecoverFromState), and for 1500 ticks it cannot start on anyone again (PitMill.InTheChaff, a per-hunter skip in PitHunt after the caulking crab's seal). There is a mote over the jelly each time, and the first of a dive gets a message (mem.chaffShown). ErrorOnce 81224294.

### Round 1032, With the race
With the race: a millrace eel within 1.9 cells of a standing diver, once a dive for each diver (PitMill.Race, mem.racedBy), turns and runs down the dry millrace beside them as if the water were still in it, and the diver goes with it, carried along like a leaf in the race. They get OS_PitInTheRace for 2500 ticks (Moving +0.35). Not a jump, like the boatyard's sail jelly, but a pace kept up. There is a mote over the eel and a message. ErrorOnce 81224295.

### Round 1033, The crab turns the stone
The crab turns the stone: a diver who has ground their sack this dive and is still at the millstones, with a millstone crab within 1.9 cells, once a dive each (PitMill.CrabTurns, mem.crabTurned), finds the crab has got its claws under the runner stone's edge and is turning it, round and round. So they fetch a second sack from the wall and grind it too: it counts toward the colony's sixteen like the first (PitLog.sacksGround), with recreation, OS_PitThought_Ground and the usual message with a lead-in. The obvious grinding ideas were taken (the chemist's pestle cuttle blunts teeth and its cough-drop snail clears a bad memory), so the crab only helps with the work. No new ErrorOnce.

### Round 1034, A trickle
A trickle: a hopper cuttle within 1.9 cells of a standing diver, once a dive for each diver (PitMill.Trickle, mem.trickledBy), hangs over them the way it hangs over the millstones and lets a little warm meal trickle out of it, steady as a hopper feeding a stone. They get OS_PitTrickleFed for 6000 ticks: hunger falls at 0.4 of the usual rate (hungerRateFactor, the first hediff in the mod to use it). There is a mote over the cuttle and a message. ErrorOnce 81224296.

### Round 1035, The sluice
The sluice, a danger with a catch: a hunting sluice shark, every 2500 ticks each (PitMill.Sluice, mem.sluicedAt), opens its mouth like a sluice gate on a standing diver it can see between 3 and 7 cells off, and the diver is dragged in like water through a sluice, to a free cell about 2 cells from it (a teleport). The catch: a diver who is in the race from a millrace eel (OS_PitInTheRace, round 1032) swims against it and stays put, with a neutral message saying so. Otherwise a mote and a small-threat message that names the way out. ErrorOnce 81224297.

### Round 1036, The miller's dinner hour
The miller's dinner hour: at one o'clock, once a dive (PitMill.Dinner, mem.millDinner), if any awake diver is within 6 cells of the millstones, the stones stop, and every diver there sits down on the sacks to bread and cheese and an onion left out in a cloth. Each gets food +0.3 of max, rest +0.1 and OS_PitThought_MillDinner (+3). One diver is enough, unlike the boatyard's launching party. For the hour, the sluice is shut: every sluice shark on the layer counts as having just opened (mem.sluicedAt), so none can pull anyone in until its 2500 ticks have gone round. Motes and one message. No new ErrorOnce.

### Round 1037, The waterwheel whale
The waterwheel whale: the first time in a dive a standing diver comes within 6 cells of it (PitMill.Wheel, mem.wheelSeen), it rolls over and over past the dry wheel, and the wheel catches from it and turns as if the river were back, and the whole mill runs. Every diver on the layer tips a sack into the hopper and grinds it: a fresh sack for the log where one is left (PitLog.sacksGround), recreation, OS_PitThought_Ground, and they count as having ground one this dive (groundBy, so the millstone crab can still turn the stone for a second). Every sluice shark on the layer shuts its mouth and stops hunting (RecoverFromState). One message listing every sack, with the log count. ErrorOnce 81224298.

### Round 1038, Collected after all
Collected after all: by day, a diver who comes within 1.9 cells of a sack snail, once a dive each (PitMill.Tagged, mem.taggedBy), bends to lift what they take for a sack and finds a snail with an old paper tag stuck fast to its shell, and COLLECTED written across it in the miller's hand. It is one of the sacks the colony has not ground yet, fetched home after all long ago, and it counts for the log like a sack ground (PitLog.sacksGround). The diver gets OS_PitThought_Collected (+2), with a mote and a message; if every sack is in the log already, the message says the colony knew that one. This gives the last watermill creature its job. No new ErrorOnce.

### Round 1039, The last sack
The last sack, the watermill's finale: when PitLog.sacksGround holds all 16 sacks, the next time a standing diver is on the layer (PitMill.LastSack) the last sack, brought in on the night the water came, has been ground in the night by nobody, there is a loaf on the bed stone too hot to hold, and the wheel turns once more and stops. Every hunt there ends. Every diver there has their food and recreation filled and is remembered (PitLog.millCrew). Every colonist gets OS_PitThought_LastSack (+6 on the layer, +3 elsewhere). A letter tells it, and the first diver is given a corn dolly. PitLog.millClosed, and PitMill.Closed is a hush at the top of PitHunt after PitBoatyard.Closed. Building_PitHomeCornDolly (OS_PitHomeCornDolly, new art homecorndolly(): a plaited straw spiral with a hanging loop, a red bow and a fan of ears): every day at one o'clock, the miller's dinner hour, it rustles, and everyone awake in its room gets OS_PitThought_HarvestHome, +3 for the mill's crew and +2 for the rest; the inspect string counts days and crew. ErrorOnce 81224299. Next, round 1040: the drowned pottery is named and planned in the backlog and in Part 8.

### Round 1040, The drowned pottery, a pot fired
A new stratum, **the drowned pottery** (`PitPottery.cs`): a country pottery sunk whole. Its great bottle kiln is cold, the door bricked up for a firing that never came (OS_PitFeature_BottleKiln, new feature art: the brick bottle with iron hoops, the bricked-up door, a sooty spy-hole and a shelf of greenware). There are kick wheels with a pot on each, drying racks, a slip tank, a brick floor slippery with slip (OS_PitPotteryBrick, cloned from gravel), and on the shelves sixteen pots made to order and never fired, each with a name scratched into its foot. By day clay crabs, glaze snails and slip jellies; at night throwing eels, sagger cuttles, and the kiln shark, which hunts; very rarely the bottle-kiln whale (all seven new, with art; two descriptions fixed to match it). A diver who stands at the kiln for two looks, once a dive each (mem.kilnNear, firedBy), reads one of the 16 Pots the colony has not fired yet (PitLog.potsFired), and fires it at last: recreation and OS_PitThought_Fired (+3). The first pot the colony ever fires, a ring of smoke comes out of the top of the cold kiln. Tick hook in PitHunt, ErrorOnce 81224300; a PitBiome "Pottery" at depth 9, the whale as its rare, GenStepDef and MapGeneratorDef OS_CesspitLayer9_Pottery.

### Round 1041, Glazed
Glazed: by day, a diver who comes within 1.5 cells of a glaze snail, once a dive each (PitPottery.Glaze, mem.glazedBy), walks through the hard shining trail it leaves and comes out glazed all over, thin as an eggshell, like a pot out of the kiln. They get OS_PitGlazed for 30000 ticks (half a day): ComfyTemperatureMin -12 and ComfyTemperatureMax +12, so the heat and the cold do not get in. It is the first temperature-comfort hediff in the mod, and it lasts long enough to come home with. A mote over the diver and a message. ErrorOnce 81224301.

### Round 1042, A handprint
A handprint: by day, a diver who comes within 1.9 cells of a clay crab, once ever for each colonist (by name, PitLog.handprints), is led by it to a slab of soft clay on the wedging bench. The crab presses itself in at the corner, the way it presses itself into everything, and the diver presses their hand in beside it, and the slab goes up on the shelf with the pots to be fired with them. They get OS_PitThought_Handprint (+2), and the message counts the handprints on the shelf. The handprints are kept for the finale: whoever has one counts as the pottery's own, as the boatyard's crew did. It is not a decoy print, which the studio's negative already is. No new ErrorOnce.

### Round 1043, Caked
Caked: any wild creature (not a slip jelly) that comes within 2 cells of a slip jelly (PitPottery.Cake) comes out with a thin film of slip that dries and cakes and cracks, worst of all over its eyes. It gets OS_PitSlipCaked for 2500 ticks (Sight -0.3), and not again until that wears off. While it lasts it sees divers only half as far (PitPottery.Caked, a seen multiplier in PitHunt after the garage's goggles). This is the hunter's own eyes, not a hiding place for the diver like the goggles or the sea-fret. A mote on each creature caked, and a message for the first kiln shark of a dive (mem.slipCaked). ErrorOnce 81224302.

### Round 1044, Centred
Centred: a throwing eel within 1.9 cells of a standing diver, once a dive each (PitPottery.Centre, mem.centredBy), coils round and round them the way it coils on the kick wheels, and the diver turns with it until they are true and still in the middle of the turning, the way a potter centres clay. They get OS_PitCentred for 30000 ticks (half a day): WorkSpeedGlobal +0.15, the first work-speed hediff in the mod, long enough to come home with. A mote over the eel and a message. ErrorOnce 81224303.

### Round 1045, In the sagger
In the sagger: a sagger cuttle within 1.9 cells of a standing diver, once a dive each (PitPottery.Sagger, mem.saggeredBy), closes its fireclay mantle round them the way a sagger closes round a pot in the kiln to keep the flames off it. They get OS_PitInSagger for 6000 ticks (ArmorRating_Heat +0.5). It is the catch for the kiln shark's heat, next round. A mote over the cuttle and a message. ErrorOnce 81224304.

### Round 1046, The kiln's breath
The kiln's breath, a danger with a catch: a hunting kiln shark, every 1200 ticks each (PitPottery.Heat, mem.heatAt), opens up like a kiln door, and every standing diver within 3 cells of it takes a 3-point burn, all at once, the way the heat comes out at you when the door is opened at the end of a firing. The catch: a diver in a sagger cuttle's mantle (OS_PitInSagger, round 1045) is skipped and gets a "safe in the sagger" mote. Unlike the launderette's press ray, which burns the one diver it catches, this is all round the shark like an oven. A mote over the shark each time, and a small-threat message for the first of a dive naming who was scorched and the way out (mem.heatShown). ErrorOnce 81224305.

### Round 1047, Sitting up with the kiln
Sitting up with the kiln: at ten o'clock at night, once a dive (PitPottery.NightFiring, mem.nightFiring), if any awake diver is within 6 cells of a bottle kiln, the kiln lights itself for a firing and they sit up with it as the potters did, feeding it and watching the colours in the spy-hole. One more pot is fired for the log (PitLog.potsFired). Every diver there gets recreation +0.2, rest +0.15 and OS_PitThought_NightFiring (+4). Every kiln shark on the layer comes and lies along the warm bricks like a cat by a stove and stops hunting (RecoverFromState). One diver is enough. Motes and one message. ErrorOnce 81224306.

### Round 1048, The bottle-kiln whale
The bottle-kiln whale: the first time in a dive a standing diver comes within 6 cells of it (PitPottery.KilnWhale, mem.whaleKilnSeen), it glows from inside like a kiln at full fire as it passes, and every pot on the shelves glows with it. Every diver on the layer takes one down and finds it fired: a fresh pot for the log where one is left (PitLog.potsFired), recreation, OS_PitThought_Fired, and they count as having fired one this dive (firedBy). Every kiln shark on the layer cools and stops hunting (RecoverFromState). One message listing every pot, with the log count. ErrorOnce 81224307.

### Round 1049, The last firing
The last firing, the pottery's finale: when PitLog.potsFired holds all 16 pots, the next time a standing diver is on the layer (PitPottery.LastFiring) the last pot, thrown on the night the water came and still soft on its turning wheel, has been fired in the night by nobody. It is a brown salt-glazed jug with the handprints off the shelf (PitLog.handprints, round 1042) pressed round its belly, and a crab's print among them. Every hunt there ends, every diver there has their recreation filled, and every colonist gets OS_PitThought_LastFiring (+6 on the layer, +3 elsewhere). A letter tells it, the kiln lets out one last ring of smoke, and the first diver is given the jug. PitLog.potteryClosed, and PitPottery.Closed is a hush at the top of PitHunt after PitMill.Closed. Building_PitHomeHandprintJug (OS_PitHomeHandprintJug, new art homehandprintjug(): a round brown jug with a handle, pale handprints and a salt-glaze speckle): every morning at seven it is warm as if just out of the kiln, and everyone awake in its room gets OS_PitThought_WarmJug, +3 for those whose handprint is on it and +2 for the rest; the inspect string counts mornings and handprints. ErrorOnce 81224308. Next, round 1050: the drowned smithy is named and planned in the backlog and in Part 8.

### Round 1050, The drowned smithy, a job done
A new stratum, **the drowned smithy** (`PitSmithy.cs`): a village smithy sunk whole. The forge's fire is out and the bellows hang slack; an anvil stands on its elm block (OS_PitFeature_Anvil, new feature art: the anvil with its horn and bright face, a hammer across the block, and a bunch of chalked slates on a post), with a quenching trough, tongs and hammers on the wall, a horseshoe over the door, cobbles black with scale (OS_PitSmithyCobbles, cloned from gravel), and on a nail by the forge sixteen jobs chalked on slates, each with a name, never done. By day anvil crabs, bellows jellies and horseshoe snails; at night tongs eels, quench cuttles, and the farrier shark, which hunts; very rarely the shire whale (all seven new, with art; two descriptions fixed to match it). A diver who stands at the anvil for two looks, once a dive each (mem.anvilNear, smithedBy), takes one of the 16 Slates the colony has not done yet (PitLog.slatesDone) and does the job at last: recreation and OS_PitThought_Smithed (+3). The first job the colony ever does, the anvil rings on by itself after the last stroke. Tick hook in PitHunt, ErrorOnce 81224309; a PitBiome "Smithy" at depth 9, the whale as its rare, GenStepDef and MapGeneratorDef OS_CesspitLayer9_Smithy.

### Round 1051, Luck
Luck: by day, a diver who comes within 1.9 cells of a horseshoe snail, once a dive each (PitSmithy.Luck, mem.luckyBy), finds it climbing the smithy door the right way up, the way a horseshoe is hung so the luck does not run out, and touches it for luck. They get OS_PitLucky for 20000 ticks. The first time anything would start hunting them, on any layer of the cesspit, it does not: PitSmithy.Lucky, a per-pair skip in PitHunt after the chaff, removes the hediff, throws a "lucky" mote and says the luck held when it mattered. Unlike the ballroom's mask, which works once on each hunter, this is one escape, carried. ErrorOnce 81224310.

### Round 1052, The ring
The ring: by day, a diver who comes within 1.9 cells of an anvil crab, once a dive each (PitSmithy.Ring, mem.rungBy), taps it and it rings, and things answer. Every anvil on the layer rings back with a "ting" mote, so the diver can hear where the work is, and every farrier shark alive on the layer answers with a "clang" from wherever it is lying up, so they can hear where the danger is. The message looks at the nearest anvil they have not yet worked at, or else at the nearest farrier shark. It only tells; it moves nothing. ErrorOnce 81224311.

### Round 1053, The bellows
The bellows: when a diver does a job at an anvil in the drowned smithy and a bellows jelly is within 5 cells of that anvil (PitSmithy.Bellows, called from Smith), it breathes on the cold forge and the coal in its heart lights it. The forge draws up white-hot for the first time since the water came. The diver gets OS_PitThought_Bellows (+4, two days) and an inspiration: Inspired_Creativity if it can start, otherwise any inspiration that can. ErrorOnce 81224312.

### Round 1054, The tongs
The tongs: by night, a tongs eel takes hold of a hunting farrier shark that comes within 2.5 cells of it while a colonist is within 8 cells of the shark, the way the smith's tongs take hold of a shoe out of the fire, and holds it: a 360-tick stun (PitSmithy.Tongs). Each shark can be held only once every 3000 ticks (mem.tongsAt). The first hold of a dive gets a message (mem.tongsShown); the rest show only a "clamp" mote. PitSmithy now has the Hunting() helper. ErrorOnce 81224313.

### Round 1055, The quench
The quench: by night, a diver who comes within 1.9 cells of a quench cuttle, once a dive each (PitSmithy.Quench, mem.quenchedBy), is quenched like hot iron in the trough. Any scald (OS_PitScald) and heatstroke goes, and they get OS_PitQuenched for 6000 ticks. Farrier sharks hunt by the heat of a thing, so while a diver is quenched those sharks see them at 0.4 (PitSmithy.Quenched, a seen multiplier in PitHunt after the slip jelly's; it affects farrier sharks only). Next round's farrier shark danger should spare quenched divers. ErrorOnce 81224314.

### Round 1056, Shod
Shod, the farrier shark's danger: by night, a hunting farrier shark that is not stunned and gets within 1.5 cells of a diver brings its bite down like a farrier's hammer on a nail and shoes them (PitSmithy.Shoe). Each shark can do this once every 2500 ticks (mem.shoeAt). The diver gets OS_PitHotShod for 3000 ticks (Moving -0.25), and while it is on they clank, so every farrier shark sees them at 1.6 (PitSmithy.Shod, a seen multiplier in PitHunt after Quenched; it affects farrier sharks only). A diver quenched by a quench cuttle is spared: cold iron will not take a shoe. The first shoeing of a dive gets a message (mem.shoeShown). ErrorOnce 81224315. (OS_PitShod was already the bowling alley's shoes, so this one is OS_PitHotShod.)

### Round 1057, Half-day closing
Half-day closing: at twelve o'clock, once a dive (PitSmithy.HalfDay, mem.halfDay), with any colonist on the layer, the drowned smithy shuts for the afternoon the way village shops shut one afternoon a week. Every hot shoe comes off: OS_PitHotShod is removed from every colonist on the layer. Every diver within 6 cells of an anvil sits out on the bench by the door and gets +0.25 recreation and OS_PitThought_HalfDay (+3, one day). A "CLOSED" mote appears on the anvil. ErrorOnce 81224316.

### Round 1058, The shire whale
The shire whale: the first time in a dive a standing diver comes within 6 cells of it (PitSmithy.Shire, mem.shireSeen), it stands in the drowned smithy like a great shire horse waiting to be shod, and every colonist on the layer takes a slate down and does a job. Each adds a slate to slatesDone, goes into smithedBy, and gets SmithJoy and OS_PitThought_Smithed. Every hot shoe comes off (OS_PitHotShod), and every farrier shark on the layer leaves off hunting and shoes the whale instead. One message. ErrorOnce 81224317.

### Round 1059, The last job
The last job, the smithy's finale: when PitLog.slatesDone holds all 16 slates, the next time a standing diver is on the layer (PitSmithy.LastJob), the last slate, chalked up on the night the water came with no name on it, has been done in the night by nobody: a new black horseshoe lies on the anvil, still warm, with the colony's name punched round it between the nail holes. Every hunt there ends. Every diver there has their recreation filled and is remembered (PitLog.smithyCrew). Every colonist gets OS_PitThought_LastSlate (+6 on the layer, +3 elsewhere; OS_PitThought_LastJob was already the garage's). A letter tells it, the anvil rings one last long note, and the first diver is given the horseshoe. PitLog.smithyClosed, and PitSmithy.Closed is a hush at the top of PitHunt after PitPottery.Closed. Building_PitHomeHorseshoe (OS_PitHomeHorseshoe, new art homehorseshoe(): a black iron shoe hung open end up on a nail, with a bright worn edge, nail holes and a red ribbon): every morning at six, the hour the smithy opened, it catches the light, and everyone awake in its room gets OS_PitThought_Horseshoe, +3 for the smithy's crew and +2 for the rest; the inspect string counts mornings and crew. ErrorOnce 81224318. Next, round 1060: a new stratum, the drowned brewery, is named and planned in the backlog and in Part 8 (the Library key was already taken by an older stratum).

### Round 1060, The drowned brewery, a cask tapped
A new stratum, **the drowned brewery** (`PitBrewery.cs`): a country brewery sunk whole. The copper is cold, the mash tun still full, the cooling trays empty, there is a dray in the yard with no horse, and the flagstones are sticky with spilt wort (OS_PitBreweryFlags, cloned from gravel). Down in the cellar sixteen casks lie on their stillages, laid down for an occasion and never tapped, each chalked on its head with whose it was and what it was for (OS_PitFeature_Cask, new feature art: an oak cask on a timber stillage, three hoops, a brass tap, chalk on the head, a bung on top and a stack of pewter tankards). By day cask crabs, froth jellies and malt snails; at night bung eels, copper cuttles, and the drayman shark, which hunts; very rarely the vat whale (all seven new, with art; four descriptions fixed to match it). A diver who stands at a cask for two looks, once a dive each (mem.caskNear, tappedBy), reads one of the 16 Casks the colony has not tapped yet (PitLog.casksTapped), taps it at last and drinks to it: recreation and OS_PitThought_Tapped (+3). The first cask the colony ever taps, the smell of malt comes up through the whole brewery and the cold copper ticks as if warming for a brew. Tick hook in PitHunt, ErrorOnce 81224319; a PitBiome "Brewery" at depth 9, the whale as its rare, GenStepDef and MapGeneratorDef OS_CesspitLayer9_Brewery.

### Round 1061, Rolled up
Rolled up: by day, a diver who comes within 1.9 cells of a cask crab, once a dive each (PitBrewery.Roll, mem.rolledBy), has a little firkin rolled up to their feet, the way the crab rolls itself along the cellar floor. It was never broached, its bung is still tight, and the beer in it is sound, so they bring it up: 3 vanilla Beer into their inventory, or at their feet if it will not take them. A mote over the crab and a message. It is the first time the cesspit hands out a drink. ErrorOnce 81224320.

### Round 1062, A good head
A good head: by day, a diver who comes within 1.9 cells of a froth jelly, once a dive each (PitBrewery.Froth, mem.frothedBy), watches it rise slowly through the water like the head on a pint drawn properly, and their spirits rise with it. They get OS_PitGoodCheer for 20000 ticks: MentalBreakThreshold -0.06, so it takes more to break them. It lasts long enough to come home with. A mote over the jelly and a message. ErrorOnce 81224321.

### Round 1063, Malt
Malt: by day, a diver who comes within 1.9 cells of a malt snail, once a dive each (PitBrewery.Malt, mem.maltedBy), breaks off a little of the sweet brown crust it leaves on the malting floor and eats it like toffee, the way the brewery children used to. They get food +0.2, recreation +0.1 and OS_PitThought_Malt (+2, one day). A mote over the snail and a message. Clearing a bad memory, softening grief and a shared social memory were already taken (the chemist's cough-drop snail, the lost property, the bakery's cake), so the sweetening here is a plain treat. No new ErrorOnce.

### Round 1064, Bunged
Bunged: by night, a diver who needs air and comes within 1.9 cells of a bung eel, once a dive each (PitBrewery.Bung, mem.bungedBy), has it pull its head out of a cask with a pop and nose round their diving gear, stopping up every little leak, tight as a cask. They get OS_PitBunged for 8000 ticks. It carries a PitGear modExtension with air +3000, which CesspitBody.Gear already reads off hediffs, so their air lasts longer while it holds; when it works loose, the extra goes. It is the first hediff to carry PitGear air. Stopping bleeding was already the hospital's bandage jelly. ErrorOnce 81224322.

### Round 1065, On the boil
On the boil: by night, a diver who comes within 1.9 cells of a copper cuttle, once a dive each (PitBrewery.Boil, mem.copperedBy), is wrapped in its warmth, warm as the copper on brewing day. Any of the pit's own chill (OS_PitChill) goes, and they get OS_PitOnTheBoil for 10000 ticks, which carries a PitGear modExtension with warm +12 (read by CesspitBody, like the bung eel's air), so the cold of deeper layers does not bite until it fades. The hot springs and the fire station take away cold already caught; this keeps it off ahead. ErrorOnce 81224323.

### Round 1066, Hauled off
Hauled off, the drayman shark's danger: by night, a hunting, unstunned drayman shark within 1.5 cells of a diver, each shark once every 3000 ticks (PitBrewery.Haul, mem.haulAt), takes hold of them the way a drayman takes a barrel and hauls them off across the yard. The diver is moved 7 cells further from the nearest other colonist (any way at all if they are alone), and the shark comes with them, alongside. The catch: a drayman only lifts the empties, so a diver who has tapped a cask this dive (mem.tappedBy) is a full cask, too heavy to shift, and gets a "full cask" mote instead. Each haul gets a small-threat message. PitBrewery now has Hunting(). ErrorOnce 81224324.

### Round 1067, The beanfeast
The beanfeast: at seven in the evening, once a dive (PitBrewery.Beanfeast, mem.beanfeast), if any awake diver is within 6 cells of a cask, it is the brewery's beanfeast, the works supper the brewer stood his men once a year: trestles in the yard, a white cloth, a ham, and a cask on the end of every table. One more cask is tapped for the log (PitLog.casksTapped) and drunk to. Every diver there gets food +0.3, recreation +0.3 and OS_PitThought_Beanfeast (+4, two days), and every drayman shark on the layer has the evening off (RecoverFromState). One diver is enough. Motes and one message. It is called a beanfeast because OS_PitThought_HarvestHome is already the mill's. ErrorOnce 81224325.

### Round 1068, The vat whale
The vat whale: the first time in a dive a standing diver comes within 6 cells of it (PitBrewery.VatWhale, mem.vatSeen), it comes through the vat house vast and round as the great vat, and every cask in the cellar answers it, every tap running at once. Every colonist on the layer taps a cask and drinks: each adds a cask to casksTapped and goes into tappedBy (so the drayman shark cannot lift them for the rest of the dive), with TapJoy and OS_PitThought_Tapped. Every drayman shark on the layer stands and stares after it and stops hunting (RecoverFromState). One message listing who drank to whom, with the log count. ErrorOnce 81224326.

### Round 1069, The last cask
The last cask, the brewery's finale: when PitLog.casksTapped holds all 16 casks, the next time a standing diver is on the layer (PitBrewery.LastCask), the last cask, chalked only with the date of the morning the water came, has been tapped in the night by nobody, and on its head stands a pewter tankard, full and with a good head on it, with the colony's name engraved round it. Every hunt there ends. Every diver there has their recreation filled and is remembered (PitLog.breweryCrew). Every colonist gets OS_PitThought_LastCask (+6 on the layer, +3 elsewhere). A letter tells it, the cold copper ticks one last time, and the first diver is given the tankard. PitLog.breweryClosed, and PitBrewery.Closed is a hush at the top of PitHunt after PitSmithy.Closed. Building_PitHomeTankard (OS_PitHomeTankard, new art hometankard(): a pewter pint pot with a curled handle, bands, a little engraving and a head of froth brimming over): every evening at seven, the hour of the beanfeast, everyone awake in its room raises a toast and gets OS_PitThought_Toast, +3 for the brewery's crew and +2 for the rest; the inspect string counts evenings and crew. ErrorOnce 81224327. Next, round 1070: a new stratum, the drowned dairy, is named and planned in the backlog and in Part 8.

### Round 1070, The drowned dairy, a cheese unwrapped
A new stratum, **the drowned dairy** (`PitDairy.cs`): a farm dairy sunk whole. Cool slate shelves hold the milk pans still, with the churns and the butter-worker, the separator with its handle, the pails on their hooks, and a floor of white glazed tiles gone grey (OS_PitDairyTiles, cloned from gravel). In the cheese room by the press, sixteen cheeses are pressed and wrapped in cloth for somebody and never fetched, each with a name on a paper label (OS_PitFeature_CheesePress, new feature art: oak posts and a crossbeam, an iron screw with its bar, a cheese in its cloth under the follower board, whey running off the spout, and a stack of wrapped cheeses with labels). By day churn crabs, cream jellies and curd snails; at night whey eels, butter cuttles, and the milkmaid shark, which hunts; very rarely the herd whale (all seven new, with art; the whale's description fixed to match it). A diver who stands at the press for two looks, once a dive each (mem.cheesePressNear, unwrappedBy), reads the label on one of the 16 Cheeses the colony has not unwrapped yet (PitLog.cheesesUnwrapped) and unwraps it at last, ripe to the rind: recreation and OS_PitThought_Unwrapped (+3). The first cheese the colony ever unwraps, every pan of milk on the slate shelves turns to cream at once. Tick hook in PitHunt, ErrorOnce 81224328; a PitBiome "Dairy" at depth 9, the whale as its rare, GenStepDef and MapGeneratorDef OS_CesspitLayer9_Dairy. (pressNear was already the printworks' memory field, so this one is cheesePressNear.)

### Round 1071, The butter comes
The butter comes: by day, a diver who comes within 1.9 cells of a churn crab, once a dive each (PitDairy.Churn, mem.churnedBy), takes a turn at the old churn beside it, round and round in time with the crab, the way the dairymaid did of a morning, until the butter comes with the slap and thud she used to listen for. They get 1500 Cooking experience (the knack of knowing when a thing is done) and OS_PitThought_ButterCame (+2, one day). A mote over the crab and a message. ErrorOnce 81224329.

### Round 1072, The cream of the crop
The cream of the crop: by day, a diver who comes within 1.9 cells of a cream jelly, once a dive each (PitDairy.Cream, mem.creamedBy), watches it rise slowly to the top of the water, the way cream rises in a pan of milk left overnight, and comes up the same. They get OS_PitCreamOfTheCrop for 30000 ticks (half a day): SocialImpact +0.2, the first social-impact hediff in the mod, so people listen to them and are won over. It lasts long enough to bring home and use there, for recruiting, trading or a word in someone's ear. A mote over the jelly and a message. ErrorOnce 81224330.

### Round 1073, set firm
- By day a diver who comes within 1.9 cells of a curd snail, once a dive each, watches the milk set behind it and comes up set firm
- OS_PitSetFirm lasts 20000 ticks and gives PainShockThreshold +0.2, a stat no other cesspit effect has used
- New memory list curdedBy, saved as osCurdedBy; ErrorOnce 81224331

### Round 1074, it slips away
- At night a diver who comes within 1.9 cells of a whey eel, once a dive each, tries to catch it and it slips away down the drain
- It takes any drunkenness (AlcoholHigh) and hangover with it, a nod to the brewery's beer, and gives rest +0.2 and OS_PitThought_SlippedAway (+3)
- The dairy now has a night branch in its tick; new memory list wheyedBy, saved as osWheyedBy; ErrorOnce 81224332

### Round 1075, smooth as butter
- At night a diver with a grudge who comes within 1.9 cells of a butter cuttle, once a dive each, has their worst grudge smoothed over
- The grudge is the social memory that lowers their opinion of someone most; it is removed and they get OS_PitThought_SmoothAsButter (+2)
- Divers with no grudge are passed by and can come back; new memory list butteredBy, saved as osButteredBy; ErrorOnce 81224333

### Round 1076, milked dry
- The dairy's danger: a hunting, unstunned milkmaid shark milks the nearest diver within 2.5 cells dry, rest -0.3 and OS_PitMilkedDry (moving and manipulation -0.1, 4000 ticks)
- Each shark then leaves divers be for 3000 ticks (milkedAt, saved as osMilkedAt); runs day and night
- The counter: a diver set firm by a curd snail (round 1073) is spared, since set curd will not come through the cloth; ErrorOnce 81224334

### Round 1077, the milking hour
- At five in the morning, once a dive, every awake diver within 6 cells of the cheese press gets a cup of milk warm from the pail: food +0.25, rest +0.15, milked dry removed, OS_PitThought_MilkingHour (+4)
- One more cheese is unwrapped for the colony's log, and every milkmaid shark on the layer stops hunting and goes off to the milking
- New memory flag milkingDone, saved as osMilkingDone; ErrorOnce 81224335

### Round 1078, the herd whale
- The herd whale: the first time in a dive a standing diver comes within 6 cells of it, the herd comes in and every colonist on the layer unwraps a cheese for the colony's log
- Each gets UnwrapJoy recreation and OS_PitThought_Unwrapped and is marked done with the press for this dive; every milkmaid shark stops hunting
- New memory flag herdSeen, saved as osHerdSeen; ErrorOnce 81224336

### Round 1079, the last cheese
- The dairy's finale: when all 16 cheeses are unwrapped, the cheese still in the press is found out and labelled with the colony's name under a glass dome; hunters recover, divers' joy filled, OS_PitThought_LastCheese for every colonist, a letter
- The cheese dome comes home (OS_PitHomeCheeseDome, Building_PitHomeCheeseDome): every day at one, whoever is awake in its room gets OS_PitThought_CheeseDome, more for the dairy's crew; new art PitHomeCheeseDome
- PitLog.dairyClosed and dairyCrew; PitDairy.Closed hushes the dairy in PitHunt; ErrorOnce 81224337; the next stratum is planned: the drowned ropewalk at 1080

### Round 1080, a coil laid out
- A new stratum, the drowned ropewalk (PitRopewalk.cs): a diver at the rope pegs lays out one of sixteen coils made to order and never collected, for the colony's log (coilsLaidOut), with joy and OS_PitThought_LaidOut (+3)
- Seven new creatures with art: hemp crab, twine jelly and oakum snail by day; hawser eel, knot cuttle and the ropemaker shark (hunter) by night; the rare bell whale
- New floor OS_PitRopewalkBoards, feature OS_PitFeature_RopeCoil (three art variants), map generator OS_CesspitLayer9_Ropewalk; tick hook ErrorOnce 81224338

### Round 1081, spinning a yarn
- By day a diver who comes within 1.9 cells of a hemp crab, once a dive each, walks backwards beside it like a spinner and spins a yarn: 1000 Social experience and OS_PitThought_SpunAYarn (+2)
- Every other awake colonist within 8 cells hears the yarn: a little recreation and OS_PitThought_HeardAYarn (+2)
- New memory list spunBy, saved as osSpunBy; the ropewalk's tick now has a day branch; ErrorOnce 81224339

### Round 1082, bundled
- By day a diver who comes within 1.9 cells of a twine jelly, once a dive each, has everything they carry bound up in neat bundles
- OS_PitBundled lasts 30000 ticks and gives CarryingCapacity +40, a stat no other cesspit effect has used, long enough to haul a full load at home
- New memory list boundBy, saved as osBoundBy; ErrorOnce 81224340

### Round 1083, sealed tight
- By day a diver carrying anything that rots who comes within 1.9 cells of an oakum snail, once a dive each, has their pack stopped up with oakum
- Every rottable thing in their inventory or hands has its rot set back to nothing, and OS_PitThought_SealedTight (+1); divers with nothing to seal are passed by
- New memory list sealedBy, saved as osSealedBy; ErrorOnce 81224341

### Round 1084, hauled in
- At night a hawser eel within 2.5 cells of a downed colonist, once a dive for each diver, hauls them hand over hand to the side of the nearest colonist still standing
- The one hauled in gets OS_PitThought_HauledIn (+2); with nobody standing there is no haul
- New memory list hauledInBy, saved as osHauledInBy; the ropewalk's tick now has a night branch; ErrorOnce 81224342

### Round 1085, a knot to remember by
- At night a diver who comes within 1.9 cells of a knot cuttle, once a dive each, ties its knot in the corner of their handkerchief
- OS_PitKnotToRemember lasts 30000 ticks and gives GlobalLearningFactor +0.3, a stat no other cesspit effect has used; the knot named is one of eight
- New memory list knottedBy, saved as osKnottedBy; ErrorOnce 81224343

### Round 1086, wound up
- The ropewalk's danger: a hunting, unstunned ropemaker shark winds the nearest diver within 2.5 cells up in yarn, OS_PitWoundUp (moving and manipulation -0.3, 1500 ticks)
- Each shark then leaves divers be for 3000 ticks (woundUpAt, saved as osWoundUpAt); runs day and night
- The counter: a diver with a knot to remember by (the knot cuttle, round 1085) slips straight out; ErrorOnce 81224344

### Round 1087, knocking-off time
- At six in the evening, once a dive, every awake diver within 6 cells of the rope pegs downs tools: rest +0.15, recreation +0.2, wound up removed, OS_PitThought_KnockingOff (+3)
- One more coil is laid out for the colony's log, and every ropemaker shark on the layer stops hunting and goes home with the spinners
- New memory flag knockedOff, saved as osKnockedOff; ErrorOnce 81224345

### Round 1088, the bell whale
- The bell whale: the first time in a dive a standing diver comes within 6 cells of it, a bell rings far above and every colonist on the layer lays out a coil for the colony's log
- Each gets LayJoy recreation and OS_PitThought_LaidOut and is marked done with the pegs for this dive; every ropemaker shark stops hunting
- New memory flag bellSeen, saved as osBellSeen; ErrorOnce 81224346

### Round 1089, the last coil
- The ropewalk's finale: when all 16 coils are laid out, the rope half laid on the night the water came is found finished with the colony's name on its tag and the gate bell on its end; hunters recover, divers' joy filled, OS_PitThought_LastCoil for every colonist, a letter
- The gate bell comes home (OS_PitHomeGateBell, Building_PitHomeGateBell): every day at six it rings for knocking-off time, and whoever is awake in its room gets OS_PitThought_GateBell, more for the ropewalk's crew; new art PitHomeGateBell
- PitLog.ropewalkClosed and ropewalkCrew; PitRopewalk.Closed hushes the ropewalk in PitHunt; ErrorOnce 81224347; the next stratum is planned: the drowned apiary at 1090

### Round 1090, a jar opened
- A new stratum, the drowned apiary (PitApiary.cs): a diver at the skeps opens one of sixteen jars of honey put by and never fetched, for the colony's log (jarsOpened), with joy and OS_PitThought_JarOpened (+3)
- Seven new creatures with art: comb crab, smoke jelly and propolis snail by day; drone eel, swarm cuttle and the queen shark (hunter) by night; the rare hive whale
- New floor OS_PitApiaryPaths, feature OS_PitFeature_Skep (three art variants), map generator OS_CesspitLayer9_Apiary; tick hook ErrorOnce 81224348

### Round 1091, busy as a bee
- By day a diver who comes within 1.9 cells of a comb crab, once a dive each, watches it build cell by cell and gets the knack of it
- OS_PitBusyAsABee lasts 30000 ticks and gives ConstructionSpeed +0.3, a stat no other cesspit effect has used, long enough to build with at home
- New memory list combBuiltBy, saved as osCombBuiltBy; the apiary's tick has a day branch; ErrorOnce 81224349

### Round 1092, smoked
- By day a diver who comes within 1.9 cells of a smoke jelly, once a dive each, is wreathed in beekeeper's smoke: OS_PitSmoked for 20000 ticks
- While smoked, the queen shark sees them at x0.4 (PitApiary.Smoked, a new seen multiplier in PitHunt), and any queen shark hunting within 10 cells is calmed at once
- New memory list smokedBy, saved as osSmokedBy; ErrorOnce 81224350; a natural counter for the queen shark's danger at 1096

### Round 1093, polished
- By day a diver who comes within 1.9 cells of a propolis snail, once a dive each, is polished to a deep glossy shine
- OS_PitPolished lasts 30000 ticks and gives PawnBeauty +1, a stat no other cesspit effect has used, so other colonists think better of them for a while
- New memory list polishedBy, saved as osPolishedBy; ErrorOnce 81224351

### Round 1094, the hum
- At night a diver who comes within 2.5 cells of a drone eel, once a dive each, hears its hum and goes away humming it, with a little recreation
- OS_PitPollinated ("humming like a hive") lasts 30000 ticks and gives PlantHarvestYield +0.15, a stat no other cesspit effect has used, long enough to bring a better harvest home
- New memory list hummedBy, saved as osHummedBy; the apiary's tick now has a night branch; ErrorOnce 81224352

### Round 1095, gathered in
- At night a diver who comes within 1.9 cells of a swarm cuttle, once a dive each, has up to 12 loose things (items, not bodies) from within 10 cells of it gathered in and set down round their feet, ready to carry
- OS_PitThought_GatheredIn (+1); with nothing lying loose the diver is passed by and can come back
- New memory list gatheredBy, saved as osGatheredBy; ErrorOnce 81224353

### Round 1096, stung all over
- The apiary's danger: a hunting, unstunned queen shark brings the hive down on the nearest diver within 2.5 cells, OS_PitStungAllOver (pain +0.15, sight -0.15, 3000 ticks)
- Each shark then leaves divers be for 3000 ticks (stungAt, saved as osStungAt); runs day and night
- The counter: a diver smoked by a smoke jelly (round 1092) is spared, since smoked bees do not sting; ErrorOnce 81224354

### Round 1097, telling the bees
- At ten in the morning, once a dive, every awake diver within 6 cells of the skeps tells the bees the colony's news, the old way: recreation +0.2, stung all over removed, OS_PitThought_ToldTheBees (+3)
- One more jar is opened for the colony's log, and every queen shark on the layer goes back to the hive and stops hunting
- New memory flag toldBees, saved as osToldBees; ErrorOnce 81224355

### Round 1098, the hive whale
- The hive whale: the first time in a dive a standing diver comes within 6 cells of it, every colonist on the layer takes a jar down and opens it at last, one for the log each (a new one if any are left)
- Each gets recreation +0.15, the jar-opened thought (+3) and any stings soothed; the skeps' own jar counts as theirs for the dive
- Every queen shark on the layer goes back to the hive and stops hunting; new memory flag hiveSeen (osHiveSeen); ErrorOnce 81224356

### Round 1099, the last jar
- The apiary's finale, the last jar: once all sixteen jars are opened, the jar left half full on the night the water came is found filled with the colony's name on its label; hunters recover, divers' recreation is filled and they join the apiary's crew, every colonist gets OS_PitThought_LastJar (+6 there, +3 at home), and a letter tells it
- A little straw skep for home (OS_PitHomeLittleSkep, given minified to a diver): every morning at ten it hums and whoever is awake in its room tells it the news (+3 for the crew, +2 for the rest); new art homelittleskep
- PitLog.apiaryClosed and apiaryCrew; PitApiary.Closed hushes the apiary in PitHunt; ErrorOnce 81224357; the next stratum is planned: the drowned canal lock at 1100

### Round 1100, the drowned canal lock
- A new stratum, the drowned canal lock (PitCanal.cs): a diver at the lock gates works one of sixteen narrowboats through at last, entered in the lock-keeper's ledger and never signed out, for the colony's log (boatsThrough), with joy and OS_PitThought_LetThrough (+3); the first time, every gate on the flight swings open
- Seven new creatures with art: windlass crab, sluice jelly and puddle snail by day; legger eel, tiller cuttle and the paddle shark (hunter) at night; the painted whale, very rarely
- A towpath cobble floor, the lock gate feature with three art variants, the biome, its map generator and the whale entry; tick hook ErrorOnce 81224358

### Round 1101, put your back into it
- Put your back into it: by day a diver who comes within 1.9 cells of a windlass crab, once a dive each, watches it turn and turn and gets the swing of it
- OS_PitBackIntoIt for 30000 ticks: MiningSpeed +0.25, long enough to bring home and dig with (the comb crab already covers building)
- The canal lock tick now has a day branch; new memory list windlassBy (osWindlassBy); ErrorOnce 81224359

### Round 1102, bracing
- Bracing: by day a diver who comes within 1.9 cells of a sluice jelly, once a dive each, is caught in its cold green rush, like standing under an opened paddle
- They come out gasping and wide awake: rest +0.25 at once and OS_PitThought_Braced (+2 for half a day)
- New memory list bracedBy (osBracedBy); ErrorOnce 81224360

### Round 1103, puddled
- Puddled: by day a diver who comes within 1.9 cells of a puddle snail, once a dive each, has a cool poultice of puddling clay laid on every bruise and graze, the boat people's old cure for a horse's galls
- OS_PitClayPoultice for 30000 ticks: InjuryHealingFactor +0.3, so wounds knit quicker (the pottery's glaze already covers temperature, the hospital's bandage jelly bleeding)
- New memory list puddledBy (osPuddledBy); ErrorOnce 81224361

### Round 1104, legged through
- Legged through: at night a diver who comes within 2.5 cells of a legger eel, once a dive each, lies back and walks the chamber wall with it, the way boats were legged through the tunnels, and the bricks go smooth under their boots
- OS_PitLeggedThrough for 30000 ticks: SmoothingSpeed +0.4, so stone they smooth at home goes quicker (no stratum used smoothing before)
- The canal tick now has a night branch; new memory list leggedBy (osLeggedBy); ErrorOnce 81224362

### Round 1105, a hip on the tiller
- A hip on the tiller: at night a diver who comes within 1.9 cells of a tiller cuttle, once a dive each, watches it steer and cook at once at a drowned boat's stern, the way the boat women did
- OS_PitHipOnTheTiller for 30000 ticks: CookSpeed +0.3, so anything they cook at home goes quicker
- New memory list steeredBy (osSteeredBy); ErrorOnce 81224363

### Round 1106, dragged under
- Dragged under: a hunting paddle shark that comes within 2.5 cells of a diver drags them into the rush of the sluice: OS_PitSluiceDragged for 3000 ticks (breathing -0.15, moving -0.1, a little pain), at most once per shark every 3000 ticks
- A diver braced by a sluice jelly that dive (round 1102) is wide awake to it and kicks free, so the day's bracing now matters at night
- New memory dictionary draggedAt (osDraggedAt); ErrorOnce 81224364

### Round 1107, the keeper's horn
- The keeper's horn: at nine in the morning, once a dive, every awake diver within 6 cells of the lock gates hears the lock-keeper's horn and works the first boat of the day through together: recreation +0.2, dragged under removed, OS_PitThought_KeepersHorn (+3)
- One more boat goes through for the colony's log, and the paddles are wound shut for the day, so every paddle shark on the layer stops hunting
- New memory flag lockOpened (osLockOpened); ErrorOnce 81224365

### Round 1108, the painted whale
- The painted whale: the first time in a dive a standing diver comes within 6 cells of it, every gate on the flight swings open and the water rises, and every colonist on the layer works a boat through for the log (a new one if any are left)
- Each gets recreation +0.15 and the let-through thought (+3), and anyone dragged under is lifted clear; the gates' own boat counts as theirs for the dive
- Every paddle shark on the layer is carried off up the cut and stops hunting; new memory flag paintedSeen (osPaintedSeen); ErrorOnce 81224366

### Round 1109, the last boat
- The canal lock's finale, the last boat: once all sixteen boats are through, the boat left in the chamber on the night the water came is found worked through, with the colony's name signed out in the ledger; hunters recover, divers' recreation is filled and they join the lock's crew, every colonist gets OS_PitThought_LastBoat (+6 there, +3 at home), and a letter tells it
- The lock-keeper's horn for home (OS_PitHomeLockHorn, given minified to a diver): every morning at nine it sounds for the lock opening, +3 mood for the crew and +2 for the rest in its room; new art homelockhorn
- PitLog.canalClosed and canalCrew; PitCanal.Closed hushes the canal in PitHunt; ErrorOnce 81224367; the next stratum is planned: the drowned pigeon loft at 1110

### Round 1110, the drowned pigeon loft
- A new stratum, the drowned pigeon loft (PitLoft.cs): a diver at the loft finds one of sixteen racing pigeons that never came home on the landing board at last and clocks it in on the old racing clock, for the colony's log (birdsHome), with joy and OS_PitThought_ClockedIn (+3); the first time, every bird in the loft coos at once
- Seven new creatures with art: grit crab, down jelly and ring snail by day; cooing eel, basket cuttle and the peregrine shark (hunter) at night; the homing whale, very rarely
- A loft-board floor, the dovecote feature with three art variants, the biome, its map generator and the whale entry; tick hook ErrorOnce 81224368

### Round 1111, quick at the corn
- Quick at the corn: by day a diver who comes within 1.9 cells of a grit crab, once a dive each, watches it sort the grit pan a piece at a time, the way the birds peck at the corn
- OS_PitPecking for 30000 ticks: EatingSpeed +0.3, so meals are done quicker and they are back to work (no stratum used eating speed before)
- The loft tick now has a day branch; new memory list grittedBy (osGrittedBy); ErrorOnce 81224369

### Round 1112, soft as down
- Soft as down: by day a diver who comes within 1.9 cells of a down jelly, once a dive each, is brushed all over, soft and warm as a bird sitting its eggs
- OS_PitSoftAsDown for 30000 ticks: RestRateMultiplier +0.2, so they sleep like the birds in the loft and wake rested sooner (no stratum used rest rate before)
- New memory list featheredBy (osFeatheredBy); ErrorOnce 81224370

### Round 1113, a fancier's hands
- A fancier's hands: by day a diver who comes within 1.9 cells of a ring snail, once a dive each, picks it up the way a fancier picks up a bird to ring it, gentle and sure
- OS_PitFanciersHands for 30000 ticks: TameAnimalChance +0.15 and TrainAnimalChance +0.15, so animals take to them (no stratum used animal handling before)
- New memory list ringedBy (osRingedBy); ErrorOnce 81224371

### Round 1114, called home
- Called home: at night a diver who comes within 2.5 cells of a cooing eel, once a dive each, hears the call the birds make at dusk to bring the stragglers in, and thinks of home: recreation +0.1 and OS_PitThought_CalledHome (+3 for two days)
- Everyone else awake within 8 cells of them hears it faintly and has the thought too, so it rewards staying together
- The loft tick now has a night branch; new memory list cooedBy (osCooedBy); ErrorOnce 81224372

### Round 1115 (11 Dec), the strand
- The strand: at dawn on about two days in three the crystal water leaves something on the cesspit's beach, at the water's edge, so a colonist walking the sand can tell what is below this season before anyone dives
- Mostly 2 to 5 of layer 1's own plant (the harvest of the plant its biome grows now); a quarter of the time one of layer 1's day fish washed up dead (never the rare visitor); a tenth of the time 1 or 2 of a deeper layer's plant (layers 2 to 4 as they are this season), "come up a long way"
- A message names the find and the biome it came from; new PitStrand.cs, from PitBottles' hourly tick (PitBottles.Shore now shared); ErrorOnce 81224378

### Round 1116 (11 Dec), the shallows at night
- The crystal shallows had only their five day fish, all night too. Now after dark a few of layer 1's night life rise into the crystal water, as layer 1 is this season (the drowned garden's sleepy grouper, moon cuttle and firefly squid; the reef's night moray; the kelp's kelp dragon, wolf eel and horn shark; the grotto's frost krill and snow crab), never a hunter and never a rare visitor
- They come up with the shallows' own fish (CesspitFish.For on the surface at night, Risers) and sink again at dawn out of sight (SlipAway now also runs on the surface; the shallows' fish are never taken)
- The first to come up each night, with a colonist on the map, gets a message naming the place below it rose from; CesspitLife saves osRose

### Round 1117 (11 Dec), the cesspit gives back its dead
- A colonist who dies on a layer and is still lying there when the layer goes (surfacing, going down the hole, or the layer let go empty) was lost with everything else; their weapon already went to the lost property office
- Now the body is kept (PitBottles.fallen, saved whole) and floats up to the cesspit's beach at the water's edge three to eight hours later, with a letter, so it can be carried home and buried; if there is no room on the sand it waits for the next hour
- PitStrand.Sink (from PitLost.Left) and PitStrand.GiveBack (PitBottles' hourly tick); ErrorOnce 81224379, 81224380

### Round 1118 (11 Dec), the bends
- Coming up a layer from layer 3 or deeper as soon as the minute's wait is over (on that layer less than two minutes, PitBends.Linger) gives the diver the bends (OS_PitBends): +0.06 severity per layer below 2 they came from, added again for each quick climb
- Mild (pain, moving), aching from 0.35 (more pain, moving, manipulation), severe from 0.7 (consciousness and breathing too); it wears off at 1.5 a day, so within a day at worst
- A reason to linger on the way up; a message the first time. CesspitDive.OnLayer; PitBends.cs; the decompression chamber on the beach is still an idea

### Round 1119 (11 Dec), the decompression chamber
- A bed built only on the cesspit's beach (OS_PitDecompressionChamber, Furniture; steel and two components): a riveted teal iron cylinder with a window at the head, iron hoops, a brass hatch wheel and a pressure gauge (CesspitArt.decompressionchamber, three views)
- The bends are now tendable (a tend lasts six hours and takes a little more off), so a diver who has them lies down to be seen to; lying in the chamber (Building_PitChamber, every rare tick) they come out of it about six severity a day, the worst gone in four hours
- So the beach gets a reason to be built up, and a deep dive a way home that is not a day of aching

### Round 1120 (11 Dec), ways for the crystal shallows
- The surface's five fish were the only ones in the cesspit without ways. Now (PitWays, which already ran on the surface): the glass minnow is Shy and Alarm (a shoal turns away from a wader all at once, and bolts if one is hurt); the prism perch Spines and Dazzle (spiny, and every scale a prism); the sunsucker Ink, as a cloud of sand when it lifts off the bottom ("sand!"); the crystal ribbon Shy (it slides away like a dropped scarf); the bubble carp Alarm (its bubble never works, and the others bolt)
- The layer-1 night life that rises into the shallows (round 1116) keeps its own ways there

### Round 1121 (11 Dec), the sunsucker's warm belly
- A sunsucker (the crystal shallows' gold flatfish, the fish item) carried down in hand or in the pack is still warm with the surface's sun: the diver stands water 4° colder (CesspitBody.WetMin; one is enough, more do not add)
- Their status line on Dive, Surface and Down the hole says "warmed by a sunsucker"; a reason to fish the shallows before a winter dive

### Round 1122 (11 Dec), bell kelp floats
- A diver carrying ten or more bell kelp (hand and pack together) is held up by the golden floats and uses a tenth less air (CesspitBody.Buoyed, in the air drain and in AirLeft, so the buttons' air left shows it)
- Their status line says "buoyed by bell kelp"; a reason to harvest the garden and the sunken city before going deeper

### Round 1123 (11 Dec), the plants that bite back
- Smoke fern (the vents, the lava gardens, the sulphur springs): a diver standing in a grown patch is scalded a little now and then (a 2-point burn, not more than once in half an hour each, "smoke fern!"), unless their gear cools them; a reason to path around it
- Snow anemone (the reef, the ice grotto, the twilight shelf): a diver harvesting one with bare hands, no gloves and no pit suit, is stung once per plant: OS_PitNumbHand, manipulation -0.15 for an hour or so ("stung!")
- PitThorns.cs, from PitHunt's 250-tick list on the layers; CesspitBody.Gear is shared now; ErrorOnce 81224381

### Round 1124 (11 Dec), the thermocline
- Going down the hole or up a layer into water twelve degrees or more colder or hotter than the layer left, the party passes a thermocline: a message names both places and both temperatures ("the water turns cold all at once, 27°C to 10°C, sharp as a line drawn across it"), and "cold!" or "warm!" rises off each diver
- CesspitDiving.Thermocline, from both ways between layers, by the biomes' own temperatures; ErrorOnce 81224382

### Round 1125 (11 Dec), the bellfish chorus
- An awake diver with bellfish within ten cells hears them ringing the glass spires: one or two, "a bell in the glass" (+1); three or four, "the glass forest ringing" (+3); five or more, "the bellfish chorus" (+6); a quarter of a day after the last heard, and a louder one replaces a softer
- Now and then "ting", "ding" or "dong" rises off a bellfish near a diver; a reason to stay among a shoal rather than scatter it (the bellfish is Alarm: hurt one and the rest go, and the ringing with them)
- PitChorus.cs, from PitHunt's 250-tick list; OS_PitThought_Bellchorus (three stages); ErrorOnce 81224383

### Round 1126 (11 Dec), the crownfish looks
- "Divers who have seen one say it looked at them." The first time in their life a diver comes within four cells of a crownfish, in its sight, it turns and looks at them ("it looks"), once only (PitLog.crowned)
- Seven times in ten they come away inspired, as if it had found them worth keeping (any inspiration the game allows them now); otherwise only frightened: OS_PitThought_CrownStare, -4 for two days. A message either way
- PitCrown.cs, from PitHunt's 250-tick list; ErrorOnce 81224384

### Round 1127 (11 Dec), the choristers' hum
- An awake diver with a chorister within fifteen cells hears the bone choir's hum, and it turns with how long they have been on the layer: "the hum of the bone choir" (-3) at first, "used to the hum" (0) after an hour, "soothed by the hum" (+4) after three (OS_PitThought_ChoristerHum, kept at exactly the stage due)
- Now and then "mmmmm" rises off a diver who hears it; it rewards staying rather than passing through. PitChorus.HumTick, beside the bellfish chorus

### Round 1128 (11 Dec), the twinfish pair
- When a twinfish dies, its twin (the nearest other within 25 cells) bolts far and fast ("its twin!")
- If the twin is taken too within the hour, the pair is matched: one more twinfish is left with it, and a message says so ("worth more together than two odd ones"); a reason to go after the second rather than let it go
- PitWays.Twin, from OnDeath (before the brood); ErrorOnce 81224385

### Round 1129 (11 Dec), the sleepy grouper wakes
- Hurt, a sleepy grouper wakes for good and angry, once ("it wakes!"): if a weed sprite is within four cells it swallows that first ("gulp"), and heals a little for it; then it turns on whoever is about, a manhunter until it calms down
- So the drowned garden's big easy catch is not quite free; PitWays.Grouper, from OnDamage; ErrorOnce 81224386

### Round 1130 (11 Dec), following the drifter
- "Nobody has followed one to where it comes from." A party that goes down the hole with a drifter still alive on the layer has followed it: on the layer below, drifters rise out of the next hole, one more than were left alive (at most three), with a message
- So letting the dearest fish go is a trail toward more of it. CesspitFish.Count and Followed, from CesspitDiving.Deeper; ErrorOnce 81224387

### Round 1131 (11 Dec), the depth record
- Down the hole to a layer nobody of the colony has reached before, the party sets the record: each of them gets OS_PitThought_DeepestYet ("deeper than anyone", +4 for three days), a message names them (from layer 2 down), and the cesspit on the world map says how deep the colony has been and by whom (CesspitDive.deepestBy, saved)
- CesspitDiving.Record, from Deeper; CesspitSite.GetInspectString; ErrorOnce 81224388

### Round 1132 (11 Dec), out of season
- About one layer in twenty (layers 1 to 8, never the strata or the open eye) is the place it would be in another season: the ice grotto in summer, the blazing reef in winter. A message says so ("Nobody knows why the cesspit does this, now and then")
- Its life, temperature and features are that place's in full (it is the layer's biome while the party is in it); a chance at another season's fish and rare visitor without waiting for the season. CesspitDiving.Make, OutOfSeason = 0.05

### Round 1133 (11 Dec), the lamp-jaw's lure
- "It waits in the dark of the twilight shelf for whatever comes to look at the light. Divers have." A diver who comes within two steps of a lamp-jaw, in its sight, is struck first: a 7-point bite and a moment's stun ("lured!"), with a message, once for each lamp-jaw and each diver
- Its imagined dishes glow its lamp's yellow (PitGlow). PitLure.cs, from PitHunt's 250-tick list; ErrorOnce 81224389

### Round 1486 (12 Dec), changing huts and the striped costume
Each pool at the drowned lido now has a striped changing hut beside it (OS_PitFeature_ChangingHut). A diver who comes by one, once a dive, bangs about inside and comes out in a striped bathing costume (OS_PitBathingCostume, on a layer of its own over the pit suit; OS_PitThought_ChangingHut, +2), which earns a point more from the judges. Going up out of the lido the costumes come off and are folded into their packs to keep. Also fixed: two ThoughtDefs were both named OS_PitThought_Encore; the menagerie parade's is now OS_PitThought_ParadeEncore.
Files: Source/PitLido.cs (Huts, ChangeBack, InCostume), Source/PitMapMemory.cs (hutChanged), Source/PitMenagerie.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Lido.py, Textures/OpenSeas/Cesspit/PitBathingCostume.png, Worn/, Features/ChangingHut/.

### Round 1485 (12 Dec), the striped windbreak
A deckchair plaice butchered that leaves no deckchair may leave a rolled striped windbreak instead: three panels (OS_PitWindbreak) that block the wind like a wall. A colonist sitting outdoors behind one gets a sit behind the windbreak (+2), or out of the wind (+4) on a windy day.
Files: Source/PitLido.cs (Plaice, Building_PitWindbreak), Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Lido.py, Textures/OpenSeas/Cesspit/PitWindbreak_*.png.

### Round 1484 (12 Dec), the fish write in light
On sea-fire nights everything moving through the crystal water leaves a blue glow sized to its body, fish and animals as well as colonists, so a shoal bolting from a wader lights up all at once; a colonist who watches three or more fish from the sand is glad of it (OS_PitThought_SeaFireFish, +2). The evening before, the glass minnows' dusk boil lasts two hours and froths blue after dark.
Files: Source/PitSeaFire.cs (PitSeaFireTrail), Source/PitBoil.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1483 (12 Dec), the crystal ribbons dance
On the cesspit's own sea, on dry evenings, the crystal ribbons gather in the crystal water and swim round each other in a slow ring with pale gold glints and a glassy shimmer (OS_Pit_RibbonShimmer). A colonist who watches from within sight is glad of it (OS_PitThought_RibbonDance, +3); one who walks up too close breaks up the dance for the evening.
Files: Source/PitRibbons.cs (new), Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitSurfaceAudio.py, Sounds/OpenSeas/Cesspit/RibbonShimmer1-3.wav.

### Round 1482 (12 Dec), the cat at the front door, PLATFORM 9
On a station dive, in the hour before the train, the station cat at home goes and sits just inside the colony's front door for a couple of hours, and a message gives the train's hour. Once ever, after that, the first departures board read starts with PLATFORM 9, the cat's name, ON TIME; there is no platform 9 (OS_PitThought_CatBoard, +2).
Files: Source/PitStation.cs (Door, FrontDoor, CatBoard), Source/PitMapMemory.cs (catWaited), Source/PitLog.cs (catBoard), Source/staged/files/Defs/Cesspit.xml.

### Round 1481 (12 Dec), crossing beams and a lost trader
At home a hostile caught in one lighthouse lamp's sweep while standing in another lamp's reach is caught where the beams cross and dazzled twice as long. On a foggy night a lamp near the sea may, once a season, bring in a trader lost in the fog: a caravan comes ashore below the lamp, after a ship's bell that stopped ringing.
Files: Source/PitLighthouse.cs (Building_PitLighthouseLamp: Cross, Ship, shipAt).

### Round 1480 (12 Dec), the band behind the last mirror
A diver who has had their reflection in a gilt mirror can feel behind its frame; the band is always behind the last mirror tried, which swings open, and the band (OS_PitFeature_DrownedBand, three sardines with a double bass, a cornet and a drum) comes out onto the floor. Once a dive a diver who stands by it asks for a number: a dance not yet on the colony's card, then slow numbers for a while, when the hunters sway and do not hunt (OS_PitThought_AskedTheBand, +5).
Files: Source/PitBallroom.cs (CardDance), Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Ballroom.py, Textures/OpenSeas/Cesspit/Features/DrownedBand/.

### Round 1479 (12 Dec), the little gold chairs
Rows of little gold chairs (OS_PitFeature_GoldChair) now stand along the drowned ballroom's walls. A diver on or beside one when the band starts three new numbers is a wallflower (OS_PitThought_Wallflower, -2), and once a dive the wallflower tapir walks over and sits down beside them (+4), close enough to be asked to dance.
Files: Source/PitBallroom.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Ballroom.py, Textures/OpenSeas/Cesspit/Features/GoldChair/.

### Round 1478 (12 Dec), spinning the globe
The celestial globe of the sky that never was has a Spin the globe gizmo: a chosen colonist goes, spins it and stops it with a finger, once a day each (JobDriver_PitSpinGlobe). A constellation the colony has seen is gold and gives its fortune for the day from 24 fortunes, good, fair or poor; an unseen one is an unwritten fortune; the twenty-fifth, once named, is the best of all (OS_PitThought_GlobeFortune, five stages).
Files: Source/PitPlanetarium.cs (Fortune, Building_PitNeverGlobe gizmo, JobDriver_PitSpinGlobe), Source/staged/files/Defs/Cesspit.xml.

### Round 1477 (12 Dec), the meteor shower
Once a season the first night hour a dive spends in the drowned planetarium becomes a meteor shower: six meteor arrow worms fly in across the dome, every diver makes a wish at once (an inspiration where one is free) and has a night of shooting stars (OS_PitThought_MeteorShower, +4, three days), and a letter names who wished. The single-worm wish and the shower share one Wish() helper.
Files: Source/PitPlanetarium.cs (Shower, Wish), Source/PitLog.cs (showerSeason), Source/staged/files/Defs/Cesspit.xml.

### Round 1476 (12 Dec), a pearl in the dish of the house
A diner served the bar's dish of the house now and then finds a sea pearl in it (4%, or 16% when the fish is an oyster, clam, mussel or pearl creature): a cry over their head, a message, the pearl goes home in their pack and the review is a star better. The bar keeps count of pearls found on its inspect pane. Never at a banquet or to a rival.
Files: Source/SushiBar.cs (PearlInSoup, pearlsFound).

### Round 1475 (12 Dec), a column about the cesspit
A reviewer who wrote ahead for a rare cesspit creature's dish, was served it and gave four stars or more also prints a column about the cesspit itself, in their review letter. One or two of the paper's readers then come as diver-tourists in pit helmets, through the pit pilgrims (a new kind, Reader), to the pit bar on the cesspit's beach; each tips well, and the host is glad to have told them (OS_PitThought_ToldTheTourists, +3).
Files: Source/Reviewers.cs (Column), Source/PitPilgrims.cs (Reader, Column), Source/staged/files/Defs/Cesspit.xml.

### Round 1474 (12 Dec), up the hatbox tower
By day a diver who keeps beside a hatbox lamp shell for three looks climbs the tower the shells have stacked themselves into, up to the chandeliers, once a dive: the store's fog clears, and the message counts the floorwalker crocodiles and escalators seen from the top (OS_PitThought_HatboxTower, +2). Three store thoughts that still named the creatures from before redesign 13 (the present, the new hat, the lift music) were reworded.
Files: Source/PitStore.cs (Tower), Source/PitMapMemory.cs (towerNear, towerSeen), Source/staged/files/Defs/Cesspit.xml.

### Round 1473 (12 Dec), the store's loyalty card
A diver who rides an escalator in the drowned department store with no card is handed a loyalty card (OS_PitLoyaltyCard) at the bottom by a price-tag butterflyfish, their name already on it. Every ride after stamps the card they carry (CompPitLoyalty, shown as n/10). Ten stamps, and a ride up the lift to the roof restaurant with the full card, and the gift counter punches it and gives a store gift: a hatbox, a cog music box or chocolate (OS_PitThought_LoyaltyGift, +3, three days).
Files: Source/PitStore.cs (Stamp, Redeem, CardOn, CompPitLoyalty), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Store.py, Textures/OpenSeas/Cesspit/PitLoyaltyCard.png.

### Round 1472 (12 Dec), the descriptions cleaned
At the user's word, 982 item, building, plant and fish descriptions across Open Seas (all of Cesspit.xml's, plus Cooking, Carcass, the bar defs and the boss loot) were rewritten by hand as one short flavour paragraph each: no second paragraph of mechanics, no field-guide inventories of fins and colours, no "Found nowhere but..." tails, and a small story beat where there was none. Creatures whose defNames mislead are now named as the animal the text describes. Animal races (bosses, Aquatic species) and descriptions written by code at load time are unchanged.
Files: Source/staged/files/Defs/*.xml, Defs/CareyLoot.xml, Defs/OceanFavor.xml, Defs/StormGull.xml; Source/cloud-build.sh (OUT= for parallel checks).

### Round 1471 (12 Dec), dreaming in the tip-up seats
A diver an usher shows to a tip-up seat, who falls asleep there, now dreams one constellation of the sky that never was that the colony has not yet seen. It counts as seen (PitLog.skySeen, with the "sky that never was" thought), its name rises over the sleeper, the nap message tells it with the count, and if it was the last one the twenty-fifth constellation follows as if they had looked up.
Files: Source/PitPlanetarium.cs (Dream, called from Seats).

### Round 1470 (12 Dec), the matinee
At two in the afternoon, once a dive, the drowned planetarium puts on a short daytime show for its own creatures: the usher pineconefish put their jaw-torches out and sit in the tip-up seats, and the dome shows a constellation faintly. A diver within reach of an usher when it ends is applauded by the whole row ("*clap clap*", OS_PitThought_Matinee, +2 for a day) and a message names them. With nobody among the ushers the matinee plays to the fish alone, quietly.
Files: Source/PitPlanetarium.cs (Matinee, MatineeHour), Source/PitMapMemory.cs (matinee), Source/staged/files/Defs/Cesspit.xml.

### Round 1469 (12 Dec), thank you
At the drowned planetarium's seven o'clock show, when the constellation is one the colony has seen before, three times in ten the voice names it wrong. A diver who has looked up at the dome before calls out the right name in the dark; the voice stops, crackles, says "...thank you", very quietly, and begins again, right this time. The diver is "put the planetarium right" (+2).
Files: Source/PitPlanetarium.cs (Show), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_CorrectedSky).

### Round 1468 (12 Dec), moonlit gardens
Plants at home within 5 cells of a piece of the moon (from the crater puffer) no longer rest at night: they keep growing by its light as if it were day (a Harmony postfix on Plant.Resting). The piece's description lost its mechanics sentence. Eleven planetarium idea lines already built in rounds 761 to 769 are struck.
Files: Source/PitPlanetarium.cs (PatchMoon, Resting_Post), Source/Main.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitMoonPiece).

### Round 1467 (12 Dec), the till's lucky number
The till from the drowned department store, which rings itself up once a day at home, now and then (a quarter of the days, at most once a season) rings up a number that is exactly one colonist's age: in the store that meant the customer's lucky day, and it is theirs, "the till rang up my age" (+4), with the number floating up and a message. Six store idea lines already built in rounds 751, 757 and 759 are struck.
Files: Source/PitStore.cs (Building_PitTill.Lucky), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_TillLucky).

### Round 1466 (12 Dec), the gold cup
After the diving gala is won, the colony's sixteenth dive off the lido's boards (ever) is the second gala: a visiting team of seals in old striped costumes from a drowned town down the coast dives against the colony, and loses. A letter, every colonist everywhere "champions of the coast" (+6, four days), and the diver is handed a gold cup with a little diver on its lid (OS_PitGalaGoldCup, minified, Beauty 45; new art). A deckchair sit in the same room as either cup counts as a sit by the gala cup.
Files: Source/PitLido.cs (GoldGala, Dive, Building_PitDeckchair.CupBy), Source/PitLog.cs (galaGold), Source/staged/files/Defs/Cesspit.xml (OS_PitGalaGoldCup, OS_PitThought_GoldGala), Source/AudioGen/cloud/CesspitArt.py (galagoldcup), Textures/OpenSeas/Cesspit/PitGalaGoldCup.png.

### Round 1465 (12 Dec), the ticket machine
A diver with no ticket at the lido's turnstile caecilian but 10 silver in their pack feeds it instead of being held by the ankle: it whirrs and prints two platform tickets from its mouth, punches one and lets them through ("let in at the turnstile", +2), and the other goes in their pack, good for the drowned station's train. So the station and the lido feed each other both ways.
Files: Source/PitLido.cs (Turnstiles, Print).

### Round 1464 (12 Dec), the scoreboard
The costume humbugs' scores for a dive off the boards are now kept on the big scoreboard by the deep end, across every dive ever: each diver's best and the lido record (who, and how much). Beating your own best, or the record, is said in the dive's message (the record line, blank for a hundred years, turns over to the diver's name) and gives "a personal best" (+3, two days).
Files: Source/PitLido.cs (Scores, Scoreboard), Source/PitLog.cs (bestIds, bestScores, lidoRecord, lidoRecordBy), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_PersonalBest).

### Round 1463 (12 Dec), the turnstile's coin box
A turnstile caecilian butchered now leaves the turnstile's coin box (OS_PitCoinBox, new art: a rusted iron box with a brass slot and its little door open on silver). Wherever it is set down it fills slowly: every two days 3 to 9 silver turn up at its foot (*clink*), change from bathers a hundred years gone. Inspect: "Something rattles in it."
Files: Source/PitLido.cs (CompPitCoinBox), Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitCoinBox), Source/AudioGen/cloud/CesspitArt.py (coinbox), Textures/OpenSeas/Cesspit/PitCoinBox.png.

### Round 1462 (12 Dec), verrucas
The first time in a dive a diver stands in one of the lido's pools, 15%, they pick up a verruca off the tiles (OS_PitVerruca, on a foot): a tiny pain (0.02) that never goes away by itself and that no doctor can treat. A chlorine goby going over them cleans it off along with stings and lampreys. Seven lido idea lines that were already built (turnstiles, lost property, wave machine, gala) are struck too.
Files: Source/PitLido.cs (Feet, Cleans, Chlorine), Source/PitMapMemory.cs (poolFeet), Source/staged/files/Defs/Cesspit.xml (OS_PitVerruca).

### Round 1461 (12 Dec), a sit by the gala cup
With the diving gala's silver cup on show in the same indoor room, a colonist sitting in a deckchair gets "a sit by the gala cup" (+6) instead of the plain or seafront sit, with a *champions* mote now and then.
Files: Source/PitLido.cs (Building_PitDeckchair.CupBy), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_DeckchairCup).

### Round 1460 (12 Dec), the escapologist's ink
An escapologist octopus butchered now gives its ink (OS_PitEscapeInk, new art: a dark round inkwell with a tiny octopus holding an open padlock on the label). A colonist with a bottle in their pack who is picked up by an enemy (kidnapped, carried off) spills it and slips out of their hands: the carry fails, the enemy is stunned three seconds, a message, and the bottle is used up. A Harmony prefix on Pawn_CarryTracker.TryStartCarry.
Files: Source/PitMenagerie.cs (Carry_Pre, PatchBars), Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitEscapeInk), Source/AudioGen/cloud/CesspitArt.py (escapeink), Textures/OpenSeas/Cesspit/PitEscapeInk.png.

### Round 1459 (12 Dec), eel bars
A bars eel butchered now dries stiff as iron into an eel bar (OS_PitEelBar, stacks to ten, new art: a long dark ringed bar with one pale eye at the top). Four or more of them set down in a prisoner's room at home bar it the way the menagerie's cages were barred: a prisoner there is three times slower to start a prison break (a Harmony postfix on the break's mean time; the breakdown line reads "Eel bars: x3").
Files: Source/PitMenagerie.cs (PatchBars, Bars_Post), Source/PitKeepsakes.cs, Source/Main.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitEelBar), Source/AudioGen/cloud/CesspitArt.py (eelbar), Textures/OpenSeas/Cesspit/PitEelBar.png.

### Round 1458 (11 Dec), the night mail
At the drowned station, once one signal gurnard is turned green, a diver who turns over a second one (a different gurnard) sets both signals at clear: a bell rings twice in a dead signal box and the boards give an hour. At that hour the night mail comes through without stopping, once a dive: a letter, every diver on a platform "saw the night mail go through" (+3), and a mailbag is thrown out onto the platform as it passes.
Files: Source/PitStation.cs (Signal, Mail), Source/PitMapMemory.cs (firstRay, mailSet, mailHour, mailCame), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_NightMail).

### Round 1457 (11 Dec), return to sender
The lost trunk from the drowned station has a name and address on its label now. Carried by day to a rack of pigeonholes in the sea's post office (or set down beside one), it is handed in: a franking paddlefish reads the label aloud (one of eight owners at one of six addresses down the drowned line), stamps it RETURN TO SENDER, and a finder's reward of 40 to 90 silver is counted out. The one who brought it is "returned lost luggage" (+3). A trunk handed in is not opened, so it is a choice: the reward and the mood, or what's inside. The trunk's description lost its mechanics paragraph.
Files: Source/PitPost.cs (Trunks, Returned), Source/staged/files/Defs/Cesspit.xml (OS_PitLostTrunk, OS_PitThought_ReturnedLuggage).

### Round 1456 (11 Dec), hold the train
In the hour the drowned train is in, a diver beside a whistle razorfish gets it to whistle the guard's whistle backwards (EEWHP), once a dive: the doors open again and the train waits to the end of the next hour. Any diver who comes onto a platform while it waits and has not already seen it sees it (+4), or with a ticket gets on and rides to the far end with a snow globe. When the hour is out the doors shut and it goes, with a message.
Files: Source/PitStation.cs (Hold, Train), Source/PitMapMemory.cs (trainHeld, heldGone, trainSeen).

### Round 1455 (11 Dec), the log corrects itself
Counting the lighthouse steps behind a stair wallcreeper, one count in five (after the first ever) comes out wrong, a step or three off, and floats up with a question mark. The diver writes it in the keeper's log, and while they watch the ink runs and the right number comes up under it in the keeper's square hand (a message); the log entry reads "(117 struck out.) Easy to lose count on the turn." The true count still goes up by one as always.
Files: Source/PitLighthouse.cs (Steps).

### Round 1454 (11 Dec), a fire from the sun
Lens glass can be held up to the sun at home ("Light a fire with the sun"), once a day per piece, only under a clear bright sky (no rain, high sky glow): the nearest colony fire within 12 cells that wants fuel (campfire, brazier, anything with a fire on it) is filled at once, no wood needed. With no fire near, a little white point burns on the ground and nothing happens. The description lost its sushi-bar mechanics sentence.
Files: Source/PitLighthouse.cs (CompUseEffect_PitLensSun), Source/staged/files/Defs/Cesspit.xml (OS_PitLensGlass).

### Round 1453 (11 Dec), a lit path
Wick-lights set out along a way at home light it at night: from 19h to 5h, a colonist walking past an outdoor wick-light, with four or more separate wick-lights out in the open within 8 cells, gets "a lit path" (+2, half a day). A pile of them in one stack does not count; they have to be spread out.
Files: Source/PitLighthouse.cs (CompPitWickLight.Path), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_LitPath).

### Round 1452 (11 Dec), out before closing
A party that goes up out of the drowned lido while it is still open (before the six o'clock bell) is "out before closing" (+1): towels round the shoulders, hair still wet, the whole evening to go. CesspitDive.SurfaceUp calls PitLido.OutBefore as the layer is left; one message names them.
Files: Source/PitLido.cs (OutBefore), Source/CesspitDive.cs (SurfaceUp), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_OutBefore).

### Round 1451 (11 Dec), the café freezer
Once ever, when the lido café opens on a dive after the colony has made three dives off the boards (40%), the café's chest freezer is left out by the hatch beside a diver with a card on it, FOR THE REGULARS (a letter). OS_PitCafeFreezer is a minified one-cell food store that needs no power: whatever food is in it rots at a tenth of the speed (CompPitFreezer), melting only very slowly. New item art (white enamel chest freezer, ICES panel, frost at the seal).
Files: Source/PitLido.cs (Freezer, CompPitFreezer), Source/PitLog.cs (freezerGot), Source/staged/files/Defs/Cesspit.xml (OS_PitCafeFreezer), Source/AudioGen/cloud/CesspitArt.py (cafefreezer), Textures/OpenSeas/Cesspit/PitCafeFreezer.png.

### Round 1450 (11 Dec), today's special
When the lido café opens at eleven, the menu board has a special chalked up, and one diver orders it. Bubble wafer: all air, their breath is topped right up. Sixpence sundae: a coin at the bottom, 5 to 15 silver. Ink ripple: tongue black as a boot, "my tongue's gone black" (+1). Knickerbocker gloom: tastes of rain, "the knickerbocker gloom" (-1). The two good ones give "had the special" (+3). A message names the special.
Files: Source/PitLido.cs (Special), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_CafeSpecial).

### Round 1449 (11 Dec), the lifeguard's high chair
Each pool of air now has a lifeguard's high chair (OS_PitFeature_LifeguardChair: white legs, red seat, striped sunshade) at its far corner, stood there when the pools are laid. A diver who comes up to one climbs into it, once a dive each: every wild hunter on the layer is marked *seen* and named in a message with how far off it is, and the diver is "up in the lifeguard's chair" (+2). New feature art, three variants.
Files: Source/PitLido.cs (Lay, HighChair), Source/PitMapMemory.cs (chairSat), Source/staged/files/Defs/Cesspit.xml (OS_PitFeature_LifeguardChair, OS_PitThought_HighChair), Source/AudioGen/cloud/CesspitArt.py (LifeguardChair), Textures/OpenSeas/Cesspit/Features/LifeguardChair/.

### Round 1448 (11 Dec), pulled out
Once ever, while the lifeguard capybara is in the high chair and on duty (the lido open, or the gala won), a colonist drowning badly within 30 cells of a pool is hauled out by the scruff and dropped into the nearest pool of air: drowning gone, "pulled out by the lifeguard" (+6, five days), and a letter. PitLog.lidoPulled.
Files: Source/PitLido.cs (Pulled), Source/PitLog.cs (lidoPulled), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_PulledOut).

### Round 1447 (11 Dec), everybody out
The lifeguard's whistle can be blown at home (used like an item, "Blow the whistle: everybody out"): PHWEEEEEE, and every undrafted colonist on the map who is standing in water jogs straight out to the nearest dry ground they can reach. A message names them. Its description lost its mechanics paragraph.
Files: Source/PitLido.cs (CompUseEffect_PitLidoWhistle), Source/staged/files/Defs/Cesspit.xml (OS_PitLifeguardWhistle).

### Round 1446 (11 Dec), stale air after closing
After the closing bell (18h) the air in the lido's pools goes flat: until eight next morning a pool no longer counts as air (PitLandmarks.IsAir asks PitLido.Stale), so a diver who stays in after the bell is drowning again. The closing message says so. Once the colony has won the diving gala the lifeguard keeps the pools for them and the air stays good.
Files: Source/PitLido.cs (Stale, Closing), Source/PitLandmarks.cs (IsAir).

### Round 1445 (11 Dec), first in the pool
While the lido is open (8h to 18h), the first colonist in a dive to stand in one of the pools of air gets "first in the pool" (+3), a *SPLASH* and a message: the air still flat and clean as a sheet, the humbugs not yet up. Once a dive (mem.firstIn).
Files: Source/PitLido.cs (FirstIn), Source/PitMapMemory.cs (firstIn), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_FirstIn).

### Round 1444 (11 Dec), the seafront and a folding deckchair
Four or more deckchairs within 3.5 cells of each other are a seafront: sitting in one of them gives "a sit on the seafront" (+5) instead of the plain deckchair thought, with a *sea air* mote now and then. And one look in a hundred a deckchair folds up on whoever sits in it (*CLACK*): their job stops, "the deckchair folded up on me" (-1), a little joy from the laugh, and the chair is fine.
Files: Source/PitLido.cs (Building_PitDeckchair), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_Seafront, OS_PitThought_DeckchairFolded).

### Round 1443 (11 Dec), in our hand
After the keeper has been relieved, the keeper's log goes on, but the new entries are no longer in the keeper's hand: each is in the hand of the colony's keeper (the assistant keeper, if there is one and they are alive, else whoever came down), who doesn't remember writing it, and its remark is one of the colony's own (OurRemarks: "Lamp lit. Ours now.", "Wick trimmed the way we were shown."). A raid at home still overrides it with "Saw fires on the shore."
Files: Source/PitLighthouse.cs (Write, Hand, OurRemarks).

### Round 1442 (11 Dec), a hunter's bait
The wrecker's false light at home, set down out of doors (no room, or a room that counts as outdoors), goes back to its old trade at night (20:00 to 05:00): once an hour up to two wild animals that are not predators, within 45 cells, walk slowly to it ("*a light*"), a hunter's bait. A message the first time it draws one (PitLog.lureTold). Indoors it is only a warm light, as before. Its description lost the mechanics sentence.
Files: Source/PitLighthouse.cs (CompPitFalseLight), Source/PitLog.cs (lureTold), Source/staged/files/Defs/Cesspit.xml (OS_PitFalseLight comp and description).

### Round 1441 (11 Dec), the home lamp's wick
A colonist who has trimmed the drowned lighthouse's wick (anyone in PitLog.trimIds, or the assistant keeper), awake and within two cells of the lighthouse lamp at home, trims its wick too ("*snip*", a message), at most once a season. For a season after, its beam reaches half as far again and dazzles twice as long, and its inspect string says so. An untrimmed lamp works as before: a bonus, not a chore.
Files: Source/PitLighthouse.cs (Building_PitLighthouseLamp: Trim, Trimmed, GetInspectString, TickRare).

### Round 1440 (11 Dec), assistant keeper
A diver who has trimmed the drowned lighthouse's wick with the lightkeeper on three dives (PitLog.trimIds/trimDives) is made assistant keeper for good (PitLog.assistantKeeper), with a letter and a line in the keeper's log. From then on they can find the spiral stairs in the thickest fog without a foghorn cod or a wick-light, and the log calls them "Asst. keeper" whenever they come down to the lamp.
Files: Source/PitLighthouse.cs (Assistant, IsAssistant, Keeper, Write, stair-finding), Source/PitLog.cs (trimIds, trimDives, assistantKeeper).

### Round 1439 (11 Dec), lost in the fog
Once a dive, in the drowned lighthouse's fog, a diver with no foghorn cod lowing within 6 cells and nobody else within 6 may get lost (1 in 20 a look): they wander out of the fog 20 to 40 cells away (a reachable cell), "lost in the fog" (-1, a day), holding a jar of the fog they don't remember filling (OS_PitFogJar; PitMapMemory.fogLost). At home, "Let the fog out" uncorks it: Fog weather rolls over the colony, which spoils the aim of anything shooting at it (CompUseEffect_PitFogJar). New art: PitFogJar.
Files: Source/PitLighthouse.cs (Lost, CompUseEffect_PitFogJar), Source/PitMapMemory.cs (fogLost), Source/staged/files/Defs/Cesspit.xml (OS_PitFogJar, OS_PitThought_LostInFog), Source/AudioGen/cloud/CesspitArt.py (fogjar), Textures/OpenSeas/Cesspit/PitFogJar.png.

### Round 1438 (11 Dec), a candlelit dinner
A wick-light now glows warm wherever it is set down (a small glower, radius 3); it said it was a flame and never lit anything. And of an evening (17:00 to 23:00), five or more wick-lights (counted by stack) within 2.5 cells of a colonist eating at a table make it a candlelit dinner: "candlelit dinner" (+3, a day; CompPitWickLight). The description lost its mechanics sentence.
Files: Source/PitLighthouse.cs (CompPitWickLight), Source/staged/files/Defs/Cesspit.xml (OS_PitWickLight glower, comp, description; OS_PitThought_Candlelit).

### Round 1437 (11 Dec), fires on the shore
The keeper's log knows the colony: an entry written while anything hostile is an active threat on a home map has the remark "Saw fires on the shore." instead of one of the usual ones (PitLighthouse.Shore). And the logbook within the sushi bar's stock radius is read aloud there: the review quotes its last entry (cut at 140 characters) and the room going quiet for it (+0.1, PitLighthouse.ReadAloud).
Files: Source/PitLighthouse.cs (Write, Shore, ReadAloud), Source/SushiBar.cs (review hook).

### Round 1436 (11 Dec), the end of the line
The map of the drowned line within the sushi bar's stock radius has diners planning trips on it (+0.1 stars, a review hook, PitStation.Trips). The circle with no name at the end of the line gets one once the ninth snow globe has come (PitLog.globesSet): the map's inspect line then reads the colony's own name in neat capitals (CompPitLineMap), and the review line has diners tracing the line to it. The map's description lost its closing mechanics sentence.
Files: Source/PitStation.cs (Trips, CompPitLineMap), Source/SushiBar.cs (review hook), Source/staged/files/Defs/Cesspit.xml (OS_PitLineMap comp and description).

### Round 1435 (11 Dec), the station cat at home
The cat off the drowned train now behaves like a station cat (hourly, PitStation.CatHour; the cat is remembered by id, PitLog.stationCatId, or on an old save found as the colony's cat with one of the station names). A wild rat within 20 cells of it is caught ("*pounce*"; a message the first time). From six in the evening, awake and not lying down, if there is ever-coal on its map it walks over and sits by it ("*purr*"), the way it sat by the waiting-room stove.
Files: Source/PitStation.cs (StationCat, CatHour, Cat), Source/PitBottles.cs (hourly hook), Source/PitLog.cs (stationCatId, catRatTold).

### Round 1434 (11 Dec), a present from everywhere
Snow globes from all eight places on the drowned line, together in one indoor room at home, are the full set (checked hourly, once ever: PitLog.globesSet). A ninth globe turns up among them that nobody brought back: inside it a tiny colony, and on its base A PRESENT FROM and the colony's own name. Everyone on that map gets "a present from everywhere" (+3, three days), and a letter: somebody down there has heard of us.
Files: Source/PitStation.cs (Globes), Source/PitBottles.cs (hourly hook), Source/PitLog.cs (globesSet), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_GlobeSet).

### Round 1433 (11 Dec), the tail lamp
A tail-lamp glowworm butchered now leaves its lamp (OS_PitTailLamp, PitKeepsakes): a little red railway tail lamp in a blackened brass ring that glows dim red (a small glower) wherever it is set down. While anything hostile is an active threat on its map it flares "*RED*" over and over, and the first time in each raid a message says the lamp has gone red: something is coming down the line (CompPitTailLamp). New art: PitTailLamp.
Files: Source/PitStation.cs (CompPitTailLamp, TailLampDef), Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitTailLamp), Source/AudioGen/cloud/CesspitArt.py (taillamp), Textures/OpenSeas/Cesspit/PitTailLamp.png.

### Round 1432 (11 Dec), carried round
Riding the ghost train (following a ghost-train olm at night, round 705) now really goes round: the rider is carried off ("*clatter, clatter*") and comes out at the far side of the fair, at a reachable standable cell 25 to 45 cells away, with the olm that led them. One time in four the seat beside them was taken all the way round, by one of the colony's dead whom they thought well of: the message names them, and "someone rode beside me" (+2, three days).
Files: Source/PitFair.cs (Ghosts, Carried), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_GhostBeside).

### Round 1431 (11 Dec), the weather coming
At home, the astronomer's eye (loose, or set in a star lamp) within three cells of the lighthouse keeper's telescope lets the telescope see tomorrow: at six every evening, if nothing is pending, it shows the next day's weather coming over the edge of the world (a mote and a message), picked by the biome's own weather odds from what today's temperature allows. At six next morning that weather arrives (TransitionTo) and a message says so. It doesn't hold the weather afterwards. One forecast at a time (PitLog.foreWeather, foreMap), dropped if its map is gone.
Files: Source/PitStars.cs (Forecast, Scope, Pick), Source/PitLog.cs (foreWeather, foreMap), Source/PitBottles.cs (hourly hook).

### Round 1430 (11 Dec), the top shelf
Every fair ticket cashed in at home is now counted, ever (PitLog.ticketsCashed). The cash-in that makes a hundred wins the prize off the top shelf instead of an ordinary one, once ever (PitLog.topShelf): a carousel horse, boxed at the winner's feet, with a letter and a bell. No booth building was needed; the ticket's own use is the booth.
Files: Source/PitFair.cs (CompUseEffect_PitTickets.TopShelf), Source/PitLog.cs (ticketsCashed, topShelf).

### Round 1429 (11 Dec), the dodgem plate
A joke dish at the pit sushi counter: a whole dodgem porcupinefish steamed till it puffs, on a plate with a rubber bumper (OS_PitBumperPlate, from 0.5 of dodgem porcupinefish, cooking 4). Lying about it now and then goes "*bonk*" or "*boing*" (CompPitBumperPlate); whoever eats it gets "my dinner bumped me" (+3, a day) and a little social joy. New art: Dishes/BumperPlate.
Files: Source/PitFair.cs (CompPitBumperPlate), Source/staged/files/Defs/Cesspit.xml (OS_PitBumperPlate, OS_PitMake_BumperPlate, OS_PitThought_BumperPlate), Source/AudioGen/cloud/CesspitArt.py (bumperplate), Textures/OpenSeas/Cesspit/Dishes/BumperPlate.png.

### Round 1428 (11 Dec), back in town
A year after the last parade (PitLog.paradeAt; for an old save, the year starts the first time it is checked), the drowned menagerie comes back: the finale can happen again (paradeDone cleared, PitLog.seasonsBack counted), a letter on the next menagerie dive ("Back in town": fresh straw, new padlocks, touched-up boards), and a new board in the draw, BACK BY POPULAR DEMAND, with its own ledger truth. A later parade gives the same thoughts and procession but no second drum; its letter has the drum beating by itself at home.
Files: Source/PitMenagerie.cs (Back, Tick, Parade, Pick, Truth), Source/PitLog.cs (paradeAt, seasonsBack, backTold).

### Round 1427 (11 Dec), parade day
The parade drum beaten at home with a steam organ and a carousel horse both within its earshot (15 cells) makes a parade day, at most once a quadrum (PitLog.paradeDayAt): the game's own party starts with the drummer as organiser if one can, every colonist on the map gets "parade day" (+4, two days), and a message. Otherwise the drum does what it always did.
Files: Source/PitMenagerie.cs (CompUseEffect_PitDrum.ParadeDay, Near), Source/PitLog.cs (paradeDayAt), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_ParadeDay).

### Round 1426 (11 Dec), new boards, painted after
Each true board the colony finds makes a new one: after the mermaid has been found (PitLog.mermaidFound, or her scale already given back), menagerie cages may say THE MERMAID (GENUINE, REALLY); after the man-eater has come out of a cage (PitLog.manEaterMet), THE MAN-EATER (NO, REALLY). They join the draw beside the old eight (PitMenagerie.Pick), come home as painted boards like the rest, and the ledger's reader sees their truth too ("she was. Nobody here ever believed it either."). The sushi bar's sideshow still needs the old eight and no longer counts the new ones towards them.
Files: Source/PitMenagerie.cs (Pick, Truth, Sign, Open, Mermaid), Source/PitLog.cs (mermaidFound, manEaterMet).

### Round 1425 (11 Dec), one more go round
The parade drum carried back down to the drowned menagerie beats once on its own when its diver comes within reach of a cage (once a dive, PitMapMemory.encore). Everything that was let out comes back to the ring: every live keeper wrasse, peanut crab, sawdust flounder and escapologist on the layer, plus enough more out of the dark (from the farthest cage) to make six. Each walks to its own place on a ring four cells round the drummer. Everyone on the layer gets "one more go round" (+3, two days), and a message. Also struck the escapologist's-joke idea, built in round 1394.
Files: Source/PitMenagerie.cs (Encore), Source/PitMapMemory.cs (encore), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_Encore).

### Round 1424 (11 Dec), old jumbo and the peanuts
A peanut crab thrown to old jumbo now counts toward being his favourite just as a pat does (one count a dive either way, so a pat and a peanut on the same dive count once). The favourite letter now says "made a fuss of him". And when his favourite rests (lying down, or downed) with him close, he lies down beside them ("*flump*", a Wait job re-made while they rest): "old jumbo lay down by me" (+3, a day) and a message, once a dive (PitMapMemory.jumboLay).
Files: Source/PitMenagerie.cs (Jumbo, Peanut, Plod, Favourite letter), Source/PitMapMemory.cs (jumboLay), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_JumboLay).

### Round 1423 (11 Dec), the mermaid, again
Once ever (PitLog.mermaidBack), at night, a diver carrying the mermaid's scale within reach of any menagerie cage meets her: she is sitting on a wagon roof, waiting. She takes the scale back (it is gone, and so is its dreaming) and gives her comb instead (OS_PitMermaidComb: pink shell, a pearl, weed in the teeth; Beauty 30, worth 400). "gave the mermaid back her scale" (+5, three days), and a letter. New art: PitMermaidComb.
Files: Source/PitMenagerie.cs (Return), Source/PitLog.cs (mermaidBack), Source/staged/files/Defs/Cesspit.xml (OS_PitMermaidComb, OS_PitThought_MermaidBack), Source/AudioGen/cloud/CesspitArt.py (mermaidcomb), Textures/OpenSeas/Cesspit/PitMermaidComb.png.

### Round 1422 (11 Dec), the peanut-seller's tray
An empty menagerie cage that has not given up the feeding bucket may have the peanut-seller's tray in the straw instead (1 in 4, once a game: PitLog.trayFound): a wooden neck tray striped red and white, PEANUTS, three paper twists still in it. Every hour, any colonist carrying it (at home, in a caravan or below) has the peanut crabs in their pack set back to fresh. A message the first time it does (PitLog.trayTold). Also struck three menagerie ideas that were already built (jumbo's broom, peanuts thrown to jumbo, the last parade). New art: PitPeanutTray.
Files: Source/PitMenagerie.cs (Tray, Trays), Source/PitLog.cs (trayFound, trayTold), Source/PitBottles.cs (hourly hook), Source/staged/files/Defs/Cesspit.xml (OS_PitPeanutTray), Source/AudioGen/cloud/CesspitArt.py (peanuttray), Textures/OpenSeas/Cesspit/PitPeanutTray.png.

### Round 1421 (11 Dec), the keeper's feeding bucket
An empty menagerie cage, opened, may have the keeper's feeding bucket in the straw (a 1 in 4 chance, once a game: PitLog.bucketFound): a dented galvanised pail with a red band that says FEED 7. A diver carrying it feeds the man-eater from 6 cells off instead of 3: it smells the bucket from way off and comes to that, not to them. The meat still comes from the diver's pack, and the feeding message says so. New art: PitFeedingBucket.
Files: Source/PitMenagerie.cs (Bucket, Feed, BucketReach/BucketOdds/BucketDef), Source/PitLog.cs (bucketFound), Source/staged/files/Defs/Cesspit.xml (OS_PitFeedingBucket), Source/AudioGen/cloud/CesspitArt.py (feedingbucket), Textures/OpenSeas/Cesspit/PitFeedingBucket.png.

### Round 1420 (11 Dec), following the pale cook

At night in the drowned kitchen, a diver who does not walk up to the pale cook but hangs back between 7 and 14 cells from it, four looks running (PitKitchen.Follow, mem.cookWatcher/cookWatched), sees it put down its spoon and walk away, and follows it, once a dive (mem.cookFollowed). It goes through a door in the kitchen wall that was not there and is gone. The door stands open on its larder: a lavish plate, a sealed jar and a recipe card (PitImagine.FromCard), a letter, and "followed the pale cook" (+4, three days). Walking up to it still meets it as before.

Files: Source/PitKitchen.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1419 (11 Dec), the orchard omelette

Pit eggs now make an orchard omelette at the pit sushi counter (OS_PitMake_OrchardOmelette, 0.4 nutrition of pit eggs, Cooking 4; OS_PitOrchardOmelette, a fine meal with quality, new art). Left lying about uneaten for two days (CompPitOmelette, counted only while it is on the ground), one hatches on the plate: the omelette is gone, a "*crack*", and a hatchling climbs out and makes for the nearest water within 25 cells (spawned there), or out of the door if there is none. A message. It rots at three days, so the hatching comes first.

Files: Source/PitOrchard.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Dishes/OrchardOmelette.png.

### Round 1418 (11 Dec), put up for another season

The pickling crock at home now puts the cesspit's own fish (Fish_Pit_*) up in brine instead of pickling them: they lie there kept, never rotting, for as long as they are left, and do not count toward the crock's five days. So a catch from one season's layer can be taken out in another season, for the pit counter's dishes that need it. The inspect pane lists them ("N of the cesspit's own fish put up in brine for another season ... kept, not pickled"). Other fish pickle as before.

Files: Source/PicklingCrock.cs.

### Round 1417 (11 Dec), the pit log by place

The pit log window now has two tabs. "Everything" is the old long text. "By place" lists every place down the side (each layer in each season, then the strata below the unbottom, and the open eye once it has been), greyed until visited. Clicking one shows a page: its name, its description (or "only its name is known" until visited), and rows by day, at night and the rare visitor, each creature as a picture with its label once seen (a tooltip with the log's notes on it), a "?" box otherwise. Code only, in Window_PitLog.

Files: Source/PitLog.cs.

### Round 1416 (11 Dec), the pigeon loft: every bird home

The loft's finale (PitLoft.Finale, once ever, PitLog.loftDone). When the last of the sixteen race-book birds is clocked in, by a diver at the loft or by the homing dodo's stragglers, everyone in the colony gets "every bird home" (+5, three days) and a letter, and the racing clock is left on the landing board (OS_PitRacingClock, new art). At home it strikes once at six every evening (CompPitRacingClock), with a "*clunk*" mote, and everyone awake within 9 gets "the racing clock struck" (+2, half a day). With rounds 1412-1416, the pigeon loft is no longer the thin layer it was.

Files: Source/PitLoft.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitRacingClock.png.

### Round 1415 (11 Dec), the pigeon loft: the homing dodo

While the homing dodo, the loft's rare visitor, is on the layer, the first diver to come within 3 of it, once a dive (PitLoft.Homing, mem.dodoHomed), finds stragglers under its stubby wings: two birds from the race book the colony has not yet clocked in. The diver clocks both in (PitLog.birdsHome), with the clocked-in thought and joy, and a letter counts the birds home. If every bird is home already, it lifts its wings on nothing and looks pleased. This speeds the colony toward the loft's finale.

Files: Source/PitLoft.cs, Source/PitMapMemory.cs.

### Round 1414 (11 Dec), the pigeon loft: the fancier's hour

By day at four or five in the afternoon, a diver standing at the loft rattles the corn tin, once a dive (PitLoft.Rattle, mem.cornRattled), the way the fancier called the birds down at the end of the day. Every grit hawfinch, down eider and ring-tailed lemur on the layer, and the homing dodo if it has come, jogs in to the loft, which brings all three of the loft's lessons within reach at once. Everyone within 10 of the loft gets "the fancier's hour" (+3, two days) and a little joy.

Files: Source/PitLoft.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1413 (11 Dec), the pigeon loft: the stoop

The loft's hunter now hunts like a falcon (PitLoft.Stoop). At night a hunting peregrine pine marten within 12 cells of a diver out in the open may stoop, one look in four, and is beside them in a moment ("*STOOP!*"). A diver in cover (a roofed cell, or anything built or a rock within a step) it cannot get at: within 6 cells it circles and sheers off (stunned 500 ticks). A message for each the first time a dive (mem.stoopTold, stoopCoverTold), the stoop one saying that cover helps.

Files: Source/PitLoft.cs, Source/PitMapMemory.cs.

### Round 1412 (11 Dec), the pigeon loft: packed for the train

The drowned pigeon loft is the thinnest layer (it stopped at 1114), so its own next step: at night a diver who comes within 2.5 of a basket pika, once a dive each (mem.packedBy), has it dart in and out of their pack, eep, eep, and leave it packed as neat as a pigeon basket for the train. They carry more for a good while (OS_PitPackedBasket, CarryingCapacity x1.3, 30000 ticks), matching the loft's other creature lessons (quick at the corn, soft as down, a fancier's hands).

Files: Source/PitLoft.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1411 (11 Dec), the broom at the bar

Old jumbo's whisker broom, left within a sushi bar's stock radius at home, now sweeps the bar on its own every morning at six if nobody has swept with it that day (PitMenagerie.BarBroom, from the hourly hook in PitBottles). All the filth in the bar's room goes (outdoors, within the stock radius), the broom counts as having swept, and the bar's existing clean-kitchen judgement does the rest. A "*swish, swish*" mote, and a message the first time (PitLog.broomBarTold).

Files: Source/PitMenagerie.cs, Source/PitBottles.cs, Source/PitLog.cs.

### Round 1410 (11 Dec), old jumbo's favourite

Each dive a diver pats old jumbo now counts (PitLog.jumboPatIds/jumboPatDives). On the third dive they are his favourite for good (PitLog.jumboFriend), with a letter. From then, whenever the rare visitor comes back and they are on the menagerie layer, PitMenagerie.Plod has him heave himself up and walk after them, re-aimed each look, with a "*plod, plod*" mote now and then. He does not follow while stunned (gone home to his cage).

Files: Source/PitMenagerie.cs, Source/PitLog.cs.

### Round 1409 (11 Dec), the keeper's ledger

The cage the keeper wrasse leads a diver to now has the keeper's ledger hanging on the same nail as the keys (OS_PitKeeperLedger, new art). Read at home (CompUseEffect_PitKeeperLedger), it is the menagerie's real stock list in a letter: THE WORLD'S SMALLEST WHALE was a herring, THE TWO-HEADED COD two cod in a sack, THE MERMAID (GENUINE) genuine, THE MAN-EATER true too. The reader gets "read the keeper's ledger" (+2), and from then (PitLog.ledgerRead) every painted menagerie board at home says in its inspect pane what the ledger says was really behind it.

Files: Source/PitMenagerie.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitKeeperLedger.png.

### Round 1408 (11 Dec), the hour unhappens for the raiders too

Turning the great hourglass at home while raiders are on the map now unhappens the hour for them too (Building_PitHourglass.Raiders). Every hostile that came with a raid (has a Lord) loses its own wounds under an hour old, the fair price, and forgets where it was going: it is stunned for an hour (Forget, 2500 ticks) with a "*where was I going?*" mote, standing about looking round. A letter says how many. The command's description says so.

Files: Source/PitClock.cs.

### Round 1407 (11 Dec), a bottle down the spring

The hot spring at home has a "Pour a bottle down" gizmo: with a bottle of drink (beer, or anything liquor) set down beside it and not forbidden, one bottle goes down the crack, glug glug, and the pipes knock once (PitLog.springBottles, up to 6 waiting). On the next bathhouse dive, the first diver to reach a pool sees them come bobbing up out of the pipes, still cold, and they lie at the pool's edge (PitBath.Bobbing, once a dive, mem.bottleBobbed).

Files: Source/PitBath.cs, Source/PitLog.cs, Source/PitMapMemory.cs.

### Round 1406 (11 Dec), toffee apples

The candyfloss machine has a second bill, dip toffee apples (OS_DipToffeeApples, cooking): 2 sugarfish from the drowned kitchen, boiled to toffee, and 10 berries make 3 toffee apples (OS_PitToffeeApple). Colonists eat them for joy (0.2, gluttonous), with "had a toffee apple" (+3, a day) from the taste. The old idea dipped hoopla crab claws, but the hoopla crab was redrawn as a penguin, so berries stand in. New art (CesspitArt.py toffeeapple).

Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitToffeeApple.png.

### Round 1405 (11 Dec), the candyfloss machine

A red-and-white fairground cart with a steel spinning drum (OS_PitCandyflossMachine, 1x1 workbench, steel and wood, hidden until the pit bar is unlocked like the steam organ). Its one bill, spin candyfloss (OS_SpinCandyfloss, cooking), turns 4 candyfloss coral into 2 candyfloss (OS_PitCandyfloss): a sweet that colonists eat for joy (0.25, gluttonous), with "had candyfloss" (+4, a day) from the taste. New art for both (CesspitArt.py candyflossmachine, candyfloss).

Files: Source/staged/files/Defs/Cesspit.xml, Source/PitBar.cs, Source/PitFair.cs, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitCandyflossMachine.png, Textures/OpenSeas/Cesspit/PitCandyfloss.png.

### Round 1404 (11 Dec), the key tagged THE MAN-EATER

The cage the man-eater comes out of is now remembered for the dive (mem.manEaterCage, manEaterAt). Half an hour or more later, a diver carrying the keeper's keys within reach of that cage, while the man-eater is hunting within 14 cells of it, rattles its own key in its own door: it goes back in sulking, the door clangs shut and it is gone from the layer (PitMenagerie.Shut). They get "shut the man-eater back in" (+4, OS_PitThought_ShutManEater), once a dive. Also trimmed the mechanics line off the keeper's keys' description.

Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1403 (11 Dec), like a dog

A diver's first feed of the man-eater each menagerie dive now counts toward a run (PitLog.sevenIds/sevenRuns): fed at seven, the run goes up; fed early, it starts again. At three running, that diver is the man-eater's friend for good (PitLog.manEaterFriend) and gets a letter. From then, whenever they are on the menagerie layer, PitMenagerie.Heel calms every man-eater dhole there and jogs it to their side, re-aimed each look, with a "*at X's heel*" mote now and then. A man-eater let out of a cage comes out calm while they are there.

Files: Source/PitMenagerie.cs, Source/PitLog.cs.

### Round 1402 (11 Dec), the look-back pillar

When a diver hears the twelfth and last salt voice, it speaks again, to them: they have heard all of them now, and on the way up, whatever they hear behind them, they are not to look back (PitLog.lookBackId). At their next surfacing PitSalt.Ascending checks the layer they leave: if anything manhunting or hostile is within 15 cells, they came up at a run, heard their name and turned round (PitLog.lookedBackFace). Otherwise they get OS_PitThought_DidntLookBack (+3). The next salt cathedral dive raises a new, shorter pillar near the others with that diver's face, looking over its shoulder (PitSalt.Face, mem.faceStood). It is marked heard, so it says nothing. Not yet.

Files: Source/PitSalt.cs, Source/CesspitDive.cs, Source/PitLog.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1401 (11 Dec), the album of misprints

A stampfish dressed at night now and then (one stamp in five) gives a misprint of one of the ten ordinary designs: printed upside down or in the wrong colours, labelled "(misprint)", worth four times the plain one. Misprints go into a second album of their own (stuck in the same way, counted on their inspect pane); all ten, and the colony has the album of misprints, framed like the first (a letter, and the album-full mood for everyone there). A misprint is never licked onto a bottle note for postage.

Files: Source/PitPost.cs, Source/PitLog.cs, Source/PitBottles.cs.

### Round 1400 (11 Dec), fans forget other games

Bug fix for round 1377. The star's fans were kept in a static list, which outlives a loaded game: load another save within half a game-day and the old game's fans (pawns of a world no longer running) could still be walked about and given jobs. The list now belongs to one game and is cleared as soon as another is loaded. Checked the other static state added lately (the blazing floor's map, old jumbo, the garibaldi and the light-eater): each already resets with its map.

Files: Source/PitStage.cs.

### Round 1399 (11 Dec), staying with the company

A colonist who has given the drowned theatre's house three encores (over any dives) is asked, once, by the whole company on the stage, ghosts and all, to stay for good. It is the player's choice. Stay: they leave the colony for ever (their pack dropped on the stage), everyone at home is proud of them ("one of ours joined the drowned company", +3 for six days), and from then on, whenever the company comes up to the beach (half a season, the gala), they are in the leading part and wave to the colony. Not yet: the company bows and never asks again. Only one colonist can ever join.

Files: Source/PitStage.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1398 (11 Dec), scenery

The drowned company is always short of scenery. A diver in the drowned theatre's house carrying one of the drowned menagerie's painted boards (packed up, in their inventory) is spotted by the prompt mockingbird, who wants it for the third act of something: the company buys it for 90 silver out of the seats' pockets, or 180 for THE SEA SERPENT or THE MERMAID (GENUINE), which they have always wanted (*for the third act!*, a message). Once a dive.

Files: Source/PitStage.cs, Source/PitMapMemory.cs.

### Round 1397 (11 Dec), postage in tickets

A bottle note thrown with no clean drowned stamp in the writer's pocket, but a drowned fair ticket, goes with the ticket pinned to it instead: the post office below takes the fairground's tickets too. It goes first class all the same (the reply in under a day), and the reply comes back with the ticket pinned to it, punched through: ADMIT ONE. Somebody down there went to the fair on it. No stamp comes back for a ticket.

Files: Source/PitBottles.cs.

### Round 1396 (11 Dec), the whole fair again

After the big wheel, the colony's goes at the drowned fairground start counting again: every time its divers have had a go at all five things once more, another carousel horse comes down off its pole for whoever finished (a different colour each time: dapple grey, black and scarlet, white and sky blue...), with a letter. With the big wheel's, the fourth makes a whole carousel's worth, and the letter says the colony could have a carousel of its own round a steam organ.

Files: Source/PitFair.cs, Source/PitLog.cs.

### Round 1395 (11 Dec), the view from the top

The ride to the top of the big wheel (the drowned fairground's finale, round 709) now shows the whole layer: the fog over it lifts at once. And the colony knows the fairground from above ever after: on any later fairground dive with its rare visitor about, a message points straight to it (and unfogs around it), once a dive.

Files: Source/PitFair.cs, Source/PitMapMemory.cs.

### Round 1394 (11 Dec), the escapologist's joke

At night, a diver standing in the doorway of a cage already opened, with an escapologist spiny mouse nearby, may be shut in (one chance in about seven a look): it whisks round behind them, swings the door to and clicks the padlock (*CLICK*, a message). They are stuck for half an hour until it lets them out again; everyone agrees afterwards it was quite funny (a little joy). Once a dive.

Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs.

### Round 1393 (11 Dec), old jumbo goes home

The biggest cage in the drowned menagerie (the first one there) was old jumbo's. Open it while he is lying near it (within eight cells) and he gets up, huffing, goes in, turns round three times on the old straw and lies down, content (*settles in*; he rests there for the rest of the dive). At the door he leaves the painted board that hung over it, OLD JUMBO, and the coins the crowds threw him (30 to 70 silver), for whoever opened it ("let old jumbo home", +4 for three days), instead of whatever the cage would otherwise have held. A letter. Once a dive.

Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1392 (11 Dec), the ideas list caught up

Bookkeeping, so later rounds do not build anything twice. Twelve open ideas for the post office, the drowned fairground and the drowned menagerie had in fact been built long ago (rounds 699 to 718) and were never struck: the framed album, hoopla, the calliope alive, the ghost train, candyfloss for afters, the hall of mirrors, the goldfish growing, the steam organ pipe, the horse beside the organ, the keeper's round, the escapologist (its opening half) and the mermaid. Each is now struck with the round that built it. No code changed.

Files: Design/Cesspit.md.

### Round 1391 (11 Dec), through the dome

Once the whole drowned sky is charted, the observatory's dome stays open a crack, and once a season, some hours into a dive there, something comes down through it, turning over slowly in the water, and settles on the floor near a diver (a message): a lump of a fallen star, still warm, with plasteel, uranium or gold in it; something somebody up there lost (one of the lost property office's finds); or a real falling star, a comet flying fish, that swims off over the floor.

Files: Source/PitStars.cs, Source/PitLog.cs.

### Round 1390 (11 Dec), the conjunction

Twice a season, at noon on the fourth and eleventh days of each quadrum, the orrery brittle stars of the drowned observatory (two or more of them alive on the layer) stop and turn their little brass planets into one line across the floor (*in line*, a message). The lights answer: for an hour the floor is at its brightest by day, exactly as when it blazes (round 1383): the layer lit, and a constellation charted at a glance. Once a dive.

Files: Source/PitStars.cs, Source/PitMapMemory.cs.

### Round 1389 (11 Dec), up like clockwork

A colonist mesmerised by the pendulum sea lily three times (over any number of dives) keeps the drowned clockworks' time ever after (a message the third time). At home, at six every morning on the stroke, if they are asleep and at least half rested, they wake all at once (*tick*) and are pleased with it ("up like clockwork", +2 for the day).

Files: Source/PitClock.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1388 (11 Dec), down the telescope

By day the drowned observatory's floor is too faint to chart, but the first diver of a dive to put their eye to a telescope by day sees past the lights, through the floor as if it were glass, to the layer below: a letter names the place and up to three of its day creatures. It is true: the stratum is picked then and held, and when the party goes down the hole that is where they come out (only the open eye overrides it).

Files: Source/PitStars.cs, Source/CesspitDive.cs (Make), Source/PitLog.cs, Source/PitMapMemory.cs.

### Round 1387 (11 Dec), the comet foretold

The great star chart (all twelve constellations on one sheet) can be read the way the floor is: its inspect pane says which night the next comet flying fish crosses the drowned observatory (tonight, tomorrow night, or in so many nights; a new night is worked out once one passes). With the chart kept on a home map, on that night the first diver to see a comet go by always makes their wish (no one-in-four), and a wish on a foretold comet always comes true; the letter says the chart was right.

Files: Source/PitStars.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml (comp on OS_PitGreatStarChart).

### Round 1386 (11 Dec), the colony from below

The biggest telescope in the drowned observatory (the first one there) is the astronomer's own. Once a dive, when a diver charts at it with the astronomer helping, the astronomer swings the great brass tube round to point up, and lets them look: up through all the crystal water, the colony from underneath. A letter says what they saw at home just then (up to four colonists by name and what each was doing, or asleep, and the weather), and the diver is moved by it ("saw home from below", +4 for three days).

Files: Source/PitStars.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1385 (11 Dec), a coin in thanks

A colonist whose wish on a comet in the drowned observatory came true remembers, the next time they stand on the wishing floor, and leaves a coin of their own on it, face up, "thank you" scratched on it (*leaves a coin*, a message, "said thank you to a comet", +2 for two days). The floor seems to approve: it gives up one more handful that dive. Once per granted wish.

Files: Source/PitWishes.cs, Source/PitStars.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1384 (11 Dec), a studied eye

A colonist who has studied a star chart at home (any constellation) knows how the drowned observatory's floor is read: back at a telescope they chart in two looks instead of four (*knows where to look*). No help when something already makes it quicker (the astronomer, a full moon, the blazing floor). Kept in the Pit Log (chartStudied); charts studied before this update do not count until a chart is studied again.

Files: Source/PitStars.cs, Source/PitLog.cs.

### Round 1383 (11 Dec), the floor blazes

Kill an eclipse sea lion in the middle of its eclipse (its body within ten cells of a telescope) and every light in the drowned observatory's floor comes on at once, brighter than ever (*blaze* at every telescope, a message). For an hour the whole layer is truly lit as if by day (the layer's sky goes to full, pale-gold light), and a constellation can be charted at a glance: one look, at any hour. Once a dive.

Files: Source/PitStars.cs, Source/PitLight.cs, Source/PitMapMemory.cs.

### Round 1382 (11 Dec), the grandfather comes up

A party that winds the drowned clock all the way in one dive, to its third strike, while the grandfather is alive on the layer, has done what nobody has done for him in years: the strike's message says he is watching them. Once the dive is over he comes up out of the cesspit and settles in the shallow crystal water at the beach's edge, for good (a letter). He does not slip away with the surface's day and night, and on every hour he ticks (*tick*; *BONG* at noon). Once a game.

Files: Source/PitClock.cs, Source/PitLog.cs, Source/PitStage.cs (Stays), Source/PitBottles.cs.

### Round 1381 (11 Dec), the proscenium stays

Bug fix for round 1380. The surface's day and night (CesspitFish.SlipAway) quietly sends away any cesspit creature not on the hour's roster when no colonist is within sixteen cells, so the proscenium's curtain jellies would have gone within hours of coming and the row would never fill. After the gala, curtain jellies on the surface are exempt (PitStage.Stays). Also checked: crystal water is wadeable, so they can be placed in it.

Files: Source/CesspitFish.cs, Source/PitStage.cs.

### Round 1380 (11 Dec), the proscenium

After the gala the curtain jellies (golden pheasants) do not all go home. The first evening after it, at six, four of them come up the cesspit again without the company and settle in a row along the crystal water off the beach, a proscenium around nothing (a message). From then on, any evening at six with fewer than four about on the surface, one more comes up to take its place in the row (*takes its place*), so the proscenium stays for good.

Files: Source/PitStage.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/PitMenagerie.cs (Spawn made internal).

### Round 1379 (11 Dec), the token pedlar

Once a dive in the drowned bathhouse, a diver carrying two or more gold tokens is caught up by a pedlar from further down: an old hermit crab the size of a wheelbarrow that wears a shop instead of a shell, drawers and hooks and a striped awning and a little brass bell. It takes nothing but tokens, and sells one thing each visit: a twist of bath salts (2 tokens, three of them), a cake of the matron's own soap (3, on the quiet), or a rummage in its bottom drawer for something the drains brought up (4, one of the lost property office's finds). Options the diver cannot afford are greyed out; "Nothing today" offends it.

Files: Source/PitBath.cs, Source/PitMapMemory.cs, Source/PitLost.cs (Gift made internal).

### Round 1378 (11 Dec), every error heard

A bug hunt. 64 of the cesspit's error guards (Log.ErrorOnce) shared an id with a different guard, some in other parts of Open Seas (the whirlpool with the sushi bar, the smithy with the live fish), so once one had logged, the other's error was swallowed and a broken feature would go quiet without a word. Each now has its own id (81237000 to 81237063); the few that still share one are the same guard for the same feature in two places. New ids start at 81237064.

Files: Source/Cesspit*.cs and Source/Pit*.cs (44 files, the ids only).

### Round 1377 (11 Dec), the star's fans

A visitor who got a signed napkin from a star at the pit sushi bar does not go straight home: for half a day they trail after the star around the cesspit's beach, a few steps behind (*hurries after*, *clutches napkin*). If the star walks into the crystal water to dive, the fan waves them off from the shore, with a message, and the star is glad of it ("seen off by a fan", +3). Fans are held in memory only, so a load forgets them. Also struck the theatre-bar idea as already done by the interval tray (round 1356).

Files: Source/PitStage.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1376 (11 Dec), a recipe for nothing

One recipe card in six (from the drowned kitchen's dressers or the lost property office), while Bank is still waiting out the five days, is for a dish that does not exist: a creature nobody has seen, a method that cannot be done. Bank reads it, is upset (-3 for two days), and goes straight back to the fish: the next imagining is free.

Files: Source/PitImagine.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1375 (11 Dec), the price tag

The parcel scales now price what they weigh: as the needle swings, a row of stampfish sticks itself along the parcel as a price tag, and the diver learns what it would fetch (in the mote and the message) before it goes home. Anything over a thousand silver the clerk sends registered.

Files: Source/PitPost.cs.

### Round 1374 (11 Dec), the broom goes home

Old jumbo's whisker broom, carried down and swept round on the drowned menagerie's own floor, turns up what the sawdust has hidden for years: three to six peanut crabs curled up asleep in it, and a fair ticket dropped on the way from the fairground next door, still good. Once a dive; it still sweeps the filth too.

Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs.

### Round 1373 (11 Dec), called Jumbo

One colonist sweeping with old jumbo's whisker broom day after day (each sweep within two days of the last), seven in a row, takes to talking to it while they sweep, and calls it Jumbo: a message, and from then on its label is "Jumbo (old jumbo's whisker broom)", its inspect line says who calls it that, and every sweep by its namer is "talked to Jumbo" (+2, a day). Named once.

Files: Source/PitMenagerie.cs, Defs/Cesspit.xml.

### Round 1372 (11 Dec), the sideshow at the bar

All eight of the drowned menagerie's painted boards (each a different one, THE SEA SERPENT to THE WORLD'S SMALLEST WHALE) in reach of the sushi bar make it a sideshow: +0.35 stars instead of a single board's +0.1, and its own line in the review ("half the room had come in just to read them all, and stayed to eat"). Struck two stale ideas already built (peanut crabs on the counter, round 717; a board over the bar, round 711).

Files: Source/PitMenagerie.cs.

### Round 1371 (11 Dec), fair night at the bar

A carousel horse (placed), candyfloss coral and a goldfish (in its bag or its bowl), all within reach of the sushi bar, and the bar holds a fair night: +0.2 stars, a line in the review ("a carousel horse by the door... everyone a little giddy"), and the diner has "a fair night at the bar" (+3, a day). Also audited this round, all clean: no save key used twice in any ExposeData, every PitMapMemory and PitLog field is saved, no thought given past its last stage, no social thought given without its other pawn.

Files: Source/PitFair.cs, Source/SushiBar.cs (Afters now gets the diner), Defs/Cesspit.xml.

### Round 1370 (11 Dec), fix: two duplicate thoughts

A def audit. Every OS_Pit and Fish_Pit name the code asks for exists (or is made in code), and every texture, worn and icon path in the defs has its file. But two ThoughtDefs were defined twice, which the game reports as an error and then keeps only one: the steam organ's dance (round 1341) reused the drowned ballroom's "danced together", and the mourning whale's song reused the bowhead's "heard the bowhead sing". Renamed the later ones to OS_PitThought_OrganDance and OS_PitThought_MourningWhaleSong, so all four thoughts work as written.

Files: Defs/Cesspit.xml, Source/PitFair.cs, Source/PitWhaleSong.cs.

### Round 1369 (11 Dec), fix: franked mailbags kept apart

A stacking audit of every stackable cesspit item with saved state. Mailbags (stack 5) had no stacking rule, so a franked bag merged with plain ones lost or spread its mark (and now its collector's value). Franked and unfranked bags no longer stack, and a bag split off a stack keeps its mark. Everything else checked was fine (stamps fixed in round 1363; the rest are stack 1 or stateless).

Files: Source/PitPost.cs.

### Round 1368 (11 Dec), postage paid

A colonist who writes back in a bottle with a clean drowned stamp in their pocket licks it and sticks it on the note: postage paid, first class. The reply comes in a few hours instead of days, and on the corner of the reply is a stamp, one the album hasn't got if there is one (placed by the reader, named in the letter). Cancelled stamps won't do.

Files: Source/PitBottles.cs.

### Round 1367 (11 Dec), the philatelist

Once, some afternoon after the stamp album is full and its frame stands at home, a philatelist turns up at the door with a magnifying glass on a ribbon and offers a fortune for it: 4000 silver, less the more it has faded in the light. A dialog lets the colony choose: sell (the frame goes, the silver is left where it stood) or keep it ("refused the philatelist", +3 to everyone, three days).

Files: Source/PitPost.cs, Source/PitLog.cs, Source/PitBottles.cs, Defs/Cesspit.xml.

### Round 1366 (11 Dec), the album fades in the light

The framed stamp album, stood somewhere bright (sun or lamp, ground light 60% or more), fades slowly: fully pale after sixty days of it, and less to look at (Beauty down by up to 70%). Kept in a dim room it keeps its colours. Its inspect line says how faded it is and when the light where it stands is fading it. It never comes back.

Files: Source/PitPost.cs, Defs/Cesspit.xml (OS_PitStampFrame gets a rare ticker and CompPitAlbumFade).

### Round 1365 (11 Dec), sealed, for collectors

A drowned mailbag, unopened, now sells for more than what's in it: three times its old value (about 180 silver), and a franked one, postage paid after all these years, six times (about 360). Its inspect line says it's still sealed and a collector would give more for it as it is. So: open it for the letters and the parcel, or sell it whole.

Files: Source/PitPost.cs.

### Round 1364 (11 Dec), what a stamp fetches

Each stamp design is now worth what a collector would pay, by its face value: from the plain Drowned Queen and Lighthouse up to two and a half times for the Twelve Constellations, six times for the Last Letter (never issued) and ten times for the misprinted Shark's Shadow. Their inspect lines say so for the two rarities. A cancelled stamp is still worth half of its own value.

Files: Source/PitPost.cs.

### Round 1363 (11 Dec), cancelled stamps

The franking paddlefish franks anything with postage on it, including the stamps in a diver's pocket. By day, a paddlefish near a diver (within its franking reach) carrying clean stamps now and then brings its paddle down on one ("*thump*"): cancelled, labelled so, worth half, still good for the album. A message the first time. A nuisance: keep stamps away from them. Also fixed: a stamp split off a stack kept no design; it now keeps its design and its mark.

Files: Source/PitPost.cs, Source/PitMapMemory.cs.

### Round 1362 (11 Dec), a golden ticket

One fair ticket in fifty comes out gold, with a lucky number stamped on it ("*a GOLDEN ticket!*"), and the fairground's bell rings: it wins the top prize at once, a carousel horse off its pole (minified at the diver's feet), a letter, and "a golden ticket" (+6, three days). It can happen again; every one is another horse.

Files: Source/PitFair.cs, Defs/Cesspit.xml.

### Round 1361 (11 Dec), the organ wakes the early sleepers

Built too close to the bedrooms, the steam organ is a nuisance: while it plays (six to nine in the evening), a colonist asleep within its earshot, and either in its room or within six cells through the walls, is woken by it once an evening ("*groan*") and is "kept awake by the steam organ" (-3, a day). Build it with care.

Files: Source/PitFair.cs, Defs/Cesspit.xml.

### Round 1360 (11 Dec), the matron's favour

A diver who comes up to the bath matron (within 3) with a bathhouse token in their pocket tips her one, the old way ("*harrumph*"). For a day her order holds in the bathhouse even when she isn't in it: nothing hunts there, and anything hunting gives it up. The diver is "in the matron's favour" (+3, a day). One token buys one day; another can be given when it runs out.

Files: Source/PitBath.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1359 (11 Dec), the bathhouse lost-and-found

By the boiler room door there is a wicker basket, LOST PROPERTY on a tin label, with one sock in it. The first diver to warm at the furnace each dive looks in ("*lost property*"). If the colony is keeping odd socks from the launderette, half the time it's the other one of one of them: a pair at last (with the sock drawer if it's the first, and the all-paired check); otherwise it's one more odd sock to keep. Ties the bathhouse to the launderette.

Files: Source/PitBath.cs, Source/PitLaunderette.cs, Source/PitMapMemory.cs.

### Round 1358 (11 Dec), the private pool

When the bathhouse has two pools or more, one is roped off with a red velvet rope, a little brass slot beside it and an enamel plate: PRIVATE POOL, 5 TOKENS (a message the first time). Nobody soaks in it until a diver with five bathhouse tokens in their pockets comes to it by day and pays them in ("*clink clink clink clink clink*"); then the rope drops for the rest of the dive. Its water heals twice as fast as the others, and soaking in it is "the private pool" (+6, half a day) instead of the plain hot bath (the matron's scrubbing still wins).

Files: Source/PitBath.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1357 (11 Dec), a signed napkin

Once a day, when a star of the drowned theatre signs a napkin at the sushi bar, it is a real one (OS_PitSignedNapkin, labelled with the star's name): the diner keeps it in their pocket (or it's left on the counter). A colonist diner gets "a signed napkin" (+2, two days); a visitor takes it home. New art.

Files: Source/PitStage.cs, Source/PitLog.cs, Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitSignedNapkin.png.

### Round 1356 (11 Dec), dishes from a tray at the interval

At the interval (noon), a diver in the house with the colony's sea dishes in their pockets goes along the rows selling them like ices ("*dishes! sea dishes!*"): up to three, at twice their worth, paid in old wet coins (silver) from the seats' pockets. "sold dishes at the interval" (+2, a day). Once a dive.

Files: Source/PitStage.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1355 (11 Dec), the understudy goes on

A diver who walks off the stage by day halfway through their show (two looks or more, no bow) leaves the part spare, and if the understudy is in the house and not hunting, it is up there at once ("*goes on*"), word-perfect, and finishes the show to a standing ovation. The diver is "upstaged by the understudy" (-1, a day). Once a dive.

Files: Source/PitStage.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1354 (11 Dec), the understudy follows the applause home

Applauded in three different dives, the understudy comes up the cesspit once, at ten at night, and stands on the beach by the hole and gives the colony every part it knows. Every colonist awake: "the understudy came up for us" (+4, four days) and some recreation; a letter; and three pots of greasepaint left on the sand. Once.

Files: Source/PitStage.cs, Source/PitLog.cs, Source/PitBottles.cs, Defs/Cesspit.xml.

### Round 1353 (11 Dec), the understudy knows its colours

A colonist who has put on the understudy's greasepaint at home (in the last five days) goes down wearing its own tawny and black. The understudy never hunts them, and the first time each dive it sees them (within 8, in sight) it comes over, stops hunting, "*knows its colours*", and plays a scene with them as one of the company: "a scene with the understudy" (+3, three days) and some Artistic.

Files: Source/PitStage.cs, Source/PitHunt.cs, Source/PitLog.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1352 (11 Dec), the morning paper

A standing ovation on the drowned stage gets a notice. At seven the next morning a drowned newspaper (OS_PitTheatreReview) washes up by the cesspit's hole, soaked but readable: a headline in capitals ("A STAR IS DROWNED", "NOT A DRY SEAT IN THE HOUSE"...), a column about the performer and the play they knew by heart, signed by a lobster. Its label names the performer; its inspect line gives the headline. The performer, if alive, gets "a good notice" (+4, three days). A keepsake. New art.

Files: Source/PitStage.cs, Source/PitLog.cs, Source/PitBottles.cs, Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitTheatreReview.png.

### Round 1351 (11 Dec), the framed season

After the gala (all fourteen programmes collected), the drowned company leaves the whole season on the beach where they played: a framed season (OS_PitSeasonFrame, minified, Beauty 35), the fourteen programmes on red velvet behind glass in a gilt frame, the last one ghost-white. The gala letter says so and points at it. Won, not built. New art.

Files: Source/PitStage.cs, Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitSeasonFrame.png.

### Round 1350 (11 Dec), the play's own audience

A diver who climbs onto the stage by day with a programme on them is putting on that play, and each of the fourteen plays has its own following from another layer: franking crabs for The Barnacle King, towel rays for Whale Overboard!, loofah crabs for The Last Bath of Lady Gristle, tick crabs for A Crab in Every Port, and so on. Two of them come in and take seats in the house ("*takes a seat*"), where they count at the bow like the rest. Never a hunter. Once a dive.

Files: Source/PitStage.cs, Source/PitMapMemory.cs.

### Round 1349 (11 Dec), the understudy steps aside

When a diver sees their own dead among the ghosts on the stage at night, and the understudy is by the stage, it knows that part is taken: it stops, bows to the ghost ("*steps aside*") and goes back into the wings, and the ghost message says so. It won't hunt anyone again that dive (calmed the same way as an applauded understudy).

Files: Source/PitStage.cs, Source/PitMapMemory.cs.

### Round 1348 (11 Dec), a curtain call

A diver who got a standing ovation and stays on the stage after the bow hears the house call for more: each look one of the audience shouts "*encore!*", "*more!*", "*bravo!*" or "*again!*". After three looks they give an encore ("*an encore*"): "gave an encore" (+4, three days), a little more recreation and Artistic, and a message naming the house. Once a dive. Walking off before then starts the count again ("*exits, pursued*").

Files: Source/PitStage.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1347 (11 Dec), the interval bell

At one o'clock the interval is over: a bell rings in the wreck ("*ding-ding*" over the stage) and the golden pheasants go back up. Any diver who was in the house for the interval (had an ice cream) and isn't back within fourteen steps of the stage is glared at by the nearest usherfish ("*glares*"), "glared at by an usherfish" (-1, a day). Once a day.

Files: Source/PitStage.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1346 (11 Dec), a diver who bumps back

When a dodgem porcupinefish bumps a diver with Melee 10 or more, the diver squares up and bumps it back, once a dive. It's a proper contest, won more often the better the fighter: a win stuns the fish and knocks it a tile ("*BONK!*"), a loss sits the diver down for three seconds ("*oof!*"). Either way they laugh about it (+3, two stages, two days).

Files: Source/PitFair.cs, Source/PitMapMemory.cs, Defs/Cesspit.xml.

### Round 1345 (11 Dec), a sea moth hand mirror
A butchered mirror sea moth leaves its polished silver plates set in a driftwood handle (OS_PitHandMirror, PitKeepsakes; art PitHandMirror.png; Beauty 5). Set down at home, a colonist awake within two cells now and then looks in it, once a day each: "checked myself in the hand mirror" (+1), or, for the good-looking (Beauty trait above zero), "admired myself" (+3). The ugly do not look (CompPitHandMirror, in PitFair.cs).
Files: Source/PitFair.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (handmirror), Textures/OpenSeas/Cesspit/PitHandMirror.png.

### Round 1344 (11 Dec), the one in the mirror
In the drowned fairground's hall of mirrors, when one reflection is not the diver (three times in ten), and the colony has dead of its own whom the diver did not dislike, it is one of them, by name: they look well, and smile, and lift a hand. Not only sad: "saw them in the mirror" (+2, three days), and the diver's grief for them eases (PitLost.Soften). With no dead, it is still a stranger (-2), as before (PitFair.TheirDead, Mirrors).
Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1343 (11 Dec), the barker comes for its due
A barker cormorant sees a diver carrying anything won at the drowned fair (fair tickets, a goldfish in a bag, in their pack) from 1.75 times as far, as if they owed it (PitFair.Owed, a factor on the sight distance in PitHunt.Watch). Winning at the fair now has a small cost on the way out.
Files: Source/PitFair.cs, Source/PitHunt.cs.

### Round 1342 (11 Dec), closed for winter
In the cesspit's winter, unless the calliope iguana is on the layer to play, the drowned fairground is shut: no carousel rides, no hoopla, no dodgems, no hall of mirrors. Only the ghost train runs, at night. A message once a dive says so: the lights out, the shutters down, frost-white silt on the horses' saddles (PitFair.Tick; PitMapMemory.toldFairWinter).
Files: Source/PitFair.cs, Source/PitMapMemory.cs.

### Round 1341 (11 Dec), a dance to the steam organ
Once an evening, while the steam organ at home plays (six to nine), two colonists awake and free within its earshot now and then take each other's hands and dance a turn: a social memory each way, "danced with me to the steam organ" (OS_PitThought_OrganDance, +8 opinion, +3 mood, ten days), and a message (Building_PitSteamOrgan.Dance).
Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1340 (11 Dec), a whole tune
When the calliope iguana plays a whole tune in the drowned fairground, a diver on a carousel horse then (within a step and a half of one) has "rode the carousel to a whole tune" (+5, three days), with a message; and everyone who heard it is "humming the fairground tune" for a day after (+1) (PitFair.Calliope). The social version of the humming was left out: one thought each is enough.
Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1339 (11 Dec), a goldfish funeral
Years on (between 120 and 240 days after it was won, two to four years, fixed by the bowl), a bowled goldfish dies of old age. The colony holds a little funeral: a letter, every colonist on the map "a goldfish funeral" (+1, two days), and its winner "my goldfish died, of old age" (-2, three days). The bowl stays, empty, and says so on inspect; no more bubbles, greetings or looking at the other bowl (Building_PitGoldfishBowl.OldAge, gone).
Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1338 (11 Dec), too cold, too hot
A fairground goldfish still in its bag, lying somewhere at or below freezing or at forty degrees and above for about an hour running (ten rare ticks), dies: a message names it, and whoever won it at hoopla is sad ("the fairground goldfish died", -3 for three days). Carried in a pack it is safe; a bowl is safe (CompPitGoldfish.Died).
Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1337 (11 Dec), good morning, goldfish
Between six and nine in the morning, a colonist awake within five cells of a goldfish bowl, in its room, says good morning to it ("morning, Big Steve" over them), once a day each: "said good morning to the goldfish" (+1, half a day). And two goldfish bowls in one room: the fish look at each other now and then ("*looks at Goldie*"), and each bowl's inspect line says so (Building_PitGoldfishBowl.TickRare, Other).
Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1336 (11 Dec), the dead-letter office
At the start of a dive into the sea's post office a door marked DEAD LETTERS stands by a wall (OS_PitFeature_DeadLetterDoor, three variants of new art). It is locked (a message the first time a diver tries it): it opens, to a diver who stays at it two looks, once a dive, while the postmaster is on the layer and up (he has the key), or at night when there is no dead-letter ray alive on the layer. Behind it, the letters whose answers never came: two handfuls of drowned letters (perhaps one to a colonist by name) and an unopened mailbag, with a letter (PitPost.DeadLetters; PitPost.SpawnByWall now shared with the scales).
Files: Source/PitPost.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (feature DeadLetterDoor), Textures/OpenSeas/Cesspit/Features/DeadLetterDoor/.

### Round 1335 (11 Dec), the parcel scales
The scales the post office's description always spoke of are there now: at the start of a dive a set of brass parcel scales stands by a wall (OS_PitFeature_PostScales, three variants of new art). A diver who stands at them two looks, once a dive each, sets the heaviest thing in their pack on them (not medicine, drugs or food), a stamp mudskipper sticks itself on for the postage, and the post office sends it home: it is lying by the cesspit's hole on the beach (PitPost.Scales; PitMapMemory scalesPlaced, scalesNear, posted). With nothing to post, a message says so.
Files: Source/PitPost.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (feature PostScales), Textures/OpenSeas/Cesspit/Features/PostScales/.

### Round 1334 (11 Dec), a parcel with my name on it
When a drowned mailbag is opened, one parcel in three is addressed, in faded ink, to somebody with the same first name as one of the colonists there ("For <name>, to be kept until called for"). It is not the same person, and that colonist goes very quiet: "a parcel with my name on it" (+2 for two days) (CompUseEffect_PitMailbag, PitPost.AddressedOdds).
Files: Source/PitPost.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1333 (11 Dec), franked
By day in the sea's post office, a franking paddlefish that comes within two cells of a drowned mailbag, lying on the floor or carried by a diver (inventory or in hand), brings its paddle down on it: franked (CompPitMailbag, shown on inspect; a message). A franked bag, opened, gives twice the coins, a second parcel, and a drowned stamp for the album (PitPost.Frank, PitPost.MakeStamp, CompUseEffect_PitMailbag).
Files: Source/PitPost.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1332 (11 Dec), the sea's handwriting
At night in the sea's post office, an inkwell fanworm now and then leaves a line of its looping writing on the floor behind it (OS_PitSeaHandwriting, a filth that stays till mopped; at most eight at once; art PitSeaHandwriting.png). A diver who comes within two cells of one, day or night, reads it, once a dive each (PitMapMemory.readHand): a line out of somebody's letter, copied by the sea from memory, in a message, and "read the sea's handwriting" (+1) (PitPost.Handwriting).
Files: Source/PitPost.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (seahandwriting), Textures/OpenSeas/Cesspit/PitSeaHandwriting.png.

### Round 1331 (11 Dec), a fortune that comes true
Two of the inkwell fanworm's fortunes are now kept until they happen (PitLog.fortunes). "You will sleep like a stone": the next time that colonist is asleep in a bed at home (hourly, PitPost.Fortunes, from PitBottles), they wake fully rested, "it came true" (+3), and a message. "Mind the stairs": the next time they go up or down a layer of the cesspit (PitPost.Stairs, from CesspitDive), they miss a step and bark a shin (a small blunt hurt to a leg), and a message.
Files: Source/PitPost.cs, Source/PitLog.cs, Source/CesspitDive.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1330 (11 Dec), a barnacle mobile over the bed
A butchered barnacle mobile leaves its driftwood bar, barnacles and all (OS_PitBarnacleMobile, PitKeepsakes; art PitBarnacleMobile.png). Set down indoors within a step and a half of a bed, at night it turns, and whoever is asleep in that bed rests faster (about a fifth of a night's sleep extra over a night), so they wake rested and early: "a mobile over the bed" (+2) (CompPitMobile, in PitNursery.cs). Also: the rocking horse's description no longer speaks only of the toyshop (it now stands in the nursery too) and lost its mechanics paragraph.
Files: Source/PitNursery.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (barnaclemobile), Textures/OpenSeas/Cesspit/PitBarnacleMobile.png.

### Round 1329 (11 Dec), the nursery's rocking horse
At the start of a dive into the drowned nursery, a rocking horse (the toyshop's feature, OS_PitFeature_RockingHorse) stands among the cradles. Once a dive a diver who stays at it three looks climbs on (recreation, "rode the rocking horse" +4). By day the cradles only creak along. At night every cradle in the room rocks with it at once: each counts as rocked (towards the nursery sleeping), and the lullaby comes out of the rider, so everything within earshot sleeps for an hour (PitNursery.Horse; the toyshop's horse fields in PitMapMemory serve, the nursery being its own layer).
Files: Source/PitNursery.cs.

### Round 1328 (11 Dec), the matron's soap
Once the bath matron has come up the beach spring's pipe, she keeps count (PitLog.bathedLast: the last hot bath of each colonist, in the spring, a bathhouse pool or a salt soak). A colonist fifteen days without one, asleep in their own bed between one and four in the morning, wakes to a bar of her soap beside it and a wet footprint (Building_PitHotSpring.Soap, one a night; then she gives them another fortnight). The soap (OS_PitMatronSoap, art PitMatronSoap.png) can be used for a proper wash: "washed properly" (+4 for a day), and it counts as a bath.
Files: Source/PitBath.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (matronsoap), Textures/OpenSeas/Cesspit/PitMatronSoap.png.

### Round 1327 (11 Dec), fresh flowers on the grave
The day a dead colonist's lost thing is first found lying on their grave is remembered (CompLostThing graveDay, saved). Every year after, on that day, in the morning, there are fresh flowers on the grave nobody put there: a posy of white sea-pinks, still wet, with sand on the stems (OS_PitGraveFlowers, beauty 12, wilts; art PitGraveFlowers.png), and a message (PitLost.Flowers, from the hourly Graves).
Files: Source/PitLost.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (graveflowers), Textures/OpenSeas/Cesspit/PitGraveFlowers.png.

### Round 1326 (11 Dec), a lost umbrella worn as a hat
One find in eight off the lost property office's shelves (and from the unclaimed walrus, which shares the pool) is an old black umbrella with its handle sawn short and a strap fixed on (OS_PitLostUmbrella, headgear, Overhead layer; icon PitLostUmbrella.png, worn art PitUmbrellaHat_*.png with the brown paper tag still on a rib). Whoever wears it never gets "soaking wet" from the rain (PitLost.Wet_Pre, a prefix on MemoryThoughtHandler.TryGainMemoryFast / TryGainMemory that refuses SoakingWet).
Files: Source/PitLost.cs, Source/Cesspit.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (lostumbrella), Source/AudioGen/cloud/PitWornArt.py (umbrellahat), Textures/OpenSeas/Cesspit/PitLostUmbrella.png, Textures/OpenSeas/Cesspit/Worn/PitUmbrellaHat_*.png.

### Round 1325 (11 Dec), a towel ray brought home
A tame towel ray at the sushi bar (the colony's own, alive within the bar's reach) or one in a fish tank beside it hands every diner a warm towel before the meal: "a warm towel" over them, OS_PitThought_TowelAtTheBar (+2 for a quarter day), and +0.15 star in the review. The live one goes over to the diner first (PitBath.TowelAtBar, hooked into the sushi bar's review).
Files: Source/PitBath.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1324 (11 Dec), the bogey frogfish's teeth
The bogey frogfish of the drowned nursery, butchered, leaves 2-3 of its long hooked teeth (OS_PitBogeyTooth, art PitBogeyTooth.png, a tooth with red thread round it). Put one in a room, under a pillow or on the sill, and whoever is in that room is never afraid of the dark there: the vanilla dark-room mood is switched off (PitGlow.BogeyTooth, in the same ThoughtWorker_Dark postfix as the light-eater's eyes). Also struck 21 stale nursery and post-office ideas already built in rounds 679-697.
Files: Source/PitKeepsakes.cs, Source/PitGlow.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (bogeytooth), Textures/OpenSeas/Cesspit/PitBogeyTooth.png.

### Round 1323 (11 Dec), moon-viewing sushi
A moon shell (round 677) set out within a sushi bar's reach, at night on the three nights the drowned moon is full (PitStars.Full), and the diners linger over their plates to look at it: +0.25 to the review, "moon-viewing: a full moon shell set out on the counter, and nobody in any hurry to finish" (PitStars.MoonViewing, added to the bar's drowned-stars hook, Dining). Waxing or waning, it is only a shell.
Files: Source/PitStars.cs.

### Round 1322 (11 Dec), a planetarium in the bedroom
Star charts (round 671) of all twelve drowned constellations, or the great star chart (round 679), in the room where a colonist has their bed: they sleep under the drowned sky, +4 for as long as it is so (new situational thought OS_PitThought_Planetarium, ThoughtWorker_PitPlanetarium in PitStars.cs, counting distinct constellations among the charts in the bed's room). A bedroom gallery to go with the bar's planetarium.
Files: Source/PitStars.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1321 (11 Dec), a tick timer by the stove
A tick crab timer (round 666) set down within about four steps of the stove or counter a cook is working a bill at keeps them in time, click by click: cooking speed x1.1 while they work there (new StatPart_PitTickTimer on CookSpeed, added at startup with the other stat parts; the stat's explanation names it). So the timers are useful in the kitchen as well as at the bar.
Files: Source/PitClock.cs, Source/Cooking.cs.

### Round 1320 (11 Dec), riding the walrus down
With the unclaimed walrus claimed and living in the beach's crystal water (round 636), a colonist in the whirlpool has a second button beside "Dive into the cesspit": "Ride the walrus down" (CesspitDive.RideButton). The selected party holds on to it and goes straight down to layer 3, past the first two, made fresh as any first layer is (Dive now takes the layer to start in). It is offered once the colony has been to layer 3 before, not while a party is already down, and once every three days (PitLog.walrusRode, saved; the button says how long it is resting). The way back up is one layer at a time, as ever; the button's tooltip gives the diver's air and pressure at layer 3.
Files: Source/CesspitDive.cs, Source/PitLog.cs.

### Round 1319 (11 Dec), the blight unhappens
Hourglass sand (round 663) now also works on a field: a pinch poured out where it lies takes back the blight on every plant within about five steps, as if it had never come (each plant's Blight thing is removed, so it stops spreading from there; "*the blight unhappens*" and a message). It can be used for either reason, wounds less than an hour old on the one pouring or blight close by, and does both when both are there. Its use label and description say so.
Files: Source/PitClock.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1318 (11 Dec), the cogfish come up
The cog music box (round 668), wound and left playing on the cesspit's beach within twelve steps of the crystal water, is heard all the way down in the drowned clockworks. Once a winding, some hours in (after three hours, a small chance each rare tick), the cogfish come up: the crystal water by the box splashes and clicks ("*click, click, click*"), they turn round in time to the tune, and they leave one to three brass cogs on the sand when they go (OS_PitCog, placed off the water). Everyone awake within twelve steps who can see the water is delighted (+4 for a day, "the cogfish danced to the music box"), and a message. Rewinding the box lets them come again (Building_PitMusicBox.Cogfish, cogsCame saved).
Files: Source/PitClock.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1317 (11 Dec), the diva on the beach
Once a year, on the day of the colony's first duet with the diva (PitLog.duetDay, set by the duet; divaYear the last year she came), when one of her partners is awake on the cesspit's beach map at dusk to sing her song, she hears it all the way down and comes up to answer: she rises out of the crystal water near the hole (a great splash, "*the diva sings*"), sings it back through once, and goes down again. Everyone awake on that map is moved (+8 for three days, "the diva came up to sing"), and a letter says she will come again on that day as long as somebody sings her song. Older saves start counting from the first dusk song after this round (PitStage.DivaRises, from Dusk).
Files: Source/PitStage.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1316 (11 Dec), in harmony
The diva's song at dusk (round 652) can now be sung in two voices: when a second colonist who sang with the diva is awake within twelve steps of the one who starts it, they take the other part ("*takes the other part*"). The song then carries eighteen steps instead of twelve, everyone who hears it gets "heard the diva's song in two voices" (+6 instead of +3), and the two singers are glad of it too (+5, "sang the diva's song in harmony"). The first time, a message (PitLog.harmonyTold).
Files: Source/PitStage.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1315 (11 Dec), the ghost light
The ghost-light fennec of the drowned theatre, butchered, gives up the bare bulb it carried about the stage at night (new item OS_PitGhostBulb, PitKeepsakes). With 15 steel it makes a ghost light (new building OS_PitGhostLight, Furniture, minifiable, Beauty 6): the bulb in a wire cage on a tall black pole, as a theatre leaves one burning on the empty stage. It needs no power and it burns only at night, from seven in the evening to five in the morning, a pale warm white, radius 8 (new CompPitNightGlower, a CompGlower lit only at night, PitStage.cs). Art for both.
Files: Source/PitStage.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (ghostbulb, ghostlight), Textures/OpenSeas/Cesspit/PitGhostBulb.png, PitGhostLight.png.

### Round 1314 (11 Dec), the steam eel in the spring
The beach hot spring (round 647) gets a night visitor: late (nine at night to four in the morning), about one night in most, a steam eel comes all the way up the pipe from the drowned bathhouse and puts its head out of the spring in a cloud of its own breath (smoke, a splash, "*hsssss*"), looks round, and goes back down (Building_PitHotSpring.SteamEel, a chance each rare tick, once a night, saved). Every colonist awake within ten steps who can see it is glad of the visit (+3 for a day, "the steam eel came up"); the first time, a message (PitLog.steamEel). Also struck 15 stale ideas of the drowned theatre, the clockworks and the observatory, built in rounds 651 to 677.
Files: Source/PitBath.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1313 (11 Dec), the lost and found sign
A curator's label and a claim-ticket stub can be made into a sign for the bar (new building OS_PitLostFoundSign, Furniture: 10 wood, 1 curator's label, 1 ticket stub; Beauty 18; with art, a brass LOST & FOUND label over a pinned stub on a little board on a post). In reach of a sushi bar it keeps the coat check running as a loose stub does (PitLost.Stub now counts it), so the stub is not lost by building it. Also struck 23 stale ideas from the lost property office and the drowned bathhouse, built in rounds 637 to 648.
Files: Source/PitLost.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (lostfound), Textures/OpenSeas/Cesspit/PitLostFoundSign.png.

### Round 1312 (11 Dec), kept by a friend
A dead colonist's lost thing, claimed with a ticket (round 631), need not go on the grave: set down in the bedroom of somebody who was fond of them (the room's bed is theirs, opinion 20 or more), it is kept. The first time they are in the room with it (checked hourly with the graves), their grief eases as it does at the grave (what is left of it halved, PitLost.Soften), they are glad to have it (+4 for five days, OS_PitThought_KeptTheirThing), and a message says it is on the shelf by their bed. Once a colonist, in the same list as those comforted at the grave.
Files: Source/PitLost.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1311 (11 Dec), a standing ovation
The impresario's encore (round 620) now has a top: the third curtain call of one encore (a show served on the encore night, round 622; counted in ReviewerWorld.encoreCalls, reset when an encore is booked, saved) and The Limelight prints a second review, which it never does: a letter with one of three lines, the bar's reputation +4, and the bar's host +6 for four days ("a standing ovation"). Once an encore.
Files: Source/Reviewers.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1310 (11 Dec), the curator knows them
The last exhibit, taken back down to the upturned aquarium, does not need the curator's long look. As soon as the curator ray comes within six steps of them it knows them (PitAquarium.Known, before the ordinary inspection): it gives them back their old label, green with age (a new brass plaque at their feet, "what it was given, through the glass, at noon"), and every fish on the layer that does not hunt leaves what it was doing and comes to look. A letter, "The curator knows them", with the label ("THE LAST EXHIBIT. Returned."); +6 for four days; and they are the labelled diver for the rest of the dive, so the fish keep coming to them first.
Files: Source/PitAquarium.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1309 (11 Dec), a wall of labels
The curator's labels at the bar (round 625) now add up: with labels for three or more different people in reach of one sushi bar, the bar itself is labelled in the curator's hand, "Sushi bar, land-dwelling, still in use", and the whole room is an exhibit. The review is half a star better instead of a quarter, names the labels along the wall, and the diner is glad to have been part of it (+3 for a day, OS_PitThought_WallOfLabels). One or two labels are as before. PitAquarium.Plaque now takes the diner.
Files: Source/PitAquarium.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1308 (11 Dec), a stranger's wish
One handful in five off the wishing floor that has no blank coin in it has a stranger's coin instead (new item OS_PitStrangerCoin, with art: bright silver, a hole punched for a string, a wish scratched across it): from a settlement the colony knows (any faction that is not hidden, not the player and not a permanent enemy), named on the coin with a wish of its own ("that the rain comes to (place) before the harvest", "that my son comes home", "that she says yes"...). Its label and inspect line say whose. Thrown back into the crystal water from the cesspit's beach, wishing their wish for them, it is granted: a letter, and that faction's goodwill +8, though nobody there knows why. If the faction is gone, the letter says so. PitWishes.Stranger, CompStrangerCoin, CompUseEffect_PitStrangerCoin.
Files: Source/PitWishes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (strangercoin), Textures/OpenSeas/Cesspit/PitStrangerCoin.png.

### Round 1307 (11 Dec), hold still for the penny shark
The penny shark hunts by the jingle of pockets as much as by sight, and every diver on the wishing floor has pockets full of it. A diver who is standing still (not walking, not downed) is not seen by a penny shark at all (PitWishes.Still, a sight factor of 0 in PitHunt.Watch); walking, they are seen as before. The first time in a dive that one holds still within earshot of a shark, "*holds still*" floats up. So when the rattling comes nearer, stop. Also struck 21 stale ideas of the upturned aquarium and the lost property office, built in rounds 624 to 636.
Files: Source/PitWishes.cs, Source/PitHunt.cs.

### Round 1306 (11 Dec), the menu board takes the dishes' light
The pit menu board (round 1239) now ticks (rarely) and looks at the glowing pit dishes lying on its map: its ink lights up in the colour of whichever creature's light is most in stock (counted by stack; PitGlow.LightOf), so a counter stocked with firefly squid turns the board blue and a run of ember dishes turns it orange. With none, it goes back to its own blue-green. The inspect pane adds whose light it has taken. The light-eater's dish is not counted (it has no light to give).
Files: Source/PitInk.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1305 (11 Dec), the penny shark's stomach
While the colony's own wish is down the well (round 619), one penny shark in three that is butchered has swallowed it on its way down to the wishing floor: among the coins in its stomach is the thrower's coin, with their wish on it. The well's odds hold (three times in four the wish comes true at home, the thrower +8; otherwise the butcher keeps it for luck), and the wish is no longer waiting on the floor. PitWishes.Swallowed, called from PitKeepsakes when a penny shark is butchered; Grant now takes its opening line.
Files: Source/PitWishes.cs, Source/PitKeepsakes.cs.

### Round 1304 (11 Dec), squinting by day
The light-eater's eyes cut both ways. Out under the open sky in bright daylight (ground glow 70% or more, not roofed, not on a cesspit layer), a colonist with the light-eater's eyes squints (new hediff OS_PitSquinting: sight -25%, a few seconds at a time and renewed while they stay in the sun; -3, "the sun is too much"), so they work slower up there; back down in the cesspit they are at home in the dark (+3, new ThoughtWorker_DarkBelow). The check is a new comp on OS_PitLightEaten (HediffComp_Squint, PitGlow.cs).
Files: Source/PitGlow.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1303 (11 Dec), the salt dream
Salt-baking a rare visitor: when the fish of a salt-baked pit catch (CompDish.fish) is one of the cesspit's rare visitors, the crust keeps something of it. Whoever eats it carries a salt dream (new hediff OS_PitSaltDreaming with HediffComp_SaltDream, which keeps the creature and its home layer, saved), and the next time they are asleep it goes home and takes them with it: a letter, "A dream of (the layer)", with the layer's own description, and +5 for two days ("dreamt of where it came from"). Then the dream is gone. So a rose window ray baked in its own cathedral's salt sends the diner back to the salt cathedral for a night.
Files: Source/PitSalt.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1302 (11 Dec), Wil and Wenna Draye
The two pillars that stand together. Once Wil Draye's pillar has spoken (the eleventh voice), the next salt pillar a diver listens to is his sister Wenna's, beside him, and she argues: it was him, Mother called down the well and he turned to answer, and she turned to stop him. Then she asks the colony to say which of them looked back first (a dialog, three answers). Whoever is believed laughs through the salt and lets a handful of cathedral salt (six) fall at the diver's feet, and the other goes quiet; "you turned round together" quiets them both, they say "yes" at once, and the diver is glad of it (+3 for three days). The verdict is kept in the Pit Log (draye). Older saves meet Wenna the next time Wil's voice comes round.
Files: Source/PitSalt.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1301 (11 Dec), the brine shark's bite salts shut
The brine shark's saw is toothed with salt, and its bite cures: every bleeding wound on whoever it bites that is not yet tended is packed shut by the salt (tended, roughly, at 25 to 45 percent), and "Salted shut" floats up. But the salt is in them: a day of salt thirst (new hediff OS_PitSaltBitten: hunger a quarter faster, -4 mood through a hediff thought, OS_PitThought_SaltBitten; a second bite starts the day again). So in the salt cathedral at night the hunter that bites is the one that does not kill by bleeding, and a bitten diver comes up thirsty, not pale. Also struck 21 stale duplicate ideas (salt-baked dishes, the impresario and encore, glowing plates, the lantern supper, the light-eater's dish and eyes, rattles, curtain calls, the curator's label, the pillar voices), all built long ago.
Files: Source/PitWays.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1300 (11 Dec), the empty jar
One pickle jar in six from the drowned kitchen is empty: clear brine smelling of dill, under a label whose name has run in the damp and a season that is not one of the four. A letter says so. The colony then holds a promise (CesspitDive.promised, saved), and the next layer it goes down to whose biome has a rare visitor is made with that visitor in it, as the phoenix is for the lava. Only one promise is held at a time; jars opened while one is pending are ordinary.
Files: Source/PitKitchen.cs, Source/CesspitDive.cs.

### Round 1299 (11 Dec), the pale cook's ladle
Once a game, the pale cook (round 608) leaves its ladle behind: one time in three for a diver it lets stand beside it, else one morning in a hundred when nobody went near. A letter says so. Kept within a sushi bar's decor reach, every plate served there is the better for it: half a star for a dish of a cesspit creature ("served with the pale cook's ladle, as it was meant to be"), a quarter for anything else. Art: a long bone-pale ladle with a little stock and a wisp of steam. Stale kitchen ideas (rounds 607 to 609) struck as done.
Files: Source/PitKitchen.cs (LeaveLadle, LadleStars), Source/PitLog.cs (ladleLeft, saved), Source/BarProgress.cs (PaleLadleNear), Source/SushiBar.cs (the review), Source/staged/files/Defs/Cesspit.xml (OS_PitPaleLadle), Source/AudioGen/cloud/CesspitArt.py (paleladle), Textures/OpenSeas/Cesspit/PitPaleLadle.png. ErrorOnce 81224516.

### Round 1298 (11 Dec), a pen-friend below
Every note a colonist throws down the well adds to a hidden hediff; from the third it shows as "writes to the deep" (a short flavour description, never cured). A pen-friend's replies come back sooner (one to two days instead of two to four), and when one comes up they are glad of it (+6 for three days, "a letter from my pen-friend below"). The note's message says so the first time.
Files: Source/PitBottles.cs (writerPawn, saved; the throw; the reply), Source/staged/files/Defs/Cesspit.xml (OS_PitPenFriend, OS_PitThought_PenFriendReply). ErrorOnce 81224515.

### Round 1297 (11 Dec), a quest by bottle
Every third reply from below ends with a request in a different ink: a hot dinner with gravy, two bottles of beer for the bell-ringers, cloth for curtains, chocolate for the hatchlings, or herbal medicine for a cough. Left on the cesspit's beach within three cells of the crystal water, once it is all there it slides in and goes straight down (a message). A day later a red-sealed reply comes back with thanks in the margin and gold and two sea pearls on top of its usual gift. One request at a time; an open one stays open.
Files: Source/PitBottleAsk.cs (new), Source/PitBottles.cs (fields, saved; the check; the reply's thanks and ask). ErrorOnce 81224513, 81224514.

### Round 1296 (11 Dec), Letters from the Well
The bottle that completes the set (the last of the old divers' notes read for the first time) is the last: whoever reads it binds every note into a book, Letters from the Well, put down beside them packed to be placed, and the letter says so. It stands open on a little stand with a green bottle beside it (art): beauty 10, and a quiet recreation for whoever sits beside it and reads, as the guest book is. Once a game.
Files: Source/PitBottles.cs (bound, saved), Source/staged/files/Defs/Cesspit.xml (OS_PitLettersBook, OS_ReadLettersBook job and joy giver), Source/AudioGen/cloud/CesspitArt.py (lettersbook), Textures/OpenSeas/Cesspit/PitLettersBook.png.

### Round 1295 (11 Dec), the drowned reviewer and the pitch caviar
Caviar on the side (round 603) now knows the drowned reviewer: offered pitch caviar, they push it away untouched ("it tasted, they said, of the tar they drowned in"), the jar is not used, and the plate is half a star worse for it. The egg mother's gold roe they eat as anyone does, and it is still served first. Two stale ideas (caviar service, roe hatching) struck as done in round 603.
Files: Source/PitFeast.cs (Caviar with the diner), Source/SushiBar.cs (the call).

### Round 1294 (11 Dec), the bone xylophone
The bone choir now feeds the stage. A chorister butchered gives two or three singing bones (hollow, ivory, with holes worn by the current), and twelve of them with some wood build a bone xylophone on the Recreation tab: the best of the stage instruments (+15%), with its own voice (struck hollow bone, quick bright notes in the old scale) and its own art. Since killing a chorister mid-song breaks a concert (round 1287), the bones are best taken between songs.
Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitSingingBone), Source/staged/files/Defs/BarStage.xml (OS_StageBoneXylophone, OS_Stage_BoneXylophone), Source/AudioGen/cloud/StageArt.py, Source/AudioGen/cloud/StageAudio.py, Textures/OpenSeas/Cesspit/PitSingingBone.png, Textures/OpenSeas/Cooking/StageBoneXylophone.png, Sounds/OpenSeas/Bar/BoneXylophone1-2.wav.

### Round 1293 (11 Dec), the band on the books
Every musician in a bar's band is staff now and drawn into the day's wages with the host, apprentice and waiter. The bar's and the stage's inspect panes name who is playing what ("Ann on the taiko drum, Bo on a battered shamisen of their own"), and the bar's says which band members are off the stage and why (asleep, eating, resting, drafted, down, away, on the way).
Files: Source/BarMoney.cs (WageStaff), Source/BarStage.cs (Lineup, Offstage).

### Round 1292 (11 Dec), the concertgoers
A new kind of party for the sushi bar: two to four concertgoers, who only come to a bar with a music stage (mostly of an evening, more often the more musicians it has). Their arrival message says whether the stage is playing, or that it is quiet and they will want somebody on it before their plates come. They are the one diner who expects music: served while the stage plays, the stage's stars count half again for them ("having come for the music and got a fine performance"); served with the stage quiet, they mark the bar down a star and a half. Everybody else still loses nothing without music.
Files: Source/BarParties.cs (Concert kind, weights, size, arrival), Source/BarStage.cs (concertgoers, saved; StageStars by diner), Source/SushiBar.cs (the review).

### Round 1291 (11 Dec), the instruments' voices
Each stage instrument has a voice of its own, two phrases each, synthesised in the old five-note scale: the taiko's don and ka (a falling low thud, and the stick on the rim), the koto's plucked arpeggios with a pressed, bending note, the shakuhachi's breathy notes that slide up into pitch, the biwa's buzzing low strings (its sawari) and the conch's long horn call. The stage plays one of its players' instruments in turn (three times in four, else a shamisen tune); while the bar's own musician plays the bar's tunes, only the other instruments join in.
Files: Source/AudioGen/cloud/StageAudio.py (new), Sounds/OpenSeas/Bar/Taiko1-2, Koto1-2, Shakuhachi1-2, Biwa1-2, Conch1-2.wav, Source/staged/files/Defs/BarStage.xml (five SoundDefs, sound on each instrument), Source/BarStage.cs (Voice, the stage's tick).

### Round 1290 (11 Dec), stage instruments
Five instruments to build on the Recreation tab (after Fine dining), each with a quality and its own art: the taiko drum (wood, leather), the koto (wood, cloth; lifts the playing 12%), the shakuhachi (wood; 5% less, but cheap), the biwa (wood, leather; +5%) and the conch horn (wood, tide shells). Built on or beside a music stage, a player takes one up; the pawn's report says what they are doing ("beating the taiko on the stage"). Different instruments together lift the performance (round 1289).
Files: Source/staged/files/Defs/BarStage.xml, Source/BarStage.cs (StageInstrument.doing, sound; the report), Source/AudioGen/cloud/StageArt.py, Textures/OpenSeas/Cooking/StageTaiko.png, StageKoto.png, StageShakuhachi.png, StageBiwa.png, StageConch.png.

### Round 1289 (11 Dec), the music stage (user request)
A new zone on the Zone tab, the music stage. Guests, diners and other pawns not of the colony path round it (a path cost on its cells for their paths only). Right-click it with a colonist selected to "Start playing on" it, and again to "Stop playing". Colonists with a passion for art, or Artistic 6 or more, also play on stages now and then for recreation (a new joy kind, music), with or without an audience. A sushi bar's "Musicians" button now takes any number of musicians; with a stage in the bar's room or within 14 cells, they play on it from being picked until unassigned, like the waiter, stepping away only to eat, sleep or rest a wound. With no stage the first musician plays by the bar of an evening as before. Players take a free instrument on or beside the stage (the shamisen, any game or mod instrument building), else a battered shamisen of their own. The performance's standing comes from the players' Artistic and passion, instrument quality, how many play together and how many kinds of instrument. Everybody within 12 cells (same room, or both outdoors) gains recreation and a mood (+1 to +10 by standing); players learn Artistic. Diners don't expect music, but a performance adds up to 1.25 stars to a review and makes them more patient. Art: the Zone tab button.
Files: Source/BarStage.cs (new), Source/SushiBar.cs (hooks: scribe, BarTick, MusicNow, CallMusician, patience, review, inspect, the Musicians button), Source/staged/files/Defs/BarStage.xml (new), Source/staged/files/Patches/BarStage.xml (new), Source/AudioGen/cloud/StageArt.py (new), Textures/OpenSeas/Cooking/MusicStage.png. ErrorOnce 81224505 to 81224512.

### Round 1288 (11 Dec), the eye weeps
Kill a lid crab on the open eye and the eye weeps where it lay: five to eight tearfish well up out of the floor round the body, among puddles, with a message. It stops making more once 24 tearfish are on the layer. Two stale ideas (the 14 pieces answered, the pupil) were struck as done in rounds 601 and 602.
Files: Source/PitEye.cs (Weeps), Source/FishSwim.cs (FishPawn.Kill hook). ErrorOnce 81224504.

### Round 1287 (11 Dec), the concert broken
Kill a chorister while the bone choir is singing and the song stops dead. The concert ends there and then, the other choristers sprint away from the body, and every creature on the layer that hunts by sight (all but the choirmaster) turns on the divers together, with one threat message. The hush was the only thing holding them back.
Files: Source/PitChoir.cs (Broken), Source/FishSwim.cs (FishPawn.Kill hook). ErrorOnce 81224503.

### Round 1286 (11 Dec), the choirmaster's baton
A butchered choirmaster angler leaves its lure (PitKeepsakes): the choirmaster's baton (OS_PitChoirBaton), a slender white bone on a dried stalk. Kept within reach of a sushi bar (as the bar's other things are), it sways in time when the musician plays, and diners wait 12% longer again while the music is on (BarProgress.BatonNear, in MusicPct); the bar's inspect pane names it beside the musician. Its own art. Not tested in the game.
Files: Source/PitKeepsakes.cs, Source/BarProgress.cs, Source/SushiBar.cs (MusicPct, inspect), Defs/Cesspit.xml (OS_PitChoirBaton), CesspitArt.py choirbaton, Textures/OpenSeas/Cesspit/PitChoirBaton.png.

### Round 1285 (11 Dec), under the keels
In the upside-down sea a diver can get in under a boat's keel: within a step of one (OS_PitFeature_Keel) they are out of sight of every hunter there, the keel sharks above all (PitHunt: PitKeelShelter.Under). A message the first time a diver shelters on a dive. And the first time anyone gets under each keel, something is found lodged or living up in the hull: a drowned purse of silver caught in the barnacles, an old sailor's knife driven in to the handle (both straight into the diver's pack, since anything set down here falls up), or a stowaway upside-down catfish that drops out and swims off. ErrorOnce 81224502. Not tested in the game.
Files: Source/PitKeelShelter.cs (new), Source/PitHunt.cs (the sight check; the tick).

### Round 1284 (11 Dec), live pens come to life
At the user's request (pens first, then back to the cesspit):
- One fish a stack: live fish no longer stack, in any cage or anywhere else.
- Weight: every cage holds so many kilograms of fish (LiveFishPen.maxMass), and a fish that would take it over is not let in. Fish jar 15 kg, fish cage 60, shark pen 180, leviathan pen 3000, sealed pit cage 600, fish farm 400, fish tank 60, show tank 120, crystal case and lumen tank 30. Each cage's inspect pane shows its load. Cells hold more items now (jar 6, cage 4, shark pen 3, leviathan pen 2, pit cage 3, farm 4 a cell), so weight is what limits them.
- Tank beauty: the fish tank, show tank, crystal case and lumen tank are as beautiful as the fish in them, each fish adding a third of what it would be worth mounted (bigger, rarer, a counterpart, a pit fish all count; StatPart_TankFish).
- Life in the pen (CompPenLife, every 2000 to 3000 ticks): a predator eats any fish in its cage of up to 0.4 of its own body size (small fish in a shark pen do not last); three or more kinds of big predator (body size 1 or more) in one cage fight, and now and then one kills another, its body thrown out beside the cage. A fish farm with more than three kinds of fish in it breeds nothing.
- Mixed broods: in a fish farm, any two fish of one kind breed, whatever their rarity and look. The young's rarity falls between its parents' (the same if they match, either if a step apart, strictly between if further: legendary and common give uncommon to epic), its look is one of theirs.
ErrorOnce 81224501. Not tested in the game.
Files: Source/LivePens.cs (new), Source/LiveFish.cs (stack 1, maxMass, Accept_Post, Alive(grade, look), CompFishFarm), Defs/LiveFish.xml, Defs/Cooking.xml, Defs/Cesspit.xml (maxMass, maxItemsInCell).

### Round 1283 (11 Dec), what falls up
In the upside-down sea, whatever a diver sets down falls up: an item lying on the floor that was not there when the layer was made lifts off ten seconds after it is set down ("*falls up*") and is gone into the dark overhead, with a message the first time each dive. Corpses, live fish and stone chunks stay. It is not lost: what fell up (PitLog.fellUp, kept whole, thirty at most) comes down again on the next layer deeper than the one it fell from, around one of the divers, the first time they are there, with a message naming it. ErrorOnce 81224500. Not tested in the game.
Files: Source/PitFallUp.cs (new), Source/PitLog.cs (fellUp, fellFrom, saved), Source/PitHunt.cs (the tick).

### Round 1282 (11 Dec), today's catch
A chalk board for the pit sushi bar (OS_PitCatchBoard, 25 wood, built on the cesspit's beach once the pit bar is unlocked) names any of Bank's dishes made of a rare visitor (PitBiomes.Rares) lying in stock on its map, on its inspect pane: "Today's catch: ...". While it names one, word goes further: the next pit pilgrims come within a day instead of in five to eight, one more of them comes, and their message says what is on the board. ErrorOnce 81224499. Not tested in the game.
Files: Source/PitCatchBoard.cs (new), Source/PitPilgrims.cs, Source/PitImagine.cs (PitDishes.FishOfDish), Source/PitBar.cs (hidden until unlocked), Defs/Cesspit.xml (OS_PitCatchBoard), CesspitArt.py catchboard, Textures/OpenSeas/Cesspit/PitCatchBoard.png.

### Round 1281 (11 Dec), cookiecutter marks
The big creatures of the deep (body size 2.5 or more, on layer 8 and below) are pitted with round scars where cookiecutter sharks have twisted plugs out of them: most come with one to four already (OS_PitCookieBite, a harmless hediff whose severity is the number of marks, up to eight), a hint of what lives down there. On any layer with cookiecutters, now and then one goes for the nearest big creature within twenty cells and, once beside it, takes another plug: one more mark, a small bite, a puff of red, and a message the first time a diver sees it. The marks are drawn over the creature (PitCookieDraw, PitCookieScar.png: pale rings with a healed pit), at places fixed for each creature, along its body for the way it faces. ErrorOnce 81224498. Not tested in the game.
Files: Source/PitCookiecutter.cs (new), Source/PitHunt.cs (the tick), Defs/Cesspit.xml (OS_PitCookieBite), CesspitArt.py cookiescar, Textures/OpenSeas/Cesspit/PitCookieScar.png.

### Round 1280 (11 Dec), the yolk scar
A hatchling of the egg orchard that grows up into some other creature keeps a mark of it: a yolk scar on its belly (OS_PitYolkScar, a harmless hediff that shows on its health tab), and the grow-up message says so. The pit log remembers every kind of creature seen grown out of a hatchling (PitLog.yolkScarred, saved) and notes it beside that creature: "has grown out of an orchard hatchling: yolk scar". ErrorOnce 81224497. Not tested in the game.
Files: Source/PitOrchard.cs (Grow), Source/PitLog.cs, Defs/Cesspit.xml (OS_PitYolkScar).

### Round 1279 (11 Dec), the warden's row
In the egg orchard, an egg warden that dies leaves the egg trees within ten cells of where it fell unguarded, with a message. Until morning a diver standing under one of them is sure to have its ripe eggs fall to them (three to six, more than a guarded tree gives). By morning (day again, and at least an hour after the warden died) the egg thieves have stripped whatever is left: those trees are bare, there is jelly in the silt under them, and a few egg thieves (up to four) are still nosing among the shells, with a message. Kept in PitMapMemory (wardensDead, unguarded, stripAfter). ErrorOnce 81224496. Not tested in the game.
Files: Source/PitEggWarden.cs (new), Source/PitOrchard.cs (the call), Source/PitMapMemory.cs.

### Round 1278 (11 Dec), cages no longer spit fish out
Bug the user found: live fish put into a cage (the leviathan pen, the small cages, nearly all of them) were let go as animals the moment they were in. The check that keeps a set-down live fish (LiveFish.InPen) asked the cell's slot group for its cage, and with storage mods loaded (Adaptive Storage Framework, stockpile groups) that slot group's parent need not be the cage. It now looks for a cage building (any LiveFishPen, or the fishing crate) on the fish's own cell, falling back to the old check. Storage settings owned by a linked storage group now find their first cage too (OwnerThing). Not tested in the game.
Files: Source/LiveFish.cs (InPen, PenHolds, OwnerThing).

### Round 1277 (11 Dec), a leviathan-sized catch
The carcass of a creature of body size 4 or more (Leedsichthys, the biggest fish there has ever been, and the other giants of the deep) takes four divers on ropes to bring up the cesspit. A diver carrying one who goes up with fewer than four able colonists in the same ascent (themselves included) has to let go of it, and it is left on the layer, with a message; with four or more they haul it up between them, with a message. The tether line will not take one (it would part), and going up the line alone leaves it. ErrorOnce 81224495. Not tested in the game.
Files: Source/PitBigHaul.cs (new), Source/CesspitDive.cs (SurfaceUp, both branches), Source/PitHaulLine.cs (Send, Ride).

### Round 1276 (11 Dec), the whale fall turns
The mourning whale's bones are a living place that changes: every three days (game time, not per dive) they turn between the squat lobsters' time and the bone worms' time. In the lobsters' time the squat lobsters come in over the ribs by day (up to six) and the bone worms thin out; in the worms' time the worms grow thick on the ribs and the lobsters go into the cracks (one every 2500 ticks either way; creatures leave only when no diver is within 14 cells). A message when the party first sees each time and when it turns while they are there. Bone worms on bones (the whale's ribs, a whale fall in small, the bone mound) no longer slip away as off the roster (this also keeps round 1273's and the bone mound's worms). ErrorOnce 81224494. Not tested in the game.
Files: Source/PitWhaleFallTurn.cs (new), Source/PitHunt.cs (the tick), Source/CesspitFish.cs (SlipAway leaves worms on bones).

### Round 1275 (11 Dec), move live fish
At the user's request, the colonist's "Put fish in a cage" button is now "Move live fish": clicked, it lists the live fish stacks in the pack (skipped when there is only one), then waits for the tank, cage or crate to be clicked. Only that stack is taken there (JobDriver_StockCage's second target). A cage with no room, or out of reach, is refused with a message. Not tested in the game.
Files: Source/LiveFish.cs (StockButton, PickPen, Stock).

### Round 1274 (11 Dec), baited away
A diver can draw the scavengers off a big carcass they want to butcher: a raw fish (or a smaller creature's carcass) left five to twenty cells from it is what the scavengers go for instead (the nearest such one). Each scavenger at the bait eats one fish of the stack every time they are called (2000 ticks), so a bigger stack holds them longer; once it is gone they come back to the carcass. A message the first time, and a carcass they were baited off is not picked to bones while the bait lasts. Not tested in the game.
Files: Source/PitHunt.cs (Bait, Baited, in Scavenge).

### Round 1273 (11 Dec), a whale fall in small
A big carcass the scavengers came to (PitHunt.Scavenge) and that is left lying is picked to the bones: about two thirds of a day after death (or once dried out) the carcass is gone and its bones lie where it was (OS_PitSmallFall, "bones of a <creature>"), with two bone worms already on them and one more each day, up to five near the bones. They stay for the rest of the dive. A carcass butchered or carried off first leaves nothing. ErrorOnce 81224493. Not tested in the game.
Files: Source/PitSmallFall.cs (new), Source/PitHunt.cs (Watch in Scavenge; the tick), Defs/Cesspit.xml (OS_PitSmallFall), CesspitArt.py smallfall, Textures/OpenSeas/Cesspit/PitSmallFall.png.

### Round 1272 (11 Dec), the ink squids' index
At night in the drowned library an ink squid now and then leaves a line of its marks on the floor where it is (OS_PitInkMark, a filth that can be mopped; at most a dozen at once). A colonist within four cells who can see a line copies it down before it runs, and it is gone. Every four lines copied, one more line of what the squids are writing can be read: ten lines in all, the library's own index (letters let go into the sea, filed by how much the hand shook; under D, for divers, a line for everyone who comes down). Each new line comes with a message, the last with a letter, and the pit log shows them under "The ink squids' index". ErrorOnce 81224492. Not tested in the game.
Files: Source/PitInkMarks.cs (new), Source/PitLog.cs (inkRead, saved; the page), Source/PitHunt.cs (the tick), Defs/Cesspit.xml (OS_PitInkMark), CesspitArt.py inkmark, Textures/OpenSeas/Cesspit/PitInkMark.png.

### Round 1271 (11 Dec), tank stacks hidden
At the user's request, the stacks kept in a fish tank or a show tank are no longer drawn lying on the glass, nor is their count: what a tank holds is shown only by the fish swimming in it. TankHide.cs prefixes Thing/ThingWithComps Print, DynamicDrawPhaseAt and DrawGUIOverlay and skips any item standing on a tank. The swim drawing (BarMap.DrawTankFish) now also takes live fish (it looked their tier up on the live def, so they did not swim). ErrorOnce 81224491. Not tested in the game.
Files: Source/TankHide.cs (new), Source/SushiBar.cs.

### Round 1270 (11 Dec), Bank's streak gift
Bank now remembers who brought in each ordinary bounty of a streak, and what it was (PitBounty.streakBy and streakFish; cleared when the streak ends). At five in a row, Bank gives something back: a name. The latest creature of the streak that has no name yet is named after the colonist who brought most of the five in (PitLog.bankNamed). A letter says so, and from then on the pit log lists it as "Stacy's tuna (named by Bank, ...)". In the pit log only.
Files: Source/PitBounty.cs (streakBy, streakFish, Gift), Source/PitLog.cs (bankNamed, Name).

### Round 1269 (11 Dec), nets bring their fish up alive (user request)
"Net fishing yields sashimi, it makes no sense, have it yield live fish." Hauling in a ship's fishing net (Building_FishingNet.TakeAll) now gives one live fish for every fish in it, each with a rarity rolled for itself. The whale-mended net still lifts each one a grade. A fish with no live twin still comes up as before. The net's contents read "12 live tuna". Rod fishing from the ship ("Fish here") already landed live fish.
Files: Source/FishingNet.cs.

### Round 1268 (11 Dec), a whitecoat on the ledge
On about one dive in three into the ice grotto by day, a harp seal pup lies out on the ice near the harp seals, alone, with a message. It is a real animal (OS_PitHarpSealPup), unlike the cesspit's swimming creatures, so it is tamed the game's own way: wildness 0.85, so a small chance a try. Trainability is intermediate, and it is a very petable carnivore that nuzzles and likes the cold. Art: Bestiary.py `harp_pup`, a fat white ball of fluff with great black eyes, in three views. Tamed, it goes down and up the hole with the party, which already took the colony's animals along. When the last colonist leaves layer 1 for the beach, or goes up the tether line from it, the colony's animals still on the layer now come up with them (PitSealPup.Bring) instead of being lost with it. It stays a pup.
Files: Source/PitSealPup.cs (new), Source/CesspitDive.cs (SurfaceUp), Source/PitHaulLine.cs (Ride), Source/PitHunt.cs (the tick), Defs/Cesspit.xml (OS_PitHarpSealPup race and kind), Source/AudioGen/cloud/Bestiary.py, Textures/OpenSeas/FishAnimal/OS_PitHarpSealPup_east/south/north.png.

### Round 1267 (11 Dec), every fish tank holds live fish (user request)
"Switch everything that takes just fish items" to live fish, after the show tank (round 1265). These now take live fish only and carry the cage marker (LiveFishPen), so the fish stay alive in them:
- the fish tank, any fish (BarSetup fills its storage list with every live fish);
- the crystal-water case, any fish (PitCrystalCaseSetup);
- the lumenfish tank, live lumenfish only (the new LiveFishPen.only; its XML filter is left empty for LiveFishSetup to fill). Its glow and its hold on rot count a live lumenfish.
Live fish do not rot, so the tanks' freshness and the case's slower spoiling no longer do anything. The fish tank's and the case's descriptions are now flavour only. The ice box and the pickling crock keep the fish items (sashimi), since they are for flesh.
Files: Source/LiveFish.cs (only), Source/BarProgress.cs (BarSetup), Source/PitCrystalCase.cs, Source/PitLumenTank.cs, Defs/Cooking.xml (OS_FishTank), Defs/Cesspit.xml (OS_PitCrystalCase, OS_PitLumenTank).

### Round 1266 (11 Dec), the wedding sponge
A butchered basket shrimp leaves, half the time, the glass sponge the pair lived in (PitKeepsakes: OS_PitShrimpSponge, a white lattice vase with the two shrimp dried inside; art `shrimpsponge`; beauty 10). Such sponges are given at weddings. A colonist with a lover, fiancé or spouse on the same map has "Give the shrimp sponge" while an ungiven one lies unforbidden there. They fetch it and give it (JobDriver_PitGiveSponge, OS_PitGiveSponge). The partner gets OS_PitSpongeGiven (+12, ten days) and OS_PitSpongeFrom (+25 opinion of the giver, thirty days); the giver gets OS_PitSpongeGave (+4). The sponge is set down by the partner and is labelled as theirs ever after (CompPitShrimpSponge). One gift a sponge.
Files: Source/PitShrimpSponge.cs (new), Source/PitKeepsakes.cs, Source/CesspitDive.cs (the button), Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitShrimpSponge.png.

### Round 1265 (11 Dec), the show tank holds live fish (user request)
The user asked how fish could be stored in the show tank at all, since a caught fish is either a live fish or sashimi, and asked for it to take the live ones. The show tank now has the cage marker (LiveFishPen, any fish, the cesspit's too), so live fish stay alive in it instead of swimming off. At startup (BarSetup) its storage list is filled with every live fish, where before it held the fish items. Its bar features count a live fish as its own kind of fish (BarProgress.AsFish): the tank's count, the diners pointing at fish, the legendary fish that orders, the eel choir, and the visitors who come to see a rare kind. Its description is now one short flavour line. The plain fish tank is unchanged.
Files: Defs/Cooking.xml (OS_ShowTank), Source/BarProgress.cs (BarSetup, AsFish), Source/TankCount.cs.

### Round 1264 (11 Dec), the sting wash
Vinegar for jelly stings. A sting wash (OS_PitStingWash, a corked bottle of berry vinegar with a charcoal jellyfish on the label; art `stingwash`) is made at a stove, two bottles from six berries (OS_MakePitStingWash). A colonist with a jelly sting has "Wash the sting" while a bottle is on their map. The best free doctor who can reach both fetches one, carries it to them and pours it over the sting (JobDriver_PitStingWash, OS_PitWashSting, 4 seconds). The sting is halved with a hiss, and the doctor learns a little medicine. A stung doctor washes their own.
Files: Source/PitStingWash.cs (new), Source/CesspitDive.cs (the button), Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitStingWash.png.

### Round 1263 (11 Dec), the stuffed fish display (user request)
The user asked for the stuffed coelacanth to be replaced with a stuffed fish display that takes ANY fish corpse and actually shows it, with its effects and their strength depending on the fish and its rarity. Then: "legendary fish can ONLY be put on trophy boards and all other fish can only be put on stuffed boards".
- OS_PitFishMount, Building_FishMount: 30 wood and 2 gold, Furniture, minifiable, art `fishmount` (a bare board with brass pins). Its button lists the fresh, unforbidden fish corpses within twelve cells, never a legendary one, and mounts the chosen one where it lies. The corpse itself goes into the board, where it no longer rots, and its own animal picture is drawn on the board side on, wider for a bigger fish (PitFishMountDraw). "Take the fish down" gives the corpse back.
- FishMounts.Score is 6 + 14 x the square root of the body size, multiplied by rarity (common 1, uncommon 1.6, rare 2.6, epic 4, legendary 7), by 1.35 for any odd look (1.8 for giant or colossal), and by 1.25 for a cesspit fish. StatPart_FishMount adds the score to beauty and 15 silver a point to market value.
- Colonists who come near an uncommon or better fish and can see it get OS_FishMountAdmired: +1, +2 or +4 on these boards, +6 for a legendary trophy.
- The trophy board takes legendary fish only, as before, and now also a fresh legendary corpse. It is scored by the same rule, gets the +6 admiration, and draws its fish's own picture in place of the tinted stand-in (BarMap.DrawTrophies).
- The stuffed coelacanth is out of the build menu; any already standing are kept.
Files: Source/PitFishMount.cs (new), Source/TrophyBoard.cs, Source/SushiBar.cs (DrawTrophies), Source/FishFill.cs (Share), Defs/Cesspit.xml, Defs/Cooking.xml (the trophy board ticks), Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitFishMount.png.

### Round 1262 (11 Dec), the ones who stayed down
Every colonist whose body was left on a layer when it went (PitStrand.Sink) is now remembered by name, along with the cesspit gear they had on (PitBottles.lost). On every other dive into the drowned hall, one more stone diver stands among the others (OS_PitLostStatue, Building_PitLostStatue). It is one of them, named, in stone copies of the helmet and suit they wore. The first time a colonist comes within six cells and can see it, a message tells the colony, and everyone on the layer gets "one of ours in the drowned hall" (-3, three days). It goes with the layer, like everything else.
Files: Source/PitLostStatue.cs (new), Source/PitBottles.cs (lost), Source/PitStrand.cs (Remember in Sink), Source/PitHunt.cs (the tick), Defs/Cesspit.xml (OS_PitLostStatue, OS_PitThought_LostStatue).

### Round 1261 (11 Dec), the winch by the whirlpool, and the sub-hauler on the layers' floors (user requests)
"Make the tether winch only work if it is close to the whirlpool to begin with": a winch now has to be within 15 cells of the whirlpool's middle (its radius plus six). It can only be placed there, and while placing it a ring is drawn around the whirlpool. A winch already built further off does nothing: it does not count for the line's reach and cannot send things up or wind divers up. Its inspect text says why, and "Lengthen the line" is greyed out on it.
"Make it so the sub-hauler can move in cesspit layers because it only moves on water tiles": the old startup change to Vehicle Framework's terrain costs evidently did not take, so it is gone. Instead, Vehicle Framework's cost for each cell (Vehicles.VehiclePathGrid.CalculatedCostAt, found by reflection) is patched. On a cesspit layer, any cell a person could walk on is open to vehicles; rock and impassable buildings stay blocked. On the surface it is still a boat. If the method is not found, a note goes to the startup log.
Files: Source/PitTether.cs (Near, ByWhirl, PlaceWorker_PitTether), Source/PitHaulLine.cs, Defs/Cesspit.xml (the winch's placeWorker), Source/PitCatch.cs (PatchFloors, Cost_Post; OpenTerrain removed).

### Round 1260 (11 Dec), up the tether line alone (user request)
"Allow for pawns to have the option to send themselves up the tether line." On any layer the tether winch's line reaches, a diver has a new button, "Go up the line": the winch winds them all the way up to the beach, alone, and sets them down by the winch, while the rest of the party stays down. The winch is slow and steady, so there are no bends from it. It takes the line, as a sent-up stack does: an hour before it is back down for anyone or anything else. If they were the last of the party on the layer, the layer goes as usual.
Files: Source/PitHaulLine.cs (RideButton, Ride), Source/CesspitDive.cs (the button in Mine(); Move made internal).

### Round 1259 (11 Dec), the diving gear as worn (user request)
The pit gear had no worn pictures of its own: the suits wore a recoloured vanilla parka or power armour, the liners a basic shirt, the helmets the advanced helmet. Now each has its own, drawn by Source/AudioGen/cloud/PitWornArt.py (Textures/OpenSeas/Cesspit/Worn/), fitted to each adult body type using Mother Carey's mantle as worn for the outlines (its back view for the whole silhouette, its side view with the collar notch filled):
- pit suit: rubbered canvas with steel knee bands and cuffs, a laced front, a belt and buckle, heavy boots; on the back, harness straps and the air line's coupling; side on, a sleeve seam and a dark glove.
- deep pit suit: ribbed rubber, great bolted shoulder pads, a lamp in the chest, a weight belt; on the back, an air pack of two bottles with hoses up to the helmet.
- abyssal pit suit: plate armour over the rubber, domed ridged pauldrons, belly lames, leg plates, the chest lamp with white air lines running down to the legs; on the back, a vented scrubber and a spine ridge.
- heated liner: a thin suit with a heating coil back and forth across the chest, zigzags down the legs, and its battery. Cooled liner: cooling tubes top to toe, a hooded collar and a little pump.
- pit helmet: a round dome with a bolted porthole in front, side ports, a hose union at the back, on a bolted collar. Glass-faced pit helmet: a brass dome with one great glass face, on a leather collar. Both now hide hair and beard.
The suits, liners and the pit helmet are painted in greys so the defs' tints colour them as they colour the icons; the glass-faced helmet is in full colour. Not seen in the game yet: the fit on each body type is the thing to check.
Files: Source/AudioGen/cloud/PitWornArt.py (new), Textures/OpenSeas/Cesspit/Worn/ (81 pictures), Source/staged/files/Defs/Cesspit.xml.

### Round 1258 (11 Dec), the whirlpool's pull (user request)
The whirlpool now sounds: a deep pulling drain (OS_Pit_WhirlPull, an eight-second seamless loop from Source/AudioGen/cloud/PitWhirlAudio.py: churning water swinging slowly round from side to side, a hollow sucking throat under it that breathes, and gulps of water pulled under) held from the whirlpool's centre while the cesspit's surface is on screen. The game fades it with distance, so it is loudest right over the middle and dies away as the camera moves off (full within 3 cells, gone by 55).
Files: Source/CesspitWhirl.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitWhirlAudio.py, Sounds/OpenSeas/Cesspit/WhirlPull.wav.

### Round 1257 (11 Dec), the snowball's cold dishes
Bank's three imagined dishes of the ice grotto's snowball (a snowball manul since redesign 88) are served cold and never spoil: they are made without the rot comp (PitDishes.MakeOne, ColdOne), and their description says they are served as cold as the ice grotto and keep that way. The pumice puffer half of the idea was already in (round 594: a dish of it below excellent may poison).
Files: Source/PitImagine.cs.

### Round 1256 (11 Dec), more things that are not what they seem
The sponge hermit (the sponge cathedral's rare visitor) now sits among the sponges as one, unseen, until a diver comes right up to it: then it gets up on its legs and walks off ("it was the sponge hermit, wearing a whole glass sponge for a shell"). And by day, half the fossil bed's dives have a dunkleosteus asleep among the slabs (it hunts under the ice at night and sleeps where it likes): unseen and still, with a feeling at ten cells ("one of the slabs near you is breathing"). A diver who comes within three cells wakes it: it is on them at once, an ambush with the usual stun (none if the Pit Log knows it, or with a lit lamp or the keen-eyed stew; halved with a teacher), and it hunts for a while. By night there is no sleeper.
Files: Source/PitAmbush.cs.

### Round 1255 (11 Dec), the leatherback escort
A colonist within 10 cells of a leatherback has "Swim with the leatherback": they follow it close and keep following. While any colonist is within 5 cells, the old turtle lets itself be escorted and swims at half speed (OS_PitEscorted), so a diver can keep up and stay in its shadow (no stings, round 589). A diver who has spent a good while beside it (2500 ticks in all) swam with the leatherback (+5, once a dive), with a message.
Files: Source/PitEscort.cs (new), Source/CesspitDive.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1254 (11 Dec), the sextons' bone mound
Every carcass the sextons carry to their heap is now counted across all dives (PitBoneMound.swept). Once they have carried six, every later drowned hall has the heap grown into a bone mound (OS_PitBoneMound: bones sorted, stacked and patted down, a skull on top, impassable), with bone worms grown out of it, more the more was swept (up to six). A message the first time a diver comes near one. A colonist right beside it has "Sift the bone mound", once a mound: the sextons sweep up everything, so there is silver in it (15 to 45) and sometimes (3 in 10) a megalodon's tooth. Its inspect line counts what the sextons have carried.
Files: Source/PitBoneMound.cs (new), Source/PitTidy.cs, Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (bonemound), Textures/OpenSeas/Cesspit/PitBoneMound.png.

### Round 1253 (11 Dec), the stone carp as a statue
A colonist right beside the stone carp while it stands still (and so is a statue) has "Lift the stone carp": it comes off the floor as it is, a minified statue (OS_PitStoneCarpStatue: a carp leaping off a plinth, beauty 50, 1400 silver, 45 kg), to be carried up or sent up the line. But it is only being a statue: left lying on any layer with no colonist beside it, now and then (4% a check) it has had enough and swims off again as a stone carp. On the surface it stays still for good.
Files: Source/PitStoneCarp.cs (new), Source/CesspitDive.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (stonecarpstatue), Textures/OpenSeas/Cesspit/PitStoneCarpStatue.png.

### Round 1252 (11 Dec), teammates cut each other free
A colonist standing right beside a diver with a pitch lamprey fastened on has a button, "Cut the lamprey off <name>" (PitLamprey.CutButton, among the colonist's cesspit buttons): no medicine, no doctor, a "*snip*", and the lamprey drops dead beside them as a fish, as when it is tended. Tending still works too; both go through PitLamprey.Cut.
Files: Source/PitLamprey.cs, Source/CesspitDive.cs.

### Round 1251 (11 Dec), pit-born
The tenth mark of the pit makes a diver pit-born: a new stage of the marks (pit-born, mental break threshold -8%), a letter, their name on a "Pit-born:" line at the top of the Pit Log (PitLog.pitBorn), and, on every layer they are down on, "pit-born, down in the pit" (+6: "Down here I am home"), refreshed while they stay (PitHardened.Tick).
Files: Source/PitHardened.cs, Source/PitLog.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1250 (11 Dec), pit-hardened divers as teachers
A new diver (no pit marks yet) on a layer where a pit-hardened colonist (three marks or more) is also down has been told what to watch for: an ambusher's stun lasts half as long, and the teacher calls out "Like I told you!" over their head (PitHardened.Teacher, from PitAmbush.Strike). Everything else about the ambush is as before: the new diver is still caught, still gets their first mark, and learns the hard way the rest.
Files: Source/PitHardened.cs, Source/PitAmbush.cs.

### Round 1249 (11 Dec), the leviathan's grudge, longer
Killing the leviathan calf now starts a grudge (PitGrudge, a GameComponent) that lasts until the leviathan is killed or a season (15 days) has passed. Every dive at layer 8 or deeper hears it singing far off: the mourning whale's song clips played low and slow (OS_Pit_LeviathanFar), the first time with a message and then now and then. Colonists down there carry "it's looking for us" (-4), refreshed while they stay. Killing the leviathan ends it ("Nothing down there is looking for you any more"). The mother still waits on the next leviathan's road dive, as before.
Files: Source/PitGrudge.cs (new), Source/PitLog.cs, Source/FishSwim.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1248 (11 Dec), the bookworm's story
Butchered, the bookworm leaves its skin (PitKeepsakes, OS_PitBookwormSkin: cured flat as a page, beauty 6, 220 silver). The words that showed through it are one of sixteen short tales (PitBookwormSkin.Tales: the librarian who stayed, the diver and the rope, how the kettle got her name, the map of the unbottom, the bell under the sea, a recipe...), picked the first time the skin is looked at and kept on it. Selected, it has "Read the bookworm's skin", and its inspect line names its tale.
Files: Source/PitBookwormSkin.cs (new), Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (bookwormskin), Textures/OpenSeas/Cesspit/PitBookwormSkin.png.

### Round 1247 (11 Dec), the kettle octopus's eggs
Layers are not kept, so the colony keeps her clutch for her (PitKettleClutch, a GameComponent). Once a diver has met the kettle octopus over her eggs on the brine vents (PitRareMeet), the clutch counts down five days. If a colonist kills her first, the eggs go cold (a message). If she is left alone, they hatch: a letter, "the kettle's eggs hatched" (+3, 3 days) for every colonist, and the next dive to the brine vents comes down into a cloud of young rising purple from the hottest crack, with her empty egg cases stuck to the stone to bring home (OS_PitKettleEggCases, beauty 10, 180 silver).
Files: Source/PitKettleClutch.cs (new), Source/PitRareMeet.cs, Source/FishSwim.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (kettleeggs), Textures/OpenSeas/Cesspit/PitKettleEggCases.png.

### Round 1246 (11 Dec), the bounty board
A cork board on a post for the cesspit's beach (OS_PitBountyBoard: 25 wood, Furniture, beach only). Its inspect line shows Bank's current notice (PitBounty.Line) and how many are pinned up; every bounty paid now stays pinned (PitBounty.pinned, saved: the creature, the silver, who brought it in), and "Read the bounty board" lists them all, newest first. Its beauty rises by one for each pinned up, to +15 (StatPart_PitBountyBoard, added at startup beside the weighted boots' part).
Files: Source/PitBountyBoard.cs (new), Source/PitBounty.cs, Source/Cooking.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (bountyboard), Textures/OpenSeas/Cesspit/PitBountyBoard.png.

### Round 1245 (11 Dec), the trophy shelf
A long dark shelf for the cesspit's beach (OS_PitTrophyShelf: 50 wood and 5 gold, Furniture, beauty 12, beach only) with a mount on a brass plate for each rare visitor the colony has taken (PitLog.taken, with who took it first). Its inspect line counts them out of all and names the last few with their takers; anyone within five cells admires it (OS_PitTrophiesAdmired, a day): one or two +1, three to five +2, six to nine +3, ten or more +5. (Glass eels were checked: already worth far more than their weight.)
Files: Source/PitTrophyShelf.cs (new), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (trophyshelf), Textures/OpenSeas/Cesspit/PitTrophyShelf.png.

### Round 1244 (11 Dec), the pearled pearlfish
One giant clam in fifty that does not snap shut holds, instead of a pearl, a pearled pearlfish: a pearlfish that crept in to sleep and was coated over, nose to tail (OS_PitPearledPearlfish: 650 silver, beauty 20, a letter). From CompPitClam.Open.
Files: Source/PitClams.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (pearledfish), Textures/OpenSeas/Cesspit/PitPearledPearlfish.png.

### Round 1243 (11 Dec), the float lamp and lanternfish oil
Butchering a man o' war gives its float, dried stiff (OS_PitFloat). Ten lanternfish render at a stove into five lanternfish oil (OS_PitRenderLanternOil, OS_PitLanternOil), which burns with a cold blue flame. The float lamp (OS_PitFloatLamp: a float and 15 steel, Furniture, beauty 8) hangs the float over an oil cup: refuelled with lanternfish oil (10 held, 1.5 a day), it glows blue-purple, radius 9; dry, it is dark. All defs, no code beyond the float's drop.
Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (floatlamp), Textures/OpenSeas/Cesspit/PitFloat.png, PitLanternOil.png, PitFloatLamp.png.

### Round 1242 (11 Dec), the sea sparkles
On the drowned garden at night, when six or more firefly squid are on the layer (they already carry their blue lights, PitLiveLight), a message once a night says the garden is sparkling, "*sparkle*" rises off squid near divers now and then, and a diver with three or more within eight cells "saw the sea sparkle" (OS_PitSeaSparkle, +4, half a day). On the hollow moon, one earthshine within eight cells at night does the same. Every 250 ticks from PitHunt.
Files: Source/PitSparkle.cs (new), Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1241 (11 Dec), the caught-off-guard stew
A stove meal of any of the cesspit's hiders (the reflection, plinth baboon, shelf moray, dragonfish, tar croc, mimic and glass octopus, bobbit worm, gargoyle ray) with vegetables (OS_PitCook_AmbushStew, OS_PitAmbushStew). Whoever eats it is "keen-eyed" (+3, a day) and for a day carries OS_PitKeenEyed: like a lit lamp, they get the feeling of a hidden ambusher at 14 cells and are not stunned when one strikes (PitAmbush.KeenEyed).
Files: Source/PitAmbush.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (divemeals), Textures/OpenSeas/Cesspit/PitAmbushStew.png.

### Round 1240 (11 Dec), yeti crab farming
A yeti crab kept by the colony that is warm (within three cells of anything with a heat pusher, a heater, campfire or stove, or anywhere over 30 degrees) grows a crop in the hair of its arms: after a day of warm looks it combs them clean ("*combs its arms*") and leaves 2 to 4 vent paste at its feet (OS_PitVentPaste: raw food a cook uses as vegetables, so it goes in the vent broth and antifreeze stew too; rots in six days). Progress saved per crab; a cold crab keeps what it has grown. A message the first time this session.
Files: Source/PitYetiFarm.cs (new), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (ventpaste), Textures/OpenSeas/Cesspit/PitVentPaste.png.

### Round 1239 (11 Dec), glowing ink and the pit menu board
Butchering an ink squid gives 3 to 6 pit ink (its ink sac), a quillfish 1 or 2 (its nib) (OS_PitInk, PitKeepsakes.FromBody): black by day, faint blue-green in the dark. With it, a pit menu board (OS_PitMenuBoard: 15 wood and 8 pit ink, Furniture, beauty 10, a blue-green glow of radius 3): a slate on an easel whose inspect line lists, in the ink, Bank's dishes the pit counter can cook now (five and "N more").
Files: Source/PitInk.cs (new), Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (pitink), Textures/OpenSeas/Cesspit/PitInk.png, PitMenuBoard.png.

### Round 1238 (11 Dec), the lamp and the ambushers
A diver carrying a lit diver's lamp gets the feeling of a hidden ambusher at 14 cells instead of 10, and when one strikes is not stunned ("X's lamp caught it moving, and X is ready"), as if they knew it from the Pit Log. A lamp put out does nothing. (Light fading with depth and the diving lamp were checked: already in.)
Files: Source/PitAmbush.cs, Source/PitDiverLamp.cs (Lit made public).

### Round 1237 (11 Dec), the pit gear bench
A heavy bench for the cesspit's beach (OS_PitGearBench: 60 steel, 30 wood, 2 components, Misc, beach only). Its button, "Refit a diver's gear", lists colonists within three cells wearing a piece of pit gear that stands pressure and has not been refitted; picking one takes ten pit glass from the beach map and gives that piece new seals and pit-glass ports: +0.5 pressure (CesspitBody.Rating asks PitRefit.Bonus), once a piece, for good. Refitted pieces are saved by thing id (PitRefit, a game component).
Files: Source/PitRefit.cs (new), Source/CesspitBody.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (gearbench), Textures/OpenSeas/Cesspit/PitGearBench.png.

### Round 1236 (11 Dec), the vents' current
Now and then on the brine vents (one look in 120 while none runs, about twice a day) the vents breathe hard and draw a warm current across the floor toward the hole for half an hour: a message, then every 500 ticks each diver on their feet is tugged a cell toward the hole ("*tug*"), never onto it, unless they wear weighted boots, which hold them. Per layer map, not saved; from PitVents.Tick. (The bone choir's hum was already in, PitChorus, round 1127.)
Files: Source/PitVentCurrent.cs (new), Source/PitVents.cs.

### Round 1235 (11 Dec), sent up the line
Where the tether winch's line reaches, a diver on a layer has "Send up the line": the stack in their hands, or else the most valuable stack in their pack, is wound up to the winch and set down beside it on the beach. The line takes an hour to go up and come back (2500 ticks, the whole party; not saved), so one stack a trip. No room by the winch and it stays with the diver. Another reason to lengthen the line. (The four strata in the ideas list were checked: all already in.)
Files: Source/PitHaulLine.cs (new), Source/CesspitDive.cs (the button, with the others).

### Round 1234 (11 Dec), Bank's notebook
Bank's notebook on a little driftwood stand for the cesspit's beach (OS_PitBankNotebook: 20 wood, Furniture, beach only). Its button, "Read Bank's notebook", opens it: every creature Bank has imagined with the dishes it gave, first to best ("(done)" at three), how many dishes from how many creatures, the general pit dishes opened, and how many imaginings to the next. Read from PitImagine; nothing new saved. (Item 13's checkpoints were checked and are already in, PitImagine.Checkpoints.)
Files: Source/PitBankNotebook.cs (new), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (banknotebook), Textures/OpenSeas/Cesspit/PitBankNotebook.png.

### Round 1233 (11 Dec), the pit log on a shelf
A fair copy of the pit log in sealskin on a little driftwood shelf for the cesspit's beach (OS_PitLogShelf: 30 wood and 10 leather, Furniture, beach only). Anyone within five cells of it, colonist or diner, leafs through it (OS_PitLogRead, a day), the more pleased the fuller the log: under a quarter of the creatures +1, under half +2, under three quarters +3, more +5. Looked over every 2500 ticks; its inspect line says how many are written in.
Files: Source/PitLogShelf.cs (new), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (logshelf), Textures/OpenSeas/Cesspit/PitLogShelf.png.

### Round 1232 (11 Dec), tasting the layers
Whoever eats a general pit dish gets a thought naming the layers its creatures came from ("Tasted the twilight shelf and the brine vents"), from the dish's ingredients where the game kept them, else the one creature it was mostly made of. One layer +2, two +3, three or more +5, for a day; a new one replaces the last (OS_PitLayerTaste, thought class Thought_PitLayers, which carries the words and is saved). From PitFeast.Ate.
Files: Source/PitLayerTaste.cs (new), Source/PitFeast.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1231 (11 Dec), four more general pit dishes
Past the whole pit (24 dishes imagined), every three more imaginings now open another general pit dish, which any creature of the cesspit can go into (the code already looked for OS_PitGeneral_Make_N by count, so only defs were needed): vent-coal skewers at 27 (glass kelp or smoke fern, Cooking 12, 180 silver), ink moss dumplings at 30 (ink moss or bell kelp, 13, 200), bone-choir consommé at 33 (choir lily or snow anemone, 14, 220) and the mirror-floor bento at 36 (pearlweed or deep lantern, and roe, 15, 300). Bank's letter names the next until the bento, which is the last for now.
Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (CHECKPOINT_DISHES), Textures/OpenSeas/Cesspit/Dishes/GeneralSkewers, GeneralInkDumplings, GeneralConsomme, GeneralMirrorBento.png.

### Round 1230 (11 Dec), every creature on the line (the user's word)
Fishing the crystal water now lands any of the cesspit's creatures, from any layer, not only the shallows' fish. A layer is drawn first, each one down 0.55 times as likely as the one above: the shallows about 45% of the time, layer 1 25%, layer 2 14%, layer 3 8%, layer 4 4%, then 2%, 1%, under 1% for layers 7 and 8, and the strata below the unbottom together about 0.2%. Then a creature of that layer, a rare visitor a sixth as likely as the others. The shallows' fish come half as many as the catch (a full catch while the shoal boils); anything from below comes up alone.
Files: Source/PitShoreFishing.cs.

### Round 1229 (11 Dec), Bank's word on it
When a colonist eats one of Bank's imagined dishes and Bank is awake on the same map within twenty cells, Bank says something short about it over Bank's head, by the dish's tier and the creature's name ("Cut right, the lumenfish. Leave it alone."; "The ghost crab. My last word on it."), and the eater gets "Bank had a word about it" (+3, a day). Bank eating Bank's own dish only frowns ("Not yet."). At most once an hour. From PitFeast.Ate.
Files: Source/PitBankWord.cs (new), Source/PitFeast.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitBankWord).

### Round 1228 (11 Dec), the lumenfish tank
A round tank of pit water on an iron foot for the cesspit's beach (OS_PitLumenTank: 35 steel and 15 prism sand, Furniture, beach only). It takes lumenfish only, keeps them alive as a fish tank does (rot held at FishTiers.LiveRot below nothing), and while any are in it glows pale cyan, radius 7 (CompGlower_LumenTank: ShouldBeLitNow asks for a lumenfish; it relights itself when that changes). Empty, it is dark. A reason to bring lumenfish up from the twilight shelf.
Files: Source/PitLumenTank.cs (new), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (lumentank), Textures/OpenSeas/Cesspit/PitLumenTank.png.

### Round 1227 (11 Dec), pit pilgrims
Once a pit sushi bar stands on the cesspit's beach, every five to eight days (while its map is loaded and the bar is open, in hours, with a host) one to three people of a friendly faction walk in to it and nowhere else. Each is a diver (in a pit helmet, come to see water that goes down further than any sea; tips 30% of the plate), a collector of strange plates (tips half), or a seeker of the deepest fish there is (tips the whole plate again if the colony has been eight layers down, else 30%). They are ordinary visitors otherwise; the tip is added once, in the bar's bill, with its own line.
Files: Source/PitPilgrims.cs (new), Source/SushiBar.cs (the tip in the bill).

### Round 1226 (11 Dec), the crystal-water case
A small glass case of the pit's clear water for the beach, beside the pit counter (OS_PitCrystalCase: 20 steel and 10 prism sand, Furniture, beach only, two fish a cell). It takes fish only (narrowed when the game starts, as the fish tank is). Unlike a tank it does not hold a fish still: each rare tick it takes back half of what every fish's rot grew since the last look, so a live fish set in it stays live twice as long, and a dead one keeps twice as long. Its inspect line says so.
Files: Source/PitCrystalCase.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (crystalcase), Textures/OpenSeas/Cesspit/PitCrystalCase.png.

### Round 1225 (11 Dec), the beach planter and sunglass weed

A beach planter (OS_PitBeachPlanter, Production, 2x1, 30 wood, beach only; a Building_PlantGrower with sow tag OS_PitBeach, fertility 1): a long trough of wet crystal sand. It grows two of the cesspit's plants up top: sunglass weed (OS_PitPlant_SunglassWeed, new, the beach's own: low tufts of flat amber blades like slivers of tinted glass; 5 days, 8 of OS_PitHarvest_SunglassWeed, raw plant food, its default) and bell kelp (the drowned garden's, now sowable there, so the pit plant dishes that want it can be supplied from above). Art CesspitArt.py `sunglass` (three looks, its harvest, the planter).
Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBeachPlanter.png, Plants/SunglassWeed/*, Harvest/SunglassWeed.png.

### Round 1224 (11 Dec), prism sand and the prism window

Butchering a parrotfish (the prism caves) gives 10 to 20 prism sand (OS_PitPrismSand, PitKeepsakes.FromBody), the caves' crystal bitten off and ground fine in its gut. From 25 of it and 10 steel, a prism window (OS_PitPrismWindow, Structure): a steel-framed pane of leaded glass in every colour, impassable like a wall, beauty 15, with a soft lilac glow (radius 2.5), for the pit bar or anywhere. Art CesspitArt.py `prismsand`, `prismwindow`.
Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitPrismSand.png, PitPrismWindow.png.

### Round 1223 (11 Dec), the stuffed coelacanth

A stuffed coelacanth (OS_PitStuffedCoelacanth, Furniture, built anywhere from one coelacanth, 30 wood and 5 gold, construction 6; minifiable; art CesspitArt.py `stuffedcoelacanth`, the coelacanth's own picture varnished onto a dark board with a brass plate): beauty 40, for the pit bar's wall or anywhere a diner will see it. A reason to bring one back whole from over the brine lake.
Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitStuffedCoelacanth.png.

### Round 1222 (11 Dec), the first plate at the edge of the sea

The first plate ever served at a pit sushi bar (PitBar.Served, from BarProgress.Served; saved as osPitBarFirstPlate) sends a letter ("they came to the edge of the sea to eat"), naming the bar by its sign, and the word of it gives that bar a burst of fame: reputation +8, as far as 100. Once a game.
Files: Source/PitBar.cs, Source/BarProgress.cs.

### Round 1221 (11 Dec), the pit bar's sign

The pit sushi bar is named for the deepest layer the colony has reached (PitBarSign.cs): its inspect pane reads "Over the door: The Twilight Shelf Counter" (the layer's own name, CesspitLayers.BaseName, whatever its biome; past the mirror floor "The Unbottom Counter, layer 12"), and each new depth record repaints it, with a message when there is a pit bar. And while the pit bar is still locked, every ordinary sushi bar's inspect pane shows how far along it is (PitBar.Progress). A postfix on Building_SushiBar.GetInspectString.
Files: Source/PitBarSign.cs (new), Source/CesspitDive.cs, Source/Cesspit.cs.

### Round 1220 (11 Dec), dive meals

Two meals cooked at a stove for the dive ahead (Cesspit.xml; art CesspitArt.py `divemeals`): antifreeze stew (frost hake or lumenfish, half a meal's worth, and a little vegetable), a pale stew that stays cold in the bowl, gives OS_PitAntifreeze, +10 degrees of warmth in the water (PitGear warm, read by CesspitBody) for 20000 ticks; vent broth (ember gobies and vegetable), black and peppery with glowing flecks, gives OS_PitVentBroth, +10 degrees of cooling (PitGear cool) as long. Fine meals; they keep four days. Reasons to catch those three fish.
Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitAntifreezeStew.png, PitVentBroth.png.

### Round 1219 (11 Dec), the krakenling grows

A krakenling kept by the colony (lassoed, tamed) is counted from the day it was first the colony's (PitKrakenling.cs, a GameComponent, saved). After a year a letter: it is the size of a dog now, darker, with gold lights coming in along its arms, and it watches whoever feeds it; somebody should think about letting it go. After two it is what it always was going to be: the krakenling is gone, and a kraken of its grade stands in its place, nobody's, hunting everyone near (permanent manhunter), with a threat letter ("Something nobody should keep"). Release it or sell it before then.
Files: Source/PitKrakenling.cs (new).

### Round 1218 (11 Dec), night creatures sulk by day

A creature of the cesspit that only ever comes out at night (in some place's night life and no place's day life), kept by the colony (lassoed, tamed), sulks by day wherever it is (6 to 20 by that map's clock): hediff OS_PitSulking, move speed x0.7 and, a curiosity few have seen awake by daylight, market value x1.3. At night it is itself again. A message the first time each one sulks (this session). PitSulk.cs, a GameComponent looking every 2500 ticks over every map.
Files: Source/PitSulk.cs (new), Source/staged/files/Defs/Cesspit.xml.

### Round 1217 (11 Dec), the pit log's chapters

The pit log was already the cesspit's bestiary (every creature seen, place by place, day and night, "???" for the rest). Now it has chapters (PitLog.Chapters, saved as osPitLogChapters): when every day and night creature of one place is in the log, a letter closes that place's chapter, lists them all by name, and the collector pays 100 silver for it ("12 places done"). Once a place; the open eye has none. A reason to go back at night to a place seen only by day, or in another season.
Files: Source/PitLog.cs.

### Round 1216 (11 Dec), the whirlpool turns

The cesspit's spiral icon on the world map now turns slowly (CesspitSite.ExpandingIconRotation), with the game's clock: one turn in two minutes at normal speed, faster at higher speeds, still while paused. The "something turns slowly, like water going down a drain" of its description, seen from orbit.
Files: Source/Cesspit.cs.

### Round 1215 (11 Dec), darker past the unbottom

Below layer 8 every layer is a little darker than the one above (PitLight.Glow: from the unbottom's 0.22 down by 0.012 a layer to a floor of 0.1, about layer 18, where it stays; before, every layer past 8 had the same 0.14), and its light a little more abyss-indigo (PitLight's sky colour, 6% more a layer, up to 60%). The depth gauge's first line counts it ("layer 12, the drowned library, 4 below the unbottom"); it also no longer says the place's name twice. The floor's own colour is the stratum's; it is the light that deepens.
Files: Source/PitLight.cs, Source/PitGauge.cs.

### Round 1214 (11 Dec), the depth gauge

While a cesspit layer is on screen, a small dark-blue panel at the top middle of the screen reads it (PitGauge.cs, a MapComponent drawn in MapComponentOnGUI, not in the world view or screenshots): the layer and its place; pressure, the water's temperature, day or night and how far the tether line reaches; and for each colonist on the layer (up to eight) their air left (white, yellow under half, red under a quarter) and whether they can go up yet ("breath 40s", "can go up", or "clipped on" within the tether's reach). Click it to fold it to its first line and back.
Files: Source/PitGauge.cs (new).

### Round 1213 (11 Dec), the pit diver

A colonist who comes down the hole to layer 5 or deeper earns the name (PitDiverTitle.cs): a lasting mark in their health tab (hediff OS_PitDiverTitle, "pit diver", pale blue), and their body has learned the depth, standing a quarter more pressure for good (the hediff carries PitGear pressure 0.25, which CesspitBody.Rating already counts). A letter names those who earned it on that dive, once each.
Files: Source/PitDiverTitle.cs (new), Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1212 (11 Dec), the heated stone

A heated stone (OS_PitHeatedStone, recipe OS_PitHeatStone at a campfire: 2 stone blocks, 4 wood; art CesspitArt.py `heatedstone`), a stone taken hot out of the embers and wrapped in a rag. Carried down in the pack (or in hand) it keeps a diver 6 degrees warmer in the cold layers (CesspitBody.WetMin, as the sunsucker's warm belly; the status line says "warmed by a heated stone") for about two hours from when it came out of the fire (CompPitHeatedStone, saved). Then it has gone cold and is let fall (a message if it was in a diver's pack on a layer). A reason to keep a campfire going on the beach.
Files: Source/PitHeatedStone.cs (new), Source/CesspitBody.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitHeatedStone.png.

### Round 1211 (11 Dec), weighted boots

Weighted boots (OS_PitWeightedBoots, feet, shell layer; made at a tailor's bench from 30 plain leather and 25 steel; art CesspitArt.py `weightedboots`): lead in the soles, brass toecaps. On land they drag (move speed -0.5 while worn); on a cesspit layer they keep the diver's feet on the floor and they stride along, +1.1 move speed there (StatPart_PitBoots on MoveSpeed, added at startup), +0.6 in all. Something to change into on the beach.
Files: Source/PitBoots.cs (new), Source/Cooking.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitWeightedBoots.png.

### Round 1210 (11 Dec), suit wear

Going down the hole to a layer whose pressure is two or more past what a diver can stand now costs their suit (PitSuitWear.cs; the worn pit gear that adds the most pressure, else air) a seventh of its hit points ("*creak*", a message). A suit under 40% of its hit points is cracked: its wearer uses air twice as fast (CesspitBody's air step and AirLeft), the dive status line says "suit cracked and leaking", and a message says when it happens. A suit is mended as any apparel is. A reason not to push far past one's gear, besides the crushing.
Files: Source/PitSuitWear.cs (new), Source/CesspitBody.cs, Source/CesspitDive.cs.

### Round 1209 (11 Dec), buddy breathing

On a layer, a diver standing next to a colonist who is shorter of air than they are (by at least a sixth of a tank) gets a button, "Share air with ..." (PitBuddy.cs; icon CesspitArt.py `buddy`, two helmets on one hose). The two breathe from one mouthpiece until they are even: each is left with the same share of their air (their OS_PitBreath severities averaged). It saves the one in trouble at the cost of the pair.
Files: Source/PitBuddy.cs (new), Source/CesspitDive.cs, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBuddy.png.

### Round 1208 (11 Dec), the rope ladder

A rope ladder (OS_PitRopeLadder, recipe OS_PitMakeRopeLadder at a crafting spot or tailor's bench: 20 cloth, 10 wood, 2 steel; art CesspitArt.py `ropeladder`) goes in a diver's pack. On a layer, a button on the diver, "Hang the rope ladder", lets it down: the whole party on the layer gets their breath at once and can go straight up (CesspitDive.Ready). The ladder stays behind, so it is used up. Below the tether line's reach it is the one way to hurry; the button is greyed where the tether already reaches, or when nobody is waiting.
Files: Source/PitLadder.cs (new), Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitRopeLadder.png.

### Round 1207 (11 Dec), the tether winch

A tether winch (OS_PitTether, Building_PitTether in PitTether.cs; Misc, beach only; 60 steel, 40 wood, 30 cloth; art CesspitArt.py `tether`) pays a line down the whirlpool. While the party is on a layer the line reaches, every diver is clipped on: they come straight up without waiting for their breath (CesspitDive.WaitLeft), and the deep angler's lure cannot draw them off (PitLure). The line starts two layers long. The user asked for it to lengthen for ever at a cost that grows exponentially: a button on the winch, "Lengthen the line", splices on one more layer for steel and cloth taken from the beach map, each layer twice the one before (50 steel and 25 cloth for the third, 100 and 50 for the fourth, 200 and 100 for the fifth, 3200 and 1600 for the ninth, and on down the unbottom). The longest line on the beach counts; its inspect pane says how far it reaches.
Files: Source/PitTether.cs (new), Source/CesspitDive.cs, Source/PitLure.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitTether.png.

### Round 1206 (11 Dec), someone who never came up

An eighth landmark (PitLandmarks.cs, weight 1.5, layer 2 and down): what is left of a diver who never came up, on a patch of dark silt. Their pit helmet, worn through (a fifth to under half its hit points), half the time their diver's lamp, often a flare or two, a few coins. When a colonist finds it, a letter with the note they scratched on a slate, one of six ("I only came down for one more look."). No new art: the things are the mod's own.
Files: Source/PitLandmarks.cs.

### Round 1205 (11 Dec), drawn to the lamp

At night a lit diver's lamp (PitDiverLamp.cs) draws the layer's small wild things that do not hunt (a body under half a person's: sea angels, comb jellies, shrimp, little fish) in from up to 12 cells, like moths to a window, one look in three each, until six of them hang round the diver: a little drifting cloud about the light. The first time on a layer a message says so. Another side to the lamp: the hunters see it too, but the small life comes close enough to net.
Files: Source/PitDiverLamp.cs.

### Round 1204 (11 Dec), the geyser

A seventh landmark (PitLandmarks.cs, weight 1.5, any layer): a geyser, a squat cone of crust built up in rings round a vent (OS_PitFeature_Geyser, art CesspitArt.py `geyser`, three looks, bubbles going up out of the mouth) on a ring of vent crust. Once found ("a geyser. Every so often it blows, and anyone standing by it is thrown up off the floor.") it blows every 2000 ticks: a look before it puffs, then a burst of bubbles and a splash, heard (the shoal splash). A colonist within two and a half cells rides the plume and is ready to go straight back up, without waiting for their breath (CesspitDive.Ready); a message says so if they were still waiting. A place to stand when the party needs to leave in a hurry.
Files: Source/PitLandmarks.cs, Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Features/Geyser/GeyserA-C.png.

### Round 1203 (11 Dec), the shallows' own sounds
The cesspit's own sea (the surface map) on screen has its quiet sounds too, as often as a layer (PitDeepSounds, now
on the surface): small waves running up the sand and drawing back (ShallowLap1-3); glass minnows jumping in the
crystal water, bright little drops each with a faint glassy ring, as if the water were glass (ShallowPlink1/2); and
now and then a storm gull crying far off (the gulls' own Cry1 and Cry3). OS_Pit_Shallows, never the same twice running.
Made by Source/AudioGen/cloud/PitShallowsAudio.py.
Files: Source/PitDeepSounds.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitShallowsAudio.py (new),
Sounds/OpenSeas/Cesspit/ShallowLap1-3.wav, ShallowPlink1-2.wav.

### Round 1202 (11 Dec), the deep's own sounds
A layer on screen is never quite silent now: about one look in twelve (a little under once a game hour), quietly,
on the camera, one of seven sounds of the deep (OS_Pit_Deep, never the same twice running): rock settling far off
with a slow creak and a knock (DeepCreak1/2); something very large and far away calling once, low and bending,
swallowed by the water with an echo (DeepGroan1/2); a stream of bubbles going past from one side to the other
(DeepDrift1/2); the dry crackle of snapping shrimp all round (DeepCrackle1). All over a soft bed of moving water.
Made by Source/AudioGen/cloud/PitDeepAudio.py; PitDeepSounds.Tick from PitHunt.
Files: Source/PitDeepSounds.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224439), Source/staged/files/Defs/Cesspit.xml,
Source/AudioGen/cloud/PitDeepAudio.py (new), Sounds/OpenSeas/Cesspit/Deep*.wav (7).

### Round 1201 (11 Dec), wonder, heard
The good surprises of a dive are heard as well as the bad: meeting one of the rare creatures (PitRareMeet) and finding
a landmark (PitLandmarks) play a few soft glassy notes rising, bell-like, each ringing on over a breath of shimmering
air, gentle, a held breath rather than a fanfare (OS_Pit_Wonder, three clips in different keys; PitWonder.Play).
Made by Source/AudioGen/cloud/PitWonderAudio.py.
Files: Source/PitWonder.cs (new), Source/PitRareMeet.cs, Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml,
Source/AudioGen/cloud/PitWonderAudio.py (new), Sounds/OpenSeas/Cesspit/Wonder1-3.wav.

### Round 1200 (11 Dec), a hunter turns, heard
When a creature of the layer turns on a diver (PitHunt, the moment it goes hunting), it is heard where it is: two
heavy beats close together like a heart jumping, under a low swell that bends downward, a sour pair of tones grinding
against each other an octave over a deep one, and the water moving, all muffled (OS_Pit_HunterTurns, three clips at
different pitches; one voice, so a pack turning is one warning). Made by Source/AudioGen/cloud/PitHuntAudio.py.
Files: Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitHuntAudio.py (new),
Sounds/OpenSeas/Cesspit/HunterTurns1-3.wav.

### Round 1199 (11 Dec), the dive heard
Every move through the cesspit (CesspitDive.Move) is heard where the diver arrives. On a layer: the whirlpool's rush
swirling round ear to ear and darkening as it falls away, a gulp of bubbles, then the low hum of the pressure
(OS_Pit_DiveDown, two clips). At the crystal water: bubbles streaming up, rising, and the head breaking the surface
with a bright splash and water running off (OS_Pit_DiveUp, two clips). One voice each, so a party is one sound.
Made by Source/AudioGen/cloud/PitDiveAudio.py.
Files: Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitDiveAudio.py (new),
Sounds/OpenSeas/Cesspit/DiveDown1-2.wav, DiveUp1-2.wav.

### Round 1198 (11 Dec), the shallows and the clam beds heard
The surface's sea life is heard: while a shoal boils in the crystal shallows (PitBoil.Froth, six times in ten), two
seconds of small fish breaking the water, bright splashes and drops scattered left and right over a hiss of froth
(OS_Pit_ShoalSplash, three clips). A giant clam worked open creaks, a slow wet stick-slip of the hinge
(OS_Pit_ClamCreak, two clips); one that snaps shut claps, a hard dull clack (OS_Pit_ClamSnap). Made by
Source/AudioGen/cloud/PitWaterAudio.py.
Files: Source/PitBoil.cs, Source/PitClams.cs, Source/staged/files/Defs/Cesspit.xml,
Source/AudioGen/cloud/PitWaterAudio.py (new), Sounds/OpenSeas/Cesspit/ShoalSplash1-3.wav, ClamCreak1-2.wav, ClamSnap1.wav.

### Round 1197 (11 Dec), the gear heard
Two of the divers' new tools make a sound. Striking a flare (PitFlares.Light): a striker's scrape, the catch, and a
hissing, spitting burn under water settling to a seethe, crackles through it (OS_Pit_FlareHiss, FlareHiss1/2).
Throwing a bait line (PitBait.Cast): the line whipping out left to right, then a dull underwater thud and a little
cloud of bubbles where it lands (OS_Pit_BaitPlop, BaitPlop1/2). Made by Source/AudioGen/cloud/PitGearAudio.py.
Files: Source/PitFlares.cs, Source/PitBait.cs, Source/staged/files/Defs/Cesspit.xml,
Source/AudioGen/cloud/PitGearAudio.py (new), Sounds/OpenSeas/Cesspit/FlareHiss1-2.wav, BaitPlop1-2.wav.

### Round 1196 (11 Dec), the road rumbles
The cesspit had only three sounds (the bells, the whale's song). Now each time the leviathan's road shakes
(PitRoad.Shake) it is heard: a deep rumble swelling and dying over five seconds, brown noise under two slow low tones,
heard through water, with small stones and bones rattling at its peak (OS_Pit_Rumble, two clips, Rumble1/Rumble2,
made by Source/AudioGen/cloud/PitRumbleAudio.py), played at a diver.
Files: Source/PitRoad.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitRumbleAudio.py (new),
Sounds/OpenSeas/Cesspit/Rumble1.wav, Rumble2.wav.

### Round 1195 (11 Dec), the bait line redrawn
The bait line's icon (also what lies on the floor once thrown) was cramped: the meat ran off the right edge and the
hook did not read. Redrawn (CesspitArt.baitline): the coil low on the left, the line up to a lead weight, and a big
steel J-hook with its barb, a lump of red meat threaded on the shank.
Files: Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBaitLine.png.

### Round 1194 (11 Dec), the bait line
A bait line (OS_PitBaitLine, two made at a butcher's table or spot from 10 raw meat and 2 steel; art PitBaitLine
from CesspitArt.baitline: a coil, a lead weight, a hook through red meat) carried in a colonist's pack gives a
button on a layer, "Throw a bait line": it is thrown about ten cells, as far from the hole as can be found, and lies
there (OS_PitBait) for up to two hours. Every hunter within 18 cells of it, even one already hunting, leaves off and
goes to it, and while it lies there no hunter within 18 turns on anyone (PitHunt). Once a hunter has been at it half
an hour, the bait is gone ("*tug*", a message) and the hunters are free again. Kept per map, not saved.
Files: Source/PitBait.cs (new), Source/PitHunt.cs (hook ErrorOnce 81224438, hunt check), Source/CesspitDive.cs
(button, ErrorOnce 81224437), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py,
Textures/OpenSeas/Cesspit/PitBaitLine.png.

### Round 1193 (11 Dec), the diver's lamp
A diver's lamp (OS_PitDiverLamp, made at a machining table from 20 steel and a component; art PitDiverLamp from
CesspitArt.diverlamp, a squat brass lantern with a lit round glass) carried in a colonist's pack lights the way at
night on a layer: a warm white light of radius 6 goes with them (OS_PitDiverLight, moved every 250 ticks). But at
night the hunters see a diver with a lit lamp 1.4 times as far (PitHunt). A button on the colonist on a layer,
"Lamp: lit" / "Lamp: dark", puts it out to go dark and slip by. Lamps start lit; put-out lamps are kept for the
session only.
Files: Source/PitDiverLamp.cs (new), Source/PitHunt.cs (hook ErrorOnce 81224435, sight), Source/CesspitDive.cs
(button, ErrorOnce 81224436), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py,
Textures/OpenSeas/Cesspit/PitDiverLamp.png.

### Round 1192 (11 Dec), the prowler's teeth
Butchered, a reef prowler gives up 2 to 4 teeth (OS_PitProwlerTooth, PitKeepsakes). Five strung on a cord at a
crafting spot or tailoring bench make a shark tooth necklace (OS_PitToothNecklace, worn at the neck on the belt
layer, so it goes with the bladder or tank; a little social impact). On the blazing reef, any hunter but a reef
prowler itself does not turn on whoever wears it (PitHunt, PitToothNecklace.Warded). Art from CesspitArt
prowlertooth / toothnecklace (shared _sharktooth: a hooked, saw-edged white tooth on a root).
Files: Source/PitToothNecklace.cs (new), Source/PitHunt.cs, Source/PitKeepsakes.cs,
Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitProwlerTooth.png,
PitToothNecklace.png.

### Round 1191 (11 Dec), the lava newt's hide
Butchered, a lava newt gives up its hide (OS_PitNewtHide, PitKeepsakes; art PitNewtHide from CesspitArt.newthide:
a folded black skin cracked with glowing orange). A colonist with one in their pack is kept warm: a cold bite
(PitWays' Chill) does not chill them, and on a cesspit layer or the surface any hypothermia they have eases by 0.02
every 250 ticks, with a little heat glow now and then. Struck the leviathan-event idea (PitRoad has it).
Files: Source/PitNewtHide.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224434), Source/PitWays.cs,
Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py,
Textures/OpenSeas/Cesspit/PitNewtHide.png.

### Round 1190 (11 Dec), carved where it lies
A big creature killed on a layer (a FishPawn of body size 2.5 or more) has a button on its corpse, "Cut meat from
it": the nearest colonist who can reach it carves a quarter of its fish away where it lies (OS_PitCarve, ten
seconds, butchering effect), of its grade and look. The fourth cut takes the rest as a butcher would (with whatever
it swallowed and its keepsakes, less the fish already taken), gives "carved a giant where it lay" (+3) and the
carcass is gone. Cuts are kept per corpse, not saved. Patch on Corpse's buttons (PitCarve.Patch, from Cesspit.cs).
Files: Source/PitCarve.cs (new, ErrorOnce 81224432-81224433), Source/Cesspit.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1189 (11 Dec), diver's flares
A diver's flare (OS_PitFlare, art PitFlare from CesspitArt.pitflare: a red tube with a black striker cap), three
packed at a machining table from 10 chemfuel and 4 steel (OS_PitMakeFlares). A colonist on a cesspit layer with
one in their pack (or in hand) gets a button, "Light a flare": it burns red where they stand for an hour
(OS_PitFlareLight, glow radius 9, warm sparks now and then). Small wild creatures (body size under 2) in its light
that were hunting stop, start ("*startled*") and run off; for the hour, PitHunt lets no small hunter in the light
turn on anyone. The big ones do not care. Kept per map, not saved; a flare lit before a load is put out.
Files: Source/PitFlares.cs (new), Source/PitHunt.cs (hook and hunt check, ErrorOnce 81224431),
Source/CesspitDive.cs (button, ErrorOnce 81224430), Source/staged/files/Defs/Cesspit.xml,
Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitFlare.png.

### Round 1188 (11 Dec), the shelled ones' shells
Butchering the three shelled cephalopods now also gives their shell, whole (PitKeepsakes): the pearl nautilus a
nautilus shell (OS_PitNautilusShell, 70), the amber ammonite an ammonite shell (OS_PitAmmoniteShell, 90), the
orthocone its long straight shell (OS_PitOrthoconeShell, 160, beauty 9, a trophy). Their descriptions already said
the shell was worth keeping; now it is. Art from CesspitArt.nautilusshell / ammoniteshell / orthoconeshell.
Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py,
Textures/OpenSeas/Cesspit/PitNautilusShell.png, PitAmmoniteShell.png, PitOrthoconeShell.png.

### Round 1187 (11 Dec), iron scales and a megalodon's teeth
Two more butchering keepsakes in PitKeepsakes: the scaly-foot snail's iron scales come away as 10 steel, and a
megalodon has one or two loose teeth in its mouth (new item OS_PitMegalodonTooth, value 150, beauty 6, art
PitMegalodonTooth from CesspitArt.megtooth: a broad saw-edged grey triangle on a dark root). Struck two stale ideas
(the tusk whale's tusk, biome weather).
Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py,
Textures/OpenSeas/Cesspit/PitMegalodonTooth.png.

### Round 1186 (11 Dec), the keeper's fang
A lair's keeper is now remembered by its landmark (PitLandmarks keeps its thingIDNumber, saved as osLmKeepers; older
saves pad with -1). When its corpse lies on the layer, a keeper's fang (new item OS_PitKeeperFang, value 120,
beauty 8, art PitKeeperFang from CesspitArt.keeperfang) is dropped by the body with a message. Once per keeper.
Struck three stale ideas (the star whale's song, the magma wyrm's smoulder, the freeable cage).
Files: Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py,
Textures/OpenSeas/Cesspit/PitKeeperFang.png.

### Round 1185 (11 Dec), the shell midden
A sixth landmark kind in PitLandmarks (weight 2, any layer): 4 to 7 shell heaps (new OS_PitFeature_ShellHeap,
pass-through, art ShellHeap A to C from CesspitArt.shellheap: cockles, whelks and clam halves on a low mound), 1 to 3
giant clams still shut among them (opened with the clam gizmo, round 1167), two or three piles of tide shells, and
3 times in 10 a pearl. Message: "a shell midden. Something has eaten here for a very long time."
Files: Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py,
Textures/OpenSeas/Cesspit/Features/ShellHeap/.

### Round 1184 (11 Dec), the sunken shrine
A fifth landmark kind in PitLandmarks (weight 1.5, any layer): a stone diver (OS_PitFeature_Statue) on a ring of
OS_PitRuinTile, a drowned column at each corner (one may have fallen), and an offering at its feet (pearls, gold or
silver). Found like the others, within ten cells. Once found, a colonist who comes within three cells gets
OS_PitThought_Shrine (+4, a day), once a visit each, with a soft glow over the statue.
Files: Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml.

### Round 1183 (11 Dec), the wrecks' logbooks
- One find in six from the ship graveyard's wrecks (round 1166), while any are left, is a logbook instead of salvage: a letter with two pages from a boat that went down the cesspit, seven boats in all, always in the same order (PitLog.wreckLogs, saved). The Margery lowered down the well on ropes; the Patience finding them all empty, and a hole in the floor as if it were made; the Sister Ann and the bell they did not have; the Goodwife's book with their own boat in its pictures; the Long Hope's line pulled three times like a bell-pull; the Wren, who think they are the fish now; and one with no name: "We looked back."
- PitGraveyard.cs (Logs, Logbook), PitLog.cs (wreckLogs)

### Round 1182 (11 Dec), taken into the tar
- The tar crocodile beside a colonist it has downed drags them into the nearest tar within four cells, once per crocodile a visit, with a message ("somebody has to go in and pull them out")
- A colonist lying downed in tar is sinking (OS_PitTarSinking: to the waist, to the chest, to the chin; breathing goes, and it kills in about four hours). Carried out, standing again, or out of the tar, it is gone at once
- PitTarCroc.cs, from PitHunt's 250-tick list; HediffDef OS_PitTarSinking; ErrorOnce 81224429

### Round 1181 (11 Dec), dusk and dawn below
- The first time ever a party is down on a layer when the night life comes up (the two hours after 20:00), a letter, "Night comes down", says what is happening, naming the place: the day's creatures slipping away, others coming up, and some of the night's life hunts. The first time they are down at dawn, "Morning comes down". Once a game each (PitLog.duskTold, dawnTold, saved)
- Also checked: every one of the 656 roster creatures has its item icon and all three animal views
- PitDuskDawn.cs, from PitHunt's 250-tick list; ErrorOnce 81224428

### Round 1180 (11 Dec), the last idle creatures
- A second sweep of every roster creature against the code found seven more with nothing of their own. Five rare visitors join the meetings table, each with its thought: the glass stag walks past and the crabs bow, and so does the diver (+3); the hummingfish is seen where it is for once (+3); the kettle octopus over her eggs in the hottest crack (+2); the thunderbird goes over the drowned sky, its wingbeats the thunder (+5); the brinicle rotifer thaws and its crowns start to spin (+3)
- Two day creatures get ways (PitWays): the saltfin's congregation scatters as one (Alarm); the sea angel's orange heart flares (Dazzle)
- Every creature on every roster now has a way, a hunt, a meeting or a script of its own
- PitRareMeet.cs, PitWays.cs; five thoughts

### Round 1179 (11 Dec), meeting the rare visitors, the other nine
- The table of meetings (PitRareMeet) is complete: every rare visitor that had nothing to do now has its moment with the first diver to come within reach on a visit, each with its own thought:
- the phantom jelly drifts over without noticing (+3); the brimstone hellbender soaks, content, in the hottest spring (+2); the great auk of the brine lake blinks as if to ask what year it is (+3); the sponge hermit's eyes come up out of the sponge a diver reaches for (+2); the paper argonaut is let past by the kraken's garden, and the diver with her (+4); the prism kingfisher drops past and leaves colours with no names (+4); hallucigenia walks past and nobody can tell which end is its head (+2); the moon hare grazes the dust round a diver's boots (+3); the titanichthys swims over, toothless jaw open (+4)
- PitRareMeet.cs (nine more rows); nine thoughts in Cesspit.xml

### Round 1178 (11 Dec), meeting the rare visitors, layer 1
- Twelve rare visitors had nothing to do but be there (checked against the code: the bloomback dugong, golden manta, snowball sunfish, phantom jelly, brimstone hellbender, pickled plesiosaur, sponge hermit, paper argonaut, prism cuttle, hallucigenia, moon hare, titanichthys). A table of meetings now gives each a moment, the first time a diver comes within reach on a visit: a mote, a message and a thought of its own. Layer 1's three first:
- The bloomback dugong lets the diver pick a flower off its back ("picked a flower off a dugong", +4 for two days)
- The golden manta turns a slow loop over the diver while the reef watches ("the golden manta looped over me", +5 for three days)
- The snowball sunfish, a frosted manul, glares down from a ledge and hisses ("glared at by a snowball", +2 for a day)
- Also checked: things left behind on a layer already go to the lost property office (PitLost.Left, round 639), so that old idea is struck
- PitRareMeet.cs, from PitHunt's 250-tick list; three thoughts; ErrorOnce 81224427

### Round 1177 (11 Dec), silt clouds
- The soft floors (pit silt, dark silt) are fine as flour: anyone on them who is fighting hand to hand, has just been hurt, or is fleeing kicks up a cloud that hangs and blocks sight for a few seconds (a little of the game's own blinding smoke), "*silt*" over the first of a look; at most a dozen clouds a look
- Fights on the garden's silt and the deeper dark silt go murky, for both sides; the rock and sand floors stay clear
- PitSiltCloud.cs, from PitHunt's 250-tick list; ErrorOnce 81224426

### Round 1176 (11 Dec), the backlog checked against the code
- Before building more from the old idea lists, each open line was checked against the source; six were already done or no longer fit and are struck with a note saying where: the catch log and the bestiary page (the pit log), air pockets (PitLandmarks), the deep lantern's light (its glower), the inkwing's ink (its Ink way), and the bubble carp's breath (dropped: it lives where nobody needs air)
- No code changed; the art check of every OpenSeas texture path in the defs found nothing missing (the "missing" ones live in Source/staged/files/Textures and are placed by install.ps1)

### Round 1175 (11 Dec), sea fire in the shallows
- The surface's own small life: two nights in three the crystal water is full of the tiny things that light up when stirred. A colonist moving through it at night leaves blue light round their feet, and the first time each night has "the sea lit up under my feet" (+2 for a day); the first of a night gets a message
- PitSeaFire.cs, from PitHunt's 250-tick list (the surface too); thought OS_PitThought_SeaFire; ErrorOnce 81224425

### Round 1174 (11 Dec), the weed sprites go up
- At dusk on the drowned garden (the two hours after 20:00, when the day's life gives way to the night's) the weed sprites do not slip away out of sight like the rest: the whole flock swims to the hole together, flickering green, and goes up it with a puff of bubbles. A message the first evening a colonist is there to see it
- They go to the open cell beside the hole nearest each (the hole is solid)
- PitSpriteRise.cs, from PitHunt's 250-tick list; ErrorOnce 81224424

### Round 1173 (11 Dec), the vents breathe
- The vent crust shimmers: every look, a few crust cells near each diver throw a heat glow
- About once an hour the vents breathe out together: every diver standing on vent crust hears "*hiss*" and is scalded a little (burn 3) unless their gear cools them, so it pays to step off the crust
- Gold in the crust: a diver on vent crust may scrape out a few flecks of gold (2 to 5, "*scrape*", a message), laid down by the water as real vents lay down metal; at most three a visit. A reason to stand on the crust anyway
- PitVents.cs, from PitHunt's 250-tick list; ErrorOnce 81224423

### Round 1172 (11 Dec), the glass-faced pit helmet
- A use for pit glass: the glass-faced pit helmet (OS_PitGlassHelmet), the pit helmet with its porthole cut out and a wide faceplate of pit glass bolted in. Pressure +1.5 (the pit helmet's is +1), the same air; 40 steel, 20 pit glass and a component at a machining table, Crafting 5, Machining
- New icon (pitglasshelmet() in CesspitArt.py: brass, a pale cyan faceplate ringed with bolts); worn, it uses the game's advanced helmet like the pit helmet
- Defs and art only

### Round 1171 (11 Dec), the glass forest's spires are glass
- The glass forest's 45 spires were marble; now they are real glass: OS_PitGlassSpire, a natural rock on the game's rock atlas tinted pale cyan (no new wall art), which never scatters on ordinary maps
- Mined, a spire gives pit glass (OS_PitGlass, new art PitGlass.png: three pale cyan shards; 12 a spire, 4 silver each): a reason to bring a miner to the glass forest. A use for it (pit suits, the gear bench) is left for later
- Defs only and art: Cesspit.xml (the spire, the item, the genstep's spireRock), pitglass() in CesspitArt.py

### Round 1170 (11 Dec), company in the pressing dark
- Down in the pressing dark nobody wants to be on their own: an awake diver with no other colonist within six cells is "alone in the pressing dark" (-3); one with another within three has "a hand on my shoulder in the dark" (+1). Both renew while they hold and fade a tenth of a day after
- A reason to dive the pressing dark in pairs
- PitDarkCompany.cs, from PitHunt's 250-tick list; thoughts OS_PitThought_AloneInDark, OS_PitThought_HandInDark; ErrorOnce 81224422

### Round 1169 (11 Dec), the lamplighter's round
- At night in the sunken city the lamplighter octopus leaves its lamps lit behind it: beside a standing wall it may light a window there ("*lit*"), a warm glow that stays (OS_PitCityLamp), no two within four cells, at most fourteen on the layer; the first of a visit gets a message
- At dawn every window goes dark again
- PitLamplighter.cs, from PitHunt's 250-tick list; ErrorOnce 81224421

### Round 1168 (11 Dec), waking in the amber
- Once a visit to the amber trench, a diver standing within two cells of an amber stone may see it crack ("*crack*", an amber dust puff): what was caught in it swims out alive beside it, an amber ammonite, an orthocone or an anomalocaris (the gentler old things, never the trench's hunters), "as if it had only closed its eyes"
- The diver who saw it has "saw something wake in the amber" (+3 for two days)
- PitAmberWake.cs, from PitHunt's 250-tick list; thought OS_PitThought_AmberWake; ErrorOnce 81224420

### Round 1167 (11 Dec), opening the giant clams
- Each giant clam on the pearl beds has an "Open the clam" gizmo until it is opened: the nearest colonist on the layer who can reach it goes and works it open with a knife (OS_PitOpenClam, about five seconds, a progress bar)
- Three in ten hold a sea pearl (now and then two, "a pearl!"); one in twelve snaps shut on the diver's hand first ("*snap*", a small bruise, nothing in it); the rest are "empty". Each clam opens once
- PitClams.cs (CompPitClam on OS_PitFeature_Clam, JobDriver_PitOpenClam); ErrorOnce 81224419

### Round 1166 (11 Dec), the ship graveyard's holds
- A diver standing beside wreck timbers in the ship graveyard may feel about in the weed and find something: a rotted purse of silver, iron fittings, a sealed box of machine parts, a ship's medicine chest, now and then a little gold ("*found*", a message saying what). Each timber gives once, at most four finds a visit
- The timbers nearest a diver now and then groan as something moves the water ("*groan*")
- PitGraveyard.cs, from PitHunt's 250-tick list; ErrorOnce 81224418

### Round 1165 (11 Dec), reading the drowned books
- A diver with Intellectual 8 or more who stays by the same drowned bookshelf for about half an hour reads it ("*reading*") and learns from it (Intellectual experience); each shelf is read once
- Once a visit to the drowned library, that reading gives the next piece of the cesspit's history ("made out, between the lines of a drowned book,"), the fourth way to learn it after the mosaics, the bookworm and the salt pillars; otherwise a quiet message
- PitLibrary.cs, from PitHunt's 250-tick list; ErrorOnce 81224417

### Round 1164 (11 Dec), loose fossils in the fossil bed
- A diver standing beside a fossil slab on the fossil bed may prise a loose fossil out of it ("*chip*", a message): a flake of buff stone with a ribbed ammonite coiled in it (OS_PitFossil, new art PitFossil.png; 45 silver, beauty 4, keeps forever)
- Each slab gives one, at most three a visit to the layer: a small reason to dive the fossil bed in autumn
- PitFossils.cs, from PitHunt's 250-tick list; art pitfossil() in CesspitArt.py; ErrorOnce 81224416

### Round 1163 (11 Dec), the mirror floor's reflections
- A diver standing on the mirror floor may see their reflection a moment late: it looks up after they have looked down ("*late*", a message, "my reflection was late" -1 for a day), once a visit each
- The pale sole, the one thing there with no reflection, shows it: the first time a diver comes within two cells of one on the mirror floor, "*no reflection*" and a message, once a visit
- PitMirror.cs, from PitHunt's 250-tick list; thought OS_PitThought_LateReflection; ErrorOnce 81224415

### Round 1162 (11 Dec), the hollow moon's quiet
- Moon dust floats up at a step and hangs: on any layer that has it, a diver walking on it raises a slow pale puff where they are
- On the hollow moon every awake diver has "the quiet of the hollow moon" (+2: no sound at all but their own breathing), renewed while they stay and lasting a quarter of a day after
- PitHollow.cs, from PitHunt's 250-tick list; thought OS_PitThought_HollowQuiet; ErrorOnce 81224414

### Round 1161 (11 Dec), the sulphur springs smell
- On the sulphur springs every awake diver has "the smell of the sulphur springs" (-2: rotten eggs and struck matches, through the helmet), renewed while they stay and lasting a quarter of a day after
- The sulphur chimneys now and then belch a sour yellow cloud ("hiss"); a diver within three cells breathes some of it (a little toxic buildup, "cough"): keep off the chimneys
- PitSulphur.cs, from PitHunt's 250-tick list; thought OS_PitThought_SulphurSmell; ErrorOnce 81224413

### Round 1160 (11 Dec), the brinicles freeze
- On the brinicle field the icicles of brine freeze what touches them. A diver beside one may brush it (at most once an hour): frozen to it a moment, a little hypothermia, "frozen!"; the field creaks round them now and then
- A small creature beside one may be frozen where it stands for twenty seconds, "frozen in", held like a fly in ice and easy to take; the first time each layer a message says so
- PitBrinicle.cs, from PitHunt's 250-tick list; ErrorOnce 81224412

### Round 1159 (11 Dec), the brine pools pickle
- Anything that would rot (a fish, a corpse) lying on brine, on any layer, does not rot at all while it lies there: the brine keeps it
- On the brine lake, a small creature that is not one of the brine's own (the brine fire ants, sanderlings, basilisks and leeches) and strays into the brine sickens in it, more each few seconds it stays, and dies there if it does not get out, and keeps. The first time each layer a message: nothing lives in the brine, but what dies there keeps. Divers in their suits are not touched
- PitBrine.cs, from PitHunt's 250-tick list; ErrorOnce 81224411

### Round 1158 (11 Dec), the sunsucker's sun
- The sunsucker of the crystal shallows lies still on the sand by day, drinking the sun through its back (it no longer wanders off), and from 19 to 22 o'clock it gives the sun back: a gold light moving with it over the darkening shallows. The night risers from layer 1 that make light carry it on the surface too
- PitLiveLight now runs on the cesspit's own sea as well as the layers, its lights kept per map; the sunsucker's gold is in PitGlow (its imagined dishes glow gold too); ErrorOnce 81224410

### Round 1157 (11 Dec), rainbows in the shallows
- On the cesspit's own sea, in the high sun (11 to 15 o'clock, no rain, a bright sky), a prism perch near a colonist turns now and then and throws a rainbow: a little spray of every colour round it. The colonist who sees it gets "rainbows in the shallows" (+2, half a day; once a day each)
- PitPrism.cs, from PitHunt's 250-tick list on the surface; thought OS_PitThought_ShallowsRainbow; ErrorOnce 81224409

### Round 1156 (11 Dec), the shoal boils
- On the cesspit's own sea, at dawn and at dusk, one day in two, a shoal of glass minnows comes up in the shallow crystal water near the beach and boils there for an hour: the water froths silver over a patch of it, six to ten glass minnows are in it, and a message says fishing there will be good
- While it boils, fishing on the cesspit lands a full catch of its fish instead of half (PitShoreFishing): a reason to have a fisher on the beach at first light
- PitBoil.cs, from PitHunt's 250-tick list on the surface; per map, not saved; ErrorOnce 81224408

### Round 1155 (11 Dec), lights that swim
- The creatures that make their own light (PitGlow's list, now with the lantern jelly and the lamplighter octopus too) only lit their dishes. Now at night on a layer each one alive carries a small light of its own colour with it (radius 3.5), moved to where it is every few seconds, so the dark is pricked with moving lights and a diver can see what is coming. At most 24 at once, the nearest to the divers first; by day they go out
- PitLiveLight.cs from PitHunt's 250-tick list, an unseen glower OS_PitCreatureLight; lights left from a loaded game are put out; ErrorOnce 81224407

### Round 1154 (11 Dec), the bubble carp's bubble
- The bubble carp of the crystal shallows blows its bubble when threatened, and it was said never to work. Once, it does: the first shot fired at each carp from a ranged weapon is lost in the bubble ("pop!", a puff of bubbles) and does it no harm. After that the bubble is gone; blades are never stopped
- PitBubble.cs, from FishPawn.PreApplyDamage; kept per game session, not saved

### Round 1153 (11 Dec), a hurt diver draws hunters
- Blood in the water (PitLife, round 72) drew the hunters only to a bleeding creature. Now a bleeding diver draws them too: an idle hunter within eighteen cells turns and makes for them, and now and then "blood in the water" rises over the diver while one is coming. Bandage the hurt before going on
- PitLife.Blood

### Round 1152 (11 Dec), the dawn battle
- In the kraken's garden, in the two hours after dawn, when the day's sperm whale has come down and the night's kraken has not yet gone, the two go for each other from wherever they are on the layer, once each dawn, with a message: stay well back, and whatever is left will be worth picking over. Divers near the fight get the giants' fight thought as with any rivals
- A creature in the middle of a fight no longer slips away at the changeover (CesspitLife.SlipAway), so neither leaves mid-battle
- PitHunt.DawnBattle (the rivals' Fight); ErrorOnce 81224406

### Round 1151 (11 Dec), the otter's pearl
- A sea otter of the pearl beds, butchered, has a sea pearl on it one time in three: the pearls it keeps from the clams it breaks
- Once a visit, by day, a curious otter that floats up to a diver may look at them a long moment and leave a pearl at their feet ("a gift"), with a message
- PitKeepsakes.cs (the butchered one); PitOtter.cs from PitHunt's 250-tick list (once per layer map, not saved); ErrorOnce 81224405

### Round 1150 (11 Dec), the deep angler's lure
- In the sponge garden at night, a diver within nine cells who can see a deep angler's lure drifts a cell toward it now and then ("drawn to the light"), and the first time a message says they keep drifting toward a little light without quite meaning to
- Drawn to within two steps, the angler strikes first, as the lamp-jaw does: a bite and a moment's stun, once for each angler and diver
- PitLure.cs (Draw; Strike shared with the lamp-jaw); ErrorOnce 81224389

### Round 1149 (11 Dec), the dust bear waits it out
- The first time a dust bear of the hollow moon dies on a layer it has only dried up into a barrel ("dries up" over it). If its body is still lying there an hour later, not butchered, it drinks the water, uncurls and ambles off, with a message. The second time it is dead
- So butcher it soon, or come back for it: an hour is all it needs (the idea said a day, but a layer seldom lasts that long)
- PitTun.cs (Died from FishPawn.Kill, Tick from PitHunt); kept per game session, not saved; ErrorOnce 81224403, 81224404

### Round 1148 (11 Dec), the kraken's arms
- The great tentacles of the kraken's garden lie still until the kraken is on the layer; then those within twenty cells of it stir (silt rising off them now and then), and the first time each visit a message says the garden has begun to move, like the fingers of a waking hand
- A diver passing right beside a stirring tentacle may be grabbed (each tentacle at most once an hour): it curls round them and squeezes, a little crushing and a three-second hold, "grabbed!", and lets go slowly, as if it had only wanted to know what they were
- PitKrakenArms.cs, from PitHunt's 250-tick list; per layer map, not saved; ErrorOnce 81224402

### Round 1147 (11 Dec), the carving and the clear one
- The gargoyle ray, caught on the sunken city's roofs by daylight, sits there as a carving, still and unseen, until a diver comes within three cells; then it opens its eyes, spreads its wings of skin and glides off, with a message. By night it is seen and hunts as before
- The glass octopus of the sponge garden is all but invisible: unseen while calm, it shows itself only when a diver comes right up to it, and slips back into the sponges
- Both join PitAmbush's ambushers (startled ones, like the mimic octopus); if either turns on a diver while hidden, the strike has its own words

### Round 1146 (11 Dec), the pilotfish's omen
- By day on the leviathan's road, the first time a diver comes within ten cells of a pilotfish, a message: a striped school swimming ahead of nothing; they go before the leviathan, and it will pass along the road tonight
- And it does: that night, if no leviathan is on the layer, one comes in from near the edge (once), with a message, and the road shakes at once
- PitRoad.cs (Omen, Comes); remembered per layer map, not saved; ErrorOnce 81224401

### Round 1145 (11 Dec), the leviathan's road shakes
- Now and then on the leviathan's road (more often at night, when it goes about) the ground shakes as something enormous passes far below: the screen shakes, a message (one of three) says so, dust goes up round every diver and they stagger a moment, and up to a dozen loose things on the floor slide a cell along. Nothing is hurt
- PitRoad.cs, from PitHunt's 250-tick list (one in sixty each few seconds by day, one in twenty-five by night); ErrorOnce 81224400

### Round 1144 (11 Dec), the black maw closes
- Once a visit to the black maw, a while after the party comes down (once a diver has been there an hour, then one chance in twenty each few seconds), the floor shakes and three curved rows of new teeth stand up out of it far from the hole (22 cells or more), each closing in a little of the layer, with a message: it is safest near the hole
- New teeth never come up on a pawn, an item or a building, nor within twelve cells of the hole
- PitMaw.cs, from PitHunt's 250-tick list; once per layer map, not saved; ErrorOnce 81224399

### Round 1143 (11 Dec), tar pools hold on
- The tar pools (on the tar pits of layer 4 and the black maw) were only slow ground. Now anything that does not fly and stands in tar is "stuck in tar": moving halved, wearing off about twenty seconds after it gets out ("stuck!" over a diver newly caught)
- A creature that wanders into a pool is stuck the same way, slow enough to catch or spear: a reason to drive things toward the tar
- PitTarPools.cs, from PitHunt's 250-tick list; hediff OS_PitTarStuck; ErrorOnce 81224398

### Round 1142 (11 Dec), pairs and packs avenge
- The ironclaw sea scorpions of the amber trench hunt in pairs now: when one turns on a diver, the other of its pair turns with it ("and the other of its pair with it")
- A pack hunter (aurora orca, reef prowler, Humboldt squid, white cell, ironclaw) killed by a diver: the rest of its kind within 30 cells that are not already hunting turn on the divers, with a message naming the killer
- PitHunt.Packs and Avenge, from FishPawn.Kill (FishSwim.cs); ErrorOnce 81224397

### Round 1141 (11 Dec), hunters come in from the dark
- After dark, on a layer already stocked, a hunter (the sixgill shark on the twilight shelf, and every other night hunter) no longer appears where it will be: it comes in from near the edge of the layer, out of the divers' sight, and makes its way in. A fresh layer is still stocked all at once
- CesspitLife.Restock and Edge (CesspitFish.cs): a swimmable cell within eight cells of the map's edge, falling back to the usual spot if there is none

### Round 1140 (11 Dec), the light-eaters darken the garden
- At night each light-eater on the glass garden drinks the light out of a glass flower it is beside ("sip" over it now and then), and that flower goes dark until dawn, when every one drunk dark lights again: the garden goes dark in trails behind them as the night goes on
- The glass flower's glower is now CompGlower_GlassFlower (lit unless drunk); the drunk flowers are kept per layer, not saved
- PitLightEater.cs, from PitHunt's 250-tick list; ErrorOnce 81224396

### Round 1139 (11 Dec), the pulse fleas leap on the beat
- On the beating heart, on the very tick the floor swells (the first pulse PitStir draws, every 150 ticks), every pulse flea that is not fleeing leaps at once, one or two cells, with a puff where it lands, and then sits quite still until the next beat
- Fleeing ones (Alarm) are left to run, beat or no beat
- PitPulse.cs, from PitHunt.MapComponentTick at now % 150 == 13; ErrorOnce 81224395

### Round 1138 (11 Dec), fishing the crystal water
- Fishing from the cesspit's beach used to land ordinary sea fish (crystal water is the game's shallow ocean made over). Now the game's fishing on the cesspit's own map lands what swims there at that hour: the shallows' five by day, with the night risers from layer 1 after dark
- Each ordinary fish in a catch becomes one of them, half as many (at least one), since they are worth more; graded by the fisher's Animals skill like any catch
- PitShoreFishing.cs, called first in FisherEye.Catches_Post; ErrorOnce 81224394

### Round 1137 (11 Dec), the garibaldi's patch
- Each garibaldi on the kelp cathedral keeps the spot where it is first seen as its patch, and chases off it every small fish that is not a hunter (up to twice its size) that comes within four cells: they flee from it, "off!" over it now and then
- A diver who stands on the patch, within two cells, is thumped on the mask, "thump!" (at most once an hour each): harmless, and very rude
- A garibaldi that has wandered more than eight cells from its patch with nothing to do goes back to it
- PitGaribaldi.cs, from PitHunt's 250-tick list; patches kept per layer, not saved; ErrorOnce 81224393

### Round 1136 (11 Dec), the mourning whale sings
- Now and then (about every hour and a half while the colony is on the layer) the mourning whale sings over the whale fall: a long low moan that rises and falls, "ooooooo" over it
- Every awake diver within 25 cells hears it: "heard the mourning whale" (+3, a day), the saddest thing they have heard, and they could not stop listening
- PitWhaleSong.cs, from PitHunt's 250-tick list; sound OS_Pit_WhaleSong (Sounds/OpenSeas/Cesspit/WhaleSong1-2, made by Source/AudioGen/cloud/PitWhaleAudio.py); ErrorOnce 81224392

### Round 1135 (11 Dec), the field of bells rings
- By day, a diver who comes within three cells of a clapper bird sets it going in or out of its nest in a bell, and the bell rings: a small dull brass note through the water, "ting" over it (each bird at most once an hour)
- At night, now and then, a bell ringer knocks a great sunken bell with its head somewhere on the field, and its low long toll is heard over the whole layer, "BONG" over it
- PitBells.cs, from PitHunt's 250-tick list, only on a layer that is the field of bells; sounds OS_Pit_BellClap and OS_Pit_BellToll (Sounds/OpenSeas/Cesspit/, made by Source/AudioGen/cloud/PitBellAudio.py); ErrorOnce 81224391

### Round 1134 (11 Dec), the hole breathes
- Every two to four hours on a layer the hole breathes out: splashes and "the hole breathes out" over it, and everything swimming within six cells of it (but the great ones, body size over 3) is pushed three cells back
- A third of the time the breath brings up a little of the layer below's plant as it is this season (1 or 2, left by the hole) with a message naming the place: a look at what is down there before going
- PitBreath.cs, from PitHunt's 250-tick list (when it next breathes is kept per map, not saved); PitStrand.Harvest shared; ErrorOnce 81224390

### Redesign 1 (9 Dec), the drowned launderette made over
The launderette's seven were the same seven as every other floor (crab, jelly, fish, squid, ray, shark, seal). Now: the odd-sock cucumber (a sea cucumber; sheds a piece of itself and keeps away from divers), the suds salp (a ring of salps; scatters when hurt, lets its buds go when it dies), the lint mouse (a sea mouse; follows divers, prickles), the spin dolphin (nurses its hurt), the ironing lobster (a slipper lobster; hot pinch, shuts its plates), the tumble sea snake (the hunter; wraps and numbs) and the dryer bear (the rare one; hugs and does not let go). Every feature works as before, done by the new animals. Ways in the new PitWays.cs; plan in Design/Redesign.md.

### Redesign 2 (9 Dec), the fallen stars made over
The comet crab is a comet urchin (spines), the meteor snail a meteor chiton of iron plates (shuts tight; still gives steel), the star whale a star siphonophore (a drifting chain longer than a whale; its threads sting, PitStings; still a giant for the thoughts), the nebula eel a nebula ribbon worm (still the hunter; grips with a poisonous proboscis), the constellation ray a constellation basket star (lets go an arm and gets away). The sea angel was already its own animal and stays. Also fixed: three launderette ways had gone in mixed up in redesign 1 (the spin dolphin had ink and grip, the dryer bear mend, the lint mouse no prickles); now as their descriptions say.

### Redesign 3 (9 Dec), the salt cathedral made over
The halite crab is a halite horseshoe (a horseshoe crab that moults its salt crust; keeps away from divers), the salt sunfish a salt sea hare (a cow-sized sea slug that licks the pillars; inks), the pillar eel a pillar seahorse (the father's young swim free if he dies), the brine shark a brine sawfish (still the hunter; its salt-rough skin grazes whoever strikes it), the censer jelly a censer pyrosome (hangs on its own thread; a new way, Dazzle: hurt, it flashes and stuns whoever hurt it), the rose window ray a rose window sand dollar (the rare one; sinks flat and lets its shell take the blow). The saltfin stays a fish. Drawn without legs.

### Redesign 4 (9 Dec), the lost property office made over
The tagfish is a swarm of tag hoppers (sand hoppers; startle one and they all spring away), the odd-sock eel an odd-sock nudibranch (a sock-striped sea slug that stings with stolen stings, PitStings), the clerk crab a clerk shrimp (a pistol shrimp that punches tickets with its snap; grab it and the snap stuns), the moth jelly a moth sea butterfly (shy), the night porter a triggerfish (still the hunter, still files what is left on the floor; hangs on to what it bites), the pocket-watch snail a pocket-watch scallop (snaps shut), the unclaimed whale an unclaimed walrus (claimed with a ticket as before; at dawn it hauls out and bellows instead of blowing; the thought, letter and messages rewritten).

### Redesign 5 (9 Dec), the drowned bathhouse made over
The loofah crab is a loofah star (a puffy cushion star that comes and scrubs a diver who stands still; still gives bath salts), the towel ray a towel flatworm (still wraps a diver out of the pool; cut in two, both halves swim off), the steam eel a steam lungfish (lies out the cold nights in the empty basins; slips away from divers), the scald shark a scald barracuda (still the hunter; its bite scalds), the plug snail a plug sea squirt (pulled out, the pool drains as before; clenches tight when struck), the bath matron a hippopotamus (keeps order and scrubs as before; the thoughts that called her a seal rewritten). The soapfish is a real soapy fish and stays.

### Redesign 6 (9 Dec), the drowned clockworks made over
The cogfish is a cog limpet (a brass limpet whose shell rim is toothed like a cog; it clamps flat when touched; still gives brass cogs), the tick crab a tick firefly (a sea firefly in a two-halved brass shell that snaps shut once a second and blinks; frightened, it dazzles; its shell is still the kitchen timer, now the tick firefly timer), the pendulum ray a pendulum sea lily (a crinoid hanging from the great pendulum; still mesmerises a diver under it by day; grabbed, it sheds an arm), the cuckoo eel a cuckoo toadfish (still pops out on the hour at night and calls; venomous back spines), the ratchet shark a ratchet mantis (a mantis shrimp, still the night hunter, still clicks as it comes; its blow numbs), the hourglass snail an hourglass peanut worm (pinched like an hourglass and full of the pale sand; still gives hourglass sand; its cuts close). The grandfather is kept (his own clock-faced turtle), with a new drawing of his own. Ways in PitWays.cs.

### Redesign 7 (9 Dec), the drowned observatory made over
The lensfish is a lens copepod (glass-clear, two great lens eyes like field glasses; still magnifies the floor by day; hurt one and the cloud scatters), the orrery crab an orrery brittle star (a planet on each arm tip, turned round its sun of a disc; sheds an arm), the chart ray a chart wobbegong (a carpet shark flat as a rug, spotted like a star chart; still copied as a chart while it lies still; its bite holds), the comet eel a comet flying fish (still the wish at night; will not let a diver near), the eclipse shark an eclipse sea lion (still the night hunter that puts out the floor's lights; its bite chills; the thirteenth constellation keeps its old name, the Shark's Shadow), the moon snail a moon abalone (its mantle draws over its glowing shell as it wanes; still the moon shell calendar; clamps to the floor), and the astronomer is a vast old narwhal (it points with its tusk; it comes and keeps beside a diver; still leaves its eye for the star lamp). Ways in PitWays.cs.

### Redesign 8 (9 Dec), the drowned nursery made over
The cradle fry are cradle lancelets (glass-clear slivers in clouds; still rocked to sleep into a cradle; hurt one and the cloud scatters), the rattle crab a rattle boxfish (a pink box full of swallowed pebbles; its box is the rattle, now "rattle box"; frightened, a bitter cloud and gone), the mobile jelly a barnacle mobile (goose barnacles on a turning scrap of driftwood; still the nap underneath; dead, its young drift off), the lullaby eel a lullaby pipefish (still hums; slips away from divers), the bogey shark a bogey frogfish (still the thing under the bed and the night hunter, still afraid of the light; its mouth holds), the nightlight snail a nightlight oyster (its shell still glows; shuts tight), and the nursemaid is a vast old manatee (still rocks every cradle and keeps the hunters asleep; she comes and minds a diver). Ways in PitWays.cs.

### Redesign 9 (9 Dec), the sea's post office made over
The stampfish is a stamp mudskipper (red and cream, a sucker under its chin; still peels off as a stamp for the album; skips away), the franking crab a franking paddlefish (brings its round-ended paddle down on every letter; they scatter), the envelope ray an envelope mussel (lies shut like an unopened envelope; shuts on a hand), the sealing-wax eel a sealing-wax fireworm (still seals and expresses the colony's letter at night; burning bristles), the dead-letter shark a dead-letter ray (an electric ray; still the night hunter with letters in its stomach; shocks whoever strikes it), the inkwell snail an inkwell fanworm (a black tube and a quill of a crown; still writes fortunes; whips into its tube), and the postmaster is a vast old pelican (his pouch of post; still hands divers letters from home and sorts a rack in one look; he comes up to divers; his pouch, not a shell, makes the post box). The turtle at the bottom of the sea in the "letter from home" thought is a pelican now. Ways in PitWays.cs.

### Redesign 10 (9 Dec), the drowned fairground made over
The candyfloss jelly is candyfloss coral (a fluffy pink soft coral let go of its rock; still the afters at the bar and a prize; a tuft comes away), the hoopla crab a hoopla penguin (crested with prize-coloured tufts; still stands still under a ring for the goldfish; comes to see a diver, which helps), the dodgem ray a dodgem porcupinefish (cherry red and chrome-spotted, puffs up as it bumps; still bumps divers and the hunter; spines), the ghost-train eel a ghost-train olm (a blind white salamander with pink gills; still the jump and the ghost train; the others turn and go), the barker shark a barker cormorant (still the night hunter, croaking roll up; its beak holds), the mirror carp mirror sea moths (polished like looking glass; still the hall of mirrors; flash when hurt), and the calliope whale a calliope iguana (cream and gilt like a carousel dragon; its snort plays the organ; its nose-pipe, not a blowhole, makes the steam organ). Ways in PitWays.cs.

### Redesign 11 (9 Dec), the drowned railway station made over
The porter crab is a porter jawfish (all head and mouth; carries a lost teacup about, and the season ticket in its jaws; comes up beside a diver as if they had luggage), the signal ray a signal gurnard (a flying gurnard, grey spotted signal red; its fan fins flash open when hurt), the whistle fish a whistle razorfish (a brass shrimpfish that swims head down in shoals and whistles through its tube snout; the shoal scatters at a hurt), the coal eel a coal tardigrade (a creased black water bear with ember spots and the ever-coal inside; pulls itself in when hurt), the guard shark a guard swordfish (navy and pale beneath, the hunter; numbs with the flat of its sword and punches the ticket with the tip), the tail-lamp snail a tail-lamp glowworm (a railroad worm with green side lights and a red tail lamp; a numbing bite), and the night mail a chain of dark comb jellies lit with yellow windows (still the rare one). The platform ticket, season ticket and trunk texts follow. Drawn without legs.

### Redesign 12 (9 Dec), the drowned lido made over
The bathing-cap jelly is a bathing-cap sea pansy (a round pink disc petalled with white polyps like a flowery rubber cap; lights up green when touched; still the ices at the sushi bar, now pansy ices), the costume mullet a costume humbug (a damselfish banded navy and white like an old bathing costume; does lengths in shoals, scatters when one is hurt, still surfs the wave machine and holds up the gala scorecards), the deckchair crab a deckchair plaice (cream spotted red like deckchair canvas; lounges on the terraces and slides away when anyone comes; the deckchair is found under one), the turnstile eel a turnstile caecilian (a legless amphibian ringed brass; reads tickets with its feelers and winds round the ankles of the ticketless), the chlorine ray a chlorine goby (a neon cleaner goby with a glowing green stripe; comes up to divers and goes over them, taking off stings and lampreys), the drain shark a drain snakehead (the hunter; breathes air, so it follows divers into the pools of air; still comes out at closing time and still holds the lost property), and the lifeguard a great capybara (still the rare one; hunters keep off while it is on duty, and it whistles, as capybaras do). The thoughts, the deckchair, the whistle and the gala cup texts follow. Drawn without legs.

### Redesign 13 (9 Dec), the drowned department store made over
The mannequin crab is a mannequin egret (plaster-white, lace plumes like a stole; holds a pose in the windows, and a diver beside it holds the same pose; the flock goes all at once), the hatbox snail a hatbox lamp shell (a brachiopod, its two shells a hatbox and its lid, cream banded pink; shuts tight when hurt; its shell is still the hatbox), the price-tag squid a price-tag butterflyfish (white as card, a black spot like the punched hole and a thread trailing like the string; its spot flashes; still the specials board), the lift-operator angler a lift-operator spider (a diving bell spider whose bell of air is the lift car; takes divers up and calls the floors; a venomous bite), the fur-coat cuttle a fur-coat sloth (hangs among the coats and comes slowly to see what kind of coat you are; standing still beside one, a diver is a coat), the floorwalker shark a floorwalker crocodile (the hunter, charcoal with pale cuffs; what it seizes it holds; the badge and the lift music as before), and the grotto seal a grotto reindeer (white-ruffed, red-harnessed, tinsel in its antlers; still the rare one, still the presents and the sack). The till, hatbox, badge, present, pose and "the grotto reindeer is dead" texts follow. Stub legs where it has legs.

### Redesign 14 (9 Dec), the drowned planetarium made over
The usher crab is an usher pineconefish (gold-armoured like braid, a light on its jaw it blinks like a torch; comes up to divers and shows them to the tip-up seats), the dome jelly a dome larvacean (a little tadpole in a dome-sized house of clear blue mucus threaded like a star chart; leaves its house behind when hurt; the house hangs over the dining room at home), the orrery fish orrery whirligigs (gold-spotted whirligig beetles that go round the projectors in orbits, and round a diver who stands still; the system scatters when one is hurt), the projector octopus a projector stargazer (eyes on top of its head, speckled with stars; sits face-up on the lenses and shocks when touched; the lens as before), the meteor eel a meteor arrow worm (glass-clear with a white streak, so fast it leaves a trail; still wished on; a numbing bite), the blackout shark a blackout jaguar (the hunter, black, rosettes only in starlight, a bite cold as space; no use with the moon up), and the crater whale a crater puffer (blown up round as a full moon and pocked with craters; still the rare one, the moon, and the piece of the moon). Thought texts follow (the beetles go round you; a fish with a torch shows you to your seat; a pufferfish is the moon). Stub legs on the beetle and the jaguar.

### Redesign 15 (9 Dec), the drowned ballroom made over
The waltz crab is a waltz grebe (crimson-crested, gold-ruffed; grebes dance their courtship in pairs, and one comes back for its hurt partner), the chandelier jelly a chandelier gnat (a cave glowworm, a fungus gnat larva that hangs threads of beaded silk among the chandelier drops; it flares when hurt), the sequin fish a sequin sardine (silver with a row of dark sequin spots; the shoal scatters), the tango squid a tango lionfish (red-and-white frills like a flamenco dress; its spines stab whoever hits it), the masquerade cuttle a masquerade angelfish (an emperor angelfish with a black mask across its eyes, the young unlike the old; keeps to the edges; the gold mask as before), the cutting-in shark a cutting-in frigatebird (tailcoat-black with a forked tail and a white shirtfront; takes partners as frigatebirds take other birds' food; still cuts in, still will not hunt whoever it danced with; holds what it seizes), and the wallflower whale a wallflower tapir (vast, shy, lilac-grey, on a gold chair much too small; still the rare one and the dance card). The cut-in thoughts, dance card, mask and last-waltz texts follow. Stub legs on the grebe, frigatebird and tapir.

### Redesign 16 (9 Dec), the drowned school made over
The chalk crab is a chalk foram (a giant one-celled foraminiferan in a coiled chalk shell, trailing sticky threads; leaves a chamber behind when hurt), the pencil fish stays a pencil fish (a real pencilfish already; redrawn lead-grey and yellow with a pink rubber of a tail; still answers the register for the dead; its shoal scatters), the hopscotch snail a hopscotch frog (a hopscotch ladder chalked down its back; hops off; still races a lone diver on sports day and sometimes wins), the truant squid a truant clownfish (the class clown, at the back of the empty rooms; comes to see if divers are any fun; still plays the King of the Deep in the school play), the prefect cuttle a prefect caddisfly (a larva in a case like a blazer of navy and gold pebbles; pulls in when hurt), the headmaster shark a headmaster marabou (the hunter, gowned black, a long bill to look down; a rap of the bill numbs; still sits behind a little desk on parents' evening), and the lollipop whale a lollipop elephant (vast and white, spotted yellow like a crossing patrol's coat; still the rare one; raises its trunk like a lollipop sign and hunters stop). The parents' evening, sports day, ovation and crossing thoughts follow. Stub legs on the frog, caddis larva, marabou and elephant.

### Redesign 17 (9 Dec), the drowned greenhouse made over
The potting crab is a potting gopher (a pocket gopher the colour of a terracotta pot; bolts down a hole; butchered, the seed packet is folded in its cheek pouch now, and the first still brings the seed tray), the greenfly jelly a greenfly water flea (a see-through green Daphnia rowing in clouds; its young swim out of it when it dies; still blights the benches where it outnumbers the ladybirds), the ladybird snail a lucky ladybird (red, seven-spot, as big as a saucer; still climbs onto a hand for luck; bleeds bitter yellow when hurt), the hawkmoth squid a hawkmoth bat (a long-tongued nectar bat at the glass at night looking up at the colony's lamps; one shrieks and they all go), the nightshade cuttle a nightshade loris (a slow loris purple-black as the berry; the poison bite), the thorn shark a thorn shrike (the hunter, the butcher bird, black-masked; does not let go; the shed's advice says it hangs what it prunes on the roses), and the orchid whale an orchid armadillo (a pink fairy armadillo grown vast; still the rare one lying along the roof; the light through its thin pink shell turns the house pink and hunters see half as far). The ladybird and in-the-pink thoughts and the shed's slug advice follow. Stub legs on the gopher, ladybird, bat, loris, shrike and armadillo.

### Redesign 18 (9 Dec), the drowned cinema made over
The popcorn crab is a popcorn earwig (butter-yellow blotched white like popcorn, pincers at the tail; still the popcorn that pinches; a mother's brood scatters when she dies), the ices jelly an ices cone worm (an ice-cream-cone worm in a cornet of pastel sand grains, gold bristles fanned like a scoop; still comes round with the tubs at the interval; pulls into its cone), the reel snail a reel millipede (dark, ringed silver, half wound up like a reel; still leads a diver up to the projection room, and butchered may be coiled round a reel; oozes bitterness when hurt), the newsreel squid a newsreel parrot (an African grey, every grey of an old film; does the fanfare itself and reads the colony's news; comes to see who is in), the usherette cuttle an usherette lanternfly (red and gold, its lit snout for a torch; still shows divers to their seats; flashes the torch in your eyes), the late show shark a late show tarpon (the hunter, silver in sequin scales; still takes only the ones out of their seats; its bite chills), and the silver screen whale a silver screen gorilla (a vast silverback; still the rare one; turns its silver back and the films play on it). The newsreel, popcorn, ices, larger-than-life, projection-room, usherette and film-reel texts follow. Stub legs on the earwig, lanternfly, parrot and gorilla; the millipede's are a fringe of nubs.

### Redesign 19 (9 Dec), the drowned toyshop made over
The tin soldier crab is a tin soldier ant (a soldier ant enamelled red coat and blue trousers, marching in columns; still salutes and the column escorts a diver; an acid sting), the marble jelly a marble volvox (a rolling hollow ball of clear blue cells with yellow young inside and a red twist; still the marbles a diver slips on or keeps a lucky one from; its young roll out when it breaks), the spinning top snail a spinning top phalarope (a red-necked wader that spins on the spot; spins off out of reach), the jack-in-the-box squid a jack-in-the-box meerkat (folds down into a crack and springs up bolt upright, shrieking; still freezes a diver and every hunter hears), the puppet cuttle a puppet chameleon (pink striped blue, walks in jerks as if on strings; comes to look, one eye then the other), the nutcracker shark a nutcracker hyena (the hunter, a spotted hyena with the strongest jaw; does not let go; still takes a nut and cracks it for an hour), and the teddy seal a teddy koala (vast and teddy-brown; still the rare one on the bottom shelf; pick it and an old teddy bear is left). The escort, nutcracker, jack-in-the-box, marbles and teddy texts follow. Stub legs on the ant, meerkat, chameleon, hyena, koala and phalarope.

### Redesign 20 (9 Dec), the drowned bakery made over
The crusty crab is a crusty sparrow (a crust-brown house sparrow flecked with flour, nesting in the warm behind the ovens; still follows the crumbs to an oven nobody had found; off into the rafters if you come at them), the dough jelly a dough camel (a dromedary pale as risen dough, its hump proving like a loaf; still the rescue, getting up under a diver in danger and lifting them out of reach on its hump; spits when hurt), the bun snail a bun hedgehog (glazed brown, curled up like a sticky bun; still lets a diver take sticky buns; spines), the yeast squid a yeast piglet (beige-pink as proving dough; still breathes on the bread to double it; comes to see what you've got), the flour cuttle a flour rabbit (white, lives in the flour sacks; still flours a diver white; kicks flour in your eyes), the rolling pin shark a rolling pin rhinoceros (the hunter, the pale gold of an old rolling pin; follows the white footprints by the smell of the flour; flattens, and what it hits goes numb), and the wedding cake whale a wedding cake swan (vast, feathers in tiers like icing with sugar roses; still the rare one cut by two together, the feathers closing over the cut; swans keep one mate all their lives). The cake, flour, yeast, sticky bun, dough and crumbs texts follow. Stub legs on the sparrow, camel, hedgehog, piglet, rabbit and rhinoceros.

### Redesign 21 (9 Dec), the drowned photographer's studio made over
The tripod crab is a tripod giraffe (grey with age, legs braced like a tripod, stock still for hours; still takes the group photograph; lopes off when gone at), the flashbulb jelly a flashbulb ostracod (a seed shrimp in a round clear shell with a white heart; still goes off like a flashbulb and dazzles hunters off the trail), the sepia snail a sepia moth (brown faded to cream like an old print; still makes the plainest clothes vintage; leaves its scales in your hand), the negative squid a negative zebra (stripes the wrong way round; still turns a diver into a negative the hunters take for a gap in the dark; barks), the darkroom cuttle a darkroom mole (a star-nosed mole whose star glows safelight red; still fixes and frames a photograph; a numbing bite), the shutter shark a shutter owl (the hunter, an eagle owl with lens eyes that shut with a click; still sees twice as far after a flash and reads negatives; talons that do not let go), and the sepia whale a sepia thylacine (the rare one, pacing like the last one in its cage; still not so much an animal as an old photograph of one, putting a diver in an old photograph of the dead or of themselves as a child). The flash, darkroom, framed portrait, old photograph, group photograph, vintage and negative texts follow. Stub legs on the giraffe, zebra, mole, owl, thylacine and moth.

### Redesign 22 (9 Dec), the drowned grand hotel made over
The bellhop crab is a bellhop raccoon (masked, a red patch like a pillbox cap, hands full; still brings the basket of fruit when the bell is rung twice by day, and lost luggage; tends its own), the room-service jelly a room-service pangolin (silver-scaled, curled like a dish cover; still stops for a diver with a key and uncurls on a hot meal; curls tight when touched), the doorman snail a doorman peacock (blue and green braided gold, its train held down like a greatcoat's tails; still holds the revolving door and spins the hunters calm; screams), the sleepwalker squid a sleepwalker sifaka (a white lemur going sideways with its arms out; still walks a diver in their sleep to a room and a key; comes to look at anyone awake), the chambermaid cuttle a chambermaid magpie (black dress, white apron; still turns a diver down with a gold-foil chocolate and a do-not-disturb sign; off in a flutter), the do-not-disturb shark a do-not-disturb cassowary (the hunter, shaggy black, blue neck, red wattles like a sign on a handle; still comes for whoever rings twice at night and still respects the sign; a numbing kick), and the honeymoon whale a honeymoon axolotl (vast satin pink, gill frills like a corsage, a smile it cannot help; still the rare one whose contentment is catching, and makes a couple newlyweds again). The room service, turndown, chocolate, sleepwalking, complaint, doorman, honeymoon and luggage texts follow. Stub legs on the raccoon, pangolin, peacock, sifaka, magpie, cassowary and axolotl. The axolotl is crossed off the fresh kinds.

### Redesign 23 (9 Dec), the drowned roller rink made over

The rink's crab, jelly, snail, squid, cuttle, shark and whale are now seven new kinds. The roller stoat is a cherry-red stoat in a white front like a skating dress, so low on its stub legs it seems on wheels; it races divers in skates and does a war dance when it wins (Curious). The disco-ball dragonfly hovers over the floor on wings scaled in tiny mirrors and starts the hokey-cokey (Dazzle). The organist lyrebird sits at the organ with its tail spread like the pipes, and plays your song because a lyrebird can sing anything it has ever heard (Alarm). The couples-skate sugar gliders go round two by two, hand in hand, their gliding skin spread like skating skirts (Mend). The skate-key cricket chirps click, click and tightens what is loose (Shed). The speed-skate wolf, black with yellow trim, is the hunter, and still cannot turn against the floor (Grip). The mirrorball arapaima, every great scale a little mirror, is the rare one. Every feature works as before; only the words and the art changed. The defNames stay.

### Redesign 24 (9 Dec), the drowned ice-cream parlour made over

The parlour's crab, jelly, snail, squid, cuttle, shark and whale are now seven new kinds. The sundae guinea pig is patched strawberry, cream and chocolate with a cherry-red tuft on its crown, and brings the sundae for the table (Brood). The wafer sea pen is a feather of crisp gold leaves ribbed like a wafer, that stands itself up in a tub and shows a second scoop (Dazzle). The sprinkle starling is speckled all over like hundreds and thousands and leaves a trail of them (Shy). The brain-freeze arctic fox is white as vanilla, and its ice-blue look gives brain freeze (Chill). The scoop beaver smooths the tubs and a diver's wounds with its flat silver tail (Alarm). The knickerbocker badger, a honey badger layered like a knickerbocker glory, is the hunter and still takes a cone instead (Grip). The neapolitan caterpillar, banded in three flavours, is the rare one. Every feature works as before; only the words and the art changed. The defNames stay.

### Redesign 25 (9 Dec), the drowned barber's shop made over

The shop's crab, jelly, snail, squid, cuttle, shark and whale are now seven new kinds. The lather froghopper hides under a heap of its own froth like a shaving brush, and lathers divers (Shy). The pole red panda's tail is ringed red and white like the pole, and it takes a hunter up the pole with it (Alarm). The moustache-wax bumblebee, banded black and amber like a tin of wax, waxes moustaches to points (Venom). The strop colugo hangs flat from the chairs, smooth as an old leather strop, and blades come back keener (Mend). The quiff hoopoe raises its black-tipped crest like a quiff and combs a diver's hair to match (Ink). The cut-throat trout, with its red razor-nick under the jaw, is the hunter that comes out of the mirrors (Leech). The hot-towel yak, white and steaming, is the rare one. Every feature works as before; only the words and the art changed. The defNames stay.

### Redesign 26 (9 Dec), the drowned chemist's shop made over

The shop's crab, jelly, snail, squid, cuttle, shark and whale are now seven new kinds. The pill hamster, its cheek pouches stuffed with little coloured pills, brings the weighing machine's card (Brood). The carboy lacewing hangs in the window on wings of green glass and lights divers green (Dazzle). The cough-drop dormouse, amber-gold like a honey-and-lemon drop, sleeps on the drawers and smells of menthol (Shy). The leech mongoose, whom no poison touches, draws the sickness out of a diver (Curious). The pestle kiwi, round as a mortar with a bill like a pestle, grinds a hunter's teeth blunt (Alarm). The poison komodo, bottle green mottled purple, is the hunter (Venom). The apothecary anteater, with a black band like an apron, is the rare one that noses open the right drawer. Every feature works as before; only the words and the art changed. The defNames stay. The mill's and the dairy's comments that pointed at the chemist's creatures were updated too.

### Redesign 27 (9 Dec), the drowned tailor's shop made over

The shop's crab, jelly, snail, squid, cuttle, shark and whale are now seven new kinds. The pin tenrecs, striped and bristling with quills tipped like pin heads, run in together and pin a hunter's shadow (Spines). The tape-measure bird-of-paradise trails two tail ribbons barred like a tailor's tape and takes a diver's measurements (Dazzle). The thimble chinchilla keeps thimbles in its silver-grey fur (Shed). The shears tailorbird, which really does sew, stitches a diver's wound shut like a seam (Mend). The chalk platypus draws the chalk circle with its wedge of a bill (Venom, from the spur). The needle hornet, banded silver and thread-red with a sting like a darning needle, is the hunter, and still cannot get through a thimble (Numb). The bolt merino, its tweed fleece unrolling yard after yard, is the rare one. Every feature works as before; only the words and the art changed. The defNames stay; the hospital's comment that pointed at the shears squid was updated too.

### Redesign 28 (9 Dec), the drowned bandstand made over

The park's crab, jelly, snail, squid, cuttle, shark and whale are now seven new kinds. The cornet geese, with brass bills flared like a cornet's bell, honk the fanfare (Alarm). The sheet-music butterfly's paper wings are ruled like a stave and spotted like notes, and it leaves a page behind (Shy). The park-bench wombat, its fur lying in slats, carries the brass plaque on its hard rump (ShellUp). The baton mantis, a praying mantis with two white forelegs held up like batons, beats time (Curious). The cymbal cicada crashes the shining plates on its sides (Shed). The tuba lion, its dark mane whorled like a tuba's tubing, is the hunter that cannot stop grunting oom-pah (Grip). The euphonium parasaurolophus, singing through its brass-coloured crest, is the rare one. Every feature works as before; only the words and the art changed. The defNames stay.

### Redesign 29 (9 Dec), the drowned telephone exchange made over

The exchange's crab, jelly, snail, squid, cuttle, shark and whale are now a jack woodpecker that plugs its bill into the jacks
(and puts a hunted diver through), a cord velvet worm whose sticky slime cords cross a hunter's line, a bakelite jerboa
whose receiver ears ring home when held to an ear, a dial kinkajou that hangs by its tail and turns like a dial to hold a
hunter on the line, a lamp nightjar whose amber eyes light the exchange's lamps, a party-line serval that hunts by ear,
and, very rarely, a trunk-call macrauchenia calling down its trunk from very far away. Every feature works as before;
the defNames stay. Ways: Alarm, Grip, Shy, Curious, Dazzle, Leech.

### Redesign 30 (9 Dec), the drowned printing works made over

The printing works' crab, jelly, snail, squid, cuttle, shark and whale are now type packrats that trade lead letters and
spell LOOK OUT for a hunted diver, an ink skunk that sprays printer's ink (the diver blacked out), a galley Surinam toad
whose pitted back holds a page of set type, a press gibbon that swings over the presses at night clapping its long arms
down like platens, a proof leaf insect whose page-shaped wings are tomorrow's paper in mirror writing, a guillotine falcon
that stoops only in dead straight lines (the hunter), and, very rarely, a broadsheet quetzalcoatlus whose wings unfold
like a broadsheet. Every feature works as before; the defNames stay. Ways: Brood, Ink, ShellUp, Mend, Shed, Grip.

### Redesign 31 (9 Dec), the drowned waxworks made over

The waxworks' crab, jelly, snail, squid, cuttle, shark and whale are now wick candlefish, oily smelts with a little candle
flame on the back fin (the light the hunter cannot abide), drip mealybugs hanging in clusters like run candle wax, a
seal hyrax whose soft warm foot pad is pressed to a figure's card like sealing wax, mould house martins that plaster a
hunter into a cast a beakful at a time, a likeness shield bug whose face-patterned back becomes a diver's face and flies
off with it, a curtain Tasmanian devil hunting from behind the chamber of horrors' curtain, and, very rarely, an effigy
moa going by so still it might have been made. Every feature works as before; the defNames stay. Ways: Dazzle, Shy,
Curious, Alarm, Venom, Leech.

### Redesign 32 (9 Dec), the drowned fire station made over

The fire station's crab, jelly, snail, squid, cuttle, shark and whale are now a hydrant barrel sponge (squat, red, its
cap turned to flood the floor), a helmet hornbill whose brass casque sits on a diver's head like a fireman's helmet, a
bucket quokka passed smiling down a line of divers, a hose spitting cobra that spits a jet of water to wash a hunter
back, an ember binturong whose fur tips glow like coals (and smells of popcorn), an alarm terror bird that sets the bell
going (the hunter), and, very rarely, an engine stegosaurus going out like an engine to a call. Every feature works as
before; the defNames stay. Ways: Spines, Alarm, Curious, Venom, Scald, Grip.

### Redesign 33 (9 Dec), the drowned pawnshop made over

The pawnshop's crab, snail, jelly, eel, cuttle, shark and whale are now a ticket tick (flat and buff as a pawn ticket; it
fastens under a hunter and puts it in pawn), a ledger antlion whose backwards trail runs like a column of figures, three-ball
golden lion tamarins that curl up and juggle like the sign over the door, a grille bongo barred white like the counter
grille, a tallow midshipman whose button lights shine down like a candle-end on dropped coins, a broker skua that prices
what it hunts (the hunter), and, very rarely, a pledge brachiosaurus counting the top shelves. Every feature works as
before; the defNames stay. Ways: Leech, Grip, Alarm, Shy, Dazzle, Ink.

### Redesign 34 (9 Dec), the drowned bowling alley made over

The bowling alley's crab, snail, jelly, eel, cuttle, shark and whale are now tenpin cranes standing in rows at the lane
ends like pins (a strike knocks them all down), a ball dung beetle rolling its ball up the ball return, shoe shrews that
curl round a diver's feet like hired shoes, a gutter coypu that shoves a hunter into the gutter, a score numbat whose
white back stripes keep the colony's score like chalk tallies, a strike Cape buffalo that charges like a ball and cannot
turn (the hunter), and, very rarely, a perfect-game uintatherium making one perfect roll. Every feature works as before;
the defNames stay. Ways: Alarm, ShellUp, Venom, Grip, Curious, Spines.

### Redesign 35 (9 Dec), the drowned cottage hospital made over

The hospital's crab, snail, jelly, eel, cuttle, shark and whale are now a bedpan spoonbill (its spoon bill white enamel
rimmed blue), a thermometer tarsier climbing the bed charts slow as mercury, bandage webspinners that spin silk round a
bleeding diver, a drip mosquito that hangs from the drip stands and puts a hunter under with its needle, a starch
mountain goat on its night round shooing divers back to bed, a night-sister fossa that hunts the wards and keeps them
(the hunter), and, very rarely, a linen chalicothere making up every bed with its hooked claws. Every feature works as
before; the defNames stay. Ways: Shy, Curious, Mend, Numb, Alarm, Leech.

### Redesign 36 (9 Dec), the drowned weather station made over

The weather station's crab, snail, jelly, eel, cuttle, shark and whale are now barometer groundhogs that pop up out of
the walls to look when the glass falls, rain-gauge water striders skating on the still water in the gauges, windsock
bettas whose long orange fins stream out and point the way the current goes, isobar orb-weavers that spin their webs
flat on the boards as weather charts with the hunters drawn as lows, cloud alpacas whose breath lies about them like a
sea-fret, a squall harpy eagle that hunts while the barometers fall (the hunter), and, very rarely, a rainbow
megatherium that rears up over the station like a rainbow, after which it clears. Every feature works as before; the
defNames stay. Ways: Alarm, Shy, Dazzle, Grip, Ink, Chill.

### Redesign 37 (9 Dec), the drowned town hall made over

The town hall's crab, snail, jelly, eel, cuttle, shark and whale are now stamp peccaries whose round flat snouts stamp
divers APPROVED in red ink, a pack of ballot wild dogs that trot up to be counted and vote by sneezing, bunting
bee-eaters that perch in carmine rows on the lines across the square for the fete, a ribbon coati lying across a doorway
with its banded tail across the threshold to be cut, a minute secretary bird that takes the minutes with the quills
behind its head, a mayor mandrill that hunts but respects the town's stamp and bows to the chain (the hunter), and, very
rarely, a chain-of-office deinotherium with a chain of gold patches round its shoulders. Every feature works as before;
the defNames stay. Ways: Alarm, Mend, Dazzle, Curious, Spines, Leech.

### Redesign 38 (9 Dec), the drowned motor garage made over

The garage's crab, snail, jelly, eel, cuttle, shark and whale are now spanner keas that go over a diver's kit with their
beaks like a mechanic, sump oilbirds so full of oil they leave a slick the hunters skid on, inner-tube moose whose hollow
hair floats them and a downed diver with them, dipstick echidnas that check a diver's levels with their long snouts, goggle
tree frogs that open their gold-ringed red eyes at the hunters in the dark, a tow-truck leopard that drags a downed diver
off by their kit (the hunter), and, very rarely, a charabanc paraceratherium in cream and bottle green that pulls up on
the forecourt for the works outing. Every feature works as before; the defNames stay. Ways: Curious, Alarm, Mend,
ShellUp, Dazzle, Grip.

### Redesign 39 (9 Dec), the drowned boatyard made over

The boatyard's crab, snail, jelly, eel, cuttle, shark and whale are now caulking termites, soldiers that come up through
the planking and seal every gap behind a diver as they would a breach in the mound, tar stingless bees that daub warm
resin pitch the hunters stick in, canvas sailfish that raise their great fins like sails and run a diver off before the
current, a keel bittern that freezes dead straight with its bill to the sky and rights a diver out of a break, plumb-line
bagworms hanging true on their silk in heavy grey cases, an adze wolverine that takes shavings off a diver with its claws
(the hunter), and, very rarely, a figurehead thylacoleo, a marsupial lion navy and gilt like a ship's carved lion, going
down the slip. Every feature works as before; the defNames stay. Ways: Brood, Grip, Dazzle, Shy, ShellUp, Leech.

### Redesign 40 (9 Dec), the drowned watermill made over

The watermill's crab, snail, jelly, eel, cuttle, shark and whale are now millstone harvest mice that run round in the eye
of the runner stone like a treadmill and turn it, sack aardvarks asleep against the wall so like sacks that a diver goes
to lift one (and finds the COLLECTED tag on its bristles), flocks of chaff queleas that go up like chaff and lose the
hunters, a millrace pronghorn that runs the dry race and carries a diver along, hopper flying foxes hanging wrapped in
their wings over a diver and trickling sweet mash, a sluice wels catfish whose mouth opens like a sluice gate (the
hunter), and, very rarely, a waterwheel arsinoitherium that rolls past and sets the dry wheel turning. Every feature
works as before; the defNames stay. Ways: Brood, Shy, Ink, Dazzle, Mend, Grip.

### Redesign 41 (9 Dec), the drowned pottery made over

The pottery's crab, snail, jelly, eel, cuttle, shark and whale are now clay potter wasps that shape tiny clay pots and
set one beside each diver's handprint, glaze silverfish whose trail of shining shed scales glazes whoever walks through
it, slip archerfish that spit slip into a hunter's eyes, a throwing genet that winds round a diver with its ringed tail
until they are centred, a sagger malleefowl that keeps its mound at the right heat and spreads its wings round a diver
against the kiln's breath, a kiln clouded leopard that opens its jaws like a kiln door and lies by the warm bricks like a
cat on a firing night (the hunter), and, very rarely, a bottle-kiln gigantopithecus glowing from inside like a kiln at
full fire. Every feature works as before; the defNames stay. Ways: Venom, Shed, Ink, Shy, Alarm, Scald.

### Redesign 42 (9 Dec), the drowned smithy made over

The drowned smithy's crab, jelly, snail, eel, cuttle, shark and whale were the same seven bodies as every other floor, so they are now seven new kinds. The anvil bellbird is a white bird whose call clangs like a hammer on an anvil, and it raises the alarm. The bellows prairie chicken booms at the cold forge with orange neck sacs blown up like coals, and it dazzles. The horseshoe gecko curls on the door the right way up for luck, and it drops its tail. The tongs dobsonfly holds hunters in jaws like tongs, and it grips. The quench desman is a cold, wet water mole from the trough, and its bite chills. The farrier rattlesnake hunts by heat and strikes like a hammer on a nail, with a venomous bite. Very rarely the shire brontotherium, a thunder beast with feathered feet, comes in to be shod. The defNames, the ring, bellows, luck, tongs, quench, shod and shire features and their numbers are unchanged; only the bodies, words, stats, attacks, ways and art changed.

### Redesign 43 (9 Dec), the drowned brewery made over

The drowned brewery's crab, jelly, snail, eel, cuttle, shark and whale were the same seven bodies as every other floor, so they are now seven new kinds. The cask bowerbird is an oak-brown bird speckled gold that rolls its treasures to its bower and sometimes rolls a firkin to a diver; it flashes its lilac crest. The froth cockatoo is creamy white and raises its amber crest slowly like the head rising on a pint; startle one and the flock screams. The malt aphid is a fat malt-brown aphid that leaves sweet brown honeydew crust on the malting floor; kill one and little ones come out. The bung nuthatch pokes its head out of the bung holes and stops up leaks with mud; it is nosy. The copper snub-nosed monkey curls round a diver as warm as a copper on the boil; its bite is hot. The drayman lammergeier, a bearded vulture with a breast like a leather apron, carries divers off like empty barrels; its talons hold. Very rarely the vat glyptodon, a great armoured beast with a shell like old oak, comes through the vat house. The defNames, the cask, roll, froth, malt, bung, copper, haul, beanfeast and vat features and their numbers are unchanged; only the bodies, words, stats, attacks, ways and art changed.

### Redesign 44 (9 Dec), the drowned dairy made over

The drowned dairy's crab, jelly, snail, eel, cuttle, shark and whale were the same seven bodies as every other floor, so they are now seven new kinds. The churn bustard turns itself inside out into a ball of white feathers like whipped butter and turns round and round, slap and thud; hurt, it does it at you. The cream skylark rises slowly singing like the cream rising in the pan; startled, it goes up singing a warning. The curd porcupine waddles along the slate shelves and the milk sets firm behind it; its quills stay in you. The whey tadpole, pale and see-through, slips out of the hand and away down the drain; it keeps away. The butter squirrel splays itself flat on the cool butter-worker, smooth as a pat, and smooths grudges; squirrels tend each other. The milkmaid assassin bug comes alongside a diver at night and draws from them until they are milked dry. Very rarely the herd aurochs, the wild cow every herd came from, comes in at milking time. The defNames, the cheese, churn, cream, curd, whey, butter, milking, milking-hour and herd features and their numbers are unchanged; only the bodies, words, stats, attacks, ways and art changed.

### Redesign 45 (9 Dec), the drowned ropewalk made over

The drowned ropewalk's crab, jelly, snail, eel, cuttle, shark and whale were the same seven bodies as every other floor, so they are now seven new kinds. The hemp prairie dog sits up and chatters on and on, and a diver who walks beside it spins a yarn; startled, it barks. The twine opossum binds up what a diver carries with its bare tail, the way it carries its bundles home; it keeps away. The oakum ovenbird plasters every gap in a pack with tarry oakum, the way it plasters its oven, and shuts itself in when hurt. The hawser muskox brings a downed diver in to the others, the way the herd draws a calf into the ring; muskoxen tend each other. The knot raven ties knots nobody living has seen and forgets nothing; it comes to look. The ropemaker python pays itself out down the shed and winds divers up in its coils like a spindle. Very rarely the bell triceratops, dark gold mottled verdigris with a frill like a bell's mouth, turns in the shed and a bell rings far above. The defNames, the coil, yarn, bundle, seal, haul, knot, wind, knocking-off and bell features and their numbers are unchanged; only the bodies, words, stats, attacks, ways and art changed.

### Redesign 46 (9 Dec), the drowned apiary made over

The drowned apiary's crab, jelly, snail, eel, cuttle, shark and whale were the same seven bodies as every other floor, so they are now seven new kinds. The comb hamerkop builds its great domed nest stick by stick, each fitted to the last, and a diver who watches goes away busy as a bee; it comes to look. The smoke chimney swifts wheel in grey clouds like the beekeeper's smoke and hide a diver from the hunter; startled, the cloud bursts round you. The propolis honey possum licks a diver over with its brush tongue and leaves them shining; it keeps away. The drone hummingbird's wings hum like a hive over a field in flower, and whatever the diver grows comes on better; it flashes its amber gorget. The swarm budgerigars come in at dusk like a swarm and bring the loose things in with them; they shriek. The queen honey buzzard tears at the hives and brings the whole hive roaring onto a diver, stung all over; smoked bees do not sting. Very rarely the hive mammoth, straw-gold and banded like a skep, comes over the wall humming. The defNames, the jar, comb, smoke, polish, hum, gather, sting, telling-the-bees and hive features and their numbers are unchanged; only the bodies, words, stats, attacks, ways and art changed.

### Redesign 47 (9 Dec), the drowned canal lock made over

The drowned canal lock's crab, jelly, snail, eel, cuttle, shark and whale were the same seven bodies as every other floor, so they are now seven new kinds. The windlass bilby digs round and round, slow and steady, and a diver who watches gets the swing of it; it keeps away. The sluice dipper walks under the rush of an opened paddle and shakes off a cold green shower that leaves a diver wide awake; it calls zit, zit. The puddle flamingo, caked to the knees in puddling clay, dabs a cool poultice on bruises; flamingos tend each other. The legger stick insect walks the brick wall step after slow step, the way the leggers walked the boats through; it flashes hidden red wings. The tiller spider monkey steers with its tail and cooks with its hands at once; it comes to look. The paddle shoebill stands stock-still in the sluice and then lunges and drags a diver down into the rush by the ankle. Very rarely the painted iguanodon, green and cream and dotted with roses like a narrowboat, comes up the flight. The defNames, the boat, windlass, sluice, puddle, legger, tiller, paddle, keeper's-horn and painted features and their numbers are unchanged; only the bodies, words, stats, attacks, ways and art changed.

### Redesign 48 (9 Dec), the drowned pigeon loft made over

The drowned pigeon loft's crab, jelly, snail, eel, cuttle, shark and whale were the same seven bodies as every other floor, so they are now seven new kinds, and none of them a pigeon. The grit hawfinch sorts the grit pan a grain at a time with its great beak, and a diver who watches is quick at the corn; it comes to look. The down eider brushes a diver all over with its down, and they sleep the way the birds do; eiders tend each other. The ring-tailed lemur sits on the landing board and lets itself be picked up the way a fancier picks up a bird to ring it; hurt, it waves a stink. The cooing loon wails low and long in the dark, the call that brings the stragglers home; startled, every loon wails back. The basket pika gathers the spilt corn into neat heaps like a packed basket; it keeps away. The peregrine pine marten, the loft-raider, is the hunter. Very rarely the homing dodo, the great flightless pigeon of the old world, walks home. The loft's features stop at round 1114 (the call home): when the cesspit rounds resume at 1115, the basket pika, the peregrine pine marten and the homing dodo are the kinds to write them for. The defNames are unchanged.

### Redesign 49 (9 Dec), the first mixed floors

The look-alike audit was run again over the 47 mixed floors (Redesign.md has the plan: the first floor a kind appears
on keeps it, later copies are remade). The drowned garden, the blazing reef and the kelp cathedral hold only the first
of each kind, so nothing on them is remade; each creature gets ways of its own instead (PitWays.cs): the velvet ray
leaves a silt cloud, the moon cuttlefish dazzles, the firefly squid come round a diver's lamp, the mimic octopus inks,
the triggerfish locks its spine, the bobbit worm's jaws carry venom, the kelp seal comes to look, wolf eels tend each
other, the horn shark's horns stab. No art changes.

### Redesign 50 (9 Dec), the ice grotto and the glass forest

The ice grotto is all first-of-their-kind and kept, with ways of their own: the frostshell turtle shuts up in its
shell, the tusk whale's pod scatters, the harp seal goes back to its hole (and now has fore-claws, not the kelp seal's
flippers), the frost krill cloud flashes, the dunkleosteus's blades grip, the snow crab's pinch chills. In the glass
forest the ghost shrimp, a shrimp swarm like the frost krill, is now the ghost glass lizard: a legless lizard pale as
frosted glass, alone or in twos, whose tail breaks off and wriggles while it gets away (Shed). The others are kept, with
ways: the mirror gar comes to show a diver their face, the bellfish rings and the others go, the hollow cod drift off,
the shard pike holds, the flashlightfish dazzle.

### Redesign 51 (9 Dec), the sunken city

The cobble crab (one more crab like the coral-backed crab) is now the cobble guineafowl: a round slate-grey bird dotted
white like worn paving, with a bony helmet, that still walks the streets in twos and threes as if on errands; hurt one
and the street of them runs shrieking (Alarm). The gargoyle ray (one more ray) is now the gargoyle flying dragon: a
stone-grey gliding lizard with horn scales over its eyes that sits on the roofs like a carving and glides the streets at
night; frightened, it flicks out a yellow throat flag (Dazzle). The archelon (ShellUp), the sergeant major (Curious),
the lamplighter octopus (Ink) and the spanish dancer (Shy) are kept, with ways.

### Redesign 52 (9 Dec), the whale fall, the brinicle field and the twilight shelf

All three floors hold the first of their kinds, so nothing is remade; each creature gets a way of its own. The whale
fall: the mourning whale tends the hurt, the sleeper shark's bite chills, the squat lobster drops a claw and goes (and
its attacks are now long claws and spines), the hagfish slimes, the megalodon grips, the rattails keep off. The
brinicle field: the frost ray lies hidden, the icefish chills, the rime serpent's bite is venomous, the leopard seal
grips and shakes, the giant sea spider drinks. The twilight shelf: the hake school scatters, the ghost sole puffs silt,
the hatchetfish keep off, the lamp-jaw's teeth hold, the lumenfish flashes.

### Redesign 53 (9 Dec), the jellyfish bloom, the amber trench and the aurora shelf

The jellyfish bloom and the amber trench hold the first of their kinds and are kept, with ways: the lantern jelly's
threads sting a diver near it, the ocean sunfish comes to look, the man o' war stings the hand that hits it, the lion's
mane numbs, the box jelly's venom, the leatherback grips; the ammonite shuts up in its shell, the anomalocaris's arms
grip, the orthocone inks, the sea scorpion's tail spike is venomous, the ichthyosaur pod scatters. On the aurora shelf
the glimmer squid (a lit squid shoal like the firefly squid) is now the glimmer mayfly: a hand-long pale gold mayfly
with tall clear wings veined green to violet, whose swarms rise off the shelf at night like a little aurora (it still
gives the sea-sparkle thought, PitThoughts.Sparkle); caught in a lamp the swarm dazzles (Dazzle). The starfish sheds an
arm, the beluga comes to look, the bowhead sinks away, the longneck grips.

### Redesign 54 (9 Dec), the brine vents and the lava gardens

The brine vents are kept, with ways: the ash tetra shoal turns at once, the boiling bream keeps to the boiling water,
the pompeii worm goes down its tube, the vent eel holds on, the ember goby's bite is like a coal, the yeti crab tends a
hurt one. In the lava gardens the cinder crab is now the cinder bombardier beetle (black, blotched with glowing orange,
still walking the black glass by day), which fires a boiling spray in the face of whoever hurts it and is gone (Ink);
the magma wyrm (a hunting sea serpent like the rime serpent) is now the magma giant centipede, longer than a cart,
banded black and glowing red, still the floor's hunter, with a bite that burns (Scald). Both keep their glow
(PitGlow.cs). The ember isopod rolls up, the pumice puffer swells spiny, the lava newt grips, the obsidian ray cracks
in sparks when struck (Shock).

### Redesign 55 (9 Dec), the tar pits and the sulphur springs

The tar pits are kept, with ways: the tar diving beetle clouds and rows off, the pitch conch slides off, the spike
salmon pair scatters, the tar crocodile holds, the pitch lamprey fastens and feeds. In the sulphur springs the brimstone
shrimp (a shrimp swarm like the frost krill) is now the brimstone alkali fly, a little olive fly dusted yellow that
walks down into the springs inside a bubble of air to graze the crusts, in swarms that go up all at once when one is
hurt (Alarm); the sulphur bell (one more jelly) is now the sulphur fire beetle, a click beetle with two lamps on its
shoulders shining sulphur yellow-green (it keeps its glow, PitGlow.cs), that rises off the springs in drifts at night
and flares its lamps in the face of whoever catches it (Dazzle). The sulphur slug stings, the octopus (which has no
ink) leaves an arm, the scaly-foot shuts up in iron (its attacks are now iron scales and shell), the eelpout slides off.

### Redesign 56 (9 Dec), the pressing dark and the bone choir

The pressing dark is kept, with ways: the inkwing inks, the hush ray is gone before it is seen, the fangtooth's fangs
hold, the needle angler's thread numbs, the blind maw swallows and is fed. In the bone choir the choir sea spider (a sea
spider like the giant sea spider) is now the choir tuatara: a bone-pale reptile of a line older than the dinosaurs, with
a soft crest down its back, that walks the bone sand slowly at night and listens to the hum; its bite is as cold as the
bones (Chill). The choristers fall silent and scatter (Alarm), the bone carp grubs off, the bone-eating worm's larvae
drift free when it dies (Brood), the marrow eel holds, the chimaera's spine stabs.

### Redesign 57 (9 Dec), the mirror floor

The mirror starfish (one more starfish like the aurora starfish) is now the mirror urchin: a flat silver urchin with
short thick spines, under the floor by day and out over its reflection at night, that draws its spines flat into a
silver stone when touched (ShellUp); it keeps its glow, and its roe is still the treasure. The reflection (a
mirror-skinned ray) is now the reflection horned frog: a table-broad frog silvered like the floor that buries itself
with only its eyes showing and rises under a diver, all mouth. It is still the floor's ambusher (PitAmbush: the feeling
that the floor is looking back; the ambush message now ends "the reflection is all mouth"). The twinfish tend each
other, the pale sole keeps off, the lookdown flashes its mirror side, the glassjaw's jaw grips.

### Redesign 58 (9 Dec), the unbottom

The unbottom wyrm (a hunting sea serpent like the rime serpent) is now the unbottom gorgonopsid: the sabre-toothed
hunter from before the dinosaurs, boat-long, black with a pale violet crest and violet lights along its sides, that
still rises out of the unbottom at night to hunt divers, and is still one of the things that fill a diver with awe
(PitThoughts). The rest are kept, with ways: the crownfish comes to look at divers, the drifter goes back down, the
cookiecutter twists out a plug and is fed (Leech), the starless eel holds, the vampire squid leaves a cloud of glowing
slime (Ink).

### Redesign 59 (9 Dec), the glowing curtain

The veil jelly (one more jelly) is now the veil gossamer worm: a clear ribbon of a swimming worm with violet-lit
paddles, still shed from the curtain by day to drift between the chains, which throws off violet sparks when touched
(Dazzle). The cloak squid (a cuttle like the moon cuttlefish) is now the cloak spectral bat: a big blood-red hunting
bat that hangs wrapped in its wings among the chains at night and drops on what drifts close (Grip); it is out of the
sperm whale's squid diet (PitHunt.Diets). Both keep their violet glow. The chain siphon's threads sting a diver who
comes close (Zap), the lanternfish cloud breaks up, the barreleye keeps off.

### Redesign 60 (9 Dec), the brine lake

Three of the brine lake's six were copies: the brine shrimp (a swarm like the frost krill) is now the brine fire ant,
whose rafts of thousands float on the brine itself and drift along the shore like red clouds, stinging (Venom); the
brine crab is now the brine sanderling, a little round shorebird that runs the line where the brine meets the sea and
never goes in (Shy); the brine skater (a ray) is now the brine basilisk, a crested lizard that runs across the brine on
its hind feet at night and slaps salt in the face of whoever corners it (Ink). The coelacanth's old scales take a blow
(ShellUp), the brine leech feeds (Leech), the goblin shark's shooting jaws hold (Grip).

### Redesign 61 (9 Dec), the sponge cathedral

The lattice crab, a copy of the coral-backed crab, is now the lattice carrier shell: a sea snail with a low cone of a
shell that glues broken pieces of glass sponge round its rim as it grows, so that it walks the aisles by day like a
heap of sponge rubble, and sets its lattice down over itself when poked (ShellUp). The sea pigs' herd shuffles off when
one startles (Alarm), the basket shrimp pair tend each other (Mend), the glass octopus goes clear and back into the
sponges (Shy), the rockfish puts up its venomous spines (Spines); the deep angler's way is the hunt.

### Redesign 62 (9 Dec), the ship graveyard

The barnacle turtle, a copy of the turtles, is now the barnacle desmostylus: a heavy, hippo-like grazer with forward
tusks, so slow that the graveyard grows on it, barnacles and weed on its back like the hulls it scrapes clean by day;
strike it and the barnacles cut (Spines). The wreck wraith, a ray, is now the wreck potoo: an ash-grey night bird that
sits upright on the broken masts by day looking like a snapped spar, and sails out at night with eyes that shine cold
blue, wailing; come close and it is gone (Shy). The goliath grouper comes to boom at visitors (Curious), the shipworm's
young bore on out of a dead one's tunnel (Brood), the wreck conger grips (Grip); the ghost net's tangle is its way.

### Redesign 63 (9 Dec), the kraken's garden

All six kept, each the first of its kind; only ways. The krakenling inks and is back among the great tentacles (Ink);
sperm whales ring a hurt one, heads out, and nurse it (Mend); the flamboyant cuttlefish's flesh is poison, and so is
its bite (Venom); the kraken's arms close and hold (Grip); the humboldt squid pack flashes red and white (Dazzle); the
colossal squid's way is the hunt.

### Redesign 64 (9 Dec), the pearl beds

The pearl starfish, a copy of the aurora starfish, is now the pearl oystercatcher: a stocky black-and-pearl shorebird
whose knife of an orange-red bill cuts the giant clams open by day, and now and then swallows the pearl; the whole
party goes up piping at anything strange (Alarm). It is out of the sea otter's diet; the otter cracks money cowries
instead. The otter floats over to see what you have (Curious), the pearlfish backs into its clam (Shy), the nautilus
draws in behind its hood (ShellUp), the oarfish lets go the end of its ribbon (Shed), the cowrie was on its eggs (Brood).

### Redesign 65 (9 Dec), the prism caves

The glass squid, a copy of the firefly squid, is now the glass springhare: a rodent built like a little kangaroo with
fur so pale it looks spun from glass, glowing pink in the caves' split light as it bounds over the crystal at night;
caught in a lamp it freezes, then is gone (Shy). It is out of the sperm whale's diet; the whale takes humboldt squid
instead. The mantis shrimp's punch stuns (Shock), the parrotfish wraps itself in its slime cocoon (ShellUp), the
mandarinfish pecks round your feet (Curious), the comb jelly flashes every colour at once (Dazzle), the crystal jelly's
threads sting what drifts close (Zap).

### Redesign 66 (9 Dec), the fossil bed

All six kept, each the first of its kind; only ways. The trilobite rolls up into a ball of shell as it does in the
stone (ShellUp); the feather star leaves a feathered arm and rows off (Shed); the cladoselache patrols over to see
what you are (Curious); the mosasaur's long jaws close and hold (Grip); the leedsichthys, gentle, drifts away from
divers (Shy); the xiphactinus's way is the hunt.

### Redesign 67 (9 Dec), the leviathan's road

The bone sea scorpion, a copy of the ironclaw, is now the bone giant petrel: a huge heavy seabird, white as the bones,
with a massive hooked bill, that walks the road by day tearing at what the leviathan left and drives everything off a
carcass, divers too (still a hunter of divers); cornered, it spits a jet of reeking stomach oil (Ink). The pilotfish
school scatters (Alarm), the remora comes to see if you are big enough to ride (Curious), the giant spider crab leaves a
long leg behind (Shed), the black swallower does not let go (Grip); the leviathan's way is the hunt.

### Redesign 68 (9 Dec), the hollow moon

The moon sea spider, a copy of the giant sea spider, is now the silver moonrat: a rat-shaped gymnure, white-faced and
silver-grey with a long naked tail, whose footprints and tail-drag cross the dust like stitches; it smells of onions,
and frightened, enough to make eyes water (Ink). The crater crab is now the crater lugworm: a fat red-gilled worm in a
U-burrow under the dust, a crater at its head end and a coil of cast at its tail; pull it by the tail and you get the
tail (Shed). The dust bear dries into a barrel and waits it out (ShellUp), the moon jelly's sting numbs (Numb), the
moonfish rises to see what you are (Curious), the earthshine fish glows bright as the earth (Dazzle).

### Redesign 69 (9 Dec), the black maw

The maw newt, a copy of the lava newt, is now the maw solifuge: a hairy pale-tan camel spider (not a spider) with two
enormous red-marked jaws that runs between the great teeth to whatever they catch; once its jaws are in, it saws
(Grip). The tooth hermit, a crab, is now the tooth fangblenny: a slim blue-black fish with two venomous fangs that
lives tail-first in a hollow fallen tooth (Venom); one in ten is still a viperfish hiding in the tooth (PitTricks; the
message now names the fangblenny). The tooth cleaner comes to clean a diver's teeth too (Curious), the tongue-biter
fastens on and feeds (Leech), the viperfish's blue belly lights flare (Dazzle); the gulper's way is the hunt.

### Redesign 70 (9 Dec), the drowned sky

Four copies remade, so that what flies here is new. The sky ray is now the sky flying snake: sky-blue dotted white,
it flattens itself into a ribbon and glides from bank to bank by day, and is off the edge as soon as a diver climbs up
(Shy). The cloud whale is now the cloud ankylosaurus: low, broad, white-armoured, knobbed like cloud tops, cropping the
floor so slowly divers take it for the floor; whatever hits it, the tail club comes round (Spines). The storm eel is now
the storm deinonychus: a lean feathered hunting dinosaur, storm-black barred with yellow like lightning, that hunts in
pairs at night, divers too, and pins what it catches under its sickle claw (Grip). The rain jelly is now the rain
pitohui: a rain-grey songbird with a black hood whose poison feathers burn and numb whoever brushes one (it still
stings, PitStings, and its blue sheen still shines at night, PitGlow); a peck numbs too (Numb). The featherfin flock
goes up together (Alarm); the owlfish's way is the hunt.

### Redesign 71 (9 Dec), the beating heart

Four copies remade, all now creatures of blood and beat. The pulse crab is now the pulse flea: thumb-sized, glossy
red-brown, sitting still and leaping only on the beat, all at once; startle one and the lot are off (Alarm). The
corpuscle, a copy of the ocean sunfish, is now the corpuscle water penny: a coin-sized copper-red beetle larva that
clings flat and tumbles round the layer in red rivers when the floor beats; touched, it clamps flat (ShellUp). The
heart jelly is now the bleeding-heart dove: a plump grey-blue ground dove with a red splash on its white breast like a
wound, walking the floor at night in pairs and cooing on the beat; its mate stays with a hurt one (Mend). The vein eel
is now the vein Gila monster: a heavy beaded lizard, blue-black banded red, that comes up out of the floor at night and
goes for divers (still a hunter of divers); it holds on and chews its venom in (Venom). The bloodworm bleeds a red cloud
(Ink); the white cell's way is the hunt, with the pack.

### Redesign 72 (9 Dec), the drowned hall

Five copies remade; the hall's three tricks kept. The marble crab is now the marble fairy tern: pure white but for its
black eye, sitting on the statues by day so still it is taken for marble, and laying its one egg on a statue's open
hand; come close and it is gone (Shy). The mosaic fish is now the mosaic quail: coveys of little round quail tiled
rust, cream, slate and ochre, pecking the floor clean picture by picture (they still clean the mosaics a diver can
learn from, PitTricks and PitHistory); the covey bursts up at once (Alarm). The hall warden is now the hall entelodont:
a huge stone-grey pig-like beast with an enormous bone-knobbed head that lies among the statues by day and hunts divers
at night (Grip). The plinth octopus is now the plinth baboon: a caped silver-grey baboon that sits on the empty plinths
at night in the pose of the old stone baboons, and has whoever passes (still the statue that moves, PitAmbush). The
sexton crab is now the sexton naked mole-rat: dog-sized, hairless, almost blind, its colony sweeping the hall at night
and dragging the dead off to the heap (still PitTidy); the colony tends its own (Mend). The batfish walks over on its
fins to look (Curious).

### Redesign 73 (9 Dec), the drowned library

Four copies remade. The page louse, a copy of the ember isopod, is now the page cockroach: arm-long, flat, the colour of
old paper and leather, eating the books from the spines in for the paste; light a shelf and they all go at once
(Alarm). The archivist turtle is now the archivist giant anteater: shaggy grey, tube-snouted, flag-tailed, carrying
fallen books on its back as its kind carry their young, to somewhere only it knows; cornered, it rears and hugs with its
claws (Grip). The shelf moray is now the shelf book scorpion: a leg-long paper-coloured pseudoscorpion, no tail, no
sting, venomous pincers, that hides behind the books and comes out of the shelves at night (still the ambush, PitAmbush,
now "A book scorpion comes out of the books beside..."; still hunts the page cockroaches and the quillfish, PitHunt).
The candle jelly is now the candle honeyguide: a small olive bird with a flame-yellow shoulder that eats wax, going from
candle stub to candle stub along the shelves at night, and follows divers about (Curious). The quillfish slips between
the pages (Shy); the ink squid spills its ink (Ink).

### Redesign 74 (9 Dec), the glass garden

Three of the glass garden's six were copies of kinds found elsewhere, and are now new animals with new ways. The glass snail (a
conch) is a glass kakapo: a fat, flightless, owl-faced parrot, bottle-green, that grazes the moss off the glass flowers by day and
walks up to divers to look at them (Curious). The jewelfish (a shoaling fish) is a jewel treehopper: a finger-long insect under a
shining green-and-gold helmet that sits in rows on the flower stems and flashes as it jumps (Dazzle); it still glows, now
green-gold (PitGlow). The light-eater (a sea slug) is a light-eater aye-aye: a shaggy black lemur with huge ears that taps the
glowing flowers with its long finger at night and drinks the light out of them, and slips off into the dark from a lamp (Shy);
its dish still drinks the light and still blackens the eater's eyes (PitGlow, the light-eater's eyes). Ways for the others: the
petal angel Mend, the glass eel Alarm; the shard mantis hunts, and has none.

### Redesign 75 (9 Dec), the field of bells

Five of the field of bells' six were copies of kinds found elsewhere, and are now new animals with new ways. The brass crab is
a brass ostrich that swallows the brass off the bells to grind its food, clanks as it walks, and flashes its white plumes when
cornered (Dazzle); butchered, it still leaves steel (PitKeepsakes), the brass it swallowed. The rust star is a rust okapi that
licks the rust off the bells with its long blue tongue and is gone before divers come (Shy). The clapper fish is a clapper
oropendola: its colony hangs their long woven nests inside the bells where the clappers would be, so the bells ring as they
come and go, and they all burst out at once when one is hurt (Alarm). The helmet eel is a helmet giant water bug, a toe-biter
that hangs by a porthole in the sunken diving bells and comes out at night to hunt divers (still the night hunter; Venom). The
porthole octopus is a porthole jumping spider that looks out of old helmets with its two great front eyes and jumps closer to
divers to look at them (Curious). The bell ringer, a grouper, keeps its body and now numbs with its knock (Numb).

### Redesign 76 (9 Dec), the egg orchard

Three of the egg orchard's seven were copies of kinds found elsewhere, and are now new animals with new ways. The pruner crab is
a pruner crossbill, a brick-red finch whose crossed bill snips the dead eggs off the trees, tame enough to sit on a diver's hand
(Curious). The brood eel is a brood oviraptor, the feathered dinosaur named "egg thief" by people who found one lying over a nest
it was really keeping warm: it lies over the fallen eggs by night, and still goes for whoever takes them (PitOrchard; the
message and the bottle letter now say so), spreading its barred arms wide when hurt (Dazzle). The egg warden is an egg warden
bush dog, a low red-brown wild dog that patrols the orchard by night with its pack, still the night hunter. Ways for the
others: the egg thief Alarm, the nursemaid shrimp Mend, the hatchlings Shy (they still grow into anything); the egg mother has
none, her laying being her way.

Also this round: the drowned library's archivist, made a giant anteater in redesign 73, turned out to repeat the chemist's
apothecary anteater. It is now an archivist orangutan, an old cheek-padded ape that carries fallen books about in its long
arms all day, and takes hold and does not let go when cornered (Grip, as before).

### Redesign 77 (9 Dec), the upside-down sea

One of the upside-down sea's seven was a copy: the keel shark, one of the hunting sharks, is now a keel ogre-faced spider, a
man-long twig of a spider with two enormous staring eyes that hangs head-down at night holding a square of woolly silk and
drops it over divers passing beneath (still the night hunter; the bottle letter that warned of the keel sharks now warns of
the spiders). The rest are real and distinct, and are kept with ways: the upside-down catfish Alarm, the blue dragon Spines
(the stings it steals from the blue buttons; it still stings, PitStings), the blue button Zap, the upside-down jelly Ink (a
cloud of stinging slime), the moon-gazer Curious (it comes to hang beside divers, which helps them see the moon below,
PitUnderside); the evening ray, the rare visitor, has none.

### Redesign 78 (9 Dec), the drowned kitchen

Three of the drowned kitchen's seven were copies of kinds found elsewhere, and are now new animals with new ways. The pot
hermit is a pot vinegaroon, a flat dark whip scorpion that lives one to a copper pan and sprays a stinging mist of vinegar when
bothered (Ink). The ladle eel is a ladle shoveler, a green-headed duck with a bill like a ladle that swims round and round in
the great pots, stirring them, and comes paddling over to divers for scraps (Curious). The steam jelly is a steam luna moth: the
pale green moths come down to the stoves at night and rise off them in clouds like steam, and flash their eyespots when touched
(Dazzle). Ways for the others: the sugarfish Alarm, the scullion Shy, the stockpot turtle Scald (the pot on its back simmers;
it is still smelled, and still full of meals when butchered); the cleaver prawn hunts, and has none.

### Redesign 79 (9 Dec), the wishing floor

Five of the wishing floor's seven were copies of kinds found elsewhere, and are now new animals with new ways. The bucket crab
is a bucket sandgrouse, a plump barred ground bird that soaks its belly feathers in the buckets and carries the water to its
hurt (Mend). The rope eel is a rope gordian worm, a knotted horsehair worm as long as a rope that hangs among the bucket ropes
and wraps round whatever takes hold of it (Grip). The wish jelly is a wish puffin: the flocks fly the coins up into the dark at
night, a row crosswise in each bill, and burst up together when one is hurt (Alarm). The penny shark is a penny gharial, a
thin-snouted verdigris crocodile whose stomach is full of swallowed coins: it still rattles as it comes, still hunts divers at
night (PitWishes; the message now names it), and still has silver and a blank coin in it when butchered (PitKeepsakes). The
coin grubber is a coin sengi, an elephant shrew that turns the coins over with its trunk of a nose and races off along its runs
(Shy). The coinfish (Dazzle) and the penny turtle (ShellUp, the rare visitor) are kept.

### Redesign 80 (9 Dec), the upturned aquarium

Two of the upturned aquarium's seven were copies of kinds found elsewhere, and are now new animals with new ways. The tank jelly
is a tank barn owl: the heart-faced owls perch on the dry tanks at night and press their faces to the glass to watch the lamps
in the rooms, and are simply gone, without a sound, when a diver comes (Shy). The turnkey crab is a turnkey dimetrodon, a long
iron-grey hunter with a sail on its back ribbed like the bars of a cell door, older than the dinosaurs, that carries the iron
key in its jaws: it is still the one hunter the tanks do not stop (PitAquarium; the message and the dry tank's description now
name it), and it still gives up the key when butchered (its description now has teeth marks on the bow, not a bend for a
claw). Ways for the others: the gawper Curious, the glass-licker ShellUp (an armoured catfish), the docent Mend, the snorer
Spines; the curator ray, the rare visitor, has none, and still inspects and labels divers.

### Redesign 81 (9 Dec), the drowned theatre

Five of the drowned theatre's seven were copies of kinds found elsewhere, and are now new animals with new ways; every feature
of the theatre still works, and every text that named them is rewritten. The curtain jelly is a curtain golden pheasant: a row
of them perch on the rail before the stage with their long tails hanging like a red-and-gold curtain, come down at noon for
the interval and go round with the ice creams, and burst up whirring when startled (Alarm); the bouquet is tied with one of
their gold cape feathers. The prompt crab is a prompt mockingbird that has heard every play and sings a forgotten line from the
box, a little too loudly, and follows new performers about, listening (Curious). The ghost-light jelly is a ghost-light fennec
that sits alone on the empty stage all night, its eyes throwing back the light, its great ears turning to the ghosts (no way,
so it stays where the ghosts need it). The understudy is an understudy margay, a spotted cat that hunts by mimicking calls and,
when it is not hunting, performs every part alone; applauded, it is a different cat (its greasepaint is now tawny and black).
The footlight snail is a footlight firefly whose glowing belly lantern lights the stage from below and flashes along the line
when touched (Dazzle); butchered, it leaves the lantern (the footlight lantern, once the footlight shell), and two still make
a footlight at home. The usherfish (Mend) and the diva (the rare visitor; none) are kept.

### Redesign 82 (9 Dec), the drowned menagerie
The escapologist octopus (a copy of the octopuses) is an escapologist spiny mouse, a sandy mouse with a mat of pale spines
on its back whose loose skin tears away when it is caught (Shed); it still goes out of every cage at night and picks the
lock with one claw for a diver working there. The menagerie tiger shark (a copy of the hunting sharks) is a man-eater
dhole, a rust-red whistling wild dog with a black-tipped tail, still the night hunter (speed 7 by night), still fed at
seven from a diver's pack, still cowed by old jumbo, and still the man-eater behind a cage door. The keeper wrasse (Mend;
not Shy, as divers follow it), the peanut crab (ShellUp), the sawdust flounder (Ink: a cloud of sawdust), the bars eel
(Grip) and old jumbo (the rare visitor; none) are kept.

### Redesign 83 (9 Dec), the drowned lighthouse
The stair eel (a copy of the coiling eels) is a stair wallcreeper, a small grey cliff bird with a black throat and crimson
wings spotted white, which it flicks open at every step; it still goes down the spiral stair by day, and a diver who keeps
beside it still counts the steps to the lamp (the mote is now "*flick*"). It waits on the next step for whoever follows
(Curious). The wick octopus (a copy of the octopuses) is a wick firehawk, a black kite that carries a stick from a fire with
its tip alight; it still lights a stair in fog, and the wick-light it leaves is now the burning end of its stick. Its stick
burns (Scald). The lens jelly (Dazzle), the foghorn cod (Alarm), the beam ray (Numb), the wrecker angler (the night hunter;
none) and the lightkeeper (the rare visitor; none) are kept.

### Redesign 84 (9 Dec), the open eye
The cataract jelly (a copy of the jellies) is a cataract slime mould, one great milky single cell that creeps out over the
eye's floor at night as a fan of branching veins and clouds it white, and draws back at morning; it spreads over what it
touches and feeds on it (Leech). The lash mite (Alarm), the tearfish (Mend), the floater (Shy), the lid crab (ShellUp;
still the night hunter) and the sandmonger (Ink) are kept. This was the last mixed floor in Redesign.md.

## Redesign 85: the brinicle rotifer

Three creatures were giant tardigrades: the coal tardigrade (station), the dust bear (hollow moon) and the white
water bear (brinicle field rare visitor). The white water bear is now the brinicle rotifer: a dog-sized pale blue
rotifer, ringed and telescoping, with a forked toe and a double crown of beating hairs like two wheels turning. It
still lies frozen in the brinicles for thousands of years and now and then thaws and inches away like a leech.
Attacks: crown and toe. Same defName, stats and place; no way, as rare visitors get none.

## Redesign 86: four rare visitors

The prism cuttlefish was a copy of the moon and flamboyant cuttlefish; it is now the prism kingfisher, a goose-sized
kingfisher whose feathers have no colour of their own but split the light (beak, feet). Four rare visitors were great
rays that came now and then and glided over their floors, with nearly the same stats; the golden manta keeps, and:
- the looking-glass ray is the looking-glass arowana, a boat-long silver arowana with hand-sized mirror scales
  (tongue, tail); a diver in sight of it still sees themselves (the thoughts now name the arowana);
- the thunder ray is the thunder teratorn, the biggest bird that ever flew, black with sparks along its wings, the
  thunderbird of the old stories (beak, talons; a little more temper);
- the evening ray is the evening gourami, a cow-sized sunset-coloured gourami that gulps air at the upside-down sea's
  floor and blows bubble nests (lips, feelers; slow); the bubbles still come down twice as thick while it is there.
Same defNames and places.

## Redesign 87: three more copies

There were three mantis shrimps, all punchers: the ratchet mantis (clockworks), the prism mantis shrimp (prism caves)
and the shard mantis (glass garden). The ratchet mantis keeps.
- The prism mantis shrimp is the prism electric catfish: a fat pale whiskered catfish that sits in the cave mouths by
  day and shocks what comes close (mouth, shock; Shock, as before); the crystals flash every colour as it fires.
- The shard mantis is the shard lancetfish: a clear slim fish with a sail fin and glass fangs, still the glass
  garden's night hunter, whose bite goes through a suit's glass (glass fangs, sail).
- The curator ray, a fifth rare great ray, is the curator ibis: a great white ibis with a black head and a long curved
  black bill, the bird of the old god of writing. It still inspects a diver for about half a minute and labels them,
  and leaves the brass label; the letter now says it looked "first with one eye and then with the other" (bill, wings).

## Redesign 88: four more rare visitors

Two rare visitors were the same huge old turtle with something on its shell (stockpot, pennies), and two more were
round slow sunfish after the mola (the snowball sunfish, the egg mother). Same defNames, places and features:
- the snowball manul: a Pallas's cat so frosted it looks like a snowball with a cross face; whatever it brushes is
  frosted (claws, teeth);
- the egg mother cichlid: a house-sized mouthbrooding cichlid; she still lays on the egg orchard and her hatchlings
  come out of her mouth; butchered, still mother's roe (lips, fins);
- the stockpot donkey: an old grey donkey with the stockpot strapped to its back; still smelled (the thought now names
  the donkey), still Scald, still full of meals (teeth, hooves);
- the penny warthog: coin-caked from the wishing pools, coins falling off it; Spines (the tusks) in place of ShellUp;
  still silver and blank coins in it (tusks, hooves).

## Redesign 89: two more rare visitors

- The wishing star was a second sea star after the aurora starfish. It is the wishing tanuki: a little round raccoon
  dog, warm all through and glowing like a coal, as if it had swallowed a fallen star; it leaves a shining track on
  the silver dust, still glows, and whoever cuts it up (or eats it) still makes a wish (teeth, claws).
- The pickled plesiosaur was a second plesiosaur after the aurora longneck. It is the pickled great auk: the big
  extinct diving auk, pickled pale in the brine lake and still swimming, blinking as if it had just woken (bill, wings).
- The petal angel (glass garden) was a copy of the sea angel; it is the petal hoverfly, a sparrow-sized hoverfly banded
  rose-pink and gold, hanging still before the glass flowers and drinking from them (mouth, legs; Mend, as before).

## Redesign 90: the barnacle bison and the frost muskrat

- The barnacle shark was a second huge, scarred, diver-hunting shark after the megalodon. It is the barnacle bison:
  a bull bison older than the wrecks, its hump crusted with barnacles like a hull, with old harpoon shafts in its
  back. It still comes back to the ship graveyard now and then, now charges divers head down (horns, head), and still
  gives an old harpoon gun when butchered.
- The tusk whale was a second mottled grey narwhal after the astronomer. It is the frost muskrat: a stocky brown
  water rat whose family lives under the ice grotto's roof and comes up by day to breathe at the air in the cracks;
  still Alarm (one is hurt and the rest are gone under the ice), and its fur is worth a great deal (teeth, claws).

## Redesign 91: the diva indri

- The diva was a second great pale whale with long white flippers that sings, like the mourning whale. She is the
  diva indri: the biggest lemur, black and white with a teddy-bear face and green eyes, who very rarely climbs onto
  the drowned theatre's stage, holds out her long arms and sings the wailing song indris sing in duets. The duet
  (PitStage) works as before: a diver who bows while she is there sings with her (hands, teeth).
