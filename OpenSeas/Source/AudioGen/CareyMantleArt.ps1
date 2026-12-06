# Mother Carey's mantle as worn (run once; not part of the mod DLL):
#   powershell -NoProfile -ExecutionPolicy Bypass -File CareyMantleArt.ps1 -Ref <folder of a vanilla-shaped duster>
# Writes Textures\OpenSeas\Carey\Mantle\CareyMantle_<Body>_<south|north|east>.png for the five adult body types,
# 256x256. Only the outline of each body type and facing is taken from the reference duster (where a long coat sits
# on that body); everything inside it is painted here: her slate mantle in rows of overlapping feathers, the black
# feather tips with their white spots along the hem, the white down of her breast down the front, and a white ruff
# at the collar. -Sheet writes a contact sheet for checking.
param([Parameter(Mandatory = $true)][string]$Ref, [string]$Root = "", [string]$Sheet = "")
if (-not $Root) { $Root = Join-Path (Split-Path -Parent $MyInvocation.MyCommand.Path) '..\..' }
$ErrorActionPreference = 'Stop'
Add-Type -AssemblyName System.Drawing
Add-Type -ReferencedAssemblies System.Drawing -TypeDefinition @'
using System;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;

public static class CareyMantleArt
{
    const int N = 256;

    static Color C(int r, int g, int b) { return Color.FromArgb(255, r, g, b); }
    static readonly Color Slate = C(98, 110, 126), SlateLight = C(132, 144, 160), SlateEdge = C(52, 59, 70);
    static readonly Color Down = C(234, 235, 238), DownShade = C(198, 202, 209), Black = C(32, 32, 37), Mirror = C(240, 241, 243);
    static readonly Color Outline = C(26, 27, 31);

    static float Hash(int x, int y, int s)
    {
        unchecked
        {
            int h = x * 374761393 + y * 668265263 + s * 2147483629;
            h = (h ^ (h >> 13)) * 1274126177;
            return ((h ^ (h >> 16)) & 0xFFFF) / 65535f;
        }
    }

    static Color Mul(Color c, float k)
    {
        return Color.FromArgb(c.A, Math.Min(255, Math.Max(0, (int)(c.R * k))), Math.Min(255, Math.Max(0, (int)(c.G * k))), Math.Min(255, Math.Max(0, (int)(c.B * k))));
    }

    static Color Mix(Color a, Color b, float t)
    {
        t = Math.Max(0f, Math.Min(1f, t));
        return Color.FromArgb(255, (int)(a.R + (b.R - a.R) * t), (int)(a.G + (b.G - a.G) * t), (int)(a.B + (b.B - a.B) * t));
    }

