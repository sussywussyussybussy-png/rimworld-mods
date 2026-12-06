using System;
using OpenSeas;
public static class NewMain
{
    static Tex T(FeederTex t) { return t == null ? null : new Tex { W = t.W, H = t.H, Px = t.Px }; }
    public static ArtSet Make(bool scarred)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        LeviathanSkin k = LeviathanArt.Skin(scarred);
        Console.WriteLine((scarred ? "scarred" : "normal") + " skin painted in " + sw.ElapsedMilliseconds + " ms");
        return new ArtSet { body = T(k.body), open = T(k.open), glow = T(k.glow), dark = T(LeviathanArt.Shadow(k.body, 4)),
            fin = T(k.fin), finL = T(k.finL), finDark = T(LeviathanArt.Shadow(k.fin, 2)), finDarkL = T(LeviathanArt.Shadow(k.finL, 2)),
            fluke = T(k.fluke), flukeDark = T(LeviathanArt.Shadow(k.fluke, 2)), foam = T(LeviathanArt.Foam(1)),
            widthAt = LeviathanArt.WidthAt, meshWidthAt = LeviathanArt.MeshWidthAt };
    }
    public static void Main(string[] a)
    {
        ArtSet n = Make(false), s = Make(true); Action<Scene> tune = delegate(Scene sc) { sc.finLen = LeviathanArt.FinLen; sc.finWid = LeviathanArt.FinWid; sc.flukeSpan = LeviathanArt.FlukeSpan; sc.flukeDepth = LeviathanArt.FlukeDepth; }; Sheets.Render(n, s, a[0], "new", tune); Closeups.Render(n, s, a[0], "new", tune);
    }
}
