# Paints the Drifter's ship sprites (Drifter_north/east/south + their "m" mask files) procedurally and
# works out which deck-map cells are walkable, so the art and Drifter\Defs\Drifter.xml cannot drift apart.
#
#   powershell -ExecutionPolicy Bypass -File DrifterArt.ps1                      (final art into the mod)
#   powershell -ExecutionPolicy Bypass -File DrifterArt.ps1 -OutDir X -DebugDir Y -Ppu 51.2 -SS 2   (quick preview)
#
# Conventions copied from Map Vehicles - Ocean Expansion's Keel (128 px per cell there, 102.4 here):
#   * north = bow up, south = bow down, east = bow right; there is no west file (the east one is mirrored).
#   * the camera looks down from the bottom of the screen, so the hull side that faces the bottom of the
#     screen is visible below the deck in every view. That strip is where the pearls sit.
#   * <name>m.png is the colour mask of the CutoutComplexRGB shader: colour = sprite * (R*colorOne + G*colorTwo
#     + B*colorThree + (1-R-G-B)). The masks written here are plain black, so the sprite is shown as painted
#     whatever colours or patterns the player picks: the Drifter stays black.
#
# Geometry (units = map cells, hull frame: X to starboard, Z to the bow, origin amidships):
#   hull 14 wide (X -7..7) and 37.4 long (Z -18.4..19); visible side strip 1.2 tall; sprite 20 x 40 cells.
#   deck map 15 x 32 cells centred on hull (0, -1.5). The deck's centre is drawn 0.6 above the sprite centre,
#   which gives offsetNorth (0,0,-0.9), offsetSouth (0,0,2.1), offsetEast (-1.5,0,0.6).
# The script prints the emptyStructureCellRects / outOfBoundsCellRects that belong in the def.
param(
  [string]$OutDir = (Join-Path $PSScriptRoot '..\..\Drifter\Textures\OpenSeas\Drifter'),
  [string]$DebugDir = '',
  [double]$Ppu = 102.4,
  [int]$SS = 3
)
$ErrorActionPreference = 'Stop'
$src = @'
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using System.Text;
using System.Threading.Tasks;

public static class DrifterArt
{
    public const double HalfBeam = 7.0, BowZ = 19.0, SternZ = -18.4, MidTop = 2.0, MidBot = -5.0;
    public const double Side = 1.2, Rail = 0.5;
    public const int MapW = 15, MapH = 32;
    public const double MapOZ = -1.5;
    public const double UW = 20, UH = 40;

    struct Pearl { public double x, z, r; public int kind; }

    // ---------------------------------------------------------------- hull outline
    const int TN = 7200;
    static double[] hT, hpT;

    static double HRaw(double z)
    {
        if (z >= BowZ || z <= SternZ) return 0;
        double h;
        if (z >= MidTop) { double u = (z - MidTop) / (BowZ - MidTop); h = HalfBeam * (1 - Math.Pow(u, 2.0)); }
        else if (z >= MidBot) h = HalfBeam;
        else { double v = (MidBot - z) / (MidBot - SternZ); h = HalfBeam * (1 - 0.60 * Math.Pow(v, 2.0)); }
        double s = (z - SternZ) / 1.3;
        if (s < 1) h *= 0.55 + 0.45 * Math.Sqrt(Math.Max(0, 1 - (1 - s) * (1 - s)));
        return h;
    }
    static void BuildTables()
    {
        hT = new double[TN + 1]; hpT = new double[TN + 1];
        for (int i = 0; i <= TN; i++) hT[i] = HRaw(SternZ + (BowZ - SternZ) * i / TN);
        double dz = (BowZ - SternZ) / TN;
        for (int i = 0; i <= TN; i++)
        {
            int a = Math.Max(0, i - 1), b = Math.Min(TN, i + 1);
            hpT[i] = (hT[b] - hT[a]) / ((b - a) * dz);
        }
    }
    static double H(double z, out double hp)
    {
        double f = (z - SternZ) / (BowZ - SternZ) * TN;
        if (f <= 0 || f >= TN) { hp = 0; return 0; }
        int i = (int)f; double k = f - i;
        hp = hpT[i] + (hpT[i + 1] - hpT[i]) * k;
        return hT[i] + (hT[i + 1] - hT[i]) * k;
    }
    // signed distance to the hull outline (positive inside), good to a few percent near the edge
    static double Sdf(double x, double z)
    {
        if (z >= BowZ || z <= SternZ) return -1;
        double hp; double h = H(z, out hp);
        double d = (h - Math.Abs(x)) / Math.Sqrt(1 + hp * hp);
        double dz = z - SternZ;
        return d < dz ? d : dz;
    }
    static void Normal(double x, double z, out double nx, out double nz)
    {
        const double e = 0.02;
        double gx = Sdf(x + e, z) - Sdf(x - e, z), gz = Sdf(x, z + e) - Sdf(x, z - e);
        double l = Math.Sqrt(gx * gx + gz * gz); if (l < 1e-9) { nx = 0; nz = -1; return; }
        nx = -gx / l; nz = -gz / l;
    }

