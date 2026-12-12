# Fish redraw / cesspit loop log

- 2026-12-10 (Windows session): fallback for fish animals with no picture switched to the item icon (FishKinds.cs Graphic_FishAnimal); VCEF_RawLobster taken out of the hand-drawn set; 46 reference item pictures copied to items/. Nothing redrawn yet.
- 2026-12-10 (Windows session): all 46 drawn by hand in Source/AudioGen/cloud/RedrawArt.py (one function per creature, each checked beside its item picture), written to Textures/OpenSeas/FishAnimal/<def>_east/_south/_north.png; wired through FishKinds.Redrawn (VCEF_RawLobster included) and 46 measured FishFillData entries (the old RawLobster entry replaced). OpenSeas.dll built and installed. Phase 1 is done.

## Cloud session rounds (phase 2)

## 2026-12-11, round 1: setup, and phase 2 started (the strand)
- Phase 1 is blocked: Design/fish-redraw/TODO.md, the item reference pictures (items/<defName>.png) and
  Source/FishFillData.cs are not in the repository (not on any branch). Every fish with a FishKinds entry (693) already
  has hand-drawn shipped pictures; the 46 on the user's list are other mods' fish whose item art is only on the user's
  machine. Phase 1 resumes when those files are pushed.
- Phase 2, the cesspit's surface: the strand. At dawn the crystal water leaves layer 1's plant (sometimes a dead day
  fish, now and then a deeper layer's plant) on the beach, naming the biome below. Compiled clean.
- Files: Source/PitStrand.cs (new), Source/PitBottles.cs (hook; Shore public), Design/Cesspit.md (round 1115).

## 2026-12-11, round 2: the shallows at night (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- Checked every OpenSeas texPath/iconPath in the shipped defs: none missing.
- The cesspit's surface at night: a few of layer 1's night life (this season's biome, no hunters, no rare visitors)
  rise into the crystal water after dark and sink at dawn; a message for the first each night. Compiled clean.
- Files: Source/CesspitFish.cs (For on the surface by night, Risers, IsRiser; CesspitLife.Rise, osRose, SlipAway on
  the surface), Design/Cesspit.md (round 1116).

## 2026-12-11, round 3: the cesspit gives back its dead (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- Colonists' bodies left on a layer when it goes used to vanish with it; now they float up to the surface beach 3 to 8
  hours later, with a letter (an idea from the Cesspit.md list, struck). Compiled clean.
- Files: Source/PitStrand.cs (Sink, GiveBack), Source/PitBottles.cs (fallen, fallenAt, hook), Source/PitLost.cs (Left
  calls Sink), Design/Cesspit.md (round 1117).

## 2026-12-11, round 4: the bends (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- Coming up from layer 3 or deeper without lingering gives OS_PitBends (three stages, wears off within a day), worse
  the deeper and the more quick climbs in a row. Compiled clean; Cesspit.xml parses.
- Files: Source/PitBends.cs (new), Source/CesspitDive.cs (OnLayer; Ascent on both ways up),
  Source/staged/files/Defs/Cesspit.xml (OS_PitBends), Design/Cesspit.md (round 1118; idea struck).

## 2026-12-11, round 5: the decompression chamber (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- A bed on the cesspit's beach that clears the bends fast; the bends made tendable so divers lie down. Art drawn and
  looked at in all three views. Compiled clean; Cesspit.xml parses. Untested in game: the def inherits vanilla's
  BedWithQualityBase.
- Files: Source/PitBends.cs (Building_PitChamber), Source/staged/files/Defs/Cesspit.xml (chamber; bends tendable),
  Source/AudioGen/cloud/CesspitArt.py (decompressionchamber), Textures/OpenSeas/Cesspit/PitDecompressionChamber_*.png,
  Design/Cesspit.md (round 1119).

## 2026-12-11, round 6: ways for the crystal shallows (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- The surface's five fish get ways (glass minnow Shy|Alarm, prism perch Spines|Dazzle, sunsucker Ink as "sand!",
  crystal ribbon Shy, bubble carp Alarm). Compiled clean.
- Files: Source/PitWays.cs, Design/Cesspit.md (round 1120; idea struck).

## 2026-12-11, round 7: the sunsucker's warm belly (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- A diver carrying a sunsucker (hand or pack) stands cesspit water 4° colder; shown on their status line. Compiled clean.
- Files: Source/CesspitBody.cs (CarriesSunsucker, WetMin, Status), Design/Cesspit.md (round 1121; idea struck).

## 2026-12-11, round 8: bell kelp floats (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- Ten or more bell kelp carried: a tenth less air used on the layers; shown on the status line. Compiled clean.
- Files: Source/CesspitBody.cs (Buoyed, CountOf; air drain, AirLeft, Status), Design/Cesspit.md (round 1122; idea struck).

## 2026-12-11, round 9: the plants that bite back (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- Smoke fern scalds divers standing in it (unless their gear cools); snow anemone numbs a bare hand that harvests it
  (new hediff OS_PitNumbHand). Compiled clean; Cesspit.xml parses. (Checked first: deep lantern already glows.)
- Files: Source/PitThorns.cs (new), Source/PitHunt.cs (hook), Source/CesspitBody.cs (Gear public),
  Source/staged/files/Defs/Cesspit.xml (OS_PitNumbHand), Design/Cesspit.md (round 1123; two ideas struck).

## 2026-12-11, round 10: the thermocline (phase 2)
- Phase 1 still blocked (no TODO.md / items/ / FishFillData.cs on any branch).
- Between layers twelve degrees or more apart, a thermocline message and "cold!"/"warm!" over each diver. Compiled clean.
- Files: Source/CesspitDive.cs (Thermocline, called from going down and coming up), Design/Cesspit.md (round 1124; idea struck).

## 2026-12-11, note: phase 1 merged
- The 46 fish (another session, entries above) merged in from cooking-update. Phase 2 (the cesspit) goes on. The cloud
  rounds above ran before the merge; round 1's "phase 1 is blocked" was true only on the branches pushed then.

## 2026-12-11, round 11: the bellfish chorus (phase 2)
- Divers near bellfish get a mood thought that grows with how many are ringing (+1, +3, +6), and "ting"s rise off
  them. Compiled clean; Cesspit.xml parses.
- Files: Source/PitChorus.cs (new), Source/PitHunt.cs (hook), Source/staged/files/Defs/Cesspit.xml
  (OS_PitThought_Bellchorus), Design/Cesspit.md (round 1125; idea struck).

## 2026-12-11, round 12: the crownfish looks (phase 2)
- Once in a diver's life a crownfish looks at them: usually an inspiration, sometimes a -4 fright for two days.
  Compiled clean; Cesspit.xml parses.
- Files: Source/PitCrown.cs (new), Source/PitHunt.cs (hook), Source/PitLog.cs (crowned), Source/staged/files/Defs/
  Cesspit.xml (OS_PitThought_CrownStare), Design/Cesspit.md (round 1126; idea struck).

## 2026-12-11, round 13: the choristers' hum (phase 2)
- Near choristers, a thought that turns from eerie (-3) to nothing to soothing (+4) the longer the diver has been on
  the layer. Compiled clean; Cesspit.xml parses.
- Files: Source/PitChorus.cs (HumTick, Set), Source/PitHunt.cs (hook), Source/staged/files/Defs/Cesspit.xml
  (OS_PitThought_ChoristerHum), Design/Cesspit.md (round 1127; idea struck).

## 2026-12-11, round 14: the twinfish pair (phase 2)
- A twinfish's death sends its twin bolting; taking the twin within the hour leaves one more twinfish. Compiled clean.
- Files: Source/PitWays.cs (Twin, from OnDeath), Design/Cesspit.md (round 1128; idea struck).

## 2026-12-11, round 15: the sleepy grouper wakes (phase 2)
- Hurt once, the grouper swallows a nearby weed sprite (heals a little) and goes manhunter until it calms. Compiled clean.
- Files: Source/PitWays.cs (Grouper, from OnDamage), Design/Cesspit.md (round 1129; idea struck).

## 2026-12-11, round 16: following the drifter (phase 2)
- Going down the hole with drifters left alive brings one more than were left (at most three) up out of the next hole
  below. Compiled clean.
- Files: Source/CesspitFish.cs (Count, Followed), Source/CesspitDive.cs (Deeper), Design/Cesspit.md (round 1130; idea struck).

## 2026-12-11, round 17: the depth record (phase 2)
- A new deepest layer: +4 thought for the party, a message naming them, and the record shown on the cesspit's world
  object. Compiled clean; Cesspit.xml parses.
- Files: Source/CesspitDive.cs (deepestBy, Record), Source/Cesspit.cs (inspect string), Source/staged/files/Defs/
  Cesspit.xml (OS_PitThought_DeepestYet), Design/Cesspit.md (round 1131; idea struck).

## 2026-12-11, round 18: out of season (phase 2)
- One layer in twenty (1 to 8) is made as another season's place, with a message. Compiled clean.
- Files: Source/CesspitDive.cs (Make, OutOfSeason), Design/Cesspit.md (round 1132; idea struck).

## 2026-12-11, round 19: the lamp-jaw's lure (phase 2)
- A diver who comes close to a lamp-jaw is bitten and stunned first, once per jaw and diver; its dishes glow yellow.
  Compiled clean.
- Files: Source/PitLure.cs (new), Source/PitHunt.cs (hook), Source/PitGlow.cs (LampJaw light), Design/Cesspit.md
  (round 1133; idea struck).

## 2026-12-11, round 20: the hole breathes (phase 2)
- Every few hours the hole pushes swimmers within six cells three cells back, and sometimes brings up a little of the
  layer below's plant. Compiled clean.
- Files: Source/PitBreath.cs (new), Source/PitHunt.cs (hook), Source/PitStrand.cs (Harvest public), Design/Cesspit.md
  (round 1134; idea struck).

## 2026-12-11, round 21: the field of bells rings (phase 2)
- Clapper birds ring their bell when a diver comes near by day; bell ringers toll a great bell at night, heard over the
  layer. Two new sounds (3 claps, 2 tolls). Compiled clean; Cesspit.xml parses.
- Files: Source/PitBells.cs (new), Source/PitHunt.cs (hook), Source/AudioGen/cloud/PitBellAudio.py (new),
  Sounds/OpenSeas/Cesspit/BellClap1-3.wav, BellToll1-2.wav, Source/staged/files/Defs/Cesspit.xml (2 SoundDefs),
  Design/Cesspit.md (round 1135; two ideas struck).

## 2026-12-11, round 22: the mourning whale sings (phase 2)
- The mourning whale sings over the whale fall now and then; divers within 25 cells get "heard the mourning whale"
  (+3). Two new song clips. Also fixed PitBells.cs's header comment (a clapper rings at most once an hour, not a
  minute). Compiled clean; Cesspit.xml parses.
- Files: Source/PitWhaleSong.cs (new), Source/PitHunt.cs (hook), Source/PitBells.cs (comment),
  Source/AudioGen/cloud/PitWhaleAudio.py (new), Sounds/OpenSeas/Cesspit/WhaleSong1-2.wav,
  Source/staged/files/Defs/Cesspit.xml (OS_Pit_WhaleSong, OS_PitThought_WhaleSong), Design/Cesspit.md (round 1136).

## 2026-12-11, round 23: the garibaldi's patch (phase 2)
- The garibaldi keeps a patch: chases small non-hunting fish off it, thumps divers standing on it, goes back to it
  when it wanders. Compiled clean.
- Files: Source/PitGaribaldi.cs (new), Source/PitHunt.cs (hook), Design/Cesspit.md (round 1137; idea struck).

## 2026-12-11, round 24: fishing the crystal water (phase 2)
- The game's own fishing on the cesspit's surface map now lands the cesspit's fish of that hour (half the count),
  not ordinary sea fish. Compiled clean.
- Files: Source/PitShoreFishing.cs (new), Source/FisherEye.cs (call in Catches_Post, header note), Design/Cesspit.md
  (round 1138; idea struck).

## 2026-12-11, round 25: the pulse fleas leap on the beat (phase 2)
- On the beating heart every pulse flea leaps together on each heartbeat (in step with the drawn pulse) and sits
  still between beats. Compiled clean.
- Files: Source/PitPulse.cs (new), Source/PitHunt.cs (beat hook in MapComponentTick), Design/Cesspit.md (round 1139;
  idea struck).

## 2026-12-11, round 26: the light-eaters darken the garden (phase 2)
- At night light-eaters drink glass flowers dark as they pass; all relight at dawn. Compiled clean; Cesspit.xml
  parses.
- Files: Source/PitLightEater.cs (new; CompGlower_GlassFlower), Source/PitHunt.cs (hook),
  Source/staged/files/Defs/Cesspit.xml (glass flower's glower compClass), Design/Cesspit.md (round 1140; idea struck).

## 2026-12-11, round 27: hunters come in from the dark (phase 2)
- At night, hunters restocked on a layer arrive near its edge, out of sight, instead of in place. Compiled clean.
- Files: Source/CesspitFish.cs (Restock, Edge), Design/Cesspit.md (round 1141; idea struck).

## 2026-12-11, round 28: pairs and packs avenge (phase 2)
- Ironclaw sea scorpions join the pack hunters (as pairs); a pack hunter killed by a diver sets the rest of its pack on
  the divers. Struck the aurora orca pack idea (done back in round 553). Compiled clean.
- Files: Source/PitHunt.cs (Packs, message, Avenge), Source/FishSwim.cs (FishPawn.Kill hook), Design/Cesspit.md
  (round 1142; two ideas struck).

## 2026-12-11, round 29: tar pools hold on (phase 2)
- Standing in tar on a layer now gives "stuck in tar" (moving halved, wears off ~20 s after leaving), to divers and
  creatures alike. Compiled clean; Cesspit.xml parses.
- Files: Source/PitTarPools.cs (new), Source/PitHunt.cs (hook), Source/staged/files/Defs/Cesspit.xml (OS_PitTarStuck),
  Design/Cesspit.md (round 1143; idea struck).

## 2026-12-11, round 30: the black maw closes (phase 2)
- Once a visit, the black maw shakes and three rows of new teeth rise far from the hole. Compiled clean.
- Files: Source/PitMaw.cs (new), Source/PitHunt.cs (hook), Design/Cesspit.md (round 1144; idea struck).

## 2026-12-11, round 31: the leviathan's road shakes (phase 2)
- Tremors on the leviathan's road: screen shake, message, divers stagger, loose items slide a cell. Compiled clean.
- Files: Source/PitRoad.cs (new), Source/PitHunt.cs (hook), Design/Cesspit.md (round 1145; idea struck).

## 2026-12-11, round 32: the pilotfish's omen (phase 2)
- Pilotfish seen by day on the leviathan's road foretell the leviathan; that night it comes in from the edge if not
  already there, and the road shakes. Compiled clean.
- Files: Source/PitRoad.cs (Omen, Comes, Shake split out), Design/Cesspit.md (round 1146; idea struck).

## 2026-12-11, round 33: the carving and the clear one (phase 2)
- Gargoyle ray hides as a still carving by day until a diver is within 3 cells; the glass octopus stays unseen until a
  diver is within 2.5 cells. Compiled clean.
- Files: Source/PitAmbush.cs (Ambushers, Startle, Still, day-only hiding, messages), Design/Cesspit.md (round 1147;
  two ideas struck).

## 2026-12-11, round 34: the kraken's arms (phase 2)
- With a kraken on the layer, the garden's great tentacles stir and can grab a diver passing beside one (small crush,
  3 s hold). Compiled clean.
- Files: Source/PitKrakenArms.cs (new), Source/PitHunt.cs (hook), Design/Cesspit.md (round 1148; idea struck).

## 2026-12-11, round 35: the dust bear waits it out (phase 2)
- A dust bear killed for the first time on a layer comes back to life an hour later unless butchered. Compiled clean.
- Files: Source/PitTun.cs (new), Source/FishSwim.cs (Kill hook), Source/PitHunt.cs (hook), Design/Cesspit.md
  (round 1149; idea struck).

## 2026-12-11, round 36: the deep angler's lure (phase 2)
- At night the deep angler's lure draws divers in sight toward it a cell at a time; close up it strikes like the
  lamp-jaw. Compiled clean.
- Files: Source/PitLure.cs (Angler, Draw, Strike message), Design/Cesspit.md (round 1150; idea struck).

## 2026-12-11, round 37: the otter's pearl (phase 2)
- Sea otters butchered give a sea pearl one time in three; once a visit a curious otter may leave a diver a pearl.
  Compiled clean.
- Files: Source/PitOtter.cs (new), Source/PitKeepsakes.cs (otter case), Source/PitHunt.cs (hook), Design/Cesspit.md
  (round 1151; idea struck).

## 2026-12-11, round 38: the dawn battle (phase 2)
- At dawn in the kraken's garden the sperm whale and the kraken fight if both are on the layer; fighters no longer
  slip away at the changeover. Compiled clean.
- Files: Source/PitHunt.cs (DawnBattle), Source/CesspitFish.cs (SlipAway skips fighters), Design/Cesspit.md
  (round 1152; idea struck).

## 2026-12-11, round 39: a hurt diver draws hunters (phase 2)
- PitLife's blood in the water now counts bleeding divers as well as bleeding creatures. Compiled clean.
- Files: Source/PitLife.cs (Blood), Design/Cesspit.md (round 1153; idea struck as done).

## 2026-12-11, round 40: the bubble carp's bubble (phase 2)
- The first ranged shot at each bubble carp is absorbed by its bubble. Compiled clean.
- Files: Source/PitBubble.cs (new), Source/FishSwim.cs (PreApplyDamage hook), Source/PitWays.cs (comment),
  Design/Cesspit.md (round 1154; idea struck).

## 2026-12-11, round 41: lights that swim (phase 2)
- At night on a layer, glowing creatures carry a moving light of their own colour (up to 24, nearest the divers).
  Lantern jelly and lamplighter octopus added to PitGlow's lights. Compiled clean; Cesspit.xml parses.
- Files: Source/PitLiveLight.cs (new), Source/PitGlow.cs (LightOf, two colours), Source/PitHunt.cs (hook),
  Source/staged/files/Defs/Cesspit.xml (OS_PitCreatureLight), Design/Cesspit.md (round 1155; idea struck).

## 2026-12-11, round 42: the shoal boils (phase 2)
- On the surface at dawn/dusk (one day in two) a glass minnow shoal boils near the beach for an hour; fishing gives a
  full catch meanwhile. Compiled clean.
- Files: Source/PitBoil.cs (new), Source/PitHunt.cs (hook), Source/PitShoreFishing.cs (full catch while boiling),
  Design/Cesspit.md (round 1156).

## 2026-12-11, round 43: rainbows in the shallows (phase 2)
- At midday in fair weather, prism perch on the surface flash rainbows near colonists (+2 mood, once a day).
  Compiled clean; Cesspit.xml parses.
- Files: Source/PitPrism.cs (new), Source/PitHunt.cs (hook), Source/staged/files/Defs/Cesspit.xml
  (OS_PitThought_ShallowsRainbow), Design/Cesspit.md (round 1157).

## 2026-12-11, round 44: the sunsucker's sun (phase 2)
- Sunsuckers lie still by day on the surface and glow gold 19-22 h; PitLiveLight now also runs on the surface (lights
  kept per map, so the surface and a layer no longer reset each other). Compiled clean.
- Files: Source/PitLiveLight.cs (surface, Bask, per-map lights), Source/PitGlow.cs (sunsucker colour),
  Source/PitHunt.cs (comment), Design/Cesspit.md (round 1158).

## 2026-12-11, round 45: the brine pools pickle (phase 2)
- Things on brine do not rot; on the brine lake small stray creatures sicken and die in the brine. Compiled clean.
- Files: Source/PitBrine.cs (new), Source/PitHunt.cs (hook), Design/Cesspit.md (round 1159; idea struck).

## 2026-12-11, round 46: the brinicles freeze (phase 2)
- Brinicles freeze divers a moment (chill) and small creatures for 20 s; the field creaks. Compiled clean.
- Files: Source/PitBrinicle.cs (new), Source/PitHunt.cs (hook), Design/Cesspit.md (round 1160).

## 2026-12-11, round 47: the sulphur springs smell (phase 2)
- Divers on the sulphur springs get a -2 smell thought; chimneys belch clouds that give nearby divers a little toxic
  buildup. Compiled clean; Cesspit.xml parses.
- Files: Source/PitSulphur.cs (new), Source/PitHunt.cs (hook), Source/staged/files/Defs/Cesspit.xml
  (OS_PitThought_SulphurSmell), Design/Cesspit.md (round 1161).

## 2026-12-11, round 48: the hollow moon's quiet (phase 2)
- Moon dust floats up at a step and hangs: divers walking on OS_PitMoondust raise slow pale puffs
- On the Hollow biome every awake diver has "the quiet of the hollow moon" (+2), renewed while they stay
- Files: Source/PitHollow.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224414), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_HollowQuiet), Design/Cesspit.md

## 2026-12-11, round 49: the mirror floor's reflections (phase 2)
- On the Mirror biome a diver on the mirror floor may see their reflection a moment late (once a visit each; "*late*", message, "my reflection was late" -1)
- The pale sole shows it has no reflection: first diver within 2 cells of one on the mirror floor gets "*no reflection*" and a message, once a visit
- Files: Source/PitMirror.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224415), Source/staged/files/Defs/Cesspit.xml (OS_PitThought_LateReflection), Design/Cesspit.md

## 2026-12-11, round 50: loose fossils in the fossil bed (phase 2)
- On the Fossil biome a diver beside an OS_PitFeature_Fossil slab may prise out a loose fossil (OS_PitFossil, ammonite in stone), "*chip*" and a message; one per slab, three per visit
- New art Textures/OpenSeas/Cesspit/PitFossil.png (pitfossil() in CesspitArt.py), checked by eye
- Files: Source/PitFossils.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224416), Source/staged/files/Defs/Cesspit.xml (OS_PitFossil), Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitFossil.png, Design/Cesspit.md

## 2026-12-11, round 51: reading the drowned books (phase 2)
- On the Library biome a diver with Intellectual 8+ who stays by one bookshelf six looks reads it: Intellectual XP, and once a visit the next PitHistory piece (otherwise a message); each shelf once
- Files: Source/PitLibrary.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224417), Source/PitHistory.cs (comment), Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 52: the ship graveyard's holds (phase 2)
- On the Graveyard biome a diver beside OS_PitFeature_Wreck timbers may find salvage (silver, steel, components, medicine, rarely gold) with a message; once per timber, four per visit; timbers groan now and then
- Files: Source/PitGraveyard.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224418), Design/Cesspit.md

## 2026-12-11, round 53: opening the giant clams (phase 2)
- OS_PitFeature_Clam gets CompPitClam: an "Open the clam" gizmo sends the nearest colonist who can reach it (job OS_PitOpenClam, 300 ticks); 30% a sea pearl (15% of those two), 1 in 12 it snaps (4 blunt), else empty; once per clam
- Files: Source/PitClams.cs (new), Source/staged/files/Defs/Cesspit.xml (clam comp, JobDef OS_PitOpenClam), Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 54: waking in the amber (phase 2)
- On the Amber biome, once a visit, an OS_PitFeature_AmberStone within 2 cells of a diver may crack (1 in 30 a look) and an amber ammonite, orthocone or anomalocaris swims out beside it; message, amber dust, thought OS_PitThought_AmberWake (+3)
- Files: Source/PitAmberWake.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224420), Source/staged/files/Defs/Cesspit.xml (thought), Design/Cesspit.md

## 2026-12-11, round 55: the lamplighter's round (phase 2)
- On the City biome at night a lamplighter octopus beside a built wall may light a window (OS_PitCityLamp, warm glower, 4 cells apart, max 14); first of a visit messages; all go dark at dawn
- Files: Source/PitLamplighter.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224421), Source/staged/files/Defs/Cesspit.xml (OS_PitCityLamp), Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 56: company in the pressing dark (phase 2)
- On the Dark biome an awake diver with no colonist within 6 cells is "alone in the pressing dark" (-3); with one within 3, "a hand on my shoulder in the dark" (+1); renewed, 0.1 days
- Files: Source/PitDarkCompany.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224422), Source/staged/files/Defs/Cesspit.xml (two thoughts), Design/Cesspit.md

## 2026-12-11, round 57: the glass forest's spires are glass (phase 2)
- Glass forest spires now OS_PitGlassSpire (RockBase, tinted pale cyan, resource rock, scatter 0) instead of Marble; mined they give OS_PitGlass (12 each), a new resource with new art
- Not testable here: relies on Core's abstract RockBase; if it were missing the genstep falls back to Limestone (CesspitDive R()) but a def error would show
- Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (pitglass), Textures/OpenSeas/Cesspit/PitGlass.png, Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 58: the glass-faced pit helmet (phase 2)
- New apparel OS_PitGlassHelmet (copy of OS_PitHelmet): pit-glass faceplate, PitGear pressure 1.5, cost Steel 40 + OS_PitGlass 20 + 1 component, machining table; new icon Gear/OS_PitGlassHelmet.png, checked by eye
- Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (pitglasshelmet), Textures/OpenSeas/Cesspit/Gear/OS_PitGlassHelmet.png, Design/Cesspit.md

## 2026-12-11, round 59: the vents breathe (phase 2)
- On the Vents biome: heat glows on OS_PitVentCrust near divers; ~hourly breath scalds divers on crust (Burn 3, unless PitGear cool); 1 in 40 a look a diver on crust scrapes 2-5 gold, max 3 a visit
- Files: Source/PitVents.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224423), Design/Cesspit.md

## 2026-12-11, round 60: the weed sprites go up (phase 2)
- On the Garden biome at dusk (ChangingNow and NightNow) every wild weed sprite goes (Goto, jog) to the open cell beside the hole nearest it and vanishes there with an air puff; green flickers on the way; message once a visit
- Files: Source/PitSpriteRise.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224424), Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 61: sea fire in the shallows (phase 2, surface)
- On the cesspit surface, two nights in three, colonists moving through crystal water throw a blue glow at their feet; first time a night each gets OS_PitThought_SeaFire (+2); message once a night
- Also struck the stale "throwing a wish" idea in Design/Cesspit.md (already done in round 619)
- Files: Source/PitSeaFire.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224425), Source/staged/files/Defs/Cesspit.xml (thought), Design/Cesspit.md

## 2026-12-11, round 62: the backlog checked against the code (phase 2, polish)
- Checked every OpenSeas texPath / worn / icon path in the shipped defs: none missing (16 apparent misses are in Source/staged/files/Textures, placed on install)
- Checked the open idea lines in Design/Cesspit.md against the source and struck six that were done or no longer fit (catch log, bestiary page, air pockets, deep lantern light, inkwing ink, bubble carp breath), each with a note
- Files: Design/Cesspit.md

## 2026-12-11, round 63: silt clouds (phase 2)
- On any layer, a pawn on OS_PitSilt / OS_PitDarkSilt in melee, fleeing, or hurt in the last 250 ticks adds BlindSmoke (60) at its cell; max 12 a look; "*silt*" mote
- Files: Source/PitSiltCloud.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224426), Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 64: meeting the rare visitors, layer 1 (phase 2)
- Found 12 rare visitors with no behaviour anywhere in the code; new table-driven PitRareMeet: first diver within reach once a visit gets a mote, message and own thought. Done: bloomback dugong (flower, +4), golden manta (loop, +5), snowball sunfish/manul (hiss, +2). Nine left for later rounds
- Struck the "left behind washes up" idea (PitLost.Left already does it)
- Files: Source/PitRareMeet.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224427), Source/staged/files/Defs/Cesspit.xml (3 thoughts), Design/Cesspit.md

## 2026-12-11, round 65: meeting the rare visitors, the other nine (phase 2)
- PitRareMeet table gets the remaining nine idle rare visitors (phantom jelly, brimstone hellbender, pickled plesiosaur/great auk, sponge hermit, paper argonaut, prism cuttle/kingfisher, hallucigenia, moon hare, titanichthys), each with mote, message and own thought (+2 to +4)
- Files: Source/PitRareMeet.cs, Source/staged/files/Defs/Cesspit.xml (9 thoughts), Design/Cesspit.md

## 2026-12-11, round 66: the last idle creatures (phase 2)
- Swept every roster creature against the code again: 5 more idle rare visitors added to PitRareMeet (glass stag, hummingfish, kettle octopus, thunderbird, brinicle rotifer; 5 thoughts) and 2 day creatures given PitWays (saltfin Alarm, sea angel Dazzle)
- Files: Source/PitRareMeet.cs, Source/PitWays.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md

