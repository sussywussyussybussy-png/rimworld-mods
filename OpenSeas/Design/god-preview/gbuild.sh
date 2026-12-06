#!/bin/sh
cd "$(dirname "$0")"
SRC=/d/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -optimize+ -out:god.exe -r:System.Drawing.dll "$(cygpath -w $SRC/LeviathanArt.cs)" "$(cygpath -w $SRC/FeederArt.cs)" "$(cygpath -w $SRC/GodPaint.cs)" Preview.cs GodMain.cs 2>&1 | grep -v "warning" | head -20
./god.exe out
