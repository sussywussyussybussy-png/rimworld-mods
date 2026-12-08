# Sushi bar: the small overlays that code draws over or beside the furniture (BarMap.Draw*, Building_SushiBar.Print).
# Regenerates them:   powershell -NoProfile -ExecutionPolicy Bypass -File Source\Art\Bar\Overlays.ps1
#   -Only <regex>   paint only the pieces whose name matches
#   -Tex <dir>      output folder (default: Textures\OpenSeas\Cooking)
# Each keeps the canvas, the anchor and the extent of the file it replaces, because code places it by its centre:
#   ClosedSign  128  Transparent, 0.6 cell, on the counter of a shut bar
#   BackInFive  128  Transparent, 0.5 cell, on the counter while the host is away
#   BrassPlate  128  Transparent, 0.45 cell, on the floor of a gold-card seat (the plate is the middle band only)
#   HouseCrest   64  Transparent AND tinted by the house colour (also GUI.color): grey-scale only, white = the colour
#   BarTally  16x64  Cutout, 0.05 x 0.2 cell notch on the diners' lip; painted in the top two thirds only, so that it
#                    stays on the cedar lip and clear of the lantern standing at that end of the counter
#   SwimFish    128  the body of the OS_Fish animal (Graphic_Single, drawSize 1.1), head to the left
#   TankBubble   32  Transparent, 0.07 to 0.12 cell: the same pale ring as the bubbles painted in FishTank
#   PlateRim    128  Transparent / MetaOverlay: thin gold ring with a glint, drawn round a masterwork dish
# PlateGlow.png is NOT made here: it is an additive (MoteGlow) soft light on black and has no contour to restyle.
# Contours are heavier than on the furniture canvases because these are drawn much smaller than one cell per 128 px.
param([string]$Only, [string]$Tex)
. "$PSScriptRoot\..\Toolkit.ps1"
if (-not $Tex) { $Tex = Join-Path $PSScriptRoot '..\..\..\Textures\OpenSeas\Cooking' }
$Tex = [System.IO.Path]::GetFullPath($Tex)
$sw = [System.Diagnostics.Stopwatch]::StartNew()

# palette: the same set as FurnitureA.ps1
$cedar = '#c9a473'; $cedarD = '#9d7a50'; $walnut = '#7b5637'; $lac = '#4c3126'; $lacD = '#33211a'
$red = '#93382d'; $brass = '#b9933f'; $paper = '#e7dcc0'; $slate = '#353c42'; $chalk = '#ecebe4'; $ink = '#131316'

function RR([double]$x0, [double]$y0, [double]$x1, [double]$y1, [double]$r = 3) { P-RoundRect (($x0 + $x1) / 2) (($y0 + $y1) / 2) ($x1 - $x0) ($y1 - $y0) $r }
function Flat {
    param([Parameter(Position = 0)]$P, [Parameter(Position = 1)][string]$C, [Parameter(Position = 2)][double]$O = 4, [hashtable]$S = @{}, [string]$As, $Clip)
    $a = @{ Color = $C; Outline = $O; Shade = 0.3; Round = 2.5; Dome = 0; Grad = 0.14; GradAngle = 60 }
    foreach ($k in $S.Keys) { $a[$k] = $S[$k] }
    if ($As) { $a.As = $As }; if ($Clip) { $a.Clip = $Clip }
    Art-Fill $P @a
}
function Strokes {
    param($List, [string]$C = '#131316', [double]$W = 2, [double]$Op = 1, $Clip, [double]$O = 0, [double]$T = 0)
    $ps = @(); foreach ($p in $List) { $ps += P-Line ([double[]]$p) $T }
    $a = @{ Stroke = $W; Color = $C; Shade = 0; Opacity = $Op; Outline = $O }; if ($Clip) { $a.Clip = $Clip }
    Art-Fill $ps @a
}
function Sheen([double]$x, [double]$y, [double]$rx, [double]$ry, [double]$ang = -25, [double]$op = 0.3, $Clip, [string]$C = '#ffffff') {
    $a = @{}; if ($Clip) { $a.Clip = $Clip }
    Art-Fill (P-Ellipse $x $y $rx $ry $ang) -Color $C -Shade 0 -Feather ([Math]::Max(0.6, $ry * 0.45)) -Opacity $op -Atop @a
}
$script:Done = New-Object System.Collections.Generic.List[string]
function Want([string]$n) { return (-not $Only) -or ($n -match $Only) }
function Save([string]$n) { Art-Save (Join-Path $Tex "$n.png"); $script:Done.Add($n) }

