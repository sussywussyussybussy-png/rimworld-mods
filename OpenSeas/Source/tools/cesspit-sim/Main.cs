// Runs one cesspit layout offline and draws it:  sim.exe <key> <seed> <size> <out.png> <defsDir...>
using System;
using System.Collections.Generic;
using System.Drawing;
using System.IO;
using System.Linq;
using System.Text.RegularExpressions;
using Verse;
using RimWorld;
using OpenSeas;

public static class Program
{
    public static int Overwrites;
    static Dictionary<string, string> gensteps = new Dictionary<string, string>();

    static void LoadDefs(string dir)
    {
        // (round 384) CesspitDive.cs makes some pit terrains in code (Clone("Mud", "OS_PitBrine", ...)), not in XML: without
        // them a layout's G_T("OS_PitBrine", p.lo) fell back to its own drift-low terrain and read the shingle as brine
        if (dir.EndsWith(".cs"))
        {
            if (File.Exists(dir))
            {
                string src = File.ReadAllText(dir);
                foreach (Match m in Regex.Matches(src, "Clone\\(\"\\w+\", \"(\\w+)\"")) DefDatabase<TerrainDef>.Add(m.Groups[1].Value);
                // (round 425) and those named by a constant (Clone("Gravel", Abyss, ...), Abyss = "OS_PitAbyss"): without them
                // G_T("OS_PitAbyss", p.lo) fell back to the drift-low terrain, and the sulphur springs' throats read as basin
                foreach (Match m in Regex.Matches(src, "Clone\\(\"\\w+\", ([A-Za-z_]\\w*),"))
                {
                    Match c = Regex.Match(src, "\\b" + m.Groups[1].Value + " = \"(\\w+)\"");
                    if (c.Success) DefDatabase<TerrainDef>.Add(c.Groups[1].Value);
                }
            }
            return;
        }
        foreach (string f in Directory.GetFiles(dir, "*.xml", SearchOption.AllDirectories))
        {
            string t = File.ReadAllText(f);
            foreach (Match m in Regex.Matches(t, @"<ThingDef\b[^>]*>(.*?)</ThingDef>", RegexOptions.Singleline))
            {
                Match dn = Regex.Match(m.Groups[1].Value, @"<defName>(\w+)</defName>");
                if (!dn.Success) continue;
                ThingDef d = DefDatabase<ThingDef>.Add(dn.Groups[1].Value);
                Match sz = Regex.Match(m.Groups[1].Value, @"<size>\((\d+),\s*(\d+)\)</size>");
                if (sz.Success) d.size = new IntVec2(int.Parse(sz.Groups[1].Value), int.Parse(sz.Groups[2].Value));
                Match pa = Regex.Match(m.Groups[1].Value, @"<passability>(\w+)</passability>");
                if (pa.Success) d.passability = (Traversability)Enum.Parse(typeof(Traversability), pa.Groups[1].Value);
                if (m.Value.Contains("PlantBase")) d.passability = Traversability.PassThroughOnly;
            }
            foreach (Match m in Regex.Matches(t, @"<TerrainDef\b[^>]*>.*?<defName>(\w+)</defName>", RegexOptions.Singleline)) DefDatabase<TerrainDef>.Add(m.Groups[1].Value);
            foreach (Match m in Regex.Matches(t, @"<GenStepDef>\s*<defName>(\w+)</defName>(.*?)</GenStepDef>", RegexOptions.Singleline)) gensteps[m.Groups[1].Value] = m.Groups[2].Value;
        }
    }
    static string Tag(string g, string tag) { Match m = Regex.Match(g, "<" + tag + ">([^<]*)</" + tag + ">"); return m.Success ? m.Groups[1].Value : null; }

