# Voices the Patient Guest (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File PatientGuest.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\PatientGuest>]
# Identity: a polite, narrow, almost-human whisper. f0 128 Hz, formant scale 1.04 (a thin throat), heard in 'fog'
# (close, dulled), signature: every phrase is breathed more than voiced, and the countdown ends on one drowned bell.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\PatientGuest'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$Out = [System.IO.Path]::GetFullPath($Out)
$all = New-Object System.Collections.Generic.List[object]
$seed = 51400
$f0 = 128; $throat = 1.04; $space = 'fog'

Use-OsRate 32000

# soundCall: a polite little greeting, breathed ("good mor-ning", "ex-cuse me", "are you there").
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $phr = @(
                @(@('ku', 'u', 'mo', 'i', 'i'), @(0, -1, 2, 0, -3), @(0.14, 0.16, 0.22, 0.14, 0.42)),
                @(@('e', 'ki', 'yu', 'si', 'mi'), @(1, 0, 3, 0, -2), @(0.12, 0.12, 0.2, 0.18, 0.4)),
                @(@('a', 'ya', 'u', 'te', 'a'), @(0, 2, 0, 4, 1), @(0.16, 0.14, 0.18, 0.2, 0.5)))[$i - 1]
            $v = [Vox]::Utter($rng, $rng.Vary($f0, 0.04), [double[]]$phr[1], [double[]]$phr[2], [string[]]$phr[0], 0.05, $throat, 0.55, 0.05, 0.03)
            $w = [Vox]::Whisper($rng, [Snd]::Sec($v), $throat, 4)
            $m = New-Object Mixer
            $m.Add($v, 0, 1.0); $m.Add($w, 0, 0.35)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 0.8; MaxSec = 3.5; MinPitch = 70; MaxPitch = 400 }))

# The countdown each morning: a name (two syllables), a breath, the number of mornings, and one drowned bell.
$all.AddRange(@(New-OsVariants -Dir "$Out\Countdown" -Name 'Countdown' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $name = [Vox]::Utter($rng, $f0, [double[]]@(2, -1), [double[]]@(0.2, 0.36), [string[]]@('a', 'ya'), 0.04, $throat, 0.5, 0.04, 0.03)
            $tail = @(
                @(@('tu', 'mo', 'mo', 'i', 'i'), @(0, 1, -1, -3, -5), @(0.2, 0.16, 0.2, 0.16, 0.5)),
                @(@('ku', 'mo', 'o', 'i'), @(1, 0, -2, -5), @(0.22, 0.2, 0.22, 0.6)),
                @(@('wa', 'e', 'mo', 'i', 'i', 'a'), @(0, 2, 0, -2, -3, -6), @(0.14, 0.14, 0.18, 0.14, 0.16, 0.5)))[$i - 1]
            $count = [Vox]::Utter($rng, $f0 * 0.97, [double[]]$tail[1], [double[]]$tail[2], [string[]]$tail[0], 0.05, $throat, 0.55, 0.05, 0.03)
            $m = New-Object Mixer
            $m.Add($name, 0, 1.0)
            $m.Add([Vox]::Breath($rng, 0.4, $throat, $true), [Snd]::Sec($name) + 0.05, 0.25)
            $t2 = [Snd]::Sec($name) + 0.45
            $m.Add($count, $t2, 1.0)
            $m.Add([Vox]::Whisper($rng, [Snd]::Sec($count), $throat, 5), $t2, 0.3)
            $m.Add([Bell]::Drowned($rng, 92, 3.2, 0.7), $t2 + [Snd]::Sec($count) - 0.1, 0.5)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 3; MaxSec = 9 }))    # the drowned bell rings on for ~3 s after the words: that tail is the point

# The appointment: the politeness tears off. A rising scream over a reversed bell and a rumble, then a wet breach.
$all.AddRange(@(New-OsVariants -Dir "$Out\Appointment" -Name 'Appointment' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Reverse([Bell]::Strike($rng, 110, 2.2, 0.5)), 0, 0.45)
            $m.Add([Sea]::Rumble($rng, 4.2, 34, 1.7), 0.4, 0.5)
            $scream = [Vox]::Scream($rng, 2.4, $f0 * 1.3, $rng.Range(780, 980), $throat)
            $m.Add($scream, 1.9, 1.0)
            $m.Add([Snd]::Resample($scream, 0.5), 1.93, 0.35)    # the octave-down shadow
            $m.Add([Sea]::Splash($rng, 2.5), 2.0, 0.6)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 3.5; MaxSec = 7; MinRolloff = 300 }))

