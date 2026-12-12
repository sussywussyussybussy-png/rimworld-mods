// THE DROWNED SCHOOL (round 790), a stratum below the unbottom. Classrooms of little wooden desks in rows on scuffed
// pine floorboards (OS_PitSchoolBoards), coats still on the pegs, and at the front of every room a blackboard
// (OS_PitFeature_Blackboard) with a question chalked on it that nobody has wiped off. A bell in the corridor rings for
// lessons nobody comes to, except the fish. By day chalk forams creep along the chalk ledges, pencil fish swim in
// straight lines and hopscotch frogs go round the playground; at night truant clownfish sit at the back of the empty
// rooms, prefect caddisflies (larvae in blazer cases) patrol the corridors, and the headmaster marabou, black as a
// gown, hunts. Very rarely the lollipop elephant waits at the gate, to see everyone safely across.
// Redesign 16 (9 Dec): these were a crab, a snail, a squid, a cuttle, a shark and a whale; the pencil fish was already
// its own animal and stays one. The defNames stay.
//  - THE BLACKBOARD (round 790). Each dive the blackboards all ask one of Questions (question, chosen when the first
//    diver comes to one, a question the colony has not yet got right if there is one; PitLog.lessonsLearned keeps
//    those). A diver who stands at a blackboard (within Reach) BoardLooks looks has a go, once a dive each
//    (answered): right AnswerBase + AnswerPerSkill for each level of Intellectual, at most AnswerMax. Right: a gold star
//    (PitLog.goldStars), "a gold star" (+3), and some Intellectual learning (RightXp). Wrong: "got it wrong on the
//    board" (-1), and the chalk writes the answer underneath, which they learn a little from all the same (WrongXp).
//  - DETENTION (round 791). At the start of a dive the school bell is hung in a corridor (OS_PitFeature_SchoolBell,
//    on an open cell by a wall; bellHung). A diver who stands at it BellLooks looks rings it, once a dive (bellRung):
//    every hunter on the layer is in detention for DetentionTicks (detentionUntil): any that were hunting stop, and
//    none starts a hunt (Detention, checked in PitHunt with the other hushes). The ringer has "rang the school bell" (+2).
//  - THE REGISTER (round 792). At RegisterHour, once a dive (registerCalled), a voice calls the register through the
//    drowned school. Every diver on the layer answers "present". Then it calls the names of up to RegisterDead of the
//    colony's dead, and for each one, somewhere in the school, a pencil fish answers "present" in their place (if any
//    pencil fish are about). Every diver has "the register" (OS_PitThought_Register): +1, or +3 if the dead answered.
//  - THE CROSSING (round 793). The lollipop elephant, the rare, is the school's crossing patrol. While it lives on the
//    layer, a hunter that sees a diver within Crossing cells of the elephant does not start after them (PitSchool.SeenAcross,
//    a per-pair skip in PitHunt): the elephant holds up its trunk like a lollipop sign ("*STOP*"). The first time each diver
//    is seen across (crossed), they have "seen across" (OS_PitThought_SeenAcross, +2).
//  - THE SCHOOL REPORT (round 794). The colony's ReportStars-th gold star brings a school report home (PitLog.
//    schoolReport; OS_PitSchoolReport, Building_PitSchoolReport, given minified to the diver, with a letter). Its
//    inspect string reads the colony's gold stars, lessons learned out of sixteen, and a teacher's remark. Every
//    morning at ReportHour everyone in its room reads it: OS_PitThought_SchoolReport, "could do better" (+1), "a credit
//    to the colony" (+2, from ReportCredit stars) or "top of the class" (+4, every lesson learned). ErrorOnce 81224163.
//  - THE NEW PUPIL (round 795). When detention ends (detentionOver), one hunter on the layer has learned its lesson and
//    stays a pupil for the rest of the dive (mem.pupils): it never starts a hunt again (PitSchool.Pupil, a per-pair
//    skip in PitHunt). A diver who has a go at a blackboard with a pupil within PupilReach cells is whispered the answer:
//    PupilHelp more chance, and a word in the message.
//  - PARENTS' EVENING (round 796). At ParentsHour, once a dive (parentsEvening), if the headmaster marabou is on the
//    layer it stops whatever it is doing and sits at a little desk until ParentsTicks have passed (parentsUntil); it
//    hunts no one meanwhile (PitSchool.Interviewing, a per-pair skip in PitHunt). A diver who comes within ParentsReach
//    of it has the colony's report read back to them, once (parentsMet): OS_PitThought_ParentsEvening, "a word with
//    the headmaster" (-1, under ReportCredit gold stars) or "a glowing report" (+3).
//  - SPORTS DAY (round 797). At SportsHour, once a dive (sportsDay), the divers on the layer run a race across the
//    flooded playing field, each by MoveSpeed and luck; a lone diver races the hopscotch frog, if there is one, and
//    loses SnailWins of the time. The winner (if a diver) gets a rosette (OS_PitRosette; PitLog.rosettes, read on the
//    school report) and "won on sports day" (+4); everyone else who ran, "ran on sports day" (+1).
//  - THE SCHOOL PLAY (round 798). At PlayHour, once a dive (schoolPlay), every diver on the layer is handed a part
//    from Parts, and for PlayTicks (playUntil) every creature on the layer is the audience and nothing starts a hunt
//    (PitSchool.Play, a map-wide hush in PitHunt). If the truant clownfish is about, it plays the lead in a cardboard crown.
//    The applause goes by the divers' best Artistic: OS_PitThought_SchoolPlay, "fluffed my lines" (+1), "the school
//    play" (+3, from PlayGood) or "a standing ovation" (+6, from PlayGreat); every diver learns PlayXp Artistic.
//  - THE LAST DAY OF TERM (round 799), the end of the school. When the colony has learned all sixteen lessons
//    (PitLog.lastDayOfTerm, once ever; LastDay from Answer), the bell rings itself, every creature on the layer stops what
//    it is doing, and the school lets out: every colonist has "school's out" (OS_PitThought_SchoolsOut; +6 on the layer,
//    +3 elsewhere), the diver gets the leavers' book (OS_PitLeaversBook, Building_PitLeaversBook: every day at HomeTime,
//    everyone in its room has "home time" +2 and HomeXp Intellectual; ErrorOnce 81224164), and from then on the school
//    is on holiday: nothing hunts on its layer ever again (PitSchool.Holiday, a map-wide hush in PitHunt).
//  - THE TRUANT (round 1489). When the register is called, one name is never answered: the truant clownfish's, marked
//    absent (mem.truantAbsent). It only comes in at night. The first diver who comes within TruantReach of a truant
//    clownfish later that dive has found it (mem.truantFound, once a dive): it is marked "present, late", the colony has
//    a gold star for it (PitLog.goldStars, which can bring the school report home), and the finder has "found the
//    truant" (OS_PitThought_FoundTheTruant, +3).
//  - THE SCHOOL PHOTOGRAPH (round 1490). At PhotoHour, on a dive when the register has been called, once a dive
//    (mem.photoDay), the whole school sits for its photograph in the playground, and the divers on the layer with it.
//    The first time, the photograph comes home (PitLog.schoolPhoto; OS_PitSchoolPhoto, Building_PitSchoolPhoto, given
//    minified to a diver, with a letter); after that, divers not yet in it appear in it at home (PitLog.photoIds,
//    photoNames). Its inspect string names everyone in it, and who is gone. Every evening at LookHour everyone in its
//    room looks at it: OS_PitThought_SchoolPhoto, "the school photograph" (+1), "in the school photograph" (+2, if they
//    are in it) or "faces in the photograph" (+1, if someone in it has died or left). ErrorOnce 81237230.
//  - KEEPING CAVE (round 1572). The prefect caddisflies, in their blazer cases, are meant to keep order; but the first
//    time the headmaster marabou would turn on a diver with a prefect caddisfly within CaveReach of them, the prefect
//    hisses "cave!" (what you say at school when a master is coming), and the marabou does not start after that diver
//    for CaveTicks (PitSchool.Cave, a per-pair skip in PitHunt; mem.caveKept and caveUntil, once a dive each diver).
//    The diver has "someone kept cave" (OS_PitThought_KeptCave, +2).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    // The leavers' book at home (round 799).
    public class Building_PitLeaversBook : Building
    {
        public const int HomeTime = 16;
        public const float HomeXp = 200f;
        int lastDay = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osLeaversDay", -1);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != HomeTime) return;
                lastDay = day;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int n = 0;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_HomeTime");
                    if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, HomeXp, false);
                    n++;
                }
                if (n > 0) MoteMaker.ThrowText(DrawPos, Map, "*home time*", 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the leavers' book: " + e, 81224164); }
        }
    }

    // The school photograph at home (round 1490).
    public class Building_PitSchoolPhoto : Building
    {
        public const int LookHour = 19;
        int lastDay = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osSchoolPhotoDay", -1);
        }

        // Ids of the colonists alive and still the colony's, to tell who in the photograph is gone.
        static HashSet<int> Here()
        {
            var here = new HashSet<int>();
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists) here.Add(c.thingIDNumber);
            return here;
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            PitLog log = PitLog.Get;
            if (log == null || log.photoNames.Count == 0) return s;
            HashSet<int> here = Here();
            string names = "";
            int n = Math.Min(log.photoIds.Count, log.photoNames.Count);
            for (int i = 0; i < n; i++)
                names += (i == 0 ? "" : i == n - 1 ? " and " : ", ") + log.photoNames[i] + (here.Contains(log.photoIds[i]) ? "" : " (gone)");
            string add = "The whole drowned school in rows, and among them: " + names + ".";
            return s.NullOrEmpty() ? add : s + "\n" + add;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != LookHour) return;
                lastDay = day;
                PitLog log = PitLog.Get;
                if (log == null || log.photoIds.Count == 0) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                HashSet<int> here = Here();
                bool gone = false;
                foreach (int id in log.photoIds) if (!here.Contains(id)) { gone = true; break; }
                int looked = 0;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_SchoolPhoto", gone ? 2 : log.photoIds.Contains(p.thingIDNumber) ? 1 : 0);
                    looked++;
                }
                if (looked > 0) MoteMaker.ThrowText(DrawPos, Map, gone ? "*still there, in the back row*" : "*say cheese*", 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the school photograph: " + e, 81237230); }
        }
    }

    // The school report at home (round 794).
    public class Building_PitSchoolReport : Building
    {
        public const int ReportHour = 8, ReportCredit = 8;
        int lastDay = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osReportDay", -1);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            PitLog log = PitLog.Get;
            if (log == null) return s;
            string add = "Gold stars: " + log.goldStars + "\nLessons learned: " + log.lessonsLearned.Count + " of " + PitSchool.Questions.Length + (log.rosettes > 0 ? "\nSports day rosettes: " + log.rosettes : "") + "\nTeacher's remark: \"" + PitSchool.Remark(log.goldStars, log.lessonsLearned.Count) + "\"";
            return s.NullOrEmpty() ? add : s + "\n" + add;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != ReportHour) return;
                lastDay = day;
                PitLog log = PitLog.Get;
                if (log == null) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int stage = log.lessonsLearned.Count >= PitSchool.Questions.Length ? 2 : log.goldStars >= ReportCredit ? 1 : 0;
                int read = 0;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    if (p.GetRoom() == room) { PitThoughts.Give(p, "OS_PitThought_SchoolReport", stage); read++; }
                if (read > 0) MoteMaker.ThrowText(DrawPos, Map, "*" + PitSchool.Remark(log.goldStars, log.lessonsLearned.Count) + "*", 4f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the school report: " + e, 81224163); }
        }
    }

    public static class PitSchool
    {
        public const string Key = "School", BoardDef = "OS_PitFeature_Blackboard", Boards = "OS_PitSchoolBoards", WhaleDef = "Fish_Pit_LollipopWhale";
        public const float Reach = 1.5f, AnswerBase = 0.3f, AnswerPerSkill = 0.05f, AnswerMax = 0.95f, RightXp = 600f, WrongXp = 200f;
        public const int BoardLooks = 2;
        public const string BellDef = "OS_PitFeature_SchoolBell";
        public const int BellLooks = 2, DetentionTicks = 2500;
        public const int RegisterHour = 9, RegisterDead = 3;
        public const string PencilDef = "Fish_Pit_PencilFish";
        public const float Crossing = 6f;
        public const string ReportDef = "OS_PitSchoolReport";
        public const int ReportStars = 3;
        public const float PupilReach = 4f, PupilHelp = 0.2f;
        public const string HeadDef = "Fish_Pit_HeadmasterShark";
        public const int ParentsHour = 20, ParentsTicks = 5000;
        public const float ParentsReach = 3f;
        public const int SportsHour = 11;
        public const float SnailWins = 0.15f;
        public const string SnailDef = "Fish_Pit_HopscotchSnail", RosetteDef = "OS_PitRosette";
        public const int PlayHour = 18, PlayTicks = 2500, PlayGood = 6, PlayGreat = 12;
        public const float PlayXp = 400f;
        public const string TruantDef = "Fish_Pit_TruantSquid";
        public const string BookDef = "OS_PitLeaversBook";
        public const float TruantReach = 2.5f;
        public const int PhotoHour = 10;
        public const string PhotoDef = "OS_PitSchoolPhoto";
        public const string PrefectDef = "Fish_Pit_PrefectCuttle", CaveThought = "OS_PitThought_KeptCave";
        public const float CaveReach = 6f;
        public const int CaveTicks = 1500;

        // The parts in the drowned school's play, "The Sea Comes In", handed out from a cardboard box.
        public static readonly string[] Parts =
        {
            "the Narrator", "the Tide (going out)", "the Tide (coming in)", "a Lighthouse", "Third Herring", "the Moon",
            "a Mermaid with one line", "the Back Half of a Whale", "a Rock", "the Wind", "the Drowned Sailor's Ghost",
            "a Sandcastle", "a Very Old Crab", "the Weather", "the Curtain", "Second Wave",
        };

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
            PitSchoolSouls.Tick(map);         // the children at night (PitSchoolSouls.cs)
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            Bell(map, mem);
            DetentionOver(map, mem);
            ParentsEvening(map, mem);
            SportsDay(map, mem);
            SchoolPlay(map, mem);
            Register(map, mem);
            Truant(map, mem);
            Photograph(map, mem);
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
                Answer(p, b, map, mem.question, Whisperer(p, map, mem));
            }
        }

        // ---------------------------------------------------------------- the crossing (round 793)
        public static bool SeenAcross(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            if (f.Fish != null && f.Fish.defName == WhaleDef) return false;
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            Pawn whale = null;
            for (int i = 0; i < whales.Count; i++)
                if (!whales[i].Downed && whales[i].Position.InHorDistOf(d.Position, Crossing)) { whale = whales[i]; break; }
            if (whale == null) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return true;
            if (!mem.crossed.Contains(d.thingIDNumber))
            {
                mem.crossed.Add(d.thingIDNumber);
                MoteMaker.ThrowText(whale.DrawPos, map, "*STOP*", 4f);
                PitThoughts.Give(d, "OS_PitThought_SeenAcross");
                Messages.Message("The " + f.LabelNoCount + " saw " + d.LabelShort + " and started forward, and the lollipop elephant swung up its trunk like a sign and held it there, and the " + f.LabelNoCount + " stopped, and waited, as it was taught, until " + d.LabelShort + " was safely across.", new LookTargets(whale), MessageTypeDefOf.PositiveEvent, false);
            }
            else if (Rand.Chance(0.1f)) MoteMaker.ThrowText(whale.DrawPos, map, "*STOP*", 2f);
            return true;
        }

        // ---------------------------------------------------------------- keeping cave (round 1572)
        public static bool Cave(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || map == null || f.Fish == null || f.Fish.defName != HeadDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            int now = Find.TickManager.TicksGame;
            int k = mem.caveKept.IndexOf(d.thingIDNumber);
            if (k >= 0) return k < mem.caveUntil.Count && now < mem.caveUntil[k];
            List<Pawn> prefects = PitLido.Alive(map, PrefectDef);
            Pawn pr = null;
            for (int i = 0; i < prefects.Count; i++)
                if (prefects[i].Faction == null && !prefects[i].InMentalState && prefects[i].Position.InHorDistOf(d.Position, CaveReach)) { pr = prefects[i]; break; }
            if (pr == null) return false;
            mem.caveKept.Add(d.thingIDNumber);
            while (mem.caveUntil.Count < mem.caveKept.Count - 1) mem.caveUntil.Add(0);
            mem.caveUntil.Add(now + CaveTicks);
            MoteMaker.ThrowText(pr.DrawPos, map, "*cave!*", 4f);
            PitThoughts.Give(d, CaveThought);
            Messages.Message("The headmaster marabou came round the corner of the corridor and saw " + d.LabelShort + ", and a prefect caddisfly by the coat pegs hissed \"cave!\" out of its blazer case, which is what you say at school when a master is coming; and " + d.LabelShort + " was round the next corner before the marabou had its gown straight. Prefects are not supposed to do that.",
                new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // ---------------------------------------------------------------- the register (round 792)
        static void Register(Map map, PitMapMemory mem)
        {
            if (mem.registerCalled || GenLocalDate.HourOfDay(map) != RegisterHour) return;
            List<Pawn> divers = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            if (divers.Count == 0) return;
            mem.registerCalled = true;
            foreach (Pawn p in divers) MoteMaker.ThrowText(p.DrawPos, map, "*present*", 3f);
            var dead = new List<Pawn>();
            foreach (Pawn w in Find.WorldPawns.AllPawnsDead)
                if (w.RaceProps.Humanlike && w.Faction == Faction.OfPlayer) dead.Add(w);
            dead.Shuffle();
            if (dead.Count > RegisterDead) dead.RemoveRange(RegisterDead, dead.Count - RegisterDead);
            List<Pawn> fish = PitLido.Alive(map, PencilDef);
            var answered = new List<string>();
            for (int i = 0; i < dead.Count && fish.Count > 0; i++)
            {
                Pawn f = fish[i % fish.Count];
                MoteMaker.ThrowText(f.DrawPos, map, "*present*", 4f);
                answered.Add(dead[i].LabelShort);
            }
            foreach (Pawn p in divers) PitThoughts.Give(p, "OS_PitThought_Register", answered.Count > 0 ? 1 : 0);
            string names = "";
            for (int i = 0; i < divers.Count; i++) names += (i == 0 ? "" : i == divers.Count - 1 ? " and " : ", ") + divers[i].LabelShort;
            string them = "";
            for (int i = 0; i < answered.Count; i++) them += (i == 0 ? "" : i == answered.Count - 1 ? " and " : ", ") + answered[i];
            mem.truantAbsent = true;
            Messages.Message("Nine o'clock, and a voice through the drowned school is calling the register, name by name, and " + names + " answered \"present\"." + (answered.Count > 0 ? " Then it called " + them + ", who are dead; and each time, from somewhere in the school, a pencil fish answered \"present\" for them." : "") + " One name nobody answered to, though it was called twice. The voice sighed, and a pen scratched: the truant clownfish, absent again.", new LookTargets(divers[0]), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the school photograph (round 1490)
        static void Photograph(Map map, PitMapMemory mem)
        {
            if (mem.photoDay || !mem.registerCalled || GenLocalDate.HourOfDay(map) != PhotoHour) return;
            var sitters = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && !p.InMentalState) sitters.Add(p);
            if (sitters.Count == 0) return;
            PitLog log = PitLog.Get;
            if (log == null) return;
            mem.photoDay = true;
            var fresh = new List<Pawn>();
            foreach (Pawn p in sitters)
            {
                MoteMaker.ThrowText(p.DrawPos, map, "*click*", 3f);
                if (log.photoIds.Contains(p.thingIDNumber)) continue;
                log.photoIds.Add(p.thingIDNumber);
                log.photoNames.Add(p.LabelShort);
                fresh.Add(p);
            }
            string names = "";
            for (int i = 0; i < fresh.Count; i++) names += (i == 0 ? "" : i == fresh.Count - 1 ? " and " : ", ") + fresh[i].LabelShort;
            if (!log.schoolPhoto)
            {
                log.schoolPhoto = true;
                ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail(PhotoDef);
                if (pd == null) return;
                Thing ph = ThingMaker.MakeThing(pd);
                Thing mini = pd.Minifiable ? MinifyUtility.MakeMinified(ph) : ph;
                Pawn by = sitters[0];
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
                Find.LetterStack.ReceiveLetter("The school photograph", "Ten o'clock in the drowned school, and out in the playground someone has set up benches in rows, and a big wooden camera on a tripod with a black cloth over the back of it, and nobody under the cloth.\n\nThe whole school came and sat for it. The chalk forams along the front. The pencil fish in straight lines. The hopscotch frog, cross-legged. The headmaster marabou at the end of the back row, very tall, in its gown. And " + names + ", who were told where to sit by nobody and sat there, squinting, though there is no sun down there to squint at.\n\nThe shutter went, slowly. Afterwards the photograph was lying on the bench, already printed and framed. " + by.LabelShort + " has it. Anyone who sits for the school photograph on a later dive will be in it, at home, the next time someone looks.", LetterDefOf.PositiveEvent, new LookTargets(by));
            }
            else if (fresh.Count > 0)
                Messages.Message("Ten o'clock in the drowned school: photograph day, benches in rows in the playground and the camera with nobody under its cloth. " + names + " sat in the back row, squinting. At home, in the school photograph, there " + (fresh.Count == 1 ? "is a new face" : "are new faces") + " in the back row now.", new LookTargets(fresh[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the truant (round 1489)
        static void Truant(Map map, PitMapMemory mem)
        {
            if (!mem.truantAbsent || mem.truantFound) return;
            List<Pawn> clowns = PitLido.Alive(map, TruantDef);
            if (clowns.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn c = null;
                for (int i = 0; i < clowns.Count; i++) if (clowns[i].Position.InHorDistOf(p.Position, TruantReach)) { c = clowns[i]; break; }
                if (c == null) continue;
                mem.truantFound = true;
                if (c.InMentalState && c.MentalState != null) c.MentalState.RecoverFromState();
                PitLog log = PitLog.Get;
                if (log != null)
                {
                    log.goldStars++;
                    if (!log.schoolReport && log.goldStars >= ReportStars) GiveReport(p, map, log);
                }
                PitThoughts.Give(p, "OS_PitThought_FoundTheTruant");
                MoteMaker.ThrowText(c.DrawPos, map, "*present, late*", 4f);
                MoteMaker.ThrowText(p.DrawPos, map, "*a gold star*", 3f);
                Messages.Message(p.LabelShort + " has found the truant clownfish, at the back of an empty classroom with its chin on the windowsill, looking out at the dark water as if it were a playground. It came along quietly enough. Somewhere a pen scratched in the register: present, late. A gold star for " + p.LabelShort + ", for attendance. (" + (log != null ? log.goldStars : 0) + " gold stars for the colony.)", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- detention (round 791)
        static void Bell(Map map, PitMapMemory mem)
        {
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BellDef);
            if (bd == null) return;
            if (!mem.bellHung)
            {
                mem.bellHung = true;
                if (map.listerThings.ThingsOfDef(bd).Count > 0) return;      // already hung in the corridor (PitLayouts.SchoolLayout)
                for (int tries = 0; tries < 400; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null || !ByWall(c, map)) continue;
                    GenSpawn.Spawn(bd, c, map);
                    break;
                }
                return;
            }
            if (mem.bellRung) return;
            List<Thing> bells = map.listerThings.ThingsOfDef(bd);
            if (bells.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing b = Near(bells, p.Position, Reach);
                if (b == null) { mem.bellNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.bellNear.TryGetValue(p.thingIDNumber, out n);
                mem.bellNear[p.thingIDNumber] = ++n;
                if (n < BellLooks) continue;
                mem.bellRung = true;
                mem.bellNear.Clear();
                mem.detentionUntil = Find.TickManager.TicksGame + DetentionTicks;
                int stopped = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = a as FishPawn;
                    if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                    f.MentalState.RecoverFromState();
                    stopped++;
                }
                PitThoughts.Give(p, "OS_PitThought_RangTheBell");
                MoteMaker.ThrowText(b.DrawPos, map, "*CLANG CLANG CLANG*", 5f);
                Messages.Message(p.LabelShort + " has rung the bell in the drowned school's corridor, hard, the way it was rung for the end of break, and every hunter on the layer" + (stopped > 0 ? " (" + stopped + " of them after someone)" : "") + " has stopped where it is and gone to sit in a classroom in rows, in detention, for an hour.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // Hunters in detention do not hunt (round 791).
        // ---------------------------------------------------------------- the last day of term (round 799)
        static void LastDay(Pawn by, Map map, PitLog log)
        {
            log.lastDayOfTerm = true;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BellDef);
            if (bd != null) foreach (Thing b in map.listerThings.ThingsOfDef(bd)) MoteMaker.ThrowText(b.DrawPos, map, "*CLANG CLANG CLANG CLANG*", 6f);
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead) continue;
                if (f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
                if (Rand.Chance(0.3f)) MoteMaker.ThrowText(f.DrawPos, map, "*SCHOOL'S OUT*", 4f);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_SchoolsOut", c.Map == map ? 1 : 0);
            ThingDef kd = DefDatabase<ThingDef>.GetNamedSilentFail(BookDef);
            if (kd != null)
            {
                Thing k = ThingMaker.MakeThing(kd);
                Thing mini = kd.Minifiable ? MinifyUtility.MakeMinified(k) : k;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The last day of term", "Every question on the drowned school's blackboards has been answered right now, all sixteen, and when " + by.LabelShort + " put the chalk down the board rubbed itself clean and wrote, in big round letters: END OF TERM.\n\nThen the bell rang by itself, and went on ringing, and every creature in the school stopped what it was doing. The chalk forams. The pencil fish. The prefect caddisfly, looking for once as if it might smile. The headmaster marabou took off its gown. And they all went out together through the gate and up into the dark water, the whole school at once, the way children go out on the last day, running, shouting without a sound, and none of them looked back.\n\nOn the teacher's desk there was an autograph book that had not been there before, every page signed: fin prints, claw prints, chalk stars, round careful names. ALL THE BEST, " + col.ToUpper() + ". DON'T FORGET US. " + by.LabelShort + " has it.\n\nThe school is on holiday now. Nothing down there will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Holiday(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.lastDayOfTerm;
        }

        // ---------------------------------------------------------------- the school play (round 798)
        static void SchoolPlay(Map map, PitMapMemory mem)
        {
            if (mem.schoolPlay || GenLocalDate.HourOfDay(map) != PlayHour) return;
            var cast = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && !p.InMentalState) cast.Add(p);
            if (cast.Count == 0) return;
            mem.schoolPlay = true;
            mem.playUntil = Find.TickManager.TicksGame + PlayTicks;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            var parts = new List<string>(Parts);
            parts.Shuffle();
            int best = 0;
            string roles = "";
            for (int i = 0; i < cast.Count; i++)
            {
                Pawn p = cast[i];
                string part = parts[i % parts.Count];
                if (p.skills != null) { best = Math.Max(best, p.skills.GetSkill(SkillDefOf.Artistic).Level); p.skills.Learn(SkillDefOf.Artistic, PlayXp, false); }
                MoteMaker.ThrowText(p.DrawPos, map, "*" + part + "*", 4f);
                roles += (i == 0 ? "" : i == cast.Count - 1 ? " and " : ", ") + p.LabelShort + " as " + part;
            }
            List<Pawn> squids = PitLido.Alive(map, TruantDef);
            if (squids.Count > 0) MoteMaker.ThrowText(squids[0].DrawPos, map, "*the King of the Deep*", 4f);
            int stage = best >= PlayGreat ? 2 : best >= PlayGood ? 1 : 0;
            foreach (Pawn p in cast) PitThoughts.Give(p, "OS_PitThought_SchoolPlay", stage);
            string ending = stage == 2 ? "At the end every creature in the hall rose up off the floor at once, which in water is a standing ovation." : stage == 1 ? "At the end the hall clapped, fins on desks, for a long time." : "Somebody forgot their line and the whole hall whispered it to them at once, and at the end there was a kind, patient sort of clapping.";
            Messages.Message("Six o'clock in the drowned school: the school play, \"The Sea Comes In\". The parts came out of a cardboard box: " + roles + "." + (squids.Count > 0 ? " The truant clownfish, who never comes to lessons, played the King of the Deep in a cardboard crown, and knew every word." : "") + " Every creature on the layer came and sat in rows to watch, and for an hour nothing hunted anybody. " + ending, new LookTargets(cast[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Play(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.schoolPlay && Find.TickManager.TicksGame < mem.playUntil;
        }

        // ---------------------------------------------------------------- sports day (round 797)
        static void SportsDay(Map map, PitMapMemory mem)
        {
            if (mem.sportsDay || GenLocalDate.HourOfDay(map) != SportsHour) return;
            var runners = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && !p.InMentalState) runners.Add(p);
            if (runners.Count == 0) return;
            mem.sportsDay = true;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            Pawn winner = null;
            float best = -1f;
            foreach (Pawn p in runners)
            {
                float score = p.GetStatValue(StatDefOf.MoveSpeed) * Rand.Range(0.7f, 1.3f);
                if (score > best) { best = score; winner = p; }
            }
            string names = "";
            for (int i = 0; i < runners.Count; i++) names += (i == 0 ? "" : i == runners.Count - 1 ? " and " : ", ") + runners[i].LabelShort;
            string text;
            bool snailWon = runners.Count == 1 && snails.Count > 0 && Rand.Chance(SnailWins);
            if (runners.Count == 1 && snails.Count > 0)
                text = "Eleven o'clock: sports day in the drowned school, on the playing field under the water, with chalk lines on the mud. " + names + " was the only one running, so they raced the hopscotch frog, one square at a time" + (snailWon ? ", and somehow, nobody saw how, the frog won. It does not seem surprised." : ", and won, though the frog did very well.");
            else if (runners.Count == 1)
                text = "Eleven o'clock: sports day in the drowned school, on the playing field under the water, with chalk lines on the mud. " + names + " was the only one running, and won by the whole length of the field.";
            else
                text = "Eleven o'clock: sports day in the drowned school, on the playing field under the water, with chalk lines on the mud. " + names + " lined up and raced, slow as dreams, and " + winner.LabelShort + " won.";
            foreach (Pawn p in runners)
            {
                bool won = p == winner && !snailWon;
                PitThoughts.Give(p, "OS_PitThought_SportsDay", won ? 1 : 0);
                MoteMaker.ThrowText(p.DrawPos, map, won ? "*first!*" : "*puff, puff*", 3f);
            }
            if (snailWon) { if (snails.Count > 0) MoteMaker.ThrowText(snails[0].DrawPos, map, "*first*", 3f); }
            else
            {
                PitLog log = PitLog.Get;
                if (log != null) log.rosettes++;
                ThingDef rd = DefDatabase<ThingDef>.GetNamedSilentFail(RosetteDef);
                if (rd != null)
                {
                    Thing r = ThingMaker.MakeThing(rd);
                    if (winner.inventory == null || !winner.inventory.innerContainer.TryAdd(r)) GenPlace.TryPlaceThing(r, winner.PositionHeld, map, ThingPlaceMode.Near);
                }
                text += " A blue rosette pinned itself to " + winner.LabelShort + "'s chest.";
            }
            Messages.Message(text, new LookTargets(winner), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- parents' evening (round 796)
        static void ParentsEvening(Map map, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            if (!mem.parentsEvening)
            {
                if (GenLocalDate.HourOfDay(map) != ParentsHour) return;
                List<Pawn> heads = PitLido.Alive(map, HeadDef);
                if (heads.Count == 0) return;
                mem.parentsEvening = true;
                mem.parentsUntil = now + ParentsTicks;
                foreach (Pawn h in heads)
                {
                    if (h.InMentalState && h.MentalState != null) h.MentalState.RecoverFromState();
                    MoteMaker.ThrowText(h.DrawPos, map, "*sits down at a little desk*", 4f);
                }
                Messages.Message("Eight o'clock in the drowned school: parents' evening. The headmaster marabou has stopped prowling the corridors and folded itself, gown and all, behind a little desk far too small for it, with a sheaf of papers, and is waiting. Anyone who goes and sits across from it will hear how the colony is getting on.", new LookTargets(heads[0]), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (now >= mem.parentsUntil) return;
            List<Pawn> sharks = PitLido.Alive(map, HeadDef);
            if (sharks.Count == 0) return;
            PitLog log = PitLog.Get;
            int stars = log != null ? log.goldStars : 0, lessons = log != null ? log.lessonsLearned.Count : 0;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.parentsMet.Contains(p.thingIDNumber)) continue;
                Pawn h = null;
                for (int i = 0; i < sharks.Count; i++) if (sharks[i].Position.InHorDistOf(p.Position, ParentsReach)) { h = sharks[i]; break; }
                if (h == null) continue;
                mem.parentsMet.Add(p.thingIDNumber);
                bool good = stars >= Building_PitSchoolReport.ReportCredit;
                PitThoughts.Give(p, "OS_PitThought_ParentsEvening", good ? 1 : 0);
                MoteMaker.ThrowText(h.DrawPos, map, good ? "*nods*" : "*taps the papers*", 3f);
                Messages.Message(p.LabelShort + " sat down across the little desk from the headmaster marabou, knees up by their chin, and it shuffled its papers with its bill and read the colony's report aloud in a voice like a drain: " + stars + " gold star" + (stars == 1 ? "" : "s") + ", " + lessons + " lesson" + (lessons == 1 ? "" : "s") + " of " + Questions.Length + " learned. \"" + Remark(stars, lessons) + "\"" + (good ? " Then it clattered its bill, which " + p.LabelShort + " has decided was a laugh." : " Then it looked at " + p.LabelShort + " down its long bill for a long time."), new LookTargets(p), good ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
            }
        }

        public static bool Interviewing(FishPawn f, Map map)
        {
            if (f == null || map == null || f.Fish == null || f.Fish.defName != HeadDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.parentsEvening && Find.TickManager.TicksGame < mem.parentsUntil;
        }

        // ---------------------------------------------------------------- the new pupil (round 795)
        static void DetentionOver(Map map, PitMapMemory mem)
        {
            if (!mem.bellRung || mem.detentionOver || Find.TickManager.TicksGame < mem.detentionUntil) return;
            mem.detentionOver = true;
            var hunters = new List<FishPawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName == WhaleDef) continue;
                if (PitCreatures.Sight(f.Fish.defName, false) <= 0f && PitCreatures.Sight(f.Fish.defName, true) <= 0f) continue;
                hunters.Add(f);
            }
            if (hunters.Count == 0) return;
            FishPawn pupil = hunters.RandomElement();
            mem.pupils.Add(pupil.thingIDNumber);
            MoteMaker.ThrowText(pupil.DrawPos, map, "*raises a fin*", 4f);
            Messages.Message("Detention is over in the drowned school, and the hunters have gone back to the corridors. All but one: the " + pupil.LabelNoCount + " is still sitting at its little desk, very upright, with its fin raised, as if it has a question. It seems to have learned its lesson. It will not hunt again this dive.", new LookTargets(pupil), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Pupil(FishPawn f, Map map)
        {
            if (f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.pupils.Contains(f.thingIDNumber);
        }

        static Pawn Whisperer(Pawn d, Map map, PitMapMemory mem)
        {
            if (mem.pupils.Count == 0) return null;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                if (!a.Dead && !a.Downed && mem.pupils.Contains(a.thingIDNumber) && a.Position.InHorDistOf(d.Position, PupilReach)) return a;
            return null;
        }

        public static bool Detention(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && Find.TickManager.TicksGame < mem.detentionUntil;
        }

        static bool ByWall(IntVec3 c, Map map)
        {
            for (int i = 0; i < 4; i++)
            {
                IntVec3 n = c + GenAdj.CardinalDirections[i];
                if (n.InBounds(map) && !n.Walkable(map)) return true;
            }
            return false;
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Questions.Length; i++) if (log == null || !log.lessonsLearned.Contains(Q(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Questions.Length);
        }

        static void Answer(Pawn p, Thing board, Map map, int q, Pawn whisperer)
        {
            int skill = p.skills != null ? p.skills.GetSkill(SkillDefOf.Intellectual).Level : 0;
            float chance = Math.Min(AnswerMax, AnswerBase + AnswerPerSkill * skill + (whisperer != null ? PupilHelp : 0f));
            string hint = whisperer != null ? " (The " + whisperer.LabelNoCount + " at the next desk, the new pupil, whispered something behind its fin.)" : "";
            bool right = Rand.Chance(chance);
            PitLog log = PitLog.Get;
            if (right)
            {
                if (log != null)
                {
                    log.goldStars++;
                    if (!log.lessonsLearned.Contains(Q(q))) log.lessonsLearned.Add(Q(q));
                }
                if (log != null && !log.schoolReport && log.goldStars >= ReportStars) GiveReport(p, map, log);
                if (log != null && !log.lastDayOfTerm && log.lessonsLearned.Count >= Questions.Length) LastDay(p, map, log);
                if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, RightXp, false);
                PitThoughts.Give(p, "OS_PitThought_GoldStar");
                MoteMaker.ThrowText(p.DrawPos, map, "*a gold star*", 4f);
                Messages.Message("On the blackboard in the drowned school, in neat round chalk: " + Q(q) + " " + p.LabelShort + " had a go. \"" + A(q).CapitalizeFirst() + ".\" Right. A little gold star stuck itself to the back of their hand. (" + (log != null ? log.goldStars : 0) + " gold stars for the colony.)" + hint, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, WrongXp, false);
                PitThoughts.Give(p, "OS_PitThought_WrongAnswer");
                MoteMaker.ThrowText(board.DrawPos, map, "*squeak, squeak*", 3f);
                Messages.Message("On the blackboard in the drowned school, in neat round chalk: " + Q(q) + " " + p.LabelShort + " had a go, and got it wrong, and the board rubber rubbed it out by itself and the chalk wrote underneath, very neatly: " + A(q) + "." + hint, new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the school report (round 794)
        static void GiveReport(Pawn p, Map map, PitLog log)
        {
            log.schoolReport = true;
            ThingDef rd = DefDatabase<ThingDef>.GetNamedSilentFail(ReportDef);
            if (rd == null) return;
            Thing r = ThingMaker.MakeThing(rd);
            Thing mini = rd.Minifiable ? MinifyUtility.MakeMinified(r) : r;
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("A school report", "The colony's " + Find.ActiveLanguageWorker.OrdinalNumber(log.goldStars) + " gold star, on the blackboard in the drowned school. And when " + p.LabelShort + " turned round, one of the little desks had its lid up, and inside was a long cream card in a thin black frame, a crest at the top, ruled lines of round handwriting, and the colony's name on it: a school report.\n\n" + p.LabelShort + " has it. At home it reads out how the colony is getting on: its gold stars, the lessons it has learned, and what the teacher thinks. Everyone in its room reads it in the morning.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        public static string Remark(int stars, int lessons)
        {
            if (lessons >= Questions.Length) return "Top of the class. There is nothing more we can teach you down here. Go home.";
            if (stars >= 12) return "A pleasure to teach. Must stop answering questions that have not been asked yet.";
            if (stars >= 8) return "A credit to the colony. Works hard, swims well, rarely late for the register.";
            if (stars >= 5) return "Shows promise. Must stop looking out of the window at the elephant.";
            return "Could do better. Is easily distracted by things trying to eat them.";
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
