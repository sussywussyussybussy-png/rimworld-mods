# Sushi bar furniture, part two: decor and the smaller pieces (25 buildings + Broom_Shut).
# Regenerates every PNG of the batch into Textures\OpenSeas\Cooking and a contact sheet for looking at them.
#   powershell -NoProfile -ExecutionPolicy Bypass -File Source\Art\Bar\FurnitureB.ps1 [-Only <regex>] [-Sheet <png>]
# All are Graphic_Single on a 128 px canvas; the def drawSize (0.8 .. 1.2) is passed so the sheet shows true scale.
# Code draws over two of them: the display case (a plate, 0.55 cell, 0.05 cell above centre) and the trophy board
# (a fish, 0.8 cell wide, 0.08 cell above centre): both keep that area calm.
param([string]$Only, [string]$Tex, [string]$Sheet)
$ErrorActionPreference = 'Stop'
. "$PSScriptRoot\..\Toolkit.ps1"
if (-not $Tex) { $Tex = Join-Path $PSScriptRoot '..\..\..\Textures\OpenSeas\Cooking' }
$Tex = [IO.Path]::GetFullPath($Tex)

# ---------------------------------------------------------------------------------------------- palette and helpers
$cedar = '#b48a5c'; $cedarD = '#8d6744'; $cedarL = '#caa273'
$lacq = '#553629'; $lacqD = '#3a241c'; $lacqL = '#6d4634'
$indigo = '#35466f'; $indigoD = '#263352'
$brass = '#c29b47'; $brassD = '#8f6d2c'
$paper = '#e7ddc4'; $paperD = '#c9bc9c'
$red = '#a23c31'; $iron = '#5a5e64'; $ironD = '#3c3f44'; $silver = '#c3c9c9'
$ink = '#15110e'
$L = 4.0      # silhouette contour
$l = 2.3      # inner contour
$files = New-Object 'System.Collections.Generic.List[object]'

function Flat($p, [string]$c, [double]$o = $l, [string]$as, $clip, [double]$shade = 0.3, [double]$round = 3, [double]$dome = 0, [double]$op = 1) {
    $h = @{ Color = $c; Outline = $o; Shade = $shade; Round = $round; Dome = $dome; Opacity = $op }
    if ($as) { $h.As = $as }; if ($clip) { $h.Clip = $clip }
    Art-Fill $p @h
}
function Ln([double[]]$pts, [double]$w, [string]$c, [double]$op = 1, $clip) {
    $h = @{ Stroke = $w; Color = $c; Shade = 0; Opacity = $op }; if ($clip) { $h.Clip = $clip }
    Art-Fill (P-Line $pts) @h
}
function Bar([double]$x1, [double]$y1, [double]$x2, [double]$y2, [double]$w, [double]$rad = 2) {
    $dx = $x2 - $x1; $dy = $y2 - $y1
    P-RoundRect (($x1 + $x2) / 2) (($y1 + $y2) / 2) ([Math]::Sqrt($dx * $dx + $dy * $dy)) $w $rad ([Math]::Atan2($dy, $dx) * 180 / [Math]::PI)
}
function Grain([string]$Clip, [double]$x0, [double]$y0, [double]$x1, [double]$y1, [int]$n = 5, [switch]$V, [string]$Color = '#1c1008', [double]$Op = 0.26, [int]$Seed = 7) {
    $r = New-Object System.Random $Seed; $ln = @()
    for ($i = 0; $i -lt $n; $i++) {
        $t = ($i + 0.25 + $r.NextDouble() * 0.5) / $n
        if ($V) { $x = $x0 + ($x1 - $x0) * $t; $a = $y0 + $r.NextDouble() * ($y1 - $y0) * 0.3; $b = $y1 - $r.NextDouble() * ($y1 - $y0) * 0.3; $ln += P-Line @($x, $a, ($x + 1.5), (($a + $b) / 2), $x, $b) }
        else { $y = $y0 + ($y1 - $y0) * $t; $a = $x0 + $r.NextDouble() * ($x1 - $x0) * 0.3; $b = $x1 - $r.NextDouble() * ($x1 - $x0) * 0.3; $ln += P-Line @($a, $y, (($a + $b) / 2), ($y + 1.5), $b, $y) }
    }
    Art-Fill $ln -Stroke 1.2 -Color $Color -Shade 0 -Opacity $Op -Clip $Clip
}
function Dots([double[]]$at, [double]$r, [string]$c, [double]$o = 1.4) {
    $ps = @(); for ($i = 0; $i -lt $at.Length; $i += 2) { $ps += P-Ellipse $at[$i] $at[$i + 1] $r $r }
    Art-Fill $ps -Color $c -Outline $o -Shade 0.5 -Round ($r * 0.8) -Dome 0.3
}
# a short post on a round foot (clock, rota board, trophy board)
function Post([double]$x, [double]$yTop, [double]$yFoot, [double]$w = 11) {
    Flat (P-Ellipse $x $yFoot 24 8) $lacqD $L
    Flat (P-Ellipse $x ($yFoot - 3) 24 8) $lacq $l
    Flat (P-RoundRect $x (($yTop + $yFoot - 4) / 2) $w ($yFoot - 4 - $yTop) 2) $lacqL $L
}
# two little feet under a standing frame
function Feet([double]$cx, [double]$y, [double]$half) {
    $a = $cx - $half; $b = $cx + $half
    Flat @((P-Poly @(($a - 9), ($y + 13), ($a + 11), ($y + 13), ($a + 7), ($y - 6), ($a - 1), ($y - 6))), (P-Poly @(($b - 11), ($y + 13), ($b + 9), ($y + 13), ($b + 1), ($y - 6), ($b - 7), ($y - 6)))) $lacqD $L
}
function Frame([double]$cx, [double]$cy, [double]$w, [double]$h, [double]$fw, [string]$col, [string]$inner, [string]$name) {
    Flat (P-RoundRect $cx $cy $w $h 3) $col $L $name $null 0.4 3.5
    Flat (P-RoundRect $cx $cy ($w - 2 * $fw) ($h - 2 * $fw) 1.5) $inner $l ($name + 'In') $null 0.12 2
}
function Board([string]$name) {
    Flat (P-RoundRect 64 64 110 110 11) $lacqD $L $name $null 0.4 4
    Flat (P-RoundRect 64 62 98 96 8) $lacq 1.6 ($name + 'In') $null 0.2 3
    Grain ($name + 'In') 16 16 112 110 7 -Seed 3
    Dots @(24, 22, 104, 22, 24, 104, 104, 104) 4 $brass
}
function Piece([string]$name, [double]$ds, [scriptblock]$body, [int]$seed = 3) {
    if ($Only -and $name -notmatch $Only) { $script:files.Add(@((Join-Path $Tex ($name + '.png')), $ds)); return }
    Art-New -Size 128 -SS 3 -Seed $seed -DrawSize $ds -Line $L
    & $body
    Art-Grain -Amount 0.018
    $p = Join-Path $Tex ($name + '.png'); Art-Save $p
    $script:files.Add(@($p, $ds))
}

