# Voices the Sounding (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Sounding.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Sounding>]
# Identity: a lead line, a bell buoy, and a voice that counts. The count is whispered at a steady leadsman's cadence
# (scale 0.95, close and dry) and always stops on the breath before the number. The buoy is a cast bell around
# 440-520 Hz rocked by swell, never quite regular. Signature block: SoundingVoice.Count.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Sounding'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class SoundingVoice
{
    static readonly string[] Vowels = { "@u", "u", "i", "o", "ai", "i", "e", "ei", "ai", "e" };
    static readonly char[] Onsets = { 'w', 't', 't', 'f', 'f', 's', 's', 'e', 'n', 't' };

    // Whispered counting at a steady cadence. It never reaches the number: after the last syllable there is a breath
    // taken for the next one, and the start of it, and then nothing.
    public static double[] Count(Rng rng, int syllables, double scale)
    {
        var m = new Mixer();
        double t = 0.02;
        int start = rng.Int(0, 3);
        for (int k = 0; k < syllables; k++)
        {
            int idx = (start + k) % Vowels.Length;
            double len = rng.Range(0.2, 0.3);
            var src = Snd.Mul(Snd.HP(Snd.White(rng, len), 450, 0.7), Snd.Curve(len, 0, 0, 0.12, 1, 0.6, 0.7, 1, 0));
            var syl = Snd.Norm(Vox.Shape(src, Vox.Track(len, Vowels[idx], scale)));
            char on = Onsets[idx];
            if (on == 's' || on == 'f')
            {
                double ol = 0.07;
                var hiss = Snd.Mul(Snd.BP(Snd.White(rng, ol), on == 's' ? 5600 : 2600, 1.4), Snd.Hann(ol));
                m.Add(hiss, t, on == 's' ? 0.45 : 0.3);
                t += ol * 0.8;
            }
            else if (on == 't')
            {
                m.Add(Snd.Mul(Snd.HP(Snd.White(rng, 0.02), 2500, 0.7), Snd.Perc(0.02, 0.001, 0.004)), t, 0.5);
                t += 0.02;
            }
            m.Add(syl, t, rng.Range(0.75, 1.0));
            t += len + rng.Range(0.34, 0.46) + 0.02 * k;   // the cadence slows as it nears the figure
        }
        m.Add(Vox.Breath(rng, 0.35, scale, true), t, 0.5);
        t += 0.38;
        var stop = Snd.Mul(Snd.BP(Snd.White(rng, 0.05), 2600, 1.4), Snd.Hann(0.05));   // the first sound of the number
        m.Add(stop, t, 0.35);
        return m.Render();
    }

    // The line running out over the gunwale: rope hiss with a tick at every knot, slowing as the lead goes deep.
    public static double[] LineRun(Rng rng, double sec)
    {
        var rope = Snd.Mul(Snd.BPSweep(Snd.White(rng, sec), Snd.Glide(sec, 1600, 800, 0.8), 2.0), Snd.Curve(sec, 0, 0, 0.1, 1, 0.8, 0.6, 1, 0));
        var knots = Snd.BP(Bug.ClickTrain(rng, sec, 11, 3, 900, 0.15), 1100, 2.5);
        return Snd.Add(Snd.Mul(Snd.Norm(rope), 0.5), Snd.Norm(knots));
    }

    // A bell buoy rocked by the swell: two or three strokes, never evenly spaced.
    public static double[] Buoy(Rng rng, double hz, int strokes)
    {
        var m = new Mixer();
        double t = 0;
        for (int k = 0; k < strokes; k++)
        {
            m.Add(Bell.Strike(rng, hz * rng.Range(0.995, 1.005), 3.2, rng.Range(0.45, 0.65)), t, k == 0 ? 1.0 : rng.Range(0.55, 0.85));
            t += rng.Range(0.7, 1.6);
        }
        return m.Render();
    }
}
"@
$all = New-Object System.Collections.Generic.List[object]
$seed = 49300
$throat = 0.95
Use-OsRate 32000

# The plumb: line running out, the lead hitting the water, a long wet settling.
$all.AddRange(@(New-OsVariants -Dir "$Out\Plumb" -Name 'Plumb' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $run = $rng.Range(0.9, 1.4)
            $m.Add([SoundingVoice]::LineRun($rng, $run), 0, 0.6)
            $m.Add([Sea]::Splash($rng, $rng.Range(0.5, 0.8)), $run * 0.35, 1.0)
            $m.Add([Snd]::Mul([Sea]::Bubbles($rng, 1.2, 14, 300, 900), 0.5), $run * 0.35 + 0.15, 0.6)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 1.2; MaxSec = 5 }))

