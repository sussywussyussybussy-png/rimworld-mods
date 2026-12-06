# The Feeder's voice (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File FeederAudio.ps1 [-Out <Sounds\OpenSeas\Feeder>]
# Writes Groan1-3, Roar1-2, Exhale1-2, Breach1-2, Bite1-3, Chew1-2, Impact1-3, Thrash1-2, Bulge1-2, Swing1-3,
# Hammer1-2, Collapse1-2, Crash1-2, Heave1-2, Stone1-3, Death1-2 and
# checks every file with the toolkit's analyser (exit code 1 if any fails). SoundDefs: Defs\Feeder.xml.
#
# Its identity, used in every sound: a throat far bigger than the whale's (formant scale 0.42-0.48), a voice down at
# 28-46 Hz (felt more than heard) carried by grinding harmonics so it still reads on small speakers, the open sea at
# night as its space when it is up and the abyss when it is not, and one signature nobody else uses: the slow grind of
# its armour plates (low, dry, bony crackle) under every big movement.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\Sounds\OpenSeas\Feeder'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'AnomalyToolkit.ps1')

Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @'
using System;
public static class FeederVoice
{
    // The plates grinding: sparse, dull, bony cracks under a low scrape.
    public static double[] Grind(Rng rng, double sec, double density)
    {
        var m = new Mixer();
        double t = rng.Range(0, 0.2);
        while (t < sec - 0.1)
        {
            m.Add(Snd.LP(Wet.Crunch(rng, rng.Int(1, 4), 0.06, 0.45), 1400, 0.7), t, rng.Range(0.3, 0.8));
            t += rng.Exp(1.0 / density);
        }
        var scrape = Snd.Mul(Snd.BP(Snd.Brown(rng, sec), rng.Range(120, 200), 2.0), Snd.Wander(rng, sec, 2.5, 0.2, 1.0));
        m.Add(Snd.Norm(scrape), 0, 0.5);
        return Snd.Norm(m.Render());
    }

    // A deep body under a voice: the sub tone and its grinding octaves (so small speakers still hear the shape).
    public static double[] Body(Rng rng, double sec, double hz)
    {
        var f = Snd.Drift(rng, Snd.Curve(sec, 0, hz * 0.95, 0.4, hz * 1.08, 1, hz * 0.8), 2, 0.02);
        var sub = Snd.SineF(f);
        var harm = Snd.Distort(Snd.HarmF(f, 1, 0.6, 0.45, 0.3, 0.2), 2.2);
        var y = Snd.Add(Snd.Mul(sub, 0.8), Snd.Mul(Snd.LP(harm, 420, 0.7), 0.55));
        return Snd.Mul(Snd.Norm(y), Snd.Swell(sec, Math.Min(0.8, sec * 0.25), Math.Min(1.4, sec * 0.35)));
    }
}
'@

$all = New-Object System.Collections.Generic.List[object]
$seed = 57000
$throat = 0.45

Use-OsRate 22050
# Groan: the far-down call heard while it passes or circles. Under water, slow, enormous.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Groan' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(5.5, 7.5)
            $m = New-Object Mixer
            $m.Add([Vox]::Moan($rng, $sec, $rng.Range(30, 38), $throat), 0, 1.0)
            $m.Add([FeederVoice]::Body($rng, $sec, $rng.Range(28, 34)), 0, 0.8)
            $m.Add([Sea]::Rumble($rng, $sec, $rng.Range(24, 30), 0.6), 0, 0.45)
            $m.Add([FeederVoice]::Grind($rng, $sec, 1.6), 0.4, 0.22)
            , [Snd]::Underwater([Snd]::Norm($m.Render()), 0.7, 0.45)
        } -Expect @{ MinSec = 5; MaxSec = 12; MaxRolloff = 700; MinLow = 0.3 }))

