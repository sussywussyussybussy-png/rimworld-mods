# Voices the Hail (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Hail.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Hail>]
# The Hail is a long pale thing offshore with a too-human mouth. It calls a colonist by name in the voices of the
# people they know, and it taunts. Identity: a human-pitched voice (f0 ~140) through a slightly-too-large mouth
# (scale 0.92), always shadowed an octave below by a second voice (what makes it not a person), with wet clicks in
# the pauses; heard across water at night ('fog': close, dulled).
# The calls come in three "borrowed" voices (a man, a woman, a child): the C# picks the one that matches whoever
# it is pretending to be. They cannot say words (the toolkit has no speech): they carry the melody and rhythm of
# "<name>? ... it's me ... come down", which is what the floating text spells out.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Hail'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 42000
$f0 = 140
$throat = 0.92
$space = 'fog'

Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class HailVoice
{
    // "<Name>? ... It's me. ... Come down (to the water)." as prosody: a rising two-note question, a falling
    // reassurance, a coaxing two-note fall. The same line again an octave down, late and quiet, is the thing
    // underneath. wrong = how far the last phrase sags (the mask slipping).
    public static double[] Call(Rng rng, double f0, double scale, double wrong)
    {
        int s1 = rng.Int(1, 1 << 30), s2 = rng.Int(1, 1 << 30), s3 = rng.Int(1, 1 << 30);
        double rough = rng.Range(0.04, 0.12), tempo = rng.Range(0.92, 1.1);
        Func<int, double, double, double[]> line = (seed, ff, sc) =>
        {
            var a = Vox.Utter(new Rng(seed), ff, new[] { 0.0, 4.5 }, new[] { 0.2 * tempo, 0.46 * tempo }, new[] { "e", "mA" }, 0.03, sc, 0.16, rough, 0.05);
            var b = Vox.Utter(new Rng(seed + 11), ff * 0.97, new[] { 2.0, 0.0, -2 }, new[] { 0.12 * tempo, 0.16 * tempo, 0.34 * tempo }, new[] { "i", "si", "mi" }, 0.02, sc, 0.18, rough, 0.04);
            var c = Vox.Utter(new Rng(seed + 23), ff * 0.95, new[] { 3.0, -1, -4 }, new[] { 0.2 * tempo, 0.3 * tempo, 0.55 * tempo }, new[] { "k@", "ma", "tau" }, 0.04, sc, 0.2, rough + 0.05, 0.09);
            return Snd.Concat(a, Snd.Silence(0.42 * tempo), b, Snd.Silence(0.3 * tempo), c);
        };
        var main = Snd.Norm(line(s1, f0, scale));
        double sec = Snd.Sec(main);
        // the last phrase sags: the voice forgets whose it is
        main = Snd.ResampleF(main, Snd.Curve(sec, 0, 1.0, 0.72, 1.0, 1, 1.0 - wrong));
        var shadow = Snd.Norm(line(s1, f0 * 0.5 * rng.Range(0.985, 1.015), scale * 0.78));
        var y = Snd.Layer(main, Snd.LP(shadow, 1500, 0.7), 0.035, 0.34);
        var cl = new Mixer(); double dur = Snd.Sec(y);
        for (int k = 0; k < rng.Int(3, 6); k++) cl.Add(Bug.Click(new Rng(s2 + k), rng.LogRange(900, 2400), rng.Range(1.5, 4)), rng.Range(0, dur), rng.Range(0.05, 0.1));
        cl.Add(Wet.Pop(new Rng(s3), rng.Range(700, 1100), 0.03), dur - 0.02, 0.25);
        return Snd.Add(y, cl.Render());
    }
    // A wet laugh: the chuckle of a man, with the octave-down shadow laughing a beat late and water in the throat.
    public static double[] Laugh(Rng rng, double f0, double scale)
    {
        int n = rng.Int(5, 8); double rate = rng.Range(4.4, 5.4);
        var a = Vox.Chuckle(rng.Fork(), f0, scale, n, rate, 0.25);
        var b = Vox.Chuckle(rng.Fork(), f0 * 0.5, scale * 0.8, n, rate * 0.97, 0.6);
        var y = Snd.Layer(Snd.Norm(a), Snd.LP(Snd.Norm(b), 1400, 0.7), 0.06, 0.45);
        var g = Snd.Mul(Snd.HP(Sea.Gurgle(rng, Snd.Sec(y) + 0.3, 0.7), 150, 0.7), 0.22);
        return Snd.Add(y, Snd.Cut(g, 0, Snd.Sec(y)));
    }
}
"@

Use-OsRate 32000
# Calls in borrowed voices: a man, a woman, a child (two each). The C# picks by the person it pretends to be.
$voices = @(@{ N = 'CallMan'; F = 112; S = 0.95 }, @{ N = 'CallWoman'; F = 198; S = 1.08 }, @{ N = 'CallChild'; F = 282; S = 1.22 })
$vi = 0
foreach ($v in $voices) {
    $vi++
    $voiceF0 = $v.F; $voiceScale = $v.S
    $all.AddRange(@(New-OsVariants -Dir "$Out\$($v.N)" -Name $v.N -Count 2 -Seed ($seed + 100 * $vi) -Recipe {
                param($rng, $i)
                , [Snd]::Space([HailVoice]::Call($rng, $rng.Vary($voiceF0, 0.04), $voiceScale, 0.06 + 0.1 * ($i - 1)), $space)
            } -Expect @{ MinSec = 1.8; MaxSec = 5; MinPitch = ($voiceF0 * 0.4); MaxPitch = ($voiceF0 * 2.2); MinVoicing = 0.45 }))
}

