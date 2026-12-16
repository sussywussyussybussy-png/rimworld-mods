# The cesspit's leviathans

The Devil Whale, the Feeder and the Beachcomber are the sea's great bosses up top. The cesspit gets bosses of its own:
**leviathan-class creatures**, one to a layer, each far bigger and harder than anything else that lives there.
Each one comes for a reason the player can learn, read the signs of, and so choose to meet or avoid. They are
minibosses, not world bosses: a well-armed dive team can kill one, a careless one loses a diver.

They follow the same rules as the big bosses up top:

- **Every attack is told in advance.** A mark is drawn on the floor (a ring where something will burst up, a lane
  where something will charge, a closing circle) for one to three seconds before it lands. A diver who is watching
  can always step out of it.
- **It comes for a reason, and with an omen.** Nothing simply spawns. Each leviathan has a cause (light, noise,
  hunger, a season, something taken), a build-up the layer shows, an omen message at the turn, and then the arrival,
  out of sight, from the layer's edge.
- **It has a life of its own on the layer.** Before it is fought it does what it came to do: it hunts lights,
  grazes the vents, bores through wrecks. Some of them can be left alone.
- **It fights to the death (14 Dec).** Nothing is driven off and nothing vanishes. Once it has been hurt it does not
  leave the layer again; one walking off the layer that is hurt on the way turns back and fights. It leaves only by
  walking to the layer's edge, so it can always be caught. Damn near all of them put up a strong fight, with several
  attacks each and an AI of their own; only a very few would rather go, and even they fight once hurt.
- **It is worth it.** It leaves meat that only it has, a trophy that does something, and dishes that exist nowhere
  else, which are the best things the sushi bars can serve.

## The framework (PitLeviathans.cs)

- A `PitLeviathans` GameComponent keeps one saved record per leviathan: its state (asleep, building, omen, here, gone,
  driven off, slain), the build-up, when it last came, how often it was driven off, and the pawn while it is here.
- Each leviathan is an ordinary cesspit creature (an item `Fish_Pit_<Name>` that FishKinds turns into an animal), very
  large (body size 6 to 9). It carries the hediff **OS_PitLeviathanHide**: it takes a third of the damage, feels no
  pain and bleeds slowly, so it is not downed by a lucky shot. Its health is shown as a bar over it while it fights.
- A `PitLeviathanMarks` MapComponent draws the warnings: rings, discs and lanes that fill as the blow comes.
- **Three phases** (`PitLeviathanMap.Stand`): below half health it is **enraged** (faster moves, shorter warnings,
  one extra move); below a quarter it makes its **last stand** (`OS_PitLeviathanLastStand`: move speed x1.2, melee x1.35,
  incoming damage x0.85, and every gap between its moves 0.6 as long). At each turn it roars, a message, and throws out
  a shockwave round itself (a ring of 6.5, 8 at the last stand, warned 150 or 120 ticks: blunt 7-12 or 10-16, stun).
- **Health:** twelve times a man's (`LeviathanHealth`); the summoned, eighteen (`SummonedHealth`). Summoned leviathans
  are a minority: three of fifty-seven, the Cantor the strongest (`Cantor.Health`, 32).
- Only one leviathan on a layer at a time, only while a colonist is on that layer, and never during the first hour of
  a visit.
- **Its brood** (`PitLeviathanMap.Brood`): at each turn, enraged and at its last stand, it calls, and the two biggest
  kinds on its layer's roster come out of the water round it, manhunting: two (three at its last stand), one more for
  each diver past the second, six at most. Each has its own call (`BroodCall`): the Lantern Thief's light flickers,
  the Steeple Crab rings for a service, the Other looks into the floor and its creatures come up out of their
  reflections.
- **Signature attacks** (`PitLeviathan.Signature`, run by `PitLeviathanMap.Sign`): besides its own moves, each one
  has a big attack it throws every 900 ticks (650 enraged, 420 at its last stand), once it is here and has been hit or
  is enraged. All are telegraphed marks (discs, lanes, bands) that the divers can step out of:
  - Lantern Thief, **jaws in the dark**: bite discs under up to three divers (four at its last stand).
  - Grotto Bull, **avalanche**: 5-8 icicle discs round each diver near it, staggered, each one chilling.
  - Ironfoot, **eruption**: 8-10 burn lanes out from it every way; enraged, a second wave turned half a step.
  - Amber Sleeper, **the old sea**: a broad lane through the diver that knocks them down and sticks resin to their feet;
    three lanes fanned at its last stand.
  - Wreck-Borer, **scuttle**: 3-4 cut lanes crossing at the diver; enraged, a disc where they cross.
  - Lash Viper, **venom rain**: 9-16 globs in a spiral round the diver, each one adding toxic buildup.
  - Steeple Crab, **the bell tolls**: three or four widening bands of sound out from it, the gaps between them safe.
  - Old Jaw, **death roll**: a bite lane at the diver ending in a disc; flanking lanes at its last stand.
  - Listener, **echo sounder**: a disc under every diver it can hear at once; at its last stand a band round each too.
  - Zodiac Ray, **meteor shower**: 5-9 falling stars round each diver, one after another.
  - The Other, **the glass cage**: four lanes boxing the diver in, then the middle shatters; and its mirror across the seam.
- **The opening** (`PitLeviathanMap.Opening`, 14 Dec): 210 ticks after each signature attack it is **spent** for 300
  ticks (240 enraged, 180 at its last stand): `OS_PitLeviathanSpent` (incoming damage x1.5, move speed x0.5, melee
  x0.6), gold dust round it, "*SPENT: STRIKE NOW*", and it begins no move of its own until it gathers itself. The
  first time in a fight a message tells the divers what it means. The bullet-hell rule: dodge the pattern, then punish.
- **Its desperation** (`PitLeviathanMap.Desperation`, 14 Dec): when it turns to its last stand, after the roar's
  shockwave, it throws everything it has once. One pattern of its own fills the water round it, wave after wave, with
  only gaps to stand in. Then it is spent (the opening), and no signature or move of its own goes over the top. Waves
  start at 260 ticks, 75 apart; 9-15 damage and a 45-tick stun a hit. Four kinds:
  - **Spiral**, six lanes out from it, turning 15 degrees each wave: the Lantern Thief (*the lamp swings*, burn), the
    Lash Viper (*the lashes sweep*, cut), the Other (*the mirror turns*, cut).
  - **Ripples**, four bands out from it with gaps between, then three back in over the gaps: the Amber Sleeper (*the
    tide of resin*), the Steeple Crab (*the full peal*), the Listener (*the great ping*).
  - **Rain**, a checkerboard of discs round each of up to four divers, the squares changing each wave: the Grotto Bull
    (*the cave comes down*), the Old Jaw (*the bones fall*, bite), the Zodiac Ray (*the sky falls*, burn).
  - **Cross**, four lanes out from it, square on and then cornerwise, by turns: the Ironfoot (*every vent at once*,
    burn), the Wreck-Borer (*the hull splits*, cut).
- **Its volley** (`PitLeviathanMap.Volley`, 14 Dec): once enraged, between its signatures, it throws something
  smaller and aimed every 520 ticks (380 at its last stand), never while it is spent, about to be, or within 200 ticks
  of a signature. 7-12 damage, a 30-tick stun. No opening after it. Two kinds:
  - **Fan**: five lanes (seven at its last stand) spread 12 degrees apart at the nearest diver, and 55 ticks later a
    second fan turned half a step, its lanes in the gaps of the first. The Grotto Bull (*the horns sweep*), the
    Ironfoot (*the jets*), the Wreck-Borer (*the splinters fly*), the Lash Viper (*the lashes fan*), the Old Jaw (*the
    teeth scatter*), the Other (*the shards*).
  - **Trail**: a disc dropped where the diver stands every 45 ticks, five times (seven at its last stand), so whoever
    stands still is hit. The Lantern Thief (*the light follows you*), the Amber Sleeper (*the resin drips*), the
    Steeple Crab (*the bell follows you*), the Listener (*it has your sound*), the Zodiac Ray (*a star for every step*).
- **Its surge** (`PitLeviathanSurge.cs`, 14 Dec): it will not be shot at from across the layer. Once it is fighting,
  if every diver it can find (within 60) has kept 15 cells or more off it for 300 ticks (180 at its last stand), it
  marks a lane through the nearest diver and two cells past (warned 120 ticks; 96 enraged, 80 at its last stand),
  holds still, then drives down it a cell a tick: 10-16 blunt and a 60-tick stun to everyone in the lane. Not while
  it is spent or about to be, or in a move of its own; then not again for 900 ticks. Each has its own words (*it
  charges*, *it bores through*, *it steps through the glass*...).
- The Pit Log lists each leviathan once met: how it was met, driven off and slain.

## The roster

### 1. The Grotto Bull — the ice grotto (layer 1, winter)

A bull walrus the size of a boat, with tusks like ice spears and a hide crusted with frost. It keeps the grotto's
breathing holes.

- **Why it comes:** the breathing holes are its own. Fishing at them, or taking from the grotto's ice, rouses it.
  Each catch or take adds to the build-up. It comes in winter only.
- **Omen:** the ice groans; the breathing holes slop over; "something heavy is coming under the ice".
- **On the layer:** it hauls out by the holes and **warns first**: a bellow and a tusk-slam on the ice (a ring) that
  hurts nobody. If the divers back off past twelve cells it does not fight, and after an hour it goes. If they stay or
  strike, it charges. This is the leviathan that teaches the rules.
- **Moves:** *Tusk charge* (a lane), *Ice slam* (a ring that knocks down and chills), *Haul under* (it dives into a hole
  and bursts up under a diver at another, telegraphed by the water there).
- **Leaves:** walrus-ivory tusks (a trophy for the bar), blubber, meat.
- **Dishes:** *grotto bull tartare* (raw) and *ice-hole stew* (cooked, warming: no cold for a day).

### 2. The Ironfoot — the brine vents (layer 4)

A snail as big as a house, its foot plated with scales of iron sulphide, its shell black and smoking. It grazes the
bacterial mats on the vent chimneys.

- **Why it comes:** it keeps a round. Every few days (colony time) it comes to graze the vents, and a dive in that
  window meets it. Taking things from the vents near it (salvaging chimneys and crust) provokes it.
- **Omen:** the vents' flow falters; the water tastes of iron; a slow scraping comes through the floor.
- **On the layer:** it grazes from chimney to chimney, slowly, ignoring the divers. Its shell turns most blows:
  only the soft foot takes full damage, and the foot shows only when it **rears**.
- **Moves:** *Shell slam* (it rears, foot bare for two seconds, then drops: a ring that stuns), *Vent call* (it
  presses down and the floor bursts with scalding water under the divers, rings), *Scale shed* (a cone of iron
  scales flung out like shrapnel).
- **Leaves:** a heap of iron scales (steel, and a scale-plate armour material), its operculum (a trophy), meat.
- **Dishes:** *ironfoot escargot* (cooked, a lot of iron: blood loss heals faster) and *vent-smoked foot* (cooked).

### 3. The Lantern Thief — the pressing dark (layer 5)

A gulper the size of a whale, nearly all mouth, black on black, with one blue light on a long rod over its jaws. It
eats lights, and what carries them.

- **Why it comes:** light. Every diver's lit lamp and every light the colony builds on the layer adds glare. When the
  glare has built up far enough, it has seen it.
- **Omen:** far off in the dark, a blue light that is not yours; the creatures of the layer go quiet.
- **On the layer:** it stalks the brightest lamp, out at the edge of the light. If every lamp goes dark for an hour
  it loses them and goes.
- **Moves:** *Lure* (its light swings out and a diver who is not drafted may walk towards it), *Gulp* (a lane: it
  lunges and swallows the first diver in it whole; hurt it enough, or wait, and it spits them out, half digested),
  *Snuff* (a closing ring: every lamp in it goes out and the divers are dazzled).
- **Leaves:** its lure (a lamp that burns without fuel; at a sushi bar it draws diners after dark), meat.
- **Dishes:** *thief's lantern nigiri* (raw: the glowing throat, which still glows on the plate) and
  *black broth* (cooked: night vision for a night).

### 4. The Amber Sleeper — the amber trench (layer 3)

Something caught in a block of amber the size of a hill, a very long time ago. It is not dead.

- **Why it comes:** it is woken. Every amber stone cracked open on the trench (PitAmberWake) stirs it; the third crack
  in a visit wakes it.
- **Omen:** the amber hums; the shapes in the stones turn their heads.
- **On the layer:** it pulls itself out of the trench wall, half free, slow, still crusted in resin. Below half health it
  is wholly free and fast.
- **Moves:** *Resin spit* (a ring: those caught are set in amber, stuck until the others chip them out or it wears
  off), *Sticky floor* (lanes of fresh resin that slow), *Old breath* (a cone of air from before the seas: dizzy).
