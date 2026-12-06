# Brief: Mother Carey, the fifth leviathan

Status: her fight (sections 4 and 5), what she leaves (section 6) and her music are BUILT but not yet run:
`Source\CareyFight.cs`, `Source\CareyLoot.cs`, `Source\CareyMusic.cs`, `Defs\MotherCarey.xml`, `Defs\CareyLoot.xml`,
and her nest in `Source\Carey.cs` (see section 10 and 10.1). The omen, the lunch raids and her at sea (section 3) are still design only. Section 9, the gull you raise and ride, is
built: see its own status line. Her painted kit is `Source\RocPaint.cs`; the offline preview that poses it
(`Design\roc-preview\tool`, `sh build.sh`) made:

- `Design\roc-preview\carey_sheet.png`: every pose, the nest, the egg, the chick, her petrels, with people for scale
- `Design\roc-preview\carey_soaring.png`: fair plumage, close
- `Design\roc-preview\carey_mourning.png`: mourning plumage, close

All numbers below are first guesses to be tuned in play.

---------------------------------------------------------------------------------------------------------------

## 1. Who she is

Sailors called storm petrels "Mother Carey's chickens": the little black birds that walk on the water ahead of a
gale. Nobody ever said what Mother Carey was. In Open Seas she is a storm gull the size of a roc, thirty-six tiles
from wingtip to wingtip, and the petrels really are hers.

She is a gull first and a monster second. That is the whole character: she is not angry at your colony, she is
interested in its lunch. She steals, she begs, she drops things on rocks to open them, she follows boats. She is
only a boss fight if you make her one, and the worst version of that fight is the one you cause on purpose.

Place in the progression: after the Beachcomber, before the Devil Whale. The Beachcomber teaches you to fight
something big on the beach. She teaches you that a threat can be somewhere you cannot reach. The Devil Whale then
takes the ground away as well.

What makes her different from the other four:

- She is the only one that lives in the sky, so her fight is about height, not position.
- She is the only one you can have a relationship with over years, and the only one whose hard fight is a
  consequence of something you chose to do.
- She arrives before the weather she belongs to, so even hostile players get value from watching for her.

---------------------------------------------------------------------------------------------------------------

## 2. The one new mechanic: height

She is always at one of three heights. Everything else follows from this.

| Height   | What you see                                   | What can hurt her         | What she can do          |
|----------|------------------------------------------------|---------------------------|--------------------------|
| High     | Only her shadow, soft and huge, crossing the map | Nothing                  | Watch, call, drop things |
| Low      | Herself, with a hard shadow close under her     | Ranged weapons, turrets   | Every attack she has     |
| Grounded | Folded, standing, about nine tiles long         | Anything, melee included  | Peck, wing buffet, take off |

- The shadow is the telegraph. It always arrives before she does, it grows sharper and nearer to her as she comes
  down, and the tile under the middle of it is where she is going.
- Changing height takes time (about two seconds between neighbours), and she cannot attack while climbing.
- At High she ignores roofs and walls completely. At Low she cannot enter roofed cells, so roofs are real cover and
  a courtyard is not.
- Implementation note: one Thing that is never a normal pawn target while High (untargetable, no collision), drawn
  with a height offset and a separate shadow quad. (Check how the Devil Whale draws its breach before writing this.)

---------------------------------------------------------------------------------------------------------------

## 3. Meeting her (no fight needed)

### 3.1 The omen

A day before any storm, tsunami or tidal event the mod already has, a scatter of storm petrels comes in over the
water and her shadow crosses the map once, high. No letter, only a quiet message the first time. Players who learn
to read it get a free day of warning for the whole weather system.

### 3.2 The raid on your lunch

Now and then (more often the more raw food is stored outdoors) she comes down. She lands at the food, eats a meal's
worth times thirty, takes one thing that shines (silver, gold, a bionic left on a shelf, a sculpture), and leaves.

Your choices, all valid:

