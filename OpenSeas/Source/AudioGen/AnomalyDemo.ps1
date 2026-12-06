# Proves the anomaly audio toolkit: generates the demo set and checks every file numerically (nobody can listen here).
#   powershell -NoProfile -ExecutionPolicy Bypass -File AnomalyDemo.ps1 [-Out <dir>] [-Extras]
# Writes <Out>\*.wav (the eight demo sounds, 2-3 variants each), <Out>\extras\*.wav (one of everything else, with
# -Extras) and <Out>\analysis.csv. Exit code 1 if any file fails its checks.
# These are DESIGN SAMPLES (Design\audio-samples), not shipped sounds: nothing here is referenced by a SoundDef.
# Every -Expect below states what the sound is SUPPOSED to be (a deep moan has its energy below 600 Hz and a pitch
# between 30 and 110 Hz ...), so a recipe that drifts away from its intent fails here instead of in somebody's ears.
param(
    [string]$Out = (Join-Path $PSScriptRoot '..\..\Design\audio-samples'),
    [switch]$Extras
)
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'AnomalyToolkit.ps1')
New-Item -ItemType Directory -Force $Out | Out-Null
$Out = (Resolve-Path $Out).Path
$results = New-Object System.Collections.Generic.List[object]
function Add-Results($r) { foreach ($x in @($r)) { $results.Add($x) } }

# --- 1. The taunt: an almost-human voice with no words. Three styles: sing-song mockery, mimicry, coaxing + chuckle.
Use-OsRate 32000
$expect = @{ MinSec = 1.2; MaxSec = 7; MinPitch = 80; MaxPitch = 420; MinVoicing = 0.5; MinRolloff = 300; MaxRolloff = 3000; MaxHigh = 0.1 }
Add-Results (New-OsVariants -Dir $Out -Name 'Taunt' -Count 3 -Seed 4100 -Expect $expect -Recipe {
        param($rng, $i)
        $f0 = @(165, 138, 118)[$i - 1]; $scale = @(0.95, 0.9, 0.84)[$i - 1]
        , [Snd]::Space([Vox]::Taunt($rng, $i - 1, $f0, $scale), 'fog')
    })

# --- 2. The loud eater: a seamless chewing loop (sustainer) - bites, bone, tearing, slurps, a growl through the food.
$expect = @{ MinSec = 5; MaxSec = 8; MinOnsets = 2; MinActive = 0.9; MinLow = 0.15; MinRolloff = 500; MaxRolloff = 5000 }
Add-Results (New-OsVariants -Dir $Out -Name 'EaterChewLoop' -Count 3 -Seed 4200 -Loop -Save @{ RmsDb = -17 } -Expect $expect -Recipe {
        param($rng, $i)
        $size = @(1.6, 2.2, 3.0)[$i - 1]; $rate = @(3.1, 2.6, 2.1)[$i - 1]
        , [Wet]::ChewLoop($rng, 5.0 + $i * 0.7, $rate, $size, 0.6, 0.6)
    })

# --- 3. The stalker: click-chitter, a slow "counting" tick under it and one breath. 44.1 kHz for the clicks, and
#        the 'open' space: 'fog' low-passes at 6 kHz, which is exactly where chitin lives.
Use-OsRate 44100
$expect = @{ MinSec = 2; MaxSec = 6.5; MinCentroid = 2500; MinRolloff = 2500; MinOnsets = 2; MinHigh = 0.1; MaxLow = 0.05 }
Add-Results (New-OsVariants -Dir $Out -Name 'StalkerChitter' -Count 3 -Seed 4300 -Expect $expect -Recipe {
        param($rng, $i)
        $sec = 2.2 + 0.5 * $i
        $ch = [Bug]::Chitter($rng, $sec, $rng.Range(3200, 4400), 0.8 + 0.5 * $i)
        $count = [Bug]::ClickTrain($rng, $sec, 4, $rng.Range(6, 11), 900, 0.05)
        $br = [Vox]::Breath($rng, 0.9, 0.8, $false)
        $m = New-Object Mixer
        $m.Add($ch, 0, 1.0); $m.Add($count, 0.05, 0.35); $m.Add($br, $sec - 0.7, 0.22)
        , [Snd]::Space($m.Render(), 'open')
    })

