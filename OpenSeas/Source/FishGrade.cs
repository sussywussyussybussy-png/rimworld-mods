// SPECIMENS: fish come in grades, and the grade shows.
//
// Every fish that is caught (the item) and every sea creature that swims (the pawn) is a specimen of one of
// seven grades: trash, poor, ordinary, good, excellent, prize, legendary. Most are ordinary. The grade is rolled
// once, when the fish is made or the creature first comes onto a map, and kept for good.
//
// THE LOOK. A grade other than ordinary comes with a look, and the look is painted onto the creature's own
// picture, so it keeps its shape whatever mod it is from:
//   trash       scarred (drab, with raw slashes across it) or sickly (a grey-green pallor, blotched)
//   poor        nicked (a couple of old cuts) or dull (washed out)
//   good        glossy (a little brighter)
//   excellent   vivid (its colours deepened)
//   prize       gilded (a gold cast) or sapphire (a blue-silver one)
//   legendary   pale (an albino, near white with a blush), rainbow (every hue along its length) or
//               blackened (near black with a cold sheen)
// The picture is copied once per look and repainted (Repaint), which can only be done on the main thread; a
// creature is drawn plain until its picture is ready, a frame or two later. Pictures wider than 512 are
// repainted at 512.
//
// THE ITEM (CompFishGrade, put on every fish at startup by Attach, sashimi excepted). The grade and look are in
// its label and what it says when selected. Fish stack only with the same grade and look. Its price follows
// its grade (ValueFactor), and a dish is judged a step finer or poorer for what went into it (Dishes.Judge
// asks MeanGrade). On the ground the repainted picture is printed over the plain one; carried, or as an icon,
// it is still shown plain.
//
// THE CREATURE (Hediff_FishGrade, OS_FishGrade; given in Spawn_Post to an animal that lives in the sea). The
// stages of the hediff carry what the grade does: how much meat, what it is worth, how hard it is to hurt.
// An ordinary one shows nothing in the health tab. The look is drawn on the live animal and on its corpse.
//
// Swimming fish (FishSwim.cs) are specimens too, and what is butchered from one has its grade and look.
//
// FISHER'S EYE (FisherEye.cs; fisher, in RollOnce): the Animals skill of whoever lands a fish moves its roll.
//
// In the Devil Whale's wake (Leviathan.cs, THE WAKE) each fish is rolled twice and the better grade kept.
//
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class FishGrade
    {
        public const int Trash = 0, Poor = 1, Ordinary = 2, Good = 3, Excellent = 4, Prize = 5, Legendary = 6;
        public const int Plain = 0, Scarred = 1, Sickly = 2, Nicked = 3, Dull = 4, Glossy = 5, Vivid = 6, Gilded = 7, Sapphire = 8, Pale = 9, Rainbow = 10, Blackened = 11;
        public const int Looks = 12;
        public const string HediffName = "OS_FishGrade";

        static readonly string[] gradeNames = { "trash", "poor", "ordinary", "good", "excellent", "prize", "legendary" };
        static readonly string[] lookNames = { "", "scarred", "sickly", "nicked", "dull", "glossy", "vivid", "gilded", "sapphire", "pale", "rainbow", "blackened" };
        static readonly float[] values = { 0.4f, 0.7f, 1f, 1.25f, 1.6f, 2.2f, 4f };

        public static string GradeLabel(int g) { return gradeNames[Mathf.Clamp(g, 0, 6)]; }
        public static string LookLabel(int look) { return look <= 0 || look >= Looks ? "" : lookNames[look]; }
        public static float ValueFactor(int g) { return values[Mathf.Clamp(g, 0, 6)]; }

        // "legendary, rainbow", or nothing for an ordinary plain one.
        public static string Words(int grade, int look)
        {
            if (grade == Ordinary && look == Plain) return "";
            string l = LookLabel(look);
            return GradeLabel(grade) + (l.Length == 0 ? "" : ", " + l);
        }

        // One fish in a hundred is legendary; most are ordinary.
        public static int RollGrade()
        {
            int g = RollOnce();
            if (LeviathanSea.AnyWake()) g = Math.Max(g, RollOnce());       // in the Devil Whale's wake: the better of two
            return g;
        }

        // FISHER'S EYE (FisherEye.cs): whoever is landing the fish being made now, or null.
        public static Pawn fisher;

        static int RollOnce()
        {
            float r = Rand.Value;
            float k = 0f;
            try
            {
                if (fisher != null && fisher.skills != null)
                {
                    SkillRecord sk = fisher.skills.GetSkill(SkillDefOf.Animals);
                    if (sk != null && !sk.TotallyDisabled) k = Mathf.Clamp01(sk.Level / 20f);
                }
            }
            catch (Exception) { k = 0f; }
            if (k > 0f)
            {
                // from the top down: more legendary and prize fish; from the bottom up: less trash and fewer poor
                float legendary = 0.01f * (1f + 0.5f * k), prize = 0.04f * (1f + k);
                float trash = 0.06f * (1f - 0.8f * k), poor = 0.16f * (1f - 0.4f * k);
                if (r < trash) return Trash;
                if (r < trash + poor) return Poor;
                if (r >= 1f - legendary) return Legendary;
                if (r >= 1f - legendary - prize) return Prize;
                if (r >= 1f - legendary - prize - 0.09f) return Excellent;
                if (r >= 1f - legendary - prize - 0.29f) return Good;
                return Ordinary;
            }
            if (r < 0.06f) return Trash;
            if (r < 0.22f) return Poor;
            if (r < 0.66f) return Ordinary;
            if (r < 0.86f) return Good;
            if (r < 0.95f) return Excellent;
            if (r < 0.99f) return Prize;
            return Legendary;
        }

        public static int RollLook(int grade)
        {
            switch (grade)
            {
                case Trash: return Rand.Chance(0.65f) ? Scarred : Sickly;
                case Poor: return Rand.Chance(0.55f) ? Nicked : Dull;
                case Good: return Glossy;
                case Excellent: return Vivid;
                case Prize: return Rand.Chance(0.5f) ? Gilded : Sapphire;
                case Legendary: { float r = Rand.Value; return r < 0.4f ? Pale : r < 0.75f ? Rainbow : Blackened; }
            }
            return Plain;
        }

        // ---- startup

        public static void Patch(Harmony h, List<string> notes)
        {
            // (the grades are attached to the fish in FishGradeSetup below, once the game's defs exist: this method
            // runs from the mod's constructor, long before that, and must not wake FishTiers, which would then
            // count no fish at all and keep that answer)
            try
            {
                MethodInfo spawn = AccessTools.Method(typeof(Pawn), "SpawnSetup");
                if (spawn != null) { h.Patch(spawn, null, new HarmonyMethod(typeof(FishGrade), "Spawn_Post")); notes.Add("specimens: sea creatures come in grades"); }
                else notes.Add("specimens: sea creatures NOT graded (game changed)");
            }
            catch (Exception e) { notes.Add("specimens: sea creatures NOT graded: " + e.Message); }
            int parts = 0;
            var types = new List<Type>(GenTypes.AllSubclasses(typeof(PawnRenderNodeWorker)));
            types.Add(typeof(PawnRenderNodeWorker));
            foreach (Type t in types)
            {
                MethodInfo m = t.GetMethod("GetMaterial", BindingFlags.Instance | BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.DeclaredOnly);
                if (m == null || m.IsAbstract) continue;
                try { h.Patch(m, null, new HarmonyMethod(typeof(FishGrade), "Part_Post") { priority = Priority.Low }); parts++; } catch { }
            }
            notes.Add("specimens: a creature's grade shows on it (" + parts + " kinds of pawn parts)");
        }

        // Every fish gets the comp that holds its grade. Sashimi is cut from a great creature and has none.
        public static int Attach()
        {
            int n = 0;
            List<ThingDef> fish = FishTiers.AllFish;
            for (int i = 0; i < fish.Count; i++)
            {
                ThingDef d = fish[i];
                if (d == null || FishTiers.IsSashimi(d)) continue;
                if (d.thingClass == null || !typeof(ThingWithComps).IsAssignableFrom(d.thingClass)) continue;
                if (d.comps == null) d.comps = new List<CompProperties>();
                bool has = false;
                for (int k = 0; k < d.comps.Count; k++) if (d.comps[k] is CompProperties_FishGrade) { has = true; break; }
                if (has) continue;
                d.comps.Add(new CompProperties_FishGrade());
                n++;
            }
            return n;
        }

        // ---- the creature

        static HediffDef hediffDef;
        static bool hediffAsked;

        public static HediffDef Def
        {
            get
            {
                if (!hediffAsked) { hediffAsked = true; hediffDef = DefDatabase<HediffDef>.GetNamedSilentFail(HediffName); }
                return hediffDef;
            }
        }

        public static Hediff_FishGrade Of(Pawn p)
        {
            if (p == null || p.health == null || p.health.hediffSet == null || Def == null) return null;
            return p.health.hediffSet.GetFirstHediffOfDef(Def) as Hediff_FishGrade;
        }

        // Which creatures are specimens: animals that live in the sea, the great ones of this mod excepted.
        public static bool Graded(Pawn p)
        {
            if (p == null || p.RaceProps == null || !p.RaceProps.Animal) return false;
            if (p.def.defName != null && p.def.defName.StartsWith("OS_") && p.RaceProps.baseBodySize > 8f) return false;
            return SeaCreatures.IsAquatic(p);
        }

        static void Spawn_Post(Pawn __instance, bool respawningAfterLoad)
        {
            try
            {
                if (respawningAfterLoad || !Graded(__instance) || Def == null || Of(__instance) != null) return;
                int grade = RollGrade();
                Give(__instance, grade, RollLook(grade));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] grading a sea creature: " + e, 81223492); }
        }

        public static void Give(Pawn p, int grade, int look)
        {
            if (p == null || Def == null || Of(p) != null) return;
            Hediff_FishGrade h = HediffMaker.MakeHediff(Def, p) as Hediff_FishGrade;
            if (h == null) return;
            h.look = look;
            h.Severity = 0.05f + Mathf.Clamp(grade, 0, 6) * 0.1f;
            p.health.AddHediff(h);
        }

        // ---- the look, on a creature. Pawns are prepared for drawing on worker threads, so a worker only looks up
        // what is known (lookOf) and what is made (mats); the rest is done in MainThread.

        static readonly object gate = new object();
        static readonly Dictionary<int, int> lookOf = new Dictionary<int, int>();
        static readonly Dictionary<Material, Material>[] mats = NewMats();
        static readonly List<Material> pendingMat = new List<Material>();
        static readonly List<int> pendingLook = new List<int>();

        static Dictionary<Material, Material>[] NewMats()
        {
            var a = new Dictionary<Material, Material>[Looks];
            for (int i = 0; i < Looks; i++) a[i] = new Dictionary<Material, Material>();
            return a;
        }

        public static void Note(Pawn p, int look)
        {
            if (p == null) return;
            lock (gate)
            {
                if (look <= Plain || look >= Looks) lookOf.Remove(p.thingIDNumber);
                else lookOf[p.thingIDNumber] = look;
            }
        }

        static void Part_Post(PawnDrawParms __1, ref Material __result)
        {
            try
            {
                Pawn p = __1.pawn;
                if (__result == null || p == null) return;
                // a swimming fish (FishSwim.cs) wears the fish's own picture in place of the kind's plain one
                if (p is FishPawn && (object)__result == (object)FishSwim.Placeholder)
                {
                    Material fishMat = FishSwim.Base(p.thingIDNumber);
                    if (fishMat != null) __result = fishMat;
                }
                int look;
                lock (gate)
                {
                    if (lookOf.Count == 0 || !lookOf.TryGetValue(p.thingIDNumber, out look)) return;
                    Material v;
                    if (mats[look].TryGetValue(__result, out v)) { __result = v; return; }
                    for (int i = 0; i < pendingMat.Count; i++) if (pendingMat[i] == __result && pendingLook[i] == look) return;
                    pendingMat.Add(__result); pendingLook.Add(look);
                }
            }
            catch { }
        }

        // Called every frame from the main thread: repaint what was asked for, two pictures a frame at most.
        public static void MainThread()
        {
            for (int n = 0; n < 2; n++)
            {
                Material m; int look;
                lock (gate)
                {
                    if (pendingMat.Count == 0) return;
                    m = pendingMat[0]; look = pendingLook[0];
                    pendingMat.RemoveAt(0); pendingLook.RemoveAt(0);
                }
                Material v = Make(m, look);
                lock (gate) { mats[look][m] = v; }
            }
        }

        // For what is drawn on the main thread already (a fish lying on the ground): the repainted material at once.
        public static Material VariantNow(Material m, int look)
        {
            if (m == null || look <= Plain || look >= Looks) return m;
            Material v;
            lock (gate) { if (mats[look].TryGetValue(m, out v)) return v; }
            v = Make(m, look);
            lock (gate) { mats[look][m] = v; }
            return v;
        }

        static Material Make(Material m, int look)
        {
            try
            {
                Texture2D tex = m.mainTexture as Texture2D;
                if (tex == null) return m;
                Texture2D painted = Repaint(tex, look);
                if (painted == null) return m;
                var req = new MaterialRequest(painted, m.shader, m.color);
                return MaterialPool.MatFrom(req);
            }
            catch (Exception e)
            {
                Log.ErrorOnce("[Open Seas] repainting a specimen: " + e, 81223493);
                return m;
            }
        }

        // ---- the paint

        const int MaxSide = 512;

        static Texture2D Repaint(Texture2D src, int look)
        {
            int w = src.width, h = src.height;
            if (w <= 0 || h <= 0) return null;
            int big = Mathf.Max(w, h);
            if (big > MaxSide) { w = Mathf.Max(1, w * MaxSide / big); h = Mathf.Max(1, h * MaxSide / big); }
            RenderTexture rt = RenderTexture.GetTemporary(w, h, 0, RenderTextureFormat.ARGB32);
            RenderTexture was = RenderTexture.active;
            Texture2D copy;
            try
            {
                Graphics.Blit(src, rt);
                RenderTexture.active = rt;
                copy = new Texture2D(w, h, TextureFormat.RGBA32, false);
                copy.ReadPixels(new Rect(0f, 0f, w, h), 0, 0);
            }
            finally
            {
                RenderTexture.active = was;
                RenderTexture.ReleaseTemporary(rt);
            }
            Color32[] px = copy.GetPixels32();
            int seed = look * 7919;
            string name = src.name ?? "";
            for (int i = 0; i < name.Length; i++) seed = unchecked(seed * 31 + name[i]);
            var rng = new System.Random(seed);
            for (int y = 0; y < h; y++)
                for (int x = 0; x < w; x++)
                {
                    int at = y * w + x;
                    Color32 c = px[at];
                    if (c.a == 0) continue;
                    Color o = Tone(new Color(c.r / 255f, c.g / 255f, c.b / 255f), look, x / (float)w, y / (float)h);
                    px[at] = new Color32((byte)(Mathf.Clamp01(o.r) * 255f), (byte)(Mathf.Clamp01(o.g) * 255f), (byte)(Mathf.Clamp01(o.b) * 255f), c.a);
                }
            if (look == Scarred) Slashes(px, w, h, rng, 5);
            if (look == Nicked) Slashes(px, w, h, rng, 2);
            if (look == Sickly) Blotches(px, w, h, rng, 9, new Color(0.36f, 0.4f, 0.22f), 0.55f);
            if (look == Blackened) Blotches(px, w, h, rng, 6, new Color(0.2f, 0.3f, 0.45f), 0.3f);
            if (look == Pale) Blotches(px, w, h, rng, 4, new Color(1f, 0.78f, 0.8f), 0.35f);
            copy.SetPixels32(px);
            copy.wrapMode = TextureWrapMode.Clamp;
            copy.filterMode = src.filterMode;
            copy.name = name + "_" + lookNames[look];
            copy.Apply(true, false);
            return copy;
        }

        static float Lum(Color c) { return c.r * 0.3f + c.g * 0.59f + c.b * 0.11f; }

        static Color Sat(Color c, float by)
        {
            float l = Lum(c);
            return new Color(l + (c.r - l) * by, l + (c.g - l) * by, l + (c.b - l) * by);
        }

        // One pixel's colour under a look. u runs along the picture, v up it.
        static Color Tone(Color c, int look, float u, float v)
        {
            float l = Lum(c);
            switch (look)
            {
                case Scarred: return Sat(c, 0.6f) * 0.86f;
                case Sickly: return Color.Lerp(Sat(c, 0.45f), new Color(0.55f, 0.62f, 0.45f) * (0.4f + l), 0.45f);
                case Nicked: return Sat(c, 0.85f) * 0.95f;
                case Dull: return Color.Lerp(Sat(c, 0.4f), new Color(0.5f, 0.5f, 0.5f), 0.15f);
                case Glossy: return Sat(c, 1.15f) * 1.08f + new Color(0.02f, 0.02f, 0.02f);
                case Vivid: return Sat(c, 1.55f) * 1.04f;
                case Gilded: return Color.Lerp(c, new Color(1f, 0.8f, 0.28f) * (0.35f + l * 1.05f), 0.62f);
                case Sapphire: return Color.Lerp(c, new Color(0.45f, 0.68f, 1f) * (0.35f + l * 1.05f), 0.62f);
                case Pale: return Color.Lerp(Sat(c, 0.25f), new Color(1f, 0.96f, 0.94f), 0.68f);
                case Rainbow:
                {
                    float hue = Mathf.Repeat(u * 1.15f + v * 0.35f, 1f);
                    Color bow = Color.HSVToRGB(hue, 0.72f, Mathf.Clamp01(0.3f + l * 0.95f));
                    return Color.Lerp(c, bow, 0.68f);
                }
                case Blackened:
                {
                    Color dark = c * 0.2f;
                    float shine = Mathf.Clamp01((l - 0.6f) * 2.5f);
                    return dark + new Color(0.1f, 0.16f, 0.24f) * shine;
                }
            }
            return c;
        }

        // Raw slashes across the body: a dark line with a paler lip, only where the creature is.
        static void Slashes(Color32[] px, int w, int h, System.Random rng, int count)
        {
            int made = 0;
            for (int tries = 0; tries < count * 30 && made < count; tries++)
            {
                int x0 = rng.Next(w), y0 = rng.Next(h);
                if (px[y0 * w + x0].a < 120) continue;
                made++;
                double ang = rng.NextDouble() * Math.PI;
                float dx = (float)Math.Cos(ang), dy = (float)Math.Sin(ang);
                int len = (int)(Mathf.Max(w, h) * (0.08f + (float)rng.NextDouble() * 0.12f));
                int thick = Mathf.Max(1, Mathf.Max(w, h) / 110);
                for (int s = -len / 2; s <= len / 2; s++)
                {
                    float taper = 1f - Mathf.Abs(s) / (len / 2f + 1f);
                    int t = Mathf.Max(1, Mathf.RoundToInt(thick * (0.4f + taper)));
                    for (int k = -t - 1; k <= t + 1; k++)
                    {
                        int x = Mathf.RoundToInt(x0 + dx * s - dy * k), y = Mathf.RoundToInt(y0 + dy * s + dx * k);
                        if (x < 0 || y < 0 || x >= w || y >= h) continue;
                        int at = y * w + x;
                        Color32 c = px[at];
                        if (c.a < 60) continue;
                        bool lip = Mathf.Abs(k) > t;
                        Color32 to = lip ? new Color32(214, 176, 168, c.a) : new Color32(96, 28, 30, c.a);
                        float mix = lip ? 0.4f : 0.82f;
                        px[at] = new Color32((byte)Mathf.Lerp(c.r, to.r, mix), (byte)Mathf.Lerp(c.g, to.g, mix), (byte)Mathf.Lerp(c.b, to.b, mix), c.a);
                    }
                }
            }
        }

        // Soft patches of another colour, only where the creature is.
        static void Blotches(Color32[] px, int w, int h, System.Random rng, int count, Color tint, float strength)
        {
            int made = 0;
            for (int tries = 0; tries < count * 30 && made < count; tries++)
            {
                int x0 = rng.Next(w), y0 = rng.Next(h);
                if (px[y0 * w + x0].a < 120) continue;
                made++;
                int r = Mathf.Max(2, (int)(Mathf.Max(w, h) * (0.03f + (float)rng.NextDouble() * 0.06f)));
                for (int y = Mathf.Max(0, y0 - r); y <= Mathf.Min(h - 1, y0 + r); y++)
                    for (int x = Mathf.Max(0, x0 - r); x <= Mathf.Min(w - 1, x0 + r); x++)
                    {
                        float d = Mathf.Sqrt((x - x0) * (x - x0) + (y - y0) * (y - y0)) / r;
                        if (d >= 1f) continue;
                        int at = y * w + x;
                        Color32 c = px[at];
                        if (c.a < 60) continue;
                        float mix = (1f - d * d) * strength;
                        px[at] = new Color32((byte)Mathf.Lerp(c.r, tint.r * 255f, mix), (byte)Mathf.Lerp(c.g, tint.g * 255f, mix), (byte)Mathf.Lerp(c.b, tint.b * 255f, mix), c.a);
                    }
            }
        }

        // ---- for the kitchen: the mean grade of the fish among these ingredients (ordinary if none carries one).
        public static float MeanGrade(List<Thing> ingredients)
        {
            float sum = 0f, weight = 0f;
            if (ingredients != null)
                for (int i = 0; i < ingredients.Count; i++)
                {
                    Thing t = ingredients[i];
                    CompFishGrade g = t == null ? null : t.TryGetComp<CompFishGrade>();
                    if (g == null) continue;
                    float w = Mathf.Max(1, t.stackCount);
                    sum += g.grade * w; weight += w;
                }
            return weight <= 0f ? Ordinary : sum / weight;
        }
    }

    public class CompProperties_FishGrade : CompProperties
    {
        public CompProperties_FishGrade() { compClass = typeof(CompFishGrade); }
    }

    public class CompFishGrade : ThingComp
    {
        public int grade = FishGrade.Ordinary;
        public int look = FishGrade.Plain;
        public string caughtBy;         // THE TROPHY BOARD: who landed a legendary one (FisherEye.cs), or null
        public bool fattened;           // FAT FISH (SushiBar.cs): a week in a fed tank has put a grade on it already

        // What the next fish made is to be, for fish cut from a creature that had a grade of its own; -1 for a roll.
        public static int nextGrade = -1, nextLook = -1;

        // THE SLICK (Leviathan.cs): a fish newly made and first set down in today's slick is a grade finer.
        bool fresh;
        public override void PostSpawnSetup(bool respawningAfterLoad)
        {
            base.PostSpawnSetup(respawningAfterLoad);
            if (!fresh) return;
            fresh = false;
            try
            {
                if (respawningAfterLoad || grade >= FishGrade.Legendary || parent == null || !parent.Spawned) return;
                if (!LeviathanSea.SlickAt(parent.Map, parent.Position)) return;
                grade++;
                look = FishGrade.RollLook(grade);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fish out of the slick: " + e, 81223613); }
        }

        public override void PostPostMake()
        {
            base.PostPostMake();
            fresh = nextGrade < 0;
            if (nextGrade >= 0) { grade = nextGrade; look = nextLook >= 0 ? nextLook : FishGrade.RollLook(grade); return; }
            grade = FishGrade.RollGrade();
            look = FishGrade.RollLook(grade);
        }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref grade, "osGrade", FishGrade.Ordinary);
            Scribe_Values.Look(ref look, "osLook", FishGrade.Plain);
            Scribe_Values.Look(ref caughtBy, "osCaughtBy");
            Scribe_Values.Look(ref fattened, "osFattened");
        }

        public override string TransformLabel(string label)
        {
            string words = FishGrade.Words(grade, look);
            return words.Length == 0 ? label : label + " (" + words + ")";
        }

        public override bool AllowStackWith(Thing other)
        {
            CompFishGrade o = other == null ? null : other.TryGetComp<CompFishGrade>();
            return o != null && o.grade == grade && o.look == look && o.fattened == fattened && (o.caughtBy ?? "") == (caughtBy ?? "");
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompFishGrade o = piece == null ? null : piece.TryGetComp<CompFishGrade>();
            if (o != null) { o.grade = grade; o.look = look; o.fresh = false; o.caughtBy = caughtBy; o.fattened = fattened; }
        }

        public override float GetStatFactor(StatDef stat)
        {
            return stat == StatDefOf.MarketValue ? FishGrade.ValueFactor(grade) : 1f;
        }

        public override string CompInspectStringExtra()
        {
            string words = FishGrade.Words(grade, look);
            if (words.Length == 0) return fattened ? "An ordinary specimen, fattened in the tank." : "An ordinary specimen.";
            return "A " + words + " specimen: worth " + FishGrade.ValueFactor(grade).ToStringPercent() + " of the usual"
                + (grade >= FishGrade.Prize ? ", and a dish of it is judged finer." : grade <= FishGrade.Trash ? ", and a dish of it is judged poorer." : ".")
                + (fattened ? " Fattened in the tank." : "");
        }

        // RESCUE THE CATCH (ColdChain.cs): a live fish out of its tank can be sent back with one click.
        static Texture2D rescueIcon;
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            bool show = false;
            try { show = Alert_ColdChain.OutOfWater(parent); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] rescue the catch: " + e, 81223655); }
            if (!show) yield break;
            if (rescueIcon == null) rescueIcon = ContentFinder<Texture2D>.Get("OpenSeas/Cooking/FishTank", false) ?? BaseContent.BadTex;
            yield return new Command_Action
            {
                defaultLabel = "Back in the tank",
                defaultDesc = "Send the nearest colonist who can haul to carry this live fish to the nearest tank with room, or to an ice box if no tank has any. A live fish out of the water stops being live within the hour.",
                icon = rescueIcon,
                action = delegate { Alert_ColdChain.Rescue(parent); }
            };
        }

        // Lying on the ground, the repainted picture goes over the plain one.
        public override void PostPrintOnto(SectionLayer layer)
        {
            base.PostPrintOnto(layer);
            if (look <= FishGrade.Plain) return;
            try
            {
                Graphic g = parent.Graphic;
                if (g == null) return;
                Material m = g.MatSingleFor(parent);
                Material v = FishGrade.VariantNow(m, look);
                if (v == null || v == m) return;
                Vector3 c = parent.TrueCenter();
                c.y += 0.004f;
                Printer_Plane.PrintPlane(layer, c, g.drawSize, v, 0f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] printing a specimen: " + e, 81223494); }
        }
    }

    // The grade of a sea creature. Its severity is its grade (0.05 trash to 0.65 legendary); the stages are in the def.
    public class Hediff_FishGrade : Hediff
    {
        public int look;

        public int Grade { get { return Mathf.Clamp((int)(Severity * 10f), 0, 6); } }

        public override string LabelInBrackets
        {
            get
            {
                string b = base.LabelInBrackets;
                string l = FishGrade.LookLabel(look);
                if (l.Length == 0) return b;
                return b.NullOrEmpty() ? l : b + ", " + l;
            }
        }

        public override void PostAdd(DamageInfo? dinfo)
        {
            base.PostAdd(dinfo);
            FishGrade.Note(pawn, look);
        }

        public override void PostRemoved()
        {
            base.PostRemoved();
            FishGrade.Note(pawn, FishGrade.Plain);
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref look, "osLook", 0);
            if (Scribe.mode == LoadSaveMode.PostLoadInit) FishGrade.Note(pawn, look);
        }
    }

    // Run by the game when every def has been loaded: only then can the fish be counted and given their grades.
    [StaticConstructorOnStartup]
    public static class FishGradeSetup
    {
        static FishGradeSetup()
        {
            try { Log.Message("[Open Seas] specimens: " + FishGrade.Attach() + " kinds of fish come in grades."); }
            catch (Exception e) { Log.Error("[Open Seas] specimens: fish NOT graded: " + e); }
            try { HouseLabel.Attach(); }
            catch (Exception e) { Log.Error("[Open Seas] house label: bottles NOT labelled: " + e); }
        }
    }
}
