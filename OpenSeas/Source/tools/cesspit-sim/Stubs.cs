// Minimal stand-ins for the RimWorld/Unity API the cesspit layouts use, so the layouts can run offline and be drawn.
using System;
using System.Collections;
using System.Collections.Generic;
using System.Linq;

namespace UnityEngine
{
    public struct Vector3
    {
        public float x, y, z;
        public Vector3(float x, float y, float z) { this.x = x; this.y = y; this.z = z; }
        public static Vector3 operator +(Vector3 a, Vector3 b) { return new Vector3(a.x + b.x, a.y + b.y, a.z + b.z); }
        public static Vector3 operator -(Vector3 a, Vector3 b) { return new Vector3(a.x - b.x, a.y - b.y, a.z - b.z); }
        public static Vector3 operator -(Vector3 a) { return new Vector3(-a.x, -a.y, -a.z); }
        public static Vector3 operator *(Vector3 a, float f) { return new Vector3(a.x * f, a.y * f, a.z * f); }
        public static Vector3 operator *(float f, Vector3 a) { return a * f; }
        public static Vector3 operator /(Vector3 a, float f) { return new Vector3(a.x / f, a.y / f, a.z / f); }
        public float magnitude { get { return (float)Math.Sqrt(x * x + y * y + z * z); } }
        public float sqrMagnitude { get { return x * x + y * y + z * z; } }
        public Vector3 normalized { get { float m = magnitude; return m > 1e-6f ? this / m : new Vector3(); } }
        public static Vector3 zero { get { return new Vector3(); } }
        public static Vector3 Lerp(Vector3 a, Vector3 b, float t) { t = Mathf.Clamp01(t); return a + (b - a) * t; }
        public static float Distance(Vector3 a, Vector3 b) { return (a - b).magnitude; }
    }
    public struct Color { public float r, g, b, a; public Color(float r, float g, float b, float a = 1f) { this.r = r; this.g = g; this.b = b; this.a = a; } }
    public static class Mathf
    {
        public const float PI = (float)Math.PI, Deg2Rad = PI / 180f, Rad2Deg = 180f / PI;
        public static float Abs(float f) { return Math.Abs(f); }
        public static int Abs(int f) { return Math.Abs(f); }
        public static float Min(float a, float b) { return Math.Min(a, b); }
        public static int Min(int a, int b) { return Math.Min(a, b); }
        public static float Max(float a, float b) { return Math.Max(a, b); }
        public static int Max(int a, int b) { return Math.Max(a, b); }
        public static int Min(params int[] a) { return a.Min(); }
        public static int Max(params int[] a) { return a.Max(); }
        public static float Min(params float[] a) { return a.Min(); }
        public static float Max(params float[] a) { return a.Max(); }
        public static int RoundToInt(float f) { return (int)Math.Round(f, MidpointRounding.ToEven); }
        public static int FloorToInt(float f) { return (int)Math.Floor(f); }
        public static int CeilToInt(float f) { return (int)Math.Ceiling(f); }
        public static float Floor(float f) { return (float)Math.Floor(f); }
        public static float Round(float f) { return (float)Math.Round(f); }
        public static float Sqrt(float f) { return (float)Math.Sqrt(f); }
        public static float Sin(float f) { return (float)Math.Sin(f); }
        public static float Cos(float f) { return (float)Math.Cos(f); }
        public static float Atan2(float y, float x) { return (float)Math.Atan2(y, x); }
        public static float Pow(float a, float b) { return (float)Math.Pow(a, b); }
        public static float Clamp(float v, float a, float b) { return v < a ? a : v > b ? b : v; }
        public static int Clamp(int v, int a, int b) { return v < a ? a : v > b ? b : v; }
        public static float Clamp01(float v) { return Clamp(v, 0f, 1f); }
        public static float Lerp(float a, float b, float t) { return a + (b - a) * Clamp01(t); }
        public static float InverseLerp(float a, float b, float v) { return a == b ? 0f : Clamp01((v - a) / (b - a)); }
        public static float Repeat(float t, float len) { return Clamp(t - Floor(t / len) * len, 0f, len); }
        public static float DeltaAngle(float a, float b) { float d = Repeat(b - a, 360f); if (d > 180f) d -= 360f; return d; }
        public static float PingPong(float t, float len) { t = Repeat(t, len * 2f); return len - Abs(t - len); }
        public static float SmoothStep(float a, float b, float t) { t = Clamp01(t); t = -2f * t * t * t + 3f * t * t; return b * t + a * (1f - t); }
        public static float Sign(float f) { return f >= 0f ? 1f : -1f; }
    }
}

