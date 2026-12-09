# The creature redesign (from 9 Dec)

The user: "creatures that are akin to others not just in body but behavior and class... they need to be changed
completely, not just visually, because I do NOT want repetition."

## What was wrong (the audit, 9 Dec)

Grouping the 627 drawn creatures by body drawing, attacks, size, speed, school size, predator or not, hunter or not and
ambusher or not gave 285 different kinds, and 57 groups of look-alikes holding 399 creatures. The cause: from the
lost-property office onward, every themed floor was made from the same seven slots: a crab, a jelly, a snail, an eel
or squid, a cuttle, a shark that hunts divers at night (always sight 7 by night, 3 by day, "jaws/tail"), and a rare
whale or seal. The biggest groups: 49 hunting sharks, 40 snails, 37 crabs, 36 whales, 30 cuttles, 19 squid, 16 eels,
13 jellies, all with the same stats and attacks within their group. By label: crab 68, jelly 60, shark 55, snail 46,
whale 44, eel 41, cuttle 36, squid 27, ray 20.

## The rule

- On one floor, no two creatures are the same kind of animal, and no two have the same ways.
- Across the mod, no kind of animal is used more than about 10 times, and no two creatures share kind AND ways AND attacks.
- The seven old kinds (crab, jelly, shark, snail, whale, eel, cuttle, squid, ray, seal) take no new members until
  they are down to 10 each.
- A floor keeps its story: whatever its features do (the launderette's pressing, the sleeping thing in the dryer, the
  sock inside) still happens, done by the new animal, with every message, thought, item and comment that names it
  rewritten.
- A floor's hunter stays a hunter (PitCreatures.Hunters, Sight) unless the floor's story says otherwise, but it hunts
  as its new kind does (its ways and attacks), not as one more shark.

## What changes, for each creature redesigned

1. The kind of animal, and its label (Cesspit.xml). The defName stays (saves and every feature use it); the comment in
   the floor's file says what it was.
2. Its description (Cesspit.xml) and its short one (FishKinds.cs, T(...)): written for the new animal.
3. Its stats (T(...)): size, speed, school, predator, temper, bite, the way it is best taken, to suit the new animal.
4. Its attacks (PitCreatures.ToolLabel).
5. Its ways (PitWays.cs), one or two, different from the rest of its floor.
6. Its picture (Bestiary.py): drawn as the new animal, both views; ticked off in ArtOverhaul.md too.
7. Every text that names it: the floor's Pit*.cs (comments and messages), Cesspit.xml (thoughts, items, letters),
   SushiBar.cs and the rest (grep the old label).

