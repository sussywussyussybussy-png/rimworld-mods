using System;
public static class Sheets
{
    const float SR = 0.19f, SG = 0.29f, SB = 0.34f;    // the sea in the user's screenshots
    public static void Render(ArtSet n, ArtSet s, string dir, string tag, Action<Scene> tune)
    {
        // 1. both, fully out of the water, straight, 44 px per cell (x2 supersampled)
        {
            int ppc = 88; var cv = new Canvas(46 * ppc, 28 * ppc, SR, SG, SB);
            for (int k = 0; k < 2; k++)
            {
                var sc = new Scene { art = k == 0 ? n : s, cv = cv, ppc = ppc, ox = (11.5f + 23f * k) * ppc, oy = 3f * ppc };
                if (tune != null) tune(sc);
                sc.Whale(99f, true, 1f, 0f);
            }
            cv.Save(dir + "/" + tag + "_full.png", 2);
        }
        // 2. as seen in play: passing (only the head up), fighting (front half up, jaws open, body curving)
        {
            int ppc = 64; var cv = new Canvas(80 * ppc, 28 * ppc, SR, SG, SB);
            for (int k = 0; k < 4; k++)
            {
                var sc = new Scene { art = k < 2 ? n : s, cv = cv, ppc = ppc, ox = (10f + 20f * k) * ppc, oy = 4f * ppc, curve = k % 2 == 0 ? 0.6f : -0.8f, jaw = k % 2 == 0 ? 0f : 1f };
                if (tune != null) tune(sc);
                sc.Whale(k % 2 == 0 ? 6.2f : 11f, false, 1f, k == 3 ? 0.75f : 0f);
            }
            cv.Save(dir + "/" + tag + "_ingame.png", 2);
        }
        // 3. heads close up: closed, open; normal and scarred
        {
            int ppc = 200; var cv = new Canvas(40 * ppc, 10 * ppc, SR, SG, SB);
            for (int k = 0; k < 4; k++)
            {
                var sc = new Scene { art = k < 2 ? n : s, cv = cv, ppc = ppc, ox = (5f + 10f * k) * ppc, oy = 2.4f * ppc, jaw = k % 2 };
                if (tune != null) tune(sc);
                sc.Whale(99f, false, 1f, k == 3 ? 0.8f : 0f);
            }
            cv.Save(dir + "/" + tag + "_heads.png", 2);
        }
    }
}
public static class Closeups
{
    public static void Render(ArtSet n, ArtSet s, string dir, string tag, Action<Scene> tune)
    {
        for (int k = 0; k < 4; k++)
        {
            int ppc = 280; var cv = new Canvas(10 * ppc, 9 * ppc, 0.19f, 0.29f, 0.34f);
            var sc = new Scene { art = k < 2 ? n : s, cv = cv, ppc = ppc, ox = 5f * ppc, oy = 2.3f * ppc, jaw = k % 2 };
            if (tune != null) tune(sc);
            sc.Whale(99f, false, 1f, k == 3 ? 0.8f : 0f);
            cv.Save(dir + "/" + tag + "_head" + k + ".png", 2);
        }
        {
            int ppc = 200; var cv = new Canvas(12 * ppc, 9 * ppc, 0.19f, 0.29f, 0.34f);
            var sc = new Scene { art = n, cv = cv, ppc = ppc, ox = 6f * ppc, oy = -5.5f * ppc };
            if (tune != null) tune(sc);
            sc.Whale(99f, false, 1f, 0f);
            cv.Save(dir + "/" + tag + "_back.png", 2);
        }
    }
}
