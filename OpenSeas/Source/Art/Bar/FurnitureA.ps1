# Sushi bar furniture, part one: the three bars and their main pieces (plus the overlays code draws on them).
# Regenerates every PNG of the batch:   powershell -NoProfile -ExecutionPolicy Bypass -File Source\Art\Bar\FurnitureA.ps1
#   -Only <regex>   paint only the pieces whose name matches
#   -Tex <dir>      output folder (default: Textures\OpenSeas\Cooking)
#   -Sheet <png>    also build a contact sheet (true relative sizes, 128 and 64 px per cell)
# All pieces are Graphic_Single under the Cutout shader: everything is painted opaque. Overlays drawn by code with a
# Transparent material (Dress_*, CertificateGilt/Seal, NorenBundle, ShelfBottle) may have soft edges.
param([string]$Only, [string]$Tex, [string]$Sheet)
. "$PSScriptRoot\..\Toolkit.ps1"
if (-not $Tex) { $Tex = Join-Path $PSScriptRoot '..\..\..\Textures\OpenSeas\Cooking' }
$Tex = [System.IO.Path]::GetFullPath($Tex)
$sw = [System.Diagnostics.Stopwatch]::StartNew()

# ---------------------------------------------------------------------------------------------- palette (one set)
$cedar = '#c9a473'; $cedarD = '#9d7a50'; $walnut = '#7b5637'; $lac = '#4c3126'; $lacD = '#33211a'
$indigo = '#34446e'; $indigoD = '#232f4f'; $red = '#93382d'; $brass = '#b9933f'; $paper = '#e7dcc0'
$porc = '#e8e3d5'; $steel = '#8d9396'; $slate = '#353c42'; $leaf = '#5f8046'; $water = '#4a8693'; $waterD = '#285661'
$ink = '#131316'
$script:L = 4.0; $script:Li = 2.4

# ---------------------------------------------------------------------------------------------- helpers
function RR([double]$x0, [double]$y0, [double]$x1, [double]$y1, [double]$r = 3) { P-RoundRect (($x0 + $x1) / 2) (($y0 + $y1) / 2) ($x1 - $x0) ($y1 - $y0) $r }
# a flat plate with a small bevel: the furniture default
function Flat {
    param([Parameter(Position = 0)]$P, [Parameter(Position = 1)][string]$C, [Parameter(Position = 2)][double]$O = -9, [hashtable]$S = @{}, [string]$As, $Clip)
    if ($O -eq -9) { $O = $script:L }
    $a = @{ Color = $C; Outline = $O; Shade = 0.3; Round = 2.5; Dome = 0; Grad = 0.14; GradAngle = 60 }
    foreach ($k in $S.Keys) { $a[$k] = $S[$k] }
    if ($As) { $a.As = $As }; if ($Clip) { $a.Clip = $Clip }
    Art-Fill $P @a
}
# a rounded soft form (cushions, paper lanterns, pots)
function Soft {
    param([Parameter(Position = 0)]$P, [Parameter(Position = 1)][string]$C, [Parameter(Position = 2)][double]$O = -9, [hashtable]$S = @{}, [string]$As, $Clip)
    if ($O -eq -9) { $O = $script:L }
    $a = @{ Color = $C; Outline = $O; Shade = 0.5; Round = 9; Dome = 0.25 }
    foreach ($k in $S.Keys) { $a[$k] = $S[$k] }
    if ($As) { $a.As = $As }; if ($Clip) { $a.Clip = $Clip }
    Art-Fill $P @a
}
# straight stroke(s): pts = x,y,x,y...   (several polylines: pass an array of arrays through Strokes)
function Stroke {
    param([double[]]$Pts, [string]$C = '#131316', [double]$W = 2, [double]$Op = 1, $Clip, [double]$O = 0, [double]$T = 0)
    $a = @{ Stroke = $W; Color = $C; Shade = 0; Opacity = $Op; Outline = $O }; if ($Clip) { $a.Clip = $Clip }
    Art-Fill (P-Line $Pts $T) @a
}
function Strokes {
    param($List, [string]$C = '#131316', [double]$W = 2, [double]$Op = 1, $Clip, [double]$O = 0, [double]$T = 0)
    $ps = @(); foreach ($p in $List) { $ps += P-Line ([double[]]$p) $T }
    $a = @{ Stroke = $W; Color = $C; Shade = 0; Opacity = $Op; Outline = $O }; if ($Clip) { $a.Clip = $Clip }
    Art-Fill $ps @a
}
# wood grain: a few long faint lines inside a remembered shape
function Grain {
    param($Clip, [double]$x0, [double]$y0, [double]$x1, [double]$y1, [int]$N = 8, [string]$C = '#2a1a10', [double]$Op = 0.22, [switch]$V, [double]$W = 1.2, [int]$Seed = 7)
    $rnd = New-Object System.Random $Seed; $ln = @()
    for ($i = 0; $i -lt $N; $i++) {
        if ($V) {
            $x = $x0 + ($i + 0.2 + $rnd.NextDouble() * 0.6) / $N * ($x1 - $x0); $a = $y0 + $rnd.NextDouble() * ($y1 - $y0) * 0.4; $b = $a + (0.35 + $rnd.NextDouble() * 0.6) * ($y1 - $y0)
            if ($b -gt $y1) { $b = $y1 }
            $ln += P-Line @($x, $a, ($x + $rnd.NextDouble() * 2 - 1), (($a + $b) / 2), $x, $b)
        }
        else {
            $y = $y0 + ($i + 0.2 + $rnd.NextDouble() * 0.6) / $N * ($y1 - $y0); $a = $x0 + $rnd.NextDouble() * ($x1 - $x0) * 0.4; $b = $a + (0.35 + $rnd.NextDouble() * 0.6) * ($x1 - $x0)
            if ($b -gt $x1) { $b = $x1 }
            $ln += P-Line @($a, $y, (($a + $b) / 2), ($y + $rnd.NextDouble() * 2 - 1), $b, $y)
        }
    }
    Art-Fill $ln -Stroke $W -Color $C -Shade 0 -Opacity $Op -Clip $Clip
}
# soft light patch on what is already there
function Sheen([double]$x, [double]$y, [double]$rx, [double]$ry, [double]$ang = -25, [double]$op = 0.3, $Clip, [string]$C = '#ffffff') {
    $a = @{}; if ($Clip) { $a.Clip = $Clip }
    Art-Fill (P-Ellipse $x $y $rx $ry $ang) -Color $C -Shade 0 -Feather ([Math]::Max(0.6, $ry * 0.45)) -Opacity $op -Atop @a
}
# flat shadow patch on what is already there (contact shadows; never outside the object)
function Shade([double]$x0, [double]$y0, [double]$x1, [double]$y1, [double]$op = 0.3, $Clip, [double]$Feather = 2) {
    $a = @{}; if ($Clip) { $a.Clip = $Clip }
    Art-Fill (RR $x0 $y0 $x1 $y1 1) -Color '#0a0606' -Shade 0 -Feather $Feather -Opacity $op -Atop @a
}
$script:Done = New-Object System.Collections.Generic.List[string]
function Want([string]$n) { return (-not $Only) -or ($n -match $Only) }
function Save([string]$n) { Art-Save (Join-Path $Tex "$n.png"); $script:Done.Add($n) }

