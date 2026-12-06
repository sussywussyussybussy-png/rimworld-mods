# Brief: the audio pipeline for the aquatic anomalies (Open Seas, RimWorld 1.7 / Waylith)

Scope: how to make every sound the 21 anomalies need on a machine with no audio tools, how to check a sound nobody
can listen to, how the game plays it (verified in the game's IL, not from memory), and the XML and C# to wire it up.

Everything marked **[IL]** was read from `Assembly-CSharp.dll` / `UnityStubs.dll` / `Waylith.dll` of this install.
Everything marked **[measured]** was produced and analysed by the scripts below on this machine.

**The one honest limit, stated first.** Nothing here has been *heard*. The analyser proves a file is technically
clean (level, no clipping, no DC, no clicks, seamless loop) and that it has the properties its recipe intended (a
pitch near 140 Hz, energy below 600 Hz, three attacks a second). It cannot tell whether a taunt is unsettling or
merely odd. Every sound needs one listen by the user in game before it is called done; section 10 lists which
samples are most at risk.

---

## 0. What exists now

| File | What it is |
|---|---|
| `Source\AudioGen\AnomalyToolkit.ps1` | The toolkit. Dot-source it. Inline C# 5 compiled by `Add-Type` (about 1,250 lines of DSP) plus PowerShell helpers. |
| `Source\AudioGen\AnomalySelfTest.ps1` | 67 checks of the toolkit itself: the analyser against signals with known answers, then the building blocks against the analyser. **Run after any edit to the toolkit.** 6 s. |
| `Source\AudioGen\AnomalyDemo.ps1` | Regenerates the design samples and checks each against a statement of what it is supposed to be. `-Extras` adds one of every other building block. 15 s. Exit code 1 if anything fails. |
| `Design\audio-samples\*.wav` | 24 demo files: Taunt x3, EaterChewLoop x3, StalkerChitter x3, DrownedBell x2, DeepMoan x3, WetStep x3, WetFootsteps x2, WhisperBed x2 (stereo loop), BreachScream x3. |
| `Design\audio-samples\extras\*.wav` | 27 more: ChildHum, ChuckleDeep, ChuckleChild, Growl, BreathBehind, Utterance, Tear, Slurp, Gulp, BoneCrunch, ChewOnce, Sonar, WhaleMoan/Song/Creak, Gong, BellDry, RumbleLoop, HydrophoneLoop, GurgleLoop, VaultDrips, CavitationSnap, ReefCrackleLoop, SecondPulse, NinthBellFourStrokes, Stridulate, ThroatRattle. |
| `Design\audio-samples\analysis.csv` | Every measurement of all 51 files. **[measured]** 51 of 51 pass. |

`Design\` and `Source\` are not content folders: the game loads audio only from `<load folder>\Sounds\`, so none of
the samples is loaded or shipped. The existing sounds of the mod (`ParryAudio.ps1`, `TsunamiAudio.ps1`,
`LeviathanAudio.cs`) are untouched and keep working as they are; new work should use the toolkit.

The toolkit caches its compiled library as `%TEMP%\OpenSeasAudio\AnomalyToolkit_<hash>.dll` (rebuilt whenever the
source changes). That is the only thing it writes outside the folder you point it at. The path is in
`$OsToolkitDll` after dot-sourcing, so a recipe can compile its own C# against it (section 2.9).

---

## 1. Quick start

```powershell
. "D:\SteamLibrary\steamapps\common\RimWorld\Mods\OpenSeas\Source\AudioGen\AnomalyToolkit.ps1"
Use-OsRate 32000                                   # 22050..44100, set BEFORE building buffers
$rng = New-Object Rng 41                           # every generator takes a seeded Rng first
$x   = [Vox]::Taunt($rng, 0, 150, 0.9)             # every building block returns double[] (mono, at [Snd]::SR)
$x   = [Snd]::Space($x, 'fog')                     # effects take a buffer and return a new one
$out = "$env:TEMP\try"
Save-OsWav -Path "$out\Taunt.wav" -Samples $x      # masters (trim, normalise to -1 dBFS, fades), writes 16-bit PCM
Test-OsWav -Path "$out\Taunt.wav" -MinPitch 80 -MaxPitch 400 -MinVoicing 0.5     # .Ok / .Problems
```

Two to four variants with independent seeds, each one checked:

```powershell
New-OsVariants -Dir $out -Name 'Moan' -Count 3 -Seed 100 -Recipe {
        param($rng, $i)                            # $i = 1..Count
        , [Snd]::Underwater([Vox]::Moan($rng, 4 + $i, 64, 0.6), 0.8, 0.5)
    } -Expect @{ MaxRolloff = 600; MinPitch = 30; MaxPitch = 110 } | Format-Table File, Ok, Sec, Pitch, Rolloff, Problems
```

Rules of the road:

- PowerShell 5.1 only. Run scripts with `powershell -NoProfile -ExecutionPolicy Bypass -File <script>`.
- A recipe scriptblock must return ONE `double[]`: write `, $buffer` (leading comma) as its last line, or PowerShell
  unrolls the array into 100,000 pipeline objects. For stereo return two buffers: `@($left, $right)`, or the
  `double[][]` that `ReverbFdnStereo` / `Widen` / `Pan` give.
- Never loop over samples in PowerShell (a 3 s buffer is 96,000 iterations: minutes). Compose with the C# building
  blocks; for anything they cannot do, write C# against `$OsToolkitDll` (section 2.9).
- Keep the script files ASCII (PowerShell 5.1 reads a file without BOM as ANSI).
- The inline C# is compiled by the .NET Framework compiler: **C# 5** (no `$""`, `?.`, `=>` members, `out var`,
  `nameof`, tuples). Lambdas and `var` are fine.
- A seed fully determines a sound: the same seed gives the same file, bit for bit **[measured]**. Variant `i` of
  `New-OsVariants` uses seed `Seed + 7919 * i`, so adding a fourth variant never changes the first three.

---

## 2. Toolkit API

All times are seconds, all frequencies Hz, all buffers `double[]` nominally within -1..1 (nothing clips inside
the toolkit; only the WAV writer clamps). A trailing `F` in a name means "takes a frequency CURVE", a `double[]`
of Hz per sample. Curves and envelopes are ordinary buffers.

### 2.1 `Rng` (seeded variation)

`new Rng(seed)`; `U()` 0..1; `Bi()` -1..1; `Range(a,b)`; `LogRange(a,b)` (use for Hz and seconds);
`Vary(x, pct)` = x +- pct; `Gauss()`; `Exp(mean)` (gaps between random events); `Int(a, bExclusive)`;
`Chance(p)`; `Pick(params double[])`; `Fork()` (an independent child stream).

### 2.2 `Snd`: curves, oscillators, noise, filters, effects, spaces, loops, mastering

| Group | Members |
|---|---|
| Rate / units | `SetRate(sr)`, `SR`, `N(sec)`, `Sec(buf)`, `Db(db)`, `ToDb(lin)`, `Semi(semitones)`, `Smooth(t)` |
| Curves, envelopes | `Silence(sec)`, `Const(sec,v)`, `Line(sec,a,b)`, `Exp(sec,a,b)`, `Glide(sec,f0,f1,shape)` (pitch glide in the musical domain; shape < 1 moves early), `Curve(sec, t0,v0, t1,v1, ...)` (breakpoints, t in 0..1, smooth), `CurveLin(...)`, `Adsr(sec,a,d,sustain,r)`, `Perc(sec,attack,tau)`, `Swell(sec,a,r)`, `Hann(sec)`, `Lfo(sec,hz,lo,hi,phase01)`, `Wander(rng,sec,hz,lo,hi)` (smooth random, never periodic) |
| Pitch modulation | `Vibrato(f,hz,depth,onsetSec)`, `Drift(rng,f,hz,depth)` |
| Arithmetic | `Mul(a,k)`, `Mul(a,env)`, `Add(a,b)`, `Mix(a,b,c...)`, `Layer(a,b,atSec,gain)`, `Concat(...)`, `Pad(x,before,after)`, `Cut(x,from,len)`, `Reverse(x)`, `Repeat(x,n)`, `Fade(x,in,out)`, `Crossfade(a,b,sec)`, `PeakOf`, `RmsOf`, `Norm(x)` (peak 1), `Normalize(x,peak)` |
| Oscillators | `Sine(sec,hz)`, `SineF(f)`, `SawF(f)`, `SquareF(f,duty)` (both band-limited), `TriF(f)`, `HarmF(f, a1,a2,...)` (additive), `FmF(f,ratio,index)`, `Beat(sec,hz,beatHz)` |
| Noise | `White(rng,sec)`, `Pink(rng,sec)`, `Brown(rng,sec)`, `Dust(rng,sec,perSec)` and `DustF(rng,perSecCurve)` (random single impulses: feed to a filter for crackle, ticks, tearing) |
| Filters | `LP/HP/BP/Notch(x,hz,q)` (2-pole state-variable, stable under sweeping), `LPSweep/HPSweep/BPSweep(x,hzCurve,q)`, `PeakEq(x,hz,q,gainDb)`, `LP1/HP1(x,hz)`, `DcBlock(x)`, `Bank(x,f[],q[],gain[])` (parallel resonances), `Comb(x,delay,feedback,damp)`, `Allpass(x,delay,g)` |
| Effects | `Tremolo(x,hz,depth)`, `RingMod(x,hz,mix)`, `Distort(x,drive)` (tanh; 1 gentle, 4 snarling), `Fold(x,drive)`, `Crush(x,bits,hold)`, `Echo(x,delay,feedback,mix,dampHz)`, `Resample(x,ratio)` (2 = octave up, half as long), `ResampleF(x,ratioCurve)` (a pitch glide on ANY sound), `Chorus(x,rateHz,depthMs,mix)` |
| Reverbs | `Reverb(dry,wet,decay,damp)` (Schroeder, the one the leviathan uses), `ReverbFdn(x,wet,t60,dampHz,preDelay,size)` (8-line FDN; size 0.3 a tank, 1 a hall, 2+ open water), `ReverbFdnStereo(...)` -> left,right, `Underwater(x,depth01,wet)` |
| Spaces | `Space(x, preset)`: `underwater`, `shallows`, `abyss`, `vault` (flooded metal cell), `cavern`, `hull`, `fog` (close, dulled above 6 kHz), `open` (open water at night, nothing dulled), `dry` |
| Stereo | `Pan(x,-1..1)`, `Widen(rng,x,amount)` -> left,right |
| Loops | `Loopify(x,xfade)` (continuous texture; result is xfade shorter), `LoopOf(x,skip,loop,xfade)` (the steady middle of a texture that went through a reverb), `WrapTail(x,loopSec)` (events: the overhang is folded back onto the start) |
| Mastering | `Subsonic(x)` (removes DC and < 20 Hz), `Trim(x,thresholdDb,keepSec)`, `Lead(x)`, `Limit(x,ceil)`, `Master(x,peak)`, `MasterRms(x,rmsDb,ceil)`, `MasterLoop(x,rmsDb,ceil)`, `MasterStereo(l,r,peak,rmsDb)`. `Save-OsWav` calls these for you. |

`Mixer`: `$m = New-Object Mixer; $m.Add($buf, atSeconds, gain); ... $m.Length; $m.Render()`.

### 2.3 `Vox`: voice-like sounds

The model is the classic one: a glottal pulse source (`GlottalF`, a differentiated Rosenberg pulse with per-cycle
jitter and shimmer, optional every-other-pulse weakening for growl, and breath noise) pushed through four moving
formant resonances (`Shape`). Vowels: `a e i o u`, `@` (uh), `A` (as in cat), `r` (er), `y` (ue), `m` (closed-mouth
hum), `w` (tight oo). `scale` shifts every formant: **0.6 an enormous throat, 1.0 an adult, 1.25 a child.**

| Member | What it gives |
|---|---|
| `Track(sec, "uoa", scale)`, `TrackAt(sec, vowels, times[], scale)` | A vowel morph path |
| `GlottalF(rng, f0[], oq, jitter, shimmer, sub[], breath[])`, `Glottal(...)` with scalars | The source. `oq` 0.4 pressed/harsh .. 0.8 breathy; jitter/shimmer 0.01/0.05 natural, 0.04/0.3 sick; `sub` 0..1 = growl / scream roughness |
| `Shape(src, track)` | The formant filter. Feed it noise for whispers, or anything else (chewing through a throat) |
| `Sing(rng, f0[], vowels, scale, breath, rough)` | One held tone |
| `Utter(rng, f0, semis[], durs[], syl[], gap, scale, breath, rough, porta)` | Wordless speech. Each syllable is a vowel path with an optional onset: `t`/`k` stop, `s` hiss, `h` breath. `"mia"` = "nyah", `"ou"` = "oh" |
| **`Taunt(rng, style, f0, scale)`** | The almost-human voice that says nothing. style 0 = sing-song mockery (the playground falling third), 1 = mimicry (a two-note "hello?" asked twice, the second time wrong), 2 = coaxing call that dissolves into a chuckle. A second voice an octave below shadows it; wet clicks sit in the pauses. f0 110..220 |
| `Chuckle(rng, f0, scale, count, rate, rough)` | Laughter-like. f0 70 = something huge amused, 150 a man, 320 a child |
| `ChildHum(rng, f0, notes)` | Closed-mouth hum of a made-up minor-pentatonic tune, every note sagging flat, the last one sinking |
| `Moan(rng, sec, f0, scale)` | Long moan, ends rougher than it began. f0 60 + scale 0.6 = a drowned giant |
| `Growl(rng, sec, f0, scale)` | Low fluttering snarl, saturated |
| `Whisper(rng, sec, scale, density)` | Never-resolving whispering; density 4 murmuring, 7 frantic |
| `Breath(rng, sec, scale, inhale)` | One rasping breath |
| `Scream(rng, sec, f0a, f0b, scale)` | Fast rise, held and tearing (period doubling), ragged fall |

### 2.4 `Wet`: granular wet sounds

`Squelch(rng,sec,fa,fb,q)`, `Pop(rng,hz,sec)`, `Crunch(rng,cracks,sec,bright)` (bone/shell), `Tear(rng,sec)`,
`Slurp(rng,sec)`, `Gulp(rng,size)`, `Bite(rng,size,bone)` (one jaw cycle),
**`Chew(rng,sec,rate,size,bone,snarl)`** and **`ChewLoop(...)`** (same, as a seamless loop of exactly `sec`),
`Heartbeat(rng,bpm,beats,size)`, `Footstep(rng,weight,wetness)`, `Footsteps(rng,steps,interval,weight,wetness)`.
"Super loud aggressive eater" = `size` 1.5..3, `bone` 0.5+, `snarl` 0.5+.

### 2.5 `Bug`: clicks and chitin

`Click(rng,hz,decayMs)` (700 a wooden tock, 3000 a chitin tick), `ClickTrain(rng,sec,rate0,rate1,hz,jitter)`
(accelerating = alarm), `Chitter(rng,sec,hz,busy)`, `Stridulate(rng,sec,toothHz,resHz,strokeHz)`,
`Rattle(rng,sec,hz)` (600 a throat, 2500 dry shells).

### 2.6 `Sea`: water and the deep

`Bubbles(rng,sec,perSec,fLo,fHi)`, `Gurgle(rng,sec,intensity)`, `Sonar(rng,hz,sec,echoes)`,
`Whale(rng,sec,f0,style)` (0 gliding moan, 1 rising whoops, 2 creaking pulse train), `Hiss(rng,sec)` (hydrophone:
band noise, mains hum, crackle), `Rumble(rng,sec,hz,beatHz)` (infrasound-style: two tones `beatHz` apart, their
octave, a brown floor; hz 28..45), `Snap(rng,size)` (cavitation snap), `Crackle(rng,sec,perSec)` (a reef that
sounds like frying), `Splash(rng,size)`, `Breach(rng,voice,size)` (any voice starting muffled under water and
bursting out with a splash).

### 2.7 `Bell`

`Strike(rng,hz,sec,bright)` (cast bell: hum, prime, minor-third tierce, quint, nominal and upper partials as
slowly beating pairs, deliberately a little mistuned), `Gong(rng,hz,sec)` (30 inharmonic partials that bloom after
the stroke while the pitch sags), `Drowned(rng,hz,sec,depth)` (tolled under water), `Toll(rng,hz,strokes,
interval,ringSec,depth)` (a count of strokes on one bell; depth <= 0 = in air).

### 2.8 PowerShell helpers

| Function | Purpose |
|---|---|
| `Use-OsRate <22050..44100>` | Sample rate for everything built afterwards. 22050: deep, dull things. 32000: default. 44100: clicks, chitter, sibilance |
| `Save-OsWav -Path -Samples [-Right] [-Loop] [-Peak 0.89] [-RmsDb n] [-Raw]` | Masters and writes; returns the measured `WavStats`. One-shot: DC and subsonics out, silence trimmed, peak to -1 dBFS, 1 ms / tail fades (a sound that starts on its attack gets 2 ms of silence in front rather than a faded attack). `-Loop`: nothing trimmed or faded; level by RMS (default -20 dB). `-RmsDb` on one-shots: match a SET by loudness instead of peak. `-Right`: stereo |
| `Get-OsWavStats -Path` | Just measure |
| `Test-OsWav -Path [-Loop] [expectations]` | The stand-in for listening (section 3) |
| `New-OsVariants -Dir -Name -Count -Seed -Recipe {param($rng,$i) ...} [-Loop] [-Expect @{}] [-Save @{}]` | Writes `<Name>1..N.wav` (no number when Count is 1), tests each, returns the test rows |
| `Show-OsReport -Dir` | Sanity table of every `.wav` under a folder (files named `*Loop*`, `*Bed*`, `*Ambien*` are tested as loops) |
| `New-OsSoundDefXml -DefName ... [-ClipFolder] [-Clips] [-Volume a,b] [-Pitch a,b] [-Dist a,b] [-MaxVoices n] [-OnCamera] [-Sustain [-Interval a,b] [-RandomStart]] [-FadeOut s]` | Emits a `<SoundDef>` in this mod's style |

### 2.9 Writing a block the toolkit lacks (C# against the cached library) **[measured: works]**

```powershell
. "$PSScriptRoot\..\AnomalyToolkit.ps1"
Add-Type -ReferencedAssemblies $OsToolkitDll -TypeDefinition @"
using System;
public static class HammerjawVoice
{
    public static double[] Strike(Rng rng, double size)
    {
        var snap = Sea.Snap(rng, size);
        var ring = new double[Snd.N(1.2)];                    // tinnitus: a thin tone that outlasts the bang
        double hz = rng.Range(3800, 4600);
        for (int i = 0; i < ring.Length; i++) { double t = i / (double)Snd.SR; ring[i] = Math.Sin(Snd.TAU * hz * t) * Math.Exp(-t / 0.35) * Snd.Smooth(t / 0.05); }
        return Snd.Layer(snap, ring, 0.02, 0.12);
    }
}
"@
Save-OsWav -Path "$out\Strike.wav" -Samples ([HammerjawVoice]::Strike((New-Object Rng 5), 3))
```

A type can be added to a PowerShell session only once: after editing the C#, start a new `powershell` process
(running scripts with `-File` always does).

---

## 3. The analyser: what stands in for ears

`[Wav]::Analyze(path)` / `[Wav]::AnalyzeBuffers(double[][], sr)` return a `WavStats`. `Test-OsWav` applies fixed
sanity rules plus whatever expectations you pass, and returns one row with `Ok` and `Problems`.

| Stat | Meaning | Catches |
|---|---|---|
| `Peak`, `PeakDb`, `Rms`, `RmsDb`, `CrestDb` | Level. Crest 6..12 dB = dense, 15..25 = percussive | A file mastered far too quiet or too hot |
| `Clipped` | Samples at (or one step below) full scale | Distortion from an unmastered buffer |
| `Dc` | Mean sample value | A filter left an offset: thumps on start/stop |
| `Centroid` | Amplitude-weighted spectral centre: "air". Any hiss or spray pulls it up | Unintended brightness |
| `Rolloff` | Hz below which 85% of the ENERGY lies: where the body sits. Robust; prefer it for "is this deep / bright" | A "deep" sound that is not |
| `PeakHz` | The strongest spectral line | Bells, pings, rumbles (things with no clear pitch) |
| `LowFrac`, `MidFrac`, `HighFrac` | Energy share < 200 Hz, 200..4000 Hz, > 4000 Hz | A rumble with no rumble; chitin with no top |
| `PitchHz`, `Voicing` | Autocorrelation pitch 20..1200 Hz of the loudest frames; how periodic (0..1). 0 = no pitch | A voice at the wrong pitch; a "voice" that is noise |
| `OnsetsPerSec` | Attacks per second: a jump of > 8 dB within 10 ms, in the full band or above 1.5 kHz, at most one per 30 ms | A chew loop with no bites; steps that merged |
| `ActiveFrac` | Share of 20 ms frames within 45 dB of the peak | Long dead stretches |
| `HeadSilence`, `TailSilence`, `FirstAbs`, `LastAbs` | Silence and sample value at the ends | Lead-in lag, dead tails, start/end clicks |
| `LoopSeam`, `LoopSeamRel`, `LoopEnvDb` | Jump from last sample to first (relative to the peak, and relative to the largest step INSIDE the file), level of the last 50 ms versus the first | A loop that clicks or pumps at its seam |
| `StereoCorr` | Left/right correlation (1 = mono) | A "stereo" bed that is not |

Fixed rules of `Test-OsWav`: 16-bit, 22.05..44.1 kHz, 1 or 2 channels; nothing clipped; |DC| < 0.01; peak
between `-MinPeakDb` (default -8 for one-shots, -18 for loops) and -0.4 dBFS; RMS -36..-8 dB (`-MinRmsDb`,
`-MaxRmsDb`); one-shots start and end within 0.03 of zero, with < 0.1 s lead-in and < 0.35 s dead tail; loops have
`LoopSeamRel` < 1.5, `|LoopEnvDb|` < 12 and no silent gap at the seam. Optional expectations: `-MinSec/-MaxSec`,
`-MinCentroid/-MaxCentroid`, `-MinRolloff/-MaxRolloff`, `-MinPeakHz/-MaxPeakHz`, `-MinPitch/-MaxPitch`,
`-MinVoicing/-MaxVoicing`, `-MinOnsets/-MaxOnsets`, `-MinActive`, `-MinLow/-MaxLow`, `-MinHigh/-MaxHigh`,
`-MaxCorr`.

Why the analyser can be believed **[measured, `AnomalySelfTest.ps1`]**: at 22.05, 32 and 44.1 kHz a 440 Hz sine
reads 440.0 Hz; a 34 Hz sine reads 34.0 Hz with none of its cycles counted as attacks; white noise reads "no
pitch"; 20 clicks at 10 a second read 20 onsets, also under a loud drone; a loop cut in mid-cycle is rejected
(seam 47 times the largest step inside the file) while a cross-faded noise loop passes; an overdriven offset
buffer is reported as clipped with DC; a sound that dies away is rejected as a loop. The building blocks are then
checked with it: the vowel `i` has its formants at 270 and 2290 Hz and `a` at 730 and 1090; a glide ends where it
was told to; `ReverbFdn(t60 = 2)` decays 33 dB in 0.9 s; `Underwater` leaves nothing above 4 kHz; `Toll(5)` has
five attacks; the same seed gives the same taunt sample for sample; a recipe keeps its pitch and length when the
sample rate changes.

Limits to know: a sound that begins on its attack is counted only after mastering (which puts 2 ms in front of
it); click trains faster than about 30 a second count as one attack per burst; a pitch is not meaningful for bells
(inharmonic: use `PeakHz`) or for rough growls and short chuckles (voicing 0.3..0.5: use `Rolloff` and `LowFrac`).

### The demo set **[measured]**

| File | Sec | Rate/ch | Peak dB | RMS dB | Rolloff Hz | Line Hz | Pitch Hz | Voicing | Onsets/s |
|---|---|---|---|---|---|---|---|---|---|
| Taunt1 (sing-song, f0 165) | 2.69 | 32000/1 | -1 | -15.4 | 406 | 273 | 167 | 0.83 | 1.9 |
| Taunt2 (mimicry, f0 138) | 3.03 | 32000/1 | -1 | -14.9 | 352 | 273 | 177 | 0.92 | 1.6 |
| Taunt3 (coaxing + chuckle, f0 118) | 3.52 | 32000/1 | -1 | -16.9 | 438 | 227 | 134 | 0.85 | 2.3 |
| EaterChewLoop1 (size 1.6) | 5.70 | 32000/1 | -1.5 | -17.0 | 945 | 73 | - | 0.30 | 2.6 |
| EaterChewLoop2 (size 2.2) | 6.40 | 32000/1 | -1.8 | -17.0 | 789 | 65 | - | 0.63 | 5.2 |
| EaterChewLoop3 (size 3.0) | 7.10 | 32000/1 | -0.7 | -17.0 | 766 | 54 | - | 0.50 | 2.5 |
| StalkerChitter1..3 | 3.3..4.3 | 44100/1 | -1 | -21.4 | 4081..4640 | 768..814 | - | 0.35..0.48 | 3.7..4.1 (bursts) |
| DrownedBell1 (131 Hz) / 2 (98 Hz) | 7.7 / 8.2 | 32000/1 | -1 | -17.7 / -20.3 | 266 / 195 | 154 / 99 | - | 0.83 | 0.1 / 0.4 |
| DeepMoan1..3 (f0 64, 56, 72) | 9.0..10.1 | 22050/1 | -1 | -15.3..-16.5 | 280..388 | 144..328 | 62, 66, 74 | 0.71..0.90 | 0 |
| WetStep1..3 | 0.34..0.42 | 32000/1 | -1 | -17 | 1125..1258 | 72 | - | - | - |
| WetFootsteps1 / 2 (6 / 7 steps) | 4.2 / 6.4 | 32000/1 | -1 | -20.1 / -21.5 | 617 / 602 | 71 | - | - | 4.0 / 2.8 |
| WhisperBed1 / 2 (stereo loop, corr 0.2) | 8.0 | 32000/2 | -4.7 / -5.6 | -22 | 3461 / 3453 | - | - | 0.26 / 0.25 | 0 |
| BreachScream1..3 (to 820, 640, 980 Hz) | 4.2..4.8 | 32000/1 | -1 | -16.1..-17.8 | 1211..2961 | - | 739, 611, 915 | 0.66..0.94 | - |

The full 51-row table with every column is `Design\audio-samples\analysis.csv`. What the measurements say in
plain words: the taunts are strongly voiced at the pitch asked for, with the shadow voice an octave down; the
chew loops are seamless, loud (RMS -17 dB) and carry 2.5 to 5 distinct attacks a second over a growl; the moans
sit at 62 to 74 Hz with 85% of their energy under 400 Hz; the bells ring on their own low partials with nothing
above 4 kHz; the breach screams are pitched at 600 to 900 Hz with a 35 Hz splash under them.

---

## 4. How the game loads and plays sound **[IL]**

### 4.1 Files

- Path: `Mods\OpenSeas\Sounds\OpenSeas\Anomalies\<Name>\<Sound>\<Sound>N.wav`. `LoadFolders.xml` lists `/` for 1.7, so
  `Sounds\` at the mod root is loaded. A `clipPath` is the path under `Sounds\` with forward slashes and **no
  extension**: `OpenSeas/Anomalies/Lurker/Call/Call1`.
- Accepted extensions (`ModContentLoader<T>.AcceptableExtensionsAudio`): `.wav .mp3 .ogg .xm .it .mod .s3m`. Use
  `.wav`. The engine decodes through miniaudio (`Waylith.Audio.MiniAudio`), so 16-bit PCM at any of our rates is fine
  (the shipped Parry clips are 44.1 kHz mono, the Tsunami roar 32 kHz stereo).
- **Mod clips keep their channels and are not normalised.** `AudioClip.LoadFromFile` passes
  `importedByUnity = ImportDefaults.IsOfficial(path)`; force-to-mono and the import normalise gain apply only to
  official content. A stereo file from a mod plays in stereo.
- **Streaming threshold: 2,097,152 bytes of decoded 16-bit PCM** (`MiniAudioBackend.ModStreamingThresholdBytes`;
  decoded size = frames x channels x 2). Below it a clip sits in memory; above it every voice streams from disk.
  In memory: mono 32 kHz up to 32.7 s, stereo 32 kHz up to 16.4 s, stereo 44.1 kHz up to 11.9 s. Keep loops under
  these; all samples here are (the largest, WhisperBed, is 1.02 MB).
- `AudioGrain_Clip` = one file; `AudioGrain_Folder` = every clip **under** a path, subfolders included
  (`ModContentHolder.GetAllUnderPath`), so give each SoundDef its own leaf folder. A missing clip logs
  "Grain couldn't resolve: Clip not found at ..." and a SoundDef with no grains logs "has no resolvedGrains".

### 4.2 `SoundDef` and `SubSoundDef` fields, with their defaults

`SoundDef`: `sustain` false; `context` Any (`MapOnly` = only while a map is drawn; `WorldOnly`); `maxVoices` 4;
`maxSimultaneous` 3; `priorityMode` PrioritizeNewest (`PrioritizeExisting`, `PrioritizeNearest`); `slot` "";
`sustainStartSound`, `sustainStopSound`, `sustainFadeoutStartSound`; `sustainFadeoutTime` 0; `subSounds`.

`SubSoundDef`: `onCamera` false; `muteWhenPaused` false; `tempoAffectedByGameSpeed` false; `grains`;
`volumeRange` **50~50**; `pitchRange` 1~1; `distRange` **25~70**; `repeatMode` **NeverLastHalf** (`Any`,
`NeverTwice`); `paramMappings`; `filters`; `startDelayRange` 0; `gameSpeedRange` 0~999; `sustainLoop` **true**;
`sustainLoopDurationRange` 9999; `sustainIntervalRange` 0; `sustainAttack` 0; `sustainSkipFirstAttack` **true**;
`sustainRelease` 0; `randomStartPoint` false; `canVacuumDampen` true.

### 4.3 Semantics that matter

- **Volume.** `volumeRange` is 0..100 and is divided by 100. Final volume = `volumeRange/100` x
  `SoundInfo.volumeFactor` x any mapped-parameter multipliers x the player's game-volume preference. Our files are
  normalised to -1 dBFS, so the number is the whole story. For scale: vanilla creature calls use **10~25**
  (Devourer call 10~18, attack 20~25), the Apocriton ambience 90 with a 5~20 range, Open Seas' own boss sounds
  55~100 on camera.
- **`onCamera` true**: not positional (`spatialBlend` 0), same volume wherever the camera is. Stereo files only
  make sense here. Use for stingers, map-wide events, whisper beds, anything "in your head".
- **`onCamera` false (positional)**: the source sits at the maker's cell at altitude 0, `spatialBlend` 1,
  **linear rolloff** (`rolloffMode` 1) from `distRange.min` (full volume inside it) to `distRange.max` (silent
  beyond). The listener is the camera, and the camera's own height counts: it rides at **15 (zoomed in) to 65
  (zoomed out)** above the map (`CameraDriver.ApplyPositionToGameObject`). So a sound with `distRange` 0~50 is
  silent at full zoom-out even directly under the camera, and heard to about 48 cells sideways when zoomed in.
  That is how vanilla creatures behave. If a sound must reach the zoomed-out player, give it a max of 80+ or
  play it on camera. Keep positional clips mono.
- **Other maps.** A positional sound whose maker is on a map that is not the current one is dropped
  (`SoundDefHelper.CorrectContextNow`). An on-camera `SoundInfo` has no map, so on-camera sounds play whatever map
  is shown: guard them with `Find.CurrentMap == map`, or use `PlayOneShotOnCamera(def, map)` which does it.
- **`repeatMode`.** `NeverTwice`: never the same grain twice running. `NeverLastHalf` (default): never one of the
  last half of the grains played. With one grain neither does anything.
- **Voice limits, one-shots.** A new one-shot is refused while `maxSimultaneous x subSounds.Count` samples of the
  def are playing; when more than `maxVoices` are playing the least important one is stopped (by `priorityMode`).
  For a creature call, `maxVoices` 2 keeps a pack from becoming a wall.
- **Voice limits, sustainers.** Only the `maxVoices` sustainers of a def nearest the camera are audible; the rest
  are faded to zero but keep running (`SustainerManager.UpdateAllSustainerScopes`).
- **`gameSpeedRange`** gates one-shots by game speed (vanilla footfall-like sounds use `<gameSpeedRange>1</gameSpeedRange>`
  so they vanish at speed 2+). `muteWhenPaused` silences while paused. `tempoAffectedByGameSpeed` multiplies pitch
  by the tick rate.
- **Sustainers run on real time**, not ticks: loop durations, intervals, attack, release and fade-out are seconds
  of `Time.realtimeSinceStartup`.

### 4.4 Sustainers: the two modes

`<sustain>true</sustain>` makes the def a sustainer (playing it as a one-shot logs an error, and vice versa).

1. **Loop** (`sustainLoop` true, the default): one grain is started with `AudioSource.loop = true` and runs until
   the sustainer ends. The file must loop seamlessly (`-Loop`, `Loopify`, `LoopOf`, `WrapTail`, `ChewLoop`).
   `sustainAttack` fades it in (set `sustainSkipFirstAttack` false or the first start is abrupt);
   `sustainFadeoutTime` on the def fades it out after `End()`. `randomStartPoint` starts each instance somewhere
   else in the file. With `sustainLoopDurationRange` set (e.g. 5~5) plus `sustainAttack`/`sustainRelease` and a
   negative `sustainIntervalRange`, successive loops of different grains cross-fade (vanilla
   `Pawn_SelfResurrection`).
2. **Granular** (`sustainLoop` false): grains are played one after another; the next starts at the end of the
   current one plus a random `sustainIntervalRange` (negative = overlap, minimum 10 ms). This needs no seamless
   file and never sounds looped: footsteps, drips, clicks, single bites (vanilla `Pawn_Fleshbeast_Bulbfreak_Moving`:
   interval 0.5~2, `NeverTwice`).

A sustainer whose maker is a Thing **follows it** every frame (`UpdateRootObjectPosition` uses `DrawPos`).
`MaintenanceType`: `None` (runs until `End()`), `PerTick` (must be `Maintain()`ed every tick or it ends itself),
`PerTickRare` (within 250 ticks), `PerFrame`.

### 4.5 XML patterns (this mod's style)

Positional one-shot with variants (a creature call):

```xml
<SoundDef>
  <defName>OS_Anom_Lurker_Call</defName>
  <context>MapOnly</context>
  <maxVoices>2</maxVoices>
  <subSounds>
    <li>
      <grains>
        <li Class="AudioGrain_Folder"><clipFolderPath>OpenSeas/Anomalies/Lurker/Call</clipFolderPath></li>
      </grains>
      <volumeRange><min>16</min><max>24</max></volumeRange>
      <pitchRange><min>0.94</min><max>1.06</max></pitchRange>
      <distRange><min>6</min><max>55</max></distRange>
      <repeatMode>NeverTwice</repeatMode>
    </li>
  </subSounds>
</SoundDef>
```

On-camera stinger (stereo allowed, no `distRange`):

```xml
<SoundDef>
  <defName>OS_Anom_Lurker_Sting</defName>
  <context>MapOnly</context>
  <maxVoices>1</maxVoices>
  <subSounds>
    <li>
      <onCamera>true</onCamera>
      <grains>
        <li Class="AudioGrain_Clip"><clipPath>OpenSeas/Anomalies/Lurker/Sting/Sting</clipPath></li>
      </grains>
      <volumeRange><min>55</min><max>60</max></volumeRange>
    </li>
  </subSounds>
</SoundDef>
```

**A looping ambient attached to a pawn.** The SoundDef:

```xml
<SoundDef>
  <defName>OS_Anom_Lurker_Ambience</defName>
  <sustain>true</sustain>
  <context>MapOnly</context>
  <maxVoices>2</maxVoices>
  <priorityMode>PrioritizeNearest</priorityMode>
  <sustainFadeoutTime>0.6</sustainFadeoutTime>
  <subSounds>
    <li>
      <muteWhenPaused>true</muteWhenPaused>
      <grains>
        <li Class="AudioGrain_Clip"><clipPath>OpenSeas/Anomalies/Lurker/Ambience/AmbienceLoop</clipPath></li>
      </grains>
      <volumeRange><min>10</min><max>10</max></volumeRange>
      <distRange><min>3</min><max>22</max></distRange>
      <sustainAttack>0.4</sustainAttack>
      <sustainSkipFirstAttack>false</sustainSkipFirstAttack>
      <randomStartPoint>true</randomStartPoint>
    </li>
  </subSounds>
</SoundDef>
```

and the attachment, which is one line on the **race** (not on a life stage), no C# needed:

```xml
<ThingDef ParentName="BasePawn">
  <race>
    <soundAmbience>OS_Anom_Lurker_Ambience</soundAmbience>   <!-- loops for as long as the pawn is spawned and not fogged -->
    <soundMoving>OS_Anom_Lurker_Moving</soundMoving>         <!-- only while pather.Moving -->
  </race>
</ThingDef>
```

`Pawn.Tick` **[IL]** does exactly this each tick while the pawn is spawned and its cell is not fogged: if
`race.soundAmbience` is set and `sustainerAmbient` is null or ended, `TrySpawnSustainer(SoundInfo.InMap(pawn,
MaintenanceType.PerTick))`; then `Maintain()`. The same for `soundMoving` while `pather.Moving`. Because the
maintenance is per tick, the loop fades out by itself (over `sustainFadeoutTime`) the moment the pawn despawns,
dies, enters fog, or stops moving. Vanilla users: `Pawn_Mech_Apocriton_Ambience` (loop), Bulbfreak and Dreadmeld
`soundMoving` (granular). `LifeStageAge.soundAmbience` exists as a field but **nothing reads it**: use the race
field.

Granular movement sound (`soundMoving`):

```xml
<SoundDef>
  <defName>OS_Anom_Lurker_Moving</defName>
  <sustain>true</sustain>
  <context>MapOnly</context>
  <maxVoices>4</maxVoices>
  <priorityMode>PrioritizeNearest</priorityMode>
  <subSounds>
    <li>
      <muteWhenPaused>true</muteWhenPaused>
      <grains>
        <li Class="AudioGrain_Folder"><clipFolderPath>OpenSeas/Anomalies/Lurker/Step</clipFolderPath></li>
      </grains>
      <volumeRange><min>8</min><max>12</max></volumeRange>
      <pitchRange><min>0.94</min><max>1.06</max></pitchRange>
      <distRange><min>4</min><max>30</max></distRange>
      <sustainLoop>false</sustainLoop>
      <sustainIntervalRange><min>0.25</min><max>0.45</max></sustainIntervalRange>
      <repeatMode>NeverTwice</repeatMode>
    </li>
  </subSounds>
</SoundDef>
```

Ambient on a **building** (the vault, a containment device, an object anomaly): a comp, no C#. The thing must
tick (`<tickerType>Normal</tickerType>`).

```xml
<comps>
  <li Class="CompProperties_AmbientSound">
    <sound>OS_Anom_Vault_Drips</sound>
    <!-- optional: <disabledOnUnpowered>true</disabledOnUnpowered> -->
  </li>
</comps>
```

A value driven from C# (an eater that gets louder as it feeds, a muffle that opens as something surfaces): the
simple way is `sustainer.info.volumeFactor = x` each tick (vanilla does this for the tornado and the obelisks).
For pitch or a filter, map a named parameter:

```xml
<paramMappings>
  <li>
    <inParam Class="SoundParamSource_External"><inParamName>Depth</inParamName><defaultValue>0</defaultValue></inParam>
    <outParam Class="SoundParamTarget_PropertyLowPass"><filterProperty>Cutoff</filterProperty></outParam>
    <paramUpdateMode>Constant</paramUpdateMode>
    <curve><points><li>(0,9000)</li><li>(1,500)</li></points></curve>
  </li>
</paramMappings>
```

(the subSound also needs a `<filters><li Class="SoundFilterLowPass">...</li></filters>` entry for a filter target;
copy the structure from `Data\Core\Defs\SoundDefs\Building_Sustainers_Ambiences.xml`, lines 325-370). For a
`SoundParamTarget_Volume` the curve's output is a plain multiplier on the volume.

`New-OsSoundDefXml` prints all four SoundDef shapes above; section 8 shows the calls.

---

## 5. Playing from C# (C# 5, soft-failing, the way Open Seas already does)

```csharp
using Verse; using Verse.Sound; using RimWorld;

// positional one-shot at a cell (Parry.cs does this)
SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Anom_Lurker_Call");
if (sd != null) sd.PlayOneShot(new TargetInfo(cell, map));        // SoundInfo converts implicitly from TargetInfo and from Thing
if (sd != null) sd.PlayOneShot(pawn);                             // at the pawn's position (not following it)

// the same, quieter and lower
SoundInfo info = SoundInfo.InMap(new TargetInfo(cell, map), MaintenanceType.None);
info.volumeFactor = 0.6f; info.pitchFactor = 0.85f;               // pitchFactor must be > 0.0001
sd.PlayOneShot(info);

// on camera (Leviathan.cs / Tsunami.cs do this); the def must have an onCamera subSound
if (sd != null) sd.PlayOneShotOnCamera(map);                      // silent unless map is the map being shown
SoundInfo cam = SoundInfo.OnCamera(MaintenanceType.None); cam.volumeFactor = v; sd.PlayOneShot(cam);   // guard with Find.CurrentMap == map yourself

// a sustainer owned by your own code
Sustainer chew;                                                   // a field; never saved
void TickChewing(Pawn eater, float intensity)
{
    if (chew == null || chew.Ended)
    {
        SoundDef def = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Anom_Gnawer_Chew");
        if (def == null) return;
        chew = def.TrySpawnSustainer(SoundInfo.InMap(eater, MaintenanceType.PerTick));   // follows the pawn
        if (chew == null) return;
    }
    chew.info.volumeFactor = intensity;                           // live volume
    chew.Maintain();                                              // every tick, or it ends itself
}
// to stop at once: if (chew != null && !chew.Ended) chew.End();   (fades over sustainFadeoutTime)
```

Signatures **[IL]**: `SoundStarter.PlayOneShot(this SoundDef, SoundInfo)`, `PlayOneShotOnCamera(this SoundDef, Map
onlyThisMap = null)`, `TrySpawnSustainer(this SoundDef, SoundInfo) : Sustainer`; `SoundInfo.InMap(TargetInfo,
MaintenanceType)`, `SoundInfo.OnCamera(MaintenanceType)`, fields `volumeFactor`, `pitchFactor`,
`SetParameter(string, float)`; `Sustainer.Maintain()`, `.End()`, `.Ended`, public field `info`.

Things that bite:

- All of these silently do nothing off the main thread.
- `PlayOneShot` on a `sustain` def, or `TrySpawnSustainer` on a non-sustain def, logs an error. A null def logs an
  error too: always `GetNamedSilentFail` and null-check, so a missing XML never breaks a tick.
- `TrySpawnSustainer` returns null for a destroyed Thing. `Maintain()` on an ended sustainer logs an error: check
  `Ended` first.
- With `MaintenanceType.None` nobody ends the sustainer for you. Prefer `PerTick` plus `Maintain()` from the
  owner's tick: it cleans itself up when the owner stops ticking.
- Sustainers are not saved. Recreate lazily (the `null || Ended` test above) rather than in `ExposeData`.
- A count that changes at run time (the bell that tolls one more stroke each night): ship ONE stroke and play it N
  times from a tick counter, about 2.2 s (132 ticks at speed 1) apart. Real time is not tick time: at speed 3 the
  strokes arrive three times as fast, so either count in real seconds (`Time.realtimeSinceStartup` from a
  `GameComponent.GameComponentUpdate`) or accept it.
- **As Above, So Below II bands.** Levels are bands of one tall map, so a positional sound in another band is
  simply far away and unheard, which is usually right. For a sound that belongs to the sea and should be heard by
  a player looking at another level, either play it on camera or place it with `Bands.ToSurface(map, cell)`
  (`Source\Bands.cs`). Decide per anomaly; see open question 3.
- Loud on-camera events can duck the fight music the way the leviathan does: `FightMusic.Duck(0.55f)`.

---

## 6. The pawn sound hooks **[IL]**

Life-stage fields (`Verse.LifeStageAge`): `soundCall`, `soundAngry`, `soundWounded`, `soundDeath`, `soundAttack`
(and the unused `soundAmbience`). Race fields (`RaceProperties`): `soundAmbience`, `soundMoving`,
`soundMeleeHitPawn`, `soundMeleeHitBuilding`, `soundMeleeMiss`, `soundMeleeDodge`, `soundEating`,
`soundCallIntervalRange` (default 2000~4000 ticks), `soundCallIntervalFriendlyFactor` (1),
`soundCallIntervalAggressiveFactor` (0.25). `LifeStageDef`: `soundAttackChance`, `voxPitch`, `voxVolume`.

```xml
<race>
  <soundCallIntervalRange>300~700</soundCallIntervalRange>          <!-- a taunter talks often -->
  <soundCallIntervalAggressiveFactor>0.3</soundCallIntervalAggressiveFactor>
  <soundAmbience>OS_Anom_Lurker_Ambience</soundAmbience>
  <soundMoving>OS_Anom_Lurker_Moving</soundMoving>
  <soundMeleeHitPawn>Pawn_Melee_SmallScratch_HitPawn</soundMeleeHitPawn>
  <soundMeleeHitBuilding>Pawn_Melee_SmallScratch_HitBuilding</soundMeleeHitBuilding>
  <soundMeleeMiss>Pawn_Melee_SmallScratch_Miss</soundMeleeMiss>
  <soundMeleeDodge>Pawn_MeleeDodge</soundMeleeDodge>
  <lifeStageAges>
    <li>
      <def>EntityFullyFormed</def>
      <soundCall>OS_Anom_Lurker_Call</soundCall>
      <soundAngry>OS_Anom_Lurker_Angry</soundAngry>
      <soundWounded>OS_Anom_Lurker_Wounded</soundWounded>
      <soundDeath>OS_Anom_Lurker_Death</soundDeath>
      <soundAttack>OS_Anom_Lurker_Attack</soundAttack>
    </li>
  </lifeStageAges>
</race>
```

When each fires:

| Hook | Fires when | Notes |
|---|---|---|
| `soundCall` | `Pawn_CallTracker` timer (every `soundCallIntervalRange` ticks, x friendly factor for player pawns) and the pawn is NOT aggressive | Played at volume x 0.25 at game speed 3 and above. **Skipped unless** the pawn is spawned, within the camera's view rect + 10 cells, not downed, awake, not psychically invisible, and its cell is not fogged |
| `soundAngry` | The same timer while the pawn is aggressive (in an aggro mental state, or has a spawned enemy target engaged within the last 360 ticks, or is doing `AttackMelee`); also 0..120 ticks after entering an aggro state, and with 50% chance 0..20 ticks after a melee attack | Interval x `soundCallIntervalAggressiveFactor`. Same visibility conditions. Full volume at any speed |
| `soundWounded` | `DamageWorker_AddInjury.PlayWoundedVoiceSound`: damage that counts as external violence, pawn not dead, spawned | Every qualifying hit: keep it short and give it `maxVoices` 2 |
| `soundDeath` | `Pawn.DoKillSideEffects` | |
| `soundAttack` | `Pawn.Notify_UsedVerb`, with probability `LifeStageDef.soundAttackChance` of the pawn's current life stage | Check the value on the life stage def you use; a stage with chance 0 never plays it |
| `soundMeleeHitPawn` etc. | `Verb_MeleeAttack` on hit / miss / dodge | Race-level; a tool or weapon sound overrides |
| `soundEating` | While a non-humanlike pawn runs an ingest job | Only for pawns that eat through the normal job; an anomaly that "eats" by its own code needs its own sustainer (section 5) |

All life-stage sounds go through `LifeStageUtility.PlayNearestLifestageSound`: positional at the pawn's held
position, pitch x `voxPitch`, volume x `voxVolume`, and if the current stage lacks the sound it walks UP to the
next stage that has one.

**A pawn only has a call tracker if `race.intelligence` is `Animal` or `ToolUser`**
(`PawnComponentsUtility.AddComponentsForSpawn`). A `Humanlike` entity never makes `soundCall`/`soundAngry` on its
own; wounded, death and attack still work.

Consequences for the design: a **stalker that taunts while unseen** cannot use `soundCall` (it is skipped when
invisible, fogged or off screen): play the taunt from the entity's own comp, positioned near the victim or on
camera. A **loud eater** is `soundAmbience` (always) or a code-owned sustainer (only while eating) rather than
`soundEating`.

---

## 7. Layout and naming

```
Mods\OpenSeas\
  Source\AudioGen\AnomalyToolkit.ps1, AnomalySelfTest.ps1, AnomalyDemo.ps1
  Source\AudioGen\Anomalies\<Name>.ps1             one recipe script per anomaly (proposed; dot-sources ..\AnomalyToolkit.ps1)
  Sounds\OpenSeas\Anomalies\<Name>\<Sound>\<Sound>1.wav ...   output; one leaf folder per SoundDef
  Defs\Anomalies\Sounds_<Name>.xml                 SoundDefs (folder name is the implementer's choice)
```

SoundDef names: `OS_Anom_<Name>_<Sound>` (the mod's existing prefix is `OS_`). Variants are numbered from 1; a
single file has no number. Loops carry `Loop` in the file name so `Show-OsReport` tests them as loops.

The SoundDefs need no `MayRequire`: they have no dependency on Anomaly. The race XML that references them does
(see `anomaly-entities.md`). A SoundDef is harmless when its user is absent.

Size budget: a fully voiced creature (call x3, angry x3, wounded x3, death x2, attack x3, steps x4, one loop, one
sting) is **20 files, 3.4 MB [measured]**. Twenty-one anomalies at that rate is about 70 MB, but a third of the
seeds are a sound, a tide or an absence and need two to five files each: expect 30 to 45 MB in `Sounds\`.

---

## 8. Recipe: how to voice one anomaly

1. **Write the creature down in four numbers before any sound**: the pitch of its voice (`f0`), the size of its
   throat (`scale`), where it is heard (`Space` preset), and one signature block nobody else uses (a click rate, a
   bell pitch, a rattle). Use the same four in every sound it makes. This is what makes 3 calls, 3 growls and a
   death rattle sound like ONE thing, and what keeps 21 anomalies apart.
2. **List the hooks it needs** from section 6 and how each is triggered (life stage, race sustainer, or code).
3. **Write `Source\AudioGen\Anomalies\<Name>.ps1`**: one `New-OsVariants` per sound, each with an `-Expect` that
   states what the sound is supposed to be.
4. **Run it. Read the table.** Fix whatever fails; a failure is either a broken sound or an expectation that was a
   guess (then correct the guess, and say why in a comment).
5. **Paste the SoundDefs** it prints, reference them from the race XML.
6. **Listen in game** (dev mode: Debug actions -> "Play sound..." lists every SoundDef; the SoundDef editor can
   audition a sustainer). Adjust `volumeRange` in XML, not the files.

The script below was run exactly as shown (toolkit one folder up) **[measured: 20 files, all pass, 4.7 s]**.
"Lurker" is a placeholder name, not one of the 21.

```powershell
# Voices ONE anomaly (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Lurker.ps1 [-Out <Sounds\OpenSeas\Anomalies\Lurker>]
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Sounds\OpenSeas\Anomalies\Lurker'))
$ErrorActionPreference = 'Stop'
. (Join-Path $PSScriptRoot '..\AnomalyToolkit.ps1')
$all = New-Object System.Collections.Generic.List[object]
$seed = 31000                                   # one base seed per anomaly; never reuse another creature's

# The creature's identity: decide these ONCE and use them in every sound it makes.
$f0 = 142                                       # the pitch of its voice
$throat = 0.88                                  # formant scale: a slightly-too-large mouth
$space = 'fog'                                  # where it is heard

Use-OsRate 32000
# soundCall: the taunt. Three styles = three variants.
$all.AddRange(@(New-OsVariants -Dir "$Out\Call" -Name 'Call' -Count 3 -Seed ($seed + 100) -Recipe {
            param($rng, $i)
            , [Snd]::Space([Vox]::Taunt($rng, $i - 1, $rng.Vary($f0, 0.06), $throat), $space)
        } -Expect @{ MinSec = 1; MaxSec = 6; MinPitch = 80; MaxPitch = 400; MinVoicing = 0.5 }))

# soundAngry: the mask drops - a growl with chitter breaking through it.
$all.AddRange(@(New-OsVariants -Dir "$Out\Angry" -Name 'Angry' -Count 3 -Seed ($seed + 200) -Recipe {
            param($rng, $i)
            $sec = $rng.Range(1.3, 1.9)
            $m = New-Object Mixer
            $m.Add([Vox]::Growl($rng, $sec, $f0 * 0.4, $throat * 0.85), 0, 1.0)
            $m.Add([Snd]::HP([Bug]::Chitter($rng, $sec * 0.7, 3400, 2.0), 1500, 0.7), $sec * 0.25, 0.35)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 1; MaxSec = 4; MinLow = 0.1; MaxRolloff = 3000 }))

# soundWounded: a short shriek, cut off.
$all.AddRange(@(New-OsVariants -Dir "$Out\Wounded" -Name 'Wounded' -Count 3 -Seed ($seed + 300) -Recipe {
            param($rng, $i)
            , [Snd]::Space([Vox]::Scream($rng, $rng.Range(0.45, 0.7), $f0 * 1.6, $f0 * $rng.Range(3.2, 4.2), $throat), $space)
        } -Expect @{ MinSec = 0.3; MaxSec = 2.5; MinPitch = 250; MinRolloff = 500 }))

# soundDeath: the scream runs down into a wet rattle.
$all.AddRange(@(New-OsVariants -Dir "$Out\Death" -Name 'Death' -Count 2 -Seed ($seed + 400) -Recipe {
            param($rng, $i)
            $scream = [Vox]::Scream($rng, 1.2, $f0 * 2.4, $f0 * 3.4, $throat)
            $down = [Snd]::ResampleF($scream, [Snd]::Curve([Snd]::Sec($scream), 0, 1.0, 0.4, 1.0, 1, 0.55))   # pitch sags as it dies
            $m = New-Object Mixer
            $m.Add($down, 0, 1.0)
            $m.Add([Bug]::Rattle($rng, 1.4, 600), [Snd]::Sec($down) - 0.5, 0.5)
            $m.Add([Sea]::Gurgle($rng, 1.2, 0.8), [Snd]::Sec($down) - 0.2, 0.3)
            , [Snd]::Space($m.Render(), $space)
        } -Expect @{ MinSec = 2; MaxSec = 6 }))

# soundAttack: lunge - an intake of breath, the snap of the jaw, a wet bite.
$all.AddRange(@(New-OsVariants -Dir "$Out\Attack" -Name 'Attack' -Count 3 -Seed ($seed + 500) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Vox]::Breath($rng, 0.22, $throat, $true), 0, 0.5)
            $m.Add([Wet]::Bite($rng, 1.4, 0.8), 0.2, 1.0)
            $m.Add([Vox]::Growl($rng, 0.5, $f0 * 0.45, $throat * 0.85), 0.15, 0.6)
            , $m.Render()
        } -Expect @{ MinSec = 0.3; MaxSec = 1.5; MinOnsets = 1 }))

