# Voices the Shipmates (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Shipmates.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Shipmates>]
# Identity: there is no throat in the coat. Everything it "says" is wet rope under load: a train of creaks whose rate
# is the pitch, pushed through a mouth shape (m-o-u), so the shanty it hums is made of rope. f0 98, mouth 0.78,
# heard in a hull ('hull'). Its signature block is RopeVoice.Creak (below).
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Shipmates'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class RopeVoice
{
    // A creak: friction pulses whose rate glides from rate0 to rate1 (Hz), ringing in a body of wood/rope (resHz).
    public static double[] Creak(Rng rng, double sec, double rate0, double rate1, double resHz, double jitter)
    {
        int n = Snd.N(sec), SR = Snd.SR; var src = new double[n]; double ph = 0;
        for (int i = 0; i < n; i++)
        {
            double u = i / (double)n; double r = rate0 * Math.Pow(rate1 / rate0, u);
            ph += r * (1 + jitter * rng.Bi()) / SR;
            if (ph >= 1) { ph -= 1; src[i] = rng.Range(0.5, 1.0); }
        }
        var y = Snd.Bank(src, new[] { resHz, resHz * 1.53, resHz * 2.37, resHz * 3.9 }, new[] { 14.0, 11, 9, 7 }, new[] { 1.0, 0.55, 0.3, 0.15 });
        return Snd.Norm(Snd.Mul(y, Snd.Swell(sec, Math.Min(0.06, sec * 0.2), Math.Min(0.15, sec * 0.3))));
    }
    // A hum made of rope: the creak's pulse rate follows the melody and a mouth shape is laid over it.
    public static double[] Hum(Rng rng, double f0, double[] semis, double[] durs, double scale)
    {
        var m = new Mixer(); double t = 0.02;
        for (int k = 0; k < semis.Length; k++)
        {
            double f = f0 * Math.Pow(2, semis[k] / 12.0), d = durs[k];
            var cr = Creak(rng, d, f * 1.01, f * 0.965, 380, 0.05);
            var shaped = Vox.Shape(cr, Vox.Track(d, k == semis.Length - 1 ? "mou" : "mo", scale));
            shaped = Snd.Mul(Snd.Norm(shaped), Snd.Swell(d, 0.07, Math.Min(0.25, d * 0.4)));
            m.Add(shaped, t, k == semis.Length - 1 ? 0.9 : 1.0);
            t += d + 0.04;
        }
        return Snd.Norm(m.Render());
    }
    // A lash: a quick tightening creak, then the crack of wet rope striking.
    public static double[] Lash(Rng rng)
    {
        var m = new Mixer();
        m.Add(Creak(rng, 0.16, 40, 140, 650, 0.1), 0, 0.5);
        int n = Snd.N(0.09); var crack = new double[n];
        for (int i = 0; i < n; i++) { double t = i / (double)Snd.SR; crack[i] = rng.Bi() * Math.Exp(-t / 0.012); }
        m.Add(Snd.LP(Snd.HP(crack, 1800, 0.8), 6500, 0.7), 0.17, 1.0);
        m.Add(Snd.Mul(Snd.LP(Snd.White(rng, 0.2), 900, 0.7), Snd.Perc(0.2, 0.002, 0.04)), 0.17, 0.5);
        m.Add(Wet.Squelch(rng, 0.14, 900, 400, 4), 0.19, 0.4);
        return Snd.Norm(m.Render());
    }
}
"@
$all = New-Object System.Collections.Generic.List[object]
$seed = 53000
$f0 = 98
$mouth = 0.78
$space = 'hull'
Use-OsRate 32000

# Call: three notes of a shanty, hummed by something with no throat (race soundCall; also when it reaches the water).
$tunes = @(@(@(0, -5, -2), @(0.5, 0.38, 0.95)), @(@(0, 3, -2), @(0.45, 0.45, 1.0)), @(@(7, 5, 0), @(0.42, 0.42, 1.1)))
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $t = $tunes[$i - 1]
            $hum = [RopeVoice]::Hum($rng, $f0, [double[]]$t[0], [double[]]$t[1], $mouth)
            $m = New-Object Mixer; $m.Add($hum, 0, 1.0)
            for ($k = 0; $k -lt 3; $k++) { $m.Add([Wet]::Pop($rng, $rng.LogRange(1100, 2600), $rng.Range(0.02, 0.04)), $rng.Range(0.1, 2.0), $rng.Range(0.08, 0.15)) }
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 1.5; MaxSec = 4.5; MinPitch = 60; MaxPitch = 320; MinVoicing = 0.3 }))

