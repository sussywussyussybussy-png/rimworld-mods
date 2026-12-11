using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

// LIFE IN THE LAYERS, round 1: how the cesspit's creatures move about (the user, 9 Dec: "making mobs and layers really
// come to life"). The layers grew to the surface's size, and an animal left to the game's own wandering only drifts
// about where it is. Every 250 ticks, on the layers only, for wild creatures doing nothing in particular (waiting or
// wandering: never one hunting, eating, sleeping, fleeing or held by any of the places' own rules):
//
//  - SHOALS. Creatures of a kind that come in groups (three or more) and are small keep together: the oldest of a
//    group within ShoalReach leads, and every few looks it sets off somewhere ShoalTrip away; the rest go with it, each
//    to a cell round where it is going, so the shoal moves as one. One that has strayed comes back to its leader.
//  - PATROLS. Big creatures (size PatrolSize and up) that are on their own make long journeys across the layer,
//    PatrolTrip away, resting a while between.
//  - Everything else potters about a little further than the game would take it, now and then.
//
// Round 3 (React): they notice the divers: small fish startle, predators circle, giants come to look.
// Round 4 (Scavenge): a dead creature draws the small fry and the predators round it.
// Round 5 (Current): where the water runs, creatures travel mostly with the current.
// Round 6 (Court): two of a kind that keep to themselves meet now and then and linger together.
// Round 8: a predator on the hunt startles the small fry as a diver does.
// Round 10 (Ride): little fish tuck in beside a gentle giant and go where it goes.
// Round 13 (Shelter): at night the small fry tuck in against rock and stay put till morning.
// Round 14: at night the predators prowl the layer, far and often.
// Round 18 (Play): by day, sociable mid-sized creatures chase one another.
// Round 20: creatures that are no predators often make for the plants, so the weed beds and gardens teem.
// Round 25: a shoal setting off flashes silver as it turns.
// Round 28: big predators of a kind keep apart by day.
// Round 30: by day the hunters lie up against rock and wait. Round 32: tiny fish come close to a diver keeping still.
// Round 33: a fresh kill sets predators rushing in. Round 35: at night the gentle giants rest.
// Round 37: a diver arriving down the hole sends up bubbles and scatters the small fry.
// Round 41: the young keep close behind a grown one of their kind.
// Round 43: a small fish bolting sets off small fish of other kinds beside it.
// Round 46: a creature below half its health hides against rock and rests.
// Round 57: small grazers stop to nibble at plants beside them.
// Round 60: hunters creep up on small fish, then dart in.
// Round 63: at dawn the small fry gather under the hole.
// Round 72: hunters make for a creature that is bleeding.
// Round 80: rival hunters of one kind chase each other off.
// Round 92: small fish come over to look at the layer's own things.
// Round 114: tiny fish clean the big creatures lying still.
//
// Not tested in the game. C# 5.

namespace OpenSeas
{
    public class PitLife : MapComponent
    {
        public const float ShoalReach = 12f, PatrolSize = 1.5f;
        static readonly FloatRange ShoalTrip = new FloatRange(12f, 28f), PatrolTrip = new FloatRange(30f, 70f), PotterTrip = new FloatRange(6f, 14f);

        int pit = -1;
        readonly Dictionary<Pawn, int> nextTrip = new Dictionary<Pawn, int>();

        public PitLife(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 61) return;
            if (pit < 0) { try { pit = CesspitLayers.DepthOf(map) >= 1 ? 1 : 0; } catch (Exception) { pit = 0; } }
            if (pit == 0) return;
            try { Move(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] life in the layers: " + e, 81229131); }
        }

        public static bool Idle(Pawn p)
        {
            if (p == null || !p.Spawned || p.Dead || p.Downed || p.Faction != null || p.InMentalState || p.jobs == null) return false;
            if (p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned) return false;
            Job j = p.CurJob;
            return j == null || j.def == JobDefOf.Wait_Wander || j.def == JobDefOf.GotoWander;      // a plain Wait is a creature holding still on purpose (an ambush, a rest): leave it be
        }

