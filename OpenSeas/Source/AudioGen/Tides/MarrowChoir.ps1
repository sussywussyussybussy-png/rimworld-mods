# Voices THE MARROW CHOIR (a barnacled knot of bone that sings when the living pass). Run once; not in the DLL:
#   powershell -NoProfile -ExecutionPolicy Bypass -File MarrowChoir.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\MarrowChoir>]
# Identity: a G minor-seventh chord of human-ish voices (G2 Bb2 D3 F3, each a few cents off), formant scales 0.85..1.1
# (several throats, none quite one size), heard in a long wet reverb; signature block: barnacle crackle and bone creak
# under the chord.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\MarrowChoir'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 52300

Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class ChoirVoice
{
    public static readonly double[] Chord = { 98.0, 116.54, 146.83, 174.61 };
    static readonly string[] Paths = { "ouao", "aoua", "@ou@", "uo@o", "oaou" };

    // One held voice of the choir: a pitch that wanders a few cents, an amplitude that breathes, a slow vowel path.
    public static double[] Voice(Rng rng, double sec, double f0, double scale, string vowels, double rough)
    {
        var f = Snd.Drift(rng, Snd.Vibrato(Snd.Const(sec, f0 * rng.Range(0.994, 1.006)), rng.Range(4.0, 5.2), 0.006, 1.5), 0.25, 0.008);
        var v = Vox.Sing(rng, f, vowels, scale, 0.25, rough);
        return Snd.Mul(Snd.Norm(v), Snd.Wander(rng, sec, 0.12, 0.35, 1.0));
    }

    // The choir: every chord note sung by one or two voices, the bass doubled an octave down.
    public static double[] Choir(Rng rng, double sec, int extra, bool hummed)
    {
        var m = new Mixer();
        for (int k = 0; k < Chord.Length; k++)
        {
            string path = hummed ? "m" : Paths[rng.Int(0, Paths.Length)];
            m.Add(Voice(rng, sec, Chord[k], rng.Range(0.88, 1.08), path, 0.08), 0, k == 0 ? 0.8 : 0.6);
            if (!hummed && rng.Chance(0.6)) m.Add(Voice(rng, sec, Chord[k] * rng.Range(0.996, 1.004), rng.Range(0.86, 1.1), Paths[rng.Int(0, Paths.Length)], 0.1), 0, 0.35);
        }
        m.Add(Voice(rng, sec, Chord[0] * 0.5, 0.84, hummed ? "m" : "uou", 0.2), 0, 0.55);
        for (int e = 0; e < extra; e++) m.Add(Voice(rng, sec, Chord[rng.Int(1, Chord.Length)] * 2.0, rng.Range(0.95, 1.12), Paths[rng.Int(0, Paths.Length)], 0.05), 0, 0.3);
        var y = m.Render();
        if (hummed) y = Snd.LP(y, 700, 0.7);
        return Snd.Norm(y);
    }

    // What grows on it: a slow reef crackle and the odd creak of bone taking weight.
    public static double[] Barnacles(Rng rng, double sec)
    {
        var c = Snd.Mul(Snd.LP(Sea.Crackle(rng, sec, 9), 2600, 0.7), 0.5);
        var m = new Mixer(); m.Add(c, 0, 1.0);
        double t = rng.Range(0.5, 2.0);
        while (t < sec - 1) { m.Add(Snd.LP(Wet.Crunch(rng, rng.Int(1, 3), 0.25, 0.3), 1800, 0.7), t, rng.Range(0.25, 0.45)); t += rng.Range(2.5, 5.0); }
        return m.Render();
    }
}
"@

Use-OsRate 32000

# The choir loop (the race's presence; played from code so its volume can grow with every voice it adds).
$all.AddRange(@(New-OsVariants -Dir "$Out\Choir" -Name 'ChoirLoop' -Count 1 -Seed ($seed + 100) -Loop -Recipe {
            param($rng, $i)
            $len = 12.0; $sec = $len + 4.0
            $x = [Snd]::Add([ChoirVoice]::Choir($rng, $sec, 1, $false), [Snd]::Mul([ChoirVoice]::Barnacles($rng, $sec), 0.35))
            $x = [Snd]::ReverbFdn($x, 0.4, 3.2, 3200, 0.03, 1.4)
            , [Snd]::LoopOf($x, 2.5, $len, 1.5)
        } -Expect @{ MinSec = 11.9; MaxSec = 12.1; MinActive = 0.9; MaxRolloff = 1600 } -Save @{ RmsDb = -22 }))

# The murmur (settled in the cold cradle): the same chord hummed through closed mouths.
$all.AddRange(@(New-OsVariants -Dir "$Out\Murmur" -Name 'MurmurLoop' -Count 1 -Seed ($seed + 200) -Loop -Recipe {
            param($rng, $i)
            $len = 10.0; $sec = $len + 4.0
            $x = [Snd]::Add([ChoirVoice]::Choir($rng, $sec, 0, $true), [Snd]::Mul([ChoirVoice]::Barnacles($rng, $sec), 0.2))
            $x = [Snd]::ReverbFdn($x, 0.35, 2.6, 1800, 0.03, 1.2)
            , [Snd]::LoopOf($x, 2.5, $len, 1.5)
        } -Expect @{ MinSec = 9.9; MaxSec = 10.1; MinActive = 0.9; MaxRolloff = 900 } -Save @{ RmsDb = -24 }))