## 2026-12-11, round 67: dusk and dawn below (phase 2)
- First dusk and first dawn changeover with a party on a layer each send a letter once a game (PitLog.duskTold/dawnTold, saved); checked all 656 roster creatures have icon + three animal views
- Files: Source/PitDuskDawn.cs (new), Source/PitLog.cs (two saved bools), Source/PitHunt.cs (hook, ErrorOnce 81224428), Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 68: taken into the tar (phase 2)
- Tar crocodile drags an adjacent downed colonist into the nearest OS_PitTar cell (once per croc); a downed colonist in tar gains OS_PitTarSinking (+0.025 a look, lethal at 1), removed when no longer downed in tar
- Files: Source/PitTarCroc.cs (new), Source/PitHunt.cs (hook, ErrorOnce 81224429), Source/staged/files/Defs/Cesspit.xml (hediff), Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 69: the wrecks' logbooks (phase 2)
- PitGraveyard salvage: 1 in 6 finds (while any left) is a logbook letter, 7 boats in order, saved in PitLog.wreckLogs
- Files: Source/PitGraveyard.cs, Source/PitLog.cs, Design/Cesspit.md (round entry, idea struck)

## 2026-12-11, round 70: the sunken shrine (phase 2)
- New landmark kind "shrine": statue on ruin tiles, four columns, an offering; standing by it gives OS_PitThought_Shrine (+4), once a visit each
- Files: Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml (thought), Design/Cesspit.md (round entry, idea partly struck)

## 2026-12-11, round 71: the shell midden (phase 2)
- New landmark kind "midden": shell heaps (new feature OS_PitFeature_ShellHeap with art), shut clams to open, tide shells, sometimes a pearl
- Files: Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (shellheap), Textures/OpenSeas/Cesspit/Features/ShellHeap/ShellHeapA-C.png, Design/Cesspit.md

## 2026-12-11, round 72: the keeper's fang (phase 2)
- A lair keeper's death drops OS_PitKeeperFang (new trophy item with art) by its corpse; keeper ids saved in PitLandmarks
- Struck 3 stale ideas in Design/Cesspit.md
- Files: Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (keeperfang), Textures/OpenSeas/Cesspit/PitKeeperFang.png, Design/Cesspit.md

## 2026-12-11, round 73: iron scales and a megalodon's teeth (phase 2)
- PitKeepsakes: scaly-foot snail gives 10 steel; megalodon gives 1-2 OS_PitMegalodonTooth (new item with art)
- Struck 4 ideas in Design/Cesspit.md (2 done, 2 stale)
- Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (megtooth), Textures/OpenSeas/Cesspit/PitMegalodonTooth.png, Design/Cesspit.md

## 2026-12-11, round 74: the shelled ones' shells (phase 2)
- PitKeepsakes: pearl nautilus, amber ammonite and orthocone give their shells when butchered (3 new items with art)
- Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (_coil, nautilusshell, ammoniteshell, orthoconeshell), Textures/OpenSeas/Cesspit/Pit{Nautilus,Ammonite,Orthocone}Shell.png, Design/Cesspit.md

## 2026-12-11, round 75: diver's flares (phase 2)
- New item OS_PitFlare (recipe at the machining table, 3 per bill) and "Light a flare" button for a diver carrying one on a layer: red light for an hour, small hunters startled off and kept off
- Files: Source/PitFlares.cs (new), Source/PitHunt.cs, Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (pitflare), Textures/OpenSeas/Cesspit/PitFlare.png, Design/Cesspit.md

## 2026-12-11, round 76: carved where it lies (phase 2)
- PitCarve: "Cut meat from it" button on big pit creature corpses on a layer; 4 cuts of a quarter each, the last is the full butcher and removes the carcass; new JobDef OS_PitCarve, thought OS_PitThought_Carved
- Files: Source/PitCarve.cs (new), Source/Cesspit.cs (patch call), Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md

## 2026-12-11, round 77: the lava newt's hide (phase 2)
- Lava newt butchered gives OS_PitNewtHide (new item with art); carried, it blocks Chill bites and eases hypothermia on pit maps
- Files: Source/PitNewtHide.cs (new), Source/PitHunt.cs, Source/PitWays.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (newthide), Textures/OpenSeas/Cesspit/PitNewtHide.png, Design/Cesspit.md

## 2026-12-11, round 78: the prowler's teeth (phase 2)
- Reef prowler butchered gives OS_PitProwlerTooth; 5 make OS_PitToothNecklace (neck apparel); worn on the Reef biome, smaller hunters do not turn on the wearer
- Files: Source/PitToothNecklace.cs (new), Source/PitHunt.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (_sharktooth, prowlertooth, toothnecklace), Textures/OpenSeas/Cesspit/PitProwlerTooth.png, PitToothNecklace.png, Design/Cesspit.md

## 2026-12-11, round 79: the diver's lamp (phase 2)
- New item OS_PitDiverLamp (machining recipe): carried, a light follows the diver at night on a layer; hunters see a lit diver 1.4x as far; lit/dark toggle button
- Files: Source/PitDiverLamp.cs (new), Source/PitHunt.cs, Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (diverlamp), Textures/OpenSeas/Cesspit/PitDiverLamp.png, Design/Cesspit.md

## 2026-12-11, round 80: the bait line (phase 2)
- New item OS_PitBaitLine (butcher recipe) and "Throw a bait line" button: hunters within 18 go to the bait and leave divers alone until it is eaten
- Files: Source/PitBait.cs (new), Source/PitHunt.cs, Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py (baitline), Textures/OpenSeas/Cesspit/PitBaitLine.png, Design/Cesspit.md

## 2026-12-11, round 81: the bait line redrawn (phase 2)
- PitBaitLine.png redrawn: meat no longer clipped, a clear J-hook with barb, coil and lead weight
- Files: Source/AudioGen/cloud/CesspitArt.py (baitline), Textures/OpenSeas/Cesspit/PitBaitLine.png, Design/Cesspit.md

## 2026-12-11, round 82: the road rumbles (phase 2)
- New sound OS_Pit_Rumble (2 generated clips) played when the leviathan's road shakes
- Files: Source/PitRoad.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitRumbleAudio.py (new), Sounds/OpenSeas/Cesspit/Rumble1.wav, Rumble2.wav, Design/Cesspit.md

## 2026-12-11, round 83: the gear heard (phase 2)
- New sounds OS_Pit_FlareHiss (flare struck) and OS_Pit_BaitPlop (bait line thrown), 2 generated clips each
- Files: Source/PitFlares.cs, Source/PitBait.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitGearAudio.py (new), Sounds/OpenSeas/Cesspit/FlareHiss1-2.wav, BaitPlop1-2.wav, Design/Cesspit.md

## 2026-12-11, round 84: the shallows and the clam beds heard (phase 2)
- New sounds OS_Pit_ShoalSplash (surface shoal boil), OS_Pit_ClamCreak and OS_Pit_ClamSnap (opening a giant clam); 6 generated clips
- Files: Source/PitBoil.cs, Source/PitClams.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitWaterAudio.py (new), Sounds/OpenSeas/Cesspit/ShoalSplash1-3.wav, ClamCreak1-2.wav, ClamSnap1.wav, Design/Cesspit.md

## 2026-12-11, round 85: the dive heard (phase 2)
- New sounds OS_Pit_DiveDown (arriving on a layer) and OS_Pit_DiveUp (surfacing), played from CesspitDive.Move; 4 generated clips
- Files: Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitDiveAudio.py (new), Sounds/OpenSeas/Cesspit/DiveDown1-2.wav, DiveUp1-2.wav, Design/Cesspit.md

## 2026-12-11, round 86: a hunter turns, heard (phase 2)
- New sound OS_Pit_HunterTurns (3 generated clips) played where a creature turns on a diver
- Files: Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitHuntAudio.py (new), Sounds/OpenSeas/Cesspit/HunterTurns1-3.wav, Design/Cesspit.md

## 2026-12-11, round 87: wonder, heard (phase 2)
- New sound OS_Pit_Wonder (3 generated clips) for a rare creature met and a landmark found; PitWonder.Play helper
- Files: Source/PitWonder.cs (new), Source/PitRareMeet.cs, Source/PitLandmarks.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitWonderAudio.py (new), Sounds/OpenSeas/Cesspit/Wonder1-3.wav, Design/Cesspit.md

## 2026-12-11, round 88: the deep's own sounds (phase 2)
- New ambient sound OS_Pit_Deep (7 generated clips: creaks, far groans, bubble drifts, shrimp crackle) played quietly on camera now and then while a layer is viewed
- Files: Source/PitDeepSounds.cs (new), Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitDeepAudio.py (new), Sounds/OpenSeas/Cesspit/Deep*.wav, Design/Cesspit.md

## 2026-12-11, round 89: the shallows' own sounds (phase 2)
- New ambient sound OS_Pit_Shallows on the cesspit's surface map (5 generated clips: lapping waves, glassy minnow plinks; plus 2 existing gull cries)
- Files: Source/PitDeepSounds.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitShallowsAudio.py (new), Sounds/OpenSeas/Cesspit/ShallowLap1-3.wav, ShallowPlink1-2.wav, Design/Cesspit.md

## 2026-12-11, round 90: the geyser landmark (phase 2)
- New landmark: a geyser (crust cone on vent crust) that, once found, blows every 2000 ticks; colonists by it ride the plume and can surface at once without the breath wait
- Files: Source/PitLandmarks.cs, Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Features/Geyser/GeyserA-C.png, Design/Cesspit.md

## 2026-12-11, round 91: drawn to the lamp (phase 2)
- At night a lit diver's lamp draws small wild non-hunting creatures in from 12 cells until six hang round the diver; a message the first time on a layer
- Files: Source/PitDiverLamp.cs, Design/Cesspit.md

## 2026-12-11, round 92: someone who never came up (phase 2)
- New landmark (layer 2+): a lost diver's worn helmet, maybe a lamp and flares, a few coins on dark silt; a letter with one of six last notes when found
- Files: Source/PitLandmarks.cs, Design/Cesspit.md

## 2026-12-11, note
- The user asked for every open idea in Design/Cesspit.md built, one a round, except night-only dishes (struck as dropped)

## 2026-12-11, round 93: the tether winch (phase 2)
- New beach building OS_PitTether: divers on layers within its line's reach skip the breath wait and are not drawn by the angler's lure; starts at 2 layers, "Lengthen the line" adds one for steel and cloth on the map, doubling each time, for ever
- Files: Source/PitTether.cs (new), Source/CesspitDive.cs, Source/PitLure.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitTether.png, Design/Cesspit.md

## 2026-12-11, round 94: the rope ladder (phase 2)
- New item OS_PitRopeLadder (crafting spot/tailor: cloth, wood, steel); "Hang the rope ladder" on a diver carrying one clears the breath wait for the whole party on the layer, used up
- Files: Source/PitLadder.cs (new), Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitRopeLadder.png, Design/Cesspit.md

## 2026-12-11, round 95: buddy breathing (phase 2)
- "Share air with ..." on a diver beside a colonist shorter of air (by 0.15+): their breath used is averaged; icon art
- Files: Source/PitBuddy.cs (new), Source/CesspitDive.cs, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBuddy.png, Design/Cesspit.md

## 2026-12-11, round 96: suit wear (phase 2)
- Down the hole to pressure 2+ past a diver's rating: their suit loses a seventh of its hit points; under 40% it is cracked and they use air twice as fast (status line and messages)
- Files: Source/PitSuitWear.cs (new), Source/CesspitBody.cs, Source/CesspitDive.cs, Design/Cesspit.md

## 2026-12-11, round 97: weighted boots (phase 2)
- New apparel OS_PitWeightedBoots (feet; tailor's bench; leather + steel): -0.5 move speed worn, +1.1 on cesspit layers via StatPart_PitBoots on MoveSpeed
- Files: Source/PitBoots.cs (new), Source/Cooking.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitWeightedBoots.png, Design/Cesspit.md

## 2026-12-11, round 98: the heated stone (phase 2)
- New item OS_PitHeatedStone (campfire: stone blocks + wood): carried, +6 degrees warmth on the layers for about two hours, then it goes cold and is gone
- Files: Source/PitHeatedStone.cs (new), Source/CesspitBody.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitHeatedStone.png, Design/Cesspit.md

## 2026-12-11, round 99: the pit diver title (phase 2)
- Colonists who reach layer 5+ get hediff OS_PitDiverTitle ("pit diver", PitGear pressure +0.25 for good) and a letter, once each
- Files: Source/PitDiverTitle.cs (new), Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md

## 2026-12-11, round 100: the depth gauge (phase 2)
- On-screen panel at the top middle while a layer is viewed: layer and place, pressure, water temperature, day/night, tether reach, and each colonist's air and surfacing state; click to fold
- Files: Source/PitGauge.cs (new), Design/Cesspit.md

## 2026-12-11, round 101: darker past the unbottom (phase 2)
- Past layer 8 each layer's light is a little dimmer (0.22 down to 0.1) and more indigo; the depth gauge says how far below the unbottom (and no longer repeats the place's name)
- Files: Source/PitLight.cs, Source/PitGauge.cs, Design/Cesspit.md

## 2026-12-11, round 102: the whirlpool turns (phase 2)
- The cesspit's world-map icon rotates slowly with the game clock (CesspitSite.ExpandingIconRotation override)
- Files: Source/Cesspit.cs, Design/Cesspit.md

## 2026-12-11, round 103: the pit log's chapters (phase 2)
- When every day and night creature of a place is in the pit log, a letter closes its chapter (lists them; 100 silver from the collector), once a place, saved
- Files: Source/PitLog.cs, Design/Cesspit.md

## 2026-12-11, round 104: night creatures sulk by day (phase 2)
- Colony-owned night-only cesspit creatures get hediff OS_PitSulking by day (move x0.7, market value x1.3), removed at night; a message the first time
- Files: Source/PitSulk.cs (new), Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md

## 2026-12-11, round 105: the krakenling grows (phase 2)
- A colony-kept krakenling: warning letter after a year; after two it becomes a wild manhunting kraken of its grade (threat letter); saved
- Files: Source/PitKrakenling.cs (new), Design/Cesspit.md

## 2026-12-11, round 106: dive meals (phase 2)
- Antifreeze stew (frost hake/lumenfish) and vent broth (ember goby), cooked at a stove: +10 warmth / +10 cooling on the layers for 20000 ticks (hediffs with PitGear); bowl art
- Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitAntifreezeStew.png, PitVentBroth.png, Design/Cesspit.md

## 2026-12-11, round 107: the pit bar's sign (phase 2)
- Pit sushi bar's inspect pane names it for the deepest layer reached ("The Twilight Shelf Counter"), repainted with a message on each depth record; ordinary bars show PitBar.Progress while the pit bar is locked
- Files: Source/PitBarSign.cs (new), Source/CesspitDive.cs, Source/Cesspit.cs, Design/Cesspit.md

## 2026-12-11, round 108: the pit bar's first plate (phase 2)
- First plate ever served at a pit sushi bar: a letter and reputation +8 for that bar, once (saved)
- Files: Source/PitBar.cs, Source/BarProgress.cs, Design/Cesspit.md

## 2026-12-11, round 109: the stuffed coelacanth (phase 2)
- New furniture OS_PitStuffedCoelacanth (1 coelacanth, 30 wood, 5 gold; beauty 40, minifiable) with art made from the coelacanth's own picture
- Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitStuffedCoelacanth.png, Design/Cesspit.md

## 2026-12-11, round 110: prism sand and the prism window (phase 2)
- Parrotfish butchering gives 10-20 OS_PitPrismSand; new structure OS_PitPrismWindow (25 sand, 10 steel; impassable, beauty 15, soft glow); art for both
- Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitPrismSand.png, PitPrismWindow.png, Design/Cesspit.md

