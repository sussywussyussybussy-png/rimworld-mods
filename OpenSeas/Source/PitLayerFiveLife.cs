// LAYER FIVE'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). Four
// creatures join the fifth layer, the deep dark one, one to each of its seasons, and each one does a thing of its own.
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved), like the layers above.
//
//  - THE DAGGERTOOTH (the pressing dark, by day). A long slim silver fish with one great fang in its lower jaw, that
//    lies still in the dark and bites a piece clean out of whatever fish goes by. A wild fish that is no hunter, no
//    bigger than three times the daggertooth's size, coming within two and a half cells of one is bitten ("SNIP",
//    10 cut) and swims off hurt, and the daggertooth darts away the other way. Where one hunts there are wounded
//    fish, easier to take. Once every fifty seconds or so each. The first time, a message.
//  - THE ATOLLA (the glowing curtain, at night). A deep red crown jelly with a burglar alarm: when a hunter comes
//    within two cells of it, it sets off a pinwheel of blue light round its rim ("ALARM"), and the biggest other
//    hunter within sixteen cells, if it is bigger than the first, comes for the first hunter: it swims to it and
//    bites (12 bite, "CHOMP") if it gets there within a minute or so; the first hunter turns away from the atolla.
//    Once every forty seconds or so each. The first time a bigger one answers, a message.
//  - THE COFFINFISH (the brine lake, by day). A sea toad: a round boxy fish, pink and orange, that walks the brine's
//    shore on its arm-like fins. A hunter within two cells has it gulp water and blow itself up into a ball too big
//    to bite ("PUFF"); the hunter gives up and turns away, and the coffinfish holds its breath for a minute or so
//    before it can do it again. The first time, a message.
//  - THE GIANT PYROSOME (the sponge cathedral, at night). A fire-body (a giant kin of the censer pyrosome): a tube of jelly as long as a person, made of
//    thousands of little animals, each with a point of blue-green light. A diver who comes within a cell and a half
//    sets it glowing ("glows"), and the light passes to every other pyrosome within ten cells; a hunter within five
//    cells of any one that lights is dazzled (a second's stun), its eyes made for the dark. A diver who lights one
//    has a good memory of it (OS_PitPyrosomeGlow, +4, a day; once a day a diver). Once every fifteen seconds or so
//    each. The first time, a message.
//
// ErrorOnce 81241104 to 81241105. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerFiveLife
    {
        public const string Dagger = "Fish_Pit_Daggertooth", Atolla = "Fish_Pit_Atolla", Coffinfish = "Fish_Pit_Coffinfish", Pyrosome = "Fish_Pit_Pyrosome";
        public const string PyrosomeMemory = "OS_PitPyrosomeGlow";
        public const float SnipReach = 2.5f, SnipSize = 3f, AlarmReach = 2f, AlarmCall = 16f, Bite = 1.6f, PuffReach = 2f, LightReach = 1.5f, LightPass = 10f, DazzleReach = 5f;
        public const int SnipRest = 3000, SnipDamage = 10, AlarmRest = 2400, CallFor = 3600, CallBite = 12, PuffRest = 3600, LightRest = 900, DazzleStun = 60, GlowRest = 60000;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> called = new Dictionary<int, int>();     // answering hunter id -> the hunter it is after
        static readonly Dictionary<int, int> callEnds = new Dictionary<int, int>();   // answering hunter id -> tick it gives up
        static readonly Dictionary<int, int> glowed = new Dictionary<int, int>();     // diver id -> tick a pyrosome last lit for them
        static bool snipTold, alarmTold, puffTold, glowTold;
        static Map last;

        static readonly Color Silver = new Color(0.9f, 0.92f, 0.96f), Blue = new Color(0.5f, 0.75f, 1f), Puff = new Color(1f, 0.75f, 0.6f), Fire = new Color(0.45f, 1f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); called.Clear(); callEnds.Clear(); glowed.Clear(); snipTold = alarmTold = puffTold = glowTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            if (called.Count > 0)
            {
                try { Answer(all, now); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer five's new life (the atolla's answer): " + e, 81241104); called.Clear(); callEnds.Clear(); }
            }
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Dagger && d != Atolla && d != Coffinfish && d != Pyrosome) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || Stunned(f)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Dagger) Snip(f, all, now);
                    else if (d == Atolla) Alarm(f, all, now);
                    else if (d == Coffinfish) PuffUp(f, all, now);
                    else Light(f, all, mine, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer five's new life (" + d + "): " + e, 81241105); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
        }

        static bool Stunned(Pawn p)
        {
            return p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned;
        }

        static bool Wild(FishPawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Faction == null;
        }

        // a hunter: a wild predator that is not a leviathan
        static bool Hunter(FishPawn f)
        {
            return Wild(f) && f.RaceProps.predator && PitLeviathan.Of(f) == null;
        }

        static FishPawn HunterNear(IReadOnlyList<Pawn> all, FishPawn me, float r)
        {
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && f != me && Hunter(f) && f.Position.InHorDistOf(me.Position, r)) return f;
            }
            return null;
        }

        static FishPawn ById(IReadOnlyList<Pawn> all, int id)
        {
            for (int i = 0; i < all.Count; i++) if (all[i].thingIDNumber == id) return all[i] as FishPawn;
            return null;
        }

        static void Stun(Pawn p, int ticks, Thing by)
        {
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, by, false, true, false);
        }

        static void TurnAway(FishPawn f, IntVec3 from, int far)
        {
            if (f.jobs == null || f.InMentalState) return;
            IntVec3 d = f.Position - from;
            if (d.x == 0 && d.z == 0) d = new IntVec3(Rand.Bool ? 1 : -1, 0, Rand.Bool ? 1 : -1);
            IntVec3 away = f.Position + new IntVec3(Math.Sign(d.x) * far, 0, Math.Sign(d.z) * far);
            if (away.InBounds(f.Map) && away.Standable(f.Map) && f.CanReach(away, PathEndMode.OnCell, Danger.Deadly))
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, away), JobCondition.InterruptForced);
        }

        // ---- the daggertooth: bites a piece out of a passing fish and darts off
        static void Snip(FishPawn k, IReadOnlyList<Pawn> all, int now)
        {
            FishPawn prey = null; float pd = 1e9f;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == k || !Wild(f) || f.RaceProps.predator || PitLeviathan.Of(f) != null || f.Fish.defName == Dagger) continue;
                if (f.BodySize > k.BodySize * SnipSize) continue;
                float dd = (f.Position - k.Position).LengthHorizontalSquared;
                if (dd > SnipReach * SnipReach || dd >= pd) continue;
                prey = f; pd = dd;
            }
            if (prey == null) return;
            rest[k.thingIDNumber] = now + SnipRest + Rand.Range(-300, 300);
            string what = prey.LabelShort;
            Map map = k.Map;
            if (k.rotationTracker != null) k.rotationTracker.FaceTarget(prey);
            MoteMaker.ThrowText(prey.DrawPos, map, "SNIP", Silver, 3f);
            prey.TakeDamage(new DamageInfo(DamageDefOf.Cut, SnipDamage, 0.5f, -1f, k));
            if (!prey.Dead && prey.Spawned && !prey.Downed) TurnAway(prey, k.Position, 5);
            TurnAway(k, prey.Position, 6);
            if (!snipTold)
            {
                snipTold = true;
                Messages.Message("A daggertooth in the pressing dark came out of nowhere at a passing " + what + " and bit a piece clean out of it with the one great fang in its jaw, and was gone again. Where one hunts there are wounded fish about, easier to take.",
                    new LookTargets(prey.Spawned ? (Thing)prey : k), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---- the atolla: sets off its alarm, and a bigger hunter comes for the one that was after it
        static void Alarm(FishPawn a, IReadOnlyList<Pawn> all, int now)
        {
            FishPawn first = HunterNear(all, a, AlarmReach);
            if (first == null) return;
            rest[a.thingIDNumber] = now + AlarmRest;
            Map map = a.Map;
            MoteMaker.ThrowText(a.DrawPos, map, "ALARM", Blue, 3f);
            FleckMaker.ThrowLightningGlow(a.DrawPos, map, 2.5f);
            TurnAway(first, a.Position, 4);
            FishPawn big = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == first || !Hunter(f) || f.BodySize <= first.BodySize || !f.Position.InHorDistOf(a.Position, AlarmCall)) continue;
                if (called.ContainsKey(f.thingIDNumber)) continue;
                if (big == null || f.BodySize > big.BodySize) big = f;
            }
            if (big == null) return;
            called[big.thingIDNumber] = first.thingIDNumber;
            callEnds[big.thingIDNumber] = now + CallFor;
            MoteMaker.ThrowText(big.DrawPos, map, "!", Blue, 2.5f);
            if (!alarmTold)
            {
                alarmTold = true;
                Messages.Message("An atolla in the glowing curtain set off its alarm when a " + first.LabelShort + " came for it: a wheel of blue light running round its rim, seen a long way off in the dark. A " + big.LabelShort + " has seen it, and is coming for whatever set it off.",
                    new LookTargets(big), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // the bigger hunters the atollas called: each goes to the one that set the alarm off, and bites it if it gets there
        static void Answer(IReadOnlyList<Pawn> all, int now)
        {
            List<int> done = null;
            foreach (KeyValuePair<int, int> kv in called)
            {
                FishPawn big = ById(all, kv.Key), prey = ById(all, kv.Value);
                int ends;
                callEnds.TryGetValue(kv.Key, out ends);
                bool over = big == null || prey == null || !Hunter(big) || prey.Dead || !prey.Spawned || now > ends || big.Map != prey.Map;
                if (!over && !Stunned(big))
                {
                    if (prey.Position.InHorDistOf(big.Position, Bite))
                    {
                        if (big.rotationTracker != null) big.rotationTracker.FaceTarget(prey);
                        MoteMaker.ThrowText(prey.DrawPos, prey.Map, "CHOMP", Blue, 3f);
                        prey.TakeDamage(new DamageInfo(DamageDefOf.Bite, CallBite, 0.5f, -1f, big));
                        over = true;
                    }
                    else if (big.jobs != null && !big.InMentalState && big.CurJobDef != JobDefOf.AttackMelee && big.CanReach(prey, PathEndMode.Touch, Danger.Deadly)
                             && (big.CurJobDef != JobDefOf.Goto || big.CurJob == null || !big.CurJob.targetA.Cell.InHorDistOf(prey.Position, 2f)))
                        big.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, prey.Position), JobCondition.InterruptForced);
                }
                if (over) { if (done == null) done = new List<int>(); done.Add(kv.Key); }
            }
            if (done != null) foreach (int id in done) { called.Remove(id); callEnds.Remove(id); }
        }

        // ---- the coffinfish: blows itself up into a ball too big to bite
        static void PuffUp(FishPawn c, IReadOnlyList<Pawn> all, int now)
        {
            FishPawn hunter = HunterNear(all, c, PuffReach);
            if (hunter == null) return;
            rest[c.thingIDNumber] = now + PuffRest;
            MoteMaker.ThrowText(c.DrawPos, c.Map, "PUFF", Puff, 3f);
            TurnAway(hunter, c.Position, 5);
            if (!puffTold)
            {
                puffTold = true;
                Messages.Message("A coffinfish on the shore of the brine lake gulped water and blew itself up into a ball too big to bite when a " + hunter.LabelShort + " came for it, and the hunter gave it up. It can hold its breath like that for minutes.",
                    new LookTargets(c), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---- the pyrosome: a diver sets it glowing, and the light passes from one to the next
        static void Light(FishPawn p, IReadOnlyList<Pawn> all, List<FishPawn> mine, int now)
        {
            Pawn diver = null;
            for (int i = 0; i < all.Count && diver == null; i++) if (Diver(all[i]) && all[i].Position.InHorDistOf(p.Position, LightReach)) diver = all[i];
            if (diver == null) return;
            Map map = p.Map;
            // the light passes to the others near it, and all of them light up at once
            List<FishPawn> lit = new List<FishPawn>();
            lit.Add(p);
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn o = mine[i];
                if (o == p || o.Fish.defName != Pyrosome || !o.Spawned || o.Dead || o.Downed || !o.Position.InHorDistOf(p.Position, LightPass)) continue;
                lit.Add(o);
            }
            for (int k = 0; k < lit.Count; k++)
            {
                rest[lit[k].thingIDNumber] = now + LightRest;
                MoteMaker.ThrowText(lit[k].DrawPos, map, "glows", Fire, 2.5f);
                FleckMaker.ThrowLightningGlow(lit[k].DrawPos, map, 2f);
            }
            // a hunter near any of them has its dark-made eyes dazzled
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn h = all[i] as FishPawn;
                if (h == null || !Hunter(h)) continue;
                for (int k = 0; k < lit.Count; k++)
                    if (h.Position.InHorDistOf(lit[k].Position, DazzleReach)) { Stun(h, DazzleStun, lit[k]); break; }
            }
            ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(PyrosomeMemory);
            int t;
            if (memory != null && diver.needs != null && diver.needs.mood != null && (!glowed.TryGetValue(diver.thingIDNumber, out t) || now - t >= GlowRest))
            {
                glowed[diver.thingIDNumber] = now;
                diver.needs.mood.thoughts.memories.TryGainMemory(memory);
            }
            if (!glowTold)
            {
                glowTold = true;
                Messages.Message(diver.LabelShort + " brushed a pyrosome in the sponge cathedral, a tube of jelly as long as a person made of thousands of little animals, and it lit up blue-green from end to end" + (lit.Count > 1 ? ", and the light went on from it to the others nearby, one after another, until the dark between the sponges was full of them." : ".") + " Whatever hunts in the dark near them is dazzled.",
                    new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
