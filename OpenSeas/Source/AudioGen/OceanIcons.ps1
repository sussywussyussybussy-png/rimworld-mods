# Draws the Heart of the Sea item texture and the Favor of the Ocean ability icons (run once; not part of the mod).
#   powershell -ExecutionPolicy Bypass -File OceanIcons.ps1 <Textures\OpenSeas dir>
param([string]$Root = ".")
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
New-Item -ItemType Directory -Force (Join-Path $Root 'Items') | Out-Null
New-Item -ItemType Directory -Force (Join-Path $Root 'Abilities') | Out-Null
$rnd = New-Object System.Random 5

function New-Canvas([int]$s) {
    $b = New-Object System.Drawing.Bitmap $s, $s, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
    $g = [System.Drawing.Graphics]::FromImage($b)
    $g.SmoothingMode = 'AntiAlias'; $g.InterpolationMode = 'HighQualityBicubic'
    $g.Clear([System.Drawing.Color]::Transparent)
    return @($b, $g)
}
function C([int]$a, [int]$r, [int]$g, [int]$b) { [System.Drawing.Color]::FromArgb($a, $r, $g, $b) }
function P([float]$x, [float]$y) { New-Object System.Drawing.PointF $x, $y }

function Heart-Path([float]$cx, [float]$cy, [float]$s) {
    $p = New-Object System.Drawing.Drawing2D.GraphicsPath
    $p.AddBezier($cx, $cy + $s * 0.95, $cx - $s * 1.25, $cy + $s * 0.1, $cx - $s * 0.95, $cy - $s * 0.95, $cx, $cy - $s * 0.42)
    $p.AddBezier($cx, $cy - $s * 0.42, $cx + $s * 0.95, $cy - $s * 0.95, $cx + $s * 1.25, $cy + $s * 0.1, $cx, $cy + $s * 0.95)
    $p.CloseFigure()
    return $p
}

function Icon-Back($g) {
    $gp = New-Object System.Drawing.Drawing2D.GraphicsPath
    $gp.AddEllipse(4, 4, 120, 120)
    $pb = New-Object System.Drawing.Drawing2D.PathGradientBrush $gp
    $pb.CenterColor = (C 255 30 110 130)
    $pb.SurroundColors = @((C 255 6 26 38))
    $g.FillPath($pb, $gp)
    $pen = New-Object System.Drawing.Pen (C 255 150 225 235), 3
    $g.DrawPath($pen, $gp)
}

