// EVERY PLACE ITS OWN OVERLAY (the user, 10 Dec: "most of them are the same overlays with different colors"). The
// filters (PitFilters.cs) shared ten motifs among 94 places; now each place's first motif is a pattern of its own,
// painted here in code and tiling seamlessly: leaves for the garden, honeycomb for the apiary, keys for the hotel,
// film for the cinema, footprints for the lost-property office, and so on. Its colour, size and drift stay the
// table's. C# 5.
using System;
using System.Collections.Generic;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static partial class PitFilters
    {
        delegate float Glyph(float u, float v, float w);

        static readonly Dictionary<string, Texture2D> own = new Dictionary<string, Texture2D>();

        // The place's own pattern, or null for none.
        static Texture2D Own(string key)
        {
            if (key == null) return null;
            Texture2D t;
            if (own.TryGetValue(key, out t)) return t;
            try { lastPx = null; t = MakeOwn(key); if (t != null) Patches(key, lastPx); }      // and its patches, from the same pixels
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a place's own overlay (" + key + "): " + e, 81224301); t = null; }
            own[key] = t;
            return t;
        }

        // ---- the second motif, laid out the place's own way: the same kind of thing (bubbles, motes, flakes...) but
        // stamped with the place's own seed, number and sizes, so no two places' second patterns are the same
        static readonly Dictionary<string, Texture2D> variants = new Dictionary<string, Texture2D>();

        static Texture2D Variant(string key, PitMotif kind)
        {
            if (key == null) return null;
            string id = key + "/" + (int)kind;
            Texture2D t;
            if (variants.TryGetValue(id, out t)) return t;
            int h = 23;
            for (int i = 0; i < key.Length; i++) h = h * 37 + key[i];
            System.Random r = new System.Random(h);
            float n = 0.6f + (float)r.NextDouble(), s = 0.7f + (float)r.NextDouble() * 0.7f;
            int seed = r.Next(1, 100000);
            try
            {
                switch (kind)
                {
                    case PitMotif.Bubbles: t = Stamped(seed, Mathf.RoundToInt(14 * n), 3f * s, 10f * s, Bubble); break;
                    case PitMotif.Motes: t = Stamped(seed, Mathf.RoundToInt(40 * n), 1.5f * s, 4f * s, Mote); break;
                    case PitMotif.Specks: t = Stamped(seed, Mathf.RoundToInt(130 * n), 0.8f * s, 1.7f * s, Speck); break;
                    case PitMotif.Sparkle: t = Stamped(seed, Mathf.RoundToInt(16 * n), 6f * s, 13f * s, Star); break;
                    case PitMotif.Ripples: t = Stamped(seed, Mathf.Max(3, Mathf.RoundToInt(6 * n)), 18f * s, 40f * s, Rings); break;
                    case PitMotif.Streaks: t = Stamped(seed, Mathf.RoundToInt(28 * n), 12f * s, 32f * s, Streak); break;
                    case PitMotif.Flakes: t = Stamped(seed, Mathf.RoundToInt(18 * n), 5f * s, 12f * s, Flake); break;
                    default: t = null; break;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a place's second overlay (" + key + "): " + e, 81224302); t = null; }
            variants[id] = t;
            return t;
        }

        static Texture2D MakeOwn(string key)
        {
            switch (key)
            {
                // the sea's own places
                case "Garden": return S(1, 12, 10f, 17f, Leaf, true);
                case "Reef": return S(2, 14, 8f, 14f, Polyp, true);
                case "Kelp": return Field(KelpBands);
                case "Ice": return S(4, 12, 9f, 16f, HexCell, true);
                case "Glass": return S(5, 14, 9f, 18f, Shard, true);
                case "City": return Field(Windows);
                case "TownHall": return S(7, 10, 12f, 18f, Flag, false);
                case "WhaleFall": return S(8, 10, 12f, 18f, Bone, true);
                case "Brinicle": return S(9, 10, 12f, 20f, Snowflake, true);
                case "Twilight": return S(10, 9, 12f, 18f, Moon, true);
                case "Bloom": return S(11, 18, 6f, 11f, Petal, true);
                case "Amber": return S(12, 9, 11f, 16f, Insect, true);
                case "Aurora": return Field(Ribbon);
                case "Vents": return S(14, 10, 12f, 18f, Plume, false);
                case "Lava": return Field(Veins);
                case "Tar": return S(16, 12, 10f, 18f, Blot, true);
                case "Sulphur": return S(17, 20, 8f, 14f, Needle, true);
                case "Dark": return S(18, 10, 9f, 14f, Eyes, false);
                case "Curtain": return Field(Drape);
                case "BrineLake": return Field(Wavelets);
                case "Sponges": return Field(Pores);
                case "Bone": return S(22, 10, 12f, 20f, Rib, true);
                case "Graveyard": return S(23, 9, 12f, 18f, Anchor, true);
                case "Kraken": return S(24, 14, 8f, 13f, Sucker, true);
                case "Pearl": return S(25, 16, 6f, 12f, Pearl, false);
                case "Mirror": return S(26, 12, 9f, 16f, Gem, true);
                case "Prism": return S(27, 10, 12f, 20f, Arc, true);
                case "Fossil": return S(28, 10, 11f, 18f, Ammonite, true);
                case "Starfall": return S(29, 10, 10f, 18f, Comet, true);
                case "Unbottom": return S(30, 8, 14f, 22f, Spiral, true);
                case "Leviathan": return Field(Scales);
                case "Hollow": return S(32, 12, 9f, 18f, Crater, false);
                case "Maw": return S(33, 22, 6f, 11f, Tooth, true);
                case "DrownedSky": return S(34, 10, 12f, 20f, Cloud, false);
                case "Heart": return S(35, 12, 9f, 15f, Heart, true);
                case "Eye": return S(36, 8, 14f, 22f, Iris, false);
                // the drowned buildings
                case "Hall": return Field(Tiles);
                case "Library": return S(38, 12, 10f, 16f, Book, true);
                case "GlassGarden": return S(39, 12, 9f, 15f, Flower, true);
                case "BellField": return S(40, 12, 10f, 16f, Bell, true);
                case "Orchard": return S(41, 14, 8f, 13f, Apple, true);
                case "Underside": return S(42, 12, 10f, 16f, Chain, true);
                case "Kitchen": return S(43, 12, 10f, 16f, Ladle, true);
                case "Salt": return S(44, 16, 7f, 12f, Cube, true);
                case "Wishes": return S(45, 18, 6f, 11f, Coin, false);
                case "Aquarium": return S(46, 12, 10f, 16f, Fish, true);
                case "Lost": return S(47, 14, 8f, 13f, Steps, true);
                case "Bath": return S(48, 12, 9f, 15f, Suds, true);
                case "Stage": return S(49, 10, 11f, 17f, Mask, true);
                case "Clock": return S(50, 9, 12f, 20f, ClockFace, false);
                case "Stars": return S(51, 16, 6f, 13f, Star5, true);
                case "Nursery": return S(52, 12, 9f, 15f, Rattle, true);
                case "Post": return S(53, 12, 10f, 16f, Envelope, true);
                case "Fair": return S(54, 12, 10f, 16f, Ticket, true);
                case "Menagerie": return S(55, 14, 8f, 13f, Paw, true);
                case "Station": return Field(Rails);
                case "Lighthouse": return S(57, 8, 16f, 24f, Beam, true);
                case "Lido": return S(58, 12, 9f, 15f, Buoy, true);
                case "Store": return S(59, 12, 10f, 15f, Tag, true);
                case "Planetarium": return S(60, 10, 11f, 18f, Planet, true);
                case "Ballroom": return S(61, 14, 9f, 14f, Note, true);
                case "Launderette": return S(62, 12, 10f, 15f, Shirt, true);
                case "School": return S(63, 14, 10f, 16f, Pencil, true);
                case "Greenhouse": return S(64, 14, 8f, 13f, Sprout, true);
                case "Cinema": return Field(Film);
                case "Toyshop": return S(66, 14, 8f, 13f, Block, true);
                case "Bakery": return S(67, 12, 9f, 15f, Bun, true);
                case "Studio": return S(68, 10, 11f, 17f, Clapper, true);
                case "Hotel": return S(69, 12, 10f, 16f, Key, true);
                case "Rink": return S(70, 12, 10f, 16f, Blade, true);
                case "Parlour": return S(71, 12, 9f, 15f, Cone, true);
                case "Barber": return S(72, 12, 10f, 16f, Comb, true);
                case "Chemist": return S(73, 12, 10f, 16f, Bottle, true);
                case "Tailor": return S(74, 16, 7f, 12f, Button, true);
                case "Bandstand": return Field(Staff);
                case "Exchange": return S(76, 14, 8f, 14f, Arrow, false);
                case "Printworks": return Field(TypeRows);
                case "Waxworks": return Field(Drips);
                case "FireStation": return S(79, 12, 9f, 15f, Flame, false);
                case "Pawnshop": return S(80, 12, 9f, 14f, Balls, true);
                case "Lanes": return S(81, 12, 9f, 15f, Pin, true);
                case "Hospital": return S(82, 12, 9f, 15f, Cross, true);
                case "Weather": return S(83, 40, 5f, 9f, Rain, false);
                case "Garage": return S(84, 10, 11f, 18f, Gear, true);
                case "Boatyard": return Field(Grain);
                case "Mill": return S(86, 12, 10f, 16f, Wheat, true);
                case "Pottery": return S(87, 12, 10f, 16f, Vase, true);
                case "Smithy": return S(88, 10, 11f, 17f, Anvil, true);
                case "Brewery": return S(89, 12, 10f, 15f, Barrel, true);
                case "Dairy": return S(90, 16, 7f, 12f, Drop, true);
                case "Ropewalk": return Field(Twist);
                case "Apiary": return Field(Honeycomb);
                case "Canal": return S(93, 12, 9f, 15f, Pad, true);
                case "Loft": return S(94, 12, 10f, 17f, Feather, true);
            }
            return null;
        }

        // ---- stamping glyphs, each turned its own way
        static Texture2D S(int seed, int count, float rMin, float rMax, Glyph g, bool spin)
        {
            System.Random rnd = new System.Random(seed * 7919 + 13);
            float[] a = new float[N * N];
            for (int i = 0; i < count; i++)
            {
                float cx = (float)rnd.NextDouble() * N, cy = (float)rnd.NextDouble() * N;
                float r = rMin + (float)rnd.NextDouble() * (rMax - rMin);
                float ang = spin ? (float)rnd.NextDouble() * Tau : 0f, cs = Mathf.Cos(ang), sn = Mathf.Sin(ang);
                float w = 1.4f / r + 0.03f;
                int reach = Mathf.CeilToInt(r * 1.6f) + 2;
                for (int dy = -reach; dy <= reach; dy++)
                    for (int dx = -reach; dx <= reach; dx++)
                    {
                        int x = ((int)cx + dx + N * 4) % N, y = ((int)cy + dy + N * 4) % N;
                        float fx = ((int)cx + dx + 0.5f - cx) / r, fy = ((int)cy + dy + 0.5f - cy) / r;
                        float u = fx * cs + fy * sn, v = -fx * sn + fy * cs;
                        float val = g(u, v, w);
                        if (val > a[y * N + x]) a[y * N + x] = val;
                    }
            }
            Texture2D t = NewTex();
            Color32[] px = new Color32[N * N];
            for (int i = 0; i < px.Length; i++) px[i] = new Color32(255, 255, 255, (byte)(Mathf.Clamp01(a[i]) * 255f));
            lastPx = px;
            t.SetPixels32(px);
            t.Apply(false, true);
            return t;
        }

        // ---- helpers, in the glyph's own units (its radius is 1)
        static float Len(float x, float y) { return Mathf.Sqrt(x * x + y * y); }
        static float Ln(float d, float w) { return Mathf.Clamp01(1f - Mathf.Abs(d) / w); }
        static float Inside(float sd, float w) { return Mathf.Clamp01(0.5f - sd / w); }
        static float Shape(float sd, float w, float fill) { return Mathf.Max(Inside(sd, w) * fill, Ln(sd, w) * 0.9f); }
        static float Circ(float u, float v, float cx, float cy, float r) { return Len(u - cx, v - cy) - r; }
        static float Ell(float u, float v, float cx, float cy, float rx, float ry) { return (Len((u - cx) / rx, (v - cy) / ry) - 1f) * Mathf.Min(rx, ry); }
        static float Box(float u, float v, float cx, float cy, float hx, float hy) { return Mathf.Max(Mathf.Abs(u - cx) - hx, Mathf.Abs(v - cy) - hy); }
        static float Seg(float px, float py, float ax, float ay, float bx, float by)
        {
            float dx = bx - ax, dy = by - ay, l = dx * dx + dy * dy;
            float t = l <= 0f ? 0f : Mathf.Clamp01(((px - ax) * dx + (py - ay) * dy) / l);
            return Len(px - ax - dx * t, py - ay - dy * t);
        }
        // a convex polygon's distance (outside positive), corners given as x, y pairs either way round
        static float Poly(float u, float v, params float[] xy)
        {
            int n = xy.Length / 2;
            float area = 0f;
            for (int i = 0; i < n; i++) { int j = (i + 1) % n; area += xy[i * 2] * xy[j * 2 + 1] - xy[j * 2] * xy[i * 2 + 1]; }
            float sign = area >= 0f ? 1f : -1f, sd = -9f;
            for (int i = 0; i < n; i++)
            {
                int j = (i + 1) % n;
                float ex = xy[j * 2] - xy[i * 2], ey = xy[j * 2 + 1] - xy[i * 2 + 1], l = Len(ex, ey);
                if (l <= 0f) continue;
                float d = ((u - xy[i * 2]) * ey - (v - xy[i * 2 + 1]) * ex) / l * sign;
                if (d > sd) sd = d;
            }
            return sd;
        }
        static float Frac(float x) { return x - Mathf.Floor(x); }
        static float Hash(int a, int b) { return Frac(Mathf.Sin(a * 12.9898f + b * 78.233f) * 43758.547f); }

        // ---- the glyphs
        static float Leaf(float u, float v, float w)
        {
            float sd = Ell(u, v, 0f, 0f, 1f, 0.42f);
            float rib = Ln(v, w) * (Mathf.Abs(u) < 0.95f ? 1f : 0f), vein = Ln(Frac((u + Mathf.Abs(v) * 0.8f) * 3f) - 0.5f, 0.06f) * Inside(sd, w) * 0.4f;
            return Mathf.Max(Shape(sd, w, 0.35f), Mathf.Max(rib * 0.9f, vein));
        }
        static float Polyp(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u);
            float arm = Mathf.Pow(0.5f + 0.5f * Mathf.Cos(8f * a), 24f) * (L < 0.8f ? 1f : 0f) * 0.8f;
            float tip = 0f;
            for (int k = 0; k < 8; k++) { float t = k * Tau / 8f; tip = Mathf.Max(tip, Inside(Circ(u, v, Mathf.Cos(t) * 0.85f, Mathf.Sin(t) * 0.85f, 0.13f), w)); }
            return Mathf.Max(Mathf.Max(arm, tip * 0.9f), Inside(L - 0.22f, w) * 0.9f);
        }
        static float HexCell(float u, float v, float w)
        {
            float d = Mathf.Max(Mathf.Abs(u) * 0.866f + Mathf.Abs(v) * 0.5f, Mathf.Abs(v));
            return Mathf.Max(Ln(d - 0.9f, w), Mathf.Max(Ln(d - 0.55f, w) * 0.5f, d < 0.9f ? 0.1f : 0f));
        }
        static float Shard(float u, float v, float w) { return Shape(Poly(u, v, 0f, 1f, -0.8f, -0.6f, 0.9f, -0.35f), w, 0.3f); }
        static float Flag(float u, float v, float w)
        {
            float pole = Ln(u + 0.7f, w) * (v > -1f && v < 0.9f ? 1f : 0f);
            float cloth = Poly(u + 0.0f, v - 0.08f * Mathf.Sin(u * 6f), -0.7f, 0.85f, 0.8f, 0.85f, 0.8f, 0.2f, -0.7f, 0.2f);
            return Mathf.Max(pole, Shape(cloth, w, 0.5f));
        }
        static float Bone(float u, float v, float w)
        {
            float sd = Mathf.Min(Seg(u, v, -0.6f, 0f, 0.6f, 0f) - 0.16f,
                Mathf.Min(Mathf.Min(Circ(u, v, -0.7f, 0.18f, 0.2f), Circ(u, v, -0.7f, -0.18f, 0.2f)), Mathf.Min(Circ(u, v, 0.7f, 0.18f, 0.2f), Circ(u, v, 0.7f, -0.18f, 0.2f))));
            return Shape(sd, w, 0.6f);
        }
        static float Snowflake(float u, float v, float w)
        {
            float L = Len(u, v);
            if (L > 1f) return 0f;
            float a = Mathf.Atan2(v, u) * Mathf.Rad2Deg;
            float ad = Mathf.Abs(Frac((a + 30f) / 60f) * 60f - 30f) * Mathf.Deg2Rad;
            float along = L * Mathf.Cos(ad), off = L * Mathf.Sin(ad);
            float arm = Ln(off, w);
            float br = 0f;
            for (int k = 1; k <= 2; k++) { float at = 0.3f + k * 0.22f; br = Mathf.Max(br, Ln(off - (along - at) * 0.9f, w) * (along > at && off < 0.25f ? 1f : 0f)); }
            return Mathf.Max(arm, br) * 0.9f;
        }
        static float Moon(float u, float v, float w) { return Shape(Mathf.Max(Len(u, v) - 0.85f, -(Len(u - 0.38f, v - 0.22f) - 0.72f)), w, 0.6f); }
        static float Petal(float u, float v, float w) { return Shape(Ell(u, v, 0f, 0f, 0.42f, 1f), w, 0.5f); }
        static float Insect(float u, float v, float w)
        {
            float body = Mathf.Min(Ell(u, v, 0f, -0.15f, 0.24f, 0.55f), Circ(u, v, 0f, 0.55f, 0.17f));
            float legs = 9f;
            for (int k = -1; k <= 1; k++) { float y = -0.1f + k * 0.25f; legs = Mathf.Min(legs, Mathf.Min(Seg(u, v, 0f, y, 0.65f, y + 0.2f * k - 0.1f), Seg(u, v, 0f, y, -0.65f, y + 0.2f * k - 0.1f))); }
            float wing = Mathf.Min(Ell(u, v, 0.3f, 0.05f, 0.25f, 0.5f), Ell(u, v, -0.3f, 0.05f, 0.25f, 0.5f));
            return Mathf.Max(Shape(body, w, 0.7f), Mathf.Max(Ln(legs, w) * 0.7f, Ln(wing, w) * 0.5f));
        }
        static float Plume(float u, float v, float w)
        {
            float sd = Mathf.Min(Circ(u, v, 0f, -0.65f, 0.22f), Mathf.Min(Circ(u, v, 0.12f, -0.15f, 0.33f), Circ(u, v, -0.05f, 0.45f, 0.45f)));
            return Inside(sd, w * 3f) * (0.65f - 0.25f * v);
        }
        static float Blot(float u, float v, float w)
        {
            float a = Mathf.Atan2(v, u);
            float r = 0.6f + 0.12f * Mathf.Sin(3f * a + 1f) + 0.08f * Mathf.Sin(5f * a + 2f) + 0.05f * Mathf.Sin(9f * a);
            float drops = Mathf.Min(Circ(u, v, 0.85f, 0.3f, 0.09f), Circ(u, v, -0.4f, -0.85f, 0.07f));
            return Mathf.Max(Inside(Len(u, v) - r, w) * 0.75f, Inside(drops, w) * 0.75f);
        }
        static float Needle(float u, float v, float w) { return Shape(Poly(u, v, 0f, 1f, 0.13f, 0f, 0f, -1f, -0.13f, 0f), w, 0.7f); }
        static float Eyes(float u, float v, float w)
        {
            float a = Mathf.Exp(-(Len(u - 0.35f, v) / 0.16f) * (Len(u - 0.35f, v) / 0.16f)), b = Mathf.Exp(-(Len(u + 0.35f, v) / 0.16f) * (Len(u + 0.35f, v) / 0.16f));
            return Mathf.Max(a, b) * 0.95f;
        }
        static float Rib(float u, float v, float w)
        {
            if (v < -0.35f) return 0f;
            float L = Len(u, v + 0.7f);
            return Mathf.Max(Ln(L - 0.95f, w * 1.6f), Mathf.Max(Ln(L - 0.7f, w * 1.4f) * 0.8f, Ln(L - 0.45f, w * 1.2f) * 0.6f));
        }
        static float Anchor(float u, float v, float w)
        {
            float ring = Ln(Circ(u, v, 0f, 0.78f, 0.15f), w);
            float shank = Ln(Seg(u, v, 0f, 0.62f, 0f, -0.75f), w * 1.4f);
            float stock = Ln(Seg(u, v, -0.4f, 0.45f, 0.4f, 0.45f), w * 1.3f);
            float arc = v < -0.1f ? Ln(Circ(u, v, 0f, -0.1f, 0.65f), w * 1.4f) : 0f;
            float flukes = Mathf.Max(Inside(Poly(u, v, -0.65f, -0.1f, -0.85f, 0.05f, -0.6f, -0.3f), w), Inside(Poly(u, v, 0.65f, -0.1f, 0.85f, 0.05f, 0.6f, -0.3f), w));
            return Mathf.Max(Mathf.Max(ring, shank), Mathf.Max(Mathf.Max(stock, arc), flukes)) * 0.9f;
        }
        static float Sucker(float u, float v, float w)
        {
            float a = Mathf.Max(Ln(Circ(u, v, -0.5f, 0f, 0.42f), w), Ln(Circ(u, v, 0.5f, 0f, 0.42f), w));
            float b = Mathf.Max(Inside(Circ(u, v, -0.5f, 0f, 0.12f), w), Inside(Circ(u, v, 0.5f, 0f, 0.12f), w));
            return Mathf.Max(a, b * 0.7f);
        }
        static float Pearl(float u, float v, float w)
        {
            float L = Len(u, v);
            if (L > 1f) return 0f;
            float shine = Mathf.Exp(-(Len(u + 0.35f, v - 0.35f) / 0.25f) * (Len(u + 0.35f, v - 0.35f) / 0.25f));
            return Mathf.Max(Inside(L - 0.85f, w) * (0.35f + 0.3f * (1f - L)), shine);
        }
        static float Gem(float u, float v, float w)
        {
            float sd = Poly(u, v, 0f, -1f, 0.75f, 0.3f, 0.45f, 0.65f, -0.45f, 0.65f, -0.75f, 0.3f);
            float facets = Mathf.Min(Seg(u, v, -0.75f, 0.3f, 0.75f, 0.3f), Mathf.Min(Seg(u, v, -0.2f, 0.3f, 0f, -1f), Seg(u, v, 0.2f, 0.3f, 0f, -1f)));
            return Mathf.Max(Shape(sd, w, 0.25f), Ln(facets, w) * Inside(sd, w) * 0.7f);
        }
        static float Arc(float u, float v, float w)
        {
            if (v < -0.2f) return 0f;
            float L = Len(u, v + 0.2f);
            return Mathf.Max(Ln(L - 0.95f, w * 1.5f), Mathf.Max(Ln(L - 0.75f, w * 1.5f) * 0.8f, Ln(L - 0.55f, w * 1.5f) * 0.6f));
        }
        static float Ammonite(float u, float v, float w)
        {
            float L = Len(u, v);
            if (L > 1f) return 0f;
            float a = Mathf.Atan2(v, u);
            float d = Mathf.Abs(Frac(L * 3f - a / Tau + 0.5f) - 0.5f) / 3f;
            return Mathf.Max(Ln(d, w), Mathf.Pow(0.5f + 0.5f * Mathf.Cos(18f * a), 8f) * 0.35f);
        }
        static float Comet(float u, float v, float w)
        {
            float head = Inside(Circ(u, v, 0.6f, 0f, 0.22f), w);
            float tail = 0f;
            if (u < 0.6f && u > -1f) { float width = 0.25f * (u + 1f) / 1.6f + 0.02f; tail = Ln(v, width) * (0.15f + 0.6f * (u + 1f) / 1.6f); }
            return Mathf.Max(head * 0.95f, tail);
        }
        static float Spiral(float u, float v, float w)
        {
            float L = Len(u, v);
            if (L > 1f) return 0f;
            float a = Mathf.Atan2(v, u);
            float d = Mathf.Abs(Frac(L * 3f - a / Tau + 0.5f) - 0.5f) / 3f;
            return Ln(d, w) * (1f - L * 0.5f);
        }
        static float Scales(float u, float v)
        {
            float row = v * 16f, lv = Frac(row);
            int ry = Mathf.FloorToInt(row);
            float lu = Frac(u * 8f + (ry % 2) * 0.5f);
            float d = Len((lu - 0.5f), lv * 0.5f);
            return Ln(d - 0.5f, 0.05f) * 0.8f;
        }
        static float Crater(float u, float v, float w)
        {
            float L = Len(u, v);
            float lit = u + v > 0f ? 1f : 0.35f;
            return Mathf.Max(Ln(L - 0.8f, w * 2f) * lit, Inside(L - 0.55f, w) * 0.12f);
        }
        static float Tooth(float u, float v, float w) { return Shape(Poly(u, v, -0.5f, -0.6f, 0.5f, -0.6f, 0f, 0.95f), w, 0.65f); }
        static float Cloud(float u, float v, float w)
        {
            float sd = Mathf.Min(Mathf.Min(Circ(u, v, -0.45f, -0.1f, 0.38f), Circ(u, v, 0.05f, 0.12f, 0.5f)), Mathf.Min(Circ(u, v, 0.5f, -0.12f, 0.35f), Box(u, v, 0f, -0.3f, 0.75f, 0.18f)));
            return Shape(sd, w, 0.5f);
        }
        static float Heart(float u, float v, float w)
        {
            float x = u * 1.15f, y = v * 1.15f + 0.15f;
            float f = Mathf.Pow(x * x + y * y - 1f, 3f) - x * x * y * y * y;
            return Mathf.Max(f < 0f ? 0.55f : 0f, Mathf.Clamp01(1f - Mathf.Abs(f) / 0.12f) * 0.9f);
        }
        static float Iris(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u);
            float spokes = L > 0.32f && L < 0.86f ? Mathf.Pow(0.5f + 0.5f * Mathf.Sin(a * 18f + L * 4f), 4f) * 0.45f : 0f;
            return Mathf.Max(Mathf.Max(Ln(L - 0.9f, w), spokes), Inside(L - 0.28f, w) * 0.85f);
        }
        static float Book(float u, float v, float w)
        {
            float l = Box(u, v, -0.46f, 0f, 0.42f, 0.62f), r = Box(u, v, 0.46f, 0f, 0.42f, 0.62f);
            float lines = 0f;
            for (int k = 0; k < 4; k++)
            {
                float y = -0.38f + k * 0.24f;
                if (Mathf.Abs(u + 0.46f) < 0.3f) lines = Mathf.Max(lines, Ln(v - y, w) * 0.5f);
                if (Mathf.Abs(u - 0.46f) < 0.3f) lines = Mathf.Max(lines, Ln(v - y, w) * 0.5f);
            }
            return Mathf.Max(Mathf.Max(Ln(l, w), Ln(r, w)) * 0.9f, Mathf.Max(lines, Inside(Mathf.Min(l, r), w) * 0.15f));
        }
        static float Flower(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u);
            float rr = 0.35f + 0.6f * Mathf.Pow(0.5f + 0.5f * Mathf.Cos(5f * a), 0.7f);
            return Mathf.Max(Shape(L - rr, w, 0.45f), Inside(L - 0.2f, w) * 0.9f);
        }
        static float Bell(float u, float v, float w)
        {
            float body = 9f;
            if (v > -0.6f && v < 0.7f) { float half = 0.28f + 0.42f * Mathf.Pow((0.7f - v) / 1.3f, 2f); body = Mathf.Abs(u) - half; }
            float top = Circ(u, v, 0f, 0.7f, 0.28f);
            float lip = Box(u, v, 0f, -0.62f, 0.78f, 0.08f);
            float sd = Mathf.Min(Mathf.Min(body, top), lip);
            return Mathf.Max(Shape(sd, w, 0.5f), Inside(Circ(u, v, 0f, -0.85f, 0.14f), w) * 0.9f);
        }
        static float Apple(float u, float v, float w)
        {
            float body = Mathf.Min(Circ(u, v, -0.22f, -0.1f, 0.6f), Circ(u, v, 0.22f, -0.1f, 0.6f));
            float stem = Ln(Seg(u, v, 0f, 0.45f, 0.1f, 0.9f), w);
            float leaf = Ell(u, v, 0.32f, 0.78f, 0.25f, 0.1f);
            return Mathf.Max(Shape(body, w, 0.55f), Mathf.Max(stem, Shape(leaf, w, 0.6f)));
        }
        static float Chain(float u, float v, float w) { return Mathf.Max(Ln(Ell(u, v, -0.42f, 0f, 0.55f, 0.3f), w * 1.4f), Ln(Ell(u, v, 0.42f, 0f, 0.55f, 0.3f), w * 1.4f)); }
        static float Ladle(float u, float v, float w) { return Mathf.Max(Shape(Circ(u, v, 0f, -0.45f, 0.45f), w, 0.5f), Ln(Seg(u, v, 0f, 0f, 0.45f, 0.95f), w * 1.3f)); }
        static float Cube(float u, float v, float w)
        {
            float o = Box(u, v, 0f, 0f, 0.7f, 0.7f);
            return Mathf.Max(Shape(o, w, 0.25f), Ln(Box(u, v, 0f, 0f, 0.4f, 0.4f), w) * 0.5f);
        }
        static float Coin(float u, float v, float w)
        {
            float L = Len(u, v);
            return Mathf.Max(Mathf.Max(Ln(L - 0.9f, w), Ln(L - 0.68f, w) * 0.6f), Inside(L - 0.9f, w) * 0.25f);
        }
        static float Fish(float u, float v, float w)
        {
            float body = Mathf.Min(Ell(u, v, 0.1f, 0f, 0.62f, 0.34f), Poly(u, v, -0.45f, 0f, -0.95f, 0.38f, -0.95f, -0.38f));
            return Inside(Circ(u, v, 0.42f, 0.08f, 0.07f), w) > 0.5f ? 0f : Shape(body, w, 0.5f);
        }
        static float Steps(float u, float v, float w) { return Mathf.Max(Shape(Ell(u, v, -0.3f, -0.4f, 0.2f, 0.38f), w, 0.6f), Shape(Ell(u, v, 0.3f, 0.45f, 0.2f, 0.38f), w, 0.6f)); }
        static float Suds(float u, float v, float w)
        {
            return Mathf.Max(Mathf.Max(Ln(Circ(u, v, -0.35f, -0.22f, 0.4f), w), Ln(Circ(u, v, 0.38f, -0.25f, 0.33f), w)), Ln(Circ(u, v, 0f, 0.38f, 0.38f), w)) * 0.9f;
        }
        static float Mask(float u, float v, float w)
        {
            float face = Ell(u, v, 0f, 0f, 0.75f, 0.95f);
            float holes = Mathf.Min(Ell(u, v, -0.3f, 0.22f, 0.2f, 0.12f), Ell(u, v, 0.3f, 0.22f, 0.2f, 0.12f));
            if (holes < 0f) return Ln(holes, w) * 0.9f;
            float mouth = v < -0.3f ? Ln(Circ(u, v, 0f, -0.05f, 0.45f), w) : 0f;
            return Mathf.Max(Shape(face, w, 0.45f), mouth);
        }
        static float ClockFace(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u) * Mathf.Rad2Deg;
            float ad = Mathf.Abs(Frac((a + 15f) / 30f) * 30f - 15f) * Mathf.Deg2Rad;
            float ticks = L > 0.68f && L < 0.84f ? Ln(L * Mathf.Sin(ad), w) : 0f;
            float hands = Mathf.Max(Ln(Seg(u, v, 0f, 0f, 0f, 0.62f), w), Ln(Seg(u, v, 0f, 0f, 0.4f, -0.12f), w * 1.3f));
            return Mathf.Max(Mathf.Max(Ln(L - 0.92f, w), ticks), hands);
        }
        static float Star5(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u) + Mathf.PI / 2f;
            float rr = 0.42f + 0.55f * Mathf.Pow(0.5f + 0.5f * Mathf.Cos(5f * a), 3f);
            return Shape(L - rr, w, 0.7f);
        }
        static float Rattle(float u, float v, float w) { return Mathf.Max(Shape(Circ(u, v, 0f, 0.4f, 0.45f), w, 0.45f), Ln(Seg(u, v, 0f, -0.05f, 0f, -0.95f), w * 1.6f)); }
        static float Envelope(float u, float v, float w)
        {
            float box = Box(u, v, 0f, 0f, 0.9f, 0.58f);
            float flap = Mathf.Min(Seg(u, v, -0.9f, 0.58f, 0f, 0f), Seg(u, v, 0f, 0f, 0.9f, 0.58f));
            return Mathf.Max(Shape(box, w, 0.2f), Ln(flap, w) * 0.8f);
        }
        static float Ticket(float u, float v, float w)
        {
            float sd = Mathf.Max(Box(u, v, 0f, 0f, 0.9f, 0.5f), -Mathf.Min(Circ(u, v, -0.9f, 0f, 0.2f), Circ(u, v, 0.9f, 0f, 0.2f)));
            float perf = Ln(u - 0.45f, w) * (Mathf.Sin(v * 30f) > 0f ? 1f : 0f) * Inside(sd, w);
            return Mathf.Max(Shape(sd, w, 0.3f), perf * 0.8f);
        }
        static float Paw(float u, float v, float w)
        {
            float sd = Mathf.Min(Ell(u, v, 0f, -0.35f, 0.45f, 0.36f),
                Mathf.Min(Mathf.Min(Circ(u, v, -0.5f, 0.25f, 0.17f), Circ(u, v, -0.18f, 0.55f, 0.17f)), Mathf.Min(Circ(u, v, 0.18f, 0.55f, 0.17f), Circ(u, v, 0.5f, 0.25f, 0.17f))));
            return Inside(sd, w) * 0.75f;
        }
        static float Beam(float u, float v, float w)
        {
            if (u < -1f || u > 1f) return 0f;
            float half = 0.08f + 0.35f * (u + 1f) / 2f;
            return Ln(v, half) * (0.2f + 0.5f * (1f - (u + 1f) / 2f));
        }
        static float Buoy(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u);
            float band = Ln(L - 0.68f, 0.2f);
            return band * (Mathf.Cos(4f * a) > 0f ? 0.9f : 0.4f);
        }
        static float Tag(float u, float v, float w)
        {
            float sd = Poly(u, v, -0.9f, -0.45f, 0.5f, -0.45f, 0.9f, 0f, 0.5f, 0.45f, -0.9f, 0.45f);
            if (Circ(u, v, 0.5f, 0f, 0.1f) < 0f) return 0f;
            return Shape(sd, w, 0.4f);
        }
        static float Planet(float u, float v, float w)
        {
            float ring = Ln(Ell(u, v, 0f, 0f, 1f, 0.28f), w * 1.4f);
            if (v > 0f && Len(u, v) < 0.5f) ring = 0f;           // the ring goes behind the planet
            return Mathf.Max(Shape(Len(u, v) - 0.5f, w, 0.55f), ring * 0.8f);
        }
        static float Note(float u, float v, float w)
        {
            float head = Ell(u, v, -0.28f, -0.6f, 0.32f, 0.22f);
            float stem = Seg(u, v, 0.02f, -0.6f, 0.02f, 0.9f);
            float flag = Seg(u, v, 0.02f, 0.9f, 0.42f, 0.5f);
            return Mathf.Max(Inside(head, w) * 0.85f, Ln(Mathf.Min(stem, flag), w) * 0.85f);
        }
        static float Shirt(float u, float v, float w)
        {
            float body = Box(u, v, 0f, -0.2f, 0.45f, 0.7f);
            float sl = Mathf.Min(Poly(u, v, 0.45f, 0.5f, 0.95f, 0.2f, 0.8f, -0.05f, 0.45f, 0.15f), Poly(u, v, -0.45f, 0.5f, -0.95f, 0.2f, -0.8f, -0.05f, -0.45f, 0.15f));
            float sd = Mathf.Min(body, sl);
            if (Poly(u, v, -0.2f, 0.5f, 0.2f, 0.5f, 0f, 0.25f) < 0f) return 0f;     // the collar
            return Shape(sd, w, 0.45f);
        }
        static float Pencil(float u, float v, float w)
        {
            float body = Box(u, v, -0.2f, 0f, 0.7f, 0.15f), tip = Poly(u, v, 0.5f, -0.15f, 0.95f, 0f, 0.5f, 0.15f);
            return Mathf.Max(Shape(Mathf.Min(body, tip), w, 0.5f), Ln(u - 0.5f, w) * (Mathf.Abs(v) < 0.15f ? 0.8f : 0f));
        }
        static float Sprout(float u, float v, float w)
        {
            float stem = Ln(Seg(u, v, 0f, -0.95f, 0f, 0.25f), w * 1.3f);
            float leaves = Mathf.Min(Ell(u, v, -0.36f, 0.38f, 0.36f, 0.17f), Ell(u, v, 0.36f, 0.38f, 0.36f, 0.17f));
            return Mathf.Max(stem, Shape(leaves, w, 0.6f));
        }
        static float Block(float u, float v, float w)
        {
            float o = Box(u, v, 0f, 0f, 0.75f, 0.75f);
            return Mathf.Max(Ln(o, w * 1.6f), Mathf.Max(Ln(Box(u, v, 0f, 0f, 0.48f, 0.48f), w) * 0.5f, Inside(Circ(u, v, 0f, 0f, 0.16f), w) * 0.8f));
        }
        static float Bun(float u, float v, float w)
        {
            float sd = Ell(u, v, 0f, 0f, 0.9f, 0.6f);
            float slash = Mathf.Min(Seg(u, v, -0.5f, -0.25f, 0.1f, 0.25f), Seg(u, v, -0.05f, -0.3f, 0.5f, 0.2f));
            return Mathf.Max(0f, Shape(sd, w, 0.55f) - Ln(slash, w * 1.5f) * 0.45f * Inside(sd, w));
        }
        static float Clapper(float u, float v, float w)
        {
            float board = Box(u, v, 0f, -0.25f, 0.9f, 0.5f), bar = Box(u, v, 0f, 0.5f, 0.9f, 0.14f);
            float stripes = bar < 0f && Frac((u + v) * 2.5f) < 0.5f ? 0.85f : 0f;
            return Mathf.Max(Shape(board, w, 0.2f), Mathf.Max(Ln(bar, w), stripes));
        }
        static float Key(float u, float v, float w)
        {
            float ring = Ln(Circ(u, v, -0.55f, 0f, 0.32f), w * 1.4f);
            float shaft = Ln(Seg(u, v, -0.23f, 0f, 0.95f, 0f), w * 1.3f);
            float teeth = Ln(Mathf.Min(Seg(u, v, 0.68f, 0f, 0.68f, -0.32f), Seg(u, v, 0.88f, 0f, 0.88f, -0.24f)), w * 1.3f);
            return Mathf.Max(ring, Mathf.Max(shaft, teeth)) * 0.9f;
        }
        static float Blade(float u, float v, float w)
        {
            float blade = Ln(Seg(u, v, -0.9f, -0.35f, 0.65f, -0.35f), w * 1.3f);
            float curl = v > -0.35f && u > 0.6f ? Ln(Circ(u, v, 0.62f, -0.1f, 0.25f), w) : 0f;
            float boot = Ln(Poly(u, v, -0.7f, -0.2f, 0.4f, -0.2f, 0.25f, 0.6f, -0.45f, 0.6f), w);
            return Mathf.Max(blade, Mathf.Max(curl, boot)) * 0.9f;
        }
        static float Cone(float u, float v, float w)
        {
            float cone = Poly(u, v, -0.45f, 0.15f, 0.45f, 0.15f, 0f, -1f);
            float waffle = Inside(cone, w) * (Ln(Frac((u + v) * 4f) - 0.5f, 0.12f) + Ln(Frac((u - v) * 4f) - 0.5f, 0.12f)) * 0.3f;
            return Mathf.Max(Mathf.Max(Shape(cone, w, 0.35f), waffle), Shape(Circ(u, v, 0f, 0.45f, 0.45f), w, 0.65f));
        }
        static float Comb(float u, float v, float w)
        {
            float spine = Box(u, v, 0f, 0.5f, 0.9f, 0.14f);
            float teeth = Mathf.Abs(u) < 0.88f && v > -0.75f && v < 0.4f && Frac((u + 1f) * 6f) < 0.45f ? 0.75f : 0f;
            return Mathf.Max(Shape(spine, w, 0.7f), teeth);
        }
        static float Bottle(float u, float v, float w)
        {
            float sd = Mathf.Min(Box(u, v, 0f, -0.3f, 0.45f, 0.55f), Mathf.Min(Box(u, v, 0f, 0.5f, 0.14f, 0.35f), Circ(u, v, 0f, 0.25f, 0.45f)));
            return Mathf.Max(Shape(sd, w, 0.35f), Ln(v + 0.1f, w) * Inside(sd, w) * 0.6f);
        }
        static float Button(float u, float v, float w)
        {
            float L = Len(u, v);
            for (int k = 0; k < 4; k++) if (Circ(u, v, (k % 2 == 0 ? -0.25f : 0.25f), (k < 2 ? -0.25f : 0.25f), 0.1f) < 0f) return 0f;
            return Mathf.Max(Shape(L - 0.85f, w, 0.45f), Ln(L - 0.62f, w) * 0.6f);
        }
        static float Arrow(float u, float v, float w)
        {
            return Mathf.Max(Ln(Seg(u, v, 0f, -0.9f, 0f, 0.4f), w * 1.6f), Shape(Poly(u, v, -0.45f, 0.3f, 0.45f, 0.3f, 0f, 0.95f), w, 0.7f));
        }
        static float Flame(float u, float v, float w)
        {
            float wob = 0.08f * Mathf.Sin(v * 5f);
            float sd = Mathf.Min(Circ(u + wob, v, 0f, -0.35f, 0.5f), Poly(u + wob, v, -0.47f, -0.25f, 0.47f, -0.25f, 0.08f, 1f));
            float core = Mathf.Min(Circ(u + wob, v, 0f, -0.45f, 0.25f), Poly(u + wob, v, -0.24f, -0.4f, 0.24f, -0.4f, 0.04f, 0.35f));
            return Mathf.Max(Inside(sd, w * 2f) * 0.55f, Inside(core, w) * 0.95f);
        }
        static float Balls(float u, float v, float w)
        {
            float sd = Mathf.Min(Mathf.Min(Circ(u, v, -0.45f, -0.3f, 0.33f), Circ(u, v, 0.45f, -0.3f, 0.33f)), Circ(u, v, 0f, 0.45f, 0.33f));
            return Shape(sd, w, 0.65f);
        }
        static float Pin(float u, float v, float w)
        {
            float sd = Mathf.Min(Mathf.Min(Circ(u, v, 0f, -0.42f, 0.4f), Box(u, v, 0f, 0.15f, 0.16f, 0.3f)), Circ(u, v, 0f, 0.65f, 0.22f));
            return Mathf.Max(Shape(sd, w, 0.6f), Ln(v - 0.25f, w) * Inside(sd, w) * 0.3f);
        }
        static float Cross(float u, float v, float w) { return Shape(Mathf.Min(Box(u, v, 0f, 0f, 0.28f, 0.88f), Box(u, v, 0f, 0f, 0.88f, 0.28f)), w, 0.6f); }
        static float Rain(float u, float v, float w) { return Ln(Seg(u, v, -0.25f, 0.8f, 0.25f, -0.8f), w * 1.2f) * 0.8f; }
        static float Gear(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u);
            float r = Mathf.Cos(10f * a) > 0f ? 0.92f : 0.75f;
            if (L < 0.25f) return Ln(L - 0.25f, w);
            return Shape(L - r, w, 0.45f);
        }
        static float Wheat(float u, float v, float w)
        {
            float stem = Ln(Seg(u, v, 0f, -1f, 0f, 0.8f), w);
            float grains = 9f;
            for (int k = 0; k < 4; k++) { float y = -0.2f + k * 0.28f; grains = Mathf.Min(grains, Mathf.Min(Ell(u, v, -0.16f, y, 0.13f, 0.2f), Ell(u, v, 0.16f, y, 0.13f, 0.2f))); }
            return Mathf.Max(stem, Shape(grains, w, 0.6f));
        }
        static float Vase(float u, float v, float w)
        {
            float body = 9f;
            if (v > -0.95f && v < 0.55f) { float half = 0.18f + 0.5f * Mathf.Sin(Mathf.PI * (v + 0.95f) / 1.7f); body = Mathf.Abs(u) - half; body = Mathf.Max(body, Mathf.Max(-0.95f - v, v - 0.55f)); }
            float neck = Box(u, v, 0f, 0.72f, 0.18f, 0.2f), lip = Box(u, v, 0f, 0.93f, 0.3f, 0.05f);
            return Shape(Mathf.Min(body, Mathf.Min(neck, lip)), w, 0.45f);
        }
        static float Anvil(float u, float v, float w)
        {
            float top = Poly(u, v, -0.9f, 0.35f, 0.55f, 0.35f, 0.95f, 0.15f, 0.55f, 0.02f, -0.6f, 0.02f);
            float sd = Mathf.Min(top, Mathf.Min(Box(u, v, 0f, -0.3f, 0.24f, 0.32f), Box(u, v, 0f, -0.72f, 0.6f, 0.14f)));
            return Shape(sd, w, 0.55f);
        }
        static float Barrel(float u, float v, float w)
        {
            float sd = Ell(u, v, 0f, 0f, 0.62f, 0.92f);
            float hoops = Mathf.Max(Ln(v - 0.45f, w), Ln(v + 0.45f, w)) * Inside(sd, w);
            return Mathf.Max(Shape(sd, w, 0.3f), hoops * 0.8f);
        }
        static float Drop(float u, float v, float w)
        {
            float sd = Mathf.Min(Circ(u, v, 0f, -0.35f, 0.58f), Poly(u, v, -0.52f, -0.12f, 0.52f, -0.12f, 0f, 1f));
            float shine = Mathf.Exp(-(Len(u + 0.2f, v + 0.2f) / 0.15f) * (Len(u + 0.2f, v + 0.2f) / 0.15f));
            return Mathf.Max(Shape(sd, w, 0.4f), shine);
        }
        static float Pad(float u, float v, float w)
        {
            float L = Len(u, v), a = Mathf.Atan2(v, u);
            if (Mathf.Abs(Mathf.DeltaAngle(a * Mathf.Rad2Deg, 70f)) < 18f && L < 0.95f) return 0f;     // the notch
            float veins = L < 0.85f ? Mathf.Pow(0.5f + 0.5f * Mathf.Cos(9f * a), 16f) * 0.3f : 0f;
            return Mathf.Max(Shape(L - 0.9f, w, 0.4f), veins);
        }
        static float Feather(float u, float v, float w)
        {
            float shaft = Ln(u, w) * (v > -1f && v < 0.95f ? 1f : 0f);
            float vane = Ell(u, v, 0f, 0.1f, 0.34f, 0.85f);
            float barbs = Inside(vane, w) * (0.25f + 0.3f * Mathf.Pow(0.5f + 0.5f * Mathf.Sin(v * 36f + Mathf.Abs(u) * 22f), 2f));
            return Mathf.Max(shaft, Mathf.Max(barbs, Ln(vane, w) * 0.5f));
        }

        // ---- the fields (u, v from 0 to 1, wrapping)
        static float Windows(float u, float v)
        {
            float px = u * N, py = v * N;
            int cx = Mathf.FloorToInt(px / 16f), cy = Mathf.FloorToInt(py / 16f);
            float lx = px - cx * 16f, ly = py - cy * 16f;
            if (lx < 4f || lx > 12f || ly < 3f || ly > 13f) return 0f;
            return Hash(cx, cy) > 0.45f ? 0.75f : 0.15f;
        }
        static float Honeycomb(float u, float v)
        {
            float f1 = 9f, f2 = 9f;
            int j = Mathf.RoundToInt(v * 10f);
            for (int dj = -1; dj <= 1; dj++)
            {
                int row = j + dj;
                float off = (((row % 2) + 2) % 2) / 16f;
                int i0 = Mathf.RoundToInt((u - off) * 8f);
                for (int di = -1; di <= 1; di++)
                {
                    float d = Len(u - ((i0 + di) / 8f + off), v - row / 10f);
                    if (d < f1) { f2 = f1; f1 = d; } else if (d < f2) f2 = d;
                }
            }
            return Mathf.Max(Ln(f2 - f1, 0.012f) * 0.9f, f1 < 0.02f ? 0.3f : 0.08f);
        }
        static float Rails(float u, float v)
        {
            float lv = Frac(v * 4f);
            float rails = Mathf.Max(Ln(lv - 0.38f, 0.02f), Ln(lv - 0.62f, 0.02f));
            float ties = lv > 0.32f && lv < 0.68f && Frac(u * 16f) < 0.18f ? 0.45f : 0f;
            return Mathf.Max(rails * 0.85f, ties);
        }
        static float Film(float u, float v)
        {
            float lu = Frac(u * 3f);
            if (lu < 0.12f || lu > 0.88f) return 0f;
            float edges = Mathf.Max(Ln(lu - 0.12f, 0.02f), Ln(lu - 0.88f, 0.02f));
            bool sideHoles = (lu > 0.16f && lu < 0.24f) || (lu > 0.76f && lu < 0.84f);
            float holes = sideHoles && Frac(v * 24f) > 0.3f && Frac(v * 24f) < 0.7f ? 0.9f : 0f;
            float lv = Frac(v * 6f);
            float frames = lu > 0.3f && lu < 0.7f ? Mathf.Max(Mathf.Max(Ln(lv - 0.08f, 0.02f), Ln(lv - 0.92f, 0.02f)), Mathf.Max(Ln(lu - 0.3f, 0.01f), Ln(lu - 0.7f, 0.01f)) * (lv > 0.08f && lv < 0.92f ? 1f : 0f)) * 0.6f : 0f;
            return Mathf.Max(Mathf.Max(edges * 0.7f, holes), frames);
        }
        static float Tiles(float u, float v)
        {
            float lu = Frac(u * 8f), lv = Frac(v * 8f);
            float grid = Mathf.Max(Mathf.Max(Ln(lu, 0.04f), Ln(1f - lu, 0.04f)), Mathf.Max(Ln(lv, 0.04f), Ln(1f - lv, 0.04f)));
            int cx = Mathf.FloorToInt(u * 8f), cy = Mathf.FloorToInt(v * 8f);
            return Mathf.Max(grid * 0.6f, (cx + cy) % 2 == 0 ? 0.12f : 0f);
        }
        static float Grain(float u, float v)
        {
            float t = v * 10f + 0.35f * Mathf.Sin(Tau * u * 2f) + 0.15f * Mathf.Sin(Tau * (u * 5f + v * 3f));
            float knot = 0f;
            return Mathf.Max(Ln(Frac(t) - 0.5f, 0.08f) * (0.45f + 0.25f * Mathf.Sin(Tau * u * 7f)), knot);
        }
        static float Wavelets(float u, float v)
        {
            float row = v * 10f;
            int r = Mathf.FloorToInt(row);
            float wave = Frac(row) - 0.5f - 0.18f * Mathf.Sin(Tau * (u * 8f + r * 0.37f));
            return Ln(wave, 0.06f) * (Mathf.Sin(Tau * (u * 4f + r * 0.5f)) > 0f ? 0.85f : 0.15f);
        }
        static Vector2[] veinPts;
        static float Veins(float u, float v)
        {
            if (veinPts == null)
            {
                System.Random r = new System.Random(15);
                veinPts = new Vector2[16];
                for (int i = 0; i < veinPts.Length; i++) veinPts[i] = new Vector2((float)r.NextDouble(), (float)r.NextDouble());
            }
            float f1 = 9f, f2 = 9f;
            for (int i = 0; i < veinPts.Length; i++)
            {
                float dx = Mathf.Abs(u - veinPts[i].x), dy = Mathf.Abs(v - veinPts[i].y);
                dx = Mathf.Min(dx, 1f - dx); dy = Mathf.Min(dy, 1f - dy);
                float d = Len(dx, dy);
                if (d < f1) { f2 = f1; f1 = d; } else if (d < f2) f2 = d;
            }
            return Mathf.Pow(Ln(f2 - f1, 0.05f), 2f);
        }
        static Vector2[] porePts;
        static float Pores(float u, float v)
        {
            if (porePts == null)
            {
                System.Random r = new System.Random(21);
                porePts = new Vector2[60];
                for (int i = 0; i < porePts.Length; i++) porePts[i] = new Vector2((float)r.NextDouble(), (float)r.NextDouble());
            }
            float f1 = 9f;
            for (int i = 0; i < porePts.Length; i++)
            {
                float dx = Mathf.Abs(u - porePts[i].x), dy = Mathf.Abs(v - porePts[i].y);
                dx = Mathf.Min(dx, 1f - dx); dy = Mathf.Min(dy, 1f - dy);
                f1 = Mathf.Min(f1, Len(dx, dy));
            }
            return Mathf.Max(Ln(f1 - 0.03f, 0.01f) * 0.85f, f1 < 0.028f ? 0.1f : 0f);
        }
        static float KelpBands(float u, float v)
        {
            float x = u * 6f + 0.25f * Mathf.Sin(Tau * v * 2f + Tau * u);
            return Ln(Frac(x) - 0.5f, 0.07f) * (0.5f + 0.35f * Mathf.Sin(Tau * (v * 3f + u)));
        }
        static float Twist(float u, float v)
        {
            float band = Frac(v * 4f);
            if (band < 0.15f || band > 0.85f) return 0f;
            float stripes = Ln(Frac(u * 16f + v * 16f) - 0.5f, 0.2f) * 0.6f;
            return Mathf.Max(stripes, Mathf.Max(Ln(band - 0.15f, 0.03f), Ln(band - 0.85f, 0.03f)) * 0.8f);
        }
        static float Drape(float u, float v) { return Mathf.Pow(0.5f + 0.5f * Mathf.Sin(Tau * (u * 8f + 0.12f * Mathf.Sin(Tau * v * 2f))), 3f) * 0.7f; }
        static float Ribbon(float u, float v)
        {
            float band = Mathf.Pow(0.5f + 0.5f * Mathf.Sin(Tau * (v * 3f + 0.12f * Mathf.Sin(Tau * u * 2f) + 0.05f * Mathf.Sin(Tau * u * 5f))), 6f);
            return band * (0.55f + 0.45f * Mathf.Sin(Tau * u * 40f));
        }
        static float TypeRows(float u, float v)
        {
            float px = u * N, py = v * N;
            int cx = Mathf.FloorToInt(px / 16f), cy = Mathf.FloorToInt(py / 16f);
            if (Hash(cx, cy) < 0.2f) return 0f;                     // a space between words
            float lx = px - cx * 16f, ly = py - cy * 16f;
            if (lx < 4f || lx >= 10f || ly < 3f || ly >= 13f) return 0f;
            int bx = Mathf.FloorToInt((lx - 4f) / 2f), by = Mathf.FloorToInt((ly - 3f) / 2f);
            return Hash(cx * 7 + bx, cy * 11 + by) > 0.5f ? 0.75f : 0f;
        }
        static float Drips(float u, float v)
        {
            int col = Mathf.FloorToInt(u * 24f);
            float lu = Frac(u * 24f);
            float len = 0.15f + 0.3f * Hash(col, 3), top = Hash(col, 9);
            float t = Frac(top - v);
            if (t > len) return 0f;
            float width = 0.18f + 0.12f * (t / len);
            float drip = Ln(lu - 0.5f, width) * 0.7f;
            float bead = t > len - 0.03f ? Ln(lu - 0.5f, 0.35f) * 0.9f : 0f;
            return Mathf.Max(drip, bead);
        }
        static float Staff(float u, float v)
        {
            float lv = Frac(v * 3f);
            int staff = Mathf.FloorToInt(v * 3f);
            float lines = 0f;
            for (int k = 0; k < 5; k++) lines = Mathf.Max(lines, Ln(lv - (0.3f + k * 0.06f), 0.008f));
            float nu = u * 12f;
            int i = Mathf.FloorToInt(nu);
            float lu = Frac(nu);
            float y = 0.3f + 0.03f * Mathf.Floor(Hash(i, staff) * 9f);
            float hx = (lu - 0.5f) / 12f, hy = (lv - y) / 3f;
            float head = Len(hx / 0.018f, hy / 0.011f) < 1f ? 0.9f : 0f;
            float stem = Mathf.Abs(hx - 0.016f) < 0.0025f && hy > 0f && hy < 0.05f ? 0.85f : 0f;
            return Mathf.Max(lines * 0.6f, Mathf.Max(head, stem));
        }
    }
}
