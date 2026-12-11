# Fish redraw / cesspit loop log

- 2026-12-10 (Windows session): fallback for fish animals with no picture switched to the item icon (FishKinds.cs Graphic_FishAnimal); VCEF_RawLobster taken out of the hand-drawn set; 46 reference item pictures copied to items/. Nothing redrawn yet.
- 2026-12-10 (Windows session): all 46 drawn by hand in Source/AudioGen/cloud/RedrawArt.py (one function per creature, each checked beside its item picture), written to Textures/OpenSeas/FishAnimal/<def>_east/_south/_north.png; wired through FishKinds.Redrawn (VCEF_RawLobster included) and 46 measured FishFillData entries (the old RawLobster entry replaced). OpenSeas.dll built and installed. Phase 1 is done.