# =============================================================================================== the bars
# Layout shared by the three (canvas 200 high = 1.5 cells; the cell row is y 33..167):
#   y 5..150  the counter top; its north lip (y 5..18) is the diners' edge where code prints the tally notches
#   y 150..195 the front face on the host's side (interaction cell is south, seats are north)
function Bar-Lantern([double]$cx, [double]$cy) {
    # a small paper lantern standing on the counter (the same lantern as BarLantern, in little)
    Flat (RR ($cx - 9) ($cy + 17) ($cx + 9) ($cy + 23) 2) '#2a1c17' 2.2
    Soft (P-Ellipse $cx $cy 17 19) '#b5412f' 3 -S @{ Round = 9; Dome = 0.4; Shade = 0.5 } -As bl
    Art-Fill (P-Ellipse ($cx - 1) ($cy + 1) 10 12) -Color '#ffcf7a' -Shade 0 -Feather 5 -Opacity 0.85 -Clip bl
    Strokes @(@(($cx - 18), ($cy - 9), $cx, ($cy - 6), ($cx + 18), ($cy - 9)), @(($cx - 18), ($cy - 1), $cx, ($cy + 2), ($cx + 18), ($cy - 1)), @(($cx - 18), ($cy + 7), $cx, ($cy + 10), ($cx + 18), ($cy + 7))) '#5a1712' 1.5 0.5 -Clip bl -T 0.5
    Flat (RR ($cx - 9) ($cy - 24) ($cx + 9) ($cy - 17) 2) '#2a1c17' 2.2
}
function Bar-Setting([double]$s, [double]$y) {
    # chopsticks on a rest, nearest the diner; a plate; a soy dish
    Flat (RR ($s - 25) ($y - 20) ($s - 17) ($y - 12) 1.5) $indigo 1.6
    Stroke @(($s - 23), ($y - 17.5), ($s + 22), ($y - 18.5)) '#e2cfa0' 2.2 1 -O 1.4
    Stroke @(($s - 23), ($y - 13.5), ($s + 22), ($y - 13)) '#e2cfa0' 2.2 1 -O 1.4
    Soft (P-Ellipse ($s - 5) ($y + 4) 16 13) $porc 2.4 -S @{ Shade = 0.35; Round = 4; Dome = 0 }
    Art-Fill (P-Ellipse ($s - 5) ($y + 4) 10 8) -Color '#cfc8b6' -Shade 0 -Opacity 0.8
    Soft (P-Ellipse ($s + 22) ($y + 6) 7.5 6.5) '#2b3550' 2 -S @{ Shade = 0.3; Round = 3; Dome = 0 }
    Art-Fill (P-Ellipse ($s + 22) ($y + 6) 4.5 3.6) -Color '#1b1210' -Shade 0
}
function Bar-Case([double]$x0, [double]$x1, [double]$y0, [double]$y1, [int]$Seed = 3) {
    # the glass case of cut fish on ice
    Flat (RR $x0 $y0 $x1 $y1 4) '#23272b' 3.2
    Flat (RR ($x0 + 5) ($y0 + 5) ($x1 - 5) ($y1 - 5) 2) '#cfdcdd' 0 -S @{ Shade = 0.15; Mottle = 0.1; MottleScale = 5; Grad = 0.1 } -As ice
    $cols = '#a9433d', '#d38b5c', '#e9e1d2', '#c9706a', '#e0a04e', '#a9433d', '#e9e1d2', '#d38b5c'
    $w = 22.0; $n = [int][Math]::Floor(($x1 - $x0 - 14) / ($w + 5)); $gap = (($x1 - $x0 - 14) - $n * $w) / ($n + 1)
    for ($i = 0; $i -lt $n; $i++) {
        $fx = $x0 + 7 + $gap + $i * ($w + $gap); $c = $cols[($i + $Seed) % $cols.Length]
        Soft (RR $fx ($y0 + 9) ($fx + $w) ($y1 - 9) 4) $c 1.8 -S @{ Shade = 0.4; Round = 4; Dome = 0.1 }
        Strokes @(@(($fx + 4), ($y0 + 17), ($fx + $w - 4), ($y0 + 13)), @(($fx + 4), ($y0 + 25), ($fx + $w - 4), ($y0 + 21)), @(($fx + 4), ($y0 + 33), ($fx + $w - 4), ($y0 + 29))) '#fff6e8' 1.6 0.45
        if ($i % 3 -eq 1) { Soft (P-Ellipse ($fx + $w + $gap / 2) ($y1 - 12) 4 5) $leaf 1.2 -S @{ Round = 3 } }
    }
    # the glass: a pale veil and two hard streaks
    Art-Fill (RR ($x0 + 5) ($y0 + 5) ($x1 - 5) ($y1 - 5) 2) -Color '#d9f0f2' -Shade 0 -Opacity 0.14
    Art-Fill (P-Poly @(($x0 + 16), ($y0 + 5), ($x0 + 34), ($y0 + 5), ($x0 + 14), ($y1 - 5), ($x0 + 5), ($y1 - 5), ($x0 + 5), ($y0 + 22))) -Color '#ffffff' -Shade 0 -Opacity 0.3 -Clip ice
    Art-Fill (P-Poly @(($x1 - 44), ($y0 + 5), ($x1 - 36), ($y0 + 5), ($x1 - 62), ($y1 - 5), ($x1 - 70), ($y1 - 5))) -Color '#ffffff' -Shade 0 -Opacity 0.22 -Clip ice
    Art-Fill (RR ($x0 + 5) ($y0 + 5) ($x1 - 5) ($y1 - 5) 2) -Stroke 1.6 -Color '#0e1113' -Shade 0 -Opacity 0.8
}
function Bar-Knife([double]$x, [double]$y, [double]$len = 60) {
    # yanagiba lying flat, edge to the south, handle to the right
    Flat (P-Poly @($x, ($y + 1), ($x + $len * 0.62), ($y - 4.5), ($x + $len * 0.62), ($y + 4.5), ($x + 10), ($y + 4.5))) '#c9d0d2' 1.8 -S @{ Shade = 0.2; Round = 1.5 }
    Stroke @(($x + 12), ($y + 2.2), ($x + $len * 0.6), ($y + 2.2)) '#f4f7f7' 1.3 0.8
    Flat (RR ($x + $len * 0.62) ($y - 4) ($x + $len) ($y + 4) 2) '#3a2a20' 1.8
    Flat (RR ($x + $len * 0.62) ($y - 4.5) ($x + $len * 0.62 + 6) ($y + 4.5) 1) '#d9cdb0' 1.4
}
function Bar-Board([double]$x0, [double]$x1, [double]$y0, [double]$y1, [switch]$Towel) {
    Flat (RR $x0 $y0 $x1 $y1 3) '#d6b98a' 2.6 -As board
    Grain board $x0 $y0 $x1 $y1 5 '#5a3a1c' 0.25
    if ($Towel) {
        Soft (RR ($x0 + 10) ($y0 + 8) ($x1 - 10) ($y1 - 8) 5) '#e6e1d4' 2 -S @{ Round = 6; Shade = 0.4 } -As tw
        Strokes @(@(($x0 + 18), ($y0 + 9), ($x0 + 18), ($y1 - 9)), @(($x1 - 18), ($y0 + 9), ($x1 - 18), ($y1 - 9))) $indigo 3 0.9 -Clip tw
    }
    else { Bar-Knife ($x0 + 7) (($y0 + $y1) / 2 + 3) ($x1 - $x0 - 14) }
}
function Bar-Tray([double]$cx, [double]$cy) {
    # a lacquer tray with a flask and two cups
    Flat (RR ($cx - 36) ($cy - 23) ($cx + 36) ($cy + 23) 4) '#7d2d25' 2.6
    Art-Fill (RR ($cx - 31) ($cy - 18) ($cx + 31) ($cy + 18) 2) -Color '#63221c' -Shade 0
    Soft (P-Ellipse ($cx - 14) ($cy - 1) 13 13) '#dfe3e0' 2.2 -S @{ Round = 7; Dome = 0.3 }
    Soft (P-Ellipse ($cx - 14) ($cy - 1) 5.5 5.5) '#aeb9c0' 1.6 -S @{ Shade = 0.2; Round = 2 }
    Art-Fill (P-Ellipse ($cx - 14) ($cy - 1) 2.6 2.6) -Color '#20242a' -Shade 0
    Strokes @(, @(($cx - 24), ($cy + 5), ($cx - 14), ($cy + 10), ($cx - 4), ($cy + 5))) $indigo 2.2 0.85 -T 0.5
    foreach ($c in @(@(12, -8), @(21, 8))) {
        Soft (P-Ellipse ($cx + $c[0]) ($cy + $c[1]) 7.5 7.5) '#dfe3e0' 2 -S @{ Round = 3; Dome = 0 }
        Art-Fill (P-Ellipse ($cx + $c[0]) ($cy + $c[1]) 4.6 4.6) -Color '#b9c7c4' -Shade 0
    }
}
function Paint-SushiBar([int]$W, [double[]]$Seats, $Cases, $Boards, $Trays) {
    Art-New -Width $W -Height 200 -SS 2 -Seed 21 -DrawSize ($W / 133.3) -Line 4
    $x0 = 6; $x1 = $W - 6
    # front face, host side
    Flat (RR $x0 120 $x1 195 4) $lacD -As front
    foreach ($s in $Seats) {
        Flat (RR ($s - 58) 158 ($s + 58) 188 2) '#46302a' 2.2 -S @{ Shade = 0.2; Grad = 0.25; GradAngle = 90 }
        Stroke @($s, 158, $s, 188) $ink 2 0.85
        Art-Rivets -At ($s - 9), 173, ($s + 9), 173 -R 3 -Color $brass -Outline 1.2
    }
    Shade $x0 150 $x1 157 0.45 front 1.5
    # the top: a cedar lip all round, dark lacquer inside
    Flat (RR $x0 5 $x1 151 5) $cedar -As lip
    Grain lip $x0 5 $x1 151 14 '#5a3a1c' 0.22
    Flat (RR ($x0 + 10) 20 ($x1 - 10) 142 3) $lac 2.6 -As top -S @{ Grad = 0.2 }
    Grain top ($x0 + 10) 20 ($x1 - 10) 142 9 '#d9a877' 0.1 -Seed 4
    Sheen ($W * 0.3) 78 ($W * 0.22) 5 -3 0.1 top
    # the red runner along the diners' side
    Flat (RR 52 26 ($W - 52) 72 2) $red 2.4 -As runner -S @{ Mottle = 0.06; MottleScale = 6 }
    Strokes @(@(54, 31, ($W - 54), 31), @(54, 67, ($W - 54), 67)) '#d0a653' 1.6 0.85 -Clip runner
    foreach ($s in $Seats) { Bar-Setting $s 50 }
    Bar-Lantern 31 49; Bar-Lantern ($W - 31) 49
    # the host's side: boards, the glass case, the sake tray
    foreach ($c in $Cases) { Bar-Case $c[0] $c[1] 84 134 $c[2] }
    for ($i = 0; $i -lt $Boards.Count; $i++) { $b = $Boards[$i]; if ($b[2]) { Bar-Board $b[0] $b[1] 88 132 -Towel } else { Bar-Board $b[0] $b[1] 88 132 } }
    foreach ($t in $Trays) { Bar-Tray $t 110 }
    Art-Grain -Amount 0.018
}
function Paint-SushiCounter {
    Art-New -Width 480 -Height 200 -SS 2 -Seed 31 -DrawSize 3.6 -Line 4
    $x0 = 6; $x1 = 474; $top = '#d2b182'
    Flat (RR $x0 120 $x1 195 4) $cedarD -As front
    Grain front $x0 152 $x1 195 26 '#3a2410' 0.3 -V -Seed 3
    foreach ($s in 96, 240, 384) { Flat (RR ($s - 62) 160 ($s + 62) 188 2) '#8a6942' 2.2 -S @{ Shade = 0.2; Grad = 0.2; GradAngle = 90 }; Flat (RR ($s - 12) 170 ($s + 12) 177 2) '#3a2a20' 1.4 }
    Shade $x0 150 $x1 157 0.4 front 1.5
    Flat (RR $x0 5 $x1 151 5) $top -As top
    Grain top $x0 5 $x1 151 16 '#5a3a1c' 0.24
    Strokes @(@(166, 6, 166, 150), @(322, 6, 322, 150)) '#5a3a1c' 1.4 0.35 -Clip top
    # the case of ice at the west end
    Flat (RR 18 16 152 140 5) $walnut 3.2
    Flat (RR 28 26 142 130 3) '#d5e3e6' 2.2 -S @{ Shade = 0.1; Mottle = 0.12; MottleScale = 6 } -As ice
    $chunks = @(); $rnd = New-Object System.Random 12
    for ($i = 0; $i -lt 16; $i++) { $cx = 34 + $rnd.NextDouble() * 102; $cy = 32 + $rnd.NextDouble() * 92; $r = 7 + $rnd.NextDouble() * 6; $chunks += P-Blob $cx $cy $r ($r * 0.8) ($rnd.NextDouble() * 180) 0.3 4 ($i + 40) }
    Art-Fill $chunks -Color '#eef6f7' -Shade 0.5 -Round 3 -Outline 1.2 -OutlineColor '#7fa0aa' -OutlineOpacity 0.8 -Clip ice
    # two whole fish and a block of tuna on the ice
    foreach ($f in @(@(84, 52, '#9fb1b8'), @(88, 80, '#c9897a'))) {
        Soft (P-Poly @(($f[0] + 30), $f[1], ($f[0] + 46), ($f[1] - 9), ($f[0] + 43), $f[1], ($f[0] + 46), ($f[1] + 9))) (Art-Tone $f[2] 0.8) 1.8 -S @{ Round = 2 }
        Soft (P-Almond $f[0] $f[1] 36 11 0.9) $f[2] 2 -S @{ Round = 6; Shade = 0.55 } -As fish
        Art-Fill (P-Ellipse $f[0] ($f[1] + 5) 30 5) -Color '#f1ece2' -Shade 0 -Opacity 0.55 -Clip fish -Feather 2
        Art-Fill (P-Ellipse ($f[0] - 24) ($f[1] - 2) 2.6 2.6) -Color $ink -Shade 0
    }
    Soft (RR 52 100 112 122 4) '#a9433d' 2 -S @{ Round = 4; Shade = 0.4 }
    Strokes @(@(64, 103, 60, 119), @(78, 103, 74, 119), @(92, 103, 88, 119), @(104, 103, 100, 119)) '#f6dfd0' 1.6 0.45
    Art-Fill (P-Poly @(40, 26, 62, 26, 40, 130, 28, 130, 28, 60)) -Color '#ffffff' -Shade 0 -Opacity 0.28 -Clip ice
    Art-Fill (P-Poly @(112, 26, 122, 26, 96, 130, 86, 130)) -Color '#ffffff' -Shade 0 -Opacity 0.2 -Clip ice
    # the board, a side of salmon half cut, the knife
    Flat (RR 176 30 318 132 4) '#e0c595' 3 -As board
    Grain board 176 30 318 132 8 '#6a4520' 0.25 -Seed 9
    Soft (P-Curve @(190, 62, 214, 46, 262, 50, 270, 70, 262, 92, 214, 96, 190, 82) 0.4) '#d98658' 2.2 -S @{ Round = 5; Shade = 0.4 } -As salmon
    Strokes @(@(206, 50, 200, 94), @(222, 46, 216, 98), @(238, 46, 232, 98), @(254, 46, 248, 98)) '#f8dcc4' 2 0.6 -Clip salmon
    foreach ($k in 0, 1, 2) { Soft (RR (278 + $k * 12) 52 (287 + $k * 12) 90 3) '#d98658' 1.6 -S @{ Round = 3 } -As sl; Stroke @((280 + $k * 12), 71, (285 + $k * 12), 71) '#f8dcc4' 1.6 0.7 -Clip sl }
    Bar-Knife 192 114 112
    # the rice tub with its paddle, soy, wasabi, pickled ginger
    Soft (P-Ellipse 404 62 46 44) '#c39a64' 3.2 -S @{ Round = 4; Dome = 0; Shade = 0.35 } -As tub
    Art-Fill (P-Ring 404 62 46 39) -Color '#a8713a' -Shade 0 -Opacity 0.75 -Clip tub
    Art-Fill (P-Ring 404 62 43.5 41.5) -Color '#d9a05a' -Shade 0 -Opacity 0.8 -Clip tub
    Soft (P-Ellipse 404 62 37 35) '#f1ede2' 2.2 -S @{ Round = 10; Dome = 0.2; Shade = 0.3; Mottle = 0.07; MottleScale = 3 } -As rice
    Art-Scatter -In rice -Kind Spot -Count 34 -Size 1.2, 2.2 -Color '#cfc9b8' -Opacity 0.7 -Seed 5
    Flat (P-Curve @(404, 56, 420, 44, 432, 50, 426, 66, 412, 68) 0.5) '#d6b98a' 2 -S @{ Round = 2 }
    Flat (P-Poly @(424, 50, 452, 20, 458, 26, 430, 56)) '#d6b98a' 2 -S @{ Round = 2 }
    foreach ($b in @(@(352, 126, '#1c1310'), @(390, 128, '#86a35a'), @(428, 126, '#e3a7a0'))) {
        Soft (P-Ellipse $b[0] $b[1] 15 13) '#2f3c5e' 2.4 -S @{ Round = 4; Dome = 0; Shade = 0.35 }
        Soft (P-Ellipse $b[0] $b[1] 10 8.5) $b[2] 1.4 -S @{ Round = 4; Shade = 0.35 }
    }
    Art-Grain -Amount 0.018
}
if (Want 'SushiBar') { Paint-SushiBar 480 @(107, 240, 373) @(, @(150, 330, 0)) @(, @(60, 138, $false)) @(383); Save 'SushiBar' }
if (Want 'SushiBarLong') { Paint-SushiBar 800 @(114, 257, 400, 543, 686) @(@(156, 356, 0), @(444, 644, 3)) @(@(62, 144, $false), @(656, 738, $true)) @(400); Save 'SushiBarLong' }
if (Want 'SushiCounter') { Paint-SushiCounter; Save 'SushiCounter' }

