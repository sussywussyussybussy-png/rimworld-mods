# Open Seas procedural painting toolkit (PowerShell 5.1 + System.Drawing + in-memory C# engine ArtEngine.cs).
# Dot-source it from a per-creature script:      . "$PSScriptRoot\Toolkit.ps1"
# Full documentation: Design\briefs\art-pipeline.md .  Nothing here is loaded by the game.
#
# Conventions
#   * All coordinates / sizes are FINAL pixels of the canvas (x right, y down). The engine supersamples internally.
#   * Colours are '#rrggbb' strings.
#   * Art-* functions paint on the current canvas ($Art.C) and output NOTHING to the pipeline.
#     A painted shape can be remembered with  -As name  and reused later with  -In name / -Clip name .
#   * P-* functions RETURN a GraphicsPath (capture it), Art-Rail returns a centre line.
#   * Painter's algorithm: draw back to front. Shapes given an -Outline get the dark RimWorld contour as they are drawn
#     (-Outline -1 = the canvas line weight, which Art-New derives from -DrawSize; 0 = none; >0 = that many px).
#   * Angles are degrees, clockwise on screen (0 = right, 90 = down). The light comes from the upper left.
#   * PowerShell 5.1 trap: inside a script block ( Art-Clip name { ... }, Art-Jelly -Inner { ... }, a -Painter ) the
#     statement  $list += x  does NOT see the $list of the enclosing function. Build arrays outside the block, or use
#     a System.Collections.Generic.List[object] and .Add(). Likewise declare [double] on script-block parameters.
#   * Proof / visual index of every primitive: Samples.ps1 -> Design\art-samples\_sheet_primitives.png

Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
if (-not ('OsArt.Canvas' -as [type])) {
    $cp = New-Object System.CodeDom.Compiler.CompilerParameters
    [void]$cp.ReferencedAssemblies.Add('System.dll'); [void]$cp.ReferencedAssemblies.Add('System.Drawing.dll'); [void]$cp.ReferencedAssemblies.Add('System.Core.dll')
    $cp.CompilerOptions = '/optimize+'; $cp.GenerateInMemory = $true
    Add-Type -TypeDefinition ([System.IO.File]::ReadAllText((Join-Path $PSScriptRoot 'ArtEngine.cs'))) -CompilerParameters $cp
}
$global:Art = @{ C = $null; Line = 3.2; Seed = 1000; Clip = $null; Last = $null; Rail = $null; RailW = $null; M = @{}; Ink = '#131316' }

# ------------------------------------------------------------------------------------------------ internals
function _artFlat($p, $l) {
    if ($null -eq $p) { return }
    if ($p -is [System.Drawing.Drawing2D.GraphicsPath]) { $l.Add($p) }
    elseif ($p -is [System.Collections.IEnumerable]) { foreach ($q in $p) { _artFlat $q $l } }
}
function _artPaths($p) {
    $l = New-Object 'System.Collections.Generic.List[System.Drawing.Drawing2D.GraphicsPath]'
    _artFlat $p $l
    return , $l.ToArray()
}
function _artMask($m) {
    if ($null -eq $m) { return $null }
    if ($m -is [OsArt.Mask]) { return $m }
    $k = [string]$m
    if (-not $global:Art.M.ContainsKey($k)) { throw "Art toolkit: no mask named '$k' (use -As $k on an earlier shape)." }
    return $global:Art.M[$k]
}
function _artSeed([int]$s) { if ($s -ge 0) { return $s }; $global:Art.Seed++; return $global:Art.Seed }
function _artLine([double]$o) { if ($o -lt 0) { return $global:Art.Line }; return $o }
function _artMerge([hashtable]$base, [hashtable]$over) { if ($over) { foreach ($k in $over.Keys) { $base[$k] = $over[$k] } }; return $base }
function _artNoMirror([scriptblock]$__body) {
    $__cv = $global:Art.C; $__ax = $__cv.MirrorAxis; $__cv.MirrorAxis = [float]::NaN
    try { & $__body } finally { $__cv.MirrorAxis = $__ax }
}
function _artCenters([double]$x) {
    $ax = $global:Art.C.MirrorAxis
    if ([float]::IsNaN($ax)) { return , @($x) }
    return , @($x, (2 * $ax - $x))
}
function _artRot($path, [double]$deg, [double]$cx, [double]$cy) {
    if ($deg -eq 0 -or $null -eq $path) { return $path }
    $m = New-Object System.Drawing.Drawing2D.Matrix; $m.RotateAt([float]$deg, (New-Object System.Drawing.PointF ([float]$cx), ([float]$cy))); $path.Transform($m); $m.Dispose(); return $path
}

# ------------------------------------------------------------------------------------------------ colour helpers (return strings)
function Art-Mix([string]$A, [string]$B, [double]$T = 0.5) { [OsArt.U]::Mix($A, $B, [float]$T) }
function Art-Tone([string]$Color, [double]$Mul) { [OsArt.U]::Tone($Color, [float]$Mul) }                       # <1 darker, >1 lighter
function Art-Shift([string]$Color, [double]$Hue = 0, [double]$Sat = 1, [double]$Val = 1) { [OsArt.U]::Shift($Color, [float]$Hue, [float]$Sat, [float]$Val) }

# ------------------------------------------------------------------------------------------------ canvas
function Art-New {
    param([int]$Size = 256, [int]$Width = 0, [int]$Height = 0, [int]$SS = 3, [int]$Seed = 1, [double]$DrawSize = 3, [double]$Line = -1)
    if ($Width -le 0) { $Width = $Size }; if ($Height -le 0) { $Height = $Size }
    $global:Art.C = New-Object OsArt.Canvas $Width, $Height, $SS
    $global:Art.Seed = $Seed * 1000; $global:Art.Clip = $null; $global:Art.Last = $null; $global:Art.M = @{}
    # vanilla contour = 3 px at 64 px per tile = 0.047 tile; DrawSize = tiles the canvas covers in game
    $global:Art.Line = if ($Line -gt 0) { $Line } else { [Math]::Max(2.0, 0.047 * [Math]::Max($Width, $Height) / [Math]::Max(0.5, $DrawSize)) }
}
function Art-Light([double]$X = -0.45, [double]$Y = -0.65, [double]$Z = 0.62) { $global:Art.C.SetLight([float]$X, [float]$Y, [float]$Z) }
# Everything painted while symmetry is on is also painted mirrored about the vertical line x = X.
function Art-Symmetry { param([double]$X = -1, [switch]$Off) if ($Off) { $global:Art.C.MirrorAxis = [float]::NaN } else { if ($X -lt 0) { $X = $global:Art.C.W / 2.0 }; $global:Art.C.MirrorAxis = [float]$X } }
function Art-Mask($Name) { _artMask $Name }
# Derive a new named mask: grow/shrink (px), blur, combine.
function Art-MaskOp {
    param([Parameter(Mandatory = $true)]$In, [string]$As, [double]$Grow = 0, [double]$Blur = 0, $Union, $Intersect, $Subtract, [double]$Ragged = 0, [double]$RaggedScale = 6)
    $c = $global:Art.C; $m = _artMask $In
    if ($Union) { $m = $m.Union((_artMask $Union)) }
    if ($Intersect) { $m = $m.Intersect((_artMask $Intersect)) }
    if ($Subtract) { $m = $m.Subtract((_artMask $Subtract)) }
    if ($Grow -ne 0) { $m = $m.Grow([float]($Grow * $c.SS)) }
    if ($Ragged -gt 0) { $m = $m.Ragged([float]$Ragged, [float]($RaggedScale * $c.SS), (_artSeed -1)) }
    if ($Blur -gt 0) { $m = $m.Blur([float]($Blur * $c.SS)) }
    $global:Art.Last = $m; if ($As) { $global:Art.M[$As] = $m }
}
# Run a block with every fill clipped to a mask (nests).
function Art-Clip {
    param([Parameter(Mandatory = $true, Position = 0)]$Mask, [Parameter(Mandatory = $true, Position = 1)][scriptblock]$Body)
    $__old = $global:Art.Clip; $__m = _artMask $Mask
    $global:Art.Clip = if ($__old) { $__old.Intersect($__m) } else { $__m }
    try { & $Body } finally { $global:Art.Clip = $__old }
}