Drawing checks (the user sent back the first dryer bear because it read as a sheep): the silhouette alone must say
what the animal is (a bear's shoulder hump, long head and thick clawed legs; not a woolly oval on sticks). Use
`merged(...)` in Bestiary.py so a body built of several parts has one outline, put legs under the body, give fur
strokes that follow the body (not little "^" marks, which read as wool), and look at it big before committing.
No legs or feet (the user, 9 Dec: "RimWorld animals don't have legs"): bodies only, the way the game draws its
animals. The dryer bear lost its legs and paws.
Then stubs (the user, 9 Dec: "Whatever had legs that you removed.. give stubs instead. Stubs are okay"): an animal
with legs gets short rounded stubs under the body (`stubs(...)` in Bestiary.py, drawn before the body, the far side a
shade darker), never jointed legs or feet. Given stubs: the dryer bear, unclaimed walrus (fore-flippers), bath matron,
ratchet mantis, postmaster pelican, hoopla penguin, ghost-train olm, barker cormorant, calliope iguana, coal
tardigrade (all eight) and lifeguard capybara. The ironing lobster's short legs and the odd-sock cucumber's tube feet
are already stub-like and stay.

One floor a round, all seven (a creature that is already its own animal, like the fallen stars' sea angel, is kept). Compile, commit, push.

## Ways (PitWays.cs)

Attack: Venom, Grip, Leech, Numb, Scald, Chill. When hurt: Ink, Spines, Shock, ShellUp, Shed, Alarm. On death: Brood.
While about: Zap, Shy, Mend, Curious. Added in redesign 3: Dazzle (when hurt, a flash stuns whoever hurt it, if near). Older ones that are also ways of a kind: hunting on sight (PitHunt), packs,
rivals, diets, scavengers, escorts (PitHunt), ambush and startle (PitAmbush), stings (PitStings), fastening on
(PitLamprey). New ways may be added to PitWays.cs when a new animal needs one (ErrorOnce from 81224378).

## Kinds of animal used by the redesign (the ledger)

Add each kind as it is used; do not use one twice until the list of fresh kinds runs out.

- sea cucumber: odd-sock cucumber (launderette)
- salp: suds salp (launderette)
- sea mouse (bristle worm): lint mouse (launderette)
- dolphin: spin dolphin (launderette)
- slipper lobster: ironing lobster (launderette)
- sea snake: tumble sea snake (launderette)
- bear: dryer bear (launderette)
- sea urchin: comet urchin (fallen stars)
- chiton: meteor chiton (fallen stars)
- siphonophore: star siphonophore (fallen stars; the man o' war is the other)
- ribbon worm: nebula ribbon worm (fallen stars)
- basket star: constellation basket star (fallen stars)
- horseshoe crab: halite horseshoe (salt cathedral)
- sea hare: salt sea hare (salt cathedral)
- seahorse: pillar seahorse (salt cathedral)
- sawfish: brine sawfish (salt cathedral)
- pyrosome: censer pyrosome (salt cathedral)
- sand dollar: rose window sand dollar (salt cathedral)
- amphipod: tag hopper (lost property)
- nudibranch: odd-sock nudibranch (lost property)
- pistol shrimp: clerk shrimp (lost property)
- sea butterfly: moth sea butterfly (lost property)
- triggerfish: night porter (lost property)
- scallop: pocket-watch scallop (lost property)
- walrus: unclaimed walrus (lost property)
- cushion star: loofah star (bathhouse)
- flatworm: towel flatworm (bathhouse)
- lungfish: steam lungfish (bathhouse)
- barracuda: scald barracuda (bathhouse)
- sea squirt: plug sea squirt (bathhouse)
- hippopotamus: bath matron (bathhouse)
- limpet: cog limpet (clockworks)
- sea firefly (ostracod): tick firefly (clockworks)
- sea lily: pendulum sea lily (clockworks)
- toadfish: cuckoo toadfish (clockworks)
- mantis shrimp: ratchet mantis (clockworks; the only one since redesign 87: the prism mantis shrimp and the shard mantis were copies)
- peanut worm: hourglass peanut worm (clockworks)
- copepod: lens copepod (observatory)
- brittle star: orrery brittle star (observatory)
- wobbegong: chart wobbegong (observatory; the one shark kind)
- flying fish: comet flying fish (observatory)
- sea lion: eclipse sea lion (observatory)
- abalone: moon abalone (observatory)
- narwhal: astronomer (observatory)
- lancelet: cradle lancelet (nursery)
- boxfish: rattle boxfish (nursery)
- goose barnacle: barnacle mobile (nursery)
- pipefish: lullaby pipefish (nursery)
- frogfish: bogey frogfish (nursery)
- oyster: nightlight oyster (nursery)
- manatee: nursemaid (nursery)
- mudskipper: stamp mudskipper (post office)
- paddlefish: franking paddlefish (post office)
- mussel: envelope mussel (post office)
- fireworm: sealing-wax fireworm (post office)
- electric ray: dead-letter ray (post office; the one)
- feather duster worm: inkwell fanworm (post office)
- pelican: postmaster (post office)
- soft coral (coral polyp): candyfloss coral (fairground)
- penguin: hoopla penguin (fairground)
- porcupinefish: dodgem porcupinefish (fairground)
- olm: ghost-train olm (fairground)
- cormorant: barker cormorant (fairground)
- sea moth: mirror sea moth (fairground)
- marine iguana: calliope iguana (fairground)
- jawfish: porter jawfish (station)
- flying gurnard: signal gurnard (station)
- razorfish (shrimpfish): whistle razorfish (station)
- tardigrade: coal tardigrade (station; the dust bear at the hollow moon is one too, kept as its day creature)
- rotifer: brinicle rotifer (brinicle field rare visitor; redesign 85, was the white water bear, a third tardigrade)
- kingfisher: prism kingfisher (prism caves rare visitor; redesign 86, was the prism cuttlefish)
- arowana: looking-glass arowana (mirror floor rare visitor; redesign 86, was the looking-glass ray)
- teratorn (the giant bird of the old world; the drayman lammergeier is the vulture, a different body): thunder teratorn (drowned sky rare visitor; redesign 86, was the thunder ray)
- electric catfish (a fat whiskered catfish that shocks; the upside-down catfish and the glass-licker are the other catfish, different bodies): prism electric catfish (prism caves; redesign 87, was the prism mantis shrimp)
- lancetfish (a slim sail-finned fish with glass fangs; the shard pike is the pike, a different body): shard lancetfish (glass garden, the night hunter; redesign 87, was the shard mantis)
- ibis (sacred ibis; the bedpan spoonbill is its cousin, a spoon-billed body): curator ibis (upturned aquarium rare visitor; redesign 87, was the curator ray)
- manul (Pallas's cat; the other cats are big ones, different bodies): snowball manul (ice grotto rare visitor; redesign 88, was the snowball sunfish)
- cichlid (a mouthbrooder): egg mother cichlid (egg orchard rare visitor; redesign 88, was the egg mother, a sunfish-shaped fish)
- donkey: stockpot donkey (drowned kitchen rare visitor; redesign 88, was the stockpot turtle)
- warthog (a wild pig): penny warthog (wishing floor rare visitor; redesign 88, was the penny turtle)
- hoverfly (a bee-mimic fly; the bumblebee and stingless bee are real bees, different bodies): petal hoverfly (glass garden; redesign 89, was the petal angel, a copy of the sea angel)
- tanuki (a raccoon dog, a canid; the bellhop raccoon is a raccoon, a different body): wishing tanuki (fallen stars rare visitor; redesign 89, was the wishing star)
- great auk (the big flightless auk of the old world; the wish puffin is the small auk, a different body): pickled great auk (brine lake rare visitor; redesign 89, was the pickled plesiosaur)
- bison (a humped, maned wild ox that charges; the yak is the long-haired mountain ox and the herd aurochs the gentle wild cow that comes in to be milked, different bodies and ways): barnacle bison (ship graveyard rare visitor and diver hunter; redesign 90, was the barnacle shark)
- muskrat (a water rat; the scoop beaver is the big flat-tailed rodent, a different body): frost muskrat (ice grotto; redesign 90, was the tusk whale)
- indri (the biggest lemur, a singer; the sleepwalker sifaka and the ring-tailed lemur are the other lemurs, different bodies): diva indri (drowned theatre rare visitor; redesign 91, was the diva, a whale)
- gourami (a giant gourami; the windsock betta is the other bubble-nester, a different body): evening gourami (upside-down sea rare visitor; redesign 86, was the evening ray)
- swordfish: guard swordfish (station)
- railroad worm (glowworm): tail-lamp glowworm (station)
- comb jelly chain: night mail (station)
- sea pansy: bathing-cap sea pansy (lido)
- damselfish (humbug): costume humbug (lido)
- plaice: deckchair plaice (lido; flatfish are also the sawdust flounder and two soles)
- caecilian: turnstile caecilian (lido)
- goby (neon cleaner goby): chlorine goby (lido; the ember goby is the other)
- snakehead: drain snakehead (lido)
- capybara: lifeguard capybara (lido)
- egret (heron): mannequin egret (store)
- lamp shell (brachiopod): hatbox lamp shell (store)
- butterflyfish: price-tag butterflyfish (store)
- diving bell spider: lift-operator spider (store)
- sloth: fur-coat sloth (store)
- crocodile (salt-water): floorwalker crocodile (store; the tar crocodile is the other)
- reindeer: grotto reindeer (store)
- pineconefish: usher pineconefish (planetarium)
- larvacean: dome larvacean (planetarium)
- whirligig beetle: orrery whirligig (planetarium; the tar diving beetle is the other beetle)
- stargazer: projector stargazer (planetarium)
- arrow worm: meteor arrow worm (planetarium)
- jaguar: blackout jaguar (planetarium)
- pufferfish: crater puffer (planetarium; the pumice puffer is the other)
- grebe: waltz grebe (ballroom)
- fungus gnat larva (cave glowworm): chandelier gnat (ballroom)
- sardine: sequin sardine (ballroom)
- lionfish: tango lionfish (ballroom)
- angelfish: masquerade angelfish (ballroom)
- frigatebird: cutting-in frigatebird (ballroom)
- tapir: wallflower tapir (ballroom)
- foraminiferan: chalk foram (school)
- frog: hopscotch frog (school; the bogey frogfish is a fish)
- clownfish: truant clownfish (school)
- caddisfly larva: prefect caddisfly (school)
- marabou stork: headmaster marabou (school)
- elephant: lollipop elephant (school)
- pocket gopher: potting gopher (greenhouse)
- water flea (Daphnia): greenfly water flea (greenhouse; the lens copepod is the other small crustacean, a different body)
- ladybird: lucky ladybird (greenhouse; the third beetle, after the whirligig and the tar diving beetle)
- bat (nectar bat): hawkmoth bat (greenhouse)
- slow loris: nightshade loris (greenhouse)
- shrike: thorn shrike (greenhouse)
- armadillo (pink fairy armadillo): orchid armadillo (greenhouse)
- earwig: popcorn earwig (cinema)
- ice-cream-cone worm (Pectinaria): ices cone worm (cinema)
- millipede: reel millipede (cinema)
- parrot (African grey): newsreel parrot (cinema; the prism parrotfish is a fish)
- lanternfly: usherette lanternfly (cinema)
- tarpon: late show tarpon (cinema)
- gorilla (silverback): silver screen gorilla (cinema)
- ant (soldier ant): tin soldier ant (toyshop)
- volvox (a colonial alga; like the foram, a one-celled sort of thing): marble volvox (toyshop)
- phalarope: spinning top phalarope (toyshop)
- meerkat: jack-in-the-box meerkat (toyshop)
- chameleon: puppet chameleon (toyshop; the calliope iguana is the other lizard, a different body)
- hyena: nutcracker hyena (toyshop)
- koala: teddy koala (toyshop; no bears: the dryer bear is the one)
- sparrow (house sparrow): crusty sparrow (bakery)
- camel (dromedary): dough camel (bakery)
- hedgehog: bun hedgehog (bakery)
- pig (piglet): yeast piglet (bakery; the sea pig is a sea cucumber)
- rabbit: flour rabbit (bakery; the moon hare is a sea hare)
- rhinoceros: rolling pin rhinoceros (bakery)
- swan: wedding cake swan (bakery)
- giraffe: tripod giraffe (studio)
- ostracod (seed shrimp): flashbulb ostracod (studio; the tick firefly and firefly squid are the other flashers)
- moth (a true moth): sepia moth (studio; the mirror sea moth is a fish and the moth sea butterfly a sea snail)
- zebra: negative zebra (studio)
- mole (star-nosed): darkroom mole (studio)
- owl (eagle owl): shutter owl (studio)
- thylacine: sepia thylacine (studio)
- raccoon: bellhop raccoon (hotel)
- pangolin: room-service pangolin (hotel; the orchid armadillo is the other armoured one, banded not scaled)
- peafowl (peacock): doorman peacock (hotel)
- sifaka (a lemur): sleepwalker sifaka (hotel; the nightshade loris is the other small primate)
- magpie: chambermaid magpie (hotel)
- cassowary: do-not-disturb cassowary (hotel)
- axolotl: honeymoon axolotl (hotel)
- stoat: roller stoat (rink)
- dragonfly: disco-ball dragonfly (rink)
- lyrebird: organist lyrebird (rink)
- sugar glider: couples-skate sugar glider (rink; the thylacine and koala are the other marsupials, different bodies)
- cricket: skate-key cricket (rink)
- wolf: speed-skate wolf (rink; the wolf eel is a fish)
- arapaima: mirrorball arapaima (rink; the carp are the other big scaled river fish)
- guinea pig: sundae guinea pig (parlour)
- sea pen: wafer sea pen (parlour; from the fresh list)
- starling: sprinkle starling (parlour)
- arctic fox: brain-freeze arctic fox (parlour; the first fox)
- beaver: scoop beaver (parlour)
- honey badger: knickerbocker badger (parlour)
- caterpillar: neapolitan caterpillar (parlour; the sepia moth is the grown-up kind, a different body)
- froghopper (spittlebug): lather froghopper (barber)
- red panda: pole red panda (barber; not a bear)
- bumblebee: moustache-wax bumblebee (barber)
- colugo: strop colugo (barber; the bats and the sugar glider are the other gliders and fliers, different bodies)
- hoopoe: quiff hoopoe (barber)
- trout (cutthroat): cut-throat trout (barber)
- yak: hot-towel yak (barber)
- hamster: pill hamster (chemist)
- lacewing: carboy lacewing (chemist; wings folded like a roof, not spread like the disco-ball dragonfly's)
- dormouse: cough-drop dormouse (chemist)
- mongoose: leech mongoose (chemist)
- kiwi: pestle kiwi (chemist)
- komodo dragon (monitor lizard): poison komodo (chemist; the iguana and chameleon are the other lizards, different bodies)
- anteater (giant anteater): apothecary anteater (chemist)
- tenrec (streaked tenrec): pin tenrec (tailor; the bun hedgehog is the other spiny one, a different body)
- bird-of-paradise: tape-measure bird-of-paradise (tailor)
- chinchilla: thimble chinchilla (tailor)
- tailorbird: shears tailorbird (tailor)
- platypus: chalk platypus (tailor)
- hornet: needle hornet (tailor; the bumblebee is round and furry, the hornet a slender hunter)
- sheep (merino ram): bolt merino (tailor)
- goose: cornet goose (park; the swan is the other waterfowl, a different body)
- butterfly (paper kite): sheet-music butterfly (park; the sepia moth is the other one, a different look)
- wombat: park-bench wombat (park)
- praying mantis: baton mantis (park; an insect, not one of the mantis shrimps)
- cicada: cymbal cicada (park)
- lion: tuba lion (park; the blackout jaguar is the other big cat)
- parasaurolophus (a hadrosaur): euphonium parasaurolophus (park)
- woodpecker (a clinging bird, bill first): jack woodpecker (exchange)
- velvet worm (onychophoran, many stub legs, slime cords): cord velvet worm (exchange)
- jerboa (a hopping rodent, huge ears, long tufted tail): bakelite jerboa (exchange)
- kinkajou (a gripping-tailed tree mammal): dial kinkajou (exchange)
- nightjar (a flat mottled night bird): lamp nightjar (exchange)
- serval (a tall spotted cat, huge ears): party-line serval (exchange)
- macrauchenia (a long-necked, trunk-nosed litoptern): trunk-call macrauchenia (exchange)
- packrat (a woodrat, a trading rodent): type packrat (printworks)
- skunk (a spraying mustelid-like mammal): ink skunk (printworks)
- Surinam toad (a flat square toad, young in its back): galley Surinam toad (printworks; the first toad)
- gibbon (a long-armed small ape; the first ape): press gibbon (printworks)
- leaf insect (a flat leaf-shaped phasmid): proof leaf insect (printworks)
- falcon (a stooping hawk-like bird): guillotine falcon (printworks)
- quetzalcoatlus (a giant pterosaur; the first pterosaur): broadsheet quetzalcoatlus (printworks)
- candlefish (eulachon, an oily smelt): wick candlefish (waxworks)
- mealybug (a waxy scale insect): drip mealybug (waxworks)
- hyrax (a small round tailless mammal with sticky foot pads): seal hyrax (waxworks)
- house martin (a small swallow, a mud builder): mould house martin (waxworks)
- shield bug (man-faced stink bug): likeness shield bug (waxworks)
- Tasmanian devil (a thickset marsupial carnivore; the first marsupial): curtain Tasmanian devil (waxworks)
- moa (a giant wingless bird): effigy moa (waxworks)
- barrel sponge (a sponge; the glass sponge is the other, a different floor): hydrant barrel sponge (fire station)
- hornbill (helmeted hornbill, a casqued bird): helmet hornbill (fire station)
- quokka (a small wallaby): bucket quokka (fire station)
- cobra (spitting cobra, hooded; the tumble sea snake is the other snake): hose spitting cobra (fire station)
- binturong (a bearcat, a viverrid): ember binturong (fire station)
- terror bird (a flightless predatory bird): alarm terror bird (fire station)
- stegosaurus (a plated dinosaur): engine stegosaurus (fire station)
- tick (an arachnid): ticket tick (pawnshop)
- antlion (a doodlebug larva): ledger antlion (pawnshop)
- golden lion tamarin (a small monkey): three-ball golden lion tamarin (pawnshop)
- bongo (a forest antelope): grille bongo (pawnshop)
- midshipman (a toadfish with photophores): tallow midshipman (pawnshop)
- skua (a pirate seabird): broker skua (pawnshop)
- brachiosaurus (a sauropod): pledge brachiosaurus (pawnshop)
- crane (red-crowned crane): tenpin crane (lanes)
- dung beetle (a scarab; the fourth beetle, a rolling body): ball dung beetle (lanes)
- shrew (a tiny insectivore): shoe shrew (lanes)
- coypu (nutria, a big water rodent): gutter coypu (lanes)
- numbat (a banded marsupial anteater): score numbat (lanes)
- Cape buffalo (a wild cattle): strike Cape buffalo (lanes)
- uintatherium (a six-knobbed giant mammal): perfect-game uintatherium (lanes)
- spoonbill (roseate, pink): bedpan spoonbill (hospital)
- tarsier (a tiny big-eyed primate): thermometer tarsier (hospital)
- webspinner (an embiopteran, silk from its feet): bandage webspinner (hospital)
- mosquito (a fly): drip mosquito (hospital)
- mountain goat: starch mountain goat (hospital)
- fossa (a Madagascan carnivore): night-sister fossa (hospital)
- chalicothere (a clawed, knuckle-walking perissodactyl): linen chalicothere (hospital)
- groundhog (a marmot, the weather prophet): barometer groundhog (weather station)
- water strider (a true bug that skates): rain-gauge water strider (weather station)
- betta (a fighting fish): windsock betta (weather station)
- orb-weaver (a spider; the lift-operator spider is a diving bell spider): isobar orb-weaver (weather station)
- alpaca (a camelid): cloud alpaca (weather station)
- harpy eagle: squall harpy eagle (weather station)
- megatherium (a giant ground sloth; the fur-coat sloth is a tree sloth): rainbow megatherium (weather station)
- peccary (a New World wild pig; the yeast piglet is a true pig): stamp peccary (town hall)
- African wild dog (painted dog): ballot wild dog (town hall)
- bee-eater (carmine): bunting bee-eater (town hall)
- coati (a procyonid; the kinkajou is the other): ribbon coati (town hall)
- secretary bird: minute secretary bird (town hall)
- mandrill (a monkey): mayor mandrill (town hall)
- deinotherium (a down-tusked elephant of the old world): chain-of-office deinotherium (town hall)
- kea (a mountain parrot; the newsreel parrot is an African grey, a different body): spanner kea (garage)
- oilbird (a cave bird): sump oilbird (garage)
- moose: inner-tube moose (garage; the grotto reindeer is the other deer)
- echidna (a monotreme; the chalk platypus is the other): dipstick echidna (garage)
- tree frog (red-eyed; the hopscotch frog is a ground frog): goggle tree frog (garage)
- leopard (the big cat): tow-truck leopard (garage)
- paraceratherium (a hornless rhinoceros of the old world): charabanc paraceratherium (garage)
- termite (soldier): caulking termite (boatyard)
- stingless bee (a bee; resin, not a sting): tar stingless bee (boatyard)
- sailfish (a billfish): canvas sailfish (boatyard)
- bittern (a heron; the tenpin crane is the crane): keel bittern (boatyard)
- bagworm (a case moth larva; the sepia moth is the adult kind, a different body): plumb-line bagworm (boatyard)
- wolverine (a mustelid; the knickerbocker badger is the other): adze wolverine (boatyard)
- thylacoleo (the marsupial lion of the old world): figurehead thylacoleo (boatyard)
- harvest mouse (the cough-drop dormouse and pill hamster are other small rodents, different bodies): millstone harvest mouse (watermill)
- aardvark: sack aardvark (watermill)
- quelea (a weaver bird, in flocks): chaff quelea (watermill)
- pronghorn: millrace pronghorn (watermill)
- flying fox (a fruit bat; the hawkmoth bat is a nectar bat): hopper flying fox (watermill)
- wels catfish (the great river catfish; the upside-down catfish is a small one): sluice wels catfish (watermill)
- arsinoitherium (a twin-horned beast of the old world): waterwheel arsinoitherium (watermill)
- potter wasp: clay potter wasp (pottery)
- silverfish (a bristletail): glaze silverfish (pottery)
- archerfish: slip archerfish (pottery)
- genet (a viverrid; the ember binturong is the other, a different body): throwing genet (pottery)
- malleefowl (a mound-builder): sagger malleefowl (pottery)
- clouded leopard (a cat; the tow-truck leopard and blackout jaguar are the other spotted cats, different patterns): kiln clouded leopard (pottery)
- gigantopithecus (the great ape of the old world): bottle-kiln gigantopithecus (pottery)
- bellbird: anvil bellbird (smithy)
- prairie chicken: bellows prairie chicken (smithy)
- gecko: horseshoe gecko (smithy)
- dobsonfly: tongs dobsonfly (smithy)
- desman: quench desman (smithy)
- rattlesnake: farrier rattlesnake (smithy)
- brontotherium (the thunder beast of the old world): shire brontotherium (smithy)
- bowerbird (spotted bowerbird): cask bowerbird (brewery)
- cockatoo: froth cockatoo (brewery)
- aphid: malt aphid (brewery)
- nuthatch: bung nuthatch (brewery)
- snub-nosed monkey (golden; the mandrill and the tamarin are the other monkeys, different bodies): copper snub-nosed monkey (brewery)
- lammergeier (bearded vulture): drayman lammergeier (brewery)
- glyptodon (the great armoured beast of the old world; the orchid armadillo is its small cousin, a different body): vat glyptodon (brewery)
- bustard (great bustard): churn bustard (dairy)
- skylark: cream skylark (dairy)
- porcupine (the porcupinefish is a fish): curd porcupine (dairy)
- tadpole (of the paradoxical frog; the tree frog is the grown frog, a different body): whey tadpole (dairy)
- squirrel (red squirrel; the sugar glider and colugo are the gliders): butter squirrel (dairy)
- assassin bug: milkmaid assassin bug (dairy)
- aurochs (the wild cow of the old world): herd aurochs (dairy)
- prairie dog (a ground squirrel; the butter squirrel is a tree squirrel, a different body): hemp prairie dog (ropewalk)
- opossum: twine opossum (ropewalk)
- ovenbird (hornero): oakum ovenbird (ropewalk)
- muskox: hawser muskox (ropewalk)
- raven: knot raven (ropewalk)
- python (reticulated; the cobra, rattlesnake and sea snake are the other snakes): ropemaker python (ropewalk)
- triceratops (a horned dinosaur; the engine stegosaurus is the plated one): bell triceratops (ropewalk)
- hamerkop (a hammer-headed wading bird): comb hamerkop (apiary)
- chimney swift (the swifts; the house martin is a swallow, a different bird): smoke chimney swift (apiary)
- honey possum (a tiny nectar marsupial, not an opossum): propolis honey possum (apiary)
- hummingbird: drone hummingbird (apiary)
- budgerigar (a grass parrot; the kea and cockatoo are the other parrots, different bodies): swarm budgerigar (apiary)
- honey buzzard (a hive-raiding hawk): queen honey buzzard (apiary)
- mammoth (the woolly one; the lollipop elephant and deinotherium are the other proboscideans, different bodies): hive mammoth (apiary)
- bilby (a pouched digger): windlass bilby (canal)
- dipper (a songbird that walks under water): sluice dipper (canal)
- flamingo: puddle flamingo (canal)
- stick insect (a twig phasmid; the proof leaf insect is the flat leaf one): legger stick insect (canal)
- spider monkey (a gripping-tailed monkey): tiller spider monkey (canal)
- shoebill (a huge clog-billed stork): paddle shoebill (canal)
- iguanodon (a thumb-spiked plant-eating dinosaur): painted iguanodon (canal)
- hawfinch (a big-beaked finch): grit hawfinch (loft)
- eider (a sea duck; the cornet goose and the swan are the other waterfowl, different bodies): down eider (loft)
- ring-tailed lemur (the sleepwalker sifaka is the other lemur, a different body): ring-tailed lemur (loft)
- loon (great northern diver): cooing loon (loft)
- pika (a tailless rabbit cousin): basket pika (loft)
- pine marten (a tree-climbing mustelid; the roller stoat is a weasel, a different body): peregrine pine marten (loft)
- dodo (the great flightless pigeon of the old world): homing dodo (loft)
- glass lizard (a legless lizard whose tail breaks off): ghost glass lizard (glass forest)
- guineafowl (helmeted): cobble guineafowl (sunken city)
- flying dragon (draco, a gliding lizard): gargoyle flying dragon (sunken city)
- mayfly: glimmer mayfly (aurora shelf)
- bombardier beetle (the fifth beetle): cinder bombardier beetle (lava gardens)
- giant centipede: magma giant centipede (lava gardens)
- alkali fly (a brine fly that dives in a bubble): brimstone alkali fly (sulphur springs)
- fire beetle (a click beetle that glows; the sixth beetle): sulphur fire beetle (sulphur springs)
- tuatara (the last of a line older than the dinosaurs): choir tuatara (bone choir)
- sea urchin, the second (short-spined; the comet urchin has long streaming spines): mirror urchin (mirror floor)
- horned frog (a flat, buried, all-mouth frog): reflection horned frog (mirror floor)
- gorgonopsid (the sabre-toothed hunter from before the dinosaurs): unbottom gorgonopsid (unbottom)
- gossamer worm (Tomopteris, a swimming worm that glows): veil gossamer worm (glowing curtain)
- spectral bat (a big hunting bat; the third bat, wings open, unlike the hanging flying fox): cloak spectral bat (glowing curtain)
- fire ant (the second ant; floats in rafts): brine fire ant (brine lake)
- sanderling (a shorebird): brine sanderling (brine lake)
- basilisk (a lizard that runs on water): brine basilisk (brine lake)
- carrier shell (a sea snail that glues things onto its shell): lattice carrier shell (sponge cathedral)
- desmostylus (a hippo-like grazer of the shallows): barnacle desmostylus (ship graveyard; the bath matron is the hippo, a different body)
- potoo (a night bird that passes for a broken branch): wreck potoo (ship graveyard)
- oystercatcher (a shorebird that cuts clams open): pearl oystercatcher (pearl beds)
- springhare (a hopping rodent built like a little kangaroo): glass springhare (prism caves)
- giant petrel (a scavenging seabird; the drayman lammergeier is the vulture, a different body): bone giant petrel (leviathan's road)
- moonrat (a gymnure: a hedgehog without spines, rat-shaped; the bun hedgehog and pin tenrec are spiny): silver moonrat (hollow moon)
- lugworm (a burrowing bristle worm): crater lugworm (hollow moon)
- solifuge (a camel spider: not a spider, two-part, huge jaws): maw solifuge (black maw)
- fangblenny (a little fanged, venomous blenny that lives in holes): tooth fangblenny (black maw)
- flying snake (a snake that flattens itself and glides): sky flying snake (drowned sky)
- ankylosaurus (an armoured, club-tailed dinosaur; the engine stegosaurus is the plated one): cloud ankylosaurus (drowned sky)
- deinonychus (a feathered, sickle-clawed hunting dinosaur; the alarm terror bird is a bird): storm deinonychus (drowned sky)
- pitohui (a songbird with poison feathers): rain pitohui (drowned sky)
- flea (a true flea; the greenfly water flea is a crustacean): pulse flea (beating heart)
- water penny (a riffle beetle's flat round larva): corpuscle water penny (beating heart)
- dove (bleeding-heart dove, a ground dove): bleeding-heart dove (beating heart)
- Gila monster (a heavy, beaded, venomous lizard): vein Gila monster (beating heart)
- fairy tern (a small white tern that lays its egg on a bare perch): marble fairy tern (drowned hall)
- quail (a small round ground bird in coveys): mosaic quail (drowned hall)
- entelodont (a huge pig-like beast of the old world): hall entelodont (drowned hall)
- baboon (hamadryas, a caped monkey): plinth baboon (drowned hall; the silver screen gorilla is the ape, the nightshade loris and sleepwalker sifaka the small primates)
- naked mole-rat (a hairless colony rodent): sexton naked mole-rat (drowned hall)
- cockroach: page cockroach (drowned library)
- orangutan (the silver screen gorilla is the other great ape, a different body): archivist orangutan (drowned library; it was an archivist giant anteater in redesign 73, a repeat of the apothecary anteater)
- pseudoscorpion (a book scorpion: no tail, no sting, long pincered arms): shelf book scorpion (drowned library)
- honeyguide (a small bird that eats wax): candle honeyguide (drowned library)
- kakapo (a fat flightless ground parrot; the newsreel parrot, spanner kea, swarm budgerigar and the cockatoo are the other parrots, different bodies): glass kakapo (glass garden)
- treehopper (a small sap-sucking insect under a great helmet): jewel treehopper (glass garden)
- aye-aye (a lemur with a long thin tapping finger; the other primates have different bodies): light-eater aye-aye (glass garden)
- ostrich (the do-not-disturb cassowary is the other big flightless bird, a different body): brass ostrich (field of bells)
- okapi (a forest giraffe, zebra-striped behind; the tripod giraffe is the tall one): rust okapi (field of bells)
- oropendola (a hanging-nest weaver of the blackbird family): clapper oropendola (field of bells)
- giant water bug (a toe-biter): helmet giant water bug (field of bells)
- jumping spider (the lift-operator spider and isobar orb-weaver are the other spiders, different bodies): porthole jumping spider (field of bells)
- crossbill (a finch with a crossed bill): pruner crossbill (egg orchard)
- oviraptor (a feathered, beaked, crested dinosaur that brooded its eggs; the storm deinonychus is the hunting one, a different body): brood oviraptor (egg orchard)
- bush dog (a low short-legged wild dog, hunts in packs; the speed-skate wolf is the tall one): egg warden bush dog (egg orchard)
- ogre-faced spider (a net-casting spider, stick-thin with two huge eyes; the porthole jumping spider is the compact one): keel ogre-faced spider (upside-down sea)
- vinegaroon (a whip scorpion: pincer-arms and a whip tail, no sting; the shelf book scorpion has no tail): pot vinegaroon (drowned kitchen)
- shoveler (a dabbling duck with a ladle bill; the down eider is the sea duck): ladle shoveler (drowned kitchen)
- luna moth (pale green, long-tailed; the sepia moth is the other moth, a different body): steam luna moth (drowned kitchen)
- sandgrouse (a ground bird that carries water in its belly feathers): bucket sandgrouse (wishing floor)
- gordian worm (a horsehair worm, a knotted cord; the nebula ribbon worm is the flat one): rope gordian worm (wishing floor)
- puffin (a small auk with a striped bill): wish puffin (wishing floor)
- gharial (a thin-snouted crocodilian, its stomach full of coins and rings; the floorwalker and tar crocodiles are broad-snouted): penny gharial (wishing floor)
- sengi (an elephant shrew, with a trunk of a nose): coin sengi (wishing floor)
- barn owl (a heart-faced owl; the shutter owl is the eagle owl, a different body): tank barn owl (upturned aquarium)
- dimetrodon (a sail-backed hunter from before the dinosaurs; the unbottom gorgonopsid is the sabre-toothed one, no sail): turnkey dimetrodon (upturned aquarium)
- golden pheasant (a long-tailed game bird): curtain golden pheasant (drowned theatre)
- mockingbird (a mimic songbird; the sprinkle starling is the other, a different bird): prompt mockingbird (drowned theatre)
- fennec (a tiny big-eared desert fox; the brain-freeze arctic fox is the other fox): ghost-light fennec (drowned theatre)
- margay (a small spotted cat that mimics calls to hunt; the other cats are big, or a serval): understudy margay (drowned theatre)
- firefly (a glowing beetle; the tick firefly is a sea firefly, an ostracod): footlight firefly (drowned theatre)
- spiny mouse (a mouse with a spiny back whose skin tears away to escape; the harvest mouse, dormouse and pill hamster are the other small rodents, plain-backed): escapologist spiny mouse (drowned menagerie)
- dhole (a rust-red whistling wild dog; the speed-skate wolf is the tall grey one, the egg warden bush dog the low short-legged one): man-eater dhole (drowned menagerie)
- wallcreeper (a small grey cliff bird with crimson wings): stair wallcreeper (drowned lighthouse)
- black kite (a firehawk, a forked-tailed hawk that carries burning sticks; the guillotine falcon, squall harpy eagle and queen honey buzzard are the other hawks, different bodies): wick firehawk (drowned lighthouse)
- slime mould (a single great cell that creeps as a fan of veins; no animal and no plant, the first): cataract slime mould (open eye)

Fresh kinds still to use (each once to begin with): sea pen (used), sponge (used), anemone,
giant clam, argonaut, cleaner shrimp, hermit
crab (as a kind, not a crab), coconut crab, decorator crab, barnacle, 
hagfish, sturgeon, 
batfish, guitarfish,
stingray (one), porpoise, 
sea krait, axolotl (used), giant isopod, sea spider (sparingly),
velvet worm, water beetle, caddis larva (used).

Already in the game outside the redesign, so not fresh after all (check the labels in Cesspit.xml before using a kind):
anemone (snow anemone), crocodile (tar crocodile), argonaut (paper argonaut), comb jelly, flounder (sawdust
flounder), hermit crab (tooth, sponge and pot hermits), isopod (ember isopod), octopus (eleven of them), nautilus (pearl nautilus), grouper (goliath and sleepy),
giant clam, leech (brine leech), diving beetle (tar diving beetle), remora, puffer (pumice puffer), hagfish (grave hagfish),
sturgeon (asphalt sturgeon), batfish (red-lipped batfish), sponge (glass sponge), sea spider (three), sea otter, turtle
(eight or more, many of them the rare visitors: no more turtles), parrotfish (prism parrotfish), gar (mirror
gar), hatchetfish, lookdown, carp (several), loosejaw, dragonfish, trilobite, wolf eel, shrimps (seven or so), sunfish (ocean and snowball), wrasse (keeper wrasse), catfish (upside-down catfish), goby (ember goby), sole (two), flashlightfish, black swallower, moonfish, fangtooth, viperfish, lanternfish, mite (lash mite), manta (golden manta), sea snake (tumble sea snake), dolphin (spin dolphin), newt (lava and maw newts), rays (a dozen: no more rays), pike (shard pike), oarfish, barracuda (scald barracuda), scorpion (bone scorpion), sea pig (a sea cucumber), moon hare (a sea hare), firefly (tick firefly), firefly squid, tiger shark (menagerie tiger shark).

## The floors

Order: the templated floors below, top to bottom, one a round; then the mixed floors, for any single look-alike left
(run the audit again: group by body, attacks, stats and ways); then ArtOverhaul.md's art-only list for creatures that
were already their own animal. The rare boss of a floor is the last name in its line.

Floors: 94. Templated (5 or more of the seven old classes): 47.

- [x] **the fallen stars** (redesign 2, 9 Dec): comet urchin, sea angel (kept: already its own animal), meteor chiton, star siphonophore, nebula ribbon worm (the hunter), constellation basket star
- [x] **the salt cathedral** (redesign 3, 9 Dec): saltfin (kept: already its own fish), halite horseshoe, salt sea hare, pillar seahorse, brine sawfish (the hunter), censer pyrosome, rose window sand dollar (the rare one)
- [x] **the lost property office** (redesign 4, 9 Dec): tag hopper, odd-sock nudibranch, clerk shrimp (a pistol shrimp), moth sea butterfly, night porter (a triggerfish; the hunter), pocket-watch scallop, unclaimed walrus (the rare one; claimed, it bellows at dawn instead of blowing)
- [x] **the drowned bathhouse** (redesign 5, 9 Dec): soapfish (kept: a real soapy fish), loofah star (a cushion star), towel flatworm, steam lungfish, scald barracuda (the hunter), plug sea squirt, bath matron (a hippopotamus; the rare one)
- [x] **the drowned clockworks** (redesign 6, 9 Dec): cog limpet (a limpet), tick firefly (a sea firefly, an ostracod), pendulum sea lily (a crinoid), cuckoo toadfish, ratchet mantis (a mantis shrimp; the hunter), hourglass peanut worm, grandfather (kept: the clock-faced turtle; the rare one)
- [x] **the drowned observatory** (redesign 7, 9 Dec): lens copepod, orrery brittle star, chart wobbegong (a carpet shark, the one shark kind), comet flying fish, eclipse sea lion (the hunter), moon abalone, astronomer (a narwhal; the rare one)
- [x] **the drowned nursery** (redesign 8, 9 Dec): cradle lancelet, rattle boxfish, barnacle mobile (goose barnacles on driftwood), lullaby pipefish, bogey frogfish (the hunter), nightlight oyster, nursemaid (a manatee; the rare one)
- [x] **the sea's post office** (redesign 9, 9 Dec): stamp mudskipper, franking paddlefish, envelope mussel, sealing-wax fireworm, dead-letter ray (an electric ray, the one; the hunter), inkwell fanworm (a feather duster worm), postmaster (a pelican; the rare one)
- [x] **the drowned fairground** (redesign 10, 9 Dec): candyfloss coral (a soft coral), hoopla penguin, dodgem porcupinefish, ghost-train olm, barker cormorant (the hunter), mirror sea moth, calliope iguana (a marine iguana; the rare one)
- [x] **the drowned railway station** (redesign 11, 9 Dec): porter jawfish (carries the ticket in its jaws), signal gurnard (a flying gurnard), whistle razorfish (a shrimpfish, head down in shoals), coal tardigrade, guard swordfish (the hunter), tail-lamp glowworm (a railroad worm), night mail (a chain of comb jellies; the rare one)
- [x] **the drowned lido** (redesign 12, 9 Dec): bathing-cap sea pansy (the ices), costume humbug (a damselfish; the gala judges), deckchair plaice (lounges; the deckchair), turnstile caecilian (holds the ticketless), chlorine goby (a cleaner; comes up to divers), drain snakehead (the hunter; breathes air), lifeguard capybara (the rare one; whistles)
- [x] **the drowned department store** (redesign 13, 9 Dec): mannequin egret (poses), hatbox lamp shell (a brachiopod; the hatbox), price-tag butterflyfish (the specials), lift-operator spider (a diving bell spider, its bell the lift), fur-coat sloth (hangs among the coats), floorwalker crocodile (the hunter; the badge), grotto reindeer (the rare one; the presents)
- [x] **the drowned planetarium** (redesign 14, 9 Dec): usher pineconefish (a torch on its jaw; the seats), dome larvacean (its house hung over the bar), orrery whirligig (beetles that orbit; the sun), projector stargazer (eyes up; the lens), meteor arrow worm (the wishes), blackout jaguar (the hunter; no use with the moon up), crater puffer (the rare one; the moon)
- [x] **the drowned ballroom** (redesign 15, 9 Dec): waltz grebe (dances in pairs; comes back for a hurt partner), chandelier gnat (a cave glowworm, its beaded threads among the drops), sequin sardine (the shoal), tango lionfish (venomous spines), masquerade angelfish (the mask), cutting-in frigatebird (the hunter; takes partners as frigatebirds take food), wallflower tapir (the rare one; the dance card)
- [x] **the drowned school** (redesign 16, 9 Dec): chalk foram (a giant foraminiferan in a chalk shell), pencil fish (kept: a pencilfish already; redrawn, and its shoal scatters), hopscotch frog (sports day), truant clownfish (the class clown; the school play), prefect caddisfly (a larva in a blazer case), headmaster marabou (the hunter; parents' evening), lollipop elephant (the rare one; the crossing)
- [x] **the drowned greenhouse** (redesign 17, 9 Dec): potting gopher (a pocket gopher; the seed packet is in its cheek pouch now), greenfly water flea (a Daphnia; still outnumbers the ladybirds into blight), lucky ladybird (still lucky on the hand), hawkmoth bat (a nectar bat at the glass), nightshade loris (a slow loris; the poison bite), thorn shrike (the hunter; the butcher bird does the pruning), orchid armadillo (the rare one; a pink fairy armadillo, the pink light through its shell)
- [x] **the drowned cinema** (redesign 18, 9 Dec): popcorn earwig (still pinches the hand that reaches for popcorn), ices cone worm (an ice-cream-cone worm; comes round at the interval), reel millipede (coils up like a reel; leads up to the projection room), newsreel parrot (an African grey; reads the colony's news), usherette lanternfly (its lit snout for a torch), late show tarpon (the hunter; takes the ones out of their seats), silver screen gorilla (the rare one; the films play on its silver back)
- [x] **the drowned toyshop** (redesign 19, 9 Dec): tin soldier ant (the escort), marble volvox (the marbles you slip on, or keep), spinning top phalarope, jack-in-the-box meerkat (springs up and shrieks; hunters hear), puppet chameleon (walks in jerks as if on strings), nutcracker hyena (the hunter; feed it a nut), teddy koala (the rare one; pick it and a teddy is left)
- [x] **the drowned bakery** (redesign 20, 9 Dec): crusty sparrow (the crumbs; the hidden oven), dough camel (rises under a diver in danger), bun hedgehog (sticky buns), yeast piglet (breathes on the bread), flour rabbit (flours a diver), rolling pin rhinoceros (the hunter; follows white footprints by smell), wedding cake swan (the rare one; cut by two together)
- [x] **the drowned photographer's studio** (redesign 21, 9 Dec): tripod giraffe (the group photograph), flashbulb ostracod (the flash), sepia moth (vintage), negative zebra (in negative), darkroom mole (a star-nosed mole; fixes and frames), shutter owl (the hunter; sees in the flash, reads negatives), sepia thylacine (the rare one; an old photograph of one)
- [x] **the drowned grand hotel** (redesign 22, 9 Dec): bellhop raccoon (the fruit basket; lost luggage), room-service pangolin (uncurls like a dome lifted), doorman peacock (holds the revolving door), sleepwalker sifaka (walks a diver in their sleep), chambermaid magpie (turndown; the chocolate), do-not-disturb cassowary (the hunter; respects the sign), honeymoon axolotl (the rare one; newlyweds again)
- [x] **the drowned roller rink** (redesign 23, 9 Dec): RollerCrab is a roller stoat (races in skates; Curious), DiscoBallJelly a disco-ball dragonfly (the hokey-cokey; Dazzle), OrganistSnail an organist lyrebird (plays your song; Alarm), CouplesSkateSquid a couples-skate sugar glider (the couples' skate; Mend), SkateKeyCuttle a skate-key cricket (tightens what is loose; Shed), SpeedSkateShark a speed-skate wolf (the hunter, can only go round one way; Grip), MirrorballWhale a mirrorball arapaima (the last dance; none)
- [x] **the drowned ice-cream parlour** (redesign 24, 9 Dec): SundaeCrab is a sundae guinea pig (brings the sundae; Brood), WaferJelly a wafer sea pen (the wafer's choice; Dazzle), SprinkleSnail a sprinkle starling (hundreds and thousands; Shy), BrainFreezeSquid a brain-freeze arctic fox (brain freeze; Chill), ScoopCuttle a scoop beaver (smoothed over; Alarm), KnickerbockerShark a knickerbocker badger (the hunter, takes a cone instead; Grip), NeapolitanWhale a neapolitan caterpillar (three ways; none)
- [x] **the drowned barber's shop** (redesign 25, 9 Dec): LatherCrab is a lather froghopper (a close shave; Shy), PoleJelly a pole red panda (up the pole; Alarm), WaxSnail a moustache-wax bumblebee (waxed to points; Venom), StropSquid a strop colugo (the strop; Mend), QuiffCuttle a quiff hoopoe (the quiff; Ink), CutThroatShark a cut-throat trout (the hunter, out of the mirrors; Leech), HotTowelWhale a hot-towel yak (the hot towel; none)
- [x] **the drowned chemist's shop** (redesign 26, 9 Dec): PillCrab is a pill hamster (your weight and your fortune; Brood), CarboyJelly a carboy lacewing (in a pool of colour; Dazzle), CoughDropSnail a cough-drop dormouse (a clear head; Shy), LeechSquid a leech mongoose (the leech; Curious), PestleCuttle a pestle kiwi (ground down; Alarm), PoisonShark a poison komodo (the hunter; Venom), ApothecaryWhale an apothecary anteater (the right drawer; none)
- [x] **the drowned tailor's shop** (redesign 27, 9 Dec): PinCrab is a pin tenrec (pinned by its shadow; Spines), TapeJelly a tape-measure bird-of-paradise (taking their measurements; Dazzle), ThimbleSnail a thimble chinchilla (a thimble; Shed), ShearsSquid a shears tailorbird (a seam; Mend), ChalkCuttle a chalk platypus (a chalk line; Venom), NeedleShark a needle hornet (the hunter; Numb), BoltWhale a bolt merino (unrolling; none)
- [x] **the drowned bandstand** (redesign 28, 9 Dec): CornetCrab is a cornet goose (a fanfare; Alarm), SheetMusicJelly a sheet-music butterfly (sheet music; Shy), BenchSnail a park-bench wombat (a plaque; ShellUp), BatonSquid a baton mantis (a praying mantis; in time; Curious), CymbalCuttle a cymbal cicada (the crash; Shed), TubaShark a tuba lion (the hunter, oom-pah; Grip), EuphoniumWhale a euphonium parasaurolophus (the song; none)
- [x] **the drowned telephone exchange** (redesign 29, 9 Dec): jack woodpecker (Alarm), cord velvet worm (Grip), bakelite jerboa (Shy), dial kinkajou (Curious), lamp nightjar (Dazzle), party-line serval (hunter, Leech), trunk-call macrauchenia (rare).
- [x] **the drowned printing works** (redesign 30, 9 Dec): type packrat (Brood), ink skunk (Ink), galley Surinam toad (ShellUp), press gibbon (Mend), proof leaf insect (Shed), guillotine falcon (hunter, Grip), broadsheet quetzalcoatlus (rare).
- [x] **the drowned waxworks** (redesign 31, 9 Dec): wick candlefish (Dazzle), drip mealybug (Shy), seal hyrax (Curious), mould house martin (Alarm), likeness shield bug (Venom), curtain Tasmanian devil (hunter, Leech), effigy moa (rare).
- [x] **the drowned fire station** (redesign 32, 9 Dec): hydrant barrel sponge (Spines), helmet hornbill (Alarm), bucket quokka (Curious), hose spitting cobra (Venom), ember binturong (Scald), alarm terror bird (hunter, Grip), engine stegosaurus (rare).
- [x] **the drowned pawnshop** (redesign 33, 9 Dec): ticket tick (Leech), ledger antlion (Grip), three-ball golden lion tamarin (Alarm), grille bongo (Shy; was an eel), tallow midshipman (Dazzle), broker skua (hunter, Ink), pledge brachiosaurus (rare).
- [x] **the drowned bowling alley** (redesign 34, 9 Dec): tenpin crane (Alarm), ball dung beetle (ShellUp), shoe shrew (Venom), gutter coypu (Grip; was an eel), score numbat (Curious), strike Cape buffalo (hunter, Spines), perfect-game uintatherium (rare).
- [x] **the drowned cottage hospital** (redesign 35, 9 Dec): bedpan spoonbill (Shy), thermometer tarsier (Curious), bandage webspinner (Mend), drip mosquito (Numb; was an eel), starch mountain goat (Alarm), night-sister fossa (hunter, Leech), linen chalicothere (rare).
- [x] **the drowned weather station** (redesign 36, 9 Dec): barometer groundhog (pops up to look at the weather; whistles), rain-gauge water strider (skates on the rain gauges), windsock betta (its streaming fins point the way out), isobar orb-weaver (spins its web flat as a weather chart), cloud alpaca (its breath a sea-fret), squall harpy eagle (the hunter; the barometers fall before it), rainbow megatherium (the rare one; rears up like a rainbow, after which it clears)
- [x] **the drowned town hall** (redesign 37, 9 Dec): stamp peccary (its round flat snout stamps APPROVED), ballot wild dog (the pack votes by sneezing), bunting bee-eater (perches in rows across the square), ribbon coati (its banded tail across the doorway, to be cut), minute secretary bird (takes the minutes; quills behind its head), mayor mandrill (the hunter; respects the stamp, bows to the chain), chain-of-office deinotherium (the rare one; a gold chain of patches round its shoulders)
- [x] **the drowned motor garage** (redesign 38, 9 Dec): spanner kea (goes over kit like a mechanic), sump oilbird (so oily it leaves a slick), inner-tube moose (hollow hair floats it; floats a downed diver up), dipstick echidna (checks levels with its snout), goggle tree frog (flashes its red eyes), tow-truck leopard (the hunter; drags a downed diver off), charabanc paraceratherium (the rare one; cream and bottle green like a motor coach)
- [x] **the drowned boatyard** (redesign 39, 9 Dec): caulking termite (soldiers seal the gaps behind a diver), tar stingless bee (daubs resin pitch the hunters stick in), canvas sailfish (raises its sail and runs a diver off before the current), keel bittern (freezes dead straight, bill up; rights a break), plumb-line bagworm (hangs true on its silk), adze wolverine (the hunter; takes shavings off with its claws), figurehead thylacoleo (the rare one; a marsupial lion navy and gilt like a carved figurehead)
- [x] **the drowned watermill** (redesign 40, 9 Dec): millstone harvest mouse (runs in the runner stone's eye like a treadmill), sack aardvark (sleeps against the wall like a sack; the COLLECTED tag on its bristles), chaff quelea (the flock goes up like chaff), millrace pronghorn (runs the dry race; carries a diver along), hopper flying fox (hangs wrapped in its wings like a hopper; trickle-feeds), sluice wels catfish (the hunter; its mouth a sluice gate), waterwheel arsinoitherium (the rare one; rolls past and sets the wheel turning)
- [x] **the drowned pottery** (redesign 41, 9 Dec): clay potter wasp (shapes tiny clay pots; takes the handprints), glaze silverfish (a trail of shining shed scales glazes a diver), slip archerfish (spits slip in a hunter's eyes), throwing genet (winds round a diver and centres them), sagger malleefowl (keeps its mound at the right heat; spreads its wings round a diver), kiln clouded leopard (the hunter; opens its jaws like a kiln door), bottle-kiln gigantopithecus (the rare one; glows from inside like a firing)
- [x] **the drowned smithy** (redesign 42): anvil bellbird (Alarm), bellows prairie chicken (Dazzle), horseshoe gecko (Shed), tongs dobsonfly (Grip), quench desman (Chill), farrier rattlesnake (Venom), shire brontotherium (rare)
- [x] **the drowned brewery** (redesign 43): cask bowerbird (Dazzle), froth cockatoo (Alarm), malt aphid (Brood), bung nuthatch (Curious), copper snub-nosed monkey (Scald), drayman lammergeier (Grip), vat glyptodon (rare)
- [x] **the drowned dairy** (redesign 44): churn bustard (Dazzle), cream skylark (Alarm), curd porcupine (Spines), whey tadpole (Shy), butter squirrel (Mend), milkmaid assassin bug (Leech), herd aurochs (rare)
- [x] **the drowned ropewalk** (redesign 45): hemp prairie dog (Alarm), twine opossum (Shy), oakum ovenbird (ShellUp), hawser muskox (Mend), knot raven (Curious), ropemaker python (Grip), bell triceratops (rare)
- [x] **the drowned apiary** (redesign 46): comb hamerkop (Curious), smoke chimney swift (Ink), propolis honey possum (Shy), drone hummingbird (Dazzle), swarm budgerigar (Alarm), queen honey buzzard (Venom: the hive's stings), hive mammoth (rare)
- [x] **the drowned canal lock** (redesign 47): windlass bilby (Shy), sluice dipper (Alarm), puddle flamingo (Mend), legger stick insect (Dazzle), tiller spider monkey (Curious), paddle shoebill (Grip), painted iguanodon (rare)
- [x] **the drowned pigeon loft** (redesign 48): grit hawfinch (Curious), down eider (Mend), ring-tailed lemur (Ink), cooing loon (Alarm), basket pika (Shy), peregrine pine marten (Grip), homing dodo (rare). The loft's features from round 1115 on (the basket, the hunt, the dodo) are not written yet; write them for these kinds.

Floors already mixed (fewer than 5 of the old classes), checked last for single look-alikes:

The plan for these (redesign 49, 9 Dec, from the look-alike audit re-run that day). The first floor a kind appears on
keeps it; a later floor's copy of it (same body, attacks and behaviour) is remade like a themed floor's creature, and
a real animal of a different species is kept but given ways and attacks of its own. Kept creatures get ways
(PitWays.cs) so that no two on a floor share them. The copies to remake, by the kind they copy:

- shrimp swarms (feelers/feelers): frost krill keeps; ghost shrimp (done, redesign 50), brimstone shrimp (done, redesign 55), brine shrimp (done, redesign 60) are remade.
- starfish: aurora starfish keeps; mirror starfish (done, redesign 57), pearl starfish (done, redesign 64), rust star (done, redesign 75), wishing star (done, redesign 89) are remade.
- sea spiders: giant sea spider keeps; choir sea spider (done, redesign 56: a choir tuatara), moon sea spider (done, redesign 68: a silver moonrat) are remade.
- small lit squid in shoals: firefly squid keeps; glimmer squid (done, redesign 53: a glimmer mayfly), glass squid (done, redesign 65: a glass springhare) are remade.
- cuttles: moon cuttlefish and flamboyant cuttlefish keep; cloak squid (done, redesign 59), prism cuttlefish (done, redesign 86) are remade.
- crabs (21, to come down to 10): coral-backed, snow, yeti and giant spider crab keep; cobble (done, redesign 51), cinder (done, redesign 54), brine (done, redesign 60), lattice (done, redesign 61),
  crater (done, redesign 68), pulse (done, redesign 71), marble (done, redesign 72), sexton (done, redesign 72), brass crab (done, redesign 75), pot hermit (done, redesign 78), bucket (done, redesign 79), prompt (done, redesign 81), tooth hermit (done, redesign 69), pruner (done, redesign 76), coin grubber (done, redesign 79) and
  turnkey crab (done, redesign 80) are remade.
- turtles: frostshell, leatherback and archelon keep; barnacle turtle (done, redesign 62), archivist turtle (done, redesign 73), stockpot and penny turtles (done, redesign 88) are remade.
- hunting sharks (jaws/tail): reef prowler, sixgill, megalodon, goblin shark keep; egg warden (done, redesign 76), penny shark (done, redesign 79), keel (done, redesign 77), menagerie tiger (done, redesign 82)
  shark are remade; the barnacle shark, a second giant diver-hunting shark after the megalodon, is remade (done, redesign 90).
- rays (12): velvet, frost, obsidian keep; gargoyle ray (done, redesign 51), wreck wraith (done, redesign 62), sky ray (done, redesign 70), brine skater (done, redesign 60), reflection (done, redesign 57) are remade; of the four rare great rays only the golden manta keeps, and the looking-glass, thunder and evening rays (done, redesign 86) and the curator ray (done, redesign 87) are remade.
- jellies (21): lantern jelly, man o' war, lion's mane, box, moon, comb, crystal, upside-down jelly and blue button
  keep; veil (done, redesign 59), sulphur bell (done, redesign 55), heart (done, redesign 71), candle (done, redesign 73), rain (done, redesign 70), steam (done, redesign 78), wish (done, redesign 79), tank (done, redesign 80), curtain (done, redesign 81), ghost-light (done, redesign 81) and cataract jelly (done, redesign 84) are remade.
- eels (coils): night moray, wolf eel, wreck conger, grave hagfish keep; helmet (done, redesign 75), shelf moray (done, redesign 73), ladle (done, redesign 78), rope (done, redesign 79), brood (done, redesign 76),
  vein (done, redesign 71), storm (done, redesign 70), stair (done, redesign 83), marrow, vent, starless eel are remade where they copy one of those.
- octopuses: mimic, lamplighter, glass, sulphur octopus and the kraken keep; plinth (done, redesign 72), porthole (done, redesign 75), wick octopus (done, redesign 83) and the
  escapologist (done, redesign 82) are remade; the krakenling stays (the kraken's young).
- whales: cloud whale (a mourning whale in white) is remade (done, redesign 70); the tusk whale, a second narwhal after the astronomer, is remade (done, redesign 90); the diva, a second long-flippered singing whale after the mourning whale, is remade (done, redesign 91). The bowhead (finless, ice-breaking, Shy), blue whale (the sieving giant, a rare visitor), sperm whale (the kraken hunter) and ghost whale (the see-through whale that fades) keep: each is a different whale doing a different thing.
- sea serpents (fangs/coils, hunting at night): rime serpent and the leviathan keep; magma wyrm (done, redesign 54), unbottom wyrm (done, redesign 58) are
  remade.
- sea reptiles: liopleurodon, tar crocodile, mosasaur keep; hall warden is remade (done, redesign 72); the pickled plesiosaur, a second plesiosaur after the aurora longneck, is remade (done, redesign 89).
- the rest, one each: bone sea scorpion (copies the ironclaw; done, redesign 67), page louse (the ember isopod; done, redesign 73), maw newt (done, redesign 69; the lava
  newt), clapper fish and corpuscle (the ocean sunfish; the corpuscle done, redesign 71, the clapper fish redesign 75), glass snail (done, redesign 74) and footlight snail (the conches; done, redesign 81), light-eater
  (the sea slugs; done, redesign 74), mosaic fish (done, redesign 72) and jewelfish (the shoaling fish; done, redesign 74).


- [x] the drowned garden (redesign 49, 9 Dec; all kept, the first of their kinds): coral-eye snapper (Alarm), weed sprite (Shy), velvet ray (Ink: a silt cloud), sleepy grouper (Grip), moon cuttlefish (Dazzle), firefly squid (Curious)
- [x] the blazing reef (redesign 49; all kept): coral-backed crab (ShellUp), mimic octopus (Ink), clown triggerfish (Spines), night moray (Grip), reef prowler (none: the hunt is its way), bobbit worm (Venom)
- [x] the kelp cathedral (redesign 49; all kept): kelp seal (Curious), helicoprion (Grip), garibaldi (Alarm), kelp dragon (Shy), wolf eel (Mend: pairs for life), horn shark (Spines)
- [x] the ice grotto (redesign 50, 9 Dec; all kept): frostshell turtle (ShellUp), tusk whale (Alarm), harp seal (Shy; attacks now teeth and fore-claws, unlike the kelp seal), frost krill (Dazzle), dunkleosteus (Grip), snow crab (Chill)
- [x] the glass forest (redesign 50): mirror gar (Curious), bellfish (Alarm), hollow cod (Shy), shard pike (Grip), ghost glass lizard (Shed; was the ghost shrimp, a copy of the frost krill), flashlightfish (Dazzle)
- [x] the sunken city (redesign 51, 9 Dec): cobble guineafowl (Alarm; was the cobble crab, a copy of the coral-backed crab), archelon (ShellUp), sergeant major (Curious), lamplighter octopus (Ink), gargoyle flying dragon (Dazzle: its throat flag; was the gargoyle ray), spanish dancer (Shy)
- [x] the whale fall (redesign 52, 9 Dec; all kept): mourning whale (Mend), sleeper shark (Chill), squat lobster (Shed; attacks now long claws and spines, unlike the crabs), grave hagfish (Ink: its slime), megalodon (Grip), rattail (Shy)
- [x] the brinicle field (redesign 52; all kept): frostshell turtle (ShellUp, from the ice grotto), frost ray (Shy), crocodile icefish (Chill), rime serpent (Venom), leopard seal (Grip), giant sea spider (Leech)
- [x] the twilight shelf (redesign 52; all kept): frost hake (Alarm), ghost sole (Ink: silt), hatchetfish (Shy), lamp-jaw (Grip), lumenfish (Dazzle), sixgill shark (none: the hunt is its way)
- [x] the jellyfish bloom (redesign 53, 9 Dec; all kept): lantern jelly (Zap), ocean sunfish (Curious), man o' war (Spines: touch it and it stings), lion's mane (Numb), box jelly (Venom), leatherback (Grip)
- [x] the amber trench (redesign 53; all kept): amber ammonite (ShellUp), anomalocaris (Grip), orthocone (Ink), ironclaw sea scorpion (Venom), ichthyosaur (Alarm), liopleurodon (none: the hunt)
- [x] the aurora shelf (redesign 53): aurora starfish (Shed), beluga (Curious), bowhead whale (Shy), aurora longneck (Grip), aurora orca (none: the pack hunt), glimmer mayfly (Dazzle; was the glimmer squid, a copy of the firefly squid; still gives the sea-sparkle thought)
- [x] the brine vents (redesign 54, 9 Dec; all kept): ash tetra (Alarm), boiling bream (Shy), pompeii worm (ShellUp), vent eel (Grip), ember goby (Scald), yeti crab (Mend)
- [x] the lava gardens (redesign 54): cinder bombardier beetle (Ink: its boiling spray; was the cinder crab), ember isopod (ShellUp), pumice puffer (Spines), lava newt (Grip), magma giant centipede (Scald; the hunter; was the magma wyrm, a copy of the rime serpent), obsidian ray (Shock)
- [x] the tar pits (redesign 55, 9 Dec; all kept): tar diving beetle (Ink), pitch conch (Shy), spike-toothed salmon (Alarm), tar crocodile (Grip), basilosaurus (none: the hunt), pitch lamprey (Leech)
- [x] the sulphur springs (redesign 55): brimstone alkali fly (Alarm; was the brimstone shrimp, a copy of the frost krill), sulphur slug (Spines), sulphur octopus (Shed), sulphur fire beetle (Dazzle; was the sulphur bell, a jelly), scaly-foot snail (ShellUp; attacks now iron scales and shell, unlike the pitch conch), eelpout (Shy)
- [x] the pressing dark (redesign 56, 9 Dec; all kept): inkwing (Ink), hush ray (Shy), fangtooth (Grip), needle angler (Numb), blind maw (Leech), dragonfish (none: the hunt)
- [x] the bone choir (redesign 56): chorister (Alarm), bone carp (Shy), bone-eating worm (Brood), marrow eel (Grip), choir tuatara (Chill; was the choir sea spider, a copy of the giant sea spider), chimaera (Spines)
- [x] the mirror floor (redesign 57, 9 Dec): twinfish (Mend), pale sole (Shy), lookdown (Dazzle), glassjaw (Grip), mirror urchin (ShellUp; was the mirror starfish, a copy of the aurora starfish; the second urchin, after the comet urchin, with short spines), reflection horned frog (none: the ambush is its way; was the reflection, a ray)
- [x] the unbottom (redesign 58, 9 Dec): crownfish (Curious), unbottom drifter (Shy), cookiecutter shark (Leech), starless eel (Grip), unbottom gorgonopsid (none: the hunt; was the unbottom wyrm, a copy of the rime serpent; still one of the awe creatures), vampire squid (Ink: glowing slime)
- [x] the glowing curtain (redesign 59, 9 Dec): veil gossamer worm (Dazzle; was the veil jelly), chain siphon (Zap), lanternfish (Alarm), cloak spectral bat (Grip; was the cloak squid, a cuttle; out of the sperm whale's squid diet), barreleye (Shy), stoplight loosejaw (none: the hunt)
- [x] the brine lake (redesign 60, 9 Dec): brine fire ant (Venom; was the brine shrimp, a copy of the frost krill), coelacanth (ShellUp), brine sanderling (Shy; was the brine crab), brine leech (Leech), goblin shark (Grip), brine basilisk (Ink: a slap of brine; was the brine skater, a ray)
- [x] the sponge cathedral (redesign 61, 9 Dec): lattice carrier shell (ShellUp; was the lattice crab, a copy of the coral-backed crab; a sea snail that glues glass sponge onto its shell), sea pig (Alarm), basket shrimp (Mend: the pair), glass octopus (Shy), deep angler (none: the hunt), glass rockfish (Spines)
- [x] the ship graveyard (redesign 62, 9 Dec): barnacle desmostylus (Spines: the barnacles cut; was the barnacle turtle, a copy of the turtles), goliath grouper (Curious), shipworm (Brood), wreck conger (Grip), wreck potoo (Shy; was the wreck wraith, a ray), ghost net (none: its tangle, PitStings, is its way)
- [x] the kraken's garden (redesign 63, 9 Dec; all kept, the first of their kinds): krakenling (Ink), sperm whale (Mend: the ring round a hurt one), flamboyant cuttlefish (Venom: poison flesh), kraken (Grip), colossal squid (none: the hunt), humboldt squid (Dazzle: the pack flashes)
- [x] the pearl beds (redesign 64, 9 Dec): pearl oystercatcher (Alarm; was the pearl starfish, a copy of the aurora starfish; out of the sea otter's diet, the cowrie in its place), sea otter (Curious), pearlfish (Shy), pearl nautilus (ShellUp), oarfish (Shed: the end of its ribbon), money cowrie (Brood)
- [x] the prism caves (redesign 65, 9 Dec): prism mantis shrimp (Shock: the punch), prism parrotfish (ShellUp: its slime cocoon), mandarinfish (Curious), comb jelly (Dazzle), glass springhare (Shy; was the glass squid, a copy of the firefly squid; out of the sperm whale's diet, the humboldt squid in its place), crystal jelly (Zap)
- [x] the fossil bed (redesign 66, 9 Dec; all kept, the first of their kinds): trilobite (ShellUp: rolls up), feather star (Shed: an arm), cladoselache (Curious), mosasaur (Grip), xiphactinus (none: the hunt), leedsichthys (Shy)
- [x] the leviathan's road (redesign 67, 9 Dec): bone giant petrel (Ink: spits stomach oil; was the bone sea scorpion, a copy of the ironclaw; still takes divers), pilotfish (Alarm), remora (Curious), leviathan (none: the hunt), giant spider crab (Shed: a leg), black swallower (Grip)
- [x] the hollow moon (redesign 68, 9 Dec): silver moonrat (Ink: a reek of onions; was the moon sea spider, a copy of the giant sea spider), dust bear (ShellUp: dries into a barrel), crater lugworm (Shed: the tail; was the crater crab), moon jelly (Numb), moonfish (Curious), earthshine fish (Dazzle; still glows and sparkles)
- [x] the black maw (redesign 69, 9 Dec): maw solifuge (Grip: the jaws saw; was the maw newt, a copy of the lava newt), tooth cleaner (Curious), tongue-biter (Leech), black gulper (none: the hunt), viperfish (Dazzle), tooth fangblenny (Venom; was the tooth hermit, a crab; still one in ten a viperfish hiding in the tooth)
- [x] the drowned sky (redesign 70, 9 Dec): sky flying snake (Shy; was the sky ray), featherfin (Alarm), cloud ankylosaurus (Spines: the tail club; was the cloud whale, a mourning whale in white), storm deinonychus (Grip: the sickle claw; was the storm eel; still hunts divers), rain pitohui (Numb; was the rain jelly; its poison feathers still sting, PitStings, and still shine, PitGlow), owlfish (none: the hunt)
- [x] the beating heart (redesign 71, 9 Dec): bloodworm (Ink: a red cloud), pulse flea (Alarm; was the pulse crab), corpuscle water penny (ShellUp: clamps flat; was the corpuscle, a copy of the ocean sunfish), bleeding-heart dove (Mend: its mate; was the heart jelly), vein Gila monster (Venom: holds and chews; was the vein eel; still goes for divers), white cell (none: the hunt, with the pack)
- [x] the drowned hall (redesign 72, 9 Dec): marble fairy tern (Shy; was the marble crab), mosaic quail (Alarm; was the mosaic fish, a shoaling fish; still cleans the mosaics, PitTricks and PitHistory), red-lipped batfish (Curious), hall entelodont (Grip; was the hall warden, a sea reptile; still hunts divers), plinth baboon (none: the ambush; was the plinth octopus; still the statue that moves, PitAmbush), sexton naked mole-rat (Mend; was the sexton crab; still tidies the hall, PitTidy)
- [x] the drowned library (redesign 73, 9 Dec): page cockroach (Alarm; was the page louse, a copy of the ember isopod), quillfish (Shy), archivist giant anteater (Grip: the hug; was the archivist turtle; an archivist orangutan since redesign 76, the anteater repeating the apothecary anteater), ink squid (Ink), shelf book scorpion (none: the ambush; was the shelf moray, a copy of the night moray; still comes out of the books, PitAmbush, and still hunts the page creatures, PitHunt), candle honeyguide (Curious; was the candle jelly)
- [x] the glass garden (redesign 74, 9 Dec): petal angel (Mend), glass kakapo (Curious: it walks up to divers; was the glass snail, a copy of the conches), jewel treehopper (Dazzle: the helmets flash as they jump; still glows, now green-gold; was the jewelfish, a copy of the shoaling fish), shard mantis (none; the hunter), light-eater aye-aye (Shy; still drinks the light, and its dish does; was the light-eater, a copy of the sea slugs), glass eel (Alarm)
- [x] the field of bells (redesign 75, 9 Dec): brass ostrich (Dazzle: the white plumes; still leaves steel, the brass it swallowed; was the brass crab, a copy of the crabs), rust okapi (Shy; was the rust star, a copy of the starfish), clapper oropendola (Alarm: the colony bursts out of the bells; was the clapper fish, a copy of the ocean sunfish), helmet giant water bug (Venom; still the night hunter; was the helmet eel, a copy of the coiling eels), bell ringer (Numb), porthole jumping spider (Curious; was the porthole octopus, a copy of the octopuses)
- [x] the egg orchard (redesign 76, 9 Dec): egg thief (Alarm), nursemaid shrimp (Mend), pruner crossbill (Curious; was the pruner crab, a copy of the crabs), hatchling (Shy; still grows into anything), brood oviraptor (Dazzle: it spreads its barred arms; still goes for whoever takes the eggs at night; was the brood eel, a copy of the coiling eels), egg warden bush dog (none; still the night hunter; was the egg warden, a copy of the hunting sharks), egg mother (none: her laying is her way). Also: the archivist, made a giant anteater in redesign 73, repeated the apothecary anteater, and is now an archivist orangutan (Grip).
- [x] the upside-down sea (redesign 77, 9 Dec): upside-down catfish (Alarm), blue dragon (Spines: the stolen stings; still stings, PitStings), blue button (Zap), upside-down jelly (Ink: a cloud of stinging slime), keel ogre-faced spider (none; still the night hunter; was the keel shark, a copy of the hunting sharks), moon-gazer (Curious; still shows divers the moon below), evening ray (the rare visitor; none)
- [x] the drowned kitchen (redesign 78, 9 Dec): pot vinegaroon (Ink: a mist of vinegar; was the pot hermit, a copy of the crabs), sugarfish (Alarm), ladle shoveler (Curious; was the ladle eel, a copy of the coiling eels), scullion (Shy), cleaver prawn (none; the hunter), steam luna moth (Dazzle: the eyespots; was the steam jelly, a copy of the jellies), stockpot turtle (Scald: the simmering pot; the rare visitor, still smelled and still full of meals)
- [x] the wishing floor (redesign 79, 9 Dec): coinfish (Dazzle), bucket sandgrouse (Mend: it carries water in its feathers to the hurt; was the bucket crab, a copy of the crabs), rope gordian worm (Grip; was the rope eel, a copy of the coiling eels), wish puffin (Alarm; was the wish jelly, a copy of the jellies), penny gharial (none; still rattles with coins and hunts at night, still has silver and a blank coin in it; was the penny shark, a copy of the hunting sharks), coin sengi (Shy; was the coin grubber, a copy of the crabs), penny turtle (ShellUp; the rare visitor)
- [x] the upturned aquarium (redesign 80, 9 Dec): gawper (Curious), glass-licker (ShellUp: an armoured catfish), docent (Mend), tank barn owl (Shy; was the tank jelly, a copy of the jellies), turnkey dimetrodon (none; still the night hunter the tanks do not stop, still gives up the key; was the turnkey crab, a copy of the crabs), snorer (Spines), curator ray (the rare visitor; none; still inspects and labels divers)
- [x] the drowned theatre (redesign 81, 9 Dec): usherfish (Mend), curtain golden pheasant (Alarm; still comes down at noon for the interval with the ice creams; was the curtain jelly, a copy of the jellies), prompt mockingbird (Curious; still prompts; was the prompt crab, a copy of the crabs), ghost-light fennec (none, so it stays by the stage; still shows the ghosts; was the ghost-light jelly, a copy of the jellies), understudy margay (none; still the night hunter that performs alone and can be applauded; was the understudy, a copy of the hunting sharks), footlight firefly (Dazzle; still leaves its lantern for a footlight at home; was the footlight snail, a copy of the conches), diva (the rare visitor; none)
- [x] the drowned menagerie (redesign 82, 9 Dec): keeper wrasse (Mend; no Shy, as divers follow it to the keys), peanut crab (ShellUp), sawdust flounder (Ink: a cloud of sawdust), escapologist spiny mouse (Shed: its skin tears away; still picks the cage locks at night; was the escapologist octopus, a copy of the octopuses), man-eater dhole (none; still the night hunter, fed at seven, cowed by old jumbo, and the man-eater in the cage; was the menagerie tiger shark, a copy of the hunting sharks), bars eel (Grip: the bar takes hold back), old jumbo (the rare visitor; none, so divers can pat him)
- [x] the drowned lighthouse (redesign 83, 9 Dec): lens jelly (Dazzle), foghorn cod (Alarm), stair wallcreeper (Curious: it waits on the next step; still leads divers down the stair, counting; was the stair eel, a copy of the coiling eels), wrecker angler (none; the night hunter), wick firehawk (Scald: the lit stick; still lights a stair in fog and leaves a wick-light, now the burning end of its stick; was the wick octopus, a copy of the octopuses), beam ray (Numb), lightkeeper (the rare visitor; none, so divers can keep beside it)
- [x] the drowned launderette (redesign 1, 9 Dec): odd-sock cucumber, suds salp, lint mouse, spin dolphin, ironing lobster, tumble sea snake, dryer bear
- [x] the open eye (redesign 84, 9 Dec): lash mite (Alarm), tearfish (Mend), floater (Shy: always off to one side), cataract slime mould (Leech: it spreads over what it touches; still clouds the eye at night; was the cataract jelly, a copy of the jellies), lid crab (ShellUp: its shell shuts over its face; still the night hunter), sandmonger (Ink: a puff of grit)
- [x] the brinicle field rare visitor (redesign 85, 9 Dec): the white water bear was a third giant tardigrade, after the coal tardigrade and the dust bear; it is now the brinicle rotifer, a dog-sized bdelloid rotifer with a ringed telescoping body, a forked toe and a double wheel-crown of beating hairs, that still thaws out of the brinicles now and then and inches away (no way: rare visitors get none). Found during art overhaul 9.
- [x] four rare visitors (redesign 86, 9 Dec): the prism cuttlefish (a copy of the moon and flamboyant cuttles) is the prism kingfisher, whose colourless feathers split the light; three of the four rare great rays, near-identical in body, stats and ways (each came rarely and glided over its floor), are remade: the looking-glass ray is the looking-glass arowana (mirror scales; divers still see themselves, PitThoughts), the thunder ray the thunder teratorn (the thunderbird; the rain pitohuis follow it) and the evening ray the evening gourami (it gulps air at the upside-down sea's floor and blows bubble nests; the bubbles still come down twice as thick, PitUnderside). The golden manta keeps. No ways: rare visitors get none. Found during art overhaul 12.
- [x] three more copies (redesign 87, 9 Dec): the prism mantis shrimp and the shard mantis were copies of the ratchet mantis (all three mantis shrimps, all punchers); the prism mantis shrimp is the prism electric catfish (Shock: its shock stuns; its shock sets the crystals flashing) and the shard mantis the shard lancetfish (none; still the glass garden's night hunter, glass fangs through suit glass). The curator ray, a fifth rare great ray, is the curator ibis (the bird of the god of writing; it still inspects and labels a diver and leaves the brass label, PitAquarium, with the letter and plaque rewritten). Found during art overhaul 13.
- [x] four rare visitors (redesign 88, 9 Dec): the stockpot turtle and the penny turtle were the same rare visitor twice over (a huge old turtle with something on its shell, lumbering through now and then), and turtles were already over-used; the snowball sunfish and the egg mother were two more sunfish after the mola. Now: the snowball manul (a frosted Pallas's cat; still frosts what it brushes), the egg mother cichlid (a house-sized mouthbrooder; she still lays, PitOrchard, and her young come out of her mouth; still gives mother's roe), the stockpot donkey (an old donkey with the stockpot strapped to its back; Scald, still smelled, PitKitchen, and still full of meals, PitKeepsakes) and the penny warthog (coin-caked; Spines: the tusks, was ShellUp; still has silver and blank coins in it). Found during art overhaul 14.
- [x] two rare visitors (redesign 89, 9 Dec): the wishing star was a second sea star (the aurora starfish keeps) and is the wishing tanuki (a coal-warm glowing raccoon dog; still leaves a shining track, still glows, PitGlow, and still grants a wish to whoever cuts it up or eats it, PitKeepsakes and PitFeast, with the messages rewritten); the pickled plesiosaur was a second plesiosaur (the aurora longneck keeps) and is the pickled great auk (still pickled in the brine lake, still blinking). No ways: rare visitors get none. Also the petal angel (glass garden), a copy of the sea angel (a tiny clear winged creature with a glowing heart), is the petal hoverfly (banded pink and gold; Mend, as before: the flowers heal it). Found during art overhaul 15.
- [x] a rare visitor and the tusk whale (redesign 90, 9 Dec): the barnacle shark was a second giant scarred shark that hunts divers (the megalodon keeps) and is the barnacle bison (a huge old bull bison, its hump crusted with barnacles, harpoon shafts in its back; it charges; still the ship graveyard's rare visitor, still hunts divers, PitCreatures, and still gives an old harpoon gun when butchered, PitKeepsakes). No way: rare visitors get none. Found during art overhaul 16. Also the tusk whale (ice grotto), a second mottled grey narwhal after the astronomer, is the frost muskrat (a stocky water rat whose family breathes at the air in the ice cracks; Alarm, as before: one hurt and the family is gone).
- [x] one rare visitor (redesign 91, 9 Dec): the diva was a second great pale whale with long white flippers that sings, like the mourning whale, and is the diva indri (the biggest lemur, black and white, who climbs onto the stage, holds out her arms and sings; still the drowned theatre's rare visitor, and still sings the duet with a diver who bows, PitStage, with the same thoughts). No way: rare visitors get none. Found during art overhaul 17.
