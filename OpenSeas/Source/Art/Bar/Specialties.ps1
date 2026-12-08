# The 52 "sea specialty" dishes of the sushi bar: one 128 px picture each (run any time; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Specialties.ps1 [-Mod <mod root>] [-Sheet <contact sheet .png>] [-Only Name1,Name2]
# Writes Textures\OpenSeas\Cooking\Specialty\<FileName>.png. The file names are looked up by the code: do not rename.
# -Sheet writes labelled contact sheets (<name>.png, <name>2.png, <name>3.png): each dish at 128 and at 64 px on #6e6455.
# Built from the helpers below (T-* tableware, G-* garnish, food shapes) on top of ..\Toolkit.ps1.
param([string]$Mod = (Join-Path $PSScriptRoot '..\..\..'), [string]$Sheet = '', [string[]]$Only)
. "$PSScriptRoot\..\Toolkit.ps1"
$OutDir = Join-Path $Mod 'Textures\OpenSeas\Cooking\Specialty'
New-Item -ItemType Directory -Force $OutDir | Out-Null

# ---------------------------------------------------------------------------------------------- palette
$porc = '#dcd7c8'; $cream = '#d6c9a4'; $slate = '#444a50'; $lacq = '#2b2527'; $lred = '#8e2f2a'; $celadon = '#a9bda4'
$stone = '#8d989e'; $indigo = '#3d4f6e'; $terra = '#a8643f'; $iron = '#3a3c40'; $wood = '#8c6a45'; $cedar = '#a8603c'
$bamboo = '#c2a565'; $paper = '#d3cab2'; $tin = '#9aa0a2'
$batter = '#d49a3a'; $rice = '#e8e3d4'; $green = '#5f8a3e'; $scal = '#86aa52'; $chil = '#b5382c'; $lemon = '#e0c545'
$lime = '#8fae3e'; $butter = '#e3c05a'; $carrot = '#cf7a2e'; $bone = '#e3dac0'; $ink = '#131316'

# ---------------------------------------------------------------------------------------------- small helpers
function E { param([double]$x, [double]$y, [double]$rx, [double]$ry = -1, [double]$rot = 0) P-Ellipse $x $y $rx $ry $rot }
# transform a relative point list: scale, rotate (degrees clockwise), translate
function Xf { param([double[]]$P, [double]$X, [double]$Y, [double]$Rot = 0, [double]$S = 1, [double]$Sy = 0)
    if ($Sy -eq 0) { $Sy = $S }
    $ca = [Math]::Cos($Rot * [Math]::PI / 180); $sa = [Math]::Sin($Rot * [Math]::PI / 180); $opt = New-Object 'double[]' $P.Length
    for ($i = 0; $i -lt $P.Length; $i += 2) { $px = $P[$i] * $S; $py = $P[$i + 1] * $Sy; $opt[$i] = $X + $px * $ca - $py * $sa; $opt[$i + 1] = $Y + $px * $sa + $py * $ca }
    return , $opt
}
# food fill: thin contour, soft round shading. -S @{...} = any extra Art-Fill parameter
function Fd { param($P, [string]$C, [double]$O = 1.8, [double]$R = 4, [double]$Sh = 0.5, [double]$D = 0.25, [hashtable]$S = @{})
    $opt = @{ Color = $C; Outline = $O; Round = $R; Shade = $Sh; Dome = $D }; foreach ($k in $S.Keys) { $opt[$k] = $S[$k] }; Art-Fill $P @opt }
# flat patch (no shading, no line)
function Fp { param($P, [string]$C, [double]$Op = 1, [hashtable]$S = @{})
    $opt = @{ Color = $C; Shade = 0; Opacity = $Op }; foreach ($k in $S.Keys) { $opt[$k] = $S[$k] }; Art-Fill $P @opt }
# stroke along an open line (point list) or prepared paths
function St { param($P, [double]$W, [string]$C, [double]$O = 0, [double]$Op = 1, [hashtable]$S = @{})
    if ($P -is [array] -and $P.Length -gt 0 -and ($P[0] -is [double] -or $P[0] -is [int])) { $P = P-Line ([double[]]$P) }
    $opt = @{ Color = $C; Shade = 0; Opacity = $Op; Stroke = $W; Outline = $O }; foreach ($k in $S.Keys) { $opt[$k] = $S[$k] }; Art-Fill $P @opt }