## 2026-12-11, round 111: the beach planter and sunglass weed (phase 2)
- New beach-only OS_PitBeachPlanter (plant grower, sow tag OS_PitBeach); new plant sunglass weed and its harvest; bell kelp now sowable there; art for all
- Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBeachPlanter.png, Plants/SunglassWeed/*, Harvest/SunglassWeed.png, Design/Cesspit.md

## 2026-12-11, round 112: the crystal-water case (phase 2)
- OS_PitCrystalCase: a beach-only glass case of pit water that takes fish only; fish in it rot at half pace (CompPitCrystalCase), so live fish stay live twice as long.
- Art drawn (crystalcase). Compiled clean; XML parsed.
- Files: Source/PitCrystalCase.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitCrystalCase.png, Design/Cesspit.md

## 2026-12-11, round 113: pit pilgrims (phase 2)
- PitPilgrims GameComponent: every 5-8 days, 1-3 friendly visitors walk in to the pit bar only (diver in a pit helmet, collector, deepest-fish seeker), each tipping once at the pit bar (30% / 50% / 100% if deepest >= 8).
- Hook in Building_SushiBar's bill (SushiBar.cs). Compiled clean. No new art (uses the pit helmet).
- Files: Source/PitPilgrims.cs, Source/SushiBar.cs, Design/Cesspit.md

## 2026-12-11, round 114: the lumenfish tank (phase 2)
- OS_PitLumenTank: beach-only storage for lumenfish only; keeps them live and glows cyan (radius 7) while any are in it (CompGlower_LumenTank).
- Art drawn (lumentank). Compiled clean; XML parsed.
- Files: Source/PitLumenTank.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitLumenTank.png, Design/Cesspit.md

## 2026-12-11, round 115: Bank's word on it (phase 2)
- PitBankWord: Bank comments (a text line over Bank) when a colonist within 20 cells eats an imagined dish, by tier and creature; eater gets OS_PitBankWord (+3, 1 day). Once an hour at most.
- Hooked in PitFeast.Ate. Compiled clean; XML parsed. No art needed.
- Files: Source/PitBankWord.cs, Source/PitFeast.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md

## 2026-12-11, round 116: every cesspit creature can be fished from the crystal water (phase 2, user request)
- PitShoreFishing: a catch on the cesspit's surface becomes any cesspit creature; layer drawn with weight 0.55^depth (shallows ~45%, strata ~0.2%), rare visitors 1/6 weight in their layer; deep catches come singly.
- Compiled clean.
- Files: Source/PitShoreFishing.cs, Design/Cesspit.md

## 2026-12-11, round 117: four more general pit dishes (phase 2)
- OS_PitGeneral_Make_9..12 and their dishes: vent-coal skewers (27 imagined), ink moss dumplings (30), bone-choir consommé (33), mirror-floor bento (36). Flavour-only descriptions.
- Art added to CHECKPOINT_DISHES and drawn. XML parsed, compiled clean.
- Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Dishes/General{Skewers,InkDumplings,Consomme,MirrorBento}.png, Design/Cesspit.md

## 2026-12-11, round 118: tasting the layers (phase 2)
- Eating a general pit dish gives OS_PitLayerTaste, labelled with the layers its creatures came from (+2/+3/+5 by count). Thought_PitLayers keeps the words.
- Hooked in PitFeast.Ate. XML parsed, compiled clean. No art.
- Files: Source/PitLayerTaste.cs, Source/PitFeast.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md

## 2026-12-11, round 119: the pit log on a shelf (phase 2)
- OS_PitLogShelf: beach-only shelf with the pit log; pawns within 5 cells get OS_PitLogRead (+1/+2/+3/+5 by share of creatures seen).
- Art drawn (logshelf). XML parsed, compiled clean.
- Files: Source/PitLogShelf.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitLogShelf.png, Design/Cesspit.md

## 2026-12-11, round 120: Bank's notebook (phase 2)
- OS_PitBankNotebook: beach-only stand; gizmo "Read Bank's notebook" lists every imagined creature and its dishes, the general dishes opened, and the next.
- Checked Item 13 checkpoints: already in PitImagine.Checkpoints; struck in the ideas list.
- Art drawn (banknotebook). XML parsed, compiled clean.
- Files: Source/PitBankNotebook.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBankNotebook.png, Design/Cesspit.md

## 2026-12-11, round 121: sent up the line (phase 2)
- PitHaulLine: "Send up the line" on divers in tether reach sends the carried (or most valuable pack) stack to the winch on the beach; one trip per 2500 ticks.
- Checked the "more strata" idea: all four already exist; struck. Compiled clean. Uses the winch's art for the icon.
- Files: Source/PitHaulLine.cs, Source/CesspitDive.cs, Design/Cesspit.md

## 2026-12-11, round 122: the vents' current (phase 2)
- PitVentCurrent: on the brine vents a current sometimes runs for 1500 ticks, tugging unbooted divers a cell toward the hole every 500 ticks. Weighted boots resist.
- Layer-events idea struck (hum and reflection already existed). Compiled clean.
- Files: Source/PitVentCurrent.cs, Source/PitVents.cs, Design/Cesspit.md

## 2026-12-11, round 123: the pit gear bench (phase 2)
- OS_PitGearBench: beach-only; gizmo refits one worn pit-gear piece of a nearby colonist for 10 pit glass, +0.5 pressure once per piece (PitRefit game component, CesspitBody.Rating).
- Art drawn (gearbench). XML parsed, compiled clean.
- Files: Source/PitRefit.cs, Source/CesspitBody.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitGearBench.png, Design/Cesspit.md

## 2026-12-11, round 124: the lamp and the ambushers (phase 2)
- PitAmbush: a lit diver's lamp widens the ambush feeling to 14 cells and spares the diver the ambush stun.
- Struck four ideas (light fading and diving lamp already in; the two lamp-ambush ideas now done). Compiled clean.
- Files: Source/PitAmbush.cs, Source/PitDiverLamp.cs, Design/Cesspit.md

## 2026-12-11, round 125: glowing ink and the pit menu board (phase 2)
- OS_PitInk from butchered ink squid (3-6) and quillfish (1-2); OS_PitMenuBoard (wood + ink, glows blue-green, beauty 10, lists Bank's dishes).
- Art drawn (pitink). XML parsed, compiled clean.
- Files: Source/PitInk.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitInk.png, PitMenuBoard.png, Design/Cesspit.md

## 2026-12-11, round 126: yeti crab farming (phase 2)
- PitYetiFarm: colony-owned yeti crabs kept warm (heat pusher within 3 cells or >30 C) give 2-4 OS_PitVentPaste (PlantFoodRaw) per warm day; progress saved.
- Art drawn (ventpaste, redrawn once as a lumpy heap). XML parsed, compiled clean.
- Files: Source/PitYetiFarm.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitVentPaste.png, Design/Cesspit.md

## 2026-12-11, round 127: the caught-off-guard stew (phase 2)
- OS_PitAmbushStew (stove meal from any ambusher's meat): +3 "keen-eyed" taste thought and hediff OS_PitKeenEyed for a day, which PitAmbush treats like a lit lamp (feeling at 14, no stun).
- Art drawn (divemeals bowl). XML parsed, compiled clean.
- Files: Source/PitAmbush.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitAmbushStew.png, Design/Cesspit.md

## 2026-12-11, round 128: the sea sparkles (phase 2)
- PitSparkle: firefly squid swarm nights on the drowned garden (message, sparkle motes, +4 "saw the sea sparkle"); earthshine on the hollow moon gives the same thought.
- Hooked from PitHunt. XML parsed, compiled clean. No art (lights already existed).
- Files: Source/PitSparkle.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md

## 2026-12-11, round 129: the float lamp and lanternfish oil (phase 2)
- Man o' war butchering drops OS_PitFloat; stove recipe renders 10 lanternfish into 5 OS_PitLanternOil; OS_PitFloatLamp (float + steel) burns the oil for a blue-purple glow (refuelable).
- Art drawn (floatlamp; float redrawn twice). XML parsed, compiled clean.
- Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitFloat.png, PitLanternOil.png, PitFloatLamp.png, Design/Cesspit.md

## 2026-12-11, round 130: the pearled pearlfish (phase 2)
- PitClams: 1 in 50 opened clams (that do not snap) gives OS_PitPearledPearlfish (650 silver, beauty 20) with a letter.
- Art drawn (pearledfish). XML parsed, compiled clean.
- Files: Source/PitClams.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitPearledPearlfish.png, Design/Cesspit.md

## 2026-12-11, round 131: the trophy shelf (phase 2)
- OS_PitTrophyShelf: beach-only; inspect lists rare visitors taken and takers; nearby pawns get OS_PitTrophiesAdmired (+1/+2/+3/+5 by count).
- Struck glass eels (already worth more than weight) and the trophy half of the Bank-letter idea. Art drawn. XML parsed, compiled clean.
- Files: Source/PitTrophyShelf.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitTrophyShelf.png, Design/Cesspit.md

## 2026-12-11, round 132: the bounty board (phase 2)
- OS_PitBountyBoard: beach-only; shows Bank's current bounty; paid bounties now saved in PitBounty.pinned and listed by "Read the bounty board"; beauty +1 per pinned (max +15) via StatPart_PitBountyBoard.
- Art drawn. XML parsed, compiled clean.
- Files: Source/PitBountyBoard.cs, Source/PitBounty.cs, Source/Cooking.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBountyBoard.png, Design/Cesspit.md

## 2026-12-11, round 133: the kettle octopus's eggs (phase 2)
- Meeting the kettle octopus starts a 5-day clutch, kept by the colony (Source/PitKettleClutch.cs). If the colony kills her first, the eggs go cold. Otherwise they hatch with a letter and a colony thought (OS_PitKettleHatched, +3), and the next brine-vents dive sees the young rise and leaves her empty egg cases (OS_PitKettleEggCases).
- Hooks: PitRareMeet (Met), FishSwim Kill (Killed), PitHunt (Tick). ErrorOnce ids 81224465 to 81224467.
- Art: CesspitArt.py kettleeggs gives Textures/OpenSeas/Cesspit/PitKettleEggCases.png.
- Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, round 134: the bookworm's story (phase 2)
- A butchered bookworm leaves OS_PitBookwormSkin (via PitKeepsakes). Its comp (CompPitBookwormSkin) keeps one of 16 tales, has a "Read the bookworm's skin" gizmo, and shows the tale's title in the inspect line. New file Source/PitBookwormSkin.cs.
- Art: CesspitArt.py bookwormskin gives Textures/OpenSeas/Cesspit/PitBookwormSkin.png.
- Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, round 135: the leviathan's grudge, longer (phase 2)
- New Source/PitGrudge.cs: a GameComponent that keeps `grudgeUntil`. Killing the calf starts it (from PitLog.Killed), and killing the leviathan ends it (from FishSwim Kill).
- While the grudge lasts, dives at depth 8 or deeper hear OS_Pit_LeviathanFar (a new SoundDef reusing the whale song clips, pitched low) and carry OS_PitLeviathanGrudge (-4). It ticks from PitHunt. ErrorOnce ids 81224468 to 81224470.
- Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, round 136: pit-hardened divers as teachers (phase 2)
- PitHardened gained Marks(p) and Teacher(diver). In PitAmbush.Strike, a diver with no marks who has a pit-hardened colonist on the same layer is stunned for half as long, and the teacher's mote says "Like I told you!".
- Files: Source/PitHardened.cs, Source/PitAmbush.cs. Compiles clean. Not tested in the game.

## 2026-12-11, round 137: pit-born (phase 2)
- At 10 pit marks a diver is pit-born. OS_PitMarks gained a stage at 10 (MentalBreakThreshold -0.08). It sends a letter, adds a PitLog.pitBorn name list (saved and shown in the Pit Log), and gives OS_PitBornDive (+6) on layers, from PitHardened.Tick via PitHunt (ErrorOnce 81224471).
- Files: Source/PitHardened.cs, Source/PitLog.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml. Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, round 138: teammates cut each other's lampreys off (phase 2)
- PitLamprey gained Cut(p, by) (shared with tending) and CutButton(p): a colonist adjacent to a diver with OS_PitLamprey gets "Cut the lamprey off <name>". It is added in CesspitDive's colonist buttons (ErrorOnce 81224472).
- Files: Source/PitLamprey.cs, Source/CesspitDive.cs. Compiles clean. Not tested in the game.

## 2026-12-11, round 139: the stone carp as a statue (phase 2)
- New Source/PitStoneCarp.cs. A colonist adjacent to a still stone carp gets a "Lift the stone carp" button (CesspitDive buttons), which gives a minified OS_PitStoneCarpStatue. Left alone on a layer, it may wake back into a carp (from PitHunt). ErrorOnce ids 81224473 to 81224475.
- Art: CesspitArt.py stonecarpstatue gives Textures/OpenSeas/Cesspit/PitStoneCarpStatue.png.
- Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, round 140: the sextons' bone mound (phase 2)
- New Source/PitBoneMound.cs: a GameComponent counting the carcasses the sextons have swept, plus Building_PitBoneMound. From 6 swept, each drowned hall raises a mound at the heap with bone worms (from PitTidy.Tick, which now runs by day too for this). Colonists get a "Sift the bone mound" button that gives silver and sometimes a megalodon tooth. ErrorOnce ids 81224476 to 81224478.
- Art: CesspitArt.py bonemound gives Textures/OpenSeas/Cesspit/PitBoneMound.png.
- Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, round 141: the leatherback escort (phase 2)
- New Source/PitEscort.cs. A colonist button "Swim with the leatherback" gives a FollowClose job. While a colonist is within 5 cells, the turtle gets OS_PitEscorted (Moving x0.5). After 2500 ticks beside it, the diver gets OS_PitSwamWithLeatherback (+5) once a dive. ErrorOnce ids 81224479 and 81224480.
- Files: Source/PitEscort.cs, Source/CesspitDive.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml. Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, round 142: more things that are not what they seem (phase 2)
- PitAmbush: the sponge hermit joins Ambushers and Startle with its own text. On fossil bed maps, Is() is also true for the dunkleosteus. By day, Sleeper() spawns a hidden, still one on half the fossil bed dives, and Woken() makes it ambush a diver within 3 cells (stun rules as in Strike, then Manhunter), with a Feel line.
- Files: Source/PitAmbush.cs. Compiles clean. Not tested in the game.

## 2026-12-11, round 143: the snowball's cold dishes (phase 2)
- PitDishes.MakeOne in PitImagine.cs: the imagined dishes of Fish_Pit_SnowballSunfish drop CompProperties_Rottable (they never spoil) and get a served-cold line. The pumice puffer poisoning was found already done (round 594), so that half of the idea is struck.
- Files: Source/PitImagine.cs. Compiles clean. Not tested in the game.

## 2026-12-11, round 144: the whirlpool's pull, a user request (phase 2)
- CesspitWhirl keeps a sustainer of OS_Pit_WhirlPull at the whirlpool's centre, maintained each tick while the surface map is current (ErrorOnce 81224481). The SoundDef is sustained with distRange 3 to 55, so it gets louder nearer the centre.
- New Source/AudioGen/cloud/PitWhirlAudio.py makes Sounds/OpenSeas/Cesspit/WhirlPull.wav, an 8-second seamless loop.
- Compiles clean and the XML parses. Not tested in the game.

## 2026-12-11, fix (user report): the submarine strike button looked stretched
- Submarine.png is 560x320 and the gizmo squashed it square. New Source/staged/files/Textures/OpenSeas/LiveFish/SubmarineIcon.png pads it to a square. The "Call submarine strike" button and the other sub-hauler button in PitCatch.cs now use it, and the submarine's drawn material still uses Submarine.png. Compiles clean.

## 2026-12-11, fix (user report): the depth gauge sat over the colonist bar
- PitGauge.cs: the panel now draws at the bottom middle, just above the main tab bar, not at the top middle. Compiles clean.

## 2026-12-11, fix (user report): the creatures' lights lagged and jumped
- PitLiveLight.cs: lights were moved to their creature only every 250 ticks. A new map component, PitLightFollow, now runs PitLiveLight.Follow every 5 ticks and moves each light as soon as its creature is in a new cell. Which creatures get a light is still decided every 250 ticks. ErrorOnce 81224482. Compiles clean.

## 2026-12-11, round 145: the diving gear as worn, a user request (phase 2)
- The user asked that no suit or armour, other than Mother Carey's mantle, wear a recoloured vanilla texture. All seven pit apparel defs had one (helmets used AdvancedHelmet, suits used Parka and PowerArmor, liners used ShirtBasic).
- New Source/AudioGen/cloud/PitWornArt.py draws PitSuitGarden, PitSuitDeep, PitSuitAbyss, PitLinerHeated and PitLinerCooled for Male, Female, Thin, Hulk and Fat in south, north and east, using body outlines from the CareyMantle worn textures. It also draws PitHelmet and PitGlassHelmet in south, north and east. That is 81 PNGs in Textures/OpenSeas/Cesspit/Worn/, all 256 px.
- Cesspit.xml: the seven wornGraphicPaths now point to OpenSeas/Cesspit/Worn/<Name>, and both helmets got renderSkipFlags Hair and Beard (checked against the 1.7 reference assembly).
- The XML parses and the mod compiles clean. The fit on each body type has not been seen in the game.
- The drowned hall's statue round (lost colonists) had only been explored, with nothing written, when this request came in. It is still an open idea.

## 2026-12-11, round 147: up the tether line alone (user request, phase 2)
- New "Go up the line" button on a diver on any layer the tether reaches. The winch takes that one diver straight to the beach by the winch, with no bends. The line is then busy for an hour, the same as for a sent-up stack. If the diver was the last one on the layer, the layer goes.
- Files: Source/PitHaulLine.cs, Source/CesspitDive.cs (the button; Move is now internal); Design/Cesspit.md round 1260.
- Compiles clean. Not tested in the game. The drowned hall statue idea is still open for the next round.

## 2026-12-11, round 148: the winch by the whirlpool; the sub-hauler on the layers' floors (user requests, phase 2)
- The tether winch only works within 15 cells of the whirlpool's middle. A new PlaceWorker_PitTether enforces this and draws the ring while placing. A winch built further off does nothing and says why.
- The sub-hauler: Vehicle Framework's per-cell cost (VehiclePathGrid.CalculatedCostAt) is now patched by reflection, so on cesspit layers every walkable cell is open to it. The old OpenTerrain startup change is removed. On the surface it still keeps to water.
- Files: Source/PitTether.cs, Source/PitHaulLine.cs, Source/PitCatch.cs, Defs/Cesspit.xml; Design/Cesspit.md round 1261. Compiles clean. Not tested in the game. The VF method name is a best guess from memory; if it is wrong, the startup log will say so.

## 2026-12-11, round 149: the ones who stayed down (phase 2)
- Each colonist left dead on a layer when it went is remembered by name, with their OS_Pit gear (PitBottles.lost, set by PitStrand.Sink). On half of the dives into the drowned hall, a named statue of one of them, OS_PitLostStatue, stands among the stone divers. When a colonist first sees it within six cells, there is a message and everyone on the layer gets OS_PitThought_LostStatue (-3).
- Files: Source/PitLostStatue.cs (new), PitBottles.cs, PitStrand.cs, PitHunt.cs, Defs/Cesspit.xml; Design/Cesspit.md round 1262 (idea struck). Compiles clean, XML parses. Not tested in the game.

## 2026-12-11, round 150: the stuffed fish display; legendary fish on trophy boards only (user request, phase 2)
- New OS_PitFishMount (Building_FishMount): mounts any fresh fish corpse that is not legendary. The corpse is kept inside and drawn on the board from its own animal picture. Beauty and value scale with the fish (FishMounts.Score: body size, rarity, look, cesspit), via StatPart_FishMount. Uncommon or better gives OS_FishMountAdmired.
- The trophy board takes legendary fish only, now including fresh legendary corpses. It is scored the same way, has an admired thought at +6, and draws the fish's own picture.
- The stuffed coelacanth is no longer buildable; existing ones are kept.
- Files: Source/PitFishMount.cs, TrophyBoard.cs, SushiBar.cs, FishFill.cs, Defs/Cesspit.xml, Defs/Cooking.xml, CesspitArt.py, Textures/OpenSeas/Cesspit/PitFishMount.png; Design/Cesspit.md round 1263. Compiles clean, XML parses. Not tested in the game.

## 2026-12-11, round 151: the sting wash (phase 2)
- New item OS_PitStingWash, made at a stove from 6 berries into 2 bottles. A stung colonist has a "Wash the sting" button: the best free doctor fetches a bottle and pours it over the sting (JobDriver_PitStingWash), halving it.
- Files: Source/PitStingWash.cs (new), CesspitDive.cs, Defs/Cesspit.xml, CesspitArt.py, Textures/OpenSeas/Cesspit/PitStingWash.png; Design/Cesspit.md round 1264 (idea struck). Compiles clean, XML parses. Not tested in the game.

## 2026-12-11, round 152: the show tank holds live fish (user request, phase 2)
- OS_ShowTank gets LiveFishPen (anyFish), and BarSetup fills its storage filter with LiveFish.AllLive in place of the fish items. BarProgress.AsFish maps a live fish to its fish for the tank's bar features and for TankCount. The description is shortened to flavour.
- Files: Defs/Cooking.xml, Source/BarProgress.cs, Source/TankCount.cs; Design/Cesspit.md round 1265. Compiles clean, XML parses. Not tested in the game. The plain fish tank (OS_FishTank) still takes fish items.

## 2026-12-11, round 153: the wedding sponge (phase 2)
- A butchered basket shrimp drops OS_PitShrimpSponge half the time. A colonist with a partner has "Give the shrimp sponge": partner +12 mood and +25 opinion, giver +4. CompPitShrimpSponge remembers who gave it to whom.
- Files: Source/PitShrimpSponge.cs (new), PitKeepsakes.cs, CesspitDive.cs, Defs/Cesspit.xml, CesspitArt.py, Textures/OpenSeas/Cesspit/PitShrimpSponge.png; Design/Cesspit.md round 1266 (idea struck). Compiles clean, XML parses. Not tested in the game.

## 2026-12-11, round 154: every fish tank holds live fish (user request, phase 2)
- OS_FishTank, OS_PitCrystalCase and OS_PitLumenTank now take live fish (LiveFishPen; the lumen tank through the new LiveFishPen.only). Their setup filters use LiveFish.AllLive. The lumen tank's glow recognises a live lumenfish. The fish tank's and case's descriptions are now flavour only. The ice box and pickling crock are unchanged (flesh).
- Files: Source/LiveFish.cs, BarProgress.cs, PitCrystalCase.cs, PitLumenTank.cs, Defs/Cooking.xml, Defs/Cesspit.xml; Design/Cesspit.md round 1267. Compiles clean, XML parses. Not tested in the game.

## 2026-12-11, round 155: a whitecoat on the ledge (phase 2)
- New tameable animal OS_PitHarpSealPup (race and kind, wildness 0.85). It spawns on a third of daytime ice grotto dives (PitSealPup.Tick). When the last colonist surfaces from layer 1 or rides the tether up from it, the colony's animals on the layer come up too (PitSealPup.Bring). Art: Bestiary.py harp_pup.
- Files: Source/PitSealPup.cs (new), CesspitDive.cs, PitHaulLine.cs, PitHunt.cs, Defs/Cesspit.xml, Bestiary.py, Textures/OpenSeas/FishAnimal/OS_PitHarpSealPup_*.png; Design/Cesspit.md round 1268 (idea struck). Compiles clean, XML parses. Not tested in the game.

## 2026-12-11, round 156: nets bring their fish up alive (user request, phase 2)
- Building_FishingNet.TakeAll makes one live fish per fish (LiveFish.Alive, each graded on its own; the whale-mended bump applies). Contents() says "live". Fish without a live twin are unchanged.
- Files: Source/FishingNet.cs; Design/Cesspit.md round 1269. Compiles clean. Not tested in the game.

## 2026-12-11, round 157: Bank's streak gift (phase 2)
- PitBounty tracks who brought in each bounty of a streak and what it was. At five in a row, Gift() names the latest unnamed creature of the streak after whoever brought in the most, in PitLog.bankNamed (saved), and sends a letter. The pit log shows "<name>'s <creature> (named by Bank)".
- Files: Source/PitBounty.cs, Source/PitLog.cs; Design/Cesspit.md round 1270 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 158: tank stacks hidden, only the swimming fish show (phase 2)
User request: items kept in the fish tank and show tank are no longer drawn on it (nor their count label); only the swimming fish show. Live fish now swim too (the tier lookup used the live def). Compiled clean. Files: Source/TankHide.cs (new), Source/SushiBar.cs, Design/Cesspit.md.

## 2026-12-11, round 159: the ink squids' index (phase 2)
- Ink squids leave lines of marks (OS_PitInkMark filth) on the drowned library floor at night; colonists who see one copy it (PitLog.inkRead, saved). Every 4 copied unlocks one of 10 lines of the squids' writing: message per line, letter at the end, shown in the pit log.
- Files: Source/PitInkMarks.cs (new), Source/PitLog.cs, Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitInkMark.png; Design/Cesspit.md round 1272 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 160: a whale fall in small (phase 2)
- A big carcass scavengers came to and left lying turns into picked bones (OS_PitSmallFall) after ~40000 ticks or once dried out, with 2 bone worms, one more a day up to 5.
- Files: Source/PitSmallFall.cs (new), Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitSmallFall.png; Design/Cesspit.md round 1273 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 161: baiting scavengers away (phase 2)
- PitHunt.Scavenge: a raw fish or smaller fish carcass 5-20 cells from a big carcass draws the scavengers instead; each scavenger at it eats one per call (2000 ticks); then they return. Message once.
- Files: Source/PitHunt.cs; Design/Cesspit.md round 1274 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 162: "Move live fish" picks the fish, then the cage (user request)
- The live fish button is renamed "Move live fish"; it opens a menu of the carried live fish stacks, then a targeter for the tank/cage/crate; only the chosen stack is put there.
- Files: Source/LiveFish.cs; Design/Cesspit.md round 1275. Compiles clean. Not tested in the game.

## 2026-12-11, round 163: the whale fall turns (phase 2)
- Every 3 game days the whale fall alternates between squat lobsters' time and bone worms' time: the favoured one is added near the ribs (up to 6), the other thinned out of sight. Messages on first sight/turn. Bone worms on bones are exempt from SlipAway (fixes round 1273's worms and the bone mound's too).
- Files: Source/PitWhaleFallTurn.cs (new), Source/PitHunt.cs, Source/CesspitFish.cs; Design/Cesspit.md round 1276 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 164: a leviathan-sized catch (phase 2)
- Carcasses of pit creatures of body size >= 4 (Leedsichthys etc.) need 4 able colonists ascending together to come up; otherwise the carrier drops it on the layer (message). The tether line refuses them; riding the line alone drops it.
- Files: Source/PitBigHaul.cs (new), Source/CesspitDive.cs, Source/PitHaulLine.cs; Design/Cesspit.md round 1277 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 165: cages no longer spit live fish out (user bug)
- LiveFish.InPen now checks for a cage building on the fish's cell (storage mods change the slot group parent, so every caged fish was released). PenHolds resolves a storage group owner to its first cage.
- Files: Source/LiveFish.cs; Design/Cesspit.md round 1278. Compiles clean. Not tested in the game.

## 2026-12-11, round 166: the warden's row (phase 2)
- A dead egg warden leaves the egg trees within 10 cells unguarded: divers under them get 3-6 eggs for sure until morning; by morning the egg thieves strip the rest (trees bare, slime filth, up to 4 thieves spawned). Saved in PitMapMemory.
- Files: Source/PitEggWarden.cs (new), Source/PitOrchard.cs, Source/PitMapMemory.cs; Design/Cesspit.md round 1279 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 167: the yolk scar (phase 2)
- Grown orchard hatchlings get the OS_PitYolkScar hediff; PitLog.yolkScarred (saved) notes each kind seen grown from a hatchling beside its entry.
- Files: Source/PitOrchard.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1280 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 168: cookiecutter marks (phase 2)
- Big creatures (size >= 2.5) on layer 8+ often carry 1-4 cookiecutter marks (OS_PitCookieBite); cookiecutters on any layer go for big creatures and add marks. Marks drawn over the creature at runtime (PitCookieDraw MapComponent).
- Files: Source/PitCookiecutter.cs (new), Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitCookieScar.png; Design/Cesspit.md round 1281 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 169: today's catch board (phase 2)
- OS_PitCatchBoard on the cesspit beach lists rare-visitor dishes in stock; while it lists one, pit pilgrims come within a day, one extra comes, and the message names the dish.
- Files: Source/PitCatchBoard.cs (new), Source/PitPilgrims.cs, Source/PitImagine.cs, Source/PitBar.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitCatchBoard.png; Design/Cesspit.md round 1282 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 170: what falls up (phase 2)
- Upside-down sea: items set down (not generated with the layer; not corpses, live fish or chunks) fall up after 600 ticks; kept in PitLog.fellUp (saved, max 30) and come down around a diver on the next deeper layer.
- Files: Source/PitFallUp.cs (new), Source/PitLog.cs, Source/PitHunt.cs; Design/Cesspit.md round 1283 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 171: live pens come to life (user request)
- Live fish stackLimit 1. LiveFishPen.maxMass weight limits on every cage and tank (Accept_Post via LivePens.Room); load shown on inspect. Tank beauty from the fish inside (StatPart_TankFish). CompPenLife: predators eat small cage-mates, 3+ kinds of big predators fight and throw out a corpse. Fish farm: >3 kinds = no breeding; same-species breeding across rarities/looks (LivePens.Cross).
- Files: Source/LivePens.cs (new), Source/LiveFish.cs, Source/staged/files/Defs/LiveFish.xml, Cooking.xml, Cesspit.xml; Design/Cesspit.md round 1284. Compiles clean. Not tested in the game.

## 2026-12-11, round 172: under the keels (phase 2)
- Upside-down sea: a diver adjacent to a keel is unseen by hunters; first time under each keel finds silver, a knife (into the pack) or a stowaway catfish. Message on first shelter per dive.
- Files: Source/PitKeelShelter.cs (new), Source/PitHunt.cs; Design/Cesspit.md round 1285 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 173: the choirmaster's baton (phase 2)
- Butchering a choirmaster angler gives OS_PitChoirBaton; within a bar's decor reach it adds 12% to the musician's wait bonus, named on the inspect pane.
- Files: Source/PitKeepsakes.cs, Source/BarProgress.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitChoirBaton.png; Design/Cesspit.md round 1286 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 174: the concert broken (phase 2)
- A chorister killed mid-song ends the bone choir's concert: the choristers scatter and every sight hunter on the layer turns manhunter at once, with a message.
- Files: Source/PitChoir.cs, Source/FishSwim.cs; Design/Cesspit.md round 1287 (idea struck). Compiles clean. Not tested in the game.

## 2026-12-11, round 175: the eye weeps (phase 2)
- A lid crab killed on the open eye makes it weep 5 to 8 tearfish round the body (cap 24 on the layer), with a message. Struck two ideas already done in rounds 601/602.
- Files: Source/PitEye.cs, Source/FishSwim.cs; Design/Cesspit.md round 1288. Compiles clean. Not tested in the game.

## 2026-12-11, round 176: the music stage (user request, phase 2)
- New Music stage zone: guests path round it; right-click start/stop playing; artistic colonists play there for recreation; the bar takes several musicians who play on its stage until unassigned (like the waiter); instruments, a performance standing, recreation and mood for listeners, up to +1.25 stars on reviews.
- Files: Source/BarStage.cs (new), Source/SushiBar.cs, Source/staged/files/Defs/BarStage.xml, Source/staged/files/Patches/BarStage.xml, Source/AudioGen/cloud/StageArt.py, Textures/OpenSeas/Cooking/MusicStage.png; Design/Cesspit.md round 1289 (and the stage's to-do in Ideas). Compiles clean. Not tested in the game.

## 2026-12-11, round 177: stage instruments (user request, phase 2)
- Five buildable stage instruments with quality and art (taiko, koto, shakuhachi, biwa, conch horn), each lifting the performance by its factor; the player's report names the instrument.
- Files: Source/staged/files/Defs/BarStage.xml, Source/BarStage.cs, Source/AudioGen/cloud/StageArt.py, Textures/OpenSeas/Cooking/Stage*.png; Design/Cesspit.md round 1290. Compiles clean. Not tested in the game.

## 2026-12-11, round 178: the instruments' voices (user request, phase 2)
- Two synthesised phrases for each stage instrument (taiko, koto, shakuhachi, biwa, conch); the stage plays its players' instruments in turn, joining in under the bar musician's tunes.
- Files: Source/AudioGen/cloud/StageAudio.py, Sounds/OpenSeas/Bar/{Taiko,Koto,Shakuhachi,Biwa,Conch}{1,2}.wav, Source/staged/files/Defs/BarStage.xml, Source/BarStage.cs; Design/Cesspit.md round 1291. Compiles clean. Not tested in the game.

## 2026-12-11, round 179: the concertgoers (user request, phase 2)
- New party kind for bars with a music stage: concertgoers expect music; stage stars x1.5 for them when it plays, -1.5 stars when it is quiet.
- Files: Source/BarParties.cs, Source/BarStage.cs, Source/SushiBar.cs; Design/Cesspit.md round 1292. Compiles clean. Not tested in the game.

## 2026-12-11, round 180: the band on the books (user request, phase 2)
- Band musicians are paid wages as staff; the bar and stage inspect panes list who plays which instrument and who is off the stage and why.
- Files: Source/BarMoney.cs, Source/BarStage.cs; Design/Cesspit.md round 1293. Compiles clean. Not tested in the game.

## 2026-12-11, round 181: the bone xylophone (phase 2)
- Choristers butchered give singing bones; 12 build a bone xylophone stage instrument (+15%) with its own art and voice.
- Files: Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/staged/files/Defs/BarStage.xml, Source/AudioGen/cloud/StageArt.py, StageAudio.py, Textures/OpenSeas/Cesspit/PitSingingBone.png, Textures/OpenSeas/Cooking/StageBoneXylophone.png, Sounds/OpenSeas/Bar/BoneXylophone1-2.wav; Design/Cesspit.md round 1294. Compiles clean. Not tested in the game.

## 2026-12-11, round 182: the drowned reviewer refuses pitch caviar (phase 2)
- PitFeast.Caviar takes the diner: the drowned reviewer pushes pitch caviar away (-0.5, jar kept); gold roe still fine. Struck two ideas done in round 603.
- Files: Source/PitFeast.cs, Source/SushiBar.cs; Design/Cesspit.md round 1295. Compiles clean. Not tested in the game.

## 2026-12-11, round 183: Letters from the Well (phase 2)
- Reading the last unread bottle note binds them all into a book (minified building, beauty 10, sit-and-read recreation), once a game.
- Files: Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitLettersBook.png; Design/Cesspit.md round 1296. Compiles clean. Not tested in the game.

## 2026-12-11, round 184: a quest by bottle (phase 2)
- Every third reply asks for something (fine meal, beer, cloth, chocolate, herbal medicine); left by the crystal water it sinks, and a thank-you reply brings gold and pearls.
- Files: Source/PitBottleAsk.cs (new), Source/PitBottles.cs; Design/Cesspit.md round 1297. Compiles clean. Not tested in the game.

## 2026-12-11, round 185: a pen-friend below (phase 2)
- Throwing notes builds a hediff, visible from the third as "writes to the deep": faster replies and +6 mood when one comes.
- Files: Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1298. Compiles clean. Not tested in the game.

## 2026-12-11, round 186: the pale cook's ladle (phase 2)
- Once a game the pale cook leaves its ladle (1 in 3 when it nods to a diver, 1 in 100 mornings otherwise); near a sushi bar it adds 0.5 stars to pit dishes, 0.25 to others. Stale kitchen ideas struck.
- Files: Source/PitKitchen.cs, Source/PitLog.cs, Source/BarProgress.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitPaleLadle.png; Design/Cesspit.md round 1299. Compiles clean. Not tested in the game.

## 2026-12-11, round 187: the empty jar (phase 2)
- One pickle jar in six is empty under an unreadable label; the next layer with a rare visitor is made with it there (CesspitDive.promised, saved).
- Files: Source/PitKitchen.cs, Source/CesspitDive.cs; Design/Cesspit.md round 1300. Compiles clean. Not tested in the game.

## 2026-12-11, round 188: the brine shark's bite salts shut (phase 2)
- A brine shark's bite tends the victim's bleeding wounds (roughly) with salt and gives a day of salt thirst (OS_PitSaltBitten, hunger +25%, -4 mood). 21 stale duplicate ideas struck in Design/Cesspit.md.
- Files: Source/PitWays.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1301. Compiles clean. Not tested in the game.

## 2026-12-11, round 189: Wil and Wenna Draye (phase 2)
- After Wil Draye's salt pillar speaks, the next pillar heard is his sister Wenna's; she argues and the colony answers which looked back first (dialog: Wil, Wenna, or together). The believed one drops 6 cathedral salt; "together" gives the diver +3. Saved in PitLog.draye.
- Files: Source/PitSalt.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1302. Compiles clean. Not tested in the game.

## 2026-12-11, round 190: the salt dream (phase 2)
- A salt-baked dish made of a rare visitor gives a salt dream (OS_PitSaltDreaming, HediffComp_SaltDream): at the eater's next sleep, a letter with the creature's home layer's description and +5 mood for two days.
- Files: Source/PitSalt.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1303. Compiles clean. Not tested in the game.

## 2026-12-11, round 191: squinting by day (phase 2)
- With the light-eater's eyes, a colonist in bright open sun squints (OS_PitSquinting: sight -25%, -3 mood, renewed while in the sun); on a cesspit layer they get +3 "at home in the dark" (ThoughtWorker_DarkBelow).
- Files: Source/PitGlow.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1304. Compiles clean. Not tested in the game.

## 2026-12-11, round 192: the penny shark's stomach (phase 2)
- Butchering a penny shark while the colony's wish is down the well: 1 in 3 it swallowed the colony's coin, and the wish is granted (same odds as the wishing floor).
- Files: Source/PitWishes.cs, Source/PitKeepsakes.cs; Design/Cesspit.md round 1305. Compiles clean. Not tested in the game.

## 2026-12-11, round 193: the menu board takes the dishes' light (phase 2)
- The pit menu board glows in the colour of the most-stocked glowing pit dish on its map (CompGlower.GlowColor), else its own blue-green; inspect says whose light. Board ticks rarely now.
- Files: Source/PitInk.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1306. Compiles clean. Not tested in the game.

## 2026-12-11, round 194: hold still for the penny shark (phase 2)
- A diver standing still is not seen by a penny shark (PitWishes.Still in PitHunt.Watch; "*holds still*" mote once). 21 stale aquarium / lost property ideas struck.
- Files: Source/PitWishes.cs, Source/PitHunt.cs; Design/Cesspit.md round 1307. Compiles clean. Not tested in the game.

## 2026-12-11, round 195: a stranger's wish (phase 2)
- The wishing floor sometimes gives a stranger's wishing coin from a known settlement (OS_PitStrangerCoin); thrown back into the crystal water it grants their wish: that faction +8 goodwill.
- Files: Source/PitWishes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitStrangerCoin.png; Design/Cesspit.md round 1308. Compiles clean. Not tested in the game.

## 2026-12-11, round 196: a wall of labels (phase 2)
- Three or more curator's labels (different people) in reach of a sushi bar: the room is an exhibit, +0.5 star instead of +0.25, and the diner +3 for a day.
- Files: Source/PitAquarium.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1309. Compiles clean. Not tested in the game.

## 2026-12-11, round 197: the curator knows them (phase 2)
- On the upturned aquarium the curator ray recognises the last exhibit at once (within 6 cells): their old label back (new plaque), every non-hunting fish on the layer comes to look, +6 for four days, labelled for the dive.
- Files: Source/PitAquarium.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1310. Compiles clean. Not tested in the game.

## 2026-12-11, round 198: a standing ovation (phase 2)
- The third curtain call of one encore: The Limelight prints a second review (letter), reputation +4, the host +6 for four days. ReviewerWorld.encoreCalls (saved).
- Files: Source/Reviewers.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1311. Compiles clean. Not tested in the game.

## 2026-12-11, round 199: kept by a friend (phase 2)
- A dead colonist's claimed lost thing in a fond friend's bedroom (opinion 20+): their grief softens once (halved) and +4 for five days (PitLost.Kept, hourly with Graves).
- Files: Source/PitLost.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1312. Compiles clean. Not tested in the game.

## 2026-12-11, round 200: the lost and found sign (phase 2)
- New building OS_PitLostFoundSign (wood + curator's label + ticket stub, Beauty 18, art); counts as the coat check's stub at a sushi bar. 23 stale lost-property / bathhouse ideas struck.
- Files: Source/PitLost.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitLostFoundSign.png; Design/Cesspit.md round 1313. Compiles clean. Not tested in the game.

## 2026-12-11, round 201: the steam eel in the spring (phase 2)
- Once a night (chance per rare tick, 21h-4h), a steam eel surfaces in the beach hot spring: smoke, splash, "*hsssss*"; colonists awake within 10 cells in sight +3; first-time message. 15 stale theatre / clockworks / observatory ideas struck.
- Files: Source/PitBath.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1314. Compiles clean. Not tested in the game.

## 2026-12-11, round 202: the ghost light (phase 2)
- Butchered ghost-light fennec gives a ghost-light bulb; bulb + 15 steel builds a ghost light that glows (radius 8, no power) only at night (CompPitNightGlower). Art for both.
- Files: Source/PitStage.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitGhostBulb.png, PitGhostLight.png; Design/Cesspit.md round 1315. Compiles clean. Not tested in the game.

## 2026-12-11, round 203: in harmony (phase 2)
- Two of the diva's duet partners awake near each other at dusk sing her song in harmony: reach 18 cells, listeners +6 (instead of +3), singers +5; first-time message.
- Files: Source/PitStage.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1316. Compiles clean. Not tested in the game.

## 2026-12-11, round 204: the diva on the beach (phase 2)
- Once a year on the anniversary of the first duet, at dusk on the cesspit's beach with a duet partner awake, the diva rises from the crystal water and sings: everyone awake +8 for three days, letter. PitLog.duetDay / divaYear (saved).
- Files: Source/PitStage.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1317. Compiles clean. Not tested in the game.

## 2026-12-11, round 205: the cogfish come up (phase 2)
- A playing cog music box within 12 cells of the beach's crystal water draws the cogfish up once a winding: splashes, clicks, 1-3 brass cogs left on the sand, onlookers +4 for a day, message.
- Files: Source/PitClock.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1318. Compiles clean. Not tested in the game.

## 2026-12-11, round 206: the blight unhappens (phase 2)
- Hourglass sand used near blighted plants removes the blight within ~5 cells (as well as, or instead of, fresh wounds). Use label and description updated.
- Files: Source/PitClock.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1319. Compiles clean. Not tested in the game.

## 2026-12-11, round 207: riding the walrus down (phase 2)
- New dive gizmo "Ride the walrus down" when the walrus is claimed and the colony has reached layer 3: the party starts the dive at layer 3. Once every three days (PitLog.walrusRode). Dive(pawns, start) overload.
- Files: Source/CesspitDive.cs, Source/PitLog.cs; Design/Cesspit.md round 1320. Compiles clean. Not tested in the game.

## 2026-12-11, round 208: a tick timer by the stove (phase 2)
- A tick crab timer within ~4 cells of the workbench a cook is doing a bill at: CookSpeed x1.1 (StatPart_PitTickTimer, added at startup).
- Files: Source/PitClock.cs, Source/Cooking.cs; Design/Cesspit.md round 1321. Compiles clean. Not tested in the game.

## 2026-12-11, round 209: a planetarium in the bedroom (phase 2)
- Star charts of all twelve constellations (or the great chart) in a colonist's bedroom: +4 situational "sleeps under the drowned sky" (ThoughtWorker_PitPlanetarium).
- Files: Source/PitStars.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1322. Compiles clean. Not tested in the game.

## 2026-12-11, round 210: moon-viewing sushi (phase 2)
- A moon shell within a sushi bar's reach at night on full-moon days: +0.25 review stars (PitStars.MoonViewing, inside Dining).
- Files: Source/PitStars.cs; Design/Cesspit.md round 1323. Compiles clean. Not tested in the game.

## 2026-12-11, round 211: the bogey frogfish's teeth (phase 2)
- Butchering the bogey frogfish gives 2-3 OS_PitBogeyTooth; with one in the room, a colonist gets no dark-room mood (PitGlow.BogeyTooth). New art PitBogeyTooth.png. Struck 21 stale nursery/post-office ideas.
- Files: Source/PitKeepsakes.cs, Source/PitGlow.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBogeyTooth.png; Design/Cesspit.md round 1324. Compiles clean. Not tested in the game.

## 2026-12-11, round 212: a towel ray brought home (phase 2)
- A tame towel ray at the sushi bar, or one in a tank beside it, gives every diner a warm towel: +2 mood, +0.15 review star (PitBath.TowelAtBar).
- Files: Source/PitBath.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1325. Compiles clean. Not tested in the game.

## 2026-12-11, round 213: a lost umbrella worn as a hat (phase 2)
- New headgear OS_PitLostUmbrella, 1 in 8 finds on the lost property shelves; its wearer never gets the "soaking wet" mood (PitLost.Wet_Pre, Harmony prefix on the memory gain). Icon and worn art drawn.
- Files: Source/PitLost.cs, Source/Cesspit.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Source/AudioGen/cloud/PitWornArt.py, Textures/OpenSeas/Cesspit/PitLostUmbrella.png, Textures/OpenSeas/Cesspit/Worn/PitUmbrellaHat_*.png; Design/Cesspit.md round 1326. Compiles clean. Not tested in the game.

## 2026-12-11, round 214: fresh flowers on the grave (phase 2)
- A year to the day after a dead colonist's lost thing was laid on their grave (and every year after), a wet posy of sea-pinks appears there with a message (PitLost.Flowers; OS_PitGraveFlowers, new art).
- Files: Source/PitLost.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitGraveFlowers.png; Design/Cesspit.md round 1327. Compiles clean. Not tested in the game.

## 2026-12-11, round 215: the matron's soap (phase 2)
- After the bath matron has come up the beach spring, a colonist 15 days without a hot bath finds a bar of her soap by their bed in the night; washing with it gives +4 (Building_PitHotSpring.Soap, PitBath.Bathed, PitLog.bathedLast; OS_PitMatronSoap with new art).
- Files: Source/PitBath.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitMatronSoap.png; Design/Cesspit.md round 1328. Compiles clean. Not tested in the game.

## 2026-12-11, round 216: the nursery's rocking horse (phase 2)
- A rocking horse now stands among the drowned nursery's cradles; ridden at night, every cradle rocks at once (all count as rocked) and the rider sings the lullaby (PitNursery.Horse). Reuses the toyshop horse's def and art.
- Files: Source/PitNursery.cs; Design/Cesspit.md round 1329. Compiles clean. Not tested in the game.

## 2026-12-11, round 217: a barnacle mobile over the bed (phase 2)
- Butchered barnacle mobiles leave OS_PitBarnacleMobile; by a bed at night it speeds the sleeper's rest and gives +2 (CompPitMobile). New art. Rocking horse description made flavour-only and true for both layers.
- Files: Source/PitNursery.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitBarnacleMobile.png; Design/Cesspit.md round 1330. Compiles clean. Not tested in the game.

## 2026-12-11, round 218: a fortune that comes true (phase 2)
- The inkwell fanworm's "you will sleep like a stone" now comes true (next sleep at home: fully rested, +3) and "mind the stairs" too (next layer change: a barked shin) (PitPost.Fortunes/Stairs, PitLog.fortunes).
- Files: Source/PitPost.cs, Source/PitLog.cs, Source/CesspitDive.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1331. Compiles clean. Not tested in the game.

## 2026-12-11, round 219: the sea's handwriting (phase 2)
- Inkwell fanworms leave lines of looping writing on the post office floor at night (OS_PitSeaHandwriting filth, new art); a diver passing reads a line from somebody's letter, +1, once a dive (PitPost.Handwriting).
- Files: Source/PitPost.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitSeaHandwriting.png; Design/Cesspit.md round 1332. Compiles clean. Not tested in the game.

## 2026-12-11, round 220: franked (phase 2)
- Franking paddlefish now frank a drowned mailbag that comes near them by day; a franked bag opens with double coins, a second parcel and a drowned stamp (PitPost.Frank, CompPitMailbag).
- Files: Source/PitPost.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1333. Compiles clean. Not tested in the game.

## 2026-12-11, round 221: a parcel with my name on it (phase 2)
- One parcel in three from an opened drowned mailbag is addressed to someone with a colonist's first name; that colonist gets "a parcel with my name on it" (+2).
- Files: Source/PitPost.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1334. Compiles clean. Not tested in the game.

## 2026-12-11, round 222: the parcel scales (phase 2)
- The sea's post office now has brass parcel scales (new feature, new art): a diver who stands at them posts the heaviest thing in their pack home, once a dive; it turns up by the cesspit hole on the beach (PitPost.Scales).
- Files: Source/PitPost.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Features/PostScales/; Design/Cesspit.md round 1335. Compiles clean. Not tested in the game.

## 2026-12-11, round 223: the dead-letter office (phase 2)
- A locked DEAD LETTERS door in the sea's post office (new feature, new art): opened with the postmaster there, or at night once the dead-letter ray is gone, it gives two handfuls of drowned letters and a mailbag, once a dive (PitPost.DeadLetters).
- Files: Source/PitPost.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Features/DeadLetterDoor/; Design/Cesspit.md round 1336. Compiles clean. Not tested in the game.

## 2026-12-11, round 224: good morning, goldfish (phase 2)
- Colonists near a goldfish bowl in the morning greet it (+1, once a day); two bowls in one room watch each other (motes, inspect line) (Building_PitGoldfishBowl).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1337. Compiles clean. Not tested in the game.

## 2026-12-11, round 225: too cold, too hot (phase 2)
- A bagged fairground goldfish left out below freezing or above 40 degrees for an hour dies; its winner gets -3 for three days (CompPitGoldfish.Died).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1338. Compiles clean. Not tested in the game.

## 2026-12-11, round 226: a goldfish funeral (phase 2)
- A bowled goldfish now dies of old age 2-4 years after it was won: a letter, a little colony funeral (+1 for all, -2 for its winner), and the bowl stays empty (Building_PitGoldfishBowl.OldAge).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1339. Compiles clean. Not tested in the game.

## 2026-12-11, round 227: a whole tune (phase 2)
- A diver on a carousel horse when the calliope iguana plays a whole tune gets +5; everyone on the layer hums it for a day (+1) (PitFair.Calliope).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1340. Compiles clean. Not tested in the game.

## 2026-12-11, round 228: a dance to the steam organ (phase 2)
- Once an evening while the steam organ plays, two colonists in earshot dance a turn: a social memory each way (+8 opinion, +3 mood) (Building_PitSteamOrgan.Dance).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1341. Compiles clean. Not tested in the game.

## 2026-12-11, round 229: closed for winter (phase 2)
- In the cesspit's winter (without the calliope iguana), the drowned fairground is closed: only the ghost train runs at night; a message once a dive (PitFair.Tick).
- Files: Source/PitFair.cs, Source/PitMapMemory.cs; Design/Cesspit.md round 1342. Compiles clean. Not tested in the game.

## 2026-12-11, round 230: the barker comes for its due (phase 2)
- Barker cormorants spot divers carrying fair tickets or a bagged goldfish from 1.75x as far (PitFair.Owed in PitHunt.Watch).
- Files: Source/PitFair.cs, Source/PitHunt.cs; Design/Cesspit.md round 1343. Compiles clean. Not tested in the game.

## 2026-12-11, round 231: the one in the mirror (phase 2)
- The stranger in the hall of mirrors is now one of the colony's dead, by name, when there are any: +2 and their grief eases (PitFair.TheirDead).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml; Design/Cesspit.md round 1344. Compiles clean. Not tested in the game.

## 2026-12-11, round 232: a sea moth hand mirror (phase 2)
- Butchered mirror sea moths leave OS_PitHandMirror; at home colonists check themselves in it once a day (+1, +3 for the good-looking) (CompPitHandMirror). New art.
- Files: Source/PitFair.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitHandMirror.png; Design/Cesspit.md round 1345. Compiles clean. Not tested in the game.

## 2026-12-11, round 233: a diver who bumps back (phase 2)
- A diver with Melee 10+ bumped by a dodgem porcupinefish bumps it back once a dive (PitFair.BumpBack, mem.bumpedBack saved): win stuns and knocks the fish, loss stuns the diver; OS_PitThought_BumpedBack (+3, won/lost stages).
- Files: Source/PitFair.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 234: the interval bell (phase 2)
- PitStage.Bell at 13h, once a day (mem.bellDay saved): divers iced at the interval but farther than House from the stage get "*glares*" from the nearest usherfish and OS_PitThought_UsherGlare (-1); otherwise a plain second-half message.
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 235: a curtain call (phase 2)
- PitStage.Bow now returns whether the house gave an ovation (mem.ovation saved); a bowed diver with an ovation who stays on the stage gets encore calls from the audience and after EncoreLooks (3) gives an encore: OS_PitThought_Encore (+4), joy, Artistic; once a dive (mem.encored saved).
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 236: the understudy steps aside (phase 2)
- PitStage.StepAside, from Ghosts when a diver's dead is among the ghosts: an understudy within 6 of a stage stops hunting, "*steps aside*", and stays calm for the dive (mem.understudyStepped saved, checked in Understudy).
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 237: the play's own audience (phase 2)
- PitStage.Guests on a diver's first look on the stage with a programme: the play's Following creature (one per play, harmless, from other layers; skipped if PitCreatures.Sight > 0) spawns twice in the house; once a dive (mem.guestsCame saved).
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 238: the framed season (phase 2)
- PitStage.SeasonFrame: at the gala a minified OS_PitSeasonFrame (Beauty 35, value 1000) is placed on dry ground near the company; the letter mentions it and looks at it. New art seasonframe().
- Files: Source/PitStage.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitSeasonFrame.png, Design/Cesspit.md.

## 2026-12-11, round 239: the morning paper (phase 2)
- An ovation queues a notice (PitLog.notices, saved); PitStage.Notices (hourly from PitBottles, at 7h) places OS_PitTheatreReview by the surface hole with CompPitReview (star, play, headline) and gives the performer OS_PitThought_GoodNotice (+4). New art theatrereview().
- Files: Source/PitStage.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitTheatreReview.png, Design/Cesspit.md.

## 2026-12-11, round 240: the understudy knows its colours (phase 2)
- Using greasepaint records PitLog.greasepainted (saved); PitStage.Painted in PitHunt.Watch makes the understudy blind to them for PaintDays (5); PitStage.Recognise once a dive per diver: calms it, a shared scene, OS_PitThought_UnderstudyKnew (+3), Artistic (mem.understudyKnew saved).
- Files: Source/PitStage.cs, Source/PitHunt.cs, Source/PitLog.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 241: the understudy follows the applause home (phase 2)
- PitLog.understudyApplause counts applauded dives; PitStage.UnderstudyUp (hourly from PitBottles, 22h, once: PitLog.understudyCame) gives awake colonists OS_PitThought_UnderstudyCame (+4) and joy, a letter, and 3 greasepaint by the hole.
- Files: Source/PitStage.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 242: the understudy goes on (phase 2)
- PitStage.GoesOn when a diver leaves the stage by day after 2+ looks without bowing: a non-hunting understudy within House of the stage takes over ("*goes on*", splash, message), OS_PitThought_Upstaged (-1); once a dive (mem.understudyWentOn saved).
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 243: dishes from a tray at the interval (phase 2)
- PitStage.Tray at 12h: a diver within House of the stage sells up to TrayMax (3) CompDish dishes from inventory for 2x market value in silver; OS_PitThought_IntervalTray (+2); once a dive (mem.trayed saved).
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 244: a signed napkin (phase 2)
- PitStage.Napkin from Star (a finished meal): once a day per star (PitLog.napkinDay saved) OS_PitSignedNapkin with CompPitSigned goes to the diner's inventory or by the bar; colonist diners get OS_PitThought_SignedNapkin (+2). New art signednapkin().
- Files: Source/PitStage.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitSignedNapkin.png, Design/Cesspit.md.

## 2026-12-11, round 245: the private pool (phase 2)
- PitBath.PrivatePool (lowest-id pool when 2+) is roped off until a diver pays PrivateFee (5) OS_PitBathToken from inventory (PitBath.Private; mem.privateOpen/toldPrivate saved); soaking there soaks twice and gives OS_PitThought_PrivatePool (+6).
- Files: Source/PitBath.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 246: the bathhouse lost-and-found (phase 2)
- PitLaunderette.LostAndFound, from PitBath.Furnace once a dive (mem.basketLooked saved): one sock, 50% the partner of a waiting odd sock (pair, drawer, all-paired check), else a random odd sock; usual thoughts and a message.
- Files: Source/PitBath.cs, Source/PitLaunderette.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 247: the matron's favour (phase 2)
- PitBath.Tip: a diver within 3 of the matron with an OS_PitBathToken pays one; mem.favourUntil (saved) = now + a day; PitBath.Order and Behave also hold while favoured (matron absent too); OS_PitThought_MatronFavour (+3).
- Files: Source/PitBath.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 248: the organ wakes the early sleepers (phase 2)
- Building_PitSteamOrgan.Wake while Playing: asleep, not downed colonists within Earshot and (same room or within LoudReach 6) are woken once an evening (RestUtility.WakeUp; wokeDay/woke saved) with OS_PitThought_OrganWoke (-3).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 249: a golden ticket (phase 2)
- PitFair.Ticket: 1 in GoldenOdds (50) is PitFair.Golden instead of a paper ticket: a minified OS_PitCarouselHorse, a letter with a lucky number, OS_PitThought_GoldenTicket (+6).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 250: cancelled stamps (phase 2)
- PitPost.Cancel by day: a Fish_Pit_FrankingCrab within FrankReach of a diver, CancelOdds 0.25 a look, cancels one clean OS_PitStamp in their inventory (CompPitStamp.cancelled saved: market value x0.5, label "(cancelled)", stacks only with its kind); mem.toldCancelled saved. Bug fix: CompPitStamp.PostSplitOff copies design/cancelled to the split piece.
- Files: Source/PitPost.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 251: what a stamp fetches (phase 2)
- CompPitStamp.GetStatFactor(MarketValue) by design (Worth table: 1 to 2.5 by face value, Shark's Shadow x10, Last Letter x6), halved if cancelled; inspect notes the two rarities.
- Files: Source/PitPost.cs, Design/Cesspit.md.

## 2026-12-11, round 252: sealed, for collectors (phase 2)
- CompPitMailbag.GetStatFactor(MarketValue): SealedWorth 3x, franked 6x; inspect line says it's sealed and worth more whole.
- Files: Source/PitPost.cs, Design/Cesspit.md.

## 2026-12-11, round 253: the album fades in the light (phase 2)
- CompPitAlbumFade on OS_PitStampFrame (tickerType Rare): fade (saved) grows while GroundGlowAt >= 0.6, full after 60 days; Beauty factor 1 - 0.7*fade; inspect states the fade.
- Files: Source/PitPost.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 254: the philatelist (phase 2)
- PitPost.Philatelist (hourly from PitBottles; 13-17h, 1/192 an hour, once: PitLog.philatelistCame saved) when the album is full and an OS_PitStampFrame is spawned on a home map: Dialog_NodeTree offering PhilatelistOffer (4000) x (1 - 0.75 fade); sell destroys the frame and leaves silver; keep gives OS_PitThought_KeptAlbum (+3) to all.
- Files: Source/PitPost.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 255: postage paid (phase 2)
- CompUseEffect_PitBottleThrow uses one clean OS_PitStamp from the writer's inventory (PitBottles.stamped saved): reply in 10000-20000 ticks; the reply (PitBottles.Franked) adds a stamp of a design the album lacks and a line in the letter.
- Files: Source/PitBottles.cs, Design/Cesspit.md.

## 2026-12-11, round 256: fix, franked mailbags kept apart (phase 2)
- Audit of stackable items with OpenSeas comps. CompPitMailbag gets AllowStackWith (franked must match) and PostSplitOff (copies franked). Others fine.
- Files: Source/PitPost.cs, Design/Cesspit.md.

## 2026-12-11, round 257: fix, two duplicate thoughts (phase 2)
- Audit: code def names all exist; all texture/worn/icon paths have files; duplicate defNames found: OS_PitThought_DancedTogether (ballroom + steam organ) and OS_PitThought_WhaleSong (bowhead + mourning whale). Renamed the later to OS_PitThought_OrganDance (PitFair) and OS_PitThought_MourningWhaleSong (PitWhaleSong).
- Files: Source/staged/files/Defs/Cesspit.xml, Source/PitFair.cs, Source/PitWhaleSong.cs, Design/Cesspit.md.

## 2026-12-11, round 258: fair night at the bar (phase 2)
- PitFair.Afters(bar, diner, ref why): horse + candyfloss jelly + goldfish/bowl near the bar: +FairNightStars (0.2), review line, OS_PitThought_FairNight (+3) to the diner. Call site in SushiBar.Finished updated. Audits (scribe keys, unsaved fields, thought stages, social thoughts) all clean.
- Files: Source/PitFair.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 259: the sideshow at the bar (phase 2)
- PitMenagerie.Sign: all Boards' words present among boards in the bar's reach gives SideshowStars (0.35) and a sideshow line; otherwise the single-board behaviour. Struck two stale ideas.
- Files: Source/PitMenagerie.cs, Design/Cesspit.md.

## 2026-12-11, round 260: called Jumbo (phase 2)
- CompPitJumboBroom tracks sweeper/run/namedBy/namer (saved); Swept(p) names it after NameDays (7) consecutive sweeps by one colonist; TransformLabel "Jumbo (...)"; namer gets OS_PitThought_TalkedToJumbo (+2) each sweep.
- Files: Source/PitMenagerie.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 261: the broom goes home (phase 2)
- CompUseEffect_PitJumboBroom: on the Menagerie layer, PitMenagerie.SweptHome places 3-6 Fish_Pit_PeanutCrab and an OS_PitFairTicket, with its own message; once a dive (mem.sweptMenagerie saved).
- Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 262: the price tag (phase 2)
- PitPost.Scales: the parcel's market value (MarketValue x stack) shows in the mote and the message, with a line by price band; struck the three duplicate scales-price ideas.
- Files: Source/PitPost.cs, Design/Cesspit.md.

## 2026-12-11, round 263: a recipe for nothing (phase 2)
- PitImagine.Impossible, first in FromCard: 1 in 6 while Bank's cooldown runs, a letter, OS_PitThought_ImpossibleRecipe (-3, 2 days) on Bank, readyAt reset to now.
- Files: Source/PitImagine.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 264: the star's fans (phase 2)
- PitStage.Napkin registers a non-colonist diner as a fan for half a day; PitStage.Fans (every 250 ticks from PitBottles) walks them after the star, and waves them off at the crystal water: OS_PitThought_SeenOff (+3). ErrorOnce 81224567 used.
- Struck the theatre-bar idea (the interval tray, round 1356, already does it).
- Files: Source/PitStage.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 265: every error heard (phase 2, bug hunt)
- 64 ErrorOnce ids in Cesspit*/Pit* files clashed with a different guard (often in another Open Seas system), so one error could hide another. Renumbered to 81237000-81237063 (ids only, no other change); same-message pairs left as they are. Next free ErrorOnce id: 81237064.
- Files: 44 Source/Cesspit*.cs and Source/Pit*.cs files, Design/Cesspit.md.

