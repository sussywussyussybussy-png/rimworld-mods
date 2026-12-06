# Paints the Dead Sea's art: the hands that grip a pawn standing in the black water (three overlays, more hands as
# the hediff grows; drawn over the pawn by DeadSeaCondition at about 1.55 tiles, Transparent shader), the drowned
# mouth in the deepest water (a building, 3 tiles) and its codex icon + silhouette.
#   powershell -NoProfile -ExecutionPolicy Bypass -File DeadSea.ps1 [-Out <Aquatic\Textures\OpenSeas\Tides\DeadSea>] [-Sheet <png>]
param([string]$Out = (Join-Path $PSScriptRoot '..\..\..\Aquatic\Textures\OpenSeas\Tides\DeadSea'), [string]$Sheet = '')
. (Join-Path $PSScriptRoot '..\Toolkit.ps1')
$ErrorActionPreference = 'Stop'
$Out = [System.IO.Path]::GetFullPath($Out)
$skin = '#bcc6bb'; $skinDark = '#7f8a80'; $nail = '#8d8a84'

# One drowned hand: palm at (x, y), fingers pointing along `angle` (degrees, 0 = right, 90 = down) and curling,
# the forearm running back the other way for `arm` px (out of frame, into the water).
function Paint-Hand([double]$x, [double]$y, [double]$angle, [double]$size, [double]$arm, [double]$curl = 28, [int]$seed = 1) {
    $rad = [Math]::PI / 180
    $paths = New-Object 'System.Collections.Generic.List[object]'
    $ax = $x - [Math]::Cos($angle * $rad) * $arm; $ay = $y - [Math]::Sin($angle * $rad) * $arm
    $paths.Add((P-Tube @($ax, $ay, (($ax + $x) / 2), (($ay + $y) / 2 + 3), $x, $y) @(($size * 0.5), ($size * 0.44), ($size * 0.4))))
    $paths.Add((P-Blob $x $y ($size * 0.42) ($size * 0.36) $angle 0.06 5 $seed))
    $tips = New-Object 'System.Collections.Generic.List[double[]]'
    $k = 0
    foreach ($spread in -27, -9, 9, 25) {
        $a0 = ($angle + $spread) * $rad; $len = $size * @(0.78, 0.95, 0.9, 0.72)[$k]
        $bx = $x + [Math]::Cos($a0) * $size * 0.3; $by = $y + [Math]::Sin($a0) * $size * 0.3
        $mx = $bx + [Math]::Cos($a0) * $len * 0.55; $my = $by + [Math]::Sin($a0) * $len * 0.55
        $a1 = $a0 + $curl * $rad * $(if ($spread -lt 0) { 1 } else { -1 }) * 0.6 + $curl * $rad * 0.4
        $tx = $mx + [Math]::Cos($a1) * $len * 0.5; $ty = $my + [Math]::Sin($a1) * $len * 0.5
        $paths.Add((P-Tube @($bx, $by, $mx, $my, $tx, $ty) @(($size * 0.17), ($size * 0.15), ($size * 0.11))))
        $tips.Add(@($tx, $ty))
        $k++
    }
    $at = ($angle - 75) * $rad
    $thx = $x + [Math]::Cos($at) * $size * 0.55; $thy = $y + [Math]::Sin($at) * $size * 0.55
    $paths.Add((P-Tube @(($x + [Math]::Cos($at) * $size * 0.2), ($y + [Math]::Sin($at) * $size * 0.2), $thx, $thy) @(($size * 0.19), ($size * 0.13))))
    Art-Fill $paths.ToArray() -Color $skin -Outline -1 -Shade 0.55 -Round 6 -Dome 0.3 -Spec 0.35 -SpecPower 26 -Mottle 0.14 -MottleScale 7 -Grad 0.85 -GradAngle ($angle + 180) -Grad2 '#283033' -As hand
    foreach ($t in $tips) { Art-Fill (P-Ellipse $t[0] $t[1] ($size * 0.06) ($size * 0.05)) -Color $nail -Outline 1 -Shade 0.3 -Round 2 -Clip hand }
    Art-Drip -At @(($x - [Math]::Cos($angle * $rad) * $size * 0.4), ($y - [Math]::Sin($angle * $rad) * $size * 0.4 + 4)) -Len 6, 14 -Width 3 -Color '#2a3036' -Opacity 0.8
}