# race soundMoving: single wet footfalls for a granular sustainer (sustainLoop false).
$all.AddRange(@(New-OsVariants -Dir "$Out\Step" -Name 'Step' -Count 4 -Seed ($seed + 600) -Recipe {
            param($rng, $i)
            , [Wet]::Footstep($rng, 1.2, 1.0)
        } -Expect @{ MinSec = 0.15; MaxSec = 1; MinLow = 0.2 } -Save @{ RmsDb = -20 }))

# race soundAmbience: a seamless loop that follows it everywhere - breathing through water.
$all.AddRange(@(New-OsVariants -Dir "$Out\Ambience" -Name 'AmbienceLoop' -Count 1 -Seed ($seed + 700) -Loop -Recipe {
            param($rng, $i)
            $len = 6.0; $m = New-Object Mixer; $t = 0.0
            while ($t -lt $len) {                                     # in ... out ... in ... out, never quite regular
                $m.Add([Vox]::Breath($rng, 1.0, $throat, $true), $t, 0.6)
                $m.Add([Vox]::Breath($rng, 1.5, $throat, $false), $t + 1.1, 1.0)
                $t += $rng.Range(2.8, 3.2)
            }
            $bed = [Snd]::Mul([Sea]::Gurgle($rng, $len + 2, 0.5), 0.25)
            , [Snd]::Add([Snd]::WrapTail($m.Render(), $len), [Snd]::LoopOf($bed, 0.5, $len, 1.0))
        } -Expect @{ MinSec = 5.9; MaxSec = 6.1; MinActive = 0.8 } -Save @{ RmsDb = -24 }))