# --- Heart of the Sea: sea-glass and pearl, a glowing pale core, dark veins, a crust of tiny pearls.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
for ($i = 12; $i -ge 1; $i--) { $gp = Heart-Path 64 66 (40 + $i * 1.6); $g.FillPath((New-Object System.Drawing.SolidBrush (C 10 80 220 235)), $gp) }
$gp = Heart-Path 64 66 40
$pb = New-Object System.Drawing.Drawing2D.PathGradientBrush $gp
$pb.CenterPoint = (P 58 56); $pb.CenterColor = (C 255 150 255 240); $pb.SurroundColors = @((C 255 0 78 104)); $pb.FocusScales = (P 0.15 0.15)
$g.FillPath($pb, $gp)
$g.SetClip($gp)
for ($i = 0; $i -lt 9; $i++) {
    $pts = [System.Drawing.PointF[]]@((P 64 66), (P (20 + $rnd.Next(88)) (20 + $rnd.Next(30))), (P (20 + $rnd.Next(88)) (60 + $rnd.Next(50))))
    $g.FillPolygon((New-Object System.Drawing.SolidBrush (C (18 + $rnd.Next(22)) 200 255 250)), $pts)
}
$pen = New-Object System.Drawing.Pen (C 150 4 30 44), 2.2
$pen.StartCap = 'Round'; $pen.EndCap = 'Round'
for ($i = 0; $i -lt 6; $i++) {
    $x = 64.0; $y = 70.0; $a = $rnd.NextDouble() * [Math]::PI * 2
    $pts = New-Object 'System.Drawing.PointF[]' 6
    for ($k = 0; $k -lt 6; $k++) { $pts[$k] = (P $x $y); $a += ($rnd.NextDouble() - 0.5) * 0.9; $x += [Math]::Cos($a) * 8; $y += [Math]::Sin($a) * 8 }
    $g.DrawCurve($pen, $pts)
}
for ($i = 0; $i -lt 26; $i++) {
    $x = 30 + $rnd.Next(68); $y = 84 + $rnd.Next(22); $r = 2 + $rnd.Next(3)
    $g.FillEllipse((New-Object System.Drawing.SolidBrush (C 230 230 236 230)), $x - $r, $y - $r, $r * 2, $r * 2)
    $g.FillEllipse((New-Object System.Drawing.SolidBrush (C 200 255 255 255)), $x - $r * 0.6, $y - $r * 0.7, $r * 0.7, $r * 0.7)
}
$g.ResetClip()
$g.DrawPath((New-Object System.Drawing.Pen (C 220 3 34 44), 2.5), $gp)
$g.FillEllipse((New-Object System.Drawing.SolidBrush (C 200 255 255 255)), 42, 40, 12, 7)
$b.Save((Join-Path $Root 'Items\HeartOfTheSea.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()

# --- Call the Swell: waves converging on a point under a towering crest.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
$pen = New-Object System.Drawing.Pen (C 230 220 245 250), 5
$pen.StartCap = 'Round'; $pen.EndCap = 'ArrowAnchor'
for ($k = 0; $k -lt 8; $k++) {
    $a = $k * [Math]::PI / 4
    $g.DrawLine($pen, [float](64 + [Math]::Cos($a) * 48), [float](70 + [Math]::Sin($a) * 44), [float](64 + [Math]::Cos($a) * 22), [float](70 + [Math]::Sin($a) * 20))
}
$gp = New-Object System.Drawing.Drawing2D.GraphicsPath
$gp.AddBezier(30, 62, 34, 22, 78, 12, 96, 36); $gp.AddBezier(96, 36, 80, 30, 66, 42, 74, 58); $gp.AddBezier(74, 58, 60, 52, 48, 56, 30, 62); $gp.CloseFigure()
$lb = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Rectangle 28, 14, 70, 50), (C 255 240 250 252), (C 255 60 160 180), 90
$g.FillPath($lb, $gp); $g.DrawPath((New-Object System.Drawing.Pen (C 255 10 40 50), 2.5), $gp)
$b.Save((Join-Path $Root 'Abilities\CallTheSwell.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()

# --- Deep Whirlpool: a three-armed spiral around a black eye.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
for ($arm = 0; $arm -lt 3; $arm++) {
    $pts = New-Object 'System.Drawing.PointF[]' 40
    for ($i = 0; $i -lt 40; $i++) { $t = $i / 39.0; $r = 52 * (1 - $t) + 4; $a = $arm * 2.094 + $t * 7.5; $pts[$i] = (P (64 + [Math]::Cos($a) * $r) (64 + [Math]::Sin($a) * $r)) }
    $pen = New-Object System.Drawing.Pen (C 235 215 240 246), (6 - $arm); $pen.StartCap = 'Round'; $pen.EndCap = 'Round'
    $g.DrawCurve($pen, $pts)
}
$g.FillEllipse((New-Object System.Drawing.SolidBrush (C 255 2 8 12)), 54, 54, 20, 20)
$b.Save((Join-Path $Root 'Abilities\DeepWhirlpool.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()

# --- Command the Tides: a trident over rising waves.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
$pen = New-Object System.Drawing.Pen (C 230 200 235 245), 4
for ($k = 0; $k -lt 3; $k++) {
    $pts = New-Object 'System.Drawing.PointF[]' 9
    for ($i = 0; $i -lt 9; $i++) { $pts[$i] = (P (18 + $i * 11.5) (88 + $k * 11 + [Math]::Sin($i * 1.4 + $k) * 5)) }
    $g.DrawCurve($pen, $pts)
}
$gold = C 255 235 205 120
$pen = New-Object System.Drawing.Pen $gold, 6; $pen.StartCap = 'Round'; $pen.EndCap = 'Round'
$g.DrawLine($pen, 64, 104, 64, 30); $g.DrawLine($pen, 42, 52, 86, 52); $g.DrawLine($pen, 42, 52, 42, 30); $g.DrawLine($pen, 86, 52, 86, 30)
$br = New-Object System.Drawing.SolidBrush $gold
$g.FillPolygon($br, [System.Drawing.PointF[]]@((P 64 18), (P 57 32), (P 71 32)))
$g.FillPolygon($br, [System.Drawing.PointF[]]@((P 42 20), (P 36 32), (P 48 32)))
$g.FillPolygon($br, [System.Drawing.PointF[]]@((P 86 20), (P 80 32), (P 92 32)))
$b.Save((Join-Path $Root 'Abilities\CommandTides.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()
"done"

# --- Tidal Step: a droplet surging along an arrow.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
$pen = New-Object System.Drawing.Pen (C 220 200 240 248), 5; $pen.EndCap = 'ArrowAnchor'; $pen.StartCap = 'Round'
$g.DrawBezier($pen, 22, 92, 44, 60, 76, 98, 104, 40)
$gp = New-Object System.Drawing.Drawing2D.GraphicsPath
$gp.AddBezier(40, 34, 28, 52, 30, 66, 40, 68); $gp.AddBezier(40, 68, 50, 66, 52, 52, 40, 34); $gp.CloseFigure()
$g.FillPath((New-Object System.Drawing.SolidBrush (C 255 150 225 240)), $gp); $g.DrawPath((New-Object System.Drawing.Pen (C 255 10 40 50), 2), $gp)
$b.Save((Join-Path $Root 'Abilities\TidalStep.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()

# --- Call of the Deep: a great fin rising from the water.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
$gp = New-Object System.Drawing.Drawing2D.GraphicsPath
$gp.AddBezier(36, 86, 52, 70, 64, 40, 66, 22); $gp.AddBezier(66, 22, 76, 46, 88, 70, 96, 86); $gp.CloseFigure()
$lb = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Rectangle 36, 20, 62, 68), (C 255 120 140 155), (C 255 30 45 58), 90
$g.FillPath($lb, $gp); $g.DrawPath((New-Object System.Drawing.Pen (C 255 8 20 28), 2.5), $gp)
$pen = New-Object System.Drawing.Pen (C 230 210 240 248), 4
for ($k = 0; $k -lt 2; $k++) { $pts = New-Object 'System.Drawing.PointF[]' 9; for ($i = 0; $i -lt 9; $i++) { $pts[$i] = (P (16 + $i * 12) (90 + $k * 10 + [Math]::Sin($i * 1.3 + $k) * 4)) }; $g.DrawCurve($pen, $pts) }
$b.Save((Join-Path $Root 'Abilities\CallOfTheDeep.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()

# --- Riptide Lash: a coiling whip of water ending in a grasping curl.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
$pts = New-Object 'System.Drawing.PointF[]' 30
for ($i = 0; $i -lt 30; $i++) { $t = $i / 29.0; $pts[$i] = (P (20 + $t * 80) (96 - $t * 56 + [Math]::Sin($t * 9) * 12 * (1 - $t))) }
for ($w = 9; $w -ge 3; $w -= 3) { $pen = New-Object System.Drawing.Pen (C (120 + $w * 12) 180 235 248), $w; $pen.StartCap = 'Round'; $pen.EndCap = 'Round'; $g.DrawCurve($pen, $pts) }
$pen = New-Object System.Drawing.Pen (C 255 230 248 252), 5; $pen.EndCap = 'Round'
$g.DrawArc($pen, 86, 26, 22, 22, 180, 270)
$b.Save((Join-Path $Root 'Abilities\RiptideLash.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()

# --- Breath of the Sea: a ring of rising bubbles around a figure's breath.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
for ($i = 0; $i -lt 12; $i++) {
    $a = $i * [Math]::PI / 6; $r = 34; $s = 6 + ($i % 3) * 3
    $x = 64 + [Math]::Cos($a) * $r; $y = 64 + [Math]::Sin($a) * $r
    $g.FillEllipse((New-Object System.Drawing.SolidBrush (C 200 190 240 250)), [float]($x - $s), [float]($y - $s), [float]($s * 2), [float]($s * 2))
    $g.DrawEllipse((New-Object System.Drawing.Pen (C 255 240 252 255), 1.5), [float]($x - $s), [float]($y - $s), [float]($s * 2), [float]($s * 2))
}
$g.FillEllipse((New-Object System.Drawing.SolidBrush (C 255 150 225 240)), 50, 50, 28, 28)
$b.Save((Join-Path $Root 'Abilities\BreathOfTheSea.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()

# --- Rogue Wave: a wall of water racing forward.
$bg = New-Canvas 128; $b = $bg[0]; $g = $bg[1]
Icon-Back $g
$gp = New-Object System.Drawing.Drawing2D.GraphicsPath
$gp.AddBezier(18, 96, 30, 40, 70, 18, 100, 34); $gp.AddBezier(100, 34, 86, 34, 74, 46, 80, 62); $gp.AddLine(80, 62, 108, 96); $gp.CloseFigure()
$lb = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.Rectangle 16, 18, 94, 80), (C 255 235 248 252), (C 255 30 110 135), 75
$g.FillPath($lb, $gp); $g.DrawPath((New-Object System.Drawing.Pen (C 255 8 34 44), 2.5), $gp)
$pen = New-Object System.Drawing.Pen (C 230 235 248 252), 4; $pen.EndCap = 'ArrowAnchor'
$g.DrawLine($pen, 20, 108, 70, 108)
$b.Save((Join-Path $Root 'Abilities\RogueWave.png'), [System.Drawing.Imaging.ImageFormat]::Png); $g.Dispose(); $b.Dispose()
"done2"