    // The reference's coverage, resampled to N x N.
    static bool[,] Mask(string refPath)
    {
        var m = new bool[N, N];
        using (var b = new Bitmap(refPath))
        {
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int sx = x * b.Width / N, sy = y * b.Height / N;
                    m[x, y] = b.GetPixel(sx, sy).A > 60;
                }
        }
        return m;
    }

    // One feather of a row of overlapping feathers: how far down it (0 its root, 1 its rounded tip), and whether
    // this pixel is the dark line along its tip.
    static float Feather(int x, int y, int top, int w, int h, out bool edge, out int col, out int row)
    {
        row = (y - top) / h;
        int shift = (row % 2) * w / 2;
        col = (x + shift) / w;
        float lx = (x + shift) - col * w - w / 2f;
        float ly = (y - top) - row * h;
        float e = ly / h + (lx / (w / 2f)) * (lx / (w / 2f)) * 0.45f;
        edge = e > 0.9f && e < 1.12f;
        return e;
    }

    public static void Paint(string refPath, string outPath, string dir)
    {
        bool[,] m = Mask(refPath);
        int top = N, bottom = -1;
        var rowL = new int[N]; var rowR = new int[N]; var colB = new int[N];
        for (int y = 0; y < N; y++) { rowL[y] = N; rowR[y] = -1; }
        for (int x = 0; x < N; x++) colB[x] = -1;
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
                if (m[x, y])
                {
                    if (y < top) top = y; if (y > bottom) bottom = y;
                    if (x < rowL[y]) rowL[y] = x; if (x > rowR[y]) rowR[y] = x;
                    if (y > colB[x]) colB[x] = y;
                }
        if (bottom < 0) throw new Exception("empty reference: " + refPath);
        // the hem: feather points, cut up into the bottom edge
        const int TipW = 12, TipH = 9;
        for (int x = 0; x < N; x++)
        {
            if (colB[x] < 0) continue;
            float k = Math.Abs(((x % TipW) + 0.5f) / TipW * 2f - 1f);      // 1 between points, 0 at a point
            int cut = (int)(k * TipH);
            for (int y = colB[x] - cut + 1; y <= colB[x]; y++) if (y >= 0) m[x, y] = false;
        }
        int height = Math.Max(1, bottom - top);
        const int FW = 18, FH = 13;
        // the front opening (south): the white lining runs a little way in from each edge of it
        var gapNear = new bool[N, N]; var gapEdge = new bool[N, N]; var gapDist = new int[N, N];
        for (int y = 0; y < N; y++) for (int x = 0; x < N; x++) gapDist[x, y] = 99;
        if (dir == "south")
            for (int y = 0; y < N; y++)
            {
                if (rowR[y] <= rowL[y] || (y - top) > 0.82f * height) continue;      // not the hem points
                for (int x = rowL[y]; x <= rowR[y]; x++)
                {
                    if (m[x, y]) continue;
                    for (int d = -14; d <= 14; d++) { int nx = x + d; if (nx >= 0 && nx < N && m[nx, y] && Math.Abs(d) < gapDist[nx, y]) gapDist[nx, y] = Math.Abs(d); }
                }
            }
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                gapNear[x, y] = gapDist[x, y] <= 12;
                gapEdge[x, y] = gapDist[x, y] == 12 || gapDist[x, y] == 11;
            }
        var img = new Bitmap(N, N, PixelFormat.Format32bppArgb);
        for (int y = 0; y < N; y++)
            for (int x = 0; x < N; x++)
            {
                if (!m[x, y]) { img.SetPixel(x, y, Color.FromArgb(0, 0, 0, 0)); continue; }
                // the outline: anything within two pixels of the outside
                bool rim = false;
                for (int dy = -2; dy <= 2 && !rim; dy++)
                    for (int dx = -2; dx <= 2 && !rim; dx++)
                    {
                        int nx = x + dx, ny = y + dy;
                        if (dx * dx + dy * dy > 5) continue;
                        if (nx < 0 || ny < 0 || nx >= N || ny >= N || !m[nx, ny]) rim = true;
                    }
                if (rim) { img.SetPixel(x, y, Outline); continue; }
                float u = rowR[y] > rowL[y] ? (x - rowL[y]) / (float)(rowR[y] - rowL[y]) : 0.5f;
                float v = (y - top) / (float)height;
                bool white;
                if (dir == "south") white = gapNear[x, y];
                else if (dir == "east") white = u > 0.74f;
                else white = false;
                bool collar = v < 0.13f + 0.03f * (float)Math.Abs(Math.Sin(x * 0.35f));
                Color c;
                if (collar || white)
                {
                    // her down: soft, a little uneven, curling
                    float n = Hash(x / 2, y / 2, 3) * 0.6f + Hash(x, y, 4) * 0.4f;
                    c = Mix(DownShade, Down, 0.45f + 0.55f * n);
                    if (!collar && Hash(x / 5, y / 7, 9) > 0.82f && (x + y) % 5 == 0) c = Mul(c, 0.9f);
                    if (collar && v > 0.08f && Hash(x / 3, 1, 11) > 0.55f) c = Mul(c, 0.86f);       // the ruff's lower fringe
                    // the edge of the slate where it meets the white: a pale line
                    if (!collar && dir == "south" && gapEdge[x, y]) c = SlateLight;
                    if (!collar && dir == "east" && Math.Abs(u - 0.74f) < 0.02f) c = SlateLight;
                }
                else
                {
                    bool edge; int col, row;
                    float e = Feather(x, y, top, FW, FH, out edge, out col, out row);
                    bool tip = v > 0.84f;
                    Color baseC = tip ? Black : Slate;
                    c = Mix(Mul(baseC, 1.14f), Mul(baseC, 0.94f), e);
                    c = Mul(c, 0.94f + 0.12f * Hash(col, row, 21));               // no two feathers quite the same
                    if (!tip && e < 0.35f) c = Mix(SlateLight, c, e / 0.35f);
                    if (edge) c = tip ? Mul(Black, 0.6f) : SlateEdge;
                    // the white spot on a black tip, on every third feather
                    if (tip && col % 3 == 1 && e > 0.25f && e < 0.6f && Math.Abs(((x + (row % 2) * FW / 2) % FW) - FW / 2f) < 2.6f) c = Mirror;
                    // a shaft down the middle of the bigger feathers
                    if (!tip && Math.Abs(((x + (row % 2) * FW / 2) % FW) - FW / 2f) < 0.7f && e < 0.8f) c = Mul(c, 0.92f);
                }
                // round: darker toward the sides and the bottom
                float shade = 1f - 0.2f * (2f * u - 1f) * (2f * u - 1f) - 0.06f * v;
                img.SetPixel(x, y, Mul(c, shade));
            }
        Directory.CreateDirectory(Path.GetDirectoryName(outPath));
        img.Save(outPath, ImageFormat.Png);
        img.Dispose();
    }

    public static void Sheet(string[] files, string outPath)
    {
        int cols = 3, rows = (files.Length + cols - 1) / cols, s = 256;
        using (var sheet = new Bitmap(cols * s, rows * s))
        using (var g = Graphics.FromImage(sheet))
        {
            g.Clear(Color.FromArgb(255, 70, 74, 60));
            for (int i = 0; i < files.Length; i++)
                using (var b = new Bitmap(files[i])) g.DrawImage(b, (i % cols) * s, (i / cols) * s, s, s);
            sheet.Save(outPath, ImageFormat.Png);
        }
    }
}
'@

$rootFull = [IO.Path]::GetFullPath($Root)
$refFull = (Resolve-Path $Ref).Path
$outDir = Join-Path $rootFull 'Textures\OpenSeas\Carey\Mantle'
$refName = (Get-ChildItem $refFull -Filter '*_Male_south.png' | Select-Object -First 1).Name -replace '_Male_south\.png$', ''
$written = @()
foreach ($body in 'Male', 'Female', 'Thin', 'Fat', 'Hulk') {
    foreach ($dir in 'south', 'north', 'east') {
        $src = Join-Path $refFull ($refName + '_' + $body + '_' + $dir + '.png')
        $dst = Join-Path $outDir ('CareyMantle_' + $body + '_' + $dir + '.png')
        [CareyMantleArt]::Paint($src, $dst, $dir)
        $written += $dst
    }
}
Write-Host ("wrote " + $written.Count + " textures to " + $outDir)
if ($Sheet) { [CareyMantleArt]::Sheet($written, $Sheet); Write-Host "sheet $Sheet" }
