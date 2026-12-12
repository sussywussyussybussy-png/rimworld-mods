// THE CHILDREN AT NIGHT (the user, 11 Dec: "Have the school get haunted by student souls that haunt the pawns at night,
// they work like shamblers"). After dark on the drowned school, while divers are down, the children get up out of the
// little desks (OS_PitFeature_SchoolDesk): pale student souls (OS_PitStudentSoul, an animal race with no meat, no blood
// and nothing to take), SoulsBase and SoulsPerDiver more for each diver, at most SoulsMost. Like shamblers:
//  - they are slow (MoveSpeed 1.7) and they do not stop: each is in the game's permanent manhunter state, and comes on
//    down the corridors after the divers, reaching up for a hand (a cold blunt touch);
//  - a diver one of them gets close to has "a cold little hand" (OS_PitThought_ColdHand, -3, stacks), at most once an
//    hour (ColdEvery);
//  - struck down, one does not die: it goes to chalk dust on the floor (no corpse, nothing to butcher or sell), divers
//    who see it have "it went to chalk dust" (-2), and an hour later (RiseAgain) a child gets up from a desk again;
//  - the school bell still works (PitSchool's detention, round 791): while detention lasts every soul stops, says
//    "yes, miss", and goes and sits at its desk; when it ends they get up again. And at night the bell can be rung once
//    more (a diver who stands at it BellLooks looks, once a night): the children go and sit at their desks for
//    PitSchool.DetentionTicks, and the ringer has "rang the school bell";
//  - they whisper as they go (Says), and at dawn they all go back into the walls.
// The first time ever, a letter (PitLog.soulsTold). Every 250 ticks from PitSchool.Tick. Not saved but for the souls
// themselves (a night's worth). ErrorOnce 81240001. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitSchoolSouls
    {
        public const string SoulDef = "OS_PitStudentSoul", DeskDef = "OS_PitFeature_SchoolDesk";
        public const string ColdThought = "OS_PitThought_ColdHand", DustThought = "OS_PitThought_ChalkDust";
        public const int SoulsBase = 6, SoulsPerDiver = 2, SoulsMost = 16, RiseAgain = 2500, ColdEvery = 2500;
        public const float ColdReach = 1.9f, SeeDust = 9f, SayChance = 0.05f;

        static readonly string[] Says =
        {
            "*is it home time?*", "*please, miss*", "*I didn't do it*", "*can I hold your hand?*", "*nobody came for me*",
            "*I know the answer*", "*it's ever so dark*", "*is my mum here?*", "*shh, he'll hear*", "*present*",
            "*I was good*", "*can we go now?*", "*my coat's on the peg*", "*the bell went*"
        };
        static readonly Color Chalk = new Color(0.82f, 0.88f, 1f);

        class Night
        {
            public bool rose;
            public readonly List<int> rise = new List<int>();               // ticks at which a child gets up again
            public readonly Dictionary<int, int> cold = new Dictionary<int, int>();   // diver -> last cold hand
            public readonly HashSet<int> seated = new HashSet<int>();         // souls that said "yes, miss" this detention
            public bool rung;                                                 // the bell rung tonight
            public int sitUntil;                                              // and the children at their desks until
            public readonly Dictionary<int, int> atBell = new Dictionary<int, int>();
        }
        static readonly Dictionary<int, Night> nights = new Dictionary<int, Night>();

        static Night Of(Map map)
        {
            Night n;
            if (!nights.TryGetValue(map.uniqueID, out n)) { n = new Night(); nights[map.uniqueID] = n; }
            return n;
        }

        public static void Tick(Map map)
        {
            try
            {
                ThingDef race = DefDatabase<ThingDef>.GetNamedSilentFail(SoulDef);
                PawnKindDef kind = DefDatabase<PawnKindDef>.GetNamedSilentFail(SoulDef);
                if (map == null || race == null || kind == null) return;
                Night n = Of(map);
                List<Pawn> souls = Souls(map, race);
                if (!PitBiomes.NightNow())
                {
                    if (souls.Count > 0) Dawn(map, souls);
                    n.rose = false; n.rise.Clear(); n.seated.Clear(); n.rung = false; n.sitUntil = 0; n.atBell.Clear();
                    return;
                }
                IReadOnlyList<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
                if (divers.Count == 0) return;
                if (!n.rose)
                {
                    n.rose = true;
                    if (souls.Count == 0) { Rise(map, kind, Math.Min(SoulsMost, SoulsBase + SoulsPerDiver * divers.Count), true); souls = Souls(map, race); }
                }
                int now = Find.TickManager.TicksGame;
                for (int i = n.rise.Count - 1; i >= 0; i--)
                    if (now >= n.rise[i]) { n.rise.RemoveAt(i); Rise(map, kind, 1, false); }
                souls = Souls(map, race);
                NightBell(map, n, divers, now, souls.Count);
                bool detention = PitSchool.Detention(map) || now < n.sitUntil;
                if (!detention) n.seated.Clear();
                for (int i = 0; i < souls.Count; i++)
                {
                    Pawn s = souls[i];
                    if (s.Downed) { Dust(s, map, n, now); continue; }
                    if (detention) { Sit(s, map, n); continue; }
                    if (!s.InMentalState) s.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true);
                    if (Rand.Chance(SayChance)) MoteMaker.ThrowText(s.DrawPos, map, Says.RandomElement(), Chalk, 3.5f);
                }
                Corpses(map, race, n, now);
                Cold(map, souls, divers, n, now, detention);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the children at night: " + e, 81240001); }
        }

        // the bell at night: once a night, a diver who stands at it rings it, and the children go and sit at their desks
        static void NightBell(Map map, Night n, IReadOnlyList<Pawn> divers, int now, int souls)
        {
            if (n.rung || souls == 0) return;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(PitSchool.BellDef);
            List<Thing> bells = bd == null ? null : map.listerThings.ThingsOfDef(bd);
            if (bells == null || bells.Count == 0) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn d = divers[i];
                if (d.Downed) continue;
                Thing bell = null;
                for (int k = 0; k < bells.Count; k++) if (bells[k].Position.InHorDistOf(d.Position, PitSchool.Reach)) { bell = bells[k]; break; }
                if (bell == null) { n.atBell.Remove(d.thingIDNumber); continue; }
                int looks;
                n.atBell.TryGetValue(d.thingIDNumber, out looks);
                n.atBell[d.thingIDNumber] = ++looks;
                if (looks < PitSchool.BellLooks) continue;
                n.rung = true;
                n.sitUntil = now + PitSchool.DetentionTicks;
                MoteMaker.ThrowText(bell.DrawPos, map, "*CLANG, CLANG, CLANG*", 4f);
                PitThoughts.Give(d, "OS_PitThought_RangTheBell");
                Messages.Message(d.LabelShort + " rang the school bell in the dark. All through the drowned school the children stopped where they were, and turned, and went back to their desks, and sat with their hands folded. Not for long.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static List<Pawn> Souls(Map map, ThingDef race)
        {
            var l = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++) if (all[i].def == race && !all[i].Dead) l.Add(all[i]);
            return l;
        }

        static IntVec3 DeskCell(Map map, out Thing desk)
        {
            desk = null;
            ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DeskDef);
            List<Thing> desks = dd == null ? null : map.listerThings.ThingsOfDef(dd);
            IntVec3 c;
            for (int t = 0; desks != null && desks.Count > 0 && t < 12; t++)
            {
                Thing d = desks.RandomElement();
                if (CellFinder.TryFindRandomCellNear(d.Position, map, 2, x => x.Standable(map) && x.GetFirstPawn(map) == null, out c)) { desk = d; return c; }
            }
            if (CellFinder.TryFindRandomCellNear(map.Center, map, 40, x => x.Standable(map) && x.GetFirstPawn(map) == null, out c)) return c;
            return IntVec3.Invalid;
        }

        static void Rise(Map map, PawnKindDef kind, int count, bool first)
        {
            Pawn one = null;
            for (int i = 0; i < count; i++)
            {
                Thing desk;
                IntVec3 c = DeskCell(map, out desk);
                if (!c.IsValid) break;
                Pawn s = PawnGenerator.GeneratePawn(kind, null);
                if (s == null) break;
                GenSpawn.Spawn(s, c, map, Rot4.South);
                FleckMaker.ThrowDustPuff(c, map, 1.2f);
                s.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true);
                if (one == null) one = s;
            }
            if (one == null) return;
            PitLog log = PitLog.Get;
            if (first && log != null && !log.soulsTold)
            {
                log.soulsTold = true;
                Find.LetterStack.ReceiveLetter("The children",
                    "It is dark in the drowned school, and the children are getting up from their desks.\n\nThey are pale, and they are not quite there below the knee, and they move very slowly, the way you walk in a dream. They are looking for someone to take them home. When they find a grown-up they reach up for their hand, and their hands are so cold.\n\nThey do not stay down if they are struck down: they go to chalk dust, and an hour later another one gets up. The school bell still rings for them. At dawn they go back into the walls.",
                    LetterDefOf.ThreatSmall, new LookTargets(one));
            }
            else if (first) Messages.Message("Night in the drowned school: the children are getting up from their desks.", new LookTargets(one), MessageTypeDefOf.ThreatSmall, false);
        }

        static void Dust(Pawn s, Map map, Night n, int now)
        {
            IntVec3 at = s.Position;
            FleckMaker.ThrowDustPuff(at, map, 2f);
            MoteMaker.ThrowText(s.DrawPos, map, "*chalk dust*", Chalk, 3.5f);
            s.Destroy(DestroyMode.Vanish);
            n.rise.Add(now + RiseAgain);
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
                if (!d.Downed && d.Position.InHorDistOf(at, SeeDust) && GenSight.LineOfSight(d.Position, at, map)) PitThoughts.Give(d, DustThought);
        }

        // killed outright, before it could fall: the same, from the corpse
        static void Corpses(Map map, ThingDef race, Night n, int now)
        {
            ThingDef cd = race.race != null ? race.race.corpseDef : null;
            if (cd == null) return;
            List<Thing> corpses = map.listerThings.ThingsOfDef(cd);
            for (int i = corpses.Count - 1; i >= 0; i--)
            {
                Thing c = corpses[i];
                if (!c.Spawned) continue;
                FleckMaker.ThrowDustPuff(c.Position, map, 2f);
                c.Destroy(DestroyMode.Vanish);
                n.rise.Add(now + RiseAgain);
            }
        }

        static void Sit(Pawn s, Map map, Night n)
        {
            if (s.InMentalState) s.MentalState.RecoverFromState();
            if (n.seated.Add(s.thingIDNumber)) MoteMaker.ThrowText(s.DrawPos, map, "*yes, miss*", Chalk, 3.5f);
            if (s.CurJobDef == JobDefOf.Wait || s.CurJobDef == JobDefOf.Goto) return;
            Thing desk;
            IntVec3 c = DeskCell(map, out desk);
            Job j = c.IsValid && !c.InHorDistOf(s.Position, 3f) ? JobMaker.MakeJob(JobDefOf.Goto, c) : JobMaker.MakeJob(JobDefOf.Wait, 600);
            s.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        static void Cold(Map map, List<Pawn> souls, IReadOnlyList<Pawn> divers, Night n, int now, bool detention)
        {
            if (detention) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn d = divers[i];
                if (d.Downed) continue;
                int last;
                if (n.cold.TryGetValue(d.thingIDNumber, out last) && now - last < ColdEvery) continue;
                for (int k = 0; k < souls.Count; k++)
                {
                    if (souls[k].Destroyed || souls[k].Downed || !souls[k].Position.InHorDistOf(d.Position, ColdReach)) continue;
                    n.cold[d.thingIDNumber] = now;
                    PitThoughts.Give(d, ColdThought);
                    MoteMaker.ThrowText(d.DrawPos, map, "*a cold little hand*", Chalk, 3.5f);
                    break;
                }
            }
        }

        static void Dawn(Map map, List<Pawn> souls)
        {
            Pawn any = null;
            for (int i = 0; i < souls.Count; i++)
            {
                if (souls[i].Destroyed) continue;
                FleckMaker.ThrowDustPuff(souls[i].Position, map, 1.5f);
                if (any == null) any = souls[i];
                souls[i].Destroy(DestroyMode.Vanish);
            }
            if (any != null) Messages.Message("Dawn: the children have gone back into the walls of the drowned school.", MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
