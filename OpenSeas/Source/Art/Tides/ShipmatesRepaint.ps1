# Shipmates without its crate: the coat's front painted over where the crate and the hands holding it were, roots
# spilling out of the hood down the empty chest, and both sleeves hanging limp at its sides with the hands dangling.
# Reads Shipmates_Crate.png (the original, kept), writes Shipmates.png (or -Out).
#   powershell -ExecutionPolicy Bypass -File ShipmatesRepaint.ps1 [-Out path]
param([string]$ModRoot = (Resolve-Path "$PSScriptRoot/../../..").Path, [string]$Out = "")
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$dir = "$ModRoot/Aquatic/Textures/OpenSeas/Tides"
if (-not (Test-Path "$dir/Shipmates_Crate.png")) { Copy-Item "$dir/Shipmates.png" "$dir/Shipmates_Crate.png" }
if ($Out -eq "") { $Out = "$dir/Shipmates.png" }
$src = [Drawing.Bitmap]::FromFile("$dir/Shipmates_Crate.png")
$W = $src.Width; $k = $W / 512.0
$bmp = New-Object Drawing.Bitmap $W, $W, ([Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [Drawing.Graphics]::FromImage($bmp); $g.DrawImage($src, 0, 0, $W, $W); $src.Dispose()
$g.SmoothingMode = 'AntiAlias'
function C($r, $gg, $b) { [Drawing.Color]::FromArgb(255, $r, $gg, $b) }
$ink = C 35 34 32; $light = C 190 154 102; $mid = C 157 125 78; $dark = C 116 92 61; $root = C 166 145 130; $rootD = C 120 104 94; $hand = C 102 93 96; $handD = C 70 64 68
function P([double[]]$xy) { $pts = @(); for ($i = 0; $i -lt $xy.Length; $i += 2) { $pts += New-Object Drawing.PointF ([float]($xy[$i]*$k)), ([float]($xy[$i+1]*$k)) }; ,$pts }
function Shape($xy, $fill, [double]$w = 7) {
  $pts = P $xy
  $g.FillPolygon((New-Object Drawing.SolidBrush $fill), $pts)
  $pen = New-Object Drawing.Pen $ink, ([float]($w*$k)); $pen.LineJoin = 'Round'
  $g.DrawPolygon($pen, $pts)
}
function Curve($xy, $col, [double]$w) {
  $pen = New-Object Drawing.Pen $col, ([float]($w*$k)); $pen.StartCap = 'Round'; $pen.EndCap = 'Round'; $pen.LineJoin = 'Round'
  $g.DrawCurve($pen, (P $xy), 0.5)
}
function Root($xy, [double]$w) { Curve $xy $ink ($w + 5); Curve $xy $root $w }

function Blob($xy, $fill, [double]$w = 7) {
  $pts = P $xy
  $g.FillClosedCurve((New-Object Drawing.SolidBrush $fill), $pts, 'Alternate', 0.45)
  if ($w -gt 0) { $pen = New-Object Drawing.Pen $ink, ([float]($w*$k)); $pen.LineJoin = 'Round'; $g.DrawClosedCurve($pen, $pts, 0.45, 'Alternate') }
}
function Fill($xy, $fill) { $g.FillClosedCurve((New-Object Drawing.SolidBrush $fill), (P $xy), 'Alternate', 0.45) }
function Ragged([double]$x0, [double]$x1, [double]$y, [double]$deep, $fill, [int]$seed) {
  # a frayed edge hanging below y: irregular cloth tongues, filled, inked only along the tatters
  $r = New-Object System.Random $seed
  $xy = @($x0, ($y - 14)); $x = $x0
  while ($x -lt $x1) {
    $w = 9 + $r.Next(0, 9); $d = $deep * (0.55 + 0.45 * $r.NextDouble())
    $xy += $x; $xy += $y
    $xy += [Math]::Min($x1, $x + $w * 0.5); $xy += ($y + $d)
    $x = [Math]::Min($x1, $x + $w)
  }
  $xy += $x1; $xy += $y; $xy += $x1; $xy += ($y - 14)
  $pts = P $xy
  $g.FillPolygon((New-Object Drawing.SolidBrush $fill), $pts)
  $pen = New-Object Drawing.Pen $ink, ([float](5*$k)); $pen.LineJoin = 'Round'
  $edge = $pts[1..($pts.Length - 3)]
  $g.DrawLines($pen, $edge)
}

# ---- the empty front of the coat, where the crate was: narrow under the hood, flaring to the hem
Blob @(158,190, 206,182, 252,188, 282,236, 300,300, 300,346, 206,356, 108,346, 110,296, 128,236) $mid
Fill @(116,300, 132,240, 158,198, 166,206, 148,268, 142,344, 112,342) $dark
Fill @(250,194, 276,236, 292,300, 270,262) $light
Curve @(204,258, 206,306, 202,350) $dark 5
Ragged 106 302 342 30 $mid 7
# ---- roots spilling out of the hood's mouth and down the empty chest
Root @(184,168, 180,214, 170,256, 174,300) 9
Root @(200,170, 204,222, 214,266, 208,318) 8
Root @(216,168, 228,204, 240,236, 244,276) 7
Root @(178,214, 162,240, 154,270) 5
Root @(206,240, 192,266, 190,292) 5
Root @(228,206, 246,220, 256,242) 4
# ---- the sleeves, hanging limp from the shoulders at its sides
Blob @(118,150, 140,158, 136,214, 128,276, 124,332, 98,334, 96,276, 104,210) $mid
Fill @(102,214, 112,160, 118,162, 112,276, 108,330, 98,330, 98,276) $dark
Blob @(290,152, 312,150, 320,212, 324,274, 326,336, 298,338, 296,274, 292,212) $mid
Fill @(308,158, 316,212, 320,272, 320,328, 312,300, 310,230) $light
Ragged 96 126 330 14 $dark 3
Ragged 296 328 334 14 $dark 5
# ---- the hands: slack, hanging from the cuffs, root fingers trailing down
Blob @(100,342, 122,342, 126,362, 118,380, 104,380, 96,362) $hand 6
Fill @(106,352, 116,352, 116,362, 108,364) $handD
Root @(102,376, 98,396, 102,412) 4
Root @(112,380, 112,402, 108,420) 4
Root @(120,374, 126,392, 124,406) 3
Blob @(300,346, 322,346, 326,366, 318,384, 304,384, 296,366) $hand 6
Fill @(306,356, 316,356, 316,366, 308,368) $handD
Root @(302,380, 298,400, 302,416) 4
Root @(312,384, 314,406, 310,424) 4
Root @(320,378, 326,396, 324,410) 3

$g.Dispose()
$bmp.Save($Out, [Drawing.Imaging.ImageFormat]::Png); $bmp.Dispose()
"written $Out"
