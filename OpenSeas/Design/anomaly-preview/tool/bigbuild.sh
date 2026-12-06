#!/bin/sh
# Paints the big anomalies into Aquatic\Textures\OpenSeas\Tides\Big and writes ..\batch2-big-bodies.png to look at.
cd "$(dirname "$0")"
M=../../..
OUTDIR="${OUTDIR:-$TEMP/os-big}"
mkdir -p "$OUTDIR"
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -optimize+ -out:"$(cygpath -w "$OUTDIR/big.exe")" -r:System.Drawing.dll "$(cygpath -w $M/Source/LeviathanArt.cs)" "$(cygpath -w $M/Source/FeederArt.cs)" "$(cygpath -w $M/Source/ArtGen/BigAnomalies.cs)" BigMain.cs 2>&1 | grep -v "warning" | head -30
"$OUTDIR/big.exe" "$(cygpath -w $M/Aquatic/Textures/OpenSeas/Tides/Big)" "$(cygpath -w ../batch2-big-bodies.png)"
