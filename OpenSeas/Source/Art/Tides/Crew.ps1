# Paints the Crew's three suits so the player can tell them apart at a glance (one Graphic_Single each, 512 px,
# drawn at about 2.3 tiles). All three share the suit (grey rubberised canvas, brass collar and boots) and differ in
# what the helmet holds and what they carry:
#   Speaker : a small fogged porthole over a speaker grille, a radio box on its chest with a whip antenna, the
#             handset raised to the helmet on a coiled cord (green dial light).
#   Lookout : tall and thin, the whole porthole filled by ONE human eye, a lamp on top of the helmet, one long arm
#             raised and pointing.
#   Feeder  : wide and hunched, a caged faceplate with a wet mouth behind the bars, pink tendrils spilling from the
#             collar, huge clawed gauntlets.
#   powershell -NoProfile -ExecutionPolicy Bypass -File Crew.ps1 [-Out <Aquatic\Textures\OpenSeas\Tides\Crew>] [-Sheet <png>]
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Textures\OpenSeas\Tides\Crew'), [string]$Sheet = '')
. (Join-Path $PSScriptRoot '..\Toolkit.ps1')
$ErrorActionPreference = 'Stop'
$Out = [System.IO.Path]::GetFullPath($Out)

$suit = '#41464a'; $suitDark = '#2c3033'; $brass = '#a98b4c'; $glass = '#5f7b80'; $flesh = '#a8676f'; $throat = '#7a2a36'; $hose = '#6b5157'

function Finish-Sprite { Art-AO -Amount 0.28 -Round 8; Art-RimLight -Amount 0.28 -Color '#86b9c9' -Round 4; Art-Grain -Amount 0.018 }

# Boots, legs, torso and arms of a suit. Coordinates on a 512 canvas; the canvas centre is the pawn's cell.
function Paint-Body([double]$cx, [double]$torsoY, [double]$rx, [double]$ry, [double]$legLen, [double]$legW, [double]$footY) {
    foreach ($s in -1, 1) {
        $lx = $cx + $s * $rx * 0.45
        Art-Fill (P-Tube @($lx, ($torsoY + $ry * 0.55), ($lx + $s * 4), ($footY - 22)) @($legW, ($legW * 0.92))) -Color $suit -Outline -1 -Shade 0.55 -Round 10 -Mottle 0.08 -MottleScale 14
        Art-Fill (P-RoundRect ($lx + $s * 6) ($footY - 4) ($legW * 1.5) ($legW * 0.85) 10) -Color $brass -Outline -1 -Shade 0.6 -Round 8 -Spec 0.25
        Art-Fill (P-RoundRect ($lx + $s * 4) ($footY - 26) ($legW * 1.15) 14 4) -Color (Art-Tone $brass 0.8) -Outline -1 -Shade 0.5 -Round 4
    }
    Art-Blob -X $cx -Y $torsoY -Rx $rx -Ry $ry -Wobble 0.05 -Lobes 6 -Color $suit -As torso -Style @{ Mottle = 0.1; MottleScale = 16; Shade = 0.6; Dome = 0.45 }
    # seams and folds of the canvas
    Art-Crease -Points @(($cx - $rx * 0.7), ($torsoY + $ry * 0.2), $cx, ($torsoY + $ry * 0.35), ($cx + $rx * 0.7), ($torsoY + $ry * 0.2)) -Width 0.6, 3, 0.6 -Opacity 0.55 -Clip torso
    Art-Crease -Points @(($cx - $rx * 0.5), ($torsoY + $ry * 0.6), $cx, ($torsoY + $ry * 0.72), ($cx + $rx * 0.5), ($torsoY + $ry * 0.6)) -Width 0.6, 2.5, 0.6 -Opacity 0.45 -Clip torso
    Art-Fill (P-RoundRect $cx ($torsoY + $ry * 0.45) ($rx * 1.7) 16 6) -Color (Art-Tone $brass 0.75) -Outline 2 -Shade 0.4 -Round 4 -Clip torso   # belt
}

