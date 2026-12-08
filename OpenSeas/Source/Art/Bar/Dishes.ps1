# The sushi bar's plated dishes (run by hand; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File Dishes.ps1 [-Mod <mod root>] [-Sheet <contact sheet .png>] [-Only Name,Name]
# Repaints, under Textures\OpenSeas\Cooking (128 px each): Nigiri, SashimiPlatter, GrilledFish, FishStew, Tempura,
# Chirashi, Omakase, Karaage, Hotpot, PickledFish, PressedCake, RicePorridge, StaffMeal, FishScraps, FishFrame,
# GrilledFrame and the seven leviathan dishes Signature<Whale|Feeder|Driller|Envoy|Crab|God|Gull>.
# -Sheet writes a contact sheet (each dish at 128 and at 64 px on ground brown) for checking how they read small.
param([string]$Mod = (Join-Path $PSScriptRoot '..\..\..'), [string]$Sheet = '', [string[]]$Only = @())
. "$PSScriptRoot\..\Toolkit.ps1"
$out = Join-Path $Mod 'Textures\OpenSeas\Cooking'
$L = 1.7        # line round the parts
$OL = 2.6       # extra contour round the whole dish

# ---------------------------------------------------------------- palette (one family for the whole set)
$rice = '#e7e0cc'; $tuna = '#b3423c'; $salmon = '#de8750'; $whitef = '#ead8c6'; $yellowt = '#e2c3a0'; $shrimp = '#e9a07c'
$egg = '#dfb548'; $silver = '#8c9faa'; $eel = '#7d4a26'; $nori = '#222c28'; $wasabi = '#8dab5a'; $ginger = '#e4aa9c'
$shiso = '#4c7742'; $lemon = '#dcc452'; $daikon = '#ebe8d8'; $roe = '#df7428'; $carrot = '#d9792e'; $scallion = '#6f9a4e'
$batter = '#d9aa52'; $fried = '#a9692c'
$lacquer = '#2c2b30'; $lacquerRed = '#7e2b26'; $wood = '#b48e5a'; $woodDark = '#76543a'; $ceramic = '#d8d4c4'
$celadon = '#a3b9a6'; $slate = '#4a5157'; $iron = '#383b40'; $earth = '#8b5b3d'; $gold = '#c8a046'; $steel = '#9aa0a3'

# ---------------------------------------------------------------- canvas
function New-Dish([int]$Seed = 1) { Art-New -Size 128 -SS 4 -Seed $Seed -DrawSize 1 -Line $L }
function End-Dish([string]$Name) {
    Art-Outline -Width $OL
    Art-Grain -Amount 0.022
    Art-Save (Join-Path $out "$Name.png")
}
function R2([double]$x, [double]$y, [double]$dx, [double]$dy, [double]$deg) {
    $a = $deg * [Math]::PI / 180
    return @(($x + $dx * [Math]::Cos($a) - $dy * [Math]::Sin($a)), ($y + $dx * [Math]::Sin($a) + $dy * [Math]::Cos($a)))
}

# ---------------------------------------------------------------- tableware (seen from above with a slight tilt: the near edge shows)
function Ware-Round {
    param([double]$X = 64, [double]$Y = 61, [double]$Rx = 55, [double]$Ry = 47, [string]$Color = '#d8d4c4', [string]$Well, [double]$Rim = 9, [double]$Lip = 5,
        [string]$Ring, [double]$RingAt = 4, [string]$As = 'well', [double]$Mottle = 0.04)
    if (-not $Well) { $Well = Art-Tone $Color 0.92 }
    Art-Fill @((P-Ellipse $X ($Y + $Lip) $Rx $Ry), (P-Ellipse $X $Y $Rx $Ry)) -Color (Art-Tone $Color 0.55) -Shade 0.25 -Round 2 -Dome 0 -Outline $L
    Art-Fill (P-Ellipse $X $Y $Rx $Ry) -Color $Color -Shade 0.45 -Round 4 -Dome 0.12 -Outline 1.2 -Mottle $Mottle -MottleScale 14
    if ($Ring) { Art-Fill (P-Ellipse $X $Y ($Rx - $RingAt) ($Ry - $RingAt)) -Stroke 1.7 -Color $Ring -Shade 0 }
    Art-Fill (P-Ellipse $X ($Y + 1) ($Rx - $Rim) ($Ry - $Rim)) -Color $Well -Shade 0 -Grad 0.32 -GradAngle 235 -Grad2 (Art-Tone $Well 0.7) -Outline 1 -OutlineOpacity 0.5 -As $As
}
function Ware-Rect {
    param([double]$X = 64, [double]$Y = 62, [double]$W = 116, [double]$H = 80, [double]$Rad = 6, [string]$Color = '#2c2b30', [string]$Well, [double]$Rim = 0, [double]$Lip = 6,
        [string]$Ring, [string]$As = 'well', [double]$Mottle = 0.05, [double]$Rot = 0)
    Art-Fill @((P-RoundRect $X ($Y + $Lip) $W $H $Rad $Rot), (P-RoundRect $X $Y $W $H $Rad $Rot)) -Color (Art-Tone $Color 0.55) -Shade 0.25 -Round 2 -Dome 0 -Outline $L
    Art-Fill (P-RoundRect $X $Y $W $H $Rad $Rot) -Color $Color -Shade 0.45 -Round 3 -Dome 0.1 -Outline 1.2 -Mottle $Mottle -MottleScale 14 -As $As
    if ($Ring) { Art-Fill (P-RoundRect $X $Y ($W - 8) ($H - 8) ([Math]::Max(1, $Rad - 3)) $Rot) -Stroke 1.5 -Color $Ring -Shade 0 }
    if ($Rim -gt 0) {
        if (-not $Well) { $Well = Art-Tone $Color 0.9 }
        Art-Fill (P-RoundRect $X ($Y + 1) ($W - 2 * $Rim) ($H - 2 * $Rim) ([Math]::Max(1, $Rad - 2)) $Rot) -Color $Well -Shade 0 -Grad 0.3 -GradAngle 235 -Grad2 (Art-Tone $Well 0.7) -Outline 1 -OutlineOpacity 0.5 -As $As
    }
}
# A bowl: the rim ellipse, the body bellying out below it, and the surface of what is in it (-As well).
function Ware-Bowl {
    param([double]$X = 64, [double]$Y = 54, [double]$Rx = 56, [double]$Ry = 40, [double]$Depth = 24, [string]$Color = '#8b5b3d', [string]$RimColor, [string]$Inside = '#b8703a',
        [double]$Rim = 6, [string]$Band, [string]$As = 'well')
    if (-not $RimColor) { $RimColor = Art-Tone $Color 1.18 }
    $body = @((P-Ellipse $X $Y $Rx $Ry), (P-Ellipse $X ($Y + $Depth) ($Rx * 0.7) ($Ry * 0.82)))
    Art-Fill $body -Color $Color -Shade 0.6 -Round 12 -Dome 0.35 -Outline $L -Mottle 0.05 -MottleScale 10 -As _bowl
    if ($Band) { Art-Fill (P-Arc $X ($Y + $Depth * 0.45) ($Rx * 0.93) ($Ry * 0.95) 20 140) -Stroke 3 -Color $Band -Shade 0 -Opacity 0.85 -Clip _bowl }
    Art-Fill (P-Ellipse $X $Y $Rx $Ry) -Color $RimColor -Shade 0.4 -Round 2.5 -Dome 0 -Outline 1.3
    Art-Fill (P-Ellipse $X ($Y + 0.5) ($Rx - $Rim) ($Ry - $Rim)) -Color $Inside -Shade 0 -Grad 0.35 -GradAngle 235 -Grad2 (Art-Tone $Inside 0.62) -Outline 1.2 -OutlineOpacity 0.7 -As $As
}

