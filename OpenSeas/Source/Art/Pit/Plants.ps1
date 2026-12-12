# Repaints the cesspit's plant-like things that the cloud bot's flat clip-art generator drew as cut-out discs and blocks
# (the user, 11 Dec: "coral looks weird. find weird looking plants and fix them"):
#   Features\CoralHead   - branching staghorn coral on a rock, three colours
#   Features\KelpTrunk   - a giant kelp stipe with blades and golden floats
#   Features\EggTree     - a pale bone-smooth tree hung with jelly eggs
#   Plants\SnowAnemone   - a grey stalk under a crown of white, ice-tipped tentacles
# Usage: powershell -File Plants.ps1 -Out <folder that holds Textures\OpenSeas\Cesspit>   (writes Features\..., Plants\...)
param([Parameter(Mandatory = $true)][string]$Out)
. "$PSScriptRoot\..\Toolkit.ps1"

function D2R([double]$d) { return $d * [Math]::PI / 180.0 }

# A coral/tree branch: a slightly wandering tapered tube, a rounded tip, side branches. Adds paths to $paths and tip
# positions to $tips (both List[object]).
function Add-Branch($paths, $tips, $rnd, [double]$x, [double]$y, [double]$ang, [double]$len, [double]$w, [int]$depth, [double]$spread, [double]$wander) {
    $pts = New-Object 'System.Collections.Generic.List[double]'
    $pts.Add($x); $pts.Add($y)
    $cx = $x; $cy = $y; $a = $ang; $segs = 3
    $mid = $null
    for ($i = 1; $i -le $segs; $i++) {
        $a += ($rnd.NextDouble() - 0.5) * $wander
        $cx += [Math]::Cos((D2R $a)) * $len / $segs; $cy += [Math]::Sin((D2R $a)) * $len / $segs
        $pts.Add($cx); $pts.Add($cy)
        if ($i -eq 2) { $mid = @($cx, $cy, $a) }
    }
    $paths.Add((P-Tube $pts.ToArray() @($w, ($w * 0.78))))
    $paths.Add((P-Ellipse $cx $cy ($w * 0.5)))
    $tips.Add(@($cx, $cy, $w))
    if ($depth -le 0) { return }
    $n = 1 + $rnd.Next(2)
    for ($k = 0; $k -lt $n; $k++) {
        $side = if ($k % 2 -eq 0) { -1 } else { 1 }
        Add-Branch $paths $tips $rnd $cx $cy ($a + $side * $spread * (0.6 + $rnd.NextDouble() * 0.6)) ($len * (0.62 + $rnd.NextDouble() * 0.2)) ($w * 0.8) ($depth - 1) $spread $wander
    }
    if ($rnd.NextDouble() -lt 0.6) {
        $side = if ($rnd.NextDouble() -lt 0.5) { -1 } else { 1 }
        Add-Branch $paths $tips $rnd $mid[0] $mid[1] ($mid[2] + $side * $spread * 1.1) ($len * 0.5) ($w * 0.72) ($depth - 1) $spread $wander
    }
}