# The arrival sting: stereo, played on camera when the letter arrives.
$all.AddRange(@(New-OsVariants -Dir "$Out\Sting" -Name 'Sting' -Count 1 -Seed ($seed + 800) -Recipe {
            param($rng, $i)
            $m = New-Object Mixer
            $m.Add([Sea]::Rumble($rng, 5, 36, 1.9), 0, 0.6)
            $m.Add([Snd]::Reverse([Bell]::Strike($rng, 180, 2.5, 0.6)), 0.2, 0.4)       # a bell played backwards swells INTO the hit
            $m.Add([Vox]::Taunt($rng, 1, $f0, $throat), 2.6, 0.8)
            $mono = [Snd]::Mul($m.Render(), [Snd]::Swell($m.Length, 1.0, 1.5))
            [Snd]::ReverbFdnStereo($mono, 0.35, 3.0, 3000, 0.02, 1.8)                   # returns left, right
        } -Expect @{ MinSec = 4; MaxSec = 12; MaxCorr = 0.95 }))

$all | Format-Table File, Ok, Sec, Rate, Ch, PeakDb, RmsDb, Rolloff, Pitch, Voicing, Onsets, Problems -AutoSize | Out-String -Width 200
if (@($all | Where-Object { -not $_.Ok }).Count -gt 0) { Write-Warning 'some files failed their checks'; exit 1 }

