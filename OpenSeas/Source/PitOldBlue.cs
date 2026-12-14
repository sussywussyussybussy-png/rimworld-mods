// OLD BLUE (Design/PitLeviathans.md, the thirty-seventh natural leviathan; the drowned kitchen's, 14 Dec). A lobster
// as long as a cart, the one that got out of the pot: deep blue-black all over the way a live lobster is, but scalded
// red down one side and along one claw where the water was already on the boil when it went over the rim. A crusher
// claw like an anvil and a cutter claw like a cleaver, long red feelers, a fan of a tail. It has lived in the drowned
// kitchen ever since, among the pots, and it has never forgiven a cook. Divers call it Old Blue.
//
//  WHY IT COMES: by itself while divers are in the drowned kitchen (Drift every check, RushDrift more in the dinner
//    rush, 18:00 to 21:00), sooner when they take the kitchen's things (a stockpot, a prep table, a plate rack: the
//    pots are being got ready; +TakeBuild; PitSalvage), and soonest when they kill the cleaver prawns, its own kind
//    (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven off), the omen: every pot in the kitchen
//    comes to the boil at once, and the lids rattle.
//  THE TAIL-FLIP (how it moves): a diver further than FlipFar and it flips at them the way a lobster flips, all at once
//    along a lane through the diver and FlipOver past them (blunt 9-14, a stun of 35), and it is at the end. Step off
//    the lane.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE CLAWS: a diver within ClawReach, three times in five: the crusher comes down where the diver stands, big and
//      slow (blunt 11-16, a stun of 50), and the cutter snaps just ahead of where they will step (cut 8-12), crusher,
//      cutter, ClawPairs times (one more enraged). Keep moving, and not in a straight line.
//    - THE LIDS: one time in two: it flings the pot lids, a fan of LidFan spinning lanes at the diver, LidVolleys
//      volleys, each turned a little (blunt 6-10, a stun of 20). Find the gap.
//    - THE BOIL: otherwise: it boils, rings of scalding water out from it one after another, every other one (burn 5-8,
//      a stun of 15). Stand between them.
//  SIGNATURE (the framework's): BOILING OVER: every pot round the diver boils over, BoilPots splashes in a ring about
//    them one after another, then one on the spot (burn 8-12, a stun of 30): keep moving round the ring the other way.
//    Enraged, a second, wider ring the other way round. At its last stand, the boil too. It fights to the end (provoked
//    as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): old blue thermidor (its tail meat in its own half-shell, under a mustard cream,
//    browned; cooked, a stove too) and for a day its eater cooks a third faster (CookSpeed +0.3); old blue odori (the
//    tail raw and sliced in its shell, still blue; raw) and for a day its eater has a shell of their own (blunt armour
//    +0.15).
//  SLAIN: its crusher claw, mounted on a copper pot lid as a plaque (OS_PitOldBlueClaw), and what had settled in its
//    gut from the kitchen: steel 20-35 (pot handles, spoons), silver 25-45 (the good cutlery), a lavish meal or two.
//
// ErrorOnce 81241638 (the kill, in FishSwim.cs), 81241639 (taken, in PitSalvage), 81241640 (the tail-flip); 81241641
// its dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class OldBlue : PitLeviathan
    {
        public override string Key { get { return "OldBlue"; } }
        public override string Biome { get { return "Kitchen"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "Old Blue"; } }
        public override string BroodCall { get { return "rattles every lid in the kitchen, and everything with a shell comes to it"; } }

        public const string FishDef = "Fish_Pit_OldBlue", ClawDef = "OS_PitOldBlueClaw", KinFish = "Fish_Pit_CleaverPrawn";
        public const float OmenBuild = 6f, Drift = 0.01f, RushDrift = 0.02f, TakeBuild = 1f, KinBuild = 1.2f;
        public const float Reach = 36f, FlipFar = 13f, FlipOver = 5f, FlipHalf = 1.4f;
        public const float ClawReach = 8f, CrushR = 2.4f, CutR = 1.5f, CutLead = 2.5f;
        public const float LidLen = 22f, LidHalf = 0.8f, LidSpread = 14f, LidTurn = 7f;
        public const float BoilStep = 2.4f, BoilBand = 1.0f;
        public const float PotRing = 6f, PotRing2 = 10f, PotR = 1.8f;
        public const int MoveGap = 500, MoveGapEnraged = 340, FlipWarn = 100;
        public const int ClawWarn = 80, ClawPairs = 3, ClawBeat = 34;
        public const int LidWarn = 90, LidFan = 5, LidVolleys = 3, LidBeat = 40;
        public const int BoilWarn = 90, BoilRings = 7, BoilBeat = 22;
        public const int SigWarn = 150, BoilPots = 8, PotBeat = 18, SigAgain = 50;
        const int MoveFlip = 1;
        static readonly Color Blue = new Color(0.2f, 0.3f, 0.7f), Scald = new Color(0.9f, 0.3f, 0.2f), Copper = new Color(0.85f, 0.5f, 0.25f), Steam = new Color(0.9f, 0.92f, 0.95f), Shell = new Color(0.35f, 0.45f, 0.85f);

        static bool InTheKitchen(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Kitchen";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("OldBlue");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Copper, 3f);
        }

        // From CompPitSalvage: the kitchen's things taken.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheKitchen(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName != "StockPot" && defName != "PrepTable" && defName != "PlateRack") return;
            Add(map, at, TakeBuild, "*a lid rattles*");
        }

        // From FishPawn.Kill: a cleaver prawn, killed in the kitchen.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheKitchen(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*something in the pots hears*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 18 && h < 21 ? RushDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*clatter*", Copper, 2.5f);
                Messages.Message("Every pot in the drowned kitchen has come to the boil at once, the great copper ones as big as houses and the little ones on the shelves, and all their lids are rattling, together, faster and faster. Nobody lit anything. Somewhere among the pots something with a shell is moving.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "Old Blue comes again" : "Old Blue",
                    (r.scarred
                        ? "It is Old Blue again, its shell mended where your divers cracked it, and a little redder. Somebody has been getting the pots ready.\n\n"
                        : "It comes out from behind the biggest copper pot in the kitchen: a lobster as long as a cart, blue-black all over the way a live one is, but scalded red down one side and along one claw, where the water was already on the boil when it went over the rim. One claw like an anvil, one like a cleaver. It has never forgiven a cook. Divers will call it Old Blue.\n\n")
                    + "Keep away and it flips at you the way a lobster flips, all at once, along a lane right through you: get off the lane.\n\n"
                    + "Near, its claws come down where you stand, the crusher and then the cutter, just ahead of where you are going: keep moving, and not in a straight line. It flings the pot lids in a fan: find the gap. It boils, rings of scalding water out from it: stand between them. And when it has had enough every pot round you boils over, one after another round a ring: keep moving round the other way.\n\n"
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

        // BOILING OVER: splashes in a ring about the diver one after another, then the spot; enraged, a wider ring the other way
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            float a0 = Rand.Range(0f, 360f);
            int last = Pots(m, p, c, PotRing, a0, 1f, SigWarn);
            if (phase >= 2) last = Mathf.Max(last, Pots(m, p, c, PotRing2, a0 + 22f, -1f, SigWarn + SigAgain));
            if (phase >= 3) last = Mathf.Max(last, Boil(m, p, last + 20, BoilRings));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*boiling over*", Scald, 3.5f);
        }

        static int Pots(PitLeviathanMap m, Pawn p, Vector3 c, float ring, float a0, float dir, int warn)
        {
            int last = warn;
            for (int k = 0; k < BoilPots; k++)
            {
                Vector3 at = c + Vector3Utility.FromAngleFlat(a0 + dir * k * 360f / BoilPots) * ring;
                int when = warn + k * PotBeat;
                m.Blow(PitLeviathanMark.Disc, p, at, at, PotR, 0f, when, DamageDefOf.Burn, 8, 12, 30, 0f, (k & 1) == 0 ? Scald : Steam, null);
                last = when;
            }
            last += PotBeat;
            m.Blow(PitLeviathanMark.Disc, p, c, c, PotR + 0.6f, 0f, last, DamageDefOf.Burn, 8, 12, 30, 0f, Scald, null);
            return last;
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
                    Messages.Message("Old Blue has gone back behind the pots. The lids have stopped rattling. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.move == MoveFlip)
            {
                if (now < r.moveFire) return;
                r.move = 0;
                try { Arrive(map, p, r.moveA.ToIntVec3()); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] Old Blue's tail-flip: " + e, 81241640); }
                r.nextMove = Mathf.Max(r.nextMove, now + 90);
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            if (dist > FlipFar && Rand.Chance(0.55f)) StartFlip(map, r, target);
            else if (dist <= ClawReach && Rand.Chance(0.6f)) StartClaws(map, r, target);
            else if (Rand.Chance(0.5f)) StartLids(map, r, target);
            else StartBoil(map, r);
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

        static IntVec3 Stand(Map map, Vector3 end, Vector3 u, float over)
        {
            for (float back = 0f; back < over; back += 1f)
            {
                IntVec3 q = (end - u * back).ToIntVec3();
                if (q.InBounds(map) && q.Standable(map)) return q;
            }
            return IntVec3.Invalid;
        }

        // the tail-flip: a lane right through the diver, and it is at the end
        void StartFlip(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            int warn = Warn(r, FlipWarn);
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            Vector3 u = Toward(p, target.DrawPos);
            Vector3 end = target.DrawPos + u * FlipOver; end.y = 0f;
            IntVec3 c = Stand(map, end, u, FlipOver + 2f);
            if (!c.IsValid) { StartLids(map, r, target); return; }
            Vector3 e = c.ToVector3Shifted(); e.y = 0f;
            m.Blow(PitLeviathanMark.Lane, p, me + u * 1.5f, e, FlipHalf, 0f, warn, DamageDefOf.Blunt, 9, 14, 35, 0f, Blue, null);
            r.move = MoveFlip; r.moveA = e; r.moveFire = Find.TickManager.TicksGame + warn;
            Face(p, target.DrawPos);
            Hold(p, warn + 20);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the tail curls*", Blue, 3f);
            r.nextMove = Find.TickManager.TicksGame + warn + 40;
        }

        static void Arrive(Map map, Pawn p, IntVec3 c)
        {
            if (p == null || !p.Spawned || !c.InBounds(map) || !c.Standable(map)) return;
            p.Position = c;
            p.Notify_Teleported(true, false);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*THUD*", Shell, 3f);
        }

        // the claws: the crusher where the diver stands, the cutter just ahead of where they are going
        void StartClaws(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, ClawWarn), last = warn;
            Vector3 c = target.DrawPos; c.y = 0f;
            Vector3 lead = Vector3.zero;
            if (target.pather != null && target.pather.Moving && target.pather.nextCell.IsValid)
            {
                lead = target.pather.nextCell.ToVector3Shifted() - target.DrawPos; lead.y = 0f;
                if (lead.sqrMagnitude > 0.01f) lead = lead.normalized;
            }
            if (lead.sqrMagnitude < 0.01f) lead = Vector3Utility.FromAngleFlat(Toward(p, c).AngleFlat() + (Rand.Bool ? 90f : -90f));
            int pairs = Enraged(r) ? ClawPairs + 1 : ClawPairs;
            for (int k = 0; k < pairs; k++)
            {
                float turn = (k & 1) == 0 ? 35f : -35f;
                Vector3 at = c + Vector3Utility.FromAngleFlat(lead.AngleFlat() + turn) * (k * 1.6f);
                int crush = warn + k * ClawBeat * 2, cut = crush + ClawBeat;
                m.Blow(PitLeviathanMark.Disc, p, at, at, CrushR, 0f, crush, DamageDefOf.Blunt, 11, 16, 50, 0f, Blue, null);
                Vector3 ahead = at + Vector3Utility.FromAngleFlat(lead.AngleFlat() + turn) * CutLead;
                m.Blow(PitLeviathanMark.Disc, p, ahead, ahead, CutR, 0f, cut, DamageDefOf.Cut, 8, 12, 15, 0f, Scald, null);
                last = cut;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*snap*", Scald, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the lids: a fan of spinning lanes at the diver, volley after volley, each turned a little
        void StartLids(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            int warn = Warn(r, LidWarn), last = warn;
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            int volleys = Enraged(r) ? LidVolleys + 1 : LidVolleys;
            for (int v = 0; v < volleys; v++)
            {
                int when = warn + v * LidBeat;
                float off = (v & 1) == 0 ? 0f : LidTurn;
                for (int k = 0; k < LidFan; k++)
                {
                    Vector3 u = Vector3Utility.FromAngleFlat(a0 + off + (k - (LidFan - 1) / 2f) * LidSpread);
                    m.Blow(PitLeviathanMark.Lane, p, me + u * 1.6f, me + u * LidLen, LidHalf, 0f, when, DamageDefOf.Blunt, 6, 10, 20, 0f, Copper, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the lids fly*", Copper, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the boil: rings of scalding water out from it, every other one
        static int Boil(PitLeviathanMap m, Pawn p, int warn, int rings)
        {
            Vector3 me = p.DrawPos; me.y = 0f;
            int last = warn;
            for (int k = 0; k < rings; k++)
            {
                float rad = 2.5f + k * BoilStep * 2f;
                int when = warn + k * BoilBeat;
                m.Blow(PitLeviathanMark.Ring, p, me, me, rad + BoilBand, Mathf.Max(0.5f, rad - BoilBand), when, DamageDefOf.Burn, 5, 8, 15, 0f, Steam, null);
                last = when;
            }
            return last;
        }

        void StartBoil(Map map, PitLeviathanRecord r)
        {
            Pawn p = r.pawn;
            int last = Boil(map.GetComponent<PitLeviathanMap>(), p, Warn(r, BoilWarn), Enraged(r) ? BoilRings + 2 : BoilRings);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the boil*", Steam, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing claw = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ClawDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                claw = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (claw == null || !GenPlace.TryPlaceThing(claw, at, map, ThingPlaceMode.Near)) claw = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Steel", Rand.RangeInclusive(20, 35));
                Drop(map, at, "Silver", Rand.RangeInclusive(25, 45));
                Drop(map, at, "MealLavish", Rand.RangeInclusive(1, 2));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*...*", Blue, 3f);
            Find.LetterStack.ReceiveLetter("Old Blue is dead",
                "It lies on its back among the pots with its claws folded, and as the divers watch, the blue goes out of its shell, and it turns red all over, slowly, the way a lobster does in the pot. Every pot in the kitchen goes off the boil at once. It got out once. Not twice.\n\n"
                + "In its gut, as it was opened, was what had settled there from the kitchen over the years: pot handles and spoons and ladles, the good silver cutlery by the fistful, and a plate or two of something rich that it had taken off a stove and not got round to."
                + (claw != null ? " Your divers have mounted its crusher claw on a copper pot lid, as a plaque." : "")
                + "\n\nIts tail meat is fit for a thermidor in its own half-shell; or raw, sliced in the shell, still blue.",
                LetterDefOf.PositiveEvent, claw != null ? new LookTargets(claw) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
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
