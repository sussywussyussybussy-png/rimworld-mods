# Voices UNDERFOOT (the pale thing under the docks). Run once; not part of the mod DLL:
#   powershell -NoProfile -ExecutionPolicy Bypass -File Underfoot.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Underfoot>]
# Identity: f0 92 (a low wet throat), formant scale 0.82 (a mouth a little too long), heard in 'hull' (under boards)
# or 'shallows'; signature block: the wet double knock of long knuckles on the underside of a dock.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Underfoot'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 47100
$f0 = 92
$throat = 0.82

Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class UnderfootVoice
{
    // One knuckle on wet wood: a wooden tock, a soft thud of the board, and a drip shaken loose.
    public static double[] Knuckle(Rng rng, double gain)
    {
        var tock = Bug.Click(rng, rng.Range(560, 760), rng.Range(28, 42));
        var thud = Snd.Mul(Snd.LP(Snd.Brown(rng, 0.16), 260, 0.9), Snd.Perc(0.16, 0.002, 0.035));
        var y = Snd.Layer(Snd.Norm(tock), Snd.Norm(thud), 0, 0.7);
        y = Snd.Layer(y, Wet.Pop(rng, rng.Range(700, 1300), 0.06), rng.Range(0.03, 0.08), 0.25);
        return Snd.Mul(y, gain);
    }
    // The knock: two knuckles close together, sometimes a third that comes too late.
    public static double[] Knock(Rng rng, bool third)
    {
        var m = new Mixer();
        double gap = rng.Range(0.16, 0.22);
        m.Add(Knuckle(rng, 1.0), 0.02, 1.0);
        m.Add(Knuckle(rng, 0.9), 0.02 + gap, 1.0);
        if (third) m.Add(Knuckle(rng, 0.55), 0.02 + gap + rng.Range(0.75, 0.95), 1.0);
        var drips = Snd.LP(Sea.Bubbles(rng, 0.5, 6, 500, 1400), 1800, 0.7);
        m.Add(drips, 0.12, 0.12);
        return Snd.Space(m.Render(), "hull");
    }
}
"@

Use-OsRate 32000

# The knock (each time it stops under its mark): wet double knocks under the boards. Three variants, one with a
# late third knock.
$all.AddRange(@(New-OsVariants -Dir "$Out\Knock" -Name 'Knock' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            , [UnderfootVoice]::Knock($rng, $i -eq 3)
        } -Expect @{ MinSec = 0.3; MaxSec = 2.6; MinOnsets = 0.6 }))

# soundCall: idle presence - long fingers tapping slowly at the waterline, a drip, a faint wet breath.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 2 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $t = 0.02
            for ($k = 0; $k -lt 4; $k++) { $m.Add([Bug]::Click($rng, $rng.Range(1400, 2100), 9), $t, $rng.Range(0.35, 0.6)); $t += $rng.Range(0.18, 0.42) }
            $m.Add([Snd]::Mul([Vox]::Breath($rng, 0.9, $throat, $false), 0.4), 0.3, 1.0)
            $m.Add([Wet]::Pop($rng, 900, 0.07), $t + 0.1, 0.35)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 0.8; MaxSec = 3.5 }))

# The chuckle when it marks someone: low, wet, the laugh of something with water in its throat.
$all.AddRange(@(New-OsVariants -Dir "$Out\Chuckle" -Name 'Chuckle' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $c = [Vox]::Chuckle($rng, $rng.Vary($f0, 0.05), $throat, 4 + $i, $rng.Range(4.2, 5.2), 0.45)
            $c = [Snd]::RingMod($c, $rng.Range(38, 52), 0.35)                   # the gargle
            $g = [Snd]::Mul([Sea]::Gurgle($rng, [Snd]::Sec($c) + 0.3, 0.6), 0.25)
            , [Snd]::Space([Snd]::Add($c, $g), 'shallows')
        } -Expect @{ MinSec = 0.8; MaxSec = 3.8; MaxRolloff = 2600 }))

# The lunge: a breath sucked in under the boards, the water bursting, the bite.
$all.AddRange(@(New-OsVariants -Dir "$Out\Lunge" -Name 'Lunge' -Count 3 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Underwater([Vox]::Breath($rng, 0.3, $throat, $true), 0.5, 0.3), 0, 0.25)
            $m.Add([Sea]::Splash($rng, $rng.Range(1.3, 1.8)), 0.30, 1.0)
            $m.Add([Wet]::Bite($rng, 1.2, 0.5), 0.34, 0.9)
            $m.Add([Vox]::Growl($rng, 0.45, $f0 * 0.6, $throat), 0.36, 0.4)
            , [Snd]::ReverbFdn($m.Render(), 0.18, 0.7, 3500, 0.01, 0.4)
        } -Expect @{ MinSec = 0.5; MaxSec = 2.5; MinOnsets = 0.3 }))   # one burst (the splash) in ~2.3 s: at least one attack

# soundWounded: a short gurgled shriek.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $s = [Vox]::Scream($rng, $rng.Range(0.4, 0.6), $f0 * 1.8, $f0 * $rng.Range(3.4, 4.2), $throat)
            $s = [Snd]::RingMod($s, $rng.Range(40, 60), 0.4)
            , [Snd]::ReverbFdn([Snd]::Layer($s, [Snd]::Mul([Sea]::Gurgle($rng, 0.6, 0.8), 0.3), 0.2, 1.0), 0.2, 0.7, 3500, 0.01, 0.4)
        } -Expect @{ MinSec = 0.3; MaxSec = 2.0; MinRolloff = 400 }))

# soundDeath: the shriek runs down into water filling a throat.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $s = [Vox]::Scream($rng, 1.1, $f0 * 2.2, $f0 * 3.2, $throat)
            $s = [Snd]::ResampleF($s, [Snd]::Curve([Snd]::Sec($s), 0, 1.0, 0.45, 1.0, 1, 0.5))
            $s = [Snd]::RingMod($s, 46, 0.3)
            $m = New-Object Mixer
            $m.Add($s, 0, 1.0)
            $m.Add([Sea]::Gurgle($rng, 1.8, 1.0), [Snd]::Sec($s) - 0.4, 0.55)
            $m.Add([Sea]::Bubbles($rng, 1.4, 14, 300, 1200), [Snd]::Sec($s) + 0.2, 0.3)
            , [Snd]::Space($m.Render(), 'shallows')
        } -Expect @{ MinSec = 1.5; MaxSec = 5 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