# ----------------------------------------------------------------------------------------------- on the counter
function Paint-ClosedSign {
    # a little standing board: lacquer foot, walnut frame, paper, one brushed mark, a red knob on top
    Art-New -Size 128 -SS 3 -Seed 301 -DrawSize 0.6 -Line 6
    Flat (P-Poly @(46, 90, 82, 90, 92, 103, 36, 103)) $lacD 5.5 -S @{ Shade = 0.25 }
    Art-Fill (P-Ellipse 64 32 6.5 6.5) -Color $red -Outline 5 -Shade 0.5 -Round 4 -Dome 0.4
    Flat (RR 29 37 99 91 6) $walnut 6 -S @{ Shade = 0.35; Round = 3 } -As frame
    Strokes @(@(31, 48, 97, 47), @(31, 82, 97, 83)) '#2a1a10' 1.4 0.3 -Clip frame
    Flat (RR 38 45 90 83 3) $paper 2.6 -S @{ Shade = 0.12; Grad = 0.12; GradAngle = 90 } -As pap
    # the mark: bar, post, two feet (bold enough to survive at 38 px)
    Strokes @(@(47, 56, 81, 56), @(64, 49, 64, 79)) '#1e1612' 6.2 1 -Clip pap
    Strokes @(@(52, 66, 47, 77), @(76, 66, 81, 77)) '#1e1612' 5.4 1 -Clip pap
    Sheen 50 41 14 1.6 0 0.3 frame '#f0d2a0'
    Art-Grain -Amount 0.018
}
function Paint-BackInFive {
    # a chalk slate on its cord: clock face at five to, the five strokes under it, the chalk on the ledge
    Art-New -Size 128 -SS 3 -Seed 302 -DrawSize 0.5 -Line 6.5
    Art-Fill (P-Line @(38, 38, 64, 11, 90, 38)) -Stroke 3 -Color '#d9cfb0' -Shade 0 -Outline 3.2
    Art-Fill (P-Ellipse 64 11 4.2 4.2) -Color $brass -Outline 3.2 -Shade 0.5 -Round 3 -Dome 0.4
    Flat (RR 31 36 97 103 6) $walnut 6.5 -S @{ Shade = 0.35; Round = 3 } -As frame
    Flat (RR 40 44 88 94 3) $slate 2.6 -S @{ Shade = 0.1; Grad = 0.15; GradAngle = 90; Mottle = 0.08; MottleScale = 6 } -As sl
    Art-Fill (P-Ellipse 60 52 16 6 -20) -Color '#aab4b6' -Shade 0 -Opacity 0.14 -Feather 4 -Clip sl
    Art-Fill (P-Ring 64 61 13.5 10.3) -Color $chalk -Shade 0 -Clip sl
    Strokes @(@(64, 61, 64, 53.5), @(64, 61, 58.5, 57.5)) $chalk 2.8 1 -Clip sl
    Strokes @(@(47, 80, 47, 91), @(53, 80, 53, 91), @(59, 80, 59, 91), @(65, 80, 65, 91)) $chalk 2.7 1 -Clip sl
    Strokes @(, @(43.5, 89.5, 68.5, 81.5)) $chalk 2.7 1 -Clip sl
    Art-Fill (P-RoundRect 80 87 4.6 11 1.6 24) -Color '#e9c56a' -Outline 1.6 -Shade 0.3 -Round 1.5 -Clip sl
    Sheen 52 40 14 1.6 0 0.3 frame '#f0d2a0'
    Art-Grain -Amount 0.018
}
function Paint-BarTally {
    # one notch cut down through the cedar lip: the dark of the cut, its lit wall, a pale chip at the mouth
    Art-New -Width 16 -Height 64 -SS 4 -Seed 303 -DrawSize 0.2 -Line 1
    Art-Fill (RR 3.5 2 12.5 44 2.2) -Color '#1c120e' -Shade 0
    Art-Fill (P-Poly @(5.2, 3.5, 10.8, 3.5, 9.6, 40, 8, 42.5, 6.4, 40)) -Color '#3a2418' -Shade 0
    Art-Fill (RR 9.2 4 11.2 40 0.8) -Color '#d8b684' -Shade 0
}