# Taunts (after a bite, from the water): its own voice, mocking. Sing-song, mimicry, coaxing-into-chuckle, and a
# fourth that is just "again?" asked twice, the second time an octave too low.
$all.AddRange(@(New-OsVariants -Dir "$Out\Taunt" -Name 'Taunt' -Count 4 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            if ($i -le 3) { , [Snd]::Space([Vox]::Taunt($rng, $i - 1, $rng.Vary($f0, 0.05), $throat), $space) }
            else {
                $q1 = [Vox]::Utter($rng.Fork(), $f0, [double[]](0, 5), [double[]](0.18, 0.5), [string[]]('@', 'kei'), 0.03, $throat, 0.15, 0.08, 0.05)
                $q2 = [Vox]::Utter($rng.Fork(), $f0 * 0.5, [double[]](0, 5), [double[]](0.2, 0.62), [string[]]('@', 'kei'), 0.03, $throat * 0.8, 0.2, 0.5, 0.08)
                , [Snd]::Space([Snd]::Concat([Snd]::Norm($q1), [Snd]::Silence(0.45), [Snd]::Mul([Snd]::Norm($q2), 0.9)), $space)
            }
        } -Expect @{ MinSec = 1.2; MaxSec = 6; MinPitch = 55; MaxPitch = 400; MinVoicing = 0.4 }))

# The wet laugh.
$all.AddRange(@(New-OsVariants -Dir "$Out\Laugh" -Name 'Laugh' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            , [Snd]::Space([HailVoice]::Laugh($rng, $rng.Vary($f0 * 0.95, 0.05), $throat), $space)
        } -Expect @{ MinSec = 0.8; MaxSec = 3.5; MinOnsets = 1 }))

# The lunge: a sharp intake, the scream that rises out of a human register into something else, water exploding.
$all.AddRange(@(New-OsVariants -Dir "$Out\Lunge" -Name 'Lunge' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, 0.28, $throat, $true), 0, 0.55)
            $scr = [Vox]::Scream($rng, $rng.Range(0.75, 1.0), $f0 * 1.4, $f0 * $rng.Range(3.6, 4.4), $throat)
            $m.Add($scr, 0.22, 1.0)
            $m.Add([Snd]::LP([Snd]::Resample($scr, 0.5), 1600, 0.7), 0.25, 0.35)
            $m.Add([Sea]::Splash($rng, 1.6), 0.2, 0.75)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.8; MaxSec = 3; MinRolloff = 400 }))

# Wounded: a person's cry of pain, almost. Short.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $scr = [Vox]::Scream($rng, $rng.Range(0.4, 0.62), $f0 * 1.5, $f0 * $rng.Range(2.6, 3.4), 1.0)
            $y = [Snd]::Layer([Snd]::Norm($scr), [Snd]::LP([Snd]::Norm([Snd]::Resample($scr, 0.5)), 1500, 0.7), 0.04, 0.3)
            , [Snd]::Space($y, $space)
        } -Expect @{ MinSec = 0.3; MaxSec = 2; MinPitch = 150; MinRolloff = 400 }))

# Death: a human scream that runs down; at the end the shadow voice is left alone, gurgling, and stops.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 900) -Recipe {
            param($rng, $i)
            $scr = [Vox]::Scream($rng, 1.5, $f0 * 1.7, $f0 * $rng.Range(3.4, 4.0), 1.0)
            $down = [Snd]::ResampleF($scr, [Snd]::Curve([Snd]::Sec($scr), 0, 1.0, 0.45, 1.0, 1, 0.5))
            $m = New-Object Mixer
            $m.Add($down, 0, 1.0)
            $m.Add([Snd]::LP([Vox]::Moan($rng, 1.8, $f0 * 0.5, $throat * 0.8), 1400, 0.7), [Snd]::Sec($down) - 0.5, 0.55)
            $m.Add([Sea]::Gurgle($rng, 1.6, 0.9), [Snd]::Sec($down) - 0.1, 0.35)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 2; MaxSec = 6 }))

# Idle (race soundCall): a low, satisfied, closed-mouth hum that turns into two wet clicks: it is thinking of you.
$all.AddRange(@(New-OsVariants -Dir "$Out\Idle" -Name 'Idle' -Count 2 -Seed ($seed + 1000) -Recipe {
            param($rng, $i)
            $hum = [Vox]::Utter($rng.Fork(), $f0 * 0.7, [double[]](0, -2, 1), [double[]](0.5, 0.4, 0.8), [string[]]('m', 'm', 'mu'), 0.06, $throat, 0.25, 0.25, 0.12)
            $m = New-Object Mixer
            $m.Add([Snd]::Norm($hum), 0, 1.0)
            $m.Add([Snd]::LP([Snd]::Norm([Snd]::Resample($hum, 0.5)), 1000, 0.7), 0.05, 0.35)
            $d = [Snd]::Sec($hum)
            $m.Add([Bug]::Click($rng, 1400, 3), $d + 0.05, 0.3); $m.Add([Bug]::Click($rng, 1100, 3), $d + 0.22, 0.25)
            , [Snd]::Space([Snd]::Underwater($m.Render(), 0.1, 0.2), $space)
        } -Expect @{ MinSec = 1; MaxSec = 5.5; MaxRolloff = 2500 }))  # the under-water tail is part of it

# Pitch is read by autocorrelation on the loudest frames; the octave shadow and the rising question make it land
# on a harmonic now and then, hence the generous upper bound on the calls.
$all | Format-Table File, Ok, Sec, Rate, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