# Paste into Defs\Anomalies\Sounds_Lurker.xml (inside <Defs>):
New-OsSoundDefXml -DefName OS_Anom_Lurker_Call -ClipFolder OpenSeas/Anomalies/Lurker/Call -Volume 16, 24 -Dist 6, 55
New-OsSoundDefXml -DefName OS_Anom_Lurker_Angry -ClipFolder OpenSeas/Anomalies/Lurker/Angry -Volume 20, 28 -Dist 6, 55
New-OsSoundDefXml -DefName OS_Anom_Lurker_Wounded -ClipFolder OpenSeas/Anomalies/Lurker/Wounded -Volume 18, 26 -Dist 6, 55
New-OsSoundDefXml -DefName OS_Anom_Lurker_Death -ClipFolder OpenSeas/Anomalies/Lurker/Death -Volume 22, 30 -Dist 8, 60
New-OsSoundDefXml -DefName OS_Anom_Lurker_Attack -ClipFolder OpenSeas/Anomalies/Lurker/Attack -Volume 20, 28 -Dist 6, 50
New-OsSoundDefXml -DefName OS_Anom_Lurker_Moving -ClipFolder OpenSeas/Anomalies/Lurker/Step -Sustain -Interval 0.25, 0.45 -Volume 8, 12 -Dist 4, 30 -MaxVoices 4
New-OsSoundDefXml -DefName OS_Anom_Lurker_Ambience -Clips OpenSeas/Anomalies/Lurker/Ambience/AmbienceLoop -Sustain -RandomStart -Volume 10 -Dist 3, 22 -Pitch 1, 1
New-OsSoundDefXml -DefName OS_Anom_Lurker_Sting -Clips OpenSeas/Anomalies/Lurker/Sting/Sting -OnCamera -Volume 55, 60 -Pitch 1, 1 -MaxVoices 1
```

Running it found two things worth knowing in advance: a first guess of "a shriek has its energy above 800 Hz" was
wrong for one variant (664 Hz), and the stereo sting had a 1.7 s dead tail until the toolkit learned to trim
stereo files. That is the loop working as intended: state the intent, let the numbers argue.

### Which blocks for which kind of horror

| The thing | Start from | Then |
|---|---|---|
| Sentient stalker that taunts | `Vox.Taunt` (3 styles), `Vox.Chuckle`, `Vox.Utter` for custom "phrases" | Keep f0 110..180 and scale 0.85..0.95: close enough to human to be wrong. `Space 'fog'`. Play it from code near the victim, quietly (volume 10..16) |
| It mimics a child | `Vox.ChildHum`, `Vox.Chuckle(f0 320, scale 1.25)` | `Space 'vault'` or `'hull'`: a child's hum in a metal room |
| Super loud aggressive eater | `Wet.ChewLoop(size 1.5..3, bone 0.5+, snarl 0.5+)`, `-Save @{ RmsDb = -17 }` | Sustainer on the pawn, volume 30..45, `distRange` max 70+ so it carries. One-shots `Wet.Tear`, `Wet.Crunch`, `Wet.Gulp` for kills |
| Something that counts you | `Bug.ClickTrain` with a slow steady rate under `Bug.Chitter` | `Use-OsRate 44100`, `Space 'open'` (not `'fog'`: it removes the chitin) |
| Vast and far below | `Vox.Moan(f0 55..75, scale 0.6)` + `Sea.Rumble(f0/2)` | `Snd.Underwater(depth 0.8)`, `Use-OsRate 22050`, on camera |
| A bell under the water | `Bell.Drowned` (one stroke), `Bell.Toll` for a fixed count | One stroke per file; count from C# |
| A sound far out at sea ("a cathedral door") | `Bell.Gong(hz 60..90)` through `Snd.LP(…, 400)` and `Space 'abyss'` | On camera, volume 40..60, long |
| Concussive snap | `Sea.Snap(size 2..4)` | Peaky by nature (crest 26 dB): give it volume 40+, or master with `-RmsDb -20` |
| A reef that sounds like frying | `Sea.Crackle` looped | Sustainer on the object, volume 8..15 |
| A second heartbeat | `Wet.Heartbeat` x2 at different rates | On camera, tied to a hediff; see the sub-bass warning in section 10 |
| Whispering fog | `Vox.Whisper` x3 per side + one centre voice, `Loopify` | Stereo on-camera sustainer, RMS -22 |
| What the listening post hears | `Sea.Hiss` loop + rare `Sea.Sonar`, `Sea.Whale(style 2)` | A building's `CompProperties_AmbientSound` |
| It breaches | `Sea.Breach(rng, anyVoice, size)` | `Space 'open'` |
| Silence as the threat | No file: end the map's ambient sustainers / duck music from C# | A design decision, not an audio one |

Tricks that reliably read as "wrong": the octave-down shadow voice (`Taunt` has it built in; for anything else
`Snd.Layer(x, Snd.Resample(x, 0.5), 0.03, 0.4)` after cutting to length); `Snd.Reverse` on a bell or a voice so it
swells INTO its attack; `ResampleF` with a falling curve to make any sound sag as it ends; `Shape` on a non-voice
source (chewing with vowels); `RingMod` at 30..70 Hz on a voice for a gargle; one variant in three that stops
half a second early.

---

## 9. Level guide (start here, then tune in game)

| Use | `volumeRange` | `distRange` | Master |
|---|---|---|---|
| Creature call, wounded, attack (positional) | 14~28 | 5~55 | peak (default) |
| Death, breach (positional, meant to be noticed) | 22~35 | 8~70 | peak |
| Footsteps, drips (granular sustainer) | 6~12 | 4~30 | `-RmsDb -20` so the set is even |
| Pawn ambience loop | 8~14 | 3~25 | loop, RMS -24 |
| The loud eater's loop | 30~45 | 6~75 | loop, RMS -17 |
| Building / vault ambience | 8~15 | 5~30 | loop, RMS -22..-26 |
| On-camera bed (whispers, rumble) | 12~25 | none | loop, RMS -20..-22 |
| On-camera stinger, map-wide event | 50~70 | none | peak |
| Boss-scale (matches the leviathan) | 85~100 | none | peak |

---

## 10. Easy, hard, and at risk

**Easy (minutes each):** anything composed from existing blocks; 2 to 4 variants; a new space; loops; SoundDefs;
attaching sounds to pawns and buildings by XML alone; live volume from C#.

**Moderate:** a new generator (30 to 60 lines of C# 5 against the cached library); a custom "phrase" for a
specific creature with `Vox.Utter`; a sound that reacts to a game value through `paramMappings`.

**Hard or out of reach:**
- **Real words, or recognisably imitating a specific colonist's voice.** The formant model does vowels and a few
  consonant-like onsets; it will not say a name. "Mimicry" here means the melody and rhythm of speech, not speech.
- **Photoreal animal or water recordings.** Everything is synthetic and will sound synthetic next to vanilla's
  recorded audio. That suits things that should not exist; it does not suit a seagull.
- **Judging by ear.** Not possible here at all.
- **Per-ear spatial tricks** (a voice that is always behind you): the game's positional model is distance plus
  pan from a top-down camera.

**Samples most worth a listen before anyone builds on them:**
1. `Taunt1..3`: the centrepiece and the least checkable. Numbers say voiced, human-pitched, formant-shaped; ears
   must say whether it is a taunt.
2. `ChuckleDeep`, `Growl`: low voicing (0.34..0.38) by design; may read as noise rather than a throat.
3. `SecondPulse`, `RumbleLoop`, `GurgleLoop`: 85% of the energy is below 80 Hz (strongest lines 23 to 41 Hz).
   Correct on headphones or a subwoofer, **nearly silent on laptop speakers**. If the user plays on small
   speakers, raise `Distort` drive or layer `Snd.HarmF` an octave up.
4. `CavitationSnap`: crest factor 26 dB. Loud for an instant, quiet on average.
5. `EaterChewLoop1..3`: 5.7 to 7.1 s loops; if the repetition is noticeable, switch to a granular sustainer of
   single `Wet.Bite` / `Wet.Tear` / `Wet.Gulp` grains, which never repeats.

---

## 11. Open questions

1. Has the user listened to the samples? The pipeline is proven numerically; the aesthetic verdict (above all on
   the taunt) is theirs, and it should steer the palette before 21 anomalies are voiced.
2. What does the user listen on? Sub-bass content (heartbeat, rumble, deep moan) needs harmonics added for small
   speakers.
3. As Above, So Below II: should a sea anomaly be heard by a player looking at another level? (On camera or
   `Bands.ToSurface` if yes; plain positional if no.)
4. Is the audio listener really on the camera object in Waylith? Vanilla puts it there and every `distRange` in
   the game's data assumes it; the stubs were not traced to confirm. A positional test sound at two zoom levels
   settles it in one minute.
5. How many of the 21 are creatures with the full hook set, and how many are "a sound, a tide, an absence"? It
   sets the size of `Sounds\` (30 to 70 MB) and the amount of work.
6. Should the three older generators (`ParryAudio.ps1`, `TsunamiAudio.ps1`, `LeviathanAudio.cs`) be ported to the
   toolkit for one pipeline, or left alone because they work?