# ----------------------------------------------------------------------------------------------- on the floor, on the curtain
function Paint-BrassPlate {
    Art-New -Size 128 -SS 3 -Seed 304 -DrawSize 0.45 -Line 6
    Flat (RR 23 52 105 78 5) $brass 6 -S @{ Shade = 0.5; Round = 4; Grad = 0.3; GradAngle = 90; Grad2 = '#8a6a24' } -As pl
    Art-Fill (RR 27 55.5 101 74.5 2.5) -Stroke 1.6 -Color '#6e5218' -Shade 0 -Opacity 0.75 -Clip pl
    # the engraved name: two short lines
    Strokes @(@(44, 61.5, 84, 61.5), @(50, 69.5, 78, 69.5)) '#4e390f' 3.2 0.9 -Clip pl
    foreach ($x in 33, 95) { Art-Fill (P-Ellipse $x 65 3.3 3.3) -Color '#e9cf86' -Outline 1.8 -OutlineColor '#4e390f' -Shade 0.5 -Round 2 -Dome 0.4 -Clip pl }
    Sheen 52 55.5 22 1.8 0 0.55 pl '#fff3c4'
    Art-Grain -Amount 0.015
}
function Paint-HouseCrest {
    # tinted by the house colour: white disc (= the colour), dark ring and fish (= the colour, darkened), black contour
    Art-New -Size 64 -SS 4 -Seed 305 -DrawSize 0.3 -Line 3
    Art-Fill (P-Ellipse 32 32 21.5 21.5) -Color '#f6f6f6' -Outline 3.2 -OutlineColor '#101010' -Shade 0.22 -Round 5 -Dome 0.15 -Shadow '#a4a4a4' -As disc
    Art-Fill (P-Ring 32 32 18.4 16.2) -Color '#4a4a4a' -Shade 0 -Clip disc
    Art-Fill (P-Poly @(37.5, 32, 45.5, 25.5, 43.6, 32, 45.5, 38.5)) -Color '#333333' -Shade 0
    Art-Fill (P-Almond 29.5 32 10.5 5.6 0.95) -Color '#333333' -Shade 0
    Art-Fill (P-Ellipse 23.6 30.6 1.5 1.5) -Color '#f6f6f6' -Shade 0
}

# ----------------------------------------------------------------------------------------------- in the water
function Paint-SwimFish {
    # the fish of the sea as an animal: side on, head to the left, blue-grey back, pale belly
    Art-New -Size 128 -SS 3 -Seed 306 -DrawSize 1.1 -Line 3.6
    $back = '#5f87a6'; $fin = '#3f6384'
    # tail, back fin, belly fins behind the body
    Art-Fill (P-Curve @(92, 64, 114, 40, 117, 46, 109, 64, 117, 84, 114, 90) 0.3) -Color $fin -Outline 3.6 -Shade 0.4 -Round 3 -Dome 0 -As tail
    Strokes @(@(98, 62, 113, 46), @(99, 64, 109, 64), @(98, 66, 113, 84)) '#22394e' 1.5 0.6 -Clip tail
    Art-Fill (P-Curve @(40, 48, 52, 32, 66, 30, 84, 50) 0.35) -Color $fin -Outline 3.6 -Shade 0.4 -Round 3 -Dome 0 -As dors
    Strokes @(@(50, 46, 55, 34), @(60, 46, 64, 33), @(70, 47, 73, 38)) '#22394e' 1.4 0.6 -Clip dors
    Art-Fill (P-Curve @(50, 80, 58, 95, 68, 93, 70, 80) 0.35), (P-Curve @(80, 76, 86, 86, 93, 82, 92, 72) 0.35) -Color $fin -Outline 3.6 -Shade 0.4 -Round 3 -Dome 0
    # the body
    Art-Fill (P-Curve @(12, 65, 24, 52, 46, 44, 72, 46, 96, 59, 97, 69, 74, 81, 46, 85, 24, 78) 0.42) -Color $back -Shadow '#35556e' -Outline 3.6 -Shade 0.6 -Round 12 -Dome 0.35 -As body
    Art-Fill (P-Curve @(10, 70, 30, 72, 60, 74, 98, 68, 98, 90, 40, 92, 12, 84) 0.4) -Color '#e6ece6' -Shade 0 -Opacity 0.85 -Feather 3 -Clip body
    Art-Fill (P-Curve @(14, 58, 40, 46, 76, 48, 96, 60, 96, 52, 70, 40, 30, 42) 0.4) -Color '#2f4d68' -Shade 0 -Opacity 0.45 -Feather 3 -Clip body
    # the line along the side, the gill, a side fin, the eye
    Art-Fill (P-Line @(40, 64, 62, 62, 92, 64) 0.5) -Stroke 1.6 -Color '#22394e' -Shade 0 -Opacity 0.5 -Clip body
    Art-Fill (P-Arc 30 65 9 15 -62 124) -Stroke 2 -Color '#22394e' -Shade 0 -Opacity 0.8 -Clip body
    Art-Fill (P-Curve @(44, 68, 58, 70, 60, 77, 48, 76) 0.4) -Color $fin -Outline 2 -Shade 0.3 -Round 2 -Dome 0
    Sheen 54 52 20 2.6 4 0.4 body '#dff0f6'
    Art-Fill (P-Ellipse 24 61 5 5) -Color '#f1efe2' -Outline 2 -Shade 0
    Art-Fill (P-Ellipse 23.4 61.2 2.5 2.5) -Color $ink -Shade 0
    Art-Fill (P-Line @(12.5, 68.5, 18, 69.5)) -Stroke 1.6 -Color $ink -Shade 0 -Opacity 0.85
    Art-Grain -Amount 0.02
}
function Paint-TankBubble {
    # the pale ring of the bubbles painted in FishTank, with one glint; drawn at 5 to 7 px, so nothing finer
    Art-New -Size 32 -SS 4 -Seed 307 -DrawSize 0.1 -Line 1
    Art-Fill (P-Ring 16 16 12.8 11.2) -Color '#17414c' -Shade 0 -Opacity 0.45
    Art-Fill (P-Ellipse 16 16 11.4 11.4) -Color '#d4eef2' -Shade 0 -Opacity 0.22
    Art-Fill (P-Ring 16 16 11.6 8) -Color '#e6f6f7' -Shade 0 -Opacity 0.95
    Art-Fill (P-Ellipse 11.4 11 3 2.4 -35) -Color '#ffffff' -Shade 0
}

