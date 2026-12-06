# Voices the Swallow (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Swallow.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Swallow>]
# Identity: a place, not a throat. Everything sits on one beating low tone (34 Hz, beat 1.3 Hz) with its octave and
# fifth added so small speakers still hear it; 22050 Hz, 'abyss' space; the signature is water noise sweeping UP.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Swallow'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$Out = [System.IO.Path]::GetFullPath($Out)
$all = New-Object System.Collections.Generic.List[object]
$seed = 53800
$tone = 34; $beat = 1.3

Use-OsRate 22050

function Tone([object]$rng, [double]$sec) {
    # the low tone and its audible harmonics (68 / 102 Hz) so it is not silent on laptop speakers
    $m = New-Object Mixer
    $m.Add([Sea]::Rumble($rng, $sec, $tone, $beat), 0, 1.0)
    $m.Add([Snd]::HarmF([Snd]::Drift($rng, [Snd]::Const($sec, $tone * 2), 0.2, 0.01), 1.0, 0.0, 0.6, 0.0, 0.3), 0, 0.22)
    , $m.Render()
}

# The ambient: the tone, and water endlessly running upward into the fold (a seamless loop).
$all.AddRange(@(New-OsVariants -Dir "$Out\Tone" -Name 'ToneLoop' -Count 1 -Seed ($seed + 100) -Loop -Recipe {
            param($rng, $i)
            $len = 12.0
            $t = Tone $rng ($len + 3)
            $water = [Snd]::BP([Snd]::Pink($rng, $len + 3), 700, 0.8)
            $water = [Snd]::Mul($water, [Snd]::Wander($rng, $len + 3, 0.3, 0.15, 0.4))
            $mix = [Snd]::Add($t, $water)
            , [Snd]::LoopOf([Snd]::Space($mix, 'abyss'), 1.0, $len, 1.5)
        } -Expect @{ MinSec = 11.5; MaxSec = 12.5; MinActive = 0.8 } -Save @{ RmsDb = -24 }))

# soundCall: a vast moan far under the water.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 2 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $moan = [Snd]::Underwater([Vox]::Moan($rng, $rng.Range(3.5, 4.5), 48 + 6 * $i, 0.5), 0.8, 0.5)
            , [Snd]::Space([Snd]::Add($moan, [Snd]::Mul((Tone $rng ([Snd]::Sec($moan))), 0.4)), 'abyss')
        } -Expect @{ MinSec = 4; MaxSec = 14; MaxRolloff = 800 }))    # abyss: the tail is most of it

# The warning, an hour before: water starting to run uphill, a drowned bell played backwards.
$all.AddRange(@(New-OsVariants -Dir "$Out\Warning" -Name 'Warning' -Count 1 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $sec = 6.0
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Snd]::BPSweep([Snd]::Pink($rng, $sec), [Snd]::Glide($sec, 250, 1600, 0.8), 1.2), [Snd]::Swell($sec, 3.5, 1.2)), 0, 0.8)
            $m.Add([Snd]::Reverse([Bell]::Drowned($rng, 70, 4.5, 0.8)), 1.0, 0.7)
            $m.Add((Tone $rng $sec), 0, 0.5)
            , [Snd]::Space($m.Render(), 'abyss')
        } -Expect @{ MinSec = 4.5; MaxSec = 17 }))    # abyss tail

# The inhale: thirty seconds of the sea rushing upward into the fold, rising the whole time and cut off at the top.
$all.AddRange(@(New-OsVariants -Dir "$Out\Inhale" -Name 'Inhale' -Count 1 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = 29.5
            $m = New-Object Mixer
            $rushA = [Snd]::BPSweep([Snd]::Pink($rng, $sec), [Snd]::Glide($sec, 160, 1800, 0.9), 0.9)
            $rushB = [Snd]::LPSweep([Snd]::Brown($rng, $sec), [Snd]::Glide($sec, 120, 900, 0.7), 0.7)
            $env = [Snd]::Curve($sec, 0, 0.15, 0.5, 0.5, 0.9, 0.95, 0.985, 1.0, 1, 0.0)
            $m.Add([Snd]::Mul([Snd]::Add($rushA, [Snd]::Mul($rushB, 1.6)), $env), 0, 1.0)
            $m.Add([Snd]::Mul((Tone $rng $sec), [Snd]::Curve($sec, 0, 0.6, 0.9, 1.0, 0.985, 1.0, 1, 0.0)), 0, 0.8)
            $m.Add([Snd]::Mul([Sea]::Bubbles($rng, $sec, 30, 120, 700), $env), 0, 0.35)
            $m.Add([Snd]::Mul([Sea]::Gurgle($rng, $sec, 0.9), $env), 0, 0.3)
            , [Snd]::ReverbFdn($m.Render(), 0.25, 1.6, 2000, 0.02, 2.0)    # a short space, so the cut at the top stays a cut
        } -Expect @{ MinSec = 26; MaxSec = 32; MinActive = 0.7 }))

