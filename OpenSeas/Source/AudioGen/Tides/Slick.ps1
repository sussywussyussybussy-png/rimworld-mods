# Voices the Slick and its reflections (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Slick.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Slick>]
# Identity: oil, not water - every wet sound is low-passed and slowed (viscous, nothing sparkles above 2 kHz), and
# the only voice it has is somebody else's breathing (Vox.Breath at an adult's throat, 0.95), heard close in fog.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Slick'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 54000
$throat = 0.95
function Oily([double[]]$x) { , [Snd]::LP([Snd]::ResampleF($x, [Snd]::Const([Snd]::Sec($x), 0.82)), 1900, 0.8) }   # slower, thicker, darker

Use-OsRate 32000
# The ambient: a slow viscous gurgle with heavy single bubbles breaking (positional loop at the Slick).
$all.AddRange(@(New-OsVariants -Dir "$Out\Ambience" -Name 'AmbienceLoop' -Count 1 -Seed ($seed + 100) -Loop -Recipe {
            param($rng, $i)
            $len = 7.0
            $bed = [Snd]::LoopOf((Oily ([Sea]::Gurgle($rng, $len + 4, 0.45))), 1.0, $len, 1.2)
            $m = New-Object Mixer
            $t = $rng.Range(0.2, 0.8)
            while ($t -lt $len) { $m.Add((Oily ([Wet]::Pop($rng, $rng.Range(110, 240), 0.14))), $t, $rng.Range(0.5, 1.0)); $t += $rng.Exp(1.1) }
            $pops = [Snd]::WrapTail([Snd]::Space($m.Render(), 'fog'), $len)
            , [Snd]::Mix([Snd]::Mul([Snd]::Norm($bed), 0.7), [Snd]::Mul([Snd]::Norm($pops), 0.6))
        } -Expect @{ MinSec = 6.5; MaxSec = 7.1; MinActive = 0.8; MaxRolloff = 2200 } -Save @{ RmsDb = -24 }))

# A hand breaking the surface: the oil parts (a sucking pop), a splash of fingers, the slick closing.
$all.AddRange(@(New-OsVariants -Dir "$Out\Surface" -Name 'Surface' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add((Oily ([Wet]::Squelch($rng, 0.35, 200, 600, 3))), 0, 0.7)
            $m.Add([Sea]::Splash($rng, $rng.Range(0.7, 1.1)), 0.18, 1.0)
            $m.Add((Oily ([Wet]::Pop($rng, 160, 0.2))), 0.12, 0.6)
            $m.Add((Oily ([Sea]::Gurgle($rng, 1.0, 0.7))), 0.6, 0.35)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 1; MaxSec = 4; MinOnsets = 0.3; MinLow = 0.1 }))

# The breathing it echoes: in, out, and a whisper riding the out-breath; a late copy answers from the water.
$all.AddRange(@(New-OsVariants -Dir "$Out\Breath" -Name 'Breath' -Count 3 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, $rng.Range(0.8, 1.1), $throat, $true), 0, 0.9)
            $out1 = [Vox]::Breath($rng, $rng.Range(1.1, 1.5), $throat, $false)
            $m.Add($out1, 1.0, 1.0)
            $m.Add([Snd]::LP([Vox]::Whisper($rng, 1.2, $throat, 4), 3500, 0.7), 1.1, 0.25)
            $dry = $m.Render()
            $copy = Oily $dry
            $y = [Snd]::Layer($dry, $copy, 0.33, 0.55)                           # the answer, half a beat late and thicker
            , [Snd]::Space($y, 'fog')
        } -Expect @{ MinSec = 2; MaxSec = 5; MinActive = 0.5 }))

# soundCall: slow glugs, the oil swallowing air.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 3 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $t = 0.0
            for ($k = 0; $k -lt 2 + $rng.Int(0, 2); $k++) { $m.Add((Oily ([Wet]::Gulp($rng, $rng.Range(0.5, 0.9)))), $t, $rng.Range(0.6, 1.0)); $t += $rng.Range(0.35, 0.6) }
            $m.Add((Oily ([Sea]::Bubbles($rng, 0.8, 8, 120, 500))), $t * 0.5, 0.3)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.8; MaxSec = 3.5; MaxRolloff = 2200 }))

# Wounded (the Slick): the patch tears and something under it gasps.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add((Oily ([Wet]::Tear($rng, 0.35))), 0, 0.8)
            $m.Add([Vox]::Breath($rng, 0.3, $throat, $true), 0.08, 1.0)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.3; MaxSec = 2 }))

# Death (the Slick): the oil sinks with a long out-breath that is not its own.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add((Oily ([Sea]::Gurgle($rng, 2.4, 0.9))), 0, 0.8)
            $sigh = [Vox]::Breath($rng, 2.2, $throat, $false)
            $m.Add([Snd]::ResampleF($sigh, [Snd]::Line([Snd]::Sec($sigh), 1.0, 0.7)), 0.4, 1.0)
            $m.Add((Oily ([Sea]::Bubbles($rng, 1.8, 14, 90, 400))), 1.2, 0.5)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 2.2; MaxSec = 6 }))

# A reflection dissolving: a breath drawn backwards INTO the splash, then oil pattering down.
$all.AddRange(@(New-OsVariants -Dir "$Out\Dissolve" -Name 'Dissolve' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $rev = [Snd]::Reverse([Vox]::Breath($rng, 1.1, $throat, $false))
            $m = New-Object Mixer
            $m.Add($rev, 0, 0.9)
            $m.Add((Oily ([Sea]::Splash($rng, 0.8))), [Snd]::Sec($rev) - 0.05, 1.0)
            $m.Add((Oily ([Wet]::Footsteps($rng, 4, 0.18, 0.4, 1.0))), [Snd]::Sec($rev) + 0.25, 0.4)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 1.5; MaxSec = 5 }))

# A reflection wounded: your own sharp intake of breath, a beat out of step.
$all.AddRange(@(New-OsVariants -Dir "$Out\ReflectHurt" -Name 'ReflectHurt' -Count 2 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $gasp = [Vox]::Breath($rng, $rng.Range(0.22, 0.32), $throat, $true)
            $m = New-Object Mixer
            $m.Add($gasp, 0, 1.0)
            $m.Add((Oily $gasp), 0.16, 0.6)
            $m.Add((Oily ([Wet]::Squelch($rng, 0.2, 250, 700, 3))), 0.02, 0.4)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.25; MaxSec = 1.6 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Active, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