- **Leaves:** living amber (a trophy that ages a room's mood well), meat from before the seas.
- **Dishes:** *amber-cured sashimi* (raw, cured for a hundred million years) and *first-sea soup* (cooked).

### 5. The Wreck-Borer — the ship graveyard (layer 6)

A shipworm grown long enough to bore through a ship's keel end to end, with two shell-blades on its head like a
plough.

- **Why it comes:** noise. Every wreck piece taken apart on the layer is heard. When enough has been heard, it comes to
  see what is eating its wrecks.
- **Omen:** the wrecks creak and settle; sawdust drifts up out of the silt.
- **On the layer:** it travels under the silt (a moving mound), surfaces in wrecks and eats through them (they come
  apart, and what was in them spills out). It can only be hurt while it is up.
- **Moves:** *Burst* (a ring under a diver), *Bore* (a lane: it ploughs through, throwing wreck and silt aside),
  *Tube* (it leaves a wall of chalky tube behind it that crumbles in an hour).
- **Leaves:** its two shell-blades (a trophy, or a pair of heavy blades), what it had swallowed (steel, components,
  silver), meat.
- **Dishes:** *borer sashimi* (raw, long white ribbons) and *keel-smoked borer* (cooked over old ship's timber).
- **Built (13 Dec, cloud):** `WreckBorer` in `PitLeviathans.cs`. Every piece taken apart on the ship graveyard is heard
  (`WreckBorer.Heard` from `CompPitSalvage`, 1 each; omen at 6, at 4 once driven off; it forgets 0.004 every 250
  ticks). Omen: creaking and sawdust on the layer's pieces, then it comes an hour later, provoked. Under the silt it has
  `OS_PitBorerUnder` (takes a tenth of the harm, moves quicker) and throws up silt as it goes; it surfaces when it
  strikes and stays up 1100 ticks. Burst: a 2.2 ring under a diver, then it is there (blunt, stun). Bore: a lane 14
  long, then it is at the far end (cut, stun), every piece in the lane that can be taken apart comes apart and spills
  its salvage, and chalk tube (`OS_PitBorerTube`, impassable, `Building_BorerTube`) lines both sides of the lane and
  crumbles after 2500 ticks. It leaves if no diver is within 24 for 3000 ticks. Slain: its
  shell-blades (`OS_PitBorerBlades`, a trophy), 40-80 steel, 3-6 components and 60-160 silver spilled where it died.
  Art `tools/cesspit-art/art_wreckborer.py`. Dishes (13 Dec): borer sashimi gives `OS_PitBorerGrind` (mining
  ×1.3 for a day); keel-smoked borer (two logs besides the meat; counter or stove) gives `OS_PitShipwrightHands`
  (construction ×1.25 for a day); the shell-blades in a bar's reach make every tip ×1.15 (`PitLeviathanDishes.cs`).

### 6. The Lash Viper — the open eye (layer 9, the Eye stratum)

The first leviathan below the unbottom. An eyelash viper grown as long as a river barge, yellow as the eye's iris,
freckled black, with crests of stiff scales over its eyes like lashes and heat pits that feel a diver through any
suit. It lives coiled among the open eye's lash fans and cannot be told from them until it moves.

- **Why it comes:** its lashes are disturbed. Every lash cut down on the open eye counts 1, every stye lanced 1.5,
  anything else of the eye taken apart 0.5 (`LashViper.Disturbed` from `CompPitSalvage`). It forgets 0.004 every 250
  ticks. Omen at 6 (4 once driven off).
- **Omen:** the lashes twitch one fan after another all along the lids, and something yellow shows among them. It
  comes an hour later, out of a lash fan away from the divers.
- **On the layer:** while it is within 2.2 of a lash and not striking it is hidden among them (`OS_PitViperHidden`,
  takes three tenths of the harm). Out on the open white of the eye it is bare: the fight is about drawing it out.
- **Moves:** *Strike* (a narrow lane 9 long, warned 110: stab 14-20 and toxic buildup +0.12, and it ends at the far
  end), *Coil* (when two divers or more are within 3: a ring round itself, 2.6, warned 150: blunt 8-12, stun 220),
  *The Blink* (when its diver stands on the eye's own floor, now and then: the eye blinks, a band 36 long and 2.4 either
  side through that diver, warned 260; everyone under it is knocked flat, blunt 5-9 and stun 240, and the viper too if
  it is caught, blunt 30). Moves every 820 ticks or so (480 enraged), warnings three fifths as long enraged.
- **Leaves:** its head (`OS_PitViperHead`, a trophy), its venom (`OS_PitViperVenom`, 2-4 vials), and the eye's tears
  (sea salt 20-40). It leaves if no diver is within 24 for 3000 ticks.
- **Dishes (13 Dec):** *lash viper sashimi* (raw: the pale gold flesh cut thin and laid in a coil, a bead of its venom
  touched to every slice) gives `OS_PitViperQuick` for a day (melee hit +4, dodge +8); *lash viper hotpot* (one vial of
  its venom cooked down with the meat until only the numbness is left; counter or stove) gives `OS_PitVenomNumb` for a
  day (pain ×0.5). Its head in a bar's reach: the seated diners stare at it longer than they mean to, and wait ×1.25
  as long (`PitLeviathanDishes.ViperStare`, in `PatienceAt`). Art `tools/cesspit-art/art_viperdishes.py`.
- **Built (13 Dec, cloud):** `LashViper` in `PitLashViper.cs`. Art `tools/cesspit-art/art_lashviper.py`.

### 7. The Steeple Crab — the sunken city (layer 2)

A hermit crab as big as a house that carries the drowned town's church steeple on its back as its shell: the whole
tower, slates, weathercock and a clock stopped at a quarter to something, with the bell still in the belfry, ringing
when it walks. A claw as long as a cart, banded red and cream; legs like the town's lamp posts.

- **Why it comes:** the city is being taken apart. Every piece of the sunken city taken apart is a shell it might have
  moved into (+1, `SteepleCrab.Taken` from `CompPitSalvage`). It forgets 0.004 every 250 ticks. Omen at 7 (5 once
  driven off).
- **Omen:** the bell rings once by itself somewhere out in the streets, and every doorway in the city creaks. It comes
  an hour later, out of the streets away from the divers.
- **The shell:** when it has lost 15% of its health since it last came out, it pulls itself up into the steeple
  (`OS_PitSteepleWithdrawn`, takes 15% of the harm) for 600 ticks, and the first thing it does when it comes out is
  toll the bell. Burst it down or wait it out.
- **Moves:** *Claw* (a lane 5 long, warned 120: cut 16-24, stun 40, and it steps to the end of it), *Toll* (a ring of
  5 round itself, warned 180, when a diver is within 5 or when it comes out of the steeple: blunt 3-6 and a long stun
  of 200, deafened), *Settle* (a disc of 2.4 on a diver 6 to 14 cells off, warned 200: it heaves the steeple up and
  comes down there, blunt 14-22, stun 120, and stays where it lands). Moves every 860 ticks or so (500 enraged),
  warnings three fifths as long enraged.
- **Leaves:** the bell out of its belfry (`OS_PitSteepleBell`, a trophy), the steeple's dressed stone (sandstone blocks
  40-80) and the church plate still in the tower (gold 10-30). It leaves if no diver is within 24 for 3000 ticks and it
  has not been hurt.
- **Dishes (13 Dec):** *steeple crab nigiri* (raw: its leg meat tied to rice with seaweed, in a row on a slate off its
  spire, a line of roe beside) gives `OS_PitHouseOnBack` for a day (carrying capacity +40); *bell-copper claw* (a
  length of the great claw boiled with two sea salt and cracked at the table; counter or stove) gives `OS_PitBellVoice`
  for a day (social impact +0.3, negotiation +0.15). Its bell in a bar's reach is rung for every dish of any leviathan
  served there: +0.3 stars and the bar's name +0.25 each time, and the review says so (in `PitLeviathanDishes.Review`).
  Art `tools/cesspit-art/art_steepledishes.py`.
- **Built (13 Dec, cloud):** `SteepleCrab` in `PitSteepleCrab.cs`. Art `tools/cesspit-art/art_steeplecrab.py`.

### 8. The Old Jaw — the fossil bed (layer 7)

A placoderm as long as a boat, from the seas before the seas, of the kind pressed into half the slabs of the fossil
bed. The front third of it is a helmet of bone plates, dark bronze and grey, riveted together at the seams, with a
small pale eye in a ring of bone. It has no teeth, but two blades of bone for jaws that close like shears.

- **Why it comes:** blood. Every creature that dies on the fossil bed is blood in the water: +1, or +2 for one of body
  size 1 or more. It smells fresh bodies (`OldJaw.Smell`, in its build-up) and forgets 0.003 every 250 ticks. The
  omen comes at 8 (6 once driven off).
- **Omen:** a slab out on the bed splits from end to end with a crack like a gunshot, and the shape pressed into it is
  gone. It comes an hour later, from the dark at the layer's edge.
- **The helmet:** blows from in front (within 60 degrees of its facing) do a quarter of the harm (`OldJaw.Armour`,
  from `FishPawn.PreApplyDamage`). Blows from the side or behind land on soft hide. So flank it.
- **Moves:**
  - *Shear:* a diver close in front of it (within 4) gets a lane 3.5 long, warned only 80 ticks: cut 20-30, stun 30.
  - *Lunge:* a diver 5 to 12 cells off gets a lane to just past them, warned 160: blunt 10-16, stun 60. It ends at
    the far end and hangs winded for 240 ticks with its flank open, and side and back blows do half as much again.
  - *Thrash:* a diver close beside or behind it (within 4, outside its front arc) gets a ring of 4 round it, warned
    140: blunt 6-10, stun 80. It then turns to face them.
  - It moves every 700 ticks or so (420 enraged), with warnings three fifths as long when enraged.
- **Leaves:** its helmet (`OS_PitOldJawHelm`, a trophy) and the gizzard stones it ground its food with, polished green
  (jade 10-20). It leaves if no diver is within 24 for 3000 ticks.
- **Built (13 Dec, cloud):** `OldJaw` in `PitOldJaw.cs`. Art: `tools/cesspit-art/art_oldjaw.py`.
- **Dishes (13 Dec):**
  - *Old jaw usuzukuri* (raw): its flesh cut paper-thin and laid in an ammonite's coil on a slab of
    the fossil bed. It gives `OS_PitDeepTime` for a day (learning +0.25).
  - *Plate-roasted Old Jaw* (a piece of the flank roasted in a plate of its own helmet with one sea salt; counter or
    stove). It gives `OS_PitBoneHide` for a day (sharp and blunt armour +0.12).
  - Both count as its own in `PitLeviathanDishes`. Art: `tools/cesspit-art/art_oldjawdishes.py`.
- **Its helmet at a bar (13 Dec):** people stand in front of it and go quiet. Every diner thinks 0.2 stars better of
  the place, and a critic or a reviewer from the papers, who came to find fault, cannot give less than three stars
  (`PitLeviathanDishes.Helm`, after the other trophies in the review chain).

### 9. The Listener — the hollow moon (layer 8)

A blind wyrm as long as a barge, moon-pale and soft as a caecilian, ringed like an earthworm and pitted down its length
like the craters it lives under. It has no eyes: on its blunt head, above a round mouth ringed with small teeth, stand
two great fans of ears, thin as sails and veined pink, that it holds up and turns. The hollow moon is the quietest
place in the pit, and the Listener has been listening to that quiet for a very long time. Layer 8 had no leviathan
before it. The leviathan's road was not given one, because it already has its own great passing creature.

- **Why it comes:** noise. Every 250 ticks each colonist on the hollow moon adds what they are doing (`Listener.Noise`):
  firing a gun 0.6, fighting hand to hand 0.4, mining 0.5, building, taking down or smoothing 0.3, running 0.1. The
  noise fades by 0.02 every 250 ticks. At 4 short of the mark the dust at the loudest diver's feet shivers (a mote).
  The omen comes at 12 (9 once driven off).
- **Omen:** a ring of dust lifts off the floor somewhere 10-18 cells from the loudest diver and settles again, the way
  it does when something under the dust turns its head. It comes an hour later, out of the dust at the layer's edge.
- **It hunts by sound:** it is not manhunting. It goes for whichever diver it last heard (a noise within 360 ticks,
  within 45 cells). A diver who stands still or walks is nothing to it. If nobody makes a sound it holds still and
  listens, and after 2000 quiet ticks it sinks back into the dust and is gone. A party can wait it out, or fight it.
- **Its ears:** a shot from more than 10 cells off has one chance in three of missing it altogether ("it heard that
  one coming"; `Listener.Armour`, from `FishPawn.PreApplyDamage`), except while it is dazed.
- **Moves:**
  - *Burrow:* the diver it hears is 6 to 22 cells off. It pours itself into the dust, and a disc of 2.5 under that
    diver trembles, warned 200. Walk out of it: running is a noise. It bursts up there (blunt 12-18, stun 90) and is
    then dazed for 220 ticks with dust in its ears. Blows do half as much again, and it cannot hear shots coming.
  - *Bite:* the diver it hears is within 3.5: a short lane, warned 70: cut 16-24, stun 30.
  - *Boom:* three or more divers within 7 of it, or it is enraged and the diver it hears is within 7: a ring of 7,
    warned 130. It opens its throat and the water itself thumps: blunt 2-4, stun 150.
  - It moves every 650 ticks or so (400 enraged), with warnings three fifths as long when enraged.
- **Leaves:** one of its ears (`OS_PitListenerEar`, a trophy stretched on driftwood like a sail) and the beads of
  silver in its gizzard (silver 40-80).
- **Built (13 Dec, cloud):** `Listener` in `PitListener.cs`. Art: `tools/cesspit-art/art_listener.py`.
- **Dishes (13 Dec):**
  - *Listener ika-somen* (raw): its white flesh cut into threads as fine as noodles, piled in a grey stoneware bowl
    shaped like a crater, a raw yolk in the middle for the moon. It gives `OS_PitHushed` for a day: a Listener cannot
    hear the eater make a sound (`Listener.Noise` returns nothing for them), and their aim is steadier (+0.03). So a
    diver who has eaten it can mine or shoot on the hollow moon without the noise building, and without being heard
    once it is up.
  - *Ear crisp* (a fan of its ear fried into a crackling pink crisp with one sea salt; counter or stove). It gives
    `OS_PitGoodListener` for a day: social impact +0.15, trade prices +0.06.
  - Both count as its own in `PitLeviathanDishes`. Art: `tools/cesspit-art/art_listenerdishes.py`.
- **Its ear at a bar (13 Dec):** the room goes quieter round it. While the musician plays, the ear carries every note to
  every seat: the music's patience is half as much again (`PitLeviathanDishes.EarMusicPct`, in `MusicPct`). While
  nobody plays, the room is so still that the diners put their own ears to it and hear the hollow moon: +0.3 stars
  (`PitLeviathanDishes.Ear`). So it is worth having whether or not the bar keeps a musician.

### 10. The Hoardmother — the kraken's garden

- **What she is:** the arms that curl up out of the kraken's garden, that seem to belong to nothing, are hers. A
  she-kraken older than the colony's world, pale as a drowned candle with a flush of rose along her arms, her mantle
  the size of a house, gold eyes barred black under heavy hoods, strings of her own eggs hung in the webbing between her
  arms. The garden is hers: the hoard laid out round the holes (KrakenHoard), the eggs on the stones (EggFestoons), the
  krakenlings among the arms.
- **Why she comes:** her garden is robbed. Every piece of her hoard taken apart there counts 2, every string of her eggs
  1.5, every kraken or krakenling that dies there 1. She forgets slowly. At 7 (5 once she has been driven off) the omen.
- **Omen:** every arm in the garden curls at once, the same way, towards the same hole; the krakenlings go down into
  the holes and do not come out.
- **On the layer, the garden fights for her:** while she is here the arms in the floor lash at any diver who comes near
  them: every 600 ticks (380 enraged) a disc round each arm within reach of a diver, three at once (five enraged),
  warned 110: blunt 5-9, a stun of 45. Take the arms down and they cannot.
- **Moves:** *Grasp* (a disc under a diver 6-18 off, warned 130: an arm comes up and takes them, blunt 6-10, a stun of
  90, and she pulls them in to her side), *Beak* (a short lane at a diver within 3.5, warned 70: bite 20-30), *Ink*
  (once she has lost 12% of her health since her last ink: a ring of 6.5 round her, warned 90: everyone in it is
  inked, `OS_PitInked`, sight -60% for 15-18 seconds, and she slips away 8 cells inside the cloud).
- **Signature, the garden closes:** lanes from up to six of the floor's arms near the diver (eight at her last stand)
  through where they stand; with fewer than three arms near, a fan of five lanes from her own.
- **Volley:** a trail, *her arms follow you*. **Desperation:** a spiral, *all her arms sweep*. **Surge:** *she hauls
  herself across the floor*. **Brood:** she spreads her arms over the holes and her children come up.
- **Leaves:** her beak (`OS_PitHoardmotherBeak`, a trophy, and the trophy of her trophy night), and the best of her
  hoard pressed into the folds of her arms (silver 120-220, gold 8-16, sea pearls 2-4).
- **Dishes (14 Dec):** *the pearl flower* (raw: eight scored petals of her flesh round a sea pearl on black lacquer, a
  dot of her ink in a saucer) and *garden takoyaki* (cooked, also on a stove, with one of sea salt). Before her fight:
  the pearl flower makes its eater ink-slick for a day (`OS_PitInkSlick`: her grasp slides off them, her ink cannot
  blind them, move speed +0.1); the takoyaki gives many hands (`OS_PitManyHands`: work speed +0.15).
- **Built (14 Dec, cloud):** `Hoardmother` in `PitHoardmother.cs`. Art `tools/cesspit-art/art_hoardmother.py`.

### 11. The Stormwing — the drowned sky

- **What it is:** what the weathervanes in the drowned sky's banks all point at. A ray as wide as a cloudbank, its wings
  swept back to points; slate grey above, mottled like a storm seen from above, the white of a thunderhead heaped along
  their leading edges; its belly lit from inside by the storm it carries, the forks of lightning showing through the
  skin of its back; a long whip tail ending in a ridged barb with a blue spark at the point. The ball lightning in the
  thunderheads is its, shed as it passes over; the rain is where it has been.
- **Why it comes:** a natural leviathan, not summoned. The storm gathers by itself while divers are on the layer (0.006
  a check, about 1.4 a day), faster when they meddle: every ball lightning taken 2.5, every weathervane taken down 1.
  It never forgets. At 8 (6 once it has been driven off) the omen.
- **Omen:** every weathervane on the layer swings round at once to point at the same bank, and the hair stands up on
  every diver's arms.
- **On the layer, the sky answers it:** ball lightning near a diver discharges: every 560 ticks (360 enraged) a disc
  round each ball within 6 of a diver, three at once (five enraged), warned 120: burn 6-10, a stun of 30. Take the ball
  lightning down and it cannot.
- **Moves:** *Stoop* (a diver 8-30 off: a long lane from it through them and 6 on, up to 26, warned 150: it comes down
  along it, blunt 14-22, a stun of 60, and ends where the lane ends), *Strike* (a disc under each of up to three divers
  within 30, warned 110 and 20 more for each after the first: burn 10-16, a stun of 60; one move in three when it could
  stoop), *Gust* (a diver within 7: a fan of five short lanes from it, warned 90: blunt 4-8, a stun of 30, and whoever is
  caught is thrown 5 cells back).
- **Signature, the anvil:** a ring of eight strikes round the diver (ten at the last stand), each 14 ticks after the
  last, and from the second phase one more in the middle after them.
- **Volley:** a trail, *the lightning walks after you*. **Desperation:** rain, *the whole storm breaks*. **Surge:** *it
  comes down out of the banks*. **Brood:** it turns over with its belly alight, and the sky's creatures come down.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its barb (`OS_PitStormwingBarb`, a trophy that glows a little, and the trophy of its trophy night), and what
  the storms took up and it swallowed (silver 60-140, components 3-6, plasteel 10-25). The ball lightning on the layer
  dims when it dies.
- **Dishes (14 Dec):** *storm usuzukuri* (raw: its flesh cut so thin the slate shows through, fanned round in a ring
  like a cloudbank, spring onion and citrus in the middle, sansho over it) and *storm ei-hire* (cooked, also on a stove,
  with one of sea salt: its wing dried in the wind and grilled till it curls, in strips on a board). Before its fight:
  the usuzukuri grounds its eater for a day (`OS_PitGrounded`: heat armour +0.4, against its lightning and the ball
  lightning's); the ei-hire makes them windborne (`OS_PitWindborne`: move speed +0.15, and its gust cannot throw them).
- **Built (14 Dec, cloud):** `Stormwing` in `PitStormwing.cs`. Art `tools/cesspit-art/art_stormwing.py`.

### 12. The Cantor — the bone choir (overhauled 16 Dec)

- **What it is:** what the bone choir hums for, and the strongest leviathan in the pit. The hum, that never stops, is
  something under the floor singing in its sleep. Its head is a skull like a horse's the size of a boat, the grey hide
  on it torn away from the snout so the bone and a long uneven overbite of teeth show, wide sockets empty but for a cold
  violet light, and a crown of short hollow bone pipes round the back of the skull. Behind the head it goes on and on,
  longer than the choir (eighteen segments, about 38 cells): translucent grey hide with the ribs showing through, the
  spine, a pair of hollow bone pipes standing up out of every segment with the same light down in them, torn fins of
  membrane on bone rays, a ragged fan of bone at the tail. The bone organ at the head of the choir was built by people
  who heard it, to call it.
- **Built like the Feeder (16 Dec, the user: "huge and more akin to the feeder in terms of its pawn structure"):** the
  head is the framework's pawn (its health, its phases, its corpse and dishes; drawn from above, ten cells across).
  `CantorBody` (`PitCantorBody.cs`) draws the body behind it every frame along the way the head has gone; it rises out
  of the floor in a coil round the head and swims out of it. Every other segment an invisible `CantorPart` pawn
  (`OS_PitCantorPart`) is somewhere to hit it; it passes every blow to the head, so the whole length is one health
  pool. Its own blows never touch its parts.
- **Health:** 32 times a man's (`Cantor.Health`, over the summoned 18): the most of any.
- **Why it comes: it is summoned** (16 Dec, the user: "summonable by playing the bone organ ... right click with a
  pawn"). A colonist right-clicks the bone organ (`CompPitBoneOrgan`) and plays it for 600 ticks
  (`JobDriver_PitPlayBoneOrgan`): the one note the choir hums. **Only at night, when the candles on the stalls are lit**
  (`CantorBody.CandlesLit`: the lit stalls PitNightShift puts out at night). Only while it sleeps; never again once it
  is dead. Five loose pages of the choirmaster's music (`OS_PitFeature_ChoirPages`, `PitLoreNotes`) lie in the aisles
  and give it away a page at a time; the organ's one worn tooth hints at it.
- **The ghosts (the user: "ghosts appear on the chairs and they look at the pawn ... throughout the fight until the
  leviathan is gone and dead"):** when the note is played, a ghost of the choir (`OS_PitChoirGhost`) appears on every
  stall, hooded, thin as smoke, and every one turns to look at whoever played, and goes on turning to them as they move,
  for as long as the Cantor is called or here (if the player is down or gone, at whoever is nearest it). When it is
  dead or gone, they are gone.
- **Omen:** the hum takes the note up, louder, and stops. The choir is silent, every humming shell with it. 600 ticks
  later it rises through the floor.
- **On the layer, the choir answers it:** the humming shells near a diver ring with its voice: every 600 ticks (380
  enraged) a ring round each shell within 7 of a diver (1.2 to 3.4 out), three at once (five enraged), warned 120: blunt
  5-9, a stun of 30. Right at the shell is safe; a step out is not.
- **Moves:** *the note* (a diver 5-28 off: a ring round it exactly as far out as they are, 1.3 either side, warned 140:
  blunt 10-16, a stun of 60; step in or out), *the chord* (a diver 8 or more off: three long lanes from it, at them and
  16 degrees either side, 24 long, warned 130 and 145: blunt 12-18, a stun of 45; one move in three when it could sing
  the note), *the intake* (a diver within 7: it draws breath, and 40 ticks on every diver within 10 is drawn up to 3
  cells toward it; then its mouth closes on the floor round it, a disc of 3.6 warned 110: bite 14-22, a stun of 60).
- **New moves (16 Dec, "it should have more attacks"):** *the requiem* (the ghosts within 20 of a diver, eight, eleven
  enraged, each sing a lane through the diver and 7 beyond, 0.8 either side, staggered 14 ticks, warned 160: blunt 9-15,
  a stun of 40, a chill), *the coil* (a diver within 4 of its body: a disc of 2.6 on every other segment, warned 150:
  blunt 12-20, a stun of 60), *bone rain* (14 discs of bone splinters, 20 enraged, on and within 7 of a diver, 1.4 wide,
  staggered 7 ticks, warned 130: stab 8-14), *the toll* (enraged only: four lanes out of it 24 long, and twice more
  turned 30 degrees, 45 ticks apart: blunt 12-18, a stun of 60). A move every 520 ticks or so (320 enraged).
- **Signature, the anthem:** rings going out from it one after another, 4 to 13.6 out, each 28 ticks after the last,
  four of them (six at the last stand): blunt 9-15, a stun of 45. From the second phase the requiem with it (fourteen
  ghosts); at the last stand the coil as well.
- **Volley:** a trail, *the note follows you*. **Desperation:** ripples, *the last hymn*. **Surge:** *it rises through
  the floor*. **Brood:** it sings one low note, and the choir's creatures come up out of the bone sand to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** one of its pipes (`OS_PitCantorPipe`, a trophy that hums, and the trophy of its trophy night), and what lay
  under the choir in its belly (silver 60-130, gold 8-20, jade 10-25). Every humming shell gives one last note when it
  dies, and the choir does not hum again.
- **Dishes (14 Dec):** *choir usuzukuri* (raw: its white throat cut nearly clear and laid in two rows like the stalls, an
  aisle of grated daikon, shiso at the head, ponzu) and *choir broth* (cooked, also on a stove, with one of sea salt: its
  hollow bones boiled a day till the broth goes white, noodles, a slice of its throat). Before its fight: the usuzukuri
  steadies its eater for a day (`OS_PitSteadied`: blunt armour +0.35, against its notes and the shells'); the broth puts
  them in tune with it (`OS_PitInTune`: its intake cannot draw them, and social impact +0.15).
- **Built (14 Dec, cloud):** `Cantor` in `PitCantor.cs`. Art `tools/cesspit-art/art_cantor.py`,
  `tools/cesspit-art/art_cantordishes.py`. **Overhauled (16 Dec):** `PitCantorBody.cs`; art
  `tools/cesspit-art/art_cantor_overhaul.py` (head, body, tail, icon, ghosts, pages).

### 13. The Lightcatcher — the glass forest

- **What it is:** why the light in the glass forest comes down in pieces. A ray of living glass as wide as a clearing and
  as clear as water, its body angular and faceted like cut crystal, a row of little crystal spires down its back and a
  long glass tail with a crystal barb, lying among the spires so still that divers have walked over the edge of it for
  years. The light bends through it into every colour there is.
- **Why it comes:** a natural leviathan, not summoned. The light gathers in it by itself while divers are on the layer
  (0.004 a check, about a point a day), faster when they break its forest: every piece of glass taken off the floor there
  (glass litter, spire shoots, a stump, stream glass) 1, the old pane rack 2. It never forgets. At 8 (6 once it has been
  driven off) the omen.
- **Omen:** the light stops coming down in pieces. Every shaft of it bends the same way, toward one place among the
  spires, and the spires round the divers go dark.
- **On the layer, the forest answers it:** the glass spires near a diver catch its light and throw it: every 640 ticks
  (400 enraged), for up to two divers (four enraged) with a spire within 6, a beam from that spire through the diver, 12
  long, warned 120: burn 6-10, a stun of 20. A diver who has eaten its glass sashimi is never thrown at.
- **Moves:** *the beam* (a diver 4-30 off: a narrow beam from it through them, 32 long, warned 110: burn 12-18, a stun
  of 30; and where they stood the light splits, two beams out from that spot 55 degrees either side, 12 long, 45 ticks
  later: burn 10-14; step off the line, then off the spot), *the spectrum* (a diver 8 or more off: seven beams fanned
  12 degrees apart, one of every colour, 22 long, warned 130 from the middle out: burn 8-12; one move in three when it
  could beam), *the shatter* (a diver within 6: a disc of 4.2 round it warned 100: cut 14-22, a stun of 60; then the
  shards fly out in a ring from 4.2 to 7.5, 40 ticks later: cut 8-12).
- **Signature, the crown of light:** beams out from it all round, 24 long (eight, twelve at the last stand), and a
  second crown turned half a step 60 ticks later: burn 9-15, a stun of 40.
- **Volley:** a fan, *the light splits*. **Desperation:** a spiral, *the prism turns*. **Surge:** *it lifts off the
  floor in a flash*. **Brood:** it flashes every colour at once, and the forest's creatures come out from among the
  spires to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** the lens of its eye (`OS_PitLightcatcherLens`, a trophy that glows and throws colours, and the trophy of
  its trophy night), and what the forest's light had caught on, gathered up in it (glass 40-80, silver 50-110, gold
  6-16). The light in the forest comes down whole when it dies.
- **Dishes (14 Dec):** *glass sashimi* (raw: its clear flesh cut in faceted cubes like cut crystal on shaved ice, yuzu,
  sea salt) and *smoked-glass yaki* (cooked, also on a stove, with one of sea salt: slabs grilled over charcoal till they
  go dark and smoky like a smoked lens, grated daikon, soy). Before its fight: the sashimi makes its eater clear-eyed for
  a day (`OS_PitClearEyed`: sight +0.15, and the spires do not throw its light at them); the yaki smokes them like a
  lens (`OS_PitSmokedGlass`: heat armour +0.35, against its beams).
- **Built (14 Dec, cloud):** `Lightcatcher` in `PitLightcatcher.cs`. Art `tools/cesspit-art/art_lightcatcher.py`.

### 14. The Pitch Wyrm — the tar pits

- **What it is:** what the tar pits' skimmers would never name. The pits are one pit underneath the dry ground, and a
  wyrm lives in all of it: as long as a street, black and glossy as the pitch, blind, with a salamander's red feathery
  frills behind a blunt head, a hagfish's round mouth ringed with teeth, stubby legs, a low ragged ridge down its back
  like set asphalt, and eyes like coals. Pitch hangs off its belly in drips.
- **Why it comes:** a natural leviathan, not summoned. It stirs by itself while divers are on the layer (0.004 a check,
  about a point a day), faster when they take its pitch: anything of pitch, tar or asphalt taken off the floor, or a
  mired cart, 1; the skimmers' pitch barrels or kettle, its pitch stored up and carried off, 2. It never forgets. At 8
  (6 once it has been driven off) the omen.
- **Omen:** every bubble in every pit stops at once and the pits go still and black as glass; then they all boil.
- **How it moves, the sounding:** when the nearest diver is more than 14 off, or one move in four, it sinks into the
  pitch and comes up out of the tar nearest them (within 10; failing any, through the crust beside them). The place is
  marked 150 ticks ahead: it bursts up there (a disc of 3.2: blunt 14-20, a stun of 60) and throws pitch round it (a
  ring out to 6.4, 20 later: blunt 4-7, stuck in tar). Then it is there. It is never stuck in tar itself.
- **Moves:** *the gobs* (pitch hawked up and lobbed: 3-5 gobs, three more enraged, on the diver and round the divers
  near them, one after another, warned 100 and 18 apart: discs of 1.5, blunt 6-10, stuck in tar), *the kindling* (a spark
  off its teeth and fire spat along a line 26 long, warned 120: burn 10-16; then the fire runs wider along it, 50 later:
  burn 6-10), *the wallow* (a diver within 5: it rolls in the pitch, a disc of 3.8 warned 100: blunt 12-18, a stun of
  60; and the pitch flies off it in a ring out to 7.5, 35 later: blunt 4-8, stuck in tar).
- **Pitch burns:** any of its fire that reaches a diver with tar on them (`OS_PitTarStuck`, from its gobs or the pools)
  burns them 8 more: "the pitch on them catches". Its pitch and its fire are made to go together: dodge the gobs, or
  get out of the tar, before the fire comes.
- **Signature, the pitch tide:** the tar boils up round every diver within 34 (three gobs on each, staggered, stuck in
  tar), and then fire runs out from it all round (six lanes, ten at its last stand, 22 long, warned 260: burn 9-14),
  late enough to catch whoever the tide has stuck.
- **Volley:** a trail, *the pitch follows you*. **Desperation:** a rain, *the pits boil over*. **Surge:** *it comes up
  out of the pitch*. **Brood:** it slaps the pitch with its tail, and the tar pits' own creatures come up to fight.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its skull (`OS_PitPitchWyrmSkull`, black as jet on a block of asphalt, a coal in each eye that never goes
  out: it glows and is warm to stand by; the trophy of its trophy night), and what was in it: pitch (chemfuel 60-120),
  the iron of the carts it swallowed (steel 20-40), silver 40-90, gold 4-12.
- **Dishes (14 Dec):** *black sashimi* (raw: its white flesh cut thick with the jet-black skin left on, fanned on black
  rice, wasabi) and *wyrm kabayaki* (cooked, also on a stove, with one of sea salt: split, skewered and grilled the way
  eel is, glazed again and again with sweet soy, over rice in a lacquer box, sansho). The sashimi gives its eater a pitch
  skin for a day (`OS_PitPitchSkin`: no tar holds them, the wyrm's or the pools', and any on them comes off, so its fire
  has nothing to catch); the kabayaki, eaten as eel is on the hottest day of summer for strength, gives them its
  stamina (`OS_PitWyrmStamina`: rest falls a third slower, work a tenth faster).
- **Built (14 Dec, cloud):** `PitchWyrm` in `PitPitchWyrm.cs`. Art `tools/cesspit-art/art_pitchwyrm.py`.

### 15. The Smasher — the blazing reef

- **What it is:** what every mantis shrimp on the reef is a little copy of: a peacock mantis shrimp as long as a boat,
  a green carapace, the abdomen in plates banded green and teal with red dots, orange legs and swimmerets, a tail fan of
  blue edged red, eyes on stalks with the dark midband across them (it sees sixteen colours where we see three), orange
  antennal scales, and the raptorial clubs folded under its head, red with white leopard spots. It cracks the reef's
  clams and conchs with them, and strikes so fast the water boils where the club went through.
- **Why it comes:** a natural leviathan, not summoned. It stirs by itself while divers are on the layer (0.004 a check,
  about a point a day), faster when its reef is broken up or its larder raided: a piece of coral or a sea fan taken off
  the floor, 1; the giant clams or the conchs, its food, 2. At 8 (6 once it has been driven off) the omen.
- **Omen:** every fish on the reef goes into the coral at once and the water stands empty; then, among the coral heads,
  a crack like a rifle shot.
- **How it moves, the dart:** when the nearest diver is more than 13 off, or one move in four, it shoots in a straight
  line to a spot beside them on its own side (2.2-3.5 off). The lane is marked 95 ticks ahead (half-width 1.1: blunt
  10-16, a stun of 30 to anyone on it), and then it is there.
- **Moves:** *the strike* (a diver within 7: the club straight along a short lane to them, warned 80: blunt 18-26, a stun
  of 45; and the cavitation bubble bursts where the club ended, 30 later, a disc of 2.3: blunt 8-12, a stun of 60.
  Enraged, *the one-two*: a second strike 22 degrees to one side, 45 after the first), *the bubble field* (a diver
  further off: it punches the water and the bubbles go out in a spiral closing on them, 9 of them, 13 enraged, warned 110
  and 14 apart, the last on the spot they stood: discs of 1.5, blunt 5-9, a stun of 25), *the flash* (two divers within
  7, or one and one time in three: the spots on its clubs flash every colour it can see, a disc of 7 warned 150: blunt
  2-4 and dazzled, a stun of 150; whoever has eaten its sashimi is not dazzled).
- **Signature, the cavitation storm:** it strikes out in every direction at once: six lanes of bubbles, nine at its last
  stand, the first lane aimed at its target, six bubbles to a lane (from 2.5 out, 3.5 apart, discs of 1.4),
  warned 210 and bursting outward 12 apart: blunt 7-11, a stun of 30. Stand between two lanes.
- **Volley:** a trail, *the bubbles follow you*. **Desperation:** ripples, *the water breaks*. **Surge:** *it darts*.
  **Brood:** it cracks its clubs together like a shot, and the reef's own creatures come out of the coral to fight.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** one of its clubs (`OS_PitSmasherClub`, a fist of shell ringed in every colour on a block of brain coral; it
  throws a little light; the trophy of its trophy night), and what was in it: the pearls of the clams it cracked (sea
  pearls 3-6), silver 40-90, gold 4-10.
- **Dishes (14 Dec):** *rainbow sashimi* (raw: its sweet translucent flesh laid on eight plates of its own shell in the
  order of their colours round a mound of rice) and *grilled smasher club* (cooked, also on a stove, with one of sea
  salt: a club cracked open and the meat grilled in the shell with browned butter, a lemon). The sashimi lets its eater
  see sixteen colours for a day (`OS_PitSixteenColours`: sight +0.15, and its flash cannot dazzle them); the club gives
  them its fist for a day (`OS_PitSmasherFist`: melee damage x1.3).
- **Built (14 Dec, cloud):** `Smasher` in `PitSmasher.cs`. Art `tools/cesspit-art/art_smasher.py`.

### 16. The Shroud — the jellyfish bloom

- **What it is:** what every jelly in the bloom is food to: a phantom jelly the size of a chapel, a bell as wide as a
  house, dark red-brown like old wine, lit a little from inside, with radial canals and a scalloped rim, and under it
  four broad arms like curtains trailing sixty feet, slow and soft, every inch of them stinging. It does not swim so
  much as hang, and come down. The polyps on the bloom's floor are its young.
- **Why it comes:** a natural leviathan, not summoned. It stirs by itself while divers are on the layer (0.004 a check,
  about a point a day), faster when its bloom is torn up: a moon jelly drift, a salp chain or a stinger skein taken, 1;
  a polyp bed, its young, 2. At 8 (6 once it has been driven off) the omen.
- **Omen:** every jelly in the bloom stops pulsing at once and hangs still, and the light from above goes dim, as if
  something very wide had come between the water and the sky.
- **How it moves, the descent:** when the nearest diver is more than 14 off, or one move in four, it rises out of sight
  and comes down beside them on its own side (3-5 off). The shadow of its bell is marked 140 ticks ahead (a disc of 3:
  blunt 10-16, a stun of 60), and then it is there.
- **Moves:** *the engulf* (a diver within 4.5, one time in two: the bell comes down on the spot they stand, a disc of
  2.6 warned 110: blunt 14-20, a stun of 90, and it is there), *the curtains* (a diver within 9: its four arms sweep out
  in a cross, the first arm at them, lanes of 9.5 and half-width 1, and the cross turns 30 degrees, 3 sets, 5 enraged,
  26 apart, warned 110: burn 6-10, a stun of 20; step out of reach, or keep ahead of the turn), *the pulse* (a diver
  further off: rings of stinging water go out from it one after another, 3, 4 enraged, each 1.6 wide and 3.6 apart from
  2.5 out, warned 120 and 32 apart: burn 5-8, a stun of 15; move between them as they pass).
- **Signature, the bloom:** the bell lights from inside, and stinging jellies come off it in spiral arms that turn as
  they go out: three arms, five at its last stand, the first at its target, seven jellies to an arm (from 2.5 out, 1.9
  apart, each 24 degrees further round, discs of 1.3), warned 200 and 14 apart: burn 6-10, a stun of 25. Find the gap
  between two arms and go out along it.
- **Volley:** a trail, *the jellies follow you*. **Desperation:** a spiral, *the curtains sweep*. **Surge:** *it sinks
  over you*. **Brood:** it pulses once, slow and deep, and the bloom's own jellies come up out of the dark to sting.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its statolith (`OS_PitShroudStatolith`, the stone it kept its balance by: a faceted crystal as big as a
  fist, flushed red, on black basalt; it hums when turned and throws a dim red light; the trophy of its trophy night),
  and what it had swallowed: sea pearls 2-4, silver 30-70, gold 2-6.
- **Dishes (14 Dec):** *phantom jelly salad* (raw: the bell cut in crunchy ribbons, dressed cold with sesame, black
  vinegar and chilli oil over cucumber shreds) and *curtain noodles* (cooked, also on a stove, with one of sea salt: the
  arms cut long like noodles in a hot chilli broth with scallions). The salad leaves its eater light as a drifting
  jelly for a day (`OS_PitShroudDrift`: move speed +0.35); the noodles numb them the way its sting does
  (`OS_PitShroudNumb`: pain shock threshold +0.25).
- **Built (14 Dec, cloud):** `Shroud` in `PitShroud.cs`. Art `tools/cesspit-art/art_shroud.py`.

### 17. The Vesper — the twilight shelf

- **What it is:** what comes up the shelf out of the abyss at dusk: a vampire squid the size of a barn, a black-red
  mantle with two fins like ears, a cloak of webbing between eight arms lined with soft white spines and black at the
  tips, lights at the fin bases and the arm tips, two long filaments kept coiled in pockets, and the largest eyes for
  its body of anything in the sea, blue, the size of plates. It has no ink. It makes light, glowing mucus it throws in
  clouds, and it can put out every light on itself at once and be gone.
- **Why it comes:** a natural leviathan, not summoned, and the only one ruled by the hour. It stirs only in the vesper
  hours (17:00 to 21:00) while divers are on the layer (0.016 a check then, about two thirds of a point a dusk), and
  faster when what it lives on is taken: the larvaceans' sunk houses or the lanternfish's shed scales, 1; the squids'
  spawning beds, its own kind's young, 2. At 6 (4 once it has been driven off), and only at dusk, the omen.
- **Omen:** the blue light from above goes out, every lanternfish on the shelf goes dark at once, and far down the
  slope over the abyss two blue eyes the size of plates open.
- **How it moves, the dark:** when the nearest diver is more than 12 off, or one move in four, it puts out every light
  on itself and is gone, and its eyes open again on the far side of them, 3-5.5 off (marked 120 ahead, a disc of 2.4:
  blunt 8-12, a stun of 40). Where it was it leaves a cloud of glowing mucus hanging (a disc of 2.2, struck four times
  60 apart: blunt 2-4, a stun of 30). Do not follow it in.
- **Moves:** *the cloak* (a diver within 4: it turns itself inside out and the spines go out in two rings, a disc of 3.2
  warned 100 and then a ring to 5.8 thirty later: cut 10-16, a stun of 30; get clear, and fast), *the filaments* (a
  diver within 13: the two filaments go out 36 degrees either side of them and close in, four sets 22 apart, the last
  one lane straight at them; lanes of 14, half-width 0.9, warned 110: blunt 6-10, a stun of 25; step out past where
  the first pair fell, or back out of reach), *the glow* (further off: glowing clouds thrown at them one after another,
  4, 6 enraged, the first where they stand and the rest within 3 of it, discs of 1.8, warned 100 and 34 apart: blunt
  3-5, a stun of 60, the blinding; keep moving).
- **Signature, the starfield:** it lights its whole body, and the water round its target fills with points of light
  laid out like a chessboard, 3 apart out to 10 (discs of 1.25): the white squares flash at 180, the black 60 later,
  and at its last stand the white again: burn 6-10, a stun of 25. Stand on a square that has just flashed.
- **Volley:** a fan, *the spines fly*. **Desperation:** rain, *the snow lights up*. **Surge:** *its eyes open beside
  you*. **Brood:** it flashes its lights once, all of them, and the shelf's own hunters come up out of the dark to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** the lens of one of its eyes (`OS_PitVesperLens`: a sphere of clear blue as big as a melon on a stand of
  black slate, that throws a cold blue light; the trophy of its trophy night), and what had settled in its cloak: sea
  pearls 1-3, silver 30-60, gold 2-5.
- **Dishes (14 Dec):** *vesper sashimi* (raw: its mantle sliced thin as paper and fanned on a white plate, black-red at
  the edge, flecked with the blue of its lights, with yuzu and salt) and *braised cloak* (cooked, also on a stove, with
  one of sea salt: the webbing braised half a day in red wine with bay until it is soft as velvet). The sashimi gives
  its eater eyes like its own for a day (`OS_PitVesperEyes`: sight +0.2); the cloak gives them its slow blood, the
  slowest of any squid's (`OS_PitVesperSlow`: hunger rate x0.6).
- **Built (14 Dec, cloud):** `Vesper` in `PitVesper.cs`. Art `tools/cesspit-art/art_vesper.py`.

### 18. The Clearblood — the brinicle field

- **What it is:** what comes up through the salt crust of the brinicle field: a crocodile icefish the size of a whale,
  long flat crocodile jaws, a body as white and clear as frosted glass with its bones showing through it (the backbone,
  the ribs, the gill arches, the slow pale heart), a tall dark spiny first dorsal, great fan pectorals. There is no red
  in it anywhere: its blood is as clear as water, with antifreeze in it, and its heart beats twice a minute. The field's
  little icefish are its own kind.
- **Why it comes:** a natural leviathan, not summoned, and ruled by the season. It stirs while divers are on the field,
  0.012 a check, twice that in winter and none at all in summer, and faster when its larder is robbed: the fish frozen
  into the ice or the bubbles it keeps there, 1; a fishing hole cut in its field, 2. At 6 (4 once it has been driven
  off), the omen.
- **Omen:** every brinicle on the field creaks at once, a long sound like a ship's timbers, and every icefish on the salt
  turns the same way, towards something coming under it.
- **How it moves, the slide:** when the nearest diver is more than 11 off, or one move in four, it goes under the salt
  and slides straight through where they stand and up to 5 past them (a lane, half-width 1.3, warned 120: blunt 10-14,
  a stun of 40), and comes up at the end. The water it went through freezes behind it, struck three times 55 apart
  (frostbite 3-5, a stun of 25). Step out of its line, and do not step back in.
- **Moves:** *the jaws* (a diver within 4.5: it snaps straight at them, a lane of 7, half-width 1.5, warned 90, and
  again 35 later swung 28 degrees to one side: cut 14-22, a stun of 30; go back, not sideways), *the rings* (a diver
  within 11: the water round it freezes in four rings, inner to outer, each 1.6 wide with 1.8 between, warned 110 and 26
  apart: frostbite 6-10, a stun of 30; stand in a gap), *the brinicles* (further off: brine pours down on them in a
  cross, four lanes of 9 from where they stand, half-width 0.8, warned 110: frostbite 5-9, a stun of 50; enraged, a
  second cross turned 45 degrees 45 later; stand between the arms).
- **Signature, the clear blood:** its heart beats once, and the cold goes out of it in three arms (four at its last
  stand) that wind out round its target in a spiral, nine points an arm, each 34 degrees round and 1.15 further out,
  18 apart from 160 (discs of 1.2: frostbite 6-10, a stun of 30). Watch the arms come round and step through behind one.
- **Volley:** a trail, *the frost follows you*. **Desperation:** a cross, *every brinicle falls*. **Surge:** *it comes
  up through the salt*. **Brood:** it beats its heart once, slow, and the field's icefish come in to it out of the white.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its jaw (`OS_PitClearbloodJaw`: a crocodile's jaw of bone as clear as glass on two iron trestles, frost on
  its teeth; the trophy of its trophy night), and what was frozen in its gut: icefish 6-12, silver 20-50, sea pearls 1-2.
