# Voices the Dead Sea (the water goes black and whispers). Run once; not part of the mod DLL:
#   powershell -NoProfile -ExecutionPolicy Bypass -File DeadSea.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\DeadSea>]
# Identity: many whispers under water (throat 1.0, 'underwater'/'abyss'), a drowned moan at 58 Hz, and hands:
# wet slaps and short choked gasps. The bed is stereo and on camera: it is in your head, not anywhere on the map.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\DeadSea'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 58800

Use-OsRate 32000
# The whispering bed: three whisperers per side and one in the middle, half under water. Stereo, seamless.
$all.AddRange(@(New-OsVariants -Dir "$Out\Whispers" -Name 'WhispersLoop' -Count 1 -Seed ($seed + 100) -Loop -Recipe {
            param($rng, $i)
            $len = 10.0; $raw = 13.0
            $sides = @()
            foreach ($side in 0, 1) {
                $m = New-Object Mixer
                for ($k = 0; $k -lt 3; $k++) {
                    $w = [Vox]::Whisper($rng, $raw, $rng.Range(0.92, 1.1), $rng.Range(3.0, 5.0))
                    $w = [Snd]::Mul($w, [Snd]::Wander($rng, $raw, 0.3, 0.2, 1.0))     # voices come and go
                    $m.Add([Snd]::Underwater($w, $rng.Range(0.03, 0.15), 0.3), 0, $rng.Range(0.5, 0.9))
                }
                $sides += , $m.Render()
            }
            $mid = [Snd]::Mul([Snd]::Underwater([Vox]::Moan($rng, $raw, 58, 0.62), 0.8, 0.5), 0.12)
            $l = [Snd]::LoopOf([Snd]::Cut([Snd]::Add($sides[0], $mid), 0, $raw), 1.0, $len, 1.5)
            $r = [Snd]::LoopOf([Snd]::Cut([Snd]::Add($sides[1], $mid), 0, $raw), 1.0, $len, 1.5)
            @($l, $r)
        } -Expect @{ MinSec = 9.5; MaxSec = 10.5; MaxCorr = 0.9; MinActive = 0.7; MinRolloff = 900 } -Save @{ RmsDb = -22 }))

# The hands close: a wet slap on skin, a little splash, a choked gasp.
$all.AddRange(@(New-OsVariants -Dir "$Out\Grip" -Name 'Grip' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Squelch($rng, 0.18, 900, 300, 2.5), 0, 1.0)
            $m.Add([Wet]::Pop($rng, $rng.Range(180, 260), 0.12), 0.03, 0.7)
            $m.Add([Sea]::Splash($rng, 0.5), 0.05, 0.5)
            $m.Add([Vox]::Breath($rng, 0.3, 1.0, $true), 0.25, 0.5)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 0.4; MaxSec = 2.5; MinOnsets = 0.3 }))   # one grip, then the reverb of the shallows

# Dragged down: a deep swallow of water, bubbles rising, a moan falling away below.
Use-OsRate 22050
$all.AddRange(@(New-OsVariants -Dir "$Out\Under" -Name 'Under' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Splash($rng, 1.4), 0, 0.8)
            $m.Add([Wet]::Gulp($rng, 2.6), 0.15, 1.0)
            $m.Add([Sea]::Bubbles($rng, 2.2, 22, 150, 600), 0.3, 0.5)
            $moan = [Vox]::Moan($rng, 2.2, 70, 0.7)
            $moan = [Snd]::ResampleF($moan, [Snd]::Curve([Snd]::Sec($moan), 0, 1.0, 1, 0.6))       # sinking
            $m.Add([Snd]::Underwater($moan, 0.9, 0.5), 0.4, 0.6)
            , $m.Render()
        } -Expect @{ MinSec = 1.5; MaxSec = 7.5; MaxRolloff = 2500 }))

# The onset: a bell played backwards swells into a deep thud; then the whispering rises. Stereo, on camera.
$all.AddRange(@(New-OsVariants -Dir "$Out\Onset" -Name 'Onset' -Count 1 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Rumble($rng, 3.0, 30, 0.9), 0, 0.3)
            $m.Add([Snd]::Reverse([Bell]::Drowned($rng, 92, 3.0, 0.7)), 0, 0.7)
            $thud = [Snd]::Mul([Snd]::SineF([Snd]::Line(1.6, 48, 28)), [Snd]::Perc(1.6, 0.004, 0.45))
            $m.Add($thud, 2.95, 1.0)
            $m.Add([Sea]::Rumble($rng, 4.0, 32, 1.3), 2.95, 0.5)
            $w = [Snd]::Mul([Vox]::Whisper($rng, 3.5, 1.0, 5.0), [Snd]::Swell(3.5, 2.0, 1.2))
            $m.Add([Snd]::Underwater($w, 0.3, 0.3), 3.3, 0.45)
            $mono = $m.Render()
            [Snd]::ReverbFdnStereo($mono, 0.3, 3.0, 2500, 0.02, 2.0)
        } -Expect @{ MinSec = 5; MaxSec = 12; MaxCorr = 0.97 }))

# The end: a long breath out of the whole lake, bubbles rising, a tone lifting.
$all.AddRange(@(New-OsVariants -Dir "$Out\Clear" -Name 'Clear' -Count 1 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Underwater([Vox]::Breath($rng, 2.8, 0.7, $false), 0.4, 0.4), 0, 0.9)
            $m.Add([Sea]::Bubbles($rng, 3.0, 30, 200, 900), 0.3, 0.6)
            $tone = [Snd]::Mul([Snd]::HarmF([Snd]::Glide(3.0, 110, 165, 1.0), 1, 0.4, 0.2), [Snd]::Swell(3.0, 1.0, 1.4))
            $m.Add($tone, 0.6, 0.25)
            $mono = $m.Render()
            [Snd]::ReverbFdnStereo($mono, 0.3, 2.5, 3000, 0.02, 1.8)
        } -Expect @{ MinSec = 2.5; MaxSec = 9; MaxCorr = 0.97 }))

# The drowned mouth: what you hear standing near it (positional loop).
$all.AddRange(@(New-OsVariants -Dir "$Out\Mouth" -Name 'MouthLoop' -Count 1 -Seed ($seed + 600) -Loop -Recipe {
            param($rng, $i)
            $raw = 11.0
            $g = [Snd]::Mul([Sea]::Gurgle($rng, $raw, 0.8), 0.6)
            $mo = [Snd]::Mul([Vox]::Moan($rng, $raw, 56, 0.6), 0.5)
            $w = [Snd]::Mul([Vox]::Whisper($rng, $raw, 0.95, 3.5), 0.25)
            $x = [Snd]::Underwater([Snd]::Mix($g, $mo, $w), 0.6, 0.45)
            , [Snd]::LoopOf($x, 1.0, 8.0, 1.5)
        } -Expect @{ MinSec = 7.9; MaxSec = 8.1; MinActive = 0.7 } -Save @{ RmsDb = -22 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
