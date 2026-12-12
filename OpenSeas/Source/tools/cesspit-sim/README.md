# Offline cesspit layout harness

Runs a layer's layout (PitLayouts.cs + PitPlaces*.cs) outside the game, against small stand-ins for the RimWorld API
(Stubs.cs), and draws the result to a PNG: floors, walls, rock, every feature in its own colour with a legend, the
hole, and in red anything the generator's joining-up (Connect) would cut through.

    python run.py Kitchen Boatyard Parlour [--seed N] [--size 250]     ->  out/<Key>.png

It prints, per layer: what was placed and how many; SHUT IN cells (open ground nothing can walk to before Connect);
MISSING DEFS (a feature name the layout asks for that no def has: in the game that is silently nothing).
Feature defs (and sizes) are read from Defs/ and staged/files/Defs/ (staged wins). Run it from a copy outside the mod
(the .exe it builds should not sit in the mod folder): copy this folder to a scratch place and edit SRC in run.py.
Needs the .NET Framework csc (C:/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe) and Python 3.