# Roar: when it turns on you. A growl from a throat the size of a barn, through the open air, with the plates.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Roar' -Count 2 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(3.6, 4.6)
            $m = New-Object Mixer
            $m.Add([Vox]::Growl($rng, $sec, $rng.Range(42, 50), $throat), 0, 1.0)
            $m.Add([Vox]::Moan($rng, $sec, $rng.Range(32, 38), $throat * 0.95), 0.1, 0.7)
            $m.Add([FeederVoice]::Body($rng, $sec, $rng.Range(30, 36)), 0, 0.7)
            $m.Add([FeederVoice]::Grind($rng, $sec, 4), 0, 0.3)
            $m.Add([Snd]::Mul([Snd]::HP([Snd]::Pink($rng, $sec), 1800, 0.7), [Snd]::Swell($sec, 0.3, 1.5)), 0, 0.12)   # spray off it
            $y = [Snd]::Distort([Snd]::Norm($m.Render()), 1.6)
            , [Snd]::ReverbFdn($y, 0.3, 2.8, 2600, 0.03, 2.4)
        } -Expect @{ MinSec = 3; MaxSec = 9; MaxRolloff = 1600; MinLow = 0.15 }))

# Exhale: a vast wet breath out through water - the sound of it sinking away.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Exhale' -Count 2 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(2.8, 3.6)
            $m = New-Object Mixer
            $m.Add([Snd]::LP([Vox]::Breath($rng, $sec, 0.42, $false), 1500, 0.7), 0, 1.0)
            $m.Add([Sea]::Gurgle($rng, $sec, 0.9), 0.2, 0.55)
            $m.Add([Sea]::Bubbles($rng, $sec, 30, 90, 600), 0.4, 0.5)
            $m.Add([FeederVoice]::Body($rng, $sec, $rng.Range(30, 38)), 0, 0.5)
            , [Snd]::Space([Snd]::Norm($m.Render()), 'open')
        } -Expect @{ MinSec = 2.5; MaxSec = 7; MaxRolloff = 2500 }))

Use-OsRate 32000
# Breach: the head breaking the surface - a muffled groan bursting out with a mountain of water.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Breach' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $voice = [Snd]::Add([Vox]::Growl($rng, 2.6, $rng.Range(40, 48), $throat), [Snd]::Mul([FeederVoice]::Body($rng, 2.6, 32), 0.7))
            $m = New-Object Mixer
            $m.Add([Sea]::Breach($rng, $voice, 5), 0, 1.0)
            $m.Add([Sea]::Splash($rng, 6), 0.35, 0.8)
            $m.Add([Snd]::Mul([Snd]::LP([Snd]::Pink($rng, 3.2), 900, 0.7), [Snd]::Curve(3.2, 0, 0, 0.12, 1, 1, 0)), 0.4, 0.4)   # water sheeting off the plates
            $m.Add([FeederVoice]::Grind($rng, 2.5, 5), 0.3, 0.25)
            , [Snd]::Space([Snd]::Norm($m.Render()), 'open')
        } -Expect @{ MinSec = 2.5; MaxSec = 8; MinLow = 0.15 }))

# Bite: the jaws closing on a carcass - a crushing, bone-breaking bite.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Bite' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Wet]::Bite($rng, 3.2, 1.0), 0, 1.0)
            $m.Add([Wet]::Crunch($rng, $rng.Int(7, 12), 0.35, 0.65), 0.03, 0.85)
            $m.Add([Sea]::Snap($rng, 5), 0.0, 0.6)
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.6, 70, 32, 0.6)), [Snd]::Perc(0.6, 0.003, 0.18)), 0, 0.9)   # the jaws meeting
            $m.Add([Wet]::Tear($rng, 0.4), 0.18, 0.35)
            , [Snd]::Space([Snd]::Norm($m.Render()), 'open')
        } -Expect @{ MinSec = 0.5; MaxSec = 3; MinOnsets = 0.5 }))

# Chew: slow, enormous chewing, bones going.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Chew' -Count 2 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            $y = [Wet]::Chew($rng, 3.4, 1.3, 3.0, 0.9, 0.6)
            $y = [Snd]::Add([Snd]::Norm($y), [Snd]::Mul([FeederVoice]::Body($rng, [Snd]::Sec($y), 34), 0.35))
            , [Snd]::Space($y, 'open')
        } -Expect @{ MinSec = 2.5; MaxSec = 6; MinOnsets = 0.5 }))