# ---------------------------------------------------------------------------------------------- the pieces
Piece 'LuckCoin' 0.9 {
    Feet 64 104 30
    Frame 64 58 92 92 13 $lacq $indigoD 'f'
    Grain 'f' 18 12 110 104 6 -Seed 2
    Flat (P-Ellipse 64 58 24 24) $silver $L 'coin' $null 0.5 5 0.2
    Flat (P-Ring 64 58 19 17.4) '#8e9697' 0 $null $null 0
    Flat (P-RoundRect 64 58 13 13 1) $indigoD $l $null $null 0
    Art-Highlight -X 53 -Y 46 -Rx 9 -Ry 3 -Angle -40 -Opacity 0.75 -Clip 'coin'
}

Piece 'DisplayCase' 1.1 {
    # the stand: top edge and front face
    Flat (P-RoundRect 64 102 100 34 4) $lacqD $L 'st' $null 0.3 3
    Flat (P-RoundRect 64 91 100 12 3) $lacqL $l $null 'st' 0.25 2
    Grain 'st' 16 98 112 118 4 -Seed 4
    Flat (P-RoundRect 64 108 30 8 1.5) $brass 1.6
    # the glass box (opaque on purpose: the default shader is Cutout)
    Art-Fill (P-RoundRect 64 52 88 76 4) -Color '#a9bbb9' -Outline $L -Shade 0.15 -Round 3 -Dome 0 -InnerDark 0.45 -As 'gl'
    Flat (P-RoundRect 64 48 74 54 4) $cedar 1.8 'pad' 'gl' 0.2 3
    Flat (P-RoundRect 64 49 54 38 5) $indigo 1.8 $null 'gl' 0.2 3
    Art-Fill (P-Poly @(20, 78, 108, 78, 108, 92, 20, 92)) -Color '#0e1418' -Shade 0 -Opacity 0.22 -Clip 'gl'
    Ln @(22, 78, 106, 78) 1.6 $ink 0.55 'gl'
    Art-Fill @((P-Poly @(28, 60, 60, 14, 74, 14, 28, 82)), (P-Poly @(84, 90, 106, 56, 106, 70, 92, 90))) -Color '#ffffff' -Shade 0 -Opacity 0.3 -Clip 'gl'
    Dots @(24, 18, 104, 18, 24, 86, 104, 86) 3 $brass 1.2
}

Piece 'DinnerBell' 0.8 {
    Flat (P-Ellipse 64 111 46 11) $lacqD $L
    Flat (P-Ellipse 64 107 46 11) $lacq $l 'base'
    Flat (P-RoundRect 64 23 13 26 5) $lacq $L $null $null 0.5 5
    Flat (P-Ellipse 64 12 9 6) $lacqL $L $null $null 0.5 4 0.3
    Art-Fill (P-Curve @(20, 97, 35, 86, 40, 56, 49, 38, 64, 32, 79, 38, 88, 56, 93, 86, 108, 97, 90, 105, 64, 107, 38, 105) 0.45) -Color '#c9a046' -Shadow '#7a5a22' -Outline $L -Shade 0.7 -Round 12 -Dome 0.45 -Spec 0.3 -As 'bell'
    Ln @(25, 94, 44, 100, 64, 102, 84, 100, 103, 94) 2.2 $ink 0.6 'bell'
    Ln @(41, 58, 64, 63, 87, 58) 1.8 $ink 0.45 'bell'
    Art-Highlight -X 51 -Y 66 -Rx 5 -Ry 17 -Angle 8 -Opacity 0.6 -Clip 'bell'
}

