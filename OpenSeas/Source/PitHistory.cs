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
// A message gives the piece as it is learned. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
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
            Messages.Message((by != null ? by.LabelShort + " has " : "The colony has ") + how + " a piece of the cesspit's history (" + l.history + " of " + Lines.Length + "): " + line,
                by != null && by.Spawned ? new LookTargets(by) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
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