function Finish-Hands { Art-AO -Amount 0.25 -Round 5; Art-Grain -Amount 0.02 }

# Stage 1: two hands at the ankles, up out of the water.
Art-New -Size 256 -SS 3 -Seed 81 -DrawSize 1.55
Paint-Hand 98 200 -62 40 44 30 1
Paint-Hand 160 204 -116 38 44 30 2
Finish-Hands
Art-Save (Join-Path $Out 'Hands1.png')

# Stage 2: four, two of them round the waist.
Art-New -Size 256 -SS 3 -Seed 82 -DrawSize 1.55
Paint-Hand 58 150 -12 38 44 34 3
Paint-Hand 200 142 196 38 44 34 4
Paint-Hand 96 202 -66 40 44 30 5
Paint-Hand 162 206 -112 38 44 30 6
Finish-Hands
Art-Save (Join-Path $Out 'Hands2.png')

# Stage 3: everywhere; one across the chest, one over the face.
Art-New -Size 256 -SS 3 -Seed 83 -DrawSize 1.55
Paint-Hand 58 156 -16 38 44 34 7
Paint-Hand 200 150 194 38 44 34 8
Paint-Hand 98 204 -68 40 44 30 9
Paint-Hand 160 208 -110 38 44 30 10
Paint-Hand 130 150 -92 36 70 40 11
Paint-Hand 74 80 -24 34 50 44 12
Paint-Hand 184 74 204 32 50 44 13
Finish-Hands
Art-Save (Join-Path $Out 'Hands3.png')

# The drowned mouth: a wide human mouth open in a disc of black water, hands round its rim reaching out.
Art-New -Size 384 -SS 2 -Seed 84 -DrawSize 3
Art-Water (P-Blob 192 196 168 150 0 0.08 7 5) -Color '#111518' -Deep '#020304' -Ripples 5 -Opacity 0.92 -As pool
$rim = New-Object 'System.Collections.Generic.List[double[]]'
foreach ($deg in 200, 245, 290, 335, 20, 70, 120, 160) { $rim.Add(@($deg)) }
$i = 0
foreach ($d in $rim) {
    $a = $d[0] * [Math]::PI / 180
    $hx = 192 + [Math]::Cos($a) * 118; $hy = 196 + [Math]::Sin($a) * 104
    Paint-Hand $hx $hy $d[0] (40 + ($i % 3) * 5) 60 30 (20 + $i)
    $i++
}
Art-Mouth -X 192 -Y 200 -Rx 74 -Ry 52 -Kind Human -Teeth 16 -Lip '#9aa39c' -Throat '#050304'
Art-Drip -At 150, 232, 192, 246, 232, 232 -Len 10, 24 -Width 4 -Color '#1b2024'
Art-AO -Amount 0.3 -Round 8
Art-Grain -Amount 0.02
Art-Save (Join-Path $Out 'Mouth.png')
Art-MakeCodex -Source (Join-Path $Out 'Mouth.png') -OutDir $Out -Name 'Codex'

if ($Sheet) {
    Art-Sheet -Files @((Join-Path $Out 'Hands1.png'), (Join-Path $Out 'Hands2.png'), (Join-Path $Out 'Hands3.png'), (Join-Path $Out 'Mouth.png'), (Join-Path $Out 'Codex.png'), (Join-Path $Out 'Codex_Silhouette.png')) -Out $Sheet -Cell 256 -Cols 3 -Bg '#0e1114'
}