# =============================================================================================== seats
function Star([double]$cx, [double]$cy, [double]$Ro, [double]$Ri, [int]$n = 5, [double]$rot = -90) {
    $p = @(); for ($i = 0; $i -lt $n * 2; $i++) { $a = ($rot + $i * 180.0 / $n) * [Math]::PI / 180; $q = $(if ($i % 2 -eq 0) { $Ro } else { $Ri }); $p += ($cx + [Math]::Cos($a) * $q); $p += ($cy + [Math]::Sin($a) * $q) }
    P-Poly $p
}
function New1([int]$Seed, [int]$Size = 128, [double]$Draw = 1, [double]$Line = 4) { Art-New -Size $Size -SS 3 -Seed $Seed -DrawSize $Draw -Line $Line; $script:L = $Line; $script:Li = $Line * 0.6 }
function Stool-Legs([string]$c) {
    Art-Fill (P-Arc 64 98 37 13 8 164) -Stroke 5 -Color $c -Shade 0 -Outline 2.2
    Flat (P-Poly @(24, 66, 37, 66, 31, 118, 20, 118)) $c 3
    Flat (P-Poly @(91, 66, 104, 66, 108, 118, 97, 118)) $c 3
    Flat (RR 58 80 70 124 2) $c 3
}
function Paint-BarStool {
    New1 41
    Stool-Legs $lac
    Soft (P-Ellipse 64 62 46 39) '#5f4230' -S @{ Round = 4; Dome = 0; Shade = 0.3 }
    Soft (P-Ellipse 64 54 46 39) '#94693f' -S @{ Round = 4; Dome = 0; Shade = 0.3 } -As seat
    Art-Fill (P-Ring 64 54 43 40) -Color '#c39a64' -Shade 0 -Opacity 0.6 -Clip seat
    Soft (P-Ellipse 64 52 35 29) '#41568a' 2.6 -S @{ Round = 12; Dome = 0.3; Shade = 0.6 } -As cu
    Art-Fill (P-Ring 64 52 28 26.4) -Color '#aebbe0' -Shade 0 -Opacity 0.4 -Clip cu
    Strokes @(@(64, 52, 46, 40), @(64, 52, 84, 42), @(64, 52, 60, 70), @(64, 52, 40, 60), @(64, 52, 86, 62)) $indigoD 1.6 0.5 -Clip cu
    Soft (P-Ellipse 64 52 4.5 4) $indigoD 1.4 -S @{ Round = 2 }
    Art-Grain -Amount 0.018
}
function Paint-PatronSeat {
    New1 42
    Stool-Legs '#3a2c2c'
    Art-Rivets -At 26, 116, 102, 116, 64, 122 -R 3 -Color $brass -Outline 1.2
    Soft (P-Ellipse 64 68 49 40) '#3a2c2c' -S @{ Round = 4; Dome = 0; Shade = 0.3 } -As side
    Flat (RR 50 96 78 106 2) $brass 1.8 -S @{ Shade = 0.4 }
    Stroke @(55, 101, 73, 101) '#5e4517' 1.6 0.8
    Soft (P-Ellipse 64 54 49 40) '#4a3a3a' -S @{ Round = 4; Dome = 0; Shade = 0.3 } -As seat
    Art-Fill (P-Ring 64 54 46.5 42.5) -Color $brass -Shade 0 -Opacity 0.95 -Clip seat
    # a square silk cushion, corner on, with gold tassels
    foreach ($t in @(@(26, 52), @(102, 52), @(64, 23), @(64, 81))) { Soft (P-Ellipse $t[0] $t[1] 4.5 4.5) '#d2a94a' 1.6 -S @{ Round = 3 } }
    Soft (P-Curve @(64, 22, 82, 34, 103, 52, 82, 70, 64, 82, 46, 70, 25, 52, 46, 34) 0.35) '#a8363a' 2.8 -S @{ Round = 12; Dome = 0.35; Shade = 0.6 } -As cu
    Art-Fill (P-Curve @(64, 29, 79, 38, 95, 52, 79, 66, 64, 75, 49, 66, 33, 52, 49, 38) 0.35) -Stroke 1.8 -Color '#e0bb62' -Shade 0 -Opacity 0.85 -Clip cu
    Sheen 54 42 14 5 -30 0.28 cu '#ffd9c8'
    Soft (P-Ellipse 64 52 4.5 4) '#d2a94a' 1.4 -S @{ Round = 2 }
    Art-Grain -Amount 0.018
}
if (Want 'BarStool') { Paint-BarStool; Save 'BarStool' }
if (Want 'PatronSeat') { Paint-PatronSeat; Save 'PatronSeat' }

function Paint-WaitingBench {
    Art-New -Width 256 -Height 134 -SS 3 -Seed 43 -DrawSize 2.1 -Line 4; $script:L = 4
    foreach ($x in 20, 121, 222) { Flat (RR $x 96 ($x + 14) 128 2) $lacD 3 }
    Flat (RR 8 70 248 112 4) '#5f4230' -As ff
    Grain ff 8 94 248 112 5 '#1c110a' 0.3
    Flat (RR 8 8 248 94 5) $walnut -As seat
    Grain seat 8 8 248 94 9 '#2a1a10' 0.25
    Soft (RR 20 17 236 84 10) $indigo 3 -S @{ Round = 9; Dome = 0.15; Shade = 0.55 } -As cu
    Art-Fill (RR 27 24 229 77 6) -Stroke 1.6 -Color '#aebbe0' -Shade 0 -Opacity 0.4 -Clip cu
    foreach ($x in 46, 210) { Strokes @(@($x, 18, $x, 83), @(($x + 7), 18, ($x + 7), 83)) '#d9dcea' 3 0.7 -Clip cu }
    foreach ($x in 92, 128, 164) {
        Strokes @(@($x, 50, ($x - 14), 40), @($x, 50, ($x + 14), 40), @($x, 50, ($x - 14), 61), @($x, 50, ($x + 14), 61)) $indigoD 1.6 0.5 -Clip cu
        Soft (P-Ellipse $x 50 4 3.6) $indigoD 1.4 -S @{ Round = 2 }
    }
    Sheen 110 30 60 5 -2 0.14 cu
    Art-Grain -Amount 0.018
}
if (Want 'WaitingBench') { Paint-WaitingBench; Save 'WaitingBench' }

# =============================================================================================== light, luck, cloth
function Paint-BarLantern {
    New1 44
    Flat (P-Ellipse 64 115 27 8) $lacD
    Flat (RR 59 96 69 114 1) $lac 3
    Flat (RR 47 95 81 104 3) '#2a1c17' 3
    Soft (P-Ellipse 64 60 36 39) '#b5412f' -S @{ Round = 16; Dome = 0.45; Shade = 0.55 } -As body
    Art-Fill (P-Ellipse 62 62 20 25) -Color '#ffcf7a' -Shade 0 -Feather 10 -Opacity 0.8 -Clip body
    $ribs = @(); foreach ($y in 32, 43, 54, 65, 76, 87) { $ribs += , @(26, $y, 64, ($y + 5), 102, $y) }
    Strokes $ribs '#5a1712' 1.8 0.5 -Clip body -T 0.5
    Flat (RR 46 14 82 25 3) '#2a1c17' 3
    Art-Fill (P-Arc 64 14 9 8 180 180) -Stroke 2.6 -Color '#2a1c17' -Shade 0
    Art-Grain -Amount 0.018
}
if (Want 'BarLantern') { Paint-BarLantern; Save 'BarLantern' }

function Paint-LuckyCat {
    New1 45
    Soft (RR 24 104 104 123 7) $red -S @{ Round = 6; Shade = 0.5 } -As pad
    Stroke @(28, 114, 100, 114) '#d2a94a' 2 0.85 -Clip pad
    # ears, body, raised arm, head
    Flat (P-Poly @(31, 34, 36, 6, 58, 24)) $porc 3.4
    Flat (P-Poly @(62, 24, 84, 6, 89, 34)) $porc 3.4
    Art-Fill (P-Poly @(37, 28, 39, 14, 50, 24)), (P-Poly @(70, 24, 81, 14, 83, 28)) -Color '#b5483f' -Shade 0
    Soft (P-Curve @(32, 112, 28, 86, 40, 64, 84, 64, 98, 86, 94, 112) 0.5) $porc -S @{ Round = 14; Dome = 0.3; Shade = 0.5 } -As body
    Soft (RR 88 26 108 82 10) $porc 3.4 -S @{ Round = 8; Shade = 0.5 } -As arm
    Strokes @(@(94, 30, 94, 38), @(101, 30, 101, 38)) '#8d8676' 1.6 0.8 -Clip arm
    Soft (P-Ellipse 60 44 33 28) $porc -S @{ Round = 16; Dome = 0.35; Shade = 0.5 } -As head
    Art-Fill (P-Blob 80 26 15 12 20 0.2 4 7) -Color '#c9873c' -Shade 0 -Opacity 0.9 -Clip head
    Art-Fill (P-Blob 36 28 11 10 0 0.2 4 9) -Color '#3a3230' -Shade 0 -Opacity 0.9 -Clip head
    # the face
    Strokes @(@(41, 44, 47, 38, 53, 44), @(67, 44, 73, 38, 79, 44)) $ink 2.8 1 -T 0.5
    Soft (P-Ellipse 60 49 3.6 2.8) '#c7605a' 1.2 -S @{ Round = 2 }
    Strokes @(, @(53, 54, 56.5, 57, 60, 53, 63.5, 57, 67, 54)) $ink 2 1 -T 0.5
    Strokes @(@(26, 46, 38, 49), @(27, 54, 38, 53), @(82, 49, 86, 48), @(82, 53, 86, 54)) $ink 1.4 0.7
    Art-Fill (P-Ellipse 43 52 5 3.4), (P-Ellipse 77 52 5 3.4) -Color '#e6a0a0' -Shade 0 -Opacity 0.6 -Feather 1.5 -Clip head
    # collar, bell, coin, the paw at rest
    Art-Fill (P-Line @(38, 68, 60, 75, 84, 68) 0.5) -Stroke 7 -Color $red -Shade 0 -Outline 2.2 -Clip body
    Soft (P-Ellipse 60 93 14 17) '#d6ac48' 2.6 -S @{ Round = 5; Dome = 0.1; Shade = 0.45 } -As coin
    Strokes @(@(60, 82, 60, 104), @(54, 88, 66, 88), @(54, 98, 66, 98)) '#6b4d14' 2 0.85 -Clip coin
    Soft (P-Ellipse 60 77 6.5 6.5) '#e0bb62' 2 -S @{ Round = 4 }
    Stroke @(57, 79, 63, 79) '#5e4517' 1.6 0.9
    Soft (P-Ellipse 38 104 11 8.5) $porc 2.8 -S @{ Round = 6 }
    Strokes @(@(34, 102, 34, 108), @(40, 102, 40, 108)) '#8d8676' 1.4 0.8
    Art-Grain -Amount 0.015
}
if (Want 'LuckyCat') { Paint-LuckyCat; Save 'LuckyCat' }