# ---------------------------------------------------------------------------------------------- coral head
function Paint-Coral([string]$File, [int]$Seed, [string]$Col, [string]$Tip, [string]$Rock) {
    Art-New -Size 256 -Seed $Seed -DrawSize 1.5
    $rnd = New-Object System.Random $Seed
    # the rock it grows on
    Art-Blob 128 214 70 26 0 0.16 6 -Color $Rock -Style @{ Mottle = 0.3; MottleScale = 7; Shade = 0.6 }
    Art-Blob 92 206 30 18 -10 0.2 5 -Color (Art-Tone $Rock 1.12) -Style @{ Mottle = 0.25; Shade = 0.6 }
    # a low lump of the same coral behind (brain-like mound)
    Art-Lobes 168 190 30 -Count 5 -Spread 0.55 -LobeSize 0.55 -SquashY 0.75 -Color (Art-Tone $Col 0.85) -Style @{ Mottle = 0.35; MottleScale = 4 }
    # the branches, fused into one living silhouette
    $paths = New-Object 'System.Collections.Generic.List[object]'; $tips = New-Object 'System.Collections.Generic.List[object]'
    $bases = @(@(104, 206, -112), @(128, 210, -88), @(150, 206, -66), @(118, 208, -98))
    foreach ($b in $bases) { Add-Branch $paths $tips $rnd $b[0] $b[1] ($b[2] + ($rnd.NextDouble() - 0.5) * 14) (44 + $rnd.Next(14)) 15 2 26 16 }
    Art-Fill $paths.ToArray() -Color $Col -Outline -1 -Shade 0.62 -Round 6 -Dome 0.2 -Mottle 0.22 -MottleScale 5 -Rim 0.25 -RimColor '#9fd0e0' -As 'coral'
    # pale growing tips and polyp pores
    foreach ($t in $tips) {
        Art-Fill (P-Ellipse $t[0] $t[1] ($t[2] * 0.42)) -Color $Tip -Shade 0.4 -Round 3 -Clip 'coral'
    }
    $pores = New-Object 'System.Collections.Generic.List[object]'
    for ($i = 0; $i -lt 160; $i++) { $pores.Add((P-Ellipse (40 + $rnd.NextDouble() * 176) (20 + $rnd.NextDouble() * 200) (1.1 + $rnd.NextDouble() * 0.9))) }
    Art-Fill $pores.ToArray() -Color (Art-Tone $Col 0.55) -Shade 0 -Opacity 0.55 -Clip 'coral'
    Art-AO 0.3 6
    Art-Grain 0.04
    Art-Save $File -Quiet
}

# ---------------------------------------------------------------------------------------------- kelp trunk
function Paint-KelpTrunk([string]$File, [int]$Seed) {
    Art-New -Size 256 -Seed $Seed -DrawSize 1.7
    $rnd = New-Object System.Random $Seed
    $sway = ($rnd.NextDouble() - 0.5) * 30
    # holdfast: a tangle of root-fingers on the floor
    $roots = New-Object 'System.Collections.Generic.List[object]'
    for ($i = 0; $i -lt 7; $i++) {
        $a = 200 + $i * 24 + $rnd.Next(10)
        $ex = 128 + [Math]::Cos((D2R $a)) * -46; $ey = 236 + [Math]::Abs([Math]::Sin((D2R $a))) * 10
        $roots.Add((P-Tube @(128, 224, ((128 + $ex) / 2), 228, $ex, $ey) @(9, 4)))
    }
    Art-Fill $roots.ToArray() -Color '#5b4a22' -Outline -1 -Shade 0.55 -Round 3 -Mottle 0.2
    # the blades behind the stipe
    $bladeAt = @(0.82, 0.68, 0.55, 0.42, 0.3, 0.18, 0.08)
    $sx = @(128, (128 + $sway * 0.3), (128 - $sway * 0.4), (128 + $sway), (128 + $sway * 0.6))
    $sy = @(232, 180, 125, 70, 10)
    $stipe = Art-Rail @($sx[0], $sy[0], $sx[1], $sy[1], $sx[2], $sy[2], $sx[3], $sy[3], $sx[4], $sy[4])
    $i = 0
    foreach ($t in $bladeAt) {
        $p = $stipe.At($t); $side = if ($i % 2 -eq 0) { 1 } else { -1 }; $i++
        $len = 58 + $rnd.Next(26)
        $x2 = $p[0] + $side * $len * 0.55; $y2 = $p[1] + 10 + $rnd.Next(14)
        $x3 = $p[0] + $side * $len; $y3 = $p[1] + 30 + $rnd.Next(24)
        Art-Strip @($p[0], $p[1], $x2, $y2, $x3, $y3) @(4, 14, 12, 3) -Kind Kelp -Color '#8a7428' -Seed ($Seed + $i)
    }
    # the stipe itself
    Art-Fill (P-Tube @($sx[0], $sy[0], $sx[1], $sy[1], $sx[2], $sy[2], $sx[3], $sy[3], $sx[4], $sy[4]) @(24, 20, 16, 13)) -Color '#6e5a20' -Outline -1 -Shade 0.65 -Round 7 -Mottle 0.25 -MottleScale 6 -Spec 0.15 -As 'stipe'
    Art-Fill (P-Tube @($sx[0], $sy[0], $sx[1], $sy[1], $sx[2], $sy[2], $sx[3], $sy[3], $sx[4], $sy[4]) @(2.2, 1.6, 1.2)) -Color '#3e3212' -Shade 0 -Opacity 0.5 -Clip 'stipe'
    # golden floats where the blades join
    $i = 0
    foreach ($t in $bladeAt) {
        $p = $stipe.At($t); $side = if ($i % 2 -eq 0) { 1 } else { -1 }; $i++
        $fx = $p[0] + $side * 13; $fy = $p[1] + 4
        Art-Fill (P-Ellipse $fx $fy 8 10) -Color '#d6a237' -Outline -1 -Shade 0.6 -Round 4 -Dome 0.6 -Spec 0.55 -SpecPower 26
    }
    Art-AO 0.25 6
    Art-Grain 0.04
    Art-Save $File -Quiet
}

