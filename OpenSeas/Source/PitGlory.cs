// THE GLORY (Design/PitLeviathans.md, the twenty-fifth natural leviathan; the prism caves', 14 Dec). A comb jelly as big
// as a chapel, clear as the crystal it drifts among and nearly as hard to see, a great bell of a body with a mouth across
// the whole of one end and eight rows of comb plates down its sides that beat in waves; and every wave splits the
// caves' light into all its colours, so that when it moves it runs with rainbows from end to end. Divers call it the
// Glory, for the ring of colours that stands round a shadow in mist. The caves' comb jellies are its kind, and it eats
// them, mouth first, whole.
//
//  WHY IT COMES: it drifts in by itself while divers are in the caves (Drift every check), sooner when they break the
//    crystal (a prism, the crystal shards, the split geodes or the lenses taken apart, +CrystalBuild), and soonest when
//    they kill its kind (a comb jelly, +KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off),
//    the omen: every crystal in the caves throws its colours the same way, inward to one place, and the caves go grey.
//  THE ENGULF (how it moves): a diver within EngulfReach, or one more than EngulfFar off: it comes at them mouth first,
//    a wide lane from it toward them, EngulfHalf to either side (blunt 8-12, a stun of 30), and where the lane ends
//    it is. Get out of its way, sideways.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE COMB WAVE: a diver within CombReach: the eight comb rows beat one after another round its body, and down
//      each row a lane of light runs out, CombLen long, CombEach apart round the circle (burn 6-10, a stun of 20); then
//      the wave comes back the other way. Enraged, a third wave, turned half a row. Walk round with the wave.
//    - THE TENTACLES: a diver further off: it trails two sticky tentacles TentLen long and sweeps them across from
//      either side to cross in the middle, TentSteps lanes each, TentEach apart (blunt 3-6, a stun of 60: they stick).
//      Stand where one has passed and the other will not reach. Enraged, wider and longer.
//  SIGNATURE (the framework's): THE GLORY: rings of colour round the diver, as round a shadow in mist, SigBands bands
//    SigW wide from the middle out, red at the heart to violet at the rim; the odd bands burn, then the even, and back,
//    SigRounds times, SigSwap apart (burn 6-10, a stun of 25): step from band to band as they change. Enraged, one more
//    change; at its last stand its combs beat a wave as the last rings go.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): glory tokoroten (its clear flesh pushed through a wooden press into noodles,
//    cold, with vinegar and mustard; raw) gives its eater its colours for a day (SocialImpact +0.25); glory nikogori
//    (its flesh simmered and set cold in its own clear jelly, cut in cubes; cooked, a stove too) gives them its clear
//    sight of how light bends (ResearchSpeed +0.25).
//  SLAIN: one of its comb rows (OS_PitGloryComb, a curved strip of glassy paddles that still runs with colours when
//    the air moves: a fine thing to stand in a room), and what the light had led into it: silver 20-40, gold 4-10.
//
// ErrorOnce 81241521 (the kill, in FishSwim.cs), 81241522 (taken, in PitSalvage), 81241523 (the engulf); 81241524 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Glory : PitLeviathan
    {
        public override string Key { get { return "Glory"; } }
        public override string Biome { get { return "Prism"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Glory"; } }
        public override string BroodCall { get { return "ripples every colour there is down its eight rows, and the comb jellies of the caves come drifting out of the crystal to it"; } }

        public const string FishDef = "Fish_Pit_Glory", CombDef = "OS_PitGloryComb", KinFish = "Fish_Pit_CombJelly";
        public const float OmenBuild = 6f, Drift = 0.01f, CrystalBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, EngulfReach = 4.5f, EngulfFar = 18f, EngulfLen = 12f, EngulfHalf = 1.7f;
        public const float CombReach = 16f, CombLen = 15f, CombHalf = 0.6f;
        public const float TentLen = 22f, TentHalf = 0.7f, TentSpread = 80f;
        public const int MoveGap = 520, MoveGapEnraged = 340, EngulfWarn = 100;
        public const int CombWarn = 90, CombEach = 12, CombRows = 8;
        public const int TentWarn = 100, TentSteps = 7, TentEach = 12;
        public const int SigBands = 7, SigWarn = 130, SigSwap = 60, SigRounds = 3;
        public const float SigW = 1.5f;
        const int MoveEngulf = 1;
        static readonly Color[] Rainbow = { new Color(1f, 0.35f, 0.35f), new Color(1f, 0.6f, 0.25f), new Color(1f, 0.92f, 0.35f), new Color(0.45f, 0.95f, 0.45f), new Color(0.4f, 0.85f, 1f), new Color(0.45f, 0.5f, 1f), new Color(0.8f, 0.5f, 1f) };
        static readonly Color Clear = new Color(0.85f, 0.95f, 1f), Grey = new Color(0.7f, 0.72f, 0.76f);

        static bool InCaves(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Prism";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Glory");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Grey, 3f);
        }

        // From CompPitSalvage: the crystal, broken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InCaves(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "Prism" && defName != "CrystalShards" && defName != "SplitGeodes" && defName != "PackedLenses" && defName != "RejectLenses") return;
            Add(map, at, CrystalBuild, "*the colours in the crystal flicker*");
        }

        // From FishPawn.Kill: its kind, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InCaves(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*somewhere a rainbow goes out*");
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the colours go*", Grey, 2.5f);
                Messages.Message("Every crystal in the prism caves has thrown its colours the same way at once, inward, toward one place in the dark, like water running to a drain; and the rainbow each diver walks in has gone with them. The caves are grey. Something is drinking the light.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Glory comes again" : "The Glory",
                    (r.scarred
                        ? "The colours have all run to one place again, and it is the Glory your divers hurt: you can see the wounds, because they are the only part of it that is not clear.\n\n"
                        : "The colours have all run to one place, and there is something there you can only see by the rainbows running over it: a comb jelly as big as a chapel, clear as the crystal, a great bell of a body with a mouth across the whole of one end, and eight rows of comb plates down its sides beating in waves, every wave splitting the light into every colour there is.\n\n")
                    + "It comes at you mouth first: get out of its way, sideways.\n\n"
                    + "Near, its comb rows beat one after another and light runs down each in turn: walk round with the wave, then back. Far off, it sweeps two sticky tentacles across to cross in the middle: stand where one has passed. And sometimes it stands rings of colour round you, as round a shadow in mist, that burn one band and then the next: step from band to band.\n\n"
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

        // THE GLORY: bands of colour round the diver, odd and even burning by turns
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            int rounds = phase >= 2 ? SigRounds + 1 : SigRounds, last = SigWarn;
            for (int k = 0; k < rounds; k++)
            {
                int when = SigWarn + k * SigSwap;
                for (int band = k % 2; band < SigBands; band += 2)
                {
                    float inner = band * SigW, outer = inner + SigW;
                    if (band == 0) m.Blow(PitLeviathanMark.Disc, p, c, c, outer, 0f, when, DamageDefOf.Burn, 6, 10, 25, 0f, Rainbow[0], null);
                    else m.Blow(PitLeviathanMark.Ring, p, c, c, outer, inner, when, DamageDefOf.Burn, 6, 10, 25, 0f, Rainbow[band % Rainbow.Length], null);
                }
                last = when;
            }
            if (phase >= 3) last = Mathf.Max(last, CombWave(map, m, p, last - CombWarn / 2, CombEach, 1, Rand.Range(0f, 45f)));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*a glory*", Rainbow[4], 3.5f);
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
                    Messages.Message("The Glory has drifted off into the crystal and you cannot see it any more, and the colours are coming back into the caves, one crystal at a time. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveEngulf)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glory's engulf: " + e, 81241523); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist <= EngulfReach || dist > EngulfFar) StartEngulf(map, r, target);
            else if (dist <= CombReach && Rand.Chance(0.6f)) StartComb(map, r, target);
            else StartTentacles(map, r, target);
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

        // the engulf: mouth first along a wide lane, and it is where the lane ends
        void StartEngulf(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            Vector3 u = dist < 0.1f ? new Vector3(0f, 0f, 1f) : dir / dist;
            float len = Mathf.Min(EngulfLen, dist + 2.5f);
            IntVec3 to = IntVec3.Invalid;
            for (float l = len; l > 1.5f && !to.IsValid; l -= 1f)
            {
                IntVec3 c = (me + u * l).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartComb(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, EngulfWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, end, EngulfHalf, 0f, warn, DamageDefOf.Blunt, 8, 12, 30, 0f, Clear, null);
            r.move = MoveEngulf; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, end);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it opens its mouth*", Clear, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 7; k++) MoteMaker.ThrowText(p.DrawPos + Vector3Utility.FromAngleFlat(k * 51f) * 1.4f, map, "*", Rainbow[k], 1.5f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*gulp*", Clear, 3f);
        }

        // the comb wave: a lane down each comb row in turn round the circle, dir 1 or -1; returns the last tick
        static int CombWave(Map map, PitLeviathanMap m, Pawn p, int warn, int each, int dir, float start)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < CombRows; k++)
            {
                float a = start + dir * k * (360f / CombRows);
                Vector3 u = Vector3Utility.FromAngleFlat(a);
                int when = warn + k * each;
                m.Blow(PitLeviathanMark.Lane, p, me + u * 1.6f, me + u * CombLen, CombHalf, 0f, when, DamageDefOf.Burn, 6, 10, 20, 0f, Rainbow[k % Rainbow.Length], null);
                last = when;
            }
            return last;
        }

        void StartComb(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CombWarn), each = Enraged(r) ? CombEach * 4 / 5 : CombEach;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 dir = target.DrawPos - p.DrawPos; dir.y = 0f;
            float start = (dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat()) + 22.5f;     // the first row just past them
            int last = CombWave(map, m, p, warn, each, 1, start);
            last = CombWave(map, m, p, last + 30, each, -1, start + 315f);
            if (Enraged(r)) last = CombWave(map, m, p, last + 30, each, 1, start + 22.5f);
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its combs beat*", Rainbow[3], 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the tentacles: two swept across from either side, crossing in the middle
        void StartTentacles(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, TentWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            bool mad = Enraged(r);
            int steps = mad ? TentSteps + 2 : TentSteps, last = warn;
            float spread = mad ? TentSpread * 1.3f : TentSpread, len = mad ? TentLen + 4f : TentLen;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int side = -1; side <= 1; side += 2)
            {
                for (int k = 0; k < steps; k++)
                {
                    float a = aim + side * (spread / 2f - k * spread / (steps - 1));
                    Vector3 u = Vector3Utility.FromAngleFlat(a);
                    int when = warn + k * TentEach;
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 1.6f, me + u * len, TentHalf, 0f, when, DamageDefOf.Blunt, 3, 6, 60, 0f, side < 0 ? Rainbow[1] : Rainbow[5], null);
                    last = Mathf.Max(last, when);
                }
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its tentacles trail*", Clear, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing cm = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(CombDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                cm = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (cm == null || !GenPlace.TryPlaceThing(cm, at, map, ThingPlaceMode.Near)) cm = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Gold", Rand.RangeInclusive(4, 10));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the colours come back*", Rainbow[i % Rainbow.Length], 3f);
            Find.LetterStack.ReceiveLetter("The Glory is dead",
                "Its combs have stopped beating, and without them it is only clear, a great bell of nothing lying among the crystal, and you can hardly see where it ends. All round the caves the colours are coming back, every diver in a rainbow of their own again.\n\n"
                + "There was silver in it, and gold, the things the light had led in after it."
                + (cm != null ? " And one of its comb rows has come away whole: a curved strip of glassy paddles as long as a boat that still runs with every colour when the air moves over it." : "")
                + "\n\nIts clear flesh is pushed through a press into cold noodles and eaten raw; or simmered and set cold in its own clear jelly.",
                LetterDefOf.PositiveEvent, cm != null ? new LookTargets(cm) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
