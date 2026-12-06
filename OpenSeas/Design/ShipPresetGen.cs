// Open Seas - ship preset generator (design tool; not part of the mod's assembly).
// Writes Defs/ShipPresets.xml: a few hundred deck layouts ("presets") for the raft mod's hulls (Map Vehicles - Ocean
// Expansion): keel, roundnose, pontoon and raft. A preset is not a new ship: it is what is built on a hull's deck.
// Each starts from one of the raft mod's own four layouts for that hull (A-D) as a frame - its walls, doors, ladders,
// gangplanks, helm, hatch, mooring ring, rig spots and raft pieces are kept; its guns, power, beds and loose things are
// left out - and is then fitted out for a style (merchant, noble, royal of a rank, military, pirate, ghost ship...):
// floors (carpet, fine carpet, silver and gold tile), rigs (a royal ship carries three), furniture, decorations and
// cargo. Names: OS_Ship_<Hull>_<Style>_<Frame><n>; the game picks presets by those parts.
// Ocean Overhaul - Vehicles' hulls (cog, carrack, longship, cruiser, heavy cruiser, escort carrier) get presets of their
// own, six a style: the frame is the hull's deck map as Ocean Overhaul lays it (its walls and off-deck cells, gun pads
// and mounts with room around them, painted and bay cells, the stern kept clear); no rigs, guns or floors are added,
// since the hull brings its own sails, oars, guns and planking. Names: OS_Ship_OV<Hull>_<Style>_A<n>.
// Build: csc ShipPresetGen.cs ; run: ShipPresetGen.exe <raft mod 1.7 Defs folder> <out xml>
//   or: ShipPresetGen.exe ov <Ocean Overhaul VehicleMapFramework\Defs folder> <out xml>  (ShipsOV\Defs\ShipPresetsOV.xml)
using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Xml;

static class Gen
{
    // ---------------------------------------------------------------- what is kept from the raft mod's layouts
    static readonly HashSet<string> Keep = new HashSet<string> {
        "Wall", "Wall_NAWDiagonal", "Door", "MVO_Helm", "MVO_Hatch", "MVO_MooringRing", "MVO_Gangplank", "VMF_Ladder",
        "VMF_GangplankAnchor", "MVO_RigOneTiered", "MVO_RigTwoTiered", "MVO_RigThreeTiered", "MVO_RaftPiece",
        "MVO_RaftPieceFloat", "MVO_Oar", "MVO_CrowsNest", "TorchWallLamp" };
    static readonly HashSet<string> Rigs = new HashSet<string> { "MVO_RigOneTiered", "MVO_RigTwoTiered", "MVO_RigThreeTiered" };
    static readonly Dictionary<string, int[]> Sizes = new Dictionary<string, int[]> {
        { "MVO_Hatch", new[] { 3, 3 } }, { "Dresser", new[] { 2, 1 } }, { "Shelf", new[] { 2, 1 } }, { "Drape", new[] { 2, 1 } },
        { "Table1x2c", new[] { 1, 2 } }, { "Table2x2c", new[] { 2, 2 } }, { "Bedroll", new[] { 1, 2 } }, { "Bed", new[] { 1, 2 } },
        { "RoyalBed", new[] { 2, 2 } }, { "GrandThrone", new[] { 3, 2 } }, { "Turret_Mortar", new[] { 2, 2 } },
        { "SculptureLarge", new[] { 2, 2 } } };
    // things whose front must stay clear (their user stands there)
    static readonly HashSet<string> NeedsFront = new HashSet<string> { "Turret_Mortar", "Throne", "GrandThrone", "Turret_MiniTurret", "Table1x2c", "Table2x2c" };

    class Placed { public string def; public int x, z; public string stuff; public string rot; public string stack; public string extra; }
    class Frame
    {
        public string hull, name; public int sx, sz;
        public List<Placed> things = new List<Placed>();
        public List<KeyValuePair<string, List<int[]>>> terrain = new List<KeyValuePair<string, List<int[]>>>();
        public HashSet<long> floor = new HashSet<long>(), used = new HashSet<long>();
        public List<int[]> rigSpots = new List<int[]>();
    }

    static long K(int x, int z) { return ((long)x << 32) | (uint)z; }

    static int[] ParseV(string s)   // "(3, 0, 2)" or "(1,4,1,4)"
    {
        var parts = s.Trim().Trim('(', ')').Split(',').Select(p => int.Parse(p.Trim())).ToArray();
        return parts;
    }

    static int[] SizeOf(string def) { int[] s; return Sizes.TryGetValue(def, out s) ? s : new[] { 1, 1 }; }

    static IEnumerable<int[]> Cells(string def, int x, int z, string rot)
    {
        int[] s = SizeOf(def);
        int w = s[0], h = s[1];
        if (rot == "Clockwise" || rot == "Counterclockwise") { int t = w; w = h; h = t; }
        int x0 = x - (w - 1) / 2, z0 = z - (h - 1) / 2;
        for (int i = 0; i < w; i++) for (int j = 0; j < h; j++) yield return new[] { x0 + i, z0 + j };
    }