# Impact: something enormous hitting the water, a hull or a wall - thunder in the sea.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Impact' -Count 3 -Seed ($seed + 700) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(1.8, $rng.Range(52, 60), 24, 0.5)), [Snd]::Perc(1.8, 0.002, 0.45)), 0, 0.6)
            $m.Add([Sea]::Snap($rng, 7), 0, 0.8)
            $m.Add([Sea]::Splash($rng, 5), 0.02, 1.0)
            $m.Add([Snd]::LP([Wet]::Crunch($rng, $rng.Int(8, 13), 0.5, 0.6), 3800, 0.7), 0.01, 0.9)                     # timber and stone giving way
            $m.Add([Snd]::Mul([Snd]::BP([Snd]::Pink($rng, 1.2), 380, 0.8), [Snd]::Perc(1.2, 0.002, 0.25)), 0, 0.7)       # the body of the blow
            $m.Add([Sea]::Rumble($rng, 2.5, 28, 0.9), 0.05, 0.25)
            $y = [Snd]::Distort([Snd]::Norm($m.Render()), 1.8)
            , [Snd]::ReverbFdn($y, 0.25, 2.2, 2200, 0.02, 2.2)
        } -Expect @{ MinSec = 1.5; MaxSec = 6; MinLow = 0.2; MinRolloff = 120; MinOnsets = 0.2 }))

# Thrash: the charge - churning water and the head slamming side to side, about three times a second.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Thrash' -Count 2 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $sec = 3.8
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Snd]::LP([Snd]::Brown($rng, $sec), 500, 0.8), [Snd]::Swell($sec, 0.2, 1.0)), 0, 0.45)
            $t = 0.05
            while ($t -lt $sec - 0.6) {
                # each swing of the head: a hard slap of water, the thump of the blow, the splash after it
                $m.Add([Snd]::Mul([Snd]::HP([Snd]::White($rng, 0.18), 700, 0.7), [Snd]::Perc(0.18, 0.0005, 0.035)), $t, 1.0)
                $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.35, 80, 38, 0.7)), [Snd]::Perc(0.35, 0.001, 0.08)), $t, 0.9)
                $m.Add([Sea]::Splash($rng, $rng.Range(2.0, 2.8)), $t + 0.03, $rng.Range(0.35, 0.5))
                $t += $rng.Range(0.32, 0.4)
            }
            $m.Add([Vox]::Growl($rng, $sec, 44, $throat), 0, 0.3)
            , [Snd]::ReverbFdn([Snd]::Norm($m.Render()), 0.12, 1.0, 6000, 0.02, 1.6)
        } -Expect @{ MinSec = 3; MaxSec = 7; MinOnsets = 1 }))

# Bulge: the water over a body swells - deep bubbling from below and a pressure rising.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Bulge' -Count 2 -Seed ($seed + 900) -Recipe {
            param($rng, $i)
            $sec = 4.2
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Sea]::Bubbles($rng, $sec, 18, 60, 380), [Snd]::Curve($sec, 0, 0.2, 0.7, 0.8, 1, 1)), 0, 1.0)
            $m.Add([Snd]::Mul([FeederVoice]::Body($rng, $sec, 30), [Snd]::Curve($sec, 0, 0, 0.8, 0.8, 1, 1)), 0, 0.8)
            $m.Add([Snd]::Mul([Snd]::LP([Snd]::Brown($rng, $sec), 260, 0.7), [Snd]::Curve($sec, 0, 0.1, 1, 1)), 0, 0.6)
            $m.Add([Sea]::Gurgle($rng, $sec, 0.6), 0.6, 0.4)
            , [Snd]::Underwater([Snd]::Norm($m.Render()), 0.45, 0.35)
        } -Expect @{ MinSec = 3; MaxSec = 9; MaxRolloff = 900 }))