- Let her. It costs food and one item. The item goes to her nest (see 3.4), where it can be found again.
- Scare her off. Sustained fire while she is Low or Grounded makes her leave with no fight, but she remembers.
- Feed her. Raw fish left in a marked spot by the shore counts as an offering. A fed gull does not raid, and brings
  things back: flotsam, a chest from a wreck, a message in a bottle (a quest lead), once a live castaway.

### 3.3 At sea

She follows a ship the way an albatross does. While she is with you: a tailwind (faster travel), calmer swells and
better fishing. Shoot her at sea and you get what the Ancient Mariner got: a dead calm for days, no wind, no fish,
and a mood debuff on the whole crew named for it.

### 3.4 The nest

Once a year she picks a stretch of your shore, or a sea stack if the map has one, and builds: eleven tiles across,
driftwood, spars, rope, kelp and everything she has stolen from you, worked into the wall where you can see it.
One egg, as long as a person.

- She guards a radius. Crossing it earns a warning (the long call, a low pass), then a peck, then the fight.
- Everything she stole is in the nest wall and can be taken back, at that risk.
- If the egg hatches (about a quadrum) the chick stays one more season. It begs at your colonists, loudly, and can
  be fed. A colony that lets it fledge is on good terms with her for good: **she never raids or steals from that
  colony again**, she still brings the omen, and she leaves gifts when she passes (pinions, down, see 6).
- The egg is worth far more than that. A stolen egg, kept warm, hatches into a storm gull of your own, and a storm
  gull of your own grows up to be as big as she is and can be ridden (section 9). That is the reason to steal it,
  and the price is section 5.

### 3.5 Taking the egg

This is the door to her second form. Take the egg, break it, or kill the chick, and she leaves without a sound.
She comes back with the next storm, and she is not the same bird (section 5).

---------------------------------------------------------------------------------------------------------------

## 4. The fight in fair weather

Triggers: hurting her badly, staying in the nest's radius, or attacking the chick. She fights to drive you off, not
to the death: at a quarter health she breaks off and stays away for a year, unless you ground her first.

Her attacks. All but the last two are made from Low; each begins at High so the shadow warns of it.

1. **The stoop.** The shadow stops over a target and shrinks. Two seconds later she comes straight down, wings
   shut, and hits one tile and everything next to it. On water it throws a swell outward that capsizes small boats;
   on land it stuns and throws. Then she is Grounded for a moment, bill buried. This is the opening to hit her.
2. **Snatch and drop.** A low pass, feet out. She takes one pawn or one animal, climbs, and drops them from a
   height onto the hardest ground she can find, the way a gull opens a clam. Shooting the red spot on her bill
   makes her let go early, which is survivable. A pawn in heavy armour is too heavy and gets shaken instead.
3. **Bombing run.** She picks up a boulder, a chunk or a drifting wreck and flies a line across the base at High.
   You see the shadow of the bird and the smaller shadow of the stone separate from it. This is Sinbad's roc.
4. **Wing gale.** Hovering Low, braking with everything spread, she beats a cone of wind: it shoves pawns and loose
   items, turns arrows and slow projectiles aside, puts out fires, and throws sand or spray that cuts accuracy.
5. **The long call.** Head down, then thrown back. Every gull and petrel on the map answers and mobs one target:
   small damage, a lot of it, stolen held items, and a filthy area afterwards. The call is also her morale move:
   it gives colonists a short fright.
6. **Spit.** Fulmars throw stomach oil. So does she, in a line: it mats clothing (insulation lost until washed),
   slows, and burns very well if anything lights it.
7. **Grounded: peck and buffet.** A reach of four tiles with the bill, and a wing sweep that knocks down everything
   on one side of her.

How you win:

- **Roofs.** She cannot stoop through a roof or snatch from under one. She can bomb one.
- **Flight feathers.** Each wing is a hittable part while she is Low. Break enough primaries on one side and she
  cannot hold height: she comes down Grounded and stays there until she has rested. This is the main route.
- **Bait.** Fish in the open brings her down where you want her, once per fight. Gulls do not learn.
- **The red spot.** A small, hard target on the bill. Hitting it interrupts whatever she is doing with it.
- **Nets and harpoons** hold her at Low for a few seconds each. (New gear: the mod has none yet.)

