#!/bin/sh
# Builds 1.7/Assemblies/OceanBridge.dll (or OUT=...) with the .NET Framework C# 5 compiler against RimWorld 1.7's own libraries.
cd "$(dirname "$0")"
G='D:\SteamLibrary\steamapps\common\RimWorld'
H='D:\SteamLibrary\steamapps\workshop\content\294100\2009463077\1.7\Assemblies\0Harmony.dll'
OUT="${OUT:-..\1.7\Assemblies\OceanBridge.dll}"
/c/Windows/Microsoft.NET/Framework64/v4.0.30319/csc.exe -nologo -nostdlib -noconfig -optimize+ -target:library \
  -out:"$OUT" \
  -r:"$G\System.Private.CoreLib.dll" -r:"$G\System.Runtime.dll" -r:"$G\System.Collections.dll" -r:"$G\netstandard.dll" \
  -r:"$G\System.Linq.dll" -r:"$G\System.Core.dll" -r:"$G\Assembly-CSharp.dll" -r:"$G\UnityStubs.dll" -r:"$H" *.cs
