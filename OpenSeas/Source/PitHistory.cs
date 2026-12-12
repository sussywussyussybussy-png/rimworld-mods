// WHAT THE CESSPIT REMEMBERS (round 600). The cesspit has a history, and it comes out a piece at a time, always in
// the same order, and is kept in the Pit Log ("What the cesspit remembers"):
//  - from the drowned hall's mosaics: each time a diver has looked at the pictures the mosaic fish have cleaned long
//    enough to be inspired by them (PitTricks.Mosaics), they make out the next picture;
//  - from the bookworm: whoever eats a dish of it tastes the story written on its skin (PitFeast.Ate), and the story is
//    the next piece;
//  - from the salt cathedral's pillars (round 611): a diver who stands by one long enough hears its voice (PitSalt), and
//    learns the next piece.
//  - from the drowned library's shelves (round 1165): a diver with Intellectual 8 or more who reads one long enough
//    (PitLibrary) makes out the next piece between the lines, once a visit.
// A message gives the piece as it is learned.
//
// ITS OWN PAGE (round 1657): the pit log has a third tab, "Remembered", with the pieces learned so far one under the
// other, and under each, small and grey, how it was learned, by whom and on what day (PitLog.historyBy, saved; pieces
// learned before this round have no note). Below them: how many have come from each place so far, and how many are
// still to learn, with a hint of where.
// THE PICTURES (round 1658): beside each piece on that page, a little mosaic of it, laid in tiles with a border, as
// if lifted from the drowned hall's floor (Textures/OpenSeas/Cesspit/History/, PitArt_BiomesHistory.py).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitHistory
    {
        public static readonly string[] Lines =
        {
            "Before the cesspit there was a town on a hill, and in its square a well that never ran dry.",
            "The well's water was so clear that people came a long way to look down into it, and some of them said they could see a sea down there, with fish in it.",
            "Somebody dropped a bucket down the well, and it never reached the water. They let down a rope, then two ropes knotted, then every rope in the town, and the water was no nearer.",
            "The town dug the well wider, to see. Every day's digging found the water no nearer, and the stone wetter.",
            "The first diver went down in oiled leather and a brass helmet, and came up a week later, though they had been gone an hour, holding a fish nobody had ever seen.",
            "The town sold the fish in the square, and then the next ones, and grew rich, and called the well the cesspit as a joke, so that strangers would stay away.",
            "Every year the divers went deeper. The bells were theirs: they let them down on chains for the deepest dives, and pulled up empty chains.",
            "A library was let down in pieces to the floor below the unbottom, so the divers would have somewhere to write down what they saw. Nobody wrote in the books. The books wrote themselves.",
            "The statues in the drowned hall are the divers who did not come up. Nobody carved them. They were found there, standing, facing down.",
            "One year the water in the cesspit rose to the brim and stood there, a hand above the stone, without spilling, for a whole day. The town left that night.",
            "What was left of the town fell into the cesspit, a stone at a time, over a hundred years. Its paving is the sunken city's.",
            "Somebody planted the egg orchard, in rows, and tended it. The picture does not show who. It shows their hands, and they are not hands.",
            "There is a picture of something below the strata that the mosaic quail have not finished cleaning. It is very large, and its eye is open.",
            "The last picture is of a diver going down into the cesspit, alone, from a beach of white sand. They look like one of the colony's own.",
        };

        public static int Known { get { PitLog l = PitLog.Get; return l == null ? 0 : Math.Min(l.history, Lines.Length); } }

        // the next piece, learned by this pawn, in this way ("made out in the mosaics", "tasted in the bookworm")
        public static void Learn(Pawn by, string how)
        {
            PitLog l = PitLog.Get;
            if (l == null || l.history >= Lines.Length) return;
            string line = Lines[l.history];
            l.history++;
            try
            {
                if (l.historyBy == null) l.historyBy = new List<string>();
                while (l.historyBy.Count < l.history - 1) l.historyBy.Add("");      // pieces learned before round 1657 have no note
                if (l.historyBy.Count < l.history) l.historyBy.Add(Note(by, how));
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] what the cesspit remembers, the note: " + e, 81238060); }
            Messages.Message((by != null ? by.LabelShort + " has " : "The colony has ") + how + " a piece of the cesspit's history (" + l.history + " of " + Lines.Length + "): " + line,
                by != null && by.Spawned ? new LookTargets(by) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        // "Made out, in the mosaics, by Ana, 5th of Aprimay, 5502." (round 1657)
        static string Note(Pawn by, string how)
        {
            string h = (how ?? "learned").Trim().TrimEnd(',');
            bool shown = h.StartsWith("been ");
            if (shown) h = h.Substring(5);
            string who = by != null ? by.LabelShort : "the colony";
            string date = null;
            Map m = by != null && by.MapHeld != null ? by.MapHeld : PitBiomes.Clock();
            try { if (m != null) date = GenDate.DateFullStringAt(Find.TickManager.TicksAbs, Find.WorldGrid.LongLatOf(m.Tile)); }
            catch (Exception) { date = null; }
            return h.CapitalizeFirst() + (shown ? ", to " : ", by ") + who + (date.NullOrEmpty() ? "" : ", " + date) + ".";
        }

        // where the pieces have come from so far, by the words of their notes
        static readonly string[] wayWords = { "mosaics", "bookworm", "salt pillar", "drowned book" };
        static readonly string[] wayNames = { "the drowned hall's mosaics", "the bookworm", "the salt pillars", "the drowned library" };

        static string Ways(PitLog l)
        {
            if (l == null || l.historyBy == null) return null;
            int[] n = new int[wayWords.Length];
            for (int i = 0; i < l.historyBy.Count; i++)
                for (int w = 0; w < wayWords.Length; w++)
                    if (l.historyBy[i] != null && l.historyBy[i].IndexOf(wayWords[w], StringComparison.OrdinalIgnoreCase) >= 0) { n[w]++; break; }
            var parts = new List<string>();
            for (int w = 0; w < wayWords.Length; w++) if (n[w] > 0) parts.Add(n[w] + " from " + wayNames[w]);
            return parts.Count == 0 ? null : "So far: " + GenText.ToCommaList(parts, true) + ".";
        }

        // ---- the "Remembered" tab of the pit log (round 1657)
        public static void Page(Rect r, ref Vector2 scroll, ref float height)
        {
            PitLog l = PitLog.Get;
            int n = Known;
            Rect view = new Rect(0f, 0f, r.width - 18f, Math.Max(height, r.height));
            Widgets.BeginScrollView(r, ref scroll, view, true);
            float y = 0f, w = view.width;
            Text.Font = GameFont.Medium;
            Widgets.Label(new Rect(0f, y, w, 32f), "What the cesspit remembers");
            Text.Font = GameFont.Small;
            y += 34f;
            y = Para(w, y, n == 0 ? "Nothing yet." : n + " of " + Lines.Length + " pieces, always in the same order.", Color.gray, GameFont.Small, 8f);
            for (int i = 0; i < n; i++)
            {
                // round 1658: each piece beside its picture, laid in tiles as the drowned hall's floor is
                Texture2D pic = Picture(i);
                float x = pic != null ? Pic + 12f : 0f, top = y;
                if (pic != null)
                {
                    Rect box = new Rect(0f, y, Pic, Pic);
                    GUI.DrawTexture(box, pic, ScaleMode.ScaleToFit);
                    Widgets.DrawBox(box, 1);
                }
                y = Para(x, w - x, y, (i + 1) + ".  " + Lines[i], Color.white, GameFont.Small, 2f);
                string note = l != null && l.historyBy != null && i < l.historyBy.Count ? l.historyBy[i] : null;
                y = note.NullOrEmpty() ? y : Para(x, w - x, y, note, new Color(0.62f, 0.66f, 0.68f), GameFont.Tiny, 0f);
                y = Math.Max(y, pic != null ? top + Pic : y) + 10f;
            }
            y += 4f;
            string ways = Ways(l);
            if (ways != null) y = Para(w, y, ways, new Color(0.8f, 0.8f, 0.72f), GameFont.Small, 6f);
            if (n < Lines.Length)
            {
                y = Para(w, y, n == 0 ? "The pictures in the drowned hall's floor might say something, if they were cleaned; and something down there eats stories."
                    : (Lines.Length - n) + " more to learn. The mosaics in the drowned hall, the bookworm, the salt cathedral's pillars and a drowned library's shelves have all been known to tell it.",
                    new Color(0.8f, 0.8f, 0.72f), GameFont.Small, 6f);
            }
            else y = Para(w, y, l != null && l.answered ? "All of it is known. The colony has been to the open eye, and it has seen them."
                : "All of it is known, and something below the strata has noticed. The next dive past the unbottom will not be to anywhere on the list.", new Color(0.8f, 0.8f, 0.72f), GameFont.Small, 6f);
            height = y + 10f;
            Widgets.EndScrollView();
        }

        // the pictures (round 1658): Textures/OpenSeas/Cesspit/History/PitHistory01 to 14, drawn by PitArt_BiomesHistory.py
        const float Pic = 88f;
        static Texture2D[] pictures;
        static Texture2D Picture(int i)
        {
            if (pictures == null) pictures = new Texture2D[Lines.Length];
            if (i < 0 || i >= pictures.Length) return null;
            if (pictures[i] == null) pictures[i] = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/History/PitHistory" + (i + 1).ToString("00"), false) ?? BaseContent.ClearTex;
            return pictures[i] == BaseContent.ClearTex ? null : pictures[i];
        }

        static float Para(float w, float y, string text, Color col, GameFont font, float after) { return Para(0f, w, y, text, col, font, after); }

        static float Para(float x, float w, float y, string text, Color col, GameFont font, float after)
        {
            Text.Font = font;
            float h = Text.CalcHeight(text, w);
            GUI.color = col;
            Widgets.Label(new Rect(x, y, w, h), text);
            GUI.color = Color.white;
            Text.Font = GameFont.Small;
            return y + h + after;
        }

        public static void Write(StringBuilder sb)
        {
            int n = Known;
            sb.AppendLine();
            sb.AppendLine("<b>What the cesspit remembers</b>");
            if (n == 0) { sb.AppendLine("  Nothing yet. The pictures in the drowned hall's floor might say something, if they were cleaned; and something down there eats stories."); return; }
            for (int i = 0; i < n; i++) sb.AppendLine("  " + Lines[i]);
            if (n < Lines.Length) sb.AppendLine("  (" + (Lines.Length - n) + " more to learn.)");
            else
            {
                PitLog l = PitLog.Get;
                sb.AppendLine(l != null && l.answered ? "  (All of it is known. The colony has been to the open eye, and it has seen them.)" : "  (All of it is known, and something below the strata has noticed. The next dive past the unbottom will not be to anywhere on the list.)");
            }
        }
    }
}
