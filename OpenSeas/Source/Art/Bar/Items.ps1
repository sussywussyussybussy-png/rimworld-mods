# Open Seas sushi bar: ingredients, drinks and small items (batch B), painted with ..\Toolkit.ps1.
#   powershell -NoProfile -ExecutionPolicy Bypass -File Items.ps1 [-Only Sake,Miso] [-Sheet <contact sheet .png>]
# Rewrites every PNG of the batch under Textures\OpenSeas\Cooking (128 px, RimWorld item style: dark contour,
# soft shading lit from the upper left, muted colours, no ground shadow). -Sheet also writes a contact sheet
# (each texture at 128 and 64 px on ground brown, through an alpha test like the Cutout shader).
param([string]$Tex = (Join-Path $PSScriptRoot '..\..\..\Textures\OpenSeas\Cooking'), [string[]]$Only = @(), [string]$Sheet = '')
. "$PSScriptRoot\..\Toolkit.ps1"
$Tex = [System.IO.Path]::GetFullPath($Tex)
$Only = @($Only | ForEach-Object { $_ -split "," } | Where-Object { $_ })
$sw = [Diagnostics.Stopwatch]::StartNew()
$L = 2.2            # inner line weight
$script:Written = New-Object 'System.Collections.Generic.List[string]'