        void Move()
        {
            int now = Find.TickManager.TicksGame;
            // forget the gone
            List<Pawn> gone = null;
            foreach (Pawn p in nextTrip.Keys) if (!p.Spawned || p.Map != map) { if (gone == null) gone = new List<Pawn>(); gone.Add(p); }
            if (gone != null) foreach (Pawn p in gone) nextTrip.Remove(p);

            fleeing.Clear();
            HashSet<Pawn> reacted = React(now);
            Arrivals(reacted);
            Wounded(reacted, now);
            Young(reacted);
            Graze(reacted);
            Rivals(reacted);
            Blood(reacted);
            Stalk(reacted);
            Dawn(reacted);
            Curious(reacted);
            Cleaners(reacted);
            Scavenge(reacted);
            Court(reacted, now);
            Ride(reacted);
            Shelter(reacted, now);
            Play(reacted, now);
            Spread(reacted);
            Lurk(reacted, now);
            // group them: kind -> creatures
            var byKind = new Dictionary<ThingDef, List<FishPawn>>();
            bool night = Night(map);
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Faction != null || reacted.Contains(f)) continue;
                List<FishPawn> l;
                if (!byKind.TryGetValue(f.def, out l)) { l = new List<FishPawn>(); byKind[f.def] = l; }
                l.Add(f);
            }
            foreach (KeyValuePair<ThingDef, List<FishPawn>> kv in byKind)
            {
                FishInfo info = FishKinds.OfRace(kv.Key);
                if (info == null) continue;
                List<FishPawn> all = kv.Value;
                all.Sort(delegate(FishPawn a, FishPawn b) { return a.thingIDNumber.CompareTo(b.thingIDNumber); });
                bool shoaling = info.kind != null && info.kind.wildGroupSize.max >= 3 && info.size < 1f;
                var led = new HashSet<FishPawn>();
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i];
                    if (led.Contains(f)) continue;
                    if (shoaling)
                    {
                        // f leads everyone of its kind near it not already in a shoal
                        var shoal = new List<FishPawn>();
                        for (int k = i + 1; k < all.Count; k++)
                            if (!led.Contains(all[k]) && all[k].Position.InHorDistOf(f.Position, ShoalReach)) { shoal.Add(all[k]); led.Add(all[k]); }
                        Lead(f, shoal, now);
                    }
                    else if (night && f.RaceProps.predator) Trip(f, PatrolTrip, now, 2, 5);      // round 14: at night the predators prowl far and often
                    else if (night && info.size >= PatrolSize) continue;      // round 35: at night the gentle giants rest where they are
                    else if (info.size >= PatrolSize) Trip(f, PatrolTrip, now, 6, 14);
                    else Trip(f, PotterTrip, now, 3, 8);
                }
            }
        }

        // ---- round 3: they notice the divers
        //  - STARTLE. A small creature that does not hunt, with a diver within StartleReach, darts away (bubbles), and
        //    the rest of its kind near it go too.
        //  - CIRCLING. A predator that does not hunt divers on sight, with a diver within CircleReach, circles them at a
        //    distance now and then: close enough to be unnerving, never biting unless it is hurt.
        //  - CURIOUS GIANTS. A big creature that is no predator comes over to look at a diver within GiantReach, and
        //    keeps alongside a little way off.
        public const float StartleReach = 4.5f, CircleReach = 11f, GiantReach = 14f;
        readonly HashSet<Pawn> toldCircling = new HashSet<Pawn>();

        HashSet<Pawn> React(int now)
        {
            var done = new HashSet<Pawn>();
            List<Pawn> divers = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Dead && p.RaceProps.Humanlike) divers.Add(p);
            // round 8: a predator on the hunt frightens the small fry as a diver does
            List<Pawn> threats = new List<Pawn>(divers);
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                if (p is FishPawn && !p.Dead && (p.CurJobDef == JobDefOf.PredatorHunt || p.MentalStateDef == MentalStateDefOf.ManhunterPermanent || p.MentalStateDef == MentalStateDefOf.Manhunter)) threats.Add(p);
            if (threats.Count == 0) return done;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || done.Contains(f) || !Idle(f) || f.Fish == null) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null) continue;
                bool predator = f.RaceProps.predator;
                bool hunter = PitCreatures.Sight(f.Fish.defName, false) > 0f;
                Pawn near = null; float best = 999f;
                for (int d = 0; d < divers.Count; d++)
                {
                    float dist = (divers[d].Position - f.Position).LengthHorizontal;
                    if (dist < best) { best = dist; near = divers[d]; }
                }
                Pawn fear = null; float fearAt = 999f;
                for (int d = 0; d < threats.Count; d++)
                {
                    if (threats[d] == f || threats[d].def == f.def) continue;
                    float dist = (threats[d].Position - f.Position).LengthHorizontal;
                    if (dist < fearAt) { fearAt = dist; fear = threats[d]; }
                }
                if (near == null && fear == null) continue;
                if (!predator && info.size < 0.8f && fear != null && fearAt <= StartleReach + (fear.RaceProps.Humanlike ? 0f : 1.5f)
                    && (!fear.RaceProps.Humanlike || (fear.pather != null && fear.pather.Moving) || fearAt <= 1.9f))      // round 32: a diver keeping still only frightens what is right beside them
                {
                    // the whole of its kind near it scatters with it
                    for (int k = 0; k < all.Count; k++)
                    {
                        FishPawn o = all[k] as FishPawn;
                        if (o == null || o.def != f.def || done.Contains(o) || !Idle(o) || !o.Position.InHorDistOf(f.Position, 8f)) continue;
                        Flee(o, fear.Position);
                        done.Add(o);
                    }
                    continue;
                }
                // round 32: tiny fish come close to a diver who keeps still, and hover a little way off
                if (!predator && info.size < 0.3f && near != null && best <= 9f && best > 2.5f && near.pather != null && !near.pather.Moving && Rand.Chance(0.25f))
                {
                    IntVec3 c = near.Position + GenRadial.RadialPattern[Rand.Range(9, 25)];
                    if (c.InBounds(map) && c.Standable(map) && f.CanReach(c, PathEndMode.OnCell, Danger.Some)) { Go(f, c); done.Add(f); continue; }
                }
                if (near == null) continue;
                if (predator && !hunter && best <= CircleReach && best > 3f && Rand.Chance(0.3f))
                {
                    Vector3 from = (f.Position - near.Position).ToVector3();
                    float ang = from.AngleFlat() + (f.thingIDNumber % 2 == 0 ? 55f : -55f);
                    IntVec3 c = near.Position + (Vector3Utility.FromAngleFlat(ang) * Rand.Range(5f, 7f)).ToIntVec3();
                    if (c.InBounds(map) && c.Standable(map) && f.CanReach(c, PathEndMode.OnCell, Danger.Some))
                    {
                        Go(f, c);
                        done.Add(f);
                        if (toldCircling.Add(f) && Rand.Chance(0.5f)) MoteMaker.ThrowText(f.DrawPos, map, "*circling*", 2.5f);
                    }
                    continue;
                }
                if (!predator && info.size >= 2f && best <= GiantReach && best > 5f && Rand.Chance(0.2f))
                {
                    IntVec3 c = near.Position + (Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(4f, 6f)).ToIntVec3();
                    if (c.InBounds(map) && c.Standable(map) && f.CanReach(c, PathEndMode.OnCell, Danger.Some)) { Go(f, c); done.Add(f); }
                }
            }
            return done;
        }

        void Flee(Pawn f, IntVec3 from) { Flee(f, from, true); }

        void Flee(Pawn f, IntVec3 from, bool spread)
        {
            Vector3 away = (f.Position - from).ToVector3();
            if (away.sqrMagnitude < 0.01f) away = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
            float ang = away.AngleFlat();
            for (int t = 0; t < 8; t++)
            {
                IntVec3 c = f.Position + (Vector3Utility.FromAngleFlat(ang + Rand.Range(-40f, 40f)) * Rand.Range(6f, 11f)).ToIntVec3();
                if (!c.InBounds(map) || !c.Standable(map) || !f.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                Job j = JobMaker.MakeJob(JobDefOf.GotoWander, c);
                j.locomotionUrgency = LocomotionUrgency.Sprint;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
                if (f.Position.ShouldSpawnMotesAt(map)) { FleckMaker.ThrowAirPuffUp(f.DrawPos, map); FleckMaker.ThrowAirPuffUp(f.DrawPos + new Vector3(0.2f, 0f, 0.2f), map); }
                nextTrip[f] = Find.TickManager.TicksGame + 250 * 3;
                fleeing.Add(f);
                if (spread) foreach (Pawn x in map.mapPawns.AllPawnsSpawned)      // round 43: the panic spreads to small things of any kind close by
                    {
                        FishPawn o = x as FishPawn;
                        if (o == null || o == f || o.def == f.def || o.RaceProps.predator || !Idle(o) || o.CurJobDef == JobDefOf.GotoWander || !o.Position.InHorDistOf(f.Position, 3f) || !Rand.Chance(0.5f)) continue;
                        FishInfo oi = FishKinds.OfRace(o.def);
                        if (oi != null && oi.size < 0.8f) Flee(o, from, false);
                    }
                return;
            }
        }

        // ---- round 37: arrivals. A person who has just come down the hole (standing within 3 of it, not seen here at the
        // last look) sends up a burst of bubbles, and the small creatures near the hole scatter.
        readonly HashSet<Pawn> seenPeople = new HashSet<Pawn>();
        bool primed;

        void Arrivals(HashSet<Pawn> done)
        {
            List<Pawn> now = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (!p.Dead && p.RaceProps.Humanlike) now.Add(p);
            if (!primed) { primed = true; seenPeople.UnionWith(now); }      // after a load, the people already here are not arrivals
            foreach (Pawn p in now)
            {
                if (seenPeople.Contains(p) || !p.Position.InHorDistOf(map.Center, 3f)) continue;
                if (p.Position.ShouldSpawnMotesAt(map)) for (int k = 0; k < 6; k++) FleckMaker.ThrowAirPuffUp(p.DrawPos + new Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.6f, 0.6f)), map);
                foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = x as FishPawn;
                    if (f == null || done.Contains(f) || f.RaceProps.predator || !Idle(f) || !f.Position.InHorDistOf(p.Position, 12f)) continue;
                    FishInfo info = FishKinds.OfRace(f.def);
                    if (info == null || info.size >= 0.8f) continue;
                    Flee(f, p.Position);
                    done.Add(f);
                }
            }
            seenPeople.Clear();
            foreach (Pawn p in now) seenPeople.Add(p);
        }

        // ---- round 41: the young. A creature still in its first life stage keeps close to a grown one of its kind
        // within 15, following a step or two behind.
        void Young(HashSet<Pawn> done)
        {
            List<FishPawn> grown = new List<FishPawn>(), young = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Faction != null || f.ageTracker == null) continue;
                if (f.ageTracker.CurLifeStageIndex == 0) { if (!done.Contains(f) && Idle(f)) young.Add(f); }
                else if (f.ageTracker.CurLifeStageIndex == f.RaceProps.lifeStageAges.Count - 1) grown.Add(f);
            }
            foreach (FishPawn y in young)
            {
                FishPawn mum = null; float best = 15f;
                foreach (FishPawn g in grown)
                {
                    if (g.def != y.def) continue;
                    float d = (g.Position - y.Position).LengthHorizontal;
                    if (d < best) { best = d; mum = g; }
                }
                if (mum == null || best < 2.5f) continue;
                IntVec3 c = mum.Position + GenRadial.RadialPattern[Rand.Range(1, 9)];
                if (!c.InBounds(map) || !c.Standable(map) || !y.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                Go(y, c);
                done.Add(y);
            }
        }

        // ---- round 46: the wounded. A creature at less than half its health gets out of the way: it tucks in against
        // rock near it and stays there a long while, as the small fry do at night.
        void Wounded(HashSet<Pawn> done, int now)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || f.health == null || f.health.summaryHealth.SummaryHealthPercent >= 0.5f || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander) continue;
                if (Snug(f.Position)) { Hold(f, 250 * 12); done.Add(f); nextTrip[f] = now + 250 * 12; continue; }
                foreach (IntVec3 c in GenRadial.RadialCellsAround(f.Position, 10f, false))
                {
                    if (!c.InBounds(map) || !c.Standable(map) || !Snug(c) || !Rand.Chance(0.25f) || !f.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    Go(f, c);
                    done.Add(f);
                    nextTrip[f] = now + 250 * 12;
                    break;
                }
            }
        }

        // ---- round 57: grazing. A small creature that is no hunter, idle beside a plant, stops to nibble at it a
        // while: it holds still, and little green flecks drift off the plant.
        void Graze(HashSet<Pawn> done)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || f.RaceProps.predator || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander || !Rand.Chance(0.35f)) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null || info.size >= 0.8f) continue;
                Plant plant = null;
                for (int k = 0; k < 9 && plant == null; k++)
                {
                    IntVec3 c = f.Position + GenAdj.AdjacentCellsAndInside[k];
                    if (c.InBounds(map)) plant = c.GetPlant(map);
                }
                if (plant == null) continue;
                Hold(f, Rand.Range(250, 700));
                done.Add(f);
                if (plant.Position.ShouldSpawnMotesAt(map))
                    for (int k = 0; k < 3; k++)
                        FleckMaker.ThrowDustPuffThick(plant.DrawPos + new Vector3(Rand.Range(-0.3f, 0.3f), 0f, Rand.Range(-0.3f, 0.3f)), map, 0.3f, new Color(0.45f, 0.8f, 0.4f, 0.7f));
            }
        }

        // ---- round 60: stalking. Now and then a hunter picks out a small fish within 10: it creeps up slowly, and once
        // within 3.5 it darts in and the little one bolts.
        void Stalk(HashSet<Pawn> done)
        {
            List<FishPawn> prey = new List<FishPawn>(), hunters = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || !Idle(f)) continue;
                if (f.RaceProps.predator) { if (Rand.Chance(0.25f)) hunters.Add(f); continue; }
                FishInfo info = FishKinds.OfRace(f.def);
                if (info != null && info.size < 0.5f) prey.Add(f);
            }
            foreach (FishPawn h in hunters)
            {
                FishPawn mark = null; float best = 10f;
                foreach (FishPawn q in prey)
                {
                    if (done.Contains(q) || q.def == h.def) continue;
                    float d = (q.Position - h.Position).LengthHorizontal;
                    if (d < best) { best = d; mark = q; }
                }
                if (mark == null || fleeing.Contains(h) || !h.CanReach(mark.Position, PathEndMode.Touch, Danger.Some)) continue;
                done.Add(h);
                if (best > 3.5f)
                {
                    IntVec3 c = mark.Position + (h.Position - mark.Position).ClampMagnitude(3);
                    if (!c.InBounds(map) || !c.Standable(map) || !h.CanReach(c, PathEndMode.OnCell, Danger.Some)) c = mark.Position;
                    if (fleeing.Contains(h)) continue;
                    Job j = JobMaker.MakeJob(JobDefOf.GotoWander, c);
                    j.locomotionUrgency = LocomotionUrgency.Amble;
                    h.jobs.StartJob(j, JobCondition.InterruptForced);
                }
                else
                {
                    Dash(h, mark.Position);
                    Flee(mark, h.Position);
                    done.Add(mark);
                }
            }
        }

        // ---- round 63: dawn. In the hour after 5 in the morning the small fry drift in under the hole, where the first
        // light comes down, and mill about there before the day scatters them.
        void Dawn(HashSet<Pawn> done)
        {
            if (GenLocalDate.HourOfDay(map) != 5) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || f.RaceProps.predator || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander || !Rand.Chance(0.3f)) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null || info.size >= 0.8f || f.Position.InHorDistOf(map.Center, 10f) || !f.Position.InHorDistOf(map.Center, 40f)) continue;
                for (int t = 0; t < 5; t++)
                {
                    IntVec3 c = map.Center + GenRadial.RadialPattern[Rand.Range(9, 80)] ;
                    if (!c.InBounds(map) || !c.Standable(map) || !f.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    Go(f, c);
                    done.Add(f);
                    break;
                }
            }
        }

        // ---- round 72: blood in the water. A hunter within 18 of a creature that is bleeding turns and makes for it.
        // Round 1153: a bleeding diver too (the cesspit's hunters smell a hurt diver as they smell a hurt fish), with
        // "blood in the water" over the diver now and then while a hunter is coming.
        void Blood(HashSet<Pawn> done)
        {
            List<Pawn> bleeding = new List<Pawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                if (x == null || x.Dead || x.health == null || x.health.hediffSet.BleedRateTotal <= 0.01f) continue;
                if (x is FishPawn || (x.Faction == Faction.OfPlayer && x.RaceProps.Humanlike)) bleeding.Add(x);
            }
            if (bleeding.Count == 0) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn h = x as FishPawn;
                if (h == null || done.Contains(h) || !h.RaceProps.predator || !Idle(h) || !Rand.Chance(0.6f)) continue;
                foreach (Pawn b in bleeding)
                {
                    if (b == h || b.def == h.def || !b.Position.InHorDistOf(h.Position, 18f) || b.Position.InHorDistOf(h.Position, 2f)) continue;
                    if (!h.CanReach(b.Position, PathEndMode.Touch, Danger.Some)) continue;
                    Go(h, b.Position);
                    done.Add(h);
                    if (!(b is FishPawn) && Rand.Chance(0.3f)) MoteMaker.ThrowText(b.DrawPos, map, "blood in the water", new Color(0.85f, 0.25f, 0.25f), 2.5f);
                    break;
                }
            }
        }

        // ---- round 80: rivals. Two hunters of the same kind that come within 5 of each other do not share: the
        // bigger (or the first) rushes the other, which makes off.
        void Rivals(HashSet<Pawn> done)
        {
            List<FishPawn> hunters = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || !f.RaceProps.predator || !Idle(f) || courted.ContainsKey(f)) continue;
                if (f.ageTracker == null || f.ageTracker.CurLifeStageIndex != f.RaceProps.lifeStageAges.Count - 1) continue;      // grown ones only
                FishInfo fi = FishKinds.OfRace(f.def);
                if (fi != null && fi.kind != null && fi.kind.wildGroupSize.max > 1) continue;      // kinds that live in pairs or packs share
                hunters.Add(f);
            }
            for (int i = 0; i < hunters.Count; i++)
                for (int k = i + 1; k < hunters.Count; k++)
                {
                    FishPawn a = hunters[i], b = hunters[k];
                    if (a.def != b.def || done.Contains(a) || done.Contains(b) || !a.Position.InHorDistOf(b.Position, 5f) || !Rand.Chance(0.5f)) continue;
                    if (b.BodySize > a.BodySize) { FishPawn t = a; a = b; b = t; }
                    Dash(a, b.Position);
                    Flee(b, a.Position, false);
                    done.Add(a); done.Add(b);
                }
        }

        // ---- round 92: curiosity. Now and then a small fish that is no hunter goes over to look at one of the
        // layer's own things (a feature) within 14, and hangs about it a moment.
        void Curious(HashSet<Pawn> done)
        {
            if (curiousFeatures == null || Find.TickManager.TicksGame - curiousAt > 2500)
            {
                curiousAt = Find.TickManager.TicksGame;
                curiousFeatures = new List<Thing>();
                foreach (Thing t in map.listerThings.AllThings)
                    if (t.def.defName.StartsWith("OS_PitFeature_", StringComparison.Ordinal)) curiousFeatures.Add(t);
            }
            if (curiousFeatures.Count == 0) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || f.RaceProps.predator || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander || !Rand.Chance(0.08f)) continue;
                Thing near = null;
                foreach (Thing t in curiousFeatures)
                    if (t.Spawned && t.Position.InHorDistOf(f.Position, 14f) && !t.Position.InHorDistOf(f.Position, 2.5f)) { near = t; break; }
                if (near == null) continue;
                IntVec3 c = near.Position + GenRadial.RadialPattern[Rand.Range(9, 25)];
                if (!c.InBounds(map) || !c.Standable(map) || !f.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                Go(f, c);
                done.Add(f);
            }
        }
        List<Thing> curiousFeatures;
        int curiousAt;

        // ---- round 114: cleaners. A tiny fish (under 0.3) within 10 of a big creature lying still (1.5 and up) goes
        // to its side and stays there a while, picking it clean.
        void Cleaners(HashSet<Pawn> done)
        {
            List<FishPawn> big = new List<FishPawn>(), tiny = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Faction != null) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null) continue;
                if (info.size >= 1.5f && f.pather != null && !f.pather.Moving) big.Add(f);
                else if (info.size < 0.3f && !done.Contains(f) && !f.RaceProps.predator && Idle(f) && Rand.Chance(0.2f)) tiny.Add(f);
            }
            if (big.Count == 0) return;
            foreach (FishPawn t in tiny)
                foreach (FishPawn b in big)
                {
                    if (!b.Position.InHorDistOf(t.Position, 10f)) continue;
                    if (b.Position.InHorDistOf(t.Position, 1.5f)) { Hold(t, Rand.Range(400, 900)); done.Add(t); break; }      // there: stay and pick
                    IntVec3 c = b.Position + GenAdj.AdjacentCells[Rand.Range(0, 8)];
                    if (!c.InBounds(map) || !c.Standable(map) || !t.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    Go(t, c);
                    done.Add(t);
                    break;
                }
        }

        // ---- round 30: lurkers. By day, predators that hunt divers on sight (PitCreatures' hunters) often lie up against
        // rock or a wall near them and wait there, still, for something to come by.
        void Lurk(HashSet<Pawn> done, int now)
        {
            if (Night(map)) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || !f.RaceProps.predator || f.Fish == null || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander) continue;
                if (PitCreatures.Sight(f.Fish.defName, false) <= 0f) continue;
                if (Snug(f.Position)) { if (Rand.Chance(0.8f)) { Hold(f, 250 * 8); done.Add(f); nextTrip[f] = now + 250 * 8; } continue; }
                if (!Rand.Chance(0.3f)) continue;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(f.Position, 10f, false))
                {
                    if (!c.InBounds(map) || !c.Standable(map) || !Snug(c) || !Rand.Chance(0.2f) || !f.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    Go(f, c);
                    done.Add(f);
                    nextTrip[f] = now + 250 * 8;
                    break;
                }
            }
        }

        // ---- round 28: elbow room. Big predators (size 1.5 and up) of the same kind that find themselves within 8 of
        // each other by day part again: the later one sets off away from the other.
        void Spread(HashSet<Pawn> done)
        {
            if (Night(map)) return;
            List<FishPawn> big = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Faction != null || !f.RaceProps.predator) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info != null && info.size >= 1.5f) big.Add(f);
            }
            for (int i = 0; i < big.Count; i++)
                for (int k = 0; k < i; k++)
                {
                    FishPawn a = big[i], b = big[k];
                    if (a.def != b.def || done.Contains(a) || !Idle(a) || a.CurJobDef == JobDefOf.GotoWander || !a.Position.InHorDistOf(b.Position, 8f)) continue;
                    Vector3 away = (a.Position - b.Position).ToVector3();
                    if (away.sqrMagnitude < 0.01f) away = Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f));
                    IntVec3 c = a.Position + (away.normalized * Rand.Range(10f, 16f)).ToIntVec3();
                    if (!c.InBounds(map) || !c.Standable(map) || !a.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    Go(a, c);
                    done.Add(a);
                }
        }

        // ---- round 18: play. By day, mid-sized creatures that are no predators and go about in company (size 0.8 to
        // 2, groups of two or more) now and then chase one another: one dashes to where the other is, in a burst of
        // bubbles, and the other darts off ahead of it.
        void Play(HashSet<Pawn> done, int now)
        {
            if (Night(map) || !Rand.Chance(0.3f)) return;
            List<FishPawn> players = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || f.RaceProps.predator || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null || info.kind == null || info.size < 0.8f || info.size > 2f || info.kind.wildGroupSize.max < 2) continue;
                players.Add(f);
            }
            for (int i = 0; i < players.Count; i++)
            {
                FishPawn a = players[i];
                if (done.Contains(a) || !Rand.Chance(0.15f)) continue;
                for (int k = 0; k < players.Count; k++)
                {
                    FishPawn b = players[k];
                    if (b == a || b.def != a.def || done.Contains(b) || !a.Position.InHorDistOf(b.Position, 10f) || a.Position.InHorDistOf(b.Position, 2f)) continue;
                    Vector3 away = (b.Position - a.Position).ToVector3().normalized;
                    IntVec3 ahead = b.Position + (away * Rand.Range(5f, 9f)).ToIntVec3();
                    if (!ahead.InBounds(map) || !ahead.Standable(map) || !b.CanReach(ahead, PathEndMode.OnCell, Danger.Some)) break;
                    Dash(a, b.Position); Dash(b, ahead);
                    done.Add(a); done.Add(b);
                    if (a.Position.ShouldSpawnMotesAt(map)) { FleckMaker.ThrowAirPuffUp(a.DrawPos, map); FleckMaker.ThrowAirPuffUp(b.DrawPos, map); }
                    break;
                }
            }
        }

        static void Dash(Pawn p, IntVec3 c)
        {
            if (fleeing.Contains(p)) return;
            Job j = JobMaker.MakeJob(JobDefOf.GotoWander, c);
            j.locomotionUrgency = LocomotionUrgency.Sprint;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        // ---- round 13: night shelter. From 10 at night to 5 in the morning (the game's clock, as on the surface), small
        // creatures that are no predators tuck in against rock or a wall near them (within 8) and stay put a while; by
        // day they go about again. Shoals shelter too, each fish on its own.
        public static bool Night(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= 22 || h < 5;
        }

        void Shelter(HashSet<Pawn> done, int now)
        {
            if (!Night(map)) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || f.RaceProps.predator || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null || info.size >= 0.8f) continue;
                if (Snug(f.Position))       // already tucked in: stay (round 75: and sleep, now and then a Z rising)
                {
                    Hold(f, 250 * 6); done.Add(f); nextTrip[f] = now + 250 * 6;
                    if (Rand.Chance(0.3f) && f.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowMetaIcon(f.Position, map, FleckDefOf.SleepZ);
                    continue;
                }
                if (!Rand.Chance(0.4f)) continue;
                foreach (IntVec3 c in GenRadial.RadialCellsAround(f.Position, 8f, false))
                {
                    if (!c.InBounds(map) || !c.Standable(map) || !Snug(c) || !Rand.Chance(0.25f)) continue;
                    if (!f.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    Go(f, c);
                    done.Add(f);
                    nextTrip[f] = now + 250 * 6;
                    break;
                }
            }
        }

        bool Snug(IntVec3 c) { return Snug(map, c); }

        public static bool Snug(Map map, IntVec3 c)
        {
            for (int i = 0; i < 8; i++)
            {
                IntVec3 n = c + GenAdj.AdjacentCells[i];
                if (!n.InBounds(map)) return true;
                Building b = n.GetEdifice(map);
                if (b != null && b.def.passability == Traversability.Impassable) return true;
            }
            return false;
        }

        // ---- round 10: riders. Little fish (smaller than RiderSize) that are no predators and do not shoal keep close
        // to a gentle giant (size 2 and up, no predator) within RideReach: they tuck in beside it and go where it goes.
        public const float RiderSize = 0.45f, RideReach = 10f;

        void Ride(HashSet<Pawn> done)
        {
            List<FishPawn> giants = new List<FishPawn>(), small = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Faction != null || f.RaceProps.predator) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null) continue;
                if (info.size >= 2f) giants.Add(f);
                else if (info.size < RiderSize && info.kind != null && info.kind.wildGroupSize.max < 3 && !done.Contains(f) && Idle(f)) small.Add(f);
            }
            if (giants.Count == 0) return;
            foreach (FishPawn f in small)
            {
                FishPawn g = null; float best = RideReach;
                foreach (FishPawn o in giants)
                {
                    float d = (o.Position - f.Position).LengthHorizontal;
                    if (d < best) { best = d; g = o; }
                }
                if (g == null || best < 2.5f || !Rand.Chance(0.5f)) continue;
                IntVec3 c = g.Position + GenRadial.RadialPattern[Rand.Range(9, 25)];
                if (!c.InBounds(map) || !c.Standable(map) || !f.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                Go(f, c);
                done.Add(f);
            }
        }

        // ---- round 6: courting. Two idle creatures of a kind that does not shoal, within CourtReach of each other,
        // now and then swim to meet, a heart between them, and linger there a while (their next trip put off). Each
        // courts at most once a day.
        public const float CourtReach = 12f;
        readonly Dictionary<Pawn, int> courted = new Dictionary<Pawn, int>();

        void Court(HashSet<Pawn> done, int now)
        {
            if (!Rand.Chance(0.25f)) return;
            List<FishPawn> loners = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || done.Contains(f) || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander) continue;
                int last;
                if (courted.TryGetValue(f, out last) && now - last < GenDate.TicksPerDay) continue;
                FishInfo info = FishKinds.OfRace(f.def);
                if (info == null || info.kind == null || info.kind.wildGroupSize.max >= 3) continue;
                loners.Add(f);
            }
            for (int i = 0; i < loners.Count; i++)
                for (int k = i + 1; k < loners.Count; k++)
                {
                    FishPawn a = loners[i], b = loners[k];
                    if (a.def != b.def || done.Contains(a) || done.Contains(b)) continue;
                    if (!a.Position.InHorDistOf(b.Position, CourtReach) || a.Position.InHorDistOf(b.Position, 2f) || !Rand.Chance(0.3f)) continue;
                    IntVec3 meet = new IntVec3((a.Position.x + b.Position.x) / 2, 0, (a.Position.z + b.Position.z) / 2);
                    IntVec3 ma = IntVec3.Invalid, mb = IntVec3.Invalid;
                    foreach (IntVec3 c in GenRadial.RadialCellsAround(meet, 2.5f, true))
                    {
                        if (!c.InBounds(map) || !c.Standable(map)) continue;
                        if (!ma.IsValid) { if (a.CanReach(c, PathEndMode.OnCell, Danger.Some)) ma = c; }
                        else if (c != ma && c.AdjacentTo8Way(ma) && b.CanReach(c, PathEndMode.OnCell, Danger.Some)) { mb = c; break; }
                    }
                    if (!mb.IsValid) continue;
                    Go(a, ma); Go(b, mb);
                    done.Add(a); done.Add(b);
                    courted[a] = now; courted[b] = now;
                    nextTrip[a] = now + 250 * 8; nextTrip[b] = now + 250 * 8;
                    if (meet.ShouldSpawnMotesAt(map)) FleckMaker.ThrowMetaIcon(meet, map, FleckDefOf.Heart);
                }
            if (courted.Count > 400) courted.Clear();
        }

        // ---- round 4: scavengers. A dead creature on a layer draws the small fry and the predators near it (within
        // ScavengeReach): they come over and nose round it. Eating it is left to the game's own hunger.
        public const float ScavengeReach = 16f;

        void Scavenge(HashSet<Pawn> done)
        {
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            if (corpses.Count == 0) return;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int c = 0; c < corpses.Count && c < 12; c++)
            {
                Corpse body = corpses[c] as Corpse;
                if (body == null || !body.Spawned || body.InnerPawn == null) continue;
                IntVec3 at = body.Position;
                bool fresh = body.Age < 2500;      // dead less than an hour
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || done.Contains(f) || !Idle(f) || f.CurJobDef == JobDefOf.GotoWander) continue;
                    if (!f.Position.InHorDistOf(at, ScavengeReach) || f.Position.InHorDistOf(at, 2.5f)) continue;
                    FishInfo info = FishKinds.OfRace(f.def);
                    if (info == null || !(f.RaceProps.predator || info.size < 0.8f) || !Rand.Chance(fresh && f.RaceProps.predator ? 0.8f : 0.35f)) continue;
                    IntVec3 near = at + GenRadial.RadialPattern[Rand.Range(1, 21)];
                    if (!near.InBounds(map) || !near.Standable(map) || !f.CanReach(near, PathEndMode.OnCell, Danger.Some)) continue;
                    if (fresh && f.RaceProps.predator) { Dash(f, near); if (f.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowAirPuffUp(f.DrawPos, map); }      // round 33: a fresh kill sets off a rush
                    else Go(f, near);
                    done.Add(f);
                }
            }
        }

        void Lead(FishPawn leader, List<FishPawn> shoal, int now)
        {
            if (!Idle(leader)) { Gather(leader, shoal); return; }
            int at;
            if (nextTrip.TryGetValue(leader, out at) && now < at) { Gather(leader, shoal); return; }
            nextTrip[leader] = now + 250 * Rand.RangeInclusive(3, 7);
            IntVec3 dest;
            if (!Destination(leader, ShoalTrip, out dest)) return;
            Go(leader, dest);
            // round 25: a shoal setting off flashes silver, each fish catching the light as it turns
            if (leader.Position.ShouldSpawnMotesAt(map) && Rand.Chance(0.6f))
            {
                FleckMaker.ThrowLightningGlow(leader.DrawPos, map, 0.5f);
                foreach (FishPawn f in shoal) if (f.Spawned && Rand.Chance(0.7f)) FleckMaker.ThrowLightningGlow(f.DrawPos, map, 0.4f);
            }
            foreach (FishPawn f in shoal)
            {
                if (!Idle(f)) continue;
                IntVec3 near = dest;
                for (int t = 0; t < 6; t++)
                {
                    IntVec3 c = dest + GenRadial.RadialPattern[Rand.Range(1, 25)];
                    if (c.InBounds(map) && c.Standable(map) && f.CanReach(c, PathEndMode.OnCell, Danger.Some)) { near = c; break; }
                }
                if (near != dest || f.CanReach(dest, PathEndMode.OnCell, Danger.Some)) Go(f, near);
            }
        }

        // strays come back to the leader
        void Gather(FishPawn leader, List<FishPawn> shoal)
        {
            foreach (FishPawn f in shoal)
            {
                if (!Idle(f) || f.Position.InHorDistOf(leader.Position, 6f)) continue;
                if (f.CurJobDef == JobDefOf.GotoWander) continue;
                IntVec3 c = leader.Position + GenRadial.RadialPattern[Rand.Range(1, 25)];
                if (c.InBounds(map) && c.Standable(map) && f.CanReach(c, PathEndMode.OnCell, Danger.Some)) Go(f, c);
            }
        }

        void Trip(FishPawn f, FloatRange far, int now, int restMin, int restMax)
        {
            if (!Idle(f) || f.CurJobDef == JobDefOf.GotoWander) return;
            int at;
            if (!nextTrip.TryGetValue(f, out at)) { nextTrip[f] = now + 250 * Rand.RangeInclusive(0, restMax); return; }
            if (now < at) return;
            nextTrip[f] = now + 250 * Rand.RangeInclusive(restMin, restMax);
            IntVec3 dest;
            if (Destination(f, far, out dest)) Go(f, dest);
        }

        // ---- round 5: currents. Places where the water runs (the kelp, the reef, the canal, the curtains...) have a
        // current: a direction for the layer, veering slowly over the day. Creatures travel mostly with it and
        // PitStir sends drifting motes along it.
        static readonly HashSet<string> Running = new HashSet<string> { "Kelp", "Reef", "Curtain", "Aurora", "Canal", "Mill",
            "Twilight", "DrownedSky", "Underside", "Weather", "Leviathan", "Sponges", "Ropewalk", "Lido", "Bath", "Launderette" };
        static readonly Dictionary<Map, bool> running = new Dictionary<Map, bool>();      // by map, not id: ids repeat across saves

        public static bool HasCurrent(Map map)
        {
            bool r;
            if (running.TryGetValue(map, out r)) return r;
            string key = null;
            try { key = GenStep_CesspitLayer.LayoutKey(map); } catch (Exception) { }
            r = key != null && Running.Contains(key);
            if (running.Count > 4)      // let go of maps that are gone (a save loaded, a layer closed)
            {
                List<Map> gone = new List<Map>();
                foreach (Map m in running.Keys) if (!Find.Maps.Contains(m)) gone.Add(m);
                foreach (Map m in gone) running.Remove(m);
            }
            running[map] = r;
            return r;
        }

        public static float Current(Map map)
        {
            return (map.uniqueID * 137 % 360) + Mathf.Sin(Find.TickManager.TicksGame / 9000f) * 35f;
        }

        bool Destination(Pawn p, FloatRange far, out IntVec3 dest)
        {
            // round 20: grazers. A creature that is no predator often makes for the weed, the kelp, the plants: a trip
            // ends beside one of them within its reach, so the gardens and the beds of weed are where the life is
            if (!p.RaceProps.predator && Rand.Chance(0.4f))
            {
                List<Thing> plants = map.listerThings.ThingsInGroup(ThingRequestGroup.Plant);
                for (int t = 0; t < 10 && plants.Count > 0; t++)
                {
                    Thing pl = plants.RandomElement();
                    if (!pl.Spawned || !pl.Position.InHorDistOf(p.Position, far.max) || pl.Position.InHorDistOf(p.Position, 3f)) continue;
                    IntVec3 c = pl.Position + GenAdj.AdjacentCellsAndInside[Rand.Range(0, 9)];
                    if (!c.InBounds(map) || !c.Standable(map) || !p.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                    dest = c;
                    return true;
                }
            }
            for (int t = 0; t < 14; t++)
            {
                // in a place with a current, most trips go with it (round 5)
                float ang = HasCurrent(map) && Rand.Chance(0.7f) ? Current(map) + Rand.Range(-50f, 50f) : Rand.Range(0f, 360f);
                IntVec3 c = p.Position + (Vector3Utility.FromAngleFlat(ang) * far.RandomInRange).ToIntVec3();
                if (!c.InBounds(map) || !c.Standable(map) || c.InHorDistOf(map.Center, 4f)) continue;
                if (!p.CanReach(c, PathEndMode.OnCell, Danger.Some)) continue;
                dest = c;
                return true;
            }
            dest = IntVec3.Invalid;
            return false;
        }

        // fish sent bolting this pass: the later behaviours of the same pass do not turn them round
        static readonly HashSet<Pawn> fleeing = new HashSet<Pawn>();

        // hold still where it is a while (a Wait the behaviours leave alone till it runs out)
        static void Hold(Pawn p, int ticks)
        {
            if (p.jobs == null || fleeing.Contains(p)) return;
            Job j = JobMaker.MakeJob(JobDefOf.Wait);
            j.expiryInterval = ticks;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
        }

        static void Go(Pawn p, IntVec3 c)
        {
            if (fleeing.Contains(p)) return;
            Job j = JobMaker.MakeJob(JobDefOf.GotoWander, c);
            j.locomotionUrgency = LocomotionUrgency.Walk;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
        }
    }
}
