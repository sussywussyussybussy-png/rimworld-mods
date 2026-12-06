# Voices the Log (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Log.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Log>]
# Identity: a sodden ledger. Wet paper (pages peeling apart, a flutter that sags), a quill nib scratching on damp
# paper in short strokes, and water dripping off the boards. When an entry comes true: a page torn out over a bell
# heard through water. Signature block: LogVoice.Page (a peeled, fluttering page turn).
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Log'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class LogVoice
{
    // One wet page: it peels off the one beneath (a squelch), flutters over (band noise, sweeping down) and lands.
    public static double[] Page(Rng rng, double sec)
    {
        var n = Snd.Tremolo(Snd.White(rng, sec), rng.Range(16, 28), 0.75);
        var sweep = Snd.BPSweep(n, Snd.Glide(sec, rng.Range(2800, 3600), rng.Range(700, 1000), 0.7), 1.3);
        var env = Snd.Curve(sec, 0, 0, 0.12, 1, 0.55, 0.55, 1, 0);
        var m = new Mixer();
        m.Add(Wet.Squelch(rng, 0.16, 500, 1600, 3), 0, 0.6);
        m.Add(Snd.Mul(Snd.Norm(sweep), env), 0.08, 0.8);
        var flop = Snd.Mul(Snd.LP(Snd.White(rng, 0.2), 700, 0.8), Snd.Perc(0.2, 0.004, 0.05));
        m.Add(flop, 0.08 + sec * 0.92, 0.5);
        return m.Render();
    }

    // A quill on damp paper: a few short strokes of nib noise with ticks where it catches.
    public static double[] Quill(Rng rng, int strokes)
    {
        var m = new Mixer();
        double t = 0;
        for (int s = 0; s < strokes; s++)
        {
            double len = rng.Range(0.08, 0.26);
            var nib = Snd.BP(Snd.HP(Snd.White(rng, len), 1800, 0.7), rng.Range(3200, 4800), 2.2);
            var env = Snd.Mul(Snd.Hann(len), Snd.Wander(rng, len, 40, 0.5, 1.0));
            m.Add(Snd.Mul(Snd.Norm(nib), env), t, rng.Range(0.6, 1.0));
            m.Add(Snd.HP(Snd.Dust(rng, len, 30), 2500, 0.7), t, 0.5);
            t += len + rng.Range(0.04, 0.16);
        }
        var paper = Snd.Mul(Snd.LP(Snd.Pink(rng, t + 0.1), 1500, 0.7), 0.06);
        m.Add(paper, 0, 1.0);
        return m.Render();
    }
}
"@
$all = New-Object System.Collections.Generic.List[object]
$seed = 48200
Use-OsRate 44100

# soundCall and the reading: a page turning.
$all.AddRange(@(New-OsVariants -Dir "$Out\Page" -Name 'Page' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            , [Snd]::Space([LogVoice]::Page($rng, $rng.Range(0.35, 0.6)), 'fog')
        } -Expect @{ MinSec = 0.35; MaxSec = 1.4; MinRolloff = 900 }))

# Dawn: the entry being written.
$all.AddRange(@(New-OsVariants -Dir "$Out\Quill" -Name 'Quill' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            , [Snd]::Space([LogVoice]::Quill($rng, 3 + $i), 'fog')
        } -Expect @{ MinSec = 0.5; MaxSec = 3; MinRolloff = 2000; MinOnsets = 0.5 }))   # strokes are Hann-shaped: soft attacks, ~1 counted per second

# The ledger dripping (granular ambient, also played when it is pushed under the basin).
Use-OsRate 32000
$all.AddRange(@(New-OsVariants -Dir "$Out\Drip" -Name 'Drip' -Count 4 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Pop($rng, $rng.Range(700, 1400), 0.12), 0, 1.0)
            if ($rng.Chance(0.5)) { $m.Add([Wet]::Pop($rng, $rng.Range(900, 1700), 0.08), $rng.Range(0.12, 0.3), 0.4) }
            , [Snd]::Space($m.Render(), 'vault')
        } -Expect @{ MinSec = 0.1; MaxSec = 1.5 } -Save @{ RmsDb = -21 }))

# The hour comes: a page torn out over a bell heard through water, and a breath of whisper.
$all.AddRange(@(New-OsVariants -Dir "$Out\Fate" -Name 'Fate' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Tear($rng, 0.55), 0, 0.8)
            $m.Add([Bell]::Drowned($rng, @(131, 117)[$i - 1], 3.2, 0.7), 0.25, 0.9)
            $m.Add([Snd]::Mul([Vox]::Whisper($rng, 1.6, 1.0, 4), [Snd]::Swell(1.6, 0.4, 0.8)), 0.9, 0.25)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 2.5; MaxSec = 8 }))   # the drowned bell rings on for 3-4 s after the tear

# soundWounded: wet paper tearing.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Tear($rng, $rng.Range(0.25, 0.4)), 0, 1.0)
            $m.Add([Wet]::Squelch($rng, 0.2, 400, 1200, 3), 0.05, 0.5)
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 0.25; MaxSec = 1.6 }))   # 'fog' adds ~1 s of room

# soundDeath: the ledger comes apart into pulp; the last pages flutter and stop.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 1 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Tear($rng, 1.0), 0, 1.0)
            $m.Add([Snd]::Mul([Sea]::Gurgle($rng, 1.6, 0.7), 0.6), 0.4, 0.7)
            for ($k = 0; $k -lt 3; $k++) { $m.Add([LogVoice]::Page($rng, 0.4 - 0.08 * $k), 0.9 + 0.45 * $k, 0.5 - 0.12 * $k) }
            , [Snd]::Space($m.Render(), 'fog')
        } -Expect @{ MinSec = 1.5; MaxSec = 5 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, PeakHz, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