# concave shading: flip the light while the block paints
function Hollow([scriptblock]$__b) { Art-Light 0.45 0.65 0.62; & $__b; Art-Light }
# random small ellipses inside an ellipse (seeds, herbs, pepper, crumbs)
function Bits { param([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [int]$N = 10, [double]$S1 = 1.4, [double]$S2 = 2.4, [string]$C = '#5f8a3e', [double]$O = 0,
        [int]$Seed = 1, $Clip, [double]$Long = 1, [double]$Sh = 0.3, [double]$Op = 1)
    $r = New-Object System.Random $Seed; $ps = @()
    for ($i = 0; $i -lt $N; $i++) {
        $a = $r.NextDouble() * 6.2832; $d = [Math]::Sqrt($r.NextDouble()); $s = $S1 + $r.NextDouble() * ($S2 - $S1)
        $ps += P-Ellipse ($X + [Math]::Cos($a) * $d * $Rx) ($Y + [Math]::Sin($a) * $d * $Ry) ($s * $Long) $s ($r.NextDouble() * 180)
    }
    $opt = @{ Color = $C; Outline = $O; Shade = $Sh; Round = 1.5; Dome = 0; Opacity = $Op }; if ($Clip) { $opt.Clip = $Clip }; Art-Fill $ps @opt
}
# random sticks inside an ellipse (chips, shreds). -Each = every stick keeps its own contour
function Sticks { param([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [int]$N = 8, [double]$Len = 20, [double]$W = 5, [string]$C = '#dcb24a', [double]$O = 1.4,
        [int]$Seed = 1, $Clip, [double]$Ang = 0, [double]$Jit = 90, [switch]$Each, [double]$Rad = 1.5)
    $r = New-Object System.Random $Seed; $ps = @()
    for ($i = 0; $i -lt $N; $i++) {
        $a = $r.NextDouble() * 6.2832; $d = [Math]::Sqrt($r.NextDouble())
        $p = P-RoundRect ($X + [Math]::Cos($a) * $d * $Rx) ($Y + [Math]::Sin($a) * $d * $Ry) ($Len * (0.75 + $r.NextDouble() * 0.4)) $W $Rad ($Ang + ($r.NextDouble() - 0.5) * 2 * $Jit)
        if ($Each) { $opt = @{ Color = (Art-Tone $C (0.9 + $r.NextDouble() * 0.2)); Outline = $O; Shade = 0.4; Round = 2; Dome = 0 }; if ($Clip) { $opt.Clip = $Clip }; Art-Fill $p @opt } else { $ps += $p }
    }
    if (-not $Each) { $opt = @{ Color = $C; Outline = $O; Shade = 0.4; Round = 2; Dome = 0 }; if ($Clip) { $opt.Clip = $Clip }; Art-Fill $ps @opt }
}
# parallel char lines across a remembered shape
function GrillMarks { param($Clip, [double]$X, [double]$Y, [double]$R = 30, [int]$N = 4, [double]$Ang = 45, [double]$W = 2.4, [string]$C = '#2a1c14', [double]$Op = 0.8, [switch]$Cross)
    $ps = @(); $ca = [Math]::Cos($Ang * [Math]::PI / 180); $sa = [Math]::Sin($Ang * [Math]::PI / 180)
    for ($i = 0; $i -lt $N; $i++) { $d = ($i - ($N - 1) / 2.0) * (2.0 * $R / $N); $cx = $X - $sa * $d; $cy = $Y + $ca * $d
        $ps += P-Line @(($cx - $ca * $R), ($cy - $sa * $R), ($cx + $ca * $R), ($cy + $sa * $R)) }
    Art-Fill $ps -Stroke $W -Color $C -Shade 0 -Opacity $Op -Clip $Clip
    if ($Cross) { GrillMarks -Clip $Clip -X $X -Y $Y -R $R -N $N -Ang ($Ang + 90) -W $W -C $C -Op ($Op * 0.8) }
}
function Shine { param([double]$X, [double]$Y, [double]$Rx = 6, [double]$Ry = 2, [double]$Ang = -30, [double]$Op = 0.5, $Clip)
    $opt = @{}; if ($Clip) { $opt.Clip = $Clip }; Art-Highlight -X $X -Y $Y -Rx $Rx -Ry $Ry -Angle $Ang -Opacity $Op @opt }

# ---------------------------------------------------------------------------------------------- tableware
# round / oval plate with a rim and a slightly sunk well. Masks: plate, well
function T-Plate { param([double]$X = 64, [double]$Y = 62, [double]$Rx = 56, [double]$Ry = 50, [string]$C = '#dcd7c8', [double]$Rim = 9, [string]$Well = '', [double]$Depth = 4, [string]$Band = '', [double]$Rot = 0)
    Art-Fill @((E $X $Y $Rx $Ry $Rot), (E $X ($Y + $Depth) ($Rx - 1) $Ry $Rot)) -Color (Art-Tone $C 0.6) -Outline -1 -Shade 0.15 -Dome 0 -Round 2
    Art-Fill (E $X $Y $Rx $Ry $Rot) -Color $C -Outline 1.2 -Shade 0.4 -Round 5 -Dome 0.1 -As plate
    if ($Band) { Art-Fill (E $X $Y ($Rx - 3.5) ($Ry - 3.5) $Rot) -Stroke 2.6 -Color $Band -Shade 0 -Clip plate }
    if (-not $Well) { $Well = Art-Tone $C 0.93 }
    if ($Rim -gt 0) {
        Hollow { Art-Fill (E $X ($Y + 1) ($Rx - $Rim) ($Ry - $Rim) $Rot) -Color $Well -Shade 0.3 -Round 4 -Dome 0 -As well }
        Art-Fill (E $X ($Y + 1) ($Rx - $Rim) ($Ry - $Rim) $Rot) -Stroke 1 -Color (Art-Tone $C 0.5) -Shade 0 -Opacity 0.45
    } else { $global:Art.M['well'] = $global:Art.M['plate'] }
}
# bowl seen from above with a slice of its side showing below the rim. Masks: bowl (side), rim, inside
function T-Bowl { param([double]$X = 64, [double]$Y = 58, [double]$Rx = 54, [double]$Ry = 46, [string]$C = '#dcd7c8', [string]$In = '', [double]$Depth = 12, [double]$RimW = 5, [string]$Band = '', [switch]$Lugs, [string]$LugC = '')
    if (-not $In) { $In = Art-Tone $C 0.62 }
    if ($Lugs) { if (-not $LugC) { $LugC = Art-Tone $C 0.8 }
        Art-Fill @((P-RoundRect ($X - $Rx - 1) ($Y + 3) 14 20 4), (P-RoundRect ($X + $Rx + 1) ($Y + 3) 14 20 4)) -Color $LugC -Outline -1 -Shade 0.5 -Round 3 -Dome 0.2 }
    Art-Fill @((E $X $Y $Rx $Ry), (E $X ($Y + $Depth) ($Rx * 0.9) ($Ry * 0.92))) -Color (Art-Tone $C 0.72) -Outline -1 -Shade 0.55 -Round 8 -Dome 0.3 -As bowl
    if ($Band) { Art-Fill (E $X ($Y + $Depth * 0.55) ($Rx * 0.97) ($Ry * 0.97)) -Stroke 3 -Color $Band -Shade 0 -Clip bowl }
    Art-Fill (E $X $Y $Rx $Ry) -Color $C -Outline 1.4 -Shade 0.35 -Round 3 -Dome 0 -As rim
    Hollow { Art-Fill (E $X $Y ($Rx - $RimW) ($Ry - $RimW)) -Color $In -Outline 1.2 -Shade 0.45 -Round 7 -Dome 0 -As inside }
    $script:B = @{ X = $X; Y = $Y; Rx = ($Rx - $RimW); Ry = ($Ry - $RimW) }
}
# liquid (or rice, stew) inside the last bowl. Mask: soup
function T-Soup { param([string]$C, [double]$Drop = 3, [double]$In = 2, [string]$C2 = '', [double]$Gloss = 0.25)
    $b = $script:B; if (-not $C2) { $C2 = Art-Tone $C 0.72 }
    Art-Fill (E $b.X ($b.Y + $Drop) ($b.Rx - $In) ($b.Ry - $In - 1)) -Color $C -Shade 0.12 -Round 10 -Dome 0 -Grad 0.4 -Grad2 $C2 -GradAngle 50 -Outline 1 -OutlineOpacity 0.6 -Clip inside -As soup
    if ($Gloss -gt 0) { Art-Fill (P-Arc $b.X ($b.Y + $Drop) ($b.Rx - $In - 5) ($b.Ry - $In - 6) 195 55) -Stroke 2 -Color '#ffffff' -Shade 0 -Opacity $Gloss -Feather 0.8 -Clip soup }
}
# board / tray / plank. Masks: board
function T-Board { param([double]$X = 64, [double]$Y = 62, [double]$W = 108, [double]$H = 80, [string]$C = '#8c6a45', [double]$Rad = 6, [double]$Rot = 0, [double]$Depth = 4, [int]$Grain = 0, [double]$Mottle = 0.08, [int]$Seed = 3)
    Art-Fill @((P-RoundRect $X $Y $W $H $Rad $Rot), (P-RoundRect $X ($Y + $Depth) $W $H $Rad $Rot)) -Color (Art-Tone $C 0.58) -Outline -1 -Shade 0.15 -Dome 0 -Round 2
    Art-Fill (P-RoundRect $X $Y $W $H $Rad $Rot) -Color $C -Outline 1.2 -Shade 0.3 -Round 3 -Dome 0 -Mottle $Mottle -MottleScale 14 -Seed $Seed -As board
    if ($Grain -gt 0) { $r = New-Object System.Random $Seed; $ps = @()
        for ($i = 0; $i -lt $Grain; $i++) { $gy = ($i + 0.5) / $Grain * $H - $H / 2 + ($r.NextDouble() - 0.5) * 3; $g0 = - $W / 2 + $r.NextDouble() * $W * 0.3; $g1 = $W / 2 - $r.NextDouble() * $W * 0.3
            $ps += P-Line (Xf @($g0, $gy, (($g0 + $g1) / 2), ($gy + 1.5), $g1, $gy) $X $Y $Rot) }
        Art-Fill $ps -Stroke 1 -Color (Art-Tone $C 0.6) -Shade 0 -Opacity 0.55 -Clip board }
}
# small round cup of sauce
function T-Cup { param([double]$X, [double]$Y, [double]$R = 11, [string]$C = '#dcd7c8', [string]$Sauce = '#5a3018')
    Art-Fill @((E $X $Y $R ($R * 0.9)), (E $X ($Y + 3) ($R * 0.9) ($R * 0.85))) -Color (Art-Tone $C 0.7) -Outline 2 -Shade 0.4 -Round 3 -Dome 0.2
    Art-Fill (E $X $Y $R ($R * 0.9)) -Color $C -Outline 1 -Shade 0.3 -Round 2 -Dome 0
    Art-Fill (E $X ($Y + 0.5) ($R - 2.6) ($R * 0.9 - 2.6)) -Color $Sauce -Outline 0.9 -Shade 0.2 -Round 3 -Dome 0 -Grad 0.3 -GradAngle 50
    Shine ($X - $R * 0.3) ($Y - $R * 0.25) ($R * 0.28) 1.2 -30 0.35
}

# ---------------------------------------------------------------------------------------------- garnish
function G-Wedge { param([double]$X, [double]$Y, [double]$R = 10, [double]$Rot = 0, [string]$C = '#e0c545')      # lemon / lime wedge
    Fd (P-Almond $X $Y $R ($R * 0.55) 0.9 $Rot) (Art-Tone $C 0.85) 1.6 2.5
    $p = Xf @(0, 0.5) $X $Y $Rot $R
    Fp (P-Almond $p[0] $p[1] ($R * 0.72) ($R * 0.3) 0.9 $Rot) (Art-Mix $C '#fff6c8' 0.55) 0.9
}
function G-Slice { param([double]$X, [double]$Y, [double]$R = 9, [string]$C = '#e0c545', [double]$Sq = 0.85)     # citrus wheel
    Fd (E $X $Y $R ($R * $Sq)) (Art-Tone $C 0.9) 1.6 2
    Fp (E $X $Y ($R - 2) ($R * $Sq - 2)) (Art-Mix $C '#fff6c8' 0.5)
    $ps = @(); for ($a = 0; $a -lt 180; $a += 45) { $ca = [Math]::Cos($a * [Math]::PI / 180) * ($R - 2); $sa = [Math]::Sin($a * [Math]::PI / 180) * ($R * $Sq - 2); $ps += P-Line @(($X - $ca), ($Y - $sa), ($X + $ca), ($Y + $sa)) }
    Art-Fill $ps -Stroke 0.9 -Color (Art-Tone $C 0.8) -Shade 0 -Opacity 0.8
}
function G-Leaf { param([double]$X, [double]$Y, [double]$Rx = 12, [double]$Ry = 6, [double]$Rot = 0, [string]$C = '#5f8a3e', [double]$O = 1.6)
    Fd (P-Almond $X $Y $Rx $Ry 1 $Rot) $C $O 2.5 0.4 0.1
    $p = Xf @(-0.8, 0, 0.8, 0) $X $Y $Rot $Rx; St @($p[0], $p[1], $p[2], $p[3]) 0.9 (Art-Tone $C 0.6) 0 0.8
}
function G-Chilli { param([double]$X, [double]$Y, [double]$L = 12, [double]$Rot = 0, [double]$W = 4, [string]$C = '#b5382c')
    $p = Xf @(-0.5, 0, 0, -0.12, 0.5, 0.05) $X $Y $Rot $L
    Art-Fill (P-Tube $p @($W, ($W * 0.9), 1)) -Color $C -Outline 1.4 -Shade 0.5 -Round 2 -Dome 0.2
    $q = Xf @(-0.5, 0, -0.68, -0.08) $X $Y $Rot $L; St @($q[0], $q[1], $q[2], $q[3]) 1.6 '#55702e' 1
}
function G-Skewer { param([double]$X1, [double]$Y1, [double]$X2, [double]$Y2, [double]$W = 2.2, [string]$C = '#d8c08a') St @($X1, $Y1, $X2, $Y2) $W $C 1.3 }
function G-Rings { param([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [int]$N = 6, [string]$C = '#86aa52', [int]$Seed = 1, $Clip, [double]$R = 2.6)   # scallion rings
    $rn = New-Object System.Random $Seed; $ps = @()
    for ($i = 0; $i -lt $N; $i++) { $a = $rn.NextDouble() * 6.2832; $d = [Math]::Sqrt($rn.NextDouble()); $ps += P-Ellipse ($X + [Math]::Cos($a) * $d * $Rx) ($Y + [Math]::Sin($a) * $d * $Ry) $R ($R * 0.85) }
    $opt = @{}; if ($Clip) { $opt.Clip = $Clip }
    Art-Fill $ps -Stroke 1.5 -Color $C -Shade 0 -Outline 0.8 @opt
}
# fish outline facing LEFT (head at -x), as a point list for P-Curve
function Fish-Pts { param([double]$L, [double]$H, [double]$Tail = 0.2, [double]$TailH = 0.8, [double]$Belly = 1)
    $a = $L / 2; $b = $H / 2; $px = $a * (1 - 2 * $Tail)
    return , @((-$a), 0, (-$a * 0.62), (-$b * 0.8), (-$a * 0.1), (-$b), ($px * 0.6), (-$b * 0.62), $px, (-$b * 0.2), $a, (-$b * $TailH), ($a * 0.86), 0, $a, ($b * $TailH), $px, ($b * 0.2), ($px * 0.6), ($b * 0.62 * $Belly), (-$a * 0.1), ($b * $Belly), (-$a * 0.62), ($b * 0.8 * $Belly))
}
function P-Fish { param([double]$X, [double]$Y, [double]$L, [double]$H, [double]$Rot = 0, [double]$Tail = 0.2, [double]$TailH = 0.8, [double]$Belly = 1, [double]$Tension = 0.4)
    P-Curve (Xf (Fish-Pts $L $H $Tail $TailH $Belly) $X $Y $Rot) $Tension }
function Fish-Eye { param([double]$X, [double]$Y, [double]$R = 2.6, [string]$C = '#e8e2cc') Art-Fill (E $X $Y $R) -Color $C -Outline 1 -Shade 0; Art-Fill (E $X $Y ($R * 0.5)) -Color '#101012' -Shade 0 }

# ---------------------------------------------------------------------------------------------- the dishes
$Dishes = [ordered]@{}

$Dishes.AndChips_Cod = {
    # newsprint, a big battered fillet, a heap of chips, lemon
    Art-Fill @((P-RoundRect 64 64 96 96 3 14), (P-RoundRect 64 67 96 96 3 14)) -Color (Art-Tone $paper 0.6) -Outline -1 -Shade 0.1 -Dome 0
    Art-Fill (P-RoundRect 64 64 96 96 3 14) -Color $paper -Outline 1.2 -Shade 0.25 -Round 3 -Dome 0 -As pap
    $ln = @(); foreach ($d in -34, -26, -18, 18, 26, 34) { $ln += P-Line (Xf @(-38, $d, 38, $d) 64 64 14) }
    Art-Fill $ln -Stroke 2.2 -Color '#6f6a5e' -Shade 0 -Opacity 0.3 -Clip pap
    Sticks 82 82 22 16 12 30 6.5 '#e0bb55' 1.5 7 -Ang 20 -Jit 60 -Each
    Fd (P-Blob 52 48 38 19 -18 0.1 6 4) $batter 2.2 7 0.6 0.4 @{ Mottle = 0.12; MottleScale = 6; As = 'fish' }
    Bits 52 48 30 13 16 1.2 2.4 (Art-Tone $batter 0.72) -Seed 5 -Clip fish
    Shine 40 40 12 3 -18 0.35 fish
    G-Wedge 100 34 12 -40
}

$Dishes.Battered_Dogfish = {
    # enamel plate, chunky dark-gold nuggets (one bitten open), tartar cup
    T-Plate -C '#d9dad4' -Band '#3f5f8a' -Rim 10
    $n = 0
    foreach ($p in @(40, 50, 17, 13, 20), @(72, 44, 16, 12, -15), @(54, 78, 18, 13, -8), @(86, 72, 15, 12, 30)) {
        $n++; Fd (P-Blob $p[0] $p[1] $p[2] $p[3] $p[4] 0.13 6 (20 + $n)) '#c28430' 2 6 0.6 0.45 @{ Mottle = 0.14; MottleScale = 5; As = "n$n" }
        Bits $p[0] $p[1] ($p[2] * 0.7) ($p[3] * 0.7) 7 1 2 '#96601e' -Seed (30 + $n) -Clip "n$n"
    }
    Fd (E 59 82 9 7 -8) '#efe9d8' 1.3 3 0.3 0.1 @{ Clip = 'n3' }
    T-Cup 92 36 12 '#dcd7c8' '#e9e4cf'
    Bits 92 36 7 6 6 0.9 1.5 $green -Seed 3
    Art-Fill (P-Blob 34 82 9 6 20 0.2 5 9) -Color '#7f9a4a' -Outline 1.5 -Shade 0.4 -Round 3 -Mottle 0.1
}

$Dishes.Blackened_Tilapia = {
    # iron skillet with a handle, two black spice-crusted fillets, lemon, butter
    Fd (P-RoundRect 100 100 46 13 5 45) $iron 1.7 4 0.5 0.2
    Fp (E 112 112 2.6) '#131316'
    Art-Fill (E 54 56 49 45) -Color $iron -Outline -1 -Shade 0.5 -Round 5 -Dome 0 -As pan
    Hollow { Art-Fill (E 54 57 42 38) -Color '#25262a' -Outline 1.2 -Shade 0.4 -Round 6 -Dome 0 -As well }
    Fp (P-Blob 56 60 34 28 0 0.2 6 3) '#7a5a22' 0.5 @{ Clip = 'well'; Feather = 3 }
    foreach ($f in @(42, 46, -28, 1), @(62, 68, -20, 2)) {
        $pts = Xf @(-30, 0, -18, -11, 6, -12, 26, -6, 31, 0, 24, 7, 4, 12, -18, 10) $f[0] $f[1] $f[2]
        Fd (P-Curve $pts) '#8a4426' 2 4 0.5 0.3 @{ As = "f$($f[3])" }
        Fd (P-Curve (Xf @(-25, 0, -15, -8, 6, -9, 22, -4, 26, 0, 20, 4, 4, 8, -15, 7) $f[0] $f[1] $f[2])) '#231c1c' 0 3 0.5 0.3 @{ Ragged = 0.5; RaggedScale = 3; Mottle = 0.2; MottleScale = 4; Seed = $f[3] }
        Bits $f[0] $f[1] 20 6 8 0.8 1.6 '#a8552c' -Seed (4 + $f[3]) -Clip "f$($f[3])"
    }
    G-Slice 78 36 10 $lemon
    Fd (P-RoundRect 30 76 11 9 2 15) $butter 1.4 2 0.4 0.1
}

$Dishes.BlubberStew_Walrus = {
    # wooden bowl, thick pale stew, pink-edged blubber cubes, roots, a wooden spoon
    T-Bowl -C '#7b5a3c' -In '#4f3824' -RimW 6 -Depth 13
    T-Soup '#cfae6e' -C2 '#a8843f' -Gloss 0.15
    $n = 0
    foreach ($p in @(44, 50, 12), @(70, 46, -20), @(56, 72, 30), @(84, 66, 5), @(34, 68, -35)) {
        $n++; Fd (P-RoundRect $p[0] $p[1] 19 16 4 $p[2]) '#c9938a' 1.6 3 0.4 0.2 @{ Clip = 'soup' }
        $q = Xf @(-1.5, -2) $p[0] $p[1] $p[2]; Fd (P-RoundRect $q[0] $q[1] 14 10 3 $p[2]) '#efe2d2' 0 3 0.4 0.3 @{ Clip = 'soup' }
    }
    Art-Fill @((E 60 58 6 5), (E 76 80 6 5), (E 40 84 5 4), (E 92 50 5 4)) -Color $carrot -Outline 1.4 -Shade 0.4 -Round 2 -Clip soup
    Bits 62 62 40 30 9 1.2 2 '#6f7f3a' -Seed 4 -Clip soup
    # spoon
    St @(86, 44, 120, 14) 6 '#a98558' 1.8
    Fd (E 82 48 10 8 -40) '#a98558' 1.8 3 0.4 0.2
}

$Dishes.Boiled_Isopod = {
    # a whole armoured isopod, boiled orange, on a grey-blue oval; lemon and a butter cup
    T-Plate -C $stone -Rx 57 -Ry 48 -Rim 8
    $sh = '#d98862'; $ax = 62; $ay = 64; $rot = -20
    # legs and antennae under the shell
    $lg = @(); foreach ($t in -26, -16, -6, 4, 14, 24) { foreach ($s in -1, 1) { $lg += P-Line (Xf @($t, ($s * 12), ($t - 3), ($s * 27), ($t - 7), ($s * 31)) $ax $ay $rot) } }
    Art-Fill $lg -Stroke 2.6 -Color '#b9643f' -Shade 0 -Outline 1.3
    Art-Fill @((P-Line (Xf @(36, -5, 48, -14, 52, -24) $ax $ay $rot)), (P-Line (Xf @(36, 5, 50, 6, 58, 0) $ax $ay $rot))) -Stroke 2 -Color '#b9643f' -Shade 0 -Outline 1.2
    # tail fan, then plates from tail to head
    Fd (P-Curve (Xf @(-30, -12, -46, -9, -50, 0, -46, 9, -30, 12) $ax $ay $rot)) (Art-Tone $sh 0.85) 2 4 0.5 0.3
    $w = 15, 20, 23, 24, 23, 21, 17; $i = 0
    foreach ($t in -30, -20, -10, 0, 10, 20, 29) { $p = Xf @($t, 0) $ax $ay $rot
        Fd (E $p[0] $p[1] 9 $w[$i] $rot) $sh 1.8 5 0.6 0.35 @{ Spec = 0.25 }; $i++ }
    $h = Xf @(38, 0, 39, -7, 39, 7) $ax $ay $rot
    Fd (E $h[0] $h[1] 8 12 $rot) (Art-Tone $sh 0.9) 1.8 4 0.6 0.3
    Fp @((E $h[2] $h[3] 2.6 3.4 $rot), (E $h[4] $h[5] 2.6 3.4 $rot)) '#1a1416'
    T-Cup 96 88 10 '#dcd7c8' $butter
    G-Wedge 30 36 11 -30
}

$Dishes.Braised_Otter = {
    # terracotta dish with lugs, glossy brown stock; three thick cuts of dark meat, a rind of fat on each, one on the bone;
    # two knots of kelp, peppercorns, a few slivers of scallion
    T-Bowl -C $terra -In '#6a3c26' -Lugs -Depth 8 -Rx 50 -Ry 46 -RimW 6 -Y 60
    T-Soup '#a4622c' -C2 '#5e3016' -Gloss 0.3
    foreach ($k in @(32, 80, 25), @(92, 84, -35)) {
        foreach ($s in -1, 1) { $p = Xf @(($s * 7.5), 0) $k[0] $k[1] $k[2]; Fd (P-Almond $p[0] $p[1] 8.5 5 1 ($k[2] + $s * 22)) '#2c5a38' 1.6 2.5 0.4 0.1 }
        Fd (E $k[0] $k[1] 3.6 4.2 $k[2]) '#3f7448' 1.5 2 0.4 0.2
    }
    St @(84, 60, 108, 43) 5.5 $bone 1.7
    Fd (P-Blob 109 42 6 5 0 0.25 4 2) $bone 1.7 2
    $n = 0
    foreach ($p in @(44, 60, 27, 21, -15), @(78, 68, 26, 20, 20), @(64, 40, 24, 18, 5)) { $n++
        Fd (P-RoundRect $p[0] $p[1] $p[2] $p[3] 6.5 $p[4]) '#7c3c22' 2 6 0.6 0.3 @{ Spec = 0.45; SpecPower = 14; As = "m$n" }
        $q = Xf @(0, (- $p[3] / 2 + 2.2)) $p[0] $p[1] $p[4]; Fp (P-RoundRect $q[0] $q[1] $p[2] 5 1 $p[4]) '#d9aa6c' 0.9 @{ Clip = "m$n" }
        $ln = @(); foreach ($dx in -6, 0, 6) { $a = Xf @($dx, -4, ($dx + 1.5), 7) $p[0] $p[1] $p[4]; $ln += P-Line @($a[0], $a[1], $a[2], $a[3]) }
        Art-Fill $ln -Stroke 1.3 -Color '#3a180c' -Shade 0 -Opacity 0.6 -Clip "m$n"
        $h = Xf @(-4, 1) $p[0] $p[1] $p[4]; Shine $h[0] $h[1] 6 1.6 ($p[4] - 10) 0.45 -Clip "m$n" }
    Sticks 60 58 26 20 5 9 2 '#c4dc94' 1 3 -Jit 180 -Each
    Bits 62 64 34 28 8 1.3 1.9 '#17110f' -Seed 8 -Clip soup
}

$Dishes.Broth_Piranha = {
    # white bowl, red peppery broth, a whole toothy piranha lying in it
    T-Bowl -C $porc -In '#a9a493' -Band '#9a3a2a'
    T-Soup '#b5502c' -C2 '#8a2f1e'
    Fd (P-Fish 62 60 70 44 -8 0.17 0.95 1.15) '#7f878c' 2 8 0.6 0.4 @{ Clip = 'soup'; As = 'fish' }
    Fp (P-Blob 56 72 24 9 -8 0.1 5 2) '#b8432e' 0.9 @{ Clip = 'fish'; Feather = 2.5 }
    Fp (P-Curve (Xf @(-35, 2, -22, 1, -20, 9, -30, 10) 62 60 -8)) '#3a1414' 1 @{ Clip = 'fish' }
    Art-TeethRow -X1 31 -Y1 66 -X2 42 -Y2 63 -Count 4 -Height 6.5 -Needle -Side 1 -Clip fish
    Art-TeethRow -X1 33 -Y1 73 -X2 43 -Y2 70 -Count 4 -Height 6.5 -Needle -Side -1 -Clip fish
    Fish-Eye 42 55 4 '#d9b23a'
    St @(52, 48, 56, 60, 52, 70) 1.2 '#3f474c' 0 0.7 @{ Clip = 'fish' }
    Fp (E 64 80 44 16) '#b5502c' 0.45 @{ Clip = 'soup'; Feather = 4 }
    Bits 64 60 42 34 12 1 1.7 '#1a1210' -Seed 12 -Clip soup
    G-Rings 80 44 16 8 4 '#c9402c' 5 soup 3
    G-Rings 84 84 10 5 3 $scal 6 soup 2.6
}

$Dishes.Cakes_Crab = {
    # white plate, three golden pucks, lemon, remoulade, a red claw
    T-Plate -C $porc -Rim 10
    foreach ($p in @(44, 50), @(80, 54), @(60, 80)) {
        Art-Fill @((E $p[0] $p[1] 17 13), (E $p[0] ($p[1] + 6) 17 13)) -Color '#a8742e' -Outline 2 -Shade 0.4 -Round 4 -Dome 0.2
        Fd (E $p[0] $p[1] 17 13) '#d6a04a' 1.2 5 0.5 0.3 @{ Mottle = 0.16; MottleScale = 4; Seed = $p[0] }
        Bits $p[0] $p[1] 12 9 8 0.9 1.8 '#a8702a' -Seed $p[1]
        Bits $p[0] $p[1] 12 9 3 0.9 1.4 '#c0452c' -Seed ($p[1] + 3)
    }
    # claw
    Fd (P-Curve @(84, 24, 96, 14, 108, 16, 112, 26, 104, 36, 92, 36, 86, 32)) '#c0452c' 2 4 0.6 0.3
    Fd (P-Fang 106 20 -50 13 6 0.4) '#c0452c' 1.6 2
    Fd (P-Fang 110 28 -25 12 5 -0.3) '#a03322' 1.6 2
    G-Wedge 98 84 11 30
    Fd (P-Blob 30 76 8 6 0 0.15 5 2) '#e6c9a8' 1.5 4 0.5 0.4
    G-Leaf 32 34 10 5 -30
}

$Dishes.CedarPlanked_Salmon = {
    # a red cedar plank charred at the corners, a whole orange side of salmon, lemon wheels, dill
    T-Board -W 114 -H 62 -C $cedar -Rad 3 -Rot -10 -Grain 6 -Y 64
    foreach ($p in @(12, 70), @(118, 52), @(14, 40), @(114, 88)) { Fp (E $p[0] $p[1] 12 12) '#1c1412' 0.75 @{ Clip = 'board'; Feather = 5 } }
    $pts = Xf @(-46, 2, -36, -15, -10, -19, 20, -15, 44, -7, 50, 0, 44, 8, 18, 15, -12, 18, -36, 14) 64 62 -10
    Fd (P-Curve $pts) '#6f7a80' 2.2 4 0.4 0.2
    $pts2 = Xf @(-45, 1, -36, -14, -10, -18, 20, -14, 42, -6, 47, 0, 42, 5, 18, 11, -12, 14, -36, 10) 64 61 -10
    Fd (P-Curve $pts2) '#dc7a4e' 0 6 0.55 0.35 @{ As = 'sal' }
    $ch = @(); foreach ($t in -32, -20, -8, 4, 16, 28, 38) { $ch += P-Line (Xf @(($t + 5), -16, $t, -2, ($t + 5), 13) 64 61 -10) }
    Art-Fill $ch -Stroke 1.6 -Color '#f2b892' -Shade 0 -Opacity 0.85 -Clip sal
    St (Xf @(-44, -2, 44, -1) 64 61 -10) 1.4 '#b85a36' 0 0.6 @{ Clip = 'sal' }
    G-Slice 46 62 9 $lemon; G-Slice 68 58 9 $lemon
    $d = @(); foreach ($a in -60, -30, 0, 30) { $d += P-Line (Xf @(0, 0, 12, 0) 86 54 ($a - 20)) }; Art-Fill $d -Stroke 1.8 -Color '#4f7a3a' -Shade 0 -Outline 0.8
}

$Dishes.Ceviche = {
    # glass coupe, white cubes, purple onion, chilli, lime on the rim, two corn chips stuck in at one side
    T-Bowl -C '#8fbcb2' -In '#5f8f88' -Y 66 -Rx 52 -Ry 43 -Depth 10 -RimW 4
    T-Soup '#dfe6cf' -C2 '#b9c9a8' -Gloss 0
    $r = New-Object System.Random 4
    foreach ($p in @(40, 60), @(56, 52), @(74, 60), @(48, 76), @(66, 74), @(84, 76), @(32, 74), @(60, 88), @(88, 60)) {
        Fd (P-RoundRect $p[0] $p[1] 14 12 3 ($r.Next(0, 90))) '#efe6da' 1.4 3 0.4 0.2 @{ Clip = 'soup'; Light = '#fffaf2'; Shadow = '#d9a8a0' } }
    foreach ($p in @(46, 64, 10, 20), @(72, 66, 9, 200), @(58, 80, 11, 100), @(82, 66, 8, 300)) { Art-Fill (P-Arc $p[0] $p[1] $p[2] ($p[2] * 0.7) $p[3] 200) -Stroke 2.2 -Color '#8f4a80' -Shade 0 -Outline 0.9 -Clip soup }
    G-Rings 60 68 30 22 4 $chil 3 soup 2.6
    Bits 60 68 34 24 9 1.5 2.6 '#4f8a3a' -Seed 9 -Clip soup
    Fd (P-Curve @(70, 46, 82, 8, 100, 42) 0.15) '#d9a544' 1.8 2 0.4 0.1 @{ Mottle = 0.12; MottleScale = 4 }
    Fd (P-Curve @(92, 56, 118, 30, 114, 64) 0.15) '#cf9838' 1.8 2 0.4 0.1 @{ Mottle = 0.12; MottleScale = 4 }
    G-Wedge 22 46 12 -60 $lime
}

$Dishes.Chowder_Clam = {
    # a crusty bread bowl full of cream chowder, potato, bacon, parsley, three ridged clams on top, the bread lid beside it
    Fd (P-Blob 60 62 53 47 0 0.04 7 2) '#b47a3c' 1.7 14 0.7 0.5 @{ Mottle = 0.12; MottleScale = 9; As = 'loaf' }
    Fp (E 44 40 16 8 -30) '#d9a860' 0.35 @{ Clip = 'loaf'; Feather = 4 }
    Fd (P-Blob 60 58 40 34 0 0.05 9 3) '#e6d3a2' 1.5 3 0.3 0
    Hollow { Art-Fill (P-Blob 60 59 35 29 0 0.04 9 4) -Color '#efe6cc' -Outline 1.2 -Shade 0.3 -Round 6 -Dome 0 -As soup }
    Art-Fill @((P-RoundRect 36 62 8 7 2 20), (P-RoundRect 84 70 8 7 2 -15), (P-RoundRect 44 78 7 6 2 40), (P-RoundRect 60 40 7 6 2 0), (P-RoundRect 72 80 7 6 2 10), (P-RoundRect 62 58 7 6 2 30)) -Color '#e6cf8a' -Outline 1.1 -Shade 0.3 -Round 2 -Clip soup
    Bits 60 60 28 22 7 1.6 2.4 '#a8503a' -Seed 3 -Clip soup
    Bits 60 60 28 22 8 1 1.6 $green -Seed 5 -Clip soup
    $k = 0
    foreach ($s in @(44, 50, -30, 1.45), @(78, 52, 50, 1.3), @(58, 74, 160, 1.35)) { $k++
        Fd (P-Curve (Xf @(-9, 3, -8, -4, 0, -9, 8, -4, 9, 3, 3, 7, -3, 7) $s[0] $s[1] $s[2] $s[3])) '#8f8a9a' 1.7 4 0.6 0.4 @{ As = "cl$k" }
        $rr = @(); foreach ($a in -3, -1.5, 0, 1.5, 3) { $rr += P-Line (Xf @(($a * 2.6), -8, ($a * 0.5), 6) $s[0] $s[1] $s[2] $s[3]) }
        Art-Fill $rr -Stroke 1 -Color '#4a4658' -Shade 0 -Opacity 0.75 -Clip "cl$k"
        $h = Xf @(0, 6.5) $s[0] $s[1] $s[2] $s[3]; Fd (E $h[0] $h[1] 2.8 2.2 $s[2]) '#5a5668' 1 1 }
    # lid
    Fd (P-Blob 100 98 21 18 0 0.05 7 6) '#b47a3c' 1.7 9 0.7 0.5 @{ Mottle = 0.12; MottleScale = 8 }
    Fp (E 95 92 7 4 -30) '#d9a860' 0.4 @{ Feather = 2 }
}

$Dishes.Cornmeal_Catfish = {
    # tin tray, checked paper, two gritty yellow fillets with forked tails, hush puppies, lemon
    T-Plate -C $tin -Rx 57 -Ry 47 -Rim 7 -Well '#8a9092'
    Art-Fill (P-RoundRect 64 63 70 70 2 45) -Color '#ddd6c6' -Outline 1.2 -Shade 0.15 -Dome 0 -Round 2 -Clip plate -As pap
    $sq = @(); for ($i = -3; $i -le 3; $i++) { for ($j = -3; $j -le 3; $j++) { if ((($i + $j) % 2) -eq 0) { $c = Xf @(($i * 11), ($j * 11)) 64 63 45; $sq += P-RoundRect $c[0] $c[1] 11 11 0 45 } } }
    Art-Fill $sq -Color '#b0443a' -Shade 0 -Opacity 0.75 -Clip pap
    foreach ($f in @(54, 50, -22, 1), @(66, 74, -12, 2)) {
        Fd (P-Fish $f[0] $f[1] 74 24 $f[2] 0.16 1.0 1 0.45) '#dba63a' 2 6 0.6 0.35 @{ Mottle = 0.18; MottleScale = 3; Seed = $f[3]; As = "c$($f[3])" }
        Bits $f[0] $f[1] 28 8 14 0.8 1.5 '#a8741e' -Seed (6 + $f[3]) -Clip "c$($f[3])"
        Bits $f[0] $f[1] 28 8 8 0.8 1.3 '#f2d478' -Seed (9 + $f[3]) -Clip "c$($f[3])"
    }
    foreach ($p in @(98, 46), @(104, 62), @(24, 76)) { Fd (E $p[0] $p[1] 8 7.5) '#a86a26' 1.8 5 0.65 0.5 @{ Mottle = 0.15; MottleScale = 3 } }
    G-Wedge 32 36 11 -35
}

$Dishes.Donburi = {
    # deep indigo bowl, white rice, red fish slices fanned over it, sauce, shiso, ginger, chopsticks
    T-Bowl -C $indigo -In '#27344c' -Depth 14 -Rx 52 -Ry 45 -Y 58 -RimW 5
    $st = @(); foreach ($a in 20, 45, 70, 110, 135, 160) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); $st += P-Line @((64 + $c * 46), (60 + $s * 40), (64 + $c * 52), (72 + $s * 46)) }
    Art-Fill $st -Stroke 2.2 -Color '#c9cfd6' -Shade 0 -Opacity 0.8 -Clip bowl
    Art-Fill (P-Blob 64 59 44 37 0 0.03 14 2) -Color $rice -Outline 1.2 -Shade 0.45 -Round 9 -Dome 0.3 -Mottle 0.05 -MottleScale 3 -Clip inside -As soup
    Bits 64 60 38 30 26 1.1 1.6 '#c9c2ae' -Seed 2 -Clip soup -Long 1.6 -Op 0.7
    G-Leaf 90 44 15 9 -40 '#4f8a3e'
    $i = 0
    foreach ($a in -66, -33, 0, 33, 66) { $c = Xf @(0, -19) 60 76 $a
        Fd (P-RoundRect $c[0] $c[1] 16 33 6 $a) '#c8523f' 1.7 4 0.5 0.3 @{ As = "s$i"; Spec = 0.2 }
        $ln = @(); foreach ($d in -9, 0, 9) { $ln += P-Line (Xf @(-8, ($d - 2.5), 8, ($d + 2.5)) $c[0] $c[1] $a) }
        Art-Fill $ln -Stroke 1.3 -Color '#efb09a' -Shade 0 -Opacity 0.85 -Clip "s$i"; $i++ }
    Fd (P-Blob 60 82 8 6 0 0.2 6 3) '#e3a39c' 1.4 3 0.5 0.4
    G-Rings 60 68 5 4 3 $scal 4 $null 2.4
    St @(92, 12, 122, 78) 2.6 '#6a2a22' 1.3
    St @(99, 10, 125, 70) 2.6 '#6a2a22' 1.3
}

$Dishes.FinSoup_Megalodon = {
    # black iron cauldron, amber broth, one enormous dark fin breaking the surface and overhanging the rim
    T-Bowl -C $iron -In '#1e1f22' -Lugs -Y 66 -Rx 52 -Ry 42 -Depth 12 -RimW 6
    T-Soup '#b98a3a' -C2 '#8a5f22'
    G-Leaf 36 74 12 6 20 '#6f9a4a'; G-Leaf 90 82 11 6 -20 '#6f9a4a'
    Art-Fill @((E 64 78 30 9), (E 64 78 38 13)) -Stroke 1.3 -Color '#f2dca0' -Shade 0 -Opacity 0.5 -Clip soup
    $fin = P-Curve @(40, 78, 52, 46, 70, 16, 84, 5, 82, 30, 88, 56, 94, 78, 66, 84) 0.4
    Fd $fin '#56626c' 1.9 7 0.6 0.3 @{ As = 'fin'; Grad = 0.3; Grad2 = '#3a444c'; GradAngle = 0 }
    $ry = @(); foreach ($t in 0, 1, 2, 3, 4) { $ry += P-Line @((50 + $t * 9), 76, (66 + $t * 4.5), (30 + $t * 2)) }
    Art-Fill $ry -Stroke 1.2 -Color '#2e363c' -Shade 0 -Opacity 0.6 -Clip fin
    Fp (P-Poly @(84, 30, 90, 34, 84, 38)) '#000000' 1 @{ Blend = 'Erase' }
    Fp (E 64 80 30 6) '#b98a3a' 0.6 @{ Clip = 'fin'; Feather = 2 }
    Bits 64 70 40 24 6 1.2 1.8 '#e9d9a0' -Seed 3 -Clip soup -Op 0.7
}

$Dishes.FinSoup_Shark = {
    # fine porcelain bowl on a saucer, clear gold broth, a small pale combed fin, scallion, a china spoon
    T-Plate -C '#e3ded0' -Rx 56 -Ry 48 -Rim 0 -Y 64 -Band '#a8463a'
    T-Bowl -C '#e6e1d4' -In '#b9b4a4' -X 58 -Y 58 -Rx 42 -Ry 36 -Depth 8 -RimW 4 -Band '#3f5f8a'
    T-Soup '#d6aa4c' -C2 '#b98632' -Gloss 0.35
    $fin = P-Curve @(32, 70, 44, 54, 58, 42, 78, 30, 74, 46, 76, 58, 82, 70, 58, 75) 0.3
    Fd $fin '#eddba6' 1.7 4 0.4 0.2 @{ As = 'fin' }
    $ry = @(); foreach ($t in 0, 1, 2, 3, 4, 5) { $ry += P-Line @((38 + $t * 7.6), 72, (60 + $t * 3.2), (42 + $t * 0.5)) }
    Art-Fill $ry -Stroke 1.1 -Color '#b0904e' -Shade 0 -Opacity 0.85 -Clip fin
    Fp (E 58 76 26 5) '#d6aa4c' 0.6 @{ Clip = 'fin'; Feather = 2 }
    G-Rings 40 50 6 4 3 $scal 2 soup 2.4
    Fd (P-RoundRect 104 60 9 44 4 20) '#e6e1d4' 1.9 3 0.4 0.2
    Fd (E 96 86 11 13 20) '#e6e1d4' 1.9 4 0.4 0.2
    Hollow { Art-Fill (E 96 86 7.5 9.5 20) -Color '#cfcabb' -Shade 0.4 -Round 3 -Dome 0 }
    St @(108, 44, 104, 62) 1.6 '#3f5f8a' 0 0.9
}

$Dishes.FlipperPie_Seal = {
    # a tin of pie under a crimped golden lid, vents cut in it, one wedge gone to show the dark flipper meat
    Art-Fill @((E 64 62 57 50), (E 64 68 54 48)) -Color '#6f7578' -Outline -1 -Shade 0.4 -Round 4 -Dome 0.1
    Art-Fill (E 64 62 57 50) -Color $tin -Outline 1.2 -Shade 0.4 -Round 3 -Dome 0
    $cr = @(); for ($a = 0; $a -lt 360; $a += 18) { $cr += E (64 + [Math]::Cos($a * [Math]::PI / 180) * 47) (62 + [Math]::Sin($a * [Math]::PI / 180) * 40.5) 8 7 }
    $cr += E 64 62 46 39
    Art-Fill $cr -Color '#c58c40' -Outline 1.8 -Shade 0.6 -Round 4 -Dome 0.1 -As crust
    Art-Fill (E 64 61 41 34.5) -Color '#d9a550' -Outline 1 -OutlineOpacity 0.5 -Shade 0.55 -Round 12 -Dome 0.5 -Mottle 0.1 -MottleScale 8 -As lid
    Fp (E 50 48 18 10 -25) '#edc878' 0.4 @{ Clip = 'lid'; Feather = 5 }
    Art-Fill @((P-Line @(52, 44, 58, 54)), (P-Line @(64, 40, 64, 52)), (P-Line @(76, 44, 70, 54))) -Stroke 2.6 -Color '#4a2c18' -Shade 0 -Clip lid
    # the missing wedge
    Art-Fill (P-Poly @(64, 62, 116, 74, 84, 110)) -Color '#3a2218' -Outline 1.6 -Shade 0.2 -Dome 0 -Round 2 -Clip crust -As cut
    Fd (P-Blob 86 80 9 7 20 0.15 5 2) '#7a4a38' 1.4 3 0.5 0.3 @{ Clip = 'cut' }
    Fd (P-Blob 96 88 8 6 -10 0.15 5 3) '#6a3c2c' 1.4 3 0.5 0.3 @{ Clip = 'cut' }
    Fd (E 82 92 4 3.5) $carrot 1.2 2 0.4 0.2 @{ Clip = 'cut' }
    St @(78, 74, 92, 78) 3 $bone 1.2 1 @{ Clip = 'cut' }
    Shine 80 70 5 1.5 15 0.3 cut
}

$Dishes.FriedRings_Squid = {
    # red basket, paper, a heap of pale gold rings, lemon, a cup of red sauce
    T-Plate -C '#a23b30' -Rx 57 -Ry 48 -Rim 7 -Well '#7a2a22'
    Art-Fill (P-Blob 62 62 44 37 0 0.1 9 3) -Color '#e3dccb' -Outline 1.2 -Shade 0.2 -Dome 0 -Round 2 -Clip plate
    $r = New-Object System.Random 11
    foreach ($p in @(38, 50, 12), @(60, 42, 11), @(46, 74, 12), @(70, 62, 13), @(54, 58, 12), @(80, 80, 11), @(64, 84, 10), @(34, 66, 9), @(78, 46, 9)) {
        Art-Fill (E $p[0] $p[1] $p[2] ($p[2] * (0.6 + $r.NextDouble() * 0.3)) ($r.Next(0, 180))) -Stroke 5.5 -Color (Art-Tone '#dcb062' (0.92 + $r.NextDouble() * 0.16)) -Outline 1.5 -Shade 0.5 -Round 2.5 -Dome 0 -Mottle 0.12 -MottleScale 3 }
    T-Cup 98 60 12 '#dcd7c8' '#a8352a'
    G-Wedge 92 32 11 -45
    Bits 58 62 30 26 6 0.9 1.5 $green -Seed 3
}

$Dishes.Fritters_Guppy = {
    # a little round wicker basket lined with paper, a heap of tiny whole fried fish
    Art-Fill @((E 64 62 55 49), (E 64 69 51 46)) -Color '#7a5a30' -Outline -1 -Shade 0.4 -Round 5 -Dome 0.2 -As bk
    Art-Fill (E 64 62 55 49) -Color '#b89050' -Outline 1.2 -Shade 0.4 -Round 4 -Dome 0 -As rim
    $wv = @(); for ($a = 0; $a -lt 360; $a += 15) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); $wv += P-Line @((64 + $c * 46), (62 + $s * 40), (64 + $c * 56), (62 + $s * 50)) }
    Art-Fill $wv -Stroke 1.6 -Color '#6a4a24' -Shade 0 -Opacity 0.7 -Clip rim
    Hollow { Art-Fill (E 64 62 46 40) -Color '#e0d8c4' -Outline 1.4 -Shade 0.3 -Round 6 -Dome 0 -As well }
    $r = New-Object System.Random 6; $k = 0
    foreach ($p in @(40, 52), @(60, 44), @(82, 50), @(34, 70), @(52, 66), @(74, 68), @(90, 70), @(46, 84), @(68, 86), @(60, 58), @(80, 82)) { $k++
        $rot = $r.Next(0, 360)
        Fd (P-Fish $p[0] $p[1] 26 10 $rot 0.22 1.0 1 0.45) (Art-Tone '#d6a03c' (0.9 + $r.NextDouble() * 0.2)) 1.6 3 0.55 0.3 @{ Mottle = 0.12; MottleScale = 3 }
        $e = Xf @(-8, -1) $p[0] $p[1] $rot; Fp (E $e[0] $e[1] 1.3) '#1a1410' }
    Bits 64 64 34 28 8 0.8 1.3 '#f2ead0' -Seed 2
}

