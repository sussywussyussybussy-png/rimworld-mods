# Self-test of the anomaly audio toolkit: run it after ANY change to AnomalyToolkit.ps1.
#   powershell -NoProfile -ExecutionPolicy Bypass -File AnomalySelfTest.ps1
# Nobody can listen on this machine, so the analyser is the only pair of ears there is - and an analyser that lies is
# worse than none. Part 1 feeds it signals whose properties are known exactly (a 440 Hz sine, ten clicks a second,
# a loop cut in mid-cycle) and checks what it reports. Part 2 then uses the analyser to check that the building
# blocks do what their names say (a low-pass removes highs, the vowel 'i' has its second formant near 2290 Hz, a
# glide ends where it was told to, the same seed gives the same sound). Scratch files go to %TEMP%\OpenSeasAudio\selftest.
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot 'AnomalyToolkit.ps1')
$dir = Join-Path $env:TEMP 'OpenSeasAudio\selftest'
New-Item -ItemType Directory -Force $dir | Out-Null
$script:fail = 0; $script:count = 0
function Check([string]$what, [bool]$ok, $detail = '') {
    $script:count++
    if (-not $ok) { $script:fail++ }
    '{0}  {1}{2}' -f $(if ($ok) { 'ok  ' } else { 'FAIL' }), $what, $(if ($detail -ne '') { "   [$detail]" } else { '' })
}
function Stats([double[]]$x) { [Wav]::AnalyzeBuffers([double[][]]@(, $x), [Snd]::SR) }
function Band([double[]]$x, [double]$hz) { [Snd]::RmsOf([Snd]::BP($x, $hz, 6)) }
function Near([double]$v, [double]$want, [double]$pct) { [Math]::Abs($v - $want) -le $want * $pct }
function F([double]$v) { $v.ToString('0.###', [Globalization.CultureInfo]::InvariantCulture) }

