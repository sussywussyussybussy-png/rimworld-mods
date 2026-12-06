#!/bin/sh
# Builds, with the .NET Framework C# 5 compiler against RimWorld 1.7:
#   1.7/Assemblies/SeafaringFix.dll              (or OUT=...)  from Fix.cs
#   1.7/Assemblies/SeafaringFix.DeckWeapons.dll  (or OUT2=...) from DeckWeapons.cs + ShipFaction.cs
# ONLY=1 builds just the first, ONLY=2 just the second.
cd "$(dirname "$0")"
G='D:\SteamLibrary\steamapps\common\RimWorld'
H='D:\SteamLibrary\steamapps\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll'
OUT="${OUT:-..\1.7\Assemblies\SeafaringFix.dll}"
OUT2="${OUT2:-..\1.7\Assemblies\SeafaringFix.DeckWeapons.dll}"
mkdir -p ../1.7/Assemblies
R=""
for a in System.Private.CoreLib System.Runtime mscorlib netstandard System System.Core System.Collections System.Linq System.Reflection.Primitives System.Reflection.Emit.ILGeneration Assembly-CSharp UnityStubs; do R="$R -r:${G}/${a}.dll"; done
CSC=/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe
FLAGS="-nologo -nostdlib -noconfig -codepage:65001 -optimize+ -nowarn:1701,1702 -target:library"
if [ "${ONLY:-}" != 2 ]; then
  $CSC $FLAGS -out:"$OUT" $R -r:"$H" Fix.cs || exit 1
fi
if [ "${ONLY:-}" != 1 ]; then
  # Mana Odyssey (compat only: its types are touched only when it is loaded)
  MO='D:\SteamLibrary\steamapps\workshop\content\294100\3846855664\Assemblies\AManaOdyssey.dll'
  $CSC $FLAGS -out:"$OUT2" $R -r:"$H" -r:"$MO" DeckWeapons.cs ShipFaction.cs ShipBlasts.cs SwimFacing.cs VmfGuard.cs FacingTrace.cs MouseInspect.cs FacingKeeper.cs DeckFx.cs ManaOdysseyFx.cs DeckTurrets.cs LookoutGuard.cs AnimOnDeck.cs DeckAiming.cs DeckLayers.cs Lighthouse.cs CrossMapChecks.cs || exit 1
fi