# ----------------------------------------------------------------------------------------------- round the plate
function Paint-PlateRim {
    # thin gold ring, lit from the upper left, a hair of dark under it so it holds on pale floors; the glint at the corner
    Art-New -Size 128 -SS 3 -Seed 308 -DrawSize 1 -Line 1.2
    Art-Fill (P-Ring 64 64 59.6 55.8) -Color '#e8b640' -Light '#fff0b4' -Shadow '#a8721a' -Shade 0.8 -Round 1.6 -Dome 0 -Outline 1.2 -OutlineColor '#3a2608' -OutlineOpacity 0.75
    $cx = 106; $cy = 21; $a = 14; $b = 3.2
    Art-Fill (P-Ellipse $cx $cy 9 9) -Color '#ffe9a0' -Shade 0 -Opacity 0.55 -Feather 3.5
    Art-Fill (P-Poly @($cx, ($cy - $a), ($cx + $b), ($cy - $b), ($cx + $a), $cy, ($cx + $b), ($cy + $b), $cx, ($cy + $a), ($cx - $b), ($cy + $b), ($cx - $a), $cy, ($cx - $b), ($cy - $b))) -Color '#fffbe6' -Shade 0 -Outline 1.4 -OutlineColor '#7a5510' -OutlineOpacity 0.9
}

if (Want 'ClosedSign') { Paint-ClosedSign; Save 'ClosedSign' }
if (Want 'BackInFive') { Paint-BackInFive; Save 'BackInFive' }
if (Want 'BarTally') { Paint-BarTally; Art-Save (Join-Path $Tex 'BarTally.png'); $script:Done.Add('BarTally') }
if (Want 'BrassPlate') { Paint-BrassPlate; Save 'BrassPlate' }
if (Want 'HouseCrest') { Paint-HouseCrest; Save 'HouseCrest' }
if (Want 'SwimFish') { Paint-SwimFish; Save 'SwimFish' }
if (Want 'TankBubble') { Paint-TankBubble; Save 'TankBubble' }
if (Want 'PlateRim') { Paint-PlateRim; Save 'PlateRim' }
Write-Host ("Overlays: {0} files in {1:n1} s: {2}" -f $script:Done.Count, $sw.Elapsed.TotalSeconds, ($script:Done -join ' '))
