# Voices the Heralds (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Heralds.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Heralds>]
# A shoal of silver hatchetfish with upturned eyes, following one person's reflection. Identity: small and glassy.
# Chitin-and-glass chitter around 5 kHz, tiny bells (a cluster of high, slightly mistuned strikes: a wind chime
# under water), clean and close ('open', nothing dulled: the brightness IS them). 44.1 kHz for the chitter.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Heralds'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 41000
$chit = 5200          # the chitter's ring
$bell = 2093          # the chime's root (C7): a glass rim, not a church

Use-OsRate 44100
# Chitter (race soundCall): the shoal talking among itself; watchful, then a quick agitated burst.
$all.AddRange(@(New-OsVariants -Dir "$Out\Chitter" -Name 'Chitter' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $c = [Bug]::Chitter($rng, $rng.Range(1.2, 1.8), $chit * $rng.Range(0.9, 1.1), 0.8 + 0.4 * $i)
            $m = New-Object Mixer
            $m.Add($c, 0, 1.0)
            $m.Add([Sea]::Bubbles($rng, 1.2, 10, 1800, 5000), 0.1, 0.2)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.9; MaxSec = 3.5; MinCentroid = 1500 }))

# The look-up: every eye in the shoal turns up at once. A cluster of glass chimes (root, minor third, a too-wide
# fifth) struck almost together, a shimmer of chitter, the chimes ringing down.
$all.AddRange(@(New-OsVariants -Dir "$Out\Chime" -Name 'Chime' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $ratios = @(1.0, 1.19, 1.52, 2.03, 2.41)
            $t = 0.0
            foreach ($r in $ratios) {
                $m.Add([Bell]::Strike($rng, $bell * $r * $rng.Vary(1, 0.012) * (0.94 + 0.03 * $i), $rng.Range(1.0, 1.6), 1.3), $t, $rng.Range(0.35, 0.6))
                $t += $rng.Range(0.015, 0.06)
            }
            $m.Add([Snd]::Mul([Bug]::Chitter($rng, 0.9, $chit, 2.0), 0.35), 0.05, 1.0)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.8; MaxSec = 3.5; MinCentroid = 1500; MinPeakHz = 1500 }))

# Scatter: the shoal bolting. A sharp little splash and a spray of tiny pops.
$all.AddRange(@(New-OsVariants -Dir "$Out\Scatter" -Name 'Scatter' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Splash($rng, 0.6), 0, 0.8)
            for ($k = 0; $k -lt 14; $k++) { $m.Add([Wet]::Pop($rng, $rng.LogRange(1500, 4200), 0.025), $rng.Range(0, 0.5), $rng.Range(0.15, 0.35)) }
            $m.Add([Snd]::Mul([Bug]::ClickTrain($rng, 0.4, 80, 25, $chit, 0.2), 0.5), 0.02, 0.6)
            , $m.Render()
        } -Expect @{ MinSec = 0.3; MaxSec = 2; MinOnsets = 0.5 }))  # the splash masks most of the pops as separate attacks

# Wounded: a glassy squeak, a click train that rises and stops.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Bug]::ClickTrain($rng, 0.35, 40, 160, $chit * 1.2, 0.15), 0, 1.0)
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.25, 2600, 4400, 0.6)), [Snd]::Perc(0.25, 0.01, 0.07)), 0.02, 0.45)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.2; MaxSec = 2; MinCentroid = 1500 }))

# Death: one chime, struck and falling out of tune, a drop into the water.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $st = [Bell]::Strike($rng, $bell * $rng.Range(1.1, 1.5), 1.6, 1.2)
            $st = [Snd]::ResampleF($st, [Snd]::Curve([Snd]::Sec($st), 0, 1.0, 0.3, 1.0, 1, 0.8))
            $m = New-Object Mixer
            $m.Add($st, 0, 0.8)
            $m.Add([Sea]::Splash($rng, 0.35), 0.25, 0.5)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.8; MaxSec = 3 }))

# The heralding (on camera, stereo): a bell played backwards swells into a full chord of glass chimes, every fish
# at once, and under it one sonar ping that does not come back.
$all.AddRange(@(New-OsVariants -Dir "$Out\Herald" -Name 'Herald' -Count 1 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Reverse([Bell]::Strike($rng, $bell * 0.5, 2.4, 1.0)), 0, 0.5)
            $ratios = @(1.0, 1.19, 1.5, 1.78, 2.0, 2.38, 3.0)
            foreach ($r in $ratios) { $m.Add([Bell]::Strike($rng, $bell * 0.5 * $r * $rng.Vary(1, 0.01), $rng.Range(2.5, 3.5), 1.2), 2.35 + $rng.Range(0, 0.05), 0.32) }
            $m.Add([Sea]::Sonar($rng, 820, 2.6, 0), 2.4, 0.45)
            $m.Add([Snd]::Mul([Bug]::Chitter($rng, 2.0, $chit, 2.5), 0.3), 2.4, 1.0)
            $mono = $m.Render()
            [Snd]::ReverbFdnStereo($mono, 0.3, 2.6, 7000, 0.02, 1.8)
        } -Expect @{ MinSec = 3.5; MaxSec = 9; MaxCorr = 0.97 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Centroid, PeakHz, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