    // ---------------------------------------------------------------- deck cells
    // 0 = walkable deck, 1 = hull but not deck (emptyStructure), 2 = off the hull (outOfBounds)
    public static int[,] Cls;
    static void BuildCells()
    {
        Cls = new int[MapW, MapH];
        for (int c = 0; c < MapW; c++) for (int r = 0; r < MapH; r++)
        {
            double x0 = c - MapW / 2.0, z0 = r - MapH / 2.0 + MapOZ;
            double min = 99; int inside = 0, n = 0;
            for (int i = 0; i <= 8; i++) for (int j = 0; j <= 8; j++)
            {
                double d = Sdf(x0 + i / 8.0, z0 + j / 8.0);
                if (d < min) min = d;
            }
            for (int i = 0; i < 8; i++) for (int j = 0; j < 8; j++)
            { n++; if (Sdf(x0 + (i + 0.5) / 8.0, z0 + (j + 0.5) / 8.0) > 0) inside++; }
            Cls[c, r] = min >= Rail - 0.02 ? 0 : (inside < 0.6 * n ? 2 : 1);
        }
    }
    static bool Usable(int c, int r) { return c >= 0 && r >= 0 && c < MapW && r < MapH && Cls[c, r] == 0; }
    static double RectDist(double x, double z, int c, int r)
    {
        double x0 = c - MapW / 2.0, z0 = r - MapH / 2.0 + MapOZ;
        double dx = Math.Max(Math.Max(x0 - x, 0), x - (x0 + 1)), dz = Math.Max(Math.Max(z0 - z, 0), z - (z0 + 1));
        return Math.Sqrt(dx * dx + dz * dz);
    }
    // distance to the edge of the walkable deck (positive on the deck)
    static double DistUsable(double x, double z)
    {
        int c = (int)Math.Floor(x + MapW / 2.0), r = (int)Math.Floor(z - MapOZ + MapH / 2.0);
        bool u = Usable(c, r); double best = 1.0;
        for (int i = -1; i <= 1; i++) for (int j = -1; j <= 1; j++)
        {
            if (i == 0 && j == 0) continue;
            if (Usable(c + i, r + j) == u) continue;
            double d = RectDist(x, z, c + i, r + j); if (d < best) best = d;
        }
        return u ? best : -best;
    }

    // ---------------------------------------------------------------- views
    static void ToHull(int view, double sx, double sz, out double X, out double Z)
    {
        double q = sz - Side / 2;
        if (view == 0) { X = sx; Z = q; } else if (view == 1) { Z = sx; X = -q; } else { X = -sx; Z = -q; }
    }
    static void FromHull(int view, double X, double Z, out double sx, out double sz)
    {
        if (view == 0) { sx = X; sz = Z + Side / 2; } else if (view == 1) { sx = Z; sz = -X + Side / 2; } else { sx = -X; sz = -Z + Side / 2; }
    }
    static void Up(int view, out double uX, out double uZ)
    {
        if (view == 0) { uX = 0; uZ = 1; } else if (view == 1) { uX = -1; uZ = 0; } else { uX = 0; uZ = -1; }
    }
    static void ToScreenDir(int view, double nX, double nZ, out double dx, out double dz)
    {
        if (view == 0) { dx = nX; dz = nZ; } else if (view == 1) { dx = nZ; dz = -nX; } else { dx = -nX; dz = -nZ; }
    }