# Creak: one step of a body made of wet rope (race soundMoving, granular).
$all.AddRange(@(New-OsVariants -Dir "$Out\Creak" -Name 'Creak' -Count 4 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.35, 0.65)
            $m = New-Object Mixer
            $m.Add([RopeVoice]::Creak($rng, $sec, $rng.Range(25, 45), $rng.Range(55, 95), $rng.Range(480, 800), 0.15), 0, 1.0)
            $m.Add([Wet]::Pop($rng, $rng.LogRange(1200, 2800), 0.03), $sec * $rng.Range(0.5, 0.9), 0.25)
            , $m.Render()
        } -Expect @{ MinSec = 0.25; MaxSec = 1.2 } -Save @{ RmsDb = -22 }))

# Drips: what it leaves behind it, always (the comp's ambient sustainer): water running off rope, a creak now and then.
$all.AddRange(@(New-OsVariants -Dir "$Out\Drips" -Name 'DripsLoop' -Count 1 -Seed ($seed + 300) -Loop -Recipe {
            param($rng, $i)
            $len = 6.0; $m = New-Object Mixer; $t = 0.0
            while ($t -lt $len) { $m.Add([Wet]::Pop($rng, $rng.LogRange(900, 2600), $rng.Range(0.02, 0.05)), $t, $rng.Range(0.3, 1.0)); $t += $rng.Exp(0.28) + 0.04 }
            $m.Add([RopeVoice]::Creak($rng, 0.8, 22, 40, 520, 0.2), 2.3, 0.35)
            $m.Add([RopeVoice]::Creak($rng, 0.6, 30, 24, 610, 0.2), 4.9, 0.25)
            $bed = [Snd]::Mul([Snd]::LP([Snd]::Pink($rng, $len + 2), 500, 0.7), 0.3)
            , [Snd]::Add([Snd]::WrapTail($m.Render(), $len), [Snd]::LoopOf($bed, 0.5, $len, 1.0))
        } -Expect @{ MinSec = 5.9; MaxSec = 6.1 } -Save @{ RmsDb = -26 }))

# TakenBelow: the stack goes into the water and something down there swallows.
$all.AddRange(@(New-OsVariants -Dir "$Out\TakenBelow" -Name 'TakenBelow' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Splash($rng, $rng.Range(1.1, 1.5)), 0, 1.0)
            $m.Add([Snd]::Underwater([Wet]::Gulp($rng, 1.3), 0.6, 0.4), 0.35, 0.8)
            $m.Add([Snd]::Mul([Sea]::Bubbles($rng, 1.2, 14, 300, 1200), 0.4), 0.4, 1.0)
            , $m.Render()
        } -Expect @{ MinSec = 0.6; MaxSec = 4.2 }))

# Lash: the rope arm strikes (soundAttack).
$all.AddRange(@(New-OsVariants -Dir "$Out\Lash" -Name 'Lash' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            , [RopeVoice]::Lash($rng)
        } -Expect @{ MinSec = 0.2; MaxSec = 1.2; MinOnsets = 1 }))

# Wounded: fibres part under strain.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([RopeVoice]::Creak($rng, 0.3, 50, 160, 700, 0.1), 0, 0.8)
            $m.Add([Wet]::Crunch($rng, 4, 0.3, 0.35), 0.22, 1.0)
            $m.Add([Wet]::Squelch($rng, 0.12, 1200, 500, 4), 0.3, 0.4)
            , $m.Render()
        } -Expect @{ MinSec = 0.3; MaxSec = 1.5 }))

# Death: the rope goes slack, the last note of the shanty sags, and the coat falls in on nothing.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([RopeVoice]::Creak($rng, 1.8, 90, 14, 420, 0.12), 0, 1.0)
            $note = [RopeVoice]::Hum($rng, $f0 * 0.89, [double[]](0), [double[]](1.4), $mouth)
            $m.Add([Snd]::ResampleF($note, [Snd]::Curve([Snd]::Sec($note), 0, 1.0, 0.5, 1.0, 1, 0.6)), 0.6, 0.7)
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.25, 85, 40, 1)), [Snd]::Perc(0.25, 0.003, 0.08)), 2.2, 0.8)
            $m.Add([Wet]::Squelch($rng, 0.3, 500, 200, 3), 2.2, 0.6)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 2; MaxSec = 6 }))

$all | Format-Table File, Ok, Sec, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