# The close: a single blow felt more than heard, and the horizon dropping (an infrasound boom with audible harmonics).
$all.AddRange(@(New-OsVariants -Dir "$Out\Close" -Name 'Close' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $sec = 5.0
            $m = New-Object Mixer
            $m.Add([Snd]::LP([Sea]::Snap($rng, 4.0), 900, 0.7), 0, 1.0)
            $boom = [Snd]::Mul([Snd]::HarmF([Snd]::Glide($sec, 52, 26, 0.5), 1.0, 0.55, 0.35, 0.2), [Snd]::Perc($sec, 0.01, 1.4))
            $m.Add([Snd]::Distort($boom, 1.4), 0.02, 0.9)
            $m.Add([Snd]::LP([Bell]::Gong($rng, 44, 4.5), 400, 0.7), 0.05, 0.5)
            , [Snd]::Space($m.Render(), 'abyss')
        } -Expect @{ MinSec = 3; MaxSec = 9; MaxRolloff = 700 }))

# The exhale: a great wave pushed outward, roaring away.
$all.AddRange(@(New-OsVariants -Dir "$Out\Exhale" -Name 'Exhale' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $sec = 6.5
            $m = New-Object Mixer
            $roar = [Snd]::LPSweep([Snd]::Pink($rng, $sec), [Snd]::Glide($sec, 1400, 260, 1.2), 0.8)
            $m.Add([Snd]::Mul($roar, [Snd]::Curve($sec, 0, 0, 0.08, 1.0, 0.5, 0.7, 1, 0)), 0, 1.0)
            $m.Add([Sea]::Splash($rng, 3.0), 0.1, 0.6)
            $m.Add((Tone $rng $sec), 0, 0.5)
            , [Snd]::Space($m.Render(), 'abyss')
        } -Expect @{ MinSec = 5; MaxSec = 11 }))

# Something taken: an enormous gulp, a long way down.
$all.AddRange(@(New-OsVariants -Dir "$Out\Gulp" -Name 'Gulp' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Resample([Wet]::Gulp($rng, 3.5), 0.6), 0, 1.0)
            $m.Add([Sea]::Bubbles($rng, 1.6, 20, 80, 400), 0.4, 0.5)
            , [Snd]::Space($m.Render(), 'underwater')
        } -Expect @{ MinSec = 1; MaxSec = 6 }))

# soundWounded: the fold creaks like a hull under strain.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Whale($rng, $rng.Range(2.0, 2.8), 40 + 5 * $i, 2), 0, 1.0)
            $m.Add((Tone $rng 2.5), 0, 0.4)
            , [Snd]::Space($m.Render(), 'underwater')
        } -Expect @{ MinSec = 1.5; MaxSec = 6 }))

# soundDeath: one last inhale played backwards into a final, endless boom.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 1 -Seed ($seed + 900) -Recipe {
            param($rng, $i)
            $sec = 7.0
            $m = New-Object Mixer
            $up = [Snd]::BPSweep([Snd]::Pink($rng, 3.0), [Snd]::Glide(3.0, 1600, 160, 1.0), 0.9)
            $m.Add([Snd]::Mul($up, [Snd]::Swell(3.0, 2.5, 0.3)), 0, 0.8)
            $boom = [Snd]::Mul([Snd]::HarmF([Snd]::Glide($sec - 3, 48, 22, 0.5), 1.0, 0.5, 0.3, 0.15), [Snd]::Perc($sec - 3, 0.01, 2.0))
            $m.Add([Snd]::Distort($boom, 1.3), 3.0, 1.0)
            $m.Add([Snd]::LP([Bell]::Gong($rng, 38, 4.0), 350, 0.7), 3.0, 0.5)
            , [Snd]::Space($m.Render(), 'abyss')
        } -Expect @{ MinSec = 5; MaxSec = 13 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
