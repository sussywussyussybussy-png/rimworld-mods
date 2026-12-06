# Voices the Crew (three pressure suits). Run once; not part of the mod DLL:
#   powershell -NoProfile -ExecutionPolicy Bypass -File Crew.ps1 [-Out <Aquatic\Sounds\OpenSeas\Tides\Crew>]
# Identity: the Speaker's voice f0 118 Hz, throat 0.92, always heard THROUGH a radio (band 350..2800 Hz, saturated,
# crackling, a squelch chirp before and a noise tail after). The suits: hull resonance (240/520 Hz), regulator
# hiss, rubber-and-brass creaks. The Feeder: the same helmet with something wet chewing inside it.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Sounds\OpenSeas\Tides\Crew'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 47100
$f0 = 118; $throat = 0.92

Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class CrewRadio
{
    // A voice as heard through a cheap waterlogged handset: band-limited, clipped, crackling, a little crushed.
    public static double[] Through(Rng rng, double[] x, double crackle)
    {
        double sec = Snd.Sec(x);
        var y = Snd.LP(Snd.HP(x, 350, 0.8), 2800, 0.9);
        y = Snd.PeakEq(y, 1250, 1.4, 6);
        y = Snd.Distort(Snd.Norm(y), 2.6);
        y = Snd.Crush(y, 9, 2);
        var hiss = Snd.Mul(Snd.BP(Snd.White(rng, sec), 2200, 0.5), 0.05);
        var cr = Snd.Mul(Sea.Crackle(rng, sec, 25), 0.18 * crackle);
        var gate = Snd.Wander(rng, sec, 7, 0.75, 1.0);          // the signal fading in and out
        return Snd.Mix(Snd.Mul(Snd.Norm(y), gate), hiss, cr);
    }
    // The key-up chirp and the squelch tail of a radio.
    public static double[] Chirp(Rng rng)
    {
        double sec = 0.09;
        var tone = Snd.Mul(Snd.SineF(Snd.Line(sec, 1180, 1320)), Snd.Adsr(sec, 0.004, 0.02, 0.8, 0.02));
        var click = Snd.Mul(Snd.HP(Snd.White(rng, sec), 1500, 0.7), Snd.Perc(sec, 0.001, 0.012));
        return Snd.Mix(Snd.Mul(tone, 0.6), Snd.Mul(click, 0.5));
    }
    public static double[] Tail(Rng rng, double sec)
    {
        var n = Snd.BP(Snd.White(rng, sec), 1900, 0.4);
        return Snd.Mul(n, Snd.Curve(sec, 0, 0.0, 0.05, 1.0, 0.7, 0.6, 1, 0.0));
    }
}
"@

$syllables = 'ta', 'ko', 'sa', 'ha', 'e', 'o', 'u', 'ki', 'ma', 'to', 'sou', 'hi', 'me', 'tou', 'a', 'kw@'
function Get-RadioLine($rng, [int]$count) {
    $semis = New-Object 'System.Collections.Generic.List[double]'; $durs = New-Object 'System.Collections.Generic.List[double]'; $syl = New-Object 'System.Collections.Generic.List[string]'
    for ($k = 0; $k -lt $count; $k++) {
        $semis.Add($rng.Range(-2.0, 3.0)); $durs.Add($rng.Range(0.11, 0.26)); $syl.Add($syllables[$rng.Int(0, $syllables.Count)])
    }
    $durs[$count - 1] = $durs[$count - 1] * 1.6           # the last word held, flat: an order
    $semis[$count - 1] = -2.5
    [Vox]::Utter($rng, $rng.Vary($f0, 0.05), $semis.ToArray(), $durs.ToArray(), $syl.ToArray(), $rng.Range(0.03, 0.07), $throat, 0.3, 0.12, 0.04)
}

Use-OsRate 32000
# The radio: orders and names (Speaker). Four variants: short call, long order, a name repeated, a count.
$all.AddRange(@(New-OsVariants -Dir "$Out\Radio" -Name 'Radio' -Count 4 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([CrewRadio]::Chirp($rng), 0, 0.5)
            $t = 0.12
            $phrases = @(1, 2, 2, 3)[$i - 1]
            for ($p = 0; $p -lt $phrases; $p++) {
                $line = Get-RadioLine $rng ($rng.Int(3, 7))
                $m.Add([CrewRadio]::Through($rng, $line, 1.0), $t, 1.0)
                $t += [Snd]::Sec($line) + $rng.Range(0.15, 0.35)
            }
            $m.Add([CrewRadio]::Tail($rng, 0.35), $t, 0.35)
            , [Snd]::Space($m.Render(), 'hull')
        } -Expect @{ MinSec = 0.8; MaxSec = 7; MaxRolloff = 4500; MinRolloff = 500 }))