function Noren-Rod {
    Flat (RR 9 14 119 23 3) $lac 3 -As rod
    Stroke @(10, 17, 118, 17) '#8a6648' 1.4 0.6 -Clip rod
    Soft (P-Ellipse 9 18.5 5 6.5) $lacD 2.4 -S @{ Round = 3 }; Soft (P-Ellipse 119 18.5 5 6.5) $lacD 2.4 -S @{ Round = 3 }
}
function Paint-Noren {
    New1 46
    Noren-Rod
    $pan = @(@(11, 45, 10, 102), @(47, 81, 46, 106), @(83, 117, 84, 101))
    $k = 0
    foreach ($p in $pan) {
        $k++
        Flat (P-Poly @($p[0], 20, $p[1], 20, ($p[1] + 1), ($p[3] - 2), (($p[0] + $p[1]) / 2), $p[3], ($p[0] - 1), ($p[3] - 3))) $indigo 3.2 -S @{ Shade = 0.2; Grad = 0.3; GradAngle = 90 } -As "pn$k"
        Strokes @(@(($p[0] + 9), 26, ($p[0] + 7), ($p[3] - 8)), @(($p[1] - 8), 26, ($p[1] - 6), ($p[3] - 9))) $indigoD 2.4 0.45 -Clip "pn$k"
        Strokes @(, @(($p[0] + 16), 26, ($p[0] + 17), ($p[3] - 12))) '#6f84b8' 2.4 0.3 -Clip "pn$k"
        foreach ($tx in ($p[0] + 4), ($p[1] - 12)) { Flat (RR $tx 11 ($tx + 8) 27 1.5) $indigo 2 }
    }
    foreach ($s in 'pn1', 'pn3') { Strokes @(@(8, 82, 120, 82), @(8, 89, 120, 89)) '#e4e2da' 2.6 0.9 -Clip $s }
    # the house's mark (code draws the tinted HouseCrest over this spot)
    Art-Fill (P-Ring 64 58 14 11) -Color '#ecebe4' -Shade 0 -Clip pn2
    Art-Fill (P-Almond 62 58 8 4.2 0.9), (P-Poly @(67, 58, 73, 53.5, 72, 58, 73, 62.5)) -Color '#ecebe4' -Shade 0 -Clip pn2
    Art-Grain -Amount 0.018
}
function Paint-NorenIn {
    New1 47
    Noren-Rod
    foreach ($x in 20, 36, 56, 72, 92, 108) { Art-Fill (P-Ring $x 26 5 2.6) -Color $brass -Shade 0.3 -Round 1.5 -Outline 1.6 }
    Art-Fill (P-Line @(112, 22, 116, 34, 110, 44, 114, 52) 0.5) -Stroke 2.6 -Color '#d9cfb0' -Shade 0 -Outline 1.4
    Art-Grain -Amount 0.018
}
function Paint-NorenBundle {
    New1 48 128 0.42 7
    Soft (RR 12 62 116 112 8) $indigoD 7 -S @{ Round = 6; Shade = 0.45 }
    Soft (RR 12 44 116 94 8) (Art-Tone $indigo 0.85) 6 -S @{ Round = 6; Shade = 0.45 }
    Soft (RR 12 22 116 76 8) $indigo 7 -S @{ Round = 7; Shade = 0.5 } -As top
    Strokes @(@(14, 62, 114, 62), @(14, 68, 114, 68)) '#e4e2da' 3.4 0.9 -Clip top
    Art-Fill (P-Ring 64 42 15 10.5) -Color '#ecebe4' -Shade 0 -Clip top
    Art-Fill (P-Ellipse 64 42 5 5) -Color '#ecebe4' -Shade 0 -Clip top
}
if (Want 'Noren') { Paint-Noren; Save 'Noren' }
if (Want 'Noren_In') { Paint-NorenIn; Save 'Noren_In' }
if (Want 'NorenBundle') { Paint-NorenBundle; Save 'NorenBundle' }