Piece 'Shamisen' 1.1 {
    # stand
    Flat (P-Poly @(34, 122, 100, 122, 92, 108, 42, 108)) $lacqD $L
    Flat (P-RoundRect 84 96 9 30 2) $lacq $L
    # neck and head
    Flat (Bar 56 78 96 22 8) $lacqL $L
    Flat @((Bar 82 28 106 36 5), (Bar 78 38 102 46 5), (Bar 88 18 110 24 5)) $paper $l
    Flat (P-RoundRect 98 19 12 18 3 32) $lacq $L
    # body: dark wooden sides, pale skin
    Flat (P-RoundRect 46 88 56 54 11 28) $lacq $L 'body' $null 0.45 5
    Flat (P-RoundRect 46 87 44 42 8 28) $paper $l 'skin' $null 0.2 4
    Ln @(40, 100, 93, 22) 1.2 $ink 0.75
    Ln @(44, 102, 96, 24) 1.2 $ink 0.75
    Ln @(48, 104, 99, 26) 1.2 $ink 0.75
    Flat (Bar 34 96 54 107 5) $cedarD 1.6
}

Piece 'FoundingPlaque' 0.9 {
    Feet 64 100 34
    Flat (P-RoundRect 64 58 112 86 6) $lacqD $L 'bd' $null 0.4 4
    Grain 'bd' 10 18 118 98 6 -Seed 6
    Art-Fill (P-RoundRect 64 58 92 66 3) -Color $brass -Shadow $brassD -Outline $l -Shade 0.4 -Round 3 -Dome 0 -Grad 0.25 -Grad2 $brassD -As 'pl'
    Art-Fill (P-RoundRect 64 58 80 54 2) -Stroke 1.5 -Color $brassD -Shade 0 -Opacity 0.8 -Clip 'pl'
    Ln @(40, 44, 88, 44) 4 $brassD 0.85 'pl'
    Ln @(36, 58, 92, 58) 2 $brassD 0.7 'pl'
    Ln @(36, 66, 92, 66) 2 $brassD 0.7 'pl'
    Ln @(46, 75, 82, 75) 2 $brassD 0.7 'pl'
    Art-Fill (P-Poly @(22, 70, 60, 26, 72, 26, 22, 86)) -Color '#fff6d8' -Shade 0 -Opacity 0.22 -Clip 'pl'
    Dots @(25, 32, 103, 32, 25, 84, 103, 84) 2.6 $brassD 1.2
}

Piece 'MopBucket' 0.9 {
    Art-Fill @((P-Poly @(11, 64, 105, 64, 97, 111, 19, 111)), (P-Ellipse 58 111 39 10), (P-Ellipse 58 64 47 16)) -Color $cedar -Outline $L -Shade 0.45 -Round 9 -Dome 0.2 -As 'bk'
    Grain 'bk' 14 72 102 120 9 -V -Op 0.4 -Seed 8
    Art-Fill @((P-Line @(10, 82, 34, 94, 58, 97, 82, 94, 106, 82)), (P-Line @(16, 103, 36, 114, 58, 117, 80, 114, 100, 103))) -Stroke 6 -Color $lacqD -Shade 0 -Clip 'bk'
    Flat (P-Ellipse 58 64 47 16) $cedarL $l
    Art-Fill (P-Ellipse 58 65 39 11.5) -Color '#5f828a' -Shadow '#3c5a63' -Outline $l -Shade 0.3 -Round 4 -Dome 0 -As 'wt'
    Art-Highlight -X 78 -Y 68 -Rx 12 -Ry 2 -Angle 0 -Opacity 0.5 -Clip 'wt'
    Flat (Bar 62 66 112 10 7 3) $cedarL $L
    # the mop head, hung over the near rim
    $st = @(); $r = New-Object System.Random 4
    foreach ($i in 0..7) { $x = 26 + $i * 6.2; $st += P-Tube @(($x + 12), 64, ($x + 3), 78, $x, (94 + $r.Next(0, 14))) @(6, 6, 4.5) }
    Art-Fill $st -Color '#cfc9b6' -Shadow '#7d7868' -Outline $l -Shade 0.35 -Round 2 -Dome 0 -As 'mop'
    foreach ($i in 0..6) { $x = 29 + $i * 6.2; Ln @(($x + 11), 68, ($x + 3), 80, $x, 96) 1.3 $ink 0.55 'mop' }
}