# Static: an open channel nobody speaks on (frozen suits, the settled Speaker).
$all.AddRange(@(New-OsVariants -Dir "$Out\Static" -Name 'Static' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(1.2, 2.2)
            $m = New-Object Mixer
            $m.Add([CrewRadio]::Chirp($rng), 0, 0.4)
            $m.Add([Snd]::Mul([CrewRadio]::Tail($rng, $sec), [Snd]::Wander($rng, $sec, 3, 0.5, 1.0)), 0.06, 0.8)
            $m.Add([Snd]::Mul([Sea]::Crackle($rng, $sec, 40), 0.35), 0.06, 1.0)
            if ($i -eq 2) { $m.Add([CrewRadio]::Through($rng, (Get-RadioLine $rng 2), 0.6), $sec * 0.4, 0.35) }   # a half-word under the hiss
            , [Snd]::Fade($m.Render(), 0.01, 0.25)
        } -Expect @{ MinSec = 0.8; MaxSec = 3; MinRolloff = 800 }))

# Helmet breathing: the suits' ambient loop (regulator hiss in, bubbles out, through the helmet).
$all.AddRange(@(New-OsVariants -Dir "$Out\Breath" -Name 'BreathLoop' -Count 1 -Seed ($seed + 300) -Loop -Recipe {
            param($rng, $i)
            $len = 6.0; $m = New-Object Mixer; $t = 0.2
            while ($t -lt $len) {
                $in = [Vox]::Breath($rng, 1.1, 0.85, $true)
                $reg = [Snd]::Mul([Snd]::BP([Snd]::White($rng, 1.1), 3400, 1.2), [Snd]::Curve(1.1, 0, 0, 0.3, 1, 0.9, 0.6, 1, 0))
                $m.Add($in, $t, 0.7); $m.Add($reg, $t, 0.18)
                $m.Add([Vox]::Breath($rng, 1.2, 0.85, $false), $t + 1.3, 0.7)
                $m.Add([Sea]::Bubbles($rng, 1.0, 14, 300, 900), $t + 1.5, 0.35)
                $t += $rng.Range(2.9, 3.1)
            }
            $bed = [Snd]::Mul([Snd]::LP([Snd]::Pink($rng, $len + 2), 700, 0.7), 0.06)
            , [Snd]::Add([Snd]::WrapTail([Snd]::Space($m.Render(), 'hull'), $len), [Snd]::LoopOf($bed, 0.5, $len, 1.0))
        } -Expect @{ MinSec = 5.9; MaxSec = 6.3; MinActive = 0.6 } -Save @{ RmsDb = -24 }))

# Suit creaks (granular movement sound): rubber, brass, a strap pulled tight.
$all.AddRange(@(New-OsVariants -Dir "$Out\Creak" -Name 'Creak' -Count 4 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.3, 0.55)
            $train = [Bug]::ClickTrain($rng, $sec, $rng.Range(35, 60), $rng.Range(70, 120), $rng.Range(380, 650), 0.35)
            $squeak = [Snd]::Mul([Snd]::BP([Snd]::SawF([Snd]::Glide($sec, $rng.Range(260, 340), $rng.Range(200, 250), 0.7)), 900, 2.0), [Snd]::Swell($sec, 0.05, 0.12))
            $m = New-Object Mixer
            $m.Add([Snd]::Norm($train), 0, 0.8); $m.Add([Snd]::Norm($squeak), 0.02, 0.35)
            $m.Add([Snd]::Mul([Wet]::Footstep($rng, 1.1, 0.8), 0.6), $sec * 0.6, 0.5)
            , [Snd]::Space($m.Render(), 'hull')
        } -Expect @{ MinSec = 0.15; MaxSec = 1.6 } -Save @{ RmsDb = -20 }))