# =============================================================================================== boards and paper on stands
function Stand-Foot { Flat (P-Ellipse 64 114 27 7.5) $lacD; Flat (RR 59 78 69 113 1) $lac 3 }
function Easel-Legs([double]$y = 90) {
    Flat (RR 60 ($y - 4) 68 116 1) $lacD 3
    Flat (P-Poly @(24, $y, 36, $y, 30, 123, 19, 123)) $walnut 3
    Flat (P-Poly @(92, $y, 104, $y, 109, 123, 98, 123)) $walnut 3
}
function Paint-CriticPlaque {
    New1 51
    Stand-Foot
    Flat (RR 22 10 106 90 5) $lac -As back
    Flat (RR 29 17 99 83 3) $brass 2.6 -S @{ Shade = 0.45; Grad = 0.3; GradAngle = 70 } -As br
    Sheen 46 28 26 5 -32 0.3 br '#fff0c0'
    Art-Fill (Star 64 42 19 8) -Color '#6b4d14' -Shade 0 -Outline 1.8 -OutlineColor '#3d2b0a'
    Art-Fill (Star 63 41 13 5.4) -Color '#8f6a22' -Shade 0
    Strokes @(@(40, 66, 88, 66), @(46, 74, 82, 74)) '#5e4517' 2.8 0.9
    Art-Rivets -At 34, 22, 94, 22, 34, 78, 94, 78 -R 2.4 -Color '#d6b660' -Outline 1.1
    Art-Grain -Amount 0.018
}
function Slate-Chalk([double]$ox, [double]$oy, [double]$k) {
    # three rows: a chalk fish and its tally
    $cols = '#e9e6dc', '#e6d489', '#a9cbe0'; $tall = 3, 5, 2
    for ($r = 0; $r -lt 3; $r++) {
        $y = $oy + (10 + $r * 20) * $k; $c = $cols[$r]
        Art-Fill (P-Ellipse ($ox + 14 * $k) $y (9 * $k) (4.6 * $k)) -Stroke (2.2 * $k) -Color $c -Shade 0 -Opacity 0.95
        Strokes @(, @(($ox + 23 * $k), $y, ($ox + 29 * $k), ($y - 5 * $k), ($ox + 29 * $k), ($y + 5 * $k), ($ox + 23 * $k), $y)) $c (2.0 * $k) 0.95
        $t = @(); for ($i = 0; $i -lt $tall[$r]; $i++) { if ($i -eq 4) { $t += , @(($ox + 36 * $k), ($y + 5 * $k), ($ox + 62 * $k), ($y - 5 * $k)) } else { $t += , @(($ox + (39 + $i * 6.5) * $k), ($y - 6 * $k), ($ox + (39 + $i * 6.5) * $k), ($y + 6 * $k)) } }
        Strokes $t $c (2.4 * $k) 0.95
    }
}
function Paint-CatchBoard {
    New1 52
    Easel-Legs 88
    Flat (RR 15 8 113 92 4) $walnut -As fr
    Grain fr 15 8 113 92 8 '#2a1a10' 0.25
    Flat (RR 23 16 105 84 2) $slate 2.6 -S @{ Mottle = 0.1; MottleScale = 8; Shade = 0.15 } -As sl
    Art-Fill (P-Blob 70 60 26 12 10 0.3 4 3) -Color '#aab2b4' -Shade 0 -Opacity 0.1 -Feather 5 -Clip sl
    Slate-Chalk 31 20 1.0
    Flat (RR 11 90 117 98 2) $cedarD 3
    Flat (RR 84 86 98 91 1.5) '#eeeae0' 1.4
    Art-Grain -Amount 0.018
}
function Paint-CatchBoardRead {
    New1 53 128 1 4.5
    Flat (RR 8 9 120 119 5) $walnut -As fr
    Grain fr 5 9 123 119 8 '#2a1a10' 0.25
    Flat (RR 15 19 113 109 2) $slate 3 -S @{ Mottle = 0.1; MottleScale = 8; Shade = 0.15 }
    Slate-Chalk 22 24 1.3
}
function Paint-BarSign {
    New1 54
    Flat (P-Ellipse 64 115 25 7) $lacD
    Flat (RR 59 12 69 114 1) $lac 3
    Flat (RR 24 20 104 82 4) $walnut -As bd
    Grain bd 24 20 104 82 7 '#2a1a10' 0.25
    Flat (RR 35 24 93 74 2) $paper 2.6 -S @{ Mottle = 0.05; MottleScale = 10; Shade = 0.15 } -As pn
    Art-Fill (RR 38 27 90 71 1) -Stroke 1.3 -Color '#9a8a62' -Shade 0 -Opacity 0.6
    Art-Rivets -At 29, 25, 99, 25, 29, 77, 99, 77 -R 2.4 -Color '#2e2c2c' -Outline 0
    # a little tiled roof over the board
    Flat (P-Poly @(10, 22, 64, 6, 118, 22, 116, 29, 64, 15, 12, 29)) '#3b424d' -S @{ Shade = 0.35 } -As roof
    Strokes @(@(28, 16, 28, 26), @(46, 11, 46, 21), @(82, 11, 82, 21), @(100, 16, 100, 26)) '#1d2128' 1.6 0.7 -Clip roof
    Soft (P-Ellipse 64 9 5 4.5) '#3b424d' 2.2 -S @{ Round = 3 }
    Art-Grain -Amount 0.018
}
function Paint-MenuStand {
    New1 55 128 1.1
    Stand-Foot
    Flat (P-Poly @(24, 16, 104, 16, 113, 78, 15, 78)) $lac -As bd
    Flat (P-Poly @(32, 22, 96, 22, 103, 70, 25, 70)) $paper 2.6 -S @{ Shade = 0.15; Mottle = 0.05 } -As pp
    Stroke @(46, 30, 82, 30) $ink 3.6 0.9
    Strokes @(@(37, 40, 70, 40), @(36, 47, 78, 47), @(35, 54, 66, 54), @(34, 61, 74, 61)) '#4a443c' 2.2 0.75
    Strokes @(@(80, 40, 91, 40), @(86, 47, 93, 47), @(76, 54, 94, 54), @(84, 61, 95, 61)) '#8c3a30' 2.2 0.75
    Flat (RR 82 24 92 34 1.5) $red 1.4
    Flat (RR 11 75 117 84 2) $walnut 3
    Art-Grain -Amount 0.018
}
function Paint-FameScroll {
    New1 56
    Flat (RR 60 5 68 122 1) $lac 3
    Flat (RR 34 115 94 123 3) $lacD 3
    Flat (RR 27 14 101 110 1) $indigo 3 -S @{ Shade = 0.2 } -As mount
    Flat (RR 35 22 93 102 1) $paper 2.2 -S @{ Shade = 0.12; Mottle = 0.05; MottleScale = 10 } -As pp
    $rnd = New-Object System.Random 4; $d = @()
    foreach ($x in 84, 71, 58, 45) {
        $y = 28.0; $end = $(if ($x -gt 60) { 64 } else { 94 })
        while ($y -lt $end - 5) { $l = 4 + $rnd.NextDouble() * 9; if ($y + $l -gt $end) { $l = $end - $y }; $d += , @($x, $y, ($x + $rnd.NextDouble() * 1.6 - 0.8), ($y + $l)); if ($rnd.NextDouble() -lt 0.45) { $d += , @(($x - 3.5), ($y + 1.5), ($x + 3.5), ($y + 0.5)) }; $y += $l + 3.6 }
    }
    Strokes $d $ink 2.8 0.88 -Clip pp
    Flat (RR 18 8 110 17 3.5) $lac 3
    Flat (RR 22 106 106 114 3.5) $lac 3
    foreach ($x in 18, 110) { Soft (P-Ellipse $x 12.5 5 6) $brass 2 -S @{ Round = 3 } }
    foreach ($x in 22, 106) { Soft (P-Ellipse $x 110 4.5 5.5) $brass 2 -S @{ Round = 3 } }
    Art-Grain -Amount 0.018
}
function Paint-ScrollSeal {
    New1 57 64 0.34 4
    Soft (P-Blob 32 32 25 25 0 0.09 9 5) '#a5322b' 3.4 -S @{ Round = 6; Shade = 0.55 }
    Art-Fill (P-Ring 32 32 19 15) -Color '#d6ac48' -Shade 0.3 -Round 1.5
    Art-Fill (P-Ellipse 32 32 14 14) -Color '#7c221e' -Shade 0
    Strokes @(@(26, 27, 38, 27), @(32, 27, 32, 39), @(26, 36, 38, 36)) '#d6ac48' 2.6 0.95
}
function Paint-Certificate {
    New1 58
    Easel-Legs 96
    Flat (RR 22 8 106 100 3) $walnut -As fr
    Grain fr 22 8 106 100 8 '#2a1a10' 0.25
    Flat (RR 31 17 97 91 1) $paper 2.6 -S @{ Shade = 0.12; Mottle = 0.05; MottleScale = 10 } -As pp
    Art-Fill (RR 35.5 21.5 92.5 86.5 1) -Stroke 1.5 -Color '#a5863c' -Shade 0 -Opacity 0.8
    Stroke @(46, 31, 82, 31) $ink 3.6 0.9
    Strokes @(@(42, 41, 86, 41), @(42, 48, 86, 48), @(42, 55, 76, 55)) '#4a443c' 2 0.7
    Strokes @(, @(40, 78, 46, 72, 50, 79, 56, 73, 62, 77)) $ink 1.8 0.85 -T 0.5
    Soft (P-Blob 78 74 10 10 0 0.07 10 3) '#948b72' 1.8 -S @{ Round = 4; Shade = 0.4 }
    Art-Grain -Amount 0.018
}
function Paint-CertificateSeal {
    New1 59
    Flat (P-Poly @(72, 80, 78, 80, 77, 95, 73.5, 91, 70, 95)) '#a5322b' 1.6
    Flat (P-Poly @(79, 80, 85, 80, 87, 95, 83.5, 91, 80, 95)) '#a5322b' 1.6
    Soft (P-Blob 78 74 11 11 0 0.08 10 3) '#e3b94c' 2 -S @{ Round = 4; Shade = 0.5 }
    Art-Fill (P-Ring 78 74 7 5.2) -Color '#a67c22' -Shade 0
    Art-Fill (Star 78 74 4.4 1.9) -Color '#fff0b8' -Shade 0
    Art-Fill (P-Ellipse 74.5 70.5 3 1.4 -35) -Color '#ffffff' -Shade 0 -Opacity 0.7 -Feather 0.6
}
function Paint-CertificateGilt {
    New1 60
    Flat (RR 22 8 106 100 3) '#d9b24a' -S @{ Shade = 0.5; Round = 3.5; Grad = 0.2 } -As g
    Art-Fill (RR 26 12 102 96 2) -Stroke 1.4 -Color '#8a6418' -Shade 0 -Opacity 0.7 -Clip g
    Sheen 44 13 22 2.5 0 0.5 g '#fff4c4'
    Art-Rivets -At 26.5, 12.5, 101.5, 12.5, 26.5, 95.5, 101.5, 95.5 -R 2.6 -Color '#f0d37a' -Outline 1
    Art-Fill (RR 31 17 97 91 1) -Shade 0 -Blend Erase
    Art-Fill (RR 31 17 97 91 1) -Stroke 2.4 -Color $ink -Shade 0
}
function Paint-GuestBook {
    New1 61
    Flat (RR 16 90 27 122 2) $lacD 3; Flat (RR 101 90 112 122 2) $lacD 3
    Flat (RR 8 60 120 100 3) $lac -As ff
    Flat (RR 8 20 120 86 4) $walnut -As tt
    Grain tt 8 20 120 86 7 '#2a1a10' 0.25
    Flat (RR 13 25 97 81 3) $indigoD 3
    Flat (RR 17 27 55 77 2) $paper 2 -S @{ Shade = 0.12; Grad = 0.12; GradAngle = 0 } -As pl
    Flat (RR 55 27 93 77 2) $paper 2 -S @{ Shade = 0.12 } -As pr
    Art-Fill (RR 49 27 55 77 0) -Color '#5a4a30' -Shade 0 -Opacity 0.3 -Feather 2 -Clip pl
    Art-Fill (RR 55 27 61 77 0) -Color '#5a4a30' -Shade 0 -Opacity 0.3 -Feather 2 -Clip pr
    Strokes @(@(22, 34, 48, 34), @(22, 41, 46, 41), @(22, 48, 49, 48), @(22, 55, 42, 55), @(22, 62, 48, 62), @(22, 69, 38, 69)) '#3a342c' 2 0.75
    Strokes @(@(62, 34, 88, 34), @(62, 41, 84, 41), @(62, 48, 76, 48)) '#3a342c' 2 0.75
    Flat (RR 80 64 88 72 1) $red 1.2
    Flat (P-Poly @(51, 76, 59, 76, 59, 96, 55, 92, 51, 96)) $red 1.8
    # the brush on its rest
    Flat (RR 101 62 115 68 2) '#2b3550' 1.6
    Flat (RR 105.5 28 110.5 64 2) '#b99a5a' 1.8
    Soft (P-Drop 108 62 16 7 90) '#1d1a1a' 1.6 -S @{ Round = 3 }
    Art-Grain -Amount 0.018
}
if (Want 'CriticPlaque') { Paint-CriticPlaque; Save 'CriticPlaque' }
if (Want 'CatchBoard') { Paint-CatchBoard; Save 'CatchBoard' }
if (Want 'CatchBoardRead') { Paint-CatchBoardRead; Save 'CatchBoardRead' }
if (Want 'BarSign') { Paint-BarSign; Save 'BarSign' }
if (Want 'MenuStand') { Paint-MenuStand; Save 'MenuStand' }
if (Want 'FameScroll') { Paint-FameScroll; Save 'FameScroll' }
if (Want 'ScrollSeal') { Paint-ScrollSeal; Save 'ScrollSeal' }
if (Want 'Certificate') { Paint-Certificate; Save 'Certificate' }
if (Want 'CertificateSeal') { Paint-CertificateSeal; Save 'CertificateSeal' }
if (Want 'CertificateGilt') { Paint-CertificateGilt; Save 'CertificateGilt' }
if (Want 'GuestBook') { Paint-GuestBook; Save 'GuestBook' }

