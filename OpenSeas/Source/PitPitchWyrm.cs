// THE PITCH WYRM (Design/PitLeviathans.md, the sixteenth leviathan; the tar pits', 14 Dec). The tar pits are not
// separate pools. Under the dry ground between them they are one, and something lives in it: a wyrm as long as a
// street and as black as the pitch, glossy, blind, with eyes like coals, a salamander's frills and a hagfish's mouth.
// It moves from pit to pit under the ground, and it comes up out of whichever one you are nearest.
//
//  WHY IT COMES: it stirs on its own while divers are on the layer (Drift every check, about a point a day), and faster
//    when they take its pitch: every piece of the pits taken off the floor (anything of pitch or tar or asphalt, a mired
//    cart: +TakeBuild; the skimmers' barrels and kettles, its pitch stored up and carried off: +StoreBuild). It never
//    forgets. At OmenBuild (two less once it has been driven off) the omen: every bubble in every pit stops at once, and
//    the pits go still as glass; then all of them begin to boil together.
//  THE SOUNDING (how it moves): when a diver is more than SoundFar off, or one move in four, it sinks into its pit and
//    comes up out of the tar nearest them (within SoundNear of them; failing any, through the crust beside them): the
//    place it will come up is marked (SoundWarn), and when it does it bursts up (a disc, SurfR: blunt 14-20, a stun of
//    60) and throws pitch round it (a ring SurfR to SurfR + SplashOut: blunt 4-7, stuck in tar). Then it is there.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE GOBS: pitch hawked up and lobbed, GobMin-GobMax gobs (more enraged) on and round the diver and the others
//      near them, one after another (GobWarn, GobStep apart): blunt 6-10, a stun of 20, stuck in tar.
//    - THE KINDLING: it strikes a spark off its teeth and spits fire along a line (KindleLen, warned KindleWarn): burn
//      10-16; and the fire runs wider along the same line a moment after (KindleLate): burn 6-10. Pitch burns: a diver
//      with tar on them when the fire reaches them burns the worse for it (Ignite: burn IgniteDmg more, "the pitch on
//      them catches"). Get the tar off, or keep out of the line.
//    - THE WALLOW: a diver within WallowReach: it rolls over in the tar (a disc, WallowR: blunt 12-18, a stun of 60), and
//      the pitch flies off it in a ring (WallowR to WallowOut, a moment after: blunt 4-8, stuck in tar).
//  SIGNATURE (the framework's): THE PITCH TIDE: the tar boils up round every diver (TideEach gobs on each, staggered),
//    and then fire runs out from it all round (TideFire lanes, more at its last stand), late enough to catch whoever
//    the tide has stuck. It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): black sashimi gives its eater a pitch skin for a day (no tar holds them, its or
//    the pools', and so its fire has nothing to catch on); kabayaki, the wyrm grilled and glazed as eel is, for the
//    hottest day of summer, gives them a day's stamina (rest falls a third slower, work goes a tenth faster).
//  SLAIN: its skull (OS_PitPitchWyrmSkull, a trophy black as jet with a coal still in each eye), and what was in it:
//    pitch (chemfuel 60-120), the iron of carts it swallowed (steel 20-40), silver 40-90, gold 4-12.
//
// ErrorOnce 81241412 (taken, in PitSalvage), 81241413 (the sounding); 81241414 its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class PitchWyrm : PitLeviathan
    {
        public override string Key { get { return "PitchWyrm"; } }
        public override string Biome { get { return "Tar"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Pitch Wyrm"; } }
        public override string BroodCall { get { return "slaps the pitch with its tail, and the tar pits' own creatures come up black and dripping to fight beside it"; } }

        public const string FishDef = "Fish_Pit_PitchWyrm", SkullDef = "OS_PitPitchWyrmSkull", TarTerrain = "OS_PitTar", StuckDef = "OS_PitTarStuck";
        public const float OmenBuild = 8f, Drift = 0.004f, TakeBuild = 1f, StoreBuild = 2f;
        public const float Reach = 34f, SoundFar = 14f, SoundNear = 10f, SurfR = 3.2f, SplashOut = 3.2f;
        public const float GobR = 1.5f, GobSpread = 4f, KindleLen = 26f, KindleHalf = 0.9f, KindleWide = 1.8f;
        public const float WallowReach = 5f, WallowR = 3.8f, WallowOut = 7.5f;
        public const int MoveGap = 560, MoveGapEnraged = 360, SoundWarn = 150, GobWarn = 100, GobStep = 18, GobMin = 3, GobMax = 5;
        public const int KindleWarn = 120, KindleLate = 50, WallowWarn = 100, WallowLate = 35, IgniteDmg = 8;
        public const int TideEach = 3, TideFire = 6, TideFireLast = 10, TideFireWarn = 260;
        const int MoveSound = 1;
        static readonly Color Pitch = new Color(0.35f, 0.3f, 0.28f), Ember = new Color(1f, 0.55f, 0.2f), Fire = new Color(1f, 0.4f, 0.15f);
        static Map tarMap;
        static List<IntVec3> tarCells = new List<IntVec3>();

        // whoever has eaten its black sashimi today has a pitch skin: no tar holds them
        public static bool PitchSkin(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.PitchSkinDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        public static bool IsWyrm(Pawn p) { return p != null && PitLeviathan.Of(p) is PitchWyrm; }

        static bool Pits(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Tar";
        }

        // From CompPitSalvage: a piece of its pits was taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!Pits(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);      // the features' defNames carry the prefix: match on the short name
            float add = defName.StartsWith("PitchBarrels", StringComparison.Ordinal) || defName.StartsWith("PitchKettle", StringComparison.Ordinal) ? StoreBuild
                : (defName.IndexOf("Pitch", StringComparison.Ordinal) >= 0 || defName.IndexOf("Tar", StringComparison.Ordinal) >= 0 || defName.IndexOf("Asphalt", StringComparison.Ordinal) >= 0 || defName.IndexOf("Mired", StringComparison.Ordinal) >= 0) ? TakeBuild : 0f;
            if (add <= 0f) return;
            PitLeviathanRecord r = PitLeviathans.Rec("PitchWyrm");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, "*a pit bubbles*", Pitch, 3f);
        }

        static List<IntVec3> Tar(Map map)
        {
            if (map == tarMap) return tarCells;
            tarMap = map; tarCells = new List<IntVec3>();
            TerrainDef tar = DefDatabase<TerrainDef>.GetNamedSilentFail(TarTerrain);
            if (tar == null) return tarCells;
            foreach (IntVec3 c in map.AllCells)
                if (c.GetTerrain(map) == tar && c.Standable(map)) tarCells.Add(c);
            return tarCells;
        }

        // pitch on a diver: stuck in tar, as in the pools (not on a pitch skin)
        static void Tarred(Pawn v)
        {
            if (v == null || v.Dead || v.health == null || PitchSkin(v) || IsWyrm(v)) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(StuckDef);
            if (h == null) return;
            Hediff had = v.health.hediffSet.GetFirstHediffOfDef(h);
            if (had == null) v.health.AddHediff(h);
            else
            {
                HediffComp_Disappears d = had.TryGetComp<HediffComp_Disappears>();
                if (d != null) d.ticksToDisappear = Mathf.Max(d.ticksToDisappear, 1250);
            }
        }

        // fire on a diver with tar on them: the pitch catches
        static void Ignite(Pawn v)
        {
            if (v == null || v.Dead || v.health == null || !v.Spawned) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(StuckDef);
            if (h == null || !v.health.hediffSet.HasHediff(h)) return;
            v.TakeDamage(new DamageInfo(DamageDefOf.Burn, IgniteDmg));
            MoteMaker.ThrowText(v.DrawPos + new Vector3(0f, 0f, 1f), v.Map, "*the pitch on them catches*", Fire, 3f);
            FleckMaker.ThrowFireGlow(v.DrawPos, v.Map, 1.2f);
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
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the pits go still*", Pitch, 2.5f);
                Messages.Message("Every bubble in every tar pit has stopped at once, and the pits lie as still and black as glass. The skimmers' old rule is that they are one pit underneath." + (r.drivenOff > 0 ? " It has been driven off before. It has not forgotten." : " Something is moving under the dry ground between them."),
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Pitch Wyrm comes again" : "The Pitch Wyrm",
                    (r.scarred
                        ? "Every tar pit is boiling at once, and the Pitch Wyrm has come up out of one of them again: the black wyrm your divers hurt, the scar still pale through the pitch on it.\n\n"
                        : "Every tar pit is boiling at once, and out of one of them has come what the skimmers would never name: a wyrm as long as a street and as black as the pitch, glossy, blind, with a salamander's frills and eyes like coals. The pits are one pit underneath, and it lives in all of it.\n\n")
                    + "It goes down into the pitch and comes up out of the tar nearest whoever is furthest off. Watch for the mark by a pit: that is where it will burst up, throwing pitch.\n\n"
                    + "It lobs gobs of pitch that stick like the pools do. It strikes sparks off its teeth and spits fire along a line, and pitch burns: a diver with tar on them when the fire comes burns the worse for it. Close in, it rolls in the tar and throws it off all round.\n\n"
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

        // THE PITCH TIDE: the tar boils up round every diver, then fire runs out from it all round
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0, n = 0; i < ours.Count && n < 6; i++)
            {
                Pawn v = ours[i];
                if (v.Dead || v.Downed || (v.DrawPos - p.DrawPos).MagnitudeHorizontal() > Reach) continue;
                n++;
                for (int k = 0; k < TideEach; k++)
                {
                    Vector3 at = v.DrawPos + (k == 0 ? Vector3.zero : Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(1.5f, 3.5f)); at.y = 0f;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, GobR, 0f, 100 + k * 40 + n * 10, DamageDefOf.Blunt, 6, 10, 20, 0f, Pitch, Tarred);
                }
            }
            Vector3 me = p.DrawPos; me.y = 0f;
            int f = phase >= 3 ? TideFireLast : TideFire;
            float a0 = Rand.Range(0f, 360f / f);
            for (int k = 0; k < f; k++)
                m.Blow(PitLeviathanMark.Lane, p, me, me + Vector3Utility.FromAngleFlat(a0 + k * 360f / f) * 22f, 1.0f, 0f, TideFireWarn, DamageDefOf.Burn, 9, 14, 30, 0f, Fire, Ignite);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the pitch tide*", Ember, 3.5f);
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
                    Messages.Message("The Pitch Wyrm has gone down into the pitch, and after a while the bubbles start coming up in the tar pits again, one here and one there. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveSound)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Surface(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Pitch Wyrm's sounding: " + e, 81241413); }
                r.nextMove = Mathf.Max(r.nextMove, now + 120);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > SoundFar || (dist > WallowReach && Rand.Chance(0.25f))) StartSound(map, r, target);
            else if (dist <= WallowReach) StartWallow(map, r);
            else if (Rand.Chance(0.5f)) StartGobs(map, r, target);
            else StartKindle(map, r, target);
            r.nextMove = Mathf.Max(r.nextMove, now + (Enraged(r) ? MoveGapEnraged : MoveGap) + Rand.Range(0, 140));
        }

        int Warn(PitLeviathanRecord r, int ticks) { return Enraged(r) ? ticks * 3 / 5 : ticks; }

        static void Hold(Pawn p, int warn)
        {
            if (p.jobs != null) p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Wait_Combat, warn + 30), JobCondition.InterruptForced);
        }

        // the tar nearest the diver that it could come up in, or failing any a standable cell beside them
        static IntVec3 ComeUpAt(Map map, Pawn target)
        {
            List<IntVec3> tar = Tar(map);
            IntVec3 best = IntVec3.Invalid; float bd = SoundNear * SoundNear;
            for (int i = 0; i < tar.Count; i++)
            {
                float d = (tar[i] - target.Position).LengthHorizontalSquared;
                if (d < bd && tar[i].Standable(map)) { bd = d; best = tar[i]; }
            }
            if (best.IsValid) return best;
            for (int k = 0; k < 12; k++)
            {
                IntVec3 c = (target.DrawPos + Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(2f, 4f)).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) return c;
            }
            return target.Position;
        }

        void StartSound(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, SoundWarn);
            IntVec3 up = ComeUpAt(map, target);
            Vector3 at = up.ToVector3Shifted(); at.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, at, at, SurfR, 0f, warn, DamageDefOf.Blunt, 14, 20, 60, 0f, Pitch, null);
            m.Blow(PitLeviathanMark.Ring, p, at, at, SurfR + SplashOut, SurfR, warn + 20, DamageDefOf.Blunt, 4, 7, 20, 0f, Pitch, Tarred);
            r.move = MoveSound; r.moveA = at; r.moveFire = Find.TickManager.TicksGame + warn;
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it sinks into the pitch*", Pitch, 3f);
            MoteMaker.ThrowText(at + new Vector3(0f, 0f, 0.8f), map, "*the pitch heaves*", Ember, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn;
        }

        static void Surface(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) FleckMaker.ThrowDustPuffThick(c.ToVector3Shifted() + Vector3Utility.FromAngleFlat(k * 45f) * 1.5f, map, 1.6f, new Color(0.15f, 0.12f, 0.1f));
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it bursts up out of the pitch*", Ember, 3f);
        }

        void StartGobs(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, GobWarn);
            bool mad = Enraged(r);
            int n = Rand.RangeInclusive(GobMin, GobMax) + (mad ? 3 : 0);
            List<Pawn> near = new List<Pawn>();
            foreach (Pawn v in map.mapPawns.FreeColonistsSpawned)
                if (!v.Dead && !v.Downed && (v.DrawPos - target.DrawPos).MagnitudeHorizontal() < 10f) near.Add(v);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int k = 0; k < n; k++)
            {
                Pawn on = k == 0 || near.Count == 0 ? target : near[Rand.Range(0, near.Count)];
                Vector3 at = on.DrawPos + (k == 0 ? Vector3.zero : Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(0.5f, GobSpread)); at.y = 0f;
                m.Blow(PitLeviathanMark.Disc, p, at, at, GobR, 0f, warn + k * GobStep, DamageDefOf.Blunt, 6, 10, 20, 0f, Pitch, Tarred);
            }
            Vector3 dir = target.DrawPos - p.DrawPos; dir.y = 0f;
            if (dir.sqrMagnitude > 0.01f) p.Rotation = Rot4.FromAngleFlat(dir.AngleFlat());
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it hawks up pitch*", Pitch, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + n * GobStep;
        }

        void StartKindle(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, KindleWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            if (dir.sqrMagnitude < 0.01f) dir = Vector3.forward;
            float a0 = dir.AngleFlat();
            Vector3 end = me + Vector3Utility.FromAngleFlat(a0) * KindleLen;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Lane, p, me, end, KindleHalf, 0f, warn, DamageDefOf.Burn, 10, 16, 20, 0f, Fire, Ignite);
            m.Blow(PitLeviathanMark.Lane, p, me, end, KindleWide, 0f, warn + KindleLate, DamageDefOf.Burn, 6, 10, 20, 0f, Ember, Ignite);
            p.Rotation = Rot4.FromAngleFlat(a0);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*sparks off its teeth*", Ember, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + KindleLate;
        }

        void StartWallow(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, WallowWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            m.Blow(PitLeviathanMark.Disc, p, me, me, WallowR, 0f, warn, DamageDefOf.Blunt, 12, 18, 60, 0f, Pitch, null);
            m.Blow(PitLeviathanMark.Ring, p, me, me, WallowOut, WallowR, warn + WallowLate, DamageDefOf.Blunt, 4, 8, 20, 0f, Pitch, Tarred);
            Hold(p, warn);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it rolls in the pitch*", Pitch, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + WallowLate;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing skull = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(SkullDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                skull = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (skull == null || !GenPlace.TryPlaceThing(skull, at, map, ThingPlaceMode.Near)) skull = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Chemfuel", Rand.RangeInclusive(60, 120));
                Drop(map, at, "Steel", Rand.RangeInclusive(20, 40));
                Drop(map, at, "Silver", Rand.RangeInclusive(40, 90));
                Drop(map, at, "Gold", Rand.RangeInclusive(4, 12));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the pits bubble again*", Pitch, 3f);
            tarMap = null;
            Find.LetterStack.ReceiveLetter("The Pitch Wyrm is dead",
                "It has gone down on the dry ground between two pits, half in one, and lies there black and steaming, and the coals of its eyes have gone grey. One by one the bubbles have started coming up in the tar pits again, slow and fat, the way they did before.\n\n"
                + "In it was the pitch of a hundred years, and the iron of the carts it swallowed, and the skimmers' silver and gold, from the purses they wore when they went in after it."
                + (skull != null ? " Its skull has come away clean, black as jet and glossy, and there is a coal still in each eye that has not gone out." : "")
                + "\n\nIts flesh is white under the black and rich as eel, and wants grilling and a sweet glaze, the way eel does.",
                LetterDefOf.PositiveEvent, skull != null ? new LookTargets(skull) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