    public static int Main(string[] a)
    {
        string key = a[0]; int seed = int.Parse(a[1]); int size = int.Parse(a[2]); string outp = a[3];
        for (int i = 4; i < a.Length; i++) LoadDefs(a[i]);
        foreach (string n in new[] { "Wall", "Column", "BookcaseSmall", "WoodLog", "Filth_RubbleRock" }) DefDatabase<ThingDef>.Add(n);
        ThingDefOf.Wall = DefDatabase<ThingDef>.Add("Wall");
        DefDatabase<ThingDef>.Add("Filth_RubbleRock").passability = Traversability.Standable;
        TerrainDefOf.Soil = DefDatabase<TerrainDef>.Add("Soil");
        string g = null;
        foreach (var kv in gensteps) if (kv.Key.EndsWith("_" + key)) g = kv.Value;
        if (g == null && a.Length > 0) { string alt = Environment.GetEnvironmentVariable("GENSTEP"); if (alt != null && gensteps.ContainsKey(alt)) g = gensteps[alt]; }
        if (g == null) { Console.Error.WriteLine("no genstep for " + key); g = ""; }
        Rand.r = new Random(seed);
        Map map = new Map(size, size);
        Func<string, TerrainDef> T = n => n == null ? null : DefDatabase<TerrainDef>.Add(n);
        TerrainDef main = T(Tag(g, "floor") ?? "Silt"), hi = T(Tag(g, "driftHigh")) ?? main, lo = T(Tag(g, "driftLow")) ?? main;
        string rockName = Tag(g, "rock") ?? "Limestone";
        ThingDef rock = DefDatabase<ThingDef>.Add(rockName); rock.rock = true;
        ThingDef stuff = DefDatabase<ThingDef>.Add("Blocks" + rockName);
        string spire = Tag(g, "spireRock");
        PitPlan p = new PitPlan { map = map, mid = map.Center, W = size, H = size, main = main, hi = hi, lo = lo, rock = rock, stuff = stuff, spire = spire == null ? null : DefDatabase<ThingDef>.Add(spire) };
        if (p.spire != null) p.spire.rock = true;
        p.pool = Tag(g, "poolFloor") == null ? null : T(Tag(g, "poolFloor"));
        foreach (IntVec3 c in map.AllCells) map.terrainGrid.SetTerrain(c, main);
        bool laid = PitLayouts.Lay(p, key);
        int before = map.things.Count(t => t.def.passability == Traversability.Impassable);
        // what the generator does after: the random features, the hole cleared, every open part joined to the middle
        int feats = int.Parse(Tag(g, "features") ?? "0"); if (Environment.GetEnvironmentVariable("SIM_NOFEAT") == "1") feats = 0;
        string feat = Tag(g, "feature");
        int slotsUsed = 0;
        if (feat != null && feats > 0) { ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(feat); if (fd != null) foreach (IntVec3 s in p.slots) { if (slotsUsed >= feats) break; if (s.Standable(map) && s.GetEdifice(map) == null) { GenSpawn.Spawn(fd, s, map); slotsUsed++; } } }
        foreach (IntVec3 c in GenRadial.RadialCellsAround(map.Center, 5.9f, true)) { Building b = c.GetEdifice(map); if (b != null) map.Remove(b); map.terrainGrid.SetTerrain(c, lo); }
        int pre = map.things.Count;
        var lostCells = Lost(map, p);
        var snapshot = new HashSet<Thing>(map.things);
        PitLayouts.Connect(p);
        var cut = snapshot.Where(t => !t.Spawned).ToList();
        Draw(map, p, outp, cut, key);
        var counts = map.things.GroupBy(t => t.def.defName).OrderByDescending(x => x.Count()).Select(x => x.Key.Replace("OS_PitFeature_", "") + "=" + x.Count());
        Console.WriteLine(key + " laid=" + laid + " slots=" + p.slots.Count + " randomFeatures=" + feats + " overwrites=" + Overwrites + " connectCut=" + cut.Count);
        Console.WriteLine("  " + string.Join(" ", counts));
        if (lostCells.Count > 0) Console.WriteLine("  SHUT IN: " + lostCells.Count + " cells, e.g. " + string.Join(" ", lostCells.Take(8).Select(c => (c.x - p.mid.x) + "," + (c.z - p.mid.z))) + " (from the middle)");
        var miss = DefDatabase<ThingDef>.missing.Where(n => n != null).ToList();
        if (miss.Count > 0) Console.WriteLine("  MISSING DEFS: " + string.Join(", ", miss));
        return 0;
    }

    static List<IntVec3> Lost(Map map, PitPlan p)
    {
        int w = map.Size.x, h = map.Size.z; bool[] seen = new bool[w * h]; var q = new Queue<IntVec3>(); q.Enqueue(p.mid); seen[map.Index(p.mid)] = true;
        while (q.Count > 0) { IntVec3 c = q.Dequeue(); foreach (IntVec3 d in GenAdj.CardinalDirections) { IntVec3 n = c + d; if (!n.InBounds(map) || seen[map.Index(n)] || !n.Standable(map)) continue; seen[map.Index(n)] = true; q.Enqueue(n); } }
        var lost = new List<IntVec3>();
        foreach (IntVec3 c in map.AllCells) if (p.In(c) && c.Standable(map) && !seen[map.Index(c)]) lost.Add(c);
        return lost;
    }

