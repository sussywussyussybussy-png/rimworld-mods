// OLD BOGEY (Design/PitLeviathans.md, the fifty-fourth natural leviathan; the drowned nursery's, 14 Dec). The thing
// under the bed. A frogfish the size of a cart, grey and loose-skinned and lumpy as an old blanket, that lies flat under
// the great cradle at the end of the nursery with only its eyes showing, and dangles over the cradle's edge, on a long
// stalk off its forehead, a lure that glows soft and orange like a nightlight. The bogey frogfish that come out from
// under the cradles at night are its brood. Frogfish strike faster than anything else in the sea: the mouth opens and
// the water goes in, and whatever was in front of it with it, in a sixth of a blink.
//
//  WHY IT COMES: by itself while divers are in the nursery (Drift every check), much more at night (NightDrift, eight in
//    the evening to five in the morning), when the lights are out; but not while the nursemaid is on the layer and up at
//    night (she is humming, and it will not wake); sooner when divers lift a blanket out of a cradle (+BlanketBuild;
//    PitNursery.Blanket), because it wants its blanket back; sooner when they take apart a cradle, the toy chest, the
//    rocking chair, the nursery fire, the clothes horse or the tin bath (+TakeBuild; PitSalvage); soonest when they
//    kill a bogey frogfish, one of its brood (+KinBuild; FishSwim.cs). And a lullaby sung at a cradle (PitNursery.
//    Lullaby) puts it back down a little (-LullabyCalm), while it sleeps. At OmenBuild (two less once it has been driven
//    off), the omen: every cradle in the room stops rocking at once, and in the silence, from under the great cradle at
//    the far end, something breathes out, long and slow.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE GULP: a diver within GulpReach, not in the light, three times in five: it strikes, lanes straight from its
//      mouth out past the diver, GulpStrikes of them one after another, each aimed a little to one side of the last
//      (blunt 10-15, a stun of 40); enraged, more. Step off each line as it comes. It will not gulp at a diver in the
//      light of a nightlight (within four cells of a living nightlight oyster, or carrying a nightlight shell;
//      PitNursery.Lit): the thing under the bed is afraid of the light, and it swings its lure at them instead.
//    - THE LURE: a diver within LureReach, three times in five (and always a lit diver in gulping reach): its
//      nightlight lure swings out on its stalk, a beam from it sweeping back and forth across the diver, LureSwings
//      times (burn 6-10, a stun of 20); enraged, once more. Get in close under the stalk, or out past the end of it.
//    - THE MOBILE: otherwise: over the diver the nursery's mobiles start to turn, and the wooden fish on them come
//      down in a turning spiral of four arms, out from the diver and round (blunt 7-11, a stun of 30); enraged, six
//      arms. Walk round with the gap between two arms, outward.
//  SIGNATURE (the framework's): LIGHTS OUT: the whole nursery goes dark round the diver but for one nightlight a few
//    steps off (a great ring of dark, everything out from the light; blunt 10-15, a stun of 50), and then it gulps the
//    light (a disc on the nightlight). From the second phase, lights out twice, the second light somewhere else; at
//    its last stand, the mobile after. Run to the light, then out of it.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked). A lullaby sung
//    while it is up does not put it to sleep (PitNursery.Lullaby leaves it out); it only makes it blink, drowsy, and
//    holds its next move off a little (Drowse).
//  ITS DISHES (PitLeviathanDishes.cs): old bogey kawa (its loose grey skin, raw, sliced thin as paper and dressed with
//    ponzu and grated daikon; raw), and for a day nothing in the dark frightens its eater (OS_PitOldBogeyNerve: mental
//    break threshold -0.06); old bogey anko nabe (its liver, steamed and then melted into a hotpot of its own flesh
//    with leeks and tofu, the way the frogfish's cousin the monkfish is eaten in winter; cooked, a stove too), and for a
//    day its eater sleeps like a child in a cradle (OS_PitOldBogeySleep: rest rate +25%).
//  SLAIN: its lure, on its stalk, still glowing soft and orange (OS_PitOldBogeyLure, a nightlight, a glower), and what
//    it kept under the great cradle: cloth 40-70 (blankets, every blanket from every cradle, gone grey), wood 30-50
//    (cradle rockers, gnawed), silver 30-60 and gold 4-10 (christening spoons, rattles, lockets), and three drowned
//    blankets (PitNursery.BlanketDef).
//
// ErrorOnce 81241781 (the blanket, in PitNursery), 81241782 (the kill, in FishSwim.cs), 81241783 (taken, in
// PitSalvage), 81241784 (its moves), 81241785 (the lullaby, in PitNursery); 81241786 its dishes. Not tested in the
// game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class OldBogey : PitLeviathan
    {
        public override string Key { get { return "OldBogey"; } }
        public override string Biome { get { return "Nursery"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "Old Bogey"; } }
        public override string BroodCall { get { return "clicks, low, from deep in its throat, and the bogey frogfish come out from under every cradle in the room at once"; } }

        public const string FishDef = "Fish_Pit_OldBogey", HeadDef = "OS_PitOldBogeyLure", KinFish = "Fish_Pit_BogeyShark";
        public const float OmenBuild = 6f, Drift = 0.004f, NightDrift = 0.01f, BlanketBuild = 2f, TakeBuild = 1f, KinBuild = 0.6f, LullabyCalm = 1f;
        public const float Reach = 40f, GulpReach = 12f, GulpLen = 18f, GulpHalf = 1.3f, GulpTurn = 22f;
        public const float LureReach = 22f, LureLen = 20f, LureNear = 3f, LureHalf = 1f, LureArc = 50f, LureStep = 10f;
        public const float MobileR = 1.1f, MobileGrow = 0.75f, MobileSpin = 17f;
        public const float DarkSafe = 2.6f, DarkOut = 16f, LightOff = 5f;
        public const int MoveGap = 500, MoveGapEnraged = 330;
        public const int GulpWarn = 60, GulpStrikes = 3, GulpStrikesEnraged = 5, GulpBeat = 26;
        public const int LureWarn = 70, LureSwings = 2, LureSwingsEnraged = 3, LureBeat = 7;
        public const int MobileWarn = 80, MobileSteps = 14, MobileBeat = 7;
        public const int SigWarn = 150, GulpLightBeat = 45, Drowse = 360;
        static readonly Color Night = new Color(0.55f, 0.5f, 0.65f), Lure = new Color(1f, 0.7f, 0.35f), Wood = new Color(0.8f, 0.6f, 0.4f), Dark = new Color(0.1f, 0.08f, 0.16f);

        static bool InTheNursery(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Nursery";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("OldBogey");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build = Mathf.Max(0f, r.build + add);
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, add < 0f ? Lure : Night, 3f);
        }

        // From PitNursery.Blanket: a blanket lifted out of a cradle. It wants it back.
        public static void BlanketTaken(Map map, IntVec3 at)
        {
            if (!InTheNursery(map)) return;
            Add(map, at, BlanketBuild, "*something under the big cradle shifts*");
        }

        // From PitNursery.Lullaby: a lullaby sung at a cradle. Asleep, it settles; up, it only blinks.
        public static void Lullaby(Map map, IntVec3 at)
        {
            if (!InTheNursery(map)) return;
            PitLeviathanRecord r = PitLeviathans.Rec("OldBogey");
            if (r == null || r.slain > 0) return;
            if (r.state == PitLeviathanRecord.Asleep) { Add(map, at, -LullabyCalm, "*something under the big cradle sighs*"); return; }
            Pawn p = r.pawn;
            if (p == null || !p.Spawned || p.Dead) return;
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(120, null, false, false, false);
            r.nextMove = Mathf.Max(r.nextMove, Find.TickManager.TicksGame + Drowse);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.5f), map, "*it blinks, drowsy*", Lure, 3f);
        }

        public static bool IsIt(FishPawn f) { return f != null && f.Fish != null && f.Fish.defName == FishDef; }

        // From CompPitSalvage: anything of the nursery's taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheNursery(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "Cradle" || defName == "ToyChest" || defName == "RockingChair" || defName == "NurseryFire" || defName == "ClothesHorse" || defName == "TinBath")
                Add(map, at, TakeBuild, "*a cradle at the far end rocks, once*");
        }

        // From FishPawn.Kill: a bogey frogfish, one of its brood, killed in the nursery.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheNursery(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something breathes out, under the floor*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    bool night = h >= 20 || h < 5;
                    if (!night) r.build += Drift;
                    else if (PitNursery.Nursemaid(map) == null) r.build += Drift + NightDrift;     // she is humming, and it will not wake
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*every cradle stops*", Night, 2.5f);
                Messages.Message("Every cradle in the drowned nursery has stopped rocking at once, all of them, in the middle of a swing. And in the silence, from under the great cradle at the far end of the room, something has breathed out, long and slow, the way a child does who is only pretending to be asleep.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "Old Bogey returns" : "Old Bogey",
                    (r.scarred
                        ? "Old Bogey has come out from under the great cradle again, its loose grey skin hanging in new folds where your divers cut it, and its lure lit and swinging.\n\n"
                        : "Out from under the great cradle at the end of the nursery, where it has been lying flat all along with only its eyes showing, has come a frogfish the size of a cart: grey and loose-skinned and lumpy as an old blanket, walking on its fins like hands, and swinging over its own head, on a long stalk off its forehead, a lure that glows soft and orange like a nightlight. The bogey frogfish are its brood. It is the thing under the bed. Divers will call it Old Bogey.\n\n")
                    + "Near, it gulps: lanes straight out from its mouth past you, one after another, each a little to one side: step off each line as it comes. But it will not gulp at a diver in the light of a nightlight, a nightlight oyster near or a nightlight shell carried; it swings its lure at them instead. Further off, its lure swings out on its stalk, a beam sweeping back and forth across you: get in close under the stalk, or out past the end. Far off, the wooden fish come down off the mobiles in a turning spiral: walk round with the gap, outward.\n\n"
                    + "When it puts the lights out, the whole room goes dark round you but for one nightlight a few steps off, and then it gulps the light: run to the light, then out of it.\n\n"
                    + "A lullaby will not put it to sleep now, only make it blink. It has come for its blankets.",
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

        // LIGHTS OUT: dark everywhere round the diver but one nightlight; then the gulp comes down on the light
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            float a = Rand.Range(0f, 360f);
            int last = LightsOut(m, p, c + Vector3Utility.FromAngleFlat(a) * LightOff, SigWarn);
            if (phase >= 2) last = LightsOut(m, p, c + Vector3Utility.FromAngleFlat(a + Rand.Range(120f, 240f)) * LightOff, last + 30);
            if (phase >= 3) last = Mathf.Max(last, Mobile(m, p, c, last + 30, 4));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*lights out*", Lure, 3.5f);
        }

        static int LightsOut(PitLeviathanMap m, Pawn p, Vector3 light, int warn)
        {
            m.Blow(PitLeviathanMark.Ring, p, light, light, DarkOut, DarkSafe, warn, DamageDefOf.Blunt, 10, 15, 50, 0f, Dark, null);
            m.Blow(PitLeviathanMark.Disc, p, light, light, DarkSafe + 0.4f, 0f, warn + GulpLightBeat, DamageDefOf.Bite, 12, 18, 50, 0f, Lure, null);
            return warn + GulpLightBeat;
        }

        // the gulp: lanes from its mouth out past the diver, each struck a little to one side of the last
        void StartGulp(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            int strikes = Enraged(r) ? GulpStrikesEnraged : GulpStrikes;
            int warn = Warn(r, GulpWarn);
            int last = warn;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            float turn = Rand.Chance(0.5f) ? GulpTurn : -GulpTurn;
            for (int k = 0; k < strikes; k++)
            {
                float a = a0 + (k == 0 ? 0f : turn * ((k + 1) / 2) * (k % 2 == 1 ? 1f : -1f));
                Vector3 d = Vector3Utility.FromAngleFlat(a);
                int when = warn + k * GulpBeat;
                m.Blow(PitLeviathanMark.Lane, p, me + d * 1f, me + d * GulpLen, GulpHalf, 0f, when, DamageDefOf.Bite, 10, 15, 40, 0f, Night, null);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*its mouth opens*", Night, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the lure: a beam off the stalk, from LureNear out to LureLen, swung back and forth across the diver
        void StartLure(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            int swings = Enraged(r) ? LureSwingsEnraged : LureSwings;
            int warn = Warn(r, LureWarn);
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            float dir = Rand.Chance(0.5f) ? 1f : -1f;
            int steps = Mathf.RoundToInt(LureArc * 2f / LureStep);
            int last = warn, n = 0;
            for (int s = 0; s < swings; s++)
            {
                for (int k = 0; k <= steps; k++)
                {
                    if (s > 0 && k == 0) continue;                        // the turn at the end of a swing is the same beam
                    float t = -LureArc + k * LureStep;
                    float a = a0 + dir * (s % 2 == 0 ? t : -t);
                    Vector3 d = Vector3Utility.FromAngleFlat(a);
                    int when = warn + n * LureBeat;
                    m.Blow(PitLeviathanMark.Lane, p, me + d * LureNear, me + d * LureLen, LureHalf, 0f, when, DamageDefOf.Burn, 6, 10, 20, 0f, Lure, null);
                    last = when; n++;
                }
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the lure swings*", Lure, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the mobile: wooden fish down in a turning spiral, out from the diver and round
        static int Mobile(PitLeviathanMap m, Pawn p, Vector3 c, int warn, int arms)
        {
            float a0 = Rand.Range(0f, 360f);
            float spin = Rand.Chance(0.5f) ? MobileSpin : -MobileSpin;
            int last = warn;
            for (int k = 0; k < MobileSteps; k++)
            {
                int when = warn + k * MobileBeat;
                for (int i = 0; i < arms; i++)
                {
                    Vector3 at = c + Vector3Utility.FromAngleFlat(a0 + k * spin + i * 360f / arms) * (0.8f + k * MobileGrow);
                    m.Blow(PitLeviathanMark.Disc, p, at, at, MobileR, 0f, when, DamageDefOf.Blunt, 7, 11, 30, 0f, Wood, null);
                }
                last = when;
            }
            return last;
        }

        void StartMobile(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Mobile(m, p, c, Warn(r, MobileWarn), Enraged(r) ? 6 : 4);
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the mobiles turn*", Wood, 3f);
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
                Drop(map, at, "Cloth", Rand.RangeInclusive(40, 70));
                Drop(map, at, "WoodLog", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 60));
                Drop(map, at, "Gold", Rand.RangeInclusive(4, 10));
                Drop(map, at, PitNursery.BlanketDef, 3);
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the cradles rock*", Lure, 3f);
            Find.LetterStack.ReceiveLetter("Old Bogey has fallen",
                "It has gone down flat on the floorboards like a dropped blanket, and its lure has sunk slowly down on its stalk until it lies on the floor, still glowing. And all down the room, one after another, the cradles have started rocking again, gently, as if nothing had happened.\n\n"
                + "Under the great cradle, where it lay, your divers found what it kept: blankets, every blanket from every cradle gone grey in a heap, cradle rockers gnawed down to the grain, and christening spoons and rattles and lockets, silver and gold, a little of everything anyone ever left by a child's bed."
                + (head != null ? " They have cut its lure free on its stalk to bring home. It goes on glowing, soft and orange, like a nightlight." : "")
                + "\n\nEat its skin raw and nothing in the dark will frighten you for a day; eat its liver in a hotpot and you will sleep like a child in a cradle.",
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
                    Messages.Message("Old Bogey has crawled back under the great cradle and gone flat, only its eyes showing, and its lure has gone out. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                bool lit = PitNursery.Lit(target, map);
                if (dist <= GulpReach && lit) StartLure(map, r, target);              // afraid of the light: no gulp at a lit diver
                else if (dist <= GulpReach && Rand.Chance(0.6f)) StartGulp(map, r, target);
                else if (dist <= LureReach && Rand.Chance(0.6f)) StartLure(map, r, target);
                else StartMobile(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Bogey's moves: " + e, 81241784); }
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