    static List<Frame> LoadFrames(string defsDir)
    {
        var frames = new List<Frame>();
        var hulls = new Dictionary<string, string> { { "Keel", "MVO_Keel_Prefab" }, { "Roundnose", "MVO_Roundnose_Prefab" }, { "Pontoon", "MVO_Pontoon_Prefab" }, { "Raft", "MVO_ExpandableRaft_Prefab" } };
        foreach (string file in Directory.GetFiles(defsDir, "*Prefab*.xml", SearchOption.AllDirectories))
        {
            var doc = new XmlDocument(); doc.Load(file);
            foreach (XmlNode pd in doc.SelectNodes("/Defs/PrefabDef"))
            {
                string dn = pd.SelectSingleNode("defName").InnerText.Trim();
                string hull = hulls.FirstOrDefault(kv => dn.StartsWith(kv.Value) && dn.Length == kv.Value.Length + 1).Key;
                if (hull == null) continue;
                var f = new Frame { hull = hull, name = dn.Substring(dn.Length - 1) };
                int[] sz = ParseV(pd.SelectSingleNode("size").InnerText); f.sx = sz[0]; f.sz = sz[1];
                XmlNode terr = pd.SelectSingleNode("terrain");
                if (terr != null)
                    foreach (XmlNode t in terr.ChildNodes)
                    {
                        if (t.NodeType != XmlNodeType.Element) continue;
                        var rects = new List<int[]>();
                        foreach (XmlNode li in t.SelectNodes("rects/li")) rects.Add(ParseV(li.InnerText));
                        f.terrain.Add(new KeyValuePair<string, List<int[]>>(t.Name, rects));
                        bool walk = t.Name == "VMF_VehicleFloor" || t.Name == "MVO_TempFloor";
                        foreach (int[] r in rects)
                            for (int x = r[0]; x <= r[2]; x++) for (int z = r[1]; z <= r[3]; z++)
                            { if (walk) f.floor.Add(K(x, z)); else f.floor.Remove(K(x, z)); }
                    }
                XmlNode things = pd.SelectSingleNode("things");
                if (things != null)
                    foreach (XmlNode t in things.ChildNodes)
                    {
                        if (t.NodeType != XmlNodeType.Element) continue;
                        var pts = new List<int[]>();
                        XmlNode pos = t.SelectSingleNode("position");
                        if (pos != null) { int[] v = ParseV(pos.InnerText); pts.Add(new[] { v[0], v[2] }); }
                        foreach (XmlNode li in t.SelectNodes("positions/li")) { int[] v = ParseV(li.InnerText); pts.Add(new[] { v[0], v[2] }); }
                        foreach (XmlNode li in t.SelectNodes("rects/li"))
                        { int[] r = ParseV(li.InnerText); for (int x = r[0]; x <= r[2]; x++) for (int z = r[1]; z <= r[3]; z++) pts.Add(new[] { x, z }); }
                        string rot = t.SelectSingleNode("relativeRotation") == null ? null : t.SelectSingleNode("relativeRotation").InnerText.Trim();
                        string stuff = t.SelectSingleNode("stuff") == null ? null : t.SelectSingleNode("stuff").InnerText.Trim();
                        foreach (int[] p in pts)
                        {
                            // every built thing takes its cells, kept or not; only kept ones are written
                            if (Keep.Contains(t.Name))
                            {
                                if (Rigs.Contains(t.Name)) { f.rigSpots.Add(p); }
                                else f.things.Add(new Placed { def = t.Name, x = p[0], z = p[1], rot = rot, stuff = stuff });
                                foreach (int[] c in Cells(t.Name, p[0], p[1], rot)) f.used.Add(K(c[0], c[1]));
                                // the user of a helm, ladder or gangplank needs to reach it
                                if (t.Name == "MVO_Helm" || t.Name == "VMF_Ladder" || t.Name == "MVO_Gangplank")
                                    foreach (int[] d in new[] { new[] { 0, 1 }, new[] { 0, -1 }, new[] { 1, 0 }, new[] { -1, 0 } }) f.used.Add(K(p[0] + d[0], p[1] + d[1]));
                            }
                        }
                    }
                frames.Add(f);
            }
        }
        return frames;
    }

