// The Hail (Advanced; parley rail). A long pale thing with a too-human mouth that lies 12-30 cells offshore, level
// with whoever it has chosen. A stalking, taunting, SENTIENT predator: it learns one colonist's name and calls it
// across the water, mostly at night, in the voices of the people that colonist knows: a friend, a lover, a dead
// mother ("Ana? It's your mother. You never came looking for me."). When it speaks in its own voice it uses what it
// has learned about them: who despises them, the limb they lost, what they were as a child. The text floats above
// it and goes to the message log; the sound is a borrowed voice (a man's, a woman's, a child's: whichever matches
// the person it is pretending to be) or its own mocking one.
// Each call wears the mark down (VAE Insanity sanity, and the Hail's own count of how far the mark has been worn,
// so it works without the mod too). The colonist whose voice it borrowed hears that too. When the mark's sanity
// is low, a call at night can get them out of bed and walking down to the waterline (drafting stops it).
// It needs to be ANSWERED: by the mark's mind giving way (sanity below 0.3, or worn through), by the mark walking to
// the water, by anyone answering at the parley rail, or by a shot fired at it (violence is an answer). Then it is
// invited: it turns hostile, comes ashore fast and hunts ONLY the mark, hit-and-run: it bites, slides back into
// the water, taunts ("That hurt, didn't it?") and comes again. It fights whoever attacks it, briefly, and goes back
// to the mark. A downed mark is dragged to the water before it is finished. When the mark is dead it takes the
// body into the sea, thanks them, and after a quiet day it starts on the person who loved them most.
// A silent vigil at the rail settles it for a day and wears its progress back; a hunt in progress stops.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas.Tides.Species
{
    public class Hail : TideBehaviour
    {
        const int Stalk = 0, Hunt = 1, Retreating = 2, TakeBody = 3;

        public Pawn mark;
        int state;
        float erosion;                       // 0..1: how far it has worn the mark down (works without VAE Insanity)
        int calls;
        int nextCall;
        int stateUntil;
        int hits;
        Pawn angryAt;
        int angryUntil;
        int awaySince = -1;
        bool answered;
        int compelledUntil = -1;
        IntVec3 stalkCell = IntVec3.Invalid;
        int nextStalkPick;
        IntVec3 retreatCell = IntVec3.Invalid;
        bool taunted;
        bool lunged;                         // this run has screamed its way out of the water already
        string formerMark;                   // the last one it took: it brings them up to the next
        float markHealth = -1f;              // not saved: re-read after a load

        static readonly Color Lure = new Color(0.86f, 0.88f, 0.92f);

        // The Heralds (or anything else) can hand it someone.
        public void SetMark(Pawn p)
        {
            if (p == null || p.Dead) return;
            mark = p; state = Stalk; calls = 0; erosion = 0.15f; answered = false; markHealth = -1f;
            nextCall = Now + Rand.Range(600, 1500);
            stalkCell = IntVec3.Invalid;
        }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            TideKit.MakeNeutral(Body);
            if (mark == null) mark = PickMark(Map, null);
            state = Stalk;
            nextCall = Now + Rand.Range(1500, 3000);
        }

        public override string ArrivalLetterText()
        {
            // (the name is not given here: something that summons it may hand it another one right after this letter)
            return "Something long and pale is lying in the swell well offshore, keeping exactly level with the colony. When the wind drops you can hear it breathing through its mouth.\n\n"
                + "It already knows one of your names. It will learn the voices by listening. Whatever it says, and whoever it sounds like, it is only asking for one thing: an answer.\n\n"
                + "(Silence at the parley rail is said to bore it.)";
        }
        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatBig; }

        static Pawn PickMark(Map map, Pawn except)
        {
            var list = TideKit.Colonists(map);
            list.Remove(except);
            if (list.Count == 0) return null;
            // it prefers someone who has already lost people: there are more voices to use
            return list.RandomElementByWeight(p => 1f + DeadVoices(p).Count * 2f + (1f - TideKit.SanityOf(p)));
        }

        // The one who loved them most: the next mark after a death.
        static Pawn Friend(Map map, Pawn of)
        {
            Pawn best = null; int bestOp = int.MinValue;
            foreach (Pawn c in TideKit.Colonists(map))
            {
                if (c == of || c.relations == null || of == null) continue;
                int op = c.relations.OpinionOf(of);
                if (op > bestOp) { bestOp = op; best = c; }
            }
            return best ?? PickMark(map, of);
        }

        // ------------------------------------------------------------------ mind
        public override void TickInterval()
        {
            Map map = Map;
            CheckMark(map);
            if (mark == null) return;
            if (comp.Quiet)
            {
                if (state == Hunt || state == Retreating) Calm();
                erosion = Mathf.Max(0f, erosion - 0.0008f);
                return;
            }
            switch (state)
            {
                case Stalk: StalkTick(map); break;
                case Hunt: HuntTick(map); break;
                case Retreating: RetreatTick(map); break;
                case TakeBody: TakeBodyTick(map); break;
            }
        }

        void CheckMark(Map map)
        {
            if (mark == null)
            {
                mark = PickMark(map, null);
                if (mark != null) { calls = 0; erosion = 0f; nextCall = Now + Rand.Range(1500, 3000); state = Stalk; TideKit.MakeNeutral(Body); }
                return;
            }
            if (mark.Dead || mark.Destroyed)
            {
                if (state != TakeBody) { state = TakeBody; stateUntil = Now + 3 * Hour; }
                return;
            }
            if (!TideKit.OnMap(mark, map))
            {
                if (awaySince < 0) awaySince = Now;
                if (state == Hunt) Retreat(2 * Hour);
                if (Now - awaySince > Day)
                {
                    Pawn old = mark;
                    Pawn next = Friend(map, old);
                    if (next != null)
                    {
                        mark = next; calls = 0; erosion = 0.1f; awaySince = -1; answered = false;
                        if (state != Stalk) Calm();
                        TideKit.Say(Body, "Where did " + old.LabelShort + " go, " + next.LabelShort + "?", true, Lure);
                        TideKit.Play("OS_Tide_Hail_Taunt", Body);
                    }
                }
                return;
            }
            awaySince = -1;
        }

        // ------------------------------------------------------------------ stalking
        void StalkTick(Map map)
        {
            if (compelledUntil > Now)
            {
                if (mark.Drafted || mark.Downed || mark.InMentalState) compelledUntil = -1;
                else if (TideKit.ByWater(mark.Position, map))
                {
                    compelledUntil = -1;
                    Invite(mark.LabelShort + " walked down to the water in the dark and stood there. That was an answer.");
                    return;
                }
            }
            if (Now >= nextCall && TideKit.OnMap(mark, map))
            {
                Call(map);
                nextCall = Now + (Night(map) ? Rand.Range(2500, 5000) : Rand.Range(9000, 22000));
            }
            if (TideKit.OnMap(mark, map) && (answered || TideKit.SanityOf(mark) < 0.3f || erosion >= 0.7f))
            {
                Invite(answered ? "Someone answered it." : mark.LabelShort + " could not stop listening any more.");
                return;
            }
            if (Now >= nextStalkPick || !stalkCell.IsValid)
            {
                nextStalkPick = Now + Rand.Range(700, 1300);
                stalkCell = FindStalkCell(map);
                // far and with no way through the water: it goes under and comes up somewhere else
                if (stalkCell.IsValid && !Body.Position.InHorDistOf(stalkCell, 40f) && !Body.CanReach(stalkCell, PathEndMode.OnCell, Danger.Deadly))
                    TideKit.Teleport(Body, stalkCell);
            }
        }

        static bool Night(Map map) { int h = GenLocalDate.HourOfDay(map); return h >= 20 || h < 5; }

        // Open water 12..30 cells from land, level with the mark.
        IntVec3 FindStalkCell(Map map)
        {
            IntVec3 from = TideKit.NearestWater(map, mark.Position, 50);
            if (!from.IsValid) from = Body.Position;
            var picks = new List<IntVec3>();
            var near = new List<IntVec3>();
            int n = GenRadial.NumCellsInRadius(40f);
            for (int i = 0; i < n; i += 5)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                int d = TideKit.DistanceToLand(map, c);
                if (d >= 12 && d <= 30) { picks.Add(c); if (picks.Count >= 16) break; }
                else if (d >= 5 && near.Count < 16) near.Add(c);
            }
            for (int pass = 0; pass < 2; pass++)
            {
                var list = pass == 0 ? picks : near;
                for (int k = 0; k < 4 && list.Count > 0; k++)
                {
                    IntVec3 c = list.RandomElement();
                    if (Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) return c;
                    list.Remove(c);
                }
            }
            IntVec3 any;
            if (TideKit.TryWaterCellNear(map, from, 8, Body, out any)) return any;
            return picks.Count > 0 ? picks[0] : (near.Count > 0 ? near[0] : IntVec3.Invalid);
        }

        void Call(Map map)
        {
            int kind; Pawn borrowed; string text;
            Compose(map, out text, out kind, out borrowed);
            TideKit.Say(Body, text, true, Lure);
            TideKit.Play(kind == 0 ? "OS_Tide_Hail_CallMan" : kind == 1 ? "OS_Tide_Hail_CallWoman" : kind == 2 ? "OS_Tide_Hail_CallChild" : "OS_Tide_Hail_Taunt", Body);
            calls++;
            formerMark = calls > 3 ? null : formerMark;
            if (TideKit.CanHear(mark))
            {
                TideKit.Sanity(mark, -0.03f);
                erosion += 0.04f;
                TideKit.Thought(mark, "OS_Tide_Hail_Called");
            }
            else erosion += 0.01f;      // deaf, but it still knows where they sleep
            foreach (Pawn c in TideKit.Colonists(map))
            {
                if (c == mark || !TideKit.CanHear(c)) continue;
                if (!c.Position.InHorDistOf(Body.Position, 40f) && !c.Position.InHorDistOf(mark.Position, 12f)) continue;
                TideKit.Sanity(c, c == borrowed ? -0.02f : -0.01f);
                TideKit.Thought(c, c == borrowed ? "OS_Tide_Hail_MyVoice" : "OS_Tide_Hail_Overheard");
            }
            // at night a worn mind gets up and goes down to the water
            if (Night(map) && (TideKit.SanityOf(mark) < 0.5f || erosion >= 0.45f) && Rand.Chance(0.3f)) Compel(map);
        }

        void Compel(Map map)
        {
            if (!mark.Spawned || mark.Drafted || mark.Downed || mark.InMentalState || TideKit.ByWater(mark.Position, map)) return;
            IntVec3 w = TideKit.NearestWater(map, mark.Position, 50);
            IntVec3 shore = w.IsValid ? TideKit.NearestShore(map, w, 12) : IntVec3.Invalid;
            if (!shore.IsValid || !mark.CanReach(shore, PathEndMode.OnCell, Danger.Deadly)) return;
            TideKit.Force(mark, TideKit.Goto(shore, LocomotionUrgency.Walk, 2500));
            compelledUntil = Now + 2500;
            Messages.Message(mark.LabelShort + " has got up and is walking down to the water. (Drafting stops it.)", new LookTargets(mark), MessageTypeDefOf.ThreatSmall, false);
        }

        // ------------------------------------------------------------------ what it says
        // A line for the mark: in a borrowed voice (kind 0 a man, 1 a woman, 2 a child; `borrowed` is the living
        // colonist whose voice it used, if any), or in its own (kind 3).
        void Compose(Map map, out string text, out int kind, out Pawn borrowed)
        {
            string m = mark.LabelShort;
            borrowed = null;
            if (!formerMark.NullOrEmpty() && Rand.Chance(0.6f))
            {
                kind = 3;
                text = Rand.Element(formerMark + " says hello, " + m + ".", "I still have " + formerMark + ", " + m + ". Do you want to see?", formerMark + " called for you at the end, " + m + ".");
                return;
            }
            var dead = DeadVoices(mark);
            var cruel = Cruelties(map, m);
            float r = Rand.Value;
            if (dead.Count > 0 && r < 0.35f)
            {
                DirectPawnRelation rel = dead.RandomElement();
                kind = VoiceKind(rel.otherPawn);
                string role = rel.def.GetGenderSpecificLabel(rel.otherPawn);
                string d = rel.otherPawn.LabelShort;
                text = Rand.Element(m + "? It's your " + role + ". You never came looking for me.",
                    m + ", it's " + d + ". It's so dark down here. Come and see.",
                    "You left me in the water, " + m + ". I kept your place.",
                    m + "... it's " + d + ". I'm not angry any more. Come down.",
                    "Why did you stop saying my name, " + m + "? It's " + d + ".");
                return;
            }
            if (cruel.Count > 0 && r < 0.65f)
            {
                kind = 3;
                text = cruel.RandomElement();
                return;
            }
            Pawn v = BorrowVoice(map);
            if (v != null)
            {
                borrowed = v;
                kind = VoiceKind(v);
                string n = v.LabelShort;
                text = Rand.Element(m + "? It's " + n + ". Come down to the water.",
                    m + "! It's " + n + ", I'm hurt. I'm down by the water. Don't wake the others.",
                    m + "... it's " + n + ". I'm so cold. Why won't you come?",
                    "It's " + n + ", " + m + ". Everyone's asleep. Just you and me, by the water.",
                    m + ", it's me, " + n + ". You walked right past me today.");
                return;
            }
            kind = 3;
            text = Rand.Element("I can hear you breathing, " + m + ".", "Nobody would notice, " + m + ". The water is warm.",
                "I counted your steps today, " + m + ".", m + ". " + m + ". " + m + ".", "Come down, " + m + ". I know you're awake.");
        }

        List<string> Cruelties(Map map, string m)
        {
            var l = new List<string>();
            foreach (Pawn c in TideKit.Colonists(map))
            {
                if (c == mark || c.relations == null) continue;
                if (c.relations.OpinionOf(mark) <= -15) l.Add(c.LabelShort + " told me what they really think of you, " + m + ".");
                if (mark.relations != null && (mark.relations.DirectRelationExists(PawnRelationDefOf.Lover, c) || mark.relations.DirectRelationExists(PawnRelationDefOf.Spouse, c)))
                    l.Add(c.LabelShort + " sleeps so soundly, " + m + ". I've been watching.");
            }
            if (mark.health != null)
            {
                var missing = mark.health.hediffSet.GetMissingPartsCommonAncestors();
                if (missing.Count > 0 && missing[0].Part != null) l.Add("Does the place where your " + missing[0].Part.Label + " was still ache, " + m + "?");
            }
            if (mark.story != null && mark.story.Childhood != null && !mark.story.Childhood.title.NullOrEmpty())
                l.Add("You were a " + mark.story.Childhood.title.ToLowerInvariant() + " once, " + m + ". Look at you now.");
            if (mark.needs != null && mark.needs.mood != null && mark.needs.mood.CurLevel < 0.3f) l.Add("You're so tired, " + m + ". The water would hold you.");
            return l;
        }

        static List<DirectPawnRelation> DeadVoices(Pawn p)
        {
            var l = new List<DirectPawnRelation>();
            if (p == null || p.relations == null) return l;
            foreach (DirectPawnRelation r in p.relations.DirectRelations)
            {
                if (r.otherPawn == null || !r.otherPawn.Dead || r.otherPawn.RaceProps == null || !r.otherPawn.RaceProps.Humanlike) continue;
                if (r.def == PawnRelationDefOf.Parent || r.def == PawnRelationDefOf.Child || r.def == PawnRelationDefOf.Sibling || r.def == PawnRelationDefOf.Spouse
                    || r.def == PawnRelationDefOf.Lover || r.def == PawnRelationDefOf.Fiance || r.def == PawnRelationDefOf.ExSpouse || r.def == PawnRelationDefOf.ExLover) l.Add(r);
            }
            return l;
        }

        // A colonist the mark trusts (likes, or loves): the voice it will wear.
        Pawn BorrowVoice(Map map)
        {
            var list = TideKit.Colonists(map);
            list.Remove(mark);
            if (list.Count == 0) return null;
            return list.RandomElementByWeight(c =>
            {
                float w = 1f;
                if (mark.relations != null)
                {
                    w += Mathf.Max(0, mark.relations.OpinionOf(c)) / 20f;
                    if (mark.relations.DirectRelationExists(PawnRelationDefOf.Lover, c) || mark.relations.DirectRelationExists(PawnRelationDefOf.Spouse, c)) w += 3f;
                }
                return w;
            });
        }

        static int VoiceKind(Pawn p)
        {
            if (p == null) return 3;
            if (p.ageTracker != null && p.ageTracker.AgeBiologicalYears < 13) return 2;
            return p.gender == Gender.Female ? 1 : 0;
        }

        // ------------------------------------------------------------------ the hunt
        void Invite(string why)
        {
            state = Hunt; hits = 0; answered = false; compelledUntil = -1; markHealth = -1f; lunged = false;
            TideKit.MakeHostile(Body);
            string m = mark.LabelShort;
            TideKit.Say(Body, "Thank you, " + m + ". I'm coming up.", true, TideKit.Threat);
            TideKit.Play("OS_Tide_Hail_Laugh", Body);
            TideKit.Sanity(mark, -0.05f);
            Find.LetterStack.ReceiveLetter("The Hail is coming ashore", why + "\n\nThe thing in the water has stopped calling. It is coming up out of the sea for " + m + ", and it is fast.",
                LetterDefOf.ThreatBig, new LookTargets(Body));
        }

        void HuntTick(Map map)
        {
            TideKit.MakeHostile(Body);
            if (!TideKit.OnMap(mark, map)) return;
            if (Body.health.summaryHealth.SummaryHealthPercent < 0.35f && Rand.Chance(0.5f)) { Retreat(4 * Hour); return; }
            float h = mark.health.summaryHealth.SummaryHealthPercent;
            if (!lunged && Body.Position.InHorDistOf(mark.Position, 7.5f))
            {
                lunged = true;
                TideKit.Play("OS_Tide_Hail_Lunge", Body);
                if (Body.Position.ShouldSpawnMotesAt(map) && TideKit.IsWater(Body.Position, map)) FleckMaker.WaterSplash(Body.DrawPos, map, 2.5f, 5f);
            }
            // never finish them on dry land: end a melee job that was started before they went down
            if (mark.Downed && !TideKit.IsWater(mark.Position, map) && TideKit.Doing(Body, JobDefOf.AttackMelee) && Body.jobs != null)
                Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
            if (Body.Position.InHorDistOf(mark.Position, 2.8f))
            {
                if (markHealth >= 0f && h < markHealth - 0.004f)
                {
                    hits++;
                    if (!mark.Downed && hits >= (Rand.Chance(0.5f) ? 1 : 2)) { markHealth = h; Retreat(Rand.Range(1200, 2400)); return; }
                }
                // a downed mark is dragged to the water before it is finished
                if (mark.Downed && !TideKit.IsWater(mark.Position, map))
                {
                    IntVec3 w = TideKit.NearestWater(map, mark.Position, 30);
                    if (w.IsValid) TideKit.Drag(mark, w, 1, 90);
                }
            }
            markHealth = h;
        }

        void Retreat(int ticks)
        {
            state = Retreating; hits = 0; taunted = false;
            stateUntil = Now + ticks;
            retreatCell = TideKit.Offshore(Map, Body.Position, 6, 30);
            if (!retreatCell.IsValid) retreatCell = TideKit.NearestWater(Map, Body.Position, 40, true);
        }

        void RetreatTick(Map map)
        {
            if (!taunted && (Now > stateUntil - 900 || (TideKit.IsWater(Body.Position, map) && TideKit.DistanceToLand(map, Body.Position) >= 3)))
            {
                taunted = true;
                Taunt(map);
            }
            if (Now < stateUntil) return;
            if (TideKit.OnMap(mark, map)) { state = Hunt; markHealth = -1f; lunged = false; }
            else Calm();
        }

        void Taunt(Map map)
        {
            string m = mark.LabelShort;
            Pawn v = BorrowVoice(map);
            string other = v != null ? v.LabelShort : "your mother";
            var lines = new List<string> { "That hurt, didn't it, " + m + "?", "Run, " + m + ". I like it when you run.", "Call for " + other + ". See who comes.",
                "I'll be back before you stop shaking, " + m + ".", "Again?", "You taste like the others, " + m + "." };
            if (mark.Downed) lines = new List<string> { "Shh, " + m + ". Nearly there.", "Don't try to get up, " + m + "." };
            TideKit.Say(Body, lines.RandomElement(), true, TideKit.Threat);
            TideKit.Play(Rand.Chance(0.35f) ? "OS_Tide_Hail_Laugh" : "OS_Tide_Hail_Taunt", Body);
            if (TideKit.CanHear(mark)) TideKit.Sanity(mark, -0.02f);
        }

        void TakeBodyTick(Map map)
        {
            Corpse c = mark != null ? mark.Corpse : null;
            if (c == null || !c.Spawned || c.Map != map || Now > stateUntil) { AfterKill(map, false); return; }
            TideKit.MakeHostile(Body);
            if (Body.Position.InHorDistOf(c.Position, 1.9f))
            {
                string name = mark.LabelShort;
                TideKit.Say(Body, "Thank you, " + name + ".", true, TideKit.Threat);
                TideKit.Play("OS_Tide_Hail_Laugh", Body);
                TideKit.PullUnder(c, "The pale thing took " + name + "'s body in its mouth and went back into the sea with it. For a moment, from a long way out, it sounded as if " + name + " was calling.");
                AfterKill(map, true);
            }
        }

        void AfterKill(Map map, bool took)
        {
            Pawn old = mark;
            formerMark = old != null ? old.LabelShort : null;
            Calm();
            Pawn next = Friend(map, old);
            mark = next;
            calls = 0; erosion = 0.15f; answered = false;
            nextCall = Now + Day;            // one quiet night, so that they hope
            if (next != null && took) TideKit.Thought(next, "OS_Tide_Hail_Called");
        }

        void Calm()
        {
            state = Stalk; hits = 0; angryAt = null; stalkCell = IntVec3.Invalid; compelledUntil = -1;
            TideKit.MakeNeutral(Body);
        }

        // ------------------------------------------------------------------ jobs
        public override Job TryGiveJob()
        {
            if (Body.Downed || !Body.Spawned) return null;
            Map map = Map;
            if (angryAt != null && Now < angryUntil && state != Stalk && TideKit.OnMap(angryAt, map) && !angryAt.Downed && Body.Position.InHorDistOf(angryAt.Position, 12f)
                && Body.CanReach(angryAt, PathEndMode.Touch, Danger.Deadly))
            {
                // briefly: it does not stay to finish someone who is not its listener
                Job fight = Run(TideKit.Attack(angryAt, 300));
                fight.killIncappedTarget = false;
                return fight;
            }
            switch (state)
            {
                case Stalk:
                    if (!stalkCell.IsValid) return null;
                    if (Body.Position.InHorDistOf(stalkCell, 3f)) return TideKit.Wait(Rand.Range(300, 700));   // lying in the swell, watching
                    if (!Body.CanReach(stalkCell, PathEndMode.OnCell, Danger.Deadly)) return null;
                    return TideKit.Goto(stalkCell, LocomotionUrgency.Walk, 2000);
                case Hunt:
                    if (mark == null || !TideKit.OnMap(mark, map)) return TideKit.Wait(120);
                    if (mark.Downed && !TideKit.IsWater(mark.Position, map))
                    {
                        if (Body.Position.InHorDistOf(mark.Position, 1.5f)) return TideKit.Wait(60);
                        // (carried indoors to a bed: it waits in the water nearest them instead of pathing into a wall)
                        if (Body.CanReach(mark.Position, PathEndMode.OnCell, Danger.Deadly)) return Run(TideKit.Goto(mark.Position, LocomotionUrgency.Sprint, 120));
                    }
                    else if (Body.CanReach(mark, PathEndMode.Touch, Danger.Deadly)) return Run(TideKit.Attack(mark, 400));
                    IntVec3 w = TideKit.NearestWater(map, mark.Position, 40);
                    if (w.IsValid && w != Body.Position && Body.CanReach(w, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(w, LocomotionUrgency.Jog, 600);
                    return TideKit.Wait(240);
                case Retreating:
                    if (retreatCell.IsValid && !Body.Position.InHorDistOf(retreatCell, 2f) && Body.CanReach(retreatCell, PathEndMode.OnCell, Danger.Deadly))
                        return TideKit.Goto(retreatCell, LocomotionUrgency.Sprint, 900);
                    return TideKit.Wait(240);
                case TakeBody:
                    Corpse c = mark != null ? mark.Corpse : null;
                    if (c != null && c.Spawned && c.Map == map)
                    {
                        // beside it (or on it): wait for TakeBodyTick to take it, never a Goto to its own cell
                        if (Body.Position.InHorDistOf(c.Position, 1.9f)) return TideKit.Wait(30);
                        if (Body.CanReach(c.Position, PathEndMode.OnCell, Danger.Deadly))
                            return Run(TideKit.Goto(c.Position, LocomotionUrgency.Sprint, 600));
                    }
                    return null;
            }
            return null;
        }

        static Job Run(Job j) { if (j != null) j.locomotionUrgency = LocomotionUrgency.Sprint; return j; }

        // ------------------------------------------------------------------ being hurt
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || by == Body || by.Dead) return;
            if (state == Stalk && mark != null && !mark.Dead && TideKit.OnMap(mark, Map) && (by.Faction == Faction.OfPlayer || by.IsColonist))
            {
                comp.quietUntil = 0;     // a vigil does not survive a gunshot
                Invite(by.LabelShort + " attacked it. Violence is an answer too.");
            }
            if (by != mark && state != Stalk)
            {
                angryAt = by;
                angryUntil = Now + 900;
            }
        }

        public override void OnDowned()
        {
            // one last borrowed voice
            if (mark == null || mark.Dead) return;
            Pawn v = BorrowVoice(Map);
            string n = v != null ? v.LabelShort : "your mother";
            TideKit.Say(Body, "It's me, " + n + "! " + mark.LabelShort + ", don't let them hurt me!", true, Lure);
            TideKit.Play(v != null && VoiceKind(v) == 1 ? "OS_Tide_Hail_CallWoman" : v != null && VoiceKind(v) == 2 ? "OS_Tide_Hail_CallChild" : "OS_Tide_Hail_CallMan", Body);
        }

        public override void OnSpawned(bool respawningAfterLoad)
        {
            if (respawningAfterLoad || !comp.arrived) return;
            // out of a holding platform: it remembers who kept it
            if (mark == null || mark.Dead) mark = PickMark(Map, null);
            if (mark != null && TideKit.OnMap(mark, Map)) { state = Hunt; hits = 0; markHealth = -1f; TideKit.MakeHostile(Body); TideKit.Say(Body, mark.LabelShort + ". I'm out.", true, TideKit.Threat); }
            else Calm();
        }

        // ------------------------------------------------------------------ the parley rail
        public override IEnumerable<KeyValuePair<string, int>> ServiceOptions()
        {
            yield return new KeyValuePair<string, int>("Keep a silent vigil (settles it for a day)", 0);
            yield return new KeyValuePair<string, int>("Answer the voice (it comes ashore for its listener)", 1);
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            if (reply == 1)
            {
                TideKit.Sanity(worker, -0.05f);
                if (mark != null && !mark.Dead && TideKit.OnMap(mark, Map) && state == Stalk) Invite(worker.LabelShort + " answered it from the rail.");
                else answered = true;
                return false;
            }
            Calm();
            comp.Settle(24);
            erosion = Mathf.Max(0f, erosion - 0.25f);
            TideKit.Sanity(worker, -0.02f);
            TideKit.Say(Body, worker.LabelShort + "? You can talk to me, you know.", false, Lure);
            return true;
        }

        // ------------------------------------------------------------------ show
        public override string InspectExtra()
        {
            if (mark == null) return "Listening to the shore.";
            string m = mark.LabelShort;
            switch (state)
            {
                case Hunt: return "Invited. It is hunting " + m + ".";
                case Retreating: return "Back in the water. It will come for " + m + " again.";
                case TakeBody: return "It wants " + m + "'s body.";
            }
            return "It is calling " + m + " (" + calls + (calls == 1 ? " call" : " calls") + "). It wants an answer.";
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || mark == null) return null;
            if (about == mark) return "Something in the sea calls you by name at night, in the voices of people you know. You must not answer it.";
            return "Something offshore calls " + mark.LabelShort + " by name at night, using other people's voices.";
        }

        public override void ExposeData()
        {
            Scribe_References.Look(ref mark, "mark");
            Scribe_Values.Look(ref state, "state");
            Scribe_Values.Look(ref erosion, "erosion");
            Scribe_Values.Look(ref calls, "calls");
            Scribe_Values.Look(ref nextCall, "nextCall");
            Scribe_Values.Look(ref stateUntil, "stateUntil");
            Scribe_Values.Look(ref hits, "hits");
            Scribe_References.Look(ref angryAt, "angryAt");
            Scribe_Values.Look(ref angryUntil, "angryUntil");
            Scribe_Values.Look(ref awaySince, "awaySince", -1);
            Scribe_Values.Look(ref answered, "answered");
            Scribe_Values.Look(ref compelledUntil, "compelledUntil", -1);
            Scribe_Values.Look(ref stalkCell, "stalkCell", IntVec3.Invalid);
            Scribe_Values.Look(ref retreatCell, "retreatCell", IntVec3.Invalid);
            Scribe_Values.Look(ref taunted, "taunted");
            Scribe_Values.Look(ref lunged, "lunged");
            Scribe_Values.Look(ref formerMark, "formerMark");
        }
    }
}
