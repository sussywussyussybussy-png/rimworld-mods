# The aquatic anomalies: AI overhaul brief (the single source of truth for the species agents)

The user tested the first implementation (by another AI, "Codex") and found it hollow: most anomalies had no AI at
all (one shared component whose think tree only idled), "the Crew" was one pawn instead of three bodies, the
Patient Guest arrived hostile and attacked at once instead of waiting for its appointment, the Wrong Shore was "just
a small animal", and **every anomaly was silent**. The user's words: "scrap ALL of codex's work when it comes to ai
... the ai for each and every anomaly needs a complete overhaul." The sprites (Aquatic/Textures/OpenSeas/Tides/...)
are fine and stay. The old code is archived in Design/codex-old/ (read it for ideas only).

## What exists now (the framework, already written and compiling)

- `Source/Tides/Framework.cs`: `TideProperties` (comp props: `species`, `behaviour` (Type), `station`, `call`,
  `ambient` (looping SoundDef played at the pawn while spawned), `rule`, `waterOnly`, `arriveHostile`, `bodies`),
  `TideBehaviour` (abstract; ONE subclass per species = the anomaly's whole mind; hooks: `Arrive`, `ArrivalLetterText`,
  `ArrivalLetterDef`, `Tick`, `TickInterval` (every 60 ticks, not downed), `TryGiveJob` (called by the think tree),
  `InspectExtra`, `Gizmos`, `OnDamaged`, `OnKilled`, `OnDowned`, `OnStudied`, `OnSpawned`, `OnDespawned`,
  `DrawExtra` (per frame), station hooks `ServiceLabel`/`ServiceOptions`/`ReadyForService`/`StationOperational`/
  `Pay`/`Service`, `MindContext`, `ExposeData` (save your fields!)), `TideEntity` (the comp; `groupId`, `home`,
  `quietUntil`/`Quiet`/`Settle(hours)`, `station`, `lastService`), `JobGiver_Tide` (think tree -> `TryGiveJob`),
  `JobGiver_TideDrift` (fallback: wander near home water), patches: anomalies never sink (Waves KeepsAfloat), the
  `waterOnly` ones never leave water (Waves StaysInWater), they breathe water (Ocean Overhaul), study -> `OnStudied`.