# ---------------------------------------------------------------------------------------------- egg tree
function Paint-EggTree([string]$File, [int]$Seed) {
    Art-New -Size 256 -Seed $Seed -DrawSize 1.8
    $rnd = New-Object System.Random $Seed
    $paths = New-Object 'System.Collections.Generic.List[object]'; $tips = New-Object 'System.Collections.Generic.List[object]'
    # trunk and crown of bare, bone-smooth branches
    $paths.Add((P-Tube @(128, 236, 124, 190, 130, 150, 127, 120) @(26, 18, 14)))
    $paths.Add((P-Tube @(128, 234, 104, 242) @(10, 4)))
    $paths.Add((P-Tube @(128, 234, 154, 243) @(10, 4)))
    foreach ($a in @(-150, -118, -90, -62, -32)) {
        Add-Branch $paths $tips $rnd 127 (124 + $rnd.Next(10)) ($a + ($rnd.NextDouble() - 0.5) * 12) (40 + $rnd.Next(14)) 9 1 32 20
    }
    Art-Fill $paths.ToArray() -Color '#d7cfbd' -Outline -1 -Shade 0.6 -Round 5 -Dome 0.15 -Mottle 0.12 -MottleScale 8 -Rim 0.3 -RimColor '#a9d6c8' -As 'tree'
    # eggs hanging from the tips in skins of jelly, a dark curled thing inside some
    foreach ($t in $tips) {
        $ex = $t[0] + ($rnd.NextDouble() - 0.5) * 4; $ey = $t[1] + 10 + $rnd.Next(6); $r = 6 + $rnd.NextDouble() * 6
        Art-Fill (P-Line @($t[0], $t[1], $ex, ($ey - $r))) -Stroke 1.6 -Color '#b8cfa8' -Shade 0 -Opacity 0.8
        Art-Fill (P-Ellipse $ex $ey ($r * 0.9) $r) -Color '#cfe6bd' -Outline -1 -Shade 0.5 -Round 4 -Dome 0.7 -Fresnel 0.45 -Spec 0.7 -SpecPower 30 -Opacity 0.95
        if ($rnd.NextDouble() -lt 0.6) { Art-Fill (P-Ellipse ($ex - 1) ($ey + 1) ($r * 0.4) ($r * 0.32) 30) -Color '#4c5a38' -Shade 0.3 -Opacity 0.75 }
        Art-Highlight ($ex - $r * 0.35) ($ey - $r * 0.4) ($r * 0.3) ($r * 0.14) -30 0.8
    }
    Art-Glow 128 150 70 -Color '#dcf0c8' -Intensity 0.18 -Core 0.2 -Behind
    Art-AO 0.25 6
    Art-Grain 0.03
    Art-Save $File -Quiet
}

