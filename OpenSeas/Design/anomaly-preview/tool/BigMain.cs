// Writes the big anomalies' pictures (Source\ArtGen\BigAnomalies.cs) as PNGs, and one sheet of all of them over
// water and sand to look at.   big.exe <texture folder> <sheet.png>
using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Imaging;
using System.IO;
using System.Runtime.InteropServices;
using OpenSeas;

public static class BigMain
{
    static void Save(FeederTex t, string path)
    {
        using (var bmp = new Bitmap(t.W, t.H, PixelFormat.Format32bppArgb))
        {
            BitmapData d = bmp.LockBits(new Rectangle(0, 0, t.W, t.H), ImageLockMode.WriteOnly, PixelFormat.Format32bppArgb);
            byte[] row = new byte[t.W * 4];
            for (int y = 0; y < t.H; y++)
            {
                int src = (t.H - 1 - y) * t.W * 4;                  // row 0 of the painting is its bottom
                for (int x = 0; x < t.W; x++) { row[x * 4] = t.Px[src + x * 4 + 2]; row[x * 4 + 1] = t.Px[src + x * 4 + 1]; row[x * 4 + 2] = t.Px[src + x * 4]; row[x * 4 + 3] = t.Px[src + x * 4 + 3]; }
                Marshal.Copy(row, 0, new IntPtr(d.Scan0.ToInt64() + (long)y * d.Stride), row.Length);
            }
            bmp.UnlockBits(d);
            bmp.Save(path, ImageFormat.Png);
        }
    }

    public static void Main(string[] a)
    {
        string dir = a[0];
        Directory.CreateDirectory(dir);
        var sw = System.Diagnostics.Stopwatch.StartNew();
        var all = new List<KeyValuePair<string, FeederTex>>();
        Action<string, FeederTex> add = delegate(string n, FeederTex t) { all.Add(new KeyValuePair<string, FeederTex>(n, t)); Save(t, Path.Combine(dir, n + ".png")); };
        add("Swallow_Shut", BigPaint.Swallow(false));
        add("Swallow_Open", BigPaint.Swallow(true));
        add("Nacre_Shut", BigPaint.Nacre(false));
        add("Nacre_Open", BigPaint.Nacre(true));
        add("Hammerjaw", BigPaint.Hammerjaw());
        add("Table1", BigPaint.Table(1));
        add("Table2", BigPaint.Table(2));
        add("Table3", BigPaint.Table(3));
        add("MarrowChoir", BigPaint.MarrowChoir());
        add("Mouth", BigPaint.Mouth());
        add("Sounding_Coil", BigPaint.SoundingCoil());
        add("Sounding_Line", BigPaint.SoundingLine());
        add("Sounding_Lead", BigPaint.SoundingLead());
        Console.WriteLine("painted " + all.Count + " pictures in " + sw.ElapsedMilliseconds + " ms");
        if (a.Length < 2) return;

        // the sheet: everything at one scale (40 px to the cell), on shallow water with a strip of sand
        float[] cells = { 5.5f, 5.5f, 5f, 5f, 4f, 6f, 6f, 6f, 4.4f, 6f, 2.6f, 0.6f, 1f };
        const int P = 40;
        int W = 0, H = 12 * P + 40;
        foreach (float c in cells) W += (int)(c * P) + 16;
        using (var sheet = new Bitmap(W, H, PixelFormat.Format24bppRgb))
        using (Graphics g = Graphics.FromImage(sheet))
        {
            g.Clear(Color.FromArgb(52, 86, 98));
            g.FillRectangle(new SolidBrush(Color.FromArgb(150, 138, 104)), 0, H - 150, W, 150);
            g.InterpolationMode = System.Drawing.Drawing2D.InterpolationMode.HighQualityBicubic;
            int x = 8;
            for (int i = 0; i < all.Count; i++)
            {
                using (var b = (Bitmap)Image.FromFile(Path.Combine(dir, all[i].Key + ".png")))
                {
                    int w = (int)(cells[i] * P), h = (int)(w * (float)b.Height / b.Width);
                    g.DrawImage(b, new Rectangle(x, (H - h) / 2, w, h));
                    x += w + 16;
                }
            }
            sheet.Save(a[1], ImageFormat.Png);
        }
    }
}