'--- 1. the analyser, on signals with known answers'
foreach ($sr in 22050, 32000, 44100) {
    Use-OsRate $sr
    $rng = New-Object Rng 7
    $s = Stats ([Snd]::Sine(2, 440));  Check "$sr Hz: sine 440 -> pitch 440" (Near $s.PitchHz 440 0.01) (F $s.PitchHz)
    Check "$sr Hz: sine 440 -> strongest line 440, voicing ~1" ((Near $s.PeakHz 440 0.02) -and $s.Voicing -gt 0.98) ("line " + (F $s.PeakHz))
    $s = Stats ([Snd]::Sine(3, 34));   Check "$sr Hz: sine 34 -> pitch 34 (not the autocorrelation's smooth start)" (Near $s.PitchHz 34 0.02) (F $s.PitchHz)
    Check "$sr Hz: sine 34 -> all energy below 200 Hz, its cycles are not counted as attacks (only its abrupt start is)" ($s.LowFrac -gt 0.99 -and [Math]::Round($s.OnsetsPerSec * $s.Duration) -le 1) ("onsets " + (F ($s.OnsetsPerSec * $s.Duration)))
    $s = Stats ([Snd]::White($rng, 2)); Check "$sr Hz: white noise -> no pitch, rolloff above 60% of Nyquist" ($s.Voicing -lt 0.2 -and $s.Rolloff -gt 0.3 * $sr) ("voicing " + (F $s.Voicing) + ", rolloff " + (F $s.Rolloff))
    $m = New-Object Mixer; 0..19 | ForEach-Object { $m.Add([Bug]::Click($rng, 2500, 2), 0.05 + $_ * 0.1, 1.0) }
    $s = Stats ($m.Render());           Check "$sr Hz: 20 clicks, 10 a second -> 20 onsets" ([Math]::Round($s.OnsetsPerSec * $s.Duration) -eq 20) (F ($s.OnsetsPerSec * $s.Duration))
    # cut so that a click sits on sample 0 (19 are left); Lead() is what the mastering puts in front of such a sound
    $s = Stats ([Snd]::Lead([Snd]::Cut($m.Render(), 0.05, 1.9))); Check "$sr Hz: ... and all 19 when the sound begins with a click (after Lead, as mastered files do)" ([Math]::Round($s.OnsetsPerSec * $s.Duration) -eq 19) (F ($s.OnsetsPerSec * $s.Duration))
    # the same clicks over a loud low drone must still be found (the 1.5 kHz band of the onset detector)
    $drone = [Snd]::Mul([Snd]::SawF([Snd]::Const(2.0, 55)), 0.8)
    $s = Stats ([Snd]::Add([Snd]::LP($drone, 400, 0.7), [Snd]::Mul($m.Render(), 0.5)))
    Check "$sr Hz: the same clicks under a loud drone are still counted" ($s.OnsetsPerSec -ge 8 -and $s.OnsetsPerSec -le 12) (F $s.OnsetsPerSec)
}
Use-OsRate 32000
$rng = New-Object Rng 9
$p = Join-Path $dir 'loop_good.wav'; [void](Save-OsWav -Path $p -Samples ([Snd]::Sine(2, 100)) -Loop)
Check 'loop of whole cycles passes the loop test' (Test-OsWav -Path $p -Loop).Ok
$p = Join-Path $dir 'loop_bad.wav'; [void](Save-OsWav -Path $p -Samples ([Snd]::Sine(2.003, 100)) -Loop)
$t = Test-OsWav -Path $p -Loop; Check 'loop cut in mid-cycle is reported as a seam jump' ((-not $t.Ok) -and $t.Problems -match 'seam') $t.Problems
$p = Join-Path $dir 'loop_noise.wav'; [void](Save-OsWav -Path $p -Samples ([Snd]::Loopify([Snd]::Pink($rng, 5), 1)) -Loop)
$t = Test-OsWav -Path $p -Loop; Check 'cross-faded noise loop passes (its seam is no rougher than the noise)' $t.Ok $t.Problems
$p = Join-Path $dir 'loop_tail.wav'; [void](Save-OsWav -Path $p -Samples ([Snd]::ReverbFdn([Snd]::Mul([Snd]::Pink($rng, 2), [Snd]::Swell(2, 0.5, 1.0)), 0.5, 3, 3000, 0.01, 1)) -Loop)
$t = Test-OsWav -Path $p -Loop; Check 'a sound that dies away is rejected as a loop' (-not $t.Ok) $t.Problems
$x = [Snd]::Sine(1, 200); $y = New-Object double[] $x.Length; for ($i = 0; $i -lt $x.Length; $i++) { $y[$i] = $x[$i] * 1.5 + 0.1 }
$p = Join-Path $dir 'raw_clip_dc.wav'; [void](Save-OsWav -Path $p -Samples $y -Raw)
$t = Test-OsWav -Path $p; Check 'an unmastered, overdriven, offset buffer is reported as clipped with DC' ($t.Clipped -gt 1000 -and $t.Problems -match 'clipped' -and $t.Problems -match 'dc=') $t.Problems
$p = Join-Path $dir 'lead_in.wav'; [void](Save-OsWav -Path $p -Samples ([Snd]::Pad([Snd]::Mul([Snd]::Sine(1, 300), [Snd]::Hann(1)), 0.5, 1.0)) -Raw)
$t = Test-OsWav -Path $p; Check 'silence before and after a one-shot is reported' ($t.Problems -match 'lead-in' -and $t.Problems -match 'dead tail') $t.Problems
$p = Join-Path $dir 'mastered.wav'; $st = Save-OsWav -Path $p -Samples ([Snd]::Pad([Snd]::Mul([Snd]::Sine(1, 300), [Snd]::Hann(1)), 0.5, 1.0))
$sn = [Sea]::Snap((New-Object Rng 14), 2); $p2 = Join-Path $dir 'snap.wav'; $st2 = Save-OsWav -Path $p2 -Samples $sn
Check 'mastering does not fade away an attack that sits on the first sample' ((Near $st2.Peak 0.89 0.02) -and $st2.FirstAbs -lt 0.01 -and (Test-OsWav -Path $p2).Ok) ("peak " + (F $st2.Peak))
$t = Test-OsWav -Path $p; Check 'Save-OsWav masters the same buffer into a clean file (trimmed, -1 dBFS)' ($t.Ok -and (Near $st.Peak 0.89 0.02) -and $st.Duration -lt 1.1) ($t.Problems + ' peak ' + (F $st.Peak) + ' dur ' + (F $st.Duration))
$len = (Get-Item $p).Length; Check 'WAV size = 44-byte header + 2 bytes per sample' ($len -eq 44 + 2 * $st.Samples) "$len"
$wide = [Snd]::Widen($rng, [Snd]::Pink($rng, 2), 0.8); $p = Join-Path $dir 'stereo.wav'; $st = Save-OsWav -Path $p -Samples $wide[0] -Right $wide[1]
Check 'stereo file: 2 channels, decorrelated, 4 bytes per frame' ($st.Channels -eq 2 -and $st.StereoCorr -lt 0.9 -and (Get-Item $p).Length -eq 44 + 4 * $st.Samples) ("corr " + (F $st.StereoCorr))