Piece 'FestivalStall' 1.2 {
    # counter between two posts
    Flat @((P-RoundRect 20 84 9 68 2), (P-RoundRect 108 84 9 68 2)) $lacq $L
    Flat (P-RoundRect 64 101 82 34 2) $cedarD $L 'ct' $null 0.3 3
    Grain 'ct' 24 86 104 118 7 -V -Op 0.45 -Seed 9
    Flat (P-RoundRect 64 82 96 12 3) $cedarL $L 'top'
    Flat @((P-Ellipse 42 80 10 4.5), (P-Ellipse 66 80 10 4.5)) $paper 1.6
    Flat @((P-Ellipse 42 79 5 2.4), (P-Ellipse 66 79 5 2.4)) '#c9785a' 0
    # lantern
    Ln @(96, 60, 96, 70) 1.6 $ink
    Art-Fill (P-Ellipse 96 82 9 11) -Color '#d0603f' -Shadow '#8a3324' -Outline $l -Shade 0.5 -Round 6 -Dome 0.4
    Flat @((P-RoundRect 96 71 9 4 1), (P-RoundRect 96 93 9 4 1)) $lacqD 1.2
    # awning with a scalloped valance
    $val = @(P-RoundRect 64 60 112 8 1); foreach ($i in 0..6) { $val += P-Ellipse (16 + $i * 16) 65 8 7 }
    Flat $val $paper $L 'val' $null 0.15 2
    Flat (P-Poly @(8, 58, 120, 58, 106, 10, 22, 10)) $paper $L 'awn' $null 0.3 4
    $s1 = @(); $s2 = @()
    foreach ($k in 0, 2, 4, 6) { $s1 += P-Poly @((22 + 12 * $k), 8, (22 + 12 * ($k + 1)), 8, (8 + 16 * ($k + 1)), 60, (8 + 16 * $k), 60); $s2 += P-Poly @((8 + 16 * $k), 56, (8 + 16 * ($k + 1)), 56, (8 + 16 * ($k + 1)), 76, (8 + 16 * $k), 76) }
    Art-Fill $s1 -Color $red -Shade 0 -Clip 'awn'
    Art-Fill $s2 -Color (Art-Tone $red 0.82) -Shade 0 -Clip 'val'
    Art-Fill (P-Poly @(8, 44, 120, 44, 120, 60, 8, 60)) -Color '#120c08' -Shade 0 -Opacity 0.18 -Clip 'awn'
    Ln @(8, 58, 120, 58) 2 $ink 0.8
}

Piece 'TrophyBoard' 1.0 {
    Post 64 86 114
    Flat (P-Ellipse 64 54 58 38) $lacqD $L 'rim' $null 0.45 4
    Flat (P-Ellipse 64 53 50 31) $lacq 1.8 'bd' $null 0.2 3
    Grain 'bd' 16 26 112 82 6 -Seed 11
    Flat (P-RoundRect 64 84 26 8 1.5) $brass 1.8
}

Piece 'PicklingCrock' 1.1 {
    Art-Fill @((P-Poly @(18, 48, 110, 48, 99, 110, 29, 110)), (P-Ellipse 64 110 35 10), (P-Ellipse 64 48 46 14)) -Color '#94755a' -Shadow '#523c2b' -Outline $L -Shade 0.55 -Round 12 -Dome 0.3 -As 'cr'
    # dark glaze running down from the shoulder
    $gz = @(P-Poly @(12, 40, 116, 40, 116, 70, 12, 70)); foreach ($d in @(@(28, 73, 8, 9), @(46, 78, 6, 13), @(63, 73, 8, 8), @(82, 80, 6, 14), @(99, 73, 8, 9))) { $gz += P-Ellipse $d[0] $d[1] $d[2] $d[3] }
    Art-Fill $gz -Color '#523a2b' -Shade 0 -Opacity 0.95 -Clip 'cr'
    Art-Highlight -X 36 -Y 84 -Rx 4 -Ry 18 -Angle 6 -Opacity 0.3 -Clip 'cr'
    Flat (P-Ellipse 64 47 47 14.5) '#6a503c' $L
    Flat (P-Ellipse 64 44 40 12) $cedarD $l
    Flat (P-Ellipse 64 41 40 12) $cedarL $l 'lid'
    Ln @(28, 38, 100, 38) 1.3 $ink 0.4 'lid'; Ln @(25, 45, 103, 45) 1.3 $ink 0.4 'lid'
    Art-Fill (P-Blob 64 33 19 12 0 0.1 5 4) -Color '#96968f' -Shadow '#55565a' -Outline $L -Shade 0.6 -Round 8 -Dome 0.5 -Mottle 0.08
}

Piece 'CakeStand' 1.1 {
    Flat (P-Ellipse 64 114 26 8) '#9fb0ae' $L
    Flat (P-RoundRect 64 103 9 18 2) '#b9c8c5' $L
    Flat (P-Ellipse 64 94 52 12) '#93a6a4' $L
    Flat (P-Ellipse 64 91 52 12) '#cdd8d3' $l 'plate'
    Art-Fill @((P-Ellipse 64 58 42 38), (P-Poly @(22, 58, 106, 58, 106, 88, 22, 88)), (P-Ellipse 64 88 42 8)) -Color '#b7c8c6' -Outline $L -Shade 0.2 -Round 8 -Dome 0.2 -InnerDark 0.5 -As 'dome'
    Flat (P-Ellipse 64 87 35 6) '#e4e9e1' 1.4 $null 'dome' 0 2 0 0.7
    Art-Fill @((P-Line @(33, 80, 33, 54, 46, 34)), (P-Line @(41, 78, 42, 60))) -Stroke 5 -Color '#ffffff' -Shade 0 -Opacity 0.6 -Clip 'dome'
    Art-Fill (P-Line @(94, 82, 96, 62, 88, 42)) -Stroke 2.5 -Color '#ffffff' -Shade 0 -Opacity 0.3 -Clip 'dome'
    Flat (P-Ellipse 64 18 7 6) $brass $L $null $null 0.5 4 0.3
}