namespace Verse
{
    using UnityEngine;
    public class Def { public string defName = "?"; public string label = ""; public override string ToString() { return defName; } }
    public enum Traversability { Standable, PassThroughOnly, Impassable }
    public enum DestroyMode { Vanish, KillFinalize, Deconstruct }
    public class BuildingProperties { public bool isNaturalRock; }
    public class ThingDef : Def
    {
        public IntVec2 size = new IntVec2(1, 1);
        public Traversability passability = Traversability.Impassable;
        public bool destroyable = true;
        public bool rock;
        public BuildingProperties building = new BuildingProperties();
    }
    public class TerrainDef : Def { public Traversability passability = Traversability.Standable; }
    public struct IntVec2 { public int x, z; public IntVec2(int x, int z) { this.x = x; this.z = z; } }
    public static class DefDatabase<T> where T : Def, new()
    {
        public static Dictionary<string, T> all = new Dictionary<string, T>();
        public static HashSet<string> missing = new HashSet<string>();
        public static T GetNamedSilentFail(string n)
        {
            if (n == null) return null;
            T d; if (all.TryGetValue(n, out d)) return d;
            missing.Add(n); return null;
        }
        public static T GetNamed(string n) { return GetNamedSilentFail(n); }
        public static T Add(string n) { T d; if (!all.TryGetValue(n, out d)) { d = new T(); d.defName = n; all[n] = d; } return d; }
    }
    public struct IntVec3 : IEquatable<IntVec3>
    {
        public int x, y, z;
        public IntVec3(int x, int y, int z) { this.x = x; this.y = y; this.z = z; }
        public static IntVec3 North { get { return new IntVec3(0, 0, 1); } }
        public static IntVec3 South { get { return new IntVec3(0, 0, -1); } }
        public static IntVec3 East { get { return new IntVec3(1, 0, 0); } }
        public static IntVec3 West { get { return new IntVec3(-1, 0, 0); } }
        public static IntVec3 Zero { get { return new IntVec3(0, 0, 0); } }
        public static IntVec3 Invalid { get { return new IntVec3(-1000, -1000, -1000); } }
        public bool IsValid { get { return y >= 0; } }
        public static IntVec3 operator +(IntVec3 a, IntVec3 b) { return new IntVec3(a.x + b.x, a.y + b.y, a.z + b.z); }
        public static IntVec3 operator -(IntVec3 a, IntVec3 b) { return new IntVec3(a.x - b.x, a.y - b.y, a.z - b.z); }
        public static IntVec3 operator *(IntVec3 a, int f) { return new IntVec3(a.x * f, a.y * f, a.z * f); }
        public static bool operator ==(IntVec3 a, IntVec3 b) { return a.x == b.x && a.y == b.y && a.z == b.z; }
        public static bool operator !=(IntVec3 a, IntVec3 b) { return !(a == b); }
        public bool Equals(IntVec3 o) { return this == o; }
        public override bool Equals(object o) { return o is IntVec3 && this == (IntVec3)o; }
        public override int GetHashCode() { return x * 7919 + z * 104729 + y; }
        public bool InHorDistOf(IntVec3 o, float d) { float dx = x - o.x, dz = z - o.z; return dx * dx + dz * dz <= d * d; }
        public float DistanceTo(IntVec3 o) { return (float)Math.Sqrt(DistanceToSquared(o)); }
        public int DistanceToSquared(IntVec3 o) { int dx = x - o.x, dz = z - o.z; return dx * dx + dz * dz; }
        public Vector3 ToVector3() { return new Vector3(x, y, z); }
        public Vector3 ToVector3Shifted() { return new Vector3(x + 0.5f, y, z + 0.5f); }
        public override string ToString() { return "(" + x + "," + z + ")"; }
        public bool AdjacentToCardinal(IntVec3 o) { return Math.Abs(x - o.x) + Math.Abs(z - o.z) == 1; }
    }
    public struct Rot4
    {
        public int AsInt;
        public Rot4(int i) { AsInt = ((i % 4) + 4) % 4; }
        public static Rot4 North { get { return new Rot4(0); } }
        public static Rot4 East { get { return new Rot4(1); } }
        public static Rot4 South { get { return new Rot4(2); } }
        public static Rot4 West { get { return new Rot4(3); } }
        public static Rot4 Random { get { return new Rot4(Rand.Range(0, 4)); } }
        public Rot4 Opposite { get { return new Rot4(AsInt + 2); } }
        public bool IsHorizontal { get { return AsInt % 2 == 1; } }
        public IntVec3 FacingCell { get { return AsInt == 0 ? IntVec3.North : AsInt == 1 ? IntVec3.East : AsInt == 2 ? IntVec3.South : IntVec3.West; } }
        public IntVec3 RighthandCell { get { return new Rot4(AsInt + 1).FacingCell; } }
    }
    public struct CellRect : IEnumerable<IntVec3>
    {
        public int minX, maxX, minZ, maxZ;
        public CellRect(int x, int z, int w, int h) { minX = x; minZ = z; maxX = x + w - 1; maxZ = z + h - 1; }
        public static CellRect FromLimits(int x0, int z0, int x1, int z1) { CellRect r = new CellRect(); r.minX = Math.Min(x0, x1); r.minZ = Math.Min(z0, z1); r.maxX = Math.Max(x0, x1); r.maxZ = Math.Max(z0, z1); return r; }
        public static CellRect CenteredOn(IntVec3 c, int r) { return FromLimits(c.x - r, c.z - r, c.x + r, c.z + r); }
        public static CellRect CenteredOn(IntVec3 c, int w, int h) { return new CellRect(c.x - w / 2, c.z - h / 2, w, h); }
        public int Width { get { return maxX - minX + 1; } }
        public int Height { get { return maxZ - minZ + 1; } }
        public int Area { get { return Width * Height; } }
        public IntVec3 CenterCell { get { return new IntVec3(minX + Width / 2, 0, minZ + Height / 2); } }
        public Vector3 CenterVector3 { get { return new Vector3((minX + maxX + 1) / 2f, 0, (minZ + maxZ + 1) / 2f); } }
        public bool Contains(IntVec3 c) { return c.x >= minX && c.x <= maxX && c.z >= minZ && c.z <= maxZ; }
        public CellRect ExpandedBy(int d) { return FromLimits(minX - d, minZ - d, maxX + d, maxZ + d); }
        public CellRect ContractedBy(int d) { return FromLimits(minX + d, minZ + d, maxX - d, maxZ - d); }
        public bool Overlaps(CellRect o) { return minX <= o.maxX && maxX >= o.minX && minZ <= o.maxZ && maxZ >= o.minZ; }
        public bool IsOnEdge(IntVec3 c) { return Contains(c) && (c.x == minX || c.x == maxX || c.z == minZ || c.z == maxZ); }
        public IEnumerable<IntVec3> Cells { get { for (int z = minZ; z <= maxZ; z++) for (int x = minX; x <= maxX; x++) yield return new IntVec3(x, 0, z); } }
        public IEnumerable<IntVec3> EdgeCells { get { foreach (IntVec3 c in Cells) if (IsOnEdge(c)) yield return c; } }
        public IntVec3 RandomCell { get { return new IntVec3(Rand.RangeInclusive(minX, maxX), 0, Rand.RangeInclusive(minZ, maxZ)); } }
        public IEnumerator<IntVec3> GetEnumerator() { return Cells.GetEnumerator(); }
        IEnumerator IEnumerable.GetEnumerator() { return GetEnumerator(); }
        public override string ToString() { return "[" + minX + "," + minZ + " - " + maxX + "," + maxZ + "]"; }
    }
    public static class Rand
    {
        public static System.Random r = new System.Random(1);
        public static float Value { get { return (float)r.NextDouble(); } }
        public static int Int { get { return r.Next(); } }
        public static bool Bool { get { return r.Next(2) == 0; } }
        public static bool Chance(float f) { return Value < f; }
        public static int Range(int a, int b) { return b <= a ? a : r.Next(a, b); }
        public static float Range(float a, float b) { return a + (b - a) * Value; }
        public static int RangeInclusive(int a, int b) { return Range(a, b + 1); }
        public static int Sign { get { return Bool ? 1 : -1; } }
    }
    public static class Log { public static void ErrorOnce(string s, int k) { Console.Error.WriteLine("ERR " + s); } public static void Error(string s) { Console.Error.WriteLine("ERR " + s); } public static void Warning(string s) { Console.Error.WriteLine("WARN " + s); } public static void Message(string s) { } }
    public class Thing
    {
        public ThingDef def; public ThingDef stuff; public IntVec3 Position; public Map map; public bool Spawned; public Rot4 Rotation;
        public Vector3 DrawPos { get { return Position.ToVector3Shifted(); } }
        public void Destroy(DestroyMode m = DestroyMode.Vanish) { if (map != null) map.Remove(this); }
        public void DeSpawn(DestroyMode m = DestroyMode.Vanish) { Destroy(m); }
        public CellRect OccupiedRect() { return GenAdj.OccupiedRect(Position, Rotation, def.size); }
    }
    public class Building : Thing { }
    public class Plant : Thing { public float Growth; }
    public class ListerThings
    {
        public Map map;
        public List<Thing> ThingsOfDef(ThingDef d) { List<Thing> l = new List<Thing>(); foreach (Thing t in map.things) if (t.def == d) l.Add(t); return l; }
        public List<Thing> AllThings { get { return map.things; } }
    }
    public class TerrainGrid
    {
        public Map map; public TerrainDef[] grid;
        public void SetTerrain(IntVec3 c, TerrainDef t) { grid[map.Index(c)] = t; }
        public TerrainDef TerrainAt(IntVec3 c) { return grid[map.Index(c)]; }
    }
    public class RoofDef : Def { }
    public class RoofGrid { public HashSet<IntVec3> roofed = new HashSet<IntVec3>(); public bool Roofed(IntVec3 c) { return roofed.Contains(c); } public void SetRoof(IntVec3 c, RoofDef d) { if (d == null) roofed.Remove(c); else roofed.Add(c); } }
    public class Map
    {
        public IntVec3 Size; public List<Thing> things = new List<Thing>(); public Building[] edifice;
        public TerrainGrid terrainGrid; public ListerThings listerThings; public RoofGrid roofGrid = new RoofGrid();
        public Map(int w, int h)
        {
            Size = new IntVec3(w, 1, h); edifice = new Building[w * h];
            terrainGrid = new TerrainGrid { map = this, grid = new TerrainDef[w * h] }; listerThings = new ListerThings { map = this };
        }
        public int Index(IntVec3 c) { return c.z * Size.x + c.x; }
        public IntVec3 Center { get { return new IntVec3(Size.x / 2, 0, Size.z / 2); } }
        public int Area { get { return Size.x * Size.z; } }
        public IEnumerable<IntVec3> AllCells { get { for (int z = 0; z < Size.z; z++) for (int x = 0; x < Size.x; x++) yield return new IntVec3(x, 0, z); } }
        public void Remove(Thing t)
        {
            things.Remove(t);
            foreach (IntVec3 c in t.OccupiedRect()) if (c.InBounds(this) && edifice[Index(c)] == t) edifice[Index(c)] = null;
            t.Spawned = false;
        }
    }
    public static class GenAdj
    {
        public static IntVec3[] CardinalDirections = { IntVec3.North, IntVec3.East, IntVec3.South, IntVec3.West };
        public static IntVec3[] AdjacentCells = { IntVec3.North, IntVec3.East, IntVec3.South, IntVec3.West, new IntVec3(1, 0, 1), new IntVec3(1, 0, -1), new IntVec3(-1, 0, -1), new IntVec3(-1, 0, 1) };
        public static IntVec3[] AdjacentCellsAndInside = { new IntVec3(0, 0, 0), IntVec3.North, IntVec3.East, IntVec3.South, IntVec3.West, new IntVec3(1, 0, 1), new IntVec3(1, 0, -1), new IntVec3(-1, 0, -1), new IntVec3(-1, 0, 1) };
        public static CellRect OccupiedRect(IntVec3 c, Rot4 rot, IntVec2 size)
        {
            int w = rot.IsHorizontal ? size.z : size.x, h = rot.IsHorizontal ? size.x : size.z;
            return new CellRect(c.x - (w - 1) / 2, c.z - (h - 1) / 2, w, h);
        }
    }
    public static class GenRadial
    {
        public static IEnumerable<IntVec3> RadialCellsAround(IntVec3 c, float r, bool center)
        {
            int n = (int)Math.Ceiling(r);
            for (int z = -n; z <= n; z++) for (int x = -n; x <= n; x++) if (x * x + z * z <= r * r && (center || x != 0 || z != 0)) yield return new IntVec3(c.x + x, 0, c.z + z);
        }
    }
    public static class ThingMaker
    {
        public static Thing MakeThing(ThingDef d, ThingDef stuff = null) { Thing t = d.defName.StartsWith("Plant") ? (Thing)new Plant() : new Building(); t.def = d; t.stuff = stuff; return t; }
    }
    public enum WipeMode { Vanish }
    public static class GenSpawn
    {
        public static Thing Spawn(ThingDef d, IntVec3 c, Map m) { return Spawn(ThingMaker.MakeThing(d), c, m, Rot4.North); }
        public static Thing Spawn(ThingDef d, IntVec3 c, Map m, WipeMode w) { return Spawn(d, c, m); }
        public static Thing Spawn(Thing t, IntVec3 c, Map m) { return Spawn(t, c, m, Rot4.North); }
        public static Thing Spawn(Thing t, IntVec3 c, Map m, Rot4 rot, WipeMode w = WipeMode.Vanish, bool respawning = false)
        {
            t.Position = c; t.map = m; t.Rotation = rot; t.Spawned = true;
            foreach (IntVec3 q in t.OccupiedRect())
            {
                if (!q.InBounds(m)) continue;
                Building old = m.edifice[m.Index(q)];
                if (old != null) { m.Remove(old); Program.Overwrites++; }
                m.edifice[m.Index(q)] = t as Building;
            }
            m.things.Add(t);
            return t;
        }
    }
    public static class GridsUtility
    {
        public static bool InBounds(this IntVec3 c, Map m) { return c.x >= 0 && c.z >= 0 && c.x < m.Size.x && c.z < m.Size.z; }
        public static Building GetEdifice(this IntVec3 c, Map m) { return c.InBounds(m) ? m.edifice[m.Index(c)] : null; }
        public static Building GetFirstBuilding(this IntVec3 c, Map m) { return c.GetEdifice(m); }
        public static TerrainDef GetTerrain(this IntVec3 c, Map m) { return m.terrainGrid.TerrainAt(c); }
        public static Plant GetPlant(this IntVec3 c, Map m) { return null; }
        public static Thing GetFirstItem(this IntVec3 c, Map m) { return null; }
        public static bool Standable(this IntVec3 c, Map m) { Building b = c.GetEdifice(m); return c.InBounds(m) && (b == null || b.def.passability != Traversability.Impassable); }
        public static bool Walkable(this IntVec3 c, Map m) { return c.Standable(m); }
        public static int DistanceToEdge(this IntVec3 c, Map m) { return Math.Min(Math.Min(c.x, c.z), Math.Min(m.Size.x - 1 - c.x, m.Size.z - 1 - c.z)); }
        public static IntVec3 ToIntVec3(this Vector3 v) { return new IntVec3((int)Math.Floor(v.x), 0, (int)Math.Floor(v.z)); }
        public static void Shuffle<T>(this IList<T> l) { for (int i = l.Count - 1; i > 0; i--) { int j = Rand.Range(0, i + 1); T t = l[i]; l[i] = l[j]; l[j] = t; } }
        public static T RandomElement<T>(this IList<T> l) { return l[Rand.Range(0, l.Count)]; }
        public static T RandomElement<T>(this IEnumerable<T> l) { List<T> a = l.ToList(); return a[Rand.Range(0, a.Count)]; }
        public static bool NullOrEmpty(this string s) { return string.IsNullOrEmpty(s); }
        public static bool NullOrEmpty<T>(this ICollection<T> s) { return s == null || s.Count == 0; }
    }
    public static class Vector3Utility
    {
        public static Vector3 FromAngleFlat(float a) { float r = a * Mathf.Deg2Rad; return new Vector3((float)Math.Sin(r), 0f, (float)Math.Cos(r)); }
        public static float AngleFlat(this Vector3 v) { return v.x == 0 && v.z == 0 ? 0f : Mathf.Atan2(v.x, v.z) * Mathf.Rad2Deg; }
    }
}