# Swing: the hammer swung through the water and connecting - a heavy whoosh into a crunch of bone and timber.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Swing' -Count 3 -Seed ($seed + 1100) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $whoosh = [Snd]::Mul([Snd]::BPSweep([Snd]::Pink($rng, 0.5), [Snd]::Exp(0.5, 180, 900), 1.2), [Snd]::Curve(0.5, 0, 0, 0.75, 1, 1, 0.2))
            $m.Add([Snd]::Norm($whoosh), 0, 0.7)
            $m.Add([Snd]::Mul([Snd]::HP([Snd]::White($rng, 0.2), 900, 0.7), [Snd]::Perc(0.2, 0.0005, 0.04)), 0.42, 0.9)            # the slap of the hammer meeting
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.6, 75, 30, 0.6)), [Snd]::Perc(0.6, 0.001, 0.15)), 0.42, 1.0)          # the blow
            $m.Add([Snd]::LP([Wet]::Crunch($rng, $rng.Int(6, 10), 0.3, 0.6), 3500, 0.7), 0.44, 0.8)                           # what breaks
            $m.Add([Sea]::Splash($rng, 3), 0.46, 0.5)
            , [Snd]::ReverbFdn([Snd]::Distort([Snd]::Norm($m.Render()), 1.5), 0.18, 1.3, 4000, 0.02, 1.8)
        } -Expect @{ MinSec = 0.8; MaxSec = 4; MinOnsets = 0.3 }))

# Hammer: its hammer driven into the seabed under the bank - a deep, dull, earth-shaking blow through water.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Hammer' -Count 2 -Seed ($seed + 1200) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(1.6, 62, 26, 0.5)), [Snd]::Perc(1.6, 0.002, 0.4)), 0, 1.0)
            $m.Add([Snd]::Mul([Snd]::BP([Snd]::Brown($rng, 1.4), 220, 0.9), [Snd]::Perc(1.4, 0.003, 0.3)), 0, 0.8)
            $m.Add([Snd]::LP([Wet]::Crunch($rng, $rng.Int(4, 8), 0.5, 0.4), 1800, 0.7), 0.02, 0.6)                             # stone cracking
            $m.Add([Sea]::Bubbles($rng, 1.6, 30, 80, 400), 0.15, 0.4)
            , [Snd]::Underwater([Snd]::Distort([Snd]::Norm($m.Render()), 1.6), 0.35, 0.35)
        } -Expect @{ MinSec = 1; MaxSec = 6; MinLow = 0.3; MinRolloff = 80 }))

# Collapse: the shore giving way - a long grinding rumble, cracks running, earth and stone pouring into the sea.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Collapse' -Count 2 -Seed ($seed + 1300) -Recipe {
            param($rng, $i)
            $sec = 4.2
            $m = New-Object Mixer
            $m.Add([Sea]::Rumble($rng, $sec, 30, 0.8), 0, 0.8)
            $t = 0.0
            while ($t -lt 2.6) { $m.Add([Snd]::LP([Wet]::Crunch($rng, $rng.Int(3, 7), 0.25, 0.5), 3000, 0.7), $t, $rng.Range(0.4, 0.9)); $t += $rng.Range(0.12, 0.3) }
            $m.Add([Snd]::Mul([Snd]::LP([Snd]::Pink($rng, $sec), 1200, 0.7), [Snd]::Curve($sec, 0, 0, 0.25, 1, 0.7, 0.8, 1, 0)), 0, 0.9)   # earth sliding
            $m.Add([Sea]::Splash($rng, 6), 1.0, 1.0)
            $m.Add([Sea]::Splash($rng, 4), 1.8, 0.7)
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(2.0, 55, 24, 0.5)), [Snd]::Perc(2.0, 0.01, 0.6)), 0.9, 0.9)
            , [Snd]::ReverbFdn([Snd]::Distort([Snd]::Norm($m.Render()), 1.4), 0.25, 2.5, 2500, 0.03, 2.4)
        } -Expect @{ MinSec = 3; MaxSec = 9; MinLow = 0.15; MinOnsets = 0.3 }))