    static Color Hash(string s, int lo, int hi)
    {
        int h = 17; foreach (char ch in s) h = h * 31 + ch;
        Random r = new Random(h);
        return Color.FromArgb(r.Next(lo, hi), r.Next(lo, hi), r.Next(lo, hi));
    }

    static void Draw(Map map, PitPlan p, string outp, List<Thing> cut, string key)
    {
        int S = 4, W = map.Size.x, H = map.Size.z, legendW = 260;
        using (Bitmap bm = new Bitmap(W * S + legendW, Math.Max(H * S, 300)))
        using (Graphics gr = Graphics.FromImage(bm))
        {
            gr.Clear(Color.FromArgb(30, 30, 34));
            var terrCol = new Dictionary<TerrainDef, Color>();
            if (p.main != null) terrCol[p.main] = Color.FromArgb(196, 186, 160);
            if (p.hi != null && !terrCol.ContainsKey(p.hi)) terrCol[p.hi] = Color.FromArgb(232, 226, 206);
            if (p.lo != null && !terrCol.ContainsKey(p.lo)) terrCol[p.lo] = Color.FromArgb(120, 112, 100);
            if (p.pool != null && !terrCol.ContainsKey(p.pool)) terrCol[p.pool] = Color.FromArgb(80, 130, 170);
            for (int z = 0; z < H; z++)
                for (int x = 0; x < W; x++)
                {
                    TerrainDef t = map.terrainGrid.grid[z * W + x];
                    Color c;
                    if (t == null) c = Color.Black;
                    else if (!terrCol.TryGetValue(t, out c)) { c = Hash(t.defName, 120, 220); terrCol[t] = c; }
                    using (var b = new SolidBrush(c)) gr.FillRectangle(b, x * S, (H - 1 - z) * S, S, S);
                }
            var featCol = new Dictionary<string, Color>();
            var featCount = new Dictionary<string, int>();
            foreach (Thing t in map.things)
            {
                string n = t.def.defName;
                Color c;
                if (n == "Wall") c = Color.FromArgb(60, 58, 70);
                else if (t.def.rock) c = Color.FromArgb(48, 36, 30);
                else if (n == "Column") c = Color.FromArgb(150, 150, 160);
                else { if (!featCol.TryGetValue(n, out c)) { c = Hash(n, 30, 255); featCol[n] = c; featCount[n] = 0; } featCount[n]++; }
                CellRect r = t.OccupiedRect();
                using (var b = new SolidBrush(c)) gr.FillRectangle(b, r.minX * S, (H - 1 - r.maxZ) * S, r.Width * S, r.Height * S);
                if (featCol.ContainsKey(n)) using (var pen = new Pen(Color.Black, 1)) gr.DrawRectangle(pen, r.minX * S, (H - 1 - r.maxZ) * S, r.Width * S - 1, r.Height * S - 1);
            }
            foreach (Thing t in cut) using (var pen = new Pen(Color.Red, 1)) gr.DrawRectangle(pen, t.Position.x * S, (H - 1 - t.Position.z) * S, S - 1, S - 1);
            using (var pen = new Pen(Color.Yellow, 1)) gr.DrawEllipse(pen, (p.mid.x - 6) * S, (H - 1 - p.mid.z - 6) * S, 12 * S, 12 * S);
            int y = 4;
            using (var f = new Font("Arial", 9))
            {
                gr.DrawString(key, new Font("Arial", 11, FontStyle.Bold), Brushes.White, W * S + 6, y); y += 20;
                foreach (var kv in featCol.OrderBy(k => k.Key))
                {
                    using (var b = new SolidBrush(kv.Value)) gr.FillRectangle(b, W * S + 6, y + 2, 10, 10);
                    gr.DrawString(kv.Key.Replace("OS_PitFeature_", "") + " " + featCount[kv.Key], f, Brushes.White, W * S + 20, y); y += 14;
                }
                y += 6;
                foreach (var kv in terrCol) { using (var b = new SolidBrush(kv.Value)) gr.FillRectangle(b, W * S + 6, y + 2, 10, 10); gr.DrawString(kv.Key.defName, f, Brushes.LightGray, W * S + 20, y); y += 14; }
            }
            bm.Save(outp, System.Drawing.Imaging.ImageFormat.Png);
        }
    }
}
