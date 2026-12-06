# Voices the Good Neighbour (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File GoodNeighbour.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\GoodNeighbour>]
# Identity: a low, over-polite male voice (f0 96) in a throat a little too large (0.84), heard close in the sea fog.
# Its signature is the closed-mouth "mm-hm": everything it says is a hum, even the pain.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\GoodNeighbour'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 52000
$f0 = 96
$throat = 0.84
$space = 'fog'
Use-OsRate 32000

# Call: the polite throat-clear and hum (race soundCall and the "good morning" when it sets the gift down).
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            if ($i -eq 1) {
                # a small cough to get attention, then a satisfied hum
                $c = [Vox]::Utter($rng, $f0 * 1.1, [double[]](0, -2), [double[]](0.09, 0.11), [string[]]('h@', 'k@'), 0.05, $throat, 0.6, 0.35, 0.02)
                $h = [Vox]::Sing($rng, [Snd]::Glide(0.75, $f0 * 1.05, $f0 * 0.93, 1), 'm', $throat, 0.15, 0.05)
                $m = New-Object Mixer; $m.Add($c, 0, 0.8); $m.Add($h, [Snd]::Sec($c) + 0.12, 1.0)
                , [Snd]::Space($m.Render(), $space)
            }
            elseif ($i -eq 2) {
                # "mm-hm": agreeable, patient
                , [Snd]::Space([Vox]::Utter($rng, $f0, [double[]](3, 0), [double[]](0.3, 0.5), [string[]]('m', 'm'), 0.09, $throat, 0.2, 0.08, 0.04), $space)
            }
            else {
                # "hm?": a question that does not wait for an answer
                , [Snd]::Space([Vox]::Utter($rng, $f0, [double[]](0, 5), [double[]](0.22, 0.42), [string[]]('hm', 'm'), 0.03, $throat, 0.25, 0.08, 0.09), $space)
            }
        } -Expect @{ MinSec = 0.4; MaxSec = 3.5; MaxRolloff = 3000 }))

# Step: slow, heavy, wet footfalls (race soundMoving, granular).
$all.AddRange(@(New-OsVariants -Dir "$Out\Step" -Name 'Step' -Count 4 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            , [Wet]::Footstep($rng, 1.6, 1.3)
        } -Expect @{ MinSec = 0.15; MaxSec = 1; MinLow = 0.08 } -Save @{ RmsDb = -20 }))

# Gift: a wet parcel set down on the sand.
$all.AddRange(@(New-OsVariants -Dir "$Out\Gift" -Name 'Gift' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.18, 95, 48, 1)), [Snd]::Perc(0.18, 0.002, 0.05)), 0, 0.9)
            $m.Add([Wet]::Squelch($rng, 0.26, $rng.Range(380, 460), $rng.Range(160, 200), 4), 0.01, 0.8)
            $m.Add([Wet]::Pop($rng, $rng.Range(1400, 2200), 0.03), $rng.Range(0.2, 0.3), 0.15)
            , $m.Render()
        } -Expect @{ MinSec = 0.15; MaxSec = 1; MaxRolloff = 2500 }))

# Exhale: the long breath out when it turns back to the sea (and the end of a visit).
$all.AddRange(@(New-OsVariants -Dir "$Out\Exhale" -Name 'Exhale' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(2.2, 2.8)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, $sec, $throat, $false), 0, 1.0)
            $m.Add([Snd]::Mul([Sea]::Gurgle($rng, $sec * 0.8, 0.35), 0.25), 0.3, 1.0)
            $m.Add([Vox]::Sing($rng, [Snd]::Glide(0.9, $f0 * 0.95, $f0 * 0.8, 1), 'm', $throat, 0.3, 0.1), $sec - 0.6, 0.45)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 1.5; MaxSec = 4.5 }))

# Drag: something heavy pulled over wet sand toward the water.
$all.AddRange(@(New-OsVariants -Dir "$Out\Drag" -Name 'Drag' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(1.1, 1.5)
            $bed = [Snd]::Mul([Snd]::LP([Snd]::Pink($rng, $sec), $rng.Range(700, 1000), 0.8), [Snd]::Wander($rng, $sec, 7, 0.25, 1.0))
            $bed = [Snd]::Mul($bed, [Snd]::Swell($sec, 0.15, 0.3))
            $m = New-Object Mixer; $m.Add($bed, 0, 1.0)
            for ($k = 0; $k -lt 3; $k++) { $m.Add([Wet]::Squelch($rng, $rng.Range(0.12, 0.22), $rng.Range(250, 400), $rng.Range(600, 900), 3), $rng.Range(0.05, $sec - 0.25), 0.45) }
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.12, 80, 45, 1)), [Snd]::Perc(0.12, 0.002, 0.04)), 0.02, 0.5)
            , $m.Render()
        } -Expect @{ MinSec = 0.8; MaxSec = 2; MaxRolloff = 2600 }))

# Angry: the manners come off. A low growl with the hum still inside it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Angry" -Name 'Angry' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(1.2, 1.6)
            $m = New-Object Mixer
            $m.Add([Vox]::Growl($rng, $sec, $f0 * 0.55, $throat * 0.9), 0, 1.0)
            $m.Add([Vox]::Sing($rng, [Snd]::Glide($sec * 0.8, $f0, $f0 * 0.85, 1), 'm', $throat, 0.2, 0.4), 0.1, 0.5)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 0.8; MaxSec = 3; MinLow = 0.05; MaxRolloff = 3000 }))

# Attack: an intake through the nose, the grab, a heavy wet bite.
$all.AddRange(@(New-OsVariants -Dir "$Out\Attack" -Name 'Attack' -Count 3 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, 0.22, $throat, $true), 0, 0.5)
            $m.Add([Wet]::Bite($rng, 1.5, 0.6), 0.2, 1.0)
            $m.Add([Vox]::Growl($rng, 0.45, $f0 * 0.5, $throat * 0.9), 0.16, 0.55)
            , $m.Render()
        } -Expect @{ MinSec = 0.3; MaxSec = 1.6; MinOnsets = 1 }))

# Wounded: a startled "hn!" - the politeness cracks for a moment.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            , [Snd]::Space([Vox]::Utter($rng, $f0 * $rng.Range(1.25, 1.5), [double[]](0, -4), [double[]]($rng.Range(0.1, 0.14), $rng.Range(0.22, 0.3)), [string[]]('h@', 'm'), 0.02, $throat, 0.45, 0.45, 0.03), 'dry')
        } -Expect @{ MinSec = 0.25; MaxSec = 1.5 }))

# Death: a last polite hum that sinks into a breath and the water.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 900) -Recipe {
            param($rng, $i)
            $hum = [Vox]::Sing($rng, [Snd]::Glide(1.6, $f0 * 1.05, $f0 * 0.6, 0.7), 'mu@', $throat, 0.3, 0.3)
            $m = New-Object Mixer
            $m.Add($hum, 0, 1.0)
            $m.Add([Vox]::Breath($rng, 1.6, $throat, $false), 1.2, 0.8)
            $m.Add([Snd]::Mul([Sea]::Gurgle($rng, 1.6, 0.8), 0.5), 1.6, 1.0)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 2; MaxSec = 6 }))

$all | Format-Table File, Ok, Sec, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