# =============================================================================================== shelves, cask, rack, bowl
function Paint-BottleShelf {
    # code stands bottles on the two boards: rows end at y 61 and y 113, x = 33 / 64 / 95
    New1 62
    Flat (RR 17 116 29 124 1.5) $lacD 3; Flat (RR 99 116 111 124 1.5) $lacD 3
    Flat (RR 12 8 116 121 3) $walnut -As body
    Grain body 12 8 116 121 6 '#2a1a10' 0.25 -V
    foreach ($r in @(@(14, 61), @(68, 113))) {
        Flat (RR 19 $r[0] 109 $r[1] 1) '#4a3327' 2.6 -S @{ Shade = 0.1; Grad = 0.25; GradAngle = 270 } -As rec
        Shade 19 $r[0] 109 ($r[0] + 9) 0.5 rec 3
        Grain rec 19 $r[0] 109 $r[1] 5 '#8a6648' 0.12 -V -Seed 3
    }
    Flat (RR 10 60 118 68 1.5) '#94693f' 2.6
    Flat (RR 10 112 118 120 1.5) '#94693f' 2.6
    Flat (RR 7 4 121 13 2.5) '#94693f' 3
    Art-Grain -Amount 0.018
}
function Paint-ShelfBottle {
    # tinted by code (multiply): keep it pale
    Art-New -Width 64 -Height 128 -SS 3 -Seed 63 -DrawSize 0.3 -Line 5; $script:L = 5
    Soft (P-Curve @(24, 14, 40, 14, 41, 40, 55, 62, 56, 116, 50, 121, 14, 121, 8, 116, 9, 62, 23, 40) 0.25) '#e9e9e9' 5 -S @{ Round = 10; Dome = 0.2; Shade = 0.5 } -As b
    Sheen 20 80 4 26 4 0.5 b
    Flat (RR 16 72 48 104 2) '#ffffff' 2.6 -S @{ Shade = 0.1 }
    Strokes @(@(32, 78, 32, 98), @(25, 84, 39, 84)) '#3a3a3a' 3.4 0.85
    Flat (RR 21 7 43 19 3) '#8c8c8c' 4
}
function Pot([double]$x, [double]$y, [double]$w, [double]$h, [string]$c, [string]$band) {
    Flat (P-Poly @(($x - $w), $y, ($x + $w), $y, ($x + $w * 0.72), ($y + $h), ($x - $w * 0.72), ($y + $h))) $c 2.6 -S @{ Shade = 0.4; Round = 4 } -As pot
    if ($band) { Stroke @(($x - $w), ($y + $h * 0.45), ($x + $w), ($y + $h * 0.45)) $band 3 0.9 -Clip pot }
    Flat (RR ($x - $w - 2) ($y - 3) ($x + $w + 2) ($y + 3) 2) $c 2.2
}
function Herb([double]$x, [double]$y, [double]$r, [string]$c, [int]$seed, [int]$n = 6) {
    $rnd = New-Object System.Random $seed; $ps = @()
    for ($i = 0; $i -lt $n; $i++) { $a = $rnd.NextDouble() * 6.283; $d = $rnd.NextDouble() * $r * 0.7; $ps += P-Blob ($x + [Math]::Cos($a) * $d) ($y + [Math]::Sin($a) * $d * 0.7) ($r * 0.55) ($r * 0.42) ($rnd.NextDouble() * 180) 0.2 4 ($seed + $i) }
    Art-Fill $ps -Color $c -Outline 2.4 -Shade 0.5 -Round 4 -Dome 0.2 -Mottle 0.12 -MottleScale 4 -As herb
    $v = @(); for ($i = 0; $i -lt 5; $i++) { $a = $rnd.NextDouble() * 6.283; $v += , @($x, ($y + $r * 0.4), ($x + [Math]::Cos($a) * $r * 0.8), ($y + [Math]::Sin($a) * $r * 0.6)) }
    Strokes $v (Art-Tone $c 0.55) 1.3 0.5 -Clip herb
}
function Paint-HerbShelf {
    New1 64 128 1.1
    Flat (RR 12 8 22 123 2) $walnut 3.4; Flat (RR 106 8 116 123 2) $walnut 3.4
    # top row
    Herb 39 32 13 '#6f5a70' 3; Herb 64 30 13 '#6f9a4c' 5; Herb 90 32 13 '#4d7140' 8 8
    Pot 39 42 10 16 '#dcd6c6' $indigo; Pot 64 42 10 16 '#a5613f' ''; Pot 90 42 10 16 '#2f3c5e' '#dcd6c6'
    Flat (RR 8 58 120 66 2) '#94693f' 3.2
    Herb 46 82 16 '#5f8a45' 11 7; Herb 85 84 15 '#7aa052' 14 7
    Pot 46 92 13 18 '#2f3c5e' '#dcd6c6'; Pot 85 92 13 18 '#dcd6c6' $red
    Flat (RR 8 110 120 118 2) '#94693f' 3.2
    Art-Grain -Amount 0.018
}
function Paint-SoyCask {
    New1 65 160 1.25 4.2
    Soft (P-Curve @(30, 40, 130, 40, 143, 88, 132, 136, 80, 149, 28, 136, 17, 88) 0.42) $cedar -S @{ Round = 20; Dome = 0.25; Shade = 0.6 } -As body
    $st = @(); foreach ($x in -44, -27, -9, 9, 27, 44) { $st += , @((80 + $x * 0.92), 46, (80 + $x * 1.12), 92, (80 + $x * 0.95), 146) }
    Strokes $st '#4a2f17' 1.8 0.4 -Clip body -T 0.5
    # hoops of twisted bamboo
    foreach ($h in @(@(64, 9), @(78, 9), @(124, 10))) {
        $y = $h[0]
        Art-Fill (P-Line @(14, ($y - 3), 80, ($y + 7), 146, ($y - 3)) 0.5) -Stroke $h[1] -Color '#b5ab6a' -Shade 0 -Outline 2 -Clip body -As hoop
        $tw = @(); for ($x = 22; $x -lt 142; $x += 9) { $yy = $y + 7 - 10 * [Math]::Pow((($x - 80) / 66.0), 2); $tw += , @($x, ($yy + 4), ($x + 6), ($yy - 4)) }
        Strokes $tw '#5f5a2a' 1.6 0.7 -Clip hoop
    }
    # the lid
    Flat (P-Ellipse 80 40 53 17) '#d9b888' -S @{ Shade = 0.25; Round = 3 } -As lid
    Strokes @(@(54, 26, 50, 55), @(80, 23, 80, 57), @(106, 26, 110, 55)) '#4a2f17' 1.6 0.4 -Clip lid
    Art-Fill (P-Ellipse 80 40 47 13) -Stroke 1.6 -Color '#4a2f17' -Shade 0 -Opacity 0.4
    Soft (P-Ellipse 96 39 8 4.5) $lacD 2 -S @{ Round = 3 }
    # paper label and the tap
    Flat (RR 60 90 100 116 1) $paper 2.4 -S @{ Shade = 0.15 }
    Strokes @(@(80, 94, 80, 112), @(70, 99, 90, 99), @(72, 107, 88, 107)) $ink 3.2 0.85
    Flat (RR 74 124 86 141 2) $lacD 2.4
    Flat (RR 67 121 93 127 2) $lac 2.4
    Art-Grain -Amount 0.018
}
function Paint-IceSaw {
    New1 66
    Flat (RR 8 115 36 123 2) $lacD 3; Flat (RR 92 115 120 123 2) $lacD 3
    Flat (RR 17 12 27 118 2) $walnut 3.4 -As p1; Flat (RR 101 12 111 118 2) $walnut 3.4 -As p2
    Flat (RR 12 20 116 28 2) '#94693f' 3
    Flat (RR 20 84 108 91 2) '#94693f' 3
    # the two-handed saw across two pegs
    $t = @(14, 40, 114, 46, 114, 60); for ($x = 110; $x -ge 18; $x -= 8) { $yb = 68 - ($x - 14) * 0.08; $t += ($x - 2); $t += ($yb + 8); $t += ($x - 6); $t += $yb }
    Flat (P-Poly $t) '#b9c1c4' 2.6 -S @{ Shade = 0.25; Round = 1.5; Grad = 0.2; GradAngle = 90 } -As blade
    Stroke @(18, 45, 110, 50) '#eef2f2' 1.6 0.7 -Clip blade
    Flat (RR 4 34 15 78 4) $lacD 3; Flat (RR 113 38 124 70 4) $lacD 3
    Art-Rivets -At 40, 46, 88, 49 -R 3 -Color '#2e2c2c' -Outline 0
    # tongs hung on the lower rail
    Art-Fill (P-Line @(64, 92, 50, 100, 48, 112, 58, 121) 0.5), (P-Line @(64, 92, 78, 100, 80, 112, 70, 121) 0.5) -Stroke 4 -Color '#5d6468' -Shade 0 -Outline 2
    Soft (P-Ellipse 64 91 5 5) '#8d9396' 2 -S @{ Round = 3 }
    Art-Grain -Amount 0.018
}
function Paint-CatBowl {
    New1 67 128 0.8 5
    Soft (P-Ellipse 64 72 54 42) '#3a4f78' -S @{ Round = 12; Dome = 0.2; Shade = 0.55 } -As out
    Soft (P-Ellipse 64 60 50 34) '#6079a6' 3 -S @{ Round = 3; Dome = 0; Shade = 0.3 }
    Soft (P-Ellipse 64 61 42 27) '#e2dbc7' 2.6 -S @{ Round = 3; Dome = 0; Shade = 0.1; InnerDark = 0.5 } -As inn
    Art-Fill (P-Ellipse 64 52 40 12) -Color '#3a3020' -Shade 0 -Opacity 0.22 -Feather 5 -Clip inn
    # a fish bone glazed on the bottom, a paw on the wall
    Strokes @(@(44, 64, 80, 64), @(52, 58, 52, 70), @(60, 57, 60, 71), @(68, 58, 68, 70)) '#6079a6' 2.4 0.75 -Clip inn
    Art-Fill (P-Poly @(80, 64, 90, 57, 88, 64, 90, 71)), (P-Ellipse 41 64 5 5) -Color '#6079a6' -Shade 0 -Opacity 0.75 -Clip inn
    Art-Fill (P-Ellipse 64 104 5.5 4.5), (P-Ellipse 55 97 3 3), (P-Ellipse 64 95 3 3), (P-Ellipse 73 97 3 3) -Color '#e8e3d5' -Shade 0 -Clip out
    Art-Grain -Amount 0.015
}
if (Want 'BottleShelf') { Paint-BottleShelf; Save 'BottleShelf' }
if (Want 'ShelfBottle') { Paint-ShelfBottle; Save 'ShelfBottle' }
if (Want 'HerbShelf') { Paint-HerbShelf; Save 'HerbShelf' }
if (Want 'SoyCask') { Paint-SoyCask; Save 'SoyCask' }
if (Want 'IceSaw') { Paint-IceSaw; Save 'IceSaw' }
if (Want 'CatBowl') { Paint-CatBowl; Save 'CatBowl' }

