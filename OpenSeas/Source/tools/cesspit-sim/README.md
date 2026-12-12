# Cesspit layout harness

Runs a cesspit layer's layout offline and draws it, so a layout change can be checked without RimWorld.

    python run.py Hotel                      # 250x250, seed 1  -> out/Hotel.png
    python run.py Fair --size 160 --seed 5   # map size and seed
    sh rsweep2.sh . sweep.txt rlist_all.txt 200 3   # every layer, one summary line each
    python blobs.py out/Hotel.png            # solid blocks of wall (dead space nobody can enter)

It compiles the real `PitLayouts.cs` and `PitPlaces*.cs` from `OpenSeas/Source` against `Stubs.cs` (a small stand-in
for Verse/RimWorld), reads defs from `OpenSeas/Defs` and `Source/staged/files/Defs`, and writes `Consts.cs` itself.
`SIM_SRC` points it at another copy of Source; `SIM_CSC` picks the compiler. A spring layer of the first eight (Garden, Glass, Twilight, Vents, Dark,
Bone, Mirror, Unbottom) is made by its layer's plain genstep, `OS_CesspitLayerN`; run.py finds those from PitBiomes.cs
(`GENSTEP` overrides). On Windows it uses the .NET Framework
csc; elsewhere it needs mono (`mcs`, `mono`) and System.Drawing (libgdiplus). Only tested on Windows.
It builds `sim.exe` next to itself (git-ignored). On the player's machine, don't run it inside the live mod folder:
copy this folder somewhere else and set `SIM_SRC` to the mod's Source, so no stray .exe sits in the mod.

What the summary line says:
- `connectCut=N`: walls/pieces the connector had to cut to join every open area to the hole. Should be 0 (above 0
  means a layout boxed something in and the game punched a hole through it).
- `SHUT IN: N cells`: measured before connecting; with connectCut=0 it is a pocket the crumb fill closed (fine).
- `MISSING DEFS`: a piece the layout asks for that no def defines.
- then counts of every piece placed (`ShootingGallery=12`).

The picture: 4 px per cell, north up, legend 260 px wide on the right. Wall is (60,58,70), rock (48,36,30), floors
main (196,186,160) / hi (232,226,206) / lo (120,112,100); pieces get a colour hashed from their name; the yellow
circle is the hole, and anything outlined in red is what the connector cut. To find a piece, look for its yard or floor colour: the hash is .NET's Random and can't be
reproduced in Python.

Lists: `rlist.txt` the 59 built layers, `rlist2u.txt` the 35 natural ones, `rlist_all.txt` all 94.
