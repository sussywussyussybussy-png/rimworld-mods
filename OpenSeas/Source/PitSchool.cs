// THE DROWNED SCHOOL (round 790), a stratum below the unbottom. Classrooms of little wooden desks in rows on scuffed
// pine floorboards (OS_PitSchoolBoards), coats still on the pegs, and at the front of every room a blackboard
// (OS_PitFeature_Blackboard) with a question chalked on it that nobody has wiped off. A bell in the corridor rings for
// lessons nobody comes to, except the fish. By day chalk crabs scuttle along the chalk ledges, pencil fish swim in
// straight lines and hopscotch snails go round the playground; at night truant squid sit at the back of the empty
// rooms, prefect cuttles patrol the corridors, and the headmaster shark, black as a gown, hunts. Very rarely the
// lollipop whale waits at the gate, to see everyone safely across.
//  - THE BLACKBOARD (round 790). Each dive the blackboards all ask one of Questions (question, chosen when the first
//    diver comes to one, a question the colony has not yet got right if there is one; PitLog.lessonsLearned keeps
//    those). A diver who stands at a blackboard (within Reach) BoardLooks looks has a go, once a dive each
//    (answered): right AnswerBase + AnswerPerSkill for each level of Intellectual, at most AnswerMax. Right: a gold star
//    (PitLog.goldStars), "a gold star" (+3), and some Intellectual learning (RightXp). Wrong: "got it wrong on the
//    board" (-1), and the chalk writes the answer underneath, which they learn a little from all the same (WrongXp).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitSchool
    {
        public const string Key = "School", BoardDef = "OS_PitFeature_Blackboard", Boards = "OS_PitSchoolBoards", WhaleDef = "Fish_Pit_LollipopWhale";
        public const float Reach = 1.5f, AnswerBase = 0.3f, AnswerPerSkill = 0.05f, AnswerMax = 0.95f, RightXp = 600f, WrongXp = 200f;
        public const int BoardLooks = 2;

        // The drowned school's questions, and their answers, in the neat round handwriting on the boards.
        public static readonly string[] Questions =
        {
            "How many legs has a crab, if it has lost two and grown one back?|nine",
            "Spell DROWNED.|D-R-O-W-N-E-D, and no, it does not have an E at the end",
            "If a whale sets out at noon at two knots, when does it arrive?|when it likes",
            "Name the seven seas.|the Salt, the Glass, the Weed, the Ink, the Bell, the Sleeping and this one",
            "What is the capital of the bottom of the sea?|the cesspit",
            "Which is heavier, a ton of feathers or a ton of water?|neither, but the water is wetter",
            "Divide one fish fairly among three divers.|you cannot; the cook gets it",
            "What goes up a ladder and never comes down?|the tide, here",
            "Draw a map of somewhere you have never been.|any answer is right, so long as it is drawn carefully",
            "Who rings the bell?|nobody; it rings anyway",
            "How deep is the sea?|one layer deeper than you have been",
            "Put these in order: spring, summer, autumn, winter, spring.|it goes round",
            "What do you call a fish with no eyes?|a fsh",
            "Why do the machines in the launderette keep turning?|they are waiting for everyone to be paired",
            "What is the opposite of drowned?|home",
            "Write out one hundred times: I will not swim in the corridors.|the chalk has already done it, round the walls",
        };

        public static string Q(int i) { string s = Questions[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string A(int i) { string s = Questions[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.answered.Contains(p.thingIDNumber)) continue;
                Thing b = Near(boards, p.Position, Reach);
                if (b == null) { mem.boardNear.Remove(p.thingIDNumber); continue; }
                if (mem.question < 0) mem.question = Pick();
                int n;
                mem.boardNear.TryGetValue(p.thingIDNumber, out n);
                mem.boardNear[p.thingIDNumber] = ++n;
                if (n < BoardLooks) { MoteMaker.ThrowText(b.DrawPos, map, "*" + Q(mem.question) + "*", 4f); continue; }
                mem.boardNear.Remove(p.thingIDNumber);
                mem.answered.Add(p.thingIDNumber);
                Answer(p, b, map, mem.question);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Questions.Length; i++) if (log == null || !log.lessonsLearned.Contains(Q(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Questions.Length);
        }

        static void Answer(Pawn p, Thing board, Map map, int q)
        {
            int skill = p.skills != null ? p.skills.GetSkill(SkillDefOf.Intellectual).Level : 0;
            float chance = Math.Min(AnswerMax, AnswerBase + AnswerPerSkill * skill);
            bool right = Rand.Chance(chance);
            PitLog log = PitLog.Get;
            if (right)
            {
                if (log != null)
                {
                    log.goldStars++;
                    if (!log.lessonsLearned.Contains(Q(q))) log.lessonsLearned.Add(Q(q));
                }
                if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, RightXp, false);
                PitThoughts.Give(p, "OS_PitThought_GoldStar");
                MoteMaker.ThrowText(p.DrawPos, map, "*a gold star*", 4f);
                Messages.Message("On the blackboard in the drowned school, in neat round chalk: " + Q(q) + " " + p.LabelShort + " had a go. \"" + A(q).CapitalizeFirst() + ".\" Right. A little gold star stuck itself to the back of their hand. (" + (log != null ? log.goldStars : 0) + " gold stars for the colony.)", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, WrongXp, false);
                PitThoughts.Give(p, "OS_PitThought_WrongAnswer");
                MoteMaker.ThrowText(board.DrawPos, map, "*squeak, squeak*", 3f);
                Messages.Message("On the blackboard in the drowned school, in neat round chalk: " + Q(q) + " " + p.LabelShort + " had a go, and got it wrong, and the board rubber rubbed it out by itself and the chalk wrote underneath, very neatly: " + A(q) + ".", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
