// THE QUERN (Design/PitLeviathans.md, the twenty-sixth leviathan; the pearl beds', 14 Dec; named by divers for a hand-mill). An eagle ray as wide as a
// barn, dark on the back and dappled all over with spots as white as pearl, with a long whip of a tail and in its
// mouth, instead of teeth, two plates of tooth like millstones, ridged, that it crushes the giant clams of the beds
// with, shell and all. The beds' eagle rays are its kin, and it is what they grow into when nothing stops them.
//
//  WHY IT COMES: by day, like its kin. It stirs while divers are on the pearl beds (Drift every check, twice that from
//    the 7th hour to the 18th), faster when the beds are robbed (a clam, the pearl offerings or the nacre chips taken
//    apart, +BedBuild), and fastest when its kin are killed (an eagle ray, +KinBuild; FishSwim.cs). At OmenBuild (two
//    less once it has been driven off), the omen: every clam on the beds snaps shut at once, row after row, a sound like
//    a thousand doors, and a shadow the shape of a kite goes over the sand.
//  THE PASS (how it moves): when the nearest diver is more than PassFar off, or one move in four when not close, it
//    glides over them and lands beyond: its shadow sweeps the sand along its path, a band WingHalf to either side, a
//    stretch at a time (blunt 7-11, a stun of 25), and where it lands, PassBeyond past them, the sand jumps (a disc of
//    LandR: blunt 4-7, a stun of 15). Get out from under its wings.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE GRIND: a diver within GrindReach: it settles on the bed and grinds: the sand under it (a disc of GrindR:
//      blunt 9-14, a stun of 30), and ShardStep later the broken shell bursts out round it (a ring GrindR to ShardOut:
//      cuts 5-9, a stun of 10). Enraged, it grinds again after that. Out, then back in (then out).
//    - THE PEARLS: a diver within PearlReach: it spits the pearls it could not crack, PearlBursts fans of PearlLanes
//      lanes (one burst more enraged), each fan turned half a lane from the last, PearlEach apart (blunt 6-10, a stun
//      of 20). Stand in a gap, then step into the next.
//    - THE WINGBEAT: a diver further off: it beats its wings once on the bed and a wall of sand rolls at them, WaveRows
//      rows (two more enraged), each WaveHalf to either side, WaveEach apart (blunt 5-8, a stun of 30). Get out of its
//      width.
//  SIGNATURE (the framework's): THE PEARL GROWS: nacre laid round the diver layer on layer, SigLayers rings of beads
//    from SigR0 out, SigDR apart, each with a gap of SigGap degrees that turns a little from layer to layer, laid from
//    the inside out SigEach apart (blunt 6-10, a stun of 25): follow the gap out. Enraged, it lays them again from the
//    outside in, the gaps turning the other way; at its last stand it grinds where it lies as the last layer goes down.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): quern usuzukuri (its wing sliced as thin as paper, raw, fanned on a plate)
//    gives its eater its glide for a day (MoveSpeed +0.3); quern eihire (its wing fin dried and grilled over
//    charcoal, torn into strips, cooked, a stove too) gives them its grind (MiningSpeed +0.2).
//  SLAIN: one of its plates (OS_PitQuernPlate, a slab of tooth like a millstone, white and ridged: a fine thing to
//    stand in a room), and what was in it: sea pearls 4-8 (from the clams it ate), silver 20-40.
//
// ErrorOnce 81241513 (the kill, in FishSwim.cs), 81241514 (taken, in PitSalvage), 81241515 (the pass); 81241516 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Quern : PitLeviathan
    {
        public override string Key { get { return "Quern"; } }
        public override string Biome { get { return "Pearl"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Quern"; } }
        public override string BroodCall { get { return "beats its wings once on the sand, and the eagle rays of the beds come gliding in to it out of the blue"; } }

        public const string FishDef = "Fish_Pit_Quern", PlateDef = "OS_PitQuernPlate", KinFish = "Fish_Pit_EagleRay";
        public const float OmenBuild = 6f, Drift = 0.012f, BedBuild = 1f, KinBuild = 2f;
        public const float Reach = 34f, PassFar = 13f, PassBeyond = 6f, PassStep = 2.5f, WingHalf = 2.4f, LandR = 2f;
        public const float GrindReach = 5.5f, GrindR = 3.4f, ShardOut = 8f;
        public const float PearlReach = 14f, PearlSpread = 64f, PearlLen = 18f, PearlHalf = 0.55f;
        public const float WaveHalf = 7f, WaveStep = 2.2f, WaveLaneHalf = 0.9f;
        public const int MoveGap = 520, MoveGapEnraged = 340, PassWarn = 110, PassEach = 5;
        public const int GrindWarn = 90, ShardStep = 60;
        public const int PearlWarn = 90, PearlBursts = 3, PearlLanes = 5, PearlEach = 32;
        public const int WaveWarn = 100, WaveRows = 6, WaveEach = 16;
        public const int SigLayers = 5, SigWarn = 140, SigEach = 26;
        public const float SigR0 = 2.5f, SigDR = 2f, SigGap = 70f, SigTurn = 55f, SigBead = 1.25f, SigBeadR = 0.7f;
        const int MovePass = 1;
        static readonly Color Pearl = new Color(0.95f, 0.93f, 0.88f), Sand = new Color(0.95f, 0.85f, 0.6f), Shadow = new Color(0.45f, 0.55f, 0.7f), Nacre = new Color(0.75f, 0.9f, 1f);

        static bool OnBeds(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Pearl";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Quern");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Shadow, 3f);
        }

        // From CompPitSalvage: the beds, robbed.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!OnBeds(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "Clam" && defName != "PearlOfferings" && defName != "NacreChips") return;
            Add(map, at, BedBuild, "*a shadow crosses the sand, far off*");
        }

        // From FishPawn.Kill: its kin, killed.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!OnBeds(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*every clam in the row snaps shut*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                int hour = GenLocalDate.HourOfDay(map);
                bool day = hour >= 7 && hour < 18;
                if (map.mapPawns.FreeColonistsSpawned.Count > 0) r.build += day ? Drift * 2f : Drift;
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*CLAP CLAP CLAP*", Pearl, 2.5f);
                Messages.Message("Every clam on the pearl beds has snapped shut at once, row after row down the sand, a sound like a thousand doors slamming, and then it is very quiet, and a shadow the shape of a kite has gone over the sand, as wide as a barn. Something is coming to feed.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Quern comes again" : "The Quern",
                    (r.scarred
                        ? "The kite-shaped shadow has come back over the beds, and it is the Quern your divers hurt, the old wounds on its wings healed white among the pearl spots.\n\n"
                        : "The shadow has come down onto the beds, and it is an eagle ray as wide as a barn: dark on the back and dappled all over with spots as white as pearl, with a tail like a whip, and in its mouth, instead of teeth, two ridged plates of tooth like millstones, that it cracks the giant clams with, shell and all.\n\n")
                    + "It glides over you and lands beyond, and its shadow is heavy where it falls: get out from under its wings.\n\n"
                    + "Close in, it settles and grinds: get off the sand under it, then back in before the shell bursts out. Nearer, it spits the pearls it could not crack in fans: stand in a gap. Far off, it beats its wings and the sand rolls at you in a wall: get out of its width. And sometimes it lays its nacre round you, layer on layer: follow the gap out.\n\n"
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

        // THE PEARL GROWS: rings of beads laid round the diver, each with a gap that turns; enraged, laid again inwards
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target != null ? target.DrawPos : me; c.y = 0f;
            float gap = Rand.Range(0f, 360f), turn = Rand.Chance(0.5f) ? SigTurn : -SigTurn;
            int last = SigWarn;
            for (int k = 0; k < SigLayers; k++)
            {
                last = SigWarn + k * SigEach;
                Layer(map, m, p, c, SigR0 + k * SigDR, gap + k * turn, last);
            }
            if (phase >= 2)
            {
                float g2 = gap + SigLayers * turn;
                for (int k = 0; k < SigLayers; k++)
                {
                    last = SigWarn + (SigLayers + 1 + k) * SigEach;
                    Layer(map, m, p, c, SigR0 + (SigLayers - 1 - k) * SigDR, g2 - k * turn, last);
                }
            }
            if (phase >= 3) Grind(map, m, p, last - GrindWarn / 2, ShardStep, false);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the pearl grows*", Nacre, 3.5f);
        }

        static void Layer(Map map, PitLeviathanMap m, Pawn p, Vector3 c, float rad, float gapAt, int warn)
        {
            int n = Mathf.Max(8, Mathf.RoundToInt(2f * Mathf.PI * rad / SigBead));
            for (int i = 0; i < n; i++)
            {
                float a = i * 360f / n;
                if (Mathf.Abs(Mathf.DeltaAngle(a, gapAt)) <= SigGap / 2f) continue;
                Vector3 at = c + Vector3Utility.FromAngleFlat(a) * rad;
                if (!at.ToIntVec3().InBounds(map)) continue;
                m.Blow(PitLeviathanMark.Disc, p, at, at, SigBeadR, 0f, warn, DamageDefOf.Blunt, 6, 10, 25, 0f, i % 3 == 0 ? Nacre : Pearl, null);
            }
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
                    Messages.Message("The Quern's shadow has lifted off the pearl beds and gone away over the sand, and one by one the clams are opening again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MovePass)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Land(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Quern's pass: " + e, 81241515); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > PassFar || (dist > GrindReach && Rand.Chance(0.25f))) StartPass(map, r, target);
            else if (dist <= GrindReach) StartGrind(map, r, target);
            else if (dist <= PearlReach) StartPearls(map, r, target);
            else StartWingbeat(map, r, target);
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

        // the pass: over them, its shadow heavy along the way, and down beyond them
        void StartPass(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 dir = target.DrawPos - me; dir.y = 0f;
            float dist = dir.magnitude;
            if (dist < 4f) { StartGrind(map, r, target); return; }
            Vector3 u = dir / dist;
            IntVec3 to = IntVec3.Invalid;
            for (float past = PassBeyond; past > 1f && !to.IsValid; past -= 1f)
            {
                IntVec3 c = (target.DrawPos + u * past).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map)) to = c;
            }
            if (!to.IsValid) { StartPearls(map, r, target); return; }
            Vector3 end = to.ToVector3Shifted(); end.y = 0f;
            int warn = Warn(r, PassWarn), steps = Mathf.Max(2, Mathf.RoundToInt((end - me).magnitude / PassStep)), last = warn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 prev = me;
            for (int k = 1; k <= steps; k++)
            {
                Vector3 at = Vector3.Lerp(me, end, k / (float)steps);
                int when = warn + k * PassEach;
                if (prev.ToIntVec3().InBounds(map) || at.ToIntVec3().InBounds(map))
                    m.Blow(PitLeviathanMark.Lane, p, prev, at, WingHalf, 0f, when, DamageDefOf.Blunt, 7, 11, 25, 0f, Shadow, null);
                prev = at;
                last = when;
            }
            m.Blow(PitLeviathanMark.Disc, p, end, end, LandR, 0f, last + 12, DamageDefOf.Blunt, 4, 7, 15, 0f, Sand, null);
            r.move = MovePass; r.moveA = end; r.moveFire = Find.TickManager.TicksGame + last + 12;
            Face(p, end);
            Hold(p, last + 12);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it glides*", Shadow, 3f);
            r.nextMove = Find.TickManager.TicksGame + last + 12;
        }

        static void Land(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            for (int k = 0; k < 8; k++) FleckMaker.ThrowDustPuff(p.DrawPos + Vector3Utility.FromAngleFlat(k * 45f) * 1.6f, map, 1.4f);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*it lands*", Sand, 3f);
        }

        // the grind: the sand under it, then the shell bursting out round it (and, enraged, the sand again)
        static void Grind(Map map, PitLeviathanMap m, Pawn p, int warn, int step, bool again)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            m.Blow(PitLeviathanMark.Disc, p, me, me, GrindR, 0f, warn, DamageDefOf.Blunt, 9, 14, 30, 0f, Sand, null);
            m.Blow(PitLeviathanMark.Ring, p, me, me, ShardOut, GrindR, warn + step, DamageDefOf.Cut, 5, 9, 10, 0f, Pearl, null);
            if (again) m.Blow(PitLeviathanMark.Disc, p, me, me, GrindR, 0f, warn + step * 2, DamageDefOf.Blunt, 9, 14, 30, 0f, Sand, null);
        }

        void StartGrind(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, GrindWarn), step = Warn(r, ShardStep);
            bool again = Enraged(r);
            Grind(map, map.GetComponent<PitLeviathanMap>(), p, warn, step, again);
            Face(p, target.DrawPos);
            int last = warn + step * (again ? 2 : 1);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it grinds*", Sand, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the pearls: spat in fans, each fan turned half a lane from the last
        void StartPearls(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, PearlWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 dir = c - me; dir.y = 0f;
            float aim = dir.sqrMagnitude < 0.01f ? 0f : dir.AngleFlat();
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int bursts = Enraged(r) ? PearlBursts + 1 : PearlBursts, last = warn;
            float stepA = PearlSpread / (PearlLanes - 1);
            for (int b = 0; b < bursts; b++)
            {
                float shift = b % 2 == 0 ? 0f : stepA / 2f;
                int when = warn + b * PearlEach;
                for (int k = 0; k < PearlLanes; k++)
                {
                    float a = aim - PearlSpread / 2f + k * stepA + shift;
                    Vector3 u = Vector3Utility.FromAngleFlat(a);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 2f, me + u * PearlLen, PearlHalf, 0f, when, DamageDefOf.Blunt, 6, 10, 20, 0f, Pearl, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it spits pearls*", Pearl, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the wingbeat: a wall of sand rolling at them
        void StartWingbeat(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, WaveWarn);
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 dir = c - me; dir.y = 0f;
            Vector3 u = dir.sqrMagnitude < 0.01f ? new Vector3(0f, 0f, 1f) : dir.normalized, side = new Vector3(-u.z, 0f, u.x);
            int rows = Enraged(r) ? WaveRows + 2 : WaveRows, last = warn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            for (int row = 0; row < rows; row++)
            {
                Vector3 mid = c + u * ((row - rows / 2) * WaveStep);
                Vector3 a = mid - side * WaveHalf, b = mid + side * WaveHalf;
                if (!a.ToIntVec3().InBounds(map) && !b.ToIntVec3().InBounds(map)) continue;
                int when = warn + row * WaveEach;
                m.Blow(PitLeviathanMark.Lane, p, a, b, WaveLaneHalf, 0f, when, DamageDefOf.Blunt, 5, 8, 30, 0f, Sand, null);
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*it beats its wings*", Sand, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing pl = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PlateDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                pl = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (pl == null || !GenPlace.TryPlaceThing(pl, at, map, ThingPlaceMode.Near)) pl = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "OS_SeaPearl", Rand.RangeInclusive(4, 8));
                Drop(map, at, "Silver", Rand.RangeInclusive(20, 40));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*the clams open*", Pearl, 3f);
            Find.LetterStack.ReceiveLetter("The Quern is dead",
                "Its wings have gone still on the sand, as wide as a barn, the pearl spots on them already going dull, and up and down the beds the clams are opening again, row after row, as if they knew.\n\n"
                + "There were pearls in its gut, from the clams it cracked, whole ones it could not grind, and silver."
                + (pl != null ? " And one of the plates it ground them with has come out whole: a slab of tooth as big as a millstone, white and ridged, a fine thing to stand in a room." : "")
                + "\n\nIts wing is sliced as thin as paper and eaten raw; or its fin is dried and grilled over charcoal and torn into strips.",
                LetterDefOf.PositiveEvent, pl != null ? new LookTargets(pl) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
