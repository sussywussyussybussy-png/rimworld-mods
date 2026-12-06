# Voices the Extra Hand (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File ExtraHand.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\ExtraHand>]
# Identity: it is never loud and never quite there. Domestic sounds in a room that is a little too resonant ('vault'):
# a chair pulled out, a spoon on a bowl, a name said under the breath by an ordinary adult voice (scale 1.06).
# Its signature block is ExtraHandVoice.Name (a whispered name: syllables shaped from breath, no voice at all).
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\ExtraHand'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
using System.Collections.Generic;
public static class ExtraHandVoice
{
    // A whispered name: each syllable a breath shaped by a vowel path, with t/k/s/h onsets like Vox.Utter.
    public static double[] Name(Rng rng, string[] syl, double[] durs, double gap, double scale)
    {
        int k = syl.Length; var start = new double[k]; double total = 0.04;
        for (int j = 0; j < k; j++) { start[j] = total; total += durs[j] + (j < k - 1 ? gap : 0); }
        total += 0.1; int n = Snd.N(total), SR = Snd.SR;
        var env = new double[n]; var stop = new double[n]; var sib = new double[n];
        var vt = new List<double>(); var vc = new List<char>();
        for (int j = 0; j < k; j++)
        {
            string v = syl[j]; char onset = '\0';
            if (v.Length > 1 && "tksh".IndexOf(v[0]) >= 0) { onset = v[0]; v = v.Substring(1); }
            int a = (int)(start[j] * SR), b = Math.Min(n, (int)((start[j] + durs[j]) * SR));
            for (int i = a; i < b; i++) env[i] = Math.Pow(Math.Sin(Math.PI * (i - a) / (double)(b - a)), 0.6) * (j == k - 1 ? 0.8 : 1.0);
            if (onset == 't' || onset == 'k') { int m = (int)(0.012 * SR); for (int i = Math.Max(0, a - m); i < a; i++) stop[i] = 1; }
            if (onset == 's') { int m = (int)(0.1 * SR); for (int i = Math.Max(0, a - m); i < a; i++) sib[i] = Math.Sin(Math.PI * (i - (a - m)) / (double)m); }
            if (onset == 'h') { int m = (int)(0.06 * SR); for (int i = Math.Max(0, a - m); i < a; i++) env[i] = Math.Max(env[i], 0.5 * Math.Sin(Math.PI * (i - (a - m)) / (double)m)); }
            int mm = v.Length;
            for (int q = 0; q < mm; q++) { vt.Add(start[j] + (mm == 1 ? 0 : durs[j] * 0.5 * q / (mm - 1))); vc.Add(v[q]); }
            vt.Add(start[j] + durs[j]); vc.Add(v[mm - 1]);
        }
        var src = Snd.Mul(Snd.HP(Snd.White(rng, total), 450, 0.7), env);
        var y = Snd.Norm(Vox.Shape(src, Vox.TrackAt(total, new string(vc.ToArray()), vt.ToArray(), scale)));
        var st = Snd.BP(Snd.White(rng, total), 2800 * scale, 1.2); var ss = Snd.BP(Snd.White(rng, total), 5600, 1.5);
        for (int i = 0; i < n; i++) y[i] += st[i] * stop[i] * 0.45 + ss[i] * sib[i] * 0.3;
        return Snd.HP(y, 250, 0.7);
    }
    // A spoon on a ceramic bowl: three inharmonic partials and a tick.
    public static double[] Clink(Rng rng, double hz, double ring)
    {
        int n = Snd.N(ring * 6); var y = new double[n]; double[] r = { 1.0, 2.31, 4.18, 6.6 }; double[] g = { 1.0, 0.55, 0.3, 0.12 };
        double[] ph = { rng.U(), rng.U(), rng.U(), rng.U() };
        for (int i = 0; i < n; i++)
        {
            double t = i / (double)Snd.SR, s = 0;
            for (int p = 0; p < 4; p++) s += g[p] * Math.Sin(Snd.TAU * (hz * r[p] * t + ph[p])) * Math.Exp(-t / (ring / (1 + p * 0.8)));
            y[i] = s * Math.Min(1, t / 0.0004);
        }
        return Snd.Add(Snd.Norm(y), Snd.Mul(Bug.Click(rng, hz * 1.7, 0.8), 0.4));
    }
}
"@
$all = New-Object System.Collections.Generic.List[object]
$seed = 54000
$scale = 1.06
$space = 'vault'
Use-OsRate 32000

