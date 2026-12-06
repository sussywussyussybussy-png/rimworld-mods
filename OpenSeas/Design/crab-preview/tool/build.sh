#!/bin/sh
# Paints the Beachcomber outside the game and saves pictures of him next to this folder.
#   sh build.sh          -> ..\crab_old.png, ..\crab_sheet.png
#   sh build.sh icons    -> also writes the item pictures to Textures\OpenSeas\Crab
cd "$(dirname "$0")"
SRC=/d/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -optimize+ -out:crab.exe -r:System.Drawing.dll "$(cygpath -w $SRC/LeviathanArt.cs)" "$(cygpath -w $SRC/FeederArt.cs)" "$(cygpath -w $SRC/CrabPaint.cs)" "$(cygpath -w $SRC/CrabPincerPose.cs)" "$(cygpath -w ../../whale-preview/tool/Preview.cs)" CrabMain.cs CrabIcons.cs 2>&1 | grep -v "warning" | head -30
if [ "$1" = "icons" ]; then ./crab.exe .. icons "$(cygpath -w ../../../Textures/OpenSeas/Crab)"; else ./crab.exe ..; fi
