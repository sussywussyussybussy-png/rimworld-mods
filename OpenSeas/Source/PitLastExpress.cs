// THE LAST EXPRESS (Design/PitLeviathans.md, the thirty-eighth natural leviathan; the drowned railway station's, 14 Dec).
// An oarfish as long as a train, that runs the drowned lines at night: a ribbon of a fish, silver and soot-black, its
// flanks marked off in long panels like a train's carriages, a lit window in each where its photophores burn, a crimson
// crest of dorsal rays down the whole length of it like a funnel's smoke, and at the front a blunt black head with a
// lamp on it, the lure of a deep-sea fish grown into a headlamp, and a jaw full of teeth set like a cowcatcher. It
// still keeps the timetable. Divers call it the Last Express.
//
//  WHY IT COMES: by itself while divers are in the drowned station at night (Drift every check, MailDrift more at the
//    mail hour, midnight to 2:00), sooner when they take the station's mail sacks or luggage trolleys (the mail is being
//    got ready; +TakeBuild; PitSalvage), and soonest when they kill the coal eels of the bunkers, which keep its fire
//    (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off), the omen: the departure board clacks
//    over, every line of it, to one train, and a whistle comes up out of the tunnel.
//  THE EXPRESS (how it moves): a diver further than RunFar and it runs at them, the whole length of it at once along a
//    lane through the diver and RunOver past them (blunt 12-18, a stun of 40), and it is at the end. Enraged, its
//    carriages follow it down the same lane a moment later. Get off the line, and stay off.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE MAILBAGS: a diver within BagReach, three times in five: the mail sacks come off the hooks along its flank,
//      BagCount of them one after another, the first where the diver stands and the rest scattered round them
//      (blunt 8-12, a stun of 25). Keep moving.
//    - THE OTHER LINES: one time in two: trains on the other lines, TrackCount parallel lanes across the diver, all but
//      one, fired one after another from one side to the other (blunt 7-11, a stun of 20). Find the empty line and stand
//      on it. Enraged, a second pass with the empty line moved.
//    - THE WHISTLE: otherwise: it whistles, WhistleRings rings of sound out from it, wide apart and quick (blunt 5-8, a
//      stun of 45). Stand between them.
//  SIGNATURE (the framework's): THE LAST TRAIN: LastWaves waves of lanes across the diver from alternate ends, each
//    wave leaving one line empty and the empty line moving over one each wave: step across with it. Enraged, a crossing
//    set the other way after. At its last stand, the whistle too. It fights to the end (provoked as it comes; the
//    framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): last express kabayaki (long pieces of it on skewers, grilled and glazed dark and
//    laid like sleepers; cooked, a stove too) and for a day its eater keeps to time (MoveSpeed +0.4); last express
//    usuzukuri (sliced thin as tickets and fanned on a black plate; raw) and for a day its eater has its headlamp
//    (Sight +0.1).
//  SLAIN: its headlamp, the lure still faintly burning, mounted on a station sign as a plaque (OS_PitLastExpressLamp),
//    and what had settled in its gut from the station: steel 30-50 (rail chairs, buffers), silver 30-60 (the mail's
//    postal orders), components 1-3 (the signal box's).
//
// ErrorOnce 81241645 (the kill, in FishSwim.cs), 81241646 (taken, in PitSalvage), 81241647 (the express); 81241648
// its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class LastExpress : PitLeviathan
    {
        public override string Key { get { return "LastExpress"; } }
        public override string Biome { get { return "Station"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Last Express"; } }
        public override string BroodCall { get { return "whistles down the line, and everything long and dark in the tunnels comes to it"; } }

        public const string FishDef = "Fish_Pit_LastExpress", LampDef = "OS_PitLastExpressLamp", KinFish = "Fish_Pit_CoalEel";
        public const float OmenBuild = 6f, Drift = 0.006f, NightDrift = 0.01f, MailDrift = 0.02f, TakeBuild = 1f, KinBuild = 1.2f;
        public const float Reach = 40f, RunFar = 14f, RunOver = 8f, RunHalf = 1.6f;
        public const float BagReach = 10f, BagR = 1.6f, BagSpread = 4f;
        public const float TrackGap = 3f, TrackLen = 30f, TrackHalf = 1.1f;
        public const float WhistleStep = 4.5f, WhistleBand = 1.1f;
        public const float LastGap = 2.6f, LastLen = 28f, LastHalf = 1.0f;
        public const int MoveGap = 520, MoveGapEnraged = 340, RunWarn = 110, CarriageLag = 45;
        public const int BagWarn = 80, BagCount = 6, BagBeat = 20;
        public const int TrackWarn = 100, TrackCount = 6, TrackBeat = 16, TrackAgain = 70;
        public const int WhistleWarn = 80, WhistleRings = 4, WhistleBeat = 16;
        public const int SigWarn = 150, LastWaves = 4, LastLines = 7, WaveBeat = 55;
        const int MoveRun = 1;
        static readonly Color Soot = new Color(0.25f, 0.25f, 0.3f), Lamp = new Color(1f, 0.85f, 0.45f), Crimson = new Color(0.85f, 0.2f, 0.25f), Steam = new Color(0.9f, 0.92f, 0.95f), Silver = new Color(0.8f, 0.85f, 0.9f), Canvas = new Color(0.75f, 0.65f, 0.45f);

        static bool InTheStation(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Station";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("LastExpress");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Lamp, 3f);
        }

        // From CompPitSalvage: the station's mail got ready.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheStation(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "MailSacks" && defName != "LuggageTrolley") return;
            Add(map, at, TakeBuild, "*the mail is ready*");
        }

        // From FishPawn.Kill: a coal eel, which keeps its fire, killed in the station.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheStation(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a whistle, far off*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 20 || h < 5 ? NightDrift : 0f) + (h < 2 ? MailDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*clack-clack-clack*", Lamp, 2.5f);
                Messages.Message("The departure board in the drowned station has started clacking over, every line of it at once, letters spinning, and stopped on one train, on every line: THE LAST EXPRESS, ALL STATIONS, ON TIME. Somewhere down in the tunnel a whistle is coming up the line.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Last Express runs again" : "The Last Express",
                    (r.scarred
                        ? "It is the Last Express again, a panel or two of it dark where your divers put the lights out, and running late, which it hates. Somebody has been getting the mail ready.\n\n"
                        : "The light comes first, out of the tunnel, a single lamp, and then the rest of it: an oarfish as long as a train, silver and soot-black, its flanks marked off in long panels like carriages with a lit window in each, a crimson crest down the whole length of it like smoke, and on its blunt black head the lamp, and under the lamp a jaw full of teeth set like a cowcatcher. It still keeps the timetable. Divers will call it the Last Express.\n\n")
                    + "Keep away and it runs at you, the whole length of it at once, along a lane right through you: get off the line, and stay off, because when it is angry its carriages follow it down the same line.\n\n"
                    + "Near, the mail sacks come off the hooks along its flank on top of you: keep moving. Trains come on the other lines, a row of lanes across you with one line empty: stand on the empty one. It whistles, rings of sound out from it: stand between them. And when it has had enough, the last train: wave after wave of lines across you, the empty line moving over one each time: step across with it.\n\n"
                    + "It has not come to be driven off. It fights to the end.",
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

        // THE LAST TRAIN: waves of lanes across the diver, one line empty, the empty line moving over one each wave
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            float a = Toward(p, c).AngleFlat() + 90f;
            int empty = Rand.Range(1, LastLines - 1), step = Rand.Bool ? 1 : -1;
            int last = SigWarn;
            for (int w = 0; w < LastWaves; w++)
            {
                last = Lines(m, p, c, a, LastLines, LastGap, LastLen, LastHalf, empty, SigWarn + w * WaveBeat, 0, (w & 1) == 0, 7, 11, 25);
                empty += step;
                if (empty <= 0 || empty >= LastLines - 1) { step = -step; empty += 2 * step; }
            }
            if (phase >= 2) last = Mathf.Max(last, Lines(m, p, c, a + 90f, LastLines, LastGap, LastLen, LastHalf, Rand.Range(1, LastLines - 1), last + WaveBeat, 0, true, 7, 11, 25));
            if (phase >= 3) last = Mathf.Max(last, Whistle(m, p, last + 20, WhistleRings));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the last train*", Lamp, 3.5f);
        }

        // n parallel lanes, gap apart, across the point c along angle a, all but the empty one; beat > 0 fires them one
        // after another, else all at once; fromStart picks which end they run from
        static int Lines(PitLeviathanMap m, Pawn p, Vector3 c, float a, int n, float gap, float len, float half, int empty, int when, int beat, bool fromStart, int dmin, int dmax, int stun)
        {
            Vector3 along = Vector3Utility.FromAngleFlat(a), across = Vector3Utility.FromAngleFlat(a + 90f);
            int last = when;
            for (int k = 0; k < n; k++)
            {
                if (k == empty) continue;
                Vector3 mid = c + across * ((k - (n - 1) / 2f) * gap);
                Vector3 s = mid - along * (len / 2f), e = mid + along * (len / 2f);
                int t = when + k * beat;
                m.Blow(PitLeviathanMark.Lane, p, fromStart ? s : e, fromStart ? e : s, half, 0f, t, DamageDefOf.Blunt, dmin, dmax, stun, 0f, (k & 1) == 0 ? Soot : Lamp, null);
                last = Mathf.Max(last, t);
            }
            return last;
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
                    Messages.Message("The Last Express has gone back down the tunnel. The departure board has gone blank. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveRun)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Last Express's express: " + e, 81241647); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > RunFar && Rand.Chance(0.55f)) StartRun(map, r, target);
            else if (dist <= BagReach && Rand.Chance(0.6f)) StartBags(map, r, target);
            else if (Rand.Chance(0.5f)) StartTracks(map, r, target);
            else StartWhistle(map, r);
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

        static IntVec3 Stand(Map map, Vector3 end, Vector3 u, float over)
        {
            for (float back = 0f; back < over; back += 1f)
            {
                IntVec3 q = (end - u * back).ToIntVec3();
                if (q.InBounds(map) && q.Standable(map)) return q;
            }
            return IntVec3.Invalid;
        }

        // the express: a lane right through the diver, and it is at the end; enraged, the carriages follow it down it
        void StartRun(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, RunWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Toward(p, target.DrawPos);
            Vector3 end = target.DrawPos + u * RunOver; end.y = 0f;
            IntVec3 c = Stand(map, end, u, RunOver + 2f);
            if (!c.IsValid) { StartTracks(map, r, target); return; }
            Vector3 e = c.ToVector3Shifted(); e.y = 0f;
            m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, e, RunHalf, 0f, warn, DamageDefOf.Blunt, 12, 18, 40, 0f, Lamp, null);
            if (Enraged(r)) m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, e, RunHalf, 0f, warn + CarriageLag, DamageDefOf.Blunt, 8, 12, 25, 0f, Soot, null);
            r.move = MoveRun; r.moveA = e; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, target.DrawPos);
            Hold(p, warn + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the lamp swings round*", Lamp, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + (Enraged(r) ? CarriageLag : 0) + 40;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*WHOOSH*", Steam, 3f);
        }

        // the mailbags: sacks off the hooks, the first where the diver stands, the rest scattered round them
        void StartBags(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, BagWarn), last = warn;
            Vector3 c = target.DrawPos; c.y = 0f;
            int n = Enraged(r) ? BagCount + 2 : BagCount;
            for (int k = 0; k < n; k++)
            {
                Vector3 at = k == 0 ? c : c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, BagSpread);
                int when = warn + k * BagBeat;
                m.Blow(PitLeviathanMark.Disc, p, at, at, BagR, 0f, when, DamageDefOf.Blunt, 8, 12, 25, 0f, Canvas, null);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the mail*", Canvas, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the other lines: parallel lanes across the diver, all but one, one after another; enraged, again with the gap moved
        void StartTracks(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, TrackWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            float a = Toward(p, c).AngleFlat() + (Rand.Bool ? 90f : 0f);
            int empty = Rand.Range(0, TrackCount);
            int last = Lines(m, p, c, a, TrackCount, TrackGap, TrackLen, TrackHalf, empty, warn, TrackBeat, Rand.Bool, 7, 11, 20);
            if (Enraged(r))
            {
                int again = (empty + Rand.Range(2, TrackCount - 1)) % TrackCount;
                last = Mathf.Max(last, Lines(m, p, c, a, TrackCount, TrackGap, TrackLen, TrackHalf, again, last + TrackAgain, TrackBeat, Rand.Bool, 7, 11, 20));
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the other lines*", Soot, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the whistle: rings of sound out from it, wide apart and quick
        static int Whistle(PitLeviathanMap m, Pawn p, int warn, int rings)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < rings; k++)
            {
                float rad = 3f + k * WhistleStep;
                int when = warn + k * WhistleBeat;
                m.Blow(PitLeviathanMark.Ring, p, me, me, rad + WhistleBand, Mathf.Max(0.5f, rad - WhistleBand), when, DamageDefOf.Blunt, 5, 8, 45, 0f, Steam, null);
                last = when;
            }
            return last;
        }

        void StartWhistle(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int last = Whistle(map.GetComponent<PitLeviathanMap>(), p, Warn(r, WhistleWarn), Enraged(r) ? WhistleRings + 2 : WhistleRings);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*WHEEEEP*", Steam, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing lamp = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LampDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                lamp = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (lamp == null || !GenPlace.TryPlaceThing(lamp, at, map, ThingPlaceMode.Near)) lamp = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 60));
                Drop(map, at, "ComponentIndustrial", Rand.RangeInclusive(1, 3));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Silver, 3f);
            Find.LetterStack.ReceiveLetter("The Last Express has stopped",
                "It lies the length of the platform, and as the divers watch, the windows along its flanks go out one by one from the tail forward, carriage after carriage, the way a train's lights go out when it is put away for the night, until only the lamp is left; and then the lamp dims, and does not go quite out. Up on the wall the departure board clacks over once more, to nothing. It was on time to the end.\n\n"
                + "In its gut, as it was opened, was what had settled there from the station over the years: rail chairs and buffers and a guard's whistle, a sodden bundle of the mail with the postal orders in it still good, and the parts of a signal box."
                + (lamp != null ? " Your divers have mounted its headlamp, still faintly burning, on the station's name board, as a plaque." : "")
                + "\n\nIts flesh is fit for kabayaki, grilled and glazed in long pieces laid like sleepers; or raw, sliced thin as tickets.",
                LetterDefOf.PositiveEvent, lamp != null ? new LookTargets(lamp) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
