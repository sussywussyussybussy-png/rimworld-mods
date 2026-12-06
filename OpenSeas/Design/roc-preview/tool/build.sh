#!/bin/sh
# Paints Mother Carey (the fifth leviathan) outside the game and saves pictures of her next to this folder:
#   sh build.sh       -> the four pictures of her, next to this folder
#   sh build.sh tex   -> the storm gull textures and button icons, into Textures\OpenSeas\Gull
cd "$(dirname "$0")"
SRC=/d/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -optimize+ -out:roc.exe -r:System.Drawing.dll "$(cygpath -w $SRC/LeviathanArt.cs)" "$(cygpath -w $SRC/FeederArt.cs)" "$(cygpath -w $SRC/RocPaint.cs)" "$(cygpath -w ../../whale-preview/tool/Preview.cs)" RocMain.cs 2>&1 | grep -v "warning" | head -30
if [ "$1" = "tex" ]; then ./roc.exe "$(cygpath -w ../../../Textures/OpenSeas/Gull)" tex; else ./roc.exe ..; fi
