#!/bin/sh
cd "$(dirname "$0")"
SRC=/d/SteamLibrary/steamapps/common/RimWorld/Mods/OpenSeas/Source
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -optimize+ -out:anom.exe -r:System.Drawing.dll "$(cygpath -w $SRC/LeviathanArt.cs)" "$(cygpath -w $SRC/FeederArt.cs)" "$(cygpath -w $SRC/AnomalyPaint.cs)" Preview.cs AnomalyMain.cs 2>&1 | grep -v "warning" | head -20
./anom.exe ..