- **Dishes (14 Dec):** *clearblood sashimi* (raw: sliced so thin and clear the plate's pattern shows through, laid in
  overlapping circles with grains of brine salt) and *salt-baked clearblood* (cooked, also on a stove, with two of sea
  salt: a side baked whole in a crust of salt and cracked open at the table, the flesh gone white in great flakes). The
  sashimi gives its eater its cold blood for a day (`OS_PitClearbloodCold`: ComfyTemperatureMin -20); the salt-baked
  side its slow heart, which nothing hurries (`OS_PitClearbloodHeart`: mental break threshold -0.08).
- **Built (14 Dec, cloud):** `Clearblood` in `PitClearblood.cs`. Art `tools/cesspit-art/art_clearblood.py`.

### 19. The Fleeceworm — the sulphur springs

- **What it is:** what comes up out of the sulphur springs' chimneys: a Pompeii worm the length of a whale, in pale
  pinkish rings, its whole back grown over with a white fleece a foot deep (the bacteria that live on it and keep the
  heat off), flecked yellow with sulphur, and at its head a crown of blood-red feathered gill plumes that it fans in
  water hot enough to boil an egg. It smells of struck matches. The springs' chimneys are its burrows.
- **Why it comes:** a natural leviathan, not summoned, and ruled by the season. It stirs while divers are in the
  springs, 0.012 a check, twice that in summer, and faster when its chimneys and the crust round them are broken up:
  brimstone, sulphur druses or a mud pot taken apart, 1; a stack of sulphur cakes cut out of its chimneys, 2. At 6 (4
  once it has been driven off), the omen.
- **Omen:** every spring in the place boils at once, the air goes yellow with the smell of struck matches, and every
  brimstone shrimp leaves its chimney at the same moment.
- **How it moves, the chimney:** when the nearest diver is more than 12 off, or one move in four, it goes down into the
  floor where it is and bursts up out of it 3.2 from them, on a side chosen at random (a disc of 2.2 where it will come
  up, warned 130: burns 10-16, a stun of 40). The hole it went down vents scalding steam three times, 50 apart (a disc
  of 2.0: burns 3-6, a stun of 20). Move off the yellow when the floor bulges.
