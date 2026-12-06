# Installs what is staged here into the Open Seas mod: the new DLLs and the def/texture files that go with them.
# They are kept apart until RimWorld is closed, because a mod DLL must never be swapped under a running game and the
# new defs name classes that only the new DLLs have.
#   staged\dlls\OpenSeas.dll         -> 1.7\Assemblies\OpenSeas.dll
#   staged\dlls\OpenSeas.Tides.dll   -> Aquatic\Assemblies\OpenSeas.Tides.dll
#   staged\dlls\OceanBridge.dll      -> ..\OceanBridge\1.7\Assemblies\OceanBridge.dll
#   staged\files\<path>              -> <mod folder>\<path>
# The DLLs being replaced are kept in Source\old_dlls; files being overwritten are kept in staged\replaced.
$ErrorActionPreference = 'Stop'
$staged = Split-Path -Parent $MyInvocation.MyCommand.Path
$mod = Split-Path -Parent (Split-Path -Parent $staged)

if (Get-Process -Name 'RimWorld*' -ErrorAction SilentlyContinue) {
    Write-Host 'RimWorld is running. Close it first, then run this again. Nothing was changed.' -ForegroundColor Yellow
    exit 1
}

$stamp = Get-Date -Format 'HHmmss'
$old = Join-Path $mod 'Source\old_dlls'
New-Item -ItemType Directory -Force $old | Out-Null
$done = @()

$dlls = @(
    @{ From = 'dlls\OpenSeas.dll';       To = '1.7\Assemblies\OpenSeas.dll' },
    @{ From = 'dlls\OpenSeas.Tides.dll'; To = 'Aquatic\Assemblies\OpenSeas.Tides.dll' },
    # the Ocean Floor + Ocean Overhaul bridge, a mod of its own beside this one
    @{ From = 'dlls\OceanBridge.dll';    To = '..\OceanBridge\1.7\Assemblies\OceanBridge.dll' }
)
foreach ($d in $dlls) {
    $from = Join-Path $staged $d.From
    $to = Join-Path $mod $d.To
    if (-not (Test-Path $from)) { continue }
    if (Test-Path $to) {
        if ((Get-FileHash $from).Hash -eq (Get-FileHash $to).Hash) { $done += "already in place: $($d.To)"; continue }
        Copy-Item $to (Join-Path $old ((Split-Path -Leaf $to) + ".$stamp.old")) -Force
    }
    Copy-Item $from $to -Force
    if ((Get-FileHash $from).Hash -ne (Get-FileHash $to).Hash) { throw "Copy of $($d.To) did not verify." }
    $done += "installed: $($d.To)"
}

$files = Join-Path $staged 'files'
if (Test-Path $files) {
    $replaced = Join-Path $staged "replaced\$stamp"
    foreach ($f in Get-ChildItem $files -Recurse -File) {
        $rel = $f.FullName.Substring($files.Length + 1)
        $to = Join-Path $mod $rel
        if (Test-Path $to) {
            if ((Get-FileHash $f.FullName).Hash -eq (Get-FileHash $to).Hash) { continue }
            $keep = Join-Path $replaced $rel
            New-Item -ItemType Directory -Force (Split-Path -Parent $keep) | Out-Null
            Copy-Item $to $keep -Force
        }
        New-Item -ItemType Directory -Force (Split-Path -Parent $to) | Out-Null
        Copy-Item $f.FullName $to -Force
        $done += "placed: $rel"
    }
}

if ($done.Count -eq 0) { Write-Host 'Nothing to install: everything staged is already in place.' }
else { $done | ForEach-Object { Write-Host $_ }; Write-Host "Done ($($done.Count) items). Start RimWorld." -ForegroundColor Green }