$Dishes.GrilledWings_Ray = {
    # dark slate oval; one whole wing, a long triangle: the thick straight cut on the left with the white ends of the
    # cartilage in it, the ribs fanning out from it to a thin browned edge and a point, the bars of the grill across them
    T-Plate -C $slate -Rx 57 -Ry 48 -Rim 7
    $wing = P-Curve @(24, 34, 30, 30, 58, 31, 88, 40, 112, 56, 113, 60, 90, 64, 64, 76, 40, 94, 33, 93) 0.18
    Fd $wing '#efdcae' 2.2 6 0.5 0.3 @{ As = 'wing'; Mottle = 0.06 }
    Art-Fill $wing -Stroke 11 -Color '#b0702e' -Shade 0 -Opacity 0.6 -Clip wing -Feather 2.5
    GrillMarks -Clip wing -X 74 -Y 60 -R 46 -N 4 -Ang 58 -W 3.6 -C '#3a2412' -Op 0.7
    $ends = @(54, 31), @(72, 35), @(88, 40), @(101, 48), @(112, 58), @(98, 62), @(84, 67), @(70, 73), @(55, 83)
    $ry = @(); for ($i = 0; $i -lt 9; $i++) { $t = $i / 8.0; $ry += P-Line @((35 + $t * 6), (36 + $t * 54), $ends[$i][0], $ends[$i][1]) }
    Art-Fill $ry -Stroke 1.7 -Color '#7c5026' -Shade 0 -Opacity 0.95 -Clip wing
    # the cut face
    Fd (P-Poly @(22, 33, 34, 29, 43, 94, 32, 96)) '#e4a696' 1.6 2 0.35 0.1 @{ Clip = 'wing'; As = 'cut' }
    Art-Fill @((E 30.5 42 2.6 3.4 -8), (E 32 53 2.6 3.4 -8), (E 33.5 64 2.6 3.4 -8), (E 35 75 2.6 3.4 -8), (E 36.5 86 2.6 3.4 -8)) -Color '#f8f2e4' -Outline 0.9 -Shade 0 -Clip cut
    Shine 66 38 12 1.8 12 0.4 -Clip wing
    Bits 100 30 7 5 5 1.9 2.4 '#6f8a3e' 0.9 -Seed 4
    G-Wedge 92 90 11 20
}