- **Moves:** *the crown* (a diver within 5: its plumes flare in a fan of five lanes across 84 degrees, 7.5 long,
  half-width 0.7, warned 90, and a second fan between the first's lanes 40 later: burns 8-14, a stun of 20; back away),
  *the boil* (a diver within 12: a boil runs along the floor from it to them and 3 past, discs of 1.4 every 1.6, each
  12 after the last from 80: burns 6-10, a stun of 25; enraged, two more chains 24 degrees either side; step out of the
  line before it reaches you), *the sour rain* (further off: the springs come down sour all round them, 14 drops, 22
  enraged, discs of 1.0 within 6, warned 100 and up to 120 later: burns 4-8, a stun of 20; keep moving).
- **Signature, the struck match:** its fleece catches, and the flame runs in towards its target in four rings, outer to
  inner, 1.4 wide with 1.6 between, 32 apart from 150 (burns 6-10, a stun of 30); at its last stand, a cross through the
  middle as the last ring goes. Walk out through a ring once it has burnt, not in.
- **Volley:** a fan, *the crown flares*. **Desperation:** a rain, *every spring boils*. **Surge:** *it comes up a
  chimney*. **Brood:** it fans its red crown, and the springs' brimstone shrimp come in out of the steam to graze its
  fleece.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its crown (`OS_PitFleecewormCrown`: the red plumes dried stiff as coral on a block of the springs' cream
  travertine; the trophy of its trophy night), and what was in its fleece and its gut: brimstone shrimp 8-14, sulphur
  crystals 6-10, silver 20-50, gold 2-5.
- **Dishes (14 Dec):** *fleeceworm plume sashimi* (raw: the red gill plumes laid on shaved ice with lime) and
  *spring-boiled fleeceworm* (cooked, also on a stove, with two sulphur crystals in a muslin bag in the pot, as the
  bath-house keepers boiled their eggs: thick pale rings in their broth with spring onions). The sashimi gives its eater
  its great breath for a day (`OS_PitFleecewormBreath`: breathing +0.15); the boiled rings its fleece, which keeps the
  heat off (`OS_PitFleecewormFleece`: ComfyTemperatureMax +20).
- **Built (14 Dec, cloud):** `Fleeceworm` in `PitFleeceworm.cs`. Art `tools/cesspit-art/art_fleeceworm.py`.

### 20. The Skygazer — the fallen stars

- **What it is:** what lies buried in the black and silver dust under the biggest of the fallen stars: a stargazer the
  size of a whale, a box of a head with two eyes on top that look only up, a great upturned mouth fringed like a
  portcullis, a venom spine over each pectoral fin, and a hide night-blue and speckled white all over like the sky, with
  a constellation or two in it if you look. Behind its eyes are the electric organs every stargazer has, grown as big as
  a cart; they hum. The small stargazers of the floor lie on the star-iron for its warmth; this one lies on the star.
- **Why it comes:** a natural leviathan, not summoned, and ruled by the clock: it watches the sky. It stirs while divers
  are on the fallen stars, 0.012 a check, twice that by night when the stones are lit, and faster when the fallen stars
  are robbed: meteorite fragments broken up, 1; star jelly taken, the little lights it lives among, 1. At 6 (4 once it
  has been driven off), the omen.
- **Omen:** every fallen star in the place goes dark at once, and the stargazers come up out of the dust all together
  and swim away the same way.
- **How it moves, the burial:** when the nearest diver is more than 12 off, or one move in four, it sinks into the dust
  and swims under it to them: the dust heaves along its line (discs of 0.9 every 1.5, each 8 after the last from 110:
  blunt 3-6, a stun of 15), and its jaws come up out of the floor 3.2 from them (a disc of 2.2 as the heave arrives:
  bites 12-20, a stun of 40). Step off the line, and off the yellow.
- **Moves:** *the shock* (a diver within 5: its eyes go white and its electric organs fire in three bands going out
  from it, four enraged, 1.5 wide with 1.0 between, 24 apart from 90, and a disc on itself: burns 5-9, a stun of 60;
  get out past the last band, or between two as they go), *the constellation* (a diver within 12: five stars light in
  a ring 4.2 round them, seven enraged, discs of 0.9 warned 100, and 50 later the lines between them are drawn, lanes
  0.5 wide: burns 6-10, a stun of 25; stand still inside the shape, or step out before the lines), *the starfall*
  (further off: it looks up and stars come down across them in seven rows, ten enraged, walking from 6 behind them
  towards it 1.8 apart, 24 between rows from 110, each row 14 across with discs of 0.85 every 1.6 and one gap in it
  that weaves a step each row: blunt 6-10, a stun of 25; walk the gaps).
- **Signature, the wish:** a star spins out of the sky round its target in a spiral of three arms, five at its last
  stand, ten stars an arm going out 0.75 a star and 24 degrees round, 14 apart from 150 (burns 6-10, a stun of 30),
  and last of all one great star of 2.2 on the middle (blunt 10-16, a stun of 40). Get out along an arm's gap, and
  away from the middle.
- **Volley:** a trail, *the stars follow you*. **Desperation:** a spiral, *the sky turns*. **Surge:** *its jaws come up
  out of the dust*. **Brood:** it rolls its eyes up at the dark, and the fallen stars' stargazers come up out of the dust
  round it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its skull (`OS_PitSkygazerSkull`: a box of bone speckled faintly blue, its eye sockets looking up, on a
  lump of the star-iron it lay on; the trophy of its trophy night), and what was in its gut and under it: stargazers
  4-8, plasteel 15-30, steel 40-80, gold 3-6.
- **Dishes (14 Dec):** *skygazer sashimi* (raw: the cheek, the sweetest cut of any stargazer, sliced thin in a fan on
  black slate speckled with salt like its hide, with wasabi and chive flowers) and *star-crusted skygazer* (cooked, also
  on a stove, with two sea salt: a side baked whole in a crust of salt and black star dust, cracked open at the table).
  The sashimi gives its eater its eyes for a day (`OS_PitSkygazerSight`: sight +0.15); the crusted side its spark
  (`OS_PitSkygazerSpark`: global work speed +0.12).
- **Built (14 Dec, cloud):** `Skygazer` in `PitSkygazer.cs`. Art `tools/cesspit-art/art_skygazer.py`.

### 21. The Barrenmaker — the kelp cathedral

- **What it is:** what eats the kelp cathedral down to bare rock and leaves the urchin barrens behind it: a purple sea
  urchin as big as a chapel, a dome of violet-black crowded with spines as long as lances, tube feet by the thousand
  between them, and underneath its mouth, Aristotle's lantern, five white teeth in a ring that chew through a holdfast
  as thick as a tower. Everything about it is in fives: five pale bands of pores over its dome, five teeth, five of
  everything it does.
- **Why it comes:** a natural leviathan, not summoned. It stirs while divers are in the cathedral, 0.012 a check, twice
  that in winter, when the storms tear the kelp loose and the barrens spread; faster when the cast kelp it would eat is
  taken (a wrack heap taken apart, 1); fastest when the only thing in the cathedral that eats urchins is killed (a
  sunflower star, 2). At 6 (4 once it has been driven off), the omen.
- **Omen:** every kelp trunk in the place shivers at once, all the way up out of sight, the golden floats rattle, and
  the sunflower stars all start to crawl the same way, away.
- **How it moves, the roll:** when the nearest diver is more than 12 off, or one move in four, it rolls on its spines
  straight at them and 4 past (a lane 1.6 half-wide, warned 110: stabs 10-16, a stun of 40), and leaves five broken
  spines along its line that go off a beat later (discs of 1.0, 60 after and 8 apart: stabs 4-8, a stun of 15). Step
  out of its line, and not back into it.
- **Moves:** *the lantern* (a diver within 5: its five teeth open in a star round it, five lanes 7 long, 0.75
  half-wide, warned 90: bites 10-16, a stun of 30; and 40 later a second star between the first's points: stand between
  the points, then move), *the spine burst* (a diver within 12: three waves of ten lanes 14 long, four enraged, each wave
  turned 12 degrees, 34 apart from 90: stabs 5-9, a stun of 20; stand in a gap and turn with it), *the barrens* (further
  off: five clusters of five urchins round them 3.5-7 off, and a sixth on them enraged, each a ring of discs of 0.8
  warned 110 and 22 apart: stabs 4-8, a stun of 20; walk between the clusters).
- **Signature, the test:** it draws its spines in and fires the lot: five rings of fifteen spines going out from its
  target, 2.2 and 1.9 more a ring, each turned half a gap against the last, 28 apart from 150 (stabs 6-10, a stun of
  25); at its last stand a five-pointed star 9 across through the middle as the last ring goes. Get out through a gap
  in the first ring.
- **Volley:** a fan, *its spines fan out*. **Desperation:** a cross, *it rolls every way at once*. **Surge:** *it rolls
  in over a fallen trunk*. **Brood:** it rattles its spines, and small urchins come rolling out of the kelp to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its lantern (`OS_PitBarrenmakerLantern`: the five white teeth in their cage of pale ossicles, as big as a
  barrel, on a disc of its violet shell; the trophy of its trophy night), and what was in its gut: bell kelp 12-24, jade
  2-4, silver 20-50, gold 2-5.
- **Dishes (14 Dec):** *barrenmaker uni* (raw: its golden roe, five tongues out of the five chambers of its shell, on
  rice in a band of nori, gunkan maki on a violet plate) and *barrenmaker roe steamed in its test* (cooked, also on a
  stove, with two bell kelp: set like a custard in a cup cut from its own shell). The uni gives its eater its grip for a
  day (`OS_PitBarrenmakerGrip`: manipulation +0.10); the steamed roe its prickles (`OS_PitBarrenmakerSpines`: sharp
  armour +0.10).
- **Built (14 Dec, cloud):** `Barrenmaker` in `PitBarrenmaker.cs`. Art `tools/cesspit-art/art_barrenmaker.py`.

### 22. The Cinder Iguana — the lava gardens

- **What it is:** what basks on the black glass of the lava gardens: a marine iguana as long as a ship, black as the
  glass, its crest a row of spines like the teeth of a saw, its blunt old face crusted white with the salt it sneezes
  out of its glands, as all marine iguanas do. It grazes the red weed off the hot rock. It is what the little marine
  iguanas of the gardens would be if they never stopped growing.
- **Why it comes:** a natural leviathan, not summoned, and ruled by the clock: it basks. It stirs while divers are in
  the gardens, 0.012 a check, twice that by day; faster when the vents it basks on are broken (a hornito or a volcanic
  bomb taken apart, 1); fastest when its little kin are killed (a marine iguana, 2). At 6 (4 once it has been driven
  off), the omen.
- **Omen:** every marine iguana in the gardens lifts its head at once and sneezes, a white puff each, and then they all
  go flat on the rock and stay there.
- **How it moves, the wade:** when the nearest diver is more than 12 off, or one move in four, it slips into a crack
  and swims under the glass to them side to side, the way an iguana swims: the rock boils over it along a weaving line
  (discs of 1.0 every 1.5, 7 apart from 110: burns 3-6, a stun of 10), and it comes up 3.2 from them in a gout of steam
  (a disc of 2.3: burns 8-14, a stun of 30). Step off the weave.
- **Moves:** *the tail lash* (a diver within 5: its tail comes round in a sweep of 220 degrees, twelve lanes 8 long,
  0.7 half-wide, 8 apart from 80: blunt 10-16, a stun of 40; step into where the tail has already been), *the salt
  sneeze* (a diver within 13: three fans of seven lanes over 56 degrees, four enraged, 15 long, every other fan turned
  half a gap, 30 apart from 90: blunt 4-8, a stun of 25; stand in a gap, then step into the next), *the cinder shake*
  (further off: sixteen cinders, 22 enraged, discs of 0.9 within 6.5 of them, 5 apart from 100: burns 5-9, a stun of
  15; keep moving).
- **Signature, the bask:** it goes flat on the hot rock and the heat comes up out of the floor round it in six rings
  of eighteen discs, 3 out and 2 more a ring, 26 apart from 150, each ring with a gap of three that turns 40 degrees a
  ring (burns 6-10, a stun of 25); at its last stand it sneezes every way at once as the last ring goes (fourteen lanes
  all round, 16 long). Follow the gap out.
- **Volley:** a fan, *it sneezes*. **Desperation:** ripples, *the whole floor steams*. **Surge:** *it comes up out of
  the cracks in a gout of steam*. **Brood:** it sneezes a white cloud, and the gardens' marine iguanas come scrambling
  over the rocks to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its crest (`OS_PitCinderIguanaCrest`: the row of saw-tooth spines in the ridge of hide they grew from,
  upright on a slab of the black glass, warm to the touch; the trophy of its trophy night), and what was in it and on
  it: sea salt 15-30 (its glands), black glass 6-12, slate blocks 10-20, gold 2-5.
- **Dishes (14 Dec):** *cinder iguana tataki* (raw inside: a loin seared black for a moment on a stone brought hot from
  the gardens, sliced and fanned with ponzu and grated radish) and *cinder iguana smoked over smoke fern* (cooked, also
  on a stove, with two smoke fern: a side smoked slow, the way it basks, until it is dark gold and flakes). The tataki
  gives its eater its warmth for a day (`OS_PitCinderIguanaWarmth`: ComfyTemperatureMin -20); the smoked side its calm
  (`OS_PitCinderIguanaCalm`: MentalBreakThreshold -0.06).
- **Built (14 Dec, cloud):** `CinderIguana` in `PitCinderIguana.cs`. Art `tools/cesspit-art/art_cinderiguana.py`.


### 23. The Chainmother — the glowing curtain

- **What it is:** what rises through the glowing curtain at night: a siphonophore as long as a street, not one animal
  but hundreds strung on one stem. A glass float full of gas at its head, lit blue from within; a run of swimming
  bells that pulse it along; then stomach after stomach, each with its clear shield of a bract and its curtain of
  stinging threads, all of it running with light, pink and blue. It is what the curtain's little chains would be if
  they never stopped growing.
- **Why it comes:** a natural leviathan, not summoned, and it rises at night. It stirs while divers are on the curtain,
  0.012 a check, twice that from the 19th hour to the 5th; faster when the curtain's chains are broken (a siphon or a
  drift of shed zooids taken apart, 1); fastest when its little kin are killed (a chain siphon, 2). At 6 (4 once it
  has been driven off), the omen.
- **Omen:** every light on the curtain goes out at once, every chain and bell and lantern-fish, and in the dark one
  long line of light lights at the layer's edge, a link at a time, coming closer.
- **How it moves, the stream:** when the nearest diver is more than 14 off, or one move in four, it streams along its
  own length to them: a line of stings down the middle (discs of 0.85 every 1.4, 6 apart from 110: burns 3-6, a stun
  of 15) and the curtain hanging either side of it a beat behind, and where it stops, 4 from them, its bells spread
  round it (a ring 1.2 to 3.4: blunt 6-10, a stun of 25). Stand off the line, and not where it stops.
- **Moves:** *the coil* (a diver within 5.5: the inner turn, a ring 2.4 to 5.6, warned 90; then 70 later the outer
  turn, 5.6 to 8.6, and the middle, a disc of 2.4, together: burns 8-12, a stun of 30; out past the first turn, then
  back inside the second), *the curtain* (a diver within 14: seven rows of threads, nine enraged, swept through them
  1.5 apart, each 9 to either side, with a gap of three threads that wanders a thread aside row by row, 20 apart from
  100: burns 4-8, a stun of 20; walk with the gap), *the bells* (further off: four bells, six enraged, jet at them
  from round it in lanes that run 5 past them, 28 apart from 90: blunt 6-10, a stun of 25; sidestep each).
- **Signature, the light runs down the chain:** a curtain of light falls across the water round the diver, thirteen
  lanes 28 long and 2.2 apart, one after another from one side to the other, 20 apart from 140 (burns 6-10, a stun of
  25); cross behind it. Enraged, a second curtain falls from the other side at the same time and they cross in the
  middle; at its last stand it coils as they meet.
- **Volley:** a trail, *the lights follow you*. **Desperation:** a spiral, *the chain whirls*. **Surge:** *it streams
  at you along its whole length*. **Brood:** it flashes down its whole length, and the curtain's chains and veil
  jellies drift in to it out of the dark.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** its float (`OS_PitChainmotherFloat`: the glass bell full of gas, mouth down on a ring of driftwood, still
  lit blue from within; it lights a room without fuel, glow 8; the trophy of its trophy night), and what was in it:
  pit glass 10-20 (its bells), chemfuel 10-20 (its float's gas), silver 20-40.
- **Dishes (14 Dec):** *chainmother jellyfish salad* (raw: its bells scalded clean, cut into ribbons as thin as noodles
  and crisp as glass, dressed cold with sesame oil, rice vinegar and chilli) and *chainmother shabu-shabu* (cooked,
  also on a stove, with two bell kelp for the broth: sliced as thin as paper and swished through the pot a slice at a
  time). The salad gives its eater the curtain's light for a day (`OS_PitChainmotherLight`: sight +0.15); the
  shabu-shabu its many hands (`OS_PitChainmotherHands`: global work speed +0.1).
- **Built (14 Dec, cloud):** `Chainmother` in `PitChainmother.cs`. Art `tools/cesspit-art/art_chainmother.py`.

### 24. The Quern — the pearl beds

- **What it is:** what comes down onto the pearl beds to feed: an eagle ray as wide as a barn, dark on the back and
  dappled all over with spots as white as pearl, a bill of a snout and a tail like a whip, and in its mouth, instead of
  teeth, two ridged plates of tooth like millstones that crack the giant clams shell and all. The beds' eagle rays are
  its kin. Divers call it the Quern, for a hand-mill.
- **Why it comes:** a natural leviathan, not summoned, and it comes by day. It stirs while divers are on the beds, 0.012
  a check, twice that from the 7th hour to the 18th; faster when the beds are robbed (a clam, the pearl offerings or the
  nacre chips taken apart, 1); fastest when its kin are killed (an eagle ray, 2). At 6 (4 once it has been driven off),
  the omen.
- **Omen:** every clam on the beds snaps shut at once, row after row, a sound like a thousand doors, and a shadow the
  shape of a kite goes over the sand.
- **How it moves, the pass:** when the nearest diver is more than 13 off, or one move in four when not close, it glides
  over them and lands 6 beyond: its shadow sweeps the path a stretch at a time, a band 2.4 to either side (blunt 7-11,
  a stun of 25, 110 then 5 a stretch), and the sand jumps where it lands (a disc of 2: blunt 4-7, a stun of 15). Get out
  from under its wings.
- **Moves:** *the grind* (a diver within 5.5: the sand under it, a disc of 3.4, warned 90, blunt 9-14, a stun of 30;
  then 60 later the shell bursts out round it, a ring 3.4 to 8, cuts 5-9, a stun of 10; enraged it grinds again after
  that: out, back in, out), *the pearls* (a diver within 14: three fans of five lanes 64 degrees wide and 18 long, four
  fans enraged, each turned half a lane from the last, 32 apart from 90: blunt 6-10, a stun of 20; stand in a gap, then
  step into the next), *the wingbeat* (further off: a wall of sand rolls at them, six rows 14 wide, eight enraged, 16
  apart from 100: blunt 5-8, a stun of 30; get out of its width).
- **Signature, the pearl grows:** nacre laid round the diver layer on layer, five rings of beads from 2.5 out, 2 apart,
  each with a gap of 70 degrees that turns 55 from layer to layer, laid inside out 26 apart from 140 (blunt 6-10, a
  stun of 25): follow the gap out. Enraged it lays them again from the outside in, the gaps turning back; at its last
  stand it grinds where it lies as the last layer goes down.
- **Volley:** a fan, *the pearls it spat*. **Desperation:** ripples, *the beds snap shut*. **Surge:** *it comes over
  you like a kite's shadow*. **Brood:** it beats its wings once on the sand, and the beds' eagle rays glide in to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** one of its plates (`OS_PitQuernPlate`: a slab of ridged tooth like a millstone, worn smooth in the middle,
  crumbs of pearl in its grooves; beauty 30; the trophy of its trophy night), and what was in it: sea pearls 4-8,
  silver 20-40.
- **Dishes (14 Dec):** *quern usuzukuri* (raw: its wing sliced so thin the plate's gold shows through, laid in rings
  like a chrysanthemum, with ponzu) and *quern eihire* (cooked, also on a stove: its wing fin dried stiff, grilled over
  charcoal until it curls, torn into strips, with mayonnaise and shichimi). The usuzukuri gives its eater its glide for
  a day (`OS_PitQuernGlide`: move speed +0.3); the eihire its grind (`OS_PitQuernGrind`: mining speed +0.2).
- **Built (14 Dec, cloud):** `Quern` in `PitQuern.cs`. Art `tools/cesspit-art/art_quern.py`.

### 25. The Glory — the prism caves

- **What it is:** what drinks the light in the prism caves: a comb jelly as big as a chapel, clear as the crystal and
  nearly as hard to see, a great bell of a body with a mouth across the whole of one end and eight rows of comb plates
  down its sides that beat in waves; every wave splits the caves' light into every colour, so that it runs with rainbows
  when it moves. Two long sticky tentacles trail behind it. The caves' comb jellies are its kind, and it eats them whole.
  Divers call it the Glory, for the ring of colours that stands round a shadow in mist.
- **Why it comes:** a natural leviathan, not summoned. It drifts in by itself while divers are in the caves, 0.01 a
  check; sooner when they break the crystal (a prism, the crystal shards, the split geodes, the packed or the rejected
  lenses taken apart, 1); soonest when they kill its kind (a comb jelly, 2). At 6 (4 once it has been driven off), the
  omen.
- **Omen:** every crystal in the caves throws its colours the same way, inward to one place, like water to a drain, and
  the rainbow each diver walks in goes with them. The caves go grey.
- **How it moves, the engulf:** a diver within 4.5, or more than 18 off: it comes at them mouth first, a lane from it
  toward them as far as 12 (2.5 past them), 1.7 to either side, warned 100 (blunt 8-12, a stun of 30), and it is where
  the lane ends. Get out of its way, sideways.
- **Moves:** *the comb wave* (a diver within 16, three times in five: the eight comb rows beat one after another round
  its body, a lane of light 15 long down each, 12 apart round the circle from 90 (burn 6-10, a stun of 20), starting
  just past the diver; then back the other way; enraged a third wave, turned half a row and quicker; walk round with
  the wave), *the tentacles* (otherwise: two sticky tentacles 22 long swept across from either side of the diver to
  cross in the middle, seven lanes each 12 apart from 100, nine and wider and longer enraged: blunt 3-6, a stun of 60;
  stand where one has passed and the other will not reach).
- **Signature, the glory:** rings of colour round the diver, as round a shadow in mist: seven bands 1.5 wide from the
  middle out, red at the heart to violet at the rim; the odd bands burn, then the even, and back, three changes 60
  apart from 130 (four enraged): burn 6-10, a stun of 25. Step from band to band as they change. At its last stand its
  combs beat a wave as the last rings go.
- **Volley:** a trail, *the colours follow you*. **Desperation:** rain, *every crystal lets go its light*. **Surge:**
  *it comes at you mouth first, running every colour*. **Brood:** it ripples every colour down its eight rows, and the
  caves' comb jellies drift out of the crystal to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** one of its comb rows (`OS_PitGloryComb`: a curved strip of glassy paddles on a driftwood stand that runs
  with every colour when the air moves; beauty 30; the trophy of its trophy night), and what the light had led into it:
  silver 20-40, gold 4-10.
- **Dishes (14 Dec):** *glory tokoroten* (raw: its clear flesh pushed through a wooden press into cold noodles, in
  vinegar and soy with hot mustard and nori) and *glory nikogori* (cooked, also on a stove: simmered until it gives up
  its jelly and set cold, cut in clear amber cubes, yuzu peel). The tokoroten gives its eater its colours for a day
  (`OS_PitGloryColours`: social impact +0.25); the nikogori its clear sight of how light bends (`OS_PitGloryClear`:
  research speed +0.25).
- **Built (14 Dec, cloud):** `Glory` in `PitGlory.cs`. Art `tools/cesspit-art/art_glory.py`.

### 26. The Undertaker — the whale fall

- **What it is:** a sleeper shark as long as the whale it has come to eat, so old that the oldest harpoons in its hide
  are of a make nobody has forged in four hundred years: thick, slow and grey-brown, its skin a map of white scars,
  blind, a pale worm hanging from each eye that glows faintly, and a lower jaw of slanting teeth it saws with, rolling
  its whole body. The whale fall's sleeper sharks are its kind, and make way for it. Divers call it the Undertaker:
  whatever falls down here, it is the one that comes for it in the end.
- **Why it comes:** a natural leviathan, not summoned. It comes by itself while divers are at the whale fall, 0.01 a
  check; sooner when they strip the whale (the ambergris, the baleen, the blubber scraps, the strewn bones, the shark
  teeth, a vertebra lamp, the bone oil seep or the feeding pits taken, 1); soonest when they kill its kind (a sleeper
  shark, 2). At 6 (4 once it has been driven off), the omen.
- **Omen:** everything at the whale fall stops eating at once and goes; the hagfish knot themselves up in their slime,
  the sleeper sharks back off the carcass and lie still facing the dark, and the whale's ribs creak.
- **How it moves, the slow rush:** a diver within 4.5, or more than 18 off: it comes at them slow, and then not slow, a
  lane from it toward them as far as 13 (2.5 past them), 1.8 to either side, warned 110 (bite 9-14, a stun of 30), and
  it is where the lane ends. Get out of its way, sideways.
- **Moves:** *the rolling saw* (a diver within 14, three times in five: it bites and rolls, and its jaw sweeps a fan of
  seven lanes 12 long across 110 degrees in front of it, 13 apart from 100, then back the other way; enraged a third
  sweep and quicker: cut 6-10, a stun of 20; stand behind the sweep, where it has just been), *the bone fall*
  (otherwise: it shoulders a rib of the whale and bones come down round the diver: six discs 3 out, then one on the
  diver, then eight 5.5 out turned half a step, 45 apart from 110; enraged a third ring of ten 8 out: blunt 7-11, a
  stun of 45; step between them, then out).
- **Signature, the undertaking:** it circles the diver and the circle closes, six rings 1.5 wide from the outside in,
  40 apart from 140 (cut 6-10, a stun of 25): step outward over each ring just after it has passed you. Enraged, it
  closes twice; at its last stand the bones fall as it closes.
- **Volley:** a fan, *the teeth it sheds*. **Desperation:** rain, *the whale's ribs come down*. **Surge:** *it comes
  at you slow, and then not slow, its jaw rolling*. **Brood:** it rolls slowly over in the dark, and the sleeper
  sharks leave the bones and come to it.
- **Fights to the end:** provoked as it comes, so it never leaves.
- **Leaves:** the harpoons out of its hide (`OS_PitUndertakerHarpoons`: a dozen, every one a different make from a
  bright steel head to a hand-hammered iron barb on a black shaft, bound on a whalebone rack; beauty 24; the trophy of
  its trophy night), and four hundred years of what it swallowed: silver 30-60, gold 3-8.
- **Dishes (14 Dec):** *undertaker hakarl* (raw: its flesh buried and cured for months, hung to dry, cut in pale cubes
  on toothpicks with a glass of clear spirit) and *thrice-boiled undertaker* (cooked, also on a stove: boiled in three
  changes of water and served in the clear third water with dill). The hakarl gives its eater a stomach nothing can
  poison for a day (`OS_PitUndertakerStomach`: toxic resistance +0.4); the thrice-boiled flesh something of its four
  hundred years (`OS_PitUndertakerYears`: immunity gain speed +0.25).
- **Built (14 Dec, cloud):** `Undertaker` in `PitUndertaker.cs`. Art `tools/cesspit-art/art_undertaker.py`.

### 27. Old Fourlegs — the brine lake

- **What it is:** a coelacanth the size of a boat. It is steel-blue flecked with white, armoured in heavy old scales,
  with a three-lobed tail and a great eye that shines back green-gold. Under it are four fleshy lobed fins it walks on
  like legs. It has lain in the brine lake, which keeps whatever lies in it, since before there were fish with jaws
  worth the name, and the lake's salt has grown on its head and down its back like a crown. The lake's coelacanths are
  its kind. Divers call it Old Fourlegs.
- **Why it comes:** a natural leviathan, not summoned. It comes by itself while divers are at the brine lake, 0.01 a
  check. It comes sooner when they take what the lake has kept (a pickled seal, the picklers' crocks, the salt rakings
  or a salt pillar: 1). It comes soonest when they kill its kind (a coelacanth: 2). At 6 (4 once it has been driven
  off), the omen.
- **Omen:** the mirror of the lake shivers with nothing touching it. The brine shrimp sink, the goblin sharks go off
  into the dark, and far out on the floor under the brine something heavy walks, four steps and a pause, coming to the
  shore.
- **How it moves, the walk:** when a diver is within 4.5 or more than 17 off, it rears up on its four fins and walks at
  them. Three footfalls fall toward the diver, left and right, 35 apart from 100 (blunt 8-13, a stun of 35; a disc of
  2). It ends where the last foot fell. Step off its line, or between its feet.
- **Moves:**
  - *The brine spew* (a diver within 13, three times in five): it gulps the lake and spews it. Three lanes 11 long are
    fanned at the diver, then four more in the gaps between them and outside them, 50 apart from 100. Enraged, the
    first three come again. Burn 6-10 and a stun of 20, and the brine pickles: toxic buildup +0.05. Stand in a gap,
    then step into the lane just spent.
  - *The salt crust* (otherwise): salt crystals grow up out of the floor round the diver in a lattice 3 apart, the
    middle and the four corners first, then the four edges 50 later, from 110. Enraged, a ring of eight 6 out comes
    after. Cut 7-11, a stun of 30. Stand on an edge, then a corner.
