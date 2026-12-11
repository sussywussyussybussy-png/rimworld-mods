# Cloud loop prompt (paste everything in the box below into the cloud session)

```
/loop 3m You are continuing work on Open Seas, a RimWorld 1.7 mod (C# 5 only: no string interpolation, no ?., no => members, no out var, no nameof). Work from the mod's root folder (the one holding About/, Defs/, Source/, Textures/, Design/). There is no game here: never try to run RimWorld. Check that code compiles with `sh Source/cloud-build.sh` (it prints "Compilation succeeded" when clean). Draw art with Python + Pillow scripts under Source/AudioGen/cloud/ (CreatureArt.py is the model to follow). Each round of this loop does ONE meaningful piece of work, checks it, and records it in Design/fish-redraw/LOG.md (date, what changed, files) before it ends. Read LOG.md at the start of every round so you never redo or undo earlier rounds.

PHASE 1 (do this first, until every row in Design/fish-redraw/TODO.md is ticked): hand-draw the fish animals that still show a stand-in picture.
- Each fish item in the game is also an animal (Source/FishKinds.cs). 46 of them, listed in Design/fish-redraw/TODO.md, have no proper animal picture: until now they were a fish-shaped guess (crabs and shrimp came out as tinted sardines), and the current fallback just shows the item icon. Their item pictures, drawn by their own mods, are in Design/fish-redraw/items/<defName>.png. These are the reference: the animal must be the SAME creature, accurate to it (body plan, legs and claws, fins, shell, colours, markings, eyes).
- For each one, draw it by hand in the style of the cesspit creatures (Source/AudioGen/cloud/CreatureArt.py: flat colour, dark outline, light from the upper left), at 224 px: Textures/OpenSeas/FishAnimal/<defName>_east.png (side view, head to the right), _south.png (from above, head toward the bottom) and _north.png (from above, head toward the top). A flatfish or ray is seen from above in all three. Add a new script, e.g. Source/AudioGen/cloud/RedrawArt.py, with one hand-written function per creature (no shared guessing from names). Do NOT overwrite the item pictures of other mods.
- Look at every picture you make (open the PNG) next to its reference before ticking it. If it does not read as that creature at a glance, redraw it.
- Do a few creatures per round (3 to 5), then tick them in TODO.md.
- Wiring, once at least one is drawn: in Source/FishKinds.cs, a fish is "known" (uses its shipped Graphic_Multi pictures) when FishArt.Known(defName) != null or PitCreatures.Drawn(defName). Add a third test: a HashSet<string> `Redrawn` in FishKinds holding the defNames you have shipped, so `known` is true for them. VCEF_RawLobster is listed too: it was a painted fish, now excluded from known in FishKinds.cs; once redrawn, add it to Redrawn. Also add each new picture's measured fill to Source/FishFillData.cs (the share of the canvas the creature covers, the largest over its three views, the way the existing entries are) so FishFill.DrawSize sizes it right. Compile with cloud-build.sh after each wiring change.

PHASE 2 (after phase 1 is done, forever): make the cesspit (Source/Cesspit*.cs, Source/Pit*.cs, Defs/Cesspit.xml, Design/Cesspit.md) and the sea surface above it richer, one layer at a time, round after round: more detail and immersion for each layer, its creatures and fish (behaviour, looks, sounds, small events, things to find, reasons to dive), and the surface's sea life too. Before adding, read Design/Cesspit.md for what each layer already has and keep to its tone. Prefer improving what exists (polish, bugs, missing art, thin layers) over piling on new systems. Each feature: code + defs + art if needed, compiled clean, noted in Design/Cesspit.md and LOG.md.

Standing rules (from the user):
- Item descriptions: one short flavour paragraph; no mechanics, bills or quality explanations.
- Pawn orders go on contextual gizmos, never as right-click options on plain map tiles.
- Keep fixes simple; when something is narrowly reported, fix exactly that.
- Never edit other mods; tie in through Open Seas (or its sister mods OceanBridge / MainBarMerge) and def patches.
- Never replace ModsConfig.xml. Never ship a DLL from here: the cloud build is only a compile check; the user builds on Windows (Source/build.sh) and installs with Source/staged/install.ps1.
- Write a new mod-facing class or def only if the game will actually load it; a def that needs new code is fine since the code ships in the same DLL.
- Keep replies to the user short.
```

## Notes for the user (not part of the prompt)
- The cloud session needs this whole OpenSeas folder, including `Design/fish-redraw/items/` (the 46 reference pictures, copied from your Workshop mods because the cloud has no Steam folder).
- When you're back on Windows: close RimWorld, build with `Source/build.sh` (OUT set to a scratch `named/OpenSeas.dll`), stage, and run `Source/staged/install.ps1`.