$Dishes.Grilled_Barracuda = {
    # a long leaf-lined board on the diagonal: the pointed toothy head, three thick charred cross-cut pieces, the tail, lime halves
    T-Board -W 122 -H 44 -C '#7a5a3a' -Rad 6 -Rot -30 -Y 64
    Art-Fill (P-Almond 64 64 58 17 1 -30) -Color '#4f7a3c' -Outline 1.4 -Shade 0.3 -Round 3 -Dome 0 -Clip board
    St (Xf @(-54, 0, 54, 0) 64 64 -30) 1.2 '#345a2a' 0 0.8 @{ Clip = 'board' }
    $sk = '#7d8a8e'
    # tail
    Fd (P-Curve (Xf @(34, -4, 44, -5, 56, -13, 52, 0, 56, 13, 44, 5, 34, 4) 64 64 -30) 0.35) $sk 1.9 3 0.5 0.2
    # head
    Fd (P-Curve (Xf @(-30, -9, -44, -7, -58, 0, -44, 7, -30, 9) 64 64 -30) 0.35) $sk 1.9 4 0.55 0.3 @{ As = 'head' }
    St (Xf @(-57, 1, -42, 2.5) 64 64 -30) 1.3 '#1c1a1c' 0 1
    $t1 = Xf @(-55, 1.5, -44, 2.5) 64 64 -30; Art-TeethRow -X1 $t1[0] -Y1 $t1[1] -X2 $t1[2] -Y2 $t1[3] -Count 4 -Height 3 -Needle -Side 1 -Outline 0.5
    $e = Xf @(-40, -3) 64 64 -30; Fish-Eye $e[0] $e[1] 2.6 '#d9c890'
    # chunks
    $k = 0
    foreach ($t in -17, 3, 23) { $k++; $c = Xf @($t, 0) 64 64 -30
        Fd (P-RoundRect $c[0] $c[1] 19 24 6 -30) $sk 2 5 0.6 0.35 @{ As = "ch$k" }
        GrillMarks "ch$k" $c[0] $c[1] 14 3 15 2.4 '#241a16' 0.8
        $f = Xf @(($t - 6), 0) 64 64 -30
        Fd (E $f[0] $f[1] 5.5 10 -30) '#ecdfc8' 1.2 3 0.3 0.1
        Fp (E $f[0] $f[1] 1.6) '#8a6a5a' }
    foreach ($p in @(96, 92), @(30, 30)) { G-Slice $p[0] $p[1] 10 $lime }
}

$Dishes.Hotpot = {
    # steel pot with two handles, split by an S divider into red and pale stock, vegetables and meat afloat
    T-Bowl -C '#a3a8aa' -In '#6f7476' -Lugs -LugC '#2e2e30' -Y 60 -Rx 50 -Ry 45 -Depth 10 -RimW 5
    T-Soup '#dccb9c' -C2 '#bfa76c' -Gloss 0
    $div = @(64, 18, 78, 34, 70, 52, 58, 68, 50, 86, 64, 104)
    Art-Fill (P-Curve @(64, 14, 78, 34, 70, 52, 58, 68, 50, 86, 64, 108, 10, 108, 4, 60, 10, 14) 0.4) -Color '#a8392a' -Shade 0.1 -Dome 0 -Grad 0.4 -Grad2 '#7a2218' -GradAngle 60 -Clip soup -As red
    St $div 2.6 '#c9cdce' 1.2 1 @{ Clip = 'inside' }
    # red side: chillies, meat rolls
    G-Chilli 34 54 12 30; G-Chilli 44 78 11 -40
    foreach ($p in @(46, 44), @(30, 70)) { Fd (E $p[0] $p[1] 8 6 20) '#c98a80' 1.4 3 0.5 0.3; Art-Fill (P-Arc $p[0] $p[1] 4 3 0 300 20) -Stroke 1.2 -Color '#8a4a44' -Shade 0 }
    Bits 38 62 18 26 8 1 1.6 '#e0b060' -Seed 3 -Clip red
    # pale side: mushroom, greens, tofu
    Fd (E 86 46 8.5 7.5) '#8a6240' 1.5 4 0.6 0.4; Art-Fill @((P-Line @(81, 46, 91, 46)), (P-Line @(86, 41, 86, 51))) -Stroke 1.6 -Color '#e6d8b8' -Shade 0
    G-Leaf 86 68 12 7 60 '#6f9a4a'; G-Leaf 72 82 10 6 10 '#86aa52'
    Fd (P-RoundRect 98 62 10 10 2 15) '#efe9d8' 1.3 2 0.3 0.1
    Fd (P-RoundRect 74 62 9 9 2 -20) '#efe9d8' 1.3 2 0.3 0.1
    Fd (E 92 82 5 4.5) $carrot 1.3 2 0.4 0.2
}

$Dishes.InBrownButter_Flounder = {
    # white oval platter, a whole golden flatfish (fringe of fin, both eyes on one side), brown butter, lemon, capers
    T-Plate -C $porc -Rx 58 -Ry 46 -Rim 7
    Fp (P-Blob 64 64 46 33 0 0.1 7 3) '#a87428' 0.55 @{ Clip = 'well'; Feather = 2 }
    $cx = 60; $cy = 62; $rot = -8
    Fd (P-Curve (Xf @(28, -5, 46, -15, 43, 0, 46, 15, 28, 5) $cx $cy $rot) 0.3) '#b07a34' 2 3 0.5 0.2 @{ As = 'tail' }
    $tl = @(); foreach ($d in -8, -3, 3, 8) { $tl += P-Line (Xf @(30, ($d * 0.4), 44, $d) $cx $cy $rot) }; Art-Fill $tl -Stroke 1 -Color '#7a4c1c' -Shade 0 -Opacity 0.8 -Clip tail
    Fd (P-Curve (Xf @(-40, 0, -26, -22, 0, -29, 24, -18, 32, 0, 24, 18, 0, 29, -26, 22) $cx $cy $rot) 0.5) '#a8702c' 2 3 0.4 0.1 @{ As = 'fr' }
    $fr = @(); for ($a = 20; $a -lt 345; $a += 13) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); $fr += P-Line (Xf @(($c * 22 - 4), ($s * 19), ($c * 36 - 4), ($s * 30)) $cx $cy $rot) }
    Art-Fill $fr -Stroke 1 -Color '#6a401a' -Shade 0 -Opacity 0.75 -Clip fr
    Fd (P-Curve (Xf @(-38, 0, -24, -15, 0, -20, 22, -12, 30, 0, 22, 12, 0, 20, -24, 15) $cx $cy $rot) 0.5) '#cf9644' 1.3 8 0.6 0.4 @{ As = 'body'; Mottle = 0.14; MottleScale = 5 }
    Bits $cx $cy 24 13 9 1.6 2.6 '#a06a26' -Seed 5 -Clip body -Op 0.8
    St (Xf @(-20, 1, 28, 0) $cx $cy $rot) 1.1 '#8a5a22' 0 0.7 @{ Clip = 'body' }
    $e = Xf @(-27, -6, -29, 3, -22, 0, -18, -8) $cx $cy $rot; Fish-Eye $e[0] $e[1] 2.6; Fish-Eye $e[2] $e[3] 2.6
    Art-Fill (P-Arc $e[4] $e[5] 6 11 100 160 $rot) -Stroke 1.1 -Color '#7a4c1c' -Shade 0 -Clip body
    G-Slice 96 86 9 $lemon; G-Slice 84 92 9 $lemon
    Bits 34 88 10 5 5 1.8 2.2 '#5f7a3a' 0.8 -Seed 2
    Bits 100 40 8 6 5 1.2 2 $green -Seed 7
}

$Dishes.JellyBroth_Blobfish = {
    # grey stoneware bowl, pale pink milky broth, the sad droop-nosed face half melted into it
    T-Bowl -C '#8a8f8c' -In '#5a5f5e' -Depth 12
    T-Soup '#dcc0ae' -C2 '#c09a8c' -Gloss 0.3
    Fp (P-Blob 64 64 36 28 0 0.12 6 3) '#e0aaa2' 0.8 @{ Clip = 'soup'; Feather = 5 }
    Fd (P-Blob 64 60 28 22 0 0.08 6 4) '#dca49c' 1.6 9 0.55 0.4 @{ Clip = 'soup'; As = 'face'; OutlineOpacity = 0.7; Spec = 0.3 }
    Fp (E 64 84 34 12) '#dcc0ae' 0.75 @{ Clip = 'soup'; Feather = 4 }
    Fd (P-Curve @(54, 58, 64, 54, 74, 58, 76, 70, 64, 78, 52, 70)) '#e6b6ac' 1.5 6 0.6 0.5 @{ Spec = 0.35 }
    Fp @((E 47 54 3.2 2.6), (E 81 54 3.2 2.6)) '#1a1416'
    Fp @((E 46 53 1 0.8), (E 80 53 1 0.8)) '#e8e0d8'
    Art-Fill (P-Arc 64 86 16 7 200 140) -Stroke 2 -Color '#7a4a4a' -Shade 0 -Clip soup
    G-Rings 34 60 5 10 3 $scal 2 soup 2.6; G-Rings 94 68 5 10 3 $scal 5 soup 2.6
    Bits 64 62 42 34 5 1.5 2.5 '#f2e6dc' -Seed 4 -Clip soup -Op 0.6
}

$Dishes.Kabayaki_Eel = {
    # black lacquer box with a red inside, rice, two flat split fillets lacquered dark brown, four skewers run through both
    Art-Fill @((P-RoundRect 64 60 110 92 5), (P-RoundRect 64 66 110 92 5)) -Color '#1c1819' -Outline -1 -Shade 0.3 -Dome 0 -Round 3
    Art-Fill (P-RoundRect 64 60 110 92 5) -Color $lacq -Outline 1.2 -Shade 0.4 -Round 3 -Dome 0
    Art-Fill (P-RoundRect 64 60 100 82 3) -Color $lred -Outline 1.2 -Shade 0.2 -Dome 0 -Round 2
    Art-Fill (P-RoundRect 64 61 94 76 3) -Color $rice -Outline 1.2 -Shade 0.3 -Round 4 -Dome 0 -Mottle 0.05 -MottleScale 3 -As rice
    Bits 64 61 44 34 30 1.1 1.6 '#c9c2ae' -Seed 2 -Clip rice -Long 1.6 -Op 0.7
    foreach ($x in 36, 54, 72, 88) { G-Skewer $x 27 ($x - 2) 101 2.2 }
    foreach ($y in 47, 77) {
        Art-Fill (P-Curve @(24, ($y - 12), 60, ($y - 13), 90, ($y - 10), 105, ($y - 3), 105, ($y + 3), 90, ($y + 10), 60, ($y + 13), 24, ($y + 12), 21, $y) 0.3) -Color '#93501f' -Outline 1.9 -Shade 0.35 -Round 3 -Dome 0 -As "e$y" -Grad 0.3 -Grad2 '#4a220e' -GradAngle 90 -Mottle 0.12 -MottleScale 5
        St @(22, $y, 104, $y) 2 '#3a1808' 0 0.85 @{ Clip = "e$y" }
        $ln = @(); foreach ($x in 30, 41, 52, 63, 74, 85, 96) { $ln += P-Line @(($x + 4), ($y - 12), $x, $y, ($x + 4), ($y + 12)) }
        Art-Fill $ln -Stroke 1.3 -Color '#4a220e' -Shade 0 -Opacity 0.7 -Clip "e$y"
        Bits 62 $y 36 9 8 1.5 3 '#2a1408' -Seed $y -Clip "e$y" -Op 0.6
        Shine 50 ($y - 7) 24 1.6 0 0.5 "e$y"; Shine 60 ($y + 5) 18 1.3 0 0.3 "e$y"
    }
    Art-Fill @((E 102 96 5 4), (E 108 90 5 4)) -Color '#e0c040' -Outline 1.4 -Shade 0.4 -Round 2
}

