using System;
using OpenSeas;
public static class FeederNewMain
{
    static Tex T(FeederTex t) { return t == null ? null : new Tex { W = t.W, H = t.H, Px = t.Px }; }
    static FArt Make(bool scarred, Tex fin)
    {
        var sw = System.Diagnostics.Stopwatch.StartNew();
        FeederSkin k = FeederPaint.Skin(scarred);
        Console.WriteLine((scarred ? "scarred" : "normal") + " feeder painted in " + sw.ElapsedMilliseconds + " ms");
        return new FArt { shadowBody = T(FeederArt.ShadowBody()), shadowHam = T(FeederArt.ShadowHammer()), shadowLimb = T(FeederArt.ShadowLimb()),
            ham = T(k.hammer), hamOpen = T(k.hammerOpen), body = T(k.body), fin = fin, hamMeshThick = FeederPaint.HamMeshThick, texStump = true,
            foamHam = T(FeederPaint.HammerWater(0, 1, scarred)), foamBody = T(FeederPaint.BodyFoam(1)), swell = T(FeederPaint.HammerWater(1, 1, scarred)), burst = T(FeederPaint.HammerWater(2, 1, scarred)),
            wash = T(FeederPaint.HammerWash()), washBody = T(FeederPaint.BodyWash()), spray = T(FeederPaint.Spray(1)), spray2 = T(FeederPaint.Spray(2)), boil = T(FeederPaint.Boil(1)), boil2 = T(FeederPaint.Boil(2)), ripple = T(FeederPaint.Ripple()) };
    }
    public static void Main(string[] a)
    {
        Tex fin = T(FeederPaint.Fin());
        FArt n = Make(false, fin), s = Make(true, fin);
        FeederSheets.Render(n, s, a[0], "fnew");
        FeederBreach.Render(n, a[0], "fnew");
    }
}