- **Signature, the lake turns over:** seven long waves of brine, 2 wide and 22 long, roll across the diver side by
  side. Every other wave breaks first, from 140, and the rest 70 later (burn 7-12, a stun of 30, and the brine
  pickles). Stand in a wave that has not broken, then step into the one that just has. Enraged, the lake turns over
  twice, the second time square across the first. At its last stand the salt grows up under the divers as it does.
- **Volley:** a trail, *the brine follows your feet*. **Desperation:** ripples, *the lake overflows*. **Surge:** *it
  rears up on its four fins and walks straight through you*. **Brood:** it slaps the floor with its four lobed fins,
  and the things of the brine lake come up out of the dark water to it.
- **Fights to the end:** it is provoked as it comes, so it never leaves.
- **Leaves:** the salt crown off its head (`OS_PitFourlegsCrown`: a shell of its scaled hide grown with tall white salt
  crystals like the points of a crown, on a dark block; beauty 22; the trophy of its trophy night), and what the lake
  had kept in it: silver 25-50 and jade 6-12.
- **Dishes (14 Dec):**
  - *Fourlegs rollmops* (raw): its fillets cured for a week in its own lake's brine and rolled round onion on picks.
    The brine keeps its eater for a day as it keeps everything (`OS_PitFourlegsKept`: hunger rate x0.6).
  - *Potted fourlegs* (cooked, also on a stove): a side cooked a whole day in its own oil, sealed in a pickler's crock
    under it, and spread on dark bread. It puts four feet under its eater for a day (`OS_PitFourlegsFooting`: Moving
    +0.12).
- **Built (14 Dec, cloud):** `Fourlegs` in `PitFourlegs.cs`. Art `tools/cesspit-art/art_fourlegs.py`.

### 28. The Widower — the sponge cathedral

- **What it is:** a basket shrimp the size of a cart. It is pale and glassy, so its slow pink heart and dark gut show
  through it, with long white feelers trailing back over it, a saw-toothed rostrum and two great black eyes on stalks.
  The cathedral's basket shrimp live inside the glass sponges two by two: let in small, too big to leave once grown,
  together for life. This one's sponge was the greatest in the cathedral. Its mate is dead, and the sponge broke when
  it pushed its way out, and the broken lattice of glass has grown into its shell and trails off its back like a veil.
  It walks up and down the nave. Divers call it the Widower.
- **Why it comes:** a natural leviathan, not summoned. It comes by itself while divers are in the cathedral, 0.01 a
  check. It comes sooner when they break what was its home's (a fallen sponge, the glass rope sponges, or the coins out
  of the shell rosettes on the crossing: 1). It comes soonest when they kill a basket shrimp, which live in pairs as it
  did (2). At 6 (4 once it has been driven off), the omen.
- **Omen:** the hum of the sponges stops, though the water still moves through them. In every sponge the pair of basket
  shrimp inside goes still, pressed together, and far down the nave something pale walks up it with a veil trailing.
- **How it moves, the tail-flip:** it keeps its distance. A diver within 5 and it flicks its tail and shoots 11
  straight back away from them, down a lane its veil cuts (cut 6-10, a stun of 20), onto a landing disc of 2.2 (blunt
  8-13, a stun of 35), from 90. A diver more than 18 off and it flips at them instead, down the lane and onto them. It
  ends where it landed. Get off its line.
- **Moves:**
  - *The lattice* (a diver within 13, three times in five): the lattice of its old home drawn round the diver in
    glass. Four lanes 18 long and 3 apart run side by side with the diver in the square between, from 110, then four
    more square across them 55 later. Cut 6-10, a stun of 25. Stand in a square. Enraged, the whole lattice comes again
    half a square over: move half a square.
  - *The needles* (otherwise): it shakes its veil and glass needles fly out of it every way, twelve spokes 14 long,
    then twelve between them 50 later, from 100. Enraged, the first spokes come again. Cut 5-9, a stun of 20. Stand
    between two spokes, then step into one spent.
- **Signature, the basket closes:** the walls of a glass basket close in on the diver, five rings 1.6 thick from 11
  across, each 45 after the last from 140, and last the middle (cut 7-12, a stun of 30). Step out through the ring that
  has just closed, before the next. Enraged, the basket opens again after, ring outside ring from the middle: step in
  through the ring just spent. At its last stand the lattice is laid over it as well.
- **Volley:** a fan, *the glass needles fly*. **Desperation:** a spiral, *the whole basket turns*. **Surge:** *it
  flicks its tail and shoots straight through you, its veil cutting*. **Brood:** it rattles the glass veil on its back,
  and the things of the sponge cathedral come out from between the pillars to it.
- **Fights to the end:** it is provoked as it comes, so it never leaves.
- **Leaves:** its veil (`OS_PitWidowerVeil`: the broken glass basket on a dark wooden stand, and inside it the two
  little cast shells of a pair of basket shrimp; beauty 22; the trophy of its trophy night), and what was caught in its
  veil: silver 20-40, gold 3-6 (a ring among it), glass spicules 10-20.
- **Dishes (14 Dec):**
  - *Widower amaebi* (raw): its tail peeled cold and laid in pairs over two mounds of rice with its pink roe. Its eater
    is warm towards everybody for a day, as if they had somebody to go home to (`OS_PitWidowerWarm`: SocialImpact +0.2).
  - *Fried widower heads* (cooked, also on a stove): the heads, shell and all, dusted in starch and fried crisp as
    glass, in a kelp basket with lime and salt. Blades glance off its eater for a day (`OS_PitWidowerShell`:
    ArmorRating_Sharp +0.1).
- **Built (14 Dec, cloud):** `Widower` in `PitWidower.cs`. Art `tools/cesspit-art/art_widower.py`.

### 29. The Tongue — the black maw

- **What it is:** a tongue-biter isopod the size of a rowing boat. It is ivory-grey and plated like a woodlouse, pink and
  wet underneath, with a fringe of legs all down its length and two small dull eyes. The maw's little tongue-biters get
  into the mouths of fish, eat the tongue away and cling in its place for the rest of the fish's life. This one did it
  to the black maw itself, long ago: the maw has had no tongue of its own since, only this, lying in its throat and
  taking the first of everything that comes in. Divers call it the Tongue.
- **Why it comes:** a natural leviathan, not summoned. It comes by itself while divers are in the maw, 0.01 a check.
  It comes sooner when they take what the maw has had out of its mouth (the swallowed skiff, the bitten oars, the
  picked skeletons: 1). It comes soonest when they kill a tongue-biter, its kind (2). At 6 (4 once it has been driven
  off), the omen.
- **Omen:** the maw's warm breathing stops. The water hangs still between the teeth, then begins to pull gently
  towards the throat, the way water goes before a swallow, and in the throat something long and pale lifts itself.
- **How it moves, the roll:** it wants divers near. A diver more than 16 off, about one time in two, and it curls into
  a plated ball and rolls at them down a lane up to 18 long (blunt 9-14, a stun of 40, from 100), then glances off at
  50 degrees down a second lane 7 long, 30 later. It ends where it stopped. Get off both lines.
- **Moves:**
  - *The teeth meet* (a diver within 12, three times in five): rows of the maw's teeth come up on both sides of the
    diver along its line to them, 12 long, and close in, a row a side each 40 from 110: at 4.8, 3.2 and 1.6 out, then
    the middle. Bite 7-12, a stun of 25. Run out of the end of the rows. Enraged, a second bite across the first.
  - *The lick* (a diver within 22): it lashes the water with itself in a sweep, nine lanes 15 long round an arc of
    140 degrees, one every 18 from 100. Blunt 6-10, a stun of 30. Get behind it, or step over a lane already swept.
    Enraged, it sweeps back.
  - *The breath* (otherwise): the maw breathes out hot where the diver is, a puff on them and six round them 4.2 out,
    then six more 7 out between, 60 later, from 110. Burn 4-8, a stun of 15. Enraged, a third ring close in. Keep
    moving.
- **Signature, the maw swallows:** the teeth come up out of the floor in the maw's own curling rows, four arms of nine
  teeth each from it outwards, a tooth every 22 from 130 (bite 8-13, a stun of 30). Stand between two arms till they
  have passed. Enraged, the arms come up again turned half the way between: step into the spent rows. At its last stand
  the teeth meet on the diver as well.
- **Volley:** a fan, *the teeth it spits*. **Desperation:** a rain, *the roof of the mouth comes down*. **Surge:** *it
  curls into a ball and rolls straight through you*. **Brood:** it clicks all its legs at once against the floor of the
  throat, and the things of the black maw come out from between the teeth to it.
- **Fights to the end:** it is provoked as it comes, so it never leaves.
- **Leaves:** its husk (`OS_PitTongueHusk`: its shell curled into a plated ball as big as a barrel, on a low wooden
  cradle; beauty 20; the trophy of its trophy night), and what the maw swallowed and it kept: silver 20-40, steel 10-20
  (fish-hooks and chain), two or three of the maw's milk teeth.
- **Dishes (14 Dec):**
  - *Tongue nigiri* (raw): its tail meat in thick slices over rice, each tied with a band of nori. For a day its
    eater's tongue is silver (`OS_PitTongueSilver`: Talking +0.15).
  - *Maw ramen* (cooked, also on a stove): split and boiled in its own half-shell to a white broth, with noodles, a
    soft egg and a slab of the tail standing up like a tooth. For a day its eater eats like the maw
    (`OS_PitTongueAppetite`: EatingSpeed +0.4).
- **Built (14 Dec, cloud):** `Tongue` in `PitTongue.cs`. Art `tools/cesspit-art/art_tongue.py`.

### 30. The Groundskeeper — the drowned garden

- **What it is:** a decorator crab the size of the gardener's shed. Decorator crabs dress themselves in whatever grows
  round them, and this one has dressed itself in the drowned garden. Clipped topiary grows all over its back: a
  peacock, two balls and a little arch, with an urn lodged among them. The old sundial's bronze face is stuck on its
  carapace like a shield. Its two great claws open and shut like shears. It goes up and down the walks at night,
  clipping every hedge and bed back into shape, as it has since the gardeners drowned. Divers call it the Groundskeeper.
- **Why it comes:** a natural leviathan, not summoned. It comes by itself while divers are in the garden, 0.01 a
  check. It comes sooner when they take the garden apart (a topiary, an urn, the sundial: 1). It comes soonest when
  they kill a topiary puffer, which it clips (2). At 6 (4 once it has been driven off), the omen.
- **Omen:** from somewhere in the garden comes the snip, snip of shears. In the morning the topiary birds on the lawn
  have all been clipped fresh in the night.
- **How it moves, the scuttle:** a diver more than 17 off, about one time in two, and it scuttles sideways at them
  down a lane 16 long (blunt 9-14, a stun of 35, from 100). It ends where it stopped. The urns and clippings shaken
  off its back burst along the lane behind it 50 later, four of them (blunt 5-8, a stun of 20). Get off the lane and
  stay off it.
- **Moves:**
  - *The shears* (a diver within 9, three times in five): its claws snip across them in two long blades crossing in an
    X, then another X turned half between, 45 later, from 100. Cut 7-12, a stun of 25. Stand between the blades, then
    step into a spent one. Enraged, the first X again after.
  - *The parterre* (a diver within 20): square beds are laid round them in a checker five by five, the dark squares
    first, then the light ones 60 later, from 110. Blunt 5-9, a stun of 20. Stand on a light square, then step onto a
    dark one. Enraged, the dark ones again.
  - *The sundial* (otherwise): the shadow of its sundial goes round, one blade 16 long sweeping right round it in 16
    steps, one every 14 from 100. Blunt 6-10, a stun of 30. Keep ahead of it, or step over it once it has passed.
    Enraged, two shadows, one either side.
- **Signature, the maze:** hedges come up across the diver one row after another, seven rows sweeping over them from
  one side to the other, a row every 34 from 140. Each row has a gap in it somewhere different (cut 6-10, a stun of
  25): be in the gap of each row as it comes. Enraged, a second sweep across the first. At its last stand the shears
  snip on the diver as well.
- **Volley:** a fan, *the clippings fly*. **Desperation:** a cross, *every hedge at once*. **Surge:** *it scuttles straight through you, shears open*.
  **Brood:** it snaps its shears three times, and the things of the drowned garden come out from the beds to it.
- **Fights to the end:** it is provoked as it comes, so it never leaves.
- **Leaves:** its topiary (`OS_PitGroundskeeperTopiary`: the clipped peacock in its stone urn, on a plinth; the trophy
  of its trophy night), and what it had gathered into its garden: silver 20-40, steel 8-14 (old shears and trowels),
  gold 2-5.
- **Dishes (14 Dec):**
  - *Dressed groundskeeper* (cooked, also on a stove): its white and brown meat picked and dressed back in the shell
    with garden herbs. For a day its eater has green fingers (`OS_PitGroundskeeperFingers`: PlantWorkSpeed +0.25).
  - *Groundskeeper claw sashimi* (raw): the meat of its great claw, sweet and cold, in long strands over shaved ice.
    For a day the garden gives its eater more (`OS_PitGroundskeeperYield`: PlantHarvestYield +0.1).
- **Built (14 Dec, cloud):** `Groundskeeper` in `PitGroundskeeper.cs`. Art `tools/cesspit-art/art_groundskeeper.py`.

### 31. The Skyhorn — the aurora shelf

- **What it is:** a narwhal as long as a ship, slate grey mottled white like old ice. Out of its head grows a spiral
  tusk three men long that glows the green of the lights overhead, the aurora running up and down it in waves. It is
  the old bull of the narwhal pods, and the shelf is its. The watchers who camped on the shelf cut its tally on their
  stones, and the last line on every stone is the same: the horn came. Divers call it the Skyhorn.
- **Why it comes:** a natural leviathan, not summoned. It comes by itself while divers are on the shelf, 0.01 a check.
  It comes sooner when they rob the watchers' camp or break the floes (a tally stone, the light jars, a seal hole, a
  sledge, lit or not: 1). It comes soonest when they kill one of its narwhals (2). At 6 (4 once it has been driven
  off), the omen.
- **Omen:** the lights overhead go still, every curtain at once. From far off under the ice comes a long whistle, the
  sound narwhals make, but deeper than any narwhal. The pods go quiet and all turn one way.
- **How it moves, the breach:** a diver more than 17 off, about one time in two, and a pool of light 3.2 across
  gathers where they stand (blunt 10-15, a stun of 40, from 110). It dives and comes up there. A ring of ice bursts
  round it 40 later, from 3.4 to 5.6 out (frostbite 5-8, a stun of 25, chilled). Get out of the pool, and then not
  too far out.
- **Moves:**
  - *The tusk* (a diver within 10, three times in five): it lunges, its tusk a lance of light down a lane 18 long at
    them, from 90. Stab 10-16, a stun of 30. Step off the line. Enraged, two more lances 35 later, 20 degrees either
    side of the first.
  - *The curtains* (a diver within 22): seven long curtains of light come down round them, parallel, 2.6 apart: the
    odd ones, then the even ones 60 later, from 110. Frostbite 5-9, a stun of 25, chilled. Stand between two, then step
    into a spent one. Enraged, the odd ones again.
  - *The song* (otherwise): it sings, and the song goes out from it in four rings, 4 apart, one every 30 from 90. Blunt
    3-6, a long stun of 60. Step through each ring as it passes. Enraged, eight rings 2 apart, one every 15.
- **Signature, the corona:** the lights draw into a crown over the diver. Twelve rays strike down round them in a star
  (from 1.6 to 13 out, from 130), then another star turned half between 45 later. Then the heart of the crown comes
  down where they stood, 2.4 across (frostbite 6-10, a stun of 30, chilled). Get out between the rays and out of the
  middle. Enraged, a third star. At its last stand the tusk lunges as well.
- **Volley:** a trail, *the lights fall*. **Desperation:** ripples, *the whole song at once*. **Surge:** *it breaches
  straight up through you, tusk first*. **Brood:** it whistles long and low under the ice, and the things of the
  aurora shelf come out to it.
- **Fights to the end:** it is provoked as it comes, so it never leaves.
- **Leaves:** its tusk (`OS_PitSkyhornTusk`: upright in an iron shoe, still glowing faintly green deep in the spiral;
  the trophy of its trophy night), and the watchers' things it had broken through the ice for: silver 15-30, glass
  6-10 (the light jars), jade 2-4.
- **Dishes (14 Dec):**
  - *Seared skyhorn* (cooked, also on a stove): its dark loin seared hard at the edges and sliced thin, red in the
    middle, fanned on slate with radish and citrus soy. For a day its eater's aim is quick (`OS_PitSkyhornAim`:
    AimingDelayFactor -0.25).
  - *Skyhorn muktuk* (raw): its skin and the fat under it, cut raw in cubes on ice, the old food of the far north. For a
    day its eater hunts unseen, the way the watchers did (`OS_PitSkyhornStealth`: HuntingStealth +0.3).
- **Built (14 Dec, cloud):** `Skyhorn` in `PitSkyhorn.cs`. Art `tools/cesspit-art/art_skyhorn.py`.

### 32. The Sounder — the unbottom

- **What it is:** a hadal snailfish as long as a ship, the deepest of all fish grown to the size of the deepest water.
  It is soft and pink and half see-through, so that its spine shows through it like a string of beads, and its slow
  heart, and the last things it swallowed. It has no scales, a great soft tadpole's head with eyes like pinheads, a
  sucker disc under its chin and a long tail fringed all round with fin. The surveyors who came down to find the
  bottom of the unbottom let their leads down on thousands of fathoms of line, and one day a lead came back up sucked
  clean, the line slimed pink. What their soundings found instead of a floor, divers call the Sounder.
- **Why it comes:** a natural leviathan, not summoned. It comes by itself while divers are in the unbottom, 0.01 a
  check. It comes sooner when they take the surveyors' things or break the floor (a sounding reel, a survey stake, a
  risen lead, a lifted slab: 1). It comes soonest when they kill one of its snailfish (2). At 6 (4 once it has been
  driven off), the omen.
- **Omen:** every line left hanging down the holes goes taut at once, singing, and then slack. A moment after, the
  floor under the divers gives a finger's breadth and holds, as if something underneath had let go of it.
- **How it moves, the fall:** a diver more than 17 off, about one time in two, and the floor round them gives way in
  five holes, one every 26 from 100, each 2 across, scattered up to 6 from them (blunt 7-11, a stun of 30). It comes
  up through the last hole, drawn pink. Watch where the holes go and keep off the last.
- **Moves:**
  - *The pressure* (a diver within 9, three times in five): the weight of the water closes on them in five rings, from
    11 out to close in, one every 28 from 100 (blunt 5-9, a stun of 40). Step out across each ring after it passes.
    Enraged, a second closing after the first.
  - *The leads* (a diver within 22): the surveyors' leads come down on their lines in a row across the diver, 24 long,
    one every 12 from one end to the other, then a row across that (blunt 8-12, a stun of 30). Keep moving off the
    line. Enraged, both rows at once, a cross.
  - *The depths* (otherwise): holes open all round it, ten a wave, out to 14, three waves 55 apart from 110, and one
    under the diver a moment late in each (blunt 4-8, a long stun of 50). Read each wave and stand where it is not.
    Enraged, a fourth wave.
- **Signature, the next floor:** the floor round the diver gives way all at once, a grid of holes seven by seven, 2.5
  apart, but for three places, from 150 (frostbite 6-10, a stun of 35, chilled by the deep water under). Get onto one
  of the three. Enraged, the floor goes again 90 later with three new places. At its last stand the pressure closes
  on the diver too.
- **Volley:** a fan, *the floor drops away*. **Desperation:** a cross, *every lead at once*. **Surge:** *the floor
  goes from under you and it comes up through the hole*. **Brood:** it lets the floor go under itself for a moment,
  and the things of the unbottom come up out of the holes to it.