    // ---------------------------------------------------------------- shading helpers
    static double Hash(int n)
    {
        unchecked { uint x = (uint)n * 374761393u + 668265263u; x = (x ^ (x >> 13)) * 1274126177u; x ^= x >> 16; return (x & 0xFFFFFF) / 16777216.0; }
    }
    static double Frac(double v) { return v - Math.Floor(v); }
    static double Bump(double v, double a, double b) { if (v <= a || v >= b) return 0; double t = (v - a) / (b - a); return Math.Sin(Math.PI * t); }
    static double Sheen(double X, double Z)
    {
        double a = 0.5 + 0.5 * Math.Sin(0.50 * Z + 0.85 * X + 1.6 * Math.Sin(0.19 * Z - 0.31 * X) + 0.8 * Math.Sin(0.11 * Z + 0.23 * X + 2.0));
        return a * a * a * a;
    }
    const double LX = -0.53, LZ = 0.85;   // light from the upper left of the screen, as on the Keel

    static void TopColor(int view, double X, double Z, double d, out double r, out double g, out double b)
    {
        double dU = DistUsable(X, Z);
        double sh = Sheen(X, Z);
        if (dU > 0.085)
        {
            // ---- deck planks, running fore and aft
            int j = (int)Math.Floor(X / 0.5 + 0.5);
            double xin = X - j * 0.5;
            double v = 15.5 + Hash(j * 7 + 3) * 3.5;
            if (j == 0) v += 3.5;
            v += 1.6 * (-xin / 0.25);
            const double L = 6.0;
            double zz = Frac((Z + 40 - Hash(j * 13 + 5) * L) / L) * L;
            bool seam = Math.Abs(xin) > 0.25 - 0.016 || zz < 0.016 || zz > L - 0.016;
            r = v; g = v; b = v + 5.5;
            r += sh * 7; g += sh * 5; b += sh * 17;
            double rib = Frac((Z - MapOZ + MapH / 2.0) / 4.0) * 4.0;
            if (rib < 0.07 || rib > 3.93) { r += 5; g += 4; b += 11; }
            if (seam) { r = 3; g = 3; b = 5; }
            else if (xin < -0.25 + 0.040 || (zz > L - 0.045)) { r += 8; g += 8; b += 15; }
            if (dU < 0.30) { double k = 1 - 0.5 * (1 - (dU - 0.085) / 0.215); r *= k; g *= k; b *= k; }
            return;
        }
        if (dU > 0)
        {
            // ---- the bone line around the walkable deck
            double t = dU / 0.085; double k = 0.74 + 0.26 * Math.Sin(Math.PI * t);
            r = 228 * k; g = 216 * k; b = 190 * k;
            return;
        }
        // ---- bulwark / gunwale / foredeck: glossy black
        double nX, nZ, sdx, sdz; Normal(X, Z, out nX, out nZ); ToScreenDir(view, nX, nZ, out sdx, out sdz);
        double spec = Math.Max(0, sdx * LX + sdz * LZ);
        r = 8.5; g = 8.5; b = 11.5;
        r += sh * 5; g += sh * 4; b += sh * 13;
        if (d < 0.065) { r = 1.5; g = 1.5; b = 2.5; }
        double gl = Bump(d, 0.065, 0.20);
        r += gl * (9 + 62 * spec * spec); g += gl * (9 + 54 * spec * spec); b += gl * (16 + 104 * spec * spec);
        double pin = Bump(d, 0.245, 0.315);
        if (pin > 0) { double k = 0.62 * pin; r = r * (1 - k) + 150 * k; g = g * (1 - k) + 138 * k; b = b * (1 - k) + 150 * k; }
        if (d > 0.33)
        {
            double f = Frac(Z - MapOZ + MapH / 2.0);
            if (f < 0.035 || f > 0.965) { r += 12; g += 10; b += 24; }
            if (dU > -0.07) { double k = 0.35 + 0.65 * (-dU / 0.07); r *= k; g *= k; b *= k; }
            double fore = MapOZ + MapH / 2.0;   // the deck map ends here; ahead of it is the raised prow
            if (Z > fore + 0.25)
            {
                double q = Frac((Z + 0.9 * Math.Abs(X) - fore) / 0.75);
                if (q < 0.06 || q > 0.94) { r += 16; g += 14; b += 34; }
                if (Math.Abs(X) < 0.04 && Z < 17.2) { r = 214; g = 202; b = 176; }
            }
        }
    }