Piece 'StandbyStool' 1.0 {
    Flat (Bar 34 114 90 46 9) $cedarD $L
    Flat (Bar 94 114 38 46 9) $cedar $L
    Flat @((P-RoundRect 34 116 22 7 2), (P-RoundRect 94 116 22 7 2)) $lacq $L
    Dots @(64, 80) 4 $brass
    Art-Fill (P-Curve @(20, 30, 64, 34, 108, 30, 112, 52, 64, 58, 16, 52) 0.3) -Color $indigo -Shadow $indigoD -Outline $L -Shade 0.45 -Round 6 -Dome 0.2 -As 'seat'
    Ln @(26, 40, 64, 44, 102, 40) 1.5 '#b9c1d6' 0.5 'seat'
    Ln @(24, 48, 64, 52, 104, 48) 1.5 '#b9c1d6' 0.5 'seat'
    Flat @((P-RoundRect 20 41 11 32 4), (P-RoundRect 108 41 11 32 4)) $cedarL $L
}

Piece 'RotaBoard' 1.0 {
    Post 64 78 114
    Flat (P-RoundRect 64 50 108 68 4) $cedarD $L 'fr' $null 0.4 3.5
    Flat (P-RoundRect 64 54 96 50 2) $cedarL $l 'bd' $null 0.15 2
    Grain 'bd' 16 30 112 78 5 -Seed 12
    Flat (P-RoundRect 64 22 108 12 3) $lacq $l
    $tagA = @(); $tagB = @(); $x = 0
    foreach ($i in 0..4) { $x = 26 + $i * 19; $t = P-RoundRect $x 60 13 26 2; if ($i -eq 1 -or $i -eq 4) { $tagB += $t } else { $tagA += $t } }
    Flat $tagA $indigo $l; Flat $tagB '#c48f3f' $l
    foreach ($i in 0..4) { $x = 26 + $i * 19; Ln @($x, 56, $x, 68) 2.2 $paper 0.8 }
    Dots @(26, 44, 45, 44, 64, 44, 83, 44, 102, 44) 3.2 $brass
}

Piece 'CornerCushion' 0.9 {
    $ts = @(); foreach ($c in @(@(20, 20, 225), @(108, 20, 315), @(108, 108, 45), @(20, 108, 135))) { $ts += P-Drop $c[0] $c[1] 17 10 $c[2] }
    Flat $ts '#cda64e' $L
    Art-Fill (P-Curve @(18, 18, 64, 23, 110, 18, 105, 64, 110, 110, 64, 105, 18, 110, 23, 64) 0.25) -Color $indigo -Shadow $indigoD -Outline $L -Shade 0.6 -Round 16 -Dome 0.45 -As 'cu'
    Art-Fill (P-RoundRect 64 64 62 62 6) -Stroke 2.2 -Color '#c5cbdc' -Shade 0 -Opacity 0.7 -Clip 'cu'
    foreach ($c in @(@(26, 26), @(102, 26), @(102, 102), @(26, 102))) { Art-Crease -Points @(64, 64, (($c[0] + 64) / 2), (($c[1] + 64) / 2), $c[0], $c[1]) -Width 0.5, 2.6, 0.5 -Opacity 0.4 -Clip 'cu' }
    Dots @(64, 64) 5.5 '#cda64e' 1.8
}

Piece 'SnackBowl' 0.9 {
    Flat (P-Ellipse 64 108 34 10) $lacqD $L
    Flat (P-Ellipse 64 104 34 10) $lacq $l
    Art-Fill @((P-Curve @(12, 60, 18, 82, 38, 99, 64, 104, 90, 99, 110, 82, 116, 60, 64, 48) 0.45), (P-Ellipse 64 60 52 23)) -Color '#3a2f2c' -Shadow '#191413' -Outline $L -Shade 0.55 -Round 12 -Dome 0.3 -Spec 0.3 -As 'bowl'
    Ln @(22, 84, 42, 96, 64, 100) 2 $brass 0.7 'bowl'
    Art-Fill (P-Ellipse 64 59 46 18.5) -Color $red -Shadow '#5e1f1c' -Outline $l -Shade 0.3 -Round 5 -Dome 0 -InnerDark 0.5 -As 'in'
    $r = New-Object System.Random 21
    $kinds = @('#d6ad62', '#e9dfc4', '#86a05a', '#d6ad62', '#40382c'); $sets = @(@(), @(), @(), @(), @())
    $pts = @(32, 58, 48, 52, 64, 60, 80, 52, 96, 58, 42, 66, 58, 68, 74, 66, 88, 66, 64, 50)
    for ($i = 0; $i -lt $pts.Length; $i += 2) { $k = ($i / 2) % 5; $sets[$k] += P-Ellipse $pts[$i] ($pts[$i + 1] + 2) (7.5 + $r.NextDouble() * 2.5) (5.5 + $r.NextDouble() * 1.5) ($r.NextDouble() * 180) }
    for ($k = 0; $k -lt 5; $k++) { Art-Fill $sets[$k] -Color $kinds[$k] -Outline 2 -Shade 0.45 -Round 3 -Dome 0.3 -Clip 'in' }
}