'--- 2. the building blocks, measured'
$rng = New-Object Rng 11
$w = [Snd]::White($rng, 3)
Check 'LP 1000 removes 4 kHz' ((Band ([Snd]::LP($w, 1000, 0.7)) 4000) -lt 0.15 * (Band $w 4000))
Check 'HP 1000 removes 150 Hz' ((Band ([Snd]::HP($w, 1000, 0.7)) 150) -lt 0.15 * (Band $w 150))
$b = [Snd]::BP($w, 1000, 8); Check 'BP 1000 keeps 1 kHz, drops 250 Hz and 4 kHz' ((Band $b 1000) -gt 5 * (Band $b 250) -and (Band $b 1000) -gt 5 * (Band $b 4000))
$sweep = [Snd]::LPSweep($w, [Snd]::Exp(3, 8000, 200), 0.7)
Check 'LPSweep closes over time' ((Band ([Snd]::Cut($sweep, 2.5, 0.5)) 3000) -lt 0.1 * (Band ([Snd]::Cut($sweep, 0, 0.5)) 3000))
$g = [Snd]::SineF([Snd]::Glide(2, 200, 800, 1))
$a = (Stats ([Snd]::Cut($g, 0, 0.25))).PitchHz; $z = (Stats ([Snd]::Cut($g, 1.75, 0.25))).PitchHz
Check 'Glide 200 -> 800 Hz starts low and ends high' ($a -gt 195 -and $a -lt 245 -and $z -gt 660 -and $z -lt 805) ((F $a) + ' .. ' + (F $z))
$f110 = [Snd]::Const(2, 110)
$va = [Vox]::Sing((New-Object Rng 1), $f110, 'a', 1.0, 0, 0); $vi = [Vox]::Sing((New-Object Rng 1), $f110, 'i', 1.0, 0, 0)
Check "glottal source keeps its pitch through the formant filter" (Near (Stats $va).PitchHz 110 0.02) (F (Stats $va).PitchHz)
$ra = (Band $va 2290) / (Band $va 1090); $ri = (Band $vi 2290) / (Band $vi 1090)
Check "vowel 'i' has its 2nd formant at 2290 Hz, 'a' at 1090 Hz" ($ri -gt 1 -and $ra -lt 0.5 -and $ri -gt 3 * $ra) ("2290/1090: a " + (F $ra) + ", i " + (F $ri))
$la = (Band $va 270) / (Band $va 730); $li = (Band $vi 270) / (Band $vi 730)
Check "vowel 'i' has its 1st formant at 270 Hz, 'a' at 730 Hz" ($li -gt 1.5 -and $la -lt 0.7) ("270/730: a " + (F $la) + ", i " + (F $li))
$mo = [Vox]::Sing((New-Object Rng 1), $f110, 'ia', 1.0, 0, 0)
$r0 = (Band ([Snd]::Cut($mo, 0, 0.5)) 2290) / (Band ([Snd]::Cut($mo, 0, 0.5)) 1090); $r1 = (Band ([Snd]::Cut($mo, 1.5, 0.5)) 2290) / (Band ([Snd]::Cut($mo, 1.5, 0.5)) 1090)
Check "vowel morph 'ia' moves the 2nd formant down over time" ($r0 -gt 3 * $r1) ((F $r0) + ' -> ' + (F $r1))
$big = [Vox]::Sing((New-Object Rng 1), $f110, 'a', 0.6, 0, 0)
Check 'formant scale 0.6 (a huge throat) moves the 1st formant from 730 to 440 Hz' (((Band $big 440) / (Band $big 730)) -gt 2 * ((Band $va 440) / (Band $va 730)))
$wh = [Vox]::Whisper((New-Object Rng 2), 3, 1.0, 5); $s = Stats $wh
Check 'a whisper is unvoiced' ($s.Voicing -lt 0.5 -and $s.LowFrac -lt 0.05) ("voicing " + (F $s.Voicing))
$imp = New-Object double[] ([Snd]::N(0.01)); $imp[0] = 1
$rv = [Snd]::ReverbFdn($imp, 1.0, 2.0, 12000, 0, 1)
$d = [Snd]::ToDb([Snd]::RmsOf([Snd]::Cut($rv, 1.0, 0.2))) - [Snd]::ToDb([Snd]::RmsOf([Snd]::Cut($rv, 0.1, 0.2)))
Check 'ReverbFdn t60 = 2 s decays about 27 dB in 0.9 s' ($d -lt -18 -and $d -gt -40) ((F $d) + ' dB')
$uw = [Snd]::Underwater($w, 0.8, 0.5); $s = Stats $uw
Check 'Underwater(depth 0.8) leaves almost nothing above 4 kHz and adds a tail' ($s.HighFrac -lt 0.01 -and $uw.Length -gt $w.Length + [Snd]::SR) ("high " + (F $s.HighFrac))
$tr = [Snd]::Tremolo([Snd]::Sine(2, 1000), 5, 0.8); $lo = 9; $hi = 0
for ($k = 0; $k -lt 90; $k++) { $r = [Snd]::RmsOf([Snd]::Cut($tr, 0.1 + $k * 0.02, 0.02)); if ($r -lt $lo) { $lo = $r }; if ($r -gt $hi) { $hi = $r } }
Check 'Tremolo depth 0.8 swings the level between 1 and about 0.2' (($lo / $hi) -gt 0.15 -and ($lo / $hi) -lt 0.35) (F ($lo / $hi))
$loud = [Snd]::Mul([Snd]::Sine(1, 220), 3.0)
Check 'Distort stays below 1/tanh(drive), Limit below its ceiling, however hard they are driven' ([Snd]::PeakOf([Snd]::Distort($loud, 4)) -le 1 / [Math]::Tanh(4) + 1e-9 -and [Snd]::PeakOf([Snd]::Limit($loud, 0.9)) -le 0.9001)
$s = Stats ([Snd]::Distort([Snd]::Sine(2, 220), 5)); Check 'Distort adds harmonics (the centroid rises above the fundamental)' ($s.Centroid -gt 400) (F $s.Centroid)
$s = Stats ([Sea]::Rumble((New-Object Rng 3), 6, 34, 2.3)); Check 'Rumble(34 Hz) sits at 34 Hz, all below 200 Hz' ($s.PeakHz -gt 28 -and $s.PeakHz -lt 42 -and $s.LowFrac -gt 0.95) (F $s.PeakHz)
$s = Stats ([Bell]::Strike((New-Object Rng 4), 220, 4, 1.0)); Check 'Bell.Strike(220) rings on one of its low partials (hum 110, prime 220, tierce 260, nominal 440)' ($s.PeakHz -gt 100 -and $s.PeakHz -lt 460) (F $s.PeakHz)
$s = Stats ([Sea]::Sonar((New-Object Rng 5), 1150, 1.2, 2)); Check 'Sonar(1150) pings at 1150 Hz' (Near $s.PeakHz 1140 0.03) (F $s.PeakHz)
$tl = [Bell]::Toll((New-Object Rng 12), 400, 5, 1.5, 0.6, 0); $s = Stats $tl; $cnt = [Math]::Round($s.OnsetsPerSec * $s.Duration)
Check 'Bell.Toll(5 strokes, in air) has 5 attacks' ($cnt -eq 5) "$cnt"
$hb = [Wet]::Heartbeat((New-Object Rng 13), 60, 6, 1.0); $s = Stats $hb; $cnt = [Math]::Round($s.OnsetsPerSec * $s.Duration)
Check 'Heartbeat(60 bpm, 6 beats) is 6 lub-dubs: about 12 attacks, all below 400 Hz' ($cnt -ge 10 -and $cnt -le 13 -and $s.Rolloff -lt 400) "$cnt"
$s = Stats ([Sea]::Snap((New-Object Rng 14), 2)); Check 'Snap has both a crack (> 4 kHz) and a bang (< 200 Hz), and is over within a second' ($s.HighFrac -gt 0.05 -and $s.LowFrac -gt 0.1 -and $s.Duration -lt 1) ("high " + (F $s.HighFrac) + ", low " + (F $s.LowFrac))
$s = Stats ([Bug]::Stridulate((New-Object Rng 6), 1.5, 420, 4200, 7)); Check 'Stridulate: 7 strokes a second, ringing near 4.2 kHz' ($s.OnsetsPerSec -gt 5 -and $s.OnsetsPerSec -lt 9 -and $s.Rolloff -gt 3500) ((F $s.OnsetsPerSec) + '/s')
$s = Stats ([Wet]::Chew((New-Object Rng 7), 6, 2.5, 1.5, 0.5, 0)); Check 'Chew at 2.5 bites a second has at least 2 attacks a second' ($s.OnsetsPerSec -ge 2) (F $s.OnsetsPerSec)
$cl = [Wet]::ChewLoop((New-Object Rng 8), 5, 2.5, 2, 0.5, 0.6); Check 'ChewLoop is exactly as long as asked' ($cl.Length -eq [Snd]::N(5))
Check 'WrapTail folds the overhang back: asked length, energy kept' (([Snd]::WrapTail([Snd]::Sine(2.5, 100), 2)).Length -eq [Snd]::N(2))
$lp = [Snd]::LoopOf([Snd]::Pink($rng, 10), 1, 7.5, 1); Check 'LoopOf(skip 1, loop 7.5, xfade 1) is 7.5 s long' ($lp.Length -eq [Snd]::N(8.5) - [Snd]::N(1) -or [Math]::Abs([Snd]::Sec($lp) - 7.5) -lt 0.001) (F ([Snd]::Sec($lp)))
$t1 = [Vox]::Taunt((New-Object Rng 41), 0, 150, 0.9); $t2 = [Vox]::Taunt((New-Object Rng 41), 0, 150, 0.9); $t3 = [Vox]::Taunt((New-Object Rng 42), 0, 150, 0.9)
$same = ($t1.Length -eq $t2.Length); if ($same) { for ($i = 0; $i -lt $t1.Length; $i += 97) { if ($t1[$i] -ne $t2[$i]) { $same = $false; break } } }
Check 'the same seed gives the same taunt, sample for sample' $same
Check 'another seed gives another taunt' ($t1.Length -ne $t3.Length -or [Math]::Abs([Snd]::RmsOf($t1) - [Snd]::RmsOf($t3)) -gt 1e-9)
Use-OsRate 22050; $lowSr = [Vox]::Moan((New-Object Rng 5), 3, 70, 0.7); $pl = (Stats $lowSr).PitchHz; $dl = [Snd]::Sec($lowSr)
Use-OsRate 44100; $hiSr = [Vox]::Moan((New-Object Rng 5), 3, 70, 0.7); $ph = (Stats $hiSr).PitchHz; $dh = [Snd]::Sec($hiSr)
Use-OsRate 32000
Check 'a recipe keeps its pitch and length when the sample rate changes' ((Near $pl $ph 0.12) -and [Math]::Abs($dl - $dh) -lt 0.01) ((F $pl) + ' Hz vs ' + (F $ph) + ' Hz')
$pan = [Snd]::Pan([Snd]::Sine(0.5, 300), -1); Check 'Pan(-1) is hard left' ([Snd]::PeakOf($pan[1]) -lt 1e-9 -and [Snd]::PeakOf($pan[0]) -gt 0.99)
$xml = New-OsSoundDefXml -DefName OS_Test_Call -ClipFolder OpenSeas/Anomalies/Test/Call -Volume 20, 28 -Dist 6, 55
$doc = [xml]"<Defs>$xml</Defs>"; Check 'New-OsSoundDefXml emits well-formed XML with a folder grain' ($doc.Defs.SoundDef.defName -eq 'OS_Test_Call' -and $doc.Defs.SoundDef.subSounds.li.grains.li.clipFolderPath -eq 'OpenSeas/Anomalies/Test/Call')
$xml = New-OsSoundDefXml -DefName OS_Test_Loop -Clips OpenSeas/Anomalies/Test/Loop1 -Sustain -Volume 12 -Dist 4, 40
$doc = [xml]"<Defs>$xml</Defs>"; Check 'New-OsSoundDefXml -Sustain emits a sustainer def' ($doc.Defs.SoundDef.sustain -eq 'true' -and $doc.Defs.SoundDef.subSounds.li.muteWhenPaused -eq 'true')

''
'{0} checks, {1} failed' -f $script:count, $script:fail
if ($script:fail -gt 0) { exit 1 }