    // ---------------------------------------------------------------- Ocean Overhaul's hulls
    // Its decks are laid by its own code when the ship spawns (planks or steel plate, paint, its stern bay, its gun
    // pads); a frame here is that deck as its defs describe it: the map, less the cells off the hull and the hull's
    // own structure, with its gun pads (and room around them to swing), its painted and bay cells and its stern (the bay
    // for boats) kept clear. Nothing of it is written: only what we add.
    static readonly Dictionary<string, string> OvHulls = new Dictionary<string, string> {
        { "OV_Cog", "OVCog" }, { "OV_Carrack", "OVCarrack" }, { "OV_Longship", "OVLongship" },
        { "OV_Cruiser", "OVCruiser" }, { "OV_HeavyCruiser", "OVHeavyCruiser" }, { "OV_EscortCarrier", "OVEscortCarrier" } };

    static bool Ov(string hull) { return hull.StartsWith("OV"); }
    static bool Steel(string hull) { return hull.Contains("Cruiser") || hull.Contains("Carrier"); }

    static List<Frame> LoadOvFrames(string defsDir)
    {
        var frames = new List<Frame>();
        foreach (string file in Directory.GetFiles(defsDir, "*.xml", SearchOption.AllDirectories))
        {
            var doc = new XmlDocument(); doc.Load(file);
            foreach (XmlNode vd in doc.SelectNodes("/Defs/Vehicles.VehicleDef"))
            {
                XmlNode dnN = vd.SelectSingleNode("defName");
                string hull;
                if (dnN == null || !OvHulls.TryGetValue(dnN.InnerText.Trim(), out hull)) continue;
                XmlNode props = null;
                foreach (XmlNode li in vd.SelectNodes("modExtensions/li"))
                    if (li.Attributes != null && li.Attributes["Class"] != null && li.Attributes["Class"].Value.EndsWith("VehicleMapProps")) props = li;
                if (props == null) continue;
                var f = new Frame { hull = hull, name = "A" };
                int[] sz = ParseV(props.SelectSingleNode("size").InnerText); f.sx = sz[0]; f.sz = sz[1];
                var off = new HashSet<long>();
                foreach (XmlNode li in props.SelectNodes("outOfBoundsCells/li|filledStructureCells/li")) { int[] v = ParseV(li.InnerText); off.Add(K(v[0], v[1])); }
                foreach (XmlNode li in props.SelectNodes("outOfBoundsCellRects/li"))
                { int[] r = ParseV(li.InnerText); for (int x = r[0]; x <= r[2]; x++) for (int z = r[1]; z <= r[3]; z++) off.Add(K(x, z)); }
                for (int x = 0; x < f.sx; x++) for (int z = 0; z < f.sz; z++) if (!off.Contains(K(x, z))) f.floor.Add(K(x, z));
                bool steel = Steel(hull);
                foreach (XmlNode li in vd.SelectNodes("comps/li"))
                {
                    string cls = li.Attributes == null || li.Attributes["Class"] == null ? "" : li.Attributes["Class"].Value;
                    if (!cls.EndsWith("OV_DeckPlate")) continue;
                    // gun pads, with room around them (a steel ship's deck guns are big and swing)
                    int pr = steel ? 2 : 1;
                    foreach (XmlNode c in li.SelectNodes("pads/li/cell|mounts/li/cell"))
                    {
                        int[] v = ParseV(c.InnerText);
                        for (int dx = -pr; dx <= pr; dx++) for (int dz = -pr; dz <= pr; dz++) f.used.Add(K(v[0] + dx, v[1] + dz));
                    }
                    // painted, hazard and bay cells
                    foreach (XmlNode c in li.SelectNodes(".//cells/li")) { int[] v = ParseV(c.InnerText); f.used.Add(K(v[0], v[1])); }
                }
                // the stern (low z): the bay for boats, and the helm's quarterdeck
                int stern = steel ? 5 : 3;
                for (int x = 0; x < f.sx; x++) for (int z = 0; z <= stern; z++) f.used.Add(K(x, z));
                frames.Add(f);
            }
        }
        return frames;
    }

    // ---------------------------------------------------------------- styles
    class Deco { public string def; public string[] stuff; public int min, max; public bool edge; public Deco(string d, int a, int b, params string[] s) { def = d; min = a; max = b; stuff = s; } }
    class Item { public string def; public int min, max, piles; public Item(string d, int a, int b, int p = 1) { def = d; min = a; max = b; piles = p; } }
    class Style
    {
        public string name; public string[] hulls;
        public string floorAll, floorRunner, floorBorder;     // terrain overlays
        public string rig; public int rigs;                    // rig kind; how many rigs (0 = keep the frame's)
        public List<Deco> decos = new List<Deco>(); public List<Item> items = new List<Item>();
        public bool keepBarricades;
    }

    static readonly string[] Wood = { "WoodLog" }, Metal = { "Steel" }, Fabric = { "Cloth", "Synthread" }, Fine = { "Hyperweave", "Synthread", "DevilstrandCloth" },
        Precious = { "Gold", "Silver", "Jade" }, Stone = { "BlocksMarble", "BlocksGranite" };

