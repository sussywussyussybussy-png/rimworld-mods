# The scarred Feeder's voice (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File FeederAudio2.ps1 [-Out <Sounds\OpenSeas\Feeder>]
# Writes Weep1-3 (it wails over its meal: long, broken, falling, sobbing) and RoarWeep1-2 (a roar that cracks into
# that wail). SoundDefs: Defs\Feeder.xml (OS_Feeder_Weep, OS_Feeder_RoarWeep).
#
# Same throat as FeederAudio.ps1 (formant scale ~0.45) but an octave and more above its groan, so it reads as a voice
# and not as weather; the pitch climbs, breaks and falls in steps (the sobs), with a thin keening overtone on top.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\Sounds\OpenSeas\Feeder'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'AnomalyToolkit.ps1')

$all = New-Object System.Collections.Generic.List[object]
$seed = 58000
$throat = 0.47

function New-Weep($rng, [double]$sec, [double]$f0) {
    $voice = [Vox]::Moan($rng, $sec, $f0, $throat)
    $keen = [Snd]::LP([Vox]::Scream($rng, $sec, $f0 * 3.1, $f0 * 2.2, 0.6), 1900, 0.8)
    $low = [Vox]::Moan($rng, $sec, $f0 * 0.5, $throat * 0.95)
    $x = [Snd]::Add([Snd]::Add([Snd]::Norm($voice), [Snd]::Mul([Snd]::Norm($keen), 0.22)), [Snd]::Mul([Snd]::Norm($low), 0.55))
    # the line of the cry: up, a break, up again, then a long fall in steps
    $bend = [Snd]::Curve($sec, 0, 0.82, 0.14, 1.12, 0.22, 0.96, 0.34, 1.2, 0.46, 1.02, 0.58, 1.08, 0.7, 0.9, 0.82, 0.94, 1, 0.68)
    $x = [Snd]::ResampleF($x, $bend)
    $n = [Snd]::Sec($x)
    # the sobs: the breath catching, slower toward the end
    $sob = [Snd]::Lfo($n, $rng.Range(2.6, 3.4), 0.35, 1.0, $rng.Range(0, 1))
    $x = [Snd]::Mul($x, $sob)
    $x = [Snd]::Mul($x, [Snd]::Swell($n, 0.5, $n * 0.4))
    $x
}

Use-OsRate 22050
$all.AddRange(@(New-OsVariants -Dir $Out -Name 'Weep' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(6.0, 7.5)
            $m = New-Object Mixer
            $m.Add((New-Weep $rng $sec $rng.Range(74, 92)), 0, 1.0)
            $m.Add([Sea]::Rumble($rng, $sec * 0.8, $rng.Range(26, 32), 0.5), 0, 0.25)
            , [Snd]::ReverbFdn([Snd]::Norm($m.Render()), 0.38, 4.2, 2200, 0.04, 2.8)
        } -Expect @{ MinSec = 3; MaxSec = 16 }))

$all.AddRange(@(New-OsVariants -Dir $Out -Name 'RoarWeep' -Count 2 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $roarSec = $rng.Range(1.8, 2.3)
            $roar = [Snd]::Add([Snd]::Norm([Vox]::Growl($rng, $roarSec, $rng.Range(46, 54), $throat)), [Snd]::Mul([Snd]::Norm([Vox]::Moan($rng, $roarSec, 36, $throat)), 0.6))
            $roar = [Snd]::Distort([Snd]::Norm($roar), 1.8)
            $weep = New-Weep $rng ($rng.Range(5.0, 6.0)) ($rng.Range(80, 96))
            $x = [Snd]::Crossfade([Snd]::Norm($roar), [Snd]::Norm($weep), 0.6)
            , [Snd]::ReverbFdn([Snd]::Norm($x), 0.36, 4.0, 2400, 0.03, 2.8)
        } -Expect @{ MinSec = 3; MaxSec = 16 }))

$all | Format-Table File, Ok, Sec, Rate, PeakDb, RmsDb, Rolloff, Low, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 220
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }
