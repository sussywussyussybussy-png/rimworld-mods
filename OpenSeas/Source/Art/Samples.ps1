# Open Seas art toolkit: PROOF samples. Paints three sea horrors and one containment building with Toolkit.ps1 and
# writes them, their dessicated variants, codex icons and contact sheets to Design\art-samples\ .
# Nothing here is loaded by the game.
#   powershell -NoProfile -ExecutionPolicy Bypass -File Samples.ps1 [-Out <dir>] [-Only Eel|Bell|Choir|Pen|Primitives]
# Each Paint-* function is the template for a real per-creature script: copy one, change the shapes.
param([string]$Out = (Join-Path $PSScriptRoot '..\..\Design\art-samples'), [string]$Only = '')
. "$PSScriptRoot\Toolkit.ps1"
$Out = [System.IO.Path]::GetFullPath($Out)
$sw = [Diagnostics.Stopwatch]::StartNew()

function Finish-Sprite([double]$Rim = 0.3, [double]$Grain = 0.02) {
    Art-AO -Amount 0.30 -Round 7
    Art-RimLight -Amount $Rim -Color '#86b9c9' -Round 3
    Art-Grain -Amount $Grain
}

# =====================================================================================================================
# 1. GULLET EEL  - a thick black eel whose whole head is a ring-toothed sucker, with a row of dead white eyes behind it.
#    Opaque: works with the default Cutout shader. drawSize ~3.
# =====================================================================================================================
function Paint-Eel([string]$f) {
    $skin = '#313b41'; $belly = '#9c9082'; $fin = '#1d2328'; $lip = '#7a4d57'; $throat = '#8c2f3c'; $eye = '#e4dfc4'
    $st = @{ Mottle = 0.10; MottleScale = 18; Shade = 0.6; Dome = 0.25 }
    if ($f -eq 'east') {
        # head (first point) on the right, body in an S, tail curling up on the left
        $pts = 204, 112, 172, 82, 132, 92, 104, 138, 70, 170, 36, 158, 20, 118, 32, 82, 52, 64
        Art-Tentacle -Points $pts -Width 54, 57, 53, 46, 36, 25, 14, 6, 2 -Color $skin -Belly $belly -BellySide 1 `
            -Fin 18 -FinSide -1 -FinRange 0.13, 0.985 -FinSpines 16 -FinRag 0.45 -FinColor $fin -As body -Spec 0.15 -Style $st
        $rail = $Art.Rail
        Art-Scatter -In body -Kind Spot -Count 30 -Size 2, 5.5 -Color '#0e1216' -Opacity 0.8
        # gill slits
        foreach ($t in 0.25, 0.285, 0.32, 0.355) {
            $a = $rail.Off($t, -16, 0); $m = $rail.Off($t + 0.012, -4, 0); $b = $rail.Off($t + 0.02, 8, 0)
            Art-Crease -Points @($a[0], $a[1], $m[0], $m[1], $b[0], $b[1]) -Width 0.8, 3.2, 0.8 -Opacity 0.85 -Clip body
        }
        # folds on the inside of the bends
        foreach ($t in 0.47, 0.52, 0.57, 0.72, 0.77, 0.82) {
            $a = $rail.Off($t, 5, 0); $b = $rail.Off($t + 0.01, 18, 0)
            Art-Crease -Points @($a[0], $a[1], $b[0], $b[1]) -Width 0.5, 2.2, 1.4 -Opacity 0.45 -Clip body
        }
        Art-Gloss -In body -Amount 0.3 -Power 30 -Round 6
        # the sucker, three-quarter on
        Art-Mouth -X 215 -Y 121 -Rx 17 -Ry 29 -Angle 43 -Kind Lamprey -Teeth 16 -Rings 3 -Lip $lip -Throat $throat -As maw
        # dead eyes in a shrinking row behind the mouth
        $k = 0
        foreach ($t in 0.085, 0.14, 0.19, 0.232) {
            $p = $rail.Off($t, -12 - $k, 0)
            Art-Eye -X $p[0] -Y $p[1] -R (8.6 - $k * 1.6) -Kind Fish -Iris $eye -Pupil 0.4 -Look 0.5, 0.3
            $k++
        }
        Art-Drip -At 203, 141, 211, 147, 219, 143 -Len 7, 17 -Width 3.2 -Color '#c5d1b8'
    }
    elseif ($f -eq 'south') {
        # body recedes up and away behind the head, the tail coming round again on the left
        $pts = 128, 150, 172, 118, 172, 72, 130, 40, 86, 46, 60, 80, 66, 114
        Art-Tentacle -Points $pts -Width 62, 58, 48, 36, 24, 12, 3 -Color $skin -Fin 14 -FinSide 1 -FinRange 0.25, 0.98 -FinSpines 12 -FinColor $fin -As body -Spec 0.15 -Style $st
        Art-Scatter -In body -Kind Spot -Count 20 -Size 2, 5.5 -Color '#0e1216' -Opacity 0.8
        $rail = $Art.Rail
        foreach ($t in 0.3, 0.38, 0.46, 0.55, 0.64) {
            $a = $rail.Off($t, -16, 0); $m = $rail.Off($t + 0.02, 0, 0); $b = $rail.Off($t, 16, 0)
            Art-Crease -Points @($a[0], $a[1], $m[0], $m[1], $b[0], $b[1]) -Width 0.5, 2.4, 0.5 -Opacity 0.4 -Clip body
        }
        Art-Gloss -In body -Amount 0.3 -Power 30 -Round 6
        # hooded head turned at the viewer
        Art-Blob -X 128 -Y 172 -Rx 60 -Ry 56 -Wobble 0.05 -Lobes 7 -Color $skin -As head -Style @{ Mottle = 0.1; MottleScale = 18; Shade = 0.6; Dome = 0.5; Cast = 0.55; CastDist = 5; CastBlur = 6 }
        Art-Fill (P-Ellipse 128 210 40 20) -Color $belly -Shade 0 -Feather 7 -Opacity 0.6 -Clip head
        Art-Gloss -In head -Amount 0.3 -Power 28 -Round 9
        Art-Mouth -X 128 -Y 182 -Rx 37 -Ry 35 -Kind Lamprey -Teeth 20 -Rings 3 -Lip $lip -Throat $throat -As maw
        # a crown of dead eyes over the mouth
        foreach ($e in @(@(-156, 7.2), @(-128, 8.8), @(-103, 7.0), @(-78, 7.8), @(-52, 9.0), @(-24, 6.6))) {
            $a = $e[0] * [Math]::PI / 180
            Art-Eye -X (128 + [Math]::Cos($a) * 49) -Y (178 + [Math]::Sin($a) * 46) -R $e[1] -Kind Fish -Iris $eye -Pupil 0.4 -Look 0, 0.5
        }
        Art-Drip -At 108, 216, 128, 222, 147, 216 -Len 8, 18 -Width 3.6 -Color '#c5d1b8'
    }
    else {
        # north: seen from behind, head at the top, the lip of the sucker just showing past it
        $pts = 128, 60, 100, 102, 122, 144, 160, 174, 152, 214, 118, 242
        Art-Fill (P-Blob 141 38 30 13 34 0.06 8 4) -Color $lip -Outline -1 -Shade 0.5 -Round 4
        Art-TeethRing -X 141 -Y 38 -Rx 27 -Ry 10 -Count 8 -Len 8 -Width 4.5 -From 190 -To 350 -Angle 34 -Outward
        Art-Tentacle -Points $pts -Width 56, 60, 52, 40, 24, 4 -Color $skin -As body -Spec 0.15 -Style @{ Mottle = 0.10; MottleScale = 18; Shade = 0.6; Dome = 0.3 }
        $rail = $Art.Rail
        Art-Scatter -In body -Kind Spot -Count 26 -Size 2, 5.5 -Color '#0e1216' -Opacity 0.8
        # dorsal ridge down the middle of the back, with rays
        $rp = @(); foreach ($t in 0.1, 0.25, 0.4, 0.55, 0.7, 0.85, 0.98) { $q = $rail.Off($t, 0, 0); $rp += $q[0]; $rp += $q[1] }
        Art-Fill (P-Tube $rp @(3, 9, 9, 8, 5, 2)) -Color $fin -Outline 1.6 -Shade 0.4 -Round 2 -Clip body
        foreach ($t in 0.16, 0.25, 0.34, 0.43, 0.52, 0.61, 0.70, 0.79) {
            $a = $rail.Off($t, -15, 3); $b = $rail.Off($t, -5, -1); Art-Crease -Points @($a[0], $a[1], $b[0], $b[1]) -Width 0.4, 2.0 -Opacity 0.45 -Clip body
            $a = $rail.Off($t, 15, 3); $b = $rail.Off($t, 5, -1); Art-Crease -Points @($a[0], $a[1], $b[0], $b[1]) -Width 0.4, 2.0 -Opacity 0.45 -Clip body
        }
        Art-Gloss -In body -Amount 0.3 -Power 30 -Round 6
        foreach ($s in -1, 1) {
            $p = $rail.Off(0.045, $s * 22, -2); Art-Eye -X $p[0] -Y $p[1] -R 6.2 -Kind Fish -Iris $eye -Pupil 0.4 -Look 0, -0.5
            $p = $rail.Off(0.115, $s * 25, 0); Art-Eye -X $p[0] -Y $p[1] -R 4.6 -Kind Fish -Iris $eye -Pupil 0.4 -Look 0, -0.5
        }
    }
    Finish-Sprite
}

# =====================================================================================================================
# 2. DROWNED BELL  - a glassy medusa with a screaming human face grown inside the bell.
#    Translucent: the def needs <shaderType>Transparent</shaderType>; the alpha of the bell is 0.72 everywhere, so it
#    still reads (as an opaque bell) under the default Cutout shader.
# =====================================================================================================================
function Paint-Bell([string]$f) {
    $gel = '#7fb6c2'; $arm = '#a97c8a'; $thread = '#86aab2'; $skin = '#cfd2ba'
    Art-Light -0.35 -0.72 0.6
    $side = $(if ($f -eq 'east') { 1 } else { 0 })
    # trailing threads, drawn first so the bell overlaps their roots
    $rnd = New-Object System.Random 11
    for ($i = 0; $i -lt 10; $i++) {
        $x0 = 56 + $i * 16; $sway = ($rnd.NextDouble() - 0.5) * 30 - $side * 30; $len = 78 + $rnd.NextDouble() * 34
        Art-Tentacle -Points @($x0, 132, ($x0 + $sway * 0.3), (132 + $len * 0.35), ($x0 + $sway * 0.2 - 7), (132 + $len * 0.7), ($x0 + $sway), (132 + $len)) `
            -Width 4.6, 3.4, 2.6, 1.3 -Color $thread -Outline 1.9 -Spec 0.4 -Style @{ Opacity = 0.92; Shade = 0.4 }
    }
    # frilled oral arms
    foreach ($a in @(@(98, -18, 96), @(128, 4, 110), @(156, 16, 92))) {
        $x0 = $a[0]; $dx = $a[1] - $side * 20; $len = $a[2]
        Art-Strip -Points @($x0, 130, ($x0 + $dx * 0.5 + 8), (130 + $len * 0.33), ($x0 + $dx * 0.6 - 8), (130 + $len * 0.66), ($x0 + $dx), (130 + $len)) -Width 11, 18, 14, 9, 3 -Kind Kelp -Color $arm -Ragged 0.8 -Outline 2.4
    }
    $bell = P-Curve @(30, 112, 38, 64, 80, 30, 128, 22, 176, 30, 218, 64, 226, 112, 210, 142, 188, 128, 160, 148, 128, 134, 96, 148, 68, 128, 46, 142) 0.5
    $face = $f
    Art-Jelly $bell -Color $gel -Opacity 0.72 -Round 20 -Film 0.6 -As bell -Inner {
        # radial canals
        Art-Veins -From 128, 40, 128, 40, 128, 40, 128, 40, 128, 40 -Angle 90 -Spread 100 -Len 80 -Width 1.6 -Depth 2 -Color '#bfe9ee' -Opacity 0.3 -NoAtop -Seed 4
        if ($face -eq 'north') {
            # the back of a head: thin drowned hair, no face
            Art-Face -X 128 -Y 84 -W 72 -H 94 -Skin (Art-Tone $skin 0.82) -Expression Back -Outline 1.6 -Seed 2
        }
        elseif ($face -eq 'east') {
            Art-Face -X 146 -Y 84 -W 58 -H 92 -Skin $skin -Expression Scream -Outline 1.6 -Seed 2
        }
        else {
            Art-Face -X 128 -Y 84 -W 72 -H 94 -Skin $skin -Expression Scream -Outline 1.6 -Seed 2
        }
        # a stalk of nerve and gut from the neck down into the arms
        Art-Veins -From 120, 128, 128, 130, 136, 128 -Angle 90 -Spread 25 -Len 26 -Width 2.6 -Depth 1 -Color '#8a3a48' -Opacity 0.85 -NoAtop -Seed 6
    }
    # marginal lights
    foreach ($p in @(@(46, 138), @(68, 126), @(96, 144), @(128, 131), @(160, 144), @(188, 126), @(210, 138))) {
        Art-Glow -X $p[0] -Y $p[1] -R 8 -Color '#bdfbe6' -Intensity 0.6 -Core 0.3 -Atop
    }
    Art-Highlight -X 88 -Y 46 -Rx 24 -Ry 5 -Angle -30 -Opacity 0.5 -Clip bell
    Art-Highlight -X 52 -Y 82 -Rx 4 -Ry 11 -Angle 12 -Opacity 0.35 -Clip bell
    Art-Grain -Amount 0.02
}