# The count that never says the number.
Use-OsRate 44100
$all.AddRange(@(New-OsVariants -Dir "$Out\Count" -Name 'Count' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            , [Snd]::Space([SoundingVoice]::Count($rng, 4 + $i, $throat), 'fog')
        } -Expect @{ MinSec = 2.5; MaxSec = 8; MinRolloff = 1200; MaxVoicing = 0.7 }))

# soundCall: the bell buoy.
Use-OsRate 32000
$all.AddRange(@(New-OsVariants -Dir "$Out\Buoy" -Name 'Buoy' -Count 3 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([SoundingVoice]::Buoy($rng, @(466, 440, 494)[$i - 1], 1 + $i % 3), 0, 1.0)
            $m.Add([Snd]::Mul([Sea]::Gurgle($rng, 2.5, 0.3), 0.15), 0, 1.0)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 2.5; MaxSec = 9; MinPeakHz = 200 }))

# The keeper is gone and the figure is in everyone: a crowd of counting whispers over the buoy and a low swell
# (stereo, on camera).
$all.AddRange(@(New-OsVariants -Dir "$Out\Spill" -Name 'Spill' -Count 1 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = 6.0
            $l = New-Object Mixer; $r = New-Object Mixer
            for ($k = 0; $k -lt 7; $k++) {
                $c = [SoundingVoice]::Count($rng, 5 + $k % 3, $throat * $rng.Range(0.85, 1.1))
                $at = $rng.Range(0.2, 1.8); $g = $rng.Range(0.25, 0.45); $pan = $rng.Range(-0.9, 0.9)
                $l.Add($c, $at, $g * (1 - $pan) * 0.6); $r.Add($c, $at + $rng.Range(0, 0.02), $g * (1 + $pan) * 0.6)
            }
            $buoy = [SoundingVoice]::Buoy($rng, 440, 3)
            $l.Add($buoy, 0.5, 0.35); $r.Add($buoy, 0.52, 0.35)
            $rum = [Snd]::Mul([Sea]::Rumble($rng, $sec, 38, 1.7), [Snd]::Swell($sec, 2.0, 2.5))
            $rum2 = [Snd]::Add($rum, [Snd]::Mul([Snd]::Distort([Snd]::Resample($rum, 2.0), 2.0), 0.3))
            $l.Add($rum2, 0, 0.28); $r.Add($rum2, 0, 0.28)
            $left = [Snd]::ReverbFdn($l.Render(), 0.35, 2.4, 5000, 0.02, 1.4)
            $right = [Snd]::ReverbFdn($r.Render(), 0.35, 2.6, 5000, 0.025, 1.5)
            @($left, $right)
        } -Expect @{ MinSec = 5; MaxSec = 15; MaxCorr = 0.95; MinRolloff = 300 }))   # reverb tails run long; the whispers must carry it, not the rumble

# soundWounded: a clank of lead and a rattle of line.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Bell]::Strike($rng, $rng.Range(780, 980), 0.7, 1.0), 0, 0.7)
            $m.Add([Bug]::Click($rng, 650, 30), 0, 0.8)
            $m.Add([Snd]::BP([Bug]::ClickTrain($rng, 0.4, 16, 8, 900, 0.2), 1000, 2), 0.05, 0.5)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.4; MaxSec = 2.5; MinOnsets = 0.5 }))

# soundDeath: the line parts with a crack; far off, the buoy rings once under the water and stops.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 1 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Snap($rng, 1.6), 0, 0.9)
            $m.Add([SoundingVoice]::LineRun($rng, 0.8), 0.05, 0.5)
            $m.Add([Bell]::Drowned($rng, 233, 4.0, 0.6), 0.9, 0.8)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 3; MaxSec = 9 }))

# race soundAmbience-style loop played by the framework while it is spawned: a line creaking against its coil, and
# water lapping at the stones.
$all.AddRange(@(New-OsVariants -Dir "$Out\Ambience" -Name 'AmbienceLoop' -Count 1 -Seed ($seed + 700) -Loop -Recipe {
            param($rng, $i)
            $len = 8.0
            $creak = [Snd]::BP([Sea]::Whale($rng, $len + 2, 140, 2), 700, 1.2)
            $lap = [Snd]::Mul([Sea]::Gurgle($rng, $len + 2, 0.35), 0.6)
            $bed = [Snd]::Add([Snd]::Mul([Snd]::Norm($creak), 0.35), $lap)
            , [Snd]::LoopOf([Snd]::Space($bed, 'open'), 0.8, $len, 1.2)
        } -Expect @{ MinSec = 7; MaxSec = 11; MinActive = 0.6 } -Save @{ RmsDb = -26 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, PeakHz, Pitch, Voicing, Onsets, Corr, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
