// THE INK SQUID'S MARKS (round 1272). At night in the drowned library, an ink squid now and then leaves a line of its
// marks on the floor where it is (OS_PitInkMark, a filth that can be mopped up). A colonist who comes within four cells
// of a line and can see it copies it down before it runs, and the line is gone. Every four lines copied, one more line
// of what the squids are writing can be read (PitLog.inkRead, shown in the pit log under "The ink squids' index"),
// with a message; the last with a letter. At most a dozen lines on the floor at once. ErrorOnce 81224492.
// Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitInkMarks
    {
        public const string Def = "OS_PitInkMark", Squid = "Fish_Pit_InkSquid";
        public const int PerLine = 4, MaxOnFloor = 12;
        public const float Chance = 0.12f, Sees = 4f;

        public static readonly string[] Lines =
        {
            "Here is kept everything that was written to be read once and then let go into the sea.",
            "Letters not sent. Letters sent and not opened. Lists of things to buy, long after there was anyone to buy them.",
            "We file them by the hand that wrote them, and by how much it shook.",
            "Nothing is lent. Nothing is overdue. The sea brings them down and we put them away.",
            "The roaches keep the margins clean. The quillfish keep the spines straight. The archivist knows where everything is, and will not say.",
            "We write at night, when the light is out, so that nobody reads over our arms.",
            "What we write is the index. It is very long, and it is not finished, and it is not meant to be.",
            "Under D, for divers: a short entry, and growing. Every one who comes down has a line in it, and most of them have two.",
            "If you have read this far, you are in it now, under your own name, in our hand.",
            "Please put back what you take. Please mind the shelves. Please do not shine the light in our eyes."
        };

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != "Library") return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            PitLog log = PitLog.Get;
            if (def == null || log == null) return;
            List<Thing> marks = map.listerThings.ThingsOfDef(def);
            if (PitBiomes.NightNow() && marks.Count < MaxOnFloor)
            {
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f.Fish == null || f.Fish.defName != Squid || f.Dead || f.Downed || !Rand.Chance(Chance)) continue;
                    IntVec3 c = f.Position;
                    if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstThing(map, def) != null) continue;
                    FilthMaker.TryMakeFilth(c, map, def, 1);
                }
                marks = map.listerThings.ThingsOfDef(def);
            }
            if (marks.Count == 0 || log.inkRead >= Lines.Length * PerLine) return;
            for (int i = marks.Count - 1; i >= 0; i--)
            {
                Thing m = marks[i];
                if (m == null || !m.Spawned) continue;
                Pawn by = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.Awake() && p.Position.InHorDistOf(m.Position, Sees) && GenSight.LineOfSight(p.Position, m.Position, map, true)) { by = p; break; }
                if (by == null) continue;
                IntVec3 at = m.Position;
                m.Destroy();
                Copied(log, by, at, map);
                if (log.inkRead >= Lines.Length * PerLine) return;
            }
        }

        static void Copied(PitLog log, Pawn by, IntVec3 at, Map map)
        {
            log.inkRead++;
            if (log.inkRead == 1)
            {
                Messages.Message(by.LabelShort + " has found a line of marks on the library floor, still wet, and copies it down before it runs. It is not in any hand anyone knows. The pit log keeps the copy.",
                    new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (log.inkRead % PerLine != 0) return;
            int k = log.inkRead / PerLine;
            string line = Lines[k - 1];
            if (k < Lines.Length)
                Messages.Message("With the marks " + by.LabelShort + " has just copied, one more line of the ink squids' writing can be read: \"" + line + "\"",
                    new LookTargets(at, map), MessageTypeDefOf.NeutralEvent, false);
            else
                Find.LetterStack.ReceiveLetter("The ink squids' index",
                    by.LabelShort + " has copied the last of the marks that were missing, and what the ink squids write on the library floor at night can be read through, as far as it goes:\n\n"
                    + string.Join("\n", Lines) + "\n\nThe whole of it is in the pit log.",
                    LetterDefOf.NeutralEvent, new LookTargets(at, map));
        }

        // the pit log's page for it
        public static void Write(System.Text.StringBuilder sb, PitLog log)
        {
            if (log == null || log.inkRead <= 0) return;
            int k = System.Math.Min(Lines.Length, log.inkRead / PerLine);
            sb.AppendLine();
            sb.AppendLine("<b>The ink squids' index</b> (" + log.inkRead + " lines of their marks copied from the library floor)");
            if (k == 0) sb.AppendLine("  Not one word of it can be read yet. More of the marks are needed.");
            for (int i = 0; i < k; i++) sb.AppendLine("  " + Lines[i]);
            if (k < Lines.Length) sb.AppendLine("  ...");
        }
    }
}