$Dishes.Kabayaki_Serpent = {
    # long speckled plate, one banded serpent threaded in waves on three skewers, head and tail still on
    T-Board -W 120 -H 52 -C '#b5ae96' -Rad 10 -Rot 0 -Y 64 -Depth 4 -Mottle 0.1
    Art-Fill (P-RoundRect 64 64 108 40 7) -Stroke 1.2 -Color '#7f7a68' -Shade 0 -Opacity 0.7
    foreach ($x in 38, 64, 90) { G-Skewer $x 22 $x 108 2.4 }
    $pts = @(14, 52, 24, 44, 38, 50, 50, 76, 64, 80, 76, 54, 90, 48, 102, 70, 112, 82, 120, 76)
    Art-Tentacle -Points $pts -Width 12, 14, 14, 13, 12, 10, 6, 2 -Color '#9a5a26' -Outline 2.2 -Spec 0.45 -As sn -Style @{ Round = 5 }
    $rail = $Art.Rail; $bd = @()
    foreach ($t in 0.14, 0.24, 0.34, 0.44, 0.54, 0.64, 0.74, 0.84, 0.92) { $a = $rail.Off($t, 9, 0); $b = $rail.Off($t, -9, 0); $bd += P-Line @($a[0], $a[1], $b[0], $b[1]) }
    Art-Fill $bd -Stroke 4.2 -Color '#2e1c14' -Shade 0 -Opacity 0.85 -Clip sn
    Art-Gloss -In sn -Amount 0.35
    $e = $rail.Off(0.04, 3, 0); Fish-Eye $e[0] $e[1] 2.2 '#d9c040'
    foreach ($x in 38, 64, 90) { $y = if ($x -eq 64) { 80 } else { 49 }; St @($x, ($y - 4), $x, ($y + 4)) 2.4 '#d8c08a' 1 }
    Bits 30 82 8 5 5 1 1.6 $green -Seed 3
    Fd (P-Blob 22 80 7 5 0 0.2 5 4) '#e9e4d6' 1.3 3 0.5 0.4
}

$Dishes.MisoSoup_Fangtooth = {
    # black lacquer bowl red inside, cloudy miso, tofu, wakame, and the black head with its long fangs looking out
    T-Bowl -C $lacq -In $lred -Depth 13 -Rx 52 -Ry 45 -Band '#a8862e'
    T-Soup '#c99c5a' -C2 '#a87838' -Gloss 0
    Fp (P-Blob 76 66 24 16 20 0.2 5 3) '#e0c08a' 0.6 @{ Clip = 'soup'; Feather = 5 }
    foreach ($p in @(88, 52, 10), @(96, 72, -20), @(78, 86, 30)) { Fd (P-RoundRect $p[0] $p[1] 11 11 2 $p[2]) '#efe9d8' 1.3 2 0.3 0.1 @{ Clip = 'soup' } }
    St @(70, 40, 80, 46, 76, 56) 5 '#2f5a34' 1.2 1 @{ Clip = 'soup' }
    St @(92, 88, 84, 94, 70, 92) 4 '#2f5a34' 1.2 1 @{ Clip = 'soup' }
    # head (facing left, jaws open)
    Fd (P-Curve @(18, 52, 30, 40, 50, 38, 62, 48, 66, 62, 60, 70, 44, 62, 30, 62) 0.4) '#3a2c2c' 2 6 0.6 0.4 @{ As = 'up' }
    Fd (P-Curve @(20, 82, 30, 74, 46, 74, 62, 68, 60, 82, 46, 90, 30, 90) 0.4) '#33262a' 2 5 0.6 0.4
    Fp (P-Curve @(26, 64, 44, 64, 58, 70, 44, 74, 28, 74)) '#5a1a1c' 0.95
    Art-TeethRow -X1 20 -Y1 58 -X2 46 -Y2 62 -Count 5 -Height 13 -Needle -Side 1 -Curve 0.2 -Outline 0.9
    Art-TeethRow -X1 22 -Y1 80 -X2 46 -Y2 76 -Count 4 -Height 11 -Needle -Side -1 -Curve -0.2 -Outline 0.9
    Fish-Eye 46 48 4.5 '#d9d4c0'
    Fp (E 62 84 30 10) '#c99c5a' 0.5 @{ Clip = 'soup'; Feather = 3 }
    G-Rings 84 66 12 10 4 $scal 3 soup 2.4
}

$Dishes.Nabe_Anglerfish = {
    # earthen donabe with lugs, orange miso stock; only the big things: a cabbage leaf, two rounds of the liver, two blocks
    # of white flesh with the dark skin on, and the lure hanging out over the rim
    T-Bowl -C '#9a7650' -In '#5a4430' -Lugs -Y 62 -Rx 50 -Ry 45 -Depth 11 -RimW 7
    T-Soup '#c27c36' -C2 '#8f5324'
    Fd (P-Blob 40 58 17 15 -30 0.2 7 3) '#a9c878' 1.9 4 0.45 0.2 @{ As = 'napa' }
    Fp (P-Blob 41 60 9 5.5 -40 0.1 5 4) '#eaeed4' 1 @{ Clip = 'napa' }
    foreach ($p in @(62, 44), @(80, 52)) { Fd (E $p[0] $p[1] 10.5 9) '#e58a36' 1.9 4 0.5 0.35 @{ Spec = 0.35 }; Fp (E $p[0] $p[1] 5 4) '#f2b070' 0.6 @{ Feather = 1.5 } }
    $n = 0
    foreach ($p in @(58, 80, -12), @(84, 74, 38)) { $n++
        Fd (P-RoundRect $p[0] $p[1] 22 16 5 $p[2]) '#f3ecde' 1.9 4 0.45 0.3 @{ As = "fl$n" }
        $q = Xf @(0, 6) $p[0] $p[1] $p[2]; Fp (P-RoundRect $q[0] $q[1] 22 5 1 $p[2]) '#3a3438' 0.95 @{ Clip = "fl$n" } }
    # the lure
    St @(72, 62, 86, 40, 102, 24, 114, 24) 3 '#3a3438' 1.3
    Art-Fill (E 115 26 7.5) -Color '#e2f0b4' -Outline 1.8 -Shade 0.5 -Round 4 -Dome 0.5
    Art-Glow -X 115 -Y 26 -R 6 -Color '#f6ffd0' -Intensity 0.55 -Atop
}

$Dishes.OnIce_Frostfish = {
    # pewter bowl heaped with shaved ice, shards standing out of it, pale paper-thin slices with a silver-blue edge on a dark leaf
    T-Bowl -C '#8f999e' -In '#5f696e' -Depth 11 -RimW 5
    Art-Fill @((P-Poly @(22, 44, 30, 16, 42, 40)), (P-Poly @(84, 34, 98, 12, 106, 44)), (P-Poly @(56, 30, 64, 8, 72, 30))) -Color '#cfe0ea' -Outline 1.8 -Shade 0.5 -Round 2 -Dome 0
    Art-Fill (P-Blob 64 58 47 39 0 0.07 11 3) -Color '#e3edf2' -Shadow '#8fb0c6' -Outline 1.6 -Shade 0.6 -Round 12 -Dome 0.5 -Mottle 0.1 -MottleScale 4 -As ice
    Bits 64 58 40 32 16 1.5 3 '#a9c4d6' -Seed 4 -Clip ice -Op 0.6
    Bits 64 58 40 32 12 1 2 '#ffffff' -Seed 6 -Clip ice -Op 0.8
    G-Leaf 63 62 37 21 -12 '#3f7440' 1.6
    $i = 0
    foreach ($t in -25, -12, 1, 14, 27) { $c = Xf @($t, 0) 63 62 -12
        Fd (P-RoundRect $c[0] $c[1] 15 30 6 14) '#e4ecf2' 1.7 3 0.35 0.15 @{ As = "s$i"; Shadow = '#a9bfd2' }
        $q = Xf @(-5.2, 0) $c[0] $c[1] 14; Fp (P-RoundRect $q[0] $q[1] 4.6 30 1 14) '#55809f' 1 @{ Clip = "s$i" }
        $q2 = Xf @(2, 0) $c[0] $c[1] 14; St (Xf @(0, -10, 1.5, 0, 0, 10) $q2[0] $q2[1] 14) 1 '#b9c9d9' 0 0.9 @{ Clip = "s$i" }; $i++ }
    Shine 44 38 8 2 -20 0.6 ice
}

$Dishes.OnRice_Urchin = {
    # served in its own spiny shell: black-violet spines all round, warm rice, five orange tongues of roe
    $sp = @(); for ($a = 0; $a -lt 360; $a += 15) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); $len = 18 + (($a / 15) % 2) * 5
        $sp += P-Fang (64 + $c * 38) (64 + $s * 36) $a $len 7 }
    $sp += E 64 64 42 40
    Art-Fill $sp -Color '#3c2c44' -Outline -1 -Shade 0.6 -Round 5 -Dome 0.2 -As shell
    $sp2 = @(); for ($a = 7; $a -lt 360; $a += 24) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); $sp2 += P-Fang (64 + $c * 30) (66 + $s * 28) $a 14 6 }
    Art-Fill $sp2 -Color '#54405e' -Outline 1.4 -Shade 0.6 -Round 3 -Dome 0.2
    Hollow { Art-Fill (P-Blob 64 63 30 27 0 0.06 9 3) -Color '#2a1e30' -Outline 1.4 -Shade 0.4 -Round 4 -Dome 0 -As inside }
    Art-Fill (P-Blob 64 64 26 23 0 0.04 12 4) -Color $rice -Outline 1.1 -Shade 0.45 -Round 7 -Dome 0.3 -As ricem
    Bits 64 64 22 19 14 1.1 1.6 '#c9c2ae' -Seed 2 -Clip ricem -Long 1.6 -Op 0.7
    foreach ($a in -70, -35, 0, 35, 70) { $c = Xf @(0, -4) 64 68 $a
        Fd (P-Almond $c[0] $c[1] 5 12 1 $a) '#e39a2a' 1.4 3 0.6 0.4 @{ Spec = 0.3; Mottle = 0.12; MottleScale = 2 }
        $l = Xf @(0, -11, 0, 11) $c[0] $c[1] $a; St @($l[0], $l[1], $l[2], $l[3]) 0.9 '#b06a18' 0 0.7 }
}

$Dishes.Pickled_Slug = {
    # a small celadon dish, red chilli brine, thick olive slices with a pale core and yellow warts, one whole slug with its horns
    T-Board -W 112 -H 78 -C $celadon -Rad 16 -Y 62 -Mottle 0.05
    Hollow { Art-Fill (P-RoundRect 64 63 96 62 11) -Color '#8fa68c' -Outline 1.2 -Shade 0.3 -Round 4 -Dome 0 -As well }
    Fp (P-RoundRect 64 64 90 56 9) '#b55a3a' 0.7 @{ Clip = 'well'; Feather = 2 }
    $k = 0
    foreach ($p in @(34, 76, 10), @(52, 80, -10), @(70, 78, 15), @(88, 80, -5), @(102, 70, 20)) { $k++
        Fd (E $p[0] $p[1] 9.5 8 $p[2]) '#5a5236' 1.6 3 0.5 0.3 @{ As = "sl$k" }
        Fp (E $p[0] $p[1] 5.5 4.2 $p[2]) '#c9b98a' 0.95
        Fp (E $p[0] $p[1] 2 1.5 $p[2]) '#8a7a52' }
    # whole slug
    $pts = @(22, 50, 40, 40, 62, 38, 84, 42, 100, 50)
    Art-Tentacle -Points $pts -Width 9, 16, 18, 15, 8 -Color '#5a5236' -Outline 2 -Spec 0.4 -As slug -Style @{ Round = 6 }
    Bits 62 44 34 6 10 1.6 2.6 '#d9b83a' 0.7 -Seed 3 -Clip slug
    Art-Fill @((P-Line @(24, 48, 16, 40)), (P-Line @(26, 46, 22, 36))) -Stroke 2.4 -Color '#5a5236' -Shade 0 -Outline 1.2
    Fp @((E 15 39 2), (E 22 35 2)) '#d9b83a'
    G-Chilli 92 60 12 -20; G-Chilli 30 62 10 150
}

$Dishes.Pickled_Starfish = {
    # a clamp-lid glass jar seen from the side: pink brine, orange star arms pressed against the glass, chillies
    Fd (P-RoundRect 64 22 50 16 4) '#b9a078' 1.7 4 0.5 0.2 @{ Mottle = 0.08 }
    St @(40, 30, 88, 30) 2 '#6f5a3c' 0 0.9
    Art-Fill (P-RoundRect 64 72 78 86 14) -Color '#a9c9c2' -Outline -1 -Shade 0.4 -Round 8 -Dome 0.2 -As jar
    Art-Fill (P-RoundRect 64 76 70 74 11) -Color '#d9a488' -Shade 0.25 -Round 8 -Dome 0.2 -Grad 0.3 -Grad2 '#b9785e' -GradAngle 90 -Outline 1 -OutlineOpacity 0.5 -As brine
    $star = @(); for ($i = 0; $i -lt 5; $i++) { $a = -90 + $i * 72 + 8; $star += P-Fang 62 76 $a 31 17 }
    $star += E 62 76 11
    Art-Fill $star -Color '#cf6a44' -Outline 1.8 -Shade 0.6 -Round 5 -Dome 0.3 -Clip brine -As star
    Bits 62 76 22 22 16 1.1 1.8 '#efb08a' -Seed 3 -Clip star
    Art-Clip brine { G-Chilli 90 96 13 -60; G-Chilli 38 100 12 40 }
    Bits 64 78 30 32 5 1.4 2 '#3a2a1e' -Seed 9 -Clip brine
    Fp (P-RoundRect 38 72 6 60 3) '#ffffff' 0.35 @{ Clip = 'jar'; Feather = 1.5 }
    Fp (P-RoundRect 92 74 3 50 1.5) '#ffffff' 0.2 @{ Clip = 'jar'; Feather = 1 }
    St @(27, 36, 101, 36) 3 '#7fa39c' 1.2 1
}

$Dishes.PotRoast_Manatee = {
    # blue enamel dutch oven with lugs, one great grey-brown slab carved at the end, carrots, potatoes, gravy, rosemary
    T-Bowl -C '#3f5868' -In '#22303a' -Lugs -Y 60 -Rx 51 -Ry 44 -Depth 12 -RimW 6
    T-Soup '#7a4c28' -C2 '#4a2a14' -Gloss 0.2
    Fd (P-Curve @(26, 58, 34, 42, 56, 36, 76, 40, 82, 56, 78, 72, 58, 78, 34, 73) 0.5) '#9c6c50' 2.1 9 0.65 0.45 @{ As = 'roast'; Mottle = 0.12; MottleScale = 6 }
    Fp (P-Blob 54 50 22 9 -5 0.2 5 2) '#5f3826' 0.6 @{ Clip = 'roast'; Feather = 3 }
    Art-Fill @((P-Line @(40, 42, 42, 74)), (P-Line @(56, 38, 58, 78))) -Stroke 1.4 -Color '#d9cfb8' -Shade 0 -Opacity 0.8 -Clip roast
    foreach ($x in 80, 91) { Fd (E $x 58 6.5 17 8) '#7c5038' 1.7 3 0.4 0.2; Fp (E $x 58 4 13.5 8) '#cfa694' 1 }
    Art-Fill @((E 40 88 8 5 20), (E 26 44 7 4.5 -50), (E 98 82 7 5 -30)) -Color $carrot -Outline 1.5 -Shade 0.5 -Round 3 -Clip soup
    Art-Fill @((E 60 91 8 6), (E 78 88 7 6), (E 100 42 6 5)) -Color '#e0c67c' -Outline 1.5 -Shade 0.5 -Round 3 -Clip soup
    St @(40, 50, 52, 46, 64, 50) 1.6 '#4a6a34' 0.9
    Bits 52 48 12 3 6 0.8 2 '#5a7a3c' -Seed 4 -Long 2
    Shine 44 46 9 2 -15 0.35 roast
}

