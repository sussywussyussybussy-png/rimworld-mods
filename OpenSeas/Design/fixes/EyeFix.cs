// Paints out white eyes (white blobs on an opaque body) with the body colour around them.
// Fix.exe <in.png> <out.png>
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Imaging;
static class F {
  static bool White(Color c) { return c.A > 150 && c.R > 185 && c.G > 185 && c.B > 185; }
  static void Main(string[] a) {
    var src = new Bitmap(a[0]);
    int w = src.Width, h = src.Height;
    var bmp = new Bitmap(w, h, PixelFormat.Format32bppArgb);
    using (var g = Graphics.FromImage(bmp)) g.DrawImage(src, 0, 0, w, h);
    var seen = new bool[w, h];
    int blobs = 0;
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
      if (seen[x, y] || !White(bmp.GetPixel(x, y))) continue;
      var q = new Queue<Point>(); q.Enqueue(new Point(x, y)); seen[x, y] = true;
      long sx = 0, sy = 0; int n = 0, minx = x, maxx = x, miny = y, maxy = y;
      while (q.Count > 0) {
        Point p = q.Dequeue(); sx += p.X; sy += p.Y; n++;
        minx = Math.Min(minx, p.X); maxx = Math.Max(maxx, p.X); miny = Math.Min(miny, p.Y); maxy = Math.Max(maxy, p.Y);
        for (int dy = -1; dy <= 1; dy++) for (int dx = -1; dx <= 1; dx++) {
          int nx = p.X + dx, ny = p.Y + dy;
          if (nx < 0 || ny < 0 || nx >= w || ny >= h || seen[nx, ny] || !White(bmp.GetPixel(nx, ny))) continue;
          seen[nx, ny] = true; q.Enqueue(new Point(nx, ny));
        }
      }
      if (n < 4) continue;
      float cx = sx / (float)n, cy = sy / (float)n;
      float r = Math.Max(maxx - minx, maxy - miny) / 2f + 1f;
      float fill = r + 4f;
      // body colour: the opaque, not-dark, not-white pixels in a ring just outside
      long rr = 0, gg = 0, bb = 0; int m = 0;
      for (int yy = (int)(cy - fill - 6); yy <= cy + fill + 6; yy++) for (int xx = (int)(cx - fill - 6); xx <= cx + fill + 6; xx++) {
        if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
        double d = Math.Sqrt((xx - cx) * (xx - cx) + (yy - cy) * (yy - cy));
        if (d < fill + 1 || d > fill + 6) continue;
        Color c = bmp.GetPixel(xx, yy);
        int lum = (c.R * 3 + c.G * 6 + c.B) / 10;
        if (c.A < 250 || lum < 55 || White(c)) continue;
        rr += c.R; gg += c.G; bb += c.B; m++;
      }
      if (m == 0) continue;
      Color body = Color.FromArgb(255, (int)(rr / m), (int)(gg / m), (int)(bb / m));
      for (int yy = (int)(cy - fill - 1); yy <= cy + fill + 1; yy++) for (int xx = (int)(cx - fill - 1); xx <= cx + fill + 1; xx++) {
        if (xx < 0 || yy < 0 || xx >= w || yy >= h) continue;
        double d = Math.Sqrt((xx - cx) * (xx - cx) + (yy - cy) * (yy - cy));
        if (d > fill + 1) continue;
        Color c = bmp.GetPixel(xx, yy);
        if (c.A < 250) continue;                       // never paint past the outline
        double k = d <= fill ? 1.0 : fill + 1 - d;     // soft last pixel
        bmp.SetPixel(xx, yy, Color.FromArgb(255, (int)(c.R + (body.R - c.R) * k), (int)(c.G + (body.G - c.G) * k), (int)(c.B + (body.B - c.B) * k)));
      }
      blobs++;
      Console.WriteLine("eye at " + (int)cx + "," + (int)cy + " r=" + r.ToString("0.0"));
    }
    bmp.Save(a[1], ImageFormat.Png);
    Console.WriteLine(blobs + " eyes painted out");
  }
}
