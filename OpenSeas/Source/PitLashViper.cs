// THE LASH VIPER (Design/PitLeviathans.md, the sixth leviathan; the first below the unbottom). An eyelash viper grown
// as long as a river barge, yellow as the open eye's iris, with crests of stiff scales over its eyes like lashes, that
// lives coiled among the lash fans of the open eye (the "Eye" stratum of the ninth layer) and is not told apart from
// them until it moves.
//
//  WHY IT COMES: its lashes are disturbed. Every lash cut down on the open eye shakes the fan it lies in (+1), every
//    stye lanced makes the whole lid flinch (+1.5), anything else of the eye taken apart a little (+0.5). It forgets
//    slowly (0.004 every 250 ticks). At 6 (4 once it has been driven off) the omen: the lashes twitch one after another
//    all along the lids, and something yellow moves among them; an hour later it comes, out of a lash fan away from
//    the divers.
//  AMONG THE LASHES: while it is within a little over two cells of a lash and not striking, it is hidden among them
//    (OS_PitViperHidden: takes three tenths of the harm). Out on the open white of the eye it is bare. Draw it out.
//  MOVES (every 820 ticks or so; 480 enraged; warnings three fifths as long enraged):
//    - STRIKE: a narrow lane nine cells long from it at the nearest diver (warned 110 ticks): fangs (stab 14-20) and
//      venom (toxic buildup +0.12) for whoever is in it, and it ends at the far end.
//    - COIL: when two divers or more are within three cells of it, a ring round itself (2.6, warned 150): it throws
//      its coils round them (blunt 8-12, a long stun of 220).
//    - THE BLINK: when the diver it is after stands on the eye itself (the eye's own floor), now and then the eye,
//      stung by the fight on it, blinks: a broad band across the eye through that diver (36 long, 2.4 either side,
//      warned 260, the longest warning of all). Whoever is under the lid when it comes down is knocked flat (blunt 5-9,
//      a stun of 240); the viper too, if it is caught there, and harder (blunt 30). Bait it.
//  It leaves if no diver is within 24 of it for 3000 ticks, and is driven off at three tenths the first time.
//  SLAIN: its head with the lash-crests and the fangs (OS_PitViperHead, a trophy), its venom (OS_PitViperVenom 2-4,
//    two doses kept in glass) and the tears of the eye it lived in (sea salt 20-40).
//
// ErrorOnce 81241108 (the salvage hook). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class LashViper : PitLeviathan
    {
        public override string Key { get { return "LashViper"; } }
        public override string Biome { get { return "Eye"; } }
        public override string Fish { get { return "Fish_Pit_LashViper"; } }
        public override string Name { get { return "the Lash Viper"; } }
        public override string BroodCall { get { return "hisses, and the eye's creatures come up out of the wet floor"; } }

        // VENOM RAIN: it rears and spits, globs falling in a spiral round the diver; each one poisons
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 at = target.DrawPos; at.y = 0f;
            int n = phase >= 3 ? 16 : phase >= 2 ? 12 : 9;
            float a0 = Rand.Range(0f, 360f);
            for (int i = 0; i < n; i++)
            {
                Vector3 c = at + Vector3Utility.FromAngleFlat(a0 + i * 47f) * (0.5f + i * 0.45f);
                m.Blow(PitLeviathanMark.Disc, p, c, c, 1.3f, 0f, 100 + i * 8, DamageDefOf.Burn, 4, 7, 0, 0f, new Color(0.7f, 1f, 0.3f),
                    delegate(Pawn v) { HealthUtility.AdjustSeverity(v, HediffDefOf.ToxicBuildup, 0.08f); });
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it rears and spits*", new Color(0.7f, 1f, 0.3f), 3.5f);
        }

        public const string HiddenDef = "OS_PitViperHidden", LashDef = "OS_PitFeature_Lash", HeadDef = "OS_PitViperHead", VenomDef = "OS_PitViperVenom", EyeFloor = "OS_PitEyeFloor";
        public const float OmenBuild = 6f, LashBuild = 1f, StyeBuild = 1.5f, OtherBuild = 0.5f, Fade = 0.004f, Alone = 24f, HideReach = 2.2f;
        public const int AloneFor = 3000, MoveGap = 820, MoveGapEnraged = 480;
        public const int StrikeWarn = 110, CoilWarn = 150, BlinkWarn = 260;
        public const float StrikeLen = 9f, StrikeHalf = 0.9f, CoilR = 2.6f, CoilNear = 3f, BlinkHalfLen = 18f, BlinkHalf = 2.4f, Reach = 26f, BlinkChance = 0.45f;
        const int MoveStrike = 1, MoveCoil = 2, MoveBlink = 3;
        static readonly Color Yellow = new Color(1f, 0.86f, 0.3f), Venom = new Color(0.6f, 1f, 0.4f), Lid = new Color(0.9f, 0.72f, 0.62f), Red = new Color(1f, 0.35f, 0.3f);

        // A piece of the open eye was taken apart: the lashes are disturbed.
        public static void Disturbed(Map map, IntVec3 at, string defName)
        {
            if (map == null) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != "Eye") return;
            PitLeviathanRecord r = PitLeviathans.Rec("LashViper");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            string d = defName ?? "";
            r.build += d.IndexOf("Lash", StringComparison.Ordinal) >= 0 ? LashBuild : d.IndexOf("Stye", StringComparison.Ordinal) >= 0 ? StyeBuild : OtherBuild;
            float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
            if (r.build >= mark - 1.5f && r.build < mark && at.IsValid)
                MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*a lash fan nearby stirs, and there is no current*", Yellow, 3.5f);
        }

        static bool Hidden(Pawn p)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(HiddenDef);
            return h != null && p.health != null && p.health.hediffSet.HasHediff(h);
        }

        static void Unhide(Pawn p)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(HiddenDef);
            Hediff u = h == null || p.health == null ? null : p.health.hediffSet.GetFirstHediffOfDef(h);
            if (u != null) p.health.RemoveHediff(u);
        }

        static bool NearLash(Map map, IntVec3 at)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, HideReach, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++) if (here[i].def.defName == LashDef) return true;
            }
            return false;
        }

        static bool OnEye(Map map, IntVec3 at)
        {
            TerrainDef t = at.InBounds(map) ? at.GetTerrain(map) : null;
            return t != null && t.defName == EyeFloor;
        }

        // beside a lash fan out of sight of the divers, if there is one (the lashes themselves cannot be stood in)
        static void OutOfTheLashes(Map map, Pawn p)
        {
            ThingDef lash = DefDatabase<ThingDef>.GetNamedSilentFail(LashDef);
            if (lash == null) return;
            List<Thing> all = new List<Thing>(map.listerThings.ThingsOfDef(lash));
            all.Shuffle();
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                IntVec3 c = IntVec3.Invalid;
                foreach (IntVec3 q in GenAdj.CellsAdjacent8Way(all[i]))
                    if (q.InBounds(map) && q.Standable(map) && q.GetFirstPawn(map) == null) { c = q; break; }
                if (!c.IsValid) continue;
                bool seen = false;
                for (int k = 0; k < ours.Count; k++) if (ours[k].Position.InHorDistOf(c, 16f)) seen = true;
                if (seen) continue;
                p.Position = c; p.Notify_Teleported(true, true);
                return;
            }
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) { r.build = Mathf.Max(0f, r.build - Fade); return; }
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                ThingDef lash = DefDatabase<ThingDef>.GetNamedSilentFail(LashDef);
                if (lash != null)
                {
                    List<Thing> all = map.listerThings.ThingsOfDef(lash);
                    int n = 0;
                    for (int i = 0; i < all.Count && n < 30; i++)
                    {
                        if (!Rand.Chance(0.2f)) continue;
                        n++;
                        MoteMaker.ThrowText(all[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, Rand.Bool ? "*twitch*" : "*the lash shivers*", Yellow, 3.5f);
                    }
                }
                Messages.Message("All along the lids of the open eye the lashes are twitching, one fan after another, as if something were moving through them at the roots, and once something yellow showed among them and was gone." + (r.drivenOff > 0 ? " It has been here before." : " The eye has been picked at too much."),
                    MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                OutOfTheLashes(map, p);
                r.build = 0f;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Lash Viper comes again" : "The Lash Viper",
                    (r.scarred
                        ? "One of the lash fans of the open eye has uncoiled and come down onto the lid: the yellow viper your divers drove off, with the scars of it across its scales. It has not forgotten whose hands were in its lashes.\n\n"
                        : "One of the lash fans of the open eye was not a lash fan. It has uncoiled and come down onto the lid: a viper as long as a river barge, yellow as the eye's own iris, with crests of stiff scales standing over its eyes like lashes, and pits on its face that feel the warmth of a diver through any suit. It lives among the lashes, and somebody has been cutting them.\n\n")
                    + "Among the lashes it is hidden and hard to hurt. Out on the open white of the eye it is bare: draw it out there.\n\n"
                    + "Watch the floor. A narrow lane from it means it is about to strike along it, with venom. A ring round it means it is about to throw its coils round whoever is close. And if a diver stands on the eye itself while it fights, the eye may blink: a broad band across the eye, warned long before it comes, and whatever is under the lid when it comes down is knocked flat, the viper too.\n\n"
                    + "Keep away from it for a while and it will go back into the lashes.",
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

        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            float hp = Hp(p);
            r.lastHp = hp;
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    bool fled = r.state == PitLeviathanRecord.Fleeing;
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    if (fled)
                    {
                        r.drivenOff++;
                        Find.LetterStack.ReceiveLetter("The Lash Viper is driven off", "It has gone back into the lashes, bleeding, and coiled itself up so deep in a fan that nobody can say which. It is badly hurt and it is not dead, and it will mind its lashes more now. Cut them gently.", LetterDefOf.PositiveEvent);
                    }
                    else Messages.Message("The Lash Viper has gone back among the lashes, and the fans have stopped twitching. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            // hidden among the lashes while it is near them and not striking
            bool near = r.move == 0 && NearLash(map, p.Position);
            if (near && !Hidden(p)) Give(p, HiddenDef);
            else if (!near && Hidden(p))
            {
                Unhide(p);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.4f), map, "*out of the lashes*", Yellow, 2.5f);
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            float dist = target == null ? 1e9f : (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Alone) r.calmTicks += 30; else r.calmTicks = 0;
            if (r.calmTicks > AloneFor) { Leave(r, false); return; }
            if (r.move != 0 || target == null) return;
            if (now < r.nextMove || dist > Reach) return;
            int close = 0;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) if (!ours[i].Dead && !ours[i].Downed && ours[i].Position.InHorDistOf(p.Position, CoilNear)) close++;
            if (close >= 2) StartCoil(map, r);
            else if (OnEye(map, target.Position) && Rand.Chance(Enraged(r) ? BlinkChance + 0.2f : BlinkChance)) StartBlink(map, r, target);
            else if (dist <= StrikeLen + 1f) StartStrike(map, r, target);
            else return;      // too far to strike: it closes in (it is hunting) and tries again
            r.nextMove = now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 200);
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void StartStrike(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) return;
            r.move = MoveStrike;
            int warn = Warn(r, StrikeWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * StrikeLen;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, StrikeHalf, r.moveFire, Venom);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            Unhide(p);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*it draws back its head*", Venom, 3f);
        }

        void StartCoil(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            r.move = MoveCoil;
            int warn = Warn(r, CoilWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = p.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, CoilR, r.moveFire, Yellow);
            Unhide(p);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*its coils gather*", Yellow, 3f);
        }

        void StartBlink(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            r.move = MoveBlink;
            int warn = Warn(r, BlinkWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            Vector3 at = target.DrawPos; at.y = 0f;
            r.moveA = at + new Vector3(0f, 0f, BlinkHalfLen); r.moveB = at - new Vector3(0f, 0f, BlinkHalfLen);
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, BlinkHalf, r.moveFire, Lid);
            MoteMaker.ThrowText(at + new Vector3(0f, 0f, 1.6f), map, "*the eye is going to blink*", Lid, 4f);
        }

        static List<Pawn> InLane(Map map, Vector3 from, Vector3 to, float half)
        {
            List<Pawn> got = new List<Pawn>();
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            if (len < 0.01f) return got;
            dir /= len;
            for (float s = 0f; s <= len; s += 0.5f)
                foreach (IntVec3 q in GenRadial.RadialCellsAround((from + dir * s).ToIntVec3(), half, true))
                {
                    if (!q.InBounds(map)) continue;
                    List<Thing> here = q.GetThingList(map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        Pawn v = here[i] as Pawn;
                        if (v != null && !v.Dead && !got.Contains(v)) got.Add(v);
                    }
                }
            return got;
        }

        static void Put(Pawn p, Vector3 from, Vector3 to)
        {
            Map map = p.Map;
            Vector3 dir = to - from; dir.y = 0f;
            float len = dir.magnitude;
            IntVec3 at = to.ToIntVec3();
            if (len > 0.01f)
            {
                dir /= len;
                for (float s = len; s >= 0f; s -= 0.5f)
                {
                    IntVec3 c = (from + dir * s).ToIntVec3();
                    if (c.InBounds(map) && c.Standable(map)) { at = c; break; }
                }
            }
            if (!at.InBounds(map) || !at.Standable(map)) return;
            p.Position = at; p.Notify_Teleported(true, true);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveStrike)
            {
                foreach (Pawn v in InLane(map, r.moveA, r.moveB, StrikeHalf))
                {
                    if (v == p || m.Hit(v.thingIDNumber, now)) continue;
                    GrottoBull.Knock(v, p, DamageDefOf.Stab, 14, 20, 60, 0f);
                    if (!v.Dead && v.Spawned && v.RaceProps.IsFlesh) HealthUtility.AdjustSeverity(v, HediffDefOf.ToxicBuildup, 0.12f);
                }
                Put(p, r.moveA, r.moveB);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*it strikes*", Red, 3.5f);
                return;
            }
            if (move == MoveCoil)
            {
                for (int i = 0; i < 8; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 45f) * CoilR * 0.8f, map, 1.6f, Yellow);
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, CoilR, p)) GrottoBull.Knock(v, p, DamageDefOf.Blunt, 8, 12, 220, 0f);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*its coils close*", Red, 3.5f);
                return;
            }
            if (move == MoveBlink)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                float len = dir.magnitude;
                if (len > 0.01f) { dir /= len; for (float s = 0f; s <= len; s += 2f) FleckMaker.ThrowDustPuffThick(r.moveA + dir * s, map, 2.6f, Lid); }
                bool caught = false;
                foreach (Pawn v in InLane(map, r.moveA, r.moveB, BlinkHalf))
                {
                    if (v == p) { caught = true; v.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 30f, 0.3f, -1f, null)); continue; }
                    GrottoBull.Knock(v, null, DamageDefOf.Blunt, 5, 9, 240, 0f);
                }
                MoteMaker.ThrowText((r.moveA + r.moveB) * 0.5f + new Vector3(0f, 0f, 1.6f), map, caught ? "*the lid comes down, on the viper too*" : "*the eye blinks*", Lid, 4f);
            }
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
                string[] what = { VenomDef, "OS_SeaSalt" };
                int[] lo = { 2, 20 }, hi = { 4, 40 };
                for (int i = 0; i < what.Length; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(what[i]);
                    if (d == null) continue;
                    int n = Rand.RangeInclusive(lo[i], hi[i]);
                    while (n > 0)
                    {
                        Thing t = ThingMaker.MakeThing(d);
                        t.stackCount = Mathf.Min(n, d.stackLimit);
                        n -= t.stackCount;
                        GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
                    }
                }
            }
            Find.LetterStack.ReceiveLetter("The Lash Viper is dead",
                "It lies across the lid of the open eye in loops, yellow going grey, and the lashes it lived among have gone still. The eye has not closed. It is looking at it.\n\n"
                + "Its venom glands are whole: two doses of it have been drawn off into glass. The tears of the eye have run down round it and left their salt."
                + (head != null ? " Its head has come away whole, with the lash-crests standing over the eyes and the long fangs folded back in the mouth. Set it up somewhere it will be seen." : "")
                + "\n\nIts meat makes dishes found nowhere else, at either sushi counter, for a practised cook.",
                LetterDefOf.PositiveEvent, head != null ? new LookTargets(head) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }
    }
}
