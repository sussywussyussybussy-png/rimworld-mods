// BAR STYLE: the look of the sushi bar's own windows (the menu, the ledger, the booking book, the hours): a dark
// lacquer ground with a wave pattern, a banner in the bar's house colour, gold trim, headed bands, stars, gauges
// and small charts. Every texture is drawn here at first use, so there are no image files. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarStyle
    {
        public static readonly Color Gold = new Color(0.95f, 0.78f, 0.40f);
        public static readonly Color GoldDim = new Color(0.60f, 0.47f, 0.22f);
        public static readonly Color Cream = new Color(0.99f, 0.95f, 0.86f);
        public static readonly Color Muted = new Color(0.72f, 0.74f, 0.78f);
        public static readonly Color Good = new Color(0.55f, 0.90f, 0.58f);
        public static readonly Color Bad = new Color(1f, 0.52f, 0.44f);
        public static readonly Color Warn = new Color(1f, 0.80f, 0.36f);
        public static readonly Color Sea = new Color(0.45f, 0.80f, 0.92f);
        public static readonly Color DefaultAccent = new Color(0.62f, 0.12f, 0.10f);
        public const float BannerHeight = 60f;

        static readonly Color[] tasteColours =
        {
            new Color(0.70f, 0.72f, 0.76f), new Color(0.98f, 0.52f, 0.50f), new Color(0.98f, 0.80f, 0.38f),
            new Color(0.95f, 0.58f, 0.30f), new Color(0.55f, 0.80f, 0.60f), new Color(0.78f, 0.62f, 0.98f)
        };
        public static Color TasteColour(int taste) { return tasteColours[Mathf.Clamp(taste, 0, tasteColours.Length - 1)]; }

        static Texture2D ground, banner, fade, waves, star, white;
        static Color accent = DefaultAccent;

        // ---- textures, made once
        static Texture2D Vertical(Color top, Color bottom)
        {
            var t = new Texture2D(1, 64, TextureFormat.RGBA32, false);
            t.wrapMode = TextureWrapMode.Clamp;
            for (int y = 0; y < 64; y++) t.SetPixel(0, y, Color.Lerp(bottom, top, y / 63f));
            t.Apply();
            return t;
        }

        static void Make()
        {
            if (ground != null) return;
            white = BaseContent.WhiteTex;
            ground = Vertical(new Color(0.11f, 0.14f, 0.20f), new Color(0.04f, 0.05f, 0.08f));
            banner = Vertical(new Color(1f, 1f, 1f), new Color(0.55f, 0.55f, 0.55f));
            fade = new Texture2D(128, 1, TextureFormat.RGBA32, false);
            fade.wrapMode = TextureWrapMode.Clamp;
            for (int x = 0; x < 128; x++) { float a = 1f - x / 127f; fade.SetPixel(x, 0, new Color(1f, 1f, 1f, a * a)); }
            fade.Apply();
            // SEIGAIHA: rows of overlapping circles, each of rings; a lower row covers the one above it
            const int R = 16, S = 32;
            waves = new Texture2D(S, S, TextureFormat.RGBA32, false);
            waves.wrapMode = TextureWrapMode.Repeat;
            for (int y = 0; y < S; y++)
                for (int x = 0; x < S; x++)
                {
                    float px = x + 0.5f, py = y + 0.5f, dist = -1f;
                    for (int j = -1; j <= 5; j++)               // rows from the top down: the last that holds the point wins
                        for (int i = -1; i <= 2; i++)
                        {
                            float cx = i * 2 * R + ((j & 1) != 0 ? R : 0), cy = S - j * (R / 2f);
                            float d = Mathf.Sqrt((px - cx) * (px - cx) + (py - cy) * (py - cy));
                            if (d < R) dist = d;
                        }
                    float a = 0f;
                    if (dist >= 0f)
                    {
                        float ring = dist % (R / 4f);
                        a = ring < 1.3f ? 1f : 0f;
                    }
                    waves.SetPixel(x, y, new Color(1f, 1f, 1f, a));
                }
            waves.Apply();
            // a five-pointed star, drawn four times over and averaged for soft edges
            const int N = 32;
            star = new Texture2D(N, N, TextureFormat.RGBA32, false);
            star.wrapMode = TextureWrapMode.Clamp;
            var pts = new Vector2[10];
            for (int k = 0; k < 10; k++)
            {
                float ang = Mathf.PI / 2f + k * Mathf.PI / 5f;
                float rad = (k & 1) == 0 ? 15f : 6.3f;
                pts[k] = new Vector2(16f + rad * Mathf.Cos(ang), 15f + rad * Mathf.Sin(ang));
            }
            for (int y = 0; y < N; y++)
                for (int x = 0; x < N; x++)
                {
                    int hit = 0;
                    for (int sy = 0; sy < 2; sy++)
                        for (int sx = 0; sx < 2; sx++)
                            if (Inside(pts, x + 0.25f + sx * 0.5f, y + 0.25f + sy * 0.5f)) hit++;
                    star.SetPixel(x, y, new Color(1f, 1f, 1f, hit / 4f));
                }
            star.Apply();
        }

        // THE HOURS button: a lacquer clock face with gold numerals' marks, made once.
        static Texture2D clock;
        public static Texture2D ClockIcon
        {
            get
            {
                if (clock != null) return clock;
                const int N = 64;
                clock = new Texture2D(N, N, TextureFormat.RGBA32, false);
                Color face = new Color(0.98f, 0.94f, 0.84f), rim = Gold, lacquer = new Color(0.62f, 0.12f, 0.10f), ink = new Color(0.12f, 0.10f, 0.10f);
                for (int y = 0; y < N; y++)
                    for (int x = 0; x < N; x++)
                    {
                        float dx = x + 0.5f - 32f, dy = y + 0.5f - 32f, d = Mathf.Sqrt(dx * dx + dy * dy);
                        Color c = new Color(0f, 0f, 0f, 0f);
                        if (d < 30f) c = lacquer;
                        if (d < 27f) c = rim;
                        if (d < 24.5f) c = face;
                        float ang = Mathf.Atan2(dy, dx);
                        // twelve marks round the edge
                        float step = Mathf.PI / 6f;
                        float off = Mathf.Abs(Mathf.DeltaAngle(ang * Mathf.Rad2Deg, Mathf.Round(ang / step) * step * Mathf.Rad2Deg));
                        if (d > 19f && d < 23.5f && off < 4f) c = ink;
                        // the hands: ten past ten, the gold-tipped minute hand up and right, the hour hand to the left
                        if (Segment(x + 0.5f, y + 0.5f, 32f, 32f, 32f + 5f, 32f + 19f) < 1.6f) c = ink;
                        if (Segment(x + 0.5f, y + 0.5f, 32f, 32f, 32f - 13f, 32f + 7f) < 2.2f) c = ink;
                        if (d < 3f) c = lacquer;
                        // a soft edge on the lacquer rim
                        if (d >= 29f && d < 30.5f) c = new Color(lacquer.r, lacquer.g, lacquer.b, 30.5f - d);
                        clock.SetPixel(x, y, c);
                    }
                clock.Apply();
                return clock;
            }
        }

        static float Segment(float px, float py, float ax, float ay, float bx, float by)
        {
            float vx = bx - ax, vy = by - ay, wx = px - ax, wy = py - ay;
            float t = Mathf.Clamp01((wx * vx + wy * vy) / (vx * vx + vy * vy));
            float qx = ax + t * vx - px, qy = ay + t * vy - py;
            return Mathf.Sqrt(qx * qx + qy * qy);
        }

        static bool Inside(Vector2[] poly, float x, float y)
        {
            bool c = false;
            for (int i = 0, j = poly.Length - 1; i < poly.Length; j = i++)
                if ((poly[i].y > y) != (poly[j].y > y) && x < (poly[j].x - poly[i].x) * (y - poly[i].y) / (poly[j].y - poly[i].y) + poly[i].x) c = !c;
            return c;
        }

        public static void Fill(Rect r, Color c) { Color was = GUI.color; GUI.color = c; GUI.DrawTexture(r, white); GUI.color = was; }

        static void Tile(Rect r, float alpha)
        {
            Color was = GUI.color;
            GUI.color = new Color(1f, 1f, 1f, alpha);
            GUI.DrawTextureWithTexCoords(r, waves, new Rect(0f, 0f, r.width / 32f, r.height / 32f));
            GUI.color = was;
        }

        public static void Line(Rect r, Color c) { Fill(r, c); }

        // ---- the whole window: ground, waves, banner, trim. Returns where the contents go.
        public static Rect Frame(Rect win, string title, string sub, Color houseColour)
        {
            Make();
            accent = houseColour.r + houseColour.g + houseColour.b > 2.7f ? DefaultAccent : Color.Lerp(houseColour, Color.black, 0.35f);
            GUI.DrawTexture(win, ground);
            Tile(win, 0.035f);
            Rect band = new Rect(win.x, win.y, win.width, BannerHeight);
            Color was = GUI.color;
            GUI.color = accent;
            GUI.DrawTexture(band, banner);
            GUI.color = was;
            Tile(band, 0.10f);
            Fill(new Rect(band.x, band.yMax - 3f, band.width, 2f), Gold);
            Fill(new Rect(band.x, band.yMax + 1f, band.width, 1f), GoldDim);
            // a gold lozenge at each end of the trim
            Fill(new Rect(band.x + 6f, band.yMax - 6f, 8f, 8f), Gold);
            Fill(new Rect(band.xMax - 14f, band.yMax - 6f, 8f, 8f), Gold);
            GameFont font = Text.Font;
            TextAnchor anchor = Text.Anchor;
            Text.Font = GameFont.Medium;
            Text.Anchor = TextAnchor.UpperLeft;
            Rect t = new Rect(band.x + 22f, band.y + 7f, band.width - 80f, 32f);
            GUI.color = new Color(0f, 0f, 0f, 0.55f);
            Widgets.Label(new Rect(t.x + 1.5f, t.y + 1.5f, t.width, t.height), title);
            GUI.color = Cream;
            Widgets.Label(t, title);
            if (!sub.NullOrEmpty())
            {
                Text.Font = GameFont.Tiny;
                GUI.color = Gold;
                Widgets.Label(new Rect(band.x + 23f, band.y + 36f, band.width - 80f, 20f), sub);
            }
            GUI.color = was;
            Text.Font = font;
            Text.Anchor = anchor;
            GUI.color = new Color(Gold.r, Gold.g, Gold.b, 0.7f);
            Widgets.DrawBox(win, 1);
            GUI.color = was;
            return new Rect(win.x + 16f, band.yMax + 10f, win.width - 32f, win.height - BannerHeight - 24f);
        }

        // ---- a headed band
        public static void Head(Listing_Standard l, string text)
        {
            l.Gap(8f);
            Head(l.GetRect(26f), text);
            l.Gap(4f);
        }

        public static void Head(Rect r, string text)
        {
            Make();
            Color was = GUI.color;
            GUI.color = new Color(accent.r, accent.g, accent.b, 0.9f);
            GUI.DrawTexture(r, fade);
            GUI.color = new Color(GoldDim.r, GoldDim.g, GoldDim.b, 0.8f);
            GUI.DrawTexture(new Rect(r.x, r.yMax - 1f, r.width, 1f), fade);
            GUI.color = was;
            Fill(new Rect(r.x, r.y, 3f, r.height), Gold);
            GameFont font = Text.Font;
            TextAnchor anchor = Text.Anchor;
            Text.Font = GameFont.Small;
            Text.Anchor = TextAnchor.MiddleLeft;
            GUI.color = Gold;
            Widgets.Label(new Rect(r.x + 12f, r.y, r.width - 12f, r.height), text.ToUpper());
            GUI.color = was;
            Text.Font = font;
            Text.Anchor = anchor;
        }

        // ---- a panel: a faint lift off the ground, with a thin gold edge and a coloured stripe on the left
        public static void Panel(Rect r, Color stripe)
        {
            Make();
            Fill(r, new Color(1f, 1f, 1f, 0.04f));
            Color was = GUI.color;
            GUI.color = new Color(GoldDim.r, GoldDim.g, GoldDim.b, 0.45f);
            Widgets.DrawBox(r, 1);
            GUI.color = was;
            if (stripe.a > 0f) Fill(new Rect(r.x, r.y, 3f, r.height), stripe);
        }

        public static void Stripe(Rect r, int i) { if ((i & 1) == 1) Fill(r, new Color(1f, 1f, 1f, 0.035f)); }

        // ---- stars, out of five; halves are cut
        public static void Stars(Rect r, float stars)
        {
            Make();
            float size = Mathf.Min(r.height, r.width / 5f);
            Color was = GUI.color;
            for (int i = 0; i < 5; i++)
            {
                Rect s = new Rect(r.x + i * size, r.y + (r.height - size) / 2f, size, size);
                GUI.color = new Color(1f, 1f, 1f, 0.16f);
                GUI.DrawTexture(s, star);
                float part = Mathf.Clamp01(stars - i);
                if (part <= 0f) continue;
                GUI.color = Gold;
                GUI.DrawTextureWithTexCoords(new Rect(s.x, s.y, s.width * part, s.height), star, new Rect(0f, 0f, part, 1f));
            }
            GUI.color = was;
        }

        // ---- a bar gauge with a label over it
        public static void Gauge(Rect r, float frac, Color fill, string label)
        {
            Make();
            Fill(r, new Color(0f, 0f, 0f, 0.45f));
            Rect f = new Rect(r.x + 1f, r.y + 1f, (r.width - 2f) * Mathf.Clamp01(frac), r.height - 2f);
            Color was = GUI.color;
            GUI.color = fill;
            GUI.DrawTexture(f, banner);
            GUI.color = new Color(GoldDim.r, GoldDim.g, GoldDim.b, 0.7f);
            Widgets.DrawBox(r, 1);
            GUI.color = was;
            if (label.NullOrEmpty()) return;
            TextAnchor anchor = Text.Anchor;
            GameFont font = Text.Font;
            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.MiddleCenter;
            GUI.color = new Color(0f, 0f, 0f, 0.7f);
            Widgets.Label(new Rect(r.x + 1f, r.y + 1f, r.width, r.height), label);
            GUI.color = Cream;
            Widgets.Label(r, label);
            GUI.color = was;
            Text.Anchor = anchor;
            Text.Font = font;
        }

        // ---- a figure with a caption under it
        public static void Chip(Rect r, string big, string small, Color c)
        {
            Panel(r, new Color(0f, 0f, 0f, 0f));
            TextAnchor anchor = Text.Anchor;
            GameFont font = Text.Font;
            Color was = GUI.color;
            Text.Anchor = TextAnchor.MiddleCenter;
            Text.Font = GameFont.Medium;
            GUI.color = c;
            Widgets.Label(new Rect(r.x, r.y + 2f, r.width, r.height * 0.62f), big);
            Text.Font = GameFont.Tiny;
            GUI.color = Muted;
            Widgets.Label(new Rect(r.x, r.y + r.height * 0.58f, r.width, r.height * 0.4f), small);
            GUI.color = was;
            Text.Anchor = anchor;
            Text.Font = font;
        }

        // ---- columns, oldest on the left, the best one in gold
        public static void Columns(Rect r, List<int> values)
        {
            Make();
            Panel(r, new Color(0f, 0f, 0f, 0f));
            if (values == null || values.Count == 0) return;
            int most = 1;
            for (int i = 0; i < values.Count; i++) most = Math.Max(most, values[i]);
            Rect inner = r.ContractedBy(6f);
            inner.yMin += 2f;
            inner.yMax -= 14f;
            float w = inner.width / values.Count;
            TextAnchor anchor = Text.Anchor;
            GameFont font = Text.Font;
            Color was = GUI.color;
            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.LowerCenter;
            for (int i = 0; i < values.Count; i++)
            {
                float h = inner.height * values[i] / (float)most;
                Rect col = new Rect(inner.x + i * w + w * 0.18f, inner.yMax - h, w * 0.64f, h);
                bool best = values[i] == most;
                GUI.color = best ? Gold : (i == values.Count - 1 ? Sea : new Color(Sea.r, Sea.g, Sea.b, 0.6f));
                GUI.DrawTexture(col, banner);
                GUI.color = best ? Gold : Muted;
                Widgets.Label(new Rect(inner.x + i * w, inner.yMax, w, 14f), values[i].ToString());
            }
            GUI.color = was;
            Text.Anchor = anchor;
            Text.Font = font;
        }

        // ---- the day, hour by hour: shut, open, lunch, late, happy hour
        public static void Hours(Rect r, Building_SushiBar bar, int openHour, int closeHour)
        {
            Make();
            Fill(r, new Color(0f, 0f, 0f, 0.45f));
            float w = r.width / 24f;
            Rect cells = new Rect(r.x, r.y, r.width, r.height - 14f);
            for (int h = 0; h < 24; h++)
            {
                Rect c = new Rect(cells.x + h * w + 0.5f, cells.y + 1f, w - 1f, cells.height - 2f);
                bool open = h >= openHour && h < closeHour;
                Color band = BarHours.Colours[BarHours.Band(h)];
                Color col = new Color(band.r, band.g, band.b, 0.12f);      // shut: the trade it would have, faintly
                if (open)
                {
                    col = BarHours.Colours[BarHours.Band(h)];       // THE HOURS AND WHO THEY BRING
                    if (bar != null && bar.happyLength > 0 && h >= bar.happyStart && h < bar.happyStart + bar.happyLength) col = Gold;
                }
                else if (bar != null && bar.lateShift && (h >= Mathf.Max(Building_SushiBar.LateFrom, closeHour) || h < Building_SushiBar.LateShiftEnd))
                    col = new Color(0.64f, 0.52f, 0.95f, 0.35f);
                Fill(c, col);
            }
            int now = Find.CurrentMap == null ? -1 : GenLocalDate.HourOfDay(Find.CurrentMap);
            if (now >= 0) Fill(new Rect(cells.x + now * w + w / 2f - 1f, cells.y - 3f, 2f, cells.height + 6f), Cream);
            Color was = GUI.color;
            GUI.color = new Color(GoldDim.r, GoldDim.g, GoldDim.b, 0.8f);
            Widgets.DrawBox(cells, 1);
            GUI.color = was;
            TextAnchor anchor = Text.Anchor;
            GameFont font = Text.Font;
            Text.Font = GameFont.Tiny;
            Text.Anchor = TextAnchor.UpperCenter;
            GUI.color = Muted;
            for (int h = 0; h <= 24; h += 3) Widgets.Label(new Rect(cells.x + h * w - 14f, cells.yMax, 28f, 14f), h + "h");
            GUI.color = was;
            Text.Anchor = anchor;
            Text.Font = font;
        }

        // A swatch and its words, for under the hours.
        public static float Key(Rect r, Color c, string label)
        {
            Fill(new Rect(r.x, r.y + 5f, 10f, 10f), c);
            GameFont font = Text.Font;
            Text.Font = GameFont.Tiny;
            float w = Text.CalcSize(label).x;
            Color was = GUI.color;
            GUI.color = Muted;
            Widgets.Label(new Rect(r.x + 14f, r.y + 2f, w + 4f, 18f), label);
            GUI.color = was;
            Text.Font = font;
            return 14f + w + 14f;
        }

        // A review line "Name (...): 4.5 stars for ..." split into who, how many stars, and the rest.
        public static bool SplitReview(string line, out string who, out float stars, out string rest)
        {
            who = null; stars = 0f; rest = line;
            if (line.NullOrEmpty()) return false;
            int colon = line.IndexOf(": ");
            if (colon <= 0) return false;
            int star = line.IndexOf(" star", colon);
            if (star < 0) return false;
            float s;
            if (!float.TryParse(line.Substring(colon + 2, star - colon - 2), System.Globalization.NumberStyles.Float, System.Globalization.CultureInfo.InvariantCulture, out s)) return false;
            who = line.Substring(0, colon);
            stars = s;
            int after = line.IndexOf(' ', star + 1);
            rest = after < 0 ? "" : line.Substring(after + 1);
            if (rest.StartsWith("for ")) rest = rest.Substring(4);
            else if (rest.StartsWith(". ")) rest = rest.Substring(2);
            return true;
        }
    }

    // THE HOURS (the "Hours" button on a sushi bar): when it opens and shuts, on one double slider.
    public class Dialog_BarHours : Window
    {
        Building_SushiBar bar;

        public Dialog_BarHours(Building_SushiBar bar)
        {
            this.bar = bar;
            doCloseX = true;
            doCloseButton = true;
            absorbInputAroundWindow = false;
            closeOnClickedOutside = true;
        }

        protected override float Margin { get { return 0f; } }

        public override Vector2 InitialSize { get { return new Vector2(600f, 560f); } }

        static readonly int[][] presets = { new[] { 6, 14 }, new[] { 10, 16 }, new[] { 10, 22 }, new[] { 16, 24 }, new[] { 6, 24 } };
        static readonly string[] presetNames = { "Breakfast and lunch", "Lunch", "All day", "Evenings", "Dawn to midnight" };
        static readonly string[] bandKeys = { "dawn 75%", "lunch 85%", "afternoon", "evening 120%", "night 160%" };

        void Apply(int from, int to)
        {
            bar.openHour = Mathf.Clamp(from, Building_SushiBar.EarliestOpen, 20);
            bar.closeHour = Mathf.Clamp(to, bar.openHour + 4, 24);
            if (bar.happyStart < bar.openHour) bar.happyStart = bar.openHour;
            if (bar.happyStart > bar.closeHour - 1) bar.happyStart = bar.closeHour - 1;
        }

        public override void DoWindowContents(Rect inRect)
        {
            if (bar == null || bar.Destroyed) { Close(); return; }
            Rect c = BarStyle.Frame(inRect, "Opening hours", bar.Label, bar.HouseColourNow > 0 ? Building_SushiBar.HouseColours[bar.HouseColourNow] : BarStyle.DefaultAccent);
            float y = c.y;
            GameFont font = Text.Font;
            Text.Font = GameFont.Medium;
            Color was = GUI.color;
            GUI.color = BarStyle.Cream;
            Widgets.Label(new Rect(c.x, y, c.width, 30f), bar.openHour + "h  to  " + bar.closeHour + "h");
            GUI.color = was;
            Text.Font = GameFont.Small;
            y += 34f;
            BarStyle.Hours(new Rect(c.x, y, c.width, 38f), bar, bar.openHour, bar.closeHour);
            y += 42f;
            float kx = c.x;
            for (int b = 0; b < BarHours.Count; b++) kx += BarStyle.Key(new Rect(kx, y, 200f, 20f), BarHours.Colours[b], bandKeys[b]);
            BarStyle.Key(new Rect(kx, y, 200f, 20f), BarStyle.Gold, "happy");
            y += 26f;
            IntRange range = new IntRange(bar.openHour, bar.closeHour);
            Widgets.IntRange(new Rect(c.x, y, c.width, 32f), 81223751, ref range, Building_SushiBar.EarliestOpen, 24, null, 4);
            if (range.min != bar.openHour || range.max != bar.closeHour) Apply(range.min, range.max);
            y += 40f;
            float bw = (c.width - 4f * 6f) / presets.Length;
            for (int i = 0; i < presets.Length; i++)
            {
                Rect b = new Rect(c.x + i * (bw + 6f), y, bw, 28f);
                Text.Font = GameFont.Tiny;
                if (Widgets.ButtonText(b, presetNames[i])) Apply(presets[i][0], presets[i][1]);
                TooltipHandler.TipRegion(b, presets[i][0] + "h to " + presets[i][1] + "h");
            }
            Text.Font = font;
            y += 34f;
            Text.Font = GameFont.Tiny;
            GUI.color = BarStyle.Muted;
            Widgets.Label(new Rect(c.x, y, c.width, 40f), "At least four hours a day. Some evenings ask for the bar to be open late: bookings from " + Building_SushiBar.BookHour + "h, a banquet from " + Building_SushiBar.BanquetHour + "h. The day off, the rota and the late shift are on the menu.");
            y += 40f;
            // THE HOURS AND WHO THEY BRING: what each trade is like
            int nowBand = BarHours.Now(bar);
            for (int b = 0; b < BarHours.Count; b++)
            {
                float lh = Text.CalcHeight(BarHours.About[b], c.width - 16f);
                Rect row = new Rect(c.x, y, c.width, lh + 4f);
                BarStyle.Panel(row, BarHours.Colours[b]);
                GUI.color = b == nowBand && bar.Hours ? BarStyle.Cream : BarStyle.Muted;
                Widgets.Label(new Rect(c.x + 10f, y + 2f, c.width - 16f, lh), BarHours.About[b] + (b == nowBand && bar.Hours ? "  (now)" : ""));
                y += lh + 7f;
            }
            GUI.color = was;
            Text.Font = font;
        }
    }
}
