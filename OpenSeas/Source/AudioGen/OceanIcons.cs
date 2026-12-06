// Generates the Heart of the Sea item texture and the Favor of the Ocean ability icons (run once; not in the DLL).
//   csc /r:System.Drawing.dll OceanIcons.cs && OceanIcons.exe <Textures/OpenSeas dir>
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.IO;

static class OceanIcons
{
    static void Main(string[] args)
    {
        string root = args.Length > 0 ? args[0] : ".";
        Directory.CreateDirectory(Path.Combine(root, "Items"));
        Directory.CreateDirectory(Path.Combine(root, "Abilities"));
        Heart(Path.Combine(root, "Items", "HeartOfTheSea.png"));
        Swell(Path.Combine(root, "Abilities", "CallTheSwell.png"));
        Whirl(Path.Combine(root, "Abilities", "DeepWhirlpool.png"));
        Tides(Path.Combine(root, "Abilities", "CommandTides.png"));
        Console.WriteLine("done");
    }

    static Bitmap New(int s, out Graphics g)
    {
        var b = new Bitmap(s, s, PixelFormat.Format32bppArgb);
        g = Graphics.FromImage(b);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.InterpolationMode = InterpolationMode.HighQualityBicubic;
        g.Clear(Color.Transparent);
        return b;
    }

    static GraphicsPath HeartPath(float cx, float cy, float s)
    {
        var p = new GraphicsPath();
        p.AddBezier(cx, cy + s * 0.95f, cx - s * 1.25f, cy + s * 0.1f, cx - s * 0.95f, cy - s * 0.95f, cx, cy - s * 0.42f);
        p.AddBezier(cx, cy - s * 0.42f, cx + s * 0.95f, cy - s * 0.95f, cx + s * 1.25f, cy + s * 0.1f, cx, cy + s * 0.95f);
        p.CloseFigure();
        return p;
    }

    // A heart of sea-glass and pearl: deep teal outside, a glowing pale core, dark veins, a crust of tiny pearls.
    static void Heart(string path)
    {
        Graphics g;
        var b = New(128, out g);
        var rnd = new Random(5);
        // Outer glow.
        for (int i = 12; i >= 1; i--)
            using (var br = new SolidBrush(Color.FromArgb(10, 80, 220, 235)))
            using (var gp = HeartPath(64, 66, 40 + i * 1.6f)) g.FillPath(br, gp);
        using (var gp = HeartPath(64, 66, 40))
        {
            using (var pb = new PathGradientBrush(gp))
            {
                pb.CenterPoint = new PointF(58, 56);
                pb.CenterColor = Color.FromArgb(255, 190, 250, 250);
                pb.SurroundColors = new[] { Color.FromArgb(255, 8, 58, 74) };
                pb.FocusScales = new PointF(0.15f, 0.15f);
                g.FillPath(pb, gp);
            }
            g.SetClip(gp);
            // Facets.
            for (int i = 0; i < 9; i++)
            {
                var pts = new[] { new PointF(64, 66), new PointF(20 + rnd.Next(88), 20 + rnd.Next(30)), new PointF(20 + rnd.Next(88), 60 + rnd.Next(50)) };
                using (var br = new SolidBrush(Color.FromArgb(28 + rnd.Next(30), 255, 255, 255))) g.FillPolygon(br, pts);
            }
            // Veins.
            using (var pen = new Pen(Color.FromArgb(150, 4, 30, 44), 2.2f))
            {
                pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
                for (int i = 0; i < 6; i++)
                {
                    float x = 64, y = 70;
                    var pts = new PointF[6];
                    double a = rnd.NextDouble() * Math.PI * 2;
                    for (int k = 0; k < 6; k++)
                    {
                        pts[k] = new PointF(x, y);
                        a += (rnd.NextDouble() - 0.5) * 0.9;
                        x += (float)Math.Cos(a) * 8; y += (float)Math.Sin(a) * 8;
                    }
                    g.DrawCurve(pen, pts);
                }
            }
            // Pearl crust along the lower edge.
            for (int i = 0; i < 26; i++)
            {
                float x = 30 + rnd.Next(68), y = 84 + rnd.Next(22), r = 2 + rnd.Next(3);
                using (var br = new SolidBrush(Color.FromArgb(230, 230, 236, 230))) g.FillEllipse(br, x - r, y - r, r * 2, r * 2);
                using (var br = new SolidBrush(Color.FromArgb(200, 255, 255, 255))) g.FillEllipse(br, x - r * 0.6f, y - r * 0.7f, r * 0.7f, r * 0.7f);
            }
            g.ResetClip();
            using (var pen = new Pen(Color.FromArgb(220, 3, 34, 44), 2.5f)) g.DrawPath(pen, gp);
        }
        // Glint.
        using (var br = new SolidBrush(Color.FromArgb(200, 255, 255, 255))) g.FillEllipse(br, 42, 40, 12, 7);
        b.Save(path, ImageFormat.Png);
        g.Dispose(); b.Dispose();
    }

