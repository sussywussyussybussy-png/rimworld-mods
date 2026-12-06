# Voices THE NINTH BELL (a translucent jelly with a bell inside it). Run once; not part of the mod DLL:
#   powershell -NoProfile -ExecutionPolicy Bypass -File NinthBell.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\NinthBell>]
# Identity: ONE bell at 104 Hz (a G#2 a little flat), always heard through water; its throat is the jelly's
# (formant scale 0.6, enormous and soft); the shore's answering bell is a different, dry bell at 196 Hz so the two
# can never be confused. Signature block: Bell.Drowned. The count is played from C# (one stroke per file).
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\NinthBell'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 58900
$bell = 104
$shore = 196

Use-OsRate 32000

# The toll: one drowned stroke (C# plays N of them at dusk, ~2.5 s apart). Three bells' worth of depth.
$all.AddRange(@(New-OsVariants -Dir "$Out\Toll" -Name 'Toll' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            , [Bell]::Drowned($rng, $rng.Vary($bell, 0.01), 6.0, 0.5 + 0.12 * $i)
        } -Expect @{ MinSec = 3; MaxSec = 10; MaxRolloff = 700; MaxHigh = 0.02 }))   # a long ring; strokes overlap by design

# The answer: the shore bell, dry, in open air over water (played at the station, k strokes from C#).
$all.AddRange(@(New-OsVariants -Dir "$Out\Answer" -Name 'Answer' -Count 2 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            , [Snd]::Space([Bell]::Strike($rng, $rng.Vary($shore, 0.005), 4.0, 0.75), 'open')
        } -Expect @{ MinSec = 2.5; MaxSec = 7; MinPeakHz = 150; MaxPeakHz = 260 }))   # rings on its 196 Hz prime

# The second bell: a wrong answer, or the count unanswered at midnight. The drowned bell and a bell a tritone above
# it, beating against each other, preceded by a reversed swell.
$all.AddRange(@(New-OsVariants -Dir "$Out\SecondBell" -Name 'SecondBell' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Reverse([Snd]::Underwater([Bell]::Strike($rng, $bell * 1.414, 2.0, 0.6), 0.6, 0.4)), 0, 0.45)
            $m.Add([Bell]::Drowned($rng, $bell, 6.0, 0.6), 1.95, 0.9)
            $m.Add([Bell]::Drowned($rng, $bell * 1.414 * $rng.Range(0.995, 1.005), 6.0, 0.6), 1.99, 0.75)
            , $m.Render()
        } -Expect @{ MinSec = 5; MaxSec = 10; MaxRolloff = 900 }))

# The inhale: the jelly opening, water drawn up into it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Inhale" -Name 'Inhale' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = 2.2
            $m = New-Object Mixer
            $m.Add([Snd]::Underwater([Vox]::Breath($rng, $sec, 0.6, $true), 0.5, 0.4), 0, 1.0)
            $m.Add([Snd]::Reverse([Sea]::Splash($rng, 1.6)), 0.4, 0.5)
            $m.Add([Snd]::Mul([Sea]::Bubbles($rng, $sec, 30, 200, 900), [Snd]::Line($sec, 0.1, 1.0)), 0, 0.35)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 1.5; MaxSec = 5.5 }))

# The swallow: a vast gulp and the water closing over something.
$all.AddRange(@(New-OsVariants -Dir "$Out\Swallow" -Name 'Swallow' -Count 1 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Gulp($rng, 3.0), 0, 1.0)
            $m.Add([Sea]::Splash($rng, 2.6), 0.15, 0.9)
            $m.Add([Bell]::Drowned($rng, $bell, 4.0, 0.9), 0.5, 0.5)
            $m.Add([Sea]::Bubbles($rng, 2.0, 18, 150, 700), 0.6, 0.4)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 2; MaxSec = 8 }))

# soundCall: a faint shimmer of the bell's upper partials through the water, as if it moved.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $x = [Bell]::Drowned($rng, $bell * $rng.Pick(3.0, 4.0), 3.0, 0.8)
            , [Snd]::Add($x, [Snd]::Mul([Sea]::Bubbles($rng, 1.5, 10, 300, 1100), 0.3))
        } -Expect @{ MinSec = 1.5; MaxSec = 6.5 }))

# soundWounded: the bell knocked against its own body: a muffled clank and a squelch.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $clank = [Snd]::Underwater([Bell]::Strike($rng, $bell * $rng.Range(1.9, 2.1), 1.0, 0.3), 0.6, 0.3)
            $x = [Snd]::Layer($clank, [Wet]::Squelch($rng, 0.35, 900, 300, 3), 0.02, 0.6)
            , [Snd]::Fade([Snd]::Cut($x, 0, 1.5), 0, 0.6)
        } -Expect @{ MinSec = 0.4; MaxSec = 2.0; MinOnsets = 0.4 }))   # one clank

# soundDeath: the bell cracks; its note sags as the jelly tears; bubbles.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $b = [Bell]::Drowned($rng, $bell, 5.0, 0.6)
            $b = [Snd]::ResampleF($b, [Snd]::Curve([Snd]::Sec($b), 0, 1.0, 0.3, 0.97, 1, 0.7))
            $m = New-Object Mixer
            $m.Add($b, 0, 1.0)
            $m.Add([Wet]::Crunch($rng, 3, 0.4, 0.4), 0.05, 0.6)
            $m.Add([Wet]::Tear($rng, 0.8), 0.6, 0.4)
            $m.Add([Sea]::Bubbles($rng, 2.5, 22, 200, 900), 1.2, 0.4)
            , $m.Render()
        } -Expect @{ MinSec = 3; MaxSec = 9 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, PeakHz, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
