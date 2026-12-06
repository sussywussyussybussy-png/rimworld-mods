# Voices the Table (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Table.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Table>]
# Identity: many small wet mouths feeding in turn (slurps, squelches) over a closed-mouth hum of several voices that
# never quite agree (f0 ~92 Hz, a large throat 0.78), heard in the shallows. Signature: the beckoning hum, a chord of
# 'm' voices that opens briefly to 'u' - a mouth saying "come" without a word.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Table'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 53000
$f0 = 92
$throat = 0.78
function Wet-Close([double[]]$x) { , [Snd]::ReverbFdn([Snd]::LP($x, 7000, 0.7), 0.18, 0.6, 3600, 0.008, 0.55) }

# A chord of hummed voices; each voice drifts on its own and sags at the end.
function Hum-Chord($rng, [double]$sec, [double]$root, [string]$vowels, [double]$sag) {
    $m = New-Object Mixer
    foreach ($ratio in @(1.0, 1.0, 1.498, 2.0)) {
        $f = [Snd]::Drift($rng, [Snd]::Glide($sec, $root * $ratio * $rng.Vary(1, 0.012), $root * $ratio * $sag, 1.4), 0.6, 0.012)
        $m.Add([Vox]::Sing($rng, $f, $vowels, $throat * $rng.Vary(1, 0.04), 0.15, 0.05), $rng.Range(0, 0.12), (1.0 / $ratio))
    }
    , $m.Render()
}

Use-OsRate 32000
# The ambient: the slurping chorus, loop of 8 s (positional sustainer at the pawn).
$all.AddRange(@(New-OsVariants -Dir "$Out\Ambience" -Name 'AmbienceLoop' -Count 1 -Seed ($seed + 100) -Loop -Recipe {
            param($rng, $i)
            $len = 8.0
            $m = New-Object Mixer
            $t = 0.0
            while ($t -lt $len) {
                $m.Add([Wet]::Slurp($rng, $rng.Range(0.25, 0.6)), $t, $rng.Range(0.4, 0.9))
                if ($rng.Chance(0.5)) { $m.Add([Wet]::Squelch($rng, $rng.Range(0.12, 0.3), $rng.Range(300, 700), $rng.Range(900, 1800), 4), $t + $rng.Range(0.05, 0.3), 0.35) }
                $t += $rng.Exp(0.42)
            }
            $events = [Snd]::WrapTail((Wet-Close $m.Render()), $len)
            $hum = [Snd]::LoopOf((Hum-Chord $rng ($len + 3) $f0 'm' 1.0), 1.0, $len, 1.0)
            $bed = [Snd]::LoopOf([Sea]::Bubbles($rng, $len + 2, 10, 250, 1500), 0.5, $len, 1.0)
            , [Snd]::Mix($events, [Snd]::Mul([Snd]::Norm($hum), 0.18), [Snd]::Mul([Snd]::Norm($bed), 0.12))
        } -Expect @{ MinSec = 7; MaxSec = 8.1; MinActive = 0.8 } -Save @{ RmsDb = -24 }))

# The seat call: the beckoning hum, heard where the lone diner sits.
$all.AddRange(@(New-OsVariants -Dir "$Out\SeatCall" -Name 'SeatCall' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(2.6, 3.4)
            $chord = Hum-Chord $rng $sec ($f0 * $rng.Vary(1, 0.05)) (@('mum', 'mom', 'mwm')[$i - 1]) 0.94
            $m = New-Object Mixer
            $m.Add($chord, 0, 1.0)
            $m.Add([Wet]::Slurp($rng, 0.35), $sec * 0.85, 0.25)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 2; MaxSec = 6; MinPitch = 60; MaxPitch = 380; MinVoicing = 0.4; MaxRolloff = 2500 }))

# The slime squelch: one nibble at the seated guest.
$all.AddRange(@(New-OsVariants -Dir "$Out\Squelch" -Name 'Squelch' -Count 3 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Squelch($rng, $rng.Range(0.22, 0.38), $rng.Range(250, 450), $rng.Range(1100, 1900), 5), 0, 1.0)
            $m.Add([Wet]::Bite($rng, 0.45, 0.1), $rng.Range(0.05, 0.15), 0.7)
            , (Wet-Close $m.Render())
        } -Expect @{ MinSec = 0.2; MaxSec = 1.4; MinOnsets = 1 }))

# Eating a corpse: tearing, a crunch, slurps passed along the wreath.
$all.AddRange(@(New-OsVariants -Dir "$Out\Eat" -Name 'Eat' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Tear($rng, 0.5), 0, 0.9)
            $m.Add([Wet]::Crunch($rng, 4, 0.5, 0.4), 0.35, 0.7)
            $t = 0.6
            for ($k = 0; $k -lt 4; $k++) { $m.Add([Wet]::Slurp($rng, $rng.Range(0.2, 0.4)), $t, 0.6); $t += $rng.Range(0.2, 0.35) }
            , (Wet-Close $m.Render())
        } -Expect @{ MinSec = 1; MaxSec = 3.5; MinOnsets = 1 }))

# soundCall: mouths opening in order - a short run of wet clicks and a slurp.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $t = 0.0
            for ($k = 0; $k -lt 5 + $rng.Int(0, 4); $k++) { $m.Add([Wet]::Pop($rng, $rng.Range(500, 1100), 0.05), $t, 0.5); $t += $rng.Range(0.08, 0.16) }
            $m.Add([Wet]::Slurp($rng, 0.4), $t, 0.8)
            , (Wet-Close $m.Render())
        } -Expect @{ MinSec = 0.6; MaxSec = 2.5; MinOnsets = 1 }))

# Wounded: the wreath recoils - a squeal of many small mouths over a squelch.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Squelch($rng, 0.3, 300, 1400, 4), 0, 0.8)
            $m.Add([Vox]::Scream($rng, 0.45, $f0 * 3.2, $f0 * 5.5, 1.3), 0.03, 0.35)
            $m.Add([Vox]::Scream($rng, 0.4, $f0 * 3.6, $f0 * 6.1, 1.35), 0.07, 0.25)
            , (Wet-Close $m.Render())
        } -Expect @{ MinSec = 0.3; MaxSec = 1.8 }))

# Death: the chord of hums sags apart and stops; the last mouths keep slurping a moment.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $chord = Hum-Chord $rng 2.6 $f0 'mu@' 0.62
            $m = New-Object Mixer
            $m.Add([Snd]::Mul($chord, [Snd]::Curve(2.6, 0, 0.6, 0.15, 1, 0.8, 0.6, 1, 0)), 0, 1.0)
            $t = 1.6
            for ($k = 0; $k -lt 3; $k++) { $m.Add([Wet]::Slurp($rng, 0.3), $t, 0.4 - 0.1 * $k); $t += $rng.Range(0.35, 0.6) }
            $m.Add([Sea]::Gurgle($rng, 1.4, 0.6), 2.2, 0.35)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 2.5; MaxSec = 6 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Active, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