---------------------------------------------------------------------------------------------------------------

## 5. Mother Carey in mourning

If you took the egg. She returns inside the storm, soot black like her petrels and with their white rump, with
corposant (St. Elmo's fire) burning blue on her wingtips, her bill and her eyes. This one is to the death, and it
is meant to stand next to the Devil Whale in difficulty.

- The storm is hers: it starts when she arrives and ends when she does. Rain, low light, short sight ranges.
- Every fair-weather attack, faster, and she no longer breaks off.
- **Thunderhead.** Lightning walks along under her shadow while she is High. For the first time, the shadow itself
  is dangerous, which turns everything the player learned in the fair fight on its head.
- **Corposant.** Her wingtips arc to metal when she passes Low: turrets and anything powered near her path short.
- **The flock.** The petrels are thick enough to count as weather: they block line of sight in patches that move.
- **The dirge.** Her call is now lower and longer. Colonists who hear it get a grief thought, worse for parents.
- Grounding her still works, and is the only way: but a grounded Mother Carey in mourning keeps the lightning.

When she dies the storm stops at once, the petrels settle on the water around her and stay there for a day, and
nothing about the letter congratulates you.

---------------------------------------------------------------------------------------------------------------

## 6. What she leaves

From gifts (friendly route), from the nest, or from her body:

- **Roc pinion.** One flight feather, taller than a person. A two-handed weapon in the Hammerfall and pincer
  pattern (weapon, hediff, gizmos): *Gust* (cone shove), *Updraft* (leap over walls and water), *Feather volley*.
- **Mother Carey's mantle.** A cloak of her feathers: rain and cold do nothing to the wearer, and falls and
  throws (hers, the crab's, the whale's) become glides.
- **Roc down.** The best insulating textile in the mod, in small amounts.
- **Talon**, **gizzard stones** (ballast-smooth, valuable), **the wishbone** (two colonists pull it; one gets an
  inspiration and the other a small sulk).
- **The survey band.** She wears one on her right leg. Somebody ringed her once. It has a number and the name of
  an institute nobody has heard of, and it is a quest lead.
- **Peace** (friendly route only). She stops stealing, and her gifts keep coming. Flying is not on this route:
  nobody rides Mother Carey.
- **A petrel in a bottle** (mourning route only). It knows the weather a day ahead. It does not like you.
- **The egg**, if you took it: your own storm gull (section 9).

Two routes, two different sets of rewards: peace and gifts, or a mount and a vendetta. Neither is the
"right" one.

---------------------------------------------------------------------------------------------------------------

## 7. How she looks and sounds

Art (painted, see the sheet):

- A kit of jointed pieces so one set of art does every pose: each wing is an arm, a forearm and a hand of ten
  primaries that turn at shoulder, elbow and wrist; a separate folded wing; the body; a head on a neck that turns
  to look at people; a tail fan that spreads; webbed feet with talons a gull has no business having, one of them
  wearing the survey band.
- Fair plumage is a great black-backed gull: white head, breast and tail, slate mantle and wings with a white
  trailing edge, black wingtips with white mirrors, a yellow bill with the red spot, a pale eye in a red ring.
- Mourning plumage and the corposant glow layers are separate textures of the same pieces.
- Poses already checked in the preview: soaring, gliding, the stoop, braking with feet out, folded on the ground.
- Her shadow is drawn from her own silhouette, blurred and offset by her height.

Sound and music:

- Her cry is the motif: the long call of a gull, pitched down until it is the size of the bird.
- Fair fight: a concertina and tin whistle shanty that the storm keeps trying to turn into a reel. A wind layer
  rises and falls with her height, so the player can hear where she is without looking.
- The stoop: the music drops out to one falling whistle, then the hit.
- Mourning: the same tune in a minor key, slow, with the petrels as a constant high layer.

---------------------------------------------------------------------------------------------------------------

## 8. What building her would take

In the order it should be done, each step testable on its own:

1. Drawer: pose the kit in game (the maths is already in `RocMain.cs`: `Bird`, `Wings`, `Head`), the shadow, and
   the three heights. A dev gizmo to cycle poses.
2. The body in the world: a multi-cell Thing with wing parts as hit regions, untargetable while High.
3. Flight: paths that ignore terrain, banking turns, climbing and descending, landing and take-off.
4. The omen and the raid (no combat). This alone is a shippable feature.
5. The nest, the egg, the chick, and the relationship state.
6. The fair-weather attacks, one at a time, then grounding.
7. Loot, starting with the pinion (it reuses the pincer's code almost whole).
8. Mourning: plumage swap, storm ownership, thunderhead, corposant.
9. Music and sound.

Open questions for the author:

- Should the friendly route be possible on every difficulty, or should higher storyteller settings make her raid
  harder to tolerate?
- Should Mother Carey in mourning recognise the gull you raised from her egg?
- With Anomaly active, is the egg a study object?

---------------------------------------------------------------------------------------------------------------

## 9. The gull you raise and ride (as built)

This section describes code that exists, not a plan. The author has flown her in the game (take-off, soaring, grab and
drop work); the fixes from that first flight, and everything else here, have not been run yet. Source:
`Roc.cs` (the bird and her flight), `RocRiders.cs` (buttons and what protects the riders), `RocStrike.cs` (dive,
grab, drop, the bosses' answers), `RocFx.cs` (shockwaves and falling things), `RocPet.cs` (her own mind),
`RocTravel.cs` (the world map), `RocYoung.cs` (egg and chick), `Carey.cs` (the mother at her nest). Defs:
`Defs/StormGull.xml` and `Ships/Defs/StormGullVehicle.xml` (two def files with one name in different load
folders shadow each other: the game loads only one).

### 9.1 Getting one

- Event "A storm gull is nesting" (`OS_GullNesting`: home maps, from day 15, at most once in 30 days). A 3x3 nest
  appears on open ground with one egg in it, and Mother Carey circles above.
- Leave the egg alone and it hatches in the nest in about 6 days. She leaves with the chick, leaves gold and
  silver behind, and is marked a friend (`RocWorld.careyFriend`). In the design a friend no longer steals; the
  raids on food are not built yet, so nothing reads that mark so far.
- Take the egg and she sees it. She is marked robbed, turns to mourning plumage, and stoops every 8 seconds on
  whoever carries the egg while it is under open sky: two talon cuts, a stun, and the egg knocked out of their
  hands. An egg left lying in the open for 4 seconds she takes back. Under a roof she cannot reach it; after a
  day of that, or 14 stoops, she gives up and leaves.
- A stolen egg must be kept at 10 to 45 C. It hatches in 6 days into a chick that belongs to the colony
  (`OS_Gull`, an animal).
- The chick grows for half a year. When grown, and standing within 28 cells of open unroofed ground big enough
  for her, the animal is replaced by the rideable gull and keeps its name.

Dev menu, for testing without waiting: "Storm gull: nest at the mouse", "egg at the mouse", "chick at the
mouse", "grown, at the mouse", "all young grow up".

### 9.2 What she is

A Vehicle Framework vehicle with a Vehicle Map Framework deck (`OS_StormGull`), so she needs both of those and
Ocean Expansion; without them the egg and chick still work but she never becomes rideable. The deck is 2x4: the
howdah on her back. Pawns walk on and off it, build on it and shoot from it as on a ship's deck. The bird drawn
around it is far larger and is drawn by the mod, not by the vehicle. She cannot be boarded by pirates and the sea
does not push her about.

Three heights: on the ground, soaring (level 1), soaring high (level 2).

| Height | Riders | The gull |
|---|---|---|
| Ground | as on any deck | walks; can be hit by anything |
| Soaring | 55% of hits from off the deck miss | faster, wings spread; only shots and explosions reach her |
| High | cannot be hurt from off the deck, cannot be targeted, not drawn, names not shown | same as soaring |

In the air she never stops. She circles a point until told to circle somewhere else; a move order given to her
in the air becomes that point.

### 9.3 Buttons

- Ground: **Soar** (needs someone on her back, and no roof over her).
- Soaring: **Soar higher**, **Land** (pick the spot), **Circle there**, **Grab** (pick the spot), **Drop** (when
  she holds something).
- High: **Come lower**, **Circle there**, **Dive** (pick the spot), **Drop**, **Take off** (world map).

Right-click anywhere on the map while she flies is "Circle here": the ground under the spot does not matter, water
or rock. Nobody can step off the deck or come aboard while she is in the air.

While she is off the ground the deck is closed to pathing (the deck framework's own "airborne" rule is switched on
for her), so undrafted riders no longer try to walk off. The 15-tick check that puts strays back is kept as the
backstop.

Drawing order in the air. Soaring: the howdah, its floors, furniture and riders are drawn above her feathers, and
shots fired from her back are drawn above that. High: everything on her back is under her and hidden.

Landing. She can come down wherever a five-cell-wide patch is unroofed and free of walls and buildings, with dry
ground under her middle (a 3x3) and nothing worse than shallows under her edges. Rock chunks, items and plants do
not stop her. A spot the vehicle framework also calls walkable is taken if one lies within 5 cells of the nearest
patch that fits; otherwise she takes the nearest patch. The search goes out 18 cells from the spot picked.

### 9.4 Grab and drop

Grab swoops to the spot, takes everything in the 3x3 under her (items, and creatures up to roughly rhinoceros
size; not vehicles, not leviathan parts, not your own people; at most 12 things) and climbs again. Drop lets it
all fall on the spot she is over. What she holds is drawn back on her tail, three across, well clear of the
howdah, so it is not taken for what is aboard.

- Rock and slag chunks land as a crush and a shockwave: radius 3.9 from soaring, 6.2 from high. In water they make
  a splash instead and sink (in the sea, and in any water too deep to wade; in shallow inland water they stay);
  what is in the water near them is still knocked about.
- Anything with an explosive comp goes off where it lands.
- Creatures take 3 blunt hits from soaring and 6 from high, halved in water, and are stunned.
- Anything else is simply set down.

### 9.5 The dive

From high only. She comes straight down on the chosen spot and ends on the ground.

- Everything within about 4 cells under her is crushed: three heavy blunt hits to each creature, 520 damage to
  each building, plants flattened.
- On land a shockwave runs out to 11.5 cells, hurting, stunning and shoving what it reaches, and damaging
  buildings with falloff.
- In water there is a great splash and sixteen swells run out in a ring; the wave only touches things in the
  water.

Onto a leviathan:

- **Devil whale**: heavy damage to the head. The first time, a letter warns what may happen next time. Every
  time after that there is a 25% chance it throws every rider off and she flies away, coming back when the whale
  is gone.
- **The Feeder**: heavy damage (at least 8% of its health), and a 50% chance it takes hold and drags her under.
  The riders go overboard, what was on the deck floats out, and the gull is lost for good.
- **The Beachcomber**: heavy damage, and a 10% chance it catches her in the pincer and throws her 16 cells. She
  and the riders are badly hurt and stunned.
- **God**: she will not stay. The moment it appears she puts her riders down, leaves the map, and returns when
  it is over.

### 9.6 With nobody aboard

She is her own bird (`RocPet`). She stays near where she last landed and walks a little. She takes off by
herself to stoop on hostiles that are out under the open sky (talons, stun, shove, then round again), and to
carry things that are lying in the open to the stockpile they belong in. With nothing to do she lands.

She only carries a thing that is more than 8 cells from its stockpile, and only to an unroofed stockpile or
shelf. On a map stacked by As Above, So Below she keeps to the surface level: the item, the stockpile and any
raider she goes for must all be on that level. All her flying is held inside that level's area, and she
arrives on and leaves the map over its edges.

### 9.7 The world map

**Take off** at high level opens the world map; pick a tile and she leaves over the map edge with everyone on
her back, and becomes a world object (`OS_GullFlight`) that flies there. Over a tile she can **Fly on** to
another or **Descend**; where there is no map, descending makes a temporary one (`OS_GullCamp`) that lasts while
she or any colonist is on it.

### 9.8 Not built, and not known

Not built: Mother Carey's own fight (sections 4 and 5), her loot (6), the omen and the raids on food (3.1 to
3.3), music. Only her nesting and her guarding of the egg exist.

Not known until it is run in the game:

- how the deck's floor, buildings and pawns layer against the drawn bird: they may sit under her body, or still
  show at high level;
- whether a vehicle with a deck survives being held off the map during world travel and flying away, and comes
  back with its deck intact;
- whether the pincer's throw damages her as intended;
- the sounds (two wing beats, three cries) were generated and have not been listened to.

Known rough edges: creatures she grabs drop out of their raid group; she sets hauled things down without
checking for a roof; with nobody aboard she takes off for any hostile in the open, however small.

---------------------------------------------------------------------------------------------------------------

## 10. Her fight (as built, not yet run)

`Source\CareyFight.cs` (with `Source\Carey.cs` for the nest and the drawing), `Defs\MotherCarey.xml`. All numbers are
first guesses.

Heights. Her whole drawn body is a target at every height (changed after the first play-test: "You cant even shoot
at her while she's flying"). Twelve hit pawns follow her: three down the body, four along each wing (folded in to
her sides when she is on the ground), one on the red spot on the bill. A postfix on `GenUI.ThingsUnderMouse` makes a
click anywhere on her silhouette (body, head, either wing, bill) select or target the nearest part of that kind.
High (alt 1.3 and up): shots and blasts reach her at 70%. Low (under 1.3): shots and blasts at full force, melee
does not. Grounded (under 0.15): melee reaches her too (anywhere along her folded body), and every hit counts 1.4
times. A net or harpoon now hits her at any height and drags her down to Low (0.03 a tick) instead of snapping her.

Health. Fair weather 16,000; in mourning 42,000. Each wing has its own flight feathers (2,400 / 4,500); a hit on a
wing takes 1.3 times the damage from them. Either wing at zero: she comes down and rests 30 s (25 s in mourning),
pecking (reach about 4 tiles) and buffeting one side; then her feathers are back to 60% and she climbs. 70 damage to
the bill makes her let go of what she is doing: a carried pawn is dropped early from half the height.

Fair weather starts by: about 250 damage to her within 20 s while she is low at her nest or visiting; or someone of
the colony staying within 6 tiles of the nest (warned at once, pecked after 25 s, fight after 50 s). At a quarter of
her health she breaks off for a game year, unless she is on the ground then (she can be finished while she rests;
if she gets up still under a quarter, she leaves). With nobody under the open sky for about a minute she leaves too.
While she keeps away (and once she is dead, or at war with you) no nest comes.

In mourning: if her egg was taken and she gave it up (out of reach for a day, worn out, the egg hatched or was
destroyed), she comes back with the next rain or thunderstorm on a home map (a 35% roll every in-game hour of a
storm). The storm is hers: thunderstorm while she fights, clear the moment she dies. Lightning under her shadow while
she is high (every 140 ticks) and round her while she is down; her wingtips EMP turrets and powered buildings within 8
tiles when she passes low; her call gives everyone of the colony within 35 tiles a -8 mood memory for a day. Attacks
come faster, and she never breaks off.

Attacks: the stoop (2 s of her mark shrinking on the ground, then she comes down: 2 blows on everything within 1.6
tiles, a shockwave on land or a splash and swells on water, then 4 s buried), snatch and drop (pawns of body size 2 or
less, not under a roof; more than 10 kg of apparel and she only shakes them; dropped from height on the hardest ground
within 28 tiles), the bombing run (the nearest rock chunk, or one she makes, dropped from height on her target; the
only thing she does to someone under a roof), the wing gale (hovering low, a 76-degree cone 13 tiles long: shoves,
short stuns, fires out), the long call (a short fright for colonists near, then petrels peck one target ten times
and make them drop what they carry), spit (a low pass laying fuel puddles in a line 20 tiles long).

Ships (added after the play-test note "Mother carey doesnt target ships"). Her marks are anyone of the colony under
the open sky of her map, and now also: the colony's ships on her sea (any vehicle but the ridden gull), and anyone of
the colony on the deck of a ship afloat there. A deck is a map of its own; she goes by where a deck cell lies on the
sea (`Decks.SeaPos`), and a deck roof (a cabin) shelters whoever is under it as a roof ashore does. Choosing, a ship
counts as 10 tiles further off than a person on it, and a ship as her mark doubles the chance of a bombing run.
- The stoop: a ship within 1.8 tiles of the strike (plus half the ship's length) takes 2 blunt blows of 70 (95 in
  mourning); everyone out on its deck within 1.8 tiles takes the same as on land (2 x 24 / 32, a 4 s stun).
- The bombing run: 46 ticks after she lets go (the fall), the stone hits any ship within 1.6 tiles plus half its
  length for 45 (60) and whoever is out on a deck within 1.6 tiles for 18 and a 1.5 s stun.
- Snatch: people on a deck can be taken; never a ship. The long call: with a ship as her mark, the petrels go for
  someone out on its deck (people first). Spit: the line of fuel falls on decks it crosses too, and oils whoever is
  standing in it. The wing gale: people on a deck in the cone are knocked flat (a 45-tick stun) rather than shoved.
  Her fright and dirge reach decks within 35 tiles. Grounded, her peck can hit a hull (2 x 30-42 blunt, 40-55 in
  mourning) and her buffet hits people on a deck beside her (no shove).

She dies: 500 of the storm gull's meat and 120 of its leather (700 and 160 in mourning), and her petrels sit where she
fell for a day. No corpse is drawn.

Dev menu (Open Seas): "Mother Carey: fight (fair weather)", "fight (in mourning)", one entry per attack ("stoop now",
"snatch now", "bombing run now", "wing gale now", "long call now", "spit now"), "break her wing (ground her)", "down to
30% health", "vendetta (back with the next storm)", "forget everything".

Not built: the chick staying a season, the omen and the lunch raids (so "she stops stealing" on the friendly route has
nothing to stop yet), and the one falling whistle on the stoop (the tune ducks under the wind instead).

### 10.1 What she leaves, and the gear against her (as built, not yet run)

`Source\CareyLoot.cs`, `Defs\CareyLoot.xml`, art from `Source\AudioGen\CareyLootArt.ps1` (Textures\OpenSeas\Items and
Textures\OpenSeas\Carey), music from `Source\AudioGen\CareyYar.ps1` (and the wind from `CareyAudio.ps1`) played by
`Source\CareyMusic.cs`.

- **Her body** (`OS_CareyRemains`, 3x3, drawn folded by CareySea with her head turned over): she comes down on dry
  open ground near where she died (searched out to 30 tiles). "Take what Mother Carey left" is a 2500-tick use job.
  It gives 1 roc pinion (2 in mourning), 80-110 roc down (120-150), a talon, 8-14 gizzard stones, the wishbone, the
  survey band, her meat 500 (700) and leather 120 (160), and in mourning the petrel in a bottle. Untouched, it goes
  in 15 days and leaves 30 down.
- **Roc pinion**: melee 14 blunt / 19 stab, -0.1 move speed. Gust (cone 9 tiles, about 44 degrees each side: shove
  2-3, 45-tick stun, 4 x melee damage factor, fires out; 15 s), Updraft (vanilla PawnFlyer, up to 18 tiles; 20 s),
  Feather volley (7 quills, 9 dmg arrow, AP 0.35, range 26; 15 s). Own people and allies spared unless aimed at.
  Walking: the holder's routes cross walls and anything else a thing blocks, if no roof covers the wall or the cells
  either side of it (PinionPaths.cs). A blocked cell costs the same as an open one (diagonals too), so they take the
  shortest line over the wall rather than walking round to a door. Walled-off
  places with open sky count as reachable. On ship decks too (thwarts, cabin walls), never past the hull edge.
- **Mother Carey's mantle**: tailored from 70 roc down (ComplexClothing, Crafting 6). Shell layer, insulation cold 55 /
  heat 12. Worn, it is drawn with its own textures (`Source\AudioGen\CareyMantleArt.ps1`: her slate mantle in rows
  of feathers, black white-spotted tips on the hem, white down lining the front opening and a white ruff, over the
  outline of a vanilla-shaped duster for each body type). +2 pawn beauty, +30% social impact, +25% negotiation,
  +6% trade price improvement; tagged Royal and RoyalTier2-7, so it meets every royal title's torso requirement up
  to the highest; never generated on other pawns. Wearing it: +8 mood ("wearing Mother Carey's mantle", from its
  hediff). Its hediff strips the soaking-wet thought every 250 ticks. Her drops
  (`RocStrike.Land`) land the wearer unhurt; the crab's and the whale's throws stun them a quarter as long.
- **Roc down**: fabric stuff, cold 48 (synthread is 22), heat 10, flammable. **Talon**: knife, 15 cut / 17 stab.
  **Gizzard stones**: 90 silver each. **Wishbone**: use with the nearest free colonist within 12 tiles; the winner
  gets a random inspiration (or +5 mood), the loser -3 opinion of the winner. **Survey band**: reading it generates
  the vanilla `OpportunitySite_ItemStash` quest once. **Petrel in a bottle**: on a home map it picks tomorrow's
  weather from the biome's weights and forces it when the day comes.
- **Peace and gifts**: with `careyFriend` (the egg hatched in her nest), about once a fortnight she drops a moulted
  pinion, down, gizzard stones or silver near a colonist.
- **Bait**: the first time in a fight she is high and choosing, any fish item in the open (defName or a category with
  "Fish" in it) brings her down onto it. She eats up to 20 and stays on the ground 20 s (15 in mourning), pecking.
  Once per fight.
- **Storm net** (crafting spot or tailor's bench, 40 cloth + 15 steel; range 15, a 2.5 s stun on people) and
  **harpoon gun** (machining table, Gunsmithing; 22 dmg, AP 0.45, range 28). A hit while she is low holds her below
  0.9 height and nearly still: net 5 s, harpoon 4 s. A held stoop, call or bomb run becomes a climb she cannot finish.
- **The flock** (mourning only): three patches of petrels, radius 2.6, circling 7-10 tiles round her target. A
  postfix on `Verb.CanHitTargetFrom` stops any ranged shot whose line passes through one.
- **Her oil**: the spit line gives everyone it crosses `OS_CareyOil` (0.5 severity, +0.35 a hit): comfortable minimum
  +10 / +18 degrees, flammability +0.6 / +1.0, moving -10% / -20%, and 2-6 damage to every piece of clothing. It
  wears off at 0.6 a day; standing in water takes 0.15 every 2 s, rain under the open sky 0.04.
- **Music**: her theme is YAR, the track the player chose (`Source\AudioGen\CareyYar.ps1 -Mp3 <path to YAR.mp3>`
  decodes it with Windows' own transcoder and writes both themes). Carey_Fair is YAR as it is, 4:11, silence trimmed
  and the end crossfaded into the start (48 kHz stereo). Carey_Mourning is YAR remixed: played at 0.85 speed like a
  tape running down (about 2.8 semitones lower), low-passed to about 2.6 kHz as if heard through the storm, in a long
  dark reverb, over a low storm rumble, swelling slowly every 11 s; 4:54 (32 kHz stereo). Carey_Wind (24 s, from
  `CareyAudio.ps1 -WindOnly`) follows her height. The synthesized shanty from the first build is retired (running
  `CareyAudio.ps1` without -WindOnly would write it back over YAR). The tune ducks to 18% and muffles while she marks and makes a stoop. It yields to the Devil Whale, the
  Feeder, the god and the Beachcomber's fight.
- Dev menu: "Mother Carey: leave her remains at the mouse", "all her loot at the mouse", "a gift now (friendly route)".