# =============================================================================================== tanks, ice box, planter, screen
function Ice-Chunks([string]$clip, [double]$x0, [double]$y0, [double]$x1, [double]$y1, [int]$n, [int]$seed) {
    # sawn blocks: angular, pale, blue in the shadow
    $chunks = @(); $rnd = New-Object System.Random $seed
    for ($i = 0; $i -lt $n; $i++) {
        $cx = $x0 + (($i % 7) + 0.2 + $rnd.NextDouble() * 0.6) / 7.0 * ($x1 - $x0); $cy = $y0 + $rnd.NextDouble() * ($y1 - $y0); $r = 11 + $rnd.NextDouble() * 7; $p = @(); $a0 = $rnd.NextDouble() * 90
        for ($k = 0; $k -lt 5; $k++) { $a = ($a0 + $k * 72 + $rnd.NextDouble() * 30) * [Math]::PI / 180; $q = $r * (0.75 + $rnd.NextDouble() * 0.4); $p += ($cx + [Math]::Cos($a) * $q); $p += ($cy + [Math]::Sin($a) * $q * 0.8) }
        $chunks += P-Poly $p
    }
    Art-Fill $chunks -Color '#eaf4f6' -Shade 0.6 -Round 4 -Dome 0 -Shadow '#8fb4c2' -Outline 1.4 -OutlineColor '#5f8794' -OutlineOpacity 0.9 -Clip $clip
}
function Paint-IceBox {
    Art-New -Width 256 -Height 140 -SS 3 -Seed 68 -DrawSize 2.2 -Line 4; $script:L = 4
    Flat (RR 8 70 248 134 4) '#6a4a31' -As ff
    Grain ff 8 100 248 134 22 '#1c110a' 0.35 -V
    foreach ($x in 44, 200) { Flat (RR $x 98 ($x + 12) 134 1) '#3c4144' 2.2; Art-Rivets -At ($x + 6), 108, ($x + 6), 124 -R 2.2 -Color '#8d9396' -Outline 0.9 }
    Art-Fill (P-Line @(104, 112, 128, 124, 152, 112) 0.5) -Stroke 4 -Color '#c5b488' -Shade 0 -Outline 1.8
    Art-Rivets -At 104, 111, 152, 111 -R 3.4 -Color '#3c4144' -Outline 1
    Shade 8 98 248 105 0.4 ff 1.5
    Flat (RR 8 6 248 100 5) $walnut -As rim
    Grain rim 8 6 248 100 10 '#2a1a10' 0.25
    Flat (RR 20 17 236 89 3) '#c2a65e' 2.6 -S @{ Shade = 0.1; Mottle = 0.1; MottleScale = 4 } -As straw
    $rnd = New-Object System.Random 5; $s1 = @(); $s2 = @()
    for ($i = 0; $i -lt 70; $i++) {
        $t = $rnd.NextDouble(); $per = $rnd.Next(4); $a = $rnd.NextDouble() * 3.14; $l = 5 + $rnd.NextDouble() * 6
        if ($per -eq 0) { $x = 22 + $t * 212; $y = 19 + $rnd.NextDouble() * 6 } elseif ($per -eq 1) { $x = 22 + $t * 212; $y = 81 + $rnd.NextDouble() * 6 } elseif ($per -eq 2) { $x = 22 + $rnd.NextDouble() * 7; $y = 19 + $t * 68 } else { $x = 227 + $rnd.NextDouble() * 7; $y = 19 + $t * 68 }
        $seg = @($x, $y, ($x + [Math]::Cos($a) * $l), ($y + [Math]::Sin($a) * $l)); if ($i % 2) { $s1 += , $seg } else { $s2 += , $seg }
    }
    Strokes $s1 '#6f5a22' 1.4 0.7 -Clip straw; Strokes $s2 '#eedc9a' 1.4 0.8 -Clip straw
    Flat (RR 31 26 225 80 7) '#bcd3da' 2.2 -S @{ Shade = 0.15; Mottle = 0.12; MottleScale = 6; OutlineColor = '#4f6d78' } -As ice
    Ice-Chunks ice 38 34 218 72 21 21
    Sheen 80 40 40 5 -8 0.3 ice
    Art-Grain -Amount 0.018
}
function Tank-Water([double]$x0, [double]$y0, [double]$x1, [double]$y1, [int]$seed, [int]$rip) {
    Art-Water (RR $x0 $y0 $x1 $y1 3) -Color '#4f93a0' -Deep '#2b6170' -Outline 2.8 -Ripples $rip -As pool -Seed $seed
}
function Tank-Floor([double]$x0, [double]$x1, [double]$y, [int]$seed, [string]$clip = 'pool') {
    # pale gravel and weed seen through the water
    $rnd = New-Object System.Random $seed; $g = @()
    for ($i = 0; $i -lt 40; $i++) { $g += P-Ellipse ($x0 + $rnd.NextDouble() * ($x1 - $x0)) ($y + $rnd.NextDouble() * 12) (2 + $rnd.NextDouble() * 2.5) (1.6 + $rnd.NextDouble() * 1.5) }
    Art-Fill $g -Color '#d8c89a' -Shade 0 -Opacity 0.5 -Clip $clip
}
function Weed([double]$x, [double]$y, [double]$h, [string]$clip = 'pool') {
    Art-Fill (P-Line @($x, $y, ($x - 5), ($y - $h * 0.5), ($x + 2), ($y - $h)) 0.5), (P-Line @(($x + 7), $y, ($x + 12), ($y - $h * 0.4), ($x + 8), ($y - $h * 0.8)) 0.5), (P-Line @(($x - 7), $y, ($x - 12), ($y - $h * 0.3), ($x - 9), ($y - $h * 0.6)) 0.5) -Stroke 3.2 -Color '#3f7a4c' -Shade 0 -Opacity 0.75 -Clip $clip
}
function Glass-Front([double]$x0, [double]$y0, [double]$x1, [double]$y1) {
    Flat (RR $x0 $y0 $x1 $y1 2) '#3a7886' 2.4 -S @{ Shade = 0.1; Grad = 0.35; GradAngle = 90; Grad2 = '#1f4854' } -As gf
    Stroke @(($x0 + 2), ($y0 + 4), ($x1 - 2), ($y0 + 4)) '#bfe6ea' 1.6 0.55 -Clip gf
    Art-Fill (P-Poly @(($x0 + 22), $y0, ($x0 + 40), $y0, ($x0 + 28), $y1, ($x0 + 10), $y1)), (P-Poly @(($x0 + 48), $y0, ($x0 + 54), $y0, ($x0 + 42), $y1, ($x0 + 36), $y1)), (P-Poly @(($x1 - 50), $y0, ($x1 - 36), $y0, ($x1 - 48), $y1, ($x1 - 62), $y1)) -Color '#ffffff' -Shade 0 -Opacity 0.2 -Clip gf
}
function Paint-FishTank {
    Art-New -Width 256 -Height 145 -SS 3 -Seed 69 -DrawSize 2.3 -Line 4; $script:L = 4
    $fr = '#4b5358'
    Flat (RR 8 76 248 139 4) '#3a4146' -As ff
    Glass-Front 17 112 239 131
    Flat (RR 8 6 248 110 5) $fr -As rim
    Art-Rivets -At 14, 12, 242, 12, 14, 104, 242, 104 -R 2.6 -Color '#8d9396' -Outline 1
    Tank-Water 19 17 237 99 3 6
    Tank-Floor 24 232 82 4
    Weed 44 96 26; Weed 150 97 20
    Art-Fill (P-Poly @(40, 17, 66, 17, 30, 99, 19, 99, 19, 60)), (P-Poly @(84, 17, 92, 17, 56, 99, 48, 99)) -Color '#ffffff' -Shade 0 -Opacity 0.12 -Clip pool
    # the pump in the north-east corner, its pipe, its bubbles
    Flat (RR 204 5 246 28 3) '#737b80' 3 -S @{ Shade = 0.4 }
    Flat (RR 211 8 225 21 2) '#2a2f33' 1.6
    Art-Rivets -At 236, 15 -R 3.4 -Color '#c9a04a' -Outline 1.2
    Art-Fill (P-Line @(206, 24, 200, 34, 200, 46) 0.5) -Stroke 4.5 -Color '#5d6468' -Shade 0 -Outline 1.8
    foreach ($b in @(@(194, 52, 3.2), @(204, 58, 2.4), @(197, 64, 2), @(188, 60, 1.8))) { Art-Fill (P-Ring $b[0] $b[1] $b[2] ($b[2] - 1.1)) -Color '#e6f6f7' -Shade 0 -Opacity 0.85 }
    Art-Grain -Amount 0.015
}
function Paint-ShowTank {
    Art-New -Width 368 -Height 145 -SS 3 -Seed 70 -DrawSize 3.3 -Line 4; $script:L = 4
    Flat (RR 8 76 360 139 4) $lacD -As ff
    Glass-Front 18 112 350 131
    Flat (RR 8 9 360 110 5) $lac -As rim
    Grain rim 8 9 360 110 8 '#d9a877' 0.12
    Tank-Water 20 20 348 99 5 8
    Art-Fill (RR 60 20 308 44 2) -Color '#ffe9a8' -Shade 0 -Opacity 0.3 -Feather 9 -Clip pool
    Tank-Floor 26 342 83 6
    # rocks and weed on the bottom
    Art-Fill (P-Blob 262 78 26 15 10 0.22 5 3), (P-Blob 286 86 16 10 0 0.2 4 5) -Color '#5d6a6c' -Shade 0.5 -Round 6 -Outline 1.8 -OutlineOpacity 0.6 -Opacity 0.8 -Clip pool
    Art-Fill (P-Blob 78 86 18 10 0 0.22 5 8) -Color '#5d6a6c' -Shade 0.5 -Round 6 -Outline 1.8 -OutlineOpacity 0.6 -Opacity 0.8 -Clip pool
    Weed 104 97 30; Weed 236 96 24; Weed 322 97 22
    Art-Fill (P-Poly @(44, 20, 72, 20, 34, 99, 20, 99, 20, 64)), (P-Poly @(92, 20, 100, 20, 62, 99, 54, 99)) -Color '#ffffff' -Shade 0 -Opacity 0.12 -Clip pool
    # brass corners and the lamp hood over the north rim
    foreach ($c in @(@(8, 9, 26, 27), @(342, 9, 360, 27), @(8, 92, 26, 110), @(342, 92, 360, 110))) { Flat (RR $c[0] $c[1] $c[2] $c[3] 3) $brass 2.6 -S @{ Shade = 0.4 }; Art-Rivets -At (($c[0] + $c[2]) / 2), (($c[1] + $c[3]) / 2) -R 2.6 -Color '#5e4517' -Outline 0 }
    Flat (RR 86 5 282 20 5) $brass 3 -S @{ Shade = 0.5; Round = 5; Grad = 0.25; GradAngle = 90 } -As hood
    Sheen 150 9 60 2.2 0 0.45 hood '#fff0c0'
    Strokes @(@(120, 5, 120, 20), @(248, 5, 248, 20)) '#5e4517' 1.6 0.7 -Clip hood
    Art-Fill (RR 96 19 272 24 2) -Color '#fff1b8' -Shade 0 -Outline 1.4 -OutlineColor '#5e4517'
    Art-Grain -Amount 0.015
}
function Paint-BarPlanter {
    Art-New -Width 256 -Height 134 -SS 3 -Seed 71 -DrawSize 2.1 -Line 4; $script:L = 4
    Flat (RR 8 74 248 128 4) $cedarD -As ff
    Grain ff 8 100 248 128 20 '#3a2410' 0.32 -V
    foreach ($x in 26, 222) { Flat (RR $x 100 ($x + 8) 128 1) '#3c4144' 2 }
    Shade 8 99 248 106 0.4 ff 1.5
    Flat (RR 8 16 248 102 5) $cedar -As rim
    Grain rim 8 16 248 102 10 '#5a3a1c' 0.25
    Flat (RR 21 28 235 91 3) '#2e231c' 2.8 -S @{ Shade = 0.1; Mottle = 0.25; MottleScale = 4 } -As soil
    Strokes @(@(26, 44, 80, 46, 150, 43, 230, 45), @(26, 60, 90, 62, 160, 59, 230, 61), @(26, 76, 70, 78, 150, 75, 230, 77)) '#5a4636' 3 0.55 -Clip soil -T 0.5
    Art-Scatter -In soil -Kind Spot -Count 40 -Size 1.4, 2.8 -Color '#6a5544' -Opacity 0.7 -Seed 6
    Shade 21 28 235 36 0.45 soil 3
    # the hoop with its shaded lamp
    Art-Fill (P-Line @(90, 24, 100, 10, 128, 6, 156, 10, 166, 24) 0.5) -Stroke 4.2 -Color '#4a5054' -Shade 0 -Outline 2
    Art-Rivets -At 90, 23, 166, 23 -R 4 -Color '#3c4144' -Outline 1.4
    Art-Fill (P-Ellipse 128 30 9 6) -Color '#fff1b8' -Shade 0 -Outline 1.6 -OutlineColor '#5e4517'
    Flat (P-Poly @(118, 9, 138, 9, 147, 28, 109, 28)) $brass 2.8 -S @{ Shade = 0.45; Round = 3 } -As shade
    Sheen 122 17 4 8 20 0.4 shade '#fff0c0'
    Art-Grain -Amount 0.018
}
function Paint-PaintedScreen {
    Art-New -Width 280 -Height 160 -SS 3 -Seed 72 -DrawSize 2.1 -Line 4; $script:L = 4
    $xs = 8, 74, 140, 206, 272; $ty = 24, 10, 24, 10, 24; $h = 124
    for ($i = 0; $i -lt 4; $i++) {
        $a = $xs[$i]; $b = $xs[$i + 1]; $ya = $ty[$i]; $yb = $ty[$i + 1]
        Flat (P-Poly @($a, $ya, $b, $yb, $b, ($yb + $h), $a, ($ya + $h))) '#211a1a' -S @{ Shade = 0.2 }
        $gold = $(if ($i % 2 -eq 0) { '#d0aa58' } else { '#b08c42' })
        Flat (P-Poly @(($a + 6), ($ya + 7), ($b - 6), ($yb + 7), ($b - 6), ($yb + $h - 7), ($a + 6), ($ya + $h - 7))) $gold 2 -S @{ Shade = 0.1; Grad = 0.3; GradAngle = 90; Grad2 = '#8f6f38'; Mottle = 0.06; MottleScale = 12 } -As "g$i"
    }
    Art-MaskOp -In g0 -Union g1 -As ga; Art-MaskOp -In ga -Union g2 -As gb; Art-MaskOp -In gb -Union g3 -As gold
    Art-Clip gold {
        # a dull red sun, mist, the water's edge
        Art-Fill (P-Ellipse 226 46 17 17) -Color '#a8433a' -Shade 0.2 -Round 5
        Art-Fill (RR 20 60 260 68 4), (RR 150 78 270 84 3) -Color '#f1e2b0' -Shade 0 -Opacity 0.4 -Feather 3
        Art-Fill (P-Curve @(8, 128, 80, 118, 150, 126, 220, 118, 272, 126, 272, 160, 8, 160) 0.4) -Color '#4d6a66' -Shade 0 -Opacity 0.75
        # reeds
        $rnd = New-Object System.Random 8; $reeds = New-Object System.Collections.Generic.List[object]; $heads = New-Object System.Collections.Generic.List[object]
        foreach ($bx in 22, 36, 52, 170, 186, 200, 240, 256, 62, 214) {
            $top = 52 + $rnd.NextDouble() * 34; $lean = $rnd.NextDouble() * 16 - 8
            $reeds.Add((P-Line @($bx, 146, ($bx + $lean * 0.4), (($top + 146) / 2), ($bx + $lean), $top) 0.5))
            if ($rnd.NextDouble() -lt 0.6) { $heads.Add((P-Ellipse ($bx + $lean) ($top + 5) 2.6 8 ($lean * 1.5))) }
        }
        Art-Fill $reeds.ToArray() -Stroke 2.6 -Color '#33492c' -Shade 0
        Art-Fill $heads.ToArray() -Color '#5a3f24' -Shade 0
        # the heron: legs, body, neck, head, beak
        Art-Fill (P-Line @(118, 104, 116, 140) 0), (P-Line @(128, 104, 132, 122, 126, 140) 0) -Stroke 2.4 -Color '#2a2420' -Shade 0
        Art-Fill (P-Almond 120 94 30 15 0.9 -18) -Color '#f1eee4' -Shade 0.5 -Round 7 -Outline 2.2
        Art-Fill (P-Poly @(92, 100, 78, 112, 100, 106)) -Color '#3a3a40' -Shade 0 -Outline 1.6
        Art-Fill (P-Line @(140, 88, 152, 74, 140, 60, 150, 48) 0.6) -Stroke 6.5 -Color '#f1eee4' -Shade 0 -Outline 2.2
        Art-Fill (P-Ellipse 152 46 8 6 -10) -Color '#f1eee4' -Shade 0.4 -Round 3 -Outline 2.2
        Art-Fill (P-Poly @(158, 43, 180, 49, 158, 50)) -Color '#c9983a' -Shade 0 -Outline 1.6
        Art-Fill (P-Ellipse 154 45 1.6 1.6) -Color '#131316' -Shade 0
        Art-Fill (P-Line @(148, 42, 138, 38, 130, 40) 0.5) -Stroke 2 -Color '#2a2420' -Shade 0
    }
    # the folds
    foreach ($i in 1, 2, 3) { Stroke @($xs[$i], ($ty[$i] + 2), $xs[$i], ($ty[$i] + $h - 2)) '#0c0a0a' 2.2 1 }
    Art-Grain -Amount 0.018
}
if (Want 'IceBox') { Paint-IceBox; Save 'IceBox' }
if (Want 'FishTank') { Paint-FishTank; Save 'FishTank' }
if (Want 'ShowTank') { Paint-ShowTank; Save 'ShowTank' }
if (Want 'BarPlanter') { Paint-BarPlanter; Save 'BarPlanter' }
if (Want 'PaintedScreen') { Paint-PaintedScreen; Save 'PaintedScreen' }