# Its guest's name, whispered while it hunts (soundAngry too).
$all.AddRange(@(New-OsVariants -Dir "$Out\Name" -Name 'Name' -Count 3 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $syl = @(@('a', 'ya'), @('i', 'sa'), @('o', 'ma', 'a'))[$i - 1]
            $semis = @(@(1, -2), @(2, -1), @(0, 2, -3))[$i - 1]
            $durs = @(@(0.22, 0.5), @(0.2, 0.55), @(0.16, 0.18, 0.5))[$i - 1]
            $v = [Vox]::Utter($rng, $f0 * 0.95, [double[]]$semis, [double[]]$durs, [string[]]$syl, 0.03, $throat, 0.9, 0.02, 0.03)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, 0.35, $throat, $true), 0, 0.4)
            $m.Add($v, 0.3, 1.0)
            $m.Add([Vox]::Whisper($rng, [Snd]::Sec($v) + 0.3, $throat, 6), 0.2, 0.45)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 0.8; MaxSec = 2.5 }))

# The wet rush of something moving far too fast through water (grains for a granular sustainer while it hunts).
$all.AddRange(@(New-OsVariants -Dir "$Out\Rush" -Name 'Rush' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.55, 0.8)
            $n = [Snd]::BPSweep([Snd]::Pink($rng, $sec), [Snd]::Glide($sec, 380, $rng.Range(1500, 2100), 0.6), 1.4)
            $n = [Snd]::Mul($n, [Snd]::Swell($sec, 0.12, 0.3))
            $m = New-Object Mixer
            $m.Add($n, 0, 1.0)
            $m.Add([Sea]::Splash($rng, 0.6), $sec * 0.4, 0.45)
            , $m.Render()
        } -Expect @{ MinSec = 0.4; MaxSec = 1.5 } -Save @{ RmsDb = -20 }))

# It sinks: a heavy splash and a long throat of bubbles.
$all.AddRange(@(New-OsVariants -Dir "$Out\Sink" -Name 'Sink' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Splash($rng, 2.2), 0, 1.0)
            $m.Add([Sea]::Bubbles($rng, 1.8, 14, 180, 900), 0.15, 0.5)
            $m.Add([Sea]::Gurgle($rng, 1.6, 0.6), 0.3, 0.35)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 1; MaxSec = 4 }))

# It rises: a breath that starts under the water and breaks the surface.
$all.AddRange(@(New-OsVariants -Dir "$Out\Rise" -Name 'Rise' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $voice = [Vox]::Breath($rng, 1.1, $throat, $true)
            , [Snd]::Space([Sea]::Breach($rng, $voice, 1.6), 'open')
        } -Expect @{ MinSec = 0.8; MaxSec = 4 }))

# soundAttack / the lunge: a sharp intake, a snap of needle teeth, a hiss.
$all.AddRange(@(New-OsVariants -Dir "$Out\Attack" -Name 'Attack' -Count 3 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, 0.2, $throat, $true), 0, 0.6)
            $m.Add([Wet]::Bite($rng, 1.1, 0.4), 0.17, 1.0)
            $m.Add([Snd]::HP([Vox]::Whisper($rng, 0.45, $throat, 7), 1200, 0.7), 0.24, 0.5)
            , $m.Render()
        } -Expect @{ MinSec = 0.3; MaxSec = 1.6; MinOnsets = 1 }))

# soundWounded: a short hissing shriek, too human.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 900) -Recipe {
            param($rng, $i)
            $s = [Vox]::Scream($rng, $rng.Range(0.4, 0.6), $f0 * 2.2, $f0 * $rng.Range(3.6, 4.6), $throat)
            $m = New-Object Mixer
            $m.Add($s, 0, 1.0)
            $m.Add([Snd]::HP([Vox]::Whisper($rng, 0.5, $throat, 7), 1500, 0.7), 0, 0.4)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 0.3; MaxSec = 2; MinPitch = 200 }))

# soundDeath: the scream sags into a wet rattle and ends on one small, polite exhale.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 1000) -Recipe {
            param($rng, $i)
            $scream = [Vox]::Scream($rng, 1.4, $f0 * 2.4, $f0 * 3.6, $throat)
            $down = [Snd]::ResampleF($scream, [Snd]::Curve([Snd]::Sec($scream), 0, 1.0, 0.4, 1.0, 1, 0.5))
            $m = New-Object Mixer
            $m.Add($down, 0, 1.0)
            $m.Add([Bug]::Rattle($rng, 1.2, 600), [Snd]::Sec($down) - 0.4, 0.45)
            $m.Add([Sea]::Gurgle($rng, 1.4, 0.8), [Snd]::Sec($down) - 0.2, 0.35)
            $m.Add([Vox]::Breath($rng, 0.9, $throat, $false), [Snd]::Sec($down) + 1.0, 0.5)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 2.2; MaxSec = 6 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