    static void SideColor(int view, double f, double qX, double qZ, double sx, double sz, out double r, out double g, out double b)
    {
        double v = 10.5 - 7.5 * f;
        r = v; g = v; b = v + 2.5;
        double var = 0.6 + 0.4 * Math.Sin(0.8 * (qX + 1.3 * qZ));
        double gl = Math.Exp(-((f - 0.20) / 0.075) * ((f - 0.20) / 0.075)) * var;
        r += gl * 36; g += gl * 31; b += gl * 74;
        double fx = Frac(sx);
        if (fx < 0.03 || fx > 0.97) { r += 6; g += 6; b += 12; }
        if (Math.Abs(f - 0.40) < 0.02 || Math.Abs(f - 0.76) < 0.02) { r = 1; g = 1; b = 2; }
        else if ((f > 0.42 && f < 0.45) || (f > 0.78 && f < 0.81)) { r += 9; g += 9; b += 16; }
        if (f > 0.82 && f < 0.94) { double k = Bump(f, 0.82, 0.94); r += 3 * k; g += 9 * k; b += 13 * k; }
        if (f < 0.05 || f > 0.94) { r = 1; g = 1; b = 2; }
    }

    static void PearlOver(Pearl p, double sx, double sz, ref double r, ref double g, ref double b, ref double a)
    {
        double dx = (sx - p.x) / p.r, dz = (sz - p.z) / p.r, d2 = dx * dx + dz * dz;
        if (d2 >= 2.1 * 2.1) return;
        double dd = Math.Sqrt(d2);
        if (dd < 1)
        {
            double nz = Math.Sqrt(1 - d2);
            double diff = Math.Max(0, dx * -0.48 + dz * 0.58 + nz * 0.66);
            double v = Math.Min(1.04, 0.40 + 0.66 * diff) * (0.70 + 0.30 * Math.Pow(nz, 0.6));
            double pr = 240 * v + 10 * (dx * 0.6 + dz * 0.4), pg = 233 * v + 4 * dz, pb = 242 * v + 14 * (-dx * 0.5 - dz * 0.5) + 6;
            double hx = dx + 0.36, hz = dz - 0.40, hd = hx * hx + hz * hz;
            double hl = 235 * Math.Exp(-hd / 0.035) + 40 * Math.Exp(-hd / 0.20);
            double bx = dx - 0.42, bz = dz + 0.45, bo = Math.Exp(-(bx * bx + bz * bz) / 0.08);
            r = Math.Min(255, pr + hl + 18 * bo); g = Math.Min(255, pg + hl + 22 * bo); b = Math.Min(255, pb + hl + 40 * bo); a = 1;
            return;
        }
        if (p.kind == 2) { if (dd < 1.35) { r = 2; g = 2; b = 3; } return; }
        if (dd < 1.20)
        {
            double lit = 0.5 + 0.5 * ((dx * LX + dz * LZ) / dd);
            lit *= 0.75 + 0.25 * Math.Sin(Math.PI * (dd - 1) / 0.2);
            r = 92 + 140 * lit; g = 82 + 136 * lit; b = 70 + 122 * lit; a = 1; return;
        }
        if (dd < 1.32) { r = 1; g = 1; b = 2; a = 1; return; }
        if (a > 0)
        {
            double k = 1 - (dd - 1.32) / 0.78; k = 0.17 * k * k;
            r += k * 110; g += k * 100; b += k * 190;
        }
    }