Piece 'MisoCrock' 1.1 {
    Art-Fill @((P-Curve @(24, 48, 11, 74, 20, 100, 44, 113, 64, 115, 84, 113, 108, 100, 117, 74, 104, 48, 64, 42) 0.45), (P-Ellipse 64 50 42 13)) -Color '#4a3a33' -Shadow '#1d1614' -Outline $L -Shade 0.6 -Round 13 -Dome 0.35 -Spec 0.22 -As 'cr'
    Art-Highlight -X 30 -Y 84 -Rx 4 -Ry 14 -Angle 12 -Opacity 0.3 -Clip 'cr'
    # straw rope round the neck
    Ln @(12, 62, 38, 72, 64, 75, 90, 72, 116, 62) 7 $ink 1 'cr'
    Ln @(12, 62, 38, 72, 64, 75, 90, 72, 116, 62) 4 '#c2a770' 1 'cr'
    Flat (P-Ellipse 64 49 43 13.5) '#2f2420' $L
    Flat (P-Ellipse 64 45 37 11.5) $cedarD $l
    Flat (P-Ellipse 64 41 37 11.5) $cedarL $l 'lid'
    Ln @(31, 38, 97, 38) 1.3 $ink 0.4 'lid'; Ln @(28, 44, 100, 44) 1.3 $ink 0.4 'lid'
    Flat (P-RoundRect 64 39 34 8 2.5) $cedarD $L
}

Piece 'BarClock' 0.9 {
    Post 64 86 114
    Art-Fill (P-Ellipse 64 50 45 45) -Color $brass -Shadow $brassD -Outline $L -Shade 0.5 -Round 5 -Dome 0.1
    Flat (P-Ellipse 64 50 35 35) $paper $l 'face' $null 0.15 3
    $big = @(); $small = @()
    foreach ($i in 0..11) { $a = $i * 30 * [Math]::PI / 180; $c = [Math]::Cos($a); $s = [Math]::Sin($a); if ($i % 3 -eq 0) { $big += Bar (64 + $c * 23) (50 + $s * 23) (64 + $c * 31) (50 + $s * 31) 4.5 1 } else { $small += P-Ellipse (64 + $c * 28) (50 + $s * 28) 1.8 1.8 } }
    Art-Fill $big -Color $ink -Shade 0; Art-Fill $small -Color '#5a4c3c' -Shade 0
    Art-Fill (Bar 64 52 64 24 4 1.5) -Color $ink -Shade 0
    Art-Fill (Bar 62 50 82 60 5 1.5) -Color $ink -Shade 0
    Dots @(64, 50) 4 $red
    Art-Fill (P-Poly @(30, 62, 60, 14, 70, 14, 30, 80)) -Color '#ffffff' -Shade 0 -Opacity 0.25 -Clip 'face'
}

Piece 'SakeRack' 1.1 {
    # back rail, side rails, two cradles
    Flat @((P-RoundRect 64 22 100 9 2), (P-RoundRect 64 52 100 8 2), (P-RoundRect 64 92 100 8 2)) $cedarD $L
    foreach ($x in 36, 64, 92) {
        Flat (P-RoundRect $x 30 10 26 3) '#3b4a3c' $L
        Flat (P-RoundRect $x 19 12 9 2) $paper $l
        Art-Fill (P-RoundRect $x 76 25 66 10) -Color '#42523f' -Shadow '#1c241d' -Outline $L -Shade 0.55 -Round 8 -Dome 0.3 -Spec 0.25 -As 'bt'
        Art-Highlight -X ($x - 7) -Y 62 -Rx 2.5 -Ry 13 -Angle 0 -Opacity 0.45 -Clip 'bt'
        Flat (P-RoundRect $x 78 19 24 1.5) $paper 1.6 $null 'bt' 0.15 2
        Flat (P-Ellipse $x 78 4.5 4.5) $red 0
    }
    Flat @((P-RoundRect 14 66 11 100 3), (P-RoundRect 114 66 11 100 3)) $cedar $L
    Flat (P-RoundRect 64 110 110 14 3) $cedar $L 'fr'
    Grain 'fr' 10 104 118 116 3 -Seed 14
}

Piece 'Strongbox' 0.9 {
    Art-Fill (P-RoundRect 64 68 100 86 6) -Color $ironD -Outline $L -Shade 0.4 -Round 4 -Dome 0 -Mottle 0.06 -As 'box'
    Flat (P-RoundRect 64 46 100 42 6) $iron $l 'lid' 'box' 0.4 4
    Flat (P-RoundRect 64 44 36 7 2.5) '#0f0e0e' 1.6
    Flat @((P-RoundRect 28 68 12 90 1), (P-RoundRect 100 68 12 90 1)) '#34373b' 1.8 $null 'box' 0.3 2
    Dots @(28, 34, 28, 56, 28, 80, 28, 102, 100, 34, 100, 56, 100, 80, 100, 102) 2.8 '#8a8f94' 1.1
    Art-Fill (P-Poly @(34, 40, 62, 26, 70, 26, 34, 52)) -Color '#ffffff' -Shade 0 -Opacity 0.12 -Clip 'lid'
    Flat (P-RoundRect 64 70 30 8 2) '#34373b' 1.6
    Art-Fill (P-RoundRect 64 90 26 28 4) -Color $brass -Shadow $brassD -Outline $l -Shade 0.5 -Round 4 -Dome 0.1
    Flat @((P-Ellipse 64 86 4 4), (P-Poly @(62, 87, 66, 87, 67.5, 98, 60.5, 98))) '#16120e' 0 $null $null 0
}