    static List<Style> Styles()
    {
        var L = new List<Style>();
        Style s;
        s = new Style { name = "Merchant", hulls = new[] { "Keel", "Roundnose", "Pontoon", "OVCog", "OVCarrack", "OVLongship" }, floorRunner = "Carpet", rig = "MVO_RigTwoTiered" };
        s.decos.Add(new Deco("Shelf", 1, 3)); s.decos.Add(new Deco("ShelfSmall", 1, 3)); s.decos.Add(new Deco("TorchLamp", 1, 2)); s.decos.Add(new Deco("Stool", 0, 2, Wood)); s.decos.Add(new Deco("PlantPot", 0, 1, Wood));
        s.items.Add(new Item("Silver", 80, 300, 2)); s.items.Add(new Item("Cloth", 20, 80)); s.items.Add(new Item("Steel", 30, 120)); s.items.Add(new Item("ComponentIndustrial", 3, 12));
        s.items.Add(new Item("MedicineIndustrial", 4, 15)); s.items.Add(new Item("Beer", 10, 30)); s.items.Add(new Item("Chocolate", 5, 20)); s.items.Add(new Item("Leather_Plain", 20, 60));
        L.Add(s);
        s = new Style { name = "MerchantImperial", hulls = new[] { "Keel", "Roundnose", "Pontoon", "OVCog", "OVCarrack" }, floorRunner = "CarpetFine", rig = "MVO_RigTwoTiered" };
        s.decos.Add(new Deco("Shelf", 1, 3)); s.decos.Add(new Deco("Drape", 1, 2, Fine)); s.decos.Add(new Deco("Brazier", 1, 2, Metal)); s.decos.Add(new Deco("SculptureSmall", 0, 1, "Silver", "Jade"));
        s.items.Add(new Item("Silver", 150, 500, 2)); s.items.Add(new Item("Gold", 10, 40)); s.items.Add(new Item("Hyperweave", 10, 40)); s.items.Add(new Item("Plasteel", 20, 60));
        s.items.Add(new Item("ComponentIndustrial", 5, 15)); s.items.Add(new Item("Neutroamine", 10, 30)); s.items.Add(new Item("Ambrosia", 3, 10));
        L.Add(s);
        s = new Style { name = "MerchantTribal", hulls = new[] { "Keel", "Roundnose", "Raft", "OVCog", "OVCarrack", "OVLongship" }, rig = "MVO_RigOneTiered" };
        s.decos.Add(new Deco("TorchLamp", 1, 2)); s.decos.Add(new Deco("Urn", 0, 2, Stone)); s.decos.Add(new Deco("Stool", 0, 1, Wood));
        s.items.Add(new Item("Pemmican", 20, 60)); s.items.Add(new Item("Leather_Bluefur", 15, 40)); s.items.Add(new Item("WoodLog", 30, 90)); s.items.Add(new Item("Hay", 20, 60));
        s.items.Add(new Item("MedicineHerbal", 5, 15)); s.items.Add(new Item("Silver", 20, 80));
        L.Add(s);
        s = new Style { name = "Wanderer", hulls = new[] { "Keel", "Roundnose", "Pontoon", "Raft", "OVCog", "OVLongship" } };
        s.decos.Add(new Deco("Bedroll", 1, 2, Fabric)); s.decos.Add(new Deco("TorchLamp", 0, 1)); s.decos.Add(new Deco("Stool", 0, 1, Wood));
        s.items.Add(new Item("MealSurvivalPack", 3, 10)); s.items.Add(new Item("WoodLog", 10, 40)); s.items.Add(new Item("MedicineHerbal", 2, 6));
        L.Add(s);
        s = new Style { name = "Fisher", hulls = new[] { "Keel", "Roundnose", "Raft" }, rig = "MVO_RigOneTiered" };
        s.decos.Add(new Deco("MVO_FishingSpot", 1, 3) { edge = true }); s.decos.Add(new Deco("OS_FishingCrate", 1, 2));
        s.decos.Add(new Deco("ShelfSmall", 0, 1)); s.decos.Add(new Deco("Stool", 1, 2, Wood)); s.decos.Add(new Deco("TorchLamp", 0, 1));
        s.items.Add(new Item("Pemmican", 10, 40)); s.items.Add(new Item("WoodLog", 10, 30)); s.items.Add(new Item("Kibble", 20, 60));
        L.Add(s);
        s = new Style { name = "NetFisher", hulls = new[] { "Keel", "Roundnose", "Pontoon" }, rig = "MVO_RigTwoTiered" };
        s.decos.Add(new Deco("OS_FishingCrate", 2, 4)); s.decos.Add(new Deco("Stool", 0, 2, Wood)); s.decos.Add(new Deco("TorchLamp", 0, 1));
        s.items.Add(new Item("Pemmican", 10, 30)); s.items.Add(new Item("WoodLog", 10, 30));
        L.Add(s);
        s = new Style { name = "Pilgrim", hulls = new[] { "Keel", "Roundnose", "OVCog", "OVLongship" }, floorRunner = "Carpet" };
        s.decos.Add(new Deco("Bedroll", 1, 3, Fabric)); s.decos.Add(new Deco("Brazier", 0, 1, Metal)); s.decos.Add(new Deco("Urn", 1, 2, Stone)); s.decos.Add(new Deco("PlantPot", 0, 2, Wood));
        s.items.Add(new Item("MedicineHerbal", 4, 12)); s.items.Add(new Item("Pemmican", 10, 30)); s.items.Add(new Item("Silver", 10, 60));
        L.Add(s);
        s = new Style { name = "Noble", hulls = new[] { "Keel", "Roundnose", "Pontoon", "OVCog", "OVCarrack", "OVLongship" }, floorAll = "CarpetFine", rig = "MVO_RigTwoTiered" };
        s.decos.Add(new Deco("Armchair", 1, 2, Fine)); s.decos.Add(new Deco("PlantPot", 1, 3, Wood)); s.decos.Add(new Deco("EndTable", 0, 1)); s.decos.Add(new Deco("SculptureSmall", 1, 2, "Silver", "Gold", "Jade"));
        s.decos.Add(new Deco("Drape", 0, 2, Fine)); s.decos.Add(new Deco("TorchLamp", 1, 2));
        s.items.Add(new Item("Silver", 100, 300)); s.items.Add(new Item("Gold", 10, 40)); s.items.Add(new Item("Chocolate", 10, 30)); s.items.Add(new Item("Beer", 10, 20)); s.items.Add(new Item("Ambrosia", 2, 8));
        L.Add(s);
        s = new Style { name = "Smuggler", hulls = new[] { "Keel", "Roundnose", "Raft", "OVCog", "OVCarrack", "OVLongship" } };
        s.decos.Add(new Deco("ShelfSmall", 1, 2)); s.decos.Add(new Deco("TorchLamp", 0, 1));
        s.items.Add(new Item("Yayo", 10, 40)); s.items.Add(new Item("Flake", 20, 60)); s.items.Add(new Item("SmokeleafJoint", 10, 40)); s.items.Add(new Item("GoJuice", 3, 10));
        s.items.Add(new Item("Luciferium", 2, 8)); s.items.Add(new Item("Silver", 50, 200)); s.items.Add(new Item("Gun_Revolver", 1, 1));
        L.Add(s);
        s = new Style { name = "Refugee", hulls = new[] { "Keel", "Raft" } };
        s.decos.Add(new Deco("Bedroll", 2, 4, Fabric));
        s.items.Add(new Item("MealSurvivalPack", 1, 5)); s.items.Add(new Item("MedicineHerbal", 1, 4));
        L.Add(s);
        s = new Style { name = "Pirate", hulls = new[] { "Keel", "Roundnose", "Pontoon", "OVCog", "OVCarrack", "OVLongship", "OVCruiser" }, rig = "MVO_RigTwoTiered", keepBarricades = true };
        s.decos.Add(new Deco("Turret_MiniTurret", 1, 3, Metal)); s.decos.Add(new Deco("Barricade", 2, 5, "Steel", "WoodLog")); s.decos.Add(new Deco("Sandbags", 1, 3, Fabric)); s.decos.Add(new Deco("TorchLamp", 0, 1));
        s.items.Add(new Item("Chemfuel", 20, 60)); s.items.Add(new Item("Silver", 50, 250)); s.items.Add(new Item("Steel", 30, 90)); s.items.Add(new Item("Beer", 10, 30)); s.items.Add(new Item("Yayo", 5, 20));
        L.Add(s);
        s = new Style { name = "Military", hulls = new[] { "Pontoon", "OVCruiser", "OVHeavyCruiser", "OVEscortCarrier", "OVCarrack", "OVLongship" }, floorAll = "MetalTile", rig = "MVO_RigTwoTiered", keepBarricades = true };
        s.decos.Add(new Deco("Turret_Mortar", 2, 3)); s.decos.Add(new Deco("Sandbags", 2, 5, Fabric)); s.decos.Add(new Deco("Turret_MiniTurret", 0, 2, Metal));
        s.items.Add(new Item("Shell_HighExplosive", 10, 30, 2)); s.items.Add(new Item("Shell_Incendiary", 5, 15)); s.items.Add(new Item("MedicineIndustrial", 5, 15)); s.items.Add(new Item("MealSurvivalPack", 10, 30));
        L.Add(s);
        s = new Style { name = "Escort", hulls = new[] { "Keel", "Roundnose", "OVCruiser", "OVHeavyCruiser", "OVEscortCarrier", "OVCarrack", "OVLongship" }, floorRunner = "Carpet", rig = "MVO_RigTwoTiered", keepBarricades = true };
        s.decos.Add(new Deco("Turret_MiniTurret", 2, 3, Metal)); s.decos.Add(new Deco("Barricade", 2, 4, "Plasteel", "Steel")); s.decos.Add(new Deco("Brazier", 0, 1, Metal));
        s.items.Add(new Item("MedicineIndustrial", 4, 12)); s.items.Add(new Item("MealSurvivalPack", 6, 20)); s.items.Add(new Item("Silver", 30, 100));
        L.Add(s);
        for (int tier = 1; tier <= 4; tier++)
        {
            s = new Style { name = "Royal" + tier, hulls = tier <= 1 ? new[] { "Roundnose" } : tier == 2 ? new[] { "Roundnose", "Pontoon" } : new[] { "Pontoon" },
                rig = "MVO_RigThreeTiered", rigs = 3 };
            if (tier == 1) { s.floorAll = "CarpetFine"; }
            if (tier == 2) { s.floorAll = "SilverTile"; s.floorRunner = "CarpetFine"; }
            if (tier == 3) { s.floorAll = "SilverTile"; s.floorBorder = "GoldTile"; s.floorRunner = "CarpetFine"; }
            if (tier == 4) { s.floorAll = "GoldTile"; s.floorBorder = "SilverTile"; s.floorRunner = "CarpetFine"; }
            s.decos.Add(new Deco(tier >= 4 ? "GrandThrone" : "Throne", 1, 1, tier >= 3 ? new[] { "Gold" } : new[] { "Silver", "Gold" }));
            s.decos.Add(new Deco("Brazier", 2, 2 + tier, "Gold", "Silver"));
            s.decos.Add(new Deco("Drape", 1, 1 + tier, Fine));
            s.decos.Add(new Deco("SculptureSmall", tier, tier + 1, Precious));
            if (tier >= 2) s.decos.Add(new Deco("Column", 2, 2 + tier, "BlocksMarble", "Gold", "Silver"));
            if (tier >= 3) { s.decos.Add(new Deco("RoyalBed", 0, 1)); s.decos.Add(new Deco("SculptureLarge", 0, 1, Precious)); }
            s.decos.Add(new Deco("PlantPot", 1, 2 + tier, "Gold", "Silver", "BlocksMarble"));
            s.items.Add(new Item("Gold", 40 * tier, 120 * tier, tier)); s.items.Add(new Item("Silver", 150 * tier, 400 * tier, tier)); s.items.Add(new Item("Jade", 10 * tier, 40 * tier));
            s.items.Add(new Item("Hyperweave", 10 * tier, 30 * tier));
            if (tier >= 2) s.items.Add(new Item("Apparel_Crown", 1, 1));
            if (tier >= 3) s.items.Add(new Item("Gun_ChargeLance", 1, 2));
            if (tier >= 4) s.items.Add(new Item("Apparel_CrownStellic", 1, 1));
            L.Add(s);
        }
        s = new Style { name = "Ghost", hulls = new[] { "Keel", "Roundnose", "Pontoon" } };
        s.decos.Add(new Deco("MVO_ShipwreckBarrel", 1, 3)); s.decos.Add(new Deco("Bedroll", 0, 2, Fabric));
        s.items.Add(new Item("Silver", 30, 200, 2)); s.items.Add(new Item("Gold", 5, 30)); s.items.Add(new Item("Steel", 10, 50)); s.items.Add(new Item("MedicineIndustrial", 1, 6)); s.items.Add(new Item("ComponentIndustrial", 1, 5));
        L.Add(s);
        return L;
    }