$Dishes.Roast_Penguin = {
    # pewter platter; a small whole roast bird lying breast up, neck to the left: plump crackled body, both drumsticks
    # cocked up to the right with paper frills on the bones, a stubby dark flipper tucked along its side; potatoes, greens
    T-Plate -C '#9aa0a0' -Rx 57 -Ry 49 -Rim 8
    G-Leaf 24 76 14 8 50 '#6f9a4a'; G-Leaf 44 92 15 8 12 '#6f9a4a'; G-Leaf 74 96 13 7 -8 '#6f9a4a'
    Art-Fill @((E 100 84 8 7), (E 88 94 7 6), (E 30 34 7 6), (E 44 26 6.5 5.5)) -Color '#dcc278' -Outline 1.6 -Shade 0.5 -Round 3
    $sk = '#9c5a28'
    # the far leg
    St @(84, 44, 100, 27) 5 $bone 1.6
    Fd (P-Blob 102 25 6.5 5.5 0 0.25 6 3) '#eee8d8' 1.4 2 0.3 0.2
    Fd (E 79 48 15 10.5 -42) (Art-Tone $sk 0.82) 2 6 0.65 0.4
    # the body
    Fd (E 22 60 6 7.5) (Art-Tone $sk 0.6) 2 3 0.5 0.2
    Fd (P-Curve @(22, 60, 30, 43, 52, 35, 76, 39, 92, 53, 91, 69, 76, 82, 52, 86, 30, 78) 0.5) $sk 2.2 14 0.7 0.5 @{ As = 'bird'; Spec = 0.35; SpecPower = 14; Mottle = 0.08; MottleScale = 7 }
    Fp (E 50 52 20 10 -12) '#dba25a' 0.55 @{ Clip = 'bird'; Feather = 5 }
    Fp (E 60 80 26 7 -4) '#4a2410' 0.4 @{ Clip = 'bird'; Feather = 4 }
    Art-Fill @((P-Line @(36, 52, 42, 49)), (P-Line @(46, 44, 53, 43)), (P-Line @(60, 46, 67, 47)), (P-Line @(34, 64, 39, 68))) -Stroke 1.4 -Color '#4a2410' -Shade 0 -Opacity 0.6 -Clip bird
    # the near leg, over the body
    St @(92, 66, 112, 50) 5.5 $bone 1.6
    Fd (P-Blob 114 48 7 6 0 0.25 6 5) '#eee8d8' 1.4 2 0.3 0.2
    Fd (P-Curve @(62, 68, 78, 57, 95, 60, 99, 70, 88, 80, 70, 81) 0.5) $sk 2 8 0.7 0.45 @{ Spec = 0.4; SpecPower = 14; As = 'leg' }
    Fp (E 82 64 9 4 -15) '#dba25a' 0.5 @{ Clip = 'leg'; Feather = 3 }
    # the flipper
    Fd (P-Curve @(30, 62, 44, 58, 58, 64, 60, 70, 46, 72, 34, 69) 0.4) '#56301a' 1.9 4 0.6 0.3
    Shine 46 44 8 2 -18 0.5 -Clip bird
}

$Dishes.Salad_Jellyfish = {
    # dark round plate; a fan of cucumber half-moons at the back, against it a glassy amber heap of wide flat ribbons with
    # a few loose ends trailing out of it, sesame, rings of chilli
    T-Plate -C $slate -Rim 9
    for ($i = 0; $i -lt 6; $i++) { $cx = 26 + $i * 9.5; $cy = 54 - $i * 5.2 + $i * $i * 0.5
        Fd (E $cx $cy 10 8 -30) '#3f7a3a' 1.5 2 0.3 0.1 @{ As = 'cu' }; Fp (E $cx $cy 7.6 5.8 -30) '#d5e8b0' 1 @{ Clip = 'cu' }; Fp (E $cx $cy 3.2 2.2 -30) '#b9d48a' 0.9 @{ Clip = 'cu' } }
    $col = '#e9c77c'
    # loose ends first, so that the heap sits on them
    foreach ($p in @(46, 76, 36, 84, 30, 82), @(92, 58, 102, 52, 104, 46), @(84, 80, 96, 86, 102, 82)) {
        St $p 7.4 (Art-Tone $col 0.92) 1.5 0.95 @{ Shade = 0 }; St $p 1.3 '#fff6d8' 0 0.6 }
    Art-Fill (P-Blob 68 66 31 22 -8 0.2 11 4) -Color $col -Shadow '#9a6c2a' -Outline 1.9 -Shade 0.55 -Round 10 -Dome 0.35 -Spec 0.35 -SpecPower 12 -As heap
    $r = New-Object System.Random 11
    for ($i = 0; $i -lt 8; $i++) {
        $a = $r.NextDouble() * 6.2832; $d = [Math]::Sqrt($r.NextDouble()) * 0.5; $cx = 68 + [Math]::Cos($a) * $d * 22; $cy = 66 + [Math]::Sin($a) * $d * 14
        $rot = $i * 43 + $r.Next(0, 20); $w1 = 4 + $r.Next(0, 5); $w2 = 4 + $r.Next(0, 5)
        $pts = Xf @(-30, 3, -16, (- $w1), 0, 2, 15, $w2, 29, -3) $cx $cy $rot 1 0.8
        St $pts 6.6 (Art-Tone $col (0.9 + $r.NextDouble() * 0.28)) 1 0.85 @{ OutlineOpacity = 0.55; OutlineColor = '#5a3a12'; Clip = 'heap' }
        St $pts 1.3 '#fff8e0' 0 0.65 @{ Clip = 'heap' } }
    G-Rings 68 64 22 14 4 $chil 4 heap 3
    Bits 68 66 26 17 14 1.3 1.7 '#fbf4dc' 0.7 -Seed 3 -Long 1.6 -Clip heap
    Bits 68 66 26 17 6 1.2 1.5 '#1a1612' -Seed 5 -Long 1.6 -Clip heap
}

$Dishes.Salad_Siphonophore = {
    # white square plate, one long violet-blue chain coiled in a spiral with its little bells, carrot shreds, dressing
    T-Board -W 100 -H 100 -C $porc -Rad 12 -Y 62 -Mottle 0.02 -Depth 4
    Hollow { Art-Fill (P-RoundRect 64 63 82 82 8) -Color '#cfcaba' -Shade 0.3 -Round 4 -Dome 0 -As well }
    Fp (P-Blob 64 64 34 30 0 0.15 6 3) '#b9a468' 0.45 @{ Clip = 'well'; Feather = 3 }
    $pts = @(); for ($i = 0; $i -le 22; $i++) { $a = $i * 0.52; $rr = 34 - $i * 1.35; $pts += (64 + [Math]::Cos($a) * $rr); $pts += (64 + [Math]::Sin($a) * $rr * 0.92) }
    Art-Tentacle -Points $pts -Width 7, 7, 6, 6, 5, 4 -Color '#7474b4' -Outline 1.8 -Spec 0.5 -Segments 26 -As ch -Style @{ Round = 3 }
    $rail = $Art.Rail; $bl = @()
    for ($t = 0.03; $t -lt 0.8; $t += 0.065) { $p = $rail.Off($t, 6, 0); $bl += E $p[0] $p[1] 3.6 3.2 }
    Art-Fill $bl -Color '#c9a4c9' -Outline 1.2 -Shade 0.6 -Round 2 -Dome 0.4 -Spec 0.4
    Sticks 64 64 30 28 7 12 1.8 $carrot 0.9 4 -Jit 180 -Each
    Bits 64 64 32 30 12 0.9 1.2 '#f2ead0' -Seed 3 -Long 1.5
    G-Leaf 96 34 8 4.5 -40 $green
}

$Dishes.SaltedOnToast_Sardine = {
    # blue-rimmed enamel plate, one thick slice of toast, three silver sardines across it, oil, salt flakes
    T-Plate -C '#cdd6d8' -Band '#2f3f5a' -Rim 9
    $toast = P-Curve @(30, 44, 34, 28, 50, 24, 64, 30, 78, 24, 94, 28, 98, 44, 94, 62, 96, 94, 64, 98, 32, 94, 34, 62) 0.45
    Fd $toast '#a86c2c' 2.2 3 0.4 0.1
    Fd (P-Curve @(34, 45, 37, 32, 50, 28, 64, 34, 78, 28, 91, 32, 94, 45, 90, 62, 92, 90, 64, 94, 36, 90, 38, 62) 0.45) '#dcb672' 0 3 0.35 0.1 @{ Mottle = 0.2; MottleScale = 5; As = 'crumb' }
    Fp (E 64 62 20 24) '#b8823a' 0.4 @{ Clip = 'crumb'; Feather = 8 }
    $k = 0
    foreach ($y in 42, 60, 78) { $k++
        Fd (P-Fish 64 $y 70 14 -8 0.14 1.1 1 0.4) '#c9d0d0' 1.8 4 0.5 0.3 @{ As = "sd$k"; Spec = 0.4 }
        Fp (P-Curve (Xf @(-35, -1, -20, -7, 10, -7, 26, -3, 10, -2, -20, -1) 64 $y -8)) '#4f6680' 0.95 @{ Clip = "sd$k" }
        $e = Xf @(-28, -1) 64 $y -8; Fish-Eye $e[0] $e[1] 2 '#e6e0c8'
        $g = Xf @(-22, -5, -21, 4) 64 $y -8; St @($g[0], $g[1], $g[2], $g[3]) 0.9 '#3a4654' 0 0.8 @{ Clip = "sd$k" }
    }
    Bits 64 62 26 28 9 1 1.8 '#f6f2e6' -Seed 4
    Bits 64 62 26 28 5 1 1.6 $green -Seed 8
}

$Dishes.Sashimi_Sunfish = {
    # a footed wooden board: a row of pale, almost white slices on a shiso leaf, daikon, ginger, wasabi, a soy dish
    Art-Fill @((P-RoundRect 22 108 14 10 2), (P-RoundRect 106 108 14 10 2)) -Color '#5a4028' -Outline -1 -Shade 0.3 -Dome 0
    T-Board -W 116 -H 78 -C '#b08a5a' -Rad 3 -Y 62 -Depth 6 -Grain 7
    G-Leaf 52 56 36 22 -12 '#4f8a3e' 1.6
    $i = 0
    foreach ($t in -30, -19, -8, 3, 14, 25) { $c = Xf @($t, 0) 54 56 -12
        Fd (P-RoundRect $c[0] $c[1] 15 32 6 14) '#efe2d8' 1.6 4 0.4 0.2 @{ As = "s$i"; Shadow = '#d0a8a0' }
        $ln = @(); foreach ($d in -9, 0, 9) { $ln += P-Line (Xf @(-7, ($d - 2), 7, ($d + 2)) $c[0] $c[1] 14) }
        Art-Fill $ln -Stroke 1 -Color '#d9b0a8' -Shade 0 -Opacity 0.8 -Clip "s$i"; $i++ }
    T-Cup 100 40 11 '#3a3c40' '#3a1c10'
    Fd (P-Blob 98 78 9 7 0 0.2 6 3) '#e3a39c' 1.4 3 0.5 0.4
    Fd (P-Blob 80 88 6 5 0 0.15 5 4) '#7fa650' 1.4 3 0.5 0.4
    Sticks 28 86 9 5 8 12 1.4 '#f2efe6' 0.8 3 -Jit 90
}

$Dishes.SlowBraised_Coelacanth = {
    # oval clay roaster, dark stock, the steel-blue ancient fish whole: white flecks, limb-like lobed fins, three-lobed tail
    T-Bowl -C '#7a5a44' -In '#3f2c22' -Y 62 -Rx 56 -Ry 44 -Depth 8 -RimW 6
    T-Soup '#4a2e1c' -C2 '#2e1a10' -Gloss 0.2
    $cx = 62; $cy = 62; $rot = -6; $bl = '#3f5876'
    # lobed fins (stalk + fan)
    foreach ($f in @(-8, -15, -110), @(12, -14, -70), @(-6, 15, 110), @(14, 14, 70), @(-20, 13, 130)) { $p = Xf @($f[0], $f[1]) $cx $cy $rot
        $q = Xf @(9, 0) $p[0] $p[1] ($f[2] + $rot)
        St @($p[0], $p[1], $q[0], $q[1]) 5 $bl 1.5 1 @{ Clip = 'soup' }
        Fd (E $q[0] $q[1] 6 5 ($f[2] + $rot)) '#55708e' 1.5 2 0.5 0.2 @{ Clip = 'soup' } }
    # tail: three lobes
    Fd @((P-Curve (Xf @(24, -8, 38, -15, 44, -6, 40, 0, 44, 6, 38, 15, 24, 8) $cx $cy $rot) 0.5), (E (Xf @(46, 0) $cx $cy $rot)[0] (Xf @(46, 0) $cx $cy $rot)[1] 5 4 $rot)) '#4a6482' 1.8 3 0.5 0.2 @{ Clip = 'soup' }
    Fd (P-Curve (Xf @(-42, 0, -32, -11, -8, -14, 14, -12, 30, -7, 30, 7, 14, 12, -8, 14, -32, 11) $cx $cy $rot) 0.5) $bl 2 8 0.65 0.4 @{ As = 'fish'; Clip = 'soup' }
    Art-Scales -In fish -Size 6 -Opacity 0.35
    Bits $cx $cy 30 10 14 1.2 2.4 '#d0d6d8' 0 -Seed 6 -Clip fish
    $e = Xf @(-32, -3, -26, 0) $cx $cy $rot; Fish-Eye $e[0] $e[1] 3 '#d9d4b0'
    Art-Fill (P-Arc $e[2] $e[3] 5 11 290 140 $rot) -Stroke 1.2 -Color '#1e2c3c' -Shade 0 -Clip fish
    Fp (E 62 82 40 9) '#4a2e1c' 0.5 @{ Clip = 'fish'; Feather = 3 }
    Art-Fill @((E 30 78 5 4), (E 96 44 5 4), (E 88 84 5 4)) -Color $carrot -Outline 1.3 -Shade 0.4 -Round 2 -Clip soup
    G-Leaf 38 42 9 4 -30 '#5a6a3a' 1.2
    G-Leaf 100 74 9 4 40 '#5a6a3a' 1.2
}

$Dishes.Smoked_Bluefish = {
    # a wire rack: one split, bronzed, glossy fish hung flat on it, blue skin at the edges, a loop of twine through the tail
    Art-Fill (P-RoundRect 64 64 104 88 6) -Stroke 4 -Color '#6f7478' -Outline 1.6 -Shade 0.4 -Round 2 -Dome 0
    $bars = @(); foreach ($x in 28, 40, 52, 64, 76, 88, 100) { $bars += P-Line @($x, 22, $x, 106) }
    Art-Fill $bars -Stroke 2.2 -Color '#7d8286' -Outline 1.1 -Shade 0.3 -Round 1
    $cx = 62; $cy = 64; $rot = -25
    Fd (P-Curve (Xf @(-46, 0, -34, -22, -6, -27, 22, -18, 38, -5, 52, -13, 49, 0, 52, 13, 38, 5, 22, 18, -6, 27, -34, 22) $cx $cy $rot) 0.45) '#3f5a78' 2.2 4 0.5 0.2 @{ As = 'skin' }
    Fd (P-Curve (Xf @(-43, 0, -32, -18, -6, -23, 22, -14, 36, -3, 36, 3, 22, 14, -6, 23, -32, 18) $cx $cy $rot) 0.45) '#bd7c2c' 1 8 0.6 0.4 @{ As = 'meat'; Spec = 0.5; SpecPower = 14; Grad = 0.35; Grad2 = '#6a3a16'; GradAngle = 60 }
    St (Xf @(-40, 0, 36, 0) $cx $cy $rot) 2.4 '#5a2e12' 0 0.85 @{ Clip = 'meat' }
    $rb = @(); foreach ($t in -28, -16, -4, 8, 20) { $rb += P-Line (Xf @(($t + 5), -20, $t, 0, ($t + 5), 20) $cx $cy $rot) }
    Art-Fill $rb -Stroke 1.1 -Color '#7a4418' -Shade 0 -Opacity 0.7 -Clip meat
    Fp (P-Blob 50 54 16 7 -25 0.2 5 2) '#e6b04a' 0.45 @{ Clip = 'meat'; Feather = 3 }
    $tw = Xf @(44, 0) $cx $cy $rot
    Art-Fill (E ($tw[0] + 5) ($tw[1] - 7) 6 8 20) -Stroke 1.8 -Color '#c9b07a' -Outline 1 -Shade 0
}

