// PIT-HARDENED (round 587). Every bad thing the cesspit does to a diver leaves a mark (OS_PitMarks, severity counts
// them): ambushed and stunned (PitAmbush), a pitch lamprey fastened on (PitLamprey), a bad sting or a ghost net
// (PitStings), a cookiecutter's plug (PitScars). From the third mark on, the diver is pit-hardened: harder to break
// (mental break threshold -4%), a letter the first time. The marks never fade. And a pit-hardened colonist on the same layer teaches a new diver (Teacher, round 1250). From the tenth mark the diver is pit-born: named in the pit log, harder still to break, and at home on every layer (OS_PitBornDive, round 1251). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitHardened
    {
        public const float Hardened = 3f, Born = 10f;
        public const string BornThought = "OS_PitBornDive";

        // how many marks this diver has
        public static float Marks(Pawn p)
        {
            if (p == null || p.health == null) return 0f;
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitMarks");
            Hediff h = def == null ? null : p.health.hediffSet.GetFirstHediffOfDef(def);
            return h == null ? 0f : h.Severity;
        }

        // PIT-BORN, DOWN THERE (round 1251): from PitHunt, each layer: a pit-born diver on a layer is at home
        public static void Tick(Map map)
        {
            if (Find.TickManager.TicksGame % 2500 >= 250 || CesspitLayers.DepthOf(map) < 1) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BornThought);
            if (t == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.needs == null || p.needs.mood == null || Marks(p) < Born) continue;
                p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(t);
                p.needs.mood.thoughts.memories.TryGainMemory(t);
            }
        }

        // AS TEACHERS (round 1250): a new diver (no marks yet) on a layer with a pit-hardened colonist has been told what
        // to watch for, and an ambush stuns them half as long (PitAmbush.Strike). Returns that teacher, or null.
        public static Pawn Teacher(Pawn diver)
        {
            if (diver == null || diver.Map == null || Marks(diver) > 0f) return null;
            IReadOnlyList<Pawn> ours = diver.Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
                if (ours[i] != diver && !ours[i].Dead && Marks(ours[i]) >= Hardened) return ours[i];
            return null;
        }

        public static void Mark(Pawn p, string what)
        {
            if (p == null || p.Dead || p.health == null || p.RaceProps == null || !p.RaceProps.Humanlike) return;
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitMarks");
            if (def == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(def);
            float before = h == null ? 0f : h.Severity;
            if (h == null) { h = p.health.AddHediff(def); h.Severity = 1f; }
            else h.Severity = Math.Min(def.maxSeverity, h.Severity + 1f);
            if (before < Born && h.Severity >= Born)
            {
                // PIT-BORN (round 1251): ten marks, and the pit log names them
                PitLog log = PitLog.Get;
                string name = p.Name != null ? p.Name.ToStringShort : p.LabelShort;
                if (log != null && !log.pitBorn.Contains(name)) log.pitBorn.Add(name);
                Find.LetterStack.ReceiveLetter("Pit-born: " + p.LabelShort, p.LabelShort + " has been " + what + " in the cesspit for the tenth time, and came back up for the tenth time. "
                    + "Down there, " + p.LabelShort + " moves like something that lives there. The pit log has started calling " + p.Possessive() + " name pit-born.\n\n(Pit-born: harder still to break, and glad every time they go down.)", LetterDefOf.PositiveEvent, p);
            }
            if (before < Hardened && h.Severity >= Hardened)
                Find.LetterStack.ReceiveLetter("Pit-hardened: " + p.LabelShort, p.LabelShort + " has been " + what + " in the cesspit, and before that worse. "
                    + p.LabelShort + " does not frighten easily any more, down there or anywhere.\n\n(Pit-hardened: harder to break.)", LetterDefOf.PositiveEvent, p);
        }
    }
}