    // ---------------------------------------------------------------- building one preset
    static string Preset(Frame f, Style st, int variant, Random R)
    {
        var used = new HashSet<long>(f.used);
        var things = new List<Placed>(f.things);
        var floorCells = f.floor.Where(c => !used.Contains(c)).ToList();
        int cx = f.sx / 2;
        // a walkway down the deck, beside the middle line (the middle holds the helm, hatch and rigs)
        var walk = new HashSet<long>(f.floor.Where(c => (int)(c >> 32) == cx - 1 || (int)(c >> 32) == cx));
        Func<int, int, bool> free = (x, z) => f.floor.Contains(K(x, z)) && !used.Contains(K(x, z)) && !walk.Contains(K(x, z));
        // Ocean Overhaul's hulls carry their own sails, oars, gun pads and deck plating: no rigs, guns or floors of ours
        bool ov = Ov(f.hull), steel = Steel(f.hull);

        // ---- rigs
        var rigSpots = new List<int[]>(f.rigSpots);
        int want = st.rigs > 0 ? st.rigs : rigSpots.Count;
        if (ov) { rigSpots.Clear(); want = 0; }
        if (st.rigs > 0 && !ov)
        {
            // extra rigs fore and aft on the middle line
            var zs = f.floor.Where(c => (int)(c >> 32) == cx && !used.Contains(c)).Select(c => (int)(c & 0xffffffff)).OrderBy(z => z).ToList();
            foreach (int frac in new[] { 25, 75, 50, 15, 85 })
            {
                if (rigSpots.Count >= want || zs.Count == 0) break;
                int z = zs[Math.Min(zs.Count - 1, zs.Count * frac / 100)];
                if (rigSpots.Any(r => Math.Abs(r[1] - z) < 3 && r[0] == cx)) continue;
                rigSpots.Add(new[] { cx, z });
            }
        }
        foreach (int[] r in rigSpots.Take(ov ? 0 : Math.Max(want, 1)))
        {
            string rig = st.rig ?? "MVO_RigTwoTiered";
            if (f.hull == "Raft") rig = "MVO_RigOneTiered";
            things.Add(new Placed { def = rig, x = r[0], z = r[1] });
            used.Add(K(r[0], r[1]));
        }

        // ---- decorations
        var decoList = new List<Placed>();
        foreach (Deco d in st.decos)
        {
            if (ov && (d.def.StartsWith("MVO_") || d.def == "OS_FishingCrate")) continue;            // the raft mod's things (and ours that need it)
            if (ov && (d.def == "Turret_MiniTurret" || d.def == "Turret_Mortar")) continue;           // it arms itself on its own pads
            if (steel && (d.def == "TorchLamp" || d.def == "Brazier")) continue;                    // a steel warship has its own lights
            int n = R.Next(d.min, d.max + 1);
            if (f.hull == "Raft") n = Math.Min(n, 1);
            for (int i = 0; i < n; i++)
            {
                int[] sz = SizeOf(d.def);
                var cands = floorCells.Select(c => new[] { (int)(c >> 32), (int)(c & 0xffffffff) }).OrderBy(c => R.Next()).ToList();
                foreach (int[] c in cands)
                {
                    var cells = Cells(d.def, c[0], c[1], null).ToList();
                    if (!cells.All(q => free(q[0], q[1]))) continue;
                    if (d.edge && f.floor.Contains(K(c[0] + 1, c[1])) && f.floor.Contains(K(c[0] - 1, c[1])) && f.floor.Contains(K(c[0], c[1] + 1)) && f.floor.Contains(K(c[0], c[1] - 1))) continue;
                    if (NeedsFront.Contains(d.def))
                    {
                        int fz = d.def == "GrandThrone" ? cells.Max(q => q[1]) + 1 : cells.Min(q => q[1]) - 1;
                        if (!f.floor.Contains(K(c[0], fz)) || used.Contains(K(c[0], fz))) continue;
                        used.Add(K(c[0], fz));
                    }
                    foreach (int[] q in cells) used.Add(K(q[0], q[1]));
                    decoList.Add(new Placed { def = d.def, x = c[0], z = c[1], stuff = d.stuff.Length == 0 ? null : ov && !steel && d.def == "Barricade" ? "WoodLog" : d.stuff[R.Next(d.stuff.Length)] });
                    break;
                }
            }
        }
        things.AddRange(decoList);

        // ---- cargo
        foreach (Item it in st.items)
        {
            int piles = f.hull == "Raft" ? 1 : it.piles;
            for (int p = 0; p < piles; p++)
            {
                if (R.Next(100) < 25 && p > 0) continue;
                var c = floorCells.Where(q => !used.Contains(q)).OrderBy(q => R.Next()).FirstOrDefault();
                if (c == 0 && !floorCells.Contains(0)) break;
                used.Add(c);
                things.Add(new Placed { def = it.def, x = (int)(c >> 32), z = (int)(c & 0xffffffff), stack = it.min + "~" + it.max });
            }
        }

        // ---- floors over the deck
        var floors = new List<KeyValuePair<string, List<int[]>>>(f.terrain);
        var deck = f.floor.ToList();
        Func<string, IEnumerable<long>, KeyValuePair<string, List<int[]>>> F = (def, cells) =>
            new KeyValuePair<string, List<int[]>>(def, cells.Select(c => new[] { (int)(c >> 32), (int)(c & 0xffffffff), (int)(c >> 32), (int)(c & 0xffffffff) }).ToList());
        if (st.floorAll != null && !ov) floors.Add(F(st.floorAll, deck));
        if (st.floorBorder != null && !ov)
            floors.Add(F(st.floorBorder, deck.Where(c => { int x = (int)(c >> 32), z = (int)(c & 0xffffffff); return !f.floor.Contains(K(x + 1, z)) || !f.floor.Contains(K(x - 1, z)) || !f.floor.Contains(K(x, z + 1)) || !f.floor.Contains(K(x, z - 1)); })));
        if (st.floorRunner != null && (!ov || !steel && (st.name == "Noble" || st.name == "MerchantImperial"))) floors.Add(F(st.floorRunner, deck.Where(c => walk.Contains(c) && (int)(c >> 32) == cx - 1)));
        if (st.name == "Ghost" && !ov) floors.Add(F("MVO_WoodShipwreckFloor" + "ABC"[variant % 3], deck.Where(c => R.Next(100) < 40)));

        // ---- carpets: Carpet and CarpetFine are templates; the floors are Carpet<colour> / CarpetFine<colour>
        string[] plain = { "Red", "Burgundy", "Blue", "GreenForest", "Purple", "Indigo", "Scarlet", "Cream", "Marine", "Teal", "BrownWood", "Olive", "Plum", "Mustard" };
        string[] royal = { "Red", "Burgundy", "Purple", "Indigo", "Scarlet", "PurpleDeep", "Mustard" };
        string[] pal = st.name.StartsWith("Royal") || st.name == "Escort" || st.name == "MerchantImperial" ? royal : plain;
        string colour = pal[R.Next(pal.Length)];
        for (int i = 0; i < floors.Count; i++)
            if (floors[i].Key == "Carpet" || floors[i].Key == "CarpetFine")
                floors[i] = new KeyValuePair<string, List<int[]>>(floors[i].Key + colour, floors[i].Value);

        // ---- the XML
        var sb = new StringBuilder();
        string name = "OS_Ship_" + f.hull + "_" + st.name + "_" + f.name + variant;
        sb.AppendLine("  <PrefabDef>");
        sb.AppendLine("    <defName>" + name + "</defName>");
        sb.AppendLine("    <size>(" + f.sx + "," + f.sz + ")</size>");
        sb.AppendLine("    <things>");
        foreach (Placed p in things)
        {
            sb.AppendLine("      <" + p.def + ">");
            sb.AppendLine("        <position>(" + p.x + ", 0, " + p.z + ")</position>");
            string stuff = p.stuff ?? (p.def == "TorchLamp" || p.def == "TorchWallLamp" ? "WoodLog" : null);
            if (stuff != null) sb.AppendLine("        <stuff>" + stuff + "</stuff>");
            if (p.rot != null) sb.AppendLine("        <relativeRotation>" + p.rot + "</relativeRotation>");
            if (p.stack != null) sb.AppendLine("        <stackCountRange>" + p.stack + "</stackCountRange>");
            sb.AppendLine("      </" + p.def + ">");
        }
        sb.AppendLine("    </things>");
        bool anyFloor = floors.Any(kv => kv.Value.Count > 0);                  // none at all: no terrain block
        if (anyFloor) sb.AppendLine("    <terrain>");
        foreach (var kv in floors)
        {
            if (kv.Value.Count == 0) continue;
            sb.AppendLine("      <" + kv.Key + ">");
            sb.AppendLine("        <rects>");
            foreach (int[] r in kv.Value) sb.AppendLine("          <li>(" + r[0] + "," + r[1] + "," + r[2] + "," + r[3] + ")</li>");
            sb.AppendLine("        </rects>");
            sb.AppendLine("      </" + kv.Key + ">");
        }
        if (anyFloor) sb.AppendLine("    </terrain>");
        sb.AppendLine("  </PrefabDef>");
        return sb.ToString();
    }

