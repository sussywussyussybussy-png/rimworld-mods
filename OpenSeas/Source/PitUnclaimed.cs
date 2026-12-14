// THE UNCLAIMED (Design/PitLeviathans.md, the fifty-second natural leviathan; the lost property office's, 14 Dec). A
// hermit crab grown as big as a cart, that has taken for its shell a steamer trunk out of the stores, studded with
// labels of hotels and liners, and has decorated itself the way decorator crabs do with everything nobody came back
// for: umbrellas furled and open stuck all over the lid, a bicycle wheel, gloves, a bowler hat, a birdcage, tickets
// hanging off it on strings. Two great claws, one bigger, red and white like a porter's barrow, come out of the open
// trunk, and its stalked eyes look over the lid. The little thimble hermits of the office are its brood.
//
//  WHY IT COMES: by itself while divers are in the office (Drift every check), more at closing time, five to seven, when
//    the office shut its doors (ClosingDrift); sooner when divers take apart the umbrella stands, the heaps of lost
//    things, the shelves, the sorting tables, the ledger desks, the counter bells, the bicycles, the porters' trolleys,
//    the baskets of odd gloves or the dummy (+TakeBuild; PitSalvage), because every one of them is its; soonest when they
//    kill a thimble hermit, one of its brood (+KinBuild; FishSwim.cs). At OmenBuild (two less once it has been driven
//    off), the omen: every counter bell on the floor rings at once, the gasoliers go down and up, and somewhere in the
//    stores a great many luggage labels rustle on their strings as if something very large were turning round.
//  MOVES (every MoveGap ticks or so, MoveGapEnraged enraged; warnings three fifths as long enraged):
//    - THE BROLLIES: a diver within BrollyReach, three times in five: the umbrellas stuck all over its trunk spring open
//      at once and fly off in rings round it, BrollyRings of them going out a beat apart, each ring BrollyN umbrellas
//      with the gap turned half a step from the last (stab 7-11, a stun of 30); enraged, more rings. Stand in a gap,
//      then step into the next.
//    - THE LUGGAGE: a diver within LuggageReach, three times in five: it flings the cases off its back at the diver,
//      volleys of LuggageLanes lanes in a fan, each volley turned a little from the last (blunt 8-13, a stun of 40);
//      enraged, a volley more. Step between the lanes, and again.
//    - THE TICKETS: otherwise: it shakes itself and the claim tickets hanging off it come down round the diver on a
//      chequerboard, the black squares first and then the white (cut 6-10, a stun of 30); enraged, the black again
//      after. Stand on a white square, then on a black one.
//  SIGNATURE (the framework's): THE SHELVES: the store's shelving comes down across the diver one bay after another,
//    long bars falling in turn from one side to the other (blunt 10-15, a stun of 50); from the second phase, the bays
//    across after; at its last stand, the tickets after. Walk with the falling shelves, behind the last one down.
//    It fights to the end (provoked as it comes; the framework will not let it leave once provoked).
//  ITS DISHES (PitLeviathanDishes.cs): unclaimed thermidor (the meat of its great claw baked back in the claw with
//    mustard and cheese, the claw served in a hat box; cooked, a stove too), and for a day its eater feels found, the
//    way a lost thing does when it is claimed (OS_PitUnclaimedFound: mental break threshold -0.04); lost and found
//    chirashi (its soft tail meat raw over rice with everything else scattered across it, never two of a kind; raw),
//    and for a day its eater takes in whatever they come across (OS_PitUnclaimedFoundAgain: learning +0.08).
//  SLAIN: its trunk, the steamer trunk it lived in, labels and all, with one of its own claws laid on the lid
//    (OS_PitUnclaimedTrunk), and what it had gathered: cloth 50-80 (the coats and the umbrellas), silver 30-60 (the
//    purses), steel 30-50 (the bicycles and the birdcage) and gold 6-14 (the rings).
//
// ErrorOnce 81241763 (the kill, in FishSwim.cs), 81241764 (taken, in PitSalvage), 81241765 (its moves); 81241766 its
// dishes. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Unclaimed : PitLeviathan
    {
        public override string Key { get { return "Unclaimed"; } }
        public override string Biome { get { return "Lost"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Unclaimed"; } }
        public override string BroodCall { get { return "raps on the lid of its trunk, and the thimble hermits come running out of the shelves to it"; } }

        public const string FishDef = "Fish_Pit_Unclaimed", HeadDef = "OS_PitUnclaimedTrunk", KinFish = "Fish_Pit_ThimbleHermit";
        public const float OmenBuild = 6f, Drift = 0.006f, ClosingDrift = 0.01f, TakeBuild = 1f, KinBuild = 0.5f;
        public const float Reach = 42f, BrollyReach = 12f, BrollyStep = 3.2f, BrollyR = 1.1f;
        public const float LuggageReach = 26f, LuggageLen = 22f, LuggageHalf = 0.9f, LuggageSpread = 50f, LuggageTurn = 9f;
        public const float TicketSquare = 2.6f, TicketHalfSize = 4;
        public const float ShelfLen = 26f, ShelfHalf = 1.0f, ShelfGap = 3.4f;
        public const int MoveGap = 520, MoveGapEnraged = 340;
        public const int BrollyWarn = 70, BrollyRings = 4, BrollyRingsEnraged = 6, BrollyN = 10, BrollyBeat = 18;
        public const int LuggageWarn = 80, LuggageLanes = 5, LuggageVolleys = 3, LuggageBeat = 22;
        public const int TicketWarn = 90, TicketBeat = 40;
        public const int SigWarn = 140, Shelves = 7, ShelfBeat = 14;
        static readonly Color Brolly = new Color(0.35f, 0.35f, 0.45f), Leather = new Color(0.65f, 0.4f, 0.2f), Ticket = new Color(0.95f, 0.85f, 0.6f), Oak = new Color(0.55f, 0.4f, 0.25f);

        static bool InTheOffice(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Lost";
        }

        static void Add(Map map, IntVec3 at, float add, string mote)
        {
            PitLeviathanRecord r = PitLeviathans.Rec("Unclaimed");
            if (r == null || r.slain > 0 || r.state != PitLeviathanRecord.Asleep) return;
            r.build += add;
            if (at.IsValid) MoteMaker.ThrowText(at.ToVector3Shifted() + new Vector3(0f, 0f, 0.8f), map, mote, Ticket, 3f);
        }

        // From CompPitSalvage: anything of the lost property office's taken apart.
        public static void Taken(Map map, IntVec3 at, string defName)
        {
            if (!InTheOffice(map) || defName == null) return;
            if (defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) defName = defName.Substring(14);
            if (defName == "UmbrellaStand" || defName == "LostHeap" || defName == PitLost.Shelf.Replace("OS_PitFeature_", "") || defName == "SortingTable" || defName == "LedgerDesk"
                || defName == "CounterBell" || defName == "LostBicycles" || defName == "LostTrolley" || defName == "OddGloves" || defName == "LostDummy")
                Add(map, at, TakeBuild, "*somewhere, a label rustles*");
        }

        // From FishPawn.Kill: a thimble hermit, one of its brood, killed in the office.
        public static void Killed(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Faction != null || f.Fish.defName != KinFish) return;
            Map map = f.MapHeld;
            if (!InTheOffice(map)) return;
            Add(map, f.PositionHeld, KinBuild, "*a bell rings in the stores*");
        }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            int now = Find.TickManager.TicksGame;
            if (r.state == PitLeviathanRecord.Asleep)
            {
                if (map.mapPawns.FreeColonistsSpawned.Count > 0)
                {
                    int h = GenLocalDate.HourOfDay(map);
                    r.build += Drift + (h >= 17 && h < 19 ? ClosingDrift : 0f);
                }
                float mark = r.drivenOff > 0 ? OmenBuild - 2f : OmenBuild;
                if (r.build < mark) return;
                r.state = PitLeviathanRecord.Omen; r.omenTick = now;
                List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*ding*", Ticket, 2.5f);
                Messages.Message("Every counter bell in the lost property office has rung at once, and the gasoliers have gone down and come up again, and somewhere back in the stores a great many luggage labels are rustling on their strings, as if something very large were turning round among the shelves.",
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
                Find.LetterStack.ReceiveLetter(r.scarred ? "The Unclaimed returns" : "The Unclaimed",
                    (r.scarred
                        ? "The Unclaimed has come back out of the stores in a new trunk, its claw grown back smaller and paler where your divers broke it, and new umbrellas stuck all over the lid.\n\n"
                        : "Out of the stores, between the shelves, has come a hermit crab as big as a cart, living in a steamer trunk studded with the labels of hotels and liners, and stuck all over with everything nobody came back for: umbrellas furled and open, a bicycle wheel, gloves, a bowler hat, a birdcage, tickets on strings. Two great claws come out of the open trunk, red and white like a porter's barrow, and its stalked eyes look at your divers over the lid. The little thimble hermits are its brood. Divers will call it the Unclaimed.\n\n")
                    + "Near, the umbrellas spring off its trunk in rings: stand in a gap, then step into the next. Further off, it flings its cases at you in fans: step between the lanes, and again. Far off, it shakes the claim tickets off itself down round you on a chequerboard: stand on a white square, then on a black one.\n\n"
                    + "When it brings the shelves down, they fall across you one bay after another: walk with them, behind the last one down.\n\n"
                    + "It has not come to be driven off. Everything here is its, and nobody else's, now.",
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

        // THE SHELVES: long bars across the diver falling one after another from one side; across after; the tickets after
        public override void Signature(Map map, PitLeviathanRecord r, PitLeviathanMap m, Pawn target, int phase)
        {
            Pawn p = r.pawn;
            Vector3 c = target != null ? target.DrawPos : p.DrawPos; c.y = 0f;
            float a0 = Rand.Range(0f, 180f);
            int last = Bays(m, p, c, a0, SigWarn);
            if (phase >= 2) last = Mathf.Max(last, Bays(m, p, c, a0 + 90f, last + 24));
            if (phase >= 3) last = Mathf.Max(last, Tickets(m, p, c, last + 30, true));
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 2f), map, "*the shelves come down*", Oak, 3.5f);
        }

        static int Bays(PitLeviathanMap m, Pawn p, Vector3 c, float ang, int warn)
        {
            Vector3 along = Vector3Utility.FromAngleFlat(ang);
            Vector3 across = new Vector3(along.z, 0f, -along.x);
            int last = warn;
            for (int k = 0; k < Shelves; k++)
            {
                Vector3 o = c + across * ((k - (Shelves - 1) * 0.5f) * ShelfGap);
                int when = warn + k * ShelfBeat;
                m.Blow(PitLeviathanMark.Lane, p, o - along * (ShelfLen * 0.5f), o + along * (ShelfLen * 0.5f), ShelfHalf, 0f, when, DamageDefOf.Blunt, 10, 15, 50, 0f, Oak, null);
                last = when;
            }
            return last;
        }

        // the brollies: rings of umbrellas out from it, each turned half a step from the last
        void StartBrollies(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            int rings = Enraged(r) ? BrollyRingsEnraged : BrollyRings;
            int warn = Warn(r, BrollyWarn);
            int last = warn;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            for (int k = 0; k < rings; k++)
            {
                float rad = 3f + k * BrollyStep;
                int when = warn + k * BrollyBeat;
                float turn = (k % 2 == 0 ? 0f : 0.5f) * 360f / BrollyN;
                for (int i = 0; i < BrollyN; i++)
                {
                    if (i == 0 && k % 2 == 0) continue;     // the gap toward the diver on the even rings, turned on the odd
                    Vector3 at = me + Vector3Utility.FromAngleFlat(a0 + turn + i * 360f / BrollyN) * rad;
                    m.Blow(PitLeviathanMark.Disc, p, at, at, BrollyR, 0f, when, DamageDefOf.Stab, 7, 11, 30, 0f, i % 2 == 0 ? Brolly : Ticket, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the umbrellas spring open*", Brolly, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the luggage: volleys of lanes in a fan at the diver, each turned a little from the last
        void StartLuggage(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 me = p.DrawPos; me.y = 0f;
            float a0 = Toward(p, target.DrawPos).AngleFlat();
            int volleys = LuggageVolleys + (Enraged(r) ? 1 : 0);
            int warn = Warn(r, LuggageWarn);
            int last = warn;
            for (int v = 0; v < volleys; v++)
            {
                int when = warn + v * LuggageBeat;
                float turn = (v % 2 == 0 ? -1f : 1f) * LuggageTurn * ((v + 1) / 2);
                for (int k = 0; k < LuggageLanes; k++)
                {
                    float ang = a0 + turn - LuggageSpread * 0.5f + k * LuggageSpread / (LuggageLanes - 1);
                    Vector3 dir = Vector3Utility.FromAngleFlat(ang);
                    m.Blow(PitLeviathanMark.Lane, p, me + dir * 1.5f, me + dir * LuggageLen, LuggageHalf, 0f, when, DamageDefOf.Blunt, 8, 13, 40, 0f, Leather, null);
                }
                last = when;
            }
            Face(p, target.DrawPos);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the cases fly*", Leather, 3f);
            r.nextMove = Find.TickManager.TicksGame + last;
        }

        // the tickets: a chequerboard of discs round the diver, the black squares, then the white, enraged the black again
        static int Tickets(PitLeviathanMap m, Pawn p, Vector3 c, int warn, bool mad)
        {
            int n = (int)TicketHalfSize, last = warn;
            for (int wave = 0; wave < (mad ? 3 : 2); wave++)
            {
                int when = warn + wave * TicketBeat;
                for (int x = -n; x <= n; x++)
                    for (int z = -n; z <= n; z++)
                    {
                        if (((x + z) & 1) != (wave & 1)) continue;
                        Vector3 at = c + new Vector3(x * TicketSquare, 0f, z * TicketSquare);
                        m.Blow(PitLeviathanMark.Disc, p, at, at, TicketSquare * 0.55f, 0f, when, DamageDefOf.Cut, 6, 10, 30, 0f, Ticket, null);
                    }
                last = when;
            }
            return last;
        }

        void StartTickets(Map map, PitLeviathanRecord r, Pawn target)
        {
            Pawn p = r.pawn;
            PitLeviathanMap m = map.GetComponent<PitLeviathanMap>();
            Vector3 c = target.DrawPos; c.y = 0f;
            int last = Tickets(m, p, c, Warn(r, TicketWarn), Enraged(r));
            Face(p, c);
            Hold(p, last);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 1.8f), map, "*the tickets come down*", Ticket, 3f);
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
                Drop(map, at, "Cloth", Rand.RangeInclusive(50, 80));
                Drop(map, at, "Silver", Rand.RangeInclusive(30, 60));
                Drop(map, at, "Steel", Rand.RangeInclusive(30, 50));
                Drop(map, at, "Gold", Rand.RangeInclusive(6, 14));
            }
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && i < 6; i++) MoteMaker.ThrowText(ours[i].DrawPos + new Vector3(0f, 0f, 1f), map, "*every bell rings, once*", Ticket, 3f);
            Find.LetterStack.ReceiveLetter("The Unclaimed is claimed",
                "It has drawn back into its trunk and the lid has come down on it, and every counter bell in the office has rung once, softly, and stopped. The thimble hermits have come out of the shelves and climbed up on the lid.\n\n"
                + "Out of the trunk and off its back has come all it gathered: coats and umbrellas, purses, bicycles and a birdcage, a little heap of rings."
                + (head != null ? " Your divers have dragged the trunk itself out, labels and all, and laid one of its claws across the lid." : "")
                + "\n\nBake its great claw back in the claw and you will feel, for a day, as a lost thing feels when it is claimed; eat its tail raw over rice and you will take in whatever you come across.",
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
                    Messages.Message("The Unclaimed has dragged its trunk back into the stores between the shelves, and the labels have stopped rustling. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            Pawn target = GrottoBull.Nearest(map, p.DrawPos);
            if (r.move != 0 || target == null || now < r.nextMove) return;
            float dist = (target.DrawPos - p.DrawPos).magnitude;
            if (dist > Reach + 20f) return;
            try
            {
                if (dist <= BrollyReach && Rand.Chance(0.6f)) StartBrollies(map, r, target);
                else if (dist <= LuggageReach && Rand.Chance(0.6f)) StartLuggage(map, r, target);
                else StartTickets(map, r, target);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Unclaimed's moves: " + e, 81241765); }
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