Piece 'FramedFirst' 0.9 {
    Feet 64 106 26
    Frame 64 58 80 100 10 $cedar $paper 'f'
    Grain 'f' 22 8 106 108 5 -V -Seed 15
    Ln @(40, 26, 88, 26) 5 '#3a332b' 0.85 'fIn'
    foreach ($y in 38, 46, 54, 62, 70) { Ln @(40, $y, (88 - (($y * 7) % 13)), $y) 2 '#6a6154' 0.65 'fIn' }
    Ln @(40, 80, 62, 80) 2 '#6a6154' 0.65 'fIn'
    Flat (P-RoundRect 80 88 14 14 2) $red 1.6
}

function Paint-Broom([bool]$flip) {
    $m = { param([double[]]$p) if ($flip) { for ($i = 0; $i -lt $p.Length; $i += 2) { $p[$i] = 128 - $p[$i] } }; , $p }
    $h = & $m @(90, 10, 54, 84)
    Flat (Bar $h[0] $h[1] $h[2] $h[3] 7 3) $cedar $L
    Art-Fill (P-Poly (& $m @(43, 79, 61, 88, 66, 114, 50, 122, 30, 116, 14, 100))) -Color '#d3b565' -Shadow '#8c7136' -Outline $L -Shade 0.4 -Round 5 -Dome 0.1 -As 'straw'
    foreach ($e in @(@(47, 82, 22, 106), @(51, 84, 34, 114), @(55, 86, 48, 118), @(58, 87, 60, 114))) { Ln (& $m @($e[0], $e[1], $e[2], $e[3])) 1.5 '#5c4520' 0.6 'straw' }
    Ln (& $m @(36, 88, 50, 96, 64, 98)) 2.4 $red 0.95 'straw'
    Ln (& $m @(28, 98, 46, 108, 66, 108)) 2.4 $red 0.95 'straw'
    $b = & $m @(42, 76, 63, 86)
    Art-Fill (Bar $b[0] $b[1] $b[2] $b[3] 12 3) -Color $red -Shadow '#5e1f1c' -Outline $L -Shade 0.45 -Round 4 -Dome 0.2
}
Piece 'Broom' 1.0 { Paint-Broom $false }
Piece 'Broom_Shut' 1.0 { Paint-Broom $true }

Piece 'CookPortrait' 1.0 {
    Flat @((Bar 46 96 32 119 7), (Bar 82 96 96 119 7), (Bar 64 96 64 118 7)) $lacqD $L
    Art-Fill (P-RoundRect 64 56 84 100 3) -Color $brass -Shadow $brassD -Outline $L -Shade 0.5 -Round 4 -Dome 0 -As 'f'
    Flat (P-RoundRect 64 56 64 80 1.5) '#5d6f7c' $l 'in' $null 0.1 2
    Flat (P-Ellipse 64 104 34 26) '#e9e3d2' $l $null 'in' 0.3 6
    Flat (P-Poly @(58, 80, 70, 80, 64, 94)) '#d5a27c' 1.4 $null 'in' 0
    Flat (P-Ellipse 64 62 16 18) '#d9aa84' $l $null 'in' 0.4 8 0.3
    Flat (P-RoundRect 64 41 38 20 6) '#f1ece0' $l $null 'in' 0.3 5
    Flat (P-RoundRect 64 50 36 6 1) $indigo 1.4 $null 'in' 0
    Art-Fill @((P-Ellipse 58 62 2 2.4), (P-Ellipse 70 62 2 2.4)) -Color $ink -Shade 0
    Ln @(59, 70, 64, 72, 69, 70) 1.6 '#6a3a2c' 0.9
}

Piece 'TrophyLadle' 1.0 {
    Flat (P-RoundRect 64 106 96 30 4) $cedarD $L 'bs'
    Flat (P-RoundRect 64 96 96 12 3) $cedarL $l 'tp' 'bs'
    Grain 'bs' 18 102 110 120 3 -Seed 16
    Flat (P-RoundRect 64 110 36 10 1.5) $brass 1.8
    # the gallows it hangs from
    Flat (Bar 101 44 84 20 6) $lacq $L
    Flat (P-RoundRect 101 54 10 80 2) $lacqL $L
    Flat (P-RoundRect 72 15 68 9 2) $lacqL $L
    # the ladle: long handle, deep bowl seen a little from above
    Art-Fill (P-Tube @(50, 16, 52, 40, 49, 66) @(6, 6, 8)) -Color $silver -Shadow '#6c7477' -Outline $L -Shade 0.5 -Round 3 -Dome 0.3 -Spec 0.3
    Flat (P-RoundRect 50 15 13 9 3) $brass $l
    Art-Fill @((P-Ellipse 50 68 24 10), (P-Curve @(26, 68, 30, 84, 50, 93, 70, 84, 74, 68, 50, 60) 0.5)) -Color $silver -Shadow '#5d6569' -Outline $L -Shade 0.65 -Round 10 -Dome 0.5 -Spec 0.45 -As 'bowl'
    Art-Fill (P-Ellipse 50 68 19 6.5) -Color '#7b868a' -Shadow '#3f474b' -Outline 1.8 -Shade 0.3 -Round 3 -Dome 0 -Grad 0.5 -GradAngle 0 -Grad2 '#dfe5e5'
    Art-Highlight -X 38 -Y 80 -Rx 3 -Ry 7 -Angle 25 -Opacity 0.9 -Clip 'bowl'
}

