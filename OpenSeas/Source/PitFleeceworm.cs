// THE FLEECEWORM (Design/PitLeviathans.md, the twenty-first leviathan; the sulphur springs', 14 Dec). A Pompeii worm
// the length of a whale, that lives down the springs' chimneys in water hot enough to boil an egg: a long pale body in
// rings, its whole back grown over with a white fleece (the bacteria that live on it, a coat a foot deep, that keeps
// the heat off), and at its head a crown of blood-red gill plumes, feathered, that it fans in the hot water. It smells
// of struck matches. The springs' chimneys are its burrows: it goes down one and comes up out of another.
//
//  WHY IT COMES: the heat, and its chimneys. It stirs while divers are in the springs (Drift every check, twice that in
//    summer), and faster when its chimneys and the crust round them are broken up: brimstone, sulphur druses, a mud
//    pot (+BreakBuild); a stack of sulphur cakes cut out of its own chimneys (+CakeBuild). At OmenBuild (two less once
//    it has been driven off), the omen: every spring in the place boils at once, the air goes yellow, and every
//    brimstone shrimp leaves its chimney at the same moment.
//  THE CHIMNEY (how it moves): when the nearest diver is more than ChimneyFar off, or one move in four, it goes down
//    into the floor where it is and bursts up out of it beside them (a disc ChimneyR round where it will come up,
//    ChimneyWarn: burns 10-16, a stun of 40). The hole it went down vents scalding steam behind it, VentPulses times,
//    VentGap apart (burns 3-6, a stun of 20). Move off the yellow when the floor bulges.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE CROWN: a diver within CrownReach: its plumes flare in a fan (CrownLanes lanes across CrownSpread degrees,
//      CrownLen long: burns 8-14, a stun of 20), and a beat later (CrownSecond) a second fan between the first's lanes.
//      Back away, out of reach of the plumes.
//    - THE BOIL: a diver within BoilReach: a boil runs along the floor from it to them and on past (a chain of discs
//      BoilR across, BoilStep apart, each BoilEach after the last: burns 6-10, a stun of 25); enraged, two more chains
//      either side, BoilFork degrees off. Step out of the line before the boil reaches you.
//    - THE SOUR RAIN: a diver further off: the spring water comes down sour all round them (RainDrops drops, RainMore
//      more enraged, discs of RainR within RainSpread of them, warned RainWarn and up to RainLate later: burns 4-8, a
//      stun of 20). Keep moving through the gaps.
//  SIGNATURE (the framework's): THE STRUCK MATCH: its fleece catches, and the flame runs in towards its target in rings,
//    outer to inner (SigRings rings, SigWidth wide, SigGap apart, SigStep between, from SigWarn), and at its last stand
//    a cross through the middle as the last ring goes. Walk out through a ring once it has burnt, not in.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): fleeceworm plume sashimi (its red gill plumes, raw) gives its eater its great
//    breath for a day (Breathing +0.15); spring-boiled fleeceworm (a length of it boiled in spring water with a bag of
//    the springs' sulphur in the pot, as the bath-house keepers boiled their eggs) gives them its fleece for a day, which
//    keeps the heat off (ComfyTemperatureMax +20).
//  SLAIN: its crown (OS_PitFleecewormCrown, the red plumes dried stiff as coral on a block of the springs' travertine),
//    and what was in its fleece and its gut: brimstone shrimp 8-14, sulphur crystals 6-10, silver 20-50, gold 2-5.
//
// ErrorOnce 81241463 (taken, in PitSalvage), 81241464 (the chimney); 81241465 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Fleeceworm : PitLeviathan
    {
        public override string Key { get { return "Fleeceworm"; } }
        public override string Biome { get { return "Sulphur"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Fleeceworm"; } }
        public override string BroodCall { get { return "fans its red crown, and the springs' brimstone shrimp come in out of the steam to graze its fleece"; } }

        public const string FishDef = "Fish_Pit_Fleeceworm", CrownDef = "OS_PitFleecewormCrown";
        public const float OmenBuild = 6f, Drift = 0.012f, BreakBuild = 1f, CakeBuild = 2f;
        public const float Reach = 34f, ChimneyFar = 12f, ChimneyR = 2.2f, ChimneyNear = 3.2f, VentR = 2.0f;
        public const float CrownReach = 5f, CrownLen = 7.5f, CrownHalf = 0.7f, CrownSpread = 84f;
        public const float BoilReach = 12f, BoilR = 1.4f, BoilStep = 1.6f, BoilOver = 3f, BoilFork = 24f;
        public const float RainR = 1.0f, RainSpread = 6f;
        public const int MoveGap = 520, MoveGapEnraged = 340, ChimneyWarn = 130, VentPulses = 3, VentGap = 50;
        public const int CrownWarn = 90, CrownSecond = 40, CrownLanes = 5;
        public const int BoilWarn = 80, BoilEach = 12;
        public const int RainDrops = 14, RainMore = 8, RainWarn = 100, RainLate = 120;
        public const int SigRings = 4, SigWarn = 150, SigStep = 32;
        public const float SigWidth = 1.4f, SigGap = 1.6f;
        const int MoveChimney = 1;
        static readonly Color Sulphur = new Color(1f, 0.9f, 0.35f), Steam = new Color(0.95f, 0.95f, 0.88f), Plume = new Color(1f, 0.38f, 0.32f);

        static bool InSprings(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Sulphur";
        }

        // From CompPitSalvage: its chimneys and the crust round them broken up.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InSprings(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);      // the features' defNames carry the prefix: match on the short name
            float add = defName.StartsWith("SulphurCakes", StringComparison.Ordinal) ? CakeBuild
                : (defName.StartsWith("Brimstone", StringComparison.Ordinal) || defName.StartsWith("SulphurDruses", StringComparison.Ordinal) || defName.StartsWith("MudPot", StringComparison.Ordinal)) ? BreakBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Fleeceworm");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*the floor is warm*", Sulphur, 3f);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                int season = BarProgress.SeasonIndex(map);
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += season == 1 ? Drift * 2f : Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*every spring boils*", Sulphur, 2.5f);
                Messages.Message("Every spring in the place has boiled at once, the air has gone yellow with the smell of struck matches, and every brimstone shrimp has left its chimney at the same moment, as if something were coming up them." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something is."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Fleeceworm comes again" : "The Fleeceworm",
                    (r.scarred
                        ? "A chimney in the sulphur springs has burst, and the Fleeceworm your divers hurt has come up out of it again, the burnt patches in its fleece grown back white.\n\n"
                        : "A chimney in the sulphur springs has burst, and something has come up out of it, and up, and up: a worm the length of a whale, in rings, its whole back grown over with a white fleece a foot deep, and at its head a crown of blood-red feathered plumes, fanning. It smells of struck matches. The springs' chimneys are its burrows.\n\n")
                    + "It goes down into the floor and bursts up out of it beside you, and the hole it went down vents steam behind it: move off the yellow when the floor bulges.\n\n"
                    + "Close in, its red crown flares in a fan, and again between: back away. Further off, a boil runs along the floor to you and past: step out of its line. Far off, the springs come down sour all round you: keep moving.\n\n"
                    + "It has not come up to be driven off. It fights to the end.",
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

        // THE STRUCK MATCH: its fleece catches, and the flame runs in towards its target in rings, outer to inner
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            for (int k = 0; k < SigRings; k++)
            {
                float outer = 1.2f + (SigRings - k) * (SigWidth + SigGap), inner = outer - SigWidth;
                m.Blow(PitLeviathanMark.Ring, p, c, c, outer, inner, SigWarn + k * SigStep, DamageDefOf.Burn, 6, 10, 30, 0f, Sulphur, null);
            }
            if (phase >= 3)
            {
                float turn = Rand.Range(0f, 90f);
                for (int k = 0; k < 4; k++)
                    m.Blow(PitLeviathanMark.Lane, p, c, c + Vector3Utility.FromAngleFlat(turn + k * 90f) * 8f, 0.8f, 0f, SigWarn + SigRings * SigStep, DamageDefOf.Burn, 6, 10, 30, 0f, Plume, null);
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*its fleece catches*", Sulphur, 3.5f);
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
                    Messages.Message("The Fleeceworm has gone back down its chimney, and the springs have stopped boiling, and the brimstone shrimp are coming back. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveChimney)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Fleeceworm's chimney: " + e, 81241464); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > ChimneyFar || (dist > CrownReach && Rand.Chance(0.25f))) StartChimney(map, r, target);
            else if (dist <= CrownReach) StartCrown(map, r, target);
            else if (dist <= BoilReach) StartBoil(map, r, target);
            else StartRain(map, r, target);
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

        // the chimney: down into the floor here, and up out of it beside them; the hole it left vents steam
        void StartChimney(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 them = target.DrawPos; them.y = 0f;
            IntVec3 to = IntVec3.Invalid;
            float a0 = Rand.Range(0f, 360f);
            for (int k = 0; k < 12 && !to.IsValid; k++)
            {
                IntVec3 c = (them + Vector3Utility.FromAngleFlat(a0 + k * 30f) * ChimneyNear).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartRain(map, r, target); return; }
            int warn = Warn(r, ChimneyWarn);
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, end, end, ChimneyR, 0f, warn, DamageDefOf.Burn, 10, 16, 40, 0f, Sulphur, null);
            for (int k = 0; k < VentPulses; k++)
                m.Blow(PitLeviathanMark.Disc, p, me, me, VentR, 0f, warn + 30 + k * VentGap, DamageDefOf.Burn, 3, 6, 20, 0f, Steam, null);
            r.move = MoveChimney; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + warn;
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it goes down its chimney*", Sulphur, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) FleckMaker.ThrowDustPuffThick(p.DrawPos + Vector3Utility.FromAngleFlat(k * 45f) * 1.4f, map, 1.2f, new Color(0.95f, 0.9f, 0.55f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*up out of the floor*", Sulphur, 3f);
        }

        void StartCrown(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, CrownWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float a0 = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            float step = CrownSpread / (CrownLanes - 1);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < CrownLanes; k++)
            {
                float a = a0 - CrownSpread / 2f + k * step;
                m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a) * CrownLen, CrownHalf, 0f, warn, DamageDefOf.Burn, 8, 14, 20, 0f, Plume, null);
                if (k < CrownLanes - 1)
                    m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a + step / 2f) * CrownLen, CrownHalf, 0f, warn + CrownSecond, DamageDefOf.Burn, 8, 14, 20, 0f, Plume, null);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + CrownSecond);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its red crown flares*", Plume, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + CrownSecond;
        }

        void StartBoil(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, BoilWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float len = dir.magnitude + BoilOver;
            float a0 = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int chains = Enraged(r) ? 3 : 1, last = 0;
            for (int c = 0; c < chains; c++)
            {
                float a = a0 + (c == 0 ? 0f : c == 1 ? BoilFork : -BoilFork);
                int k = 0;
                for (float d = 1.6f; d <= len; d += BoilStep, k++)
                {
                    Vector3 at = me + Vector3Utility.FromAngleFlat(a) * d;
                    if (!at.ToIntVec3().InBounds(map)) break;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, BoilR, 0f, warn + k * BoilEach, DamageDefOf.Burn, 6, 10, 25, 0f, Sulphur, null);
                }
                last = Mathf.Max(last, k);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + last * BoilEach);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the floor boils towards you*", Sulphur, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + last * BoilEach;
        }

        void StartRain(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, RainWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int drops = Enraged(r) ? RainDrops + RainMore : RainDrops;
            for (int k = 0; k < drops; k++)
            {
                Vector3 at = c + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0f, RainSpread);
                if (!at.ToIntVec3().InBounds(map)) continue;
                m.Blow(PitLeviathanMark.Disc, p, at, at, RainR, 0f, warn + Rand.Range(0, RainLate), DamageDefOf.Burn, 4, 8, 20, 0f, Sulphur, null);
            }
            Face(p, target.DrawPos);
            Hold(p, warn + RainLate);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the springs come down sour*", Sulphur, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + RainLate;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing crown = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(CrownDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                crown = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (crown == null || !GenPlace.TryPlaceThing(crown, at, map, ThingPlaceMode.Near)) crown = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Fish_Pit_BrimstoneShrimp", Rand.RangeInclusive(8, 14));
                Drop(map, at, "OS_PitSulphurCrystals", Rand.RangeInclusive(6, 10));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(2, 5));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the springs go still*", Sulphur, 3f);
            Find.LetterStack.ReceiveLetter("The Fleeceworm is dead",
                "It lies across the sulphur springs in great pale rings, longer than the bath house, half of it still down its chimney, its fleece singed brown in patches and steaming. Its red crown has folded shut. The springs have stopped boiling, and the smell of matches is fading.\n\n"
                + "Out of its fleece came a crowd of brimstone shrimp that had been living in it, and out of its gut sulphur crystals, some silver and a little gold."
                + (crown != null ? " And its crown has come away whole: the red plumes, drying stiff as coral." : "")
                + "\n\nIts red plumes are eaten raw; a length of it is boiled in spring water with a bag of the springs' sulphur in the pot, as the bath-house keepers boiled their eggs.",
                LetterDefOf.PositiveEvent, crown != null ? new LookTargets(crown) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