# A brass-collared helmet; returns nothing, leaves the dome mask in 'dome'.
function Paint-Helmet([double]$cx, [double]$cy, [double]$r) {
    Art-Fill (P-Ellipse $cx ($cy + $r * 0.78) ($r * 1.12) ($r * 0.42)) -Color $brass -Outline -1 -Shade 0.6 -Round 10 -Spec 0.3     # collar
    Art-Fill (P-Ellipse $cx $cy $r ($r * 0.98)) -Color '#6f6449' -Outline -1 -Shade 0.7 -Round 22 -Dome 0.6 -Spec 0.3 -Mottle 0.18 -MottleScale 9 -As dome
    Art-Scatter -In dome -Kind Spot -Count 14 -Size 3, 9 -Color '#5d7a6a' -Opacity 0.45   # verdigris
    Art-Rivets -At @(($cx - $r * 0.9), $cy, ($cx + $r * 0.9), $cy, $cx, ($cy - $r * 0.92), ($cx - $r * 0.64), ($cy - $r * 0.66), ($cx + $r * 0.64), ($cy - $r * 0.66)) -R 5 -Color '#cbb57a' -Bolt
}

function Hose([double[]]$pts, [double]$w = 13) { Art-Fill (P-Tube $pts @($w, $w, $w, $w)) -Color $hose -Outline -1 -Shade 0.55 -Round 6 -Spec 0.2 }

# ----------------------------------------------------------------------------------------------------- the Speaker
function Paint-Speaker {
    Art-New -Size 512 -SS 2 -Seed 71 -DrawSize 2.3
    $cx = 256
    Hose @(200, 150, 150, 90, 120, 160, 150, 250) 14                     # a hose looping behind, helmet to back
    # the raised right arm goes behind the handset, the left hangs
    Art-Fill (P-Tube @(330, 255, 372, 250, 380, 200) @(34, 30, 28)) -Color $suit -Outline -1 -Shade 0.55 -Round 10 -Mottle 0.08
    Art-Fill (P-Tube @(182, 260, 160, 320, 162, 380) @(34, 31, 28)) -Color $suit -Outline -1 -Shade 0.55 -Round 10 -Mottle 0.08
    Art-Blob -X 163 -Y 392 -Rx 22 -Ry 20 -Color $brass -Style @{ Shade = 0.6; Round = 8; Spec = 0.2 }   # gauntlet
    Paint-Body $cx 318 100 98 0 34 470
    # the radio box on the chest, its dial, the whip antenna and the coiled cord to the handset
    Art-Plate -X 250 -Y 318 -W 120 -H 86 -Rad 8 -Color '#4b5244' -Bevel 4 -Scratches 6
    Art-Grate -X 222 -Y 330 -W 46 -H 40 -Count 5 -Bar 3 -Color '#2a2e2b'
    Art-Fill (P-Ellipse 282 312 17 17) -Color '#1e2a22' -Outline 2.5 -Shade 0.3 -Round 4
    Art-Glow -X 282 -Y 312 -R 14 -Color '#9ff0b4' -Intensity 0.85 -Atop
    Art-Rivets -At 207, 284, 293, 284, 207, 352, 293, 352 -R 4 -Color '#9a9d90' -Bolt
    Art-Fill (P-Line @(292, 278, 318, 170, 336, 80, 346, 40)) -Stroke 5 -Color '#7c7f80' -Outline 1.6
    Art-Blob -X 346 -Y 38 -Rx 7 -Ry 7 -Color '#c6c9c0' -Style @{ Shade = 0.6; Round = 3 }
    Art-Strip -Points @(300, 300, 322, 280, 344, 262, 360, 238, 370, 212) -Width 5, 6, 6, 5, 4 -Kind Rope -Color '#2a2c2e' -Outline 1.6
    Paint-Helmet $cx 172 80
    # small fogged porthole, the speaker grille below it
    Art-Fill (P-Ellipse 252 150 32 28) -Color $brass -Outline -1 -Shade 0.6 -Round 6 -Clip dome
    Art-Fill (P-Ellipse 252 150 24 21) -Color '#aab9b6' -Outline 2 -Shade 0.3 -Round 10 -Mottle 0.25 -MottleScale 6 -Clip dome
    Art-Fill (P-Ellipse 246 146 14 10) -Color '#e8eee9' -Opacity 0.55 -Feather 6 -Clip dome    # the fog, breathed on from inside
    Art-Plate -X 254 -Y 206 -W 66 -H 34 -Rad 6 -Color '#3a3d3a' -Bevel 2
    Art-Grate -X 254 -Y 206 -W 56 -H 26 -Count 5 -Bar 3 -Color '#151716'
    # the handset held up against the side of the helmet
    Art-Fill (P-RoundRect 378 196 26 54 9 -12) -Color '#2d3030' -Outline -1 -Shade 0.5 -Round 6 -Spec 0.2
    Art-Blob -X 384 -Y 228 -Rx 21 -Ry 19 -Color $brass -Style @{ Shade = 0.6; Round = 8; Spec = 0.2 }
    Finish-Sprite
    Art-Save (Join-Path $Out 'Speaker.png')
}