    static void IconBack(Graphics g)
    {
        using (var gp = new GraphicsPath())
        {
            gp.AddEllipse(4, 4, 120, 120);
            using (var pb = new PathGradientBrush(gp))
            {
                pb.CenterColor = Color.FromArgb(255, 30, 110, 130);
                pb.SurroundColors = new[] { Color.FromArgb(255, 6, 26, 38) };
                g.FillPath(pb, gp);
            }
            using (var pen = new Pen(Color.FromArgb(255, 150, 225, 235), 3f)) g.DrawPath(pen, gp);
        }
    }

    // Waves converging on a point, a great crest above.
    static void Swell(string path)
    {
        Graphics g;
        var b = New(128, out g);
        IconBack(g);
        using (var pen = new Pen(Color.FromArgb(230, 220, 245, 250), 5f))
        {
            pen.StartCap = LineCap.Round; pen.EndCap = LineCap.ArrowAnchor;
            for (int k = 0; k < 8; k++)
            {
                double a = k * Math.PI / 4;
                float x0 = 64 + (float)Math.Cos(a) * 48, y0 = 70 + (float)Math.Sin(a) * 44;
                float x1 = 64 + (float)Math.Cos(a) * 22, y1 = 70 + (float)Math.Sin(a) * 20;
                g.DrawLine(pen, x0, y0, x1, y1);
            }
        }
        // The towering crest.
        using (var gp = new GraphicsPath())
        {
            gp.AddBezier(30, 62, 34, 22, 78, 12, 96, 36);
            gp.AddBezier(96, 36, 80, 30, 66, 42, 74, 58);
            gp.AddBezier(74, 58, 60, 52, 48, 56, 30, 62);
            gp.CloseFigure();
            using (var br = new LinearGradientBrush(new Rectangle(28, 14, 70, 50), Color.FromArgb(255, 240, 250, 252), Color.FromArgb(255, 60, 160, 180), 90f)) g.FillPath(br, gp);
            using (var pen = new Pen(Color.FromArgb(255, 10, 40, 50), 2.5f)) g.DrawPath(pen, gp);
        }
        b.Save(path, ImageFormat.Png);
        g.Dispose(); b.Dispose();
    }

    static void Whirl(string path)
    {
        Graphics g;
        var b = New(128, out g);
        IconBack(g);
        for (int arm = 0; arm < 3; arm++)
        {
            var pts = new PointF[40];
            for (int i = 0; i < 40; i++)
            {
                double t = i / 39.0, r = 52 * (1 - t) + 4, a = arm * 2.094 + t * 7.5;
                pts[i] = new PointF(64 + (float)(Math.Cos(a) * r), 64 + (float)(Math.Sin(a) * r));
            }
            using (var pen = new Pen(Color.FromArgb(235, 215, 240, 246), 6f - arm)) { pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round; g.DrawCurve(pen, pts); }
        }
        using (var br = new SolidBrush(Color.FromArgb(255, 2, 8, 12))) g.FillEllipse(br, 54, 54, 20, 20);
        b.Save(path, ImageFormat.Png);
        g.Dispose(); b.Dispose();
    }

    // A trident over rising waves.
    static void Tides(string path)
    {
        Graphics g;
        var b = New(128, out g);
        IconBack(g);
        using (var pen = new Pen(Color.FromArgb(230, 200, 235, 245), 4f))
            for (int k = 0; k < 3; k++)
            {
                var pts = new PointF[9];
                for (int i = 0; i < 9; i++) pts[i] = new PointF(18 + i * 11.5f, 88 + k * 11 + (float)Math.Sin(i * 1.4 + k) * 5);
                g.DrawCurve(pen, pts);
            }
        using (var pen = new Pen(Color.FromArgb(255, 235, 205, 120), 6f))
        {
            pen.StartCap = LineCap.Round; pen.EndCap = LineCap.Round;
            g.DrawLine(pen, 64, 104, 64, 30);
            g.DrawLine(pen, 42, 52, 86, 52);
            g.DrawLine(pen, 42, 52, 42, 30);
            g.DrawLine(pen, 86, 52, 86, 30);
        }
        using (var br = new SolidBrush(Color.FromArgb(255, 235, 205, 120)))
        {
            g.FillPolygon(br, new[] { new PointF(64, 18), new PointF(57, 32), new PointF(71, 32) });
            g.FillPolygon(br, new[] { new PointF(42, 20), new PointF(36, 32), new PointF(48, 32) });
            g.FillPolygon(br, new[] { new PointF(86, 20), new PointF(80, 32), new PointF(92, 32) });
        }
        b.Save(path, ImageFormat.Png);
        g.Dispose(); b.Dispose();
    }
}