# --- 4. The drowned bell: tolled under water. A bell has no single pitch, so the check is on its strongest partial.
Use-OsRate 32000
$expect = @{ MinSec = 5; MaxSec = 14; MaxRolloff = 900; MaxHigh = 0.01; MinPeakHz = 40; MaxPeakHz = 320; MaxOnsets = 1.5 }
Add-Results (New-OsVariants -Dir $Out -Name 'DrownedBell' -Count 2 -Seed 4400 -Expect $expect -Recipe {
        param($rng, $i)
        , [Bell]::Drowned($rng, @(131, 98)[$i - 1], 6.0, @(0.55, 0.85)[$i - 1])
    })

# --- 5. The deep moan: an enormous throat, far below. 22.05 kHz is plenty.
Use-OsRate 22050
$expect = @{ MinSec = 5; MaxSec = 14; MaxRolloff = 600; MinPitch = 30; MaxPitch = 110; MinVoicing = 0.5; MinLow = 0.2; MaxOnsets = 1 }
Add-Results (New-OsVariants -Dir $Out -Name 'DeepMoan' -Count 3 -Seed 4500 -Expect $expect -Recipe {
        param($rng, $i)
        $sec = 4.5 + $i * 0.8; $f0 = @(64, 56, 72)[$i - 1]
        $moan = [Vox]::Moan($rng, $sec, $f0, 0.6)
        $sub = [Snd]::Mul([Sea]::Rumble($rng, $sec, $f0 / 2, 1.7), [Snd]::Swell($sec, 1.2, 1.5))
        , [Snd]::Underwater([Snd]::Layer($moan, $sub, 0, 0.35), 0.8, 0.5)
    })

# --- 6. Wet footsteps: single steps (grains for a footstep SoundDef) and a stalking walk.
Use-OsRate 32000
$expect = @{ MinSec = 0.2; MaxSec = 1.0; MinLow = 0.2; MaxRolloff = 4000; MaxHigh = 0.2 }
Add-Results (New-OsVariants -Dir $Out -Name 'WetStep' -Count 3 -Seed 4600 -Expect $expect -Recipe {
        param($rng, $i)
        , [Wet]::Footstep($rng, 1.3, 1.0)
    })
$expect = @{ MinSec = 3; MaxSec = 9; MinOnsets = 1.0; MaxOnsets = 8; MinLow = 0.2 }
Add-Results (New-OsVariants -Dir $Out -Name 'WetFootsteps' -Count 2 -Seed 4650 -Expect $expect -Recipe {
        param($rng, $i)
        , [Snd]::Space([Wet]::Footsteps($rng, 5 + $i, @(0.62, 0.85)[$i - 1], 1.4, 1.0), 'fog')
    })

# --- 7. The whisper bed: a stereo loop of several voices that never become words (onCamera sustainer).
$expect = @{ MinSec = 7; MaxSec = 9; MaxVoicing = 0.5; MinRolloff = 1500; MaxLow = 0.05; MinActive = 0.9; MaxCorr = 0.7 }
Add-Results (New-OsVariants -Dir $Out -Name 'WhisperBed' -Count 2 -Seed 4700 -Loop -Save @{ RmsDb = -22 } -Expect $expect -Recipe {
        param($rng, $i)
        $len = 9.2; $side = @()
        foreach ($ch in 0, 1) {
            $m = New-Object Mixer
            foreach ($v in 1..3) { $m.Add([Vox]::Whisper($rng, $len, $rng.Range(0.8, 1.15), $rng.Range(3.5, 6.5)), 0, $rng.Range(0.6, 1.0)) }
            $wet = [Snd]::Cut([Snd]::Space($m.Render(), 'fog'), 0, $len)
            $side += , [Snd]::Loopify($wet, 1.2)
        }
        $centre = [Snd]::Loopify([Vox]::Whisper($rng, $len, 0.7, 2.5), 1.2)
        @([Snd]::Add($side[0], [Snd]::Mul($centre, 0.5)), [Snd]::Add($side[1], [Snd]::Mul($centre, 0.5)))
    })