$Dishes.Soup_Turtle = {
    # a green tureen made like a turtle: head, four flippers, scuted rim; inside, a clear dark soup with jelly and meat
    $gr = '#5f7244'
    Fd (E 26 26 13 11 -40) $gr 1.7 5 0.6 0.4
    Fp @((E 20 24 1.6), (E 27 18 1.6)) '#141414'
    foreach ($p in @(100, 28, 40), @(18, 86, 40), @(108, 86, -40)) { Fd (E $p[0] $p[1] 13 8 $p[2]) $gr 1.7 4 0.6 0.3 }
    Fd (P-Fang 104 104 45 12 7) $gr 2.2 2
    T-Bowl -C '#6f7f4a' -In '#3f4a2c' -Y 62 -Rx 50 -Ry 44 -Depth 9 -RimW 12
    $sc = @(); for ($a = 10; $a -lt 360; $a += 30) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); $sc += P-Line @((64 + $c * 37), (62 + $s * 31), (64 + $c * 51), (62 + $s * 45)) }
    Art-Fill $sc -Stroke 1.8 -Color '#2e3a20' -Shade 0 -Opacity 0.9 -Clip rim
    Fp (E 64 62 44 38) '#8a6a3a' 0.25 @{ Clip = 'rim'; Feather = 2 }
    T-Soup '#4a2816' -C2 '#2a140c' -Gloss 0.4
    foreach ($p in @(50, 54, 10), @(74, 52, -20), @(62, 72, 30), @(82, 70, 0)) { Fd (P-RoundRect $p[0] $p[1] 10 9 2.5 $p[2]) '#9aaa62' 1.3 2 0.4 0.2 @{ Clip = 'soup'; Spec = 0.4 } }
    foreach ($p in @(44, 70), @(66, 58), @(78, 84)) { Fd (P-Blob $p[0] $p[1] 6 5 0 0.2 5 $p[0]) '#8a5a40' 1.3 3 0.5 0.3 @{ Clip = 'soup' } }
    G-Rings 60 64 22 16 3 $scal 6 soup 2.2
}

$Dishes.Steak_Marlin = {
    # white plate, a thick half-moon steak cross-hatched by the grill, the end slice turned to show it pink, herb butter, lemon
    T-Plate -C $porc -Rim 10
    Fd (P-Curve @(22, 62, 30, 38, 54, 28, 78, 34, 88, 52, 80, 74, 56, 84, 32, 80) 0.5) '#9a6a48' 2.2 4 0.5 0.2
    Fd (P-Curve @(24, 58, 32, 36, 54, 27, 77, 33, 86, 50, 78, 70, 56, 79, 33, 75) 0.5) '#cf9070' 1.2 6 0.5 0.3 @{ As = 'top'; Mottle = 0.08 }
    GrillMarks top 55 53 34 5 30 2.6 '#4a2a1a' 0.8 -Cross
    Fd (E 56 52 9 7.5) '#e6d27a' 1.4 3 0.5 0.4
    Bits 56 52 6 5 6 0.8 1.3 $green -Seed 3
    # the cut slice, pink inside
    Fd (P-Curve @(88, 70, 100, 60, 108, 72, 104, 92, 90, 98, 84, 86) 0.5) '#a8704e' 2 3 0.4 0.2
    Fd (P-Curve @(90, 72, 99, 65, 104, 74, 101, 89, 91, 93, 87, 85) 0.5) '#e58088' 0 4 0.4 0.3 @{ Spec = 0.25 }
    G-Wedge 98 36 11 -40
    Sticks 34 92 10 4 4 18 2.6 '#6f9a4a' 1.1 4 -Ang 15 -Jit 12 -Each
}

$Dishes.Steak_Narwhal = {
    # dark wood board, a thick near-black seared slab capped with pale blubber, carved into slices dark red in the middle, coarse salt
    T-Board -W 114 -H 84 -C '#6a4e34' -Rad 8 -Y 62 -Grain 6 -Rot 0
    foreach ($t in -36, -21, -6, 9) { $c = Xf @($t, 0) 58 62 -12
        Fd (P-RoundRect $c[0] $c[1] 15 50 5 8) '#2e1c1a' 1.9 3 0.5 0.2
        $q = Xf @(0, 6) $c[0] $c[1] 8
        Fd (P-RoundRect $q[0] $q[1] 9 30 4 8) '#8c1c2a' 0 4 0.4 0.3 @{ Spec = 0.25; Light = '#b83440' }
        $bb = Xf @(0, -19) $c[0] $c[1] 8
        Fd (P-RoundRect $bb[0] $bb[1] 13 11 3 8) '#eadfc4' 1.1 2 0.3 0.1 }
    $c = Xf @(31, 0) 58 62 -12
    Fd (P-RoundRect $c[0] $c[1] 32 52 8 8) '#2e1c1a' 2.1 6 0.6 0.35 @{ As = 'end'; Mottle = 0.12; MottleScale = 5 }
    $bb = Xf @(0, -20) $c[0] $c[1] 8; Fd (P-RoundRect $bb[0] $bb[1] 28 9 3 8) '#eadfc4' 1.1 2 0.3 0.1
    GrillMarks end $c[0] ($c[1] + 6) 18 3 40 2.4 '#5a3a2a' 0.8
    Bits 36 98 20 4 9 1.2 2 '#f2efe6' 0.7 -Seed 3
    Bits 104 24 8 4 5 1.2 2 '#f2efe6' 0.7 -Seed 5
}

$Dishes.Steak_Plesiosaur = {
    # a rough stone slab, a huge bone-in steak hanging off it: a knobbed vertebra with a long rib running out past the edge, a rind of grey-green hide, a fern
    Fd (P-Blob 62 68 54 42 0 0.09 8 5) '#6f6a62' -1 3 0.4 0.1 @{ Mottle = 0.14; MottleScale = 7; Ragged = 0.3; RaggedScale = 5 }
    St @(14, 96, 30, 100, 46, 98) 1.6 '#4f7a3a' 1
    $fr = @(); foreach ($x in 18, 24, 30, 36, 42) { $fr += P-Almond $x 94 2.4 5 1 0; $fr += P-Almond $x 103 2.4 5 1 0 }; Art-Fill $fr -Color '#5f8a3e' -Outline 1 -Shade 0.3 -Round 1
    Fd (P-Curve @(18, 62, 24, 36, 48, 22, 76, 24, 96, 40, 102, 62, 92, 82, 66, 92, 38, 88) 0.5) '#4f6a5a' 2.2 4 0.5 0.2 @{ As = 'rind' }
    Art-Scales -In rind -Size 5 -Opacity 0.4
    Fd (P-Curve @(26, 62, 31, 41, 50, 29, 75, 31, 91, 44, 96, 62, 87, 78, 65, 86, 42, 83) 0.5) '#74402e' 1.3 7 0.6 0.35 @{ As = 'meat'; Mottle = 0.14; MottleScale = 6 }
    GrillMarks meat 60 58 40 5 60 3.2 '#1c100c' 0.85
    Fp (P-Blob 42 50 12 7 -30 0.2 5 2) '#b0603c' 0.4 @{ Clip = 'meat'; Feather = 3 }
    # rib and vertebra as one bone
    Fd @((P-Line @(62, 60, 90, 38, 120, 14)), (P-Line @(118, 9, 124, 18))) $bone 1.9 3 0.4 0.1 @{ Stroke = 8 }
    Fd (P-Blob 60 61 12 11 0 0.16 5 4) $bone 1.9 4 0.5 0.3
    Hollow { Art-Fill (E 60 61 4 3.6) -Color '#6a3a30' -Outline 1 -Shade 0.4 -Round 2 -Dome 0 }
    Bits 82 82 12 5 6 1.2 2 '#f2efe6' 0.6 -Seed 4
}

$Dishes.Steak_Swordfish = {
    # blue-grey stoneware, an ivory wedge-shaped steak: skin on the curved side, the dark red bloodline, growth rings, grill bars; lemon, capers, beans
    T-Plate -C $stone -Rim 9
    Sticks 32 84 8 6 5 26 3 '#5f8a3e' 1.2 4 -Ang -50 -Jit 8 -Each
    Fd (P-Curve @(30, 40, 58, 24, 88, 34, 100, 58, 90, 78, 62, 82, 42, 70) 0.5) '#59646e' 2.2 4 0.5 0.2
    Fd (P-Curve @(33, 43, 58, 29, 85, 38, 95, 58, 87, 74, 62, 78, 44, 68) 0.5) '#eddcb8' 1.1 6 0.5 0.3 @{ As = 'top' }
    Art-Fill @((P-Arc 62 82 20 28 215 110), (P-Arc 62 82 32 42 215 110), (P-Arc 62 82 44 54 225 90)) -Stroke 1.2 -Color '#c9b48a' -Shade 0 -Opacity 0.9 -Clip top
    GrillMarks top 64 52 36 3 -35 3 '#6a4526' 0.7
    Fd (P-Curve @(44, 64, 62, 56, 82, 66, 78, 73, 62, 66, 48, 71) 0.5) '#8a3f38' 1.1 3 0.4 0.2 @{ Clip = 'top' }
    G-Wedge 98 88 11 35
    Bits 52 94 12 4 6 1.8 2.3 '#5f7a3a' 0.8 -Seed 4
}

$Dishes.Steamed_Bass = {
    # round bamboo steamer, a whole silver fish inside on a leaf, three cuts in its side, ginger and scallion shreds over it
    Art-Fill @((E 64 60 56 50), (E 64 70 54 48)) -Color '#9a7a40' -Outline -1 -Shade 0.5 -Round 5 -Dome 0.2 -As side
    Art-Fill @((E 64 66 55 49), (E 64 62 55 49)) -Stroke 1.2 -Color '#5a4420' -Shade 0 -Opacity 0.7 -Clip side
    Art-Fill (E 64 60 56 50) -Color $bamboo -Outline 1.2 -Shade 0.4 -Round 3 -Dome 0 -As rim
    Hollow { Art-Fill (E 64 60 48 42) -Color '#a88a4c' -Outline 1.4 -Shade 0.4 -Round 5 -Dome 0 -As well }
    $sl = @(); foreach ($x in 28, 40, 52, 64, 76, 88, 100) { $sl += P-Line @($x, 16, $x, 104) }
    Art-Fill $sl -Stroke 1.3 -Color '#6a5428' -Shade 0 -Opacity 0.7 -Clip well
    Art-Fill (E 64 61 43 35) -Color '#5f8a4a' -Outline 1.3 -Shade 0.25 -Round 3 -Dome 0
    $cx = 63; $cy = 60; $rot = 12
    Fd (P-Fish $cx $cy 82 31 $rot 0.17 0.85 1.1 0.45) '#8a969c' 2 8 0.6 0.4 @{ As = 'fish'; Spec = 0.3 }
    Fp (P-Curve (Xf @(-36, 6, -10, 12, 22, 7, 22, 16, -10, 20, -34, 14) $cx $cy $rot)) '#e6e8e0' 0.8 @{ Clip = 'fish'; Feather = 2 }
    $cut = @(); foreach ($t in -8, 4, 16) { $cut += P-Line (Xf @(($t + 3), -11, $t, 0, ($t + 3), 9) $cx $cy $rot) }
    Art-Fill $cut -Stroke 1.8 -Color '#3f4a50' -Shade 0 -Clip fish
    $e = Xf @(-31, -3, -22, 1, -40, 3, -33, 5) $cx $cy $rot; Fish-Eye $e[0] $e[1] 3.2 '#e6e0c8'
    Art-Fill (P-Arc $e[2] $e[3] 5 12 290 140 $rot) -Stroke 1.3 -Color '#3f4a50' -Shade 0 -Clip fish
    St @($e[4], $e[5], $e[6], $e[7]) 1.3 '#2e383e' 0 0.9 @{ Clip = 'fish' }
    Sticks 64 56 18 5 7 14 1.8 '#e6cf6a' 0.9 3 -Ang 20 -Jit 40 -Each
    Sticks 66 58 18 5 7 14 1.8 '#6fa04a' 0.9 5 -Ang 10 -Jit 40 -Each
}

$Dishes.Steamed_Grouper = {
    # celadon oval platter in a pool of soy, a fat red-brown spotted fish with a big head and spiny back, scallion and chilli on top
    T-Plate -C $celadon -Rx 58 -Ry 47 -Rim 7
    Fp (P-Blob 64 66 46 32 0 0.08 7 3) '#5a3418' 0.7 @{ Clip = 'well'; Feather = 2 }
    $cx = 62; $cy = 62; $rot = -6; $rd = '#a8553a'
    # dorsal spines
    $sp = @(); foreach ($t in -14, -6, 2, 10, 18) { $p = Xf @($t, -16) $cx $cy $rot; $sp += P-Fang $p[0] $p[1] (-80 + $rot) 12 8 }
    Art-Fill $sp -Color '#8a4430' -Outline 1.6 -Shade 0.4 -Round 2
    Fd (P-Curve (Xf @(28, -6, 44, -15, 48, 0, 44, 15, 28, 6) $cx $cy $rot) 0.45) '#8a4430' 1.9 3 0.5 0.2
    Fd (P-Curve (Xf @(-44, 2, -36, -14, -14, -21, 10, -19, 30, -8, 30, 8, 10, 20, -14, 23, -36, 16) $cx $cy $rot) 0.5) $rd 2.2 9 0.65 0.45 @{ As = 'fish'; Spec = 0.3 }
    Fp (P-Blob 58 74 30 8 -6 0.1 5 2) '#e0b89a' 0.6 @{ Clip = 'fish'; Feather = 3 }
    Bits $cx $cy 30 15 16 1.6 2.8 '#e6c0a0' 0 -Seed 5 -Clip fish -Op 0.85
    $e = Xf @(-31, -6, -24, 2, -42, 6, -30, 9) $cx $cy $rot; Fish-Eye $e[0] $e[1] 3.4 '#e6dcb0'
    Art-Fill (P-Arc $e[2] $e[3] 6 15 290 140 $rot) -Stroke 1.3 -Color '#5a2416' -Shade 0 -Clip fish
    St @($e[4], $e[5], $e[6], $e[7]) 1.6 '#4a1c14' 0 0.9 @{ Clip = 'fish' }
    Sticks 66 58 18 6 8 15 1.9 '#7fae52' 0.9 3 -Ang 10 -Jit 45 -Each
    Sticks 68 60 14 5 4 12 1.9 $chil 0.9 7 -Ang 10 -Jit 45 -Each
    Sticks 64 58 14 5 4 10 1.6 '#e6cf6a' 0.8 9 -Ang 10 -Jit 45 -Each
    G-Leaf 104 82 8 5 -40 $green 1.2
}

$Dishes.TailsInButter_Lobster = {
    # oval copper pan with brass ears, three split red tails with white meat and fanned ends, a pool of butter, parsley, lemon
    T-Bowl -C '#b06c3c' -In '#7a4424' -Lugs -LugC '#c9a04a' -Y 62 -Rx 52 -Ry 44 -Depth 8 -RimW 5
    T-Soup '#e3bf55' -C2 '#c99a34' -Gloss 0.3
    $k = 0
    foreach ($t in @(40, 62, -100), @(64, 60, -90), @(88, 62, -80)) { $k++; $x = $t[0]; $y = $t[1]; $r = $t[2]
        # fan
        $fan = @(); foreach ($a in -40, -20, 0, 20, 40) { $p = Xf @(-22, 0) $x $y $r; $fan += P-Almond ($p[0] + [Math]::Cos(($r + 180 + $a) * [Math]::PI / 180) * 6) ($p[1] + [Math]::Sin(($r + 180 + $a) * [Math]::PI / 180) * 6) 7 3.4 1 ($r + $a) }
        Art-Fill $fan -Color '#b83c26' -Outline 1.6 -Shade 0.5 -Round 2
        $seg = @(); foreach ($d in -16, -8, 0, 8, 16) { $p = Xf @($d, 0) $x $y $r; $seg += E $p[0] $p[1] 6 (10.5 - [Math]::Abs($d - 6) * 0.1) $r }
        Art-Fill $seg -Color '#c4452c' -Outline 1.8 -Shade 0.6 -Round 4 -Dome 0.3 -Spec 0.3 -As "sh$k"
        $m = Xf @(2, 0) $x $y $r
        Fd (P-RoundRect $m[0] $m[1] 36 9.5 4.5 $r) '#f0e6d2' 1.2 4 0.45 0.4 @{ As = "m$k" }
        $ln = @(); foreach ($d in -10, -2, 6, 14) { $q = Xf @($d, 0) $x $y $r; $ln += P-Line (Xf @(0, -5, 0, 5) $q[0] $q[1] $r) }
        Art-Fill $ln -Stroke 1 -Color '#d98a6a' -Shade 0 -Opacity 0.8 -Clip "m$k"
    }
    Bits 64 60 40 30 12 1 1.7 $green -Seed 5
    G-Slice 100 90 9 $lemon
    Shine 40 44 5 1.5 -20 0.5
}

