// Gives a shark seen from above a hammerhead's head: the pointed snout is cut away and a wide, flat crossbar
// (the cephalofoil) is drawn across the front of the head, its ends swept back a little, an eye at each tip.
// Hammer.exe <in.png> <out.png> <north|south|east>
using System; using System.Collections.Generic; using System.Drawing; using System.Drawing.Drawing2D; using System.Drawing.Imaging;
static class H {
  const float Span = 108f;            // half the width of the hammer, tip to tip
  const float Front = 30f, Back = 74f; // where its front and back edges cross the middle, from the old snout's tip
  const float Sweep = 16f;            // how far back its ends are swept
  static int Lum(Color c) { return (c.R * 3 + c.G * 6 + c.B) / 10; }

  static void Main(string[] a) {
    var src = new Bitmap(a[0]);
    var bmp = new Bitmap(src.Width, src.Height, PixelFormat.Format32bppArgb);
    using (var g = Graphics.FromImage(bmp)) g.DrawImage(src, 0, 0, src.Width, src.Height);
    string view = a[2];
    // turn it so the head is up
    if (view == "south") bmp.RotateFlip(RotateFlipType.Rotate180FlipNone);
    else if (view == "east") bmp.RotateFlip(RotateFlipType.Rotate270FlipNone);
    int w = bmp.Width, h = bmp.Height;

    // the tip of the snout, and the line down the middle of the head
    int tipY = -1, tipX = 0;
    for (int y = 0; y < h && tipY < 0; y++) for (int x = 0; x < w; x++) if (bmp.GetPixel(x, y).A > 128) { tipY = y; tipX = x; break; }
    int row = tipY + 60, l = -1, r = -1;
    for (int x = 0; x < w; x++) if (bmp.GetPixel(x, row).A > 128) { if (l < 0) l = x; r = x; }
    float cx = (l + r) / 2f;

    // colours: the body's own (opaque, not outline), and its outline's
    long br = 0, bg = 0, bb = 0; int bn = 0; long or = 0, og = 0, ob = 0; int on = 0;
    for (int y = tipY + 90; y < tipY + 150; y++) for (int x = (int)cx - 25; x <= cx + 25; x++) {
      Color c = bmp.GetPixel(x, y); if (c.A < 255) continue;
      if (Lum(c) > 70) { br += c.R; bg += c.G; bb += c.B; bn++; }
    }
    for (int y = 0; y < h; y++) for (int x = 0; x < w; x++) {
      Color c = bmp.GetPixel(x, y); if (c.A == 255 && Lum(c) < 45) { or += c.R; og += c.G; ob += c.B; on++; }
    }
    Color body = Color.FromArgb(255, (int)(br / bn), (int)(bg / bn), (int)(bb / bn));
    Color line = on > 0 ? Color.FromArgb(255, (int)(or / on), (int)(og / on), (int)(ob / on)) : Color.FromArgb(255, 25, 27, 32);
    Color shade = Color.FromArgb(255, body.R * 82 / 100, body.G * 82 / 100, body.B * 84 / 100);

    // how wide the body is just behind the hammer, to mend the join afterwards
    var halfAt = new Dictionary<int, int>();
    for (int y = tipY + (int)Back - 8; y <= tipY + (int)Back + 14; y++) {
      int ll = -1, rr = -1;
      for (int x = 0; x < w; x++) if (bmp.GetPixel(x, y).A > 200) { if (ll < 0) ll = x; rr = x; }
      halfAt[y] = ll < 0 ? 0 : (int)Math.Min(cx - ll, rr - cx);
    }

    // the hammer's outline, as a closed path
    var pts = new List<PointF>();
    int N = 120;
    for (int i = 0; i <= N; i++) { float c = -Span + 2 * Span * i / N; pts.Add(new PointF(cx + c, tipY + FrontAt(c))); }
    float capR = HalfT(Span), capM = Mid(Span);
    for (int i = 1; i < 24; i++) { double an = -Math.PI / 2 + Math.PI * i / 24; pts.Add(new PointF(cx + Span + capR * 0.8f * (float)Math.Cos(an), tipY + capM + capR * (float)Math.Sin(an))); }
    for (int i = N; i >= 0; i--) { float c = -Span + 2 * Span * i / N; pts.Add(new PointF(cx + c, tipY + BackAt(c))); }
    for (int i = 1; i < 24; i++) { double an = Math.PI / 2 + Math.PI * i / 24; pts.Add(new PointF(cx - Span + capR * 0.8f * (float)Math.Cos(an), tipY + capM + capR * (float)Math.Sin(an))); }
    var path = new GraphicsPath();
    path.AddPolygon(pts.ToArray());

    // cut the old snout away: whatever is in front of the hammer's back edge and between its tips
    for (int y = 0; y < tipY + Back + Sweep + 4; y++) for (int x = 0; x < w; x++) {
      float c = x - cx;
      if (Math.Abs(c) > Span + 14) continue;
      if (y - tipY < BackAt(Math.Max(-Span, Math.Min(Span, c))) - 6) bmp.SetPixel(x, y, Color.FromArgb(0, 0, 0, 0));
    }

    using (var g = Graphics.FromImage(bmp)) {
      g.SmoothingMode = SmoothingMode.AntiAlias;
      g.PixelOffsetMode = PixelOffsetMode.HighQuality;
      using (var pen = new Pen(line, 7f) { LineJoin = LineJoin.Round }) g.DrawPath(pen, path);
      using (var fill = new SolidBrush(body)) g.FillPath(fill, path);
      // a little shade along the back of the hammer, either side of the neck
      using (var p2 = new Pen(Color.FromArgb(90, shade), 5f)) {
        var back = new List<PointF>();
        for (int i = 0; i <= N; i++) { float c = -Span * 0.92f + 2 * Span * 0.92f * i / N; back.Add(new PointF(cx + c * Taper(Math.Abs(c) / Span), tipY + BackAt(c) - 6)); }
        g.DrawCurve(p2, back.ToArray(), 0.4f);
      }
    }
    // mend the join: where the body meets the hammer there is no outline, only body
    using (var g = Graphics.FromImage(bmp)) {
      g.SmoothingMode = SmoothingMode.AntiAlias;
      for (int y = tipY + (int)Back - 8; y <= tipY + (int)Back + 10; y++) {
        int half;
        if (!halfAt.TryGetValue(y, out half) || half < 12) continue;
        int inner = half - 5;
        using (var b = new SolidBrush(body)) g.FillRectangle(b, cx - inner, y, inner * 2, 1);
      }
    }
    using (var g = Graphics.FromImage(bmp)) {
      g.SmoothingMode = SmoothingMode.AntiAlias;
      // the eyes, one at each tip
      foreach (int side in new[] { -1, 1 }) {
        // on the outer end of the hammer, looking sideways: seen from above, a dark bead on the edge
        float ex = cx + side * (Span + HalfT(Span) * 0.8f - 1.5f), ey = tipY + Mid(Span);
        using (var d = new SolidBrush(line)) g.FillEllipse(d, ex - 5f, ey - 6f, 10f, 12f);
        using (var lt = new SolidBrush(Color.FromArgb(255, 205, 210, 214))) g.FillEllipse(lt, ex + side * 1.2f - 1.6f, ey - 3.4f, 3.2f, 3.2f);
      }
      // the nostril grooves along the front edge
      using (var p3 = new Pen(Color.FromArgb(170, line), 2.2f)) {
        foreach (int side in new[] { -1, 1 }) {
          var gr = new List<PointF>();
          for (int i = 0; i <= 12; i++) { float c = side * (Span * 0.25f + Span * 0.38f * i / 12f); gr.Add(new PointF(cx + c, tipY + FrontAt(c) + 7)); }
          g.DrawCurve(p3, gr.ToArray(), 0.4f);
        }
      }
    }

    if (view == "south") bmp.RotateFlip(RotateFlipType.Rotate180FlipNone);
    else if (view == "east") bmp.RotateFlip(RotateFlipType.Rotate90FlipNone);
    bmp.Save(a[1], ImageFormat.Png);
    Console.WriteLine(view + ": snout tip " + tipX + "," + tipY + ", head centre " + cx);
  }

  // front edge: swept back towards the ends, a shallow notch in the middle (as a scalloped hammerhead's)
  static float Mid(float c) { float t = Math.Abs(c) / Span; return (Front + Back) / 2f + Sweep * t * t; }
  static float HalfT(float c) { float t = Math.Abs(c) / Span; return (Back - Front) / 2f * (1f - 0.3f * t * t); }
  static float FrontAt(float c) { return Mid(c) - HalfT(c) + 4f * (float)Math.Exp(-(c * c) / (16f * 16f)); }
  static float BackAt(float c) { return Mid(c) + HalfT(c); }
  // the ends are rounded: the last bit of the span closes in
  static float Taper(float t) { return 1f; }

  // rounds the two ends of the outline (where the front and back edges meet) into caps
  static List<PointF> Smooth(List<PointF> p) {
    var o = new List<PointF>();
    int half = p.Count / 2;
    for (int i = 0; i < p.Count; i++) {
      bool end = i == 0 || i == half - 1 || i == half || i == p.Count - 1;
      if (end) continue;                        // drop the sharp corner points; the closed curve rounds them
      o.Add(p[i]);
    }
    return o;
  }
}