# ------------------------------------------------------------------------------------------------ path builders (return GraphicsPath)
function P-Ellipse([double]$X, [double]$Y, [double]$Rx, [double]$Ry = -1, [double]$Rot = 0) { if ($Ry -lt 0) { $Ry = $Rx }; [OsArt.Geo]::Ellipse($X, $Y, $Rx, $Ry, $Rot) }
function P-Blob([double]$X, [double]$Y, [double]$Rx, [double]$Ry = -1, [double]$Rot = 0, [double]$Wobble = 0.12, [int]$Lobes = 5, [int]$Seed = -1) { if ($Ry -lt 0) { $Ry = $Rx }; [OsArt.Geo]::Blob($X, $Y, $Rx, $Ry, $Rot, $Wobble, $Lobes, (_artSeed $Seed)) }
function P-Poly([double[]]$Points) { [OsArt.Geo]::Poly([float[]]$Points) }                                    # straight-edged polygon  x,y,x,y...
function P-Curve([double[]]$Points, [double]$Tension = 0.5) { [OsArt.Geo]::Curve([float[]]$Points, $Tension) }   # smooth closed shape through points
function P-Line([double[]]$Points, [double]$Tension = 0.5) { [OsArt.Geo]::OpenCurve([float[]]$Points, $Tension) } # open curve: use with Art-Fill -Stroke w
function P-Arc([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [double]$Start, [double]$Sweep, [double]$Rot = 0) { [OsArt.Geo]::Arc($X, $Y, $Rx, $Ry, $Start, $Sweep, $Rot) }
function P-Ring([double]$X, [double]$Y, [double]$Ro, [double]$Ri) { [OsArt.Geo]::Ring($X, $Y, $Ro, $Ri) }
function P-Almond([double]$X, [double]$Y, [double]$Rx, [double]$Ry, [double]$Lower = 0.85, [double]$Rot = 0) { [OsArt.Geo]::Almond($X, $Y, $Rx, $Ry, $Lower, $Rot) }
function P-RoundRect([double]$X, [double]$Y, [double]$W, [double]$H, [double]$Rad = 2, [double]$Rot = 0) { [OsArt.Geo]::RoundRect($X, $Y, $W, $H, $Rad, $Rot) }
function P-Fang([double]$X, [double]$Y, [double]$Angle, [double]$Len, [double]$Width, [double]$Curve = 0) { [OsArt.Geo]::Fang($X, $Y, $Angle, $Len, $Width, $Curve) }
function P-Drop([double]$X, [double]$Y, [double]$Len, [double]$Width, [double]$Angle = 90) { [OsArt.Geo]::Drop($X, $Y, $Angle, $Len, $Width) }
# Centre line through points. Methods: .At(t) -> x,y,tx,ty,nx,ny ; .Off(t, side, along) -> x,y ; .AngleDeg(t) ; .Length
function Art-Rail([double[]]$Points, [int]$Samples = 0) {
    $r = [OsArt.Geo]::Spline([float[]]$Points, 48)
    if ($Samples -le 0) { $Samples = [int][Math]::Max(24, [Math]::Min(220, $r.Length / 1.5)) }
    [OsArt.Geo]::Spline([float[]]$Points, $Samples)
}
# Tapered tube along points; -Width are evenly spaced width keys (head .. tail).
function P-Tube([double[]]$Points, [double[]]$Width = @(8, 2), $Rail = $null, [switch]$FlatHead, [switch]$FlatTail) {
    if (-not $Rail) { $Rail = Art-Rail $Points }
    $w = [OsArt.Geo]::Widths([float[]]$Width, $Rail.N)
    [OsArt.Geo]::Tube($Rail, $w, (-not $FlatHead), (-not $FlatTail))
}

# ------------------------------------------------------------------------------------------------ THE primitive
# Rasterise paths (or reuse -Mask) into a coverage mask, shade it as a soft 3D form, composite it.
function Art-Fill {
    param(
        [Parameter(Position = 0)]$Paths,
        [string]$Color = '#808080', [double]$Opacity = 1,
        [double]$Shade = 0.5,          # 0 flat .. 1 strong light/shadow modelling
        [double]$Round = 6,            # px: how far in from the edge the form keeps curving (bevel radius)
        [double]$Dome = 0.35,          # 0..1: extra large-scale ball-like curvature
        [double]$Bulge = 1,            # normal steepness multiplier
        [double]$LightMix = 0.36, [double]$ShadowMul = 0.38,   # how far the derived lit colour goes to white / how dark the derived shadow is
        [string]$Shadow, [string]$Light,   # explicit shadow / lit colours (default: derived from Color)
        [int]$Cel = 0,                 # >0: band the shading into this many soft steps (vanilla-like)
        [double]$Outline = 0, [string]$OutlineColor, [double]$OutlineOpacity = 1,    # -1 = canvas default line weight
        [double]$Rim = 0, [string]$RimColor,          # cold back-light on the edge facing away from the light
        [double]$Spec = 0, [double]$SpecPower = 30,   # wet highlight
        [double]$Mottle = 0, [double]$MottleScale = 10, [int]$Seed = -1,    # blotchy brightness noise
        [double]$Fresnel = 0,          # 0..1 jelly: centre becomes transparent, rim stays
        [double]$Cast = 0, [double]$CastDist = 3, [double]$CastBlur = 3,     # soft shadow thrown on what is already painted
        [double]$InnerDark = 0,        # darken toward the contour (ambient occlusion)
        [double]$Grad = 0, [double]$GradAngle = 90, [string]$Grad2,           # linear blend to Grad2 (default: dark) along angle (90 = downward)
        [ValidateSet('Normal', 'Multiply', 'Add', 'Behind', 'Erase')][string]$Blend = 'Normal',
        [switch]$Atop,                 # only where something is already painted (keeps the silhouette)
        $Clip,                         # mask (object or name) to clip to
        [double]$Feather = 0,          # px blur of the mask (soft-edged patches, glows)
        [double]$Stroke = 0,           # >0: stroke the paths with this pen width instead of filling
        [double]$Ragged = 0, [double]$RaggedScale = 6,   # tear bites out of the contour
        [switch]$NoMirror, [string]$As, $Mask,
        [ValidateSet('Full', 'Spec', 'Rim', 'Edge')][string]$Mode = 'Full')
    $c = $global:Art.C
    if ($Mask) { $m = _artMask $Mask }
    else {
        $pa = _artPaths $Paths
        if ($pa.Length -eq 0) { return }
        $m = $c.Raster($pa, [float]$Stroke, (-not $NoMirror))
    }
    if ($Ragged -gt 0) { $m = $m.Ragged([float]$Ragged, [float]($RaggedScale * $c.SS), (_artSeed $Seed)) }
    if ($Feather -gt 0) { $m = $m.Blur([float]($Feather * $c.SS)) }
    $s = New-Object OsArt.Style
    $s.Color($Color); $s.Opacity = $Opacity; $s.Shade = $Shade; $s.Round = $Round; $s.Dome = $Dome; $s.Bulge = $Bulge; $s.Cel = $Cel; $s.LightMix = $LightMix; $s.ShadowMul = $ShadowMul
    if ($Shadow) { $s.ShadowColor($Shadow) }; if ($Light) { $s.LightColor($Light) }
    $s.Outline = (_artLine $Outline); $s.OutlineColor($(if ($OutlineColor) { $OutlineColor } else { $global:Art.Ink })); $s.OutlineOpacity = $OutlineOpacity
    $s.Rim = $Rim; if ($RimColor) { $s.RimColor($RimColor) }
    $s.Spec = $Spec; $s.SpecPower = $SpecPower; $s.Mottle = $Mottle; $s.MottleScale = $MottleScale; $s.Seed = (_artSeed $Seed)
    $s.Fresnel = $Fresnel; $s.Cast = $Cast; $s.CastDist = $CastDist; $s.CastBlur = $CastBlur; $s.InnerDark = $InnerDark
    $s.Grad = $Grad; $s.GradAngle = $GradAngle; if ($Grad2) { $s.Grad2($Grad2) }
    $s.Blend = @{ Normal = 0; Multiply = 1; Add = 2; Behind = 3; Erase = 4 }[$Blend]
    $s.Mode = @{ Full = 0; Spec = 1; Rim = 2; Edge = 3 }[$Mode]
    $s.Atop = [bool]$Atop
    $cl = _artMask $Clip
    if ($global:Art.Clip) { if ($cl) { $cl = $cl.Intersect($global:Art.Clip) } else { $cl = $global:Art.Clip } }
    $s.Clip = $cl
    $c.Paint($m, $s)
    $global:Art.Last = $m; if ($As) { $global:Art.M[$As] = $m }
}

# ------------------------------------------------------------------------------------------------ masses
# One organic lump. -Style @{...} passes any extra Art-Fill parameters.
function Art-Blob {
    param([double]$X, [double]$Y, [double]$Rx, [double]$Ry = -1, [double]$Rot = 0, [double]$Wobble = 0.12, [int]$Lobes = 5, [int]$Seed = -1,
        [string]$Color = '#5a6468', [double]$Outline = -1, [string]$As, [hashtable]$Style)
    $p = P-Blob $X $Y $Rx $Ry $Rot $Wobble $Lobes $Seed
    $o = _artMerge @{ Color = $Color; Outline = $Outline; Round = [Math]::Max(3, [Math]::Min($Rx, $(if ($Ry -lt 0) { $Rx } else { $Ry })) * 0.3); Shade = 0.55 } $Style
    if ($As) { $o.As = $As }
    Art-Fill $p @o
}
# A lobed / tumorous mass: a core with Count lumps budding around it, fused into ONE silhouette.
function Art-Lobes {
    param([double]$X, [double]$Y, [double]$R, [int]$Count = 6, [double]$Spread = 0.6, [double]$LobeSize = 0.5, [double]$Jitter = 0.35, [double]$SquashY = 1, [int]$Seed = -1,
        [string]$Color = '#5a6468', [double]$Outline = -1, [string]$As, [hashtable]$Style)
    $sd = _artSeed $Seed; $rnd = New-Object System.Random $sd
    $ps = @(P-Blob $X $Y ($R * 0.72) ($R * 0.72 * $SquashY) 0 0.1 4 $sd)
    for ($i = 0; $i -lt $Count; $i++) {
        $a = ($i + ($rnd.NextDouble() - 0.5) * $Jitter * 2) * 2 * [Math]::PI / $Count
        $d = $R * $Spread * (0.85 + $rnd.NextDouble() * 0.3); $lr = $R * $LobeSize * (0.75 + $rnd.NextDouble() * 0.5)
        $ps += P-Blob ($X + [Math]::Cos($a) * $d) ($Y + [Math]::Sin($a) * $d * $SquashY) $lr ($lr * (0.8 + $rnd.NextDouble() * 0.3)) ($rnd.NextDouble() * 180) 0.1 4 ($sd + $i + 1)
    }
    $o = _artMerge @{ Color = $Color; Outline = $Outline; Round = [Math]::Max(3, $R * $LobeSize * 0.45); Shade = 0.6; Dome = 0.5 } $Style
    if ($As) { $o.As = $As }
    Art-Fill $ps @o
}

# ------------------------------------------------------------------------------------------------ tentacles / eels / worms
# Tapered limb along a spline. Leaves the centre line in $Art.Rail (and widths in $Art.RailW) for placing extras.
function Art-Tentacle {
    param([double[]]$Points, [double[]]$Width = @(14, 9, 3), [string]$Color = '#4d5a5e', [double]$Outline = -1,
        [string]$Belly, [double]$BellySide = -1,                  # pale underside stripe on one side (-1 = right of travel)
        [int]$Suckers = 0, [string]$SuckerColor = '#d8c9b8', [double]$SuckerSide = -1, [double[]]$SuckerRange = @(0.15, 0.95),
        [int]$Segments = 0, [double]$SegmentBow = 2,              # dark annular creases
        [double]$Fin = 0, [int]$FinSide = 1, [double[]]$FinRange = @(0.2, 0.9), [int]$FinSpines = 7, [double]$FinRag = 0.35, [string]$FinColor,
        [double]$Spec = 0.25, [string]$As, [hashtable]$Style)
    $rail = Art-Rail $Points
    $w = [OsArt.Geo]::Widths([float[]]$Width, $rail.N)
    $global:Art.Rail = $rail; $global:Art.RailW = $w
    $ol = _artLine $Outline; $ink = $global:Art.Ink
    $wmax = ($Width | Measure-Object -Maximum).Maximum
    $wAt = { param([double]$t) $w[[int][Math]::Min($rail.N - 1, [Math]::Max(0, [Math]::Round($t * ($rail.N - 1))))] }
    if ($Fin -gt 0) {
        if (-not $FinColor) { $FinColor = Art-Tone $Color 0.72 }
        $fp = [OsArt.Geo]::Fin($rail, $w, $FinRange[0], $FinRange[1], $Fin, $FinSide, $FinSpines, $FinRag, 1)
        Art-Fill $fp -Color $FinColor -Outline $ol -Shade 0.25 -Round 2 -Grad 0.35 -GradAngle ($rail.AngleDeg(0.5) - 90 * $FinSide) -As '_fin'
        $rays = @()
        for ($k = 1; $k -lt $FinSpines; $k++) {
            $u = $k / $FinSpines; $t = $FinRange[0] + ($FinRange[1] - $FinRange[0]) * $u
            $hw = (& $wAt $t) * 0.5; $h = $Fin * [Math]::Pow([Math]::Sin([Math]::PI * $u), 0.55) * 0.92
            $a = $rail.Off($t, $FinSide * $hw * 0.5, 0); $b = $rail.Off($t, $FinSide * ($hw + $h), - $h * 0.35)
            $rays += P-Line @($a[0], $a[1], $b[0], $b[1])
        }
        Art-Fill $rays -Stroke 1.1 -Color (Art-Tone $FinColor 0.45) -Shade 0 -Opacity 0.8 -Clip '_fin'
    }
    $tube = [OsArt.Geo]::Tube($rail, $w, $true, $true)
    $o = _artMerge @{ Color = $Color; Outline = $ol; Round = [Math]::Max(1.5, $wmax * 0.24); Shade = 0.6; Dome = 0.2; Spec = $Spec; SpecPower = 26 } $Style
    $o.As = '_tube'
    Art-Fill $tube @o
    if ($As) { $global:Art.M[$As] = $global:Art.M['_tube'] }
    if ($Belly) {
        $n = $rail.N; $pts = New-Object 'System.Collections.Generic.List[double]'
        for ($i = 0; $i -lt $n; $i += 2) { $pts.Add($rail.X[$i] + $BellySide * $rail.NX[$i] * $w[$i] * 0.30); $pts.Add($rail.Y[$i] + $BellySide * $rail.NY[$i] * $w[$i] * 0.30) }
        $bw = @(); foreach ($k in $Width) { $bw += $k * 0.42 }
        Art-Fill (P-Tube $pts.ToArray() $bw) -Color $Belly -Shade 0 -Feather ([Math]::Max(0.8, $wmax * 0.07)) -Opacity 0.85 -Clip '_tube'
    }
    if ($Segments -gt 0) {
        $ln = @()
        for ($k = 1; $k -le $Segments; $k++) {
            $t = $k / ($Segments + 1.0); $hw = (& $wAt $t) * 0.5
            $a = $rail.Off($t, $hw, 0); $m = $rail.Off($t, 0, - $SegmentBow); $b = $rail.Off($t, - $hw, 0)
            $ln += P-Line @($a[0], $a[1], $m[0], $m[1], $b[0], $b[1])
        }
        Art-Fill $ln -Stroke ([Math]::Max(0.9, $wmax * 0.06)) -Color $ink -Shade 0 -Opacity 0.5 -Clip '_tube'
    }
    if ($Suckers -gt 0) {
        $rings = @(); $holes = @()
        for ($k = 0; $k -lt $Suckers; $k++) {
            $t = $SuckerRange[0] + ($SuckerRange[1] - $SuckerRange[0]) * ($k + 0.5) / $Suckers
            $hw = (& $wAt $t) * 0.5; $r = $hw * 0.40; if ($r -lt 0.8) { continue }
            $p = $rail.Off($t, $SuckerSide * $hw * 0.46, 0)
            $rings += P-Ellipse $p[0] $p[1] $r ($r * 0.9) ($rail.AngleDeg($t))
            $holes += P-Ellipse $p[0] $p[1] ($r * 0.45) ($r * 0.4) ($rail.AngleDeg($t))
        }
        Art-Fill $rings -Color $SuckerColor -Outline ([Math]::Min(1.0, $ol * 0.35)) -OutlineOpacity 0.8 -Shade 0.5 -Round 1.2 -Clip '_tube'
        Art-Fill $holes -Color (Art-Tone $SuckerColor 0.3) -Shade 0 -Clip '_tube'
    }
}
# A dark fold / wrinkle line (tapered, no outline). Vanilla uses these instead of fine detail.
function Art-Crease {
    param([double[]]$Points, [double[]]$Width = @(0.5, 2.5, 0.5), [string]$Color, [double]$Opacity = 0.6, $Clip, [switch]$Light)
    if (-not $Color) { $Color = $(if ($Light) { '#ffffff' } else { $global:Art.Ink }) }
    $o = @{ Color = $Color; Shade = 0; Opacity = $Opacity; Atop = $true }
    if ($Clip) { $o.Clip = $Clip }
    Art-Fill (P-Tube $Points $Width) @o
}

# ------------------------------------------------------------------------------------------------ eyes
function Art-Eye {
    param([double]$X, [double]$Y, [double]$R = 8,
        [ValidateSet('Human', 'Fish', 'Slit', 'Goat', 'Compound', 'Blind', 'Glow', 'Hollow')][string]$Kind = 'Fish',
        [string]$Iris, [string]$Sclera = '#e6dfcd', [double[]]$Look = @(0, 0), [double]$Pupil = 1, [double]$Angle = 0,
        [double]$Lid = 0, [string]$LidColor = '#4a4f52', [int]$Bloodshot = 0, [double]$Outline = -2, [double]$Glow = 0, [int]$Seed = -1)
    $ink = $global:Art.Ink; $sd = _artSeed $Seed
    $ol = if ($Outline -le -2) { [Math]::Max(1.0, [Math]::Min($global:Art.Line, $R * 0.22)) } else { _artLine $Outline }
    $lx = $Look[0]; $ly = $Look[1]
    switch ($Kind) {
        'Human' {
            if (-not $Iris) { $Iris = '#5d7f86' }
            $ry = $R * 0.60
            Art-Fill (P-Almond $X $Y $R $ry 0.8 $Angle) -Color $Sclera -Outline $ol -Shade 0.45 -Round ($ry * 0.6) -InnerDark 0.45 -Shadow (Art-Mix $Sclera '#6a3a3a' 0.55) -As '_eye'
            if ($Bloodshot -gt 0) {
                $v = @()
                for ($k = 0; $k -lt $Bloodshot; $k++) {
                    $side = if ($k % 2 -eq 0) { -1 } else { 1 }
                    $v += [OsArt.Geo]::Veins($X + $side * $R * 0.95, $Y + ($k - $Bloodshot / 2.0) * $ry * 0.25, $(if ($side -lt 0) { 0 } else { 180 }) + ($k * 37 % 50) - 25, $R * 0.8, [Math]::Max(0.6, $R * 0.07), 1, 0.9, 0.3, $sd + $k)
                }
                Art-Fill $v -Color '#a3262a' -Shade 0 -Opacity 0.8 -Clip '_eye'
            }
            $ir = $ry * 0.92; $ix = $X + $lx * $R * 0.38; $iy = $Y + $ly * $ry * 0.35
            Art-Fill (P-Ellipse $ix $iy $ir) -Color (Art-Tone $Iris 0.5) -Shade 0 -Clip '_eye'
            Art-Fill (P-Ellipse $ix $iy ($ir * 0.8)) -Color $Iris -Shade 0.4 -Round ($ir * 0.5) -Clip '_eye'
            Art-Fill (P-Ellipse $ix $iy ($ir * 0.42 * $Pupil)) -Color '#07080a' -Shade 0 -Clip '_eye'
            $hx = $ir * 0.3; $hy = $ir * 0.35
        }
        'Compound' {
            if (-not $Iris) { $Iris = '#7a2e22' }
            Art-Fill (P-Ellipse $X $Y $R ($R * 0.9) $Angle) -Color '#150d0c' -Outline $ol -Shade 0 -As '_eye'
            $sp = [Math]::Max(2.2, $R / 3.2); $fac = @()
            for ($gy = - $R; $gy -le $R; $gy += $sp * 0.87) {
                $row = [Math]::Round($gy / ($sp * 0.87))
                for ($gx = - $R; $gx -le $R; $gx += $sp) { $fac += P-Ellipse ($X + $gx + $(if ($row % 2) { $sp / 2 } else { 0 })) ($Y + $gy) ($sp * 0.40) }
            }
            Art-Fill $fac -Color $Iris -Shade 0.9 -Round ($sp * 0.3) -Dome 0 -Spec 0.9 -SpecPower 12 -Clip '_eye'
            Art-Fill -Mask '_eye' -Mode Edge -Color '#000000' -InnerDark 0.9 -Round ($R * 0.45) -Atop
            $hx = $R * 0.3; $hy = $R * 0.35; $ir = $R * 0.9
        }
        'Hollow' {
            Art-Fill (P-Ellipse $X $Y $R ($R * 0.85) $Angle) -Color '#060607' -Outline $ol -Shade 0 -As '_eye'
            Art-Fill (P-Ellipse ($X + $R * 0.1) ($Y + $R * 0.2) ($R * 0.8) ($R * 0.6)) -Color '#3a1c20' -Shade 0 -Feather ($R * 0.3) -Opacity 0.7 -Clip '_eye'
            $hx = 0; $hy = 0; $ir = 0
        }
        'Glow' {
            if (-not $Iris) { $Iris = '#9ff5e0' }
            Art-Fill (P-Ellipse $X $Y $R ($R * 0.9) $Angle) -Color '#060809' -Outline $ol -Shade 0 -As '_eye'
            Art-Fill (P-Ellipse $X $Y ($R * 0.72)) -Color $Iris -Shade 0 -Feather ($R * 0.18) -Clip '_eye'
            Art-Fill (P-Ellipse $X $Y ($R * 0.36)) -Color '#ffffff' -Shade 0 -Feather ($R * 0.15) -Opacity 0.9 -Clip '_eye'
            if ($Glow -le 0) { $Glow = 0.6 }
            $hx = 0; $hy = 0; $ir = 0
        }
        default {
            # Fish / Slit / Goat / Blind: a round lidless eye that is nearly all iris
            if (-not $Iris) { $Iris = $(if ($Kind -eq 'Blind') { '#b4c0c0' } else { '#c8b35a' }) }
            Art-Fill (P-Ellipse $X $Y $R ($R * 0.95) $Angle) -Color (Art-Tone $Iris 0.35) -Outline $ol -Shade 0 -As '_eye'
            Art-Fill (P-Ellipse $X $Y ($R * 0.84) ($R * 0.8) $Angle) -Color $Iris -Shade 0.55 -Round ($R * 0.45) -Dome 0 -Mottle $(if ($Kind -eq 'Blind') { 0.25 } else { 0.08 }) -MottleScale ($R * 0.5) -Clip '_eye'
            $px = $X + $lx * $R * 0.3; $py = $Y + $ly * $R * 0.3
            if ($Kind -eq 'Fish') { Art-Fill (P-Ellipse $px $py ($R * 0.48 * $Pupil)) -Color '#050607' -Shade 0 -Clip '_eye' }
            elseif ($Kind -eq 'Slit') { Art-Fill (P-Ellipse $px $py ($R * 0.15 * $Pupil) ($R * 0.78) $Angle) -Color '#050607' -Shade 0 -Clip '_eye' }
            elseif ($Kind -eq 'Goat') { Art-Fill (P-RoundRect $px $py ($R * 1.15) ($R * 0.42 * $Pupil) ($R * 0.16) $Angle) -Color '#050607' -Shade 0 -Clip '_eye' }
            else { Art-Fill (P-Ellipse $px $py ($R * 0.4)) -Color '#e9efee' -Shade 0 -Feather ($R * 0.2) -Opacity 0.55 -Clip '_eye' }
            $hx = $R * 0.32; $hy = $R * 0.36; $ir = $R
        }
    }
    if ($Lid -gt 0) {
        $ry2 = $(if ($Kind -eq 'Human') { $R * 0.60 } else { $R * 0.95 })
        Art-Fill (P-Ellipse $X ($Y - $ry2 * 2 * (1 - $Lid) - $ry2 * 0.15) ($R * 1.25) ($ry2 * 1.05) $Angle) -Color $LidColor -Shade 0.3 -Round ($R * 0.3) -Outline ([Math]::Min(1.2, $ol)) -Clip '_eye'
    }
    if ($ir -gt 0 -and $Kind -ne 'Blind') {
        # the catch-light keeps its up-left offset on mirrored eyes too
        _artNoMirror {
            foreach ($cx in (_artCenters $X)) {
                $dx = $(if ($cx -eq $X) { $lx } else { - $lx })
                Art-Fill (P-Ellipse ($cx + $dx * $R * 0.3 - $hx) ($Y + $ly * $R * 0.3 - $hy) ([Math]::Max(0.7, $ir * 0.2))) -Color '#ffffff' -Shade 0 -Opacity 0.92 -Clip '_eye'
            }
        }
    }
    if ($Glow -gt 0) {
        if (-not $Iris) { $Iris = '#9ff5e0' }
        Art-Fill (P-Ellipse $X $Y ($R * 2.4)) -Color $Iris -Shade 0 -Feather ($R * 0.8) -Opacity $Glow -Blend Add
    }
}

# ------------------------------------------------------------------------------------------------ teeth and mouths
# Fangs standing on an elliptical rim, pointing at the centre (lamprey rings, maws, sphincters).
function Art-TeethRing {
    param([double]$X, [double]$Y, [double]$Rx, [double]$Ry = -1, [int]$Count = 12, [double]$Len = 8, [double]$Width = 4, [double]$From = 0, [double]$To = 360,
        [double]$Jitter = 0.3, [double]$Curve = 0, [double]$Angle = 0, [string]$Color = '#ddd5bd', [double]$Outline = 1.0, [switch]$Outward, $Clip, [int]$Seed = -1)
    if ($Ry -lt 0) { $Ry = $Rx }
    $rnd = New-Object System.Random (_artSeed $Seed); $ps = @(); $ar = $Angle * [Math]::PI / 180
    for ($k = 0; $k -lt $Count; $k++) {
        $th = ($From + ($To - $From) * ($k + 0.5) / $Count) * [Math]::PI / 180
        $ex = [Math]::Cos($th) * $Rx; $ey = [Math]::Sin($th) * $Ry
        $bx = $X + $ex * [Math]::Cos($ar) - $ey * [Math]::Sin($ar); $by = $Y + $ex * [Math]::Sin($ar) + $ey * [Math]::Cos($ar)
        $dir = [Math]::Atan2($Y - $by, $X - $bx) * 180 / [Math]::PI; if ($Outward) { $dir += 180 }
        $l = $Len * (1 + ($rnd.NextDouble() - 0.5) * 2 * $Jitter)
        $ps += P-Fang $bx $by $dir $l ($Width * (0.85 + $rnd.NextDouble() * 0.3)) (($rnd.NextDouble() - 0.5) * $Curve * 2)
    }
    $o = @{ Color = $Color; Outline = $Outline; Shade = 0.55; Round = [Math]::Max(0.8, $Width * 0.3); Dome = 0; Shadow = (Art-Mix $Color '#4a2a22' 0.6) }
    if ($Clip) { $o.Clip = $Clip }
    Art-Fill $ps @o
}
# A row of blunt, human-like teeth between two points. -Side +1 = teeth hang down from the line, -1 = stand up.
function Art-TeethRow {
    param([double]$X1, [double]$Y1, [double]$X2, [double]$Y2, [int]$Count = 6, [double]$Height = 6, [double]$Sag = 0, [int]$Side = 1, [double]$Gap = 0.12,
        [string]$Color = '#e2dac2', [double]$Outline = 0.8, $Clip, [double]$Jitter = 0.12, [int]$Seed = -1,
        [switch]$Needle, [double]$Curve = 0)          # -Needle: thin pointed fangs (anglerfish / viperfish) instead of blunt human teeth
    $rnd = New-Object System.Random (_artSeed $Seed); $ps = @()
    $dx = $X2 - $X1; $dy = $Y2 - $Y1; $len = [Math]::Sqrt($dx * $dx + $dy * $dy); $ang = [Math]::Atan2($dy, $dx) * 180 / [Math]::PI
    $nx = - $dy / $len; $ny = $dx / $len; $tw = $len / $Count
    for ($k = 0; $k -lt $Count; $k++) {
        $u = ($k + 0.5) / $Count; $sg = $Sag * 4 * $u * (1 - $u)
        if ($Needle) {
            $h = $Height * (1 + ($rnd.NextDouble() - 0.5) * 2 * [Math]::Max($Jitter, 0.3))
            $ps += P-Fang ($X1 + $dx * $u + $nx * $sg) ($Y1 + $dy * $u + $ny * $sg) ([Math]::Atan2($ny * $Side, $nx * $Side) * 180 / [Math]::PI + ($rnd.NextDouble() - 0.5) * 16) $h ($tw * (1 - $Gap)) $Curve
            continue
        }
        $h = $Height * (1 + ($rnd.NextDouble() - 0.5) * 2 * $Jitter) * (0.8 + 0.2 * [Math]::Sin([Math]::PI * $u))
        $cx = $X1 + $dx * $u + $nx * ($sg + $Side * $h * 0.5); $cy = $Y1 + $dy * $u + $ny * ($sg + $Side * $h * 0.5)
        $ps += P-RoundRect $cx $cy ($tw * (1 - $Gap)) $h ($tw * 0.28) ($ang + ($rnd.NextDouble() - 0.5) * 10 * $Jitter * 5)
    }
    $o = @{ Color = $Color; Outline = $Outline; Shade = 0.5; Round = [Math]::Max(0.8, $tw * 0.3); Dome = 0; Shadow = (Art-Mix $Color '#5a3a2a' 0.55) }
    if ($Clip) { $o.Clip = $Clip }
    Art-Fill $ps @o
}
function Art-Mouth {
    param([double]$X, [double]$Y, [double]$Rx = 20, [double]$Ry = -1, [double]$Angle = 0,
        [ValidateSet('Lamprey', 'Maw', 'Human', 'Slit')][string]$Kind = 'Maw',
        [int]$Teeth = 14, [int]$Rings = 3, [double]$ToothLen = -1, [string]$ToothColor = '#ddd5bd',
        [string]$Lip, [string]$Throat = '#7a2a36', [double]$Outline = -1, [string]$As, [int]$Seed = -1)
    if ($Ry -lt 0) { $Ry = $(if ($Kind -eq 'Lamprey') { $Rx } else { $Rx * 0.6 }) }
    $ol = _artLine $Outline; $sd = _artSeed $Seed; $ink = $global:Art.Ink
    $nm = if ($As) { $As } else { '_mouth' }
    switch ($Kind) {
        'Lamprey' {
            if ($ToothLen -lt 0) { $ToothLen = $Rx * 0.26 }
            if ($Lip) { Art-Fill (P-Blob $X $Y ($Rx * 1.16) ($Ry * 1.16) $Angle 0.05 9 $sd) -Color $Lip -Outline $ol -Shade 0.65 -Round ($Rx * 0.16) -Dome 0 }
            Art-Fill (P-Ellipse $X $Y $Rx $Ry $Angle) -Color $Throat -Outline ([Math]::Min($ol, 1.6)) -Shade 0 -InnerDark 0 -As $nm
            Art-Fill (P-Ellipse $X $Y ($Rx * 0.74) ($Ry * 0.74) $Angle) -Color (Art-Tone $Throat 0.45) -Shade 0 -Feather ($Rx * 0.12) -Clip $nm
            for ($j = $Rings - 1; $j -ge 0; $j--) {
                $f = 1 - $j * (0.74 / [Math]::Max(1, $Rings)); $cnt = [int][Math]::Max(5, [Math]::Round($Teeth * (0.45 + 0.55 * $f)))
                Art-TeethRing -X $X -Y $Y -Rx ($Rx * $f * 0.98) -Ry ($Ry * $f * 0.98) -Count $cnt -Len ($ToothLen * (0.55 + 0.45 * $f)) -Width ($ToothLen * 0.5 * (0.6 + 0.4 * $f)) -From ($j * 17) -To (360 + $j * 17) `
                    -Angle $Angle -Color (Art-Tone $ToothColor (1 - $j * 0.12)) -Outline ([Math]::Min(1.0, $ol * 0.3)) -Jitter 0.2 -Clip $nm -Seed ($sd + $j)
            }
            Art-Fill (P-Ellipse $X $Y ($Rx * 0.2) ($Ry * 0.2) $Angle) -Color '#050304' -Shade 0 -Feather ($Rx * 0.07) -Clip $nm
        }
        'Maw' {
            if ($ToothLen -lt 0) { $ToothLen = $Ry * 0.62 }
            if ($Lip) { Art-Fill (P-Ellipse $X $Y ($Rx * 1.13) ($Ry * 1.2) $Angle) -Color $Lip -Outline $ol -Shade 0.6 -Round ($Ry * 0.25) -Dome 0 }
            Art-Fill (P-Ellipse $X $Y $Rx $Ry $Angle) -Color $Throat -Outline ([Math]::Min($ol, 1.8)) -Shade 0 -As $nm
            Art-Fill (P-Ellipse $X ($Y + $Ry * 0.1) ($Rx * 0.7) ($Ry * 0.62) $Angle) -Color (Art-Tone $Throat 0.3) -Shade 0 -Feather ($Ry * 0.22) -Clip $nm
            $up = [int][Math]::Ceiling($Teeth * 0.55); $dn = $Teeth - $up
            Art-TeethRing -X $X -Y $Y -Rx ($Rx * 0.99) -Ry ($Ry * 0.99) -Count $dn -Len ($ToothLen * 0.75) -Width ($ToothLen * 0.36) -From 12 -To 168 -Angle $Angle -Color (Art-Tone $ToothColor 0.9) -Outline 0.9 -Jitter 0.35 -Clip $nm -Seed ($sd + 1)
            Art-TeethRing -X $X -Y $Y -Rx ($Rx * 0.99) -Ry ($Ry * 0.99) -Count $up -Len $ToothLen -Width ($ToothLen * 0.38) -From 192 -To 348 -Angle $Angle -Color $ToothColor -Outline 0.9 -Jitter 0.35 -Clip $nm -Seed ($sd + 2)
        }
        'Human' {
            if (-not $Lip) { $Lip = '#8a4a4c' }
            Art-Fill (P-Almond $X $Y ($Rx * 1.12) ($Ry * 1.25) 1.0 $Angle) -Color $Lip -Outline $ol -Shade 0.55 -Round ($Ry * 0.3) -Dome 0
            Art-Fill (P-Almond $X $Y $Rx $Ry 1.0 $Angle) -Color '#16080a' -Shade 0 -Outline 0.8 -As $nm
            Art-Fill (P-Ellipse $X ($Y + $Ry * 0.45) ($Rx * 0.5) ($Ry * 0.45)) -Color '#7a3038' -Shade 0.4 -Round ($Ry * 0.3) -Clip $nm
            $n = [int][Math]::Max(4, [Math]::Round($Teeth / 2.0)); $th = $Ry * 0.55
            _artNoMirror {
                foreach ($cx in (_artCenters $X)) {
                    Art-TeethRow -X1 ($cx - $Rx * 0.84) -Y1 ($Y - $Ry * 0.5) -X2 ($cx + $Rx * 0.84) -Y2 ($Y - $Ry * 0.5) -Count $n -Height $th -Sag ($Ry * 0.22) -Side 1 -Color $ToothColor -Clip $nm -Seed ($sd + 3)
                    Art-TeethRow -X1 ($cx - $Rx * 0.74) -Y1 ($Y + $Ry * 0.52) -X2 ($cx + $Rx * 0.74) -Y2 ($Y + $Ry * 0.52) -Count ($n - 1) -Height ($th * 0.8) -Sag ($Ry * -0.2) -Side -1 -Color (Art-Tone $ToothColor 0.88) -Clip $nm -Seed ($sd + 4)
                }
            }
        }
        'Slit' {
            Art-Fill (P-Almond $X $Y $Rx ($Ry * 0.35) 1.0 $Angle) -Color '#0c0607' -Shade 0 -Outline ([Math]::Min($ol, 1.2)) -As $nm
            Art-Fill (P-Almond $X $Y ($Rx * 0.8) ($Ry * 0.16) 1.0 $Angle) -Color $Throat -Shade 0 -Clip $nm
        }
    }
}
# A drowned human face (the "face where no face should be" motif). Low detail on purpose: two sockets + a mouth read at any zoom.
function Art-Face {
    param([double]$X, [double]$Y, [double]$W = 40, [double]$H = -1, [string]$Skin = '#b3bcab', [double]$Angle = 0,
        [ValidateSet('Scream', 'Slack', 'Sleep', 'Hollow', 'Smile', 'Back')][string]$Expression = 'Scream', [double]$Outline = 0, [double]$Opacity = 1, [string]$As, [int]$Seed = -1)
    if ($H -lt 0) { $H = $W * 1.32 }
    $rx = $W / 2; $ry = $H / 2; $dark = Art-Mix $Skin '#1a1418' 0.78; $mid = Art-Mix $Skin '#3a2a30' 0.45
    $nm = if ($As) { $As } else { '_face' }; $sd = _artSeed $Seed
    $head = _artRot (P-Curve @(($X), ($Y - $ry), ($X + $rx * 0.82), ($Y - $ry * 0.62), ($X + $rx * 0.9), ($Y + $ry * 0.05), ($X + $rx * 0.55), ($Y + $ry * 0.72), ($X), ($Y + $ry),
            ($X - $rx * 0.55), ($Y + $ry * 0.72), ($X - $rx * 0.9), ($Y + $ry * 0.05), ($X - $rx * 0.82), ($Y - $ry * 0.62)) 0.5) $Angle $X $Y
    Art-Fill $head -Color $Skin -Opacity $Opacity -Outline $Outline -Shade 0.6 -Round ($rx * 0.4) -Dome 0.5 -InnerDark 0.35 -As $nm
    $ar = $Angle * [Math]::PI / 180
    $pt = { param([double]$u, [double]$v) $ex = $u * $rx; $ey = $v * $ry; @(($X + $ex * [Math]::Cos($ar) - $ey * [Math]::Sin($ar)), ($Y + $ex * [Math]::Sin($ar) + $ey * [Math]::Cos($ar))) }
    _artNoMirror {
        foreach ($cx0 in (_artCenters $X)) {
            $shift = $cx0 - $X
            Art-Clip $nm {
                # cheek hollows and brow shadow
                foreach ($sg in @(-1, 1)) {
                    if ($Expression -eq 'Back') { continue }
                    $q = & $pt ($sg * 0.5) 0.38; Art-Fill (P-Ellipse ($q[0] + $shift) $q[1] ($rx * 0.26) ($ry * 0.3) ($Angle + $sg * 15)) -Color $mid -Shade 0 -Feather ($rx * 0.12) -Opacity (0.55 * $Opacity)
                    $e = & $pt ($sg * 0.4) -0.16
                    Art-Fill (P-Ellipse ($e[0] + $shift) $e[1] ($rx * 0.3) ($ry * 0.2) ($Angle + $sg * 8)) -Color $dark -Shade 0 -Feather ($rx * 0.06) -Opacity $Opacity
                    if ($Expression -eq 'Scream' -or $Expression -eq 'Smile') {
                        Art-Fill (P-Ellipse ($e[0] + $shift) ($e[1] + $ry * 0.02) ($rx * 0.13) ($ry * 0.085)) -Color '#e9e6d6' -Shade 0 -Opacity (0.95 * $Opacity)
                        Art-Fill (P-Ellipse ($e[0] + $shift) ($e[1] + $ry * 0.02) ($rx * 0.045)) -Color '#050506' -Shade 0 -Opacity $Opacity
                    }
                    elseif ($Expression -eq 'Sleep' -or $Expression -eq 'Slack') {
                        Art-Fill (P-Line @(($e[0] + $shift - $rx * 0.18), ($e[1] + $ry * 0.03), ($e[0] + $shift), ($e[1] + $ry * 0.07), ($e[0] + $shift + $rx * 0.18), ($e[1] + $ry * 0.03))) -Stroke ([Math]::Max(0.8, $rx * 0.05)) -Color '#0a0a0c' -Shade 0 -Opacity $Opacity
                    }
                }
                $n = & $pt 0 0.16
                if ($Expression -eq 'Back') {
                    # back of the head: nape shadow and thin wet hair falling from the crown
                    $nq = & $pt 0 0.75; Art-Fill (P-Ellipse ($nq[0] + $shift) $nq[1] ($rx * 0.5) ($ry * 0.3) $Angle) -Color $mid -Shade 0 -Feather ($rx * 0.15) -Opacity (0.6 * $Opacity)
                    $hp = New-Object 'System.Collections.Generic.List[object]'
                    for ($hk = 0; $hk -lt 9; $hk++) {
                        $hu = ($hk - 4) / 4.0 + 0.07 * [Math]::Sin($hk * 2.9); $h0 = & $pt ($hu * 0.2) -0.92; $h1 = & $pt ($hu * 0.8 + 0.08 * [Math]::Sin($hk * 2.1)) (-0.2 + 0.15 * [Math]::Sin($hk * 2.1)); $h2 = & $pt ($hu * 0.9 - 0.12 * [Math]::Sin($hk * 1.3)) (0.35 + 0.5 * [Math]::Abs([Math]::Sin($hk * 1.7)))
                        $hp.Add((P-Tube @(($h0[0] + $shift), $h0[1], ($h1[0] + $shift), $h1[1], ($h2[0] + $shift), $h2[1]) @(($rx * 0.05), ($rx * 0.06), ($rx * 0.015))))
                    }
                    Art-Fill $hp -Color (Art-Mix $dark '#0c0a0c' 0.5) -Shade 0 -Opacity (0.85 * $Opacity)
                    return
                }
                Art-Fill (P-Tube @(($n[0] + $shift), ($n[1] - $ry * 0.3), ($n[0] + $shift + $rx * 0.04), ($n[1])) @(($rx * 0.05), ($rx * 0.16))) -Color $mid -Shade 0 -Feather ($rx * 0.04) -Opacity (0.8 * $Opacity)
                Art-Fill @((P-Ellipse ($n[0] + $shift - $rx * 0.08) ($n[1] + $ry * 0.03) ($rx * 0.04)), (P-Ellipse ($n[0] + $shift + $rx * 0.08) ($n[1] + $ry * 0.03) ($rx * 0.04))) -Color $dark -Shade 0 -Opacity $Opacity
                $m = & $pt 0 0.56
                switch ($Expression) {
                    'Scream' {
                        Art-Fill (P-Ellipse ($m[0] + $shift) $m[1] ($rx * 0.3) ($ry * 0.3) $Angle) -Color '#0a0506' -Shade 0 -Opacity $Opacity
                        Art-Fill (P-Ellipse ($m[0] + $shift) ($m[1] + $ry * 0.14) ($rx * 0.17) ($ry * 0.12)) -Color '#5a2028' -Shade 0 -Feather ($rx * 0.04) -Opacity $Opacity
                        Art-TeethRow -X1 ($m[0] + $shift - $rx * 0.2) -Y1 ($m[1] - $ry * 0.26) -X2 ($m[0] + $shift + $rx * 0.2) -Y2 ($m[1] - $ry * 0.26) -Count 4 -Height ($ry * 0.1) -Sag ($ry * 0.03) -Outline 0.5 -Seed $sd
                    }
                    'Smile' {
                        Art-Fill (P-Curve @(($m[0] + $shift - $rx * 0.5), ($m[1] - $ry * 0.14), ($m[0] + $shift), ($m[1] - $ry * 0.02), ($m[0] + $shift + $rx * 0.5), ($m[1] - $ry * 0.14), ($m[0] + $shift + $rx * 0.3), ($m[1] + $ry * 0.14), ($m[0] + $shift), ($m[1] + $ry * 0.22), ($m[0] + $shift - $rx * 0.3), ($m[1] + $ry * 0.14)) 0.4) -Color '#0a0506' -Shade 0 -Opacity $Opacity -As '_smile'
                        Art-TeethRow -X1 ($m[0] + $shift - $rx * 0.42) -Y1 ($m[1] - $ry * 0.1) -X2 ($m[0] + $shift + $rx * 0.42) -Y2 ($m[1] - $ry * 0.1) -Count 7 -Height ($ry * 0.12) -Sag ($ry * 0.08) -Outline 0.5 -Clip '_smile' -Seed $sd
                    }
                    'Hollow' { Art-Fill (P-Ellipse ($m[0] + $shift) $m[1] ($rx * 0.22) ($ry * 0.2) $Angle) -Color '#060405' -Shade 0 -Feather ($rx * 0.03) -Opacity $Opacity }
                    default { Art-Fill (P-Almond ($m[0] + $shift) $m[1] ($rx * 0.26) ($ry * 0.07) 1.4 $Angle) -Color '#0c0708' -Shade 0 -Opacity $Opacity }
                }
            }
        }
    }
}

# ------------------------------------------------------------------------------------------------ surface clutter
# Sprinkle small features inside a remembered mask.
function Art-Scatter {
    param([Parameter(Mandatory = $true)]$In, [ValidateSet('Barnacle', 'Pore', 'Pustule', 'Spot', 'Bump', 'Eye', 'Sucker')][string]$Kind = 'Barnacle',
        [int]$Count = 20, [double[]]$Size = @(3, 6), [double]$MinDist = -1, [double]$Margin = -1, [string]$Color, [double]$Opacity = 1, [int]$Seed = -1,
        [string]$EyeKind = 'Fish', [string]$Iris)
    $c = $global:Art.C; $m = _artMask $In; $sd = _artSeed $Seed; $rnd = New-Object System.Random $sd
    if ($MinDist -lt 0) { $MinDist = $Size[1] * 1.6 }; if ($Margin -lt 0) { $Margin = $Size[1] * 0.8 }
    $pt = [OsArt.Geo]::Scatter($m, $c.SS, $Count, $MinDist, $Margin, $sd)
    $n = [Math]::Min($Count, [int]($pt.Length / 2)); if ($n -le 0) { return }
    $a = New-Object 'System.Collections.Generic.List[object]'; $b = New-Object 'System.Collections.Generic.List[object]'; $d = New-Object 'System.Collections.Generic.List[object]'; $ink = $global:Art.Ink
    _artNoMirror {
        for ($i = 0; $i -lt $n; $i++) {
            $x = $pt[$i * 2]; $y = $pt[$i * 2 + 1]; $r = $Size[0] + ($Size[1] - $Size[0]) * [Math]::Pow($rnd.NextDouble(), 1.6); $rot = $rnd.NextDouble() * 180
            switch ($Kind) {
                'Barnacle' { $a.Add((P-Blob $x $y $r ($r * 0.88) $rot 0.1 6 ($sd + $i))); $b.Add((P-Ellipse $x $y ($r * 0.5) ($r * 0.42) $rot)); $d.Add((P-Ellipse $x $y ($r * 0.34) ($r * 0.13) $rot)) }
                'Pore' { $a.Add((P-Ellipse ($x + $r * 0.18) ($y + $r * 0.28) $r ($r * 0.8) $rot)); $b.Add((P-Ellipse $x $y ($r * 0.82) ($r * 0.62) $rot)) }
                'Pustule' { $a.Add((P-Ellipse $x $y $r ($r * 0.92) $rot)); $b.Add((P-Ellipse ($x - $r * 0.15) ($y - $r * 0.2) ($r * 0.36))) }
                'Spot' { $a.Add((P-Blob $x $y $r ($r * 0.8) $rot 0.2 4 ($sd + $i))) }
                'Bump' { $a.Add((P-Ellipse ($x - $r * 0.2) ($y - $r * 0.25) ($r * 0.8))); $b.Add((P-Ellipse ($x + $r * 0.25) ($y + $r * 0.3) $r ($r * 0.8))) }
                'Sucker' { $a.Add((P-Ellipse $x $y $r ($r * 0.9) $rot)); $b.Add((P-Ellipse $x $y ($r * 0.45) ($r * 0.4) $rot)) }
                'Eye' { Art-Eye -X $x -Y $y -R $r -Kind $EyeKind -Iris $Iris -Look @((($rnd.NextDouble() - 0.5) * 1.6), (($rnd.NextDouble() - 0.5) * 1.6)) -Seed ($sd + $i) }
            }
        }
        switch ($Kind) {
            'Barnacle' {
                if (-not $Color) { $Color = '#b7b09a' }
                Art-Fill $a -Color $Color -Outline 1.1 -Shade 0.75 -Round ($Size[1] * 0.45) -Dome 0 -Cast 0.35 -CastDist 1.2 -CastBlur 1.2 -Opacity $Opacity -Clip $m
                Art-Fill $b -Color (Art-Tone $Color 0.55) -Shade 0 -Opacity $Opacity -Clip $m
                Art-Fill $d -Color '#17120f' -Shade 0 -Opacity $Opacity -Clip $m
            }
            'Pore' {
                Art-Fill $a -Color '#ffffff' -Shade 0 -Opacity (0.16 * $Opacity) -Feather 0.5 -Clip $m -Atop
                Art-Fill $b -Color $(if ($Color) { $Color } else { '#120d10' }) -Shade 0 -Opacity (0.85 * $Opacity) -Clip $m -Atop
            }
            'Pustule' {
                if (-not $Color) { $Color = '#c9b56c' }
                Art-Fill $a -Color $Color -Outline 0.9 -OutlineOpacity 0.75 -Shade 0.8 -Round ($Size[1] * 0.5) -Dome 0 -Spec 0.5 -Cast 0.3 -CastDist 1 -CastBlur 1 -Opacity $Opacity -Clip $m
                Art-Fill $b -Color (Art-Tone $Color 1.55) -Shade 0 -Feather 0.4 -Opacity (0.85 * $Opacity) -Clip $m
            }
            'Spot' { Art-Fill $a -Color $(if ($Color) { $Color } else { '#20242a' }) -Shade 0 -Feather 0.7 -Opacity (0.55 * $Opacity) -Blend Multiply -Clip $m -Atop }
            'Bump' {
                Art-Fill $b -Color '#000000' -Shade 0 -Feather 0.9 -Opacity (0.28 * $Opacity) -Clip $m -Atop
                Art-Fill $a -Color '#ffffff' -Shade 0 -Feather 0.9 -Opacity (0.2 * $Opacity) -Clip $m -Atop
            }
            'Sucker' {
                if (-not $Color) { $Color = '#d8c9b8' }
                Art-Fill $a -Color $Color -Outline 0.9 -OutlineOpacity 0.8 -Shade 0.5 -Round 1.2 -Opacity $Opacity -Clip $m
                Art-Fill $b -Color (Art-Tone $Color 0.3) -Shade 0 -Opacity $Opacity -Clip $m
            }
        }
    }
}
# Branching network: veins (default), cracks (-Wiggle 1.4), roots. Start points are x,y pairs; each grows along -Angle (+-Spread).
function Art-Veins {
    param([double[]]$From, [double]$Angle = 90, [double]$Spread = 40, [double]$Len = 40, [double]$Width = 1.6, [int]$Depth = 2, [double]$Wiggle = 0.55, [double]$Branch = 0.22,
        [string]$Color = '#5a1d2a', [double]$Opacity = 0.75, [ValidateSet('Normal', 'Multiply', 'Add')][string]$Blend = 'Normal', $Clip, [switch]$NoAtop, [double]$Feather = 0, [int]$Seed = -1)
    $sd = _artSeed $Seed; $rnd = New-Object System.Random $sd; $ps = @()
    for ($i = 0; $i -lt $From.Length / 2; $i++) {
        $ps += [OsArt.Geo]::Veins($From[$i * 2], $From[$i * 2 + 1], $Angle + ($rnd.NextDouble() - 0.5) * 2 * $Spread, $Len * (0.8 + $rnd.NextDouble() * 0.4), $Width, $Depth, $Wiggle, $Branch, $sd + $i * 7)
    }
    $o = @{ Color = $Color; Shade = 0; Opacity = $Opacity; Blend = $Blend; Feather = $Feather; Atop = (-not $NoAtop) }
    if ($Clip) { $o.Clip = $Clip }
    Art-Fill $ps @o
}
# Overlapping scale rows inside a mask (dark crescents + faint highlights).
function Art-Scales {
    param([Parameter(Mandatory = $true)]$In, [double]$Size = 7, [double]$Opacity = 0.4, [double]$Angle = 0, [string]$Color)
    $c = $global:Art.C; $m = _artMask $In; if ($m.Empty) { return }
    if (-not $Color) { $Color = $global:Art.Ink }
    $x0 = $m.X0 / $c.SS; $y0 = $m.Y0 / $c.SS; $x1 = $m.X1 / $c.SS; $y1 = $m.Y1 / $c.SS
    $cx = ($x0 + $x1) / 2; $cy = ($y0 + $y1) / 2; $rad = [Math]::Sqrt(($x1 - $x0) * ($x1 - $x0) + ($y1 - $y0) * ($y1 - $y0)) / 2 + $Size
    $dk = @(); $lt = @(); $row = 0
    for ($y = $cy - $rad; $y -le $cy + $rad; $y += $Size * 0.62) {
        $off = $(if ($row % 2) { $Size / 2 } else { 0 }); $row++
        for ($x = $cx - $rad; $x -le $cx + $rad; $x += $Size) {
            $dk += _artRot (P-Arc ($x + $off) $y ($Size * 0.52) ($Size * 0.52) 15 150) $Angle $cx $cy
            $lt += _artRot (P-Arc ($x + $off) ($y - $Size * 0.2) ($Size * 0.4) ($Size * 0.4) 200 140) $Angle $cx $cy
        }
    }
    _artNoMirror {
        Art-Fill $dk -Stroke ([Math]::Max(0.8, $Size * 0.13)) -Color $Color -Shade 0 -Opacity $Opacity -Clip $m -Atop
        Art-Fill $lt -Stroke ([Math]::Max(0.6, $Size * 0.1)) -Color '#ffffff' -Shade 0 -Opacity ($Opacity * 0.3) -Clip $m -Atop
    }
}

# ------------------------------------------------------------------------------------------------ jelly, light, slime
# Translucent dome with things inside. -Inner { ... } is painted clipped to the dome, between its back wall and front membrane.
# NEEDS <shaderType>Transparent</shaderType> in the def (the default Cutout shader discards alpha < 0.5).
function Art-Jelly {
    #   -Opacity = alpha of the whole dome (keep >= 0.55 so it survives the Cutout shader too); -Deep = colour of the dark back wall;
    #   -Film = how milky the front membrane is toward the rim (the middle stays clear so the contents read).
    param([Parameter(Position = 0)]$Paths, [string]$Color = '#7fb9c6', [string]$Deep, [double]$Opacity = 0.7, [scriptblock]$Inner, [double]$Outline = -1, [double]$OutlineOpacity = 0.95,
        [double]$Round = 14, [double]$Film = 0.6, [double]$Spec = 0.7, [string]$Rim = '#d9fbff', [string]$As)
    $nm = if ($As) { $As } else { '_jelly' }
    if (-not $Deep) { $Deep = Art-Mix (Art-Tone $Color 0.38) '#0a1820' 0.45 }
    # 1 back wall: dark, so pale things inside stand out
    Art-Fill $Paths -Color $Deep -Opacity $Opacity -Outline $Outline -OutlineOpacity $OutlineOpacity -Shade 0.35 -Round $Round -Light (Art-Mix $Deep $Color 0.55) -As $nm
    # 2 contents
    if ($Inner) { Art-Clip $nm $Inner }
    # 3 front membrane: clear in the middle, milky toward the rim; never changes the alpha
    Art-Fill -Mask $nm -Color $Color -Opacity $Film -Fresnel 0.94 -Shade 0.45 -Round ($Round * 0.6) -Dome 0.3 -Atop
    Art-Fill -Mask $nm -Mode Edge -Color $Rim -InnerDark 0.85 -Round ([Math]::Max(1.5, $Round * 0.16)) -Opacity 0.75 -Atop
    Art-Fill -Mask $nm -Mode Rim -Rim 0.9 -RimColor $Rim -Round ($Round * 0.35) -Opacity 0.5 -Atop
    if ($Spec -gt 0) { Art-Fill -Mask $nm -Mode Spec -Spec $Spec -SpecPower 40 -Round $Round -Dome 0.7 -Atop }
}
# Soft light. Default additive (bioluminescence spilling past the silhouette); -Atop keeps it on the body.
function Art-Glow {
    param([double]$X, [double]$Y, [double]$R = 14, [double]$Ry = -1, [string]$Color = '#7ff3d9', [double]$Intensity = 0.7, [double]$Core = 0.35, [switch]$Atop, $Clip, [switch]$Behind)
    if ($Ry -lt 0) { $Ry = $R }
    $o = @{ Shade = 0; Atop = [bool]$Atop }; if ($Clip) { $o.Clip = $Clip }
    $bl = $(if ($Behind) { 'Behind' } else { 'Add' })
    Art-Fill (P-Ellipse $X $Y ($R * 0.62) ($Ry * 0.62)) -Color $Color -Feather ($R * 0.3) -Opacity $Intensity -Blend $bl @o
    if ($Core -gt 0) { Art-Fill (P-Ellipse $X $Y ($R * $Core) ($Ry * $Core)) -Color (Art-Tone $Color 1.75) -Feather ($R * $Core * 0.45) -Opacity ([Math]::Min(1, $Intensity * 1.3)) -Blend Add @o }
}
# Angler lure: thin stalk along points ending in a glowing bulb.
function Art-Lure {
    param([double[]]$Points, [double]$Bulb = 6, [string]$Color = '#bff7c8', [string]$Stalk = '#3a4346', [double]$StalkWidth = 2.6, [double]$Glow = 0.75, [double]$Outline = -1)
    $ol = [Math]::Min((_artLine $Outline), 2.2)
    Art-Fill (P-Tube $Points @($StalkWidth, ($StalkWidth * 0.6))) -Color $Stalk -Outline $ol -Shade 0.4 -Round 1
    $n = $Points.Length; $bx = $Points[$n - 2]; $by = $Points[$n - 1]
    Art-Glow -X $bx -Y $by -R ($Bulb * 3.2) -Color $Color -Intensity ($Glow * 0.6) -Core 0 -Behind
    Art-Fill (P-Ellipse $bx $by $Bulb ($Bulb * 1.12)) -Color $Color -Outline $ol -OutlineColor (Art-Mix $Color '#10201c' 0.75) -Shade 0.5 -Round ($Bulb * 0.5) -Light '#ffffff' -Shadow (Art-Tone $Color 0.6)
    Art-Glow -X $bx -Y $by -R ($Bulb * 2.6) -Color $Color -Intensity $Glow -Core 0.3
}
# Slime strand sagging between two points (with an optional drop in the middle).
function Art-Slime {
    param([double]$X1, [double]$Y1, [double]$X2, [double]$Y2, [double]$Sag = 8, [double]$Width = 2.4, [string]$Color = '#cfe3c4', [double]$Opacity = 0.8, [switch]$Bead)
    $mx = ($X1 + $X2) / 2; $my = ($Y1 + $Y2) / 2 + $Sag
    $ps = @(P-Tube @($X1, $Y1, $mx, $my, $X2, $Y2) @($Width, ($Width * 0.35), $Width))
    if ($Bead) { $ps += P-Drop $mx ($my - $Width * 0.3) ($Width * 2.6) ($Width * 1.5) }
    Art-Fill $ps -Color $Color -Opacity $Opacity -Shade 0.5 -Round ([Math]::Max(0.8, $Width * 0.5)) -Dome 0 -Spec 0.8 -SpecPower 14 -Outline 0.6 -OutlineOpacity 0.45
}
# Drips hanging from points (x,y pairs).
function Art-Drip {
    param([double[]]$At, [double[]]$Len = @(6, 14), [double]$Width = 3.2, [string]$Color = '#cfe3c4', [double]$Opacity = 0.85, [double]$Outline = 0.7, [double]$Angle = 90, [int]$Seed = -1)
    $rnd = New-Object System.Random (_artSeed $Seed); $ps = @()
    for ($i = 0; $i -lt $At.Length / 2; $i++) { $l = $Len[0] + ($Len[1] - $Len[0]) * $rnd.NextDouble(); $ps += P-Drop $At[$i * 2] $At[$i * 2 + 1] $l ($Width * (0.7 + $rnd.NextDouble() * 0.6)) ($Angle + ($rnd.NextDouble() - 0.5) * 12) }
    Art-Fill $ps -Color $Color -Opacity $Opacity -Shade 0.55 -Round ([Math]::Max(0.8, $Width * 0.45)) -Dome 0 -Spec 0.8 -SpecPower 14 -Outline $Outline -OutlineOpacity 0.6
}
# Wet sheen computed from the form of a remembered shape (highlights on the ridges that face the light).
function Art-Gloss {
    param([Parameter(Mandatory = $true)]$In, [double]$Amount = 0.6, [double]$Power = 22, [double]$Round = 5, [double]$Dome = 0.5, $Clip)
    $o = @{}; if ($Clip) { $o.Clip = $Clip }
    Art-Fill -Mask $In -Mode Spec -Spec $Amount -SpecPower $Power -Round $Round -Dome $Dome -Atop @o
}
# One hand-placed wet streak.
function Art-Highlight {
    param([double]$X, [double]$Y, [double]$Rx = 6, [double]$Ry = 2, [double]$Angle = -30, [double]$Opacity = 0.6, [string]$Color = '#ffffff', $Clip)
    $o = @{}; if ($Clip) { $o.Clip = $Clip }
    Art-Fill (P-Ellipse $X $Y $Rx $Ry $Angle) -Color $Color -Shade 0 -Feather ([Math]::Max(0.5, $Ry * 0.5)) -Opacity $Opacity -Atop @o
}

# ------------------------------------------------------------------------------------------------ flotsam on the body: kelp, cloth, net, bone
# Ribbon along points. Kelp = wavy blade with a midrib; Cloth = torn rag; Chain / Rope = plain cord.
function Art-Strip {
    param([double[]]$Points, [double[]]$Width = @(4, 8, 6, 2), [ValidateSet('Kelp', 'Cloth', 'Rope')][string]$Kind = 'Kelp', [string]$Color, [double]$Outline = -1, [double]$Ragged = -1, [string]$As, [int]$Seed = -1)
    $sd = _artSeed $Seed; $ol = _artLine $Outline
    if (-not $Color) { $Color = @{ Kelp = '#3f4a2b'; Cloth = '#6b6654'; Rope = '#7a6a4c' }[$Kind] }
    $rail = Art-Rail $Points; $w = [OsArt.Geo]::Widths([float[]]$Width, $rail.N)
    if ($Kind -eq 'Kelp') { for ($i = 0; $i -lt $rail.N; $i++) { $w[$i] = $w[$i] * (1 + 0.22 * [Math]::Sin($i * 0.55 + $sd)) } }
    if ($Ragged -lt 0) { $Ragged = @{ Kelp = 0.5; Cloth = 1.3; Rope = 0 }[$Kind] }
    $nm = if ($As) { $As } else { '_strip' }
    Art-Fill ([OsArt.Geo]::Tube($rail, $w, $true, $true)) -Color $Color -Outline ([Math]::Min($ol, 2.4)) -Shade 0.45 -Round 2 -Dome 0 -Ragged $Ragged -RaggedScale 4 -Seed $sd -Mottle 0.15 -MottleScale 5 -As $nm
    if ($Kind -eq 'Kelp') { Art-Fill (P-Tube $Points @(1.4, 1.0, 0.4)) -Color (Art-Tone $Color 0.5) -Shade 0 -Opacity 0.7 -Clip $nm }
    elseif ($Kind -eq 'Cloth') {
        $f = @(); for ($k = 1; $k -le 3; $k++) { $t = $k / 4.0; $a = $rail.Off($t, ($w[[int]($t * ($rail.N - 1))] * 0.5), 0); $b = $rail.Off($t + 0.08, - ($w[[int]($t * ($rail.N - 1))] * 0.5), 0); $f += P-Line @($a[0], $a[1], $b[0], $b[1]) }
        Art-Fill $f -Stroke 1.2 -Color (Art-Tone $Color 0.45) -Shade 0 -Opacity 0.6 -Clip $nm
    }
    else {
        $f = @(); $cnt = [int]($rail.Length / 3.5); for ($k = 1; $k -lt $cnt; $k++) { $t = $k / $cnt; $hw = $w[[int]($t * ($rail.N - 1))] * 0.5; $a = $rail.Off($t, $hw, -1); $b = $rail.Off($t, - $hw, 1); $f += P-Line @($a[0], $a[1], $b[0], $b[1]) }
        Art-Fill $f -Stroke 0.9 -Color (Art-Tone $Color 0.4) -Shade 0 -Opacity 0.7 -Clip $nm
    }
}
# Fishing net draped over a remembered shape.
function Art-Net {
    param([Parameter(Mandatory = $true)]$In, [double]$Cell = 9, [double]$Angle = 30, [string]$Color = '#8a7d5e', [double]$Width = 1.1, [double]$Opacity = 0.85, [double]$Warp = 2.5, [int]$Seed = -1)
    $c = $global:Art.C; $m = _artMask $In; if ($m.Empty) { return }; $sd = _artSeed $Seed
    $x0 = $m.X0 / $c.SS; $y0 = $m.Y0 / $c.SS; $x1 = $m.X1 / $c.SS; $y1 = $m.Y1 / $c.SS
    $cx = ($x0 + $x1) / 2; $cy = ($y0 + $y1) / 2; $rad = [Math]::Sqrt(($x1 - $x0) * ($x1 - $x0) + ($y1 - $y0) * ($y1 - $y0)) / 2 + $Cell; $ln = @()
    foreach ($dir in @(0, 1)) {
        for ($o = - $rad; $o -le $rad; $o += $Cell) {
            $pts = @()
            for ($s = - $rad; $s -le $rad; $s += $Cell) {
                $wv = [Math]::Sin(($s + $o) * 0.11 + $sd) * $Warp
                if ($dir -eq 0) { $pts += ($cx + $s); $pts += ($cy + $o + $wv) } else { $pts += ($cx + $o + $wv); $pts += ($cy + $s) }
            }
            $ln += _artRot (P-Line $pts) $Angle $cx $cy
        }
    }
    _artNoMirror {
        Art-Fill $ln -Stroke ($Width + 1.0) -Color $global:Art.Ink -Shade 0 -Opacity ($Opacity * 0.5) -Clip $m -Atop
        Art-Fill $ln -Stroke $Width -Color $Color -Shade 0 -Opacity $Opacity -Clip $m -Atop
    }
}
# A long bone with knobbed ends.
function Art-Bone {
    param([double]$X1, [double]$Y1, [double]$X2, [double]$Y2, [double]$Width = 5, [string]$Color = '#d9d2bc', [double]$Outline = -1, [string]$As)
    $dx = $X2 - $X1; $dy = $Y2 - $Y1; $l = [Math]::Sqrt($dx * $dx + $dy * $dy); $nx = - $dy / $l; $ny = $dx / $l; $k = $Width * 0.5
    $ps = @((P-Tube @($X1, $Y1, $X2, $Y2) @(($Width * 1.25), ($Width * 0.8), ($Width * 0.75), ($Width * 0.8), ($Width * 1.25))),
        (P-Ellipse ($X1 + $nx * $k) ($Y1 + $ny * $k) ($Width * 0.62)), (P-Ellipse ($X1 - $nx * $k) ($Y1 - $ny * $k) ($Width * 0.62)),
        (P-Ellipse ($X2 + $nx * $k) ($Y2 + $ny * $k) ($Width * 0.62)), (P-Ellipse ($X2 - $nx * $k) ($Y2 - $ny * $k) ($Width * 0.62)))
    $o = @{ Color = $Color; Outline = [Math]::Min((_artLine $Outline), 2.4); Shade = 0.5; Round = [Math]::Max(1, $Width * 0.35); Dome = 0; Shadow = (Art-Mix $Color '#4a3c30' 0.6) }
    if ($As) { $o.As = $As }
    Art-Fill $ps @o
}
# Curved ribs sprouting from both sides of a spine line.
function Art-Ribs {
    param([double[]]$Spine, [int]$Count = 6, [double]$Len = 26, [double]$Curve = 0.45, [double]$Width = 3.4, [double[]]$Range = @(0.15, 0.85), [string]$Color = '#d9d2bc', [double]$Outline = -1, [switch]$OneSide, [string]$As)
    $rail = Art-Rail $Spine; $ps = @()
    for ($k = 0; $k -lt $Count; $k++) {
        $t = $Range[0] + ($Range[1] - $Range[0]) * $k / [Math]::Max(1, $Count - 1); $f = $rail.At($t)
        $l = $Len * (0.6 + 0.4 * [Math]::Sin([Math]::PI * ($k + 0.5) / $Count))
        foreach ($sd in $(if ($OneSide) { @(1) } else { @(1, -1) })) {
            $x0 = $f[0]; $y0 = $f[1]
            $x1 = $x0 + $sd * $f[4] * $l * 0.55 + $f[2] * $l * $Curve * 0.2; $y1 = $y0 + $sd * $f[5] * $l * 0.55 + $f[3] * $l * $Curve * 0.2
            $x2 = $x0 + $sd * $f[4] * $l + $f[2] * $l * $Curve; $y2 = $y0 + $sd * $f[5] * $l + $f[3] * $l * $Curve
            $ps += P-Tube @($x0, $y0, $x1, $y1, $x2, $y2) @($Width, ($Width * 0.8), ($Width * 0.3))
        }
    }
    $ps += P-Tube $Spine @(($Width * 1.3), ($Width * 1.1), ($Width * 0.6))
    $o = @{ Color = $Color; Outline = [Math]::Min((_artLine $Outline), 2.2); Shade = 0.5; Round = [Math]::Max(1, $Width * 0.35); Dome = 0; Shadow = (Art-Mix $Color '#4a3c30' 0.6) }
    if ($As) { $o.As = $As }
    Art-Fill $ps @o
}

# ------------------------------------------------------------------------------------------------ hard surfaces (containment buildings, props)
# Flat metal / stone slab with the vanilla "thick contour + thin bevel" look. -Path for any shape, otherwise a rounded rectangle centred on X,Y.
function Art-Plate {
    param([double]$X, [double]$Y, [double]$W = 60, [double]$H = 60, [double]$Rad = 3, [double]$Rot = 0, $Path, [string]$Color = '#8b8f92', [double]$Outline = -1,
        [double]$Bevel = 2.5, [double]$Shade = 0.35, [int]$Scratches = 0, [double]$Mottle = 0.05, [string]$As, $Clip, [int]$Seed = -1)
    $sd = _artSeed $Seed; $nm = if ($As) { $As } else { '_plate' }
    if (-not $Path) { $Path = P-RoundRect $X $Y $W $H $Rad $Rot }
    $o = @{ Color = $Color; Outline = $Outline; Shade = $Shade; Round = $Bevel; Dome = 0; Mottle = $Mottle; MottleScale = 30; Seed = $sd; As = $nm }
    if ($Clip) { $o.Clip = $Clip }
    Art-Fill $Path @o
    if ($Scratches -gt 0) {
        $m = $global:Art.M[$nm]; $c = $global:Art.C; $rnd = New-Object System.Random $sd; $ln = @()
        for ($i = 0; $i -lt $Scratches; $i++) {
            $sx = ($m.X0 + $rnd.NextDouble() * ($m.X1 - $m.X0)) / $c.SS; $sy = ($m.Y0 + $rnd.NextDouble() * ($m.Y1 - $m.Y0)) / $c.SS
            $a = $rnd.NextDouble() * 6.283; $l = 6 + $rnd.NextDouble() * 22
            $ln += P-Line @($sx, $sy, ($sx + [Math]::Cos($a) * $l), ($sy + [Math]::Sin($a) * $l))
        }
        _artNoMirror { Art-Fill $ln -Stroke 0.7 -Color '#ffffff' -Shade 0 -Opacity 0.14 -Clip $m }
    }
}
# Rivets / bolt heads at x,y pairs. -Bolt adds a screw slot.
function Art-Rivets {
    param([double[]]$At, [double]$R = 2.2, [string]$Color = '#9a9da0', [double]$Outline = 0.9, $Clip, [switch]$Bolt)
    $ps = @(); $sl = @()
    for ($i = 0; $i -lt $At.Length / 2; $i++) {
        $ps += P-Ellipse $At[$i * 2] $At[$i * 2 + 1] $R
        $sl += P-Line @(($At[$i * 2] - $R * 0.6), ($At[$i * 2 + 1] - $R * 0.35), ($At[$i * 2] + $R * 0.6), ($At[$i * 2 + 1] + $R * 0.35))
    }
    $o = @{ Color = $Color; Outline = $Outline; Shade = 0.7; Round = [Math]::Max(0.8, $R * 0.6); Dome = 0; Cast = 0.3; CastDist = 0.8; CastBlur = 0.8 }; if ($Clip) { $o.Clip = $Clip }
    Art-Fill $ps @o
    if ($Bolt) { Art-Fill $sl -Stroke ([Math]::Max(0.6, $R * 0.32)) -Color $global:Art.Ink -Shade 0 -Opacity 0.75 }
}
# Wooden boards filling a rectangle centred on X,Y (pier decking, crate lids, cage floors).
function Art-Planks {
    param([double]$X, [double]$Y, [double]$W, [double]$H, [int]$Count = 5, [switch]$Vertical, [string]$Color = '#7a6046', [double]$Outline = -1, [double]$Gap = 1.4, [string]$As, [int]$Seed = -1)
    $sd = _artSeed $Seed; $rnd = New-Object System.Random $sd; $ps = @(); $gr = @(); $nails = @(); $nm = if ($As) { $As } else { '_planks' }
    for ($i = 0; $i -lt $Count; $i++) {
        if ($Vertical) { $bw = $W / $Count; $cx = $X - $W / 2 + $bw * ($i + 0.5); $cy = $Y + ($rnd.NextDouble() - 0.5) * 2.4; $pw = $bw - $Gap; $ph = $H }
        else { $bh = $H / $Count; $cy = $Y - $H / 2 + $bh * ($i + 0.5); $cx = $X + ($rnd.NextDouble() - 0.5) * 2.4; $pw = $W; $ph = $bh - $Gap }
        $ps += P-RoundRect $cx $cy $pw $ph 1.2 (($rnd.NextDouble() - 0.5) * 0.8)
        for ($k = 0; $k -lt 2; $k++) {
            if ($Vertical) { $gx = $cx + ($rnd.NextDouble() - 0.5) * $pw * 0.6; $g0 = $cy - $ph * (0.1 + $rnd.NextDouble() * 0.35); $g1 = $cy + $ph * (0.1 + $rnd.NextDouble() * 0.35); $gr += P-Line @($gx, $g0, ($gx + 0.8), (($g0 + $g1) / 2), $gx, $g1) }
            else { $gy = $cy + ($rnd.NextDouble() - 0.5) * $ph * 0.6; $g0 = $cx - $pw * (0.1 + $rnd.NextDouble() * 0.35); $g1 = $cx + $pw * (0.1 + $rnd.NextDouble() * 0.35); $gr += P-Line @($g0, $gy, (($g0 + $g1) / 2), ($gy + 0.8), $g1, $gy) }
        }
        if ($Vertical) { $nails += $cx; $nails += ($cy - $ph / 2 + 3.5); $nails += $cx; $nails += ($cy + $ph / 2 - 3.5) }
        else { $nails += ($cx - $pw / 2 + 3.5); $nails += $cy; $nails += ($cx + $pw / 2 - 3.5); $nails += $cy }
    }
    Art-Fill $ps -Color $Color -Outline ([Math]::Min((_artLine $Outline), 2.6)) -Shade 0.3 -Round 1.5 -Dome 0 -Mottle 0.14 -MottleScale 9 -Seed $sd -As $nm
    Art-Fill $gr -Stroke 0.7 -Color (Art-Tone $Color 0.5) -Shade 0 -Opacity 0.5 -Clip $nm
    Art-Rivets -At $nails -R 1.1 -Color '#2e2c2c' -Outline 0
}
# Chain along points: links alternately flat-on and edge-on.
function Art-Chain {
    param([double[]]$Points, [double]$Link = 8, [double]$Thick = 2.2, [string]$Color = '#7d8286', [double]$Outline = 1.2)
    $rail = Art-Rail $Points; $n = [int][Math]::Max(2, [Math]::Round($rail.Length / ($Link * 0.7)))
    $flat = @(); $edge = @()
    for ($k = 0; $k -lt $n; $k++) {
        $t = ($k + 0.5) / $n; $f = $rail.At($t); $ang = $rail.AngleDeg($t)
        if ($k % 2 -eq 0) { $flat += P-Ellipse $f[0] $f[1] ($Link * 0.5) ($Link * 0.32) $ang }
        else { $edge += P-Tube @(($f[0] - $f[2] * $Link * 0.45), ($f[1] - $f[3] * $Link * 0.45), ($f[0] + $f[2] * $Link * 0.45), ($f[1] + $f[3] * $Link * 0.45)) @(($Thick * 1.15), ($Thick * 1.15)) }
    }
    Art-Fill $edge -Color (Art-Tone $Color 0.8) -Outline $Outline -Shade 0.5 -Round 1 -Dome 0
    Art-Fill $flat -Stroke $Thick -Color $Color -Outline $Outline -Shade 0.5 -Round 1 -Dome 0
}
# Parallel bars over a rectangle centred on X,Y (grates, cage lids). -Cross adds the other direction underneath.
function Art-Grate {
    param([double]$X, [double]$Y, [double]$W, [double]$H, [int]$Count = 6, [switch]$Vertical, [double]$Bar = 4, [string]$Color = '#6f7477', [double]$Outline = 1.6, [switch]$Cross, $Clip)
    $mk = {
        param([bool]$vert, [int]$cnt, [double]$bar)
        $r = @()
        for ($i = 0; $i -lt $cnt; $i++) {
            $u = ($i + 0.5) / $cnt
            if ($vert) { $r += P-RoundRect ($X - $W / 2 + $W * $u) $Y $bar $H ($bar * 0.4) 0 } else { $r += P-RoundRect $X ($Y - $H / 2 + $H * $u) $W $bar ($bar * 0.4) 0 }
        }
        , $r
    }
    $o = @{ Outline = $Outline; Shade = 0.6; Round = [Math]::Max(1, $Bar * 0.4); Dome = 0; Cast = 0.45; CastDist = 2; CastBlur = 1.5 }; if ($Clip) { $o.Clip = $Clip }
    if ($Cross) { $b2 = & $mk (-not $Vertical) ([int][Math]::Max(2, $Count / 2)) ($Bar * 0.8); Art-Fill $b2 -Color (Art-Tone $Color 0.8) @o }
    $b1 = & $mk ([bool]$Vertical) $Count $Bar
    Art-Fill $b1 -Color $Color @o
}
# Still water in a shape (tank, moat, pool): darker toward the walls and the bottom, pale ripple arcs and glints.
function Art-Water {
    param([Parameter(Position = 0)]$Paths, [string]$Color = '#2f6170', [string]$Deep = '#10303a', [double]$Outline = -1, [int]$Ripples = 6, [double]$Opacity = 1, [string]$As, [int]$Seed = -1)
    $sd = _artSeed $Seed; $nm = if ($As) { $As } else { '_water' }; $c = $global:Art.C
    Art-Fill $Paths -Color $Color -Opacity $Opacity -Outline $Outline -Shade 0 -Grad 0.75 -GradAngle 90 -Grad2 $Deep -InnerDark 0.7 -Round 9 -Mottle 0.12 -MottleScale 24 -Seed $sd -As $nm
    $m = $global:Art.M[$nm]; if ($m.Empty -or $Ripples -le 0) { return }
    $pt = [OsArt.Geo]::Scatter($m, $c.SS, $Ripples, 14, 6, $sd); $rnd = New-Object System.Random $sd; $arcs = @(); $gl = @()
    for ($i = 0; $i -lt [int]($pt.Length / 2) -and $i -lt $Ripples; $i++) {
        $r = 6 + $rnd.NextDouble() * 12
        $arcs += P-Arc $pt[$i * 2] $pt[$i * 2 + 1] $r ($r * 0.42) (180 + $rnd.NextDouble() * 60) (70 + $rnd.NextDouble() * 70)
        $gl += P-Ellipse ($pt[$i * 2] + $r * 0.3) ($pt[$i * 2 + 1] - $r * 0.2) ($r * 0.22) ($r * 0.07)
    }
    _artNoMirror {
        Art-Fill $arcs -Stroke 1.1 -Color '#cfeff2' -Shade 0 -Opacity (0.32 * $Opacity) -Clip $m -Atop
        Art-Fill $gl -Color '#ffffff' -Shade 0 -Feather 0.4 -Opacity (0.4 * $Opacity) -Clip $m -Atop
    }
}

# ------------------------------------------------------------------------------------------------ whole-sprite passes (run last)
function Art-Outline { param([double]$Width = -1, [string]$Color, [double]$Opacity = 1) $global:Art.C.OutlineBehind((_artLine $Width), $(if ($Color) { $Color } else { $global:Art.Ink }), $Opacity) }
function Art-RimLight { param([double]$Amount = 0.5, [string]$Color = '#8fc6d6', [double]$Round = 4) Art-Fill -Mask ($global:Art.C.AlphaMask()) -Mode Rim -Rim $Amount -RimColor $Color -Round $Round -Dome 0 -Atop -NoMirror }
function Art-AO { param([double]$Amount = 0.35, [double]$Round = 6) Art-Fill -Mask ($global:Art.C.AlphaMask()) -Mode Edge -Color '#05060a' -InnerDark $Amount -Round $Round -Dome 0 -Atop -NoMirror }
function Art-Grain { param([double]$Amount = 0.05, [double]$Scale = 1, [int]$Seed = 5) $global:Art.C.Grain($Amount, $Scale, $Seed) }
function Art-Grade { param([double]$Hue = 0, [double]$Sat = 1, [double]$Bright = 1, [double]$Contrast = 1, [string]$Tint, [double]$TintAmount = 0) $global:Art.C.Grade($Hue, $Sat, $Bright, $Contrast, $(if ($Tint) { $Tint } else { $null }), $TintAmount) }

# ------------------------------------------------------------------------------------------------ output
function Art-Save {
    param([Parameter(Mandatory = $true, Position = 0)][string]$Path, [switch]$NoBleed, [switch]$Quiet)
    $dir = Split-Path -Parent $Path; if ($dir -and -not (Test-Path $dir)) { New-Item -ItemType Directory -Force $dir | Out-Null }
    $global:Art.C.Save($Path, (-not $NoBleed))
    if (-not $Quiet) { Write-Host ("  saved " + (Split-Path -Leaf $Path) + "   " + $global:Art.C.Stats()) }
}
function Art-MakeCodex {      # 128x128 UI/CodexEntries/<Name>.png + <Name>_Silhouette.png from a finished sprite file
    param([string]$Source, [string]$OutDir, [string]$Name, [int]$Size = 128, [double]$Margin = 12)
    if (-not (Test-Path $OutDir)) { New-Item -ItemType Directory -Force $OutDir | Out-Null }
    $f = [OsArt.Canvas]::Load($Source).Fit($Size, $Margin)
    $f.OutlineBehind(1.2, $global:Art.Ink, 1)
    $f.Save((Join-Path $OutDir "$Name.png"), $true)
    $f.Silhouette('#3b3b3c', '#0a0a0b', 3.2).Save((Join-Path $OutDir ($Name + '_Silhouette.png')), $true)
    Write-Host "  codex icon + silhouette: $Name"
}
function Art-MakeSilhouette { param([string]$Source, [string]$Out, [string]$Fill = '#3b3b3c', [double]$Line = 3.2) [OsArt.Canvas]::Load($Source).Silhouette($Fill, '#0c0c0d', $Line).Save($Out, $true) }
function Art-MakeDessicated { param([string]$Source, [string]$Out, [double]$Lift = 0.12, [double]$Contrast = 0.75) [OsArt.Canvas]::Load($Source).Dessicate($Lift, $Contrast).Save($Out, $true) }
function Art-MakeIcon { param([string]$Source, [string]$Out, [int]$Size = 128, [double]$Margin = 6) [OsArt.Canvas]::Load($Source).Fit($Size, $Margin).Save($Out, $true) }
# Odyssey swimmingGraphicData sprite from a finished sprite: the part above a wavy waterline + a pale ripple disc.
#   -Waterline 0..1 = how far down the visible sprite the water cuts it (0.6 = top 60 % stays). Ripple alpha >= 0.55 survives Cutout.
function Art-MakeSwimming { param([string]$Source, [string]$Out, [double]$Waterline = 0.6, [double]$Wave = 2, [string]$Ripple = '#d4e6ea', [double]$RippleAlpha = 0.6, [double]$Line = 3)
    [OsArt.Canvas]::Load($Source).Swimming($Waterline, $Wave, $global:Art.Ink, $Line, $Ripple, $RippleAlpha).Save($Out, $true) }
function Art-FlipFile { param([string]$Source, [string]$Out) $c = [OsArt.Canvas]::Load($Source); $c.FlipX(); $c.Save($Out, $true) }

# Paint and save a whole Graphic_Multi set. -Painter { param($facing) ... } is called for 'south', 'north', 'east' on a fresh canvas each time.
#   <Dir>\<Name>_south.png / _north.png / _east.png   (+ _west.png with -West; otherwise the game mirrors east)
#   -Dessicated      -> <Dir>\Dessicated_<Name>_<facing>.png
#   -CodexDir <dir>  -> <dir>\<Name>.png and <Name>_Silhouette.png (from the south sprite); -CodexName OS_X overrides the file name
#   -MenuIcon        -> <Dir>\<Name>_MenuIcon.png
#   -Swimming        -> <Dir>\Swimming_<Name>_<facing>.png  (cut at -Waterline; for <swimmingGraphicData>)
function Art-SaveSet {
    param([string]$Dir, [string]$Name, [scriptblock]$Painter, [int]$Size = 256, [int]$SS = 3, [string[]]$Facings = @('south', 'north', 'east'),
        [switch]$West, [switch]$Dessicated, [string]$CodexDir, [switch]$MenuIcon, [int]$Seed = 1, [double]$DrawSize = 3, [double]$Line = -1,
        [switch]$Swimming, [double]$Waterline = 0.6, [string]$CodexName)
    if (-not (Test-Path $Dir)) { New-Item -ItemType Directory -Force $Dir | Out-Null }
    foreach ($f in $Facings) {
        Art-New -Size $Size -SS $SS -Seed $Seed -DrawSize $DrawSize -Line $Line
        & $Painter $f
        $p = Join-Path $Dir ($Name + '_' + $f + '.png')
        Art-Save $p
        if ($Dessicated) { Art-MakeDessicated -Source $p -Out (Join-Path $Dir ('Dessicated_' + $Name + '_' + $f + '.png')) }
        if ($Swimming) { Art-MakeSwimming -Source $p -Out (Join-Path $Dir ('Swimming_' + $Name + '_' + $f + '.png')) -Waterline $Waterline -Line ($global:Art.Line * 0.8) }
        if ($f -eq 'east' -and $West) { Art-FlipFile -Source $p -Out (Join-Path $Dir ($Name + '_west.png')) }
    }
    $south = Join-Path $Dir ($Name + '_south.png')
    if ($CodexDir -and (Test-Path $south)) { Art-MakeCodex -Source $south -OutDir $CodexDir -Name $(if ($CodexName) { $CodexName } else { $Name }) }
    if ($MenuIcon -and (Test-Path $south)) { Art-MakeIcon -Source $south -Out (Join-Path $Dir ($Name + '_MenuIcon.png')) }
}
# The round teal backdrop of the existing Open Seas ability icons (Source\AudioGen\OceanIcons.ps1). Call first, paint the glyph over it.
function Art-IconBack {
    param([string]$Inner = '#1e6e82', [string]$Outer = '#061a26', [string]$Ring = '#96e1eb')
    $c = $global:Art.C; $cx = $c.W / 2.0; $cy = $c.H / 2.0; $r = [Math]::Min($c.W, $c.H) / 2.0 - 4; $k = [Math]::Min($c.W, $c.H) / 128.0
    Art-Fill (P-Ellipse $cx $cy $r) -Color $Outer -Shade 0 -As '_icon'
    Art-Fill (P-Ellipse $cx $cy ($r * 0.7)) -Color $Inner -Shade 0 -Feather ($r * 0.28) -Clip '_icon'
    Art-Fill (P-Ring $cx $cy $r ($r - 3 * $k)) -Color $Ring -Shade 0
}
# Contact sheet for LOOKING at results: sprites on a flat background, each scaled so its canvas is -Cell px wide.
#   -Cell 256 = full size; -Cell 96 ~ how a 2-3 tile creature looks at normal zoom. -Cutout previews the default Cutout shader.
function Art-Sheet {
    param([string[]]$Files, [string]$Out, [string]$Bg = '#33505c', [int]$Cell = 256, [int]$Cols = 3, [switch]$Cutout, [int]$Pad = 4)
    $rows = [int][Math]::Ceiling($Files.Length / [double]$Cols)
    $sheet = New-Object OsArt.Canvas (($Cell + $Pad) * $Cols + $Pad), (($Cell + $Pad) * $rows + $Pad), 1
    $sheet.FillAll($Bg)
    for ($i = 0; $i -lt $Files.Length; $i++) {
        $s = [OsArt.Canvas]::Load($Files[$i])
        $k = $Cell / [double][Math]::Max($s.W, $s.H); $dw = [int]($s.W * $k); $dh = [int]($s.H * $k)
        $sheet.Blit($s, 0, 0, $s.W, $s.H, ($Pad + ($i % $Cols) * ($Cell + $Pad) + [int](($Cell - $dw) / 2)), ($Pad + [Math]::Floor($i / $Cols) * ($Cell + $Pad) + [int](($Cell - $dh) / 2)), $dw, $dh, 1, [bool]$Cutout)
    }
    $sheet.Save($Out, $false)
    Write-Host "  sheet: $Out"
}
