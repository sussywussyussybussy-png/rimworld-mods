# Voices the Gorge (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Gorge.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Gorge>]
# The Gorge is a black gullet, a huge eel-throat, and the loudest eater on the coast. Identity: an enormous throat
# (formant scale 0.6), a growl at ~45 Hz breathed through whatever it is eating, bone in every other bite, and
# water in all of it ('shallows'). Its chewing is a LOOP played map-wide while it eats; when it hunts there is NO
# sound at all (the C# cuts the loop dead): the silence is the design, so nothing here is "the hunting sound".
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Gorge'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 43000
$f0 = 46
$throat = 0.6

Use-OsRate 32000
# The chewing loop (3 variants; the sustainer picks one each bout). Loud by design: RMS -15 dB. Wet crunching,
# bones snapping, tearing, gulps, a growl through the food. Loops are exactly 6.5 s.
$all.AddRange(@(New-OsVariants -Dir "$Out\Chew" -Name 'ChewLoop' -Count 3 -Seed ($seed + 100) -Loop -Recipe {
            param($rng, $i)
            , [Wet]::ChewLoop($rng, 6.5, (2.6 + 0.4 * $i), (2.2 + 0.3 * $i), 0.8, 0.75)
        } -Expect @{ MinSec = 6.4; MaxSec = 6.6; MinOnsets = 1.5; MinActive = 0.7 } -Save @{ RmsDb = -15 }))

# One savage bite with bone (each time it tears a piece off, and on the hit that grabs a victim).
$all.AddRange(@(New-OsVariants -Dir "$Out\Bite" -Name 'Bite' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Bite($rng, 2.8, 1.0), 0, 1.0)
            $m.Add([Wet]::Crunch($rng, $rng.Int(5, 9), 0.22, 0.85), 0.03, 0.8)
            $m.Add([Wet]::Tear($rng, $rng.Range(0.35, 0.55)), 0.12, 0.7)
            $m.Add([Vox]::Growl($rng, 0.6, $f0, $throat), 0.05, 0.4)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 0.4; MaxSec = 3; MinOnsets = 0.3 }))  # one attack over a 2.5 s under-water tail

# The gulp when something is finished: a throat closing on a whole carcass, and the bubble coming back up.
$all.AddRange(@(New-OsVariants -Dir "$Out\Gulp" -Name 'Gulp' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Gulp($rng, 3.2), 0, 1.0)
            $m.Add([Wet]::Gulp($rng, 2.6), $rng.Range(0.35, 0.5), 0.7)
            $m.Add([Sea]::Bubbles($rng, 0.9, 30, 120, 600), 0.3, 0.4)
            $m.Add([Vox]::Growl($rng, 0.9, $f0 * 0.9, $throat), 0.5, 0.3)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 0.6; MaxSec = 4; MaxRolloff = 2500 }))

# The roar-scream on the lunge: it comes out of the silence. A huge low growl that tears up into a scream,
# water bursting around it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Roar" -Name 'Roar' -Count 3 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Growl($rng, 1.1, $f0 * 1.1, $throat), 0, 0.8)
            $scr = [Vox]::Scream($rng, $rng.Range(1.1, 1.5), $f0 * 2.2, $f0 * $rng.Range(6.5, 8.5), 0.62)
            $m.Add($scr, 0.25, 1.0)
            $m.Add([Snd]::LP([Snd]::Resample($scr, 0.5), 900, 0.7), 0.28, 0.6)
            $m.Add([Sea]::Splash($rng, 2.8), 0.15, 0.9)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 1.2; MaxSec = 4.5; MinLow = 0.05 }))

# Idle / presence (race soundCall, only while not hunting): a wet, contented gurgle-grunt from a full belly.
$all.AddRange(@(New-OsVariants -Dir "$Out\Idle" -Name 'Idle' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Gurgle($rng, 2.2, 1.0), 0, 0.7)
            $m.Add([Vox]::Growl($rng, 1.0, $f0 * 0.9, $throat), 0.3, 0.8)
            $m.Add([Wet]::Squelch($rng, 0.4, 300, 120, 4), 1.1, 0.5)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 1.2; MaxSec = 5.5; MaxRolloff = 2500; MinLow = 0.05 }))

# Wounded: a short bellow with a squeal on top.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Growl($rng, 0.7, $f0 * 1.3, $throat), 0, 1.0)
            $m.Add([Vox]::Scream($rng, 0.5, $f0 * 4, $f0 * 7, 0.7), 0.08, 0.55)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 0.4; MaxSec = 3 }))

# Death: a long drowned moan, a last gulp that never finishes, bubbles.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Moan($rng, 2.6, $f0 * 1.2, $throat), 0, 1.0)
            $m.Add([Vox]::Growl($rng, 0.8, $f0, $throat), 0, 0.5)
            $m.Add([Wet]::Gulp($rng, 3.5), 2.3, 0.8)
            $m.Add([Sea]::Bubbles($rng, 1.4, 22, 90, 500), 2.4, 0.5)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 2.5; MaxSec = 7; MaxRolloff = 2000 }))

# Ramming a hull: a great blunt thud, planks cracking, a splash.
$all.AddRange(@(New-OsVariants -Dir "$Out\Ram" -Name 'Ram' -Count 2 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $lo = $rng.Range(55, 70)
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.35, $lo * 1.6, $lo * 0.6, 1)), [Snd]::Perc(0.35, 0.002, 0.09)), 0, 1.0)
            $m.Add([Wet]::Crunch($rng, $rng.Int(6, 11), 0.3, 0.6), 0.01, 0.8)
            $m.Add([Sea]::Splash($rng, 2.2), 0.02, 0.6)
            $m.Add([Vox]::Growl($rng, 0.6, $f0, $throat), 0.1, 0.35)
            , [Snd]::Space([Snd]::Distort($m.Render(), 1.4), 'open')
        } -Expect @{ MinSec = 0.5; MaxSec = 4; MinLow = 0.1 }))

$all | Format-Table File, Ok, Sec, Rate, PeakDb, RmsDb, Rolloff, Low, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
