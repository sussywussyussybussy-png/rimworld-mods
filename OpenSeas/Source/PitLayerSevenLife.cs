// LAYER SEVEN'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). The
// seventh layer's four seasons had three creatures a side each; four creatures join it, one to each season, and each one
// does a thing of its own. Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SILVER MOONY (the mirror floor, at night). A diamond of a fish as bright as a mirror, shoaling over a floor
//    that is a mirror too. When a hunter within eight of it is attacking a diver within ten, the moony turns its flank
//    to the hunter, and the hunter sees a diver in the floor and a diver in the fish and a diver in the water, and bites
//    the wrong one ("MIRROR"): it breaks off, cuts its mouth on the floor (a small cut) and turns away. Once every forty
//    seconds or so each. The first time, a message.
//  - THE CLEANER WRASSE (the prism caves, by day). A finger-long cleaner whose back splits the light into every colour.
//    It keeps a station, and comes up to divers (Curious, PitWays); a diver within two cells who is hurt has their worst
//    wound picked clean (an injury, not a scar, healed by two). Once every twenty seconds or so each. The first time, a
//    message.
//  - THE TULLY MONSTER (the fossil bed, at night). Known for ever from the stone of the fossil bed and never once alive:
//    a soft thing with a trunk and a toothed claw and its eyes at the ends of a bar across its back. A diver within four
//    cells sees it and works something out ("it's real"): intellectual learning (TullyLearn), and a good memory
//    (OS_PitTullySeen, +4, two days), once a day a diver.
//  - THE STARGAZER (the fallen stars, by day). A box-headed fish buried in the star dust with only its upturned eyes
//    showing. It lies on the star-iron, which is warm. When a diver comes within two and a half cells it bursts out of
//    the dust and away, and leaves the iron it was lying on uncovered: steel, and sometimes a little plasteel. Each
//    stargazer once.
//
// ErrorOnce 81241115 (81241116 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerSevenLife
    {
        public const string Moony = "Fish_Pit_Moony", Wrasse = "Fish_Pit_CleanerWrasse", Tully = "Fish_Pit_TullyMonster", Gazer = "Fish_Pit_Stargazer";
        public const string TullyMemory = "OS_PitTullySeen";
        public const float MirrorReach = 8f, MirrorVictim = 10f, MirrorCut = 3f, CleanReach = 2f, CleanHeal = 2f, TullyReach = 4f, TullyLearn = 400f, BurstReach = 2.5f, PlasteelChance = 0.35f;
        public const int MirrorRest = 2400, CleanRest = 1200, TullyRest = 600, TullyOncePer = 60000;
        public static readonly IntRange StarSteel = new IntRange(5, 10), StarPlasteel = new IntRange(1, 2);
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> taught = new Dictionary<int, int>();     // diver id -> tick a Tully monster last taught them
        static readonly HashSet<int> burst = new HashSet<int>();                      // stargazers that have left their iron
        static bool mirrorTold, cleanTold, tullyTold, burstTold;
        static Map last;

        static readonly Color Silver = new Color(0.88f, 0.92f, 1f), Prism = new Color(0.75f, 1f, 0.8f), Slate = new Color(0.85f, 0.78f, 0.95f), Star = new Color(1f, 0.95f, 0.75f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); taught.Clear(); burst.Clear(); mirrorTold = cleanTold = tullyTold = burstTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Moony && d != Wrasse && d != Tully && d != Gazer) continue;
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
                    if (d == Moony) Mirror(f, all, now);
                    else if (d == Wrasse) Clean(f, all, now);
                    else if (d == Tully) Riddle(f, all, now);
                    else Burst(f, all, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer seven's new life (" + d + "): " + e, 81241115); }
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

        // a hunter: a wild predator that is not a leviathan
        static bool Hunter(FishPawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Faction == null && f.RaceProps.predator && PitLeviathan.Of(f) == null;
        }

        static bool Attacking(Pawn p)
        {
            return p.CurJobDef == JobDefOf.AttackMelee && p.CurJob != null && p.CurJob.targetA.Thing != null;
        }

        static Pawn DiverNear(IReadOnlyList<Pawn> all, IntVec3 at, float r)
        {
            for (int i = 0; i < all.Count; i++) if (Diver(all[i]) && all[i].Position.InHorDistOf(at, r)) return all[i];
            return null;
        }

        static void TurnAway(Pawn f, IntVec3 from, int far)
        {
            if (f.jobs == null || f.InMentalState) return;
            IntVec3 d = f.Position - from;
            if (d.x == 0 && d.z == 0) d = new IntVec3(Rand.Bool ? 1 : -1, 0, Rand.Bool ? 1 : -1);
            IntVec3 away = f.Position + new IntVec3(Math.Sign(d.x) * far, 0, Math.Sign(d.z) * far);
            if (away.InBounds(f.Map) && away.Standable(f.Map) && f.CanReach(away, PathEndMode.OnCell, Danger.Deadly))
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, away), JobCondition.InterruptForced);
        }

        // ---- the silver moony: the hunter sees too many divers, and bites the floor
        static void Mirror(FishPawn m, IReadOnlyList<Pawn> all, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn h = all[i] as FishPawn;
                if (h == null || !Hunter(h) || h.InMentalState || !Attacking(h) || !h.Position.InHorDistOf(m.Position, MirrorReach)) continue;
                Pawn victim = h.CurJob.targetA.Thing as Pawn;
                if (!Diver(victim) || !victim.Position.InHorDistOf(m.Position, MirrorVictim)) continue;
                rest[m.thingIDNumber] = now + MirrorRest + Rand.Range(-300, 300);
                Map map = m.Map;
                MoteMaker.ThrowText(m.DrawPos, map, "MIRROR", Silver, 3f);
                FleckMaker.ThrowLightningGlow(m.DrawPos, map, 1.2f);
                h.jobs.EndCurrentJob(JobCondition.InterruptForced);
                if (h.Spawned && !h.Dead) h.TakeDamage(new DamageInfo(DamageDefOf.Cut, MirrorCut, 0f, -1f, null));
                if (h.Spawned && !h.Dead && !h.Downed)
                {
                    TurnAway(h, victim.Position, 5);
                    MoteMaker.ThrowText(h.DrawPos, map, "bit its reflection", Silver, 2.5f);
                }
                if (!mirrorTold)
                {
                    mirrorTold = true;
                    Messages.Message("A silver moony on the mirror floor turned its flank to the " + h.LabelShort + " that was going for " + victim.LabelShort + ", and the hunter saw " + victim.LabelShort + " three times over, in the floor and in the fish and in the water, and bit the wrong one: it cut its mouth on the mirror and turned away. Where the moonies shoal, a hunter cannot tell what is real.",
                        new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the cleaner wrasse: a hurt diver's worst wound picked clean
        static void Clean(FishPawn w, IReadOnlyList<Pawn> all, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !p.Position.InHorDistOf(w.Position, CleanReach) || p.health == null) continue;
                Hediff_Injury worst = null;
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count; k++)
                {
                    Hediff_Injury inj = hs[k] as Hediff_Injury;
                    if (inj == null || inj.IsPermanent() || inj.Severity <= 0f) continue;
                    if (worst == null || inj.Severity > worst.Severity) worst = inj;
                }
                if (worst == null) continue;
                rest[w.thingIDNumber] = now + CleanRest + Rand.Range(-200, 200);
                string what = worst.Label;
                worst.Heal(CleanHeal);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "cleaned", Prism, 2.5f);
                if (!cleanTold)
                {
                    cleanTold = true;
                    Messages.Message("A cleaner wrasse in the prism caves came up to " + p.LabelShort + " and picked at the " + what + " the way it picks at the fish that come to its station, and left it cleaner than any bandage. A hurt diver who stays near one is cleaned again and again.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the Tully monster: three hundred million years of guessing, answered
        static void Riddle(FishPawn t, IReadOnlyList<Pawn> all, int now)
        {
            Pawn first = null;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !p.Position.InHorDistOf(t.Position, TullyReach)) continue;
                int at;
                if (taught.TryGetValue(p.thingIDNumber, out at) && now - at < TullyOncePer) continue;
                taught[p.thingIDNumber] = now;
                if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, TullyLearn);
                ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(TullyMemory);
                if (memory != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(memory);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "it's real", Slate, 3f);
                if (first == null) first = p;
            }
            if (first == null) return;
            rest[t.thingIDNumber] = now + TullyRest;
            if (!tullyTold)
            {
                tullyTold = true;
                Messages.Message(first.LabelShort + " saw a Tully monster swimming over the fossil bed, the thing that is in half the stones there and that nobody ever saw alive: the trunk, the little claw, the eyes at the ends of the bar. Now it is obvious how it all fits. Whoever sees one learns something.",
                    new LookTargets(t), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- the stargazer: out of the dust, and the star-iron it was lying on left behind
        static void Burst(FishPawn g, IReadOnlyList<Pawn> all, int now)
        {
            if (burst.Contains(g.thingIDNumber)) return;
            Pawn diver = DiverNear(all, g.Position, BurstReach);
            if (diver == null) return;
            burst.Add(g.thingIDNumber);
            Map map = g.Map;
            IntVec3 at = g.Position;
            Thing steel = ThingMaker.MakeThing(ThingDefOf.Steel);
            steel.stackCount = StarSteel.RandomInRange;
            GenPlace.TryPlaceThing(steel, at, map, ThingPlaceMode.Near);
            bool plasteel = Rand.Chance(PlasteelChance);
            if (plasteel)
            {
                Thing p = ThingMaker.MakeThing(ThingDefOf.Plasteel);
                p.stackCount = StarPlasteel.RandomInRange;
                GenPlace.TryPlaceThing(p, at, map, ThingPlaceMode.Near);
            }
            FleckMaker.ThrowDustPuff(at, map, 2f);
            FleckMaker.ThrowLightningGlow(at.ToVector3Shifted(), map, 1.4f);
            MoteMaker.ThrowText(g.DrawPos, map, "star-iron", Star, 3f);
            TurnAway(g, diver.Position, 4);
            if (!burstTold)
            {
                burstTold = true;
                Messages.Message("A stargazer burst up out of the star dust under " + diver.LabelShort + "'s feet, all eyes and mouth, and was gone, and where it had lain there was a lump of iron from a fallen star, still a little warm" + (plasteel ? ", and something brighter in it" : "") + ". They bury themselves on the star-iron for the warmth. Each one gives its bed up once.",
                    new LookTargets(steel.Spawned ? (Thing)steel : diver), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
