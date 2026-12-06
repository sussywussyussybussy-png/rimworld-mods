# Voices the Witnessed (a wet mark that becomes whatever is written about it). Run once; not part of the mod DLL:
#   powershell -NoProfile -ExecutionPolicy Bypass -File Witnessed.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Witnessed>]
# Identity: a thin whisper (throat 1.05, 'fog'), never a full voice; pencil on wet paper (noise strokes at 3..4.5 kHz);
# bone that grows with a bright crunch; everything else is wet creaking.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Witnessed'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 52300
$throat = 1.05

Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class WitnessedSound
{
    // A pencil writing fast on damp paper: strokes of band noise, each with its own pitch and a tiny tick at the start.
    public static double[] Pencil(Rng rng, int strokes, double hz)
    {
        var m = new Mixer(); double t = 0.01;
        for (int k = 0; k < strokes; k++)
        {
            double len = rng.Range(0.06, 0.2), f = hz * rng.Range(0.8, 1.25);
            var s = Snd.Mul(Snd.BPSweep(Snd.White(rng, len), Snd.Line(len, f, f * rng.Range(0.85, 1.15)), 1.6), Snd.Adsr(len, 0.004, 0.03, 0.7, 0.03));
            m.Add(Snd.Norm(s), t, rng.Range(0.5, 1.0));
            m.Add(Bug.Click(rng, f * 0.8, 3), t, 0.25);
            t += len + rng.Range(0.02, 0.09);
        }
        return m.Render();
    }
}
"@

Use-OsRate 32000
# Its call: whispering that repeats the last words written about it, with a murmur an octave down.
$all.AddRange(@(New-OsVariants -Dir "$Out\Whisper" -Name 'Whisper' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(2.0, 3.2)
            $w = [Vox]::Whisper($rng, $sec, $throat, $rng.Range(4.0, 5.5))
            $m = New-Object Mixer
            $m.Add($w, 0, 1.0)
            $m.Add([Snd]::Mul([Snd]::Resample($w, 0.5), 0.25), 0.05, 1.0)      # the shadow, slowed: not a person
            $m.Add([WitnessedSound]::Pencil($rng, 3, 3600), $sec * 0.6, 0.12)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 1.5; MaxSec = 7.5; MaxVoicing = 0.7 }))

# Being described: a pencil, close by (played softly while anyone is looking at it).
Use-OsRate 44100
$all.AddRange(@(New-OsVariants -Dir "$Out\Scratch" -Name 'Scratch' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            , [Snd]::Space([WitnessedSound]::Pencil($rng, $rng.Int(4, 8), $rng.Range(3000, 4200)), 'fog')
        } -Expect @{ MinSec = 0.3; MaxSec = 2.5; MinRolloff = 2000 }))

Use-OsRate 32000
# Movement: wet creaking (granular).
$all.AddRange(@(New-OsVariants -Dir "$Out\Creak" -Name 'Creak' -Count 4 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.4, 0.7)
            $m = New-Object Mixer
            $m.Add([Snd]::Norm([Bug]::ClickTrain($rng, $sec, $rng.Range(18, 30), $rng.Range(40, 70), $rng.Range(220, 360), 0.4)), 0, 0.7)
            $m.Add([Wet]::Squelch($rng, $sec * 0.8, $rng.Range(300, 500), $rng.Range(700, 1100), 3), 0.05, 0.6)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.2; MaxSec = 2.2 } -Save @{ RmsDb = -20 }))

# A part hardening into bone (a new line written; the thresholds).
$all.AddRange(@(New-OsVariants -Dir "$Out\Bone" -Name 'Bone' -Count 3 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, $rng.Int(6, 11), $rng.Range(0.7, 1.1), 0.65), 0, 1.0)
            $m.Add([Snd]::Norm([Bug]::ClickTrain($rng, 0.9, 12, 45, 300, 0.3)), 0.1, 0.4)
            $m.Add([Snd]::Mul([Vox]::Whisper($rng, 0.8, $throat, 6), 0.2), 0.5, 1.0)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.6; MaxSec = 3.5; MinOnsets = 2 }))

# The reach: something too long whips out and strikes (bone crack, wet tear).
$all.AddRange(@(New-OsVariants -Dir "$Out\Lash" -Name 'Lash' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $whoosh = [Snd]::Mul([Snd]::BPSweep([Snd]::White($rng, 0.22), [Snd]::Glide(0.22, 500, 3200, 0.8), 1.2), [Snd]::Curve(0.22, 0, 0, 0.8, 1, 1, 0.2))
            $m = New-Object Mixer
            $m.Add([Snd]::Norm($whoosh), 0, 0.6)
            $m.Add([Wet]::Crunch($rng, 3, 0.35, 0.8), 0.2, 1.0)
            $m.Add([Wet]::Tear($rng, 0.4), 0.24, 0.5)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.4; MaxSec = 2.5; MinOnsets = 0.5 }))   # one strike in ~1.4 s

# Wounded: a hiss that wants to be a scream.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.5, 0.8)
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Vox]::Scream($rng, $sec, 240, $rng.Range(380, 460), $throat), 0.6), 0, 1.0)
            $m.Add([Vox]::Whisper($rng, $sec + 0.2, $throat, 7), 0, 0.8)
            $m.Add([Wet]::Squelch($rng, 0.3, 400, 900, 3), 0.05, 0.5)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.4; MaxSec = 2.5 }))

# Death: every bone at once, a wet collapse, and the whisper stopping mid-word.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Whisper($rng, 1.1, $throat, 6), 0, 0.7)
            $m.Add([Wet]::Crunch($rng, 16, 1.3, 0.6), 0.9, 1.0)
            $m.Add([Sea]::Splash($rng, 0.8), 1.6, 0.6)
            $m.Add([Sea]::Gurgle($rng, 1.4, 0.7), 1.8, 0.4)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 2; MaxSec = 6; MinOnsets = 1 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