    // ---------------------------------------------------------------- pearls
    static List<Pearl> BuildPearls(int view)
    {
        var l = new List<Pearl>();
        // set into the deck: the prow pearl, two smaller ones behind it, studs along the king plank
        double[] tz = { 17.75, 16.6, 15.75 }, tr = { 0.40, 0.24, 0.17 };
        for (int i = 0; i < 3; i++) { Pearl p = new Pearl(); FromHull(view, 0, tz[i], out p.x, out p.z); p.r = tr[i]; p.kind = 1; l.Add(p); }
        for (double z = -15.5; z < 13; z += 4) { Pearl p = new Pearl(); FromHull(view, 0, z, out p.x, out p.z); p.r = 0.10; p.kind = 2; l.Add(p); }
        // along the bottom of the hull: walk the outline where it faces the bottom of the screen
        double uX, uZ; Up(view, out uX, out uZ);
        var pts = new List<double[]>();   // x, z of the outline, starting on the centre line where there is one
        if (view == 0)
        {
            double hp; double hEnd = H(SternZ + 0.0005, out hp);
            for (double x = 0; x < hEnd; x += 0.01) pts.Add(new double[] { x, SternZ + 0.0005 });
            for (double z = SternZ + 0.001; z < MidBot; z += 0.005) { double h = H(z, out hp); pts.Add(new double[] { h, z }); }
        }
        else if (view == 2)
        {
            double hp;
            for (double z = BowZ - 0.001; z > MidTop; z -= 0.005) { double h = H(z, out hp); pts.Add(new double[] { h, z }); }
        }
        else
        {
            double hp;
            for (double z = SternZ + 1.3; z < BowZ - 0.001; z += 0.005) { double h = H(z, out hp); pts.Add(new double[] { h, z }); }
        }
        double spacing = view == 1 ? 2.26 : 1.62, arc = 0, next = view == 1 ? 0.55 : 0;
        bool first = true;
        for (int i = 0; i < pts.Count; i++)
        {
            if (i > 0) { double ax = pts[i][0] - pts[i - 1][0], az = pts[i][1] - pts[i - 1][1]; arc += Math.Sqrt(ax * ax + az * az); }
            if (arc < next) continue;
            double X = pts[i][0], Z = pts[i][1];
            double nX, nZ; Normal(X * 0.999, Z, out nX, out nZ);
            double down = -(nX * uX + nZ * uZ);
            bool centre = first && view != 1;
            if (centre) down = 1;
            first = false;
            if (down < 0.30 || (view == 1 && Z > BowZ - 2.2)) { if (view == 1 && Z > 0) break; next = arc + 0.4; continue; }
            double rad = centre ? 0.41 : Math.Min(0.36, 0.34 * Side * down);
            for (int m = 0; m < (view == 1 || centre ? 1 : 2); m++)
            {
                Pearl p = new Pearl(); FromHull(view, m == 0 ? X : -X, Z, out p.x, out p.z);
                p.z -= centre ? 0.56 * Side : 0.5 * Side; p.r = rad; p.kind = 0; l.Add(p);
            }
            next = arc + spacing * (0.62 + 0.38 * rad / 0.36) + (centre ? (view == 2 ? 0.75 : 0.12) : 0);
        }
        return l;
    }

    // ---------------------------------------------------------------- render
    static void Sample(int view, double sx, double sz, List<Pearl>[] grid, int gw, int gh, out double r, out double g, out double b, out double a)
    {
        double X, Z; ToHull(view, sx, sz, out X, out Z);
        r = g = b = a = 0;
        double d = Sdf(X, Z);
        if (d > 0) { TopColor(view, X, Z, d, out r, out g, out b); a = 1; }
        else
        {
            double uX, uZ; Up(view, out uX, out uZ);
            double cX = X + uX * Side * 0.5, cZ = Z + uZ * Side * 0.5;
            if (Math.Abs(cX) < HalfBeam + Side && cZ > SternZ - Side && cZ < BowZ + Side)
            {
                double t0 = 0, t1 = -1; const int steps = 20;
                for (int i = 1; i <= steps; i++) { double t = Side * i / steps; if (Sdf(X + uX * t, Z + uZ * t) > 0) { t1 = t; t0 = Side * (i - 1) / steps; break; } }
                if (t1 > 0)
                {
                    for (int i = 0; i < 7; i++) { double tm = (t0 + t1) / 2; if (Sdf(X + uX * tm, Z + uZ * tm) > 0) t1 = tm; else t0 = tm; }
                    SideColor(view, t1 / Side, X + uX * t1, Z + uZ * t1, sx, sz, out r, out g, out b); a = 1;
                }
            }
        }
        int gx = (int)Math.Floor(sx + gw / 2.0), gz = (int)Math.Floor(sz + gh / 2.0);
        if (gx >= 0 && gx < gw && gz >= 0 && gz < gh)
        {
            List<Pearl> lst = grid[gz * gw + gx];
            if (lst != null) for (int i = 0; i < lst.Count; i++) PearlOver(lst[i], sx, sz, ref r, ref g, ref b, ref a);
        }
    }