- **Fights to the end:** it is provoked as it comes, so it never leaves.
- **Leaves:** the last lead it swallowed (`OS_PitSounderLead`: a bell of lead still on its tarred line, sucked shining
  clean, the print of a sucker pink in its tallow cup; the trophy of its trophy night), and what was in it: silver
  15-30, steel 10-16 (the surveyors' leads and reels), uranium 1-2 (off the sunk slabs).
- **Dishes (14 Dec):**
  - *Sounder aspic* (cooked, also on a stove): its flesh simmered down into its own clear jelly and set cold in a mould
    with slivers of its meat and skin, turned out and sliced. For a day its eater sleeps as deep as the unbottom
    (`OS_PitSounderSleep`: RestRateMultiplier +0.25).
  - *Sounder sashimi* (raw): its flesh so soft and clear you can read through it, cut thick and laid on chilled slate
    with salt and oil before it melts. For a day whatever its eater digs out of the rock gives more
    (`OS_PitSounderYield`: MiningYield +0.15).
- **Built (14 Dec, cloud):** `Sounder` in `PitSounder.cs`. Art `tools/cesspit-art/art_sounder.py`.

### 33. The Road-Mother — the leviathan's road

- **What it is:** the oldest of the black-and-gold serpents that pass along the road at night, and the one that wore
  it. She is so long that nobody has seen both ends of her at once. Her scales are the size of doors, black ridged
  with gold and worn smooth as paving underneath; a mane of gold fins runs down her back like a banner, and her head
  is like a ship's prow with eyes the colour of lamps. The hunters came down to the road for her with blinds and
  chained hooks. Divers call her the Road-Mother.
- **Why it comes:** a natural leviathan, not summoned. She comes by herself while divers are on the road, 0.01 a
  check. She comes sooner when they take the hunters' things or her shed scales (a shed scale, a chained hook, a
  hunters' blind, lit or not, or the gizzard stones: 1). She comes soonest when they kill one of her serpents (2). At
  6 (4 once she has been driven off), the omen.
- **Omen:** every groove worn in the road's floor begins to hum, too low to hear, and the bones beside it rattle. Far
  off down the road, both ways at once, two lamps.
- **How it moves, the pass:** a diver more than 18 off, one time in two, and she comes along the road at them: a lane
  4.8 wide from her through where they stand and 12 beyond, from 110 (blunt 12-18, a stun of 40). She is at the far
  end of it. Get off the road's line.
- **Moves:**
  - *The coils* (a diver within 10, three times in five): the coils go out from her in a spiral, two arms (three
    enraged), thirteen places an arm from 2.5 to 15 out, one every 9 from 90 (blunt 6-10, a stun of 30). Turn with the
    spiral, not across it.
  - *The scales* (a diver within 24): her loose scales fly in fans, seven lanes over 72 degrees, three waves 40 apart
    from 90, each wave turned half a gap (cut 6-10, a stun of 20). Step into the gap, and again. Enraged, a fourth wave.
  - *The wake* (otherwise): walls of churned water close on the diver from both sides, 26 long, from 13 out, 3.2 in
    every 30 from 100 (blunt 5-9, a stun of 35). The middle is safe. Enraged, the middle goes last of all.
- **Signature, the whole road:** every groove along the road's line comes alive at once, thirty strides long and
  thirty across, 2.5 apart, but for one, from 150 (blunt 10-15, a stun of 45). Find the quiet groove. Enraged, again
  90 later with another groove quiet. At her last stand the coils go out from her too.
- **Volley:** a fan, *her scales fly*. **Desperation:** a spiral, *every coil at once*. **Surge:** *she comes along the
  road through you, lamps first*. **Brood:** she hums down the length of her road, and the things that follow the
  leviathans come along it to her.
- **Fights to the end:** she is provoked as she comes, so she never leaves.
- **Leaves:** one of her scales, the size of a door (`OS_PitRoadMotherScale`: stood on its edge in an iron cradle,
  still humming; the trophy of her trophy night), and what the hunters lost to her: silver 20-40, gold 4-8 (off her
  scales), steel 8-14 (their hooks and chains).
- **Dishes (14 Dec):**
  - *Road-mother roast* (cooked, also on a stove): a round of her tail roasted on its ring of bone, the gold-ridged
    scales left on to crackle, carved at the table. For a day its eater enjoys whatever they do more
    (`OS_PitRoadMotherJoy`: JoyGainFactor +0.3).
  - *Road-mother tartare* (raw): her dark flesh chopped with capers and onion, mounded in one of her small scales with
    a raw yolk. For a day animals take to its eater (`OS_PitRoadMotherTame`: TameAnimalChance +0.15).
- **Built (14 Dec, cloud):** `RoadMother` in `PitRoadMother.cs`. Art `tools/cesspit-art/art_roadmother.py`. With
  her, every natural layer has its leviathan.

## The summoned

Some leviathans do not come on their own. They are called, the way a boss is in a game of hidden altars and dropped
sigils: by doing something deliberate on their layer. The layer hints at it, in notes left lying about (one page at a
time, each read by a diver walking up to it: `PitLoreNotes.cs`, a reusable registry of books, the pages a colony has
read kept in `PitLeviathans.loreRead`), or in what is drawn and carved there. They fight like a bullet hell: they rarely
touch a diver themselves, and they fill the floor with patterns, every shot of which is warned before it lands, so a
diver who watches the floor and keeps moving takes nothing.

### 34. The Bloodletter — the beating heart (the first below the unbottom)

A leech the length of a barge, fastened somewhere on the great heart and feeding on it: soft, ringed and heavy,
olive-black striped orange down its back, a ruffled frill along its flanks, a tail sucker as wide as a cart wheel and a
head sucker opening on three white jaws in a Y. The physicians came down to take it off the heart; their bags, leech
jars, listening trumpets and stitches are what the layer is furnished with.

- **Why it comes:** by itself while divers are on the heart; sooner when they take the physicians' things (a
  physician's bag, a leech jar, a listening trumpet, the tin hearts); soonest when they kill the bloodworms that feed
  with it. Omen: the beat quickens, and the clots come up through the floor and stay up.
- **The beat:** everything it does lands on the heart's beat (60 ticks; 42 enraged). Learn the beat, step between.
- **The loop:** far off, it reaches sucker first through where the diver stands and pulls itself after (bite). Every
  bite it lands, it feeds and heals a little.
- **Lub-dub:** near, rings go out from it two to a beat, each with one gap that turns a little each beat.
- **The bleed:** further, a cross of open veins through the diver, turning on every beat.
- **The clots:** far, a chequerboard round the diver, black squares then white, on the beat.
- **Signature, the heart stops:** a long still moment, then ring on ring out from it, but for one quiet ring; enraged,
  again with another; at its last stand lub-dub too. Volley: the clots follow you. Last stand: the heart starts again.
- **It fights to the end.**
- **Dishes:** bloodletter black pudding (cooked; BloodPumping +0.15 for a day) and bloodletter carpaccio (raw; bleeds
  half as fast for a day).
- **Slain:** its jaws on a brass stand (OS_PitBloodletterJaws), medicine, herbal medicine and silver.

### 35. The Shusher — the drowned library

A silverfish the length of a tram, living in the stacks and eating the books: flat and tapering, scaled in overlapping
silver that rubs off like dust, two long bristled feelers ahead, three long ringed tail filaments behind, and three pairs
of little fan fins where a silverfish has legs, with a fringe of fin down both flanks. It cannot bear a sound. The
librarians came down to drive it out; their reading desks, ledger desks, card catalogues and book trolleys are what the
layer is furnished with.

- **Why it comes:** by itself while divers are in the library; sooner when they take the librarians' things (a reading
  desk, a ledger desk, a card catalogue, a book trolley); soonest when they kill the page lice that eat the books with
  it. Omen: every book on every shelf opens and its pages turn by themselves, and from the stacks a long hiss.
- **The dart:** far off, it darts as a silverfish does, too fast to see: a lane straight through the diver and on, then a
  second back across at an angle, and it is at the end of the second (cut).
- **Loose pages:** near, pages whirl out from it in a spiral of two arms (three enraged): papercuts. Step between.
- **The shush:** within earshot, a fan of hiss towards the diver, every ray but one; the hiss barely hurts but hushes
  (a long stun). Find the quiet ray. Enraged, a second fan.
- **The stacks fall:** otherwise, aisles side by side across the diver, every other one coming down, then the others,
  three times (four enraged). Step into the aisle left standing.
- **Signature, the stacks come down:** every aisle in the reach, parallel, comes down in a wave rolling out from it, but
  for one aisle left standing; enraged, a second wave crosswise. At its last stand, loose pages too. Volley: the pages
  fly. Last stand: the whole library falls.
- **It fights to the end.**
- **Dishes:** shusher silver tempura (cooked; GlobalLearningFactor +0.3 for a day) and shusher sashimi (raw;
  MentalBreakThreshold -0.08 for a day).
- **Slain:** its three tail filaments in a brass inkstand like quills (OS_PitShusherQuills), silver, gold beads (the gilt
  it ate off the spines) and a book or two.

### 36. Old Midnight — the drowned clockworks

A chambered nautilus as big as a bandstand whose shell has grown into the face of a clock: ivory, ringed in brass,
banded at its rim with a nautilus's brown flames, twelve hour marks and a thirteenth crowded in red between the twelve
and the one; out of its aperture a leathery hood, a pinhole eye, a bundle of pale ringed arms, and two arms grown longer
than the rest, stiff and black, with a clock hand's spade and ring at each tip. It keeps the clockworks' time.

- **Why it comes:** by itself while divers are in the clockworks, faster between eleven at night and one in the
  morning; sooner when they take the clock's own parts (a winding key, a pendulum bob, an hour bell, a driving weight:
  they stop the clock); soonest when they kill the tick crabs that keep the seconds. Omen: every hour bell in the
  clockworks strikes thirteen.
- **The escapement:** far off, it comes on in jerks, four ticks along the line to the diver, each landing hard (blunt,
  a short stun), and it is at the last. Step off its line between the ticks.
- **The hands:** near, its hour hand and minute hand sweep round it, the minute hand long and fast, the hour hand short
  and slow (cut). Stay ahead of the minute hand, or get inside it. Enraged, the minute hand goes the other way.
- **The pendulum:** a long bob swings across the diver, back and forth, six times (blunt, a stun). Time it and step
  through behind it.
- **The chime:** rings of sound out from it one after another, every other one (a long stun: deafened). Stand between.
- **Signature, midnight strikes:** twelve hours struck round it one by one, clockwise, each a lane out from it, so that
  the gap goes round like a hand: follow it. Enraged, thirteen, and a second count the other way. At its last stand,
  the chime too. Volley: the seconds follow you. Last stand: every bell at once.
- **It fights to the end.**
- **Dishes:** old midnight braised in its own chamber (cooked; WorkSpeedGlobal +0.15 for a day) and midnight sashimi
  (raw; rest falls 30% slower for a day).
- **Slain:** the face of its shell in a brass frame, its two black arms pinned across it as hands (OS_PitMidnightDial),
  and what it had swallowed of the clockworks: steel, gold, components.

### 37. Old Blue — the drowned kitchen

A lobster as long as a cart, the one that got out of the pot: blue-black and speckled all over the way a live lobster
is, but scalded red down one side and along its cutter claw, where the water was already on the boil when it went over
the rim. A crusher claw like an anvil, a cutter claw like a cleaver, long red feelers, a fan of a tail. It has lived
among the kitchen's pots ever since, and has never forgiven a cook.

- **Why it comes:** by itself while divers are in the kitchen, faster in the dinner rush (18:00 to 21:00); sooner when
  they take the kitchen's things (a stockpot, a prep table, a plate rack: the pots are being got ready); soonest when
  they kill the cleaver prawns, its own kind. Omen: every pot in the kitchen comes to the boil at once, and the lids
  rattle.
- **The tail-flip:** far off, it flips at the diver the way a lobster flips, all at once along a lane through them and
  past, and it is at the end (blunt, a stun). Step off the lane.
- **The claws:** near, the crusher comes down where the diver stands (blunt, a long stun) and the cutter snaps just
  ahead of where they are going (cut), three pairs (four enraged), each turned. Keep moving, not in a straight line.
- **The lids:** a fan of five spinning lanes at the diver, three volleys (four enraged), each turned a little. Find the
  gap.
- **The boil:** rings of scalding water out from it, every other one (burn). Stand between them.
- **Signature, boiling over:** every pot round the diver boils over, eight splashes in a ring about them one after
  another and then the spot (burn): keep moving round the other way. Enraged, a second, wider ring the other way round.
  At its last stand, the boil too. Volley: the lids fly. Last stand: everything on the stove boils over.
- **It fights to the end.**
- **Dishes:** old blue thermidor (cooked; CookSpeed +0.3 for a day) and old blue odori (raw; ArmorRating_Blunt +0.15
  for a day).
- **Slain:** its crusher claw mounted on a copper pot lid (OS_PitOldBlueClaw), and what had settled in its gut from the
  kitchen: steel (pot handles, spoons), silver (the good cutlery), a lavish meal or two.

### 38. The Last Express — the drowned railway station

An oarfish as long as a train, that runs the drowned lines at night: a ribbon of a fish, silver and soot-black, its
flanks marked off in long panels like carriages with a lit window in each where its photophores burn, a crimson crest
of dorsal rays the whole length of it like a funnel's smoke, and on its blunt black head a lamp, the lure of a deep-sea
fish grown into a headlamp, over a jaw of teeth set like a cowcatcher. It still keeps the timetable. (The station's rare
comb-jelly chain is the night mail; this is the express.)

- **Why it comes:** by itself while divers are in the station, more at night and most at the mail hour (midnight to
  2:00); sooner when they take the mail sacks or luggage trolleys (the mail is being got ready); soonest when they kill
  the coal eels of the bunkers, which keep its fire. Omen: the departure board clacks over, every line of it, to one
  train, THE LAST EXPRESS, ALL STATIONS, ON TIME, and a whistle comes up out of the tunnel.
- **The express:** far off, it runs at the diver the whole length of it at once along a lane through them and 8 past
  (blunt, a stun), and it is at the end. Enraged, its carriages follow it down the same lane a moment later. Get off the
  line, and stay off.
- **The mailbags:** near, six sacks off the hooks (eight enraged), the first where the diver stands and the rest
  scattered round them (blunt). Keep moving.
- **The other lines:** six parallel lanes across the diver, one left empty, fired one after another from one side to
  the other (blunt). Stand on the empty line. Enraged, a second pass with the empty line moved.
- **The whistle:** four rings of sound out from it (six enraged), wide apart and quick (blunt, a long stun). Stand
  between them.
- **Signature, the last train:** four waves of seven lines across the diver from alternate ends, each wave leaving one
  line empty, the empty line moving over one each wave: step across with it. Enraged, a crossing set the other way
  after. At its last stand, the whistle too. Volley: it runs the line. Last stand: every line in the station runs at
  once.
- **It fights to the end.**
- **Dishes:** last express kabayaki (cooked; MoveSpeed +0.4 for a day) and last express usuzukuri (raw; Sight +0.1 for
  a day).
