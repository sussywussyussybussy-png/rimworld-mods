// RETURN TO SENDER (Design/PitLeviathans.md, the fifty-fifth natural leviathan; the sea's post office's, 14 Dec). A
// gulper eel the length of the hall: a black whip of a body, and a head that is nothing but mouth, a jaw five times the
// size of the rest of it, hung with a loose black pouch like a postman's sack and stuffed with every letter that was
// ever sent back undelivered. At the end of its tail a light glows red, like the lamp over a post office door. It lives
// in the back room behind the racks, where the dead letters go, and the dead-letter rays that guard the hall at night
// are its brood.
//
//  WHY IT COMES: by itself while divers are in the post office (Drift every check); sooner every time a letter is sorted
//    out of the pigeonholes (+SortBuild; PitPost.Tick), because the letters are its own; sooner when divers take apart
//    the racks of pigeonholes, the counter, the parcel scales, the sorting table, the mail sacks or the dead-letter door
//    (+TakeBuild; PitSalvage); soonest when they kill a dead-letter ray, one of its brood (+KinBuild; FishSwim.cs). And
//    the colony's own letter posted (PitPost.Posted) settles it a little (-PostCalm): something, at least, is going out
//    the right way. At OmenBuild (two less once it has been driven off), the omen: every letter in every pigeonhole in
//    the hall rustles at once, as if a door had opened somewhere at the back, and a red light comes on over it.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE SACK: a diver within SackReach, three times in five: its jaw opens wider than the hall, a fan of SackLanes
//      lanes straight out of it (bite 10-15, a stun of 40), and a beat later a second fan laid in the gaps of the
//      first; enraged, the first fan again. Stand in a gap, then step across into the gap of the second; or back out of
//      its reach.
//    - THE POSTMARK: a diver within PostReach, three times in five: it franks them. A ring round the diver (blunt 8-12,
//      a stun of 30), then three straight bars through the ring, crossways, with gaps between them; enraged, three more
//      bars the other way after. Stay inside the ring, then stand in a gap between the bars.
//    - THE SORTING: otherwise: the letters come out of its sack in volleys, a ring of them flying outward on SortRays
//      lines (cut 5-8, paper cuts, a stun of 15), each volley turned half a line from the last, SortVolleys volleys;
//      enraged, more lines. Stand between two lines, and step sideways between volleys.
//  SIGNATURE (the framework's): RETURN TO SENDER: the address closes in on the diver, rings of it one inside the other,
//    the outer first, a thin gap between each, and last a disc on the diver where they stood (blunt 10-15, a stun of
//    50). Run out past the outer ring before it falls, or stand in one of the gaps. From the second phase it is addressed to the next diver too; at its last stand,
//    the sorting after.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked). The colony's
//    letter posted while it is up does not send it away: it turns its head after the letter for a moment, and holds
//    its next move off a little (Distracted).
//  ITS DISHES (PitLeviathanDishes.cs): return to sender usuzukuri (its pouch, raw, sliced so thin the plate shows
//    through, laid in a fan like envelopes; raw), and for a day whatever its eater says reaches who it was meant for
//    (OS_PitReturnToSenderWord: social impact +0.15); return to sender kabayaki (its long body split, grilled and glazed
//    over charcoal, on rice in a lacquer box; cooked, a stove too), and for a day its eater walks like a postman with a
//    round to finish (OS_PitReturnToSenderRound: move speed +0.4).
//  SLAIN: its tail light, still glowing red (OS_PitReturnToSenderLamp, a glower), and what was in its sack: six letters
//    to the drowned (PitPost.LetterDef), two sodden mailbags (PitPost.BagDef), silver 60-100 (postage), gold 3-8 (the
//    registered post), cloth 20-40 (the sack's lining).
//
// ErrorOnce 81241791 (the sorting, in PitPost), 81241792 (the kill, in FishSwim.cs), 81241793 (taken, in PitSalvage),
// 81241794 (its moves), 81241795 (the posting, in PitPost); 81241796 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class ReturnToSender : PitLeviathan
    {
        public override string Key { get { return "ReturnToSender"; } }
        public override string Biome { get { return "Post"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "Return to Sender"; } }
        public override string BroodCall { get { return "opens its sack, and the dead-letter rays come up out of it, flat and grey, one after another"; } }

        public const string FishDef = "Fish_Pit_ReturnToSender", HeadDef = "OS_PitReturnToSenderLamp", KinFish = "Fish_Pit_DeadLetterShark";
        public const float OmenBuild = 6f, Drift = 0.005f, SortBuild = 0.6f, TakeBuild = 1f, KinBuild = 0.7f, PostCalm = 1f;
        public const float Reach = 40f, SackReach = 11f, SackLen = 15f, SackHalf = 0.7f, SackSpread = 20f;
        public const float PostReach = 22f, PostOuter = 4.6f, PostInner = 3.4f, BarGap = 2.2f, BarHalf = 0.7f, BarLen = 4.4f;
        public const float SortR = 0.8f, SortStart = 2f, SortStep = 1.6f;
        public const float AddressR = 7f, AddressStep = 1.6f, AddressBand = 1f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int SackWarn = 60, SackLanes = 5, SackBeat = 36;
        public const int PostWarn = 70, PostBeat = 34;
        public const int SortWarn = 80, SortRays = 10, SortRaysEnraged = 13, SortVolleys = 3, SortSteps = 9, SortBeat = 5, VolleyBeat = 42;
        public const int SigWarn = 140, AddressBeat = 26, Distracted = 300;
        static readonly Color Ink = new Color(0.2f, 0.22f, 0.35f), Lamp = new Color(1f, 0.3f, 0.3f), Paper = new Color(0.95f, 0.92f, 0.8f), Wax = new Color(0.75f, 0.12f, 0.15f);

        static bool InThePost(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Post";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("ReturnToSender");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build = Mathf.Max(0f, r.build + add);
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, add < 0f ? Paper : Lamp, 3f);
        }

        // From PitPost.Tick: a letter sorted out of a rack of pigeonholes. The letters are its own.
        public static void Sorted(Map map, IntVec3 at)
        {
            if (!InThePost(map)) return;
            Add(map, at, SortBuild, "*something at the back of the racks rustles*");
        }

        // From PitPost.Posted: the colony's letter posted. Asleep, it settles; up, it turns its head after the letter.
        public static void Posted(Map map, IntVec3 at)
        {
            if (!InThePost(map)) return;
            PitLeviathanRecord r = PitLeviathans.Rec("ReturnToSender");
            if (r == null || r.slain > 0) return;
            if (r.state == PitLeviathanRecord.Asleep) { Add(map, at, -PostCalm, "*the rustling at the back goes quiet*"); return; }
            Pawn p = r.pawn;
            if (p == null || !p.Spawned || p.Dead) return;
            r.nextMove = Mathf.Max(r.nextMove, Find.TickManager.TicksGame + Distracted);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.5f), map, "*it turns its head after the letter*", Paper, 3f);
        }

        // From CompPitSalvage: anything of the post office's taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InThePost(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "Pigeonholes" || defName == "Counter" || defName == "PostCounter" || defName == "ParcelScales" || defName == "PostScales"
                || defName == "SortingTable" || defName == "MailSacks" || defName == "DeadLetterDoor")
                Add(map, at, TakeBuild, "*a red light flickers on at the back of the hall*");
        }

        // From FishPawn.Kill: a dead-letter ray, one of its brood, killed in the post office.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InThePost(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*every letter in the hall rustles*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*every letter rustles*", Lamp, 2.5f);
                Messages.Message("Every letter in every pigeonhole in the sea's post office has rustled at once, all of them, thousands, the way paper does when a door opens somewhere and lets the water through. And at the back of the hall, over a door nobody has seen open, a red light has come on.",
                    ours.Count > 0 ? new LookTargets(ours[0]) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "Return to Sender returns" : "Return to Sender",
                    (r.scarred
                        ? "Return to Sender has come out of the back room again, the red light at the end of its tail lit, its sack sewn up with weed where your divers cut it, and full again.\n\n"
                        : "Out of the back room behind the racks, where the letters go that could not be delivered, has come a gulper eel the length of the hall: a black whip of a body, and a head that is nothing but mouth, a jaw five times the size of the rest of it, hung with a loose black pouch like a postman's sack, stuffed with letters. At the end of its tail a light glows red, like the lamp over a post office door. The dead-letter rays are its brood. Everything in its sack was sent back. Divers will call it Return to Sender.\n\n")
                    + "Near, its jaw opens: a fan of lanes straight out of it, and a beat later a second fan in the gaps of the first. Stand in a gap, then step across into the next; or back out of its reach. Further off, it franks you: a ring round you, then three bars across it with gaps between; stay inside the ring, then stand in a gap. Far off, the letters come out of its sack in volleys, flying outward on lines: stand between two lines, and step sideways between volleys.\n\n"
                    + "When it returns you to sender, the address closes in on you, ring inside ring with a thin gap between each, and last a blot of red wax where you stood: run out past the outer ring before it falls, or stand in one of the gaps.\n\n"
                    + "Posting the colony's letter will not send it away now. It has come for its letters.",
                    LetterDefOf.ThreatBig, new LookTargets(p));
            }
        }

        static void Provoke(PitLeviathanRecord r)
        {
            if (r.provoked || r.pawn == null) return;
            r.provoked = true;
            Pawn p = r.pawn;
            if (p.mindState != null && p.mindState.mentalStateHandler != null)
                p.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, transitionSilently: true);
        }

        // RETURN TO SENDER: the address closes in on the diver, ring inside ring, and a disc at the last
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int last = Address(m, p, c, SigWarn);
            if (phase >= 2)
            {
                List<Pawn> divers = m.Divers(p, Reach + 20f);
                for (int i = 0; i < divers.Count; i++)
                {
                    if (divers[i] == target) continue;
                    Vector3 c2 = divers[i].DrawPos; c2.y = 0f;
                    last = Mathf.Max(last, Address(m, p, c2, SigWarn + 40));
                    break;
                }
            }
            if (phase >= 3) last = Mathf.Max(last, Sorting(m, p, last + 30, SortRaysEnraged));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*return to sender*", Lamp, 3.5f);
        }

        static int Address(PitLeviathanMap m, Pawn p, Vector3 c, int warn)
        {
            int k = 0, last = warn;
            for (float rad = AddressR; rad > AddressBand + 0.6f; rad -= AddressStep, k++)
            {
                last = warn + k * AddressBeat;
                m.Blow(PitLeviathanMark.Ring, p, c, c, rad, rad - AddressBand, last, DamageDefOf.Blunt, 10, 15, 50, 0f, Ink, null);
            }
            last += AddressBeat;
            m.Blow(PitLeviathanMark.Disc, p, c, c, AddressBand + 0.4f, 0f, last, DamageDefOf.Blunt, 10, 15, 50, 0f, Wax, null);
            return last;
        }

        // the sack: a fan of lanes out of its jaw, and a second fan in the gaps of the first
        void StartSack(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            int warn = Warn(r, SackWarn);
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            int fans = Enraged(r) ? 3 : 2, last = warn;
            for (int f = 0; f < fans; f++)
            {
                int n = f % 2 == 0 ? SackLanes : SackLanes - 1;
                float first = -(n - 1) * SackSpread * 0.5f;
                int when = warn + f * SackBeat;
                for (int i = 0; i < n; i++)
                {
                    Vector3 d = Vector3Utility.FromAngleFlat(a0 + first + i * SackSpread);
                    m.Blow(PitLeviathanMark.Lane, p, me + d * 1.5f, me + d * SackLen, SackHalf, 0f, when, DamageDefOf.Bite, 10, 15, 40, 0f, Ink, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its jaw opens wider than the hall*", Ink, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the postmark: a ring round the diver, then bars across it with gaps between
        void StartPostmark(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int warn = Warn(r, PostWarn);
            m.Blow(PitLeviathanMark.Ring, p, c, c, PostOuter, PostInner, warn, DamageDefOf.Blunt, 8, 12, 30, 0f, Ink, null);
            Vector3 along = Toward(p, c);
            int last = Bars(m, p, c, along, warn + PostBeat);
            if (Enraged(r)) last = Bars(m, p, c, new Vector3(-along.z, 0f, along.x), last + PostBeat);
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it franks you*", Ink, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        static int Bars(PitLeviathanMap m, Pawn p, Vector3 c, Vector3 along, int when)
        {
            Vector3 across = new Vector3(-along.z, 0f, along.x);
            for (int i = -1; i <= 1; i++)
            {
                Vector3 mid = c + along * (i * BarGap);
                m.Blow(PitLeviathanMark.Lane, p, mid - across * BarLen, mid + across * BarLen, BarHalf, 0f, when, DamageDefOf.Blunt, 8, 12, 30, 0f, Wax, null);
            }
            return when;
        }

        // the sorting: volleys of letters flying outward on lines, each volley turned half a line
        static int Sorting(PitLeviathanMap m, Pawn p, int warn, int rays)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Rand.Range(0f, 360f), step = 360f / rays;
            int last = warn;
            for (int v = 0; v < SortVolleys; v++)
            {
                float turn = a0 + (v % 2 == 1 ? step * 0.5f : 0f);
                for (int k = 0; k < SortSteps; k++)
                {
                    int when = warn + v * VolleyBeat + k * SortBeat;
                    for (int i = 0; i < rays; i++)
                    {
                        Vector3 at = me + Vector3Utility.FromAngleFlat(turn + i * step) * (SortStart + k * SortStep);
                        m.Blow(PitLeviathanMark.Disc, p, at, at, SortR, 0f, when, DamageDefOf.Cut, 5, 8, 15, 0f, Paper, null);
                    }
                    last = when;
                }
            }
            return last;
        }

        void StartSorting(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int last = Sorting(m, p, Warn(r, SortWarn), Enraged(r) ? SortRaysEnraged : SortRays);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the letters fly out of its sack*", Paper, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing head = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HeadDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                head = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (head == null || !GenPlace.TryPlaceThing(head, at, map, ThingPlaceMode.Near)) head = null;
            }
            if (at.IsValid)
            {
                for (int i = 0; i < 6; i++)
                {
                    try { Thing l = PitPost.MakeLetter(); if (l != null) GenPlace.TryPlaceThing(l, at, map, ThingPlaceMode.Near); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] Return to Sender's letters: " + e, 81241794); }
                }
                Drop(map, at, PitPost.BagDef, 2);
                Drop(map, at, "Silver", Rand.RangeInclusive(60, 100));
                Drop(map, at, "Gold", Rand.RangeInclusive(3, 8));
                Drop(map, at, "Cloth", Rand.RangeInclusive(20, 40));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the red light goes out*", Lamp, 3f);
            Find.LetterStack.ReceiveLetter("Return to Sender has fallen",
                "It has gone down across the linoleum in a long black line, and its jaw has fallen open, and its sack has split, and the letters have come out of it in a slow white drift over the floor of the hall, every one of them stamped in red: return to sender. Over the door at the back, the red light has gone out.\n\n"
                + "Your divers gathered what was in the sack: letters to the drowned, two mailbags that never went out, the postage in silver, the registered post in gold, and the sack's lining, good black cloth."
                + (head != null ? " They have cut the light off the end of its tail to bring home. It goes on glowing red, like the lamp over a post office door." : "")
                + "\n\nEat its pouch raw and for a day whatever you say will reach who it was meant for; eat it grilled and glazed and you will walk like a postman with a round to finish.",
                LetterDefOf.PositiveEvent, head != null ? new LookTargets(head) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            r.lastHp = Hp(p);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    Messages.Message("Return to Sender has gone back into the room behind the racks, and the red light over the door has gone out. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= SackReach && Rand.Chance(0.6f)) StartSack(map, r, target);
                else if (dist <= PostReach && Rand.Chance(0.6f)) StartPostmark(map, r, target);
                else StartSorting(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Return to Sender's moves: " + e, 81241794); }
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 120));
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        static void Face(Pawn p, Vector3 to)
        {
            Vector3 dir = to - p.DrawPos; dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f) p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
        }

        static Vector3 Toward(Pawn p, Vector3 to)
        {
            Vector3 d = to - p.DrawPos; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) d = p.Rotation.FacingCell.ToVector3();
            return d.normalized;
        }

        static void Drop(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            while (d != null && n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }
    }
}
