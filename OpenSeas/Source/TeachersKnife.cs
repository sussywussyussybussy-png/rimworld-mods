// TEACHER'S KNIFE (OS_TeachersKnife, CompTeachersKnife; given in the bar's OpenForGraduate; in Finished; ThoughtDef
// OS_KnifeSold). When a graduate opens a bar of their own, their teacher hands over a knife: an item set down
// at the new bar, which remembers whose it was. Kept within reach of the pupil's bar (or any bar: it is the
// knife that counts) every plate cut there is a quarter star better ("cut with the knife NAME handed on").
// It can be sold, and a trader pays well for it. If it is sold while the teacher is still with the colony,
// the teacher is hurt by it for ten days (OS_KnifeSold) and a message says so. One knife for each graduation.
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompTeachersKnife : ThingComp
    {
        public Pawn teacher;
        public string teacherName;

        public const string KnifeName = "OS_TeachersKnife";

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_References.Look(ref teacher, "osKnifeTeacher");
            Scribe_Values.Look(ref teacherName, "osKnifeTeacherName");
        }

        public string Whose { get { return teacher != null ? teacher.LabelShort : teacherName.NullOrEmpty() ? "a teacher" : teacherName; } }

        public override string TransformLabel(string label)
        {
            return teacher == null && teacherName.NullOrEmpty() ? label : Whose + "'s " + label;
        }

        public override string CompInspectStringExtra()
        {
            return "Handed on by " + Whose + " when their pupil opened a bar. Kept in reach of a sushi bar, every plate is a quarter star better for it.";
        }

        // Sold to a trader: the teacher hears of it.
        public override void PrePreTraded(TradeAction action, Pawn playerNegotiator, ITrader trader)
        {
            base.PrePreTraded(action, playerNegotiator, trader);
            try
            {
                if (action != TradeAction.PlayerSells || teacher == null || teacher.Dead || teacher.Faction != Faction.OfPlayer) return;
                ThoughtDef hurt = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_KnifeSold");
                if (hurt != null && teacher.needs != null && teacher.needs.mood != null) teacher.needs.mood.thoughts.memories.TryGainMemory(hurt);
                Messages.Message("The knife " + teacher.LabelShort + " handed on to their pupil has been sold. " + teacher.LabelShort + " has heard, and is hurt by it.", MessageTypeDefOf.NegativeEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the teacher's knife, sold: " + e, 81223689); }
        }

        // Make one for this teacher and set it down here.
        public static Thing Give(Pawn teacher, IntVec3 at, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(KnifeName);
            if (def == null || teacher == null || map == null) return null;
            Thing knife = ThingMaker.MakeThing(def);
            CompTeachersKnife c = knife.TryGetComp<CompTeachersKnife>();
            if (c != null) { c.teacher = teacher; c.teacherName = teacher.LabelShort; }
            GenPlace.TryPlaceThing(knife, at, map, ThingPlaceMode.Near);
            return knife;
        }
    }
}
