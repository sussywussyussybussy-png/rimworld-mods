# Voices the Nacre (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Nacre.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Nacre>]
# Identity: no throat at all. A shell (grinding calcite, a dull clap when it shuts) and the "song in the nacre": glassy
# partials around 1.1-1.8 kHz that beat slowly against each other, the sound of something lustrous holding still.
# Signature block: a detuned triad of pure partials (NacreVoice.Chord) that every sound of it carries somewhere.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Nacre'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class NacreVoice
{
    // A held cluster of pure partials, each pair a fraction of a hertz apart, with a slow swell: lustre as sound.
    public static double[] Chord(Rng rng, double sec, double root, double shimmer)
    {
        double[] ratios = { 1.0, 1.2599, 1.4983, 2.0, 2.3784 };     // a minor-ish cluster, slightly out of true
        var y = new double[Snd.N(sec)];
        for (int k = 0; k < ratios.Length; k++)
        {
            double f = root * ratios[k] * (1 + rng.Range(-0.004, 0.004));
            double beat = rng.Range(0.12, 0.45) * shimmer;
            double amp = 1.0 / (1 + k * 0.7);
            double ph1 = rng.Range(0, Snd.TAU), ph2 = rng.Range(0, Snd.TAU);
            for (int i = 0; i < y.Length; i++)
            {
                double t = i / (double)Snd.SR;
                y[i] += amp * (0.6 * Math.Sin(Snd.TAU * f * t + ph1) + 0.4 * Math.Sin(Snd.TAU * (f + beat) * t + ph2));
            }
        }
        return Snd.Norm(y);
    }

    // Calcite grinding: a dense crackle through a slowly sweeping resonance, with a few larger cracks.
    public static double[] Grind(Rng rng, double sec, double f0, double f1, double density)
    {
        var dust = Snd.Mul(Snd.Dust(rng, sec, density), Snd.Wander(rng, sec, 6, 0.4, 1.0));
        var body = Snd.BPSweep(Snd.Add(dust, Snd.Mul(Snd.Brown(rng, sec), 0.6)), Snd.Glide(sec, f0, f1, 0.8), 2.5);
        var cracks = Wet.Crunch(rng, 4 + rng.Int(0, 4), sec, 0.35);
        return Snd.Norm(Snd.Add(Snd.Norm(body), Snd.Mul(Snd.Norm(cracks), 0.55)));
    }
}
"@
$all = New-Object System.Collections.Generic.List[object]
$seed = 47100
$root = 1180
Use-OsRate 32000

# The shell opens: a long grind that rises, then the chord blooms out of it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Open" -Name 'Open' -Count 2 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $g = [NacreVoice]::Grind($rng, 1.5, 180, 520, 260)
            $m.Add([Snd]::Mul($g, [Snd]::Curve(1.5, 0, 0, 0.15, 1, 0.8, 0.9, 1, 0)), 0, 0.9)
            $c = [NacreVoice]::Chord($rng, 2.2, $root * $rng.Range(0.95, 1.05), 1.0)
            $m.Add([Snd]::Mul($c, [Snd]::Swell(2.2, 0.6, 1.4)), 1.0, 0.35)
            , [Snd]::ReverbFdn($m.Render(), 0.25, 1.4, 5000, 0.01, 0.6)
        } -Expect @{ MinSec = 2; MaxSec = 4.5; MinRolloff = 300 }))

# The shell closes: a shorter grind and a dull clap of shell on shell.
$all.AddRange(@(New-OsVariants -Dir "$Out\Close" -Name 'Close' -Count 2 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $g = [NacreVoice]::Grind($rng, 0.8, 480, 200, 300)
            $m.Add([Snd]::Mul($g, [Snd]::Curve(0.8, 0, 0, 0.2, 1, 1, 0.6)), 0, 0.8)
            $clap = [Snd]::Mul([Snd]::LP([Snd]::White($rng, 0.25), 900, 0.9), [Snd]::Perc(0.25, 0.002, 0.05))
            $thud = [Snd]::Mul([Snd]::Sine(0.4, $rng.Range(70, 90)), [Snd]::Perc(0.4, 0.004, 0.09))
            $m.Add($clap, 0.78, 1.0); $m.Add($thud, 0.78, 0.8)
            $m.Add([Wet]::Crunch($rng, 3, 0.3, 0.5), 0.8, 0.4)
            , [Snd]::ReverbFdn($m.Render(), 0.2, 0.9, 4000, 0.01, 0.5)
        } -Expect @{ MinSec = 0.8; MaxSec = 2.5; MinOnsets = 0.5 }))

# soundCall: the song in the nacre. A soft glassy strike, the chord ringing after it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Song" -Name 'Song' -Count 3 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $f = $root * @(1.0, 1.122, 0.891)[$i - 1]
            $m = New-Object Mixer
            $m.Add([Bell]::Strike($rng, $f, 2.6, 0.9), 0, 0.45)
            $c = [NacreVoice]::Chord($rng, 3.2, $f, 1.3)
            $m.Add([Snd]::Mul($c, [Snd]::Curve(3.2, 0, 0, 0.12, 1, 0.5, 0.6, 1, 0)), 0.05, 0.55)
            , [Snd]::ReverbFdn([Snd]::Chorus($m.Render(), 0.3, 4, 0.3), 0.35, 2.2, 7000, 0.02, 0.9)
        } -Expect @{ MinSec = 2.5; MaxSec = 6; MinRolloff = 800; MinPeakHz = 600 }))