    static byte[] Render(int view, double ppu, int ss, out int W, out int Hh)
    {
        double uw = view == 1 ? UH : UW, uh = view == 1 ? UW : UH;
        int w = (int)Math.Round(uw * ppu), h = (int)Math.Round(uh * ppu); W = w; Hh = h;
        int gw = (int)uw, gh = (int)uh;
        var grid = new List<Pearl>[gw * gh];
        foreach (Pearl p in BuildPearls(view))
        {
            double e = p.r * 2.15;
            for (int gz = (int)Math.Floor(p.z - e + gh / 2.0); gz <= (int)Math.Floor(p.z + e + gh / 2.0); gz++)
                for (int gx = (int)Math.Floor(p.x - e + gw / 2.0); gx <= (int)Math.Floor(p.x + e + gw / 2.0); gx++)
                {
                    if (gx < 0 || gz < 0 || gx >= gw || gz >= gh) continue;
                    if (grid[gz * gw + gx] == null) grid[gz * gw + gx] = new List<Pearl>();
                    grid[gz * gw + gx].Add(p);
                }
        }
        byte[] px = new byte[w * h * 4];
        Parallel.For(0, h, delegate(int y)
        {
            for (int x = 0; x < w; x++)
            {
                double ar = 0, ag = 0, ab = 0, aa = 0;
                for (int j = 0; j < ss; j++) for (int i = 0; i < ss; i++)
                {
                    double sx = (x + (i + 0.5) / ss) / ppu - uw / 2, sz = uh / 2 - (y + (j + 0.5) / ss) / ppu;
                    double r, g, b, a; Sample(view, sx, sz, grid, gw, gh, out r, out g, out b, out a);
                    ar += r * a; ag += g * a; ab += b * a; aa += a;
                }
                int o = (y * w + x) * 4;
                if (aa > 0)
                {
                    px[o] = (byte)Math.Max(0, Math.Min(255, Math.Round(ab / aa)));
                    px[o + 1] = (byte)Math.Max(0, Math.Min(255, Math.Round(ag / aa)));
                    px[o + 2] = (byte)Math.Max(0, Math.Min(255, Math.Round(ar / aa)));
                    px[o + 3] = (byte)Math.Round(255 * aa / (ss * ss));
                }
            }
        });
        return px;
    }