# =============================================================================================== the bar's seasonal ornament (drawn 0.8 cell, on its north-east corner)
function Dress-Vase {
    Soft (P-Curve @(52, 82, 76, 82, 84, 102, 78, 119, 50, 119, 44, 102) 0.4) '#dcd6c6' 4.5 -S @{ Round = 10; Dome = 0.25; Shade = 0.5 } -As vase
    Strokes @(@(40, 100, 88, 100), @(40, 107, 88, 107)) $indigo 3 0.9 -Clip vase
    Flat (RR 50 80 78 87 3) '#dcd6c6' 3.4
}
function Dress-Branch { Art-Fill (P-Line @(64, 84, 60, 62, 44, 44, 30, 22) 0.5), (P-Line @(58, 58, 78, 44, 98, 36) 0.5), (P-Line @(46, 46, 60, 26, 62, 12) 0.5) -Stroke 4.5 -Color '#3d2a20' -Shade 0 -Outline 1.8 }
function Paint-DressSpring {
    New1 81 128 0.8 4.5
    Dress-Branch; Dress-Vase
    foreach ($b in @(@(30, 22, 10), @(46, 44, 9), @(62, 12, 9), @(98, 36, 10), @(78, 46, 9), @(60, 30, 8), @(84, 26, 7), @(40, 62, 7), @(20, 40, 7))) {
        $pet = @(); for ($k = 0; $k -lt 5; $k++) { $a = ($k * 72 - 90) * [Math]::PI / 180; $pet += P-Ellipse ($b[0] + [Math]::Cos($a) * $b[2] * 0.5) ($b[1] + [Math]::Sin($a) * $b[2] * 0.5) ($b[2] * 0.52) }
        Art-Fill $pet -Color '#eebfca' -Outline 2 -Shade 0.3 -Round 3 -Dome 0
        Art-Fill (P-Ellipse $b[0] $b[1] ($b[2] * 0.25)) -Color '#b5566a' -Shade 0
    }
}
function Maple([double]$cx, [double]$cy, [double]$R, [double]$rot) {
    $prof = @(@(0, 1.0), @(24, 0.42), @(52, 0.9), @(78, 0.38), @(108, 0.68), @(140, 0.3), @(180, 0.22), @(220, 0.3), @(252, 0.68), @(282, 0.38), @(308, 0.9), @(336, 0.42))
    $p = @(); foreach ($q in $prof) { $a = ($rot + $q[0]) * [Math]::PI / 180; $p += ($cx + [Math]::Cos($a) * $R * $q[1]); $p += ($cy + [Math]::Sin($a) * $R * $q[1]) }
    P-Poly $p
}
function Paint-DressFall {
    New1 82 128 0.8 4.5
    Dress-Branch; Dress-Vase
    $cols = '#c9562c', '#d98b2c', '#a8382a', '#d9a53a'; $k = 0
    foreach ($b in @(@(28, 24, 16, 10), @(48, 50, 14, 40), @(64, 21, 14, 70), @(98, 38, 16, 20), @(78, 56, 13, 50), @(86, 20, 12, 30))) {
        Art-Fill (Maple $b[0] $b[1] ($b[2] * 1.15) ($b[3] - 90)) -Color $cols[$k % 4] -Outline 2 -Shade 0.3 -Round 2 -Dome 0
        Stroke @($b[0], $b[1], ($b[0] + [Math]::Cos(($b[3] - 90) * 0.01745) * $b[2] * 0.7), ($b[1] + [Math]::Sin(($b[3] - 90) * 0.01745) * $b[2] * 0.7)) '#5a1c12' 1.4 0.6
        $k++
    }
}
function Paint-DressSummer {
    New1 83 128 0.8 4.5
    # a wind chime on a little bamboo bracket
    Flat (RR 20 108 60 120 3) $lacD 4
    Flat (RR 26 14 36 112 2) '#a99a5a' 4 -As pole
    Strokes @(@(26, 40, 36, 40), @(26, 76, 36, 76)) '#5f5a2a' 2 0.8 -Clip pole
    Flat (RR 28 14 88 23 3) '#a99a5a' 4
    Stroke @(78, 22, 78, 36) $ink 2 1
    Stroke @(78, 60, 78, 78) $ink 2 1
    Soft (P-Curve @(58, 62, 58, 46, 78, 32, 98, 46, 98, 62) 0.5) '#a9d3da' 4 -S @{ Round = 10; Dome = 0.3; Shade = 0.45 } -As bell
    Sheen 68 46 4 8 25 0.6 bell
    Art-Fill (P-Ellipse 82 52 6 4), (P-Poly @(88, 52, 94, 47, 94, 57)) -Color '#c9562c' -Shade 0 -Clip bell
    Flat (P-Poly @(70, 78, 86, 76, 90, 116, 74, 118)) $paper 3.4 -S @{ Shade = 0.15 }
    Strokes @(, @(79, 84, 81, 96, 80, 110)) $indigo 3 0.9 -T 0.5
}
function Paint-DressWinter {
    New1 84 128 0.8 4.5
    # a brazier of coals
    foreach ($x in 34, 84) { Flat (RR $x 106 ($x + 10) 122 2) '#1f1818' 3.4 }
    Soft (P-Curve @(18, 62, 110, 62, 104, 96, 90, 112, 38, 112, 24, 96) 0.4) '#34446e' 4.5 -S @{ Round = 12; Dome = 0.2; Shade = 0.55 } -As pot
    Strokes @(@(16, 86, 112, 86), @(16, 93, 112, 93)) '#dcd6c6' 3 0.85 -Clip pot
    Soft (P-Ellipse 64 62 47 16) '#4a5d8c' 4 -S @{ Round = 3; Dome = 0; Shade = 0.3 }
    Soft (P-Ellipse 64 63 39 11) '#9a958c' 2.6 -S @{ Round = 3; Dome = 0; Shade = 0.1; Mottle = 0.15; MottleScale = 3 } -As ash
    foreach ($c in @(@(50, 62, 9, 6), @(68, 59, 10, 6), @(82, 65, 8, 5), @(62, 67, 8, 5))) { Soft (P-Blob $c[0] $c[1] $c[2] $c[3] 0 0.2 4 ($c[0])) '#2a1c18' 1.8 -S @{ Round = 3 } -As coal; Art-Fill (P-Ellipse $c[0] ($c[1] + 1) ($c[2] * 0.7) ($c[3] * 0.6)) -Color '#f08a3a' -Shade 0 -Opacity 0.95 -Feather 1.5 -Clip coal }
    Art-Fill (P-Ellipse 66 60 22 9) -Color '#ffb45a' -Shade 0 -Opacity 0.3 -Feather 6 -Blend Add -Atop
    Art-Fill (P-Line @(92, 60, 104, 26) 0), (P-Line @(98, 62, 112, 30) 0) -Stroke 2.6 -Color '#8d9396' -Shade 0 -Outline 1.6
}
if (Want 'Dress_Spring') { Paint-DressSpring; Save 'Dress_Spring' }
if (Want 'Dress_Summer') { Paint-DressSummer; Save 'Dress_Summer' }
if (Want 'Dress_Fall') { Paint-DressFall; Save 'Dress_Fall' }
if (Want 'Dress_Winter') { Paint-DressWinter; Save 'Dress_Winter' }

# =============================================================================================== contact sheet
if ($Sheet) {
    # name, cells wide, cells high (the def's drawSize; overlays at the size code draws them)
    $all = @(@('SushiCounter', 3.6, 1.5), @('SushiBar', 3.6, 1.5), @('SushiBarLong', 5.6, 1.5), @('FishTank', 2.3, 1.3), @('ShowTank', 3.3, 1.3), @('IceBox', 2.2, 1.2),
        @('WaitingBench', 2.1, 1.1), @('BarPlanter', 2.1, 1.1), @('PaintedScreen', 2.1, 1.2), @('SoyCask', 1.25, 1.25), @('BarStool', 1, 1), @('PatronSeat', 1, 1), @('BarLantern', 1, 1),
        @('LuckyCat', 1, 1), @('Noren', 1, 1), @('Noren_In', 1, 1), @('BarSign', 1, 1), @('MenuStand', 1.1, 1.1), @('CatchBoard', 1, 1), @('CriticPlaque', 1, 1), @('Certificate', 1, 1),
        @('FameScroll', 1, 1), @('GuestBook', 1, 1), @('BottleShelf', 1, 1), @('HerbShelf', 1.1, 1.1), @('IceSaw', 1, 1), @('CatBowl', 0.8, 0.8),
        @('CertificateGilt', 1, 1), @('CertificateSeal', 1, 1), @('NorenBundle', 0.42, 0.42), @('ShelfBottle', 0.22, 0.36), @('ScrollSeal', 0.34, 0.34), @('CatchBoardRead', 0.6, 0.6),
        @('Dress_Spring', 0.8, 0.8), @('Dress_Summer', 0.8, 0.8), @('Dress_Fall', 0.8, 0.8), @('Dress_Winter', 0.8, 0.8))
    $sheetW = 1560; $sheetC = $null
    foreach ($pass in 0, 1) {
        # pass 0 measures, pass 1 draws
        $y = 10
        foreach ($sc in 128, 64) {
            $x = 10; $rowH = 0
            foreach ($e in $all) {
                $f = Join-Path $Tex ($e[0] + '.png'); if (-not (Test-Path $f)) { continue }
                $dw = [int]($e[1] * $sc); $dh = [int]($e[2] * $sc)
                if ($x + $dw + 10 -gt $sheetW) { $x = 10; $y += $rowH + 14; $rowH = 0 }
                if ($pass -eq 1) { $s = [OsArt.Canvas]::Load($f); $sheetC.Blit($s, 0, 0, $s.W, $s.H, $x, $y, $dw, $dh, 1, ($e[1] -ge 1 -and $e[0] -notmatch 'Gilt|Seal')) }
                $x += $dw + 14; if ($dh -gt $rowH) { $rowH = $dh }
            }
            $y += $rowH + 24
        }
        if ($pass -eq 0) { $sheetC = New-Object OsArt.Canvas $sheetW, $y, 1; $sheetC.FillAll('#6e6455') }
    }
    $sd = Split-Path -Parent $Sheet; if (-not (Test-Path $sd)) { New-Item -ItemType Directory -Force $sd | Out-Null }
    $sheetC.Save($Sheet, $false); Write-Host "  sheet: $Sheet"
}
Write-Host ("FurnitureA: {0} files in {1:n1} s: {2}" -f $script:Done.Count, $sw.Elapsed.TotalSeconds, ($script:Done -join ' '))