# ----------------------------------------------------------------------------------------------------- the Lookout
function Paint-Lookout {
    Art-New -Size 512 -SS 2 -Seed 72 -DrawSize 2.3
    $cx = 256
    # the pointing arm, raised high and long, then the other hanging
    Art-Fill (P-Tube @(300, 250, 352, 190, 398, 128, 420, 96) @(26, 24, 22, 20)) -Color $suit -Outline -1 -Shade 0.55 -Round 9 -Mottle 0.08
    Art-Fill (P-Fang 422 92 -55 34 16 0.2) -Color $brass -Outline -1 -Shade 0.6 -Round 5
    Art-Blob -X 418 -Y 100 -Rx 16 -Ry 14 -Color $brass -Style @{ Shade = 0.6; Round = 6; Spec = 0.2 }
    Art-Fill (P-Tube @(212, 255, 196, 330, 192, 410) @(26, 24, 22)) -Color $suit -Outline -1 -Shade 0.55 -Round 9 -Mottle 0.08
    Art-Blob -X 192 -Y 420 -Rx 16 -Ry 15 -Color $brass -Style @{ Shade = 0.6; Round = 6; Spec = 0.2 }
    Paint-Body $cx 310 72 105 0 26 482
    # straps across the chest (it carries nothing; it only looks)
    Art-Fill (P-Line @(200, 250, 256, 330, 312, 250)) -Stroke 7 -Color (Art-Tone $brass 0.7) -Outline 1.6 -Clip torso
    Paint-Helmet $cx 158 74
    # the lamp on top
    Art-Fill (P-RoundRect 256 78 34 26 5) -Color (Art-Tone $brass 0.8) -Outline -1 -Shade 0.5 -Round 5
    Art-Fill (P-Ellipse 256 70 15 9) -Color '#fff1b5' -Outline 2 -Shade 0.1 -Round 3
    Art-Glow -X 256 -Y 70 -R 13 -Color '#ffe9a0' -Intensity 0.9 -Atop
    # the porthole is filled by one eye that is far too big for it
    Art-Fill (P-Ellipse 256 162 52 50) -Color $brass -Outline -1 -Shade 0.6 -Round 8 -Clip dome
    Art-Fill (P-Ellipse 256 162 44 42) -Color '#d9cfbf' -Outline 2 -Shade 0.4 -Round 14 -Clip dome
    Art-Eye -X 256 -Y 163 -R 40 -Kind Human -Iris '#5c7d78' -Look 0.25, 0.3 -Bloodshot 9 -Lid 0.18 -LidColor '#9b6f72'
    Art-Highlight -X 236 -Y 142 -Rx 14 -Ry 5 -Angle -30 -Opacity 0.5
    Finish-Sprite
    Art-Save (Join-Path $Out 'Lookout.png')
}

