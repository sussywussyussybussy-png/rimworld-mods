# Builds the aquatic anomalies' assembly (Aquatic/Assemblies/OpenSeas.Tides.dll), against the game and OpenSeas.dll.
#   powershell -ExecutionPolicy Bypass -File Build.ps1                       -> everything, into Aquatic/Assemblies
#   powershell -ExecutionPolicy Bypass -File Build.ps1 -Species Gorge,Table -Out C:\temp\check.dll
#        -> the framework (Source/Tides/*.cs) plus only those species (Source/Tides/Species/<Name>.cs), into a test
#           file of your own: lets several people work on different species at once without breaking each other.
# C# 5 (the .NET Framework compiler): no string interpolation, no ?. , no expression-bodied members, no out var.
param(
    [string]$Game = 'D:\SteamLibrary\steamapps\common\RimWorld',
    [string]$BaseMod = "$Game\Mods\OpenSeas",
    [string[]]$Species = @(),
    [string]$Out = ''
)
$ErrorActionPreference = 'Stop'
if (-not $Out) {
    $dir = Join-Path $PSScriptRoot '../../Aquatic/Assemblies'
    New-Item -ItemType Directory -Force $dir | Out-Null
    $Out = Join-Path $dir 'OpenSeas.Tides.dll'
}
$refs = 'System.Private.CoreLib','System.Runtime','mscorlib','netstandard','System','System.Core','System.Collections','System.Linq','System.Reflection.Primitives','System.Reflection.Emit.ILGeneration','Assembly-CSharp','UnityStubs','Waylith' | ForEach-Object { "-r:$Game/$_.dll" }
$harmony = Join-Path (Split-Path (Split-Path $Game)) 'workshop/content/294100/2009463077/1.7/Assemblies/0Harmony.dll'
$src = @(Get-ChildItem -LiteralPath $PSScriptRoot -Filter '*.cs' | ForEach-Object FullName)
$speciesDir = Join-Path $PSScriptRoot 'Species'
if ($Species.Count -gt 0) {
    $names = @($Species | ForEach-Object { $_ -split ',' } | Where-Object { $_ })
    foreach ($n in $names) { $f = Join-Path $speciesDir ($n.Trim() + '.cs'); if (Test-Path $f) { $src += $f } else { Write-Error "no species file $f" } }
} else {
    $src += @(Get-ChildItem -LiteralPath $speciesDir -Filter '*.cs' -Recurse | ForEach-Object FullName)
}
& "$env:WINDIR/Microsoft.NET/Framework64/v4.0.30319/csc.exe" -nologo -nostdlib -noconfig -codepage:65001 -optimize+ -nowarn:1701,1702 -target:library "-out:$Out" @refs "-r:$harmony" "-r:$BaseMod/1.7/Assemblies/OpenSeas.dll" @src
exit $LASTEXITCODE