# ---------------------------------------------------------------- food pieces
function Stripes([double]$X, [double]$Y, [double]$W, [double]$H, [double]$Rot, [int]$N, [string]$Color, [string]$Clip, [double]$Slant = 3, [double]$Width = 1.3, [double]$Opacity = 0.75) {
    $ln = @()
    for ($i = 1; $i -le $N; $i++) {
        $dx = - $W / 2 + $W * $i / ($N + 1)
        $a = R2 $X $Y ($dx - $Slant) (- $H / 2) $Rot; $b = R2 $X $Y ($dx + $Slant) ($H / 2) $Rot
        $ln += P-Line @($a[0], $a[1], $b[0], $b[1])
    }
    Art-Fill $ln -Stroke $Width -Color $Color -Shade 0 -Opacity $Opacity -Clip $Clip
}
# One cut of fish: a rounded slab, optional fat lines, optional dark skin / bloodline along one long edge.
function Food-Slice {
    param([double]$X, [double]$Y, [double]$W = 24, [double]$H = 12, [double]$Rot = 0, [string]$Color = '#b3423c', [int]$Stripes = 0, [string]$StripeColor = '#f4e7da',
        [string]$Edge, [double]$Rad = -1, [double]$Spec = 0.15, [double]$Line = -1, [double]$Opacity = 1, [double]$Slant = 3)
    if ($Rad -lt 0) { $Rad = [Math]::Min($W, $H) * 0.38 }; if ($Line -lt 0) { $Line = $L }
    Art-Fill (P-RoundRect $X $Y $W $H $Rad $Rot) -Color $Color -Outline $Line -Round ([Math]::Min($W, $H) * 0.32) -Shade 0.5 -Dome 0.2 -Spec $Spec -Opacity $Opacity -As _slice
    if ($Edge) { $c = R2 $X $Y 0 (- $H / 2 + 1.4) $Rot; Art-Fill (P-RoundRect $c[0] $c[1] $W 3.2 1 $Rot) -Color $Edge -Shade 0 -Opacity 0.85 -Clip _slice }
    if ($Stripes -gt 0) { Stripes $X $Y $W $H $Rot $Stripes $StripeColor _slice $Slant }
}
# A row of slices leaning on one another like fallen dominoes.
function Food-Row {
    param([double]$X, [double]$Y, [int]$N = 5, [double]$Step = 11, [double]$DY = 0, [double]$W = 22, [double]$H = 13, [double]$Rot = 108, [string]$Color, [int]$Stripes = 0,
        [string]$StripeColor = '#f4e7da', [string]$Edge)
    for ($i = 0; $i -lt $N; $i++) { Food-Slice -X ($X + $i * $Step) -Y ($Y + $i * $DY) -W $W -H $H -Rot $Rot -Color $Color -Stripes $Stripes -StripeColor $StripeColor -Edge $Edge }
}
# One nigiri: a block of rice with the fish draped over it (drawn a little above: the 3/4 view).
function Food-Nigiri {
    param([double]$X, [double]$Y, [double]$Len = 34, [double]$Wid = 17, [double]$Rot = -20, [string]$Top = '#b3423c', [int]$Stripes = 0, [string]$StripeColor = '#f4e7da',
        [string]$Band, [double]$Lift = 5, [string]$Edge, [switch]$Gunkan)
    Art-Fill (P-RoundRect $X ($Y + $Lift * 0.5) ($Len - 2) $Wid ($Wid * 0.42) $Rot) -Color $rice -Outline $L -Round 5 -Shade 0.5 -Mottle 0.06 -MottleScale 3
    if ($Gunkan) {
        Art-Fill (P-RoundRect $X ($Y + $Lift * 0.5) ($Len - 2) $Wid ($Wid * 0.42) $Rot) -Color $nori -Outline $L -Round 4 -Shade 0.4
        Art-Fill (P-RoundRect $X ($Y - $Lift * 0.5) ($Len - 5) ($Wid - 4) ($Wid * 0.4) $Rot) -Color $Top -Outline 1.2 -Round 2 -Shade 0.5 -Spec 0.3 -Mottle 0.14 -MottleScale 2.5
        return
    }
    Art-Fill (P-RoundRect $X ($Y - $Lift * 0.5) ($Len + 3) ($Wid - 1) ($Wid * 0.45) $Rot) -Color $Top -Outline $L -Round 5 -Shade 0.55 -Dome 0.25 -Spec 0.18 -As _top
    if ($Edge) { $c = R2 $X ($Y - $Lift * 0.5) 0 (- $Wid / 2 + 2) $Rot; Art-Fill (P-RoundRect $c[0] $c[1] ($Len + 3) 3.4 1 $Rot) -Color $Edge -Shade 0 -Opacity 0.85 -Clip _top }
    if ($Stripes -gt 0) { Stripes $X ($Y - $Lift * 0.5) ($Len + 3) ($Wid - 1) $Rot $Stripes $StripeColor _top 3 }
    if ($Band) { Art-Fill (P-RoundRect $X $Y 6.5 ($Wid + $Lift + 2) 1.5 $Rot) -Color $Band -Outline 1 -Round 2 -Shade 0.3 }
}
function Food-Leaf([double]$X, [double]$Y, [double]$Rx = 13, [double]$Ry = 7, [double]$Rot = 0, [string]$Color = '#4c7742') {
    Art-Fill (P-Almond $X $Y $Rx $Ry 1 $Rot) -Color $Color -Outline $L -Round 3 -Shade 0.45 -As _leaf
    $a = R2 $X $Y (- $Rx * 0.8) 0 $Rot; $b = R2 $X $Y ($Rx * 0.8) 0 $Rot
    Art-Fill (P-Line @($a[0], $a[1], $b[0], $b[1])) -Stroke 1.1 -Color (Art-Tone $Color 0.55) -Shade 0 -Opacity 0.8 -Clip _leaf
}
function Food-Lemon([double]$X, [double]$Y, [double]$R = 10, [double]$Rot = 0) {
    Art-Fill (P-Almond $X $Y $R ($R * 0.62) 1 $Rot) -Color $lemon -Outline $L -Round 3 -Shade 0.45
    $c = R2 $X $Y 0 ($R * 0.1) $Rot
    Art-Fill (P-Almond $c[0] $c[1] ($R * 0.7) ($R * 0.34) 1 $Rot) -Color '#f0e6a6' -Shade 0
}
function Food-Mound([double]$X, [double]$Y, [double]$R, [string]$Color, [int]$Seed = 3, [double]$Squash = 0.8) {
    Art-Lobes -X $X -Y $Y -R $R -Count 5 -LobeSize 0.5 -SquashY $Squash -Seed $Seed -Color $Color -Outline $L -Style @{ Shade = 0.5; Round = ($R * 0.4) }
}
function Food-Roe([double]$X, [double]$Y, [double]$R = 7, [int]$Seed = 4) {
    Art-Lobes -X $X -Y $Y -R $R -Count 7 -LobeSize 0.42 -Spread 0.7 -Seed $Seed -Color $roe -Outline 1.3 -Style @{ Shade = 0.6; Round = 2; Spec = 0.5; Cel = 0 }
}
# A lump of fried batter: several blobs fused; -Tail adds the red tail of a prawn at the far end.
function Food-Fried {
    param([double]$X1, [double]$Y1, [double]$X2, [double]$Y2, [double]$R1 = 9, [double]$R2 = 6, [int]$N = 5, [string]$Color = '#d9aa52', [int]$Seed = 1, [switch]$Tail, [double]$Wobble = 0.22)
    $dx = $X2 - $X1; $dy = $Y2 - $Y1; $len = [Math]::Sqrt($dx * $dx + $dy * $dy); if ($len -lt 0.01) { $len = 1 }
    $ux = $dx / $len; $uy = $dy / $len
    if ($Tail) {
        $tx = $X2 + $ux * $R2 * 0.6; $ty = $Y2 + $uy * $R2 * 0.6; $ang = [Math]::Atan2($uy, $ux) * 180 / [Math]::PI
        Art-Fill @((P-Drop $tx $ty 11 7 ($ang - 24)), (P-Drop $tx $ty 11 7 ($ang + 24))) -Color '#cf5a36' -Outline $L -Round 2 -Shade 0.4
    }
    $ps = @()
    for ($i = 0; $i -lt $N; $i++) {
        $t = if ($N -gt 1) { $i / ($N - 1.0) } else { 0 }; $r = $R1 + ($R2 - $R1) * $t
        $ps += P-Blob ($X1 + $dx * $t) ($Y1 + $dy * $t) $r ($r * 0.92) ($Seed * 37 + $i * 50) $Wobble 6 ($Seed * 10 + $i)
    }
    Art-Fill $ps -Color $Color -Outline $L -Round 4 -Shade 0.6 -Dome 0.3 -Mottle 0.13 -MottleScale 3 -Seed $Seed -As _fried
    Art-Scatter -In _fried -Kind Spot -Count ([int]($N * 2.5)) -Size 0.9, 1.8 -Color (Art-Tone $Color 1.3) -Opacity 0.7 -Seed ($Seed + 5)
    Art-Scatter -In _fried -Kind Spot -Count ([int]($N * 1.5)) -Size 0.8, 1.5 -Color (Art-Tone $Color 0.55) -Opacity 0.6 -Seed ($Seed + 9)
}
function Food-Chopsticks([double]$X1, [double]$Y1, [double]$X2, [double]$Y2, [string]$Color = '#6b4630') {
    Art-Fill (P-Tube @($X1, $Y1, $X2, $Y2) @(3.4, 2.2)) -Color $Color -Outline $L -Round 1.2 -Shade 0.4
    Art-Fill (P-Tube @(($X1 + 5), ($Y1 + 3), ($X2 + 2), ($Y2 + 5)) @(3.4, 2.2)) -Color $Color -Outline $L -Round 1.2 -Shade 0.4
}
# Head, backbone, ribs and tail of a fish from (X1,Y1) = snout to (X2,Y2) = tail tip.
function Food-Frame {
    param([double]$X1, [double]$Y1, [double]$X2, [double]$Y2, [string]$Bone = '#e6dfc9', [string]$Head = '#8c9faa', [string]$Fin = '#6f8591', [string]$Meat, [double]$Rib = 15, [switch]$Charred)
    $dx = $X2 - $X1; $dy = $Y2 - $Y1; $len = [Math]::Sqrt($dx * $dx + $dy * $dy); $ux = $dx / $len; $uy = $dy / $len; $nx = - $uy; $ny = $ux
    $ang = [Math]::Atan2($uy, $ux) * 180 / [Math]::PI
    $hx = $X1 + $ux * $len * 0.14; $hy = $Y1 + $uy * $len * 0.14          # centre of the head
    $sx = $X1 + $ux * $len * 0.26; $sy = $Y1 + $uy * $len * 0.26          # spine starts
    $ex = $X1 + $ux * $len * 0.80; $ey = $Y1 + $uy * $len * 0.80          # spine ends
    # tail fin
    $t1 = R2 $X2 $Y2 3 (- $Rib * 0.95) $ang; $t2 = R2 $X2 $Y2 -6 0 $ang; $t3 = R2 $X2 $Y2 3 ($Rib * 0.95) $ang; $t0 = R2 $ex $ey -3 0 $ang
    Art-Fill (P-Curve @($t0[0], $t0[1], $t1[0], $t1[1], $t2[0], $t2[1], $t3[0], $t3[1]) 0.25) -Color $Fin -Outline $L -Round 2 -Shade 0.4 -As _tail
    Stripes (($ex + $X2) / 2) (($ey + $Y2) / 2) ($Rib * 2) ($len * 0.2) ($ang + 90) 4 (Art-Tone $Fin 0.6) _tail 0 1 0.6
    # scraps of meat left on the bone
    if ($Meat) {
        $mx = ($sx + $ex) / 2; $my = ($sy + $ey) / 2
        Art-Fill (P-Blob $mx $my ($len * 0.25) ($Rib * 0.62) $ang 0.2 7 12) -Color $Meat -Outline 1.2 -OutlineOpacity 0.7 -Round 3 -Shade 0.35 -Ragged 0.25 -RaggedScale 4 -Mottle 0.1 -MottleScale 4
    }
    # ribs
    $ribs = @(); $n = 7
    for ($i = 0; $i -lt $n; $i++) {
        $t = $i / ($n - 1.0); $bx = $sx + ($ex - $sx) * (0.04 + 0.86 * $t); $by = $sy + ($ey - $sy) * (0.04 + 0.86 * $t)
        $rl = $Rib * (1 - 0.55 * $t) * $(if ($i -eq 0) { 0.85 } else { 1 })
        foreach ($s in -1, 1) {
            $ribs += P-Line @($bx, $by, ($bx + $nx * $s * $rl * 0.6 + $ux * $rl * 0.12), ($by + $ny * $s * $rl * 0.6 + $uy * $rl * 0.12), ($bx + $nx * $s * $rl + $ux * $rl * 0.5), ($by + $ny * $s * $rl + $uy * $rl * 0.5))
        }
    }
    Art-Fill $ribs -Stroke 2.3 -Color $Bone -Outline 1.3 -Shade 0.2 -Round 1
    Art-Fill (P-Line @($sx, $sy, $ex, $ey)) -Stroke 4.2 -Color $Bone -Outline 1.3 -Shade 0.3 -Round 1.5
    # head
    $h = @(); foreach ($p in @(@(-0.14, 0), @(-0.06, -0.62), @(0.1, -0.86), @(0.16, -0.3), @(0.14, 0.35), @(0.1, 0.86), @(-0.04, 0.5))) { $q = R2 $hx $hy ($p[0] * $len) ($p[1] * $Rib) $ang; $h += $q[0]; $h += $q[1] }
    Art-Fill (P-Curve $h 0.45) -Color $Head -Outline $L -Round 5 -Shade 0.55 -Dome 0.3 -Spec 0.15 -As _head
    $g1 = R2 $hx $hy ($len * 0.07) (- $Rib * 0.7) $ang; $g2 = R2 $hx $hy ($len * 0.035) 0 $ang; $g3 = R2 $hx $hy ($len * 0.07) ($Rib * 0.7) $ang
    Art-Fill (P-Line @($g1[0], $g1[1], $g2[0], $g2[1], $g3[0], $g3[1])) -Stroke 1.3 -Color (Art-Tone $Head 0.45) -Shade 0 -Opacity 0.8 -Clip _head
    $e = R2 $hx $hy (- $len * 0.02) (- $Rib * 0.28) $ang
    Art-Fill (P-Ellipse $e[0] $e[1] 4.2) -Color '#e9e4d2' -Outline 1.2 -Shade 0.2 -Round 2
    Art-Fill (P-Ellipse ($e[0] + 0.3) ($e[1] + 0.3) 1.9) -Color '#16161a' -Shade 0
    $m1 = R2 $hx $hy (- $len * 0.13) ($Rib * 0.12) $ang; $m2 = R2 $hx $hy (- $len * 0.03) ($Rib * 0.34) $ang
    Art-Fill (P-Line @($m1[0], $m1[1], $m2[0], $m2[1])) -Stroke 1.3 -Color (Art-Tone $Head 0.4) -Shade 0 -Opacity 0.85 -Clip _head
}