## 2026-12-11, round 266: the token pedlar (phase 2)
- PitBath.Pedlar from Tick (3% per check, once a dive, mem.pedlarCame saved): a diver with 2+ OS_PitBathToken gets a Dialog_NodeTree: bath salts x3 (2), matron's soap (3), PitLost.Gift (4); unaffordable options disabled. ErrorOnce 81237064-65 used.
- Files: Source/PitBath.cs, Source/PitMapMemory.cs, Source/PitLost.cs, Design/Cesspit.md.

## 2026-12-11, round 267: the proscenium (phase 2)
- PitStage.Proscenium, hourly from PitBottles: after the gala (log.company >= 2), at 18h once a day (PitLog.prosceniumDay saved) tops the surface's Fish_Pit_CurtainJelly up to 4 in crystal water (all 4 the first time, with a message). Uses PitMenagerie.Spawn (now internal). ErrorOnce 81237066.
- Files: Source/PitStage.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/PitMenagerie.cs, Design/Cesspit.md.

## 2026-12-11, round 268: the proscenium stays (phase 2, bug fix)
- CesspitFish.SlipAway removed off-roster pit creatures from the surface, which would have emptied round 267's proscenium. PitStage.Stays exempts Fish_Pit_CurtainJelly on the surface once log.company >= 2.
- Files: Source/CesspitFish.cs, Source/PitStage.cs, Design/Cesspit.md.

## 2026-12-11, round 269: the grandfather comes up (phase 2)
- PitClock.Strike: the third strike with the grandfather alive sets PitLog.grandfatherComing; PitClock.GrandfatherUp (hourly from PitBottles) spawns him in shoreline crystal shallows once no dive is active (grandfatherHome, letter), then ticks hourly. PitStage.Stays exempts him from SlipAway. ErrorOnce 81237067.
- Also checked the other surface spawns for SlipAway: the station cat is the player's (exempt); the theatre's guests are per-dive. Nothing else to fix.
- Files: Source/PitClock.cs, Source/PitLog.cs, Source/PitStage.cs, Source/PitBottles.cs, Design/Cesspit.md.

## 2026-12-11, round 270: the floor blazes (phase 2)
- PitStars.Blaze: a fresh Fish_Pit_EclipseShark corpse (Age <= 600) within EclipseRange of a telescope sets mem.blazed/blazeUntil (+2500 ticks, saved); while blazing, charting is lit and takes 1 look; PitLight.Target_Post sets glow 1 and a pale-gold sky through PitStars.Blazing (static, restored from mem after a load). ErrorOnce 81237068.
- Files: Source/PitStars.cs, Source/PitLight.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 271: a studied eye (phase 2)
- CompUseEffect_PitStarChart adds the reader to PitLog.chartStudied (saved); PitStars.Tick caps their looks at StudiedLooks (2) with a "*knows where to look*" mote.
- Files: Source/PitStars.cs, Source/PitLog.cs, Design/Cesspit.md.

## 2026-12-11, round 272: a coin in thanks (phase 2)
- PitStars.Comet adds a granted wisher to PitLog.cometThanks (saved); PitWishes.Thanks on the wishing floor removes them, frees one more handful (mem.coins--), OS_PitThought_ThanksCoin (+2). ErrorOnce 81237069.
- Files: Source/PitWishes.cs, Source/PitStars.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 273: the colony from below (phase 2)
- PitStars.FromBelow: charting at the biggest telescope (lowest thingID) with the astronomer helping, once a dive (mem.sawHome saved): a letter of the home map's colonists' jobs and weather, OS_PitThought_SawHomeFromBelow (+4, 3 days). ErrorOnce 81237070.
- Files: Source/PitStars.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 274: the comet foretold (phase 2)
- PitLog.cometDay (saved; rolled 2-7 days ahead once passed by PitStars.CometDay); CompPitGreatChart on OS_PitGreatStarChart shows it. PitStars.Foretold (a great chart on a player home map, on that day) skips the comet's 1-in-4 and CometTrue roll; Wish takes foretold.
- Files: Source/PitStars.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 275: down the telescope (phase 2)
- PitStars.Below: first diver at a telescope by day (mem.lookedBelow) picks a stratum (not the observatory), holds it in PitLog.foreseenKey/foreseenDepth (saved), letter with its name and day creatures. CesspitDive.Make uses it as PitBiomes.Forced when the depth matches (the open eye wins) and clears it on any Make. ErrorOnce 81237071.
- Files: Source/PitStars.cs, Source/CesspitDive.cs, Source/PitLog.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 276: up like clockwork (phase 2)
- PitClock.Pendulum appends to PitLog.mesmerTally (saved); at 3 a message. PitClock.Stroke (hourly from PitBottles) at 6h on home maps wakes those colonists if asleep with rest >= 0.5: OS_PitThought_Clockwork (+2). ErrorOnce 81237072.
- Files: Source/PitClock.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 277: the conjunction (phase 2)
- PitStars.Conjunction: 12h on quadrum days 4 and 11 (DayOfQuadrum 3/10), 2+ live Fish_Pit_OrreryCrab, once a dive (mem.conjoined saved): extends mem.blazeUntil by BlazeTicks and sets the Blazing static (light + one-look charting). ErrorOnce 81237073.
- Files: Source/PitStars.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 278: through the dome (phase 2)
- PitStars.Dome: with all 12 charted, 2% per check, once per season (PitLog.domeSeason = year*4+season, saved): a meteorite lump (Plasteel/Uranium 8-15, Gold 10-25), PitLost.Gift, or a spawned Fish_Pit_CometEel, near a diver, with a message. ErrorOnce 81237074.
- Files: Source/PitStars.cs, Source/PitLog.cs, Design/Cesspit.md.

## 2026-12-11, round 279: the ideas list caught up (phase 2, bookkeeping)
- Checked the open ideas against the code headers (PitPost, PitFair, PitMenagerie): 12 had been built in rounds 699-718 but were never struck. Struck each with its round. No code change.
- Files: Design/Cesspit.md.

## 2026-12-11, round 280: old jumbo goes home (phase 2)
- PitMenagerie.JumboHome, on opening the lowest-ID cage with jumbo alive within 8: teleports him in, stuns 60000 (resting), places an OS_PitMenagerieBoard "OLD JUMBO" (minified) and 30-70 silver, OS_PitThought_JumboHome (+4), letter; replaces the cage's normal opening. mem.jumboHome saved. ErrorOnce 81237075.
- Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 281: the escapologist's joke (phase 2)
- PitMenagerie.ShutIn at night: a diver within 1.5 of an opened cage with Fish_Pit_Escapologist within PickReach, 15% a look, once a dive (mem.shutIn saved): stunned 1250 ticks, a little Social joy, message. ErrorOnce 81237076.
- Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 282: the view from the top (phase 2)
- PitFair.BigWheel clears the layer's fog; PitFair.WheelView (from Tick, after PitLog.fairDone) finds the RareNow creature, flood-unfogs at it and messages its location, once a dive (mem.wheelShown saved). ErrorOnce 81237077.
- Files: Source/PitFair.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 283: the whole fair again (phase 2)
- PitFair.Ticket: after PitLog.fairDone, goes go into PitLog.fairAgain (saved); all Goes -> clear, fairRounds++ (saved), PitFair.Again places another minified OS_PitCarouselHorse with a letter (the 4th total mentions a carousel of its own).
- Files: Source/PitFair.cs, Source/PitLog.cs, Design/Cesspit.md.

## 2026-12-11, round 284: postage in tickets (phase 2)
- PitBottles throw: with no clean stamp, an OS_PitFairTicket in the writer's inventory is used (PitBottles.ticketed, saved): reply in 10000-20000 ticks, a punched-ticket line in the reply letter. ErrorOnce 81237078.
- Files: Source/PitBottles.cs, Design/Cesspit.md.

