// THE STORMWING (Design/PitLeviathans.md, the thirteenth leviathan; the drowned sky's, 14 Dec). The weathervanes stuck in
// the drowned sky's banks all point the same way because something is up there: a ray as wide as a cloudbank, slate grey
// above with the white of a thunderhead's top along the leading edge of its wings, its belly lit from inside by the storm
// it carries, and a long whip of a tail that ends in a barb like a lightning rod. The ball lightning lying in the
// thunderheads is its, sparks shed off it as it passes over; the curtains of rain are where it has been.
//
//  WHY IT COMES: the storm gathers on its own while divers are on the layer (StormDrift every check, about a point and a
//    half a day), and faster when they meddle with it: every ball lightning taken (+2.5), every weathervane taken down
//    (+1), since the vanes were the only thing that ever told where it was. It never forgets (no fade). At OmenBuild (two
//    less once it has been driven off) the omen: every weathervane on the layer swings round at once to point at the same
//    bank, and the hair stands up on every diver's arms. Then it comes down out of the banks.
//  THE SKY ANSWERS IT: while it is here, ball lightning (OS_PitFeature_BallLightning) near a diver discharges: every
//    SkyGap ticks (SkyGap2 enraged) a disc round each ball within SkyNear of a diver, SkyMax at once (SkyMax2 enraged),
//    warned SkyWarn: burn 6-10, a stun of 30. Take the ball lightning down and it cannot.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - STOOP: a diver StoopMin to Reach off: a long lane from it through them and on (StoopHalf wide, warned StoopWarn):
//      it comes down along it, blunt 14-22, a stun of 60, and ends where the lane ends.
//    - STRIKE: lightning: a disc under each of up to StrikeMax divers within Reach (StrikeR, warned StrikeWarn): burn
//      10-16, a stun of 60. One move in three when it could stoop, and always when nobody is far enough to stoop at.
//    - GUST: a diver within GustReach: a fan of five lanes from it (GustLen, warned GustWarn): blunt 4-8, a stun of 30,
//      and whoever is caught is thrown GustThrow cells back from it.
//  SIGNATURE (the framework's): THE ANVIL: a ring of strikes round the diver, each a little after the last, and at its
//    second phase and after a last one in the middle.
//  It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): storm usuzukuri grounds its eater for a day (heat armour, against its lightning);
//    storm ei-hire makes them windborne (quicker, and its gust cannot throw them, Windborne).
//  SLAIN: its barb (OS_PitStormwingBarb, a trophy), and what the storms took up and it swallowed (silver 60-140,
//    components 3-6, plasteel 10-25).
//
// ErrorOnce 81241387 (taken, in PitSalvage), 81241388 (the sky answers); 81241389 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Stormwing : PitLeviathan
    {
        public override string Key { get { return "Stormwing"; } }
        public override string Biome { get { return "DrownedSky"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Stormwing"; } }
        public override string BroodCall { get { return "turns over in the air with its belly alight, and the sky's own creatures come down out of the banks to it"; } }

        public const string FishDef = "Fish_Pit_Stormwing", BarbDef = "OS_PitStormwingBarb", BallDef = "OS_PitFeature_BallLightning", VaneDef = "OS_PitFeature_Weathervanes";
        public const float OmenBuild = 8f, StormDrift = 0.006f, BallBuild = 2.5f, VaneBuild = 1f;
        public const float Reach = 30f, StoopMin = 8f, StoopHalf = 1.6f, StoopMax = 26f, StrikeR = 1.7f, GustReach = 7f, GustLen = 9f, GustHalf = 1.2f, GustThrow = 5f;
        public const float SkyNear = 6f, SkyR = 2.6f;
        public const int MoveGap = 600, MoveGapEnraged = 380, StoopWarn = 150, StrikeWarn = 110, GustWarn = 90, StrikeMax = 3;
        public const int SkyGap = 560, SkyGap2 = 360, SkyWarn = 120, SkyMax = 3, SkyMax2 = 5;
        const int MoveStoop = 1;
        static readonly Color Slate = new Color(0.62f, 0.68f, 0.78f), Bolt = new Color(0.7f, 0.82f, 1f), Gale = new Color(0.85f, 0.92f, 1f);
        static int skyNext;

        // whoever has eaten its ei-hire today: its gust cannot throw them
        public static bool Windborne(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.WindborneDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        static bool Sky(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "DrownedSky";
        }

        // From CompPitSalvage: something of the storm's was taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!Sky(map) || defName == null) return;
            float add = defName.IndexOf("BallLightning", StringComparison.Ordinal) >= 0 ? BallBuild : defName.IndexOf("Weathervanes", StringComparison.Ordinal) >= 0 ? VaneBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Stormwing");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*thunder, a long way up*", Slate, 3f);
        }

        static List<Thing> Of(Map map, string def)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            return td == null ? new List<Thing>() : map.listerThings.ThingsOfDef(td);
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += StormDrift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Thing> vanes = Of(map, VaneDef);
                for (int i = 0; i < vanes.Count && i < 12; i++)
                    MoteMaker.ThrowText(vanes[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*it swings round*", Slate, 3f);
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*hair on end*", Bolt, 2.5f);
                Messages.Message("Every weathervane in the drowned sky swung round at once, all to point at the same cloudbank, and the hair stood up on every diver's arms." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something up in the banks is coming down."),
                    vanes.Count > 0 ? new LookTargets(vanes[0]) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Stormwing comes again" : "The Stormwing",
                    (r.scarred
                        ? "The Stormwing has come down out of the banks again: the great storm ray your divers hurt, a ragged notch still in the edge of one wing.\n\n"
                        : "The weathervanes were right. Something has come down out of the drowned sky's banks: a ray as wide as a cloudbank, slate grey above, the white of a thunderhead along the leading edges of its wings, its belly lit from inside by the storm it carries, and a long whip of a tail that ends in a barb like a lightning rod. The ball lightning in the thunderheads is its; the rain is where it has been.\n\n")
                    + "While it is here the sky answers it: the ball lightning near a diver will discharge. Keep away from it, or take it down.\n\n"
                    + "Watch the floor. A long lane from it through a diver is where it will stoop. A disc under a diver is lightning. A fan of short lanes is its wings beating: whoever is caught is thrown back.\n\n"
                    + "It does not come down to be driven off. It fights to the end.",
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

        // THE ANVIL: a ring of strikes round the diver, one after another, and one in the middle
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 t = target.DrawPos; t.y = 0f;
            float a0 = Rand.Range(0f, 360f);
            int n = phase >= 3 ? 10 : 8;
            for (int k = 0; k < n; k++)
                m.Disc(p, t + Vector3Utility.FromAngleFlat(a0 + k * 360f / n) * 4.5f, StrikeR, 110 + k * 14, DamageDefOf.Burn, 10, 16, 60, Bolt);
            if (phase >= 2) m.Disc(p, t, StrikeR + 0.4f, 110 + n * 14 + 30, DamageDefOf.Burn, 12, 18, 60, Bolt);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the anvil*", Bolt, 3.5f);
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
                    Messages.Message("The Stormwing has gone back up into the banks of the drowned sky, and the weathervanes swing loose again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            try { SkyAnswers(map, r, m, now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Stormwing's sky: " + e, 81241388); }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach) return;
            if (dist <= GustReach) StartGust(map, r, target);
            else if (dist >= StoopMin && !Rand.Chance(1f / 3f)) StartStoop(map, r, target);
            else StartStrike(map, r);
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 140));
        }

        // the ball lightning near a diver discharges
        void SkyAnswers(Map map, PitLeviathanRecord r, PitLeviathanMap m, int now)
        {
            if (now < skyNext) return;
            bool mad = Enraged(r);
            skyNext = now + (mad ? SkyGap2 : SkyGap) + Rand.Range(0, 90);
            List<Thing> balls = Of(map, BallDef);
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int most = mad ? SkyMax2 : SkyMax, n = 0;
            for (int i = 0; i < balls.Count && n < most; i++)
            {
                Vector3 a = balls[i].DrawPos; a.y = 0f;
                bool by = false;
                for (int k = 0; k < ours.Count && !by; k++) if (!ours[k].Dead && !ours[k].Downed && (ours[k].DrawPos - a).magnitude <= SkyNear) by = true;
                if (!by) continue;
                m.Disc(r.pawn, a, SkyR, SkyWarn, DamageDefOf.Burn, 6, 10, 30, Bolt);
                MoteMaker.ThrowText(a + new Vector3(0f, 0f, 0.8f), map, "*it hums louder*", Bolt, 2.5f);
                n++;
            }
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void StartStoop(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float len = Mathf.Min(StoopMax, dir.magnitude + 6f);
            r.move = MoveStoop;
            int warn = Warn(r, StoopWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * len;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, StoopHalf, r.moveFire, Slate);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it folds its wings*", Slate, 3f);
        }

        void StartStrike(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, StrikeWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int n = 0;
            for (int i = 0; i < ours.Count && n < StrikeMax; i++)
            {
                Pawn v = ours[i];
                if (v.Dead || v.Downed || (v.DrawPos - p.DrawPos).magnitude > Reach) continue;
                Vector3 at = v.DrawPos; at.y = 0f;
                m.Disc(p, at, StrikeR, warn + n * 20, DamageDefOf.Burn, 10, 16, 60, Bolt);
                n++;
            }
            if (n > 0) MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its belly flares*", Bolt, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        void StartGust(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, GustWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float a0 = dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = -2; k <= 2; k++)
                m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a0 + k * 18f) * GustLen, GustHalf, 0f, warn, DamageDefOf.Blunt, 4, 8, 30, 0f, Gale, delegate(Pawn v) { Throw(p, v); });
            p.Rotation = Rot4.FromAngleFlat(a0);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its wings come up*", Gale, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        // thrown back by the wind off its wings
        static void Throw(Pawn by, Pawn v)
        {
            if (by == null || v == null || !by.Spawned || !v.Spawned || v.Dead || by.Map != v.Map || !Ours(v)) return;
            Map map = v.Map;
            if (Windborne(v)) { MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*rides the gust*", Gale, 2.5f); return; }      // the ei-hire
            Vector3 d = v.DrawPos - by.DrawPos; d.y = 0f;
            if (d.sqrMagnitude < 0.01f) d = Vector3.forward;
            d.Normalize();
            for (float s = GustThrow; s >= 1.5f; s -= 1f)
            {
                IntVec3 c = (v.DrawPos + d * s).ToIntVec3();
                if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstPawn(map) != null) continue;
                FleckMaker.ThrowDustPuffThick(v.DrawPos, map, 1.2f, Gale);
                v.Position = c; v.Notify_Teleported(true, true);
                MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*thrown back*", Gale, 2.5f);
                return;
            }
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move != MoveStoop) return;
            Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
            float len = dir.magnitude;
            List<Pawn> hit = new List<Pawn>();
            if (len > 0.01f)
            {
                dir /= len;
                for (float s = 0f; s <= len; s += 0.5f)
                    foreach (Pawn v in GrottoBull.Victims(map, r.moveA + dir * s, StoopHalf, p)) if (!hit.Contains(v)) hit.Add(v);
            }
            for (int i = 0; i < hit.Count; i++) if (!m.Hit(hit[i].thingIDNumber, now)) GrottoBull.Knock(hit[i], p, DamageDefOf.Blunt, 14, 22, 60, 0f);
            // it comes down along the lane and ends where it ends
            for (float s = len; s >= 0f && len > 0.01f; s -= 1f)
            {
                IntVec3 c = (r.moveA + dir * s).ToIntVec3();
                if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstPawn(map) != null) continue;
                for (int k = 0; k < 6; k++) FleckMaker.ThrowDustPuffThick(r.moveA + dir * (len * k / 6f), map, 2f, Slate);
                p.Position = c; p.Notify_Teleported(true, true);
                break;
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*STOOP*", Slate, 3.5f);
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing barb = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(BarbDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                barb = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (barb == null || !GenPlace.TryPlaceThing(barb, at, map, ThingPlaceMode.Near)) barb = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(60, 140));
                Drop(map, at, "ComponentIndustrial", Rand.RangeInclusive(3, 6));
                Drop(map, at, "Plasteel", Rand.RangeInclusive(10, 25));
            }
            List<Thing> balls = Of(map, BallDef);
            for (int i = 0; i < balls.Count && i < 12; i++) MoteMaker.ThrowText(balls[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*it dims*", Slate, 3f);
            Find.LetterStack.ReceiveLetter("The Stormwing is dead",
                "It has come down for the last time across the floor of the drowned sky with its wings spread out flat, and the light has gone out of its belly. The ball lightning in the thunderheads has dimmed, every one.\n\n"
                + "In its belly, swallowed out of the air as the storms took it up, was what the storms take up: silver, machine parts, plates of plasteel."
                + (barb != null ? " The barb at the end of its tail has come away whole, a long spike of grey horn shot through with a vein of something like copper, and a lamp held near it flickers." : "")
                + "\n\nIts flesh under the grey skin is pale and close-grained, like the best skate, and smells of rain.",
                LetterDefOf.PositiveEvent, barb != null ? new LookTargets(barb) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