# Scrape: a chair pulled out from the table (it sits down).
$all.AddRange(@(New-OsVariants -Dir "$Out\Scrape" -Name 'Scrape' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.45, 0.8)
            $m = New-Object Mixer
            $m.Add([Bug]::Stridulate($rng, $sec, $rng.Range(70, 130), $rng.Range(420, 680), 0.95 / $sec), 0, 1.0)
            $m.Add([Bug]::Click($rng, $rng.Range(550, 750), 18), $sec + 0.03, 0.6)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 0.4; MaxSec = 2.0 }))

# Spoon: a spoon on a bowl, two to four times (it eats).
$all.AddRange(@(New-OsVariants -Dir "$Out\Spoon" -Name 'Spoon' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer; $t = 0.0; $hz = $rng.Range(1900, 2600)
            for ($k = 0; $k -lt (1 + $i); $k++) { $m.Add([ExtraHandVoice]::Clink($rng, $rng.Vary($hz, 0.03), $rng.Range(0.07, 0.12)), $t, $rng.Range(0.5, 1.0)); $t += $rng.Range(0.28, 0.55) }
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 0.3; MaxSec = 3; MinOnsets = 1; MinCentroid = 1000 }))

# Whisper: a name nobody can place, said under the breath.
$names = @(@(@('ma', 'ra'), @(0.26, 0.38)), @(@('si', 'mo', '@'), @(0.2, 0.22, 0.3)), @(@('ka', 'ti', 'e'), @(0.18, 0.2, 0.34)))
$all.AddRange(@(New-OsVariants -Dir "$Out\Whisper" -Name 'Whisper' -Count 3 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $nm = $names[$i - 1]
            , [Snd]::Space([ExtraHandVoice]::Name($rng, [string[]]$nm[0], [double[]]$nm[1], 0.05, $scale), $space)
        } -Expect @{ MinSec = 0.5; MaxSec = 2.5; MaxVoicing = 0.6; MinCentroid = 600 }))

# Gasp: someone waking up in the water.
$all.AddRange(@(New-OsVariants -Dir "$Out\Gasp" -Name 'Gasp' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Splash($rng, 0.7), 0, 0.7)
            $m.Add([Vox]::Breath($rng, 0.45, 1.0, $true), 0.12, 1.0)
            $m.Add([Snd]::Mul([Sea]::Gurgle($rng, 0.5, 0.9), 0.5), 0.5, 1.0)
            $m.Add([Vox]::Utter($rng, 190, [double[]](0, -3), [double[]](0.09, 0.12), [string[]]('k@', 'h@'), 0.05, 1.0, 0.7, 0.3, 0.02), 0.8, 0.6)
            , $m.Render()
        } -Expect @{ MinSec = 0.6; MaxSec = 3 }))

# Wounded: a breath drawn in sharply, the chair creaks.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, 0.3, $scale, $true), 0, 1.0)
            $m.Add([Bug]::Stridulate($rng, 0.22, $rng.Range(140, 220), 600, 4.0), 0.12, 0.6)
            , $m.Render()
        } -Expect @{ MinSec = 0.25; MaxSec = 1.2 }))

# Death: the chair gives way; the whisper goes on a moment without anyone.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Crunch($rng, 6, 0.6, 0.25), 0, 1.0)
            $m.Add([Bug]::Click($rng, 520, 25), 0.55, 0.7)
            $w = [Vox]::Whisper($rng, 2.0, $scale, 3)
            $m.Add([Snd]::Mul($w, [Snd]::Curve(2.0, 0, 1, 1, 0)), 0.4, 0.6)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 1.2; MaxSec = 5 }))

# Step: bare feet on wet boards, barely there (race soundMoving, granular).
$all.AddRange(@(New-OsVariants -Dir "$Out\Step" -Name 'Step' -Count 4 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            , [Wet]::Footstep($rng, 0.55, 0.8)
        } -Expect @{ MinSec = 0.1; MaxSec = 1 } -Save @{ RmsDb = -22 }))

$all | Format-Table File, Ok, Sec, PeakDb, RmsDb, Centroid, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
