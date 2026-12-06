# Splits Hammerjaw's sprite in two: the body (the stone club cut out, a dark shell socket where it sat) and the club
# itself (its own sprite, drawn and animated separately by Source/Tides/Species/Hammerjaw.cs). The club is picked out
# by colour - warm grey stone, and the black ink around it - so the animal's own cool grey shell and its reddish legs
# and stalks stay on the body. At rest the club is drawn exactly where it was cut from: the two together are the
# original picture; only when the club swings out is the socket seen.
#   powershell -ExecutionPolicy Bypass -File HammerjawSplit.ps1
param([string]$ModRoot = (Resolve-Path "$PSScriptRoot/../../..").Path)
Add-Type -AssemblyName System.Drawing
$ErrorActionPreference = 'Stop'
$dir = "$ModRoot/Aquatic/Textures/OpenSeas/Tides"
$src = [Drawing.Bitmap]::FromFile("$dir/Hammerjaw.png")
$W = $src.Width; $H = $src.Height; $k = $W / 512.0
# where the club lies (generous box on the 512 sprite)
$bx0 = [int](270*$k); $by0 = [int](165*$k); $bx1 = [int](495*$k); $by1 = [int](428*$k)
$bw = $bx1 - $bx0; $bh = $by1 - $by0
$stone = New-Object 'bool[,]' $bw, $bh
$px = New-Object 'Drawing.Color[,]' $bw, $bh
for ($y = 0; $y -lt $bh; $y++) { for ($x = 0; $x -lt $bw; $x++) {
  $c = $src.GetPixel($bx0 + $x, $by0 + $y); $px[$x, $y] = $c
  if ($c.A -lt 200) { continue }
  $mx = [Math]::Max($c.R, [Math]::Max($c.G, $c.B)); $mn = [Math]::Min($c.R, [Math]::Min($c.G, $c.B))
  $bright = ($c.R + $c.G + $c.B) / 3.0
  # warm grey stone: light, unsaturated, red at least as strong as blue
  if ($bright -gt 92 -and ($mx - $mn) -lt 42 -and $c.R -ge ($c.B - 2)) { $stone[$x, $y] = $true }
} }
# keep the one big stone mass (drop stray warm-grey specks on the body): flood from the box's stone pixel nearest its middle
$mass = New-Object 'bool[,]' $bw, $bh
$seed = $null; $best = [double]::MaxValue
for ($y = 0; $y -lt $bh; $y++) { for ($x = 0; $x -lt $bw; $x++) { if ($stone[$x,$y]) { $d = [Math]::Pow($x - [int](0.55*$bw),2) + [Math]::Pow($y - [int](0.5*$bh),2); if ($d -lt $best) { $best = $d; $seed = @($x,$y) } } } }
$q = New-Object System.Collections.Generic.Queue[int[]]; $q.Enqueue($seed); $mass[$seed[0],$seed[1]] = $true
while ($q.Count -gt 0) { $p = $q.Dequeue(); foreach ($d in @(@(1,0),@(-1,0),@(0,1),@(0,-1))) { $nx = $p[0]+$d[0]; $ny = $p[1]+$d[1]
  if ($nx -lt 0 -or $ny -lt 0 -or $nx -ge $bw -or $ny -ge $bh) { continue }
  if ($mass[$nx,$ny] -or -not $stone[$nx,$ny]) { continue }
  $mass[$nx,$ny] = $true; $q.Enqueue(@($nx,$ny)) } }