# Nacre setting in someone's joints: a short dry crackle with a glint of the chord.
$all.AddRange(@(New-OsVariants -Dir "$Out\Crackle" -Name 'Crackle' -Count 3 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.6, 0.9)
            $m = New-Object Mixer
            $m.Add([Snd]::HP([Sea]::Crackle($rng, $sec, 70), 900, 0.7), 0, 0.8)
            $m.Add([Wet]::Crunch($rng, 5, $sec, 0.75), 0.02, 0.6)
            $m.Add([Snd]::Mul([NacreVoice]::Chord($rng, $sec + 0.4, $root * 1.5, 1.5), [Snd]::Perc($sec + 0.4, 0.01, 0.25)), 0.1, 0.25)
            , $m.Render()
        } -Expect @{ MinSec = 0.5; MaxSec = 1.6; MinRolloff = 1500 }))

# Someone turns to pearl (on camera): the chord swells backwards into a crackling stroke, then one pure note is left.
Use-OsRate 32000
$all.AddRange(@(New-OsVariants -Dir "$Out\Pearled" -Name 'Pearled' -Count 1 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $swell = [Snd]::Reverse([Snd]::ReverbFdn([Bell]::Strike($rng, $root * 0.75, 2.5, 0.8), 0.5, 2.0, 6000, 0.01, 1.2))
            $m.Add([Snd]::Mul($swell, 0.7), 0, 1.0)
            $t = [Snd]::Sec($swell)
            $m.Add([Snd]::HP([Sea]::Crackle($rng, 1.6, 120), 1200, 0.7), $t - 0.1, 0.5)
            $m.Add([Wet]::Crunch($rng, 9, 1.2, 0.8), $t - 0.05, 0.5)
            $m.Add([Bell]::Strike($rng, $root * 0.75, 3.5, 0.6), $t, 0.6)
            $note = [Snd]::Mul([Snd]::Sine(4.0, $root * 1.5), [Snd]::Curve(4.0, 0, 0, 0.1, 0.5, 0.7, 0.35, 1, 0))
            $m.Add($note, $t + 0.4, 0.35)
            , [Snd]::ReverbFdn($m.Render(), 0.35, 2.5, 6000, 0.02, 1.4)
        } -Expect @{ MinSec = 4; MaxSec = 10 }))

# soundWounded: the shell cracks; a hiss of grit.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, 4, 0.35, 0.9), 0, 1.0)
            $m.Add([Snd]::Mul([Snd]::BP([Snd]::White($rng, 0.6), 3500, 1.2), [Snd]::Perc(0.6, 0.01, 0.2)), 0.05, 0.35)
            $m.Add([Snd]::Mul([NacreVoice]::Chord($rng, 0.8, $root * 1.26, 2.0), [Snd]::Perc(0.8, 0.005, 0.18)), 0.02, 0.3)
            , [Snd]::ReverbFdn($m.Render(), 0.15, 0.7, 6000, 0.005, 0.4)
        } -Expect @{ MinSec = 0.3; MaxSec = 1.6; MinOnsets = 0.5 }))

# soundDeath: the shell shatters; glass-bright fragments fall and the chord collapses to nothing.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 1 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, 14, 1.0, 0.9), 0, 1.0)
            $m.Add([Snd]::Mul([Snd]::Sine(0.8, 62), [Snd]::Perc(0.8, 0.005, 0.2)), 0, 0.7)
            for ($k = 0; $k -lt 6; $k++) { $m.Add([Bell]::Strike($rng, $root * $rng.Range(1.4, 2.6), 1.2, 1.0), 0.2 + 0.18 * $k + $rng.Range(0, 0.1), 0.25 - 0.03 * $k) }
            $c = [NacreVoice]::Chord($rng, 3.0, $root, 1.0)
            $fall = [Snd]::ResampleF($c, [Snd]::Curve(3.0, 0, 1.0, 1, 0.5))
            $m.Add([Snd]::Mul($fall, [Snd]::Curve([Snd]::Sec($fall), 0, 0.8, 1, 0)), 0.3, 0.4)
            , [Snd]::ReverbFdn($m.Render(), 0.3, 1.8, 6000, 0.01, 1.0)
        } -Expect @{ MinSec = 2; MaxSec = 7 }))

# While open: the chord hangs over the shell (code-owned sustainer, positional). Seamless loop.
$all.AddRange(@(New-OsVariants -Dir "$Out\OpenLoop" -Name 'OpenLoop' -Count 1 -Seed ($seed + 800) -Loop -Recipe {
            param($rng, $i)
            $len = 8.0
            $c = [NacreVoice]::Chord($rng, $len + 2, $root * 0.5, 0.8)
            $c = [Snd]::Tremolo($c, 0.21, 0.35)
            $grit = [Snd]::Mul([Snd]::HP([Sea]::Crackle($rng, $len + 2, 18), 1500, 0.7), 0.12)
            $bed = [Snd]::Add($c, $grit)
            , [Snd]::LoopOf([Snd]::ReverbFdn($bed, 0.3, 2.0, 6000, 0.01, 0.9), 1.0, $len, 1.5)
        } -Expect @{ MinSec = 7; MaxSec = 11; MinActive = 0.8 } -Save @{ RmsDb = -24 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, PeakHz, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