namespace Verse.Noise
{
    public enum QualityMode { Low, Medium, High }
    // value noise in -1..1, smooth, so floors come out in patches the way Perlin's do
    public class Perlin
    {
        double f; int seed, oct;
        public Perlin(double freq, double lac, double pers, int octaves, int seed, QualityMode q) { f = freq; this.seed = seed; oct = octaves; }
        double H(int x, int z) { unchecked { int h = x * 374761393 + z * 668265263 + seed * 2147483; h = (h ^ (h >> 13)) * 1274126177; return ((h ^ (h >> 16)) & 0xffff) / 32767.5 - 1.0; } }
        double N(double x, double z)
        {
            int x0 = (int)Math.Floor(x), z0 = (int)Math.Floor(z); double tx = x - x0, tz = z - z0;
            tx = tx * tx * (3 - 2 * tx); tz = tz * tz * (3 - 2 * tz);
            double a = H(x0, z0) + (H(x0 + 1, z0) - H(x0, z0)) * tx, b = H(x0, z0 + 1) + (H(x0 + 1, z0 + 1) - H(x0, z0 + 1)) * tx;
            return a + (b - a) * tz;
        }
        public double GetValue(double x, double y, double z)
        {
            double s = 0, amp = 1, fr = f, tot = 0;
            for (int i = 0; i < oct; i++) { s += N(x * fr + i * 17.3, z * fr + i * 31.1) * amp; tot += amp; amp *= 0.5; fr *= 2; }
            return s / tot * 1.6;
        }
    }
}

namespace RimWorld
{
    using Verse;
    public static class ThingDefOf { public static ThingDef Wall; public static ThingDef Filth_RubbleRock; }
    public static class TerrainDefOf { public static TerrainDef Soil; }
    public static class RoofDefOf { public static RoofDef RoofRockThin = new RoofDef(), RoofRockThick = new RoofDef(), RoofConstructed = new RoofDef(); }
}
