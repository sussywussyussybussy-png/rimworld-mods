#!/bin/sh
# Paints the spreads and the Witnessed into Aquatic\Textures\OpenSeas\Tides\Spread and ...\Big, and writes
# ..\batch3-spreads.png and ..\batch4-witnessed.png to look at.
cd "$(dirname "$0")"
M=../../..
OUTDIR="${OUTDIR:-$TEMP/os-spread}"
mkdir -p "$OUTDIR"
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -optimize+ -out:"$(cygpath -w "$OUTDIR/spread.exe")" -r:System.Drawing.dll "$(cygpath -w $M/Source/LeviathanArt.cs)" "$(cygpath -w $M/Source/FeederArt.cs)" "$(cygpath -w $M/Source/ArtGen/SpreadAnomalies.cs)" SpreadMain.cs 2>&1 | grep -v "warning" | head -30
"$OUTDIR/spread.exe" "$(cygpath -w $M/Aquatic/Textures/OpenSeas/Tides/Spread)" "$(cygpath -w $M/Aquatic/Textures/OpenSeas/Tides/Big)" "$(cygpath -w $M/Aquatic/Textures/OpenSeas/Tides)" "$(cygpath -w ../batch3-spreads.png)" "$(cygpath -w ../batch4-witnessed.png)"
