#!/bin/sh
# Builds 1.7/Assemblies/PerspectiveShiftFixes.dll (or OUT=...) with the .NET Framework C# 5 compiler against RimWorld 1.7.
cd "$(dirname "$0")"
G='D:\SteamLibrary\steamapps\common\RimWorld'
H='D:\SteamLibrary\steamapps\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll'
OUT="${OUT:-..\1.7\Assemblies\PerspectiveShiftFixes.dll}"
mkdir -p ../1.7/Assemblies
R=""
for a in System.Private.CoreLib System.Runtime mscorlib netstandard System System.Core System.Collections System.Linq System.Reflection.Primitives System.Reflection.Emit.ILGeneration Assembly-CSharp UnityStubs; do R="$R -r:${G}/${a}.dll"; done
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -nostdlib -noconfig -codepage:65001 -optimize+ -nowarn:1701,1702 -target:library \
  -out:"$OUT" $R -r:"$H" Fixes.cs
