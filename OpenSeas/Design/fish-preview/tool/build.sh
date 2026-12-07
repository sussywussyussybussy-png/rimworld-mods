#!/bin/sh
# Builds the fish preview from the mod's own Source/FishArt.cs and writes ../fish_sheet.png and the game's pictures in Textures/OpenSeas/FishAnimal
cd "$(dirname "$0")"
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -optimize+ -out:fish.exe -r:System.Drawing.dll "$(cygpath -w ../../../Source/FishArt.cs)" Main.cs 2>&1 | grep -v "warning" | head -20
./fish.exe "$(cygpath -w "$PWD/../fish_sheet.png")" "$(cygpath -w "$PWD/../../../Textures/OpenSeas/FishAnimal")"