## 2026-12-11, round 285: scenery (phase 2)
- PitStage.Scenery: a diver within House of the stage with a minified Building_PitMenagerieBoard in inventory sells it for 90 silver (x2 for THE SEA SERPENT / THE MERMAID (GENUINE)), once a dive (mem.sceneryBought saved). ErrorOnce 81237079.
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 286: staying with the company (phase 2)
- PitStage.Encore -> Asked: PitLog.encoreTally (saved); at the 3rd encore a Dialog_NodeTree; Join drops inventory, SetFaction(null), DeSpawn, PassToWorld KeepForever, PitLog.joinedCompany (saved reference), OS_PitThought_JoinedCompany (+3) for all colonists; PitStage.Company's letter names them. ErrorOnce 81237080.
- Files: Source/PitStage.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 287: fans forget other games (phase 2, bug fix)
- PitStage.fans (static) could carry pawns from a previous game into a newly loaded one. Added fansGame + FansFor() (clears when Current.Game changes), called from Napkin and Fans. Audited other static Map/Pawn fields in Pit*/Cesspit*: they reset per map.
- Files: Source/PitStage.cs, Design/Cesspit.md.

## 2026-12-11, round 288: the album of misprints (phase 2)
- CompPitStamp.misprint (saved, split, stack, label, Worth x4, inspect); PitPost.Peel at night 20% for designs 0-9. CompUseEffect_PitStamp: misprints go to PitLog.misprints (saved); 10 -> PitPost.MisprintsFull (minified OS_PitStampFrame, letter, OS_PitThought_AlbumFull; PitLog.misprintsFull). PitBottles postage skips misprints.
- Files: Source/PitPost.cs, Source/PitLog.cs, Source/PitBottles.cs, Design/Cesspit.md.

## 2026-12-11, round 289: the look-back pillar (phase 2)
- The last salt voice asks its listener not to look back on the way up (PitLog.lookBackId, saved).
- PitSalt.Ascending, hooked in CesspitDive.SurfaceUp: surfacing with a hostile or manhunter within 15 cells sets PitLog.lookedBackFace; otherwise OS_PitThought_DidntLookBack.
- PitSalt.Face: the next salt cathedral dive spawns a silent new pillar with that diver's face, plus a letter (mem.faceStood). ErrorOnce 81237081-82; next free 81237083.
- Files: Source/PitSalt.cs, Source/CesspitDive.cs, Source/PitLog.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 290: like a dog (phase 2)
- Feeding the man-eater at seven on three menagerie dives running (an early feed resets; PitLog.sevenIds/sevenRuns) makes that diver its friend for good (PitLog.manEaterFriend), with a letter.
- PitMenagerie.Heel (every layer tick): with the friend on the layer, man-eaters drop their manhunt and jog to the friend's side; a caged man-eater let out comes out calm.
- ErrorOnce 81237083-84; next free 81237085.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs, Design/Cesspit.md.

## 2026-12-11, round 291: the key tagged THE MAN-EATER (phase 2)
- PitMenagerie.Shut: from 1250 ticks after the man-eater leaves its cage (mem.manEaterCage/manEaterAt), a keys-carrying diver at that cage, with the man-eater hunting within 14 cells, shuts it back in (removed; once a dive, mem.shutManEater; OS_PitThought_ShutManEater +4).
- OS_PitKeeperKeys description: dropped the mechanics sentence (standing rule).
- ErrorOnce 81237085; next free 81237086.
- Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 292: the candyfloss machine (phase 2)
- New workbench OS_PitCandyflossMachine (gated behind the pit bar in PitBar.Visible_Post via PitFair.FlossMachineDef) with recipe OS_SpinCandyfloss: 4 candyfloss coral -> 2 candyfloss.
- New joy food OS_PitCandyfloss (gluttonous 0.25, taste thought OS_PitThought_Candyfloss +4).
- Art: CesspitArt.py candyflossmachine, candyfloss; looked at both.
- Files: Source/staged/files/Defs/Cesspit.xml, Source/PitBar.cs, Source/PitFair.cs, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitCandyflossMachine.png, Textures/OpenSeas/Cesspit/PitCandyfloss.png, Design/Cesspit.md.

## 2026-12-11, round 293: toffee apples (phase 2)
- Second bill on the candyfloss machine, OS_DipToffeeApples: 2 sugarfish + 10 berries -> 3 OS_PitToffeeApple (joy food, taste thought OS_PitThought_ToffeeApple +3).
- Art: CesspitArt.py toffeeapple; looked at it and darkened it toward red.
- Files: Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitToffeeApple.png, Design/Cesspit.md.

## 2026-12-11, round 294: a bottle down the spring (phase 2)
- Building_PitHotSpring gizmo "Pour a bottle down": takes one beer/liquor from beside the spring into PitLog.springBottles (max 6).
- PitBath.Bobbing: on the next bathhouse dive the first diver at a pool sees the bottles bob up there (mem.bottleBobbed).
- ErrorOnce 81237086-87; next free 81237088.
- Files: Source/PitBath.cs, Source/PitLog.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 295: the hourglass in a raid (phase 2)
- Building_PitHourglass.Turn now also calls Raiders(): hostiles with a Lord lose wounds under an hour old and are stunned 2500 ticks ("where was I going?"), with a letter.
- Struck both hourglass-raid ideas.
- ErrorOnce 81237088; next free 81237089.
- Files: Source/PitClock.cs, Design/Cesspit.md.

## 2026-12-11, round 296: the keeper's ledger (phase 2)
- PitMenagerie.Keys also places OS_PitKeeperLedger; reading it (CompUseEffect_PitKeeperLedger) gives a letter with each board's truth (PitMenagerie.Truths), OS_PitThought_KeeperLedger +2, and sets PitLog.ledgerRead.
- Building_PitMenagerieBoard.GetInspectString shows the ledger's line once read.
- Art: CesspitArt.py keeperledger (looked at it). ErrorOnce 81237089; next free 81237090.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitKeeperLedger.png, Design/Cesspit.md.

## 2026-12-11, round 297: old jumbo's favourite (phase 2)
- Patting old jumbo on 3 separate dives (PitLog.jumboPatIds/jumboPatDives) makes that diver his favourite (PitLog.jumboFriend), with a letter.
- PitMenagerie.Plod: while he and the favourite are on the layer (and he is not stunned), he walks after them.
- ErrorOnce 81237090-91; next free 81237092.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs, Design/Cesspit.md.

## 2026-12-11, round 298: the broom at the bar (phase 2)
- PitMenagerie.BarBroom (hourly, at 6): a ready jumbo broom within a sushi bar's stock radius removes the filth in the bar's room (or radius outdoors) and counts as swept; first-time message (PitLog.broomBarTold).
- ErrorOnce 81237092; next free 81237093.
- Files: Source/PitMenagerie.cs, Source/PitBottles.cs, Source/PitLog.cs, Design/Cesspit.md.

## 2026-12-11, round 299: the pigeon loft, packed for the train (phase 2)
- Thinnest layer (PitLoft.cs) gets its loft step 1115: PitLoft.Basket, at night a basket pika near a diver (2.5, once a dive, mem.packedBy) gives OS_PitPackedBasket (CarryingCapacity x1.3, 30000 ticks).
- ErrorOnce 81237093; next free 81237094.
- Files: Source/PitLoft.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 300: the pigeon loft, the stoop (phase 2)
- PitLoft.Stoop (night): a hunting peregrine marten within 12 of a diver in the open may teleport beside them (1/4 a look); a diver in cover (roofed or an edifice adjacent) balks it within 6 (stun 500). First-time messages per dive (mem.stoopTold/stoopCoverTold).
- ErrorOnce 81237094; next free 81237095.
- Files: Source/PitLoft.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 301: the pigeon loft, the fancier's hour (phase 2)
- PitLoft.Rattle: at 16-17h a diver at the loft (once a dive, mem.cornRattled) calls the loft's day creatures and the homing dodo to it (Goto); OS_PitThought_FanciersHour +3 and joy within 10.
- ErrorOnce 81237095; next free 81237096.
- Files: Source/PitLoft.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 302: the pigeon loft, the homing dodo (phase 2)
- PitLoft.Homing (by day): the first diver within 3 of the homing dodo (once a dive, mem.dodoHomed) clocks in up to 2 fresh race-book birds at once, with a letter.
- ErrorOnce 81237096; next free 81237097.
- Files: Source/PitLoft.cs, Source/PitMapMemory.cs, Design/Cesspit.md.

## 2026-12-11, round 303: the pigeon loft finale, every bird home (phase 2)
- PitLoft.Finale (from ClockIn and Homing): all 16 birds home -> OS_PitThought_EveryBirdHome for the colony, letter, OS_PitRacingClock placed (PitLog.loftDone).
- CompPitRacingClock: at 18h once a day at home, OS_PitThought_RacingClock (+2) within 9.
- Art: CesspitArt.py racingclock (looked at it). ErrorOnce 81237097-98; next free 81237099.
- Files: Source/PitLoft.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitRacingClock.png, Design/Cesspit.md.

## 2026-12-11, round 304: the pit log by place (phase 2)
- Window_PitLog: tabs "Everything" (old text) and "By place" (place list + page with description and creature icons, "?" for unseen, tooltip notes).
- Files: Source/PitLog.cs, Design/Cesspit.md.

## 2026-12-11, round 305: put up for another season (phase 2)
- Building_PicklingCrock: pit fish (Fish_Pit_*) are kept fresh in the brine but never pickled and do not drive the 5-day count; inspect pane lists them.
- Files: Source/PicklingCrock.cs, Design/Cesspit.md.

## 2026-12-11, round 306: the orchard omelette (phase 2)
- New dish OS_PitOrchardOmelette + recipe OS_PitMake_OrchardOmelette (pit eggs, pit sushi counter).
- CompPitOmelette (PitOrchard.cs): 2 days spawned uneaten -> one hatches, a Fish_Pit_Hatchling spawned in water within 25 (or none), message.
- Art: CesspitArt.py orchardomelette (looked at it). ErrorOnce 81237099; next free 81237100.
- Files: Source/PitOrchard.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Dishes/OrchardOmelette.png, Design/Cesspit.md.

## 2026-12-11, round 307: following the pale cook (phase 2)
- PitKitchen.Follow (night, nobody within Meet): a diver within 14 of the pale cook for 4 looks running -> cook gone, lavish plate + sealed jar + recipe card, OS_PitThought_FollowedPaleCook +4, letter (once a dive, mem.cookFollowed).
- ErrorOnce 81237100-101; next free 81237102.
- Files: Source/PitKitchen.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md.

## 2026-12-11, round 308: the keeper's feeding bucket (phase 2)
- Design round 1421. An empty menagerie cage may hold the keeper's feeding bucket (25%, once a game, PitLog.bucketFound). Carrying it, a diver feeds the man-eater from 6 cells instead of 3.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitFeedingBucket), Source/AudioGen/cloud/CesspitArt.py (feedingbucket), Textures/OpenSeas/Cesspit/PitFeedingBucket.png. Compiled clean; ErrorOnce 81237102 used (next free 81237103).

## 2026-12-11, round 309: the peanut-seller's tray (phase 2)
- Design round 1422. An empty menagerie cage may hold the peanut-seller's tray (25%, once a game). Hourly, a colonist carrying it has the peanut crabs in their pack reset to fresh. Struck three already-built menagerie ideas in Cesspit.md.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs, Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitPeanutTray), Source/AudioGen/cloud/CesspitArt.py (peanuttray), Textures/OpenSeas/Cesspit/PitPeanutTray.png. Compiled clean; ErrorOnce 81237103-104 used (next free 81237105).

## 2026-12-11, round 310: the mermaid, again (phase 2)
- Design round 1423. Once ever, a diver carrying the mermaid's scale by a menagerie cage at night meets her again: she takes the scale back and leaves her comb (Beauty 30). +5 thought and a letter.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitMermaidComb, OS_PitThought_MermaidBack), Source/AudioGen/cloud/CesspitArt.py (mermaidcomb), Textures/OpenSeas/Cesspit/PitMermaidComb.png. Compiled clean; ErrorOnce 81237105 used (next free 81237106).

## 2026-12-11, round 311: old jumbo and the peanuts (phase 2)
- Design round 1424. Peanuts thrown to old jumbo count toward his favourite like pats (once a dive). He lies down beside his favourite when they rest or are downed: +3 thought and a message, once a dive.
- Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitThought_JumboLay). Compiled clean; ErrorOnce 81237106 used (next free 81237107).

## 2026-12-11, round 312: one more go round (phase 2)
- Design round 1425. The parade drum carried to the menagerie calls the let-out creatures back (at least six) to walk a ring round the drummer; +3 for everyone on the layer, once a dive. Struck the already-built escapologist's-joke idea.
- Files: Source/PitMenagerie.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitThought_Encore). Compiled clean; ErrorOnce 81237107 used (next free 81237108).

## 2026-12-11, round 313: new boards, painted after (phase 2)
- Design round 1426. After the mermaid or the man-eater has been found, menagerie cages can carry new boards, THE MERMAID (GENUINE, REALLY) and THE MAN-EATER (NO, REALLY), with ledger truths. The sideshow count only uses the original eight boards.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs. Compiled clean.

## 2026-12-11, round 314: parade day (phase 2)
- Design round 1427. The parade drum beaten at home with a steam organ and a carousel horse within 15 cells starts a colony party (game's Party gathering), +4 "parade day" for everyone, at most once a quadrum.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitThought_ParadeDay). Compiled clean; ErrorOnce 81237108-109 used (next free 81237110).

## 2026-12-11, round 315: back in town (phase 2)
- Design round 1428. A year after the last parade the menagerie returns: the finale can run again (no second drum), a letter, and the board BACK BY POPULAR DEMAND joins the draw.
- Files: Source/PitMenagerie.cs, Source/PitLog.cs. Compiled clean; ErrorOnce 81237110 used (next free 81237111).

## 2026-12-11, round 316: the dodgem plate (phase 2)
- Design round 1429. A joke dish at the pit sushi counter from dodgem porcupinefish: bonks about when lying around; eating it gives +3 and a little joy.
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitBumperPlate, OS_PitMake_BumperPlate, OS_PitThought_BumperPlate), Source/AudioGen/cloud/CesspitArt.py (bumperplate), Textures/OpenSeas/Cesspit/Dishes/BumperPlate.png. Compiled clean; ErrorOnce 81237111 used (next free 81237112).

## 2026-12-11, round 317: the top shelf (phase 2)
- Design round 1430. Fair tickets cashed in are counted; the cash-in that reaches 100 gives the top-shelf prize once ever, a boxed carousel horse, with a letter.
- Files: Source/PitFair.cs, Source/PitLog.cs. Compiled clean; ErrorOnce 81237112 used (next free 81237113).

## 2026-12-11, round 318: the weather coming (phase 2)
- Design round 1431. The keeper's telescope with the astronomer's eye (or a star lamp) within 3 cells forecasts tomorrow's weather at 18h and makes it arrive at 6h.
- Files: Source/PitStars.cs, Source/PitLog.cs, Source/PitBottles.cs. Compiled clean; ErrorOnce 81237113 used (next free 81237114).

## 2026-12-11, round 319: carried round (phase 2)
- Design round 1432. A ghost-train ride now teleports the rider (and the olm) 25-45 cells to the far side of the fair; 1 in 4, one of the colony's dead rode beside them (named, +2).
- Files: Source/PitFair.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitThought_GhostBeside). Compiled clean; ErrorOnce 81237114 used (next free 81237115).

## 2026-12-11, round 320: the tail lamp (phase 2)
- Design round 1433. The tail-lamp glowworm, butchered, gives a little red lamp that glows and flares red with a one-time-per-raid message while hostiles threaten its map.
- Files: Source/PitStation.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitTailLamp), Source/AudioGen/cloud/CesspitArt.py (taillamp), Textures/OpenSeas/Cesspit/PitTailLamp.png. Compiled clean; ErrorOnce 81237115 used (next free 81237116).

## 2026-12-11, round 321: a present from everywhere (phase 2)
- Design round 1434. All eight station snow globes in one room at home give, once ever, a ninth globe from the colony itself, +3 for everyone on the map and a letter.
- Files: Source/PitStation.cs, Source/PitBottles.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitThought_GlobeSet). Compiled clean; ErrorOnce 81237116 used (next free 81237117).

## 2026-12-11, round 322: the station cat at home (phase 2)
- Design round 1435. The station cat catches wild rats within 20 cells and, of an evening, sits by any ever-coal on its map.
- Files: Source/PitStation.cs, Source/PitBottles.cs, Source/PitLog.cs. Compiled clean; ErrorOnce 81237117 used (next free 81237118).

## 2026-12-11, round 323: the end of the line (phase 2)
- Design round 1436. The line map near the sushi bar adds a review line (+0.1); after the ninth globe, the map's nameless last circle shows the colony's name.
- Files: Source/PitStation.cs, Source/SushiBar.cs, Source/staged/files/Defs/Cesspit.xml. Compiled clean; ErrorOnce 81237118 used (next free 81237119).

## 2026-12-11, round 324: fires on the shore (phase 2)
- Design round 1437. Keeper's log entries written during a raid at home say "Saw fires on the shore."; the logbook near the sushi bar is read aloud in reviews (+0.1, quotes the last entry).
- Files: Source/PitLighthouse.cs, Source/SushiBar.cs. Compiled clean; ErrorOnce 81237119 used (next free 81237120).

## 2026-12-11, round 325: a candlelit dinner (phase 2)
- Design round 1438. Wick-lights glow (warm glower). Five or more within 2.5 cells of a colonist eating at a table in the evening give "candlelit dinner" (+3).
- Files: Source/PitLighthouse.cs, Source/staged/files/Defs/Cesspit.xml. Compiled clean; ErrorOnce 81237120 used (next free 81237121).

## 2026-12-11, round 326: lost in the fog (phase 2)
- Design round 1439. A lone diver out of foghorn range in the lighthouse fog may get lost (once a dive): teleported 20-40 cells, -1 thought, holding a jar of fog. At home the jar brings Fog weather.
- Files: Source/PitLighthouse.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml (OS_PitFogJar, OS_PitThought_LostInFog), Source/AudioGen/cloud/CesspitArt.py (fogjar), Textures/OpenSeas/Cesspit/PitFogJar.png. Compiled clean; ErrorOnce 81237121-122 used (next free 81237123).

## 2026-12-11, round 327: assistant keeper (phase 2)
- Design round 1440. Trimming the lighthouse wick on three dives makes a diver assistant keeper: they find stairs in fog unaided and the keeper's log names them "Asst. keeper".
- Files: Source/PitLighthouse.cs, Source/PitLog.cs. Compiled clean; ErrorOnce 81237123 used (next free 81237124).

## 2026-12-11, round 328: the home lamp's wick (phase 2)
- Design round 1441. A colonist who trimmed the real lighthouse wick trims the home lighthouse lamp when passing (once a season): for a season its beam reaches 1.5x and dazzles 2x.
- Files: Source/PitLighthouse.cs. Compiled clean.

## 2026-12-11, round 329: a hunter's bait (phase 2)
- Design round 1442. The false light set outdoors at home draws up to two wild non-predator animals an hour to it at night.
- Files: Source/PitLighthouse.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml. Compiled clean; ErrorOnce 81237124 used (next free 81237125).

## 2026-12-11, round 330: in our hand (phase 2)
- Design round 1443. After the lighthouse keeper is relieved, new log entries are written in a colonist's hand (the assistant keeper if any) with colony remarks, and the message names whose hand.
- Files: Source/PitLighthouse.cs. Compiled clean.

## 2026-12-11, round 331: the seafront and a folding deckchair (phase 2)
- Four or more deckchairs together make a seafront (+5 sit thought); 1% a look a deckchair folds up on its sitter (*CLACK*, -1, a little joy, chair fine). Design round 1444.
- Files: Source/PitLido.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 332: first in the pool (phase 2)
- Lido: the first colonist into a pool while the lido is open gets "first in the pool" (+3), a splash and a message, once a dive. Design round 1445.
- Files: Source/PitLido.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 333: stale air after closing (phase 2)
- Lido pools stop counting as air from the closing bell till 8h (unless the gala is won); the bell's message warns. Design round 1446.
- Files: Source/PitLido.cs, Source/PitLandmarks.cs, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 334: everybody out (phase 2)
- The lifeguard's whistle is usable at home: every undrafted colonist in water jogs out to the nearest dry ground. Mechanics paragraph removed from its description. Design round 1447.
- Files: Source/PitLido.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 335: pulled out by the lifeguard (phase 2)
- Once ever, the on-duty lifeguard hauls a badly drowning colonist near the lido into a pool of air: drowning removed, +6 thought, letter. Design round 1448.
- Files: Source/PitLido.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 336: the lifeguard's high chair (phase 2)
- Lido pools get a lifeguard's high chair feature; a diver who climbs it (once a dive) sees and names every hunter on the layer, +2 thought. New feature art (3 variants). Design round 1449.
- Files: Source/PitLido.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/Features/LifeguardChair/, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 337: today's special at the lido cafe (phase 2)
- At 11h one diver orders the cafe's chalked special: bubble wafer (breath refilled), sixpence sundae (silver), ink ripple (+1), knickerbocker gloom (-1). Design round 1450.
- Files: Source/PitLido.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 338: the cafe freezer (phase 2)
- Once ever after 3 board dives, the lido cafe's freezer is left for the divers: a minified unpowered food store where rot runs at a tenth. New art PitCafeFreezer. Design round 1451.
- Files: Source/PitLido.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitCafeFreezer.png, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 339: out before closing (phase 2)
- Surfacing out of the lido before the closing bell gives the party "out before closing" (+1) and a message. Design round 1452.
- Files: Source/PitLido.cs, Source/CesspitDive.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 340: a lit path (phase 2)
- At night, walking past outdoor wick-lights with 4+ separate ones within 8 cells gives "a lit path" (+2). Design round 1453.
- Files: Source/PitLighthouse.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 341: a fire from the sun (phase 2)
- Lens glass is usable at home under a bright clear sky, once a day: fills the nearest fire building within 12 cells with fuel. Description trimmed. Design round 1454.
- Files: Source/PitLighthouse.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 342: the log corrects itself (phase 2)
- 20% of lighthouse step counts are miscounted by 1-3; the keeper's log corrects the number itself, with a message and a struck-out log entry. Design round 1455.
- Files: Source/PitLighthouse.cs, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 343: hold the train (phase 2)
- At the station, a whistle razorfish beside a diver in the train hour holds the train an extra hour; late divers on a platform see it or ride it. Design round 1456.
- Files: Source/PitStation.cs, Source/PitMapMemory.cs, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 344: return to sender (phase 2)
- A lost station trunk brought to the post office's pigeonholes by day is handed in for 40-90 silver and "returned lost luggage" (+3). Trunk description trimmed. Design round 1457.
- Files: Source/PitPost.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-11, round 345: the night mail (phase 2)
- A second signal gurnard turned green brings the night mail through the station an hour later: letter, +3 for divers on platforms, a mailbag thrown off. Design round 1458.
- Files: Source/PitStation.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 346: eel bars (phase 2)
- Bars eels butcher into eel bars; 4+ in a prisoner's room at home make prison breaks 3x slower to start (Harmony postfix). New art PitEelBar. Design round 1459.
- Files: Source/PitMenagerie.cs, Source/PitKeepsakes.cs, Source/Main.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitEelBar.png, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 347: the escapologist's ink (phase 2)
- Escapologist octopus butchers into escapologist's ink; a colonist carrying it slips free once when an enemy tries to carry them off (Harmony prefix on TryStartCarry). New art PitEscapeInk. Design round 1460.
- Files: Source/PitMenagerie.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitEscapeInk.png, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 348: a sit by the gala cup (phase 2)
- Deckchairs in a room with the gala cup give "a sit by the gala cup" (+6). Design round 1461.
- Files: Source/PitLido.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 349: verrucas (phase 2)
- 15% on a diver's first step into a lido pool each dive: a permanent tiny-pain verruca that only a chlorine goby cleans. Struck seven built lido idea lines. Design round 1462.
- Files: Source/PitLido.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 350: the turnstile's coin box (phase 2)
- Turnstile caecilians butcher into a coin box that drops 3-9 silver every two days wherever it sits. New art PitCoinBox. Design round 1463.
- Files: Source/PitLido.cs, Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitCoinBox.png, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 351: the lido scoreboard (phase 2)
- Board-dive scores remembered forever: personal bests and the lido record, with messages and "a personal best" (+3). Design round 1464.
- Files: Source/PitLido.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 352: the ticket machine (phase 2)
- At the lido turnstile, a ticketless diver with 10 silver pays and gets two platform tickets printed: one punched to go through, one kept for the station. Design round 1465.
- Files: Source/PitLido.cs, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 353: the gold cup (phase 2)
- Second diving gala at 16 board dives against a team of seals: letter, +6 for every colonist, gold cup (new art PitGalaGoldCup). Design round 1466.
- Files: Source/PitLido.cs, Source/PitLog.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/CesspitArt.py, Textures/OpenSeas/Cesspit/PitGalaGoldCup.png, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 354: the till's lucky number (phase 2)
- The store's till at home now and then (once a season at most) rings up a colonist's age: "the till rang up my age" (+4). Struck six built store idea lines. Design round 1467.
- Files: Source/PitStore.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 355: moonlit gardens (phase 2)
- Plants within 5 cells of a piece of the moon keep growing at night (Harmony postfix on Plant.Resting). Struck eleven built planetarium idea lines. Design round 1468.
- Files: Source/PitPlanetarium.cs, Source/Main.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 356: thank you (phase 2)
- The planetarium show's voice sometimes misnames a seen constellation; a diver who has looked up before corrects it and gets +2. Design round 1469.
- Files: Source/PitPlanetarium.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 357: the planetarium matinee (phase 2)
- At 14h once a dive the usher pineconefish sit for a daytime show; divers among them are applauded (OS_PitThought_Matinee +2) with a message.
- Files: Source/PitPlanetarium.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 358: dreaming in the tip-up seats (phase 2)
- A diver napping in a planetarium seat dreams an unseen constellation, which counts as seen (and can trigger the twenty-fifth).
- Files: Source/PitPlanetarium.cs, Design/Cesspit.md. Compiled clean.