# Crash: a fin crashing down on the water - a vast wet slap and the sea thrown up around it.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Crash' -Count 2 -Seed ($seed + 1400) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Snd]::HP([Snd]::White($rng, 0.35), 500, 0.7), [Snd]::Perc(0.35, 0.0006, 0.07)), 0, 1.0)
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(1.0, 70, 28, 0.6)), [Snd]::Perc(1.0, 0.001, 0.25)), 0, 1.0)
            $m.Add([Sea]::Splash($rng, 7), 0.01, 0.9)
            $m.Add([Snd]::Mul([Snd]::HP([Snd]::Pink($rng, 2.0), 2200, 0.7), [Snd]::Curve(2.0, 0, 0, 0.1, 1, 1, 0)), 0.15, 0.25)  # the spray coming down
            , [Snd]::ReverbFdn([Snd]::Distort([Snd]::Norm($m.Render()), 1.5), 0.2, 1.8, 4000, 0.02, 2.0)
        } -Expect @{ MinSec = 1.2; MaxSec = 6; MinOnsets = 0.2 }))

# Heave: the seabed torn up in its jaws - grinding stone, a strained growl, bubbling.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Heave' -Count 2 -Seed ($seed + 1500) -Recipe {
            param($rng, $i)
            $sec = 2.8
            $m = New-Object Mixer
            $m.Add([FeederVoice]::Grind($rng, $sec, 9), 0, 1.0)
            $m.Add([Vox]::Growl($rng, $sec, 44, $throat), 0, 0.6)
            $m.Add([Sea]::Bubbles($rng, $sec, 40, 90, 700), 0.2, 0.5)
            $m.Add([Snd]::Mul([Snd]::BP([Snd]::Brown($rng, $sec), 160, 1.4), [Snd]::Swell($sec, 0.4, 0.6)), 0, 0.6)
            , [Snd]::Space([Snd]::Norm($m.Render()), 'open')
        } -Expect @{ MinSec = 2; MaxSec = 6; MinOnsets = 0.5 }))

# Stone: a boulder landing - a hard crack and thud, grit after it.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Stone' -Count 3 -Seed ($seed + 1600) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Snd]::Mul([Snd]::SineF([Snd]::Glide(0.4, 110, 45, 0.6)), [Snd]::Perc(0.4, 0.0008, 0.09)), 0, 1.0)
            $m.Add([Wet]::Crunch($rng, $rng.Int(3, 6), 0.08, 0.9), 0, 0.9)
            $m.Add([Snd]::Mul([Snd]::BP([Snd]::Pink($rng, 0.7), 1600, 0.8), [Snd]::Perc(0.7, 0.002, 0.15)), 0.01, 0.4)          # grit
            , [Snd]::ReverbFdn([Snd]::Norm($m.Render()), 0.15, 0.9, 5000, 0.01, 1.2)
        } -Expect @{ MinSec = 0.4; MaxSec = 3; MinOnsets = 0.4 }))

Use-OsRate 22050
# Death: the last groan, sagging, then the bubbles of it going down.
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Death' -Count 2 -Seed ($seed + 1000) -Recipe {
            param($rng, $i)
            $sec = 6.5
            $voice = [Snd]::Add([Vox]::Moan($rng, $sec, $rng.Range(34, 40), $throat), [Snd]::Mul([Vox]::Growl($rng, $sec, 46, $throat), 0.5))
            $voice = [Snd]::Add([Snd]::Norm($voice), [Snd]::Mul([FeederVoice]::Body($rng, $sec, 32), 0.7))
            $down = [Snd]::ResampleF($voice, [Snd]::Curve($sec, 0, 1.0, 0.45, 0.98, 1, 0.6))
            $m = New-Object Mixer
            $m.Add([Snd]::Norm($down), 0, 1.0)
            $m.Add([Sea]::Bubbles($rng, 4, 26, 70, 500), [Snd]::Sec($down) - 1.6, 0.6)
            $m.Add([Sea]::Gurgle($rng, 3.5, 0.8), [Snd]::Sec($down) - 1.2, 0.45)
            $m.Add([FeederVoice]::Grind($rng, 3, 2.5), 0.5, 0.25)
            , [Snd]::ReverbFdn([Snd]::Norm($m.Render()), 0.32, 3.2, 1800, 0.03, 2.6)
        } -Expect @{ MinSec = 6; MaxSec = 16; MaxRolloff = 1200 }))

$all | Format-Table File, Ok, Sec, Rate, PeakDb, RmsDb, Rolloff, Low, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
