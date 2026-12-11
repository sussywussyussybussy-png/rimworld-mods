# The sub-hauler's art (Fishing\Defs\SubHauler.xml; PitCatch.cs): a top-down submarine in three facings, and the
# side-on sprite of the submarine strike. Run: powershell -File SubArt.ps1 -Out <Textures\OpenSeas\LiveFish>
param([string]$Out)
Add-Type -AssemblyName System.Drawing
function C($a, $r, $g, $b) { [System.Drawing.Color]::FromArgb($a, $r, $g, $b) }
function Br($c) { New-Object System.Drawing.SolidBrush $c }
function Pn($c, $w) { $p = New-Object System.Drawing.Pen $c, $w; $p.StartCap = 'Round'; $p.EndCap = 'Round'; return $p }
function Path-RR($x, $y, $w, $h, $r) {
  $p = New-Object System.Drawing.Drawing2D.GraphicsPath
  $p.AddArc($x, $y, 2*$r, 2*$r, 180, 90); $p.AddArc($x+$w-2*$r, $y, 2*$r, 2*$r, 270, 90)
  $p.AddArc($x+$w-2*$r, $y+$h-2*$r, 2*$r, 2*$r, 0, 90); $p.AddArc($x, $y+$h-2*$r, 2*$r, 2*$r, 90, 90); $p.CloseFigure(); return $p
}
function HGrad($x, $w, $edge, $mid) {
  $b = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.RectangleF $x, 0, $w, 10), $edge, $edge, 0.0
  $cb = New-Object System.Drawing.Drawing2D.ColorBlend 3; $cb.Colors = @($edge, $mid, $edge); $cb.Positions = @([single]0, [single]0.45, [single]1); $b.InterpolationColors = $cb; return $b
}
$W = 320; $H = 480
$bmp = New-Object System.Drawing.Bitmap $W, $H, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [System.Drawing.Graphics]::FromImage($bmp); $g.SmoothingMode = 'AntiAlias'; $g.Clear([System.Drawing.Color]::Transparent)
$ink = Pn (C 255 38 48 56) 4
# shadow
$g.FillEllipse((Br (C 70 0 0 0)), 70, 80, 200, 390)
# tail fins and the propeller shroud
$g.FillPolygon((Br (C 255 40 140 130)), [System.Drawing.PointF[]]@((New-Object System.Drawing.PointF 92,380),(New-Object System.Drawing.PointF 40,440),(New-Object System.Drawing.PointF 100,430)))
$g.FillPolygon((Br (C 255 40 140 130)), [System.Drawing.PointF[]]@((New-Object System.Drawing.PointF 228,380),(New-Object System.Drawing.PointF 280,440),(New-Object System.Drawing.PointF 220,430)))
$g.FillEllipse((Br (C 255 70 78 86)), 112, 414, 96, 56); $g.DrawEllipse($ink, 112, 414, 96, 56)
foreach ($a in 0, 90, 180, 270) { $r = $a * [Math]::PI / 180; $g.DrawLine((Pn (C 255 200 170 60) 9), 160, 442, [single](160 + 38*[Math]::Cos($r)), [single](442 + 20*[Math]::Sin($r))) }
$g.FillEllipse((Br (C 255 50 56 62)), 150, 433, 20, 18)
# side pods
foreach ($x in 34, 236) {
  $pp = Path-RR $x 230 50 150 25; $g.FillPath((HGrad $x 50 (C 255 28 120 112) (C 255 90 200 185)), $pp); $g.DrawPath($ink, $pp)
  $g.FillRectangle((Br (C 255 235 240 240)), [single]($x+4), 300, 42, 10)
  $g.FillEllipse((Br (C 255 60 66 72)), [single]($x+12), 360, 26, 18)
}
$g.FillRectangle((Br (C 255 70 78 86)), 76, 280, 30, 16); $g.FillRectangle((Br (C 255 70 78 86)), 214, 280, 30, 16)
# the hull
$hp = Path-RR 72 40 176 390 88
$g.FillPath((HGrad 72 176 (C 255 168 178 184) (C 255 246 248 248)), $hp)
$g.SetClip($hp)
$g.FillRectangle((Br (C 255 40 150 138)), 72, 236, 176, 30)
$g.FillRectangle((Br (C 255 240 170 40)), 72, 266, 176, 7)
for ($y = 300; $y -lt 420; $y += 40) { $g.DrawLine((Pn (C 120 110 120 128) 2), 76, [single]$y, 244, [single]$y) }
$g.ResetClip()
$g.DrawPath($ink, $hp)
# the glass nose
$nb = New-Object System.Drawing.Drawing2D.LinearGradientBrush (New-Object System.Drawing.RectangleF 96, 46, 128, 130), (C 255 150 225 245), (C 255 40 110 150), 90.0
$g.FillEllipse($nb, 96, 46, 128, 130); $g.DrawEllipse($ink, 96, 46, 128, 130)
$g.DrawEllipse((Pn (C 255 200 205 210) 5), 104, 54, 112, 114)
$g.DrawArc((Pn (C 220 255 255 255) 8), 112, 62, 80, 76, 200, 70)
$g.FillEllipse((Br (C 160 255 255 255)), 186, 80, 12, 12)
# lamps
foreach ($x in 78, 222) { $g.FillEllipse((Br (C 90 255 240 160)), [single]($x-14), 66, 48, 48); $g.FillEllipse((Br (C 255 255 236 140)), [single]($x-2), 78, 24, 24); $g.DrawEllipse((Pn (C 255 60 60 50) 3), [single]($x-2), 78, 24, 24) }
# the hatch
$g.FillEllipse((Br (C 255 120 130 138)), 128, 300, 64, 64); $g.DrawEllipse($ink, 128, 300, 64, 64); $g.DrawEllipse((Pn (C 255 200 205 210) 3), 138, 310, 44, 44)
for ($i = 0; $i -lt 8; $i++) { $r = $i * [Math]::PI / 4; $g.FillEllipse((Br (C 255 60 66 72)), [single](160 + 27*[Math]::Cos($r) - 3), [single](332 + 27*[Math]::Sin($r) - 3), 6, 6) }
# the grab arm, folded along the left of the belly
$g.DrawLine((Pn (C 255 80 88 96) 8), 96, 200, 96, 150); $g.DrawLine((Pn (C 255 80 88 96) 6), 96, 150, 110, 132); $g.DrawLine((Pn (C 255 80 88 96) 6), 96, 150, 84, 132)
# rivets along the hull
for ($y = 190; $y -le 410; $y += 22) { $g.FillEllipse((Br (C 255 120 128 136)), 80, [single]$y, 6, 6); $g.FillEllipse((Br (C 255 120 128 136)), 234, [single]$y, 6, 6) }
$g.Dispose()
$bmp.Save((Join-Path $Out 'SubVehicle_north.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$e = $bmp.Clone(); $e.RotateFlip([System.Drawing.RotateFlipType]::Rotate90FlipNone); $e.Save((Join-Path $Out 'SubVehicle_east.png'), [System.Drawing.Imaging.ImageFormat]::Png)
$s = $bmp.Clone(); $s.RotateFlip([System.Drawing.RotateFlipType]::Rotate180FlipNone); $s.Save((Join-Path $Out 'SubVehicle_south.png'), [System.Drawing.Imaging.ImageFormat]::Png)
# the strike sprite: the same sub, nose to the right, with its lamps' beam
$sp = New-Object System.Drawing.Bitmap 560, 320, ([System.Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g2 = [System.Drawing.Graphics]::FromImage($sp); $g2.SmoothingMode = 'AntiAlias'; $g2.Clear([System.Drawing.Color]::Transparent)
$g2.FillPolygon((Br (C 60 255 240 170)), [System.Drawing.PointF[]]@((New-Object System.Drawing.PointF 440,110),(New-Object System.Drawing.PointF 560,30),(New-Object System.Drawing.PointF 560,290),(New-Object System.Drawing.PointF 440,210)))
$g2.DrawImage($e, 0, 0, 480, 320); $g2.Dispose()
$sp.Save((Join-Path $Out 'Submarine.png'), [System.Drawing.Imaging.ImageFormat]::Png)
"made"