    static int Main(string[] a)
    {
        bool ovMode = a.Length > 2 && a[0] == "ov";
        if (ovMode) a = new[] { a[1], a[2] };
        List<Frame> frames = ovMode ? LoadOvFrames(a[0]) : LoadFrames(a[0]);
        var styles = Styles();
        var sb = new StringBuilder();
        sb.AppendLine("<?xml version=\"1.0\" encoding=\"utf-8\"?>");
        sb.AppendLine("<!-- Generated by Design/ShipPresetGen.cs: deck layouts for " + (ovMode ? "Ocean Overhaul's hulls" : "the raft mod's hulls") + ". Do not edit by hand. -->");
        sb.AppendLine("<Defs>");
        int n = 0;
        var perHull = new Dictionary<string, int>();
        foreach (Style st in styles)
            foreach (Frame f in frames.Where(x => st.hulls.Contains(x.hull)).OrderBy(x => x.hull).ThenBy(x => x.name))
                for (int v = 0; v < (ovMode ? 6 : 2); v++)
                {
                    var R = new Random((f.hull + st.name + f.name + v).GetHashCode() & 0x7fffffff);
                    sb.Append(Preset(f, st, v, R));
                    n++;
                    int c; perHull.TryGetValue(f.hull, out c); perHull[f.hull] = c + 1;
                }
        sb.AppendLine("</Defs>");
        File.WriteAllText(a[1], sb.ToString(), new UTF8Encoding(false));
        Console.WriteLine(n + " presets (" + string.Join(", ", perHull.Select(kv => kv.Key + " " + kv.Value)) + "); frames: " + string.Join(" ", frames.Select(x => x.hull + x.name + "(" + x.sx + "x" + x.sz + ", " + x.floor.Count + " floor)")));
        return 0;
    }
}
