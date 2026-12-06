// The Ninth Bell (Basic, shore answering bell). A translucent jelly with a bell inside it, drifting 8-20 cells off
// the coast near the colony (water only). Every dusk (18h) it tolls N strokes, one more than the evening before
// (1..9). The colony must answer from the shore bell with N+1 strokes before midnight. Unanswered or wrong: at
// midnight everyone who heard it walks down to the shoreline nearest it and stands staring out for 1-2 hours
// (drafted colonists resist, at a price), and the one with the least sanity wades out up to the neck. When the
// NINTH toll goes unanswered it surfaces under whoever is in the water and swallows them, and the count starts
// again from one. Answered correctly it is silent and drifts away until the next dusk; answer all nine and it goes.
//
// It is not a sprite on one tile: it is a bell of jelly three tiles across (BigBody.cs, a 3x3 square), with ten
// stinging tentacles trailing three cells behind it and four frilled arms under it (drawn here: DrawBigExtra). What
// its size changes:
//   - all nine tiles of it can be shot and struck, and it stings whoever strikes any of them up close;
//   - whatever swims within three cells of it is among the tentacles: stung (a burn, a moment stunned), not more
//     than once every five seconds each. On the ninth night it waits close inshore, so the starers who wade out
//     are wading into them;
//   - when it feeds it comes up UNDER its victim, the bell round them, and whoever else is inside the bell at that
//     moment is stung hard and thrown out of it;
//   - each stroke shows: the bell swells and its tentacles stand out stiff;
//   - it fits an ordinary holding platform exactly (the bell fills it, tentacles drawn in); on a great vault it
//     hangs with room to trail them.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas.Tides.Species
{
    public class NinthBell : TideBehaviour
    {
        public const string StareJob = "OS_Tide_NinthBell_Stare", WadeJob = "OS_Tide_NinthBell_Wade";
        const int StrokeGap = 150;              // ticks between strokes (2.5 s at speed 1)
        const float Earshot = 50f;

        int strokes;                            // tonight's count, 1..9
        int tollDay = -99;                      // the local day it last tolled
        bool pending;                           // tolled; the shore has not answered yet
        bool answered, wrong;
        int strokesLeft, nextStroke;
        List<Pawn> heard = new List<Pawn>();
        int hungerUntil = -1;                   // the ninth went unanswered: it rises to feed
        Pawn victim;
        int swallowAt = -1;
        int departAt = -1;                      // all nine answered: it leaves
        int secondBellAt = -1;
        int lastSting = -9999;
        IntVec3 patrol = IntVec3.Invalid;
        List<Pawn> overboard = new List<Pawn>();     // went over the side of a ship toward it; hauled back aboard when they come to
        int angryUntil = -1, nextPeal;               // hurt: it has stopped counting and rings at whoever did it
        Pawn provoker;
        IntVec3 angryAt = IntVec3.Invalid;           // where on the sea the last hurt came from
        const int AngerTicks = 5000, PealGap = 480;
        const float PealReach = 30f;
        bool Angry { get { return angryUntil > 0; } }

        // not saved: the keeper's answer being rung at the station
        int answerLeft, answerNext;
        bool wasQuiet;
        IntVec3 answerCell = IntVec3.Invalid;
        // not saved: how it is drawn, and whom its tentacles have just stung
        int lastStroke = -9999, lastStingTold = -99999;
        Vector3 lastAt, drift;
        bool placed;
        readonly Dictionary<int, int> stung = new Dictionary<int, int>();
        const float TentacleReach = 3f;

        int Today
        {
            get
            {
                int x = Now - GenLocalDate.DayTick(Map);
                return x >= 0 ? x / Day : (x - Day + 1) / Day;
            }
        }

        // ------------------------------------------------------------------ arrival
        public override void Arrive()
        {
            // it comes to the water off the colony, not just any shore
            // (a dev summon placed near the colonists stays where it was put)
            List<Pawn> cols = TideKit.Colonists(Map);
            Pawn closest = TideKit.Nearest(cols, Body.Position);
            if (cols.Count > 0 && !closest.Position.InHorDistOf(Body.Position, 40f))
            {
                int x = 0, z = 0;
                foreach (Pawn p in cols) { x += p.Position.x; z += p.Position.z; }
                IntVec3 mid = new IntVec3(x / cols.Count, 0, z / cols.Count);
                IntVec3 shore = TideKit.NearestShore(Map, mid, 56);
                if (shore.IsValid)
                {
                    IntVec3 spot = BandCell(shore, 8, 20, 18);
                    if (spot.IsValid && TideKit.Teleport(Body, spot)) comp.home = spot;
                }
            }
            strokes = 0;
            tollDay = GenLocalDate.HourOfDay(Map) >= 18 ? Today : Today - 1;
        }

        public override string ArrivalLetterText()
        {
            return "A translucent shape is drifting off the coast. Inside it, where a heart would hang, there is a bell.\n\n"
                + "At dusk it will ring. Count the strokes. The shore is expected to answer before midnight, from a shore answering bell, and to give back a little more than it was given.\n\n"
                + "The count will not stay where it starts.";
        }

        public override LetterDef ArrivalLetterDef() { return LetterDefOf.ThreatSmall; }

        // ------------------------------------------------------------------ every tick: the strokes
        public override void Tick()
        {
            if (!Body.Spawned) return;
            // which way it is going, eased: its tentacles trail the other way
            Vector3 at = Body.DrawPos; at.y = 0f;
            if (!placed) { placed = true; lastAt = at; }
            Vector3 moved = at - lastAt;
            lastAt = at;
            if (moved.sqrMagnitude > 1f) moved = Vector3.zero;                 // put somewhere at once: not swimming
            drift = Vector3.Lerp(drift, moved * 60f, 0.04f);
            if (strokesLeft > 0 && Now >= nextStroke && !Body.Downed) Stroke();
            if (answerLeft > 0 && Now >= answerNext)
            {
                answerLeft--;
                answerNext = Now + StrokeGap;
                TideKit.Play("OS_Tide_NinthBell_Answer", answerCell, Map);
            }
            if (secondBellAt > 0 && Now >= secondBellAt)
            {
                secondBellAt = -1;
                TideKit.Play("OS_Tide_NinthBell_SecondBell", Body);
                Messages.Message("A second bell answers from under the water. It is not the right note.", new LookTargets(Body), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        void Stroke()
        {
            strokesLeft--;
            nextStroke = Now + StrokeGap;
            lastStroke = Now;
            TideKit.Play("OS_Tide_NinthBell_Toll", Body);
            if (Body.Position.ShouldSpawnMotesAt(Map))
            {
                FleckMaker.WaterSplash(Body.DrawPos, Map, 3.4f, 1.2f);
                if (FleckDefOf.PsycastAreaEffect != null) FleckMaker.Static(Body.DrawPos, Map, FleckDefOf.PsycastAreaEffect, 5f);
                MoteMaker.ThrowText(Body.DrawPos + new Vector3(0f, 0f, 0.8f), Map, "( toll )", TideKit.Voice, 2.2f);
            }
            foreach (Pawn p in Hearers())
            {
                if (heard.Contains(p) || !TideKit.CanHear(p) || !SeaCellOf(p).InHorDistOf(Body.Position, Earshot)) continue;
                heard.Add(p);
                TideKit.Thought(p, "OS_Tide_NinthBell_Heard");
                TideKit.Sanity(p, -0.003f);
            }
            if (strokesLeft == 0)
                Messages.Message("The tolling under the water has stopped. Something out there is waiting.", new LookTargets(Body), MessageTypeDefOf.NeutralEvent, false);
        }

        // ------------------------------------------------------------------ the mind (every 60 ticks)
        public override void TickInterval()
        {
            Overboard();
            if (!InWater(Body.Position, Map)) { Strand(); return; }
            if (departAt > 0) { if (Now >= departAt) Depart(); return; }
            Sting();
            Rage();
            bool quiet = comp.Quiet;
            if (wasQuiet && !quiet && Body.jobs != null) { patrol = IntVec3.Invalid; Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true); }
            wasQuiet = quiet;
            if (strokesLeft > 0) return;
            int today = Today;
            if (pending && today > tollDay) Judge();
            if (hungerUntil > 0) { Hunt(); return; }
            int h = GenLocalDate.HourOfDay(Map);
            if (!comp.Quiet && !Angry && h >= 18 && h < 23 && tollDay < today) BeginToll(today);
        }

        public override Job TryGiveJob()
        {
            if (strokesLeft > 0 || victim != null || departAt > 0) return TideKit.Wait(60);
            if (Angry)
            {
                // whoever hurt it, if they are in the water where it can get at them; else as near them as the water goes
                Pawn a = provoker;
                if (TideKit.OnMap(a, Map) && !a.Downed && TideKit.IsWater(a.Position, Map) && Body.CanReach(a, PathEndMode.Touch, Danger.Deadly)) return TideKit.Attack(a, 300);
                if (a != null && Here(a)) angryAt = SeaCellOf(a);
                if (angryAt.IsValid)
                {
                    IntVec3 near = SwimCellNear(Map, angryAt, 40);
                    if (near.IsValid && !Body.Position.InHorDistOf(near, 2.5f) && Body.CanReach(near, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(near, LocomotionUrgency.Jog, 600);
                }
                return TideKit.Wait(90);
            }
            if (hungerUntil > 0)
            {
                // it waits under the starers, close to the shore
                IntVec3 shore = TideKit.NearestShore(Map, Body.Position, 56);
                IntVec3 near = shore.IsValid ? BandCell(shore, 3, 7, 8) : IntVec3.Invalid;      // (close in, but the bell itself clear of the land)
                if (near.IsValid && !Body.Position.InHorDistOf(near, 3f) && Body.CanReach(near, PathEndMode.OnCell, Danger.Deadly)) return TideKit.Goto(near, LocomotionUrgency.Walk, 1500);
                return TideKit.Wait(120);
            }
            bool away = comp.Quiet;
            // back from drifting away: home to the colony's waters before dusk
            if (!away && patrol.IsValid && comp.home.IsValid && !patrol.InHorDistOf(comp.home, 25f)) patrol = IntVec3.Invalid;
            if (!patrol.IsValid || Body.Position.InHorDistOf(patrol, 1.5f) || !TideKit.IsWater(patrol, Map))
            {
                if (patrol.IsValid && Body.Position.InHorDistOf(patrol, 1.5f) && Rand.Chance(0.6f)) { patrol = IntVec3.Invalid; return TideKit.Wait(Rand.Range(400, 1100)); }
                patrol = away ? AwayCell() : BandCell(comp.home.IsValid ? comp.home : Body.Position, 8, 20, 15);
            }
            if (patrol.IsValid && Body.Position != patrol)
            {
                if (!Body.CanReach(patrol, PathEndMode.OnCell, Danger.Deadly)) { patrol = IntVec3.Invalid; return TideKit.Wait(120); }
                return TideKit.Goto(patrol, LocomotionUrgency.Walk, 3000);
            }
            return TideKit.Wait(300);
        }

        // ------------------------------------------------------------------ dusk
        void BeginToll(int today)
        {
            tollDay = today;
            strokes = Mathf.Clamp(strokes + 1, 1, 9);
            strokesLeft = strokes;
            nextStroke = Now + 60;
            pending = true;
            answered = false;
            wrong = false;
            heard.Clear();
            TideKit.Force(Body, TideKit.Wait(strokes * StrokeGap + 200));
            Messages.Message("Across the water, a bell has begun to toll.", new LookTargets(Body), MessageTypeDefOf.ThreatSmall, false);
        }

        // ------------------------------------------------------------------ midnight
        void Judge()
        {
            pending = false;
            if (answered) { answered = false; return; }
            TideKit.Play("OS_Tide_NinthBell_SecondBell", Body);
            bool ninth = strokes >= 9;
            if (ninth) hungerUntil = Now + 3 * Hour;
            int walked = Compel();
            string text = (wrong ? "The shore answered with the wrong count." : "Midnight came and the shore did not answer.")
                + (walked > 0 ? " Those who heard the bell at dusk have got up and walked down to the water's edge, or to the rail of their ship. They are standing there, staring out at it." : "");
            if (ninth) text += "\n\nIt has stopped counting. Something is rising under the water, and it is hungry for whoever is standing in it.";
            Find.LetterStack.ReceiveLetter(ninth ? "The ninth stroke" : "The bell went unanswered", text, ninth ? LetterDefOf.ThreatBig : LetterDefOf.ThreatSmall, new LookTargets(Body));
            wrong = false;
        }

        int Compel()
        {
            JobDef stare = DefDatabase<JobDef>.GetNamedSilentFail(StareJob), wade = DefDatabase<JobDef>.GetNamedSilentFail(WadeJob);
            if (stare == null) return 0;
            // (out at sea there is no shore: then only those on a ship's deck are drawn, to its rail)
            IntVec3 shore = TideKit.NearestShore(Map, Body.Position, 56);
            var walkers = new List<Pawn>();
            foreach (Pawn p in heard)
            {
                if (!OnDeckHere(p) && (!shore.IsValid || !TideKit.OnMap(p, Map))) continue;
                if (p.Downed || p.InMentalState || p.CarriedBy != null || !p.IsColonist) continue;
                if (p.Drafted)
                {
                    TideKit.Sanity(p, -0.02f);
                    Messages.Message(p.LabelShortCap + " stands fast against the pull of the water.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                walkers.Add(p);
            }
            // the one the least able to resist wades in
            Pawn wader = null; float worst = 2f;
            foreach (Pawn p in walkers)
            {
                float s = TideKit.SanityOf(p) + (p.needs != null && p.needs.mood != null ? p.needs.mood.CurLevel * 0.01f : 0f);
                if (s < worst) { worst = s; wader = p; }
            }
            var taken = new HashSet<IntVec3>();
            var rails = new Dictionary<Map, HashSet<IntVec3>>();
            int n = 0;
            foreach (Pawn p in walkers)
            {
                IntVec3 cell = IntVec3.Invalid;
                JobDef def = stare;
                Job j;
                if (p.Map != Map)
                {
                    // on a ship: to the place on its deck nearest the bell; the weakest then goes over the side
                    HashSet<IntVec3> used;
                    if (!rails.TryGetValue(p.Map, out used)) { used = new HashSet<IntVec3>(); rails[p.Map] = used; }
                    cell = RailCell(p, used);
                    if (!cell.IsValid) continue;
                    used.Add(cell);
                    if (p == wader && wade != null) def = wade;
                    j = JobMaker.MakeJob(def, cell, cell);       // (the bell is on another map, the sea: the job finds it itself)
                }
                else
                {
                    if (p == wader && wade != null)
                    {
                        cell = WadeCell(shore, p);
                        if (cell.IsValid) def = wade;
                    }
                    if (!cell.IsValid) cell = ShoreCell(shore, p, taken);
                    if (!cell.IsValid) continue;
                    taken.Add(cell);
                    j = JobMaker.MakeJob(def, Body, cell);
                }
                j.count = Rand.Range(2500, 5000);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                TideKit.Force(p, j);
                if (p.CurJobDef == def) n++;
            }
            return n;
        }

        IntVec3 ShoreCell(IntVec3 shore, Pawn p, HashSet<IntVec3> taken)
        {
            Map map = Map;
            IntVec3 cell;
            if (CellFinder.TryFindRandomCellNear(shore, map, 6, c => Bands.InSea(map, c) && c.Standable(map) && !TideKit.IsWater(c, map) && TideKit.ByWater(c, map, 1)
                && !taken.Contains(c) && c.GetFirstPawn(map) == null && p.CanReach(c, PathEndMode.OnCell, Danger.Deadly), out cell)) return cell;
            return p.CanReach(shore, PathEndMode.OnCell, Danger.Deadly) ? shore : IntVec3.Invalid;
        }

        // Out toward the bell, until the water is up to the neck: a few cells off the land.
        IntVec3 WadeCell(IntVec3 shore, Pawn p)
        {
            Map map = Map;
            IntVec3 best = IntVec3.Invalid; int bestD = int.MaxValue;
            Vector3 a = shore.ToVector3Shifted(), b = Body.Position.ToVector3Shifted();
            for (int k = 1; k <= 14; k++)
            {
                IntVec3 c = (a + (b - a) * (k / 14f)).ToIntVec3();
                if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) continue;
                int d = TideKit.DistanceToLand(map, c);
                if (d < 2) continue;
                int score = Math.Abs(d - 4);
                if (score < bestD && p.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) { bestD = score; best = c; }
            }
            return best;
        }

        // ------------------------------------------------------------------ hurt: it rings in anger
        // Whoever hurts it (a shot, a blow, a turret, a ship's gun) ends the counting for a while. It turns on the
        // colony (hostile: everyone fights it on sight), comes as near as the water lets it to where the hurt came
        // from, and every eight seconds rings a peal that staggers everyone in earshot, ashore and aboard, and calls
        // the one who hurt it into the water toward it (a drafted colonist stands fast, at a price). Its tentacles
        // lash out of the water at anyone within their reach, harder than they sting a swimmer. An hour and a half
        // after the last hurt it goes quiet again and takes up its count.
        bool Here(Thing t) { return t != null && t.Spawned && (t.Map == Map || (OpenSeas.Decks.IsDeck(t.Map) && OpenSeas.Decks.Root(t.Map) == Map)); }

        void Anger(Thing by)
        {
            if (!Body.Spawned || Body.Dead || Body.Downed || by == null || by == Body) return;
            Pawn bp = by as Pawn;
            if (bp != null && TideIntegration.IsTide(bp)) return;
            bool was = Angry;
            angryUntil = Now + AngerTicks;
            if (bp != null && !bp.Dead) provoker = bp;
            if (Here(by)) angryAt = SeaCellOf(by);
            if (was) return;
            TideKit.MakeHostile(Body);
            nextPeal = Now + 90;
            patrol = IntVec3.Invalid;
            Messages.Message("The Ninth Bell has stopped counting. It is ringing at whoever hurt it.", new LookTargets(Body), MessageTypeDefOf.ThreatBig, false);
            if (Body.jobs != null && strokesLeft == 0 && victim == null) Body.jobs.EndCurrentJob(JobCondition.InterruptForced, true, true);
        }

        void Rage()
        {
            if (!Angry || Body.Downed) return;
            if (Now > angryUntil)
            {
                angryUntil = -1;
                provoker = null;
                angryAt = IntVec3.Invalid;
                patrol = IntVec3.Invalid;
                TideKit.MakeNeutral(Body);
                Messages.Message("The Ninth Bell has gone quiet. At dusk it will count again.", new LookTargets(Body), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (strokesLeft > 0 || victim != null || Now < nextPeal) return;
            nextPeal = Now + PealGap;
            Peal();
        }

        void Peal()
        {
            Map map = Map;
            lastStroke = Now;
            TideKit.Play("OS_Tide_NinthBell_Toll", Body);
            TideKit.Shake(map, 0.6f);
            if (Body.Position.ShouldSpawnMotesAt(map))
            {
                FleckMaker.WaterSplash(Body.DrawPos, map, 4.2f, 2f);
                if (FleckDefOf.PsycastAreaEffect != null) FleckMaker.Static(Body.DrawPos, map, FleckDefOf.PsycastAreaEffect, 9f);
                MoteMaker.ThrowText(Body.DrawPos + new Vector3(0f, 0f, 0.8f), map, "( TOLL )", TideKit.Threat, 2.6f);
            }
            var near = new List<Pawn>();
            foreach (Pawn p in Hearers())
            {
                if (p.Dead || !TideKit.CanHear(p) || !SeaCellOf(p).InHorDistOf(Body.Position, PealReach)) continue;
                near.Add(p);
                if (!p.Downed) TideKit.Stun(p, 100, Body);
                TideKit.Sanity(p, -0.004f);
                if (!heard.Contains(p)) { heard.Add(p); TideKit.Thought(p, "OS_Tide_NinthBell_Heard"); }
            }
            // the call: the one who hurt it, more often than not; now and then someone else who is near
            Pawn called = null;
            if (provoker != null && near.Contains(provoker) && Rand.Chance(0.6f)) called = provoker;
            else if (near.Count > 0 && Rand.Chance(0.25f)) called = near.RandomElement();
            if (called != null) Lure(called);
        }

        void Lure(Pawn p)
        {
            JobDef wade = DefDatabase<JobDef>.GetNamedSilentFail(WadeJob);
            if (wade == null || !p.IsColonist || p.Downed || p.InMentalState || p.CarriedBy != null || p.CurJobDef == wade) return;
            if (p.Drafted)
            {
                TideKit.Sanity(p, -0.02f);
                TideKit.Stun(p, 160, Body);
                Messages.Message(p.LabelShortCap + " stands fast against the bell's call.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            Job j = null;
            if (OnDeckHere(p))
            {
                IntVec3 rail = RailCell(p, new HashSet<IntVec3>());
                if (rail.IsValid) j = JobMaker.MakeJob(wade, rail, rail);
            }
            else if (TideKit.OnMap(p, Map) && !TideKit.IsWater(p.Position, Map))
            {
                IntVec3 shore = TideKit.NearestShore(Map, p.Position, 40);
                IntVec3 cell = shore.IsValid ? WadeCell(shore, p) : IntVec3.Invalid;
                if (cell.IsValid) j = JobMaker.MakeJob(wade, Body, cell);
            }
            if (j == null) return;
            j.count = Rand.Range(900, 1500);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            TideKit.Force(p, j);
            if (p.CurJobDef == wade) Messages.Message(p.LabelShortCap + " lowers their hands and walks toward the bell.", new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
        }

        // ------------------------------------------------------------------ ships
        // A ship's deck is a map of its own, afloat on this one. Whoever is on a deck hears the bell as those ashore
        // do; at midnight they go to the place on the deck nearest it and stare from there, and the weakest of them
        // goes over the side and swims out toward it. When that one comes to, they are hauled back aboard.

        // Where someone is on the sea: their own cell, or for someone on a deck the cell of the sea under them.
        IntVec3 SeaCellOf(Thing t) { return t.Map == Map ? t.Position : OpenSeas.Decks.SeaPos(t).ToIntVec3(); }

        bool OnDeckHere(Pawn p)
        {
            return TideKit.Alive(p) && p.Spawned && p.Map != Map && OpenSeas.Decks.IsDeck(p.Map) && OpenSeas.Decks.Root(p.Map) == Map;
        }

        // The colonists on the sea's own level, and those on the deck of every ship afloat on it.
        List<Pawn> Hearers()
        {
            List<Pawn> list = TideKit.Colonists(Map);
            try
            {
                List<Map> maps = OpenSeas.Decks.MapsOver(Map);
                for (int i = 1; i < maps.Count; i++)
                    foreach (Pawn p in maps[i].mapPawns.FreeColonistsSpawned) if (!list.Contains(p)) list.Add(p);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Ninth Bell, heard from ships: " + e, 0x1B3110A1); }
            return list;
        }

        // On a ship: the place on its deck nearest the bell where this pawn can stand.
        IntVec3 RailCell(Pawn p, HashSet<IntVec3> used)
        {
            Map deck = p.Map;
            IntVec3 bell = OpenSeas.Decks.FromSea(deck, Body.Position);
            var cells = new List<IntVec3>();
            foreach (IntVec3 c in OpenSeas.Decks.Cells(deck))
                if (c.InBounds(deck) && c.Standable(deck) && !used.Contains(c) && (c == p.Position || c.GetFirstPawn(deck) == null)) cells.Add(c);
            cells.Sort(delegate(IntVec3 a, IntVec3 b) { return (a - bell).LengthHorizontalSquared.CompareTo((b - bell).LengthHorizontalSquared); });
            for (int i = 0; i < cells.Count && i < 40; i++)
                if (cells[i] == p.Position || p.CanReach(cells[i], PathEndMode.OnCell, Danger.Deadly)) return cells[i];
            return IntVec3.Invalid;
        }

        // Water of the sea one can swim in, clear of every ship (the whole of a ship's deck, not only where one can stand on it).
        bool OpenWater(IntVec3 c, List<Map> decks)
        {
            Map map = Map;
            if (!c.InBounds(map) || !Bands.InSea(map, c) || !TideKit.IsWater(c, map) || !c.Walkable(map)) return false;
            for (int i = 1; i < decks.Count; i++)
                if (OpenSeas.Decks.On(decks[i], OpenSeas.Decks.FromSea(decks[i], c))) return false;
            return true;
        }

        // From where this pawn stands on a deck, in a line toward the bell: the first open water past the hull (where
        // they go in) and a few strokes further on (where they stop and stare).
        bool WaterOffTheShip(Pawn p, out IntVec3 drop, out IntVec3 stop)
        {
            drop = IntVec3.Invalid; stop = IntVec3.Invalid;
            Vector3 a = OpenSeas.Decks.SeaPos(p), b = Body.Position.ToVector3Shifted();
            a.y = 0f; b.y = 0f;
            Vector3 dir = b - a;
            float len = dir.magnitude;
            if (len < 3f) return false;
            dir /= len;
            List<Map> decks = OpenSeas.Decks.MapsOver(Map);
            int clear = 0;
            for (int k = 1; k <= 20 && k < len - 1.5f; k++)
            {
                IntVec3 c = (a + dir * k).ToIntVec3();
                if (!OpenWater(c, decks)) { if (drop.IsValid) break; continue; }
                if (!drop.IsValid) drop = c;
                stop = c;
                if (++clear >= 5) break;
            }
            return drop.IsValid;
        }

        // Called by the job when the one who wades has stood at the rail a moment: over the side and out toward the bell.
        internal void OverTheSide(Pawn p, int count)
        {
            JobDef wade = DefDatabase<JobDef>.GetNamedSilentFail(WadeJob);
            if (wade == null || !OnDeckHere(p) || p.Downed) return;
            IntVec3 drop, stop;
            if (!WaterOffTheShip(p, out drop, out stop)) return;                 // no open water that way: they stay aboard
            Map sea = Map;
            string name = p.LabelShortCap;
            OpenSeas.Decks.StepOnto(p, sea, drop);
            if (!p.Spawned || p.Map != sea) return;
            if (!overboard.Contains(p)) overboard.Add(p);
            if (drop.ShouldSpawnMotesAt(sea)) FleckMaker.WaterSplash(p.DrawPos, sea, 1.6f, 4f);
            Messages.Message(name + " has gone over the side and is swimming out toward the bell.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, false);
            Job j = JobMaker.MakeJob(wade, Body, stop);
            j.count = Mathf.Clamp(count / 2, 900, 2000);                         // deep water: not as long as at a shore
            j.locomotionUrgency = LocomotionUrgency.Walk;
            TideKit.Force(p, j);
        }

        // Out of the water again: onto the deck of the colony's ship lying nearest, if one is within a dozen cells.
        static bool ClimbBack(Pawn p, Map sea)
        {
            if (!TideKit.Alive(p) || !p.Spawned || p.Map != sea) return false;
            List<Map> maps = OpenSeas.Decks.MapsOver(sea);
            Map best = null; IntVec3 bestCell = IntVec3.Invalid; int bestD = 12 * 12 + 1;
            for (int i = 1; i < maps.Count; i++)
            {
                Map d = maps[i];
                Pawn ship = OpenSeas.Decks.ShipOf(d);
                if (ship == null || ship.Faction != Faction.OfPlayer) continue;
                IntVec3 want = OpenSeas.Decks.FromSea(d, p.Position);
                foreach (IntVec3 c in OpenSeas.Decks.Cells(d))
                {
                    if (!c.InBounds(d) || !c.Standable(d)) continue;
                    int dist = (c - want).LengthHorizontalSquared;
                    if (dist < bestD) { bestD = dist; best = d; bestCell = c; }
                }
            }
            if (best == null) return false;
            OpenSeas.Decks.StepOnto(p, best, bestCell);
            return true;
        }

        // Every 60 ticks: those who went over the side and are no longer staring are hauled back aboard.
        void Overboard()
        {
            if (overboard.Count == 0) return;
            JobDef wade = DefDatabase<JobDef>.GetNamedSilentFail(WadeJob);
            for (int i = overboard.Count - 1; i >= 0; i--)
            {
                Pawn p = overboard[i];
                if (!TideKit.Alive(p) || !p.Spawned || p.Map != Map || !TideKit.IsWater(p.Position, Map)) { overboard.RemoveAt(i); continue; }
                if (p == victim || (wade != null && p.CurJobDef == wade)) continue;      // still out there
                overboard.RemoveAt(i);
                try
                {
                    string name = p.LabelShortCap;
                    if (ClimbBack(p, Map)) Messages.Message(name + " comes to in the water and is hauled back aboard.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    else Messages.Message(name + " comes to in the water. There is no ship of yours within reach.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, false);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Ninth Bell, hauling someone back aboard: " + e, 0x1B3110A2); }
            }
        }

        // ------------------------------------------------------------------ the ninth: it feeds
        void Hunt()
        {
            if (victim != null) { if (Now >= swallowAt) Swallow(); return; }
            if (Now > hungerUntil)
            {
                hungerUntil = -1;
                Messages.Message("The Ninth Bell sinks again without feeding. At dusk it will count nine once more.", new LookTargets(Body), MessageTypeDefOf.NeutralEvent, false);
                strokes = 8;   // so that tonight's toll is the ninth again
                return;
            }
            Pawn v = FindVictim();
            if (v == null) return;
            victim = v;
            swallowAt = Now + 150;
            TideKit.Play("OS_Tide_NinthBell_Inhale", Body);
            TideKit.Shake(Map, 1.5f);
            Messages.Message("The water beneath " + v.LabelShort + " is opening.", new LookTargets(v), MessageTypeDefOf.ThreatBig, false);
        }

        Pawn FindVictim()
        {
            JobDef wade = DefDatabase<JobDef>.GetNamedSilentFail(WadeJob);
            Pawn best = null; float bestScore = float.MaxValue;
            List<Pawn> all = new List<Pawn>(Map.mapPawns.AllPawnsSpawned);
            foreach (Pawn p in all)
            {
                if (p == Body || p.Dead || TideIntegration.IsTide(p) || Mover.IsVehicle(p) || !p.RaceProps.IsFlesh || p.CarriedBy != null) continue;
                // people of any kind, and the colony's own animals; never the sea's fish and wild things
                if (!p.RaceProps.Humanlike && p.Faction != Faction.OfPlayer) continue;
                if (Mover.IsFish(p)) continue;
                if (!Bands.InSea(Map, p.Position) || !TideKit.IsWater(p.Position, Map)) continue;
                float d = (p.Position - Body.Position).LengthHorizontal;
                if (d > 45f) continue;
                float score = d;
                if (wade != null && p.CurJobDef == wade) score -= 1000f;
                else if (p.RaceProps.Humanlike) score -= 100f;
                if (score < bestScore) { bestScore = score; best = p; }
            }
            return best;
        }

        void Swallow()
        {
            Pawn v = victim;
            victim = null;
            swallowAt = -1;
            if (!TideKit.Alive(v) || !v.Spawned || v.Map != Map || !TideKit.IsWater(v.Position, Map)) return;   // it missed; it keeps waiting
            // it comes up UNDER them: the bell round its victim
            IntVec3 up = v.Position;
            if (!up.Walkable(Map))
            {
                up = IntVec3.Invalid;
                foreach (IntVec3 d in GenAdj.AdjacentCells)
                {
                    IntVec3 c = v.Position + d;
                    if (c.InBounds(Map) && TideKit.IsWater(c, Map) && c.Walkable(Map)) { up = c; break; }
                }
            }
            if (up.IsValid && up != Body.Position) TideKit.Teleport(Body, up);
            ThrowOut(v);
            TideKit.Play("OS_Tide_NinthBell_Swallow", Body);
            TideKit.Shake(Map, 3f);
            string name = v.LabelShort;
            bool person = v.RaceProps.Humanlike;
            v.Kill(new DamageInfo(DamageDefOf.Bite, 9999f, 1f, -1f, Body), null);
            Corpse corpse = v.Corpse;
            if (corpse != null && !corpse.Destroyed) TideKit.PullUnder(corpse, null);
            foreach (Pawn p in TideKit.Colonists(Map))
                if (p.Position.InHorDistOf(Body.Position, 30f) && TideKit.CanSee(p)) TideKit.Sanity(p, person ? -0.03f : -0.01f);
            Messages.Message("The Ninth Bell has swallowed " + name + ". The count begins again from one.", new LookTargets(Body), MessageTypeDefOf.ThreatBig, false);
            hungerUntil = -1;
            strokes = 0;
            pending = false;
        }

        // ------------------------------------------------------------------ all nine answered: it goes
        void Depart()
        {
            departAt = -1;
            Map map = Map;
            IntVec3 at = Body.Position;
            TideKit.Play("OS_Tide_NinthBell_Toll", Body);
            if (at.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(Body.DrawPos, map, 4f, 6f);
            Find.LetterStack.ReceiveLetter("The count is complete", "The bell rang nine times and the shore answered ten. The shape went down slowly, still ringing, and the ringing went on for a long time after it could no longer be seen.\n\nIt has gone.", LetterDefOf.PositiveEvent, new LookTargets(at, map));
            foreach (Pawn p in TideKit.Colonists(map)) TideKit.Sanity(p, 0.01f);
            Body.DeSpawn(DestroyMode.Vanish);
            Find.WorldPawns.PassToWorld(Body, PawnDiscardDecideMode.Decide);
        }

        // ------------------------------------------------------------------ the bell's size: tentacles, and what is inside it
        // Whatever swims among the tentacles is stung: anything of flesh in the water within three cells of the bell
        // (not the sea's own fish), each no more than once in five seconds.
        void Sting()
        {
            if (Body.Downed) return;
            Map map = Map;
            int now = Now;
            IReadOnlyList<Pawn> pawns = map.mapPawns.AllPawnsSpawned;
            List<Pawn> hit = null;
            bool angry = Angry;          // in anger the tentacles lash out of the water too, and harder
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == Body || p.Dead || !p.RaceProps.IsFlesh || TideIntegration.IsTide(p) || Mover.IsVehicle(p) || Mover.IsFish(p) || p.CarriedBy != null) continue;
                if (!p.Position.InHorDistOf(Body.Position, TentacleReach + 3f) || (!angry && !TideKit.IsWater(p.Position, map))) continue;
                if (comp.BodyDistance(p.Position) > TentacleReach) continue;
                int last;
                if (stung.TryGetValue(p.thingIDNumber, out last) && now - last < 300 && now >= last) continue;
                if (hit == null) hit = new List<Pawn>();
                hit.Add(p);
            }
            if (hit == null) return;
            foreach (Pawn p in hit)
            {
                stung[p.thingIDNumber] = now;
                p.TakeDamage(new DamageInfo(DamageDefOf.Burn, angry ? Rand.Range(7f, 11f) : Rand.Range(3f, 5f), 0f, -1f, Body));
                if (p.Dead || !p.Spawned) continue;
                TideKit.Stun(p, angry ? 90 : 45, Body);
                if (p.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowMicroSparks(p.DrawPos, map);
                if (p.Faction == Faction.OfPlayer && now - lastStingTold > 2500)
                {
                    lastStingTold = now;
                    Messages.Message(p.LabelShortCap + " is among the Ninth Bell's tentacles. They trail three cells from it, and they sting.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
                }
            }
            if (stung.Count > 60) stung.Clear();
        }

        // It has come up under its victim: whoever else is inside the bell is stung hard and thrown out of it.
        void ThrowOut(Pawn victim)
        {
            Map map = Map;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p == Body || p == victim || p.Dead || !p.RaceProps.IsFlesh || TideIntegration.IsTide(p) || Mover.IsVehicle(p) || Mover.IsFish(p)) continue;
                if (!p.Position.InHorDistOf(Body.Position, 1.5f)) continue;
                p.TakeDamage(new DamageInfo(DamageDefOf.Burn, Rand.Range(6f, 9f), 0f, -1f, Body));
                if (p.Dead || !p.Spawned) continue;
                IntVec3 away = p.Position + (p.Position - Body.Position) * 3;
                if (away == p.Position) away = p.Position + new IntVec3(Rand.Bool ? 3 : -3, 0, Rand.Bool ? 3 : -3);
                TideKit.Drag(p, away, 2, 120);
                stung[p.thingIDNumber] = Now;
            }
        }

        public override void BigPose(BigPose pose)
        {
            pose.square = 3;
            pose.open = Body.Spawned && (victim != null || hungerUntil > 0) ? 1f : 0f;
            // each stroke: the bell swells and settles
            int since = Now - lastStroke;
            if (since >= 0 && since < 70) pose.scale = 1f + 0.07f * Mathf.Sin(since / 70f * 3.1416f);
        }

        const string TentacleTex = "OpenSeas/Tides/Spread/Bell_Tentacle", ArmTex = "OpenSeas/Tides/Spread/Bell_Arm";
        TideRibbon[] ribbons;

        // The tentacles, under the bell: ten thin ones from its rim, trailing behind it and swaying; four frilled arms
        // from under its middle. Tolling, they stand straight out. Held on an ordinary platform they are drawn in.
        public override void DrawBigExtra(Vector3 centre, float scale, float y, bool held, float side)
        {
            if (ribbons == null) { ribbons = new TideRibbon[14]; for (int k = 0; k < ribbons.Length; k++) ribbons[k] = new TideRibbon(k < 10 ? 12 : 9); }
            Material thin = TideDraw.Mat(TentacleTex, 0.9f), arm = TideDraw.Mat(ArmTex, 1f);
            float t = Now / 60f;
            float len = held ? (side <= 3.5f ? 0.8f : 2.3f) : TentacleReach + 0.1f;
            int since = Now - lastStroke;
            float stiff = held ? 0f : (strokesLeft > 0 ? 0.6f : 0f) + (since >= 0 && since < 90 ? 0.4f * (1f - since / 90f) : 0f);
            Vector3 lag = held ? Vector3.zero : -drift;
            if (lag.sqrMagnitude > 1f) lag.Normalize();
            for (int k = 0; k < ribbons.Length; k++)
            {
                bool thinOne = k < 10;
                float a = (thinOne ? k * 36f + 18f : (k - 10) * 90f + 45f) * Mathf.Deg2Rad;
                Vector3 radial = new Vector3(Mathf.Sin(a), 0f, Mathf.Cos(a));
                Vector3 root = centre + radial * ((thinOne ? 1.22f : 0.55f) * scale);
                // out from the bell, sagging toward the bottom of the screen, swept back by its swimming
                Vector3 dir = radial * (0.5f + 0.5f * stiff) + new Vector3(0f, 0f, -0.3f * (1f - stiff));
                dir.Normalize();
                Vector3 perp = new Vector3(dir.z, 0f, -dir.x);
                float L = (thinOne ? len : len * 0.8f) * (0.82f + 0.18f * Mathf.Sin(k * 2.4f));
                TideRibbon r = ribbons[k];
                int n = r.Samples;
                for (int i = 0; i < n; i++)
                {
                    float f = i / (float)(n - 1);
                    float wave = (thinOne ? 0.26f : 0.16f) * (1f - 0.75f * stiff) * f * Mathf.Sin(t * (thinOne ? 1.5f : 1.1f) - f * 5f + k * 1.7f);
                    r.pts[i] = root + dir * (L * f) + perp * wave + lag * (f * f * (thinOne ? 1.5f : 0.8f) * (1f - stiff));
                    r.half[i] = thinOne ? 0.11f * (1f - 0.55f * f) : 0.3f * (1f - 0.5f * f);
                }
                r.Draw(thinOne ? thin : arm, y - 0.004f + 0.0002f * k);
            }
        }

        // ------------------------------------------------------------------ out of the water
        void Strand()
        {
            IntVec3 c = SwimCellNear(Map, Body.Position, 56);
            if (c.IsValid) { TideKit.Teleport(Body, c); patrol = IntVec3.Invalid; }
        }

        // In water, or on a dock / bridge laid over it.
        static bool InWater(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainGrid g = map.terrainGrid;
            TerrainDef t = g.TerrainAt(c);
            if (t != null && t.IsWater) return true;
            TerrainDef u = g.UnderTerrainAt(c);
            if (u != null && u.IsWater) return true;
            TerrainDef b = g.BaseTerrainAt(c);
            return b != null && b.IsWater;
        }

        // The walkable water cell nearest to `from`.
        static IntVec3 SwimCellNear(Map map, IntVec3 from, int radius)
        {
            int n = GenRadial.NumCellsInRadius(Mathf.Min(radius, 56));
            for (int i = 0; i < n; i++)
            {
                IntVec3 c = from + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || !Bands.InSea(map, c)) continue;
                if (TideKit.IsWater(c, map) && c.Walkable(map)) return c;
            }
            return IntVec3.Invalid;
        }

        // ------------------------------------------------------------------ hurt, captured, studied
        public override void OnDamaged(DamageInfo dinfo, float amount)
        {
            try { if (dinfo.Instigator != null && dinfo.Def != null && dinfo.Def.harmsHealth) Anger(dinfo.Instigator); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Ninth Bell, hurt: " + e, 0x1B3110A3); }
            Pawn by = dinfo.Instigator as Pawn;
            if (by == null || Body.Dead || by.Dead || !by.Spawned || Now - lastSting < 150) return;
            if (dinfo.Def == null || dinfo.Def.isRanged || dinfo.Def.isExplosive || comp.BodyDistance(by.Position) > 1.9f) return;
            // its fringe stings whatever strikes it up close
            lastSting = Now;
            by.TakeDamage(new DamageInfo(DamageDefOf.Burn, Rand.Range(4f, 7f), 0f, -1f, Body));
            TideKit.Stun(by, 60, Body);
        }

        public override void OnDespawned(Map map)
        {
            // whoever went over the side toward it is not left in the water when it is gone
            for (int i = overboard.Count - 1; i >= 0; i--)
            {
                Pawn p = overboard[i];
                try { if (TideKit.Alive(p) && p.Spawned && p.Map == map && TideKit.IsWater(p.Position, map)) ClimbBack(p, map); }
                catch (Exception) { }
            }
            overboard.Clear();
            angryUntil = -1; provoker = null; angryAt = IntVec3.Invalid;
            strokesLeft = 0;
            answerLeft = 0;
            pending = false;
            victim = null;
            swallowAt = -1;
            hungerUntil = -1;
            secondBellAt = -1;
        }

        public override void OnStudied(Pawn studier)
        {
            if (studier == null || studier.Dead) return;
            TideKit.Thought(studier, "OS_Tide_NinthBell_Heard");
        }

        // ------------------------------------------------------------------ the shore answering bell
        public override string ServiceLabel { get { return "Answer the bell"; } }

        public override IEnumerable<KeyValuePair<string, int>> ServiceOptions()
        {
            for (int k = 1; k <= 10; k++) yield return new KeyValuePair<string, int>("Ring " + k + (k == 1 ? " stroke" : " strokes"), k);
        }

        public override bool ReadyForService(out string reason)
        {
            reason = null;
            if (strokesLeft > 0) { reason = "Wait until the tolling has stopped."; return false; }
            if (answered || wrong) { reason = "The shore has already answered tonight."; return false; }
            if (!pending) { reason = "The bell has not tolled tonight. It tolls at dusk; answer before midnight."; return false; }
            return true;
        }

        public override bool Service(Pawn worker, ShoreStation at, int reply)
        {
            answerLeft = reply;
            answerNext = Now;
            answerCell = at.Map == Map ? at.Position : SeaCellOf(at);        // (a bell frame on a ship's deck)
            int done = Now + reply * StrokeGap;
            if (reply == strokes + 1)
            {
                answered = true;
                pending = false;
                TideKit.Thought(worker, "OS_Tide_NinthBell_Answered");
                float hf = GenLocalDate.HourFloat(Map);
                comp.Settle(hf >= 17f ? 24f - hf + 17f : 17f - hf);
                patrol = IntVec3.Invalid;
                if (strokes >= 9) departAt = done + 300;
                Messages.Message("The shore answered. Out on the water, the bell is silent.", new LookTargets(Body), MessageTypeDefOf.PositiveEvent, false);
                return true;
            }
            wrong = true;
            secondBellAt = done + 120;
            TideKit.Sanity(worker, -0.02f);
            return false;
        }

        // ------------------------------------------------------------------ the starers (called by NinthBellStare)
        internal void Staring(Pawn p, int ticks, bool wading)
        {
            TideKit.Sanity(p, wading ? -0.0008f : -0.0005f);
            if (ticks % 600 == 0 && p.Position.ShouldSpawnMotesAt(p.Map))
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 0.6f), p.Map, wading ? "...one more..." : "...", TideKit.Voice, 2.5f);
        }

        internal void DoneStaring(Pawn p, bool completed)
        {
            if (p == null || p.Dead) return;
            if (completed) TideKit.Thought(p, "OS_Tide_NinthBell_Stood");
        }

        // ------------------------------------------------------------------ inspect, mind, save
        public override string InspectExtra()
        {
            if (departAt > 0) return "It is sinking away.";
            if (victim != null || hungerUntil > 0) return "It has surfaced. Its mouth is open.";
            if (Angry) return "It has been hurt. It is ringing in anger.";
            if (strokesLeft > 0) return "It is tolling.";
            if (wrong) return "The shore answered wrongly.";
            if (pending) return "It has tolled tonight. The shore has not answered.";
            if (comp.Quiet) return "The shore answered. It is drifting away until dusk.";
            return "It waits for dusk.";
        }

        public override string MindContext(Pawn about)
        {
            if (about == null || !pending || !heard.Contains(about)) return null;
            return "At dusk a bell tolled under the water, out past the shallows. Someone has to ring back from the shore before midnight, one stroke more than it gave.";
        }

        public override void ExposeData()
        {
            if (Scribe.mode == LoadSaveMode.Saving)
            {
                heard.RemoveAll(p => p == null || p.Dead || p.Discarded);
                overboard.RemoveAll(p => p == null || p.Dead || p.Discarded);
                if (victim != null && (victim.Dead || victim.Discarded)) victim = null;
            }
            Scribe_Collections.Look(ref overboard, "overboard", LookMode.Reference);
            Scribe_Values.Look(ref angryUntil, "angryUntil", -1);
            Scribe_Values.Look(ref nextPeal, "nextPeal");
            Scribe_Values.Look(ref angryAt, "angryAt", IntVec3.Invalid);
            Scribe_References.Look(ref provoker, "provoker");
            Scribe_Values.Look(ref strokes, "strokes");
            Scribe_Values.Look(ref tollDay, "tollDay", -99);
            Scribe_Values.Look(ref pending, "pending");
            Scribe_Values.Look(ref answered, "answered");
            Scribe_Values.Look(ref wrong, "wrong");
            Scribe_Values.Look(ref strokesLeft, "strokesLeft");
            Scribe_Values.Look(ref nextStroke, "nextStroke");
            Scribe_Collections.Look(ref heard, "heard", LookMode.Reference);
            Scribe_Values.Look(ref hungerUntil, "hungerUntil", -1);
            Scribe_References.Look(ref victim, "victim");
            Scribe_Values.Look(ref swallowAt, "swallowAt", -1);
            Scribe_Values.Look(ref departAt, "departAt", -1);
            Scribe_Values.Look(ref secondBellAt, "secondBellAt", -1);
            Scribe_Values.Look(ref lastSting, "lastSting", -9999);
            Scribe_Values.Look(ref patrol, "patrol", IntVec3.Invalid);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (heard == null) heard = new List<Pawn>();
                heard.RemoveAll(p => p == null);
                if (overboard == null) overboard = new List<Pawn>();
                overboard.RemoveAll(p => p == null);
                if (victim == null) swallowAt = -1;
            }
        }

        // ------------------------------------------------------------------ private helpers
        // A reachable water cell `minD`..`maxD` cells from land near `center`; relaxes the band if the sea is small.
        IntVec3 BandCell(IntVec3 center, int minD, int maxD, int radius)
        {
            Map map = Map;
            Pawn self = Body;
            IntVec3 cell;
            int[][] bands = { new[] { minD, maxD }, new[] { Mathf.Max(2, minD / 2), maxD + 10 }, new[] { 1, 40 } };
            foreach (int[] b in bands)
            {
                int lo = b[0], hi = b[1];
                if (CellFinder.TryFindRandomCellNear(center, map, radius, c => Bands.InSea(map, c) && TideKit.IsWater(c, map) && c.Walkable(map)
                    && TideKit.DistanceToLand(map, c) >= lo && TideKit.DistanceToLand(map, c) <= hi && self.CanReach(c, PathEndMode.OnCell, Danger.Deadly), out cell)) return cell;
            }
            return SwimCellNear(map, center, radius);
        }

        // Settled: it drifts far out until the next dusk.
        IntVec3 AwayCell()
        {
            IntVec3 c = TideKit.Offshore(Map, Body.Position, 24, 40);
            if (c.IsValid && c.Walkable(Map) && Body.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) return c;
            return BandCell(Body.Position, 20, 40, 20);
        }
    }

    // The midnight compulsion: walk to the shore (or wade out) and stand there facing the bell for job.count ticks.
    // On a ship's deck the bell is on another map (the sea under the ship): the job is given the place at the rail
    // only, finds the bell on the sea itself, and for the one who wades ends with going over the side.
    public class NinthBellStare : JobDriver
    {
        int stood;
        Pawn found;                      // not saved: the bell, when the job was not given it
        IntVec3 faceAt = IntVec3.Invalid;

        Pawn BellPawn
        {
            get
            {
                Pawn c = job.targetA.Thing as Pawn;
                if (c != null) return c;
                if (found != null && found.Spawned && !found.Dead) return found;
                found = null;
                Map sea = pawn.Map == null ? null : OpenSeas.Decks.Root(pawn.Map);
                if (sea == null) return null;
                IReadOnlyList<Pawn> all = sea.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    TideEntity e = all[i].TryGetComp<TideEntity>();
                    if (e != null && e.Behaviour is NinthBell) { found = all[i]; break; }
                }
                return found;
            }
        }

        NinthBell Bell
        {
            get
            {
                Pawn c = BellPawn;
                TideEntity e = c == null ? null : c.TryGetComp<TideEntity>();
                return e == null ? null : e.Behaviour as NinthBell;
            }
        }

        bool Wading { get { return job.def.defName == NinthBell.WadeJob; } }

        public override bool TryMakePreToilReservations(bool errorOnFailed) { return true; }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            bool onDeck = OpenSeas.Decks.IsDeck(pawn.Map);
            bool overTheSide = onDeck && Wading;
            this.FailOn(delegate
            {
                Pawn c = BellPawn;
                if (c == null || !c.Spawned || c.Dead) return true;
                return onDeck ? pawn.IsHashIntervalTick(120) && OpenSeas.Decks.Root(pawn.Map) != c.Map : c.Map != pawn.Map;
            });
            yield return Toils_Goto.GotoCell(TargetIndex.B, PathEndMode.OnCell);
            // (the one who wades from a ship stands at the rail only a moment before going over)
            int need = overTheSide ? 240 : Math.Max(600, job.count);
            Toil stand = ToilMaker.MakeToil("NinthBellStare");
            stand.initAction = delegate { pawn.pather.StopDead(); };
            stand.tickAction = delegate
            {
                Pawn c = BellPawn;
                if (pawn.rotationTracker != null && c != null)
                {
                    if (c.Map == pawn.Map) pawn.rotationTracker.FaceTarget(c);
                    else
                    {
                        // where the bell lies, seen from the deck (the ship may turn)
                        if (!faceAt.IsValid || stood % 30 == 0) faceAt = OpenSeas.Decks.FromSea(pawn.Map, c.Position);
                        pawn.rotationTracker.FaceCell(faceAt);
                    }
                }
                stood++;
                if (stood % 60 == 0) { NinthBell b = Bell; if (b != null) b.Staring(pawn, stood, Wading); }
                if (stood >= need) ReadyForNextToil();
            };
            stand.handlingFacing = true;
            stand.defaultCompleteMode = ToilCompleteMode.Never;
            stand.socialMode = RandomSocialMode.Off;
            stand.AddFinishAction(delegate
            {
                if (overTheSide) return;
                NinthBell b = Bell;
                if (b != null) b.DoneStaring(pawn, stood >= need);
            });
            yield return stand;
            if (overTheSide)
            {
                // (this moves the pawn to the sea and gives it its next job: nothing may follow it here)
                Toil over = ToilMaker.MakeToil("NinthBellOverTheSide");
                over.initAction = delegate { NinthBell b = Bell; if (b != null) b.OverTheSide(pawn, job.count); };
                over.defaultCompleteMode = ToilCompleteMode.Instant;
                yield return over;
            }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref stood, "stood");
        }
    }
}