# its ink: dark pixels within reach of the stone mass
$club = New-Object 'bool[,]' $bw, $bh
$r = [int](8*$k)
for ($y = 0; $y -lt $bh; $y++) { for ($x = 0; $x -lt $bw; $x++) {
  if ($mass[$x,$y]) { $club[$x,$y] = $true; continue }
  $c = $px[$x,$y]; if ($c.A -lt 40) { continue }
  if (($bx0 + $x) -gt [int](350*$k) -and ($by0 + $y) -gt [int](178*$k)) { $club[$x,$y] = $true; continue }   # the corner past the head: all club
  if ((($c.R + $c.G + $c.B) / 3.0) -gt 60) { continue }
  $near = $false
  for ($dy = -$r; $dy -le $r -and -not $near; $dy++) { for ($dx = -$r; $dx -le $r; $dx++) {
    $nx = $x+$dx; $ny = $y+$dy; if ($nx -lt 0 -or $ny -lt 0 -or $nx -ge $bw -or $ny -ge $bh) { continue }
    if ($mass[$nx,$ny]) { $near = $true; break } } }
  if ($near) { $club[$x,$y] = $true }
} }
# ---- the club sprite: a square crop around it
$minX = $bw; $minY = $bh; $maxX = 0; $maxY = 0
for ($y = 0; $y -lt $bh; $y++) { for ($x = 0; $x -lt $bw; $x++) { if ($club[$x,$y]) { if ($x -lt $minX) {$minX=$x}; if ($y -lt $minY) {$minY=$y}; if ($x -gt $maxX) {$maxX=$x}; if ($y -gt $maxY) {$maxY=$y} } } }
$side = [Math]::Max($maxX - $minX, $maxY - $minY) + 4
$cx0 = $bx0 + $minX - 2; $cy0 = $by0 + $minY - 2
$clubBmp = New-Object Drawing.Bitmap $side, $side, ([Drawing.Imaging.PixelFormat]::Format32bppArgb)
for ($y = 0; $y -lt $side; $y++) { for ($x = 0; $x -lt $side; $x++) {
  $lx = $cx0 + $x - $bx0; $ly = $cy0 + $y - $by0
  if ($lx -lt 0 -or $ly -lt 0 -or $lx -ge $bw -or $ly -ge $bh) { continue }
  if ($club[$lx,$ly]) { $cc = $px[$lx,$ly]; $clubBmp.SetPixel($x, $y, $cc) }
} }
$clubBmp.Save("$dir/Hammerjaw_Claw.png", [Drawing.Imaging.ImageFormat]::Png)
# ---- the body: club pixels out; a dark socket of shell where it overlapped the head
$body = New-Object Drawing.Bitmap $W, $H, ([Drawing.Imaging.PixelFormat]::Format32bppArgb)
$g = [Drawing.Graphics]::FromImage($body); $g.DrawImage($src, 0, 0, $W, $H); $g.Dispose()
$e = [int](4*$k)
for ($y = 0; $y -lt $bh; $y++) { for ($x = 0; $x -lt $bw; $x++) {
  $hit = $false
  for ($dy = -$e; $dy -le $e -and -not $hit; $dy++) { for ($dx = -$e; $dx -le $e; $dx++) { $nx = $x+$dx; $ny = $y+$dy; if ($nx -ge 0 -and $ny -ge 0 -and $nx -lt $bw -and $ny -lt $bh -and $club[$nx,$ny]) { $hit = $true; break } } }
  if ($hit) { $body.SetPixel($bx0 + $x, $by0 + $y, [Drawing.Color]::Transparent) }
} }
$g = [Drawing.Graphics]::FromImage($body); $g.SmoothingMode = 'AntiAlias'
$sock = New-Object Drawing.RectangleF ([float](283*$k)), ([float](226*$k)), ([float](70*$k)), ([float](104*$k))
$g.FillEllipse((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 62, 54, 66))), $sock)
$inner = New-Object Drawing.RectangleF ([float](295*$k)), ([float](242*$k)), ([float](44*$k)), ([float](72*$k))
$g.FillEllipse((New-Object Drawing.SolidBrush ([Drawing.Color]::FromArgb(255, 30, 25, 34))), $inner)
$g.DrawEllipse((New-Object Drawing.Pen ([Drawing.Color]::FromArgb(255, 20, 18, 22)), ([float](8*$k))), $sock)
$g.Dispose()
$body.Save("$dir/Hammerjaw_Body.png", [Drawing.Imaging.ImageFormat]::Png)
# where the club sits on the sprite: centre and size as fractions of the sprite (for the code)
"claw crop {0}px at ({1},{2}); centre ({3:0.0000},{4:0.0000}) of the sprite, size {5:0.0000}" -f $side, $cx0, $cy0, (($cx0 + $side/2.0)/$W), (($cy0 + $side/2.0)/$H), ($side/[double]$W)
$src.Dispose(); $clubBmp.Dispose(); $body.Dispose()