# =====================================================================================================================
# 3. BARNACLE CHOIR  - a reef-crusted lump of drowned flesh that watches with too many human eyes and keeps its teeth.
#    Opaque, Cutout-safe. Sessile: the three facings differ only by seed / eye layout.
# =====================================================================================================================
function Paint-Choir([string]$f) {
    $hide = '#414e52'; $flesh = '#8a626c'
    $v = @{ south = 0; north = 1; east = 2 }[$f]
    # anchoring arms behind the mass
    $arms = @(
        @(@(62, 166, 40, 178, 24, 200, 34, 224), -1, 20), @(@(194, 168, 218, 182, 236, 172, 234, 150), 1, 18),
        @(@(102, 200, 88, 222, 100, 238, 122, 234), 1, 17), @(@(158, 202, 178, 220, 198, 218, 206, 202), -1, 17), @(@(44, 122, 28, 114, 20, 96, 30, 82), 1, 13))
    foreach ($a in $arms) { Art-Tentacle -Points $a[0] -Width $a[2], ($a[2] * 0.75), ($a[2] * 0.45), 3 -Color (Art-Tone $hide 0.85) -Suckers 6 -SuckerSide $a[1] -Belly '#9c8c88' -BellySide $a[1] -Spec 0.2 }
    Art-Lobes -X 128 -Y 122 -R 86 -Count 8 -Spread 0.62 -LobeSize 0.5 -SquashY 0.84 -Seed (40 + $v) -Color $hide -As mass -Style @{ Mottle = 0.12; MottleScale = 20; Shade = 0.6; Dome = 0.55; Cast = 0.55; CastDist = 5; CastBlur = 6 }
    # raw patches where the hide has split
    foreach ($p in @(@(88, 148, 28, 17, -20), @(176, 92, 22, 14, 30))) {
        Art-Fill (P-Blob $p[0] $p[1] $p[2] $p[3] $p[4] 0.2 5 ($v + 3)) -Color $flesh -Shade 0.5 -Round 5 -Outline 1.8 -OutlineColor '#231820' -InnerDark 0.5 -Clip mass -As wound
        Art-Veins -From ($p[0] - $p[2] * 0.6), $p[1] -Angle 0 -Spread 30 -Len ($p[2] * 1.3) -Width 1.4 -Depth 2 -Color '#4d1826' -Opacity 0.7 -Clip wound
    }
    Art-Scatter -In mass -Kind Bump -Count 12 -Size 5, 10 -Seed (7 + $v)
    Art-Scatter -In mass -Kind Pore -Count 16 -Size 1.6, 3 -Seed (9 + $v)
    Art-Gloss -In mass -Amount 0.25 -Power 22 -Round 9
    Art-Scatter -In mass -Kind Barnacle -Count 30 -Size 3.5, 8.5 -MinDist 11 -Seed (3 + $v)
    # kelp caught on it
    Art-Strip -Points 154, 48, 178, 66, 198, 100, 218, 120 -Width 6, 12, 10, 3 -Kind Kelp
    Art-Strip -Points 62, 70, 46, 100, 50, 136, 36, 160 -Width 5, 10, 9, 3 -Kind Kelp -Color '#4a4a2a'
    # the eyes: one big, several small, none looking the same way.  x, y, r, kind, iris, lookX, lookY, bloodshot, lid
    $eyes = @(
        @(@(116, 100, 25, 'Human', '#6d8f8a', 0.3, 0.2, 6, 0), @(178, 136, 14, 'Human', '#8a7a4a', -0.6, 0.1, 3, 0), @(72, 118, 11, 'Human', '#5d7f86', 0.5, -0.4, 0, 0.35), @(150, 62, 9.5, 'Human', '#7a5a4a', -0.2, -0.6, 2, 0), @(204, 104, 7, 'Fish', '#d8d2a8', 0, 0, 0, 0)),
        @(@(142, 92, 20, 'Human', '#6d8f8a', -0.5, -0.5, 5, 0.4), @(82, 130, 13, 'Human', '#8a7a4a', 0.2, -0.6, 3, 0), @(186, 128, 9.5, 'Human', '#5d7f86', 0.6, -0.2, 0, 0)),
        @(@(154, 104, 24, 'Human', '#6d8f8a', 0.7, 0.2, 6, 0), @(106, 82, 13, 'Human', '#8a7a4a', 0.6, 0.3, 3, 0), @(196, 148, 10.5, 'Human', '#5d7f86', 0.7, 0, 0, 0.3), @(84, 134, 8.5, 'Human', '#7a5a4a', 0.5, 0.4, 2, 0)))[$v]
    foreach ($e in $eyes) {
        # puffy socket first, then the eye
        Art-Fill (P-Ellipse $e[0] $e[1] ($e[2] * 1.3) ($e[2] * 0.95)) -Color (Art-Mix $hide $flesh 0.6) -Shade 0.5 -Round ($e[2] * 0.4) -Outline 1.6 -Clip mass
        Art-Eye -X $e[0] -Y $e[1] -R $e[2] -Kind $e[3] -Iris $e[4] -Look $e[5], $e[6] -Bloodshot $e[7] -Lid $e[8] -LidColor (Art-Mix $hide $flesh 0.5)
    }
    if ($f -ne 'north') {
        $mx = $(if ($f -eq 'east') { 152 } else { 136 })
        Art-Mouth -X $mx -Y 176 -Rx 34 -Ry 15 -Angle -6 -Kind Human -Teeth 14 -Lip '#7d4e55' -As gob
        Art-Slime -X1 ($mx - 16) -Y1 186 -X2 ($mx + 12) -Y2 187 -Sag 10 -Width 2.4 -Bead
        Art-Drip -At ($mx - 25), 187, ($mx + 22), 185 -Len 8, 16 -Width 3.2 -Color '#aebf9c' -Opacity 0.8
    }
    Finish-Sprite
}

