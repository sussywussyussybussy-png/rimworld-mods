// THE OLD SOAK (Design/PitLeviathans.md, the forty-second natural leviathan; the drowned bathhouse's, 14 Dec). A walrus
// the size of a boat that has soaked all its life in the bathhouse's hottest pool: its hide scalded pink and folded in
// great wrinkles, steam coming off it, two long yellow tusks, a bristling moustache, little bloodshot eyes, and a
// bathhouse towel striped green and white stuck across its back for good. It does not like to be disturbed in its
// bath. Divers call it the Old Soak.
//
//  WHY IT COMES: by itself while divers are in the bathhouse (Drift every check), more while the pools are hot, ten to
//    four (HotDrift); sooner when they take apart the lockers and the slipper baths, the bathers' things (+TakeBuild;
//    PitSalvage); and soonest when they kill the doctor fish, the little fish that nibble the dead skin off its scalds
//    and that it cannot do without (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off), the
//    omen: every pipe in the bathhouse knocks at once, a long run of knocks going away into the dark, and the water in
//    every pool rises a hand's breadth, as if something very big had got into one of them.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE GRATINGS: a diver within GrateReach, three times in five: it bellows, and the steam comes up through every
//      grating round it in rings, the odd rings and then the even ones (and the odd again enraged; burn 5-9, a short
//      stun). Stand in a gap between rings, then step into where the last ones were.
//    - THE BELLY FLOP: a diver within FlopReach, three times in five: it heaves itself up and comes down on the diver
//      (a disc, blunt 12-18, a stun of 45), and the wave of it runs out round where it landed (a ring, blunt 5-8).
//      Enraged, it flops twice, the second a little to one side. Get out from under it, and then not too near.
//    - THE TUSKS: otherwise: it rakes both tusks along the floor at the diver, two lanes side by side (cut 10-15, a
//      stun of 25), and then hooks down the middle between them (a third lane, cut 12-18). Enraged, a second rake
//      after, turned a little. Stand between the tusks, then get out before the hook.
//  SIGNATURE (the framework's): THE PIPES KNOCK, the whole bathhouse's plumbing bursting at once: lanes of scalding
//    water along the floor in a grid round the diver, the rows and then the columns, PipeTurns times (one more at each
//    phase after the first). Stand in a square, and move to the next before the rows come back. At its last stand,
//    the gratings too.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): old soak nabe (its dark meat in a hot pot, bubbling in a black iron pot with
//    tofu, leeks and shiitake, the way the bathhouse's own kitchen made it for the bathers; cooked, a stove too), and for
//    a day its eater is warm through, the way a hot soak leaves you, and throws off a cold (OS_PitOldSoakWarm: immunity
//    gain speed +0.15); old soak sashimi (the dark meat raw, in slices on one of the bath's wave tiles chilled with
//    frost, ginger and soy; raw), a cold plunge after the hot, and for a day its eater is thick-skinned (OS_PitOldSoakHide:
//    pain shock threshold +0.1).
//  SLAIN: its tusks, crossed on a square of the bathhouse's wave tiles with a brass plate, as a plaque
//    (OS_PitOldSoakTusks), and what had sunk to the bottom of its pool: steel 25-40 (the pipes it lay on), cloth 30-60
//    (the towels), silver 30-60 (out of the lockers it had been through).
//
// ErrorOnce 81241679 (the kill, in FishSwim.cs), 81241680 (taken, in PitSalvage), 81241681 (its moves); 81241682 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class OldSoak : PitLeviathan
    {
        public override string Key { get { return "OldSoak"; } }
        public override string Biome { get { return "Bath"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Old Soak"; } }
        public override string BroodCall { get { return "bellows from the hot pool, and every pipe in the bathhouse knocks back"; } }

        public const string FishDef = "Fish_Pit_OldSoak", TusksDef = "OS_PitOldSoakTusks", KinFish = "Fish_Pit_DoctorFish";
        public const float OmenBuild = 6f, Drift = 0.006f, HotDrift = 0.012f, TakeBuild = 1f, KinBuild = 0.5f;
        public const float Reach = 40f, GrateReach = 11f, GrateStep = 2.6f, GrateWidth = 1.3f;
        public const float FlopReach = 22f, FlopR = 3.4f, WaveIn = 3.6f, WaveOut = 6.2f, FlopSide = 5f;
        public const float TuskHalf = 0.9f, TuskApart = 2.6f, TuskLen = 20f, HookHalf = 1.0f, RakeTurn = 25f;
        public const float PipeGap = 3.4f, PipeHalf = 0.8f, PipeLen = 30f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int GrateWarn = 90, GrateRings = 5, GrateBeat = 34;
        public const int FlopWarn = 110, WaveLag = 22, SecondFlop = 50;
        public const int TuskWarn = 90, HookLag = 26, SecondRake = 44;
        public const int SigWarn = 140, PipeLanes = 9, PipeTurns = 4, PipeBeat = 40;
        static readonly Color Steam = new Color(0.92f, 0.95f, 0.95f), Hide = new Color(0.85f, 0.5f, 0.45f), Tusk = new Color(0.93f, 0.87f, 0.65f), Tile = new Color(0.3f, 0.65f, 0.5f), Scald = new Color(0.95f, 0.45f, 0.4f);

        static bool InTheBath(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Bath";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("OldSoak");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Steam, 3f);
        }

        // From CompPitSalvage: a locker or a slipper bath taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheBath(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "Locker" && defName != "BathLockers" && defName != "SlipperBath") return;
            Add(map, at, TakeBuild, "*a pipe knocks*");
        }

        // From FishPawn.Kill: a doctor fish, the ones that nibble its scalds, killed in the bathhouse.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheBath(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something in the hot pool stirs*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 10 && h < 16 ? HotDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*knock*", Steam, 2.5f);
                Messages.Message("Every pipe in the drowned bathhouse has knocked at once, a long run of knocks going away into the dark, and the water in every pool has risen a hand's breadth, all together, as if something very big had got into one of them. The doctor fish have gone. Something in the bathhouse has been disturbed in its bath.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Old Soak gets out again" : "The Old Soak",
                    (r.scarred
                        ? "It is the Old Soak again, out of its pool and steaming, with your divers' marks on it among the old scalds, in a worse temper than before. Somebody has been in the lockers.\n\n"
                        : "It heaves itself up out of the hottest pool in a sheet of water and comes across the tiles at you: a walrus the size of a boat, its hide scalded pink and folded in great wrinkles, steam pouring off it, two long yellow tusks, a bristling moustache and little bloodshot eyes. A bathhouse towel, striped green and white, is stuck across its back as if it had always been there. It does not like to be disturbed in its bath. Divers will call it the Old Soak.\n\n")
                    + "Near, it bellows, and the steam comes up through the gratings round it in rings, the odd ones and then the even: stand in a gap, then step into where the last ones were. Further off, it heaves itself up and comes down on you, and the wave runs out round where it lands: get out from under it, and not too near. And far off, it rakes both tusks along the floor at you and then hooks down the middle: stand between the tusks, then get out before the hook.\n\n"
                    + "When it has had enough, the pipes knock: scalding water bursts along the floor in rows and then in columns: stand in a square, and move.\n\n"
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

        // THE PIPES KNOCK: a grid of scalding lanes round the diver, the rows and then the columns
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            Vector3 ax = new Vector3(1f, 0f, 0f), az = new Vector3(0f, 0f, 1f);
            int turns = PipeTurns + Mathf.Max(0, phase - 1);
            int last = SigWarn;
            for (int t = 0; t < turns; t++)
            {
                int when = SigWarn + t * PipeBeat;
                Vector3 along = (t % 2 == 0) ? ax : az, across = (t % 2 == 0) ? az : ax;
                float shift = ((t / 2) % 2 == 0) ? 0f : PipeGap / 2f;
                for (int i = 0; i < PipeLanes; i++)
                {
                    Vector3 mid = c + across * ((i - (PipeLanes - 1) / 2f) * PipeGap + shift);
                    m.Blow(PitLeviathanMark.Lane, p, mid - along * (PipeLen / 2f), mid + along * (PipeLen / 2f), PipeHalf, 0f, when, DamageDefOf.Burn, 6, 10, 25, 0f, (t % 2 == 0) ? Scald : Steam, null);
                }
                last = when;
            }
            if (phase >= 3) last = Mathf.Max(last, Gratings(m, p, last + 30, 2));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the pipes knock*", Tile, 3.5f);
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
                    Messages.Message("The Old Soak has gone back down into its pool, and the steam has closed over it. The pipes are quiet. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= GrateReach && Rand.Chance(0.6f)) StartGratings(map, r);
                else if (dist <= FlopReach && Rand.Chance(0.6f)) StartFlop(map, r, target);
                else StartTusks(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Old Soak's moves: " + e, 81241681); }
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

        // the gratings: rings of steam round it, the odd rings and then the even, and the odd again
        static int Gratings(PitLeviathanMap m, Pawn p, int warn, int passes)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int pass = 0; pass < passes; pass++)
            {
                int when = warn + pass * GrateBeat;
                for (int k = pass % 2; k < GrateRings; k += 2)
                {
                    float outer = 2.2f + k * GrateStep + GrateWidth;
                    m.Blow(PitLeviathanMark.Ring, p, me, me, outer, outer - GrateWidth, when, DamageDefOf.Burn, 5, 9, 15, 0f, pass % 2 == 0 ? Steam : Scald, null);
                }
                last = when;
            }
            return last;
        }

        void StartGratings(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int last = Gratings(map.GetComponent<PitLeviathanMap>(), p, Warn(r, GrateWarn), Enraged(r) ? 3 : 2);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*BELLOW*", Steam, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        static void Flop1(PitLeviathanMap m, Pawn p, Vector3 at, int when)
        {
            m.Blow(PitLeviathanMark.Disc, p, at, at, FlopR, 0f, when, DamageDefOf.Blunt, 12, 18, 45, 0f, Hide, null);
            m.Blow(PitLeviathanMark.Ring, p, at, at, WaveOut, WaveIn, when + WaveLag, DamageDefOf.Blunt, 5, 8, 20, 0f, Tile, null);
        }

        // the belly flop: down on the diver, and the wave of it; enraged, again to one side
        void StartFlop(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, FlopWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            Flop1(m, p, c, warn);
            int last = warn + WaveLag;
            if (Enraged(r))
            {
                Vector3 along = Toward(p, c);
                Vector3 side = new Vector3(along.z, 0f, -along.x) * (Rand.Chance(0.5f) ? FlopSide : -FlopSide);
                Flop1(m, p, c + side, warn + SecondFlop);
                last = warn + SecondFlop + WaveLag;
            }
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*heave*", Hide, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        static int Rake(PitLeviathanMap m, Pawn p, Vector3 to, float turn, int when)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 along = Vector3Utility.FromAngleFlat(Toward(p, to).AngleFlat() + turn);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            for (int s = -1; s <= 1; s += 2)
                m.Blow(PitLeviathanMark.Lane, p, me + across * (s * TuskApart), me + across * (s * TuskApart) + along * TuskLen, TuskHalf, 0f, when, DamageDefOf.Cut, 10, 15, 25, 0f, Tusk, null);
            m.Blow(PitLeviathanMark.Lane, p, me, me + along * TuskLen, HookHalf, 0f, when + HookLag, DamageDefOf.Cut, 12, 18, 30, 0f, Scald, null);
            return when + HookLag;
        }

        // the tusks: both raked along the floor, then the hook down the middle; enraged, a second rake turned a little
        void StartTusks(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, TuskWarn);
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Rake(m, p, c, 0f, warn);
            if (Enraged(r)) last = Rake(m, p, c, Rand.Chance(0.5f) ? RakeTurn : -RakeTurn, warn + SecondRake);
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the tusks come down*", Tusk, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing tusks = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TusksDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                tusks = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (tusks == null || !GenPlace.TryPlaceThing(tusks, at, map, ThingPlaceMode.Near)) tusks = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(25, 40));
                Drop(map, at, "Cloth", Rand.RangeInclusive(30, 60));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 60));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Steam, 3f);
            Find.LetterStack.ReceiveLetter("The Old Soak has had its last bath",
                "It settles on the tiles with a long sigh that goes on and on, like a bath running out, and the steam coming off it thins, and stops. One by one the pipes in the bathhouse stop knocking. After a while the doctor fish come back out of the gratings and gather on its scalds, the way they always have, as if it were only asleep.\n\n"
                + "At the bottom of its pool was what had sunk there over the years: lengths of the old pipes it lay on, sodden towels by the dozen, and coins out of every locker in the place."
                + (tusks != null ? " Your divers have taken its tusks and crossed them on a square of the bathhouse's wave tiles, with a brass plate, as a plaque." : "")
                + "\n\nIts dark meat is fit for a hot pot, bubbling in an iron pot the way the bathhouse's kitchen made it; or raw, in slices on a cold tile.",
                LetterDefOf.PositiveEvent, tusks != null ? new LookTargets(tusks) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
