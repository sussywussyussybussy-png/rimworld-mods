// THE GLAZIER (Design/PitLeviathans.md, the fiftieth natural leviathan; the glass garden's, 14 Dec). A glass octopus,
// the Vitreledonella of the deep water grown as big as one of the garden's petal beds: so clear that the diver sees
// the glass sand through her, and all there is of her to see is what cannot be made clear, her two long eyes standing
// up off her head like the panes of a lantern, the dark spindle of her gut in the middle of her, and the silver threads
// of her nerves between them. She keeps the garden. Her eight arms are always busy with it, setting flowers back on
// their stems, wiping the bell jars, turning the chimes, and every flower she touches lights up in its cup. The petal
// angels that hover over the beds are her bees.
//
//  WHY SHE COMES: by herself while divers are in the garden (Drift every check), more at lamp-lighting, six to nine in
//    the evening, when the lights in the flowers come up (LampDrift); sooner when divers take apart her flowers, the
//    bell jars, the chimes, the skeps, the watering cans, the birdbaths, the glassblower's benches or any of the glass
//    gourds, reeds, seedheads or toadstools (+TakeBuild; PitSalvage); soonest when they kill a petal angel, one of her
//    bees (+KinBuild; FishSwim.cs). At OmenBuild (two less once she has been driven off), the omen: every glass flower in
//    the garden goes dark at once, the chimes all ring together with no water moving, and the lights come back on one
//    bed at a time, round the garden like the hand of a clock.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE SHATTER: a diver within ShatterReach, three times in five: she claps a pane of glass between two arms and it
//      bursts, and shards fly out from her in a fan of ShatterLanes lanes all round (cut 7-11, a stun of 30), and a beat
//      later a second burst turned half a lane; enraged, ShatterLanesEnraged lanes. Stand in a gap, then step sideways
//      into the next.
//    - THE PANES: a diver within PanesReach, three times in five: she glazes the water round the diver, the long bars
//      across first and then the bars along, a grid like the glasshouse roofs (cut 6-10, a stun of 40); enraged, the
//      bars across again after. Stand in the middle of a pane.
//    - THE BLOOM: otherwise: the glass flowers near the diver open at once, a disc on each cup and a beat later a ring
//      of petals going out from it (burn 7-11, a stun of 40); where the garden has too few flowers near, she sets false
//      ones of her own round the diver. Step off the flower, then stay off its petals.
//  SIGNATURE (the framework's): THE KILN: the heat of the glassblower's furnace comes down on the diver in a spiral of
//    discs winding in, KilnArms arms of them (burn 9-14, a stun of 40); from the second phase another arm; at her last
//    stand, the panes after. Keep moving round the spiral the way it winds.
//    She fights to the end (provoked as she comes; the framework will not let her leave once provoked).
//  HER DISHES (PitLeviathanDishes.cs): glazed glazier (her arms grilled and brushed with tare again and again until the
//    lacquer is as hard and clear as her garden's glass; cooked, a stove too), and for a day its eater sees as clearly
//    as through her (OS_PitGlazierClear: sight +0.1); glazier sashimi (her arms sliced raw and laid on a sheet of the
//    garden's glass with yuzu and a few drops of the lights' oil, so clear you can only see it by the glint; raw), and
//    for a day its eater has the glassblower's hands (OS_PitGlazierHands: manipulation +0.08).
//  SLAIN: her lantern eyes, set in a bell jar (OS_PitGlazierHead), and what she was tending: glass 60-100 (OS_PitGlass),
//    silver 30-50 (the cups the lights stood in), steel 30-50 (the glasshouse frames) and gold 6-12 (the gilt off the
//    finest flowers).
//
// ErrorOnce 81241747 (the kill, in FishSwim.cs), 81241748 (taken, in PitSalvage), 81241749 (her moves); 81241750 her
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Glazier : PitLeviathan
    {
        public override string Key { get { return "Glazier"; } }
        public override string Biome { get { return "GlassGarden"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Glazier"; } }
        public override string BroodCall { get { return "rings every chime in the garden at once, and the petal angels come down off the beds to her"; } }

        public const string FishDef = "Fish_Pit_Glazier", HeadDef = "OS_PitGlazierHead", KinFish = "Fish_Pit_PetalAngel";
        public const float OmenBuild = 6f, Drift = 0.006f, LampDrift = 0.01f, TakeBuild = 1f, KinBuild = 0.5f;
        public const float Reach = 42f, ShatterReach = 12f, ShatterLen = 17f, ShatterHalf = 0.9f;
        public const float PanesReach = 26f, PaneGap = 4.2f, BarHalf = 0.7f, BarLen = 15f;
        public const float BloomNear = 10f, BloomR = 1.4f, PetalR = 3.6f, PetalW = 1.1f;
        public const float KilnR = 1.5f, KilnOut = 13f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int ShatterWarn = 70, ShatterLanes = 8, ShatterLanesEnraged = 12, ShatterRest = 26;
        public const int PanesWarn = 110, PanesN = 3, PanesRest = 36;
        public const int BloomWarn = 100, BloomMax = 7, BloomMin = 4, PetalAfter = 22;
        public const int SigWarn = 140, KilnArms = 2, KilnSteps = 10, KilnBeat = 9;
        static readonly Color Clear = new Color(0.78f, 0.95f, 1f), Lamp = new Color(1f, 0.9f, 0.55f), Nerve = new Color(0.85f, 0.85f, 0.95f), Ember = new Color(1f, 0.55f, 0.25f);

        static bool InTheGarden(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "GlassGarden";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Glazier");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Clear, 3f);
        }

        // From CompPitSalvage: anything of the garden's glass taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheGarden(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "GlassFlower" || defName == "GlassCloche" || defName == "GlassChimes" || defName == "GlassSkep" || defName == "GlassWateringCan" || defName == "GlassBirdbath" || defName == "GlassblowerBench"
                || defName == "GlassGourds" || defName == "GlassReeds" || defName == "GlassSeedheads" || defName == "GlassToadstools")
                Add(map, at, TakeBuild, "*every chime rings*");
        }

        // From FishPawn.Kill: a petal angel, one of her bees, killed in the garden.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheGarden(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a bed of flowers goes dark*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 18 && h < 21 ? LampDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*every chime at once*", Clear, 2.5f);
                Messages.Message("Every glass flower in the garden has gone dark at once, and all the chimes have rung together with no water moving, and now the lights are coming back on one bed at a time, round the garden like the hand of a clock.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Glazier returns" : "The Glazier",
                    (r.scarred
                        ? "The Glazier has come back across the beds, and the marks your divers left on her show in her as cracks show in a pane, white lines in nothing, and every flower she passes lights up and then goes out again behind her.\n\n"
                        : "The light came back on to the last bed and there was something standing in it that the light went through. It is an octopus, a glass one, as big as one of the petal beds, so clear that your divers can see the sand through her; all there is of her to see is what cannot be made clear, two long eyes standing up off her head like the panes of a lantern, the dark spindle of her gut in the middle of her, and the silver threads of her nerves between. Her arms are full of flowers. The petal angels are her bees. Divers will call her the Glazier.\n\n")
                    + "Near, she claps a pane between two arms and it bursts, and shards fly out from her all round in lanes, twice: stand in a gap, then step into the next. Further off, she glazes the water round you, the bars across and then the bars along: stand in the middle of a pane. Far off, the glass flowers round you open all at once, a cup of light and then its petals going out: step off the flower and stay off its petals.\n\n"
                    + "When she fires her kiln, the heat comes down on you in a spiral winding in: keep moving round it the way it winds.\n\n"
                    + "She has not come to be driven off. She has spent a very long time on this garden.",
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

        // THE KILN: spiral arms of discs winding in to the diver; another arm; the panes after
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            int arms = KilnArms + (phase >= 2 ? 1 : 0);
            float a0 = Rand.Range(0f, 360f);
            int last = SigWarn;
            for (int a = 0; a < arms; a++)
                for (int k = 0; k < KilnSteps; k++)
                {
                    float t = k / (float)(KilnSteps - 1);
                    float ang = a0 + a * 360f / arms + t * 300f;
                    Vector3 at = c + Vector3Utility.FromAngleFlat(ang) * (KilnOut * (1f - t) + 0.5f);
                    int when = SigWarn + k * KilnBeat;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, KilnR, 0f, when, DamageDefOf.Burn, 9, 14, 40, 0f, k % 2 == 0 ? Ember : Lamp, null);
                    last = Mathf.Max(last, when);
                }
            if (phase >= 3) last = Mathf.Max(last, Panes(m, p, c, last + 30, 2));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the kiln*", Ember, 3.5f);
        }

        // the shatter: a fan of shard lanes out from her all round, then a second turned half a lane
        void StartShatter(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            int n = Enraged(r) ? ShatterLanesEnraged : ShatterLanes;
            int warn = Warn(r, ShatterWarn);
            int last = warn;
            for (int w = 0; w < 2; w++)
            {
                int when = warn + w * ShatterRest;
                float off = (w == 0 ? 0.5f : 0f) * 360f / n;      // the first burst leaves a gap on the diver; the second closes it
                for (int k = 0; k < n; k++)
                {
                    Vector3 dir = Vector3Utility.FromAngleFlat(a0 + off + k * 360f / n);
                    m.Blow(PitLeviathanMark.Lane, p, me + dir * 1.5f, me + dir * ShatterLen, ShatterHalf, 0f, when, DamageDefOf.Cut, 7, 11, 30, 0f, w == 0 ? Clear : Nerve, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*a pane bursts*", Clear, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the panes: long bars across the diver, then bars along, a grid like a glasshouse roof
        static int Panes(PitLeviathanMap m, Pawn p, Vector3 c, int warn, int waves)
        {
            Vector3 along = Toward(p, c);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            int last = warn;
            for (int w = 0; w < waves; w++)
            {
                int when = warn + w * PanesRest;
                Vector3 bar = (w & 1) == 0 ? across : along, step = (w & 1) == 0 ? along : across;
                for (int i = -PanesN; i <= PanesN; i++)
                {
                    Vector3 o = c + step * ((i + 0.5f) * PaneGap);       // the diver stands in the middle of a pane
                    m.Blow(PitLeviathanMark.Lane, p, o - bar * BarLen, o + bar * BarLen, BarHalf, 0f, when, DamageDefOf.Cut, 6, 10, 40, 0f, (w & 1) == 0 ? Clear : Nerve, null);
                }
                last = when;
            }
            return last;
        }

        void StartPanes(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Panes(m, p, c, Warn(r, PanesWarn), Enraged(r) ? 3 : 2);
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*she glazes the water*", Nerve, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the bloom: the glass flowers near the diver open, a cup and then a ring of petals; false flowers where too few
        void StartBloom(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            List<Vector3> cups = new List<Vector3>();
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_GlassFlower");
            if (fd != null)
            {
                List<Thing> all = map.listerThings.ThingsOfDef(fd);
                for (int i = 0; i < all.Count && cups.Count < BloomMax; i++)
                {
                    Vector3 at = all[i].Position.ToVector3Shifted(); at.y = 0f;
                    if ((at - c).sqrMagnitude <= BloomNear * BloomNear) cups.Add(at);
                }
            }
            float a0 = Rand.Range(0f, 360f);
            for (int k = 0; cups.Count < BloomMin; k++)
                cups.Add(c + Vector3Utility.FromAngleFlat(a0 + k * 360f / BloomMin) * Rand.Range(2.5f, 5f));
            int warn = Warn(r, BloomWarn);
            int last = warn;
            for (int i = 0; i < cups.Count; i++)
            {
                int when = warn + (i % 3) * 8;
                m.Blow(PitLeviathanMark.Disc, p, cups[i], cups[i], BloomR, 0f, when, DamageDefOf.Burn, 7, 11, 40, 0f, Lamp, null);
                m.Blow(PitLeviathanMark.Ring, p, cups[i], cups[i], PetalR, PetalR - PetalW, when + PetalAfter, DamageDefOf.Burn, 7, 11, 40, 0f, Clear, null);
                last = Mathf.Max(last, when + PetalAfter);
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the flowers open*", Lamp, 3f);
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
                Drop(map, at, "OS_PitGlass", Rand.RangeInclusive(60, 100));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(6, 12));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the chimes, softly*", Clear, 3f);
            Find.LetterStack.ReceiveLetter("The Glazier is still",
                "She settles across the bed she came out of, and her arms let go of the flowers they were holding, and the flowers stand where she left them. All the lights in the garden stay on. Her gut and her eyes and the silver of her nerves are all there is to see of her on the sand.\n\n"
                + "Where she lay was what she tended with: glass, the silver cups the lights stood in, the steel of the fallen glasshouse frames, the gilt off the finest flowers."
                + (head != null ? " Your divers have set her two lantern eyes under one of the garden's bell jars." : "")
                + "\n\nGlaze her arms and grill them and you will see as clearly as through her; slice her raw and lay her on glass and you will have the glassblower's hands.",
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
                    Messages.Message("The Glazier has gone back into her beds, and the flowers she passed have stayed lit behind her. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= ShatterReach && Rand.Chance(0.6f)) StartShatter(map, r, target);
                else if (dist <= PanesReach && Rand.Chance(0.6f)) StartPanes(map, r, target);
                else StartBloom(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Glazier's moves: " + e, 81241749); }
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
