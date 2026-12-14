// THE HOARDMOTHER (Design/PitLeviathans.md, the twelfth leviathan; the kraken's garden's, 14 Dec). The arms that curl up
// out of the floor of the kraken's garden, that "none of them seem to belong to anything that can be seen", are hers: a
// she-kraken older than the colony's world, pale as a drowned candle with a flush of rose along her arms, her mantle the
// size of a house, strings of her own eggs still hung from the webbing between her arms. The garden is hers. She keeps
// it as an octopus keeps the mouth of its den: everything bright and broken laid out round the holes (KrakenHoard), her
// eggs strung from the stones (EggFestoons), and the little krakens among the arms are her children.
//
//  WHY SHE COMES: her garden is robbed. Every piece of her hoard taken apart on the kraken's garden (+2), every string of
//    her eggs (+1.5), every kraken or krakenling that dies there (+1). She forgets slowly (Fade every 250 ticks). At
//    OmenBuild (two less once she has been driven off) the omen: every arm in the garden curls at once towards the same
//    hole, and the krakenlings go down into the holes. Then she comes.
//  THE GARDEN FIGHTS FOR HER: while she is here, the arms in the floor (OS_PitFeature_Tentacle) lash at any diver who comes
//    near them: every ArmGap ticks (ArmGap2 enraged) a ring round each arm within ArmNear of a diver, ArmMax at once
//    (ArmMax2 enraged), warned ArmWarn: blunt 5-9, a stun of 45. Take the arms down and they cannot.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - GRASP: a diver GraspMin to GraspMax off: a disc under them (GraspR, warned GraspWarn): an arm comes up out of the
//      floor, takes them, and she pulls them in to her side (blunt 6-10, a stun of 90). Then the beak.
//    - BEAK: a diver within BeakReach: a short lane at them (BeakLen, warned BeakWarn): bite 20-30, a stun of 30.
//    - INK: when she has lost InkAfter of her health since her last ink, the next move is her ink: a disc round her (InkR,
//      warned InkWarn): everyone in it is inked (OS_PitInked: sight much worse for a while), and she slips away InkSlip
//      cells inside the cloud, so the divers must find her again.
//  SIGNATURE (the framework's): THE GARDEN CLOSES: lanes from up to six of the floor's arms near the diver (eight at
//    her last stand) through where they stand; with fewer than three arms near, she reaches with her own (a fan of lanes
//    from her).
//  She fights to the death. If no diver is within Alone of her for AloneFor ticks before she has been hurt, she goes
//    back down into her garden.
//  HER DISHES (PitLeviathanDishes.cs): the pearl flower makes its eater ink-slick for a day (Slick): her grasp slides off
//    them and her ink cannot blind them; garden takoyaki gives many hands (work speed).
//  SLAIN: her beak (OS_PitHoardmotherBeak, a trophy), and the hoard she kept in her (silver 120-220, gold 8-16, sea
//    pearls 2-4).
//
// ErrorOnce 81241379 (robbed, in PitSalvage), 81241380 (the garden's arms). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Hoardmother : PitLeviathan
    {
        public override string Key { get { return "Hoardmother"; } }
        public override string Biome { get { return "Kraken"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Hoardmother"; } }
        public override string BroodCall { get { return "spreads her arms wide over the holes, and her children come up out of them"; } }

        public const string FishDef = "Fish_Pit_Hoardmother", BeakDef = "OS_PitHoardmotherBeak", InkedDef = "OS_PitInked", TentacleDef = "OS_PitFeature_Tentacle";
        public const float OmenBuild = 7f, Fade = 0.004f, HoardBuild = 2f, EggBuild = 1.5f, KinBuild = 1f;
        public const float Alone = 26f, Reach = 28f, GraspMin = 6f, GraspMax = 18f, GraspR = 1.5f, BeakReach = 3.5f, BeakLen = 3.5f, BeakHalf = 1.1f;
        public const float InkR = 6.5f, InkSlip = 8f, InkAfter = 0.12f, ArmNear = 2.6f, ArmR = 2.2f, GardenReach = 14f;
        public const int AloneFor = 3000, MoveGap = 640, MoveGapEnraged = 400, GraspWarn = 130, BeakWarn = 70, InkWarn = 90;
        public const int ArmGap = 600, ArmGap2 = 380, ArmWarn = 110, ArmMax = 3, ArmMax2 = 5;
        const int MoveGrasp = 1, MoveBeak = 2, MoveInk = 3;
        static readonly Color Pale = new Color(0.96f, 0.88f, 0.86f), Rose = new Color(1f, 0.55f, 0.6f), Ink = new Color(0.45f, 0.35f, 0.65f), Gold = new Color(1f, 0.85f, 0.45f);
        static readonly HashSet<int> mourned = new HashSet<int>();      // the bodies of her children already counted (not saved)
        static readonly Dictionary<int, float> inkHp = new Dictionary<int, float>();      // her health at her last ink (not saved)
        static int armsNext;

        // whoever has eaten her pearl flower today: her grasp slides off them and her ink cannot blind them
        public static bool Slick(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.InkSlickDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        static PitLeviathanRecord Live()
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Hoardmother");
            return r != null && r.pawn != null && !r.pawn.Dead ? r : null;
        }

        static bool Garden(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Kraken";
        }

        // From CompPitSalvage: something of hers was taken apart.
        public static void Robbed(Map map, IntVec3 at, string defName)
        {
            if (!Garden(map) || defName == null) return;
            float add = defName.IndexOf("KrakenHoard", StringComparison.Ordinal) >= 0 ? HoardBuild : defName.IndexOf("EggFestoons", StringComparison.Ordinal) >= 0 ? EggBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("Hoardmother");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
            if (r.build >= mark - 2.5f && r.build < mark && at.IsValid)
                MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*the nearest arm in the floor turns, slowly, to face where it was*", Rose, 3.5f);
        }

        // her children: every kraken that dies in her garden
        static void Mourn(Map map, PitLeviathanRecord r)
        {
            List<Thing> bodies = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < bodies.Count; i++)
            {
                Corpse c = bodies[i] as Corpse;
                if (c == null || c.InnerPawn == null || c.Age > 600 || mourned.Contains(c.thingIDNumber)) continue;
                mourned.Add(c.thingIDNumber);
                string d = c.InnerPawn.def.defName;
                if (d.IndexOf("Kraken", StringComparison.Ordinal) < 0 || d.IndexOf("Hoardmother", StringComparison.Ordinal) >= 0) continue;
                r.build += KinBuild;
            }
            if (mourned.Count > 400) mourned.Clear();
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                Mourn(map, r);
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) { r.build = Mathf.Max(0f, r.build - Fade); return; }
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Thing> arms = Arms(map);
                for (int i = 0; i < arms.Count && i < 12; i++)
                    MoteMaker.ThrowText(arms[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*it curls*", Rose, 3f);
                Messages.Message("Every arm in the kraken's garden curled at once, all of them the same way, towards the same hole; and the little krakens among them went down into the holes and did not come out." + (r.drivenOff > 0 ? " She has been robbed before." : " Something has been taken from the garden that should not have been."),
                    arms.Count > 0 ? new LookTargets(arms[0]) : LookTargets.Invalid, MessageTypeDefOf.ThreatSmall, false);
                return;
            }
            if (r.state == PitLeviathanRecord.Omen)
            {
                if (now - r.omenTick < OmenTicks) return;
                Pawn p = Spawn(map, r);
                if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
                r.build = 0f; r.bareUntil = -1;
                inkHp[p.thingIDNumber] = 1f;
                Provoke(r);
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Hoardmother comes again" : "The Hoardmother",
                    (r.scarred
                        ? "The Hoardmother has come up into her garden again: the pale she-kraken your divers hurt, with an arm that ends short where it was cut. Something has been taken from her again.\n\n"
                        : "The arms that curl up out of the kraken's garden belong to something after all. She has come up out of the deepest hole: a she-kraken older than anything your colony knows, pale as a drowned candle with a flush of rose along her arms, her mantle the size of a house, strings of her own eggs still hung in the webbing between her arms. The garden is hers, and the things laid out round the holes, and the eggs on the stones, and the little krakens. Somebody has been taking them.\n\n")
                    + "While she is here the arms in the floor fight for her: keep away from them, or take them down.\n\n"
                    + "Watch the floor. A disc under a diver means an arm is coming up to take them and pull them in to her. A short lane in front of her is her beak. A wide ring round her is her ink: whoever is caught in it can barely see, and she will not be where she was when it clears.\n\n"
                    + "She will not leave her garden to be robbed again. She fights to the end.",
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

        static List<Thing> Arms(Map map)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TentacleDef);
            return td == null ? new List<Thing>() : map.listerThings.ThingsOfDef(td);
        }

        // THE GARDEN CLOSES: the floor's arms near the diver lash through where they stand
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 t = target.DrawPos; t.y = 0f;
            List<Thing> arms = Arms(map);
            List<Thing> near = new List<Thing>();
            for (int i = 0; i < arms.Count; i++)
            {
                Vector3 a = arms[i].DrawPos; a.y = 0f;
                float d = (a - t).magnitude;
                if (d > 2f && d <= GardenReach) near.Add(arms[i]);
            }
            near.Sort(delegate(Thing x, Thing y) { return (x.DrawPos - t).sqrMagnitude.CompareTo((y.DrawPos - t).sqrMagnitude); });
            int most = phase >= 3 ? 8 : 6, used = 0;
            for (int i = 0; i < near.Count && used < most; i++, used++)
            {
                Vector3 a = near[i].DrawPos; a.y = 0f;
                Vector3 dir = (t - a).normalized;
                m.Lane(p, a, t + dir * 3f, 1.1f, phase >= 2 ? 120 : 140 + used * 12, DamageDefOf.Blunt, 10, 16, 60, Rose);
            }
            if (used < 3)
            {
                Vector3 me = p.DrawPos; me.y = 0f;
                Vector3 dir = t - me; if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
                float a0 = dir.AngleFlat(), len = Mathf.Min(22f, dir.magnitude + 4f);
                for (int k = -2; k <= 2; k++) m.Lane(p, me, me + Vector3Utility.FromAngleFlat(a0 + k * 14f) * len, 1.2f, 140, DamageDefOf.Blunt, 10, 16, 60, Rose);
            }
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the garden closes*", Rose, 3.5f);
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
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    Messages.Message("The Hoardmother has gone back down into the deepest hole of her garden, and the arms in the floor uncurl. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            try { GardenArms(map, r, m, now); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Hoardmother's garden: " + e, 81241380); }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            float dist = target == null ? 1e9f : (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Alone) r.calmTicks += 30; else r.calmTicks = 0;
            if (r.calmTicks > AloneFor) { Leave(r, false); return; }
            if (r.move != 0 || target == null) return;
            if (now < r.nextMove || dist > Reach) return;
            float last;
            if (!inkHp.TryGetValue(p.thingIDNumber, out last)) { last = hp; inkHp[p.thingIDNumber] = hp; }
            if (last - hp >= InkAfter) StartInk(map, r);
            else if (dist <= BeakReach) StartBeak(map, r, target);
            else if (dist >= GraspMin && dist <= GraspMax) StartGrasp(map, r, target);
            else return;      // between: she comes closer and tries again
            r.nextMove = now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 140);
        }

        // the arms in the floor lash at whoever comes near them
        void GardenArms(Map map, PitLeviathanRecord r, PitLeviathanMap m, int now)
        {
            if (now < armsNext) return;
            bool mad = Enraged(r);
            armsNext = now + (mad ? ArmGap2 : ArmGap) + Rand.Range(0, 90);
            List<Thing> arms = Arms(map);
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int most = mad ? ArmMax2 : ArmMax, n = 0;
            for (int i = 0; i < arms.Count && n < most; i++)
            {
                Vector3 a = arms[i].DrawPos; a.y = 0f;
                bool by = false;
                for (int k = 0; k < ours.Count && !by; k++) if (!ours[k].Dead && !ours[k].Downed && (ours[k].DrawPos - a).magnitude <= ArmNear + ArmR) by = true;
                if (!by) continue;
                m.Disc(r.pawn, a, ArmR, ArmWarn, DamageDefOf.Blunt, 5, 9, 45, Rose);
                MoteMaker.ThrowText(a + new Vector3(0f, 0f, 0.8f), map, "*the arm draws back*", Rose, 2.5f);
                n++;
            }
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        void StartGrasp(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, GraspWarn);
            Vector3 at = target.DrawPos; at.y = 0f;
            map.GetComponent<PitLeviathanMap>().Blow(PitLeviathanMark.Disc, p, at, at, GraspR, 0f, warn, DamageDefOf.Blunt, 6, 10, 90, 0f, Rose, delegate(Pawn v) { Pull(p, v); });
            r.nextMove = Find.TickManager.TicksGame + warn;
            MoteMaker.ThrowText(target.DrawPos + new Vector3(0f, 0f, 1.2f), map, "*the floor bulges under " + target.LabelShort + "*", Rose, 3f);
        }

        // taken, and drawn in to her side
        static void Pull(Pawn by, Pawn v)
        {
            if (by == null || v == null || !by.Spawned || !v.Spawned || v.Dead || by.Map != v.Map) return;
            if (!Ours(v)) return;
            Map map = v.Map;
            if (Slick(v)) { MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*slips out of the arm*", Pale, 3f); return; }      // the pearl flower
            foreach (IntVec3 c in GenRadial.RadialCellsAround(by.Position, 3f, false))
            {
                if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstPawn(map) != null) continue;
                FleckMaker.ThrowDustPuffThick(v.DrawPos, map, 1.4f, Pale);
                v.Position = c; v.Notify_Teleported(true, true);
                MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*pulled in*", Rose, 3f);
                Vector3 d = v.DrawPos - by.DrawPos; d.y = 0f;
                if (d.sqrMagnitude > 0.01f) by.Rotation = Rot4.FromAngleFlat(d.AngleFlat());
                return;
            }
        }

        void StartBeak(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 from = p.DrawPos; from.y = 0f;
            Vector3 dir = target.DrawPos - from; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            r.move = MoveBeak;
            int warn = Warn(r, BeakWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = from; r.moveB = from + dir.normalized * BeakLen;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Lane, r.moveA, r.moveB, BeakHalf, r.moveFire, Gold);
            p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the beak opens*", Gold, 3f);
        }

        void StartInk(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            r.move = MoveInk;
            int warn = Warn(r, InkWarn);
            r.moveFire = Find.TickManager.TicksGame + warn;
            r.moveA = p.DrawPos; r.moveA.y = 0f;
            map.GetComponent<PitLeviathanMap>().Warn(PitLeviathanMark.Ring, r.moveA, r.moveA, InkR, r.moveFire, Ink);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*her mantle darkens*", Ink, 3f);
        }

        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            if (r.move == 0 || now < r.moveFire) return;
            int move = r.move;
            r.move = 0;
            if (move == MoveBeak)
            {
                Vector3 dir = r.moveB - r.moveA; dir.y = 0f;
                float len = dir.magnitude;
                List<Pawn> hit = new List<Pawn>();
                if (len > 0.01f)
                {
                    dir /= len;
                    for (float s = 0f; s <= len; s += 0.5f)
                        foreach (Pawn v in GrottoBull.Victims(map, r.moveA + dir * s, BeakHalf, p)) if (!hit.Contains(v)) hit.Add(v);
                }
                for (int i = 0; i < hit.Count; i++) if (!m.Hit(hit[i].thingIDNumber, now)) GrottoBull.Knock(hit[i], p, DamageDefOf.Bite, 20, 30, 30, 0f);
                MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*CRACK: the beak*", Gold, 3.5f);
                return;
            }
            if (move == MoveInk)
            {
                inkHp[p.thingIDNumber] = Hp(p);
                HediffDef inked = DefDatabase<HediffDef>.GetNamedSilentFail(InkedDef);
                for (int i = 0; i < 16; i++) FleckMaker.ThrowDustPuffThick(r.moveA + Vector3Utility.FromAngleFlat(i * 22.5f) * Rand.Range(1f, InkR), map, 2.4f, new Color(0.12f, 0.08f, 0.2f));
                foreach (Pawn v in GrottoBull.Victims(map, r.moveA, InkR, p))
                {
                    if (!Ours(v) || inked == null) continue;
                    if (Slick(v)) { MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), map, "*the ink runs off them*", Pale, 2.5f); continue; }      // the pearl flower
                    Hediff had = v.health.hediffSet.GetFirstHediffOfDef(inked);
                    if (had != null) v.health.RemoveHediff(had);
                    v.health.AddHediff(inked);
                }
                // she slips away inside the cloud
                for (int t = 0; t < 20; t++)
                {
                    IntVec3 c = (r.moveA + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * InkSlip).ToIntVec3();
                    if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstPawn(map) != null) continue;
                    p.Position = c; p.Notify_Teleported(true, true);
                    break;
                }
                MoteMaker.ThrowText(r.moveA + new Vector3(0f, 0f, 1.8f), map, "*INK: she is gone in it*", Ink, 4f);
            }
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing beak = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(BeakDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                beak = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (beak == null || !GenPlace.TryPlaceThing(beak, at, map, ThingPlaceMode.Near)) beak = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(120, 220));
                Drop(map, at, "Gold", Rand.RangeInclusive(8, 16));
                Drop(map, at, "OS_SeaPearl", Rand.RangeInclusive(2, 4));
            }
            Find.LetterStack.ReceiveLetter("The Hoardmother is dead",
                "She has sunk down over the deepest hole of her garden with her arms spread across the floor round her, and all the arms that curled up out of the garden have gone slack and lie down along it.\n\n"
                + "Inside the webbing of her arms, pressed into the folds, she was carrying the best of her hoard: silver, a little gold, pearls."
                + (beak != null ? " Her beak has come away whole, black and gold, as big as a ship's figurehead and still sharp." : "")
                + "\n\nUnder the pale skin her flesh is white and sweet, like the best of squid, and there is a very great deal of it.",
                LetterDefOf.PositiveEvent, beak != null ? new LookTargets(beak) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