## 2026-12-12, round 359: item descriptions cleaned (phase 2)
- 982 ThingDef descriptions rewritten as one short flavour paragraph (mechanics, catalogue detail and "Found nowhere but" tails removed); XML validated.
- Files: Source/staged/files/Defs/*.xml, Defs/CareyLoot.xml, Defs/OceanFavor.xml, Defs/StormGull.xml, Source/cloud-build.sh, Design/Cesspit.md.

## 2026-12-12, round 360: the store's loyalty card (phase 2, parallel batch)
- Design round 1473. A diver who rides an escalator in the drowned department store with no card is handed a loyalty card (OS_PitLoyaltyCard) at the bottom by a price-tag butterflyfish, their name already on it.
- Files: Source/PitStore.cs (Stamp, Redeem, CardOn, CompPitLoyalty), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Store.py, Textures/OpenSeas/Cesspit/PitLoyaltyCard.png. Compiled clean.

## 2026-12-12, round 361: up the hatbox tower (phase 2, parallel batch)
- Design round 1474. By day a diver who keeps beside a hatbox lamp shell for three looks climbs the tower the shells have stacked themselves into, up to the chandeliers, once a dive: the store's fog clears, and the message counts the floorwalker crocodiles and escalators seen from the top (OS_PitThought_HatboxTower, +2).
- Files: Source/PitStore.cs (Tower), Source/PitMapMemory.cs (towerNear, towerSeen), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 362: a column about the cesspit (phase 2, parallel batch)
- Design round 1475. A reviewer who wrote ahead for a rare cesspit creature's dish, was served it and gave four stars or more also prints a column about the cesspit itself, in their review letter.
- Files: Source/Reviewers.cs (Column), Source/PitPilgrims.cs (Reader, Column), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 363: a pearl in the dish of the house (phase 2, parallel batch)
- Design round 1476. A diner served the bar's dish of the house now and then finds a sea pearl in it (4%, or 16% when the fish is an oyster, clam, mussel or pearl creature): a cry over their head, a message, the pearl goes home in their pack and the review is a star better.
- Files: Source/SushiBar.cs (PearlInSoup, pearlsFound). Compiled clean.

## 2026-12-12, round 364: the meteor shower (phase 2, parallel batch)
- Design round 1477. Once a season the first night hour a dive spends in the drowned planetarium becomes a meteor shower: six meteor arrow worms fly in across the dome, every diver makes a wish at once (an inspiration where one is free) and has a night of shooting stars (OS_PitThought_MeteorShower, +4, three days), and a letter names who wished.
- Files: Source/PitPlanetarium.cs (Shower, Wish), Source/PitLog.cs (showerSeason), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 365: spinning the globe (phase 2, parallel batch)
- Design round 1478. The celestial globe of the sky that never was has a Spin the globe gizmo: a chosen colonist goes, spins it and stops it with a finger, once a day each (JobDriver_PitSpinGlobe).
- Files: Source/PitPlanetarium.cs (Fortune, Building_PitNeverGlobe gizmo, JobDriver_PitSpinGlobe), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 366: the little gold chairs (phase 2, parallel batch)
- Design round 1479. Rows of little gold chairs (OS_PitFeature_GoldChair) now stand along the drowned ballroom's walls.
- Files: Source/PitBallroom.cs, Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Ballroom.py, Textures/OpenSeas/Cesspit/Features/GoldChair/. Compiled clean.

## 2026-12-12, round 367: the band behind the last mirror (phase 2, parallel batch)
- Design round 1480. A diver who has had their reflection in a gilt mirror can feel behind its frame; the band is always behind the last mirror tried, which swings open, and the band (OS_PitFeature_DrownedBand, three sardines with a double bass, a cornet and a drum) comes out onto the floor.
- Files: Source/PitBallroom.cs (CardDance), Source/PitMapMemory.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Ballroom.py, Textures/OpenSeas/Cesspit/Features/DrownedBand/. Compiled clean.

## 2026-12-12, round 368: crossing beams and a lost trader (phase 2, parallel batch)
- Design round 1481. At home a hostile caught in one lighthouse lamp's sweep while standing in another lamp's reach is caught where the beams cross and dazzled twice as long.
- Files: Source/PitLighthouse.cs (Building_PitLighthouseLamp: Cross, Ship, shipAt). Compiled clean.

## 2026-12-12, round 369: the cat at the front door, PLATFORM 9 (phase 2, parallel batch)
- Design round 1482. On a station dive, in the hour before the train, the station cat at home goes and sits just inside the colony's front door for a couple of hours, and a message gives the train's hour.
- Files: Source/PitStation.cs (Door, FrontDoor, CatBoard), Source/PitMapMemory.cs (catWaited), Source/PitLog.cs (catBoard), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 370: the crystal ribbons dance (phase 2, parallel batch)
- Design round 1483. On the cesspit's own sea, on dry evenings, the crystal ribbons gather in the crystal water and swim round each other in a slow ring with pale gold glints and a glassy shimmer (OS_Pit_RibbonShimmer).
- Files: Source/PitRibbons.cs (new), Source/PitHunt.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitSurfaceAudio.py, Sounds/OpenSeas/Cesspit/RibbonShimmer1-3.wav. Compiled clean.

## 2026-12-12, round 371: the fish write in light (phase 2, parallel batch)
- Design round 1484. On sea-fire nights everything moving through the crystal water leaves a blue glow sized to its body, fish and animals as well as colonists, so a shoal bolting from a wader lights up all at once; a colonist who watches three or more fish from the sand is glad of it (OS_PitThought_SeaFireFish, +2).
- Files: Source/PitSeaFire.cs (PitSeaFireTrail), Source/PitBoil.cs, Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 372: the striped windbreak (phase 2, parallel batch)
- Design round 1485. A deckchair plaice butchered that leaves no deckchair may leave a rolled striped windbreak instead: three panels (OS_PitWindbreak) that block the wind like a wall.
- Files: Source/PitLido.cs (Plaice, Building_PitWindbreak), Source/PitKeepsakes.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Lido.py, Textures/OpenSeas/Cesspit/PitWindbreak_*.png. Compiled clean.

## 2026-12-12, round 373: changing huts and the striped costume (phase 2, parallel batch)
- Design round 1486. Each pool at the drowned lido now has a striped changing hut beside it (OS_PitFeature_ChangingHut).
- Files: Source/PitLido.cs (Huts, ChangeBack, InCostume), Source/PitMapMemory.cs (hutChanged), Source/PitMenagerie.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Lido.py, Textures/OpenSeas/Cesspit/PitBathingCostume.png, Worn/, Features/ChangingHut/. Compiled clean.

## 2026-12-12, round 374: tumbled by the tumble sea snake (phase 2, parallel batch 2)
- Design round 1487. A hunting tumble sea snake that reaches a standing diver does not bite: it wraps them and rolls them across the lino like washing in a dryer and lets go five to nine cells away.
- Files: Source/PitLaunderette.cs (Tumble, Landing), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 375: a pair when they're low (phase 2, parallel batch 2)
- Design round 1488. When a colonist on the sock drawer's map has a minor break, now and then someone awake takes a pair from the drawer and brings it to them; they put the socks on and the break passes, at most once a day a drawer (OS_PitThought_SocksWhenLow, +3; the giver +2)..
- Files: Source/PitLaunderette.cs (Building_PitSockDrawer: Comfort, Minor, lastComfort), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 376: the truant (phase 2, parallel batch 2)
- Design round 1489. When the register is called at nine one name is never answered, the truant clownfish's, and it is marked absent.
- Files: Source/PitSchool.cs (Truant), Source/PitMapMemory.cs (truantAbsent, truantFound), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 377: the school photograph (phase 2, parallel batch 2)
- Design round 1490. At ten, on a dive when the register was called, the whole school sits for its photograph in the playground with the divers, before a camera with nobody under its cloth.
- Files: Source/PitSchool.cs (Building_PitSchoolPhoto, Photograph), Source/PitLog.cs (schoolPhoto, photoIds, photoNames), Source/PitMapMemory.cs (photoDay), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_School.py, Textures/OpenSeas/Cesspit/PitSchoolPhoto.png. Compiled clean.

## 2026-12-12, round 378: the claw machine (phase 2, parallel batch 2)
- Design round 1491. At the start of a toyshop dive a claw machine (OS_PitFeature_ClawMachine) stands by a wall near the fortune machine.
- Files: Source/PitToyshop.cs (ClawMachine, Spend), Source/PitMapMemory.cs (clawPlaced, clawNear, clawGoes, clawWon), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Toyshop.py, Textures/OpenSeas/Cesspit/Features/ClawMachine/. Compiled clean.

## 2026-12-12, round 379: the puppet's strings (phase 2, parallel batch 2)
- Design round 1492. At night a puppet chameleon that comes up behind a diver begins to copy them, a step behind, once a dive each.
- Files: Source/PitToyshop.cs (Puppet), Source/PitMapMemory.cs (puppetOn, puppetSince, puppeted), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 380: skates at home (phase 2, parallel batch 2)
- Design round 1493. A pair of rink skates brought home can be laced up: the colonist goes round and round the room holding on to the furniture (OS_PitThought_SkatedAtHome, +2, or +4 skating under the rink's little mirrorball in the same room), once a day each; the skates are kept.
- Files: Source/PitRink.cs (CompUseEffect_PitRinkSkates), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 381: deckchairs, twopence (phase 2, parallel batch 2)
- Design round 1494. By day a diver who stands about among the folding chairs round the drowned park's bandstand is hired a deckchair by an attendant nobody sees, once a dive: a sit facing the band, a little rest, a ticket in their pocket (OS_PitDeckchairTicket; OS_PitThought_Deckchair, +2), and the tune Deckchairs, Twopence if the colony has not heard it.
- Files: Source/PitBandstand.cs (Deckchairs, Playable, Known), Source/PitMapMemory.cs (deckNear, deckchairFor), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_RinkPark.py, Textures/OpenSeas/Cesspit/PitDeckchairTicket.png. Compiled clean.

## 2026-12-12, round 382: the loaves that never stop rising (phase 2, parallel batch 2)
- Design round 1495. An oven a diver has opened in the drowned bakery goes on rising with its door open: an hour later the dough heaves out over the hearth, and every hour after for the rest of the dive, shoving everything within reach three cells back, hunters too (stunned), only the great ones holding their place (OS_PitThought_PushedByDough, +1).
- Files: Source/PitBakery.cs (Rising, Spill), Source/PitMapMemory.cs (ovenRising), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 383: a taste from the ladle (phase 2, parallel batch 2)
- Design round 1496. By day a ladle shoveler in the drowned kitchen that comes near a diver, once a dive each, paddles out of the great pots and holds up its full bill for a taste, one of eight (old brown stock, custard too hot, gravy with the sea under it...): a little food and cooking practice (OS_PitThought_TasteFromTheLadle, +3).
- Files: Source/PitKitchen.cs (Shovelers, Tastes), Source/PitMapMemory.cs (ladleTasted, potPutRight), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 384: choosing the reel (phase 2, parallel batch 2)
- Design round 1497. A row of the drowned cinema's seats now shows what is on the screen, the reel asked for and how many of the sixteen films the colony has seen, and has a Choose the next reel button (the films not yet seen are marked).
- Files: Source/PitCinema.cs (CompPitCinemaScreen), Source/PitMapMemory.cs (reelWanted), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 385: the house (theatre fix) (phase 2, parallel batch 2)
- Design round 1498. A downed creature or one out hunting no longer counts in the drowned theatre's house (a hunting understudy could make a standing ovation and call for an encore).
- Files: Source/PitStage.cs (InTheHouse, CompPitStageHouse), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 386: a star lost (phase 2, parallel batch 2)
- Design round 1499. A named sushi bar that loses a whole star under its name now says so quietly, and its paid staff take it to heart (OS_Bar_StarLost, -3); win the star back within a season and the chime plays with a message of its own and the staff are proud (OS_Bar_StarWonBack, +4, five days).
- Files: Source/SushiBar.cs (StarCheck, StaffMemory, starLostFrom, starLostTick), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 387: wet floor (phase 2, parallel batch 2)
- Design round 1500. For an hour after the mop and bucket clears filth from a bar's ring the floor is wet, and the bucket stands with a yellow folding wet-floor sign and a puddle (MopBucket_Wet).
- Files: Source/SushiBar.cs (wetUntil, WetFloor, Building_MopBucket), Source/staged/files/Defs/Cooking.xml, Cesspit.xml, Source/AudioGen/cloud/PitArt_SushiBar.py, Textures/OpenSeas/Cooking/MopBucket_Wet.png. Compiled clean.

## 2026-12-12, round 388: the bar's descriptions, second pass (phase 2, parallel batch 2)
- Design round 1501. 41 sushi bar items in Cooking.xml whose short descriptions still explained what they did at the bar (seat cells, six cells, a tenth more, half a star, keeps N days, prices to traders) were rewritten as flavour only, the last of the description cleanup..
- Files: Source/staged/files/Defs/Cooking.xml. Compiled clean.

## 2026-12-12, round 389: through the keyhole at home (phase 2, parallel batch 3)
- Design round 1502. A room key from the drowned hotel can be used at home: the colonist looks through the keyhole on the fob into one of the rooms the colony holds the key to, a little later than when it was first seen (the bath gone cold, the letter finished with their own name on the envelope, the clocks at home time), a quiet pleasure (OS_PitThought_ThroughTheKeyhole, +2), or -1 for the three rooms that look back.
- Files: Source/PitHotel.cs (HomeRooms, CompUseEffect_PitRoomKey), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 390: closed for the season (phase 2, parallel batch 3)
- Design round 1503. After check-out a diver could still ring a desk bell at night and set the do-not-disturb cassowary hunting, though the letter says nothing there will hunt again.
- Files: Source/PitHotel.cs (Closed), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 391: the Last Suit only at the end (phase 2, parallel batch 3)
- Design round 1504. The Last Suit could come off the rail at an ordinary fitting or be hung up by the bolt merino, spoiling the drowned tailor's finale.
- Files: Source/PitTailor.cs (Fittable, Known). Compiled clean.

## 2026-12-12, round 392: a thimble to keep (phase 2, parallel batch 3)
- Design round 1505. The thimble chinchilla's thimble is now a real thimble (OS_PitShopThimble) that goes straight onto the diver's finger; at home it helps a little with handwork, and on later dives the needle hornet will not start after anyone who has one..
- Files: Source/PitTailor.cs (HasThimble, Thimbled), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_Tailor.py, Textures/OpenSeas/Cesspit/PitShopThimble.png. Compiled clean.

## 2026-12-12, round 393: the mermaid's ring (phase 2, parallel batch 3)
- Design round 1506. The mermaid's scale can be set in silver at a smithy as a ring for the right hand (OS_PitMermaidRing): an hour more air in the cesspit, and at home whoever sleeps wearing it dreams of the mermaid, as if the scale were in the room.
- Files: Source/PitMenagerie.cs (Rings), Source/PitBottles.cs, Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_MenagerieFair.py, Textures/OpenSeas/Cesspit/PitMermaidRing.png. Compiled clean.

## 2026-12-12, round 394: test your strength (phase 2, parallel batch 3)
- Design round 1507. Each dive a strongman's bell (OS_PitFeature_HighStriker) goes up on the drowned fairground near a carousel horse.
- Files: Source/PitFair.cs (StrikerUp, Strength, Strongman, Ticket), Source/PitMapMemory.cs (strongman), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_MenagerieFair.py, Textures/OpenSeas/Cesspit/Features/HighStriker.png. Compiled clean.

## 2026-12-12, round 395: warm wax and wax flowers (phase 2, parallel batch 3)
- Design round 1508. By day a diver who comes close to a drip mealybug in the drowned waxworks holds out their cold hands and the mealybugs let fall warm wax over them until both are gloved in it (OS_PitThought_WarmWaxHands, +2; a little less cold), once a dive each; the drops that missed have set on the carpet into a wax flower, which the diver picks up (OS_PitWaxFlower)..
- Files: Source/PitWaxworks.cs (Drip), Source/PitMapMemory.cs (dripBy), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_NurseryWaxworks.py, Textures/OpenSeas/Cesspit/PitWaxFlower.png. Compiled clean.

## 2026-12-12, round 396: the lullaby pipefish's tune (phase 2, parallel batch 3)
- Design round 1509. At night a diver who comes near a lullaby pipefish in the drowned nursery hears it humming the tune the cradles rock to and hums along for the rest of the dive: they rock a cradle sooner, and their lullaby, from a cradle or the rocking horse, carries further and puts more of the layer to sleep..
- Files: Source/PitNursery.cs (Tune, Lullaby), Source/PitMapMemory.cs (tuneHeard, toldTune). Compiled clean.

## 2026-12-12, round 397: saved seed, and the whole tray (phase 2, parallel batch 3)
- Design round 1510. When the sixteenth packet comes up in the seed tray at home a letter comes, The whole tray, and everyone is glad (OS_PitThought_WholeTrayUp, +3).
- Files: Source/PitGreenhouse.cs (Building_PitSeedTray.Again, SaveAdvice), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 398: the brood oviraptor sits on the eggs (phase 2, parallel batch 3)
- Design round 1511. By night a wild brood oviraptor walks to pit eggs lying on the egg orchard's floor and settles over them, feathered arms spread; divers who see it are touched (OS_PitThought_OviraptorBrooding, +2).
- Files: Source/PitOrchard.cs (Brood, Sit, Robbed, Hatch), Source/PitMapMemory.cs (brooding, toldBrood), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 399: the archivist's page (phase 2, parallel batch 3)
- Design round 1512. In the drowned library, once a diver has stood at an unread shelf a while, a calm archivist orangutan walks over with its armful of fallen books and holds out a book open at the right page: the shelf is read on the spot, by any diver who can read at all (OS_PitThought_ArchivistsPage, +4), once a visit.
- Files: Source/PitLibrary.cs (FindArchivist, Fetch), Source/PitInkMarks.cs, Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 400: the docent's tour (phase 2, parallel batch 3)
- Design round 1513. By day in the upturned aquarium a diver who keeps beside a calm docent for a while is taken round: a letter gives the labels on three tanks, and the docent leads them to the last and shows them the cracks in the glass, so for the rest of the dive their breath comes back twice as fast against the dry tanks (OS_PitThought_DocentsTour, +3), once a dive.
- Files: Source/PitAquarium.cs (Tour, Walk), Source/PitMapMemory.cs (toured), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 401: stars on the ledger (phase 2, parallel batch 3)
- Design round 1514. The bar ledger's reputation figure now has the bar's own gold stars drawn under it, the same as under its name on the map, with a caption of the points still wanted for the next half star; the reputation gauge says the same, with a faint gold tick where the next half star is won..
- Files: Source/SushiBar.cs (PointsToNextHalf, Dialog_BarLedger.RepChip, BarMap.PaintedStars), Source/BarStyle.cs. Compiled clean.

## 2026-12-12, round 402: the bowl says how full (phase 2, parallel batch 3)
- Design round 1515. The snack bowl knows its bar: selected, it says how many portions of bar snacks are in reach and when they run low, and with none it is drawn empty (SnackBowl_Empty).
- Files: Source/SushiBar.cs (SnacksInReach, Building_SnackBowl), Source/staged/files/Defs/Cooking.xml, Source/AudioGen/cloud/PitArt_SushiBar.py, Textures/OpenSeas/Cooking/SnackBowl_Empty.png. Compiled clean.

## 2026-12-12, round 403: the Last Prescription and the Last Customer only at the end (phase 2, parallel batch 4)
- Design round 1516. At the drowned chemist's and barber's the finale's own entry could come up early, at the bell or the apothecary anteater, at a chair or at Next!, and count toward the finale.
- Files: Source/PitChemist.cs, Source/PitBarber.cs. Compiled clean.

## 2026-12-12, round 404: the finale's own entry only at the end, eighteen more layers (phase 2, parallel batch 4)
- Design round 1517. The same bug in eighteen more layers (apiary, boatyard, brewery, canal, dairy, exchange, fire station, garage, hospital, lanes, mill, pawnshop, pottery, ropewalk, smithy, town hall, waxworks, weather station): each list's last entry belongs to the finale, and now only the ordinary ones are picked, the finale fires when those are all done and then adds its own.
- Files: Source/PitApiary.cs, PitBoatyard.cs, PitBrewery.cs, PitCanal.cs, PitDairy.cs, PitExchange.cs, PitFireStation.cs, PitGarage.cs, PitHospital.cs, PitLanes.cs, PitMill.cs, PitPawnshop.cs, PitPottery.cs, PitRopewalk.cs, PitSmithy.cs, PitTownHall.cs, PitWaxworks.cs, PitWeather.cs. Compiled clean.

## 2026-12-12, round 405: pull the nails (phase 2, parallel batch 4)
- Design round 1518. By night a diver clanking about in a farrier rattlesnake's hot shoe who comes by a tongs dobsonfly in the drowned smithy has the shoe drawn off, nail by nail, and walks quietly again (OS_PitThought_NailsPulled, +2).
- Files: Source/PitSmithy.cs, Source/PitMapMemory.cs (nailsShown), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 406: cut loose (phase 2, parallel batch 4)
- Design round 1519. A diver wound up in the ropemaker python's yarn in the drowned ropewalk can be cut loose by a friend standing by, once the yarn has held a little while; the freed diver thinks the better of them for it (OS_PitThought_CutMeLoose, opinion +8)..
- Files: Source/PitRopewalk.cs, Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 407: call waiting (phase 2, parallel batch 4)
- Design round 1520. A diver whose line at the drowned telephone exchange is still engaged after putting a call through, who stays at the switchboard a while, hears the pips of a second call waiting and puts that one through too, once a dive each, a call the colony has not put through yet (OS_PitThought_CallWaiting, +2)..
- Files: Source/PitExchange.cs (CallWaiting), Source/PitMapMemory.cs (waitNear, waited), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 408: points of order (phase 2, parallel batch 4)
- Design round 1521. After a motion in the drowned town hall to adjourn the hunt has fallen, a minute secretary bird may raise a point of order, once a dive: members not present in the chamber may not vote, so the vote is taken again with only the hunters near; if the ayes have it every hunter on the layer is adjourned (OS_PitThought_PointOfOrder, +2), and the minutes read it back.
- Files: Source/PitTownHall.cs (PointOfOrder), Source/PitMapMemory.cs (pointOfOrder), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 409: the wrecks' tenants (phase 2, parallel batch 4)
- Design round 1522. On the ship graveyard what a diver salvages now depends on who lives in the wreck: a wreck conger near the timber takes their arm and holds them, and they find nothing (OS_PitThought_HandInTheHold, -3); a goliath grouper close by booms, and the salvage is doubled.
- Files: Source/PitGraveyard.cs, Source/PitMapMemory.cs (graveSearched, graveFound), Source/staged/files/Defs/Cesspit.xml. Compiled clean.

## 2026-12-12, round 410: the station stove and the last tea of the watch (phase 2, parallel batch 4)
- Design round 1523. A cold iron stove (OS_PitFeature_StationStove) stands in the drowned fire station's watch room.
- Files: Source/PitFireStation.cs, Source/PitMapMemory.cs (stovePlaced, stoveLitUntil, stoveTea), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_GraveyardFireStation.py, Textures/OpenSeas/Cesspit/Features/StationStove/. Compiled clean.

## 2026-12-12, round 411: A pot of their own (phase 2, parallel batch 4)
- Design round 1524. A diver who has fired a pot this dive, is still centred from a throwing genet (OS_PitCentred) and is still at the bottle kiln sits down at the little kick wheel and throws a pot of their own, once ever per colonist (PitLog.potsThrown).
- Files: Source/PitPottery.cs, Source/PitLog.cs, Defs Pending_PotteryMill.xml, Cesspit.xml, PitArt_PotteryMill.py, Textures/OpenSeas/Cesspit/PitThumbPot.png Compiled clean.

## 2026-12-12, round 412: Sweepings (phase 2, parallel batch 4)
- Design round 1525. Every time a diver grinds a sack at the millstones (the one at the stones, and the second the harvest mouse turns), they sweep what is left in the trough into a twist of brown paper and take it home: OS_PitMillSweepings.
- Files: Source/PitMill.cs, Defs Pending_PotteryMill.xml, Cesspit.xml, PitArt_PotteryMill.py, Textures/OpenSeas/Cesspit/PitMillSweepings.png, PitMillLoaf.png Compiled clean.

## 2026-12-12, round 413: honey at the bar (phase 2, parallel batch 4)
- Design round 1526. A diver who opens a jar at the drowned apiary's skeps now brings up what was left in it, lime honey (OS_PitLimeHoney).
- Files: Source/PitApiary.cs (BringHoney, Drizzle), Source/SushiBar.cs (one hook), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_BreweryDairyApiary.py, Textures/OpenSeas/Cesspit/PitLimeHoney.png. Compiled clean.

## 2026-12-12, round 414: the drowned best (phase 2, parallel batch 4)
- Design round 1527. The firkin a cask bowerbird rolls up to a diver in the drowned brewery is now the brewery's own best bitter, three excellent bottles of the drowned best (OS_PitDrownedBest).
- Files: Source/PitBrewery.cs (Roll), Source/Integration.cs (BarDrinks), Source/staged/files/Defs/Cesspit.xml, Source/AudioGen/cloud/PitArt_BreweryDairyApiary.py, Textures/OpenSeas/Cesspit/PitDrownedBest.png. Compiled clean.

## 2026-12-12, round 415: dry snacks only (phase 2, parallel batch 4)
- Design round 1528. The menu's drinks and sides have a new tick to keep the drinks for the plate, so bar snacks go out dry.
- Files: Source/SushiBar.cs (snacksDry, BarSnack). Compiled clean.

## 2026-12-12, round 416: a second round (phase 2, parallel batch 4)
- Design round 1529. A seated diner who had a drink with their snack, and is still waiting long after, orders one more of the same, pays there and then, and is a little merrier for it (a quarter star); if it has run out they go without.
- Files: Source/SushiBar.cs (SecondRound, JobDriver_DineAtBar). Compiled clean.

## 2026-12-12, round 417: the remedy, as required (phase 2, parallel batch 5)
- Design round 1530. The little blue bottles from the drowned chemist's shop (OS_PitRemedy) were a food only the starving would eat.
- Files: Source/PitChemist.cs, Defs Cesspit.xml (OS_PitRemedy), Pending_ChemistHospital.xml Compiled clean.

## 2026-12-12, round 418: lost property (phase 2, parallel batch 5)
- Design round 1531. By day, a diver near a bedpan spoonbill, once a dive each, watches it sweep its enamel bill under a ward bed and bring out something a patient left behind, one of fifteen (PitHospital.LeftBehind), with a label for a bed across the ward.
- Files: Source/PitHospital.cs, Source/PitMapMemory.cs, Defs Pending_ChemistHospital.xml Compiled clean.

## 2026-12-12, round 419: a second chair for the regulars (phase 2, parallel batch 5)
- Design round 1532. The drowned barber's shop remembers who comes back: the third dive a colonist has a haircut there, a brass plate with their name turns up on the back of the second chair along, and OS_PitThought_BarberRegular (+2).
- Files: Source/PitBarber.cs, Source/PitLog.cs, Defs Pending_BarberStudio.xml Compiled clean.

## 2026-12-12, round 420: home in the tray (phase 2, parallel batch 5)
- Design round 1533. At night, a darkroom mole near a diver with no photograph for it to fix goes along a developing tray, and the picture that comes up is home, right now, once a dive each: the time of day and the weather, and one colonist doing whatever they are doing, or the empty colony waiting (OS_PitThought_HomeInTheTray, +2).
- Files: Source/PitStudio.cs, Source/PitMapMemory.cs, Defs Pending_BarberStudio.xml Compiled clean.

## 2026-12-12, round 421: the steam box (phase 2, parallel batch 5)
- Design round 1534. In the drowned boatyard shed the steam box (OS_PitFeature_SteamBox) stands near a slipway, still steaming though the fire under its boiler went out the night the water came.
- Files: Source/PitBoatyard.cs, Source/PitMapMemory.cs, Defs Pending_BoatyardCanal.xml, PitArt_BoatyardCanal.py, Textures/OpenSeas/Cesspit/Features/SteamBox/ Compiled clean.

## 2026-12-12, round 422: washed up at the lock gates (phase 2, parallel batch 5)
- Design round 1535. The canal counts how often the paddle shoebill drags each diver under in a dive, and the third time the rush of the sluice tears them out of its bill and washes them up by the nearest lock gate, once a dive each.
- Files: Source/PitCanal.cs, Source/PitMapMemory.cs Compiled clean.

## 2026-12-12, round 423: the seven-ten split (phase 2, parallel batch 5)
- Design round 1536. Two tenpin cranes left standing four to nine cells apart in the drowned bowling alley are a seven-ten split, and a diver who stands in the gap between them makes the impossible spare, once a dive each: a little recreation, OS_PitThought_SevenTen (+3), and luck for the rest of the dive, the strike Cape buffalo going past them even when they stand still.
- Files: Source/PitLanes.cs, Source/PitMapMemory.cs, Defs Pending_GarageLanes.xml Compiled clean.

## 2026-12-12, round 424: a loose wheel (phase 2, parallel batch 5)
- Design round 1537. A spanner kea close by a hunting tow-truck leopard in the drowned motor garage loosens its wheel, once a dive each kea: OS_PitLooseWheel for a while, so it drags on one side and turns slowly, and while the wheel is loose it cannot tow a downed diver; it takes hold, goes round in a slow circle and lets go.
- Files: Source/PitGarage.cs, Source/PitMapMemory.cs, Defs Pending_GarageLanes.xml Compiled clean.

## 2026-12-12, round 425: the night bell (phase 2, parallel batch 5)
- Design round 1538. At night, once a dive, when the broker skua is hunting a diver out on the boards while another diver stands at a pawn counter, the one at the counter pulls the bell-pull for after-hours pledges.
- Files: Source/PitPawnshop.cs, Source/PitMapMemory.cs, Source/PitHunt.cs, Defs Pending_PawnshopWeather.xml Compiled clean.

## 2026-12-12, round 426: a shower from a cloud alpaca (phase 2, parallel batch 5)
- Design round 1539. Once a dive, a cloud alpaca with a diver in its mist and something hunting close by rains: every diver near it is a little rested and has OS_PitThought_CloudShower (+2), and every hunter near it loses the scent and will not start a hunt for a while (PitWeather.RainedOff).
- Files: Source/PitWeather.cs, Source/PitMapMemory.cs, Source/PitHunt.cs, Defs Pending_PawnshopWeather.xml Compiled clean.

## 2026-12-12, round 427: word home (phase 2, parallel batch 5)
- Design round 1540. The first time in a dive that a basket pika packs a diver's pack, it also takes a page torn from the race book with a short note in the diver's hand, and the note turns up folded on a windowsill at the colony: every colonist at home has OS_PitThought_WordFromTheLoft (+3), and the diver "sent word home" (+2).
- Files: Source/PitLoft.cs, Source/PitMapMemory.cs, Defs Pending_LoftPrinter.xml Compiled clean.

## 2026-12-12, round 428: hold the front page (phase 2, parallel batch 5)
- Design round 1541. While a diver is down on the printing works layer, somebody calls HOLD THE FRONT PAGE and every press holds with its bar half pulled until they are up.
- Files: Source/PitPrinter.cs, Source/PitHunt.cs, Source/PitMapMemory.cs, Defs Pending_LoftPrinter.xml Compiled clean.

## 2026-12-12, round 429: slow food (phase 2, parallel batch 5)
- Design round 1542. When a diner's courses come too close together, not everyone now loses the same half star.
- Files: Source/SushiBar.cs (COURSE PACING in Finished) Compiled clean.

## 2026-12-12, round 430: tidy the pointed fish (phase 2, parallel batch 5)
- Design round 1543. When a diner who pointed at a fish in the tank leaves unserved (patience ran out, nothing they could eat, or the bar closed), the order put on the counter for them is taken off again with a quiet message, and the fish stays in the tank.
- Files: Source/SushiBar.cs (TidyPointBill, BillInHand, PointOrders, Walkout) Compiled clean.

## 2026-12-12, round 431: the loft closes (phase 2, parallel batch 5)
- Design round 1544. The drowned pigeon loft was the one finished stratum whose hunter kept on after its finale.
- Files: Source/PitLoft.cs, Source/PitHunt.cs Compiled clean.

## 2026-12-12, round 432: the needle hornet pushed home (phase 2, parallel batch 6)
- Design round 1545. When a hunting needle hornet comes close to a diver it already will not go for because of a thimble, the diver puts the thimble to it and pushes it into the floorboards up to its eye: its hunt ends and it is stunned a while, once a dive each hornet, so a diver with a thimble can now look after one without.
- Files: Source/PitTailor.cs, Source/PitMapMemory.cs, Defs Pending_TailorBandstand.xml Compiled clean.

## 2026-12-12, round 433: sheet music hummed at home (phase 2, parallel batch 6)
- Design round 1546. A page of drowned sheet music set down at home is read now and then: a colonist awake beside it hums one of the tunes the colony has heard off the page, once a day each, a little recreation and OS_PitThought_HummedTune (+1), and if the little bandstand from the park's finale is in the same room it plays along (+2).
- Files: Source/PitBandstand.cs, Defs Cesspit.xml (OS_PitSheetMusic), Pending_TailorBandstand.xml Compiled clean.

## 2026-12-12, round 434: a candle to carry (phase 2, parallel batch 6)
- Design round 1547. The wick candlefish are day life and slip away at dusk, just when the curtain Tasmanian devil comes out, so keeping near one did nothing after dark.
- Files: Source/PitWaxworks.cs, Source/PitMapMemory.cs, Defs Pending_WaxworksToyshop.xml Compiled clean.

## 2026-12-12, round 435: admit one (phase 2, parallel batch 6)
- Design round 1548. A diver with no silver can pay at the drowned toyshop's penny arcade with a ticket, one at a time, silver always first: a fair ticket from the drowned fairground, a lost property ticket stub or a platform ticket from the drowned station, at the fortune machine or the claw machine.
- Files: Source/PitToyshop.cs Compiled clean.

## 2026-12-12, round 436: the speed-skating badge pinned on (phase 2, parallel batch 6)
- Design round 1549. The enamel badge won off a roller stoat can be pinned on at home (CompUseEffect_PitSpeedBadge), and the colonist wears it for good, a touch quicker on their feet (OS_PitSpeedBadgePinned), with OS_PitThought_SpeedBadgePinned (+1) while they do.
- Files: Source/PitRink.cs, Defs Cesspit.xml (OS_PitSpeedBadge), Pending_RinkParlour.xml Compiled clean.

## 2026-12-12, round 437: a drowned ice cream at home (phase 2, parallel batch 6)
- Design round 1550. A drowned ice cream from the parlour, eaten anywhere but the pit, has not melted in all the time since: OS_PitThought_ConeAtHome (+2, or +4 on a hot day), and the first one names a flavour the colony has tasted and what it tastes of.
- Files: Source/PitParlour.cs, Defs Cesspit.xml (OS_PitIceCream), Pending_RinkParlour.xml Compiled clean.

## 2026-12-12, round 438: paddling in the crystal shallows (phase 2, parallel batch 6)
- Design round 1551. The shallows had plenty to watch from the sand and no reason to go in.
- Files: Source/PitPaddle.cs (new), Source/PitWays.cs, Defs Pending_ShallowsGarden.xml Compiled clean.

## 2026-12-12, round 439: the velvet rays lie under the silt (phase 2, parallel batch 6)
- Design round 1552. On the drowned garden by day the velvet rays settle under a skin of silt, and lift off like a blanket when anyone steps on one by accident.
- Files: Source/PitVelvetRay.cs (new), Source/PitHunt.cs, Source/CesspitDive.cs, Defs Pending_ShallowsGarden.xml, PitArt_ShallowsGarden.py, Textures/OpenSeas/Cesspit/PitVelvetRayPurse.png Compiled clean.

## 2026-12-12, round 440: caught in the glass (phase 2, parallel batch 6)
- Design round 1553. The glass forest's spires had been marble since the layouts came in: its pillars were built from the wall rock, so the glass spires of round 1171 never grew and pit glass could not be mined at all.
- Files: Source/PitCaughtGlass.cs (new), Source/PitLayouts.cs, Source/CesspitDive.cs, Source/PitHunt.cs, Defs Cesspit.xml (layer 2 genstep), Pending_ForestShelf.xml, PitArt_ForestShelf.py, Textures/OpenSeas/Cesspit/PitGlassFish.png Compiled clean.

## 2026-12-12, round 441: lights out for the sixgill (phase 2, parallel batch 6)
- Design round 1554. At night on the twilight shelf, a lumenfish near a wild sixgill shark flashes once and puts its lights out until an hour after the shark has gone; while dark it gives no light and cannot be taken, and a sixgill already after one loses it and is left hungry where it is, near the divers.
- Files: Source/PitLightsOut.cs (new), Source/PitHunt.cs, Source/PitLiveLight.cs, Defs Pending_ForestShelf.xml Compiled clean.

## 2026-12-12, round 442: the chorister that has lost its note (phase 2, parallel batch 6)
- Design round 1555. On most dives to the bone choir, the chorister furthest from the rest drifts off and stands silent: it has lost the note, and does not hum or come to the concerts.
- Files: Source/PitChoir.cs, Source/PitChorus.cs, Source/PitMapMemory.cs, Defs Pending_ChoirMirror.xml Compiled clean.

## 2026-12-12, round 443: looking oneself in the eye (phase 2, parallel batch 6)
- Design round 1556. A diver standing on the mirror floor has a button to look down into it (PitMirrorGaze).
- Files: Source/PitMirror.cs, Source/CesspitDive.cs, Source/PitMapMemory.cs, Defs Pending_ChoirMirror.xml, PitArt_ChoirMirror.py, Textures/OpenSeas/Cesspit/PitMirrorGaze.png Compiled clean.

## 2026-12-12, round 444: minding the guest book (phase 2, parallel batch 6)
- Design round 1557. A diner walking out who would have scrawled in the guest book thinks better of it if a host is at their post near the book, and the host learns a little about people from the look.
- Files: Source/GuestBook.cs Compiled clean.

## 2026-12-12, round 445: the night owls' last bottle (phase 2, parallel batch 6)
- Design round 1558. When a night owl takes the last bottle of sake in the bar's reach, the host is told at once, out of sake for the late shift until more is brought, once each time it runs dry, and the bar says so while the late shift is on.
- Files: Source/SushiBar.cs Compiled clean.

## 2026-12-12, round 446: a drink while they wait (phase 2, parallel batch 6)
- Design round 1559. A late party put on the standby stool gets one drink each on the house while they wait, a bottle of sake or a cup of tea (tea for the teetotal), if the bar has some in reach, and they mind the stool only half as much.
- Files: Source/SushiBar.cs (StoolDrink) Compiled clean.

## 2026-12-12, round 447: oldest first for the house (phase 2, parallel batch 6)
- Design round 1560. The house eats its oldest food and leaves the fresh plates for the diners: the host's plate before service is still the plainest, but the one soonest to spoil among those, and at the family meal the staff go to the staff meals soonest to spoil first.
- Files: Source/SushiBar.cs (SpoilsIn, OldestFirst, HostPlate, FamilyMeal) Compiled clean.

## 2026-12-12, round 448: a spin of the top (phase 2, parallel batch 6)
- Design round 1561. The spinning top phalaropes are shy and spin off from anyone who comes near, but a diver who stands still a little way off and watches one, once a dive each, is not run from: it spins out across the boards and round their feet three times, and its little whirlpool lifts something out of the cracks, a winding key (OS_PitWindingKey) or a penny for the arcade.
- Files: Source/PitToyshop.cs, Source/PitMapMemory.cs, Defs Pending_WaxworksToyshop2.xml, PitArt_WaxworksToyshop2.py, Textures/OpenSeas/Cesspit/PitWindingKey.png Compiled clean.

## 2026-12-12, round 449: holding a pose (phase 2, parallel batch 6)
- Design round 1562. An artistic diver who has stood stock still among the figures long enough to pass for one is holding a pose: the first time the curtain Tasmanian devil sees them like that in a dive, it stops, looks, sniffs at the card and goes by, and will not start after them while they keep still.
- Files: Source/PitWaxworks.cs, Source/PitMapMemory.cs, Defs Pending_WaxworksToyshop2.xml Compiled clean.

## 2026-12-12, round 450: the Pompeii worms know first (phase 2, parallel batch 6)
- Design round 1563. The vents' breath used to come with no warning.
- Files: Source/PitVents.cs Compiled clean.

## 2026-12-12, round 451: the blind maw feels for a diver (phase 2, parallel batch 6)
- Design round 1564. The blind maw no longer hunts on sight: it turns only on a diver who is stirring the water, walking or fighting, and a lamp means nothing to it.
- Files: Source/PitBlindMaw.cs (new), Source/PitHunt.cs, Source/PitDarkCompany.cs, Defs Pending_VentsDark.xml Compiled clean.

## 2026-12-12, round 452: the cinema ticket stub (phase 2, parallel batch 6)
- Design round 1565. When the usherette lanternfly shows a diver to a seat she tears their ticket and gives them back the stub, OS_PitCinemaTicket, ADMIT ONE.
- Files: Source/PitCinema.cs, Source/PitToyshop.cs, Defs Pending_CinemaHotel.xml, PitArt_CinemaHotel.py, Textures/OpenSeas/Cesspit/PitCinemaTicket.png Compiled clean.

## 2026-12-12, round 453: a good night's sleep in the hotel (phase 2, parallel batch 6)
- Design round 1566. A diver the chambermaid magpie has turned down who then sleeps on the hotel layer sleeps as if in a made bed: more rest than on the floor, and the do-not-disturb sign stays up as long as they sleep, so the cassowary leaves them be.
- Files: Source/PitHotel.cs, Source/PitMapMemory.cs, Defs Pending_CinemaHotel.xml Compiled clean.

## 2026-12-12, round 454: the shutters (phase 2, parallel batch 6)
- Design round 1567. A bar that is switched off, or on its day off, is drawn with wooden shutters across its counter, battens, a hasp and padlock and a paper slip pinned on, instead of only the little closed board; the long bar has its own wider pair, and the pit's bar has bleached driftwood ones.
- Files: Source/SushiBar.cs (DrawClosed, ShutterMat), PitArt_SushiBar.py, Textures/OpenSeas/Cooking/Shutters.png, ShuttersLong.png, ShuttersPit.png Compiled clean.

## 2026-12-12, round 455: signs the book while waiting (phase 2, parallel batch 6)
- Design round 1568. A diner holding a numbered ticket who wanders over to the guest book while they wait writes a line in it, kind if the wait has been short, wry if longer, sour if they have been waiting a long while ("If you are reading this, I am still in the queue.").
- Files: Source/SushiBar.cs (SignWhileWaiting), Source/GuestBook.cs (WaitLine) Compiled clean.

## 2026-12-12, round 456: the coconut shy (phase 2, parallel batch 6)
- Design round 1569. A coconut shy goes up on the drowned fairground's boardwalk each dive, near a carousel horse, beside the strongman's bell.
- Files: Source/PitFair.cs, Source/PitMapMemory.cs, Defs Pending_FairStation.xml, PitArt_FairStation.py, Textures/OpenSeas/Cesspit/Features/CoconutShy.png, PitBarnacleCoconut.png Compiled clean.

## 2026-12-12, round 457: the fare dodger (phase 2, parallel batch 6)
- Design round 1570. A diver with no ticket for the drowned line but a red fair ticket from the drowned fairground in their pack holds that up to the guard swordfish instead.
- Files: Source/PitStation.cs, Source/PitLog.cs, Source/PitMapMemory.cs, Defs Pending_FairStation.xml Compiled clean.

## 2026-12-12, round 458: the candle honeyguide (phase 2, parallel batch 7)
- Design round 1571. At night in the drowned library a candle honeyguide chatters at a diver and flies off to a shelf and calls from it, back and forth the way honeyguides do; the diver who follows it finds the librarian's hidden drawer of candle ends, the page cockroaches scatter, the bird gets the wax, and OS_PitThought_FollowedTheHoneyguide (+3).
- Files: Source/PitLibrary.cs, Source/PitLog.cs, Defs Pending_LibrarySchool.xml, PitArt_LibrarySchool.py, Textures/OpenSeas/Cesspit/PitLibraryCandle.png Compiled clean.

## 2026-12-12, round 459: the prefect keeps cave (phase 2, parallel batch 7)
- Design round 1572. In the drowned school, the first time the headmaster marabou would turn on a diver with a prefect caddisfly near them, the prefect hisses "cave!" and the marabou does not start after them for a while, once a dive each.
- Files: Source/PitSchool.cs, Source/PitHunt.cs, Source/PitMapMemory.cs, Defs Pending_LibrarySchool.xml Compiled clean.

## 2026-12-12, round 460: the thorn shrike's pruning (phase 2, parallel batch 7)
- Design round 1573. The first time in a dive a hunting thorn shrike reaches a diver it does not bite: it prunes them, cropping their hair short (or, with none to spare, snipping at what they wear), and they have OS_PitThought_PrunedByShrike (-2).
- Files: Source/PitGreenhouse.cs, Source/PitHunt.cs, Source/PitMapMemory.cs, Defs Pending_GreenhouseOrchard.xml Compiled clean.

## 2026-12-12, round 461: the crossbill's snipping (phase 2, parallel batch 7)
- Design round 1574. A pruner crossbill keeping beside a diver hops up into the egg tree they stand under and snips the dead grey eggs off, so the ripe clutch drops at once with a couple more eggs than the tree gives by itself, and OS_PitThought_CrossbillSnipped (+2).
- Files: Source/PitOrchard.cs, Defs Pending_GreenhouseOrchard.xml Compiled clean.

## 2026-12-12, round 462: the envelope mussel's letter (phase 2, parallel batch 7)
- Design round 1575. By day an envelope mussel lies shut on the drowned post office floor like an unopened envelope, and a diver who stands over one a while sees it open, once a dive each: inside is a letter addressed to them by name, in their own handwriting, which they do not remember writing, from a later self.
- Files: Source/PitPost.cs, Source/PitMapMemory.cs, Defs Pending_PostBakery.xml Compiled clean.

## 2026-12-12, round 463: the rolling pin rhinoceros rolls bread flat (phase 2, parallel batch 7)
- Design round 1576. A rolling pin rhinoceros that comes close to a diver carrying bread from the drowned bakery goes for the bread, not the diver, and rolls their pack flat: each drowned loaf becomes a rolled-flat loaf (OS_PitDrownedFlatbread), the same meal at a third of the weight, and rolls and buns are pressed into the flagstones.
- Files: Source/PitBakery.cs, Source/PitHunt.cs, Source/PitMapMemory.cs, Defs Pending_PostBakery.xml, PitArt_PostBakery.py, Textures/OpenSeas/Cesspit/PitDrownedFlatbread.png Compiled clean.

## 2026-12-12, round 464: the keeper's telescope looks out (phase 2, parallel batch 7)
- Design round 1577. The keeper's telescope from the lighthouse's finale had no use at home.
- Files: Source/PitLighthouse.cs, Defs Cesspit.xml (OS_PitKeeperTelescope), Pending_LighthouseLamps.xml Compiled clean.

## 2026-12-12, round 465: looking in at the lit windows (phase 2, parallel batch 7)
- Design round 1578. In the sunken city at night, a diver who stands at a window the lamplighter octopus has lit looks in, once a visit each, at a little lit room kept as somebody left it (OS_PitThought_LitWindow, +2), and now and then somebody at the table who was not there a moment ago looks up and lifts a hand (+4).
- Files: Source/PitLamplighter.cs, Defs Pending_LighthouseLamps.xml Compiled clean.

## 2026-12-12, round 466: leftovers for the cat (phase 2, parallel batch 7)
- Design round 1579. On a day the family meal was held, the bar's cat is given a staff meal left over from it, one that would not keep till the next, instead of the fish trimming, and the trimming is saved.
- Files: Source/SushiBar.cs (CatLeftover, FeedBowl) Compiled clean.

## 2026-12-12, round 467: the clock strikes (phase 2, parallel batch 7)
- Design round 1580. A bar clock chimes the hour softly while the bar is open and strikes twice at closing (new sounds, OS_Bar_ClockHour and OS_Bar_ClockClosing).
- Files: Source/SushiBar.cs (ClockStrikes, KnewTheHour), Defs Pending_SushiBar4.xml, Cooking.xml (OS_BarClock description), Source/AudioGen/cloud/ClockStrike.py, Sounds/OpenSeas/Bar/ClockStrike1.wav, ClockStrike2.wav Compiled clean.

## 2026-12-12, round 468: a masked ball at home (phase 2, parallel batch 7)
- Design round 1581. The masquerade masks from the drowned ballroom had no use at home.
- Files: Source/PitBallroom.cs, Defs Cesspit.xml (OS_PitMasqueradeMask), Pending_BallroomNursery.xml Compiled clean.

## 2026-12-12, round 469: the rattle boxfish (phase 2, parallel batch 7)
- Design round 1582. By day a rattle boxfish swims over to a diver and rattles its pebbles at them, once a dive each, choosing first a diver in a quiet mental break, which ends at once, then one close to one, then the nearest: OS_PitThought_RattledAt, +5 for one who needed it, +2 otherwise.
- Files: Source/PitNursery.cs, Source/PitMapMemory.cs, Defs Pending_BallroomNursery.xml Compiled clean.

## 2026-12-12, round 470: the keeper's keys rattled (phase 2, parallel batch 7)
- Design round 1583. During a prison break at home, a colonist carrying the menagerie keeper's keys (OS_PitKeeperKeys) has a button to rattle them, and every escaping prisoner near stops dead at the sound, the way the menagerie's animals did at feeding time, and waits where they are to be taken back in.
- Files: Source/PitMenagerie.cs, Defs Pending_MenagerieAquarium.xml Compiled clean.

## 2026-12-12, round 471: the snorer hides divers (phase 2, parallel batch 7)
- Design round 1584. On the upturned aquarium at night the snorer grouper sleeps on the floor and snores, and the turnkey dimetrodon, which hunts by listening at the glass for breathing, cannot hear a diver lying up beside one: it will not start on them, and one already hunting gives up when it comes near.
- Files: Source/PitAquarium.cs, Source/PitMapMemory.cs, Defs Pending_MenagerieAquarium.xml Compiled clean.

## 2026-12-12, round 472: the loofah star's scrub (phase 2, parallel batch 7)
- Design round 1585. By day in the drowned bathhouse a loofah star glides over to a diver who keeps still and settles at their feet, and if they stay still a while it scrubs them all over, once a dive each: OS_PitThought_LoofahScrubbed (+3), and it counts as a bath for the matron.
- Files: Source/PitBath.cs, Source/PitMapMemory.cs, Source/PitLido.cs (comment), Defs Cesspit.xml (loofah star), Pending_KitchenBath.xml Compiled clean.

## 2026-12-12, round 473: the scullions' sweepings (phase 2, parallel batch 7)
- Design round 1586. At night the scullions clear every crumb off the drowned kitchen's floor and push what they cannot eat under the stoves.
- Files: Source/PitKitchen.cs, Source/PitMapMemory.cs, Defs Cesspit.xml (scullion) Compiled clean.

## 2026-12-12, round 474: a clean month (phase 2, parallel batch 7)
- Design round 1587. Each bar keeps count of the days with nothing new in its complaint book.
- Files: Source/SushiBar.cs (CleanMonth, Complain, ComplaintLines), Defs Pending_SushiBar5.xml Compiled clean.

## 2026-12-12, round 475: find a regular (phase 2, parallel batch 7)
- Design round 1588. The ledger's regulars' cards have a little Find box over them: as you type, only the regulars whose name or usual matches stay in the table, with a count of how many are shown and a cross to clear it..
- Files: Source/SushiBar.cs (Dialog_BarLedger) Compiled clean.

## 2026-12-12, round 476: the moonfish's warmth (phase 2, parallel batch 7)
- Design round 1589. The moonfish of the hollow moon is the one warm-blooded fish, and the hollow moon is cold: now a diver beside a moonfish has the pit's chill eased, and hypothermia too, and OS_PitThought_MoonfishWarm (+3).
- Files: Source/PitHollow.cs, Defs Pending_HollowUnderside.xml Compiled clean.

## 2026-12-12, round 477: the evening gourami's bubble nest (phase 2, parallel batch 7)
- Design round 1590. A diver who comes up to the evening gourami in the upside-down sea, once a dive each, gets their head into one of its bubble rafts and has some of the air they have used back, with OS_PitThought_BubbleNest (+4).
- Files: Source/PitUnderside.cs, Source/PitMapMemory.cs, Defs Pending_HollowUnderside.xml Compiled clean.

## 2026-12-12, round 478: stuck in the lift (phase 2, parallel batch 7)
- Design round 1591. Now and then, once a dive, the lift-operator spider's bell sticks between floors of the drowned department store with a diver in it, and they are held there an hour, safe from anything that hunts.
- Files: Source/PitStore.cs, Source/PitHunt.cs, Source/PitMapMemory.cs, Defs Pending_StoreLaunderette.xml Compiled clean.

## 2026-12-12, round 479: the wash going round (phase 2, parallel batch 7)
- Design round 1592. At night a diver standing still at a washing machine in the drowned launderette calls a spin dolphin into the drum, and watches it go round, once a dive each: a little rest and recreation, the dizziness from being tumbled taken away, and OS_PitThought_WatchedWash (+3).
- Files: Source/PitLaunderette.cs, Source/PitMapMemory.cs, Defs Pending_StoreLaunderette.xml Compiled clean.

## 2026-12-12, round 480: dreams under the projector lens (phase 2, parallel batch 7)
- Design round 1593. The projector lens from the drowned planetarium counts the nights each colonist sleeps in its room, and after five they dream one of the constellations the colony has not seen, and it counts as seen: OS_PitThought_LensDream (+2).
- Files: Source/PitPlanetarium.cs, Defs Pending_TheatreStars.xml Compiled clean.

## 2026-12-12, round 481: the footlights (phase 2, parallel batch 7)
- Design round 1594. At night a diver standing on the drowned stage calls the footlight fireflies in out of the dark, and when enough have settled along the front their lanterns come up one after another and the diver, lit from below, gives a soliloquy to the black house: OS_PitThought_Footlights (+3), artistic practice and a little recreation, once a dive.
- Files: Source/PitStage.cs, Source/PitMapMemory.cs, Defs Pending_TheatreStars.xml Compiled clean.

## 2026-12-12, round 482: reading the guest book together (phase 2, parallel batch 7)
- Design round 1595. With chairs on two sides of the guest book, two colonists can sit and read it at once, and once a day a pair reading together talk over it and read lines aloud: each has OS_ReadTogether about the other (+5 opinion) and a little social recreation.
- Files: Source/GuestBook.cs, Defs Cooking.xml (OS_ReadGuestBookSit), Pending_SushiBar6.xml Compiled clean.

## 2026-12-12, round 483: the best seat (phase 2, parallel batch 7)
- Design round 1596. The best seat in the house is the one across from the host's post.
- Files: Source/SushiBar.cs (BestSeat, WantsBestSeat, BestFor) Compiled clean.

## 2026-12-12, round 484: easy pickings at the tar (phase 2, parallel batch 7)
- Design round 1597. The basilosaurus hunts the tar pits at night, where anything stuck is easy: now it goes for wild creatures stuck in the tar and takes them, and divers near see it.
- Files: Source/PitBasilosaurus.cs (new), Source/PitHunt.cs, Source/PitTarPools.cs (comment) Compiled clean.

## 2026-12-12, round 485: what the ghost whale lost (phase 2, parallel batch 7)
- Design round 1598. The ghost whale really does circle the whale fall, slow and always the same way round, as if looking for something it lost.
- Files: Source/PitGhostWhale.cs (new), Source/PitWhaleSong.cs, Source/PitHunt.cs, Defs Pending_TarWhale.xml Compiled clean.

## 2026-12-12, round 486: the evening again (phase 2, parallel batch 7)
- Design round 1603. The second winding back of a dive in the drowned clockworks, the last the ratchet allows, runs past dusk, and it is the evening before again for two hours: the night's life has not come up yet and goes, the day's life comes back, the clock can strike again and the cuckoos are quiet.
- Files: Source/PitClock.cs, Source/PitMapMemory.cs, Source/CesspitFish.cs, Defs Pending_ClockBells.xml Compiled clean.

## 2026-12-12, round 487: saved by the bell (phase 2, parallel batch 7)
- Design round 1604. Giant water bugs play dead when startled, and the great bell's toll startles them: when a bell ringer tolls at night, every helmet giant water bug near it lies still a while, and a diver it was hunting is saved by the bell (OS_PitThought_SavedByTheBell, +3).
- Files: Source/PitBells.cs, Defs Pending_ClockBells.xml Compiled clean.

## 2026-12-12, round 488: the dairymaid's milking stool (phase 2, parallel batch 8)
- Design round 1599. The milkmaid assassin bug, butchered, sometimes leaves the drowned dairy's three-legged stool (OS_PitMilkingStool), a seat for home.
- Files: Source/PitDairy.cs, Source/PitKeepsakes.cs, Defs Pending_DairyLido.xml, PitArt_DairyLido.py, Textures/OpenSeas/Cesspit/PitMilkingStool.png Compiled clean.

## 2026-12-12, round 489: lying out by a deckchair plaice (phase 2, parallel batch 8)
- Design round 1600. While the drowned lido is open, a diver who keeps still out of the pools beside a deckchair plaice lies out flat on the terrace by it for a while, once a dive each: a little rest and OS_PitThought_LidoLounge (+2, or +4 in the striped costume from the changing huts).
- Files: Source/PitLido.cs, Source/PitMapMemory.cs, Defs Pending_DairyLido.xml Compiled clean.

## 2026-12-12, round 490: the petrel's carcass (phase 2, parallel batch 8)
- Design round 1601. By day on the leviathan's road the bone giant petrel goes to the biggest fresh carcass near it and stands over it, wings out, chasing off anything its own size that comes for it, so the scavengers drawn to a big carcass keep coming and keep being driven off.
- Files: Source/PitRoad.cs Compiled clean.

## 2026-12-12, round 491: the fallen laid to rest at home (phase 2, parallel batch 8)
- Design round 1602. The cesspit gives back its dead (round 1117), and now the colony remembers each one it gave back until they lie in a grave or sarcophagus at home.
- Files: Source/PitStrand.cs, Source/PitBottles.cs, Defs Pending_RoadStrand.xml Compiled clean.

## 2026-12-12, round 492: a thumb on the stalk (phase 2, parallel batch 8)
- Design round 1605. Every snow anemone sting is remembered now, and on the third a diver learns the trick: a thumb on the stalk first, and the anemone closes on nothing.
- Files: Source/PitThorns.cs, Source/PitLog.cs, Defs Pending_ThornsSalt.xml Compiled clean.

## 2026-12-12, round 493: the sea hare's tongue (phase 2, parallel batch 8)
- Design round 1606. By day in the salt cathedral the salt sea hares go from pillar to pillar licking them, and a pillar a diver has chipped is licked smooth again, once a dive each, so it can be chipped for another handful of cathedral salt.
- Files: Source/PitSalt.cs, Source/PitMapMemory.cs, Defs Pending_ThornsSalt.xml Compiled clean.

## 2026-12-12, round 494: the bubble carp hides behind its bubble (phase 2, parallel batch 8)
- Design round 1607. On the cesspit's own sea by day a bubble carp startled by a colonist a little way off blows a big clear bubble and sits perfectly still inside it, sure it is hidden, until its time is up or anyone comes close, and pop (new art and sounds).
- Files: Source/PitBubble.cs, Source/PitHunt.cs, Defs Pending_ShoreSurface.xml, PitArt_ShoreSurface.py, PitShoreAudio.py, Textures/OpenSeas/Cesspit/PitCarpBubble.png, Sounds/OpenSeas/Cesspit/CarpBlow1-3.wav, CarpPop1-3.wav Compiled clean.

## 2026-12-12, round 495: the gulls find the boil (phase 2, parallel batch 8)
- Design round 1608. When a glass-minnow shoal boils by day, gulls fly in and wheel over it with their shadows on the water, fold their wings and drop into the froth one at a time and climb back, often with a minnow, crying now and then (new art and sounds), and drift off when the boil ends.
- Files: Source/PitGulls.cs (new), Source/PitBoil.cs, Source/PitHunt.cs, Defs Pending_ShoreSurface.xml, PitArt_ShoreSurface.py, PitShoreAudio.py, Textures/OpenSeas/Cesspit/PitGull.png, PitGullDive.png, PitGullFish.png, Sounds/OpenSeas/Cesspit/GullCry1-4.wav Compiled clean.

## 2026-12-12, round 496: the glaze asked for (phase 2, parallel batch 8)
- Design round 1609. A diner whose own taste is grilled fish and who is served a miso-glazed plate is a quarter star happier, and the review says something about the glaze catching at the edges.
- Files: Source/SushiBar.cs Compiled clean.

## 2026-12-12, round 497: alert the day before (phase 2, parallel batch 8)
- Design round 1610. The booking alert now warns about a booked wedding from noon the day before, too few plates for the guests or no centrepiece, quietly, with a night yet to put it right or turn the wedding down; on the day it is urgent as before..
- Files: Source/SushiBar.cs (BookingShort), Source/BookingAlert.cs Compiled clean.

## 2026-12-12, round 498: the crystal-water case's fish forget they were caught (phase 2, parallel batch 8)
- Design round 1611. The crystal-water case took only live fish since round 1267, and live fish do not rot, so keeping them longer did nothing.
- Files: Source/PitCrystalCase.cs, Source/PitPrism.cs, Source/LivePens.cs, Defs Pending_PrismCrystal.xml Compiled clean.

## 2026-12-12, round 499: the sea sparkles in a tank (phase 2, parallel batch 8)
- Design round 1612. Live firefly squid, glimmer mayflies and earthshine kept in a glass tank keep their lights, and at night a tank with enough of them twinkles blue; colonists near it have OS_PitThought_TankSparkle (+3).
- Files: Source/PitSparkle.cs, Defs Pending_PrismCrystal.xml Compiled clean.

## 2026-12-12, round 500: yeti crabs in a cage farm their arms (phase 2, parallel batch 8)
- Design round 1613. Most yeti crabs come home as live crabs in a sealed pit cage or a fish farm, and those grew nothing.
- Files: Source/PitYetiFarm.cs Compiled clean.

## 2026-12-12, round 501: the caged krakenling grows too (phase 2, parallel batch 8)
- Design round 1614. A live krakenling kept in a cage was a way round its growing into something nobody should keep.
- Files: Source/PitKrakenling.cs Compiled clean.

## 2026-12-12, round 502: boiling over (phase 2, parallel batch 8)
- Design round 1615. At night a hunting drayman lammergeier that noses at a copper snub-nosed monkey finds it goes hot all at once, like a copper boiling over: the bird is scalded, stunned and thrown back, and carries nobody off for a while.
- Files: Source/PitBrewery.cs Compiled clean.

## 2026-12-12, round 503: telling the bees real news (phase 2, parallel batch 8)
- Design round 1616. At ten in the morning, telling the bees now gives them the colony's real news when there is any: a death, and a strip of black is tied to every skep and the hum comes back low; a wedding, and a white favour on every skep; a birth, with the baby named.
- Files: Source/PitApiary.cs Compiled clean.

## 2026-12-12, round 504: a sting wash in the pack (phase 2, parallel batch 8)
- Design round 1617. A sting wash only worked from a bottle lying on the ground of the same map, and stings only happen on the cesspit's layers, so a bottle carried down in a pack was no use.
- Files: Source/PitStingWash.cs Compiled clean.

## 2026-12-12, round 505: lost in the silt (phase 2, parallel batch 8)
- Design round 1618. Silt clouds only blocked guns; the cesspit's hunters see by their own sight and ignored them.
- Files: Source/PitSiltCloud.cs, Source/PitHunt.cs, Source/CesspitDive.cs, PitArt_SiltBrinicle.py, Textures/OpenSeas/Cesspit/PitSiltKick.png Compiled clean.

## 2026-12-12, round 506: the owl's corner (phase 2, parallel batch 8)
- Design round 1619. On the late shift a night owl takes the open seat at the far end of the bar from the door, and when a night owl opens their bottle with another eating in the seat beside them, they pour for them: the neighbour pays their half and both have OS_Bar_OwlsSharedABottle (+3).
- Files: Source/SushiBar.cs (OwlCorner, OwlSharesBottle), Defs Pending_SushiBar8.xml Compiled clean.

## 2026-12-12, round 507: the last of the matcha (phase 2, parallel batch 8)
- Design round 1620. When a tea ceremony, a dusting of matcha or a tea pairing uses the last of the matcha in reach, the host tells the guest it was the last of it, and they have OS_Bar_LastOfTheMatcha (+2); a message says there is none left until more is ground.
- Files: Source/SushiBar.cs (LastMatcha), Defs Pending_SushiBar8.xml Compiled clean.

## 2026-12-12, round 508: a fossil turned over at home (phase 2, parallel batch 8)
- Design round 1621. A loose fossil can be sat with and turned over at home, and the fossil is kept: the colonist learns a little and has OS_PitThought_FossilTurned (+3), and a message says what they noticed this time, twenty-nine ribs and a thirtieth begun, or a thumbprint far too old to be anyone's.
- Files: Source/PitFossils.cs, Defs Cesspit.xml (OS_PitFossil), Pending_FossilsStone.xml Compiled clean.

## 2026-12-12, round 509: a lost diver's statue brought home (phase 2, parallel batch 8)
- Design round 1622. A colonist beside the drowned hall's statue of a diver who never came up can bring them home: the statue comes loose as OS_PitLostStatueHome, to be carried up or sent up the line, and the first time it stands at home the grief for them goes, everyone has OS_PitThought_LostStatueHome (+4), and the hall never raises that statue again.
- Files: Source/PitLostStatue.cs, Source/CesspitDive.cs, Defs Pending_FossilsStone.xml, PitArt_FossilsStone.py, Textures/OpenSeas/Cesspit/PitLostStatueHome.png Compiled clean.

## 2026-12-12, round 510: outlasted by a garibaldi (phase 2, parallel batch 8)
- Design round 1623. A garibaldi on the kelp cathedral thumps a diver standing on its patch, and a diver thumped three times in a dive who still has not gone is given up on: it goes back to tending its weed round their feet as though they had grown there ("fine."), and OS_PitThought_GaribaldiGaveUp (+3)..
- Files: Source/PitGaribaldi.cs, Defs Pending_OtterGaribaldi.xml Compiled clean.

## 2026-12-12, round 511: holding paws (phase 2, parallel batch 8)
- Design round 1624. Sea otters sleep holding paws so as not to drift apart, and now and then, by day, an otter beside two divers standing side by side takes one's hand and puts it in the other's: each thinks a little better of the other (OS_PitThought_OtterPawsWith) and has OS_PitThought_OtterPaws (+3).
- Files: Source/PitOtter.cs, Defs Pending_OtterGaribaldi.xml Compiled clean.

## 2026-12-12, round 512: the keeper's fang, told again (phase 2, parallel batch 8)
- Design round 1625. Whoever holds the keeper's fang ends up telling the story again: set down in a dining room, rec room, bedroom or the sushi bar's room, once a day when two or more are gathered, the nearest picks it up and tells the story of the lair again: OS_PitThought_ToldKeeperTale (+3) for the teller, OS_PitThought_HeardKeeperTale (+2) for the rest.
- Files: Source/PitKeeperFang.cs (new), Defs Cesspit.xml (OS_PitKeeperFang), Pending_HomeKeepsakes.xml Compiled clean.

## 2026-12-12, round 513: the three shells by the bed (phase 2, parallel batch 8)
- Design round 1626. The shelled ones' shells, nautilus, ammonite and orthocone, kept in a colonist's own bedroom are a comfort at night: OS_PitThought_ShellsByBed, more for two kinds and most for all three.
- Files: Source/PitKeepsakes.cs, Source/PitFishMount.cs, Defs Pending_HomeKeepsakes.xml Compiled clean.

## 2026-12-12, round 514: the clean slate drink (phase 2, parallel batch 8)
- Design round 1627. A regular who clears their whole tab on settling up day is stood a cup of sake by the host, if there is a bottle in reach and they drink: OS_Bar_CleanSlateCup (+4), and they come back a little sooner for the next quadrum.
- Files: Source/SushiBar.cs (CleanSlateCup), Source/BarProgress.cs, Defs Pending_SushiBar9.xml Compiled clean.

## 2026-12-12, round 515: the cook at the table (phase 2, parallel batch 8)
- Design round 1628. At the last plates after closing, whoever cooked the plates eaten most at the bar that evening is asked to sit down with the host and apprentice, eats with them if there is a plate left, and is named in the after-closing message as the cook of the night.
- Files: Source/SushiBar.cs (TonightsCook, LastPlates) Compiled clean.

## 2026-12-12, round 516: drinks in the booking alert (phase 2, parallel batch 8)
- Design round 1639. In the last day before a banquet whose magnate asked for a drink with every plate, the booking alert counts the cups in the bar's reach against the plates owed and says so when they fall short.
- Files: Source/SushiBar.cs (CupsInReach, BookingShort), Source/BookingAlert.cs (comment) Compiled clean.

## 2026-12-12, round 517: read sooner (phase 2, parallel batch 8)
- Design round 1640. A host at their post reads a late booked party's held seat the sooner the more socially able they are: at once for the very best, a quarter of the hour in for the good, half the hour in as before for the rest..
- Files: Source/SushiBar.cs (PartyRead, ReadAfter, ReadParty) Compiled clean.

## 2026-12-12, round 518: a pie fit for a king (phase 2, parallel batch 9)
- Design round 1629. A pitch lamprey now drops dead at the diver's feet when it lets go out of the water, as it already did when cut off.
- Files: Source/PitLamprey.cs, Defs (Pending_BiteFish), Source/AudioGen/cloud/PitArt_BiteFish.py, Textures/OpenSeas/Cesspit/PitLampreyPie.png Compiled clean.

## 2026-12-12, round 519: the scar and the story (phase 2, parallel batch 9)
- Design round 1630. A colonist with a cookiecutter scar now and then shows it off in conversation off the cesspit's layers (OS_PitCookieScarStory, InteractionWorker_PitCookieScar, a rare interaction with three log lines and a random manner, "with the shark a little bigger than last time").
- Files: Source/PitCookiecutter.cs, Defs (Pending_BiteFish), Source/AudioGen/cloud/PitArt_BiteFish.py, Textures/OpenSeas/Cesspit/PitCookieScarStory.png Compiled clean.

## 2026-12-12, round 520: the wish book (phase 2, parallel batch 9)
- Design round 1631. Every wish made below is now written down as it is made (comet flying fish, meteor arrow worm and shower, the colony's blank coin, a stranger's coin thrown back).
- Files: Source/PitWishes.cs, Source/PitLog.cs, Source/PitStars.cs, Source/PitPlanetarium.cs, Defs (Pending_FeastWonder), Source/AudioGen/cloud/PitArt_FeastWonder.py, Textures/OpenSeas/Cesspit/PitWishBook.png Compiled clean.

## 2026-12-12, round 521: rare dishes named, and the tanuki's wish (phase 2, parallel batch 9)
- Design round 1632. Fix: eating a dish of the wishing tanuki went through the butchering code and said the eater had "cut up the wishing tanuki"; now it is a wish between mouthfuls, an inspiration if one is free, written in the wish book so it may come true later.
- Files: Source/PitFeast.cs, Source/PitLog.cs, Defs (Cesspit.xml OS_PitFeast_Rare) Compiled clean.

## 2026-12-12, round 522: the deep's sounds mean something (phase 2, parallel batch 9)
- Design round 1633. While the colony has divers on a layer, about one look in twelve picks one of four deep sounds beside a random diver, never the same kind twice running, each now its own SoundDef (OS_Pit_DeepCreak, DeepGroan, DeepDrift, DeepCrackle).
- Files: Source/PitDeepSounds.cs, Defs (Pending_MusicSounds) Compiled clean.

## 2026-12-12, round 523: the music hears the hunt (phase 2, parallel batch 9)
- Design round 1634. While any wild creature on the layer in view is hunting, the soundtrack turns to a hunting version of the current piece (phrygian, faster, a low two-thump heartbeat, a trembling pad and a hard low bell figure), rendered ahead so it is ready, staying 20 seconds after the last hunter is dead, down or calm, and fading in quickly.
- Files: Source/PitMusic.cs, Source/PitWhaleSong.cs Compiled clean.

## 2026-12-12, round 524: something on the bait line (phase 2, parallel batch 9)
- Design round 1635. A thrown bait line that has lain half an hour with nothing hunting near, while its thrower is still on the layer and on their feet, draws small wild non-hunting creatures to the meat.
- Files: Source/PitBait.cs, Defs (Pending_BaitLure, Cesspit.xml OS_PitBaitLine description) Compiled clean.

## 2026-12-12, round 525: flares keep the hunters out (phase 2, parallel batch 9)
- Design round 1636. While a flare burns, a small hunter that comes into its light already hunting breaks off, startled, and runs from it.
- Files: Source/PitFlares.cs, Source/PitLure.cs, Source/PitDiverLamp.cs Compiled clean.

## 2026-12-12, round 526: lightning in the shallows (phase 2, parallel batch 9)
- Design round 1637. In a thunderstorm on the cesspit's own sea, now and then (at most once in 1500 ticks) the game's own lightning strikes open crystal water near the fish, never within 5 cells of anyone, and the shallows round it light up green from underneath.
- Files: Source/PitShallowsStorm.cs, Source/PitHunt.cs, Defs (Pending_Shallows2) Compiled clean.

## 2026-12-12, round 527: fish thrown up on the sand, and put back (phase 2, parallel batch 9)
- Design round 1638. On a windy day on the cesspit's own sea (more often in a thunderstorm) a wave now and then throws one of the five shallows fish onto the dry sand, flapping, with a message; at most two at once, and after a while it dies and can be butchered.
- Files: Source/PitStranded.cs, Source/PitHunt.cs, Source/Main.cs, Defs (Pending_Shallows2), Source/AudioGen/cloud/PitArt_Shallows2.py, Textures/OpenSeas/Cesspit/PitPutBack.png Compiled clean.

## 2026-12-12, round 528: the megalodon's tooth by the butcher's block (phase 2, parallel batch 9)
- Design round 1641. A megalodon tooth set down in the same indoor room as a butcher's table or spot, or within four cells of one, is picked up for the joints: whoever butchers at that bench works a fifth quicker (StatPart_PitMegalodonTooth on butchery speed, named in the stat's explanation).
- Files: Source/PitMegalodonTooth.cs, Source/Cooking.cs, Source/PitKeepsakes.cs, Defs (Cesspit.xml OS_PitMegalodonTooth) Compiled clean.

## 2026-12-12, round 529: the fish in the glass finishes its turn (phase 2, parallel batch 9)
- Design round 1642. A fish in glass kept indoors, with a colonist awake in its room, may now and then be seen to finish its turn by the colonist nearest it: they get OS_PitThought_GlassFishTurned (+4, 2 days), and a message says nobody else saw it move.
- Files: Source/PitGlassFishTurn.cs, Defs (Cesspit.xml OS_PitGlassFish, Pending_HomeKeepsakes2), Source/AudioGen/cloud/PitArt_HomeKeepsakes2.py, Textures/OpenSeas/Cesspit/PitGlassFishTurned.png Compiled clean.

## 2026-12-12, round 530: cake for the dishwasher (phase 2, parallel batch 9)
- Design round 1643. When the night's closing up is still to come, leftover cake slices are kept on the counter ("Cake kept by for whoever closes up").
- Files: Source/SushiBar.cs, Defs (Pending_SushiBar11) Compiled clean.

## 2026-12-12, round 531: the old plate goes cheap (phase 2, parallel batch 9)
- Design round 1644. An old plate held back from the critic or a magnate is now marked down ("Marked down").
- Files: Source/SushiBar.cs Compiled clean.

## 2026-12-12, round 532: what the kraken's arms leave (phase 2, parallel batch 9)
- Design round 1647. A diver a great tentacle grabs and lets go keeps "held by the garden" (OS_PitThought_TentacleHeld, -2, 1 day).
- Files: Source/PitKrakenArms.cs, Defs (Pending_KrakenTun), Source/AudioGen/cloud/PitArt_KrakenTun.py, Textures/OpenSeas/Cesspit/PitSuckerRing.png Compiled clean.

## 2026-12-12, round 533: the dust bear's husk (phase 2, parallel batch 9)
- Design round 1648. A dried-up dust bear now gives warning a quarter of an hour before it wakes: a puff of dust, "a leg twitches", and a message once per bear, so there is still time to butcher it.
- Files: Source/PitTun.cs, Defs (Pending_KrakenTun), Source/AudioGen/cloud/PitArt_KrakenTun.py, Textures/OpenSeas/Cesspit/PitDustBearHusk.png Compiled clean.

## 2026-12-12, round 534: sulphur crystals from the chimneys (phase 2, parallel batch 9)
- Design round 1649. Each sulphur chimney now has a "Break off the crystals" button until someone has tried it.
- Files: Source/PitSulphur.cs, Defs (Cesspit.xml OS_PitFeature_SulphurChimney, Pending_BrineSulphur), Source/AudioGen/cloud/PitArt_BrineSulphur.py, Textures/OpenSeas/Cesspit/PitSulphurCrystals.png Compiled clean.

## 2026-12-12, round 535: the brinicle's finger (phase 2, parallel batch 9)
- Design round 1650. On the brinicle field, about twice a day a brinicle near a diver reaches the floor: a message, and a finger of ice creeps out from its foot in one of eight directions, a cell at a time for five to eight cells, stopping at rock, with frost puffing up ("crackle").
- Files: Source/PitBrinicle.cs, Source/PitBrine.cs Compiled clean.

## 2026-12-12, round 536: the beat carries the water pennies and the doves (phase 2, parallel batch 9)
- Design round 1651. On the beating heart, on the same beat the pulse fleas leap, every water penny now tumbles two or three cells on round the middle of the layer, all clockwise at a jog, so by day the floor runs with red rivers; pennies fleeing, frenzied or clamped flat after a hit stay put.
- Files: Source/PitPulse.cs, Defs (Pending_CrownBends) Compiled clean.

## 2026-12-12, round 537: a mouthful of the hole's bubbles (phase 2, parallel batch 9)
- Design round 1652. When the hole breathes out, each colonist it catches within six cells who does not breathe water gets a little air back (PitBreath.AirBack), with one message naming them all and "a mouthful of air" over the first.
- Files: Source/PitBreath.cs Compiled clean.

## 2026-12-12, round 538: cold day, hot plates (phase 2, parallel batch 9)
- Design round 1653. On a freezing day a diner who wants raw fish is given a stew, hotpot or grilled plate if the bar has one, and a diner who eats anything takes a hot plate while one lasts.
- Files: Source/SushiBar.cs Compiled clean.

## 2026-12-12, round 539: a longer bench, a longer queue (phase 2, parallel batch 9)
- Design round 1654. With two waiting benches within six cells of a bar, its queue holds six instead of four: the first three wait at the nearer bench and the rest at the other, with bench tea poured wherever each waits (with numbered tickets on, only the first two sit, as before).
- Files: Source/SushiBar.cs, Source/BarProgress.cs, Source/BarTables.cs Compiled clean.

## 2026-12-12, round 540: the drunk glass flowers look dark (phase 2, parallel batch 10)
- Design round 1645. A glass flower a light-eater aye-aye has drunk is now drawn dark until dawn: smoky glass, dimmed petals, a black cup with one glint (Building_PitGlassFlower, GlassFlowerDark art matching each lit twin).
- Files: Source/PitLightEater.cs, Source/PitGlow.cs, Defs (Cesspit.xml OS_PitFeature_GlassFlower), Source/AudioGen/cloud/PitArt_LightEater.py, Textures/OpenSeas/Cesspit/Features/GlassFlowerDark/ Compiled clean.

## 2026-12-12, round 541: the black maw's milk teeth and the tooth fairy (phase 2, parallel batch 10)
- Design round 1646. When the black maw closes, the new teeth push out two or three old milk teeth beside the new rows (OS_PitMawMilkTooth, a small find).
- Files: Source/PitMaw.cs, Defs (Pending_LightEater), Source/AudioGen/cloud/PitArt_LightEater.py, Textures/OpenSeas/Cesspit/PitMawMilkTooth.png Compiled clean.

## 2026-12-12, round 542: the clockwork snail is heard ticking (phase 2, parallel batch 10)
- Design round 1655. A diver within 10 cells of a clockwork snail still counting down hears it tick, a slow brass tick-tock (OS_Pit_SnailTick); in its last stretch it ticks fast (OS_Pit_SnailHurry), with a message once as it starts to hurry ("Out on the field the bells are very still.").
- Files: Source/PitTricks.cs, Source/PitStir.cs, Defs (Pending_StirTricks), Source/AudioGen/cloud/PitStirTricksAudio.py, Sounds/OpenSeas/Cesspit/SnailTick*.wav, SnailHurry1.wav, SnailStop1.wav Compiled clean.

## 2026-12-12, round 543: the snow crab march is heard and watched (phase 2, parallel batch 10)
- Design round 1656. A diver near the marching snow crabs hears hundreds of legs pattering across the ice (OS_Pit_CrabMarch).
- Files: Source/PitMarch.cs, Source/PitMapMemory.cs, Source/PitStir.cs, Defs (Pending_StirTricks), Source/AudioGen/cloud/PitStirTricksAudio.py, Sounds/OpenSeas/Cesspit/CrabMarch*.wav Compiled clean.

## 2026-12-12, round 544: what the cesspit remembers, its own page (phase 2, parallel batch 10)
- Design round 1657. The pit log window has a third tab, "Remembered": the pieces of the cesspit's history learned so far, each with a small grey note of how it was learned, by whom and on what day ("Made out, in the mosaics, by Ana, ..."), saved as PitLog.historyBy.
- Files: Source/PitHistory.cs, Source/PitLog.cs Compiled clean.

## 2026-12-12, round 545: pictures of what the cesspit remembers (phase 2, parallel batch 10)
- Design round 1658. Each of the fourteen history pieces now has a little mosaic picture beside it on the "Remembered" page, laid in tiles with a terracotta border as if lifted from the drowned hall's floor (the town and its well, fish down the well, the first diver, the bell beside an empty chain, the bowed statues, the egg orchard's lilac hand, the open eye, the whirlpool off the white beach and the rest).
- Files: Source/PitHistory.cs, Source/PitLog.cs, Source/AudioGen/cloud/PitArt_BiomesHistory.py, Textures/OpenSeas/Cesspit/History/ Compiled clean.

## 2026-12-12, round 546: the fish rise to the rain (phase 2, parallel batch 10)
- Design round 1659. In ordinary daytime rain on the cesspit's own sea (not snow, not a thunderstorm), the shallows' five fish come up to it: ripples where they rise, a small splash now and then and a glassy plink (OS_Pit_RainRise).
- Files: Source/PitRainRise.cs, Source/PitHunt.cs, Source/PitShoreFishing.cs, Defs (Pending_Surface3) Compiled clean.

## 2026-12-12, round 547: a rainbow into the cesspit (phase 2, parallel batch 10)
- Design round 1660. When daytime rain stops on the cesspit's sea and the sky is bright again, one time in two (at most once a day) a rainbow stands over the crystal water for an hour, one foot on the sand and the other straight down the whirlpool, fading in and out.
- Files: Source/PitRainbow.cs, Source/PitHunt.cs, Defs (Pending_Surface3), Source/AudioGen/cloud/PitArt_Surface3.py, Textures/OpenSeas/Cesspit/PitRainbow.png Compiled clean.

## 2026-12-12, round 548: thin fish (phase 2, parallel batch 10)
- Design round 1661. The other way from fat fish: a tank by the bar left unfed seven days running, while the bar is open, drops every fish stack in the tanks near the bar one specimen grade (ordinary and legendary are left alone; a look the lower grade cannot have goes plain, and fattened fish lose their fat).
- Files: Source/SushiBar.cs Compiled clean.

## 2026-12-12, round 549: the spotless year (phase 2, parallel batch 10)
- Design round 1662. At the fourth clean bill inside a year with no fine between, an "A spotless year" letter comes, and until the next fine a long wait costs a quarter star less ("though a house with a spotless year behind it is given some patience"; not at banquets or with the host rattled).
- Files: Source/SushiBar.cs, Source/BarCertificate.cs, Source/AudioGen/cloud/PitArt_SushiBar.py, Textures/OpenSeas/Cooking/CertificateRibbon.png Compiled clean.

## 2026-12-12, round 550: the lamprey's ring (phase 2, parallel batch 10)
- Design round 1665. The first time a pitch lamprey comes off a diver it leaves a ring of small pale tooth marks on the torso for good (OS_PitLampreyRing, harmless), with a message.
- Files: Source/PitScars.cs, Source/PitLamprey.cs, Defs (Pending_ScarsThoughts) Compiled clean.

## 2026-12-12, round 551: moods from the deep, looked over (phase 2, parallel batch 10)
- Design round 1666. Seen moods now need a diver awake with working eyes (the general dive thoughts, the looking-glass arowana and everything through PitThoughts.Near); the stockpot donkey's smell still reaches a blind or sleeping diver.
- Files: Source/PitThoughts.cs, Source/PitKitchen.cs, Defs (Pending_ScarsThoughts) Compiled clean.

## 2026-12-12, round 552: the bends on the Surface button, and the ears popping (phase 2, parallel batch 10)
- Design round 1667. On layer 3 or deeper, the Surface button's description names the divers who would get the bends if the party came up now, and how many seconds more on the layer lets the pressure out (or that everyone has lingered long enough).
- Files: Source/PitBends.cs, Source/CesspitDive.cs, Source/PitHunt.cs Compiled clean.

## 2026-12-12, round 553: the crownfish's favour (phase 2, parallel batch 10)
- Design round 1668. When a crownfish's look finds a diver worth keeping, it now also lets fall one of its gold-tipped spines at their feet with a few sparks, and the diver keeps it (OS_PitCrownSpine, a curio); a diver is only looked at once in their life.
- Files: Source/PitCrown.cs, Defs (Pending_CrownBends2), Source/AudioGen/cloud/PitArt_CrownBends2.py, Textures/OpenSeas/Cesspit/PitCrownSpine.png Compiled clean.

## 2026-12-12, round 554: the leedsichthys goes over (phase 2, parallel batch 10)
- Design round 1669. At night on the fossil bed a diver near the leedsichthys may hear the water going through it like wind through a barn (OS_Pit_LeedsPass, a low slow rush with the beat of the gill covers, at most once an hour).
- Files: Source/PitFossils.cs, Defs (Pending_Creatures2), Source/AudioGen/cloud/PitAudio_Creatures2.py, Sounds/OpenSeas/Cesspit/LeedsPass*.wav Compiled clean.

## 2026-12-12, round 555: the trilobites moult (phase 2, parallel batch 10)
- Design round 1670. By day on the fossil bed a wild trilobite now and then creeps out of its old shell, leaving it on the floor with a "*crick*" (OS_PitTrilobiteMoult, a small curio, at most two a visit); the first time on a visit a message says it left the shell whole, down to the eyes, and empty.
- Files: Source/PitFossils.cs, Defs (Pending_Creatures2), Source/AudioGen/cloud/PitArt_Creatures2.py, Textures/OpenSeas/Cesspit/PitTrilobiteMoult.png Compiled clean.

## 2026-12-12, round 556: a word from a regular (phase 2, parallel batch 10)
- Design round 1671. While the host is rattled and at their post, a regular seated at the bar says something kind ("Rough day? You're doing fine"), and the host is steadied for the rest of the night: the extra half star for a rattled long wait is not charged, and the bar's pane says who steadied them.
- Files: Source/SushiBar.cs, Defs (Pending_SushiBar14) Compiled clean.

## 2026-12-12, round 557: the apprentice steps in (phase 2, parallel batch 10)
- Design round 1672. When the host is rattled and the bar has an apprentice, the other of the two takes the night's first long wait themselves if they are fit and near: that wait costs only the normal stars, without the rattled half star, and the review says who took it over.
- Files: Source/SushiBar.cs Compiled clean.

## 2026-12-12, round 558: the pearled pearlfish sleeps in the bedroom (phase 2, parallel batch 10)
- Design round 1675. A pearled pearlfish set down indoors in a room with a bed sleeps along with whoever sleeps there: each colonist asleep in a bed in that room gets "slept by the pearled pearlfish" (OS_PitThought_SleptByPearlfish, +2, renewed while they sleep; "I slept like that too.
- Files: Source/PitPearledPearlfishSleep.cs, Defs (Cesspit.xml OS_PitPearledPearlfish, Pending_HomeFinds3) Compiled clean.

## 2026-12-12, round 559: the kettle egg cases keep their warmth (phase 2, parallel batch 10)
- Design round 1676. The kettle octopus's empty egg cases, glued to a flake of black vent stone still warm from the hottest crack, give off about a torch's heat at home, so a cold room is a little less cold (CompPitKettleEggCases).
- Files: Source/PitKettleEggWarmth.cs, Defs (Cesspit.xml OS_PitKettleEggCases) Compiled clean.