$Dishes.Takoyaki_Octopus = {
    # the pale wooden boat, six balls under brown sauce and a zigzag of mayonnaise, green laver, a purple arm tip curling out, a pick
    Art-Fill @((P-Curve @(4, 60, 24, 34, 64, 28, 104, 34, 124, 60, 104, 92, 64, 98, 24, 92) 0.4), (P-Curve @(8, 66, 24, 42, 64, 36, 104, 42, 120, 66, 104, 98, 64, 104, 24, 98) 0.4)) -Color '#9a7a48' -Outline -1 -Shade 0.3 -Dome 0 -Round 3
    Art-Fill (P-Curve @(4, 60, 24, 34, 64, 28, 104, 34, 124, 60, 104, 92, 64, 98, 24, 92) 0.4) -Color '#d6b77e' -Outline 1.2 -Shade 0.35 -Round 3 -Dome 0 -As boat
    Hollow { Art-Fill (P-Curve @(14, 60, 28, 40, 64, 35, 100, 40, 114, 60, 100, 85, 64, 90, 28, 85) 0.4) -Color '#c4a468' -Outline 1.1 -Shade 0.35 -Round 5 -Dome 0 -As well }
    $gl = @(); foreach ($y in 46, 56, 66, 76) { $gl += P-Line @(18, $y, 64, ($y + 1.5), 110, $y) }; Art-Fill $gl -Stroke 0.9 -Color '#8a6a3a' -Shade 0 -Opacity 0.5 -Clip well
    # tentacle tip
    Art-Tentacle -Points @(92, 50, 104, 36, 112, 22, 104, 14, 98, 20) -Width 7, 6, 4, 2 -Color '#8a4a6a' -Outline 1.8 -Suckers 5 -SuckerSide 1 -Spec 0.3
    $k = 0
    foreach ($p in @(40, 50), @(64, 48), @(88, 50), @(40, 74), @(64, 76), @(88, 74)) { $k++
        Fd (E $p[0] $p[1] 13 12) '#cf9646' 1.9 8 0.7 0.6 @{ As = "b$k"; Mottle = 0.1; MottleScale = 4 }
        Fd (P-Blob $p[0] ($p[1] - 2) 9.5 7.5 0 0.2 6 (10 + $k)) '#5a2e16' 0 3 0.4 0.3 @{ Clip = "b$k"; Spec = 0.4 }
    }
    St @(30, 44, 44, 54, 54, 44, 68, 54, 78, 44, 96, 54) 2 '#f0e6c4' 0.6
    St @(30, 70, 44, 80, 54, 70, 68, 80, 78, 70, 96, 80) 2 '#f0e6c4' 0.6
    Bits 64 62 34 20 14 1 1.8 '#4f8a3e' -Seed 4
    Sticks 64 62 30 18 6 7 3 '#e0b08a' 0.7 9 -Jit 180
    G-Skewer 30 84 12 106 1.8
}

$Dishes.Tataki_Tuna = {
    # a long black slate on the diagonal, six thick slices: deep red inside a grey seared ring with a sesame crust; daikon, scallion, ponzu
    T-Board -W 122 -H 52 -C '#34373c' -Rad 3 -Rot -24 -Y 62 -Mottle 0.12
    $i = 0
    foreach ($t in -40, -26, -12, 2, 16, 30) { $c = Xf @($t, -2) 64 62 -24
        Fd (P-RoundRect $c[0] $c[1] 17 30 5 -8) '#9a8a7c' 1.9 3 0.45 0.2 @{ As = "s$i" }
        Bits $c[0] $c[1] 9 15 9 0.8 1.2 '#e6dcc0' -Seed (3 + $i) -Clip "s$i"
        Fd (P-RoundRect $c[0] $c[1] 10.5 23 4 -8) '#a02634' 0.8 3 0.4 0.3 @{ Spec = 0.3; Light = '#c84a50'; Clip = "s$i" }
        $i++ }
    $d = Xf @(48, 4) 64 62 -24
    Sticks $d[0] $d[1] 6 6 9 11 1.4 '#f2efe6' 0.8 3 -Jit 180
    G-Rings ($d[0] - 2) ($d[1] - 1) 5 5 3 $scal 2 $null 2.2
    T-Cup 98 94 11 '#3a3c40' '#5a2e14'
    G-Wedge 24 34 10 -30
}

$Dishes.TonicSoup_Seahorse = {
    # a dark clay medicine pot with a stick handle and a spout, near-black tonic, two dried tan seahorses afloat, red berries, root slices
    Fd (P-RoundRect 102 100 40 11 4 42) '#5f4436' 1.7 4 0.5 0.3
    Fd (P-Curve @(6, 40, 20, 34, 26, 48, 14, 54) 0.4) '#5f4436' 1.7 3 0.5 0.3
    T-Bowl -C '#6a4c3c' -In '#3a2a22' -X 60 -Y 56 -Rx 47 -Ry 42 -Depth 13 -RimW 6
    T-Soup '#33201a' -C2 '#1c120e' -Gloss 0.35
    foreach ($h in @(44, 58, -8, 1.25, 1), @(78, 58, 10, 1.0, -1)) { $sc = $h[3]; $mx = $h[4]
        $bd = Xf @(-1, -13, 3, -6, 5, 2, 2, 10, -3, 16, -8, 17, -9, 12, -5, 11) $h[0] $h[1] $h[2] ($sc * $mx) $sc
        Art-Fill (P-Tube $bd @((5 * $sc), (9 * $sc), (10 * $sc), (7 * $sc), (4.5 * $sc), (3.4 * $sc), (2.6 * $sc), (2 * $sc))) -Color '#cfa85c' -Outline 1.7 -Shade 0.5 -Round 2.5 -Dome 0.2 -As "sh$mx"
        $rg = @(); foreach ($d in -8, -3, 2, 7, 12) { $q = Xf @(-6, $d, 9, ($d + 1)) $h[0] $h[1] $h[2] ($sc * $mx) $sc; $rg += P-Line @($q[0], $q[1], $q[2], $q[3]) }
        Art-Fill $rg -Stroke 1 -Color '#7a5a26' -Shade 0 -Opacity 0.75 -Clip "sh$mx"
        $hd = Xf @(-2, -17, -13, -13, 9, 0, 0, -23) $h[0] $h[1] $h[2] ($sc * $mx) $sc
        St @($hd[0], $hd[1], $hd[2], $hd[3]) (3.4 * $sc) '#cfa85c' 1.5
        Fd (P-Fang $hd[6] ($hd[7] + 3) -90 (5 * $sc) (5 * $sc)) '#cfa85c' 1.4 1.5
        Fd (E $hd[0] $hd[1] (5.5 * $sc) (5 * $sc)) '#cfa85c' 1.6 2.5
        Fp (E ($hd[0] - $mx) ($hd[1] - 0.5) 1.4) '#1a1210'
        Fd (E $hd[4] $hd[5] (2.6 * $sc) (4 * $sc) $h[2]) '#b08a44' 1.2 1.5
    }
    Art-Fill @((E 30 76 3.4), (E 62 34 3.4), (E 92 44 3.2), (E 60 86 3.2), (E 26 50 3)) -Color '#b83a2c' -Outline 1.1 -Shade 0.5 -Round 2 -Clip soup
    foreach ($p in @(88, 80), @(62, 26)) { Fd (E $p[0] $p[1] 6 5) '#e0d0a8' 1.2 2 0.3 0.1 @{ Clip = 'soup' }; Art-Fill (E $p[0] $p[1] 3 2.4) -Stroke 0.8 -Color '#a89060' -Shade 0 -Clip soup }
}

$Dishes.Usuzukuri_Puffer = {
    # a big indigo plate with a white pattern, the petals of fish so thin the pattern shows through; skin shreds, scallion, a red dab in the middle
    T-Plate -C '#34486a' -Rx 58 -Ry 52 -Rim 0 -Depth 4
    Art-Fill @((E 64 62 50 44), (E 64 62 34 30), (E 64 62 17 15)) -Stroke 1.6 -Color '#d6dbe0' -Shade 0 -Opacity 0.85
    $pt = @(); for ($a = 0; $a -lt 360; $a += 30) { $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180); $pt += P-Almond (64 + $c * 42) (62 + $s * 37) 7 3.4 1 ($a + 90) }
    Art-Fill $pt -Color '#d6dbe0' -Shade 0 -Opacity 0.85
    for ($ring = 0; $ring -lt 2; $ring++) { $rr = if ($ring -eq 0) { 37 } else { 20 }; $n = if ($ring -eq 0) { 16 } else { 10 }
        for ($i = 0; $i -lt $n; $i++) { $a = $i * 360.0 / $n + $ring * 11; $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180)
            Art-Fill (P-Almond (64 + $c * $rr) (62 + $s * $rr * 0.89) 12.5 5.6 1 ($a + 25)) -Color '#f4f0e4' -Opacity 0.5 -Outline 1 -OutlineOpacity 0.55 -Shade 0.2 -Round 2 -Dome 0 } }
    Sticks 64 62 6 5 8 9 1.5 '#cfd6c9' 0.8 3 -Jit 180
    G-Rings 64 60 5 4 3 $scal 2 $null 2.2
    Fd (E 66 66 3.6 3.2) '#c8402c' 1.1 2
    G-Wedge 106 92 9 40
}

$Dishes.Usuzukuri_Toxfish = {
    # a black lacquer square set as a diamond, red edge; greenish see-through slices laid in a tight rose, a violet flower, one red chilli as a warning
    Art-Fill @((P-RoundRect 64 62 82 82 5 45), (P-RoundRect 64 66 82 82 5 45)) -Color '#5a1c1a' -Outline -1 -Shade 0.2 -Dome 0 -Round 2
    Art-Fill (P-RoundRect 64 62 82 82 5 45) -Color $lred -Outline 1.2 -Shade 0.3 -Round 3 -Dome 0
    Art-Fill (P-RoundRect 64 62 73 73 3 45) -Color '#232022' -Outline 1.1 -Shade 0.3 -Round 3 -Dome 0 -As well
    Art-Fill @((P-Line @(64, 16, 64, 108)), (P-Line @(18, 62, 110, 62))) -Stroke 1.3 -Color '#b89a4a' -Shade 0 -Opacity 0.7 -Clip well
    Art-Fill (P-RoundRect 64 62 44 44 2 45) -Stroke 1.3 -Color '#b89a4a' -Shade 0 -Opacity 0.7
    for ($i = 0; $i -lt 20; $i++) { $a = $i * 47.0; $rr = 34 - $i * 1.45; $c = [Math]::Cos($a * [Math]::PI / 180); $s = [Math]::Sin($a * [Math]::PI / 180)
        Art-Fill (P-Almond (64 + $c * $rr) (62 + $s * $rr) 11 6 1 ($a + 70)) -Color '#dfe8cc' -Opacity 0.5 -Outline 1 -OutlineOpacity 0.55 -Shade 0.25 -Round 2 -Dome 0 }
    $fl = @(); foreach ($a in 0, 72, 144, 216, 288) { $fl += E (64 + [Math]::Cos($a * [Math]::PI / 180) * 4) (62 + [Math]::Sin($a * [Math]::PI / 180) * 4) 3.4 }
    Art-Fill $fl -Color '#8a5aa8' -Outline 1.1 -Shade 0.4 -Round 2
    Fp (E 64 62 1.8) '#e6cf5a'
    G-Chilli 64 100 13 0
}

# ---------------------------------------------------------------------------------------------- run
# Every dish is painted twice. The dishes above are written in loose 128 px coordinates and may overhang; the first
# pass paints small to measure the picture, the second scales and centres it so that it fills $Fill px of the canvas.
# Only the geometry is scaled (in _artPaths, through which every Art-Fill goes): line weights stay the same on all 52.
$script:TK = 1.0; $script:TX = 0.0; $script:TY = 0.0
function _artPaths($p) {
    $l = New-Object 'System.Collections.Generic.List[System.Drawing.Drawing2D.GraphicsPath]'
    _artFlat $p $l
    if ($script:TK -eq 1 -and $script:TX -eq 0 -and $script:TY -eq 0) { return , $l.ToArray() }
    $t = New-Object 'System.Collections.Generic.List[System.Drawing.Drawing2D.GraphicsPath]'
    foreach ($q in $l) { $cp = $q.Clone(); $mx = New-Object System.Drawing.Drawing2D.Matrix ([single]$script:TK), 0, 0, ([single]$script:TK), ([single]$script:TX), ([single]$script:TY); $cp.Transform($mx); $mx.Dispose(); $t.Add($cp) }
    return , $t.ToArray()
}
function Paint-Dish([string]$Name, [int]$Seed) {
    Art-New -Size 128 -SS 3 -Seed $Seed -Line 1.7
    & $Dishes[$Name]
    Art-Outline -Width 2.6          # the heavy contour round the whole dish (same weights as Dishes.ps1)
}
$Fill = 118.0; $ol = 2 * 2.6
$all = @($Dishes.Keys); $names = $all
if ($Only) { $Only = @($Only | ForEach-Object { $_ -split ',' }); $names = @($all | Where-Object { $Only -contains $_ }) }
foreach ($n in $names) {
    $seed = 100 + [Array]::IndexOf($all, $n)
    $k1 = 0.78; $script:TK = $k1; $script:TX = 64 * (1 - $k1); $script:TY = 64 * (1 - $k1)
    Paint-Dish $n $seed
    $bx = $global:Art.C.AlphaBox(0.02); $ss = $global:Art.C.SS
    $w1 = ($bx[2] - $bx[0]) / $ss; $h1 = ($bx[3] - $bx[1]) / $ss
    $dcx = ((($bx[0] + $bx[2]) / 2.0 / $ss) - 64) / $k1 + 64; $dcy = ((($bx[1] + $bx[3]) / 2.0 / $ss) - 64) / $k1 + 64
    $k2 = ($Fill - $ol) / (([Math]::Max($w1, $h1) - $ol) / $k1)
    $script:TK = $k2; $script:TX = 64 - $dcx * $k2; $script:TY = 64 - $dcy * $k2
    Paint-Dish $n $seed
    Art-Grain -Amount 0.02
    Art-Save (Join-Path $OutDir "$n.png")
}
Write-Host ("painted " + $names.Count + " of " + $Dishes.Count + " dishes into $OutDir")

# ---------------------------------------------------------------------------------------------- contact sheets (labelled, 128 + 64 px)
if ($Sheet) {
    $all = @($Dishes.Keys); $per = 20; $cols = 5; $cw = 200; $chh = 146
    for ($s = 0; $s * $per -lt $all.Count; $s++) {
        $part = @($all | Select-Object -Skip ($s * $per) -First $per); $rows = [int][Math]::Ceiling($part.Count / [double]$cols)
        $bmp = New-Object System.Drawing.Bitmap ($cols * $cw), ($rows * $chh); $g = [System.Drawing.Graphics]::FromImage($bmp)
        $g.Clear([System.Drawing.ColorTranslator]::FromHtml('#6e6455')); $g.InterpolationMode = 'HighQualityBicubic'; $g.PixelOffsetMode = 'HighQuality'
        $font = New-Object System.Drawing.Font 'Segoe UI', 8; $br = New-Object System.Drawing.SolidBrush ([System.Drawing.Color]::FromArgb(235, 235, 225))
        for ($i = 0; $i -lt $part.Count; $i++) {
            $f = Join-Path $OutDir ($part[$i] + '.png'); if (-not (Test-Path $f)) { continue }
            $bytes = [System.IO.File]::ReadAllBytes($f); $ms = New-Object System.IO.MemoryStream (, $bytes); $img = [System.Drawing.Image]::FromStream($ms)
            $x = ($i % $cols) * $cw; $y = [Math]::Floor($i / $cols) * $chh
            $g.DrawImage($img, [int]($x + 2), [int]($y + 2), 128, 128); $g.DrawImage($img, [int]($x + 132), [int]($y + 34), 64, 64)
            $g.DrawString($part[$i], $font, $br, [single]($x + 3), [single]($y + 130)); $img.Dispose(); $ms.Dispose()
        }
        $g.Dispose(); $opt = if ($s -eq 0) { $Sheet } else { [System.IO.Path]::Combine([System.IO.Path]::GetDirectoryName($Sheet), [System.IO.Path]::GetFileNameWithoutExtension($Sheet) + ($s + 1) + '.png') }
        $bmp.Save($opt, [System.Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose(); Write-Host "  sheet: $opt"
    }
}