# The Lookout: the lamp shutter clacks twice and a thin rising ping (it has seen someone).
Use-OsRate 44100
$all.AddRange(@(New-OsVariants -Dir "$Out\Spot" -Name 'Spot' -Count 2 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Bug]::Click($rng, 1700, 18), 0, 0.9)
            $m.Add([Bug]::Click($rng, 1500, 22), 0.11, 0.8)
            $ping = [Snd]::Mul([Snd]::SineF([Snd]::Glide(0.6, $rng.Range(820, 900), $rng.Range(1350, 1500), 0.6)), [Snd]::Adsr(0.6, 0.02, 0.2, 0.5, 0.3))
            $m.Add([Snd]::Echo($ping, 0.13, 0.35, 0.4, 3000), 0.2, 0.35)
            , [Snd]::Space($m.Render(), 'open')
        } -Expect @{ MinSec = 0.4; MaxSec = 2.5; MinOnsets = 1 }))

Use-OsRate 32000
# The Feeder takes hold / bites: an intake of breath, the helmet clanks, a wet bite, a growl inside the glass.
$all.AddRange(@(New-OsVariants -Dir "$Out\Grab" -Name 'Grab' -Count 3 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, 0.25, 0.8, $true), 0, 0.45)
            $m.Add([Bell]::Strike($rng, $rng.Range(420, 520), 0.5, 0.6), 0.16, 0.6)
            $m.Add([Wet]::Bite($rng, 1.7, 0.7), 0.2, 1.0)
            $m.Add([Snd]::LP([Vox]::Growl($rng, 0.7, 52, 0.75), 1400, 0.8), 0.22, 0.55)
            , [Snd]::Space($m.Render(), 'hull')
        } -Expect @{ MinSec = 0.4; MaxSec = 2.2; MinOnsets = 0.5 }))   # one bite in ~1.3 s: under one attack a second is the intent

# The Feeder feeding: chewing inside a helmet (a sustainer while it holds someone at the Speaker).
$all.AddRange(@(New-OsVariants -Dir "$Out\Chew" -Name 'ChewLoop' -Count 1 -Seed ($seed + 700) -Loop -Recipe {
            param($rng, $i)
            $c = [Wet]::ChewLoop($rng, 5.0, 2.0, 1.6, 0.6, 0.35)
            $c = [Snd]::LP([Snd]::PeakEq($c, 240, 2.0, 5), 2600, 0.8)
            , $c
        } -Expect @{ MinSec = 4.9; MaxSec = 5.1; MinOnsets = 1 } -Save @{ RmsDb = -19 }))

# Wounded: a grunt behind glass and the hiss of a pierced suit.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(0.45, 0.7)
            $grunt = [Snd]::LP([Vox]::Scream($rng, $sec, $f0 * 1.1, $f0 * $rng.Range(1.6, 2.0), $throat), 1300, 0.8)
            $hiss = [Snd]::Mul([Snd]::HP([Snd]::White($rng, 0.9), 2500, 0.7), [Snd]::Perc(0.9, 0.005, 0.3))
            $m = New-Object Mixer
            $m.Add([Snd]::Norm($grunt), 0, 1.0); $m.Add($hiss, 0.05, 0.3)
            , [Snd]::Space($m.Render(), 'hull')
        } -Expect @{ MinSec = 0.3; MaxSec = 2.2 }))

# Death: the suit vents (a long hiss, falling), the radio feeds back and dies, bubbles.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 900) -Recipe {
            param($rng, $i)
            $sec = 2.6
            $vent = [Snd]::Mul([Snd]::LPSweep([Snd]::White($rng, $sec), [Snd]::Curve($sec, 0, 7000, 1, 900), 0.8), [Snd]::Curve($sec, 0, 0, 0.04, 1, 0.6, 0.5, 1, 0))
            $fb = [Snd]::Mul([Snd]::Tremolo([Snd]::SineF([Snd]::Glide(1.8, $rng.Range(2100, 2400), $rng.Range(1300, 1500), 1.2)), 9, 0.5), [Snd]::Curve(1.8, 0, 0, 0.1, 1, 1, 0))
            $m = New-Object Mixer
            $m.Add([Snd]::LP([Vox]::Scream($rng, 0.6, $f0 * 1.3, $f0 * 2.2, $throat), 1300, 0.8), 0, 0.8)
            $m.Add($vent, 0.15, 0.6)
            $m.Add([CrewRadio]::Through($rng, $fb, 0.6), 0.4, 0.35)
            $m.Add([Sea]::Bubbles($rng, 1.5, 18, 200, 700), 1.6, 0.4)
            , [Snd]::Space($m.Render(), 'hull')
        } -Expect @{ MinSec = 1.8; MaxSec = 5 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