function New-Item128([int]$Seed = 1) { Art-New -Size 128 -SS 3 -DrawSize 1 -Line 2.2 -Seed $Seed }
function Save-Item([string]$Rel, [double]$AO = 0.22, [double]$Line = 3.6) {
    Art-Outline -Width $Line
    Art-AO -Amount $AO -Round 5
    Art-Grain -Amount 0.018
    $p = Join-Path $Tex $Rel
    Art-Save $p -Quiet
    # a contour that reaches the canvas edge would be cut off in game: shrink such a picture to fit with a margin
    $st = $global:Art.C.Stats()
    if ($st -match 'bbox (\d+),(\d+) - (\d+),(\d+)') {
        $lo = [Math]::Min([int]$Matches[1], [int]$Matches[2]); $hi = [Math]::Max([int]$Matches[3], [int]$Matches[4])
        if ($lo -lt 3 -or $hi -gt 125) { [OsArt.Canvas]::Load($p).Fit(128, 3).Save($p, $true); $st = 'refitted' }
    }
    Write-Host ("  saved " + $Rel + "   " + $st)
    $script:Written.Add($p)
}
# mirrored profile: pairs (dx, y) down the right-hand side, top to bottom -> closed smooth shape about x = cx
function P-Prof([double]$Cx, [double[]]$P, [double]$Tension = 0.45, [double]$Rot = 0, [double]$Sx = 1, [double]$Sy = 1, [double]$Oy = 0) {
    $n = $P.Length / 2; $pts = @()
    for ($i = 0; $i -lt $n; $i++) { $pts += ($Cx + $P[2 * $i] * $Sx); $pts += ($Oy + $P[2 * $i + 1] * $Sy) }
    for ($i = $n - 1; $i -ge 0; $i--) { $pts += ($Cx - $P[2 * $i] * $Sx); $pts += ($Oy + $P[2 * $i + 1] * $Sy) }
    P-Curve $pts $Tension
}
# a shallow dish seen from above at a tilt: rim, well
function Paint-Dish([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [string]$Color = '#3d3a3c', [string]$As = 'well', [double]$Depth = 7) {
    Art-Fill (P-Ellipse $X ($Y + $Depth) ($Rx * 0.8) ($Ry * 0.8)), (P-Ellipse $X $Y $Rx $Ry) -Color (Art-Tone $Color 0.75) -Outline $L -Round 5 -Shade 0.5
    Art-Fill (P-Ellipse $X $Y $Rx $Ry) -Color $Color -Outline $L -Round 3 -Dome 0.1 -Shade 0.35
    Art-Fill (P-Ellipse $X ($Y + 1) ($Rx - 6) ($Ry - 4.5)) -Color (Art-Tone $Color 0.72) -Outline 1.4 -Round 4 -Dome 0 -Shade 0.3 -Grad 0.35 -GradAngle 250 -As $As
}
# a deep bowl / cup seen at a tilt: wall below, elliptical mouth on top. Leaves the mouth as mask $As.
function Paint-Bowl([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [double]$H, [string]$Color, [string]$Inside, [string]$As = 'mouth', [double]$Foot = 0.55, [double]$Lip = 3.5) {
    $wall = P-Curve @(($X - $Rx), $Y, ($X - $Rx * 0.93), ($Y + $H * 0.5), ($X - $Rx * $Foot), ($Y + $H), $X, ($Y + $H + $Ry * $Foot * 0.55), ($X + $Rx * $Foot), ($Y + $H), ($X + $Rx * 0.93), ($Y + $H * 0.5), ($X + $Rx), $Y) 0.4
    Art-Fill $wall, (P-Ellipse $X $Y $Rx $Ry) -Color $Color -Outline $L -Round 9 -Dome 0.3 -Shade 0.6 -As bowlwall
    Art-Fill (P-Ellipse $X $Y $Rx $Ry) -Color (Art-Tone $Color 1.18) -Outline 1.6 -Round 2 -Dome 0 -Shade 0.25
    Art-Fill (P-Ellipse $X ($Y + 0.6) ($Rx - $Lip) ($Ry - $Lip * 0.75)) -Color $Inside -Outline 1.4 -Round 4 -Dome 0 -Shade 0.3 -Grad 0.3 -GradAngle 250 -As $As
}

# ---------------------------------------------------------------------------------------------------------------------
# bottles
# ---------------------------------------------------------------------------------------------------------------------
# sake flask (tokkuri): pale stoneware, pinched neck, flared lip, indigo band. Base at (x, yb), s = scale.
function Paint-Tokkuri([double]$X, [double]$Yb, [double]$S = 1, [string]$Clay = '#cfc8b4', [string]$Band = '#3f5878') {
    $pr = @(7, -86, 8.5, -82, 5.5, -72, 6, -62, 17, -48, 20, -30, 19, -12, 15, -2, 8, 1)
    $pts = @(); for ($i = 0; $i -lt $pr.Length; $i += 2) { $pts += $pr[$i] * $S; $pts += $pr[$i + 1] * $S }
    $nm = "tok$X"
    Art-Fill (P-Prof $X $pts 0.45 0 1 1 $Yb) -Color $Clay -Outline $L -Round (9 * $S) -Dome 0.35 -Shade 0.6 -Mottle 0.05 -As $nm
    Art-Fill (P-Curve @(($X - 22 * $S), ($Yb - 40 * $S), $X, ($Yb - 35 * $S), ($X + 22 * $S), ($Yb - 40 * $S), ($X + 22 * $S), ($Yb - 22 * $S), $X, ($Yb - 16 * $S), ($X - 22 * $S), ($Yb - 22 * $S)) 0.3) -Color $Band -Round 8 -Shade 0.55 -Clip $nm -Atop
    Art-Fill (P-Ellipse $X ($Yb - 28 * $S) (5.5 * $S)) -Color (Art-Tone $Clay 1.05) -Shade 0.2 -Round 2 -Clip $nm -Atop
    Art-Fill (P-Ellipse $X ($Yb - 85 * $S) (6.5 * $S) (2.6 * $S)) -Color '#3a3632' -Outline 1.2 -Shade 0.1
    Art-Highlight -X ($X - 9 * $S) -Y ($Yb - 46 * $S) -Rx (2.2 * $S) -Ry (7 * $S) -Angle 15 -Opacity 0.4 -Clip $nm
}
function Paint-SakeCup([double]$X, [double]$Y, [double]$S = 1) {
    Paint-Bowl $X $Y (13 * $S) (6 * $S) (13 * $S) '#cfc8b4' '#e6e2d2' -As "cup$X" -Foot 0.6 -Lip 2.5
    Art-Fill (P-Ellipse $X ($Y + 1) (8.5 * $S) (3.4 * $S)) -Color '#aebfc0' -Shade 0.1 -Outline 1
}
# soy bottle: tall dark stoneware, straight sides, red stopper, cream label
function Paint-SoyBottle([double]$X, [double]$Yb, [double]$S = 1) {
    $pr = @(6.5, -80, 7, -66, 9, -60, 17, -52, 18.5, -30, 18.5, -8, 16, -1, 9, 1)
    $pts = @(); for ($i = 0; $i -lt $pr.Length; $i += 2) { $pts += $pr[$i] * $S; $pts += $pr[$i + 1] * $S }
    $nm = "soy$X"
    Art-Fill (P-RoundRect $X ($Yb - 84 * $S) (17 * $S) (13 * $S) (3 * $S)) -Color '#a8392f' -Outline $L -Round 4 -Shade 0.6
    Art-Fill (P-Prof $X $pts 0.3 0 1 1 $Yb) -Color '#3b2a25' -Outline $L -Round (8 * $S) -Dome 0.3 -Shade 0.65 -LightMix 0.3 -As $nm
    Art-Fill (P-RoundRect $X ($Yb - 27 * $S) (27 * $S) (25 * $S) 2) -Color '#d9cfb0' -Outline 1.5 -Round 7 -Shade 0.5 -Clip $nm
    Art-Fill (P-RoundRect $X ($Yb - 30 * $S) (15 * $S) (5 * $S) 1), (P-RoundRect $X ($Yb - 22 * $S) (9 * $S) (4 * $S) 1) -Color '#4a3a33' -Shade 0 -Clip $nm
    Art-Highlight -X ($X - 10 * $S) -Y ($Yb - 46 * $S) -Rx (2 * $S) -Ry (5 * $S) -Angle 10 -Opacity 0.35 -Clip $nm
}

function Scale-Prof([double[]]$P, [double]$S) { $o = @(); foreach ($v in $P) { $o += $v * $S }; , $o }
# a small heap (grated radish, salt, paste ...)
function Paint-Heap([double]$X, [double]$Y, [double]$R, [string]$Color, [double]$Squash = 0.68, [string]$As = 'heap', [int]$Count = 7, [int]$Seed = 3, [string]$Shadow = '', [string]$Light = '') {
    $st = @{ Shade = 0.7; Round = ($R * 0.42); Dome = 0.6; ShadowMul = 0.5 }
    if ($Shadow) { $st.Shadow = $Shadow }; if ($Light) { $st.Light = $Light }
    Art-Lobes -X $X -Y $Y -R $R -Count $Count -SquashY $Squash -LobeSize 0.42 -Spread 0.62 -Color $Color -Outline 1.9 -Seed $Seed -As $As -Style $st
    # the engine models pale heaps weakly: add a soft core shadow on the side away from the light
    $sh = if ($Shadow) { $Shadow } else { Art-Tone $Color 0.5 }
    Art-Fill (P-Ellipse ($X + $R * 0.38) ($Y + $R * $Squash * 0.42) ($R * 0.72) ($R * $Squash * 0.6) 20) -Color $sh -Shade 0 -Feather ($R * 0.2) -Opacity 0.8 -Clip $As
}
function Paint-Leaf([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [double]$Rot, [string]$Color, [double]$Line = 1.5) {
    Art-Fill (P-Almond $X $Y $Rx $Ry 0.9 $Rot) -Color $Color -Outline $Line -Round 3 -Shade 0.5 -Dome 0.2
    $a = $Rot * [Math]::PI / 180; $c = [Math]::Cos($a) * $Rx * 0.8; $s = [Math]::Sin($a) * $Rx * 0.8
    Art-Fill (P-Line @(($X - $c), ($Y - $s), ($X + $c), ($Y + $s))) -Stroke 1 -Color (Art-Tone $Color 0.55) -Shade 0 -Opacity 0.7 -Atop
}
# fish stock: an iron pot of clear golden stock with a ladle. (x, y) = centre of the mouth.
function Paint-StockPot([double]$X, [double]$Y, [double]$S = 1) {
    Art-Fill (P-RoundRect ($X - 41 * $S) ($Y + 7 * $S) (16 * $S) (9 * $S) (3 * $S)), (P-RoundRect ($X + 41 * $S) ($Y + 7 * $S) (16 * $S) (9 * $S) (3 * $S)) -Color '#33363c' -Outline $L -Round 3 -Shade 0.5
    Paint-Bowl $X $Y (38 * $S) (17 * $S) (36 * $S) '#4b5059' '#2b2d32' -As "pot$X" -Foot 0.86 -Lip (4 * $S)
    Art-Fill (P-Ellipse $X ($Y + 2 * $S) (31.5 * $S) (12.5 * $S)) -Color '#d6a548' -Light '#efcf7a' -Shadow '#a8762c' -Outline 1.5 -Shade 0.45 -Round 5 -Dome 0.2 -As "st$X"
    Art-Fill (P-Ellipse ($X - 10 * $S) ($Y - 2 * $S) (13 * $S) (3.2 * $S) -8) -Color '#f6e3a4' -Shade 0 -Opacity 0.75 -Feather 0.8 -Clip "st$X"
    Art-Fill (P-Ring ($X + 6 * $S) ($Y + 7 * $S) (3.4 * $S) (2 * $S)), (P-Ring ($X - 14 * $S) ($Y + 6 * $S) (2.6 * $S) (1.5 * $S)), (P-Ring ($X + 18 * $S) ($Y + 1 * $S) (2.4 * $S) (1.4 * $S)) -Color '#f3dc98' -Shade 0 -Opacity 0.8 -Clip "st$X"
    Art-Fill (P-Tube @(($X + 9 * $S), ($Y + 4 * $S), ($X + 34 * $S), ($Y - 25 * $S)) @((5.5 * $S), (5 * $S))) -Color '#9a7248' -Outline 1.7 -Round 2 -Shade 0.5
}

$Items = [ordered]@{}
$Items.Sake = {
    foreach ($v in 'a', 'b', 'c', '') {
        New-Item128
        if ($v -eq 'a' -or $v -eq '') { Paint-Tokkuri 52 114 1.22; Paint-SakeCup 99 94 1.2 }
        elseif ($v -eq 'b') { Paint-Tokkuri 44 98 1.0; Paint-Tokkuri 87 118 1.08 }
        else { Paint-Tokkuri 64 84 0.86; Paint-Tokkuri 34 108 0.92; Paint-Tokkuri 93 118 0.97 }
        if ($v) { Save-Item "Sake\Sake_$v.png" } else { Save-Item 'Sake.png' }
    }
}
$Items.AgedSake = {
    New-Item128
    $x = 50; $yb = 117; $s = 1.2
    $pr = Scale-Prof @(8, -76, 9, -70, 7, -64, 10, -56, 25, -42, 29, -24, 26, -7, 17, 0, 9, 2) $s
    Art-Fill (P-Prof $x $pr 0.45 0 1 1 $yb) -Color '#b87a34' -Grad 0.75 -GradAngle 90 -Grad2 '#5e3422' -Outline $L -Round 12 -Dome 0.35 -Shade 0.6 -As b
    Art-Fill (P-Curve @(10, 0, 90, 0, 90, ($yb - 44 * $s), 74, ($yb - 36 * $s), 62, ($yb - 46 * $s), 50, ($yb - 34 * $s), 38, ($yb - 45 * $s), 26, ($yb - 38 * $s), 10, ($yb - 46 * $s)) 0.4) -Color '#4c2c20' -Round 9 -Shade 0.55 -Clip b -Atop
    Art-Fill (P-Prof $x (Scale-Prof @(6, -89, 12, -84, 13, -72, 10, -67) $s) 0.5 0 1 1 $yb) -Color '#d9cfb4' -Outline $L -Round 5 -Shade 0.55
    Art-Fill (P-RoundRect $x ($yb - 68 * $s) (25 * $s) (5.5 * $s) 2) -Color '#9a382e' -Outline 1.5 -Round 2 -Shade 0.5
    Art-Fill (P-Tube @(($x + 9 * $s), ($yb - 66 * $s), ($x + 15 * $s), ($yb - 56 * $s)) @(3.5, 3)), (P-Tube @(($x + 7 * $s), ($yb - 66 * $s), ($x + 8 * $s), ($yb - 54 * $s)) @(3.5, 3)) -Color '#9a382e' -Outline 1.3 -Shade 0.4
    Art-Highlight -X ($x - 14 * $s) -Y ($yb - 30 * $s) -Rx 2.6 -Ry 9 -Angle 15 -Opacity 0.4 -Clip b
    Paint-Bowl 101 92 16 7.5 16 '#70452e' '#4a2c20' -As cup -Foot 0.6 -Lip 2.8
    Art-Fill (P-Ellipse 101 93.2 10.5 4.2) -Color '#d39c48' -Shade 0.1 -Outline 1
    Save-Item 'AgedSake.png'
}
$Items.SoySauce = {
    foreach ($v in 'a', 'b', 'c', '') {
        New-Item128
        if ($v -eq 'a' -or $v -eq '') { Paint-SoyBottle 64 119 1.2 }
        elseif ($v -eq 'b') { Paint-SoyBottle 42 102 1.0; Paint-SoyBottle 86 119 1.06 }
        else { Paint-SoyBottle 64 88 0.86; Paint-SoyBottle 36 110 0.92; Paint-SoyBottle 92 119 0.96 }
        if ($v) { Save-Item "SoySauce\SoySauce_$v.png" } else { Save-Item 'SoySauce.png' }
    }
}
$Items.AgedSoy = {
    New-Item128
    $x = 64; $yb = 120; $s = 1.16
    Art-Fill (P-RoundRect $x ($yb - 82 * $s) (17 * $s) (13 * $s) 3) -Color '#b89260' -Outline $L -Round 4 -Shade 0.6
    Art-Fill (P-Prof $x (Scale-Prof @(7.5, -76, 8, -64, 21, -55, 24, -46, 24, -8, 20, 0, 10, 2) $s) 0.3 0 1 1 $yb) -Color '#2a2326' -Outline $L -Round 9 -Dome 0.3 -Shade 0.7 -LightMix 0.34 -As b
    Art-Fill (P-RoundRect $x ($yb - 66 * $s) (21 * $s) (5 * $s) 2) -Color '#cdbd92' -Outline 1.4 -Round 2 -Shade 0.5
    Art-Fill (P-RoundRect $x ($yb - 27 * $s) (60 * $s) (30 * $s) 1) -Color '#c4924a' -Outline 1.5 -Round 9 -Shade 0.55 -Clip b
    Art-Fill (P-RoundRect $x ($yb - 27 * $s) (60 * $s) (6 * $s) 1) -Color '#5a2f22' -Shade 0 -Clip b
    Art-Fill (P-Ellipse $x ($yb - 27 * $s) (9 * $s)) -Color '#5a2f22' -Shade 0 -Clip b
    Art-Fill (P-Ellipse $x ($yb - 27 * $s) (5 * $s)) -Color '#c4924a' -Shade 0 -Clip b
    Art-Highlight -X ($x - 14 * $s) -Y ($yb - 50 * $s) -Rx 2.2 -Ry 5 -Angle 10 -Opacity 0.35 -Clip b
    Save-Item 'AgedSoy.png'
}
$Items.VintageSoy = {
    New-Item128
    $x = 64; $yb = 120; $s = 1.2
    Art-Fill (P-RoundRect $x ($yb - 85 * $s) (15 * $s) (10 * $s) 2) -Color '#c7a244' -Outline $L -Round 4 -Shade 0.6
    Art-Fill (P-Prof $x (Scale-Prof @(5.5, -82, 6, -60, 12, -52, 27, -37, 30, -20, 26, -5, 16, 1, 8, 2) $s) 0.4 0 1 1 $yb) -Color '#231d22' -Outline $L -Round 11 -Dome 0.4 -Shade 0.7 -LightMix 0.34 -Spec 0.35 -As b
    Art-Fill (P-Poly @(($x - 4), ($yb - 22 * $s), ($x - 17), ($yb - 2 * $s), ($x - 9), ($yb - 3 * $s), ($x - 7), ($yb + 1), ($x + 3), ($yb - 20 * $s))), (P-Poly @(($x + 2), ($yb - 22 * $s), ($x + 15), ($yb - 4 * $s), ($x + 9), ($yb - 5 * $s), ($x + 6), ($yb - 1), ($x - 2), ($yb - 20 * $s))) -Color '#a8362e' -Outline 1.4 -Round 2 -Shade 0.4 -Clip b
    Art-Fill (P-Blob $x ($yb - 26 * $s) (13.5 * $s) (13.5 * $s) 0 0.06 9 4) -Color '#c7a244' -Outline 1.8 -Round 4 -Shade 0.7
    Art-Fill (P-Ring $x ($yb - 26 * $s) (8.5 * $s) (6 * $s)) -Color '#8a6a24' -Shade 0 -Opacity 0.85
    Art-Fill (P-Ellipse $x ($yb - 26 * $s) (2.6 * $s)) -Color '#8a6a24' -Shade 0 -Opacity 0.85
    Art-Fill (P-RoundRect $x ($yb - 62 * $s) (15 * $s) (4.5 * $s) 2) -Color '#a8362e' -Outline 1.3 -Round 2 -Shade 0.4
    Art-Highlight -X ($x - 16 * $s) -Y ($yb - 32 * $s) -Rx 2.4 -Ry 7 -Angle 25 -Opacity 0.35 -Clip b
    Save-Item 'VintageSoy.png'
}
$Items.WhaleOil = {
    New-Item128
    $x = 64; $yb = 118; $s = 1.24
    Art-Fill (P-RoundRect $x ($yb - 73 * $s) (21 * $s) (14 * $s) 3) -Color '#a8845a' -Outline $L -Round 4 -Shade 0.6 -Mottle 0.1 -MottleScale 4
    Art-Fill (P-Prof $x (Scale-Prof @(11, -68, 13.5, -64, 12, -58, 26, -48, 31, -30, 29, -10, 20, 0, 10, 2) $s) 0.42 0 1 1 $yb) -Color '#bcc8b8' -Outline $L -Round 12 -Dome 0.35 -Shade 0.5 -As b
    Art-Fill (P-Curve @(0, ($yb - 44 * $s), 40, ($yb - 41 * $s), 64, ($yb - 40 * $s), 88, ($yb - 41 * $s), 128, ($yb - 44 * $s), 128, 128, 0, 128) 0.3) -Color '#c9ac54' -Light '#e2cf8c' -Shadow '#967428' -Round 12 -Dome 0.4 -Shade 0.6 -Clip b -Atop -As oil
    Art-Fill (P-Ellipse $x ($yb - 43 * $s) (25 * $s) (4.5 * $s)) -Color '#e0cf90' -Shade 0 -Outline 1.2 -OutlineOpacity 0.6 -Clip b
    Art-Fill (P-Ellipse ($x + 8 * $s) ($yb - 18 * $s) (10 * $s) (9 * $s)) -Color '#7fc8b4' -Shade 0 -Feather 5 -Opacity 0.28 -Clip oil
    Art-Fill (P-RoundRect $x ($yb - 61 * $s) (27 * $s) (5 * $s) 2) -Color '#5c4a3a' -Outline 1.4 -Round 2 -Shade 0.4
    Art-Highlight -X ($x - 17 * $s) -Y ($yb - 28 * $s) -Rx 3 -Ry 11 -Angle 12 -Opacity 0.55 -Clip b
    Save-Item 'WhaleOil.png'
}
$Items.Perfume = {
    New-Item128
    Art-Fill (P-RoundRect 64 46 20 16 3) -Color '#c7a244' -Outline $L -Round 4 -Shade 0.6
    Art-Fill (P-Ellipse 64 27 16 15) -Color '#b4c0c6' -Shadow '#7f8f9a' -Outline $L -Round 9 -Dome 0.5 -Shade 0.6 -Spec 0.5 -As stop
    Art-Fill (P-RoundRect 64 84 66 62 13) -Color '#c5cdd0' -Shadow '#7f8f9a' -Outline $L -Round 9 -Dome 0.25 -Shade 0.5 -As b
    Art-Fill (P-RoundRect 64 90 52 42 9) -Color '#c48684' -Light '#e2b3a8' -Shadow '#8a4f58' -Outline 1.4 -OutlineOpacity 0.7 -Round 9 -Dome 0.3 -Shade 0.6 -Clip b -As liq
    Art-Fill (P-Ellipse 64 70.5 24.5 3.6) -Color '#e6beb2' -Shade 0 -Clip liq
    Art-Highlight -X 43 -Y 84 -Rx 2.6 -Ry 16 -Angle 0 -Opacity 0.6 -Clip b
    Art-Highlight -X 58 -Y 21 -Rx 4 -Ry 2.4 -Angle -30 -Opacity 0.5 -Clip stop
    Save-Item 'Perfume.png'
}
$Items.SquidInk = {
    New-Item128
    $x = 64; $yb = 118; $s = 1.5
    Art-Fill (P-RoundRect $x ($yb - 57 * $s) (21 * $s) (13 * $s) 3) -Color '#a8845a' -Outline $L -Round 4 -Shade 0.6 -Mottle 0.1 -MottleScale 4
    Art-Fill (P-Prof $x (Scale-Prof @(13, -52, 15.5, -48, 13, -43, 28, -33, 33, -17, 28, -4, 17, 1, 8, 2) $s) 0.42 0 1 1 $yb) -Color '#8a9098' -Outline $L -Round 13 -Dome 0.4 -Shade 0.6 -As b
    Art-Fill (P-Ellipse $x ($yb - 46 * $s) (16 * $s) (5.5 * $s)), (P-Drop ($x - 14 * $s) ($yb - 44 * $s) (26 * $s) (9 * $s) 100), (P-Drop ($x + 2 * $s) ($yb - 44 * $s) (38 * $s) (11 * $s) 88), (P-Drop ($x + 15 * $s) ($yb - 44 * $s) (20 * $s) (8 * $s) 78) -Color '#17141c' -Round 3 -Shade 0.4 -Spec 0.5 -Clip b
    Art-Fill (P-RoundRect $x ($yb - 16 * $s) (70 * $s) (5 * $s) 1) -Color '#4f5a6a' -Shade 0 -Opacity 0.55 -Clip b -Atop
    Art-Highlight -X ($x - 20 * $s) -Y ($yb - 22 * $s) -Rx 3 -Ry 9 -Angle 20 -Opacity 0.4 -Clip b
    Save-Item 'SquidInk.png'
}
$Items.FishStock = {
    foreach ($v in 'a', 'b', 'c', '') {
        New-Item128
        if ($v -eq 'a' -or $v -eq '') { Paint-StockPot 62 62 1.17 }
        elseif ($v -eq 'b') { Paint-StockPot 44 46 0.8; Paint-StockPot 82 80 0.84 }
        else { Paint-StockPot 64 36 0.68; Paint-StockPot 36 68 0.72; Paint-StockPot 90 84 0.75 }
        if ($v) { Save-Item "FishStock\FishStock_$v.png" } else { Save-Item 'FishStock.png' }
    }
}
$Items.Miso = {
    New-Item128
    Paint-Bowl 64 46 49 22 56 '#b58e5a' '#5a3f2a' -As mouth -Foot 0.86 -Lip 4.5
    foreach ($dx in -34, -18, 0, 18, 34) { Art-Crease -Points @((64 + $dx), 52, (64 + $dx * 0.9), 112) -Width 1.4, 1.6, 1.4 -Opacity 0.4 -Clip bowlwall }
    Art-Fill (P-Line @(13, 62, 38, 80, 64, 85, 90, 80, 115, 62)), (P-Line @(18, 90, 40, 105, 64, 109, 88, 105, 110, 90)) -Stroke 6 -Color '#3d3530' -Outline 1.2 -Round 2 -Shade 0.4 -Clip bowlwall
    Art-Fill (P-Curve @(21, 46, 36, 27, 64, 19, 92, 27, 107, 46, 92, 59, 64, 63, 36, 59) 0.5) -Color '#b0783c' -Shadow '#6e431f' -Light '#d6a468' -Outline 1.9 -Round 14 -Dome 0.5 -Shade 0.7 -Mottle 0.06 -MottleScale 5 -As heap
    Art-Crease -Points @(36, 44, 50, 34, 68, 32, 82, 38) -Width 0.8, 3, 3, 0.8 -Opacity 0.35 -Clip heap
    Art-Crease -Points @(44, 52, 60, 46, 76, 48) -Width 0.8, 2.4, 0.8 -Opacity 0.3 -Clip heap
    Art-Fill (P-Tube @(84, 40, 110, 10) @(8, 10)) -Color '#c9a878' -Outline 1.7 -Round 2 -Shade 0.5
    Art-Highlight -X 48 -Y 29 -Rx 10 -Ry 3 -Angle -18 -Opacity 0.3 -Clip heap
    Save-Item 'Miso.png'
}
$Items.AgedMiso = {
    New-Item128
    Art-Fill (P-Prof 64 @(33, 38, 38, 46, 47, 62, 49, 86, 41, 108, 26, 117, 10, 119) 0.45) -Color '#57413b' -Outline $L -Round 13 -Dome 0.4 -Shade 0.7 -Spec 0.3 -As b
    Art-Fill (P-Line @(15, 66, 40, 80, 64, 84, 88, 80, 113, 66)) -Stroke 4.5 -Color '#cdbd92' -Outline 1.2 -Round 1.5 -Shade 0.4 -Clip b
    Art-Fill (P-RoundRect 86 92 20 24 2 -8) -Color '#ddd3b8' -Outline 1.5 -Round 2 -Shade 0.3
    Art-Fill (P-RoundRect 89 97 8 8 1 -8) -Color '#a8362e' -Shade 0.2
    Art-Fill (P-RoundRect 85 85 12 2.4 1 -8), (P-RoundRect 83 90 8 2.4 1 -8) -Color '#4a3a33' -Shade 0
    Art-Fill (P-Line @(84, 80, 86, 84)) -Stroke 1.6 -Color '#cdbd92' -Shade 0
    Art-Fill (P-Ellipse 64 38 37 16.5) -Color '#735a50' -Outline $L -Round 3 -Dome 0 -Shade 0.4
    Art-Fill (P-Ellipse 64 38.6 31 12.5) -Color '#2c1f1c' -Outline 1.4 -Shade 0.1 -As mouth
    Art-Fill (P-Curve @(36, 38, 46, 25, 64, 20, 82, 25, 92, 38, 82, 47, 64, 50, 46, 47) 0.5) -Color '#74382a' -Shadow '#3a1712' -Light '#a8604a' -Outline 1.9 -Round 11 -Dome 0.5 -Shade 0.7 -As heap
    Art-Crease -Points @(46, 38, 58, 30, 72, 30, 82, 36) -Width 0.8, 2.6, 2.6, 0.8 -Opacity 0.35 -Clip heap
    Art-Highlight -X 54 -Y 27 -Rx 8 -Ry 2.4 -Angle -15 -Opacity 0.3 -Clip heap
    Art-Highlight -X 32 -Y 72 -Rx 3 -Ry 12 -Angle 12 -Opacity 0.3 -Clip b
    Save-Item 'AgedMiso.png'
}
$Items.Pickles = {
    New-Item128
    Art-Fill (P-Ellipse 13 68 9 7), (P-Ellipse 115 68 9 7) -Color '#6f8a80' -Outline $L -Round 3 -Shade 0.5
    Paint-Bowl 64 50 47 23 50 '#93aba0' '#465850' -As mouth -Foot 0.72 -Lip 5
    Art-Fill (P-Line @(14, 74, 40, 91, 64, 95, 88, 91, 114, 74)) -Stroke 7 -Color '#4f6f86' -Shade 0.2 -Round 2 -Clip bowlwall
    Art-Fill (P-Ellipse 64 52 39 17) -Color '#b9b48a' -Shade 0.2 -Outline 1.2 -Clip mouth
    Art-Fill (P-RoundRect 44 44 20 9 3 -25), (P-RoundRect 86 58 20 9 3 20), (P-RoundRect 70 38 16 8 3 60) -Color '#6f9a48' -Outline 1.4 -Round 3 -Shade 0.5
    Art-Fill (P-Ellipse 60 54 13 9 -10), (P-Ellipse 84 42 12 8.5 15), (P-Ellipse 38 58 11 8 20) -Color '#dcc462' -Outline 1.4 -Round 3 -Shade 0.4
    Art-Fill (P-Ellipse 60 54 7 4.5 -10), (P-Ellipse 84 42 6.5 4.2 15), (P-Ellipse 38 58 6 4 20) -Color '#ecdc94' -Shade 0 -Opacity 0.8
    Art-Fill (P-RoundRect 62 40 15 8 2 30), (P-RoundRect 100 48 13 8 2 -40), (P-RoundRect 30 48 12 7 2 -30) -Color '#ebe7d6' -Outline 1.4 -Round 3 -Shade 0.5
    Save-Item 'Pickles.png'
}
$Items.TeaLeaves = {
    New-Item128
    Paint-Dish 64 72 57 38 '#b99a60' well 7
    Paint-Heap 64 62 30 '#3f5c36' 0.7 heap 8 2
    $lv = @(@(40, 62, 15, 6, -35, '#587a3e'), @(88, 60, 15, 6, 30, '#4a6c38'), @(62, 44, 14, 6, 8, '#6a8c48'), @(52, 78, 15, 6, 20, '#4a6c38'), @(80, 80, 14, 6, -20, '#587a3e'),
        @(66, 62, 15, 6.5, -50, '#6a8c48'), @(28, 78, 12, 5, 50, '#3f6032'), @(100, 76, 12, 5, -40, '#6a8c48'), @(46, 46, 11, 5, 60, '#3f6032'), @(84, 44, 11, 5, -60, '#4a6c38'))
    foreach ($l in $lv) { Paint-Leaf $l[0] $l[1] $l[2] $l[3] $l[4] $l[5] }
    Save-Item 'TeaLeaves.png'
}
$Items.TeaPot = {
    New-Item128
    Art-Fill (P-Arc 54 56 30 38 190 160) -Stroke 6.5 -Color '#33373c' -Outline $L -Round 2 -Shade 0.5
    Art-Fill (P-Tube @(26, 78, 12, 66, 6, 52) @(17, 11, 8)) -Color '#3c4147' -Outline $L -Round 4 -Shade 0.6
    Art-Fill (P-Ellipse 54 80 40 31) -Color '#454b52' -Outline $L -Round 16 -Dome 0.5 -Shade 0.7 -As b
    Art-Scatter -In b -Kind Bump -Count 16 -Size 2.6, 3.4 -MinDist 11 -Margin 6 -Seed 4
    Art-Fill (P-Ellipse 54 57 25 9.5) -Color '#565d66' -Outline $L -Round 4 -Dome 0.3 -Shade 0.5
    Art-Fill (P-Ellipse 54 50 7 5.5) -Color '#565d66' -Outline 1.8 -Round 3 -Shade 0.6
    Art-Highlight -X 34 -Y 72 -Rx 4 -Ry 9 -Angle 30 -Opacity 0.25 -Clip b
    Paint-Bowl 106 90 16 7.5 18 '#9aa698' '#5f6b60' -As cup -Foot 0.62 -Lip 2.8
    Art-Fill (P-Ellipse 106 91.2 11 4.4) -Color '#a9b85c' -Shade 0.1 -Outline 1
    Save-Item 'TeaPot.png'
}
$Items.TeaCup = {
    New-Item128
    Paint-Dish 64 92 54 26 '#7d5a3c' well 6
    Paint-Bowl 64 42 35 16 52 '#5f7389' '#35465a' -As mouth -Foot 0.7 -Lip 3.5
    Art-Fill (P-Line @(30, 60, 46, 72, 64, 75, 82, 72, 98, 60)) -Stroke 6 -Color '#c9c2a8' -Shade 0.2 -Round 2 -Clip bowlwall
    Art-Fill (P-Ellipse 64 44 28 11.5) -Color '#a6b45a' -Light '#cfd98a' -Shadow '#72823a' -Outline 1.3 -Round 5 -Dome 0.2 -Shade 0.4 -As tea
    Art-Fill (P-Ellipse 56 41 11 2.6 -6) -Color '#e2e8b0' -Shade 0 -Opacity 0.7 -Feather 0.7 -Clip tea
    Save-Item 'TeaCup.png'
}
$Items.TeaSet = {
    New-Item128
    Art-Fill (P-RoundRect 64 88 120 62 14) -Color '#4a2a26' -Outline $L -Round 4 -Dome 0.1 -Shade 0.4
    Art-Fill (P-RoundRect 64 87 108 51 10) -Color '#6a352c' -Outline 1.4 -Round 4 -Dome 0 -Shade 0.3 -Grad 0.3 -GradAngle 250
    Art-Fill (P-Tube @(28, 58, 14, 48, 8, 36) @(15, 10, 7)) -Color '#7fb59a' -Outline $L -Round 4 -Shade 0.6
    Art-Fill (P-Arc 80 58 14 13 -80 170) -Stroke 6 -Color '#7fb59a' -Outline $L -Round 2 -Shade 0.5
    Art-Fill (P-Ellipse 50 60 32 27) -Color '#86bc9f' -Shadow '#3f7a66' -Outline $L -Round 14 -Dome 0.5 -Shade 0.7 -Spec 0.35 -Mottle 0.05 -As b
    Art-Fill (P-Ellipse 50 39 19 7.5) -Color '#9ccbb0' -Outline $L -Round 3 -Dome 0.3 -Shade 0.5
    Art-Fill (P-Ellipse 50 33 6 4.8) -Color '#9ccbb0' -Outline 1.8 -Round 3 -Shade 0.6
    Art-Highlight -X 36 -Y 52 -Rx 4 -Ry 8 -Angle 30 -Opacity 0.45 -Clip b
    foreach ($c in @(100, 84), @(74, 98)) {
        Paint-Bowl $c[0] $c[1] 15 7 14 '#86bc9f' '#4f8a74' -As "c$($c[0])" -Foot 0.6 -Lip 2.6
        Art-Fill (P-Ellipse $c[0] ($c[1] + 1) 10.5 4.2) -Color '#b9c46a' -Shade 0.1 -Outline 1
    }
    Save-Item 'TeaSet.png'
}
$Items.Matcha = {
    New-Item128
    Paint-Bowl 50 64 44 20 42 '#46403f' '#2a2526' -As mouth -Foot 0.55 -Lip 4
    Paint-Heap 50 60 29 '#94ab4a' 0.5 heap 7 6 '#586e26'
    Art-Fill (P-Curve @(95, 60, 109, 60, 116, 78, 122, 100, 112, 110, 102, 112, 92, 110, 82, 100, 88, 78) 0.4) -Color '#dcc78c' -Outline $L -Round 6 -Shade 0.55 -As tines
    foreach ($dx in -14, -7, 0, 7, 14) { Art-Crease -Points @((102 + $dx * 0.3), 62, (102 + $dx * 1.25), 110) -Width 1.2, 1.4, 1.2 -Opacity 0.45 -Clip tines }
    Art-Fill (P-RoundRect 102 40 14 40 3) -Color '#c9ae6c' -Outline $L -Round 4 -Shade 0.6
    Art-Fill (P-RoundRect 102 59 17 6 2) -Color '#3a2e2a' -Outline 1.3 -Round 2 -Shade 0.3
    Art-Fill (P-RoundRect 102 36 14 2.4 1) -Color '#7a6238' -Shade 0
    Save-Item 'Matcha.png'
}
$Items.MatchaSweet = {
    New-Item128
    Paint-Dish 64 80 57 36 '#6a2c28' well 7
    $i = 0
    foreach ($c in @(43, 62, 20), @(85, 62, 20), @(64, 82, 22)) {
        Art-Fill (P-Blob $c[0] $c[1] $c[2] ($c[2] * 0.9) 0 0.04 5 ($i + 3)) -Color '#93b262' -Shadow '#4f6e30' -Outline $L -Round 13 -Dome 0.6 -Shade 0.7 -As "m$i"
        Art-Fill (P-Ellipse ($c[0] - 4) ($c[1] - 6) ($c[2] * 0.55) ($c[2] * 0.36) -15) -Color '#dfe8b8' -Shade 0 -Feather 2 -Opacity 0.75 -Clip "m$i"
        Art-Scatter -In "m$i" -Kind Spot -Count 9 -Size 1, 1.8 -Color '#3f5a24' -Opacity 0.8 -Seed (20 + $i)
        $i++
    }
    Save-Item 'MatchaSweet.png'
}
$Items.ShavedIce = {
    New-Item128
    Art-Fill (P-Tube @(84, 44, 116, 20) @(6, 8)) -Color '#c9a878' -Outline 1.7 -Round 2 -Shade 0.5
    Paint-Bowl 62 66 35 14 44 '#86a9bf' '#5a8098' -As mouth -Foot 0.5 -Lip 3.5
    Art-Fill (P-Line @(30, 80, 46, 90, 62, 93, 78, 90, 94, 80)) -Stroke 5 -Color '#d9e4e6' -Shade 0.2 -Round 2 -Clip bowlwall
    Art-Lobes -X 62 -Y 46 -R 36 -Count 8 -SquashY 0.82 -LobeSize 0.4 -Spread 0.62 -Color '#e6eef0' -Outline $L -Seed 8 -As ice -Style @{ Shade = 0.75; Round = 13; Dome = 0.6; Shadow = '#8fb0c6' }
    Art-Fill (P-Blob 60 26 24 12 0 0.1 5 3), (P-Drop 44 28 22 9 100), (P-Drop 62 30 28 10 88), (P-Drop 78 28 18 8 76) -Color '#dcb53e' -Shadow '#a87a24' -Round 5 -Shade 0.55 -Opacity 0.92 -Clip ice
    Art-Highlight -X 52 -Y 22 -Rx 8 -Ry 2.4 -Angle -12 -Opacity 0.5 -Clip ice
    Save-Item 'ShavedIce.png'
}
$Items.IceBlock = {
    New-Item128
    $top = P-Poly @(14, 44, 70, 20, 116, 40, 60, 66); $lf = P-Poly @(14, 44, 60, 66, 60, 116, 14, 92); $rt = P-Poly @(60, 66, 116, 40, 116, 88, 60, 116)
    Art-Fill $lf -Color '#a6cad9' -Outline $L -Round 3 -Dome 0 -Shade 0.25 -Grad 0.35 -GradAngle 90 -Grad2 '#7fa9c0' -As lf
    Art-Fill $rt -Color '#7ba6bd' -Outline $L -Round 3 -Dome 0 -Shade 0.25 -Grad 0.35 -GradAngle 90 -Grad2 '#5f8aa6' -As rt
    Art-Fill $top -Color '#dcebf0' -Outline $L -Round 3 -Dome 0 -Shade 0.25 -As top
    Art-Fill (P-Blob 36 80 14 16 0 0.2 4 2) -Color '#e6f2f4' -Shade 0 -Feather 4 -Opacity 0.55 -Clip lf
    Art-Fill (P-Blob 90 78 14 16 0 0.2 4 5) -Color '#cfe4ec' -Shade 0 -Feather 4 -Opacity 0.4 -Clip rt
    Art-Fill (P-Line @(24, 56, 34, 74, 30, 94)), (P-Line @(34, 74, 48, 80)), (P-Line @(78, 62, 92, 80, 88, 96)), (P-Line @(92, 80, 106, 72)), (P-Line @(40, 40, 62, 44, 84, 36)) -Stroke 1.3 -Color '#f6fbfc' -Shade 0 -Opacity 0.8
    Art-Fill (P-Line @(18, 46, 60, 66, 113, 42)) -Stroke 2 -Color '#ffffff' -Shade 0 -Opacity 0.75
    Art-Fill (P-Line @(60, 68, 60, 112)) -Stroke 1.6 -Color '#ffffff' -Shade 0 -Opacity 0.5
    Save-Item 'IceBlock.png'
}
$Items.WasabiRoot = {
    New-Item128
    foreach ($e in @(98, 12, 5, 0), @(116, 34, 5, 40), @(78, 18, 4.5, -30)) {
        Art-Fill (P-Tube @(88, 46, (($e[0] + 88) / 2 + 2), (($e[1] + 46) / 2 - 2), $e[0], $e[1]) @(6, 4.5, 3.5)) -Color '#6a8f44' -Outline 1.7 -Round 2 -Shade 0.5
    }
    Art-Fill (P-Blob 99 13 11 10 0 0.08 5 2), (P-Blob 115 36 9.5 9 0 0.08 5 3), (P-Blob 78 18 9 8.5 0 0.08 5 4) -Color '#4f7a3a' -Outline 1.8 -Round 4 -Shade 0.55
    $pts = @(27, 106, 56, 80, 90, 46)
    Art-Fill (P-Tube $pts @(24, 33, 31, 25)) -Color '#86a35a' -Shadow '#4a6230' -Outline $L -Round 11 -Dome 0.3 -Shade 0.7 -Mottle 0.08 -MottleScale 6 -As root
    $r = Art-Rail $pts
    foreach ($t in 0.2, 0.36, 0.52, 0.68, 0.84) {
        $a = $r.Off($t, 15, 0); $m = $r.Off($t + 0.03, 0, 0); $b = $r.Off($t, -15, 0)
        Art-Crease -Points @($a[0], $a[1], $m[0], $m[1], $b[0], $b[1]) -Width 0.8, 2, 0.8 -Opacity 0.4 -Clip root
    }
    Art-Scatter -In root -Kind Bump -Count 14 -Size 2.8, 4 -MinDist 10 -Margin 5 -Seed 3
    Art-Fill (P-Ellipse 25 108 8.5 11 45) -Color '#c2d090' -Outline 1.5 -Round 2 -Shade 0.3 -Clip root
    Save-Item 'WasabiRoot.png'
}
$Items.Soybeans = {
    New-Item128
    $bs = @(@(54, 38, 20), @(78, 42, -30), @(34, 54, -15), @(60, 58, 40), @(88, 62, 10), @(108, 70, -40), @(20, 74, 30), @(44, 76, -10), @(70, 80, 25), @(94, 86, -20), @(30, 96, 10), @(56, 100, -35), @(82, 104, 15))
    $cs = '#d9c68c', '#cdb777', '#e2d2a0', '#c9b06c'
    $k = 0
    foreach ($b in $bs) {
        $col = $cs[$k % 4]
        Art-Fill (P-Ellipse $b[0] $b[1] 14 11 $b[2]) -Color $col -Shadow (Art-Tone $col 0.55) -Outline 1.9 -Round 7 -Dome 0.5 -Shade 0.7
        if ($k % 3 -ne 1) { Art-Fill (P-Ellipse ($b[0] + 3) ($b[1] + 1) 3.4 1.5 ($b[2] + 60)) -Color '#6a5230' -Shade 0 -Opacity 0.8 }
        $k++
    }
    Save-Item 'Soybeans.png'
}
$Items.CondimentSet = {
    New-Item128
    Art-Fill (P-RoundRect 64 70 120 84 13) -Color '#4b4d52' -Outline $L -Round 4 -Dome 0.1 -Shade 0.45
    Art-Fill (P-RoundRect 64 69 108 72 9) -Color '#3a3c40' -Outline 1.4 -Round 4 -Dome 0 -Shade 0.3 -Grad 0.3 -GradAngle 250
    Paint-Leaf 92 70 26 15 -25 '#4f7a3a' 1.7
    Art-Fill (P-Ellipse 40 70 28 23) -Color '#d9d2bc' -Outline $L -Round 5 -Dome 0.2 -Shade 0.5
    Art-Fill (P-Ellipse 40 71 21 16.5) -Color '#2c1b17' -Outline 1.5 -Round 5 -Dome 0.2 -Shade 0.3 -Spec 0.3 -As soy
    Art-Fill (P-Ellipse 33 65 9 2.6 -15) -Color '#b98a6a' -Shade 0 -Opacity 0.6 -Feather 0.8 -Clip soy
    Paint-Heap 92 66 17 '#93b85a' 0.8 heap 6 4 '#4f7230'
    Save-Item 'CondimentSet.png'
}
$Items.RadishRaw = {
    New-Item128
    Art-Fill (P-Tube @(96, 34, 104, 20, 100, 6) @(6, 9, 3)), (P-Tube @(98, 36, 114, 30, 124, 16) @(6, 9, 3)), (P-Tube @(92, 32, 84, 20, 72, 12) @(6, 8, 3)) -Color '#5f8f3e' -Outline 1.8 -Round 3 -Shade 0.55
    $pts = @(96, 36, 64, 68, 30, 100, 10, 120)
    Art-Fill (P-Tube $pts @(24, 33, 30, 22, 9, 2)) -Color '#ece8d6' -Shadow '#9a9a8c' -Outline $L -Round 12 -Dome 0.3 -Shade 0.75 -As root
    Art-Fill (P-Ellipse 94 38 16 12 -45) -Color '#a9c27a' -Shade 0 -Feather 5 -Opacity 0.6 -Clip root
    $r = Art-Rail $pts
    foreach ($t in 0.25, 0.42, 0.6) { $a = $r.Off($t, 15, 0); $b = $r.Off($t + 0.02, 3, 0); Art-Crease -Points @($a[0], $a[1], $b[0], $b[1]) -Width 0.6, 1.6, 0.6 -Opacity 0.35 -Clip root }
    foreach ($t in 0.33, 0.52) { $a = $r.Off($t, -15, 0); $b = $r.Off($t + 0.02, -5, 0); Art-Crease -Points @($a[0], $a[1], $b[0], $b[1]) -Width 0.6, 1.6, 0.6 -Opacity 0.35 -Clip root }
    Save-Item 'RadishRaw.png'
}
$Items.RadishGarnish = {
    New-Item128
    Paint-Dish 64 72 57 37
    Paint-Heap 64 61 29 '#d9d6c8' 0.72 heap 8 3 '#84888a' '#f4f2ea'
    Art-Fill (P-Line @(50, 56, 58, 50)), (P-Line @(66, 64, 76, 60)), (P-Line @(56, 70, 64, 72)), (P-Line @(72, 50, 78, 54)), (P-Line @(44, 66, 50, 68)) -Stroke 1.5 -Color '#6f7478' -Shade 0 -Opacity 0.65 -Clip heap
    Save-Item 'RadishGarnish.png'
}
$Items.CitronRaw = {
    New-Item128
    Paint-Leaf 70 26 20 10 -18 '#4f7a3a' 1.8
    $i = 0
    foreach ($c in @(42, 54, 27), @(88, 58, 26), @(64, 88, 28)) {
        Art-Fill (P-Blob $c[0] $c[1] $c[2] ($c[2] * 0.93) 0 0.035 7 ($i + 5)) -Color '#dcbb3c' -Shadow '#96741e' -Outline $L -Round 17 -Dome 0.6 -Shade 0.75 -As "f$i"
        Art-Scatter -In "f$i" -Kind Pore -Count 12 -Size 1, 1.5 -Color '#8a6a1e' -Opacity 0.5 -Seed (30 + $i)
        Art-Fill (P-Blob ($c[0] - 5) ($c[1] - 9) 4.5 3.5 0 0.2 5 2) -Color '#5a6a2e' -Outline 1.2 -Shade 0.3 -Round 2
        Art-Highlight -X ($c[0] - 11) -Y ($c[1] - 12) -Rx 7 -Ry 3 -Angle -35 -Opacity 0.35 -Clip "f$i"
        $i++
    }
    Save-Item 'CitronRaw.png'
}
$Items.CitronGarnish = {
    New-Item128
    Paint-Dish 64 74 57 37
    # wedges: the rind is the curved keel, the pale flesh is the flat cut face
    foreach ($w in @(42, 60, 205), @(86, 60, 158), @(64, 82, 180)) {
        $a = $w[2] * [Math]::PI / 180; $bx = [Math]::Sin($a); $by = - [Math]::Cos($a); $tx = [Math]::Cos($a); $ty = [Math]::Sin($a)
        Art-Fill (P-Almond $w[0] $w[1] 27 17 0.3 $w[2]) -Color '#d4b23a' -Shadow '#8f6e1c' -Outline $L -Round 5 -Shade 0.55
        $fx = $w[0] - $bx * 3; $fy = $w[1] - $by * 3
        Art-Fill (P-Almond $fx $fy 22 10 0.3 $w[2]) -Color '#f1e7ac' -Shadow '#cdbb66' -Outline 1.1 -OutlineOpacity 0.5 -Round 3 -Shade 0.3
        foreach ($u in -0.5, 0, 0.5) {
            Art-Fill (P-Line @(($fx - $bx * 2), ($fy - $by * 2), ($fx + $bx * 8 + $tx * 15 * $u), ($fy + $by * 8 + $ty * 15 * $u))) -Stroke 1.2 -Color '#c4a436' -Shade 0 -Opacity 0.8
        }
    }
    Save-Item 'CitronGarnish.png'
}

$Items.ScallionRaw = {
    New-Item128
    for ($i = -2; $i -le 2; $i++) {
        $sx = 24 + $i * 5.5; $sy = 102 + $i * 5.5; $ex = 98 + $i * 10; $ey = 26 + $i * 10 + [Math]::Abs($i) * 3
        $pts = @($sx, $sy, (($sx + $ex) / 2 - $i * 2), (($sy + $ey) / 2 - $i * 2), $ex, $ey)
        Art-Fill (P-Tube $pts @(12, 8.5, 8.5, 8, 5)) -Color '#ece8d2' -Grad 1 -GradAngle -45 -Grad2 '#4f8a3a' -Outline 1.8 -Round 4 -Shade 0.55 -Dome 0.2
    }
    Art-Fill (P-Tube @(40, 50, 60, 68, 78, 88) @(7, 7)) -Color '#b4523c' -Outline 1.6 -Round 3 -Shade 0.5
    Art-Fill (P-Tube @(78, 88, 86, 102) @(3.5, 3)), (P-Tube @(78, 88, 94, 92) @(3.5, 3)) -Color '#b4523c' -Outline 1.3 -Shade 0.4
    Save-Item 'ScallionRaw.png'
}
$Items.ScallionGarnish = {
    New-Item128
    Paint-Dish 64 72 57 37
    Paint-Heap 64 63 29 '#6f9c46' 0.7 heap 8 7 '#3a5a26'
    $rg = @(); $rh = @()
    foreach ($p in @(50, 56), @(68, 52), @(82, 62), @(60, 68), @(42, 68), @(74, 74), @(56, 44), @(88, 50)) { $rg += P-Ellipse $p[0] $p[1] 7 5.5; $rh += P-Ellipse $p[0] $p[1] 3.2 2.3 }
    Art-Fill $rg -Color '#b7d186' -Outline 1.3 -Round 2 -Shade 0.4
    Art-Fill $rh -Color '#3f6a2c' -Shade 0
    Save-Item 'ScallionGarnish.png'
}
$Items.BarSnacks = {
    New-Item128
    # grilled fish frames and trimmings: crisp tapered strips, two tails sticking out of the bowl
    Art-Fill (P-Poly @(94, 44, 104, 8, 111, 24, 125, 20, 108, 50)), (P-Poly @(34, 46, 10, 30, 24, 28, 22, 14, 44, 40)) -Color '#b87a30' -Shadow '#6e3f18' -Outline 1.8 -Round 3 -Shade 0.55
    Paint-Bowl 64 70 51 22 38 '#4a4448' '#2b2729' -As mouth -Foot 0.5 -Lip 4.5
    $st = @(@(30, 72, 44, 56, 62, 40, '#a8682a'), @(100, 74, 84, 58, 70, 36, '#c08a3e'), @(40, 60, 62, 62, 88, 54, '#8a4f22'), @(52, 78, 72, 70, 96, 68, '#c08a3e'),
        @(56, 48, 50, 64, 38, 82, '#b9792e'), @(78, 44, 76, 62, 66, 80, '#a8682a'), @(36, 66, 58, 74, 84, 80, '#d2a052'), @(92, 50, 74, 52, 50, 46, '#b9792e'))
    foreach ($s in $st) { Art-Fill (P-Tube @($s[0], $s[1], $s[2], $s[3], $s[4], $s[5]) @(8.5, 7, 3)) -Color $s[6] -Shadow (Art-Tone $s[6] 0.45) -Outline 1.7 -Round 3 -Shade 0.65 -Mottle 0.12 -MottleScale 3 }
    Save-Item 'BarSnacks.png'
}

$Items.Ambergris = {
    New-Item128
    Art-Lobes -X 64 -Y 68 -R 46 -Count 6 -SquashY 0.8 -LobeSize 0.5 -Spread 0.55 -Color '#928d82' -Outline $L -Seed 12 -As lump -Style @{ Shade = 0.7; Round = 14; Dome = 0.5; Mottle = 0.12; MottleScale = 9 }
    Art-Fill (P-Blob 48 54 20 14 20 0.25 4 3), (P-Blob 84 80 16 11 -20 0.25 4 4) -Color '#cfc6a6' -Shade 0 -Feather 5 -Opacity 0.55 -Clip lump
    Art-Fill (P-Blob 76 52 13 9 10 0.25 4 6) -Color '#b89a58' -Shade 0 -Feather 4 -Opacity 0.4 -Clip lump
    Art-Crease -Points @(30, 76, 52, 70, 70, 82, 92, 62) -Width 0.6, 2.4, 2, 0.6 -Opacity 0.4 -Clip lump
    Art-Crease -Points @(58, 40, 62, 56, 54, 66) -Width 0.6, 2, 0.6 -Opacity 0.35 -Clip lump
    Art-Scatter -In lump -Kind Pore -Count 9 -Size 1.6, 3 -MinDist 16 -Seed 5
    Save-Item 'Ambergris.png'
}
$Items.ShellHorn = {
    New-Item128
    Art-Fill (P-Line @(22, 30, 14, 60, 34, 96, 70, 112)) -Stroke 3.5 -Color '#9a382e' -Outline 1.4 -Shade 0.3 -Round 1.5
    Art-Fill (P-RoundRect 17 21 13 9 2 42) -Color '#3d2e28' -Outline 1.8 -Round 3 -Shade 0.5
    for ($i = 0; $i -lt 6; $i++) {
        $t = $i / 5.0; $cx = 24 + 56 * $t; $cy = 28 + 50 * $t; $ry = 7 + 37 * [Math]::Pow($t, 1.25); $rx = 6 + 22 * $t
        $col = if ($i % 2 -eq 0) { '#d9c4a0' } else { '#cdb48c' }
        Art-Fill (P-Ellipse $cx $cy $rx $ry 42) -Color $col -Shadow '#8a6a4a' -Outline $L -Round ($ry * 0.5) -Dome 0.4 -Shade 0.7 -As "w$i"
        if ($i -ge 2) { Art-Fill (P-Arc $cx $cy ($rx * 0.6) ($ry * 0.8) 200 120 42) -Stroke 2.4 -Color '#96603e' -Shade 0 -Opacity 0.6 -Clip "w$i" }
    }
    Art-Fill (P-Ellipse 92 88 13 26 30) -Color '#c98a78' -Shadow '#5a2a26' -Outline 1.8 -Round 6 -Shade 0.5 -Grad 0.6 -GradAngle 60 -Grad2 '#4a2420' -Clip w5
    Save-Item 'ShellHorn.png'
}
$Items.ExportCrate = {
    New-Item128
    Art-Fill (P-RoundRect 64 68 108 96 3) -Color '#2c221c' -Outline $L -Round 2 -Shade 0.1 -Dome 0
    Art-Planks -X 64 -Y 44 -W 106 -H 46 -Count 4 -Color '#b8925e' -Outline 1.8 -Gap 1.5 -Seed 4
    Art-Planks -X 64 -Y 93 -W 106 -H 44 -Count 3 -Color '#8f6c44' -Outline 1.8 -Gap 5 -Seed 7
    Art-Fill (P-RoundRect 13 93 7 46 1), (P-RoundRect 115 93 7 46 1) -Color '#7a5a38' -Outline 1.6 -Round 2 -Shade 0.4 -Dome 0
    Art-Fill (P-Line @(64, 21, 64, 115)), (P-Line @(11, 44, 117, 44)) -Stroke 4 -Color '#dccca0' -Outline 1.4 -Round 1.5 -Shade 0.4 -Dome 0
    Art-Fill (P-Blob 64 44 7 6 0 0.2 4 2) -Color '#dccca0' -Outline 1.5 -Round 3 -Shade 0.5
    Art-Fill (P-RoundRect 90 94 26 19 2 -7) -Color '#e2d8bc' -Outline 1.6 -Round 2 -Shade 0.3 -Dome 0
    Art-Fill (P-RoundRect 96 98 8 8 1 -7) -Color '#a8362e' -Shade 0.2
    Art-Fill (P-RoundRect 88 89 16 2.6 1 -7), (P-RoundRect 85 94 9 2.6 1 -7) -Color '#4a3a33' -Shade 0
    Save-Item 'ExportCrate.png'
}
$Items.TeachersKnife = {
    New-Item128
    $bl = P-Poly @(46, 72, 108, 12, 120, 8, 118, 20, 60, 86)
    Art-Fill $bl -Color '#c6cdd0' -Shadow '#7c868c' -Outline $L -Round 3 -Dome 0 -Shade 0.45 -As blade
    Art-Fill (P-Poly @(46, 72, 108, 12, 120, 8, 112, 14, 52, 78)) -Color '#8f999e' -Shade 0 -Opacity 0.8 -Clip blade
    Art-Fill (P-Line @(57, 82, 117, 20)) -Stroke 1.5 -Color '#f2f6f6' -Shade 0 -Opacity 0.8 -Clip blade
    Art-Fill (P-RoundRect 30 98 48 15 5 -45) -Color '#40291f' -Outline $L -Round 6 -Shade 0.65 -As hd
    Art-Highlight -X 28 -Y 94 -Rx 12 -Ry 1.8 -Angle -45 -Opacity 0.25 -Clip hd
    Art-Fill (P-RoundRect 49 79 11 17 2 -45) -Color '#d8cfb8' -Outline 1.8 -Round 4 -Shade 0.55
    Save-Item 'TeachersKnife.png'
}
$Items.ReminderCard = {
    New-Item128
    Art-Fill (P-RoundRect 58 56 90 54 5 -14) -Color '#a8804e' -Outline $L -Round 3 -Dome 0 -Shade 0.35 -Mottle 0.08 -MottleScale 5
    Art-Fill (P-RoundRect 68 76 94 58 5 8) -Color '#cba56c' -Outline $L -Round 3 -Dome 0 -Shade 0.35 -Mottle 0.08 -MottleScale 5 -As card
    Art-Fill (P-Line @(28, 62, 108, 73)), (P-Line @(24, 82, 106, 94)), (P-Line @(40, 96, 100, 104)) -Stroke 1 -Color '#8a6638' -Shade 0 -Opacity 0.35 -Clip card
    Art-Fill (P-Ring 48 72 13 8.5) -Color '#4a2c1c' -Shade 0 -Opacity 0.9
    Art-Fill (P-Ellipse 48 72 3.6) -Color '#4a2c1c' -Shade 0 -Opacity 0.9
    Art-Fill (P-RoundRect 86 68 34 5 1 8), (P-RoundRect 84 79 30 5 1 8), (P-RoundRect 80 90 22 5 1 8) -Color '#4a2c1c' -Shade 0 -Opacity 0.85
    Art-Fill (P-Ellipse 104 56 4.5) -Color '#2a1c16' -Outline 1.2 -Shade 0
    Art-Fill (P-Line @(104, 56, 114, 40, 122, 30)), (P-Line @(104, 56, 120, 48, 124, 42)) -Stroke 2.6 -Color '#a8362e' -Outline 1.2 -Shade 0.2 -Round 1
    Save-Item 'ReminderCard.png'
}
$Items.SwallowedRing = {
    New-Item128
    Art-Fill (P-Ellipse 64 66 41 33 -15) -Stroke 14 -Color '#b3923f' -Shadow '#6a4e1e' -Light '#ecd98e' -Outline $L -Round 8 -Dome 0.2 -Shade 0.8 -Spec 0.3 -As ring
    Art-Fill (P-Ellipse 64 70 34 26 -15) -Stroke 4 -Color '#5a401a' -Shade 0 -Opacity 0.45 -Clip ring
    Art-Scatter -In ring -Kind Pore -Count 14 -Size 1.4, 2.6 -MinDist 9 -Margin 3 -Seed 6
    Art-Fill (P-Blob 96 82 10 7 30 0.25 4 3), (P-Blob 30 50 7 5 0 0.25 4 4) -Color '#5f9480' -Shade 0 -Feather 2.5 -Opacity 0.6 -Clip ring
    Art-Highlight -X 44 -Y 40 -Rx 12 -Ry 2.6 -Angle -38 -Opacity 0.6 -Clip ring
    Save-Item 'SwallowedRing.png'
}
$Items.SeaGlass = {
    New-Item128
    $gl = @(@(42, 46, 30, 23, -15, '#7fb090', 3), @(92, 44, 23, 19, 20, '#a67a4a', 5), @(82, 90, 30, 22, 10, '#6f9cba', 8), @(34, 92, 20, 17, -30, '#c2d2bf', 11))
    $i = 0
    foreach ($g in $gl) {
        Art-Fill (P-Blob $g[0] $g[1] $g[2] $g[3] $g[4] 0.13 3 $g[6]) -Color $g[5] -Outline $L -Round 7 -Dome 0.25 -Shade 0.55 -Mottle 0.05 -MottleScale 3 -As "g$i"
        Art-Fill (P-Ellipse ($g[0] - $g[2] * 0.25) ($g[1] - $g[3] * 0.3) ($g[2] * 0.5) ($g[3] * 0.28) -20) -Color '#ffffff' -Shade 0 -Feather 2.5 -Opacity 0.35 -Clip "g$i"
        $i++
    }
    Save-Item 'SeaGlass.png'
}
$Items.TideShell = {
    New-Item128
    Art-Fill (P-Poly @(40, 96, 28, 112, 64, 120, 100, 112, 88, 96)) -Color '#c2a084' -Outline $L -Round 3 -Shade 0.5
    Art-Fill (P-Curve @(46, 108, 16, 78, 10, 48, 30, 22, 64, 12, 98, 22, 118, 48, 112, 78, 82, 108, 64, 114) 0.45) -Color '#e0c4a6' -Shadow '#96705a' -Outline $L -Round 10 -Dome 0.4 -Shade 0.65 -As sh
    foreach ($r in 44, 68, 88) { Art-Fill (P-Arc 64 108 $r ($r * 0.98) 190 160) -Stroke 5 -Color '#b9826a' -Shade 0 -Opacity 0.45 -Clip sh }
    foreach ($a in -66, -44, -22, 0, 22, 44, 66) {
        $ra = $a * [Math]::PI / 180
        Art-Crease -Points @((64 + [Math]::Sin($ra) * 14), (106 - [Math]::Cos($ra) * 14), (64 + [Math]::Sin($ra) * 100), (106 - [Math]::Cos($ra) * 100)) -Width 0.8, 2.4, 3 -Opacity 0.45 -Clip sh
    }
    Art-Fill (P-Ellipse 64 90 6.5 6) -Color '#2a2220' -Outline 1.4 -Shade 0
    Art-Highlight -X 40 -Y 44 -Rx 12 -Ry 4 -Angle -40 -Opacity 0.3 -Clip sh
    Save-Item 'TideShell.png'
}
$Items.SeaPearl = {
    New-Item128
    Art-Fill (P-Blob 64 78 56 38 0 0.07 7 4) -Color '#5c5552' -Outline $L -Round 6 -Dome 0.2 -Shade 0.55 -Mottle 0.12 -MottleScale 6
    Art-Fill (P-Ellipse 64 77 46 29) -Color '#b7b0b4' -Shadow '#6f6a80' -Light '#e2dcd4' -Outline 1.5 -Round 9 -Dome 0 -Shade 0.5 -Grad 0.35 -GradAngle 250 -As nacre
    Art-Fill (P-Ellipse 64 60 29 28) -Color '#ebe5da' -Shadow '#8f8aa2' -Outline $L -Round 26 -Dome 0.7 -Shade 0.8 -As pearl
    Art-Fill (P-Ellipse 74 72 14 10 -30) -Color '#d9b9b4' -Shade 0 -Feather 4 -Opacity 0.45 -Clip pearl
    Art-Highlight -X 53 -Y 47 -Rx 9 -Ry 5 -Angle -35 -Opacity 0.85 -Clip pearl
    Save-Item 'SeaPearl.png'
}
$Items.DeadRat = {
    New-Item128
    Art-Fill (P-Tube @(26, 78, 8, 94, 26, 112, 62, 110) @(7, 5.5, 4, 2.5)) -Color '#c09690' -Outline 1.7 -Round 2 -Shade 0.5
    Art-Fill (P-Tube @(40, 60, 36, 42) @(6, 5)), (P-Tube @(56, 56, 58, 38) @(6, 5)), (P-Tube @(76, 58, 82, 42) @(5.5, 4.5)), (P-Tube @(86, 62, 96, 48) @(5.5, 4.5)) -Color '#c9a39c' -Outline 1.7 -Round 2 -Shade 0.5
    Art-Fill (P-Ellipse 86 54 10 9) -Color '#b98a84' -Outline 1.8 -Round 3 -Shade 0.4
    Art-Fill (P-Blob 56 76 37 23 -4 0.06 5 3), (P-Curve @(80, 56, 100, 58, 121, 72, 100, 84, 80, 88) 0.5) -Color '#7d7068' -Shadow '#3f3834' -Outline $L -Round 13 -Dome 0.5 -Shade 0.7 -Mottle 0.06 -As body
    Art-Fill (P-Ellipse 54 72 25 11 -4) -Color '#b3a596' -Shade 0 -Feather 4 -Opacity 0.75 -Clip body
    Art-Fill (P-Line @(98, 65, 105, 72)), (P-Line @(105, 65, 98, 72)) -Stroke 2 -Color '#1c1616' -Shade 0
    Art-Fill (P-Ellipse 119 72 3.4 3) -Color '#c98a88' -Outline 1.2 -Shade 0.2
    Art-Fill (P-Line @(110, 76, 120, 84)), (P-Line @(110, 78, 114, 88)) -Stroke 1 -Color '#1c1616' -Shade 0 -Opacity 0.7
    Save-Item 'DeadRat.png'
}
$Items.SeaSalt = {
    New-Item128
    Paint-Dish 64 76 58 37 '#9c6246' well 7
    Paint-Heap 64 62 32 '#d2d4d2' 0.72 heap 8 5 '#7f8892' '#f2f2ee'
    $cr = @(); foreach ($c in @(46, 58, 20), @(68, 46, 50), @(84, 62, 10), @(60, 70, 35), @(100, 86, 25), @(28, 84, 60), @(76, 78, 70), @(50, 44, 5), @(40, 96, 40)) { $cr += P-RoundRect $c[0] $c[1] 7.5 7.5 1.2 $c[2] }
    Art-Fill $cr -Color '#f2f2ec' -Shadow '#a2aab2' -Outline 1.4 -Round 3 -Shade 0.6 -Dome 0
    Save-Item 'SeaSalt.png'
}
$Items.ScarredScale = {
    New-Item128
    # a broken shard: one worn, rounded edge (upper left) and two snapped ones
    Art-Fill (P-Curve @(14, 86, 22, 44, 56, 14, 98, 16, 118, 44, 102, 66, 110, 84, 84, 92, 80, 114, 50, 102, 34, 110) 0.2) -Color '#718e9e' -Shadow '#34495b' -Light '#b6cfd6' -Outline $L -Round 6 -Dome 0.2 -Shade 0.65 -Spec 0.2 -As sc
    foreach ($r in 34, 52, 70, 88) { Art-Fill (P-Arc 72 118 $r $r 180 180) -Stroke 2.6 -Color '#3d566a' -Shade 0 -Opacity 0.5 -Clip sc }
    foreach ($r in 37, 55, 73, 91) { Art-Fill (P-Arc 72 118 $r $r 180 110) -Stroke 1.2 -Color '#cfe0e4' -Shade 0 -Opacity 0.4 -Clip sc }
    foreach ($s in @(36, 40, 74, 78), @(70, 26, 100, 52)) {
        Art-Fill (P-Tube @($s[0], $s[1], (($s[0] + $s[2]) / 2 + 3), (($s[1] + $s[3]) / 2 - 2), $s[2], $s[3]) @(1, 7, 1)) -Color '#22303e' -Shade 0 -Clip sc
        Art-Fill (P-Line @(($s[0] + 2), ($s[1] - 3), (($s[0] + $s[2]) / 2 + 6), (($s[1] + $s[3]) / 2 - 7), ($s[2] + 1), ($s[3] - 3))) -Stroke 1.5 -Color '#d6e6ea' -Shade 0 -Opacity 0.75 -Clip sc
    }
    Art-Fill (P-Line @(102, 66, 110, 84, 84, 92, 80, 114)) -Stroke 3 -Color '#2c3e4e' -Shade 0 -Opacity 0.6 -Clip sc
    Art-Highlight -X 40 -Y 36 -Rx 16 -Ry 4 -Angle -42 -Opacity 0.35 -Clip sc
    Save-Item 'ScarredScale.png'
}

$Items.BirthdayCandle = {
    New-Item128
    Art-Fill (P-Line @(64, 58, 65, 40)) -Stroke 3 -Color '#2a2220' -Shade 0
    Art-Fill (P-Curve @(64, 6, 77, 30, 64, 46, 51, 30) 0.5) -Color '#e6a03a' -Shadow '#b8602a' -Outline $L -Round 5 -Shade 0.4
    Art-Fill (P-Curve @(64, 20, 70, 33, 64, 42, 58, 33) 0.5) -Color '#f6e69a' -Shade 0
    Paint-Bowl 64 62 30 12 50 '#e2d6ba' '#efe6cc' -As mouth -Foot 0.94 -Lip 3
    foreach ($o in -44, -14, 16, 46) { Art-Fill (P-Poly @((30 + $o), 122, (42 + $o), 122, (78 + $o), 62, (66 + $o), 62)) -Color '#b54a40' -Shade 0.2 -Round 6 -Clip bowlwall -Atop }
    Art-Fill (P-Line @(64, 62, 65, 46)) -Stroke 3 -Color '#2a2220' -Shade 0
    Art-Fill (P-Drop 40 68 22 9 92), (P-Drop 84 70 30 10 90) -Color '#efe6cc' -Outline 1.3 -Round 3 -Shade 0.5
    Save-Item 'BirthdayCandle.png'
}

# ---------------------------------------------------------------------------------------------------------------------
foreach ($k in $Items.Keys) { if ($Only.Length -eq 0 -or $Only -contains $k) { Write-Host $k; & $Items[$k] } }

if ($Sheet) {
    $files = @($script:Written)
    $cols = 5; $cw = 128 + 64 + 12; $ch = 132
    $rows = [int][Math]::Ceiling($files.Length / [double]$cols)
    $sh = New-Object OsArt.Canvas ($cw * $cols + 4), ($ch * $rows + 4), 1
    $sh.FillAll('#6e6455')
    for ($i = 0; $i -lt $files.Length; $i++) {
        $s = [OsArt.Canvas]::Load($files[$i]); $x = 4 + ($i % $cols) * $cw; $y = 4 + [Math]::Floor($i / $cols) * $ch
        $sh.Blit($s, 0, 0, $s.W, $s.H, $x, $y, 128, 128, 1, $true)
        $sh.Blit($s, 0, 0, $s.W, $s.H, ($x + 130), ($y + 32), 64, 64, 1, $true)
    }
    $sh.Save($Sheet, $false)
    Write-Host "sheet: $Sheet"
}
Write-Host ("done: {0} files in {1:n1} s" -f $script:Written.Count, $sw.Elapsed.TotalSeconds)