# --- 8. The scream-like breach: something screaming as it clears the water (in the open: nothing dulls it).
$expect = @{ MinSec = 2.5; MaxSec = 8; MinRolloff = 900; MinHigh = 0.02; MinPitch = 300; MaxPitch = 1200; MinVoicing = 0.4; MinLow = 0.05 }
Add-Results (New-OsVariants -Dir $Out -Name 'BreachScream' -Count 3 -Seed 4800 -Expect $expect -Recipe {
        param($rng, $i)
        $scream = [Vox]::Scream($rng, 2.0 + 0.3 * $i, @(260, 210, 320)[$i - 1], @(820, 640, 980)[$i - 1], @(1.05, 0.9, 1.15)[$i - 1])
        , [Snd]::Space([Sea]::Breach($rng, $scream, 2.5), 'open')
    })

# --- Extras: one of everything else, so every building block has been run and measured.
if ($Extras) {
    $ex = Join-Path $Out 'extras'
    function Add-One($name, $seed, $recipe, $expect, [switch]$loop, $save) {
        if (-not $expect) { $expect = @{} }; if (-not $save) { $save = @{} }
        Add-Results (New-OsVariants -Dir $ex -Name $name -Count 1 -Seed $seed -Recipe $recipe -Expect $expect -Loop:$loop -Save $save)
    }
    Use-OsRate 32000
    Add-One 'ChildHum' 5001 { param($rng) , [Snd]::Space([Vox]::ChildHum($rng, 320, 9), 'vault') } @{ MinPitch = 200; MaxPitch = 700; MinVoicing = 0.8; MaxHigh = 0.05 }
    Add-One 'ChuckleDeep' 5002 { param($rng) , [Snd]::Space([Vox]::Chuckle($rng, 72, 0.7, 6, 4.6, 0.5), 'cavern') } @{ MaxRolloff = 1500; MinLow = 0.1 }
    Add-One 'ChuckleChild' 5003 { param($rng) , [Vox]::Chuckle($rng, 330, 1.25, 5, 5.5, 0.1) } @{ MinPitch = 250; MinOnsets = 3 }
    Add-One 'Growl' 5004 { param($rng) , [Vox]::Growl($rng, 2.4, 52, 0.7) } @{ MaxRolloff = 1500; MinLow = 0.2 }
    Add-One 'BreathBehind' 5005 { param($rng) , [Snd]::Concat([Vox]::Breath($rng, 1.1, 0.85, $true), [Snd]::Silence(0.15), [Vox]::Breath($rng, 1.5, 0.85, $false)) } @{ MaxVoicing = 0.7; MaxLow = 0.05 }
    Add-One 'Utterance' 5006 { param($rng) , [Vox]::Utter($rng, 120, [double[]](0, 2, -1, -5), [double[]](0.2, 0.25, 0.2, 0.6), [string[]]('ta', 'sio', 'ke', 'hou'), 0.05, 0.9, 0.15, 0.1, 0.04) } @{ MinVoicing = 0.5; MinPitch = 70; MaxPitch = 160 }
    Add-One 'Tear' 5007 { param($rng) , [Wet]::Tear($rng, 0.7) } @{ MaxVoicing = 0.6 }
    Add-One 'Slurp' 5008 { param($rng) , [Wet]::Slurp($rng, 0.6) } @{ MaxVoicing = 0.6; MaxLow = 0.1 }
    Add-One 'Gulp' 5009 { param($rng) , [Wet]::Gulp($rng, 2.5) } @{ MaxRolloff = 800 }
    Add-One 'BoneCrunch' 5010 { param($rng) , [Wet]::Crunch($rng, 7, 0.35, 1.0) } @{ MinCentroid = 1200; MinOnsets = 5 }
    Add-One 'ChewOnce' 5011 { param($rng) , [Wet]::Chew($rng, 3.0, 2.8, 1.2, 0.3, 0.0) } @{ MinOnsets = 2 }
    Add-One 'Sonar' 5012 { param($rng) , [Snd]::Space([Sea]::Sonar($rng, 1150, 1.4, 3), 'shallows') } @{ MinPeakHz = 1100; MaxPeakHz = 1160; MinVoicing = 0.8 }
    Add-One 'WhaleMoan' 5013 { param($rng) , [Snd]::Space([Sea]::Whale($rng, 5, 110, 0), 'underwater') } @{ MaxRolloff = 1200; MinPitch = 70; MaxPitch = 260 }
    Add-One 'WhaleSong' 5014 { param($rng) , [Snd]::Space([Sea]::Whale($rng, 5, 150, 1), 'underwater') } @{ MinPitch = 200; MaxPitch = 1200 }
    Add-One 'WhaleCreak' 5015 { param($rng) , [Snd]::Space([Sea]::Whale($rng, 3.5, 90, 2), 'underwater') } @{ MaxRolloff = 1500 }
    Add-One 'Gong' 5016 { param($rng) , [Snd]::Space([Bell]::Gong($rng, 82, 7), 'cavern') } @{ MinPeakHz = 35; MaxPeakHz = 240; MaxRolloff = 900 }
    Add-One 'BellDry' 5017 { param($rng) , [Bell]::Strike($rng, 220, 5, 1.0) } @{ MinPeakHz = 100; MaxPeakHz = 460 }
    Add-One 'RumbleLoop' 5018 { param($rng) , [Snd]::Loopify([Sea]::Rumble($rng, 9, 34, 2.3), 1.0) } @{ MaxRolloff = 200; MinLow = 0.9; MinPeakHz = 28; MaxPeakHz = 80; MaxOnsets = 1 } -loop -save @{ RmsDb = -16 }
    Add-One 'HydrophoneLoop' 5019 { param($rng) , [Snd]::Loopify([Sea]::Hiss($rng, 7), 1.0) } @{ MinActive = 0.9; MaxVoicing = 0.4; MinRolloff = 1500 } -loop -save @{ RmsDb = -26 }
    # a loop cut from the steady middle of a reverberated texture: LoopOf (the tail of the reverb must not be looped)
    Add-One 'GurgleLoop' 5020 { param($rng) , [Snd]::LoopOf([Snd]::Underwater([Sea]::Gurgle($rng, 10, 1.0), 0.3, 0.3), 1.0, 7.5, 1.0) } @{ MinSec = 7.4; MaxSec = 7.6; MinActive = 0.9 } -loop -save @{ RmsDb = -20 }
    Add-One 'VaultDrips' 5021 { param($rng) , [Snd]::Space([Sea]::Bubbles($rng, 3, 3, 900, 2600), 'vault') } @{ MinRmsDb = -40 }
    Add-One 'CavitationSnap' 5024 { param($rng) , [Snd]::Space([Sea]::Snap($rng, 2.5), 'open') } @{ MaxSec = 2.5; MinLow = 0.1; MinHigh = 0.05; MinRolloff = 1000 }
    Add-One 'ReefCrackleLoop' 5025 { param($rng) , [Snd]::Loopify([Sea]::Crackle($rng, 7, 45), 1.0) } @{ MinRolloff = 2500; MaxLow = 0.02; MaxVoicing = 0.5 } -loop -save @{ RmsDb = -24 }
    # two pulses: yours at 74 a minute, and under it a second one, slower, much larger
    Add-One 'SecondPulse' 5026 { param($rng) , [Snd]::Add([Snd]::Mul([Wet]::Heartbeat($rng, 74, 9, 1.0), 0.6), [Wet]::Heartbeat($rng, 41, 5, 3.0)) } @{ MaxRolloff = 250; MinLow = 0.85; MinOnsets = 1.2; MaxOnsets = 5 }
    Add-One 'NinthBellFourStrokes' 5027 { param($rng) , [Bell]::Toll($rng, 110, 4, 2.4, 6.0, 0.6) } @{ MinSec = 12; MaxSec = 22; MaxRolloff = 900; MinPeakHz = 45; MaxPeakHz = 280 }
    Use-OsRate 44100
    Add-One 'Stridulate' 5022 { param($rng) , [Bug]::Stridulate($rng, 1.6, 420, 4200, 7) } @{ MinCentroid = 2500; MinHigh = 0.5 }
    Add-One 'ThroatRattle' 5023 { param($rng) , [Bug]::Rattle($rng, 1.8, 650) } @{ MinOnsets = 4 }
    Use-OsRate 32000
}

$results | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Centroid, Rolloff, PeakHz, Pitch, Voicing, Onsets, Active, Problems -AutoSize | Out-String -Width 240
$results | Export-Csv -NoTypeInformation -Encoding ASCII (Join-Path $Out 'analysis.csv')
$bad = @($results | Where-Object { -not $_.Ok })
"{0} files, {1} failed" -f $results.Count, $bad.Count
if ($bad.Count -gt 0) { exit 1 }