Piece 'WhaleTooth' 1.0 {
    Board 'b'
    Art-Fill (P-Curve @(22, 92, 30, 106, 46, 108, 78, 84, 100, 50, 108, 20, 92, 34, 66, 60, 40, 78) 0.5) -Color '#e6d8ac' -Shadow '#9c8452' -Outline $L -Shade 0.6 -Round 10 -Dome 0.4 -As 'tooth'
    Art-Fill (P-Ellipse 30 98 16 14) -Color '#a8894f' -Shade 0 -Opacity 0.6 -Feather 4 -Clip 'tooth'
    Art-Crease -Points 38, 94, 70, 76, 96, 44 -Width 0.5, 2.2, 0.5 -Opacity 0.35 -Clip 'tooth'
    Art-Highlight -X 74 -Y 58 -Rx 20 -Ry 3 -Angle -48 -Opacity 0.5 -Clip 'tooth'
    Flat @((Bar 40 70 62 96 8 2), (Bar 76 38 96 60 7 2)) $brass $l
}

Piece 'WhaleHide' 1.0 {
    Board 'b'
    Art-Fill (P-Blob 64 64 42 36 0 0.2 7 5) -Color '#5d6f84' -Shadow '#2d3848' -Outline $L -Shade 0.45 -Round 6 -Dome 0.15 -Mottle 0.1 -Ragged 0.25 -As 'hide'
    Ln @(34, 76, 52, 62, 66, 68, 92, 48) 7 '#2a3442' 0.9 'hide'
    Ln @(34, 76, 52, 62, 66, 68, 92, 48) 3.6 '#d3c2bb' 1 'hide'
    foreach ($s in @(@(42, 62, 48, 74), @(57, 58, 61, 71), @(72, 56, 78, 68), @(84, 46, 90, 58))) { Ln $s 1.6 '#d3c2bb' 0.85 'hide' }
    Dots @(34, 50, 64, 34, 94, 68, 78, 90, 44, 88) 3 '#8a8f94'
}

Piece 'WhaleBarnacle' 1.0 {
    Board 'b'
    Art-Fill (P-Blob 64 66 44 42 0 0.08 6 6) -Color '#ddd6c2' -Shadow '#857c68' -Outline $L -Shade 0.65 -Round 16 -Dome 0.5 -Mottle 0.08 -As 'bn'
    foreach ($a in 20, 80, 140, 200, 260, 320) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); Ln @((64 + $c * 16), (62 + $s * 14), (64 + $c * 46), (66 + $s * 44)) 2.4 '#3a3226' 0.6 'bn' }
    Art-Fill @((P-Ring 64 65 34 32.6), (P-Ring 64 64 26 24.8)) -Color '#5a4f3c' -Shade 0 -Opacity 0.35 -Clip 'bn'
    Flat (P-Ellipse 64 61 19 16) '#2c1618' $L 'mouth' $null 0
    Art-Fill (P-Ellipse 64 63 13 10) -Color '#b23f33' -Shadow '#5e1c1a' -Shade 0.4 -Round 5 -Dome 0.3 -Clip 'mouth'
    Ln @(64, 55, 64, 71) 1.8 '#2c1618' 0.9 'mouth'
}

# ---------------------------------------------------------------------------------------------- contact sheet
if (-not $Sheet) { $Sheet = Join-Path $env:TEMP 'furnitureB_sheet.png' }
$cols = 9; $n = $files.Count; $rows = [int][Math]::Ceiling($n / [double]$cols)
$big = 158; $small = 82
$cs = New-Object OsArt.Canvas ($cols * $big), ($rows * $big + $rows * $small + 12), 1
$cs.FillAll('#6e6455')
for ($i = 0; $i -lt $n; $i++) {
    $f = $files[$i]; if (-not (Test-Path $f[0])) { continue }
    $s = [OsArt.Canvas]::Load($f[0]); $cx = $i % $cols; $cy = [Math]::Floor($i / $cols)
    $d = [int](128 * $f[1]); $cs.Blit($s, 0, 0, $s.W, $s.H, ($cx * $big + [int](($big - $d) / 2)), ($cy * $big + [int](($big - $d) / 2)), $d, $d, 1, $false)
    $d = [int](64 * $f[1]); $cs.Blit($s, 0, 0, $s.W, $s.H, ($cx * $big + [int](($big - $d) / 2)), ($rows * $big + 12 + $cy * $small + [int](($small - $d) / 2)), $d, $d, 1, $false)
}
$dir = Split-Path -Parent $Sheet; if (-not (Test-Path $dir)) { New-Item -ItemType Directory -Force $dir | Out-Null }
$cs.Save($Sheet, $false)
Write-Host "sheet: $Sheet"