- **Slain:** its headlamp, still faintly burning, mounted on the station's enamel name board (OS_PitLastExpressLamp; it
  glows), and what had settled in its gut from the station: steel (rail chairs, buffers), silver (the mail's postal
  orders), components (the signal box's).
- **Built (14 Dec, cloud):** `LastExpress` in `PitLastExpress.cs`. Art: `tools/cesspit-art/art_lastexpress.py`.

### 39. The Old Light — the drowned lighthouse

A giant squid as tall as the drowned lighthouse's tower, that stands up on its arms among the rocks: its mantle banded
red and white like the tower, its fins spread at the tip like the lantern room's roof, and under them one great eye
ringed in glass like a Fresnel lens, the lamp lit in it. When it turns its eye, its beam sweeps the rocks. It has kept
the light since the light went under. (The lighthouse's wrecker anglers are the false lights it hunts.)

- **Why it comes:** by itself while divers are on the layer, more at night and most in the hours a keeper lit the lamp
  (18:00 to 21:00); sooner when they take the oil cans or lantern panes (the light is being let go out); soonest when
  they kill the wrecker anglers, the false lights only it may kill. Omen: the dead lamp at the top of the drowned tower
  turns once, all the way round, and a beam goes out past every diver on the layer.
- **The sweep:** a diver further than 9, three times in five: its eye turns and the beam sweeps through a 140° arc
  (220° enraged) centred on the diver, a lane out from it every 10°, one after another (burn, a short stun). Get behind
  where it started, or close in under it.
- **The wreckers' lights:** a diver within 12, three times in five: nine false lights in a ring of 5 round the diver,
  one dark, and a moment later the rocks under the diver (blunt). Wait for the ring, then out through the dark one.
  Enraged, a second, wider ring after, its dark light elsewhere.
- **The foghorn:** five rings of sound coming in from 19 towards it, slow and wide (blunt, a long stun). Step out across
  each as it passes.
- **Signature, the light is lit:** two beams (three, then four, at the later phases) evenly spaced, a full turn about it,
  a step every 6 ticks: walk round with the dark between them. At its last stand the foghorn too.
- **Volley:** "the lens throws its light", a fan (burn). **Desperation:** "the lamp turns and turns", the spiral (burn).
- **It fights to the end.**
- **Dishes:** old light ikayaki (cooked; rest falls at 0.6 for a day, the night watch) and old light ika somen (raw;
  Sight +0.12 for a day, its eye).
- **Slain:** its lens on a brass lamp stand, still lit a little (OS_PitOldLightLens; it glows), and from its gut steel
  20-40, silver 20-40 and chemfuel 20-40 (the lantern frame, the keeper's brass and plate, lamp oil).
- **Built (14 Dec, cloud):** `OldLight` in `PitOldLight.cs`. Art: `tools/cesspit-art/art_oldlight.py`.

### 40. The Knell — the field of bells

A jellyfish whose bell is a vast old cast-iron diving bell, domed and riveted in bands, green with verdigris and red with
rust, three portholes in it lit a faint drowned green where the crew's air is still trapped; under the rim a frill of
oral arms and a ring of long tentacles trailing like bell ropes, old chains and an air hose tangled in them, and hanging
out of the middle its clapper, a knot of stinging flesh as big as a man. When it moves, it rings. (The field's bell
ringers, the grouper that knock the bells at night, ring for it.)

- **Why it comes:** by itself while divers are on the layer, more at night and most at the three hours the bells were
  rung for (six, noon and six); sooner when they strip the diving bells or upright bells (its own kind); soonest when
  they kill the bell ringers. Omen: every bell on the field rings once, by itself, at the same moment, and is still.
- **The toll:** a diver within 11, three times in five: four rings of sound going out from it one after another (five
  enraged; blunt, a long stun). Step out across each as it passes, or get out past the last.
- **The changes:** a diver within 20, three times in five: six places in a row across the diver, rung in the plain hunt,
  each struck once a change and the order shifting every change, three changes (four enraged; blunt, a short stun).
  Watch the order; stand where the stroke has just been.
- **The bell comes down:** otherwise: one of the field's old bells on its chain on the diver (blunt, a stun), the shock
  going out round it a moment later. Enraged, two more either side, one after the other.
- **Signature, nine tailors:** nine strokes, each a ring of six ropes of sound (seven, then eight, at the later phases)
  straight out from it, each turned half a gap from the last, so the safe places swap: step sideways between them. At
  its last stand the toll too.
- **Volley:** "the bell ropes follow you", a trail (blunt). **Desperation:** "every bell on the field comes down", the
  rain (blunt).
- **It fights to the end.**
- **Dishes:** knell nabe (cooked; mental break threshold -0.06 for a day, the bell's long hum) and knell kurage (raw;
  move speed +0.3 for a day, the beat).
- **Slain:** its clapper, cured hard, in a little oak bell frame (OS_PitKnellClapper), and from inside the bell steel
  30-50, gold 5-12 and components 2-4 (its iron, the crew's rings, the air pump).
- **Built (14 Dec, cloud):** `Knell` in `PitKnell.cs`. Art: `tools/cesspit-art/art_knell.py`.

### 41. The Showcase — the upturned aquarium

A hermit crab the size of a cart living in the aquarium's great show tank for a shell: a long glass tank in a green
brass frame, tipped on its side with the open top to the front and cracked across one corner, half full of water, with
weed, a little painted castle and goldfish inside. Out of the open end come its stalked eyes, its red-and-white banded
legs, a little cutting claw and one huge orange crusher claw. The keepers' plate on the frame says THE STAR OF THE
COLLECTION. (The gawpers, the crowds of fish that drift along the glass looking in, are its audience.)

- **Why it comes:** by itself while divers are on the layer, more at the keepers' feeding times (ten and three); sooner
  when they take apart the dry tanks or the feed carts; soonest when they kill the gawpers (when the audience thins, it
  comes out to see why). Omen: every pane of glass in the aquarium creaks at once and every lamp in the dry rooms
  flickers.
- **The shards:** a diver within 10, three times in five: a fan of seven glass lanes at the diver, then a second fan
  offset by half a gap (a third enraged; cut, a short stun). Stand between the first fan's lanes, then step into where
  they were.
- **Feeding time:** a diver within 20, three times in five: a five-by-five chequer of flakes round the diver, and its
  goldfish boil up after them, the dark squares and then the light (and the dark again enraged; cut, a stun). Stand on a
  light square, then step to a dark one.
- **The crusher:** otherwise: the great claw reaches along the floor at the diver (a lane, blunt) and snaps shut where
  they were a moment later (cut, a long stun). Enraged, it reaches twice, the second to one side.
- **Signature, closing time:** the lights go out down the aisles: eleven lanes across the floor parallel to the line to
  the diver, the odd ones and then the even ones, four times (five, then six, at the later phases). Step sideways from one
  to the next. At its last stand the shards too.
- **Volley:** "the glass flies", a fan (cut). **Desperation:** "every tank in the aquarium breaks at once", the cross
  (cut).
- **It fights to the end.**
- **Dishes:** showcase kani korokke (cooked; social impact +0.2 for a day, the star of the collection) and showcase kani
  sashimi (raw; sight +0.12 for a day, through clean glass).
- **Slain:** the little painted castle from its tank, in a brass-framed case on a stand (OS_PitShowcaseCastle), and from
  the gravel steel 20-35, silver 40-80 and components 1-3 (the brass frame, the coins thrown in for luck, the pump).
- **Built (14 Dec, cloud):** `Showcase` in `PitShowcase.cs`. Art: `tools/cesspit-art/art_showcase.py`.

### 42. The Old Soak — the drowned bathhouse

A walrus the size of a boat that has soaked all its life in the bathhouse's hottest pool: its hide scalded pink and
folded in great wrinkles, steam coming off it, two long yellow tusks, a bristling moustache, little bloodshot eyes, and a
bathhouse towel striped green and white stuck across its back for good. It does not like to be disturbed in its bath.
(The doctor fish, the little fish that nibble the dead skin off its scalds, are what it cannot do without.)

- **Why it comes:** by itself while divers are on the layer, more while the pools are hot (ten to four); sooner when they
  take apart the lockers or the slipper baths; soonest when they kill the doctor fish. Omen: every pipe in the bathhouse
  knocks at once, a run of knocks going away into the dark, and the water in every pool rises a hand's breadth.
- **The gratings:** a diver within 11, three times in five: it bellows and steam comes up through the gratings round it
  in five rings, the odd ones and then the even (and the odd again enraged; burn, a short stun). Stand in a gap, then
  step into where the last ones were.
- **The belly flop:** a diver within 22, three times in five: it comes down on the diver (a disc, blunt, a long stun)
  and the wave runs out round where it landed (a ring, blunt). Enraged, it flops twice, the second to one side.
- **The tusks:** otherwise: both tusks rake along the floor at the diver (two lanes side by side, cut) and then it hooks
  down the middle between them (a third lane, cut). Enraged, a second rake, turned a little. Stand between the tusks,
  then get out before the hook.
- **Signature, the pipes knock:** scalding water bursts along the floor in a grid round the diver, nine rows and then
  nine columns, shifting half a gap every other pair, four times (five, then six, at the later phases). Stand in a
  square, and move. At its last stand the gratings too.
- **Volley:** "the hot water runs", a trail (burn). **Desperation:** "every pool in the bathhouse boils over at once",
  the ripples (burn).
- **It fights to the end.**
- **Dishes:** old soak nabe (cooked; immunity gain speed +0.15 for a day, warm right through) and old soak sashimi (raw;
  pain shock threshold +0.1 for a day, thick-skinned).
- **Slain:** its tusks crossed on a square of the bathhouse's wave tiles (OS_PitOldSoakTusks), and from the bottom of its
  pool steel 25-40, cloth 30-60 and silver 30-60 (the pipes, the towels, the coins out of the lockers).
- **Built (14 Dec, cloud):** `OldSoak` in `PitOldSoak.cs`. Art: `tools/cesspit-art/art_oldsoak.py`.

### 43. The High Diver — the drowned lido

A devil ray wider than the lido's top diving board is long: deep sea blue above with the black T of a lane marking down
its back, chlorine white below, its two horn fins curled forward either side of its mouth, a whip of a tail. It went off
the top board the day the town went under and has been going off it ever since, and it does not like to be watched.
(The lengths mackerel, the shoal that swims lengths of the empty pools, are the ones it swims with.)

- **Why it comes:** by itself while divers are on the layer, more at midday (eleven to three), when the sun would have
  been on the water; sooner when they take apart the sun loungers or the turnstiles; much sooner if they take apart the
  diving board itself; soonest when they kill the lengths mackerel. Omen: the top board twangs with nobody on it, every
  lane rope in the pool draws taut at once, and the lengths mackerel stop dead and scatter.
- **The downstroke:** a diver within 10, three times in five: both wings come down and the water is driven down under
  it (a disc of 5 round it, blunt, a stun) and then out (a ring from 5 to 9, blunt). Enraged, the disc again after the
  ring. Get clear of it, then come back in under it.
- **The skip:** a diver within 26, three times in five: it skims like a flat stone, touching down three times in a line
  through the diver (discs, blunt, a stun), each a beat after the last; enraged, two more, zigzagging. Step out of the
  line, sideways.
- **The lengths:** otherwise: it swims lengths at the diver, five lanes swept across them one after another, each the
  other way to the last (blunt, a stun); enraged it turns at the end and sweeps back. Cross into a lane it has just swum.
- **Signature, the high dive:** it goes up off the top board out of sight and its shadow grows round the diver (a disc
  of 6, blunt, a long stun), then the splash runs out in two rings and the water comes back down in eight spokes all
  round (ten, then twelve, at the later phases). Get out from under the shadow, then stand between the spokes. At its
  last stand the lengths too.
- **Volley:** "the splash comes over", a fan (blunt). **Desperation:** "it dives off every board at once", the rain
  (blunt).
- **It fights to the end.**
- **Dishes:** high diver ei-hire (cooked; move speed +0.25 for a day, a spring in the step) and high diver sashimi (raw;
  mental break threshold -0.05 for a day, a high diver's nerve).
- **Slain:** its horn fins mounted on the end of the top board's plank with the 10 METRES plate (OS_PitHighDiverHorns),
  and from the deep end steel 20-35, cloth 20-40, silver 40-70 and gold 3-6 (the boards' springs, the towels, the coins
  and the rings dropped off the high board).
- **Built (14 Dec, cloud):** `HighDiver` in `PitHighDiver.cs`. Art: `tools/cesspit-art/art_highdiver.py`.

### 44. The Leading Lady — the drowned theatre

A lionfish longer than the theatre's stage is deep: banded cream and claret from nose to tail like a striped costume,
her pectoral fins two great fans of feathered rays held out like a boa, a crown of long venomous spines down her back,
a plume over each eye like an aigrette. She had top billing the night the town went under and has been waiting in the
wings for her cue ever since. (The understudies, the creatures that would go on in her place, are hers.)

- **Why she comes:** by herself while divers are on the layer, more in the evening (seven to eleven), when the curtain
  would have gone up; sooner when they take apart the seats or the boxes; much sooner if they take down the great
  curtain, hers; soonest when they kill an understudy. Omen: the house lights go down, the great curtain goes up by
  itself, a single spotlight finds the empty stage, and the understudies hide.
- **The fan dance:** a diver within 11, three times in five: the rays of her two fans come out at the diver in a
  half-circle of seven spokes (cut, a stun), then behind her a beat later; enraged, the first half again, turned half
  a gap. Stand between the rays.
- **The spines:** a diver within 26, three times in five: she turns her back and lets fly a fan of five spine darts at
  the diver (stab, a short stun, and venom: toxic buildup); enraged, a second volley fanned between the first. Step
  between the darts.
- **The curtain:** otherwise: the great curtain comes down at the diver in three folds, one after another (walls across
  the way to them, blunt, a stun), each with one gap where its halves meet, never in the same place twice; enraged,
  five folds. Find the gap.
- **Signature, the showstopper:** the spotlight finds the diver (a disc of 4.5, burn, a long stun), then the applause
  rolls out from her in three rings with safe bands between; from the second phase her spines fly all round her
  (eight darts, ten at the last stand, venomous); at her last stand the curtain too. Get out of the light, time the
  rings, stand between the spines.
- **Volley:** "the spines scatter", a fan (stab). **Desperation:** "the whole house rises", the ripples (blunt).
- **She fights to the end.**
- **Dishes:** leading lady karaage (cooked; social impact +0.2 for a day, star quality) and leading lady usuzukuri (raw;
  negotiation ability +0.15 for a day, poise).
- **Slain:** one of her fans spread on a gilt frame with her name card off the dressing room door
  (OS_PitLeadingLadyFan), and from the wings cloth 30-50, silver 50-80, gold 3-6 and chocolate 6-12 (her costumes, the
  box office's takings, her stage jewellery, and the boxes of chocolates left at the stage door for her).
- **Built (14 Dec, cloud):** `LeadingLady` in `PitLeadingLady.cs`. Art: `tools/cesspit-art/art_leadinglady.py`.

### 45. The Painted Mare — the drowned fairground

A seahorse as tall as the carousel is wide, painted all over like a carousel galloper: dappled white over her bony
rings, a red and gold saddle-cloth with tassels down her flanks, a gilt mane that is her dorsal fin, a coronet, glass
eyes, a bridle of brass rings round her snout, and in her curled tail one of the carousel's twisted brass poles, held
like a sceptre. She was the horse at the front of the carousel, the one every child wanted, and when the fair went
under she got down off her pole and swam. (The barker cormorants, who call the punters to her ride, are hers.)

- **Why she comes:** by herself while divers are on the layer, more in the evening (six to ten), when the naphtha
  flares are lit; sooner when they take apart the prize stalls, the dodgems, the ticket booth or the big wheel; much
  sooner if they take a carousel horse off its pole, one of hers; soonest when they kill a barker cormorant. Omen: the
  steam organ stops its three notes and starts the carousel's tune from the beginning, and the carousel speeds up,
  empty, with one pole at the front bare.
- **The round:** a diver within 12, three times in five: spokes of brass pole come out from her one after another,
  each a sixth of a turn on (blunt, a stun), and a second revolution half a spoke on; enraged, a third. Go round with
  it, behind the spoke that has just gone.
- **The coconut shy:** a diver within 26, three times in five: she bats prizes at the diver (five discs, one on them
  and four about them, blunt, a stun), and again a beat later a step on; enraged, a third throw. Keep moving.
- **The gallop:** otherwise: a wide lane from her right through the diver (blunt, a long stun), and on the beat the
  poles come down either side of it; enraged, the gallop again down the middle. Step aside, then step back.
- **Signature, the big wheel:** eight cars come down in a ring round the diver one after another, going round, then
  the hub on the diver; from the second phase the steam organ's three notes roll out from her in rings; at her last
  stand, the round as well, longer. Get out between the cars before the hub, then time the notes.
- **Volley:** "the brass poles come down behind her", a trail (blunt). **Desperation:** "the carousel spins off its
  pin", the spiral (blunt).
- **She fights to the end.**
- **Dishes:** painted mare kabayaki (cooked; moving +0.1 for a day, at a gallop) and painted mare namerou (raw; mental
  break threshold -0.04 for a day, round again).
- **Slain:** her painted head and gilt mane on one of the carousel's brass poles in a turned base
  (OS_PitPaintedMareHead), and steel 40-70, silver 40-70, gold 2-5 and cloth 20-35 (brass poles and the big wheel's
  bolts, the fair's takings, the carousel's gilt, the stalls' striped canopies).

### 46. The Orchard Father — the egg orchard

A sea spider as tall as the egg trees: a body hardly thicker than a diver's arm, in four pale segments, on eight legs
so long and grey and knobbly that when he stands still among the rows you cannot tell which are legs and which are
trees; a long ringed proboscis in front, a little tower of eyes on his head, and slung under him on the two short
egg-carrying legs that only the fathers of his kind have, great balls of pink eggs in jelly. Among sea spiders it is
the father who carries the eggs; the orchard was his, and the eggs on its trees are the ones he could not carry. (The
hatchlings are his.)

- **Why he comes:** by himself while divers are on the layer, more at dusk (five to eight), when the eggs are warmest;
  sooner when a clutch of ripe eggs falls from a tree to a diver; sooner when they take apart the packing shed's crates
  and grading tables, the candling booth, the brooding stoves or the scare-thieves; soonest when they kill a hatchling.
  Omen: every egg in the orchard stops moving at once, all turned the same way, and one row of trees is one tree longer
  than it was.
- **The walk:** a diver within 14, three times in five: he walks at them, his feet coming down in two tracks either side
  of the line through them, left and right in turn (stab, a stun); enraged, a second walk across the first. Step out of
  the tracks sideways.
- **The clutch:** a diver within 28, three times in five: three egg balls, one on the diver and two about them (blunt,
  a stun), and a beat later each hatches, a ring bursting out of it (cut); enraged, a second ring further out. Stand
  where an egg landed, once it has hatched.
- **The proboscis:** otherwise: a lane from him through the diver (stab, a long stun), then swept a lane either side,
  and wider again; enraged, back down the middle. Get to the side, and come back in behind the sweep.
- **Signature, the orchard walks:** a five by five grid of trees round the diver, every other one coming down (a
  checkerboard, stab, a long stun), and then the others; from the second phase his eggs hatch out of him in rings; at
  his last stand, the walk as well. Stand on the squares that have just come down.
- **Volley:** "his feet come down behind him", a trail (stab). **Desperation:** "every egg in the orchard drops at
  once", the rain (blunt).
- **He fights to the end.**
- **Dishes:** orchard father legs, steamed (cooked; manipulation +0.06 for a day, long reach) and orchard father roe
  gunkan (raw; immunity gain speed +0.15 for a day, the father's brood).
- **Slain:** his head, proboscis and tower of eyes on a stand of his own leg joints, with a ball of his eggs under a
  glass dome (OS_PitOrchardFatherHead), and steel 40-70, wood 40-60, cloth 20-35 and silver 30-50 (the brooding stoves'
  iron, crates and ladders, the candling booth's canvas, the packing shed's till).

### 47. The Chaperone — the drowned ballroom

A mandarin dragonet as long as the ballroom is wide. She is stubby and frog-faced, with no scales at all. Her skin is a
deep blue-green brocaded all over with wavy orange lines edged in dark blue, like the silk of a ball gown. Her first
dorsal fin is a tall sail she holds up the way a lady holds a fan. Her two great goggling eyes are ringed in gold, and
she walks slowly across the parquet on her two broad pelvic fins. In place of scales she has a bitter slime that
nothing in the sea will eat twice. The debutante mandarins are hers, every one. Mandarins pair at dusk and rise together
in a slow spiral; she has seen every one of those dances and approved of very few.

- **Why she comes:**
  - By herself while divers are in the ballroom, and more in the evening (seven to eleven), when the ball would begin.
  - Sooner when a diver dances under a chandelier without asking her.
  - Sooner when divers take apart the gold chairs, the gilt mirrors, the chandeliers, the drowned band or the stair.
  - Soonest when they kill a debutante mandarin.
  - Omen: the band stops in the middle of a bar, every gold chair along the walls has been turned to face the floor, and
    the debutantes have all gone to stand by the wall.
- **The reel:** a diver within 14, three times in five. She turns on the spot with her fins out, and six lanes go out
  from her like the spokes of a wheel, turning a little further each beat over three beats (blunt, a stun). The first
  spokes miss the diver. Enraged, there are more spokes and one more beat. Stand between two spokes and turn with her.
- **The rise:** a diver within 28, three times in five. A pair of her debutantes rise at the diver in a slow spiral, a
  disc at a time, closing in (blunt, a stun). Enraged, a second pair spiral the other way. Step out across the spiral,
  not along it.
- **The fan:** otherwise. She lifts her fan and flicks her bitter slime at the diver, in a cone of five lanes (burn, a
  stun), and a beat later each lane splashes where it ends (burn, a longer stun). Enraged, a second cone falls between
  the first. Close in between the lanes; the splashes land far off.
- **Signature, the grand march:** the couples come down the floor in nine rows across the line from her to the diver,
  every other row first and then the others (blunt, a long stun). From the second phase her debutantes rise in a spiral
  about the diver as well. At her last stand, the reel follows. Stand in a row that has just gone by.
- **Volley:** "her bitter slime flies", a fan (burn). **Desperation:** "the whole ball turns at once", the spiral.
- **She fights to the end.**
- **Dishes:**
  - The chaperone, salt-scrubbed and grilled. The slime is scrubbed off with coarse salt, again and again, then the
    flesh is grilled over charcoal with a sweet miso glaze. Cooked. For a day, talking +0.1: a voice that carries
    across a ballroom.
  - Chaperone brocade nigiri. Thin slices with the blue and orange skin left on, cured in salt to draw out the
    bitterness. Raw. For a day, social impact +0.15: the eater carries themselves as if a chaperone's eye were on them.
- **Slain:**
  - Her head and her tall fan of a fin, mounted on the back of one of the ballroom's gold chairs (OS_PitChaperoneHead).
  - What she had gathered by the wall:
    - gold 15-30 (the chairs' gilt)
    - silver 40-70 (the dance cards' pencils and the band's cornets)
    - cloth 30-50 (the ball gowns she sat on)
    - steel 30-50 (the chandeliers' chains)

### 48. The Mourner — the drowned hall

A stonefish as big as a plinth. She is a squat, warty lump, mottled grey and white and the green of old bronze exactly
like the weathered marble of the hall. Her great mouth turns up like a slot cut in stone, her two small eyes sit high on
top nearly lost in the warts, and she rests on her broad fan fins like folded hands. Along her back are thirteen thick
grooved spines, each with a sac of venom at its root. She sits in the rings of stone divers round the hole, one more
grey shape among them, so still that the silt settles on her. The hall's stonefish are hers. Divers who count the
statues in a ring, and count again and get one more, call her the Mourner.

- **Why she comes:**
  - By herself while divers are in the hall, and more at night (eight to four), when the braziers are lit.
  - Sooner when divers take apart the stone divers, the empty plinths, the tablets of names, the braziers, or what the
    living left there (the votive lamps, the offered helmets, the books of names, the mason's benches).
  - Soonest when they kill a stonefish.
  - Omen: every brazier in the hall gutters at once, and when the flames stand up again every stone diver in the rings
    has turned its helmet to look not down into the hole but at the divers, and one ring has one statue more in it.
- **The strike:** a diver within 10, three times in five. Almost no warning: a wide lane from her through the diver
  and on (bite, a stun), and at once a disc where the diver stands, the suck of her mouth opening (blunt, a stun).
  Enraged, a second strike a beat later either side of the first. Do not stand in front of her when she is still.
- **The spines:** a diver within 24, three times in five. She raises her thirteen spines and the venom goes out from her
  in six rings, a beat apart, with gaps between (stab, a long stun). Enraged, a second set fills the gaps of the first.
  Stand in a gap between two rings, then move.
- **The colonnade:** otherwise. The columns of the hall come down one after another like dominoes: nine lanes along the
  line from her to the diver, side by side, falling a beat apart from one side to the other (blunt, a stun). Enraged,
  they fall back the other way. Step into a lane that has just fallen.
- **Signature, the vigil:** every stone diver within 12 of the diver cracks and spines burst out of it (a disc on each;
  stab, a long stun). Where fewer than six stand near, a ring of false ones rises round the diver instead. From the
  second phase her spines go out in rings as well. At her last stand, the strike follows. Keep away from the statues.
- **Volley:** "her spines fan out", a fan (stab). **Desperation:** "every stone diver in the rings turns to her", the
  ripples.
- **She fights to the end.**
- **Dishes:**
  - Mourner soup. Her flesh boiled for hours with ginger and old rice wine, as the stonefish soup of the old coasts is
    made, until the venom in the spines' roots has cooked to nothing. Cooked. For a day, pain x0.8: pain reaches the
    eater as if through stone.
  - Mourner usuzukuri. Sliced so thin the plate's pattern shows through, fanned like a chrysanthemum, with her blanched
    skin and her liver. Raw. For a day, mental break threshold -0.04: the stillness of stone.
- **Slain:**
  - Her great upturned mouth and her thirteen spines, set on one of the hall's empty plinths with a stone diver's
    helmet in her jaws (OS_PitMournerHead).
  - What was buried under her in the silt:
    - marble blocks 40-70 (the stone divers she broke to make room)
    - silver 30-60 (the coins the living left)
    - steel 30-50 (the helmets)
    - gold 5-15 (the gilt off the books' clasps)

### 49. The Bishop — the salt cathedral

The sea bishop of the old bestiaries: an angel shark as long as the nave is wide, flat and broad-winged. He is white as
rock salt and blushed rose along every edge like the cathedral's own stone. His back is crusted with salt crystals that
glitter in the light under the floor. A fringe of skin flaps hangs round his head like the fringe of a cope, and a tall
cleft crest rises between his eyes exactly like a mitre. He lies in the salt before the altar with only his eyes
showing, so still the saltfin lick him like a pillar. The saltfin are his flock.

- **Why he comes:**
  - By himself while divers are in the cathedral, and more at vespers (five to eight in the evening), when the light
    under the floor goes low and rose.
  - Sooner when divers take apart the altar, the font, the confessional, the votives, the kneelers, the salt lamps, the
    censer ash or the saints in their niches.
  - Soonest when they kill a saltfin, one of his flock.
  - Omen: every saltfin in the cathedral turns at once to face the altar, the light under the floor goes out and comes
    back rose, and somewhere up in the lost roof a bell rings once. The cathedral has no bell.
- **The censer:** a diver within 12, three times in five. He swings his mitred head like a censer on its chain, and a
  lane of salt smoke swings out across the line to the diver and back, seven beats (burn, a stun). Enraged, two censers
  swinging opposite ways. Step through the lane just after it swings past.
- **The salting:** a diver within 26, three times in five. Salt comes down out of the lost roof on a chequered grid round
  the diver, the black squares first and then the white (cut, a stun). Enraged, the black squares again after. Step
  onto a square that has just been salted.
- **The procession:** otherwise. The faithful come down the nave at the diver in three files of discs that walk forward
  a step a beat (blunt, a stun). Enraged, five files. Stand between the files.
- **Signature, the benediction:** a cross of salt light laid on the diver, a lane along the nave and a lane across it
  (burn, a long stun), and a beat later a ring going out from where they cross. From the second phase a second cross
  turned half-way. At his last stand, the salting after it. Get off the cross, then out of the ring.
- **Volley:** "salt follows you down the nave", a trail (cut). **Desperation:** "the whole cathedral is blessed at
  once", the cross.
- **He fights to the end.**
- **Dishes:**
  - Salt-baked bishop. A whole side of him packed in a crust of the cathedral's own rose salt and egg white and baked,
    the crust cracked open at the table. Cooked, a stove too. For a day, blood filtration +0.1: the eater's blood keeps
    itself clean the way nothing rots in the cathedral.
  - Bishop kobujime. His white flesh pressed between sheets of kelp until it turns faintly rose, sliced and laid in
    rows like pews. Raw. For a day, learning +0.1: the eater takes everything in like a novice at the catechism.
- **Slain:**
  - His mitred head on a block of rose salt cut from the cathedral floor, with gold cords hanging from it like a
    mitre's lappets (OS_PitBishopHead).
  - What he was lying on in front of the altar:
    - rock salt 60-100
    - silver 40-70 (the censers and the plate)
    - cloth 30-50 (the vestments of whoever was here)
    - gold 10-20 (the gilt off the altar)

### 50. The Glazier — the glass garden

A glass octopus, the Vitreledonella of the deep water, grown as big as one of the garden's petal beds. She is so clear
that the diver sees the glass sand through her. All there is of her to see is what cannot be made clear: her two long
eyes standing up off her head like the panes of a lantern, the dark spindle of her gut, and the silver threads of her
nerves between. She keeps the garden. Her eight arms are always busy with it, setting flowers back on their stems,
wiping the bell jars and turning the chimes, and every flower she touches lights up in its cup. The petal angels are
her bees.

- **Why she comes:**
  - By herself while divers are in the garden, and more at lamp-lighting (six to nine in the evening), when the lights
    in the flowers come up.
  - Sooner when divers take apart her flowers, the bell jars, the chimes, the skeps, the watering cans, the birdbaths,
    the glassblower's benches, or the glass gourds, reeds, seedheads or toadstools.
  - Soonest when they kill a petal angel, one of her bees.
  - Omen: every glass flower in the garden goes dark at once, the chimes all ring together with no water moving, and the
    lights come back on one bed at a time, round the garden like the hand of a clock.
- **The shatter:** a diver within 12, three times in five. She claps a pane between two arms and it bursts, and shards
  fly out from her all round in a fan of 8 lanes (cut, a stun), the first burst leaving a gap on the diver and a beat
  later a second burst turned half a lane to close it. Enraged, 12 lanes. Stand in a gap, then step sideways into the
  next.
- **The panes:** a diver within 26, three times in five. She glazes the water round the diver, long bars across first
  and then bars along, a grid like the glasshouse roofs (cut, a stun). Enraged, the bars across again after. Stand in
  the middle of a pane.
- **The bloom:** otherwise. The real glass flowers within 10 of the diver open at once (up to seven), a disc on each cup
  and a beat later a ring of petals going out from it (burn, a stun). Where the garden has fewer than four flowers near,
  she sets false ones of her own round the diver. Step off the flower, then stay off its petals.
- **Signature, the kiln:** the heat of the glassblower's furnace comes down on the diver in a spiral of discs winding in,
  two arms of it (burn, a stun). From the second phase a third arm. At her last stand, the panes after. Keep moving
  round the spiral the way it winds.
- **Volley:** "shards of a pane fly at you", a fan (cut). **Desperation:** "the whole glasshouse roof comes down at
  once", the rain.
- **She fights to the end.**
- **Dishes:**
  - Glazed glazier. Her arms grilled over charcoal and brushed with tare a dozen times, until the lacquer is as hard and
    clear as the garden's glass. Cooked, a stove too. For a day, sight +0.1: the eater sees as clearly as anyone ever
    saw through her.
  - Glazier sashimi. Her arms sliced raw and thin and laid on a sheet of the garden's glass with yuzu, so clear only the
    glint shows them. Raw. For a day, manipulation +0.08: the glassblower's hands.
- **Slain:**
  - Her two lantern eyes and the silver knot of nerve between them, on a plinth of glass sand under one of the garden's
    bell jars (OS_PitGlazierHead).
  - What she was tending:
    - glass 60-100
    - silver 30-50 (the cups the lights stood in)
    - steel 30-50 (the glasshouse frames)
    - gold 6-12 (the gilt off the finest flowers)

### 51. The Swallow — the upside-down sea

A sea swallow, the blue dragon of the open ocean, Glaucus, grown as long as a lifeboat. Under the real sea it floats
upside down on the skin of the water, eats the men o' war and the by-the-wind sailors, and keeps their stings for its
own. Here it floats belly-up on the bright rippling floor of the upside-down sea, silver-blue and deep blue in bands.
Out from its sides spread three pairs of great fans of finger-like cerata, each finger tipped with a stolen sting,
spread like a swallow's wings. The blue dragons that drift on the floor are its brood.

- **Why it comes:**
  - By itself while divers are on the floor, and more at noon (eleven to two), when the floor is brightest.
  - Sooner when divers take apart the by-the-wind sailors, the weed rafts, the pumice rafts, the net floats, the
    trailing nets, the hung anchors, the keels, the goose barnacles, the dipped oars or the hanging lines.
  - Soonest when they kill a blue dragon, one of its brood.
  - Omen: every by-the-wind sailor on the floor turns its little sail the same way at once, the bright floor goes still
    as glass, and the shadow of a swallow passes across it from side to side with nothing there to cast it.
- **The wings:** a diver within reach, three times in five. It spreads the fans on one side and then the other, and the
  stolen stings go out of them in two fans of lanes (burn, a stun), the left wing and then the right a beat later.
  Enraged, a third beat with both. Stand where the wings are not.
- **The ripples:** a diver within reach, three times in five. It rolls over on the bright floor and the floor ripples
  out from it in rings a beat apart (blunt, a stun). Enraged, more rings and closer. Step over each ring just after it
  passes.
- **The stolen stings:** otherwise. It lets go the men o' war's tentacles it has kept, and they come down out of the
  dark overhead onto the diver in long trailing lines of discs across the diver, each falling from one end to the other
  (burn, a stun). Get out from under a line before its end reaches you.
- **Signature, the fleet:** the by-the-wind sailors close round the diver in rings, shrinking in one after another
  (cut, a stun). From the second phase, a disc of stings on the diver when the last ring closes. At its last stand, the
  ripples after. Step out through each ring as it passes in.
- **Volley:** "the stolen stings fan out of its wings", a fan (burn). **Desperation:** "the whole bright floor ripples
  at once", the ripples.
- **It fights to the end.**
- **Dishes:**
  - Sea swallow tempura. Its cerata stripped of the stings, every finger battered and fried crisp and fanned out on the
    plate like a wing. Cooked, a stove too. For a day, toxic resistance +0.1: the eater shrugs off poison the way it
    shrugs off a man o' war's.
  - Swallow somen. Its blue flesh cut into noodles as fine as fishing line and laid in iced water. Raw. For a day, moving
    +0.06: the eater moves as light as a swallow.
- **Slain:**
  - Its wings, the great fans of cerata, dried and spread in a driftwood frame (OS_PitSwallowWings).
  - What it had drifted over:
    - cloth 40-70 (rope off the trailing nets)
    - steel 30-50 (the anchors and the oarlocks)
    - wood 40-60 (the oars and the keels)
    - silver 20-40 (what the drowned of the boats had in their pockets)

### 52. The Unclaimed — the lost property office

A hermit crab grown as big as a cart. For its shell it has taken a steamer trunk out of the stores, studded with the
labels of hotels and liners. It has decorated itself the way decorator crabs do, with everything nobody came back for:
umbrellas furled and open stuck all over the lid, a bicycle wheel, a bowler hat, a birdcage, claim tickets hanging off
it on strings. Two great claws come out of the open trunk, one bigger, red and white like a porter's barrow, and its
stalked eyes look over the lid. The little thimble hermits of the office are its brood.

- **Why it comes:**
  - By itself while divers are in the office, and more at closing time (five to seven), when the office shut its doors.
  - Sooner when divers take apart the umbrella stands, the heaps of lost things, the shelves, the sorting tables, the
    ledger desks, the counter bells, the bicycles, the porters' trolleys, the baskets of odd gloves or the dummy. Every
    one of them is its.
  - Soonest when they kill a thimble hermit, one of its brood.
  - Omen: every counter bell on the floor rings at once, the gasoliers go down and up, and somewhere in the stores a
    great many luggage labels rustle on their strings, as if something very large were turning round.
- **The brollies:** a diver within reach, three times in five. The umbrellas stuck all over its trunk spring open at
  once and fly off in rings round it, ring after ring a beat apart, the gap in each turned half a step from the last
  (stab, a stun). Enraged, more rings. Stand in a gap, then step into the next.
- **The luggage:** a diver within reach, three times in five. It flings the cases off its back at the diver in volleys
  of lanes in a fan, each volley turned a little from the last (blunt, a stun). Enraged, a volley more. Step between
  the lanes, and again.
- **The tickets:** otherwise. It shakes itself and the claim tickets come down round the diver on a chequerboard, the
  black squares first and then the white (cut, a stun). Enraged, the black again after. Stand on a white square, then
  on a black one.
- **Signature, the shelves:** the store's shelving comes down across the diver one bay after another, long bars
  falling in turn from one side to the other (blunt, a long stun). From the second phase, the bays across after. At its
  last stand, the tickets after. Walk with the falling shelves, behind the last one down.
- **Volley:** "a trail of lost things comes at you off its back", a trail (blunt). **Desperation:** "the whole store's
  worth of lost things comes down off the shelves at once", the rain.
- **It fights to the end.**
- **Dishes:**
  - Unclaimed thermidor. The meat of its great claw folded with mustard, cream and cheese, packed back into the claw,
    baked brown and brought to the table in a hat box. Cooked, a stove too. For a day, mental break threshold -0.04:
    the eater feels found, the way a lost thing does when somebody comes for it at last.
  - Lost and found chirashi. Its soft tail meat raw over rice, with everything else scattered across it, never two of a
    kind. Raw. For a day, learning +0.08: the eater takes in whatever they come across.
- **Slain:**
  - Its trunk, labels and all, stood on end with one of its own claws laid across the lid (OS_PitUnclaimedTrunk).
  - What it had gathered:
    - cloth 50-80 (the coats and the umbrellas)
    - silver 30-60 (the purses)
    - steel 30-50 (the bicycles and the birdcage)
    - gold 6-14 (the rings)

### 53. The Firmament — the drowned observatory

A basket star as wide as the dome: a brittle star whose five arms fork, and fork again, and again, into thousands of
fine curled tips, and every tip lit faintly like a star. By day it lies folded up in the dark of the dome like a fist;
at night it opens and hangs across the whole hall like a net, a sky. That is what the telescopes were always pointing
at, in the floor: its reflection. The orrery brittle stars that walk the floor with planets on their arms are its brood.

- **Why it comes:**
  - By itself while divers are in the observatory, and more at night (eight in the evening to five in the morning),
    when it opens.
  - Sooner when divers chart a constellation in the floor: what they are charting is it, and it feels itself looked at.
  - Sooner when they take apart the telescopes, the floor's lights, the orreries, the chart drawers and chests, the
    chart tables, the star plates, the lens shards or the dome sheets.
  - Soonest when they kill an orrery brittle star, one of its brood.
  - Omen: every light in the floor goes out at once, then comes back on one by one from the walls inward, as if
    something were being drawn across the dome, and every telescope in the hall turns by itself to point up.
- **The arms:** a diver within reach, three times in five. Its five arms sweep the floor round it, sweep after sweep,
  each turned a little further round (blunt, a stun). Enraged, more sweeps. Walk round with the gap between two arms.
- **The constellation:** a diver further off, three times in five. Points of light flare in the floor round the diver,
  one under their feet, then the lines of the constellation are drawn between them in order (burn, a stun). Enraged, a
  second constellation after. Step off the point, then off the lines.
- **The meteors:** otherwise. Rows of meteors come down across the diver, marching from one side to the other, each row
  with its gap a little to one side of the last (blunt, a stun). Enraged, more rows. Step into each gap as it comes.
- **Signature, the eclipse:** its dark centre comes down over the diver like a black moon, then its corona flares round
  where the moon was (blunt, then burn, a long stun). From the second phase, a second eclipse beside the first. At its
  last stand, the constellation after. Step out from under the moon, then back in before the corona.
- **Volley:** "its arm tips fling their light at you", a fan (burn). **Desperation:** "every star in its sky falls at
  once", the rain.
- **It fights to the end.**
- **Dishes:**
  - Star roe gunkan. The gold roe from the root of each of its five arms, raw, in rings of nori round rice, five to a
    slate like the points of a star. Raw. For a day, sight +0.1: the eater sees as the stars do.
  - Firmament tempura. Its fine curled arm tips battered and fried so they keep their curl, scattered over a black plate
    with salt like a night sky. Cooked, a stove too. For a day, research +0.12: the eater's mind runs out among the
    stars.
- **Slain:**
  - Its disc, dried, with five arms coiled round it into crossing rings like an armillary sphere, on a brass stand; it
    still glows faintly (OS_PitFirmamentSphere).
  - A star chart of a constellation the colony has charted (or a nameless one), rolled tight, that it kept.
  - What was caught in its arms:
    - steel 40-70 (the brass of the telescopes)
    - gold 8-16 (their fittings)
    - components 3-6 (the orreries' clockwork)
    - silver 30-50

### 54. Old Bogey — the drowned nursery

The thing under the bed. A frogfish the size of a cart, grey and loose-skinned and lumpy as an old blanket, that lies
flat under the great cradle at the end of the nursery with only its eyes showing, and dangles over the cradle's edge,
on a long stalk off its forehead, a lure that glows soft and orange like a nightlight. It walks on its fins like hands.
The bogey frogfish that come out from under the cradles at night are its brood. Frogfish strike faster than anything
else in the sea.

- **Why it comes:**
  - By itself while divers are in the nursery, and much more at night (eight in the evening to five in the morning),
    when the lights are out. But not at night while the nursemaid is on the layer and up: she is humming, and it will
    not wake.
  - Sooner when divers lift a blanket out of a cradle: it wants its blanket back.
  - Sooner when they take apart a cradle, the toy chest, the rocking chair, the nursery fire, the clothes horse or the
    tin bath.
  - Soonest when they kill a bogey frogfish, one of its brood.
  - A lullaby sung at a cradle puts it back down a little, while it sleeps.
  - Omen: every cradle in the room stops rocking at once, in the middle of a swing, and in the silence, from under the
    great cradle, something breathes out, long and slow.
- **The gulp:** a diver near, not in the light, three times in five. It strikes: lanes straight from its mouth out past
  the diver, one after another, each a little to one side of the last (bite, a stun). Enraged, more strikes. Step off
  each line as it comes.
- **Afraid of the light:** it will not gulp at a diver in the light of a nightlight (a living nightlight oyster within
  four cells, or a nightlight shell carried). It swings its lure at them instead.
- **The lure:** a diver further off, three times in five. Its lure swings out on its stalk, a beam sweeping back and
  forth across the diver (burn, a short stun). Enraged, once more. Get in close under the stalk, or out past the end.
- **The mobile:** otherwise. The wooden fish come down off the nursery's mobiles in a turning spiral of four arms, out
  from the diver and round (blunt, a stun). Enraged, six arms. Walk round with the gap, outward.
- **Signature, lights out:** the whole nursery goes dark round the diver but for one nightlight a few steps off (a great
  ring of dark), then it gulps the light. From the second phase, lights out twice, the second light somewhere else. At
  its last stand, the mobile after. Run to the light, then out of it.
- **Volley:** "it spits a trail of chewed blanket after you", a trail (blunt). **Desperation:** "every mobile in the
  nursery spins at once", the spiral.
- **It fights to the end.** A lullaby sung while it is up does not put it to sleep; it only blinks, drowsy, and holds
  its next move off a little.
- **Dishes:**
  - Old bogey kawa. Its loose grey skin, raw, sliced thin as paper and laid in folds like a blanket, with ponzu and
    grated daikon. Raw. For a day, mental break threshold -0.06: nothing in the dark frightens the eater.
  - Old bogey anko nabe. Its liver steamed and melted into a hotpot of its own flesh with leeks and tofu, the way the
    monkfish is eaten in winter. Cooked, a stove too. For a day, rest rate +25%: the eater sleeps like a child in a
    cradle.
- **Slain:**
  - Its lure on its stalk, in a brass nursery-lamp stand; it goes on glowing soft and orange like a nightlight
    (OS_PitOldBogeyLure).
  - What it kept under the great cradle:
    - cloth 40-70 (blankets, every blanket from every cradle, gone grey)
    - wood 30-50 (cradle rockers, gnawed)
    - silver 30-60 and gold 4-10 (christening spoons, rattles, lockets)
    - three drowned blankets

### 55. Return to Sender — the sea's post office

A gulper eel the length of the hall: a black whip of a body, and a head that is nothing but mouth, a jaw five times the
size of the rest of it, the lower jaw a loose black pouch like a postman's sack, stuffed with every letter ever sent
back undelivered. A tiny eye at the tip of the snout. At the end of its tail a light glows red, like the lamp over a
post office door. It lives in the back room behind the racks, where the dead letters go. The dead-letter rays that
guard the hall at night are its brood.

- **Why it comes:**
  - By itself while divers are in the post office.
  - Sooner every time a letter is sorted out of the pigeonholes: the letters are its own.
  - Sooner when divers take apart the racks of pigeonholes, the counter, the parcel scales, the sorting table, the
    mail sacks or the dead-letter door.
  - Soonest when they kill a dead-letter ray, one of its brood.
  - The colony's own letter posted settles it a little, while it sleeps: something, at least, is going out the right
    way.
  - Omen: every letter in every pigeonhole rustles at once, as if a door had opened somewhere at the back, and a red
    light comes on over a door nobody has seen open.
- **The sack:** a diver near, three times in five. Its jaw opens wider than the hall: a fan of five lanes straight out
  of it (bite, a stun), and a beat later a second fan of four laid in the gaps of the first. Enraged, the first fan
  again. Stand in a gap, then step across into the gap of the next; or back out of its reach.
- **The postmark:** a diver further off, three times in five. It franks them: a ring round the diver (blunt, a stun),
  then three bars across the ring with gaps between them. Enraged, three more bars the other way after. Stay inside
  the ring, then stand in a gap between the bars.
- **The sorting:** otherwise. The letters come out of its sack in volleys, a ring of them flying outward on ten lines
  (cut, paper cuts, a short stun), each of three volleys turned half a line from the last. Enraged, thirteen lines.
  Stand between two lines, and step sideways between volleys.
- **Signature, return to sender:** the address closes in on the diver, ring inside ring with a thin gap between each,
  the outer first, and last a blot of red wax on the spot where they stood. Run out past the outer ring before it
  falls, or stand in one of the gaps. From the second phase it is addressed to the next diver too. At its last stand,
  the sorting after.
- **Volley:** "a fistful of letters comes flying out of its sack at you", a fan (cut). **Desperation:** "every
  pigeonhole in the hall empties at once", the rain.
- **It fights to the end.** The colony's letter posted while it is up does not send it away; it turns its head after
  the letter for a moment, and holds its next move off a little.
- **Dishes:**
  - Return to sender usuzukuri. Its black pouch, raw, sliced so thin the plate shows through, fanned round the plate
    like a spill of envelopes, with a shiso leaf folded like a letter in the middle. Raw. For a day, social impact
    +0.15: whatever the eater says reaches who it was meant for.
  - Return to sender kabayaki. Its long body split, steamed, grilled over charcoal and glazed again and again with
    sweet soy, on rice in a black lacquer box the shape of a parcel. Cooked, a stove too. For a day, move speed +0.4:
    the eater walks like a postman with a round to finish.
- **Slain:**
  - Its tail light, in the scrolled brass bracket of a post office lamp; it goes on glowing red
    (OS_PitReturnToSenderLamp).
  - What was in its sack:
    - six letters to the drowned
    - two sodden mailbags that never went out
    - silver 60-100 (the postage) and gold 3-8 (the registered post)
    - cloth 20-40 (the sack's lining)

### The Zodiac Ray (the drowned planetarium, summoned)

- **Why:** the planetarium's dome showed nine constellations and was built for ten. The tenth was hers: the lecturer
  found her picture in the dark over the projector, and found how to call her down.
- **The hints:** five pages of the lecturer's notes (`OS_PitFeature_LecturerNotes`) lie in the aisles and the foyer:
  the tenth constellation; the four starstones round the ambulatory; a dead creature of the dome laid on each, as an
  offering of light; only at night, and she leaves at dawn; her stars fall, and every one of them shows on the floor
  first. One page has a sketch of four stars joined in a kite.
- **The ritual:** a corpse of any planetarium creature (its day or night roster) laid within 1.6 of each of the four
  starstones round the ambulatory. Each stone lit for the first time throws a mote; at two and three lit, a message. All
  four lit by day: a message that the picture is there but the dome is too bright to see it. All four at night (from
  the 20th hour to the 5th): the bodies go up into the dark as light, the tenth constellation lights on the dome, and
  600 ticks later she comes down over the projector.
- **The fight:** she glides, keeping 10 cells off the nearest diver, and does not bite. Every 520 ticks (340 in her
  second phase, below half her health) a pattern:
  - *Starfall:* 10 discs (16 in her second phase) round a diver, falling one after another: burn 5-8.
  - *Spiral:* 3 arms (5 in her second phase) of 10 stars winding out from her, 9 ticks a step: burn 4-7.
  - *Constellation:* 5 or 6 stars round a diver joined by lanes, all of which flash at once: burn 8-12, stun 30.
  - *Halo:* four rings spreading out from her, each with a gap to walk out through: burn 6-9.
  - *Comet* (second phase only): a lane warned, and she dashes down it: blunt 14-20, stun 60.
- **Leaves:** once she has come down she stays, day or night, and fights to the death. Slain,
  she leaves her star chart (`OS_PitZodiacChart`, her back stretched on a round driftwood frame) and the glass of her
  stars (`OS_PitGlass` 12-24).
- **Built (14 Dec, cloud):** `ZodiacRay` in `PitZodiacRay.cs`, the notes in `PitLoreNotes.cs`, the notes placed in
  `PlanetariumLayout`. Art: `tools/cesspit-art/art_zodiacray.py`.
- **Dishes (14 Dec):** taken before her fight the way a potion is before a boss.
  - *Zodiac hoshi-zukuri* (raw): her flesh cut thin as dark glass and laid on a round black slate in the shape of her own
    constellation, gold leaf at her four great stars. It gives `OS_PitStarRead` for a day: her stars do half as much to
    the eater and stun them half as long (`PitLeviathanDishes.StarRead`, in `ZodiacRay.EveryTick`); research +0.15.
  - *Comet kushiyaki* (her wing edge on one long skewer, glazed and grilled, a streak of salt and yuzu behind it for
    the tail; counter or stove). It gives `OS_PitCometFoot` for a day: move speed +0.4.
  - Both count as hers in `PitLeviathanDishes`; the hoshi-zukuri is her taste on the moriawase. Art:
    `tools/cesspit-art/art_zodiacdishes.py`.
- **Her chart at a bar (14 Dec):** after dark (the 20th hour to the 5th) the diners pick out its constellations and
  argue over their names: +0.4 stars; +0.15 by day (`PitLeviathanDishes.Chart`). It counts for the hall of the deep
  and the trophy's night.

### The Other (the mirror floor, summoned)

- **Why:** the mirror floor shows every diver their own reflection, and the cutters who worked it, always two to a
  slab and one each side of the seam, found once a third face in it. The Other lives on the other side of the mirror.
  It has no side of its own: a pale ribbon as long as a street, silvered like the back of a looking glass, and its face
  is a smooth oval of mirror.
- **The hints:** five pages of a mirror cutter's ledger (`OS_PitFeature_CuttersLedger`) lie on the glass sand round the
  oval: nobody cuts this floor alone; the mats are for the looking, two at a time, level, facing, keeping still; the
  night there were three faces; it has no side, and whatever it threw it threw twice; watch both sides, and do not
  stand. One page has a sketch of two kneeling figures and a face between them.
- **The ritual:** two divers kneel at once on a pair of the cutters' kneeling mats, one each side of the seam, level
  with each other, and keep still there for four looks (a look every 250 ticks). Each look throws a mote between them,
  and the first a message. If either gets up, it starts again. At the fourth, a third face shows on the seam between
  them, and 600 ticks later it comes up out of the mirror by the hole.
- **The fight:** it keeps to the reflection of the nearest diver, the same place on the other side of the seam, and
  does not bite. Every shot is warned, and every one is cast twice, once where it is aimed and once at its reflection
  across the seam. All of it cuts. Every 500 ticks (330 in its second phase):
  - *Shards:* a fan of 5 lanes (7 in its second phase) of broken glass from it toward the diver. Its reflection is a
    fan from the diver's side toward it: 8-12.
  - *Echo:* the floor shatters where the diver stands, then again where they stand then, 3 times (5 in its second
    phase), each warned only 70 ticks before: 6-9.
  - *Cracks:* bars across the whole oval every 6 cells, then the bars between: 5-8, stun 30.
  - *Kaleidoscope* (second phase only): six lanes from the hole, turning, three times: 9-13.
- **Leaves:** it fights to the death. Slain, it leaves its face
  (`OS_PitOtherFace`, an oval of mirror on a driftwood stand) and the silver of its back (silver 40-80).
- **Built (14 Dec, cloud):** `TheOther` in `PitTheOther.cs`, the ledger in `PitLoreNotes.cs`, the pages placed at the
  end of `MirrorLayout`. Art: `tools/cesspit-art/art_theother.py`.
- **Dishes (14 Dec):** taken before its fight, like the Zodiac Ray's.
  - *Kagami-zukuri* (raw): two fans of its pale flesh on a silvered plate, each the mirror of the other, a line of
    black sesame for the seam. It gives `OS_PitUnreflected` for a day: the Other watches the eater only if no other
    diver is there, and its echo stops following them; mental break threshold -0.05.
  - *Silverskin tempura* (its skin fried in shards as bright as broken glass; counter or stove). It gives
    `OS_PitSilverskin` for a day: sharp armour +0.15, against glass that cuts.
  - Both count as its own; the kagami-zukuri is its taste on the moriawase. Art: `tools/cesspit-art/art_otherdishes.py`.
- **Its face at a bar (14 Dec):** every diner sees their own face in it: +0.15 stars. One in eight sees someone else's
  face behind theirs, turns round, and nobody is there: +0.5, with a message once a day at a bar
  (`PitLeviathanDishes.OtherFace`). It counts for the hall of the deep and the trophy's night.

## At the sushi bars

- Each leviathan's dishes are made at both sushi counters, from its meat only, by a cook of skill 10 or more.
- They are signature dishes: the most valuable plates in the mod after the great bosses' own.
- A diner served one writes it up: a better review, a line naming the leviathan, and the bar's name rises.
- The trophies can stand at a bar: each does something there (the Lantern Thief's lure brings diners after dark; the
  Grotto Bull's tusks make the wealthy pay more; and so on).
- A "leviathan night": the first evening a bar serves a new leviathan's dish, word goes round and the bar fills.

## Order of work

1. The framework and the Lantern Thief.
2. Its dishes and lure at the bars.
3. The Grotto Bull, the Ironfoot, the Amber Sleeper, the Wreck-Borer in turn, each with its dishes.
4. Later: leviathans for the strata below the unbottom. The first is the Lash Viper of the open eye (13 Dec).
5. The layers still without one: the second layer's is the Steeple Crab of the sunken city (13 Dec); the seventh's is the Old Jaw of the
   fossil bed (13 Dec); the eighth's is still to come.
6. The strata below the unbottom: the beating heart's is the Bloodletter (14 Dec); the drowned library's is the Shusher
   (14 Dec); the drowned clockworks' is Old Midnight (14 Dec); the drowned kitchen's is Old Blue (14 Dec); the drowned railway station's is the Last Express (14 Dec); the drowned lighthouse's is the Old Light (14 Dec); the field of bells' is the Knell (14 Dec); the upturned aquarium's is the Showcase (14 Dec); the drowned bathhouse's is the Old Soak (14 Dec); the drowned lido's is the High Diver (14 Dec); the drowned theatre's is the Leading Lady (14 Dec); the drowned fairground's is the Painted Mare (14 Dec); the egg orchard's is the Orchard Father (14 Dec); the drowned ballroom's is the Chaperone (14 Dec); the drowned hall's is the Mourner (14 Dec); the salt cathedral's is the Bishop (14 Dec); the glass garden's is the Glazier (14 Dec); the upside-down sea's is the Swallow (14 Dec); the lost property office's is the Unclaimed (14 Dec); the drowned observatory's is the Firmament (14 Dec); the drowned nursery's is Old Bogey (14 Dec); the sea's post office's is Return to Sender (14 Dec). The rest of the strata (...)
   are still without one.