    static void SavePng(byte[] bgra, int w, int h, string path)
    {
        using (Bitmap bm = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        {
            BitmapData d = bm.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(bgra, 0, d.Scan0, bgra.Length); bm.UnlockBits(d);
            bm.Save(path, ImageFormat.Png);
        }
    }

    // the deck grid drawn over a sprite: green = walkable, amber = emptyStructure, red = outOfBounds
    static void SaveOverlay(byte[] bgra, int w, int h, int view, double ppu, string path)
    {
        double uw = view == 1 ? UH : UW, uh = view == 1 ? UW : UH;
        using (Bitmap bm = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        using (Bitmap outb = new Bitmap(w, h, PixelFormat.Format32bppArgb))
        {
            BitmapData d = bm.LockBits(new Rectangle(0, 0, w, h), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            Marshal.Copy(bgra, 0, d.Scan0, bgra.Length); bm.UnlockBits(d);
            using (Graphics g = Graphics.FromImage(outb))
            {
                g.Clear(Color.FromArgb(255, 52, 104, 146));
                g.DrawImage(bm, 0, 0, w, h);
                for (int c = 0; c < MapW; c++) for (int r = 0; r < MapH; r++)
                {
                    double x0 = c - MapW / 2.0, z0 = r - MapH / 2.0 + MapOZ;
                    double ax, az, bx, bz; FromHull(view, x0, z0, out ax, out az); FromHull(view, x0 + 1, z0 + 1, out bx, out bz);
                    float px0 = (float)((Math.Min(ax, bx) + uw / 2) * ppu), px1 = (float)((Math.Max(ax, bx) + uw / 2) * ppu);
                    float py0 = (float)((uh / 2 - Math.Max(az, bz)) * ppu), py1 = (float)((uh / 2 - Math.Min(az, bz)) * ppu);
                    int k = Cls[c, r];
                    Color fill = k == 0 ? Color.FromArgb(40, 60, 255, 90) : (k == 1 ? Color.FromArgb(110, 255, 170, 0) : Color.FromArgb(90, 255, 40, 40));
                    using (Brush br = new SolidBrush(fill)) g.FillRectangle(br, px0, py0, px1 - px0, py1 - py0);
                    using (Pen pen = new Pen(k == 0 ? Color.FromArgb(230, 80, 255, 110) : Color.FromArgb(120, 255, 255, 255), k == 0 ? 2f : 1f)) g.DrawRectangle(pen, px0, py0, px1 - px0, py1 - py0);
                }
            }
            outb.Save(path, ImageFormat.Png);
        }
    }

    static string Rects(int cls)
    {
        bool[,] done = new bool[MapW, MapH]; var sb = new StringBuilder();
        for (int r = 0; r < MapH; r++) for (int c = 0; c < MapW; c++)
        {
            if (done[c, r] || Cls[c, r] != cls) continue;
            int c1 = c; while (c1 + 1 < MapW && Cls[c1 + 1, r] == cls && !done[c1 + 1, r]) c1++;
            int r1 = r;
            while (r1 + 1 < MapH)
            {
                bool ok = true; for (int k = c; k <= c1; k++) if (Cls[k, r1 + 1] != cls || done[k, r1 + 1]) { ok = false; break; }
                if (!ok) break; r1++;
            }
            for (int a = c; a <= c1; a++) for (int b = r; b <= r1; b++) done[a, b] = true;
            sb.AppendLine("          <li>(" + c + "," + r + "," + c1 + "," + r1 + ")</li>");
        }
        return sb.ToString();
    }

    public static string Run(string outDir, string debugDir, double ppu, int ss)
    {
        BuildTables(); BuildCells();
        var log = new StringBuilder();
        string[] names = { "north", "east", "south" };
        for (int v = 0; v < 3; v++)
        {
            int w, h; byte[] px = Render(v, ppu, ss, out w, out h);
            SavePng(px, w, h, Path.Combine(outDir, "Drifter_" + names[v] + ".png"));
            // the mask: opaque black = "show the sprite as painted" for every colour and pattern
            int mw = Math.Max(4, w / 8), mh = Math.Max(4, h / 8); byte[] m = new byte[mw * mh * 4];
            for (int i = 3; i < m.Length; i += 4) m[i] = 255;
            SavePng(m, mw, mh, Path.Combine(outDir, "Drifter_" + names[v] + "m.png"));
            if (!string.IsNullOrEmpty(debugDir)) SaveOverlay(px, w, h, v, ppu, Path.Combine(debugDir, "overlay_" + names[v] + ".png"));
            log.AppendLine("Drifter_" + names[v] + ".png " + w + "x" + h + ", mask " + mw + "x" + mh);
        }
        int walk = 0;
        log.AppendLine("deck map " + MapW + "x" + MapH + "  (row 0 = stern; . walkable, # emptyStructure, space outOfBounds)");
        for (int r = MapH - 1; r >= 0; r--)
        {
            var row = new StringBuilder();
            for (int c = 0; c < MapW; c++) { int k = Cls[c, r]; if (k == 0) walk++; row.Append(k == 0 ? '.' : (k == 1 ? '#' : ' ')); }
            log.AppendLine((r < 10 ? " " : "") + r + " |" + row + "|");
        }
        log.AppendLine("walkable cells: " + walk);
        log.AppendLine("        <offsetNorth>(0,0," + (MapOZ + Side / 2) + ")</offsetNorth>");
        log.AppendLine("        <offsetSouth>(0,0," + (-MapOZ + Side / 2) + ")</offsetSouth>");
        log.AppendLine("        <offsetEast>(" + MapOZ + ",0," + (Side / 2) + ")</offsetEast>");
        log.AppendLine("        <emptyStructureCellRects>"); log.Append(Rects(1)); log.AppendLine("        </emptyStructureCellRects>");
        log.AppendLine("        <outOfBoundsCellRects>"); log.Append(Rects(2)); log.AppendLine("        </outOfBoundsCellRects>");
        return log.ToString();
    }
}
'@
Add-Type -TypeDefinition $src -ReferencedAssemblies System.Drawing
New-Item -ItemType Directory -Force $OutDir | Out-Null
if ($DebugDir) { New-Item -ItemType Directory -Force $DebugDir | Out-Null }
$sw = [Diagnostics.Stopwatch]::StartNew()
$report = [DrifterArt]::Run((Resolve-Path $OutDir).Path, $(if ($DebugDir) { (Resolve-Path $DebugDir).Path } else { '' }), $Ppu, $SS)
$report
if ($DebugDir) { $report | Out-File -Encoding utf8 (Join-Path $DebugDir 'cells.txt') }
"done in {0:n1} s -> {1}" -f $sw.Elapsed.TotalSeconds, (Resolve-Path $OutDir).Path