# ----------------------------------------------------------------------------------------------------- the Feeder
function Paint-Feeder {
    Art-New -Size 512 -SS 2 -Seed 73 -DrawSize 2.3
    $cx = 256
    # massive arms ending in clawed gauntlets
    foreach ($s in -1, 1) {
        Art-Fill (P-Tube @(($cx + $s * 104), 250, ($cx + $s * 140), 320, ($cx + $s * 146), 384) @(50, 46, 42)) -Color $suit -Outline -1 -Shade 0.55 -Round 12 -Mottle 0.1 -MottleScale 14
        Art-Blob -X ($cx + $s * 146) -Y 396 -Rx 36 -Ry 30 -Color $brass -Style @{ Shade = 0.6; Round = 10; Spec = 0.25; Mottle = 0.1 }
        foreach ($k in -1, 0, 1) { Art-Fill (P-Fang ($cx + $s * 146 + $k * 15) 416 (90 - $s * 8 + $k * 12) 40 13 (-0.3 * $s)) -Color '#d9cdb2' -Outline -1 -Shade 0.5 -Round 4 }
    }
    Paint-Body $cx 318 132 108 0 44 474
    # tendrils that spill out of the collar over the chest (the helmet covers their roots)
    foreach ($t in @(@(196, 222, 150, 262, 128, 320, 136, 372), @(316, 222, 362, 262, 384, 318, 376, 366), @(226, 236, 206, 290, 214, 330))) {
        Art-Tentacle -Points $t -Width 18, 15, 10, 3 -Color $flesh -Belly '#c98c90' -BellySide 1 -Suckers 5 -SuckerColor '#d9b0ad' -Spec 0.35
    }
    # a rag of torn canvas showing flesh beneath, on the belly
    Art-Fill (P-Blob 210 350 34 22 -10 0.25 6) -Color $flesh -Outline 2.5 -Shade 0.5 -Round 8 -Spec 0.3 -Clip torso -Ragged 0.6
    Paint-Helmet $cx 172 88
    # the faceplate: a cage of bars, a wet mouth pressed against them from inside
    Art-Fill (P-Ellipse 256 180 58 54) -Color $brass -Outline -1 -Shade 0.6 -Round 8 -Clip dome
    Art-Fill (P-Ellipse 256 180 48 45) -Color '#2a1416' -Outline 2 -Shade 0.2 -Round 10 -Clip dome
    Art-Mouth -X 256 -Y 188 -Rx 38 -Ry 30 -Kind Maw -Teeth 14 -Lip $flesh -Throat $throat
    Art-Grate -X 256 -Y 180 -W 92 -H 86 -Count 4 -Vertical -Bar 4 -Color (Art-Tone $brass 0.85) -Clip dome
    Art-Drip -At 238, 228, 262, 232, 280, 226 -Len 10, 24 -Width 4 -Color '#c78890'
    Finish-Sprite
    Art-Save (Join-Path $Out 'Feeder.png')
}

Paint-Speaker
Paint-Lookout
Paint-Feeder
if ($Sheet) {
    Art-Sheet -Files @((Join-Path $Out 'Speaker.png'), (Join-Path $Out 'Lookout.png'), (Join-Path $Out 'Feeder.png')) -Out $Sheet -Cell 256 -Cols 3 -Bg '#2f4d5a'
    Art-Sheet -Files @((Join-Path $Out 'Speaker.png'), (Join-Path $Out 'Lookout.png'), (Join-Path $Out 'Feeder.png')) -Out ($Sheet -replace '\.png$', '_zoom.png') -Cell 112 -Cols 3 -Bg '#2f4d5a' -Cutout
}
