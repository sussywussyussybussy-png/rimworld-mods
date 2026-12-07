// Paints every hand-drawn fish (and a few guessed ones) in its three views onto one sheet (first argument),
// and writes the pictures the game loads for the hand-drawn fish into a folder (second argument):
// <Fish_X>_east.png, _south.png, _north.png.
using System; using System.Drawing; using System.Drawing.Imaging; using OpenSeas;
static class M {
  static void Main(string[] a) {
    string[] names = { "Fish_Salmon","Fish_Bass","Fish_Tilapia","Fish_Cod","Fish_Bluefish","Fish_Guppy","Fish_Frostfish","Fish_Catfish","Fish_Piranha","Fish_Dogfish","Fish_Marlin","Fish_Tuna","Fish_Flounder","Fish_Toxfish",
      "VCEF_RawAnchovy","VCEF_RawAngelfish","VCEF_RawAnglerfish","VCEF_RawClownfish","VCEF_RawEel","VCEF_RawGoldfish","VCEF_RawHaddock","VCEF_RawHalibut","VCEF_RawHerring",
      "VCEF_RawKoi","VCEF_RawLobster","VCEF_RawMackerel","VCEF_RawMinnow","VCEF_RawPerch","VCEF_RawPufferfish","VCEF_RawSprat","VCEF_RawSwordfish","VCEF_RawTrout" };
    int S = 160, cols = 6, rows = (names.Length + 1) / 2;
    using (var bmp = new Bitmap(cols * S, rows * S)) {
      using (var g = Graphics.FromImage(bmp)) g.Clear(Color.FromArgb(38, 74, 96));
      for (int i = 0; i < names.Length; i++) {
        FishSpec s = FishArt.Known(names[i]) ?? FishArt.Guess(names[i], names[i], new[]{0.7f,0.4f,0.35f}, null, null);
        for (int v = 0; v < 3; v++) {
          FishSprite sp = FishArt.Render(s, v, S);
          int ox = ((i % 2) * 3 + v) * S, oy = (i / 2) * S;
          for (int y = 0; y < S; y++) for (int x = 0; x < S; x++) {
            int o = ((S - 1 - y) * S + x) * 4; int al = sp.Px[o + 3]; if (al == 0) continue;
            Color bg = bmp.GetPixel(ox + x, oy + y);
            bmp.SetPixel(ox + x, oy + y, Color.FromArgb((sp.Px[o] * al + bg.R * (255 - al)) / 255, (sp.Px[o + 1] * al + bg.G * (255 - al)) / 255, (sp.Px[o + 2] * al + bg.B * (255 - al)) / 255));
          }
        }
      }
      bmp.Save(a.Length > 0 ? a[0] : "fish_sheet.png", ImageFormat.Png);
    }
    if (a.Length > 1) {
      string[] views = { "_east", "_south", "_north" };
      System.IO.Directory.CreateDirectory(a[1]);
      int made = 0;
      foreach (string name in names) {
        FishSpec s = FishArt.Known(name); if (s == null) continue;
        int P = name == "Fish_Marlin" || name == "Fish_Tuna" || name == "VCEF_RawSwordfish" || name == "VCEF_RawHalibut" ? 224
          : name == "Fish_Guppy" || name == "VCEF_RawAnchovy" || name == "VCEF_RawSprat" || name == "VCEF_RawMinnow" || name == "VCEF_RawClownfish" || name == "VCEF_RawGoldfish" ? 96 : 160;
        for (int v = 0; v < 3; v++) {
          FishSprite sp = FishArt.Render(s, v, P);
          using (var b = new Bitmap(P, P, PixelFormat.Format32bppArgb)) {
            for (int y = 0; y < P; y++) for (int x = 0; x < P; x++) { int o = ((P - 1 - y) * P + x) * 4; b.SetPixel(x, y, Color.FromArgb(sp.Px[o + 3], sp.Px[o], sp.Px[o + 1], sp.Px[o + 2])); }
            b.Save(System.IO.Path.Combine(a[1], name + views[v] + ".png"), ImageFormat.Png); made++;
          }
        }
      }
      Console.WriteLine(made + " pictures written to " + a[1]);
    }
  }
}