# ================================================================ the dishes
$dishes = [ordered]@{}

$dishes.Nigiri = {
    New-Dish 11
    # a wooden geta: two feet and a board
    Art-Fill @((P-RoundRect 29 104 14 16 2), (P-RoundRect 99 104 14 16 2)) -Color (Art-Tone $woodDark 0.8) -Outline $L -Round 2 -Shade 0.3
    Ware-Rect -X 64 -Y 60 -W 110 -H 82 -Rad 5 -Color $wood -Lip 7 -Mottle 0.07
    foreach ($y in 34, 52, 77, 92) { Art-Crease -Points @(10, ($y + 1), 50, ($y - 1), 90, ($y + 1), 118, $y) -Width 0.5, 1.1, 0.5 -Opacity 0.22 -Clip well }
    Food-Leaf 97 37 15 9 -30 $shiso
    Food-Mound 99 36 8 $ginger 6
    Food-Nigiri -X 36 -Y 42 -Len 38 -Wid 19 -Rot -18 -Top $tuna -Stripes 3 -StripeColor '#d98a80'
    Food-Nigiri -X 62 -Y 62 -Len 38 -Wid 19 -Rot -18 -Top $salmon -Stripes 4
    Food-Nigiri -X 88 -Y 82 -Len 38 -Wid 19 -Rot -18 -Top $whitef -Edge '#c98d86'
    Food-Mound 26 82 7 $wasabi 8
    End-Dish 'Nigiri'
}

$dishes.SashimiPlatter = {
    New-Dish 12
    Ware-Round -X 64 -Y 61 -Rx 55 -Ry 47 -Color $celadon -Rim 8 -Well (Art-Tone $celadon 1.08)
    Food-Leaf 100 54 16 11 70 $shiso
    Food-Mound 101 60 9 $daikon 5
    Food-Row -X 30 -Y 40 -N 5 -Step 11 -Color $tuna -Stripes 2 -StripeColor '#d98a80' -W 24 -H 14
    Food-Row -X 22 -Y 62 -N 6 -Step 11 -Color $salmon -Stripes 3 -W 24 -H 14
    Food-Row -X 34 -Y 84 -N 5 -Step 11 -Color $whitef -Edge '#c98d86' -W 22 -H 14
    Food-Mound 97 84 6 $wasabi 8
    End-Dish 'SashimiPlatter'
}