# soundCall: a breath of the chord, two or three voices for a moment.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(2.4, 3.0)
            $m = New-Object Mixer
            $m.Add([ChoirVoice]::Voice($rng, $sec, [ChoirVoice]::Chord[0], 0.9, 'mou', 0.1), 0, 0.8)
            $m.Add([ChoirVoice]::Voice($rng, $sec * 0.8, [ChoirVoice]::Chord[2], 1.0, 'mo@', 0.08), 0.3, 0.6)
            $x = [Snd]::Mul($m.Render(), [Snd]::Swell($m.Length, 0.6, 0.9))
            , [Snd]::ReverbFdn($x, 0.35, 2.4, 3000, 0.02, 1.2)
        } -Expect @{ MinSec = 2; MaxSec = 6; MinVoicing = 0.4 }))

# The swell when someone joins (a pawn walks in to sing, or dies beside it): the chord rises and one more voice,
# higher than the rest, slides in from below.
$all.AddRange(@(New-OsVariants -Dir "$Out\Swell" -Name 'Swell' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = 5.0
            $base = [Snd]::Mul([ChoirVoice]::Choir($rng, $sec, 0, $false), [Snd]::Curve($sec, 0, 0.2, 0.55, 1.0, 1, 0.0))
            $newF = [Snd]::Curve(3.4, 0, [ChoirVoice]::Chord[2] * 1.2, 0.35, [ChoirVoice]::Chord[3] * 2.0, 1, [ChoirVoice]::Chord[3] * 1.98)
            $new = [Snd]::Mul([Snd]::Norm([Vox]::Sing($rng, $newF, 'oa@', 1.05, 0.3, 0.05)), [Snd]::Swell(3.4, 0.8, 1.0))
            $x = [Snd]::Layer($base, $new, 1.2, 0.6)
            , [Snd]::ReverbFdn($x, 0.4, 3.0, 3200, 0.03, 1.4)
        } -Expect @{ MinSec = 4; MaxSec = 9; MinVoicing = 0.4 }))

# Cracking bone (barnacles bursting through a singer's skin, or bone shifting in the knot).
$all.AddRange(@(New-OsVariants -Dir "$Out\Crack" -Name 'Crack' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $c = [Wet]::Crunch($rng, 2 + $i, $rng.Range(0.35, 0.6), $rng.Range(0.5, 0.7))
            $thump = [Snd]::Mul([Snd]::LP([Snd]::Brown($rng, 0.3), 220, 0.9), [Snd]::Perc(0.3, 0.002, 0.06))
            , [Snd]::ReverbFdn([Snd]::Layer($c, [Snd]::Norm($thump), 0, 0.5), 0.2, 0.9, 4000, 0.01, 0.6)
        } -Expect @{ MinSec = 0.3; MaxSec = 2.5; MinOnsets = 1 }))

# soundWounded: the chord stabbed into a dissonant cluster, with a crack.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.7, 0.95)
            $m = New-Object Mixer
            foreach ($semi in @(0, 1, 6)) {
                $f = [Snd]::Glide($sec, 147 * [Math]::Pow(2, ($semi + 2) / 12.0), 147 * [Math]::Pow(2, $semi / 12.0), 0.5)
                $m.Add([Snd]::Norm([Vox]::Sing($rng, $f, 'a@', $rng.Range(0.9, 1.05), 0.3, 0.45)), 0, 0.5)
            }
            $x = [Snd]::Mul($m.Render(), [Snd]::Perc($m.Length, 0.02, $sec * 0.5))
            $x = [Snd]::Layer($x, [Wet]::Crunch($rng, 2, 0.3, 0.6), 0.02, 0.6)
            , [Snd]::ReverbFdn($x, 0.3, 1.6, 3500, 0.02, 1.0)
        } -Expect @{ MinSec = 0.5; MaxSec = 3.5 }))

# soundDeath: the choir collapses voice by voice into one, which sags and stops.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $ends = @(1.2, 2.1, 3.0, 4.6)
            for ($k = 0; $k -lt 4; $k++) {
                $sec = $ends[3 - $k]
                $f = [Snd]::Curve($sec, 0, [ChoirVoice]::Chord[$k], 0.75, [ChoirVoice]::Chord[$k] * 0.99, 1, [ChoirVoice]::Chord[$k] * 0.84)
                $v = [Snd]::Norm([Vox]::Sing($rng, $f, 'ao@', $rng.Range(0.9, 1.05), 0.25, 0.12 + 0.1 * $k))
                $m.Add([Snd]::Mul($v, [Snd]::Swell($sec, 0.3, 0.25)), 0, 0.55)
            }
            $m.Add([Wet]::Crunch($rng, 4, 0.5, 0.6), 4.5, 0.6)
            , [Snd]::ReverbFdn($m.Render(), 0.35, 2.2, 3000, 0.03, 1.3)
        } -Expect @{ MinSec = 4; MaxSec = 9 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