- `Source/Tides/Kit.cs` (`TideKit`): `HasSea`, `IsWater`/`IsSea`/`IsDeep`, `Colonists`, `PlayerPawns`, `Nearest`,
  `ByWater`, `TryWaterCellNear`, `NearestWater`, `NearestShore`, `Offshore`, `DistanceToLand`, `MakeHostile`
  (Entities faction: colonists and turrets fight it) / `MakeNeutral` (no faction) / `Hostile`, jobs `Goto`, `Wait`,
  `Attack`, `Force`, `Doing`, acts `Drag` (pull a pawn N cells toward a cell, e.g. into the water), `Hurt`, `Stun`,
  `Teleport`, `PullUnder` (a body dragged under and gone, with a letter), groups `NewGroup`/`Group`/`SpawnBody`
  (extra bodies of one arrival), sanity `Sanity(p, delta)` / `SanityOf(p)` (VAE Insanity, soft; see
  Design/briefs/vae-insanity.md: loss <= -0.02 shows a message; 0 starts madness), `Thought`, `CanHear`, `CanSee`,
  `Say` (floating words, optional message), `Play`/`PlayOnCamera`, `Shake`, `TakeNear` (keeper's price).
- `Source/Tides/Arrival.cs`: `TideArrival` incident (only on an ocean or a beach: `TideKit.HasSea`), `Summon(kind,
  map, near)` (spawns, sets group/home, calls `Arrive`, sends `ArrivalLetterText`), `Shore(map)`, the vault's place
  worker, and the dev menu "Open Seas > Summon an aquatic anomaly..." which lists EVERY species automatically (and
  `TideDebug.Extra` for non-pawn ones like the Dead Sea).
- `Source/Tides/ShoreStation.cs`: the stations (parley rail, offering platform, black basin, keeper's desk, shore
  bell, cold cradle; defs in Aquatic/Defs/Stations.xml) and the keeper job; they call your station hooks.
- Defs: `Aquatic/Defs/Framework.xml` (base race `OS_TidePawn`: think trees `OS_TideMind`/`OS_TideConstant`, body
  Devourer, entity flesh, holding-platform comps...), `Aquatic/Defs/Species/<Name>.xml` (each species' race ThingDef,
  PawnKindDef, EntityCodexEntryDef, arrival IncidentDef: YOURS to edit), `Aquatic/Defs/Calls.xml` (Codex's 18 shared
  SoundDefs `OS_TideSound_*`, files in Aquatic/Sounds/OpenSeas/Tides/; you may reuse them).
- Build: `powershell -NoProfile -ExecutionPolicy Bypass -File Source\Tides\Build.ps1 -Species A,B,C -Out <your temp
  dll>` compiles the framework plus only your species. NEVER build into Aquatic/Assemblies or 1.7/Assemblies (the
  game is running; the lead installs at the end).

## Rules for every species agent

1. **Only touch your own files**: `Source/Tides/Species/<Name>.cs` (replace the stub; one `public class <Name> :
   TideBehaviour` in namespace `OpenSeas.Tides.Species`; extra classes of yours may live in the same file, prefixed
   with the species name), `Aquatic/Defs/Species/<Name>.xml`, `Aquatic/Sounds/OpenSeas/Tides/<Name>/`,
   `Aquatic/Textures/OpenSeas/Tides/<Name>/` (new art only if needed). Do NOT edit Framework.cs, Kit.cs, Arrival.cs,
   ShoreStation.cs, Framework.xml, Stations.xml, Calls.xml or another species. If the framework truly lacks something,
   write the helper privately in your file and mention it in your report.
2. **C# 5** (csc of .NET Framework 4): no `$""`, no `?.`, no `=>` members, no `out var`, no `nameof`, no tuples, no
   pattern matching. Compile with Build.ps1 until clean.
3. **Real AI.** Every species must DO its thing on the map, visibly and on its own, with states that persist across
   save/load (`ExposeData`). Prefer job-based behaviour (return jobs from `TryGiveJob`; force urgent ones with
   `TideKit.Force`), timers in `TickInterval`, and `TideKit` acts. Use `TideKit.MakeHostile` only when it should be
   fought on sight; neutral otherwise. Check `comp.Quiet` (settled by a keeper) and behave accordingly. Respect
   `Bands.InSea(map, cell)` (stacked map levels). Never scan every cell every tick; scan pawns at most every 60 ticks.
4. **Sanity.** Each species uses `TideKit.Sanity` in a way specific to it (see its design), plus mood via
   `TideKit.Thought` or your own ThoughtDefs (prefix `OS_Tide_<Name>_`).
5. **Sound (the user's explicit complaint: "they're oddly silent").** Every species gets its OWN voice, synthesised
   with the toolkit `Source/AudioGen/AnomalyToolkit.ps1` (read Design/briefs/audio-pipeline.md; dot-source the
   toolkit; it has voices, formants, wet eating, clicks, bells, moans, reverb, an analyser; write a small generator
   script `Source/AudioGen/Tides/<Name>.ps1` and run it). At least: an idle/presence call (also the race's
   `soundCall`), a wounded and a death sound (`lifeStageAges` `soundWounded`/`soundDeath`), and one sound per
   signature act (attack, taunt, chewing, toll...), 2-3 variants each where it matters; a looping `ambient` where the
   design says it is heard continuously (sustainer SoundDef with `<sustain>true</sustain>`, `sustainLoop`, positional
   with a `distRange`). SoundDefs go in your species XML with defNames `OS_Tide_<Name>_<What>`. Check every WAV with
   the toolkit's analyser (no clipping, sane level). Positional sounds use `distRange` (e.g. 25~70) so they fade with
   distance; loud eaters and bells can be heard far (`onCamera` or large distRange).
6. **Hostility and combat.** Melee tools in the race def must match the creature (power, cooldown, capacities:
   Bite/Scratch/Blunt/Stab). Give sensible `MoveSpeed`, `baseHealthScale`, armor, `combatPower`.
   `MinimumContainmentStrength` by tier: Basic 30-45, Advanced 60-90, Ultimate 110-160.
7. **Arrival.** Only on an ocean or beach (the incident already checks). Keep the IncidentDef (tune `baseChance`,
   `minRefireDays`, `earliestDay`, `minAnomalyThreatLevel`). Write a strong `ArrivalLetterText` (restrained, eerie,
   never jokey; hint at the rule, never spell out the moveset).
8. **Capture.** All are capturable when downed (holding platform or the waterlocked vault); while held they are not
   spawned and nothing of yours runs. Study notes: 3-4 escalating fragments that teach the rule.
9. Write a short report: what it does now, the sounds, anything you could not do.

## Per-species designs (implement these; improve freely if it makes it scarier and still robust)

### BASIC (one colonist with a spear can end it; unsettling; teaches a rule)

**Underfoot** (station: parley rail). A pale, long-fingered thing that lives in the shallows under docks and along
the waterline. On arrival it marks the nearest colonist (`marked`). AI: it stays in WATER, moving to the water cell
nearest its mark whenever the mark is within 25 cells of water (knocking: a wet double-knock sound each time it
stops; the mark hears it and loses a little sanity, others nearby feel uneasy). When the mark stands or works on a
cell next to water (or on a dock/bridge/raft) for more than ~3 s, it ambushes: lunges out, bites (moderate), DRAGS
the mark 2-4 cells into the water (`TideKit.Drag`), then lets go and retreats to deeper water (neutral again) for 4-8
in-game hours. Becomes hostile only during the lunge (so colonists can fight back). If the mark goes far inland, it
waits at the nearest water, knocking at night. Station service "walk the rail": the keeper becomes the new mark (a
sacrifice of attention); with the keeper drafted-and-watching for 24 h it stays settled. Killing it is easy if you
catch it in the shallows. Sounds: wet knocks (2-3 variants), a low wet chuckle when it marks someone, splash-lunge,
pain/death gurgles.

**the Marrow Choir** (cold cradle). A barnacled knot of bone that cannot move (`doesntMove`). It sings when the
living pass. AI: a continuous low choral hum (ambient sustainer); every 60 ticks, colonists within 10 cells get
"resonance" (a hediff you define: bone ache, pain + moving -10%, severity grows while near, fades away) and lose
sanity slowly; pawns with low sanity (< 0.35) are compelled to WALK to it and stand singing (a mental state or a
forced job: go there and Wait, interrupted if drafted), and while singing their bones grow barnacles (small damage,
the resonance grows). Animals avoid it. When a pawn dies near it, it "adds the voice": the hum gets louder, its radius
+2. Cold cradle settles it (powered): the hum drops to a murmur and no compulsion. Sounds: the choir loop (several
detuned voices, human-ish vowels), a swell when someone joins, cracking bone, death = the choir collapsing into a
single voice that stops.

**the Ninth Bell** (shore bell). A translucent jelly that drifts offshore (`waterOnly`) with a bell inside it. AI:
moves slowly along the coast 8-20 cells from land. At dusk (18h) it tolls N strokes (N = 1..9, increasing each day;
real bell sound, under-water filtered). The colony must answer at the shore bell with N+1 strokes before midnight
(the existing station flow: options "Ring k strokes"). Unanswered (or wrong) at midnight: every colonist who HEARD it
(within 50 cells, can hear) is compelled to walk to the shoreline nearest the jelly and stand staring for 1-2 h
(forced job; drafted pawns resist), losing sanity, and one of them (the lowest sanity) wades in up to its neck. At
the ninth unanswered toll it surfaces, opens a mouth and swallows the nearest pawn in water (`PullUnder`, letter).
Answered correctly: it goes silent for the night and drifts away for a day (settled). Sounds: the bell (dry and
drowned variants, 3), a wet inhale when it opens, a "second bell" dissonant toll for a wrong answer.

**the Good Neighbour** (offering platform). A tall, thin figure in a sodden fishing coat with an empty-handed,
over-polite posture. AI: neutral. Each dawn it walks out of the sea to a spot near the colony (the colony's nearest
outdoor point within 15 cells of the shore), drops a gift (raw meat, sometimes odd: a tooth, a pearl, later meat that
is "too familiar" — human meat after day 3), stands beside it watching the colony until a colonist collects it (any
pawn hauls it) or until midday, then walks back into the sea. If a gift is left untouched or the colony gives nothing
back (offering platform service: meat), the next night it "collects what it is owed": it comes ashore hostile,
targets a colony animal (or, if none, the weakest colonist asleep outdoors), kills it and drags the body into the sea
(`PullUnder`). Attacking it while neutral makes it fight back hard (it is stronger than it looks). Sanity: watching it
stand there (colonists within 12 who can see it) drains slowly; eating its meat gives a thought. Sounds: slow wet
footsteps (reuse/vary), a polite throat-clear/hum, the drag, a long exhale.

**Shipmates** (cold cradle). A thing of wet rope and pale roots stuffed in an old coat; it remembers where the cargo
was stored. AI: comes ashore only at night (between 22h and 5h; by day it hides offshore). It sneaks to the colony's
stockpiles (items not forbidden in storage zones), picks up a stack (carry tracker), and carries it back into the sea
(destroy the item when it reaches deep water: "taken below"). Flees from drafted colonists within 8 cells (sprints
into the water). If cornered (attacked in melee), it fights with a rope lash (stun on hit). Over time (each night) it
brings one more "shipmate": a second body after night 3 (max 3 bodies; `SpawnBody`, same group). Sanity: colonists
who notice something missing at dawn lose a little; the one who sees it carrying lose more. Cold cradle settles all of
the group for two days. Sounds: creaking rope, dripping, a sea shanty hummed by something with no throat (3 notes),
the drop into water.

**the Extra Hand** (keeper's desk + a meal). A presence that takes a seat at the table. AI: mostly unseen: the pawn
has a semi-transparent sprite (draw it faint: in DrawExtra or by making it invisible via the vanilla invisibility
hediff/comp used by sightstealers, see Design/briefs/anomaly-entities.md section 3) and walks from the water to the
colony's dining tables at meal times (sits = waits next to a chair), "eats" a meal from storage (consumes one meal
stack unit). Each day a random colonist gains a thought "missing someone" (they remember a colonist who never
existed; vary the name generated from the colony's naming), sanity drain on all who eat at the same table. If no
extra meal is laid out (keeper's desk service: enter a name and leave a meal) for 2 days, at night it TAKES someone's
place: the colonist sleeping alone farthest from others is moved (teleported) into the nearest water, waking up
drowning (stun + drowning hediff from Ocean Overhaul if present, else blunt damage over time), and the Extra Hand
sleeps in their bed. If hit, it becomes visible and fights weakly then flees into water. Sounds: a chair scrape, a
spoon on a bowl, a whisper of a name, a wet gasp.

**the Heralds** (black basin). A shoal of silver hatchetfish with upturned eyes (a swarm: spawn 3-5 small bodies in
one group, `waterOnly`). AI: the shoal follows one colonist's reflection along the coast (marks the lowest-sanity
colonist); always in the water cells nearest that pawn, darting (fast, jittery repositioning). Whenever the mark is
within 6 cells of water, the shoal "looks up": a shimmer fleck + a chime-like chitter; the mark loses sanity. After
the shoal has followed the same mark for 3 days, it HERALDS: summons another anomaly (a random Advanced species via
`TideArrival.Summon`) that arrives targeting the mark (if it supports a mark; set a field via reflection or just
spawn near the mark), then the shoal disperses. Killing the fish is easy (fragile, they flee). Black basin service
("cover the viewing basin") resets the 3-day count. Sounds: glassy chitter, a high chime, a scatter splash.

### ADVANCED (a real threat with a signature mechanic)

**the Hail** (parley rail). A long pale thing with a too-human mouth that stays 15-30 cells offshore. A STALKING,
TAUNTING, SENTIENT predator. AI: marks a colonist. Every 1-2 in-game hours at night, and sometimes by day, it CALLS
the mark by name, in the voice of OTHER colonists ("Ana? It's me. Come down to the water."), floating text above it,
a voice-like taunt sound; the mark loses sanity, others who hear lose a little. If the mark's sanity drops below 0.3
or anyone answers it (parley rail "Answer the voice"), it is INVITED: becomes hostile, swims to shore and hunts the
mark (fast), hit-and-run: bite, then retreats into the water and taunts ("That hurt, didn't it?"), returns. It ignores
others unless attacked (then it fights whoever is closest). Silent vigil at the rail settles it for a day. Sounds:
taunt voices (formant voice, several phrases' prosody; 4 variants), a wet laugh, the lunge, pain/death screams that
sound almost human.

**the Gorge** (offering platform). A black gullet: a huge eel-throat. A SUPER LOUD AGGRESSIVE EATER. AI: moves through
water toward food: corpses (in water or within 3 cells of shore), animals near the water, fish, meat stockpiles near
the shore, eating loudly (chewing sound heard map-wide: onCamera loop while eating; all colonists who can hear lose a
little sanity per eating bout). Eating heals it and grows it (bodysize via a hediff stage? or just health). When there
is nothing left to eat, IT GOES SILENT (the danger): it surfaces near the nearest living thing by the water (colonist,
animal), lunges, bites hard, and drags the victim into the sea to eat. Attacks hulls (vehicles/rafts) within 18
cells: rams (damage) when hungry. Offering platform (18 meat) feeds it: settled 1 day. Sounds: a chewing loop (wet,
crunching, bones snapping; 3 variants), a gulp, a roar-scream on lunge, silence (no ambient when hunting is the
design: stop the chew loop abruptly).

**Hammerjaw** (black basin, "lower the dampers"). A mantis-shrimp-like thing with a mineral club. AI: territorial in
the shallows; moves slowly along the shoreline; when any pawn comes within 7 cells it STRIKES (ranged): a cavitation
flash (flash fleck, bright), then the snap (loud) a beat later; blunt damage 8-14 + stun 1.5 s to everything in a 2-cell
radius at the target; cooldown 4 s. Breaks doors/walls/hulls it can reach. Hostile only when someone is inside its
range (makes itself hostile, back to neutral after 1 h without targets). Sanity: the flash-then-noise gap leaves
witnesses rattled. Dampers settle it for 1 day. Sounds: the snap (cavitation crack), a click-clatter idle, a hiss.

**the Table** (offering platform: a meal). A wreath of hagfish feeding in strict order in the shallows; "there is room
for one more mouth". AI: stationary-ish in shallow water; whenever a colonist eats ALONE (no one within 6 cells), the
empty place calls them: a mental-state-like forced job: walk to the Table and sit (wait in the water at it); while
seated they are slimed (slow) and nibbled (bleeding cuts every few seconds) and lose sanity; drafted colonists can
pull them out (if the seated pawn is drafted or a colonist is adjacent and drafted, the seat breaks). It also eats any
corpse brought within reach. Hostile only to someone attacking it. Settled 1 day by laying a meal on the offering
platform. Sounds: wet slurping chorus loop (ambient), the "seat" call (a low beckoning hum), slime squelch.

**the Slick** (black basin, must be DARK). An oily patch where a hand struggles to the surface; its owner is still on
shore. AI: drifts along the coast toward light at night. When a colonist near the water stands in light (glow > 0.3)
at night, the Slick raises a REFLECTION of them: spawns a second body (same group, a dark wet copy: draw the Slick's
sprite tinted, or render the colonist's graphic darkened if you manage it) hostile to that colonist only, which hunts
it; the reflection is faster in light, slower in darkness, and dissolves at dawn or when the original is far inland
in darkness. Sanity: seeing your own reflection hunt you hurts a lot. Black basin service (cover; needs darkness) keeps
it from raising reflections for a day. Sounds: oily gurgle ambient, a "hand breaking the surface" splash, a whisper
that echoes the victim's breathing.

**the Nacre** (offering platform: stone grit). A huge shell holding half of a diver turned to pearl. AI: immobile on
the shore or shallows. Within 12 cells, pawns slowly accrue "nacre" (a hediff: stiffening; moving and manipulation
drop with severity; at 1.0 they are pearl: dead, replaced by a pearl statue: spawn some silver + a corpse? or a
custom "pearled colonist" sculpture art item). Insidious: being near it gives a positive mood ("pearl stillness") and
pawns with low sanity are drawn to sit by it. It opens and closes; when open (half of the time) the effect is 3x.
Grit offering keeps it shut 1 day. Sounds: a grinding shell open/close, a soft "song in the nacre" chime, crackle.

**the Log** (black basin: submerge the ledger). A ledger that washes ashore (an object-pawn: `doesntMove`), wet
pages filled in the handwriting of whoever last opened it. AI: each dawn it writes an entry about a colonist ("Ina
went into the water at noon.") shown as a letter/message; at that hour, unless the ledger was submerged (service)
since the entry, the prophecy acts: the colonist is compelled to walk into the sea (forced job toward deep water;
drafting stops it but costs sanity) or suffers the written fate (a drowning hediff/blunt "fall"). Studying it (or a
colonist reading it: OnStudied) makes the reader the next subject. Sanity: the named colonist loses sanity at the
entry and again at the hour. Sounds: pages turning wet, a quill scratch, a drip.

### ULTIMATE (colony-defining; awe and dread)

**the Patient Guest** (parley rail). A narrow eel that rises upright, polite and terrible. AI: arrives NEUTRAL (never
hostile on arrival), names a colonist (`marked`) and a date three mornings away (letter). Until then it is untouchable
in spirit: it stands in the water nearest the mark, following them along the shore at a distance, every morning
speaking the countdown; if attacked before the date it sinks (teleport to deep water away, splash) and returns hours
later, a little closer. Negotiation at the parley rail once a day (Social skill roll) moves the date. ON THE DATE it
becomes hostile and hunts ONLY the mark: very fast, very strong, ignores everyone else unless blocked or attacked
(then it removes the obstacle and resumes), rises out of the nearest water to the mark. When the mark dies it drags
the body into the sea and leaves (letter). If the mark leaves the map, it waits. Killing it is possible (Ultimate:
tough). Sounds: a polite whisper voice (formants), the countdown phrase variants, a rising scream at the appointment,
a wet rush when it moves fast.

**the Again** (cold cradle). A larva in a pile of hides that moults into an adult; killing an adult leaves a younger
one that remembers its killer. AI: larva stage (`doesntMove`-like behaviour: stays put, grows over 2 days; can be
captured easily), then adult (big, hostile ambusher that hunts from the water: surfaces near colonists by the shore,
attacks, retreats). Every adult that dies spawns a moult that hatches 18 h later as a new larva carrying its
generation and the killer as its mark; each generation is stronger (health/damage +20%) and hunts its killer first.
Cold slows the moult. Sounds: wet splitting, a clicking larva, a deep roar for adults, the moult crackle.

**the Swallow** (offering platform: heavy offering 45 meat). A vertical fold that opens offshore; water runs upward
into it; the horizon drops when it closes. AI: an immobile phenomenon far offshore (`waterOnly`, `doesntMove`).
Every ~6-10 h it INHALES for 30 s: everything in the water within 45 cells is pulled toward it (pawns, items,
vehicles: `Mover.TryShove` steps toward it every second), and anything that reaches it is swallowed (`PullUnder`;
vehicles take huge damage instead); the camera shakes, the sea darkens around it. Then it EXHALES: a monstrous swell
outward (`SwellSystem.SpawnFrom` with tier 4 in several directions). Heavy offering settles it a day. Sounds: a vast
inhale (rising roar of water), the close (a deep thud and the horizon "dropping": infrasound boom), a low tone ambient.

**the Sounding** (keeper's desk). A lead line that returns the same depth from every sounding; the keeper stops
saying the figure aloud. AI: an object on the shore (`doesntMove`). It needs a keeper (service). Without a keeper it
"sounds" a colonist each night: that pawn becomes obsessed with the figure: a forced job to walk into the water to
that depth (until the water closes over them: drowning danger) unless drafted; sanity drains. With a keeper, only the
keeper's sanity drains slowly, and the keeper must hand the book on (service again) before they die or break: if the
keeper dies, every colonist learns the figure at once (big sanity loss, several compelled walks). Sounds: a plumb line
splash, a counting whisper that never says the number, a bell buoy.

**the Crew** (cold cradle). Three pressure suits that support one another: **one sees (the Lookout), one feeds (the
Feeder), one gives orders (the Speaker)**. THREE PAWNS (three PawnKinds/races or one race with a role field; the
Speaker can share the existing sprite, the others tinted or repainted with Source/Art/ArtEngine.cs). AI: they arrive
together. The Speaker stays back in the shallows (never fights unless cornered) and issues orders with a muffled
radio voice; the Lookout climbs to a high/visible spot near the shore and MARKS the colonist it can see (line of
sight); the Feeder hunts the marked one, grabs them and drags them toward the Speaker in the water. If the Speaker is
downed, captured, settled (cold cradle) or killed, the other two FREEZE (stand still, defenceless) until the Speaker
recovers; if the Lookout dies, the Feeder attacks the nearest instead (blind rage, weaker); if the Feeder dies, the
Lookout and Speaker retreat into the sea. Sanity: the radio voice says colonists' names. Sounds: muffled radio
orders (formant voice + bandpass + crackle), helmet breathing, the Feeder's chewing, suit creaks.

**the Witnessed** (keeper's desk). A wet mark that rises from the water; the parts already described have hardened
into bone. AI: amorphous and slow while unobserved. Every pawn that SEES it (line of sight within 20) "describes" it:
its observation count rises; at 10/30/60 it gains bone (armor), a reach attack, then speed and hostility. When at
least 30 it hunts the colonist who described it most. Study accelerates it (OnStudied: +5). Unwatched for a day, it
loses definition (count decays). Keeper's desk "seal the notes" reduces the count by 20. Sanity: describing it drains
the describer. Sounds: wet creaking, bone growing (cracks), a whisper that repeats the last words written about it.

**the Dead Sea** (NEW, replaces the Wrong Shore; ULTIMATE; NOT ocean exclusive: any map with water). The water goes
black and whispers. Implementation: a GameConditionDef (+ its own IncidentDef on any map with >= 60 water cells, its
own EntityCodexEntryDef linking the source Thing) lasting 1.5-3 days; all water on the map is drawn black (an overlay
over water cells: section layer or per-frame mesh; cheap), an ambient whisper sustainer plays on camera; every pawn
or animal standing in water gets a hediff "the hands" that grows each second it stays in water and fades out of it;
the pawn visibly has pale drowned HANDS drawn gripping it (an overlay drawn over the pawn each frame, scaled by
severity; paint the hands texture with Source/Art/ArtEngine.cs); damage (bruises/crush) grows with severity until
death; on death in water the body is dragged down and DELETED (`TideKit.PullUnder` with a letter for colonists).
A source: a "drowned mouth" object in the deepest water that can be studied (CompStudiable, Ultimate knowledge) and
destroyed (it is in the water: dangerous) to end the condition early. Dev summon via `TideDebug.Extra`. Remove the
Wrong Shore completely (its defs are already gone; delete Aquatic/Textures/OpenSeas/Tides/WrongShore.png and its
codex icon if present, and any WrongShore references).