$dishes.GrilledFish = {
    New-Dish 13
    Ware-Rect -X 64 -Y 63 -W 110 -H 78 -Rad 7 -Color $slate -Rim 7 -Well (Art-Tone $slate 1.25) -Lip 6
    Food-Leaf 62 62 42 22 -4 '#5a7d48'
    # the fish, head to the left
    Art-Fill (P-Poly @(92, 60, 115, 43, 109, 61, 116, 81)) -Color '#5c3d24' -Outline $L -Round 2 -Shade 0.4
    Art-Fill (P-Poly @(47, 46, 62, 32, 80, 40, 84, 50)) -Color '#5c3d24' -Outline $L -Round 2 -Shade 0.4
    Art-Fill (P-Curve @(15, 61, 27, 49, 51, 42, 75, 45, 93, 56, 99, 61, 93, 67, 75, 79, 51, 82, 27, 73) 0.5) -Color '#bd8842' -Shadow '#633a1c' -Outline $L -Round 10 -Dome 0.45 -Shade 0.6 `
        -Grad 0.45 -GradAngle 270 -Grad2 '#5b3519' -Mottle 0.12 -MottleScale 5 -As fish
    Art-Scatter -In fish -Kind Spot -Count 16 -Size 1.2, 3 -Color '#2e1c10' -Opacity 0.6 -Seed 3
    foreach ($x in 49, 62, 75) {
        Art-Fill (P-Tube @(($x + 5), 50, $x, 62, ($x - 4), 74) @(1.5, 4.6, 1.5)) -Color '#ecdcb6' -Outline 1.2 -Shade 0.2 -Round 1 -Clip fish
    }
    Art-Crease -Points @(39, 49, 34, 61, 38, 75) -Width 0.8, 2.2, 0.8 -Opacity 0.7 -Clip fish
    Art-Fill (P-Ellipse 27 58 4.4) -Color '#ebe6d4' -Outline 1.2 -Shade 0.2 -Round 2
    Art-Fill (P-Ellipse 27.3 58.3 2) -Color '#16161a' -Shade 0
    Art-Crease -Points @(16, 63, 22, 66, 29, 67) -Width 0.6, 1.4, 0.6 -Opacity 0.8 -Clip fish
    Food-Lemon 98 88 12 -20
    Food-Mound 27 90 8 $daikon 9
    End-Dish 'GrilledFish'
}

$dishes.FishStew = {
    New-Dish 14
    Ware-Bowl -X 64 -Y 52 -Rx 55 -Ry 40 -Depth 27 -Color $earth -Inside '#b76a34' -Rim 7 -Band '#5a3524'
    Art-Clip well {
        Art-Fill (P-Blob 60 50 30 18 0 0.2 6 4) -Color '#c98244' -Shade 0 -Opacity 0.6 -Feather 3
    }
    Food-Slice -X 44 -Y 46 -W 26 -H 17 -Rot -15 -Color '#efe4cf' -Edge '#8c9faa' -Rad 5
    Food-Slice -X 80 -Y 60 -W 26 -H 17 -Rot 20 -Color '#efe4cf' -Edge '#8c9faa' -Rad 5
    Food-Slice -X 72 -Y 37 -W 18 -H 13 -Rot 5 -Color '#e3cf8f' -Rad 5
    Art-Fill @((P-Ellipse 56 66 8 7), (P-Ellipse 92 43 7 6), (P-Ellipse 30 58 6.5 5.5)) -Color $carrot -Outline $L -Round 3 -Shade 0.5
    Food-Leaf 66 52 9 5 40 $scallion
    Food-Leaf 40 66 8 4.5 -20 $scallion
    Food-Leaf 94 56 7 4 100 $scallion
    Art-Highlight -X 38 -Y 34 -Rx 9 -Ry 2 -Angle -18 -Opacity 0.35 -Clip well
    End-Dish 'FishStew'
}

$dishes.Tempura = {
    New-Dish 15
    # a woven tray with a sheet of paper
    Ware-Rect -X 64 -Y 62 -W 110 -H 84 -Rad 8 -Color '#a8824e' -Rim 7 -Well '#8f6c40' -Lip 6
    Art-Net -In well -Cell 7 -Angle 45 -Color '#5e4426'
    Art-Fill (P-Poly @(22, 70, 62, 27, 107, 52, 70, 99)) -Color '#ebe6d6' -Outline $L -Round 1 -Shade 0.15 -Grad 0.2 -GradAngle 45 -Grad2 '#c9c2ad'
    Art-Fill (P-Ellipse 42 84 12 9) -Color $shiso -Outline $L -Round 3 -Shade 0.4 -Ragged 0.15 -RaggedScale 3
    Art-Fill (P-Ellipse 42 84 9 6) -Color $batter -Shade 0.3 -Opacity 0.55 -Mottle 0.2 -MottleScale 2 -Feather 1
    Food-Fried -X1 40 -Y1 58 -X2 82 -Y2 35 -R1 10 -R2 6.5 -N 5 -Seed 2 -Tail
    Food-Fried -X1 49 -Y1 72 -X2 93 -Y2 53 -R1 10 -R2 6.5 -N 5 -Seed 4 -Tail
    Food-Fried -X1 60 -Y1 86 -X2 98 -Y2 72 -R1 10 -R2 6.5 -N 5 -Seed 7 -Tail
    # dipping sauce
    Art-Fill (P-Ellipse 30 38 13 11) -Color '#31404c' -Outline $L -Round 3 -Shade 0.4
    Art-Fill (P-Ellipse 30 38.5 9.5 7.6) -Color '#4a2a18' -Outline 1 -Shade 0 -As sauce
    Art-Highlight -X 27 -Y 36 -Rx 4 -Ry 1.2 -Opacity 0.4 -Clip sauce
    End-Dish 'Tempura'
}

$dishes.Karaage = {
    New-Dish 16
    Ware-Round -X 64 -Y 62 -Rx 55 -Ry 47 -Color '#3f5263' -Rim 9 -Well '#51677a'
    Art-Fill (P-Blob 52 60 36 28 20 0.2 9 5) -Color '#7da050' -Outline $L -Round 5 -Shade 0.45 -Mottle 0.08 -As lettuce
    Art-Crease -Points @(24, 70, 50, 60, 82, 42) -Width 0.6, 1.4, 0.6 -Opacity 0.35 -Clip lettuce
    $k = '#a66a2c'
    Food-Fried -X1 44 -Y1 44 -X2 50 -Y2 46 -R1 13 -R2 11 -N 2 -Color $k -Seed 3 -Wobble 0.16
    Food-Fried -X1 74 -Y1 44 -X2 80 -Y2 48 -R1 13 -R2 11 -N 2 -Color (Art-Tone $k 0.92) -Seed 5 -Wobble 0.16
    Food-Fried -X1 34 -Y1 66 -X2 40 -Y2 68 -R1 13 -R2 11 -N 2 -Color (Art-Tone $k 1.06) -Seed 8 -Wobble 0.16
    Food-Fried -X1 62 -Y1 62 -X2 68 -Y2 64 -R1 14 -R2 12 -N 2 -Color $k -Seed 11 -Wobble 0.16
    Food-Fried -X1 54 -Y1 82 -X2 60 -Y2 84 -R1 12 -R2 10 -N 2 -Color (Art-Tone $k 0.95) -Seed 14 -Wobble 0.16
    Food-Lemon 94 74 13 -55
    End-Dish 'Karaage'
}

$dishes.Chirashi = {
    New-Dish 17
    Ware-Bowl -X 64 -Y 52 -Rx 55 -Ry 41 -Depth 26 -Color $lacquer -RimColor $lacquerRed -Inside $rice -Rim 6 -Band $gold
    Food-Slice -X 40 -Y 42 -W 24 -H 15 -Rot -25 -Color $tuna -Stripes 2 -StripeColor '#d98a80'
    Food-Slice -X 52 -Y 60 -W 24 -H 15 -Rot 15 -Color $salmon -Stripes 3
    Food-Slice -X 84 -Y 64 -W 22 -H 14 -Rot -30 -Color $tuna -Stripes 2 -StripeColor '#d98a80'
    Food-Slice -X 70 -Y 36 -W 22 -H 13 -Rot 10 -Color $egg -Rad 3
    Food-Slice -X 30 -Y 60 -W 18 -H 12 -Rot 60 -Color $egg -Rad 3
    Food-Slice -X 92 -Y 44 -W 22 -H 13 -Rot 40 -Color $whitef -Edge '#c98d86'
    Art-Fill @((P-Ellipse 62 48 6.5 5.5), (P-Ellipse 72 74 6.5 5.5), (P-Ellipse 40 74 6 5)) -Color '#7fa55a' -Outline $L -Round 2 -Shade 0.4 -As cuc
    Art-Fill @((P-Ellipse 62 48 4 3.2), (P-Ellipse 72 74 4 3.2), (P-Ellipse 40 74 3.6 2.8)) -Color '#cfe0a8' -Shade 0
    Food-Roe 68 58 7 4
    End-Dish 'Chirashi'
}

$dishes.Omakase = {
    New-Dish 18
    Ware-Rect -X 64 -Y 61 -W 110 -H 92 -Rad 4 -Color $lacquer -Lip 6 -Ring $gold
    $xs = 30, 64, 98; $ys = 35, 61, 87
    Food-Nigiri -X $xs[0] -Y $ys[0] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top $tuna -Stripes 2 -StripeColor '#d98a80'
    Food-Nigiri -X $xs[1] -Y $ys[0] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top $salmon -Stripes 3
    Food-Nigiri -X $xs[2] -Y $ys[0] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top $whitef -Edge '#c98d86'
    Food-Nigiri -X $xs[0] -Y $ys[1] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top $egg -Band $nori
    Food-Nigiri -X $xs[1] -Y $ys[1] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top $shrimp -Stripes 4 -StripeColor '#f6e3d6'
    Food-Nigiri -X $xs[2] -Y $ys[1] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top $silver -Stripes 3 -StripeColor '#3d4c57'
    Food-Nigiri -X $xs[0] -Y $ys[2] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top $eel -Band $nori
    Food-Nigiri -X $xs[1] -Y $ys[2] -Len 26 -Wid 15 -Rot -12 -Lift 4 -Top '#efeadb'
    Food-Nigiri -X $xs[2] -Y $ys[2] -Len 24 -Wid 17 -Rot -12 -Lift 4 -Top $roe -Gunkan
    End-Dish 'Omakase'
}

$dishes.Hotpot = {
    New-Dish 19
    # an iron pot with two lugs
    Art-Fill @((P-RoundRect 16 62 16 22 4), (P-RoundRect 112 62 16 22 4)) -Color (Art-Tone $iron 0.85) -Outline $L -Round 3 -Shade 0.5
    Art-Fill @((P-Ellipse 64 67 49 47), (P-Ellipse 64 61 49 47)) -Color (Art-Tone $iron 0.7) -Outline $L -Round 3 -Shade 0.3 -Dome 0
    Art-Fill (P-Ellipse 64 61 49 47) -Color $iron -Outline 1.2 -Round 4 -Shade 0.55 -Dome 0.1 -Mottle 0.06
    Art-Fill (P-Ellipse 64 61.5 41.5 39.5) -Color '#c59a4c' -Shade 0 -Grad 0.4 -GradAngle 235 -Grad2 '#7c5a28' -Outline 1.3 -As well
    # napa leaves, fish, tofu, mushrooms, carrot
    Art-Fill (P-Blob 42 42 17 13 -30 0.2 7 3) -Color '#9dbb72' -Outline $L -Round 4 -Shade 0.45 -Clip well -As napa
    Art-Fill (P-Blob 43 43 9 5 -30 0.1 5 4) -Color '#e4e8c8' -Shade 0 -Clip napa
    Food-Row -X 62 -Y 38 -N 3 -Step 11 -DY 5 -W 20 -H 13 -Rot 125 -Color '#efd9c6' -Edge '#c96f5c'
    Art-Fill @((P-RoundRect 38 70 17 15 2.5 -10), (P-RoundRect 54 82 17 15 2.5 8)) -Color '#efe9d6' -Outline $L -Round 3 -Shade 0.45
    foreach ($m in @(@(82, 78), @(96, 62))) {
        Art-Fill (P-Ellipse $m[0] $m[1] 10 9) -Color '#7b5236' -Outline $L -Round 4 -Shade 0.55 -Dome 0.3 -As cap
        Art-Fill @((P-Line @(($m[0] - 5), ($m[1] - 4), ($m[0] + 5), ($m[1] + 4))), (P-Line @(($m[0] + 5), ($m[1] - 4), ($m[0] - 5), ($m[1] + 4)))) -Stroke 2 -Color '#e8dcc0' -Shade 0 -Clip cap
    }
    Art-Fill @((P-Ellipse 62 62 7 6.3), (P-Ellipse 76 60 6 5.4)) -Color $carrot -Outline $L -Round 3 -Shade 0.5
    Food-Leaf 28 58 9 5 70 $scallion
    Art-Highlight -X 34 -Y 86 -Rx 7 -Ry 1.6 -Angle 30 -Opacity 0.3 -Clip well
    End-Dish 'Hotpot'
}

$dishes.PickledFish = {
    New-Dish 20
    Ware-Bowl -X 64 -Y 56 -Rx 55 -Ry 43 -Depth 18 -Color '#46584a' -RimColor '#6f8468' -Inside '#bfa25c' -Rim 8
    # onion rings in the brine
    Art-Fill @((P-Ring 36 66 10 6.5), (P-Ring 92 44 9 5.8)) -Color '#f0e8d8' -Outline 1.2 -Shade 0.2 -Round 1.5
    # three pieces of fish, silver skin up
    foreach ($f in @(@(50, 44, -18), @(66, 58, -18), @(82, 72, -18))) {
        Art-Fill (P-RoundRect $f[0] ($f[1] + 3) 40 15 6 $f[2]) -Color '#e9dcc8' -Outline $L -Round 4 -Shade 0.4
        Art-Fill (P-RoundRect $f[0] ($f[1] - 1) 40 13 6 $f[2]) -Color '#7f96a6' -Shadow '#3d4d5c' -Outline $L -Round 5 -Shade 0.6 -Dome 0.3 -Spec 0.35 -As skin
        Stripes $f[0] ($f[1] - 1) 40 13 $f[2] 5 '#2f3d4a' skin 3 1.6 0.7
    }
    Art-Fill @((P-Ellipse 36 44 3.4), (P-Ellipse 98 66 3.4), (P-Ellipse 56 80 3)) -Color '#b23a2c' -Outline 1.1 -Shade 0.4 -Round 1.5
    Food-Leaf 100 56 8 4 60 '#55713f'
    End-Dish 'PickledFish'
}

$dishes.PressedCake = {
    New-Dish 21
    # a wooden stand
    Art-Fill @((P-Ellipse 64 110 55 12), (P-Ellipse 64 105 55 12)) -Color (Art-Tone $woodDark 0.7) -Outline $L -Round 2 -Shade 0.3 -Dome 0
    Art-Fill (P-Ellipse 64 105 55 12) -Color $woodDark -Outline 1.2 -Round 3 -Shade 0.4 -Dome 0.1 -Mottle 0.07
    # tiers, bottom up: rice sides with a band of fish through the middle and a top of fish
    $tiers = @(@(84, 45, 12, 21, $tuna), @(57, 33, 9.5, 19, $salmon), @(33, 21, 7, 17, '#efe6d2'))
    foreach ($t in $tiers) {
        $y = $t[0]; $rx = $t[1]; $ry = $t[2]; $h = $t[3]
        $side = @((P-Ellipse 64 ($y + $h) $rx $ry), (P-RoundRect 64 ($y + $h / 2) ($rx * 2) $h 0), (P-Ellipse 64 $y $rx $ry))
        Art-Fill $side -Color $rice -Shadow '#9d927a' -Outline $L -Round 9 -Shade 0.7 -Dome 0.1 -Mottle 0.05 -MottleScale 3 -As tier
        Art-Fill (P-Arc 64 ($y + $h * 0.55) $rx $ry 0 180) -Stroke 3.6 -Color $t[4] -Shade 0 -Clip tier
        Art-Fill (P-Arc 64 ($y + $h * 0.55 + 2.4) $rx $ry 0 180) -Stroke 1.2 -Color $nori -Shade 0 -Opacity 0.6 -Clip tier
        Art-Fill (P-Ellipse 64 $y ($rx - 0.5) ($ry - 0.5)) -Color $t[4] -Outline 1.3 -Round 3 -Shade 0.4 -Spec 0.15 -Dome 0.1
    }
    Food-Leaf 51 30 11 5 -150 $shiso
    Food-Leaf 77 30 11 5 -30 $shiso
    Food-Roe 64 30 8 6
    End-Dish 'PressedCake'
}

$dishes.RicePorridge = {
    New-Dish 22
    Ware-Bowl -X 62 -Y 56 -Rx 53 -Ry 40 -Depth 26 -Color '#c9cfcf' -RimColor '#e4e4da' -Inside '#ebe5d0' -Rim 6 -Band '#3f5f85'
    Art-Clip well {
        Art-Fill @((P-Blob 46 48 14 8 10 0.2 5 3), (P-Blob 80 62 15 8 -20 0.2 5 5), (P-Blob 60 70 12 6 0 0.2 5 7)) -Color '#f6f1e2' -Shade 0.3 -Round 4 -Opacity 0.8
        Art-Scatter -In well -Kind Spot -Count 12 -Size 1.2, 2.4 -Color '#c9c0a2' -Opacity 0.7 -Seed 4
    }
    # the pickle and a pinch of scallion
    Art-Fill (P-Blob 60 54 10 9 0 0.12 6 3) -Color '#a8342e' -Outline $L -Round 5 -Shade 0.6 -Dome 0.4 -Spec 0.35
    Food-Leaf 80 44 6 3 30 $scallion
    Food-Leaf 40 64 6 3 -50 $scallion
    Food-Leaf 74 72 5 2.6 80 $scallion
    # a spoon resting in it
    Art-Fill (P-Tube @(84, 44, 102, 28, 117, 15) @(6, 6, 7)) -Color '#e0ddd0' -Outline $L -Round 2.5 -Shade 0.5
    Art-Fill (P-Ellipse 82 47 10 8 -42) -Color '#e0ddd0' -Outline $L -Round 3 -Shade 0.5
    Art-Fill (P-Ellipse 82 47.5 6.6 5 -42) -Color '#ebe5d0' -Outline 0.9 -OutlineOpacity 0.5 -Shade 0
    End-Dish 'RicePorridge'
}

$dishes.StaffMeal = {
    New-Dish 23
    Ware-Bowl -X 62 -Y 60 -Rx 53 -Ry 41 -Depth 20 -Color '#6f777c' -RimColor $steel -Inside '#3f464b' -Rim 7
    # pale fried rice heaped in a dark tin bowl, so that every scrap on it shows
    Art-Lobes -X 62 -Y 58 -R 35 -Count 8 -LobeSize 0.4 -SquashY 0.76 -Seed 4 -Color '#ecdcaa' -Outline $L -As heap -Style @{ Shade = 0.5; Round = 12; Dome = 0.4; Mottle = 0.04; MottleScale = 3; Shadow = '#b08c50' }
    Art-Scatter -In heap -Kind Spot -Count 30 -Size 1, 1.8 -Color '#fdf6dc' -Opacity 0.9 -Seed 6
    Art-Scatter -In heap -Kind Spot -Count 12 -Size 0.9, 1.5 -Color '#b8935a' -Opacity 0.6 -Seed 9
    # scrambled egg, trimmings of two fish, carrot, scallion
    Art-Fill @((P-Blob 40 58 7.5 5.5 20 0.25 5 3), (P-Blob 74 74 7.5 5.5 -30 0.25 5 5), (P-Blob 86 52 6.5 5 60 0.25 5 7)) -Color '#f2c53a' -Outline 1.3 -Round 3 -Shade 0.4
    Food-Slice -X 52 -Y 46 -W 18 -H 12 -Rot -20 -Color '#e27650' -Rad 4 -Stripes 2
    Food-Slice -X 74 -Y 56 -W 18 -H 12 -Rot 30 -Color '#e27650' -Rad 4 -Stripes 2
    Food-Slice -X 56 -Y 70 -W 16 -H 11 -Rot 10 -Color '#f3e6d6' -Rad 4 -Edge '#8c9faa'
    Art-Fill @((P-RoundRect 68 40 6 6 1.5 20), (P-RoundRect 40 72 6 6 1.5 -15), (P-RoundRect 88 66 6 6 1.5 40)) -Color $carrot -Outline 1.2 -Round 1.5 -Shade 0.4
    Food-Leaf 64 60 6.5 3.4 20 '#5fa044'
    Food-Leaf 38 46 6.5 3.4 -40 '#5fa044'
    Food-Leaf 84 78 6.5 3.4 70 '#5fa044'
    Food-Chopsticks 110 22 70 74
    End-Dish 'StaffMeal'
}

$dishes.FishScraps = {
    New-Dish 24
    # a heap of trimmings: belly ends, a strip of skin, scraped meat
    Art-Fill (P-Blob 40 80 30 17 -15 0.22 7 3) -Color '#d99a86' -Outline $L -Round 6 -Shade 0.55 -Ragged 0.12 -RaggedScale 5 -Mottle 0.08 -As s1
    Stripes 40 80 60 34 -15 4 '#f1d6c8' s1 5 1.4 0.6
    Art-Fill (P-Blob 88 82 28 16 20 0.22 7 5) -Color $tuna -Outline $L -Round 6 -Shade 0.55 -Ragged 0.12 -RaggedScale 5 -Mottle 0.08 -As s2
    Stripes 88 82 56 32 20 3 '#d98a80' s2 5 1.4 0.55
    Art-Fill (P-Tube @(22, 52, 44, 38, 70, 44, 92, 34) @(9, 13, 12, 7)) -Color $silver -Shadow '#3f4d59' -Outline $L -Round 4 -Shade 0.6 -Spec 0.35 -As skin
    Stripes 56 42 76 30 -8 7 '#34424e' skin 4 1.5 0.6
    Art-Fill (P-Blob 66 62 27 16 5 0.24 7 8) -Color $salmon -Outline $L -Round 6 -Shade 0.55 -Ragged 0.12 -RaggedScale 5 -Mottle 0.08 -As s3
    Stripes 66 62 54 32 5 4 '#f4d9c4' s3 5 1.4 0.6
    Art-Fill (P-Blob 100 56 14 10 -30 0.24 6 9) -Color '#e6cdbb' -Outline $L -Round 4 -Shade 0.5 -Ragged 0.1 -RaggedScale 4
    Art-Fill (P-Blob 26 66 11 8 30 0.24 6 10) -Color $tuna -Outline $L -Round 4 -Shade 0.5 -Ragged 0.1 -RaggedScale 4
    End-Dish 'FishScraps'
}

$dishes.FishFrame = {
    New-Dish 25
    Food-Frame -X1 9 -Y1 85 -X2 106 -Y2 44 -Rib 21 -Bone '#e8e1cb' -Head '#8799a5' -Fin '#6d838f' -Meat '#c9756a'
    End-Dish 'FishFrame'
}

$dishes.GrilledFrame = {
    New-Dish 26
    Ware-Rect -X 64 -Y 62 -W 108 -H 76 -Rad 10 -Color '#cfc9b4' -Rim 8 -Well '#dedac8' -Lip 6 -Rot -4
    Art-Scatter -In well -Kind Spot -Count 14 -Size 0.8, 1.6 -Color '#6a7f93' -Opacity 0.5 -Seed 3
    Food-Frame -X1 18 -Y1 74 -X2 108 -Y2 50 -Rib 17 -Bone '#c9a25c' -Head '#9a6a34' -Fin '#6b4526' -Meat '#8a5528'
    Art-Scatter -In well -Kind Spot -Count 8 -Size 0.7, 1.3 -Color '#f4f0e2' -Opacity 0.9 -Seed 12
    Food-Lemon 96 86 10 -15
    End-Dish 'GrilledFrame'
}

# ---------------------------------------------------------------- the seven leviathan dishes
$dishes.SignatureWhale = {
    New-Dish 31
    # Devil Whale: dark flesh fanned like a pair of flukes on black lacquer, round a drop of its fat
    Ware-Round -X 64 -Y 61 -Rx 55 -Ry 48 -Color $lacquer -Rim 10 -Well '#3d3b44' -Ring $gold
    $c = '#8c2f3b'
    foreach ($s in -1, 1) {
        for ($i = 0; $i -lt 4; $i++) {
            $a = -90 + $s * (22 + $i * 21); $r = 25
            $x = 64 + $r * [Math]::Cos($a * [Math]::PI / 180) * 1.12; $y = 76 + $r * [Math]::Sin($a * [Math]::PI / 180)
            Food-Slice -X $x -Y $y -W 32 -H 13 -Rot $a -Color (Art-Tone $c (1 + 0.07 * $i)) -Stripes 3 -StripeColor '#d08f8c' -Edge '#3a161e' -Spec 0.3
        }
    }
    Art-Fill (P-Drop 64 70 20 15 90) -Color '#e3bf62' -Outline $L -Round 6 -Shade 0.6 -Dome 0.5 -Spec 0.7 -SpecPower 18
    Art-Highlight -X 61 -Y 82 -Rx 3 -Ry 1.5 -Opacity 0.8
    End-Dish 'SignatureWhale'
}

$dishes.SignatureFeeder = {
    New-Dish 32
    # the Feeder: thick slices of its purple flesh leaning in a row, and under them a brushed crescent of the sauce
    # made of everything it ate, with a bead of each thing in it
    Ware-Round -X 64 -Y 61 -Rx 55 -Ry 48 -Color '#55504c' -Rim 9 -Well '#6a6560' -Ring $gold
    Art-Fill (P-Arc 64 56 35 31 22 136) -Stroke 12 -Color '#cf8a2c' -Shadow '#8a4c14' -Outline 1.4 -Round 4 -Shade 0.45 -Dome 0 -Spec 0.5 -SpecPower 14 -As sauce
    Art-Fill (P-Arc 64 56 35 31 40 60) -Stroke 2 -Color '#ffe2a0' -Shade 0 -Opacity 0.45 -Feather 0.8 -Clip sauce
    $cols = $carrot, '#86b25a', '#f1e6c4', '#b3423c', '#86b25a', $carrot, '#f1e6c4'
    for ($i = 0; $i -lt 7; $i++) {
        $a = (34 + $i * 18.5) * [Math]::PI / 180; $rr = 1 + 0.06 * (($i % 2) * 2 - 1)
        Art-Fill (P-Ellipse (64 + 35 * $rr * [Math]::Cos($a)) (56 + 31 * $rr * [Math]::Sin($a)) 2.9 2.5) -Color $cols[$i] -Outline 1 -Shade 0.4 -Round 1.5 -Spec 0.3
    }
    $c = '#9159a3'
    for ($i = 0; $i -lt 6; $i++) {
        Food-Slice -X (33 + $i * 12.6) -Y (50 - [Math]::Abs($i - 2.5) * 1.2) -W 33 -H 15 -Rot (100 + $i * 3.5) -Color (Art-Tone $c (0.9 + 0.04 * $i)) -Stripes 3 -StripeColor '#dcc0e2' -Edge '#42244e' -Spec 0.3
    }
    End-Dish 'SignatureFeeder'
}

$dishes.SignatureDriller = {
    New-Dish 33
    # the Driller: pale flesh cut thin and laid as one spiral winding in like a bore hole, green oil in the groove,
    # one amber bead where the bit would be
    Ware-Rect -X 64 -Y 61 -W 108 -H 96 -Rad 20 -Color '#6b7074' -Rim 8 -Well '#33383d' -Lip 6 -Ring $gold
    $pts = @(); $in = @(); $n = 22
    for ($i = 0; $i -le $n; $i++) {
        $a = (-205 + $i * 30) * [Math]::PI / 180; $r = 37.5 - $i * 1.36
        $pts += (64 + $r * [Math]::Cos($a) * 1.06); $pts += (62 + $r * [Math]::Sin($a) * 0.93)
        $in += (64 + ($r - 2.6) * [Math]::Cos($a) * 1.06); $in += (62 + ($r - 2.6) * [Math]::Sin($a) * 0.93)
    }
    Art-Fill (P-Tube $pts @(10.5, 10, 9.5, 8.5, 7)) -Color '#e9e6dc' -Shadow '#8d98a2' -Outline 1.5 -Round 4 -Shade 0.45 -Dome 0 -Spec 0.2 -As spiral
    Art-Fill (P-Line $in) -Stroke 2.4 -Color '#7f8c98' -Shade 0 -Opacity 0.4 -Feather 0.8 -Clip spiral
    # the cuts between the slices, each a little askew
    $cut = @()
    for ($i = 0; $i -lt 44; $i++) {
        $d = -205 + $i * 15 + 6; $r = 37.5 - ($i * 15 + 6) / 30 * 1.36
        $a0 = ($d - 5) * [Math]::PI / 180; $a1 = ($d + 5) * [Math]::PI / 180
        $cut += P-Line @((64 + ($r - 6) * [Math]::Cos($a0) * 1.06), (62 + ($r - 6) * [Math]::Sin($a0) * 0.93), (64 + ($r + 6) * [Math]::Cos($a1) * 1.06), (62 + ($r + 6) * [Math]::Sin($a1) * 0.93))
    }
    Art-Fill $cut -Stroke 1.1 -Color '#6f7a86' -Shade 0 -Opacity 0.75 -Clip spiral
    # green oil: beads in the groove and at the corners
    $oil = @()
    for ($i = 0; $i -lt 8; $i++) {
        $d = -160 + $i * 62; $r = 37.5 - ($d + 205) / 30 * 1.36 - 8.1; if ($r -lt 9) { continue }
        $a = $d * [Math]::PI / 180; $oil += P-Ellipse (64 + $r * [Math]::Cos($a) * 1.06) (62 + $r * [Math]::Sin($a) * 0.93) 2.1 1.8
    }
    $oil += (P-Ellipse 25 30 3.2 2.7); $oil += (P-Ellipse 103 94 3.2 2.7); $oil += (P-Ellipse 104 30 2.6 2.2); $oil += (P-Ellipse 24 93 2.6 2.2)
    Art-Fill $oil -Color '#8fb53e' -Outline 0.9 -Shade 0.4 -Round 1.5 -Spec 0.5
    Art-Fill (P-Ellipse 64 62 7.6 7) -Color '#d98f24' -Outline $L -Round 5 -Shade 0.6 -Dome 0.6 -Spec 0.8 -SpecPower 16
    Art-Highlight -X 62 -Y 59 -Rx 2.6 -Ry 1.4 -Opacity 0.8
    End-Dish 'SignatureDriller'
}

$dishes.SignatureEnvoy = {
    New-Dish 34
    # the King of Herrings: almost clear flesh laid like a red-tipped crest round a pearl
    Ware-Round -X 64 -Y 61 -Rx 55 -Ry 48 -Color '#2f4763' -Rim 9 -Well '#3c5876' -Ring $gold
    for ($i = 0; $i -lt 7; $i++) {
        $a = -90 + ($i - 3) * 27; $ar = $a * [Math]::PI / 180
        $bx = 64 + 12 * [Math]::Cos($ar); $by = 86 + 10 * [Math]::Sin($ar)
        $tx = 64 + 53 * [Math]::Cos($ar); $ty = 86 + 55 * [Math]::Sin($ar)
        Art-Fill (P-Tube @($bx, $by, (($bx + $tx) / 2), (($by + $ty) / 2), $tx, $ty) @(8, 13, 3)) -Color '#c7d6da' -Shadow '#7d97a6' -Outline 1.4 -Round 4 -Shade 0.5 -Spec 0.4 -Opacity 0.95 -As ray
        Art-Fill (P-Ellipse $tx $ty 9 9) -Color '#c2463c' -Shade 0 -Feather 3 -Clip ray
        Art-Fill (P-Line @($bx, $by, $tx, $ty)) -Stroke 1 -Color '#f2f7f6' -Shade 0 -Opacity 0.6 -Clip ray
    }
    Art-Fill (P-Ellipse 64 88 10 9.4) -Color '#ece6dc' -Shadow '#9a94a4' -Outline $L -Round 6 -Shade 0.6 -Dome 0.6 -Spec 0.7 -SpecPower 14
    Art-Highlight -X 61 -Y 85 -Rx 3 -Ry 1.6 -Opacity 0.9
    End-Dish 'SignatureEnvoy'
}

$dishes.SignatureCrab = {
    New-Dish 35
    # the Beachcomber: the white meat of the great claw piled back into its shell
    Ware-Round -X 64 -Y 62 -Rx 55 -Ry 47 -Color $lacquer -Rim 9 -Well '#36343b' -Ring $gold
    $sh = '#c2502c'
    # the two fingers of the claw
    Art-Fill (P-Tube @(66, 46, 88, 34, 107, 40, 111, 56) @(17, 15, 10, 2)) -Color $sh -Shadow '#6e2414' -Outline $L -Round 5 -Shade 0.6 -Spec 0.25 -As f1
    Art-Fill (P-Tube @(70, 78, 90, 82, 103, 74, 109, 62) @(15, 12, 8, 2)) -Color (Art-Tone $sh 0.9) -Shadow '#6e2414' -Outline $L -Round 5 -Shade 0.6 -Spec 0.25 -As f2
    Art-Fill (P-Ellipse 109 56 7 7) -Color '#2a1612' -Shade 0 -Feather 2.5 -Clip f1
    Art-Fill (P-Ellipse 108 63 6 6) -Color '#2a1612' -Shade 0 -Feather 2.5 -Clip f2
    # the palm, cut open
    Art-Fill (P-Blob 47 62 36 29 -8 0.1 6 4) -Color $sh -Shadow '#6e2414' -Outline $L -Round 12 -Shade 0.65 -Dome 0.4 -Spec 0.25 -Mottle 0.07 -As palm
    Art-Scatter -In palm -Kind Bump -Count 9 -Size 1.6, 3 -Color (Art-Tone $sh 1.15) -Seed 5
    Art-Fill (P-Blob 47 60 27 20 -8 0.1 6 6) -Color '#5c1e12' -Outline 1.3 -Shade 0 -As hole
    Art-Lobes -X 47 -Y 57 -R 23 -Count 7 -LobeSize 0.5 -SquashY 0.8 -Seed 9 -Color '#f0e8d8' -Outline $L -As meat -Style @{ Shade = 0.55; Round = 7; Dome = 0.3; Shadow = '#b89a8c' }
    Art-Crease -Points @(34, 56, 46, 50, 58, 54) -Width 0.5, 1.3, 0.5 -Opacity 0.3 -Clip meat
    Art-Crease -Points @(42, 66, 54, 62, 66, 64) -Width 0.5, 1.3, 0.5 -Opacity 0.3 -Clip meat
    Art-Fill (P-Blob 40 50 7 4 -20 0.2 5 3) -Color '#d9705a' -Shade 0 -Opacity 0.6 -Feather 1.5 -Clip meat
    Art-Fill (P-Blob 60 66 7 4 20 0.2 5 5) -Color '#d9705a' -Shade 0 -Opacity 0.6 -Feather 1.5 -Clip meat
    Food-Lemon 30 92 10 20
    End-Dish 'SignatureCrab'
}

$dishes.SignatureGod = {
    New-Dish 36
    # God: warm flesh from the shell, coiled like a shell, on a plate edged in gold
    Art-Fill @((P-Ellipse 64 66 55 48), (P-Ellipse 64 61 55 48)) -Color '#8a6a2a' -Outline $L -Round 2 -Shade 0.25 -Dome 0
    Art-Fill (P-Ellipse 64 61 55 48) -Color $gold -Light '#f0d88c' -Outline 1.2 -Round 4 -Shade 0.6 -Dome 0.1 -Spec 0.3
    Art-Fill (P-Ellipse 64 61.5 47.5 40.5) -Color '#e6e1d2' -Shade 0 -Grad 0.3 -GradAngle 235 -Grad2 '#b9b29c' -Outline 1.1 -OutlineOpacity 0.6 -As well
    Art-Fill (P-Ellipse 64 62 34 28) -Color '#f2c56a' -Shade 0 -Feather 9 -Opacity 0.55 -Clip well
    for ($i = 8; $i -ge 0; $i--) {
        $a = 200 - $i * 62; $r = 6 + $i * 3.3; $sz = 8 + $i * 1.2
        $x = 64 + $r * [Math]::Cos($a * [Math]::PI / 180) * 1.1; $y = 62 + $r * [Math]::Sin($a * [Math]::PI / 180) * 0.9
        $col = Art-Shift (Art-Mix '#f0dcc2' '#cc8276' ($i / 8.0)) -Hue ((($i % 3) - 1) * 9)
        Art-Fill (P-Blob $x $y ($sz * 1.15) $sz $a 0.1 5 ($i + 2)) -Color $col -Shadow (Art-Shift (Art-Tone $col 0.55) -Hue -25) -Outline $L -Round ($sz * 0.5) -Shade 0.6 -Dome 0.4 -Spec 0.45 -SpecPower 16
    }
    Art-Glow -X 62 -Y 60 -R 20 -Color '#ffe2a0' -Intensity 0.35 -Core 0.2 -Atop
    End-Dish 'SignatureGod'
}

$dishes.SignatureGull = {
    New-Dish 37
    # Mother Carey: seared dark breast sliced rosy, a squall-coloured sauce and one feather
    Ware-Round -X 64 -Y 61 -Rx 55 -Ry 48 -Color '#c9c9c4' -Rim 9 -Well '#dcdbd2' -Ring $gold
    Art-Fill (P-Tube @(22, 78, 44, 94, 78, 94, 104, 74, 100, 58) @(5, 14, 16, 11, 3)) -Color '#51627a' -Outline 1.2 -OutlineOpacity 0.7 -Round 4 -Shade 0.35 -Spec 0.35 -As sauce
    Art-Scatter -In sauce -Kind Spot -Count 6 -Size 1, 2 -Color '#8fa3bd' -Opacity 0.7 -Seed 3
    for ($i = 0; $i -lt 5; $i++) {
        $x = 34 + $i * 13.5; $y = 50 + $i * 5.5
        Art-Fill (P-RoundRect $x $y 17 30 7 24) -Color '#3a2622' -Outline $L -Round 4 -Shade 0.5 -As crust
        Art-Fill (P-RoundRect ($x + 0.6) ($y + 1) 10.5 22 5 24) -Color '#b5504e' -Shade 0.3 -Round 3 -Clip crust -Light '#d98a80'
    }
    # a feather
    Art-Fill (P-Almond 92 30 20 6.5 1 -32) -Color '#e9e8e2' -Shadow '#8a8f99' -Outline $L -Round 3 -Shade 0.5 -As feather
    Art-Fill (P-Line @(74, 41, 110, 19)) -Stroke 1.2 -Color '#5b6068' -Shade 0 -Opacity 0.85
    Stripes 92 30 40 13 -32 7 '#9aa0aa' feather 3 0.9 0.6
    Art-Fill (P-Ellipse 108 20 7 6) -Color '#3d424c' -Shade 0 -Feather 2.5 -Clip feather
    End-Dish 'SignatureGull'
}

# ================================================================ run
New-Item -ItemType Directory -Force $out | Out-Null
foreach ($k in $dishes.Keys) { if ($Only.Count -eq 0 -or $Only -contains $k) { & $dishes[$k] } }

if ($Sheet) {
    $names = @($dishes.Keys); $cols = 8; $cw = 136; $ch = 204; $rows = [int][Math]::Ceiling($names.Count / [double]$cols)
    $sh = New-Object OsArt.Canvas ($cw * $cols + 8), ($ch * $rows + 8), 1
    $sh.FillAll('#6e6455')
    for ($i = 0; $i -lt $names.Count; $i++) {
        $s = [OsArt.Canvas]::Load((Join-Path $out ($names[$i] + '.png')))
        $x = 8 + ($i % $cols) * $cw; $y = 8 + [Math]::Floor($i / $cols) * $ch
        $sh.Blit($s, 0, 0, $s.W, $s.H, $x, $y, 128, 128, 1, $false)
        $sh.Blit($s, 0, 0, $s.W, $s.H, ($x + 32), ($y + 132), 64, 64, 1, $false)
    }
    $d = Split-Path -Parent $Sheet; if ($d -and -not (Test-Path $d)) { New-Item -ItemType Directory -Force $d | Out-Null }
    $sh.Save($Sheet, $false)
    Write-Host "  sheet: $Sheet"
}