# =====================================================================================================================
# 4. TIDE PEN  - proof that the same toolkit paints containment BUILDINGS: a 3x3 flooded holding tank seen from above
#    (steel collar, bolted corners, water, bars, something under the bars). Graphic_Single, drawSize (3,3), 384 px.
# =====================================================================================================================
function Paint-TidePen {
    Art-New -Size 384 -SS 2 -Seed 9 -DrawSize 3
    $steel = '#7b8084'
    $collar = P-Poly @(34, 8, 350, 8, 376, 34, 376, 350, 350, 376, 34, 376, 8, 350, 8, 34)
    Art-Plate -Path $collar -Color $steel -Bevel 3 -Scratches 26 -As frame
    Art-Plate -X 192 -Y 192 -W 318 -H 318 -Rad 10 -Color (Art-Tone $steel 0.8) -Outline 3 -Bevel 3 -As lip
    Art-Water (P-RoundRect 192 192 290 290 8) -Outline 4 -Ripples 9 -As pool
    # something under the surface
    Art-Fill (P-Blob 206 200 86 62 20 0.2 5 3) -Color '#040d11' -Shade 0 -Feather 12 -Opacity 0.6 -Clip pool
    Art-Glow -X 176 -Y 186 -R 9 -Color '#c9f7d0' -Intensity 0.5 -Core 0.3 -Clip pool -Atop
    Art-Glow -X 214 -Y 178 -R 9 -Color '#c9f7d0' -Intensity 0.5 -Core 0.3 -Clip pool -Atop
    Art-Grate -X 192 -Y 192 -W 312 -H 312 -Count 6 -Bar 11 -Outline 3 -Cross -Color '#666b70'
    # collar seams, rivets, corner bolts
    foreach ($s in @(@(192, 8, 192, 34), @(192, 350, 192, 376), @(8, 192, 34, 192), @(350, 192, 376, 192))) { Art-Fill (P-Line $s) -Stroke 2 -Color $Art.Ink -Shade 0 -Opacity 0.7 -Clip frame }
    $rv = @(); foreach ($q in 70, 112, 154, 230, 272, 314) { $rv += $q, 20, $q, 364, 20, $q, 364, $q }
    Art-Rivets -At $rv -R 3.2 -Color '#93989b'
    Art-Rivets -At 34, 34, 350, 34, 34, 350, 350, 350 -R 10 -Color '#8d9296' -Outline 2.5 -Bolt
    # the sea gets everywhere
    Art-Scatter -In frame -Kind Barnacle -Count 9 -Size 4, 8 -MinDist 30 -Seed 12
    Art-Strip -Points 30, 300, 22, 330, 40, 356, 70, 366 -Width 5, 11, 9, 3 -Kind Kelp
    Art-Chain -Points 350, 34, 318, 58, 300, 92 -Link 15 -Thick 3.6 -Outline 2.2
    Art-Grain -Amount 0.02
}

