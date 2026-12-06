# Voices the Again (larva, moult and adult; run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Again.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Again>]
# Identity: the larva is chitin and wet (clicks at 2.6 kHz, 44.1 kHz rate); the adult is the same thing grown huge
# (f0 55 Hz, formant scale 0.62, heard in the 'shallows'); the signature shared by both is the shell crackle, which is
# also the sound of the moult and of every split.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Again'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$Out = [System.IO.Path]::GetFullPath($Out)
$all = New-Object System.Collections.Generic.List[object]
$seed = 52600
$f0 = 55; $throat = 0.62; $click = 2600; $space = 'shallows'

Use-OsRate 44100
# Larva soundCall: a slow, curious clicking with a wet shift of hides under it.
$all.AddRange(@(New-OsVariants -Dir "$Out\LarvaCall" -Name 'LarvaCall' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(1.1, 1.6)
            $m = New-Object Mixer
            $m.Add([Bug]::ClickTrain($rng, $sec, $rng.Range(4, 7), $rng.Range(10, 16), $click, 0.3), 0, 1.0)
            $m.Add([Wet]::Squelch($rng, 0.5, 300, 900, 4), $rng.Range(0.1, 0.5), 0.35)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.8; MaxSec = 3; MinOnsets = 2 }))

# The shell crackle: the moult as it gets ready, and the larva late in its growth.
$all.AddRange(@(New-OsVariants -Dir "$Out\Crackle" -Name 'Crackle' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, 5 + $i, 0.9, 0.7), 0, 1.0)
            $m.Add([Bug]::Rattle($rng, 0.6, 2500), 0.3, 0.3)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.5; MaxSec = 2.5; MinOnsets = 2 }))

# Larva soundWounded: a thin squeal and a burst of clicks.
$all.AddRange(@(New-OsVariants -Dir "$Out\LarvaWounded" -Name 'LarvaWounded' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Scream($rng, 0.4, 520, $rng.Range(900, 1200), 1.3), 0, 1.0)
            $m.Add([Bug]::ClickTrain($rng, 0.4, 25, 12, $click, 0.4), 0.05, 0.5)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.3; MaxSec = 1.6 }))

# Larva soundDeath: the squeal, a wet pop, the clicks running down.
$all.AddRange(@(New-OsVariants -Dir "$Out\LarvaDeath" -Name 'LarvaDeath' -Count 1 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Scream($rng, 0.6, 600, 1100, 1.3), 0, 0.9)
            $m.Add([Wet]::Pop($rng, 220, 0.25), 0.55, 0.8)
            $m.Add([Bug]::ClickTrain($rng, 1.4, 14, 2, $click, 0.4), 0.7, 0.6)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 1; MaxSec = 3.5 }))

Use-OsRate 32000
# The split: hides tearing open along an old seam (larva into adult, and the moult when it hatches).
$all.AddRange(@(New-OsVariants -Dir "$Out\Split" -Name 'Split' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, 9, 1.4, 0.6), 0, 0.9)
            $m.Add([Wet]::Tear($rng, 1.3), 0.3, 1.0)
            $m.Add([Wet]::Squelch($rng, 0.8, 180, 600, 3), 1.0, 0.7)
            $m.Add([Wet]::Slurp($rng, 0.8), 1.5, 0.5)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 1.5; MaxSec = 4.5 }))

# Adult soundCall / soundAngry: a deep wet roar, saturated, with the shell rattling in it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Roar" -Name 'Roar' -Count 3 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(1.6, 2.4)
            $m = New-Object Mixer
            $m.Add([Vox]::Growl($rng, $sec, $f0 * $rng.Range(0.95, 1.1), $throat), 0, 1.0)
            $m.Add([Vox]::Moan($rng, $sec, $f0 * 2, $throat), 0.05, 0.35)
            $m.Add([Bug]::Rattle($rng, $sec * 0.8, 900), 0.2, 0.25)
            , [Snd]::Space([Snd]::Distort($m.Render(), 1.6), $space)
        } -Expect @{ MinSec = 1.4; MaxSec = 4.5; MaxRolloff = 3000; MinLow = 0.05 }))

# The ambush: it bursts out of the water roaring.
$all.AddRange(@(New-OsVariants -Dir "$Out\Surface" -Name 'Surface' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $voice = [Snd]::Distort([Vox]::Growl($rng, 1.6, $f0, $throat), 1.4)
            , [Snd]::Space([Sea]::Breach($rng, $voice, 2.6), 'open')
        } -Expect @{ MinSec = 1.4; MaxSec = 5 }))

# soundAttack: a huge bite through shell and bone, a grunt behind it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Attack" -Name 'Attack' -Count 3 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Bite($rng, 2.2, 0.8), 0.05, 1.0)
            $m.Add([Vox]::Growl($rng, 0.5, $f0 * 1.2, $throat), 0, 0.6)
            , $m.Render()
        } -Expect @{ MinSec = 0.3; MaxSec = 1.8; MinOnsets = 1 }))

# Adult soundWounded: a short roar that cracks upward.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 900) -Recipe {
            param($rng, $i)
            $s = [Vox]::Scream($rng, $rng.Range(0.5, 0.7), $f0 * 2, $f0 * $rng.Range(4, 5), $throat)
            , [Snd]::Space([Snd]::Distort($s, 2.0), $space)
        } -Expect @{ MinSec = 0.4; MaxSec = 3.2 }))    # the shallows reverb adds ~2 s of tail

# Adult soundDeath: the roar runs down, the shell cracks open, something small moves in the wet.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 1000) -Recipe {
            param($rng, $i)
            $roar = [Snd]::Distort([Vox]::Growl($rng, 2.2, $f0, $throat), 1.5)
            $down = [Snd]::ResampleF($roar, [Snd]::Curve([Snd]::Sec($roar), 0, 1.0, 0.5, 0.95, 1, 0.55))
            $m = New-Object Mixer
            $m.Add($down, 0, 1.0)
            $m.Add([Wet]::Crunch($rng, 7, 1.0, 0.6), [Snd]::Sec($down) - 0.6, 0.7)
            $m.Add([Sea]::Gurgle($rng, 1.6, 0.7), [Snd]::Sec($down) - 0.3, 0.4)
            $m.Add([Bug]::ClickTrain($rng, 0.8, 5, 9, $click, 0.3), [Snd]::Sec($down) + 0.8, 0.25)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 3; MaxSec = 7 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