# ---------------------------------------------------------------------------------------------- snow anemone
function Paint-SnowAnemone([string]$File, [int]$Seed) {
    Art-New -Size 256 -Seed $Seed -DrawSize 1
    $rnd = New-Object System.Random $Seed
    $lean = ($rnd.NextDouble() - 0.5) * 16
    # stalk: a soft, faintly ringed column, wider at the foot
    Art-Fill (P-Tube @(128, 226, (128 + $lean * 0.4), 190, (128 + $lean), 150) @(40, 30, 34) -FlatHead -FlatTail) -Color '#a3a8ad' -Outline -1 -Shade 0.6 -Round 8 -Mottle 0.25 -MottleScale 5 -As 'stalk'
    for ($k = 0; $k -lt 4; $k++) {
        $y = 214 - $k * 17
        Art-Fill (P-Arc (128 + $lean * (226 - $y) / 76.0) $y 17 4 10 160) -Stroke 1.4 -Color '#6f757a' -Shade 0 -Opacity 0.5 -Clip 'stalk'
    }
    Art-Fill (P-Ellipse (128 + $lean * 0.6) 230 30 7) -Color '#000000' -Opacity 0.25 -Shade 0 -Feather 4 -Blend Behind
    # crown: tentacles from the oral disc, back row first
    $cx = 128 + $lean; $cy = 148
    for ($row = 0; $row -lt 2; $row++) {
        $n = if ($row -eq 0) { 15 } else { 11 }
        $tent = New-Object 'System.Collections.Generic.List[object]'; $ends = New-Object 'System.Collections.Generic.List[object]'
        for ($i = 0; $i -lt $n; $i++) {
            $a = -170 + 160 * ($i + 0.5) / $n + ($rnd.NextDouble() - 0.5) * 8
            $len = $(if ($row -eq 0) { 52 } else { 40 }) + $rnd.Next(14)
            $bx = $cx + [Math]::Cos((D2R $a)) * 16; $by = $cy + [Math]::Sin((D2R $a)) * 5
            $mx = $bx + [Math]::Cos((D2R ($a + 8))) * $len * 0.55; $my = $by + [Math]::Sin((D2R ($a - 6))) * $len * 0.55
            $ex = $bx + [Math]::Cos((D2R ($a + 18))) * $len; $ey = $by + [Math]::Sin((D2R $a)) * $len + 6
            $tent.Add((P-Tube @($bx, $by, $mx, $my, $ex, $ey) @(7, 4.5, 2.6)))
            $ends.Add(@($ex, $ey))
        }
        $col = if ($row -eq 0) { '#dfe6ea' } else { '#f4f7f8' }
        Art-Fill $tent.ToArray() -Color $col -Outline -1 -Shade 0.5 -Round 3 -Rim 0.35 -RimColor '#9fd8f0' -As ('tent' + $row)
        foreach ($e in $ends) { Art-Fill (P-Ellipse $e[0] $e[1] 3.6) -Color '#8fd3f2' -Outline 1.2 -Shade 0.4 -Round 2 -Spec 0.5 }
    }
    # the oral disc between the tentacles
    Art-Fill (P-Ellipse $cx ($cy + 2) 18 7) -Color '#c9d3d8' -Outline -1 -Shade 0.45 -Round 4
    Art-Fill (P-Ellipse $cx ($cy + 2) 5 2.4) -Color '#55606a' -Shade 0 -Opacity 0.8
    Art-AO 0.2 5
    Art-Grain 0.03
    Art-Save $File -Quiet
}

$f = Join-Path $Out 'Features'; $p = Join-Path $Out 'Plants'
Paint-Coral (Join-Path $f 'CoralHead\CoralHeadA.png') 7101 '#e06a82' '#ffd0d8' '#6e6257'
Paint-Coral (Join-Path $f 'CoralHead\CoralHeadB.png') 7202 '#e8923c' '#ffe0b0' '#6a5f55'
Paint-Coral (Join-Path $f 'CoralHead\CoralHeadC.png') 7303 '#9a62c8' '#e6d0ff' '#665c58'
Paint-KelpTrunk (Join-Path $f 'KelpTrunk\KelpTrunkA.png') 7401
Paint-KelpTrunk (Join-Path $f 'KelpTrunk\KelpTrunkB.png') 7402
Paint-KelpTrunk (Join-Path $f 'KelpTrunk\KelpTrunkC.png') 7403
Paint-EggTree (Join-Path $f 'EggTree\EggTreeA.png') 7501
Paint-EggTree (Join-Path $f 'EggTree\EggTreeB.png') 7502
Paint-EggTree (Join-Path $f 'EggTree\EggTreeC.png') 7503
Paint-SnowAnemone (Join-Path $p 'SnowAnemone\SnowAnemoneA.png') 7601
Paint-SnowAnemone (Join-Path $p 'SnowAnemone\SnowAnemoneB.png') 7602
Paint-SnowAnemone (Join-Path $p 'SnowAnemone\SnowAnemoneC.png') 7603
Write-Host "painted 12"