# =====================================================================================================================
# One swatch per toolkit primitive (the visual index of the API; see Design\briefs\art-pipeline.md).
# =====================================================================================================================
function Paint-Primitives([string]$Dir) {
    $script:sw_files = @()
    function Sw([string]$name, [scriptblock]$body) {
        Art-New -Size 128 -SS 3 -Seed 5 -DrawSize 1.5
        & $body
        $p = Join-Path $Dir ($name + '.png'); Art-Save $p -Quiet; $script:sw_files += $p
    }
    Sw '01_blob_lobes' { Art-Blob -X 36 -Y 40 -Rx 26 -Ry 22 -Color '#566b6e'; Art-Lobes -X 86 -Y 84 -R 34 -Count 6 -Color '#6d5560' -Style @{ Cel = 3 } }
    Sw '02_tentacle' {
        Art-Tentacle -Points 16, 20, 60, 30, 90, 70, 60, 104, 24, 100 -Width 16, 13, 9, 5, 2 -Suckers 9 -Belly '#b9a9a0' -Color '#4d5a5e'
        Art-Tentacle -Points 112, 14, 100, 50, 116, 84, 104, 118 -Width 11, 10, 7, 2 -Segments 10 -Fin 8 -FinSide 1 -Color '#5a4a3a'
    }
    Sw '03_eyes_a' { Art-Eye -X 32 -Y 34 -R 22 -Kind Human -Bloodshot 5 -Look 0.4, 0.2; Art-Eye -X 94 -Y 34 -R 20 -Kind Fish; Art-Eye -X 32 -Y 94 -R 20 -Kind Slit -Iris '#9ab85a'; Art-Eye -X 94 -Y 94 -R 20 -Kind Goat -Iris '#b98a4a' }
    Sw '04_eyes_b' { Art-Eye -X 32 -Y 34 -R 22 -Kind Compound; Art-Eye -X 94 -Y 34 -R 20 -Kind Blind; Art-Blob -X 40 -Y 92 -Rx 34 -Ry 30 -Color '#20282c'; Art-Eye -X 40 -Y 92 -R 12 -Kind Glow; Art-Eye -X 100 -Y 96 -R 18 -Kind Hollow; Art-Eye -X 66 -Y 62 -R 12 -Kind Human -Lid 0.5 }
    Sw '05_mouths' { Art-Mouth -X 34 -Y 34 -Rx 26 -Kind Lamprey -Lip '#7d5059'; Art-Mouth -X 94 -Y 34 -Rx 28 -Ry 20 -Kind Maw -Lip '#4a4f55'; Art-Mouth -X 36 -Y 96 -Rx 28 -Ry 13 -Kind Human; Art-Mouth -X 94 -Y 96 -Rx 26 -Ry 14 -Kind Slit }
    Sw '06_teeth' { Art-Blob -X 64 -Y 64 -Rx 58 -Ry 58 -Wobble 0.02 -Color '#5a2630' -As b; Art-TeethRing -X 64 -Y 64 -Rx 20 -Count 10 -Len 12 -Width 6 -Outward; Art-TeethRow -X1 14 -Y1 22 -X2 114 -Y2 22 -Count 9 -Height 10; Art-TeethRow -X1 14 -Y1 112 -X2 114 -Y2 112 -Count 14 -Height 16 -Side -1 -Needle -Curve 0.2 }
    Sw '07_faces' { Art-Face -X 24 -Y 34 -W 36 -Expression Scream; Art-Face -X 64 -Y 34 -W 36 -Expression Slack; Art-Face -X 104 -Y 34 -W 36 -Expression Sleep; Art-Face -X 40 -Y 94 -W 40 -Expression Hollow -Outline 2; Art-Face -X 92 -Y 94 -W 40 -Expression Smile -Outline 2 -Skin '#9aa59a' }
    Sw '08_scatter_a' {
        Art-Blob -X 34 -Y 34 -Rx 28 -Color '#4a585b' -As a; Art-Scatter -In a -Kind Barnacle -Count 10 -Size 3, 7; Art-Blob -X 94 -Y 34 -Rx 28 -Color '#6d5560' -As b; Art-Scatter -In b -Kind Pore -Count 16 -Size 1.5, 3
        Art-Blob -X 34 -Y 94 -Rx 28 -Color '#5d6a4a' -As c; Art-Scatter -In c -Kind Pustule -Count 9 -Size 3, 7; Art-Blob -X 94 -Y 94 -Rx 28 -Color '#7a7f72' -As d; Art-Scatter -In d -Kind Spot -Count 14 -Size 2, 6
    }
    Sw '09_scatter_b' {
        Art-Blob -X 34 -Y 34 -Rx 28 -Color '#4a585b' -As a; Art-Scatter -In a -Kind Bump -Count 9 -Size 4, 8; Art-Blob -X 94 -Y 34 -Rx 28 -Color '#6d5560' -As b; Art-Scatter -In b -Kind Sucker -Count 10 -Size 3, 6
        Art-Blob -X 64 -Y 94 -Rx 50 -Ry 28 -Color '#3d484e' -As c; Art-Scatter -In c -Kind Eye -Count 7 -Size 5, 10 -EyeKind Human -Iris '#6d8f8a'
    }
    Sw '10_veins_cracks' { Art-Blob -X 34 -Y 64 -Rx 28 -Ry 56 -Color '#b9a9a0' -As a; Art-Veins -From 34, 14, 30, 20 -Angle 90 -Len 70 -Width 2.2 -Clip a; Art-Plate -X 94 -Y 64 -W 52 -H 110 -Color '#8a8d86' -As p; Art-Veins -From 94, 12 -Angle 90 -Len 90 -Width 1.8 -Wiggle 1.4 -Branch 0.3 -Color '#141416' -Opacity 0.9 -Clip p }
    Sw '11_scales_net' { Art-Blob -X 34 -Y 64 -Rx 28 -Ry 56 -Color '#4f6a62' -As a; Art-Scales -In a -Size 9; Art-Blob -X 94 -Y 64 -Rx 28 -Ry 56 -Color '#5a5560' -As b; Art-Net -In b -Cell 10 }
    Sw '12_jelly' { Art-Jelly (P-Ellipse 64 60 54 46) -Color '#8cc3cf' -Inner { Art-Blob -X 50 -Y 56 -Rx 14 -Ry 18 -Color '#c98a96' -Outline 1.2; Art-Blob -X 80 -Y 66 -Rx 12 -Ry 10 -Color '#d8c27a' -Outline 1.2; Art-Veins -From 64, 20 -Angle 90 -Len 60 -Color '#e9ffff' -Opacity 0.5 -NoAtop } }
    Sw '13_glow_lure' { Art-Blob -X 64 -Y 90 -Rx 54 -Ry 30 -Color '#20282c' -As a; Art-Glow -X 40 -Y 90 -R 12 -Atop; Art-Glow -X 70 -Y 96 -R 8 -Color '#ffb36b' -Atop; Art-Lure -Points 96, 80, 104, 50, 86, 26, 64, 22 -Bulb 7 }
    Sw '14_slime_gloss' { Art-Blob -X 64 -Y 40 -Rx 54 -Ry 30 -Color '#4a585b' -As a; Art-Gloss -In a -Amount 0.8; Art-Highlight -X 40 -Y 30 -Rx 12 -Ry 3 -Clip a; Art-Slime -X1 30 -Y1 62 -X2 96 -Y2 64 -Sag 22 -Bead; Art-Drip -At 44, 66, 64, 68, 84, 66 -Len 14, 40 -Width 5 }
    Sw '15_strips' { Art-Strip -Points 20, 10, 34, 44, 18, 80, 30, 118 -Kind Kelp -Width 6, 14, 12, 4; Art-Strip -Points 62, 10, 70, 50, 58, 84, 66, 118 -Kind Cloth -Width 14, 18, 16, 10; Art-Strip -Points 104, 10, 96, 50, 110, 84, 100, 118 -Kind Rope -Width 5, 5, 5 }
    Sw '16_bones' { Art-Bone -X1 16 -Y1 20 -X2 110 -Y2 34 -Width 7; Art-Ribs -Spine 64, 52, 60, 84, 66, 118 -Count 5 -Len 40 -Width 4 }
    Sw '17_symmetry' { Art-Symmetry; Art-Blob -X 64 -Y 70 -Rx 46 -Ry 40 -Color '#3d484e' -As h -Seed 3; Art-Tentacle -Points 36, 96, 22, 110, 26, 124 -Width 12, 8, 3; Art-Eye -X 44 -Y 58 -R 11 -Kind Slit -Iris '#c8d05a' -Look 0.3, 0; Art-Fill (P-Fang 40 30 -110 26 12 0.3) -Color '#2a3238' -Outline -1; Art-Symmetry -Off; Art-Mouth -X 64 -Y 90 -Rx 20 -Ry 10 -Kind Maw -Teeth 12 }
    Sw '18_plate_planks' { Art-Plate -X 64 -Y 34 -W 112 -H 52 -Scratches 8 -As p; Art-Rivets -At 14, 14, 114, 14, 14, 54, 114, 54 -Bolt -R 3; Art-Planks -X 64 -Y 94 -W 112 -H 52 -Count 5 }
    Sw '19_grate_chain_water' { Art-Water (P-RoundRect 64 64 116 116 6) -As w; Art-Grate -X 64 -Y 64 -W 116 -H 116 -Count 5 -Cross -Clip w; Art-Chain -Points 10, 110, 50, 90, 90, 112, 120, 96 }
    Sw '20_ragged_grade' { Art-Fill (P-Ellipse 34 64 26 50) -Color '#8d6770' -Outline -1 -Ragged 1.2 -RaggedScale 7 -Shade 0.5; Art-Blob -X 94 -Y 64 -Rx 26 -Ry 50 -Color '#8d6770' -As g -Style @{ Mottle = 0.3 }; Art-Grade -Hue 160 -Sat 0.6 -Contrast 1.2 }
    Art-Sheet -Files $script:sw_files -Out (Join-Path $Out '_sheet_primitives.png') -Cell 192 -Cols 5 -Bg '#2f4d5a'
}

