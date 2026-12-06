# Voices the Hammerjaw (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Hammerjaw.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Hammerjaw>]
# Identity: a shell full of chitin ticks around 2.8 kHz, a club that knocks like wet wood (700 Hz), heard through the
# shallows; its signature is the cavitation snap (Sea.Snap, size ~3) with a thin ringing tone that outlasts the bang.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Hammerjaw'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 52000
$tick = 2800        # chitin tick of the shell
$tock = 700         # the club against its own socket
$space = 'shallows'   # a short, close, wet room: the full 'shallows' preset rings for a second, too long for a tick
function Wet-Shallows([double[]]$x) { , [Snd]::ReverbFdn([Snd]::LP($x, 9000, 0.7), 0.14, 0.45, 4200, 0.006, 0.5) }

Use-OsRate 44100
# The snap: the bang, the crack, the water tearing, then a thin tone that rings on in the ears (the gap is the horror,
# so the file itself is all impact: the flash is silent and comes first, from code).
$all.AddRange(@(New-OsVariants -Dir "$Out\Snap" -Name 'Snap' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $size = $rng.Range(2.6, 3.4)
            $m = New-Object Mixer
            $m.Add([Sea]::Snap($rng, $size), 0, 1.0)
            $m.Add([Snd]::Mul([Sea]::Splash($rng, 0.6), 0.5), 0.03, 0.35)
            $ringHz = $rng.Range(3600, 4600)
            $m.Add([Snd]::Mul([Snd]::Sine(1.4, $ringHz), [Snd]::Perc(1.4, 0.05, 0.42)), 0.02, 0.09)
            $m.Add([Snd]::Mul([Snd]::Sine(1.4, $ringHz * 1.013), [Snd]::Perc(1.4, 0.08, 0.36)), 0.02, 0.05)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.4; MaxSec = 3; MinHigh = 0.02; MinOnsets = 0.3 } -Save @{ RmsDb = -19 }))

# The cock: the club drawn back - an accelerating ratchet of ticks that ends on one wooden knock.
$all.AddRange(@(New-OsVariants -Dir "$Out\Cock" -Name 'Cock' -Count 2 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Bug]::ClickTrain($rng, 0.38, 10, 34, $rng.Vary($tick, 0.08), 0.25), 0, 0.8)
            $m.Add([Bug]::Click($rng, $rng.Vary($tock, 0.1), 28), 0.40, 1.0)
            $m.Add([Bug]::Click($rng, $rng.Vary($tock * 1.6, 0.1), 14), 0.405, 0.4)
            , (Wet-Shallows $m.Render())
        } -Expect @{ MinSec = 0.3; MaxSec = 1.5; MinOnsets = 1 }))

# Idle (soundCall): click-clatter - the shell ticking to itself, the club tapping the socket twice.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 3 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(1.2, 1.8)
            $m = New-Object Mixer
            $m.Add([Bug]::Chitter($rng, $sec, $rng.Vary($tick, 0.06), 1.1), 0, 0.7)
            $t = $rng.Range(0.15, 0.5)
            for ($k = 0; $k -lt 2 + $rng.Int(0, 2); $k++) { $m.Add([Bug]::Click($rng, $rng.Vary($tock, 0.08), 24), $t, 0.9); $t += $rng.Range(0.12, 0.3) }
            $m.Add([Snd]::Mul([Sea]::Bubbles($rng, $sec, 6, 300, 1400), 0.5), 0, 0.25)
            , (Wet-Shallows $m.Render())
        } -Expect @{ MinSec = 0.8; MaxSec = 3; MinOnsets = 1; MinRolloff = 1500 }))

# The hiss: water forced through the shell plates when something steps inside its range (soundAngry).
$all.AddRange(@(New-OsVariants -Dir "$Out\Hiss" -Name 'Hiss' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.9, 1.3)
            $noise = [Snd]::Mul([Snd]::BPSweep([Snd]::White($rng, $sec), [Snd]::Line($sec, 2200, 3800), 1.1), [Snd]::Swell($sec, 0.12, 0.5))
            $m = New-Object Mixer
            $m.Add($noise, 0, 1.0)
            $m.Add([Bug]::Rattle($rng, $sec * 0.8, 2500), 0.1, 0.35)
            $m.Add([Sea]::Bubbles($rng, $sec, 25, 600, 2600), 0, 0.3)
            , (Wet-Shallows $m.Render())
        } -Expect @{ MinSec = 0.6; MaxSec = 2.5; MinRolloff = 1500 }))

# Wounded: the shell cracks and the plates rattle.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, 3, 0.3, 0.8), 0, 1.0)
            $m.Add([Bug]::Chitter($rng, 0.4, $tick * 1.15, 2.0), 0.05, 0.6)
            $m.Add([Snd]::Mul([Snd]::BP([Snd]::White($rng, 0.4), 3000, 1.0), [Snd]::Perc(0.4, 0.01, 0.12)), 0.02, 0.4)
            , (Wet-Shallows $m.Render())
        } -Expect @{ MinSec = 0.25; MaxSec = 1.5; MinOnsets = 1 }))

# Death: the shell gives, the ticking slows to nothing, the water closes over it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, 9, 0.9, 0.7), 0, 1.0)
            $m.Add([Bug]::ClickTrain($rng, 2.2, 28, 2.5, $tick, 0.3), 0.3, 0.6)
            $m.Add([Bug]::Click($rng, $tock * 0.8, 40), 2.4, 0.7)
            $m.Add([Snd]::Mul([Sea]::Bubbles($rng, 2.0, 18, 200, 1200), [Snd]::Line(2.0, 1, 0)), 0.8, 0.4)
            $m.Add([Sea]::Gurgle($rng, 1.6, 0.6), 1.4, 0.3)
            , (Wet-Shallows $m.Render())
        } -Expect @{ MinSec = 2; MaxSec = 5; MinOnsets = 1 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