# =====================================================================================================================
$sets = @(
    @{ Name = 'GulletEel'; Painter = ${function:Paint-Eel}; Dess = $true; Swim = $true; Water = 0.62 },
    @{ Name = 'DrownedBell'; Painter = ${function:Paint-Bell}; Dess = $false; Swim = $true; Water = 0.56 },
    @{ Name = 'BarnacleChoir'; Painter = ${function:Paint-Choir}; Dess = $true; Swim = $false; Water = 0.6 })
$codex = Join-Path $Out 'UI\CodexEntries'
$all = @()
foreach ($s in $sets) {
    if ($Only -and $s.Name -notmatch $Only) { continue }
    Write-Host $s.Name
    $dir = Join-Path $Out ('Things\Pawn\' + $s.Name)
    Art-SaveSet -Dir $dir -Name $s.Name -Painter $s.Painter -Size 256 -SS 3 -DrawSize 3 -Dessicated:$s.Dess -Swimming:$s.Swim -Waterline $s.Water -CodexDir $codex -MenuIcon
    foreach ($f in 'south', 'north', 'east') { $all += (Join-Path $dir ($s.Name + '_' + $f + '.png')) }
}
$pen = Join-Path $Out 'Things\Building\TidePen\TidePen.png'
if (-not $Only -or 'TidePen' -match $Only) { Write-Host 'TidePen'; Paint-TidePen; Art-Save $pen; Art-MakeIcon -Source $pen -Out (Join-Path $Out 'Things\Building\TidePen\TidePen_MenuIcon.png') -Size 64 -Margin 2 }
if (-not $Only -or 'Icon' -match $Only) {
    # a 128 px ability / gizmo icon in the style of the existing Open Seas icons
    Write-Host 'Icon'
    Art-New -Size 128 -SS 3 -Seed 2 -DrawSize 2
    Art-IconBack
    Art-Clip '_icon' {
        Art-Tentacle -Points 30, 122, 44, 96, 40, 70, 58, 52 -Width 15, 11, 7, 3 -Color '#2a3a40' -Suckers 6 -Outline 2.6
        Art-Lure -Points 96, 124, 100, 92, 88, 62, 70, 50 -Bulb 9 -Color '#c9ffd6' -Outline 2.4
    }
    Art-Save (Join-Path $Out 'UI\Icons\SampleLureIcon.png')
}
if (-not $Only -or 'Primitives' -match $Only) { Write-Host 'Primitives'; Paint-Primitives (Join-Path $Out 'primitives') }
if (-not $Only) {
    # LOOK at these: full size on sea-blue, the same at in-game zoom (also through the Cutout shader, on sand), and the derived files.
    Art-Sheet -Files $all -Out (Join-Path $Out '_sheet_full.png') -Cell 256 -Cols 3 -Bg '#2f4d5a'
    Art-Sheet -Files $all -Out (Join-Path $Out '_sheet_zoom.png') -Cell 112 -Cols 9 -Bg '#2f4d5a'
    Art-Sheet -Files $all -Out (Join-Path $Out '_sheet_zoom_cutout_sand.png') -Cell 112 -Cols 9 -Bg '#9c8f73' -Cutout
    $derived = @()
    foreach ($n in 'GulletEel', 'DrownedBell', 'BarnacleChoir') { $derived += (Join-Path $codex "$n.png"); $derived += (Join-Path $codex ($n + '_Silhouette.png')) }
    $derived += (Join-Path $Out 'Things\Pawn\GulletEel\Dessicated_GulletEel_east.png'); $derived += (Join-Path $Out 'Things\Pawn\GulletEel\Dessicated_GulletEel_south.png')
    $derived += (Join-Path $Out 'Things\Pawn\BarnacleChoir\Dessicated_BarnacleChoir_south.png'); $derived += (Join-Path $Out 'Things\Pawn\GulletEel\GulletEel_MenuIcon.png')
    Art-Sheet -Files $derived -Out (Join-Path $Out '_sheet_derived.png') -Cell 128 -Cols 6 -Bg '#77736a'
    Art-Sheet -Files @($pen) -Out (Join-Path $Out '_sheet_building.png') -Cell 384 -Cols 1 -Bg '#2f4d5a'
    $sw2 = @(); foreach ($n in 'GulletEel', 'DrownedBell') { foreach ($f in 'south', 'north', 'east') { $sw2 += (Join-Path $Out "Things\Pawn\$n\Swimming_${n}_$f.png") } }
    $sw2 += (Join-Path $Out 'UI\Icons\SampleLureIcon.png')
    Art-Sheet -Files $sw2 -Out (Join-Path $Out '_sheet_swimming_icon.png') -Cell 160 -Cols 7 -Bg '#2f4d5a'
}
Write-Host ("done in {0:n1} s" -f $sw.Elapsed.TotalSeconds)
