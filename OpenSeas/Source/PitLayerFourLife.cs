// LAYER FOUR'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). Four
// creatures join the fourth layer, the hot one, one to each of its seasons, and each one does a thing of its own. Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved), like layers two and three's.
//
//  - THE SARCASTIC FRINGEHEAD (the brine vents, by day). A fish no longer than a finger that lives in an empty shell
//    by a vent and will not have anybody near it. A diver who comes within a cell and a half of one has it come out
//    at them with its mouth open, a mouth like a flowerpot, wider than its whole body, frilled yellow inside
//    ("GAPE!"), and it bites (3 bite). A fish of its own size or less that comes as close is gaped at and turns
//    tail. Once every twenty seconds or so. The first time it bites a diver, a message.
//  - THE MARINE IGUANA (the lava gardens, by day). A black lizard the colour of the cooled lava it basks on, that
//    dives for the weed on the warm rocks and comes back up with salt in it, which it sneezes out of its nose
//    ("ACHOO"): with no hunter within six cells it leaves a pinch of sea salt (OS_SeaSalt) on the rock beside it,
//    at most every couple of hours each, and at most six pinches a day on a layer. The first time, a message.
//  - THE HAGFISH (the tar pits, at night). A pink-grey eel-shaped thing with no jaws and no eyes worth the name,
//    that lives in the bones round the tar and eats the dead from the inside. A hunter that comes within a cell and
//    a half of one has its mouth and gills choked with slime ("slimed": five seconds stunned) and the hagfish ties
//    itself in a knot and slides out of it; slime is left on the floor. Once every half a minute or so each. The
//    first time, a message.
//  - THE TORPEDO RAY (the sulphur springs, at night). A round soft ray the colour of sulphur mud that lies buried in
//    it and stuns its prey with electricity. A hunter within a cell and a half is shocked ("ZAP": 8 burn, four
//    seconds stunned); a diver who steps right beside one (within a cell) gets a jolt that numbs them ("numbed",
//    a second and a half stunned). Once every fifteen seconds or so each. The first time each, a message.
//
// ErrorOnce 81241098 to 81241099. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerFourLife
    {
        public const string Fringehead = "Fish_Pit_SarcasticFringehead", Iguana = "Fish_Pit_MarineIguana", Hagfish = "Fish_Pit_Hagfish", Torpedo = "Fish_Pit_TorpedoRay";
        public const float GapeReach = 1.5f, SneezeClear = 6f, SlimeReach = 1.5f, ZapReach = 1.5f, NumbReach = 1.1f;
        public const int GapeRest = 1200, GapeBite = 3, SneezeRest = 5000, SneezesADay = 6, SlimeRest = 1800, SlimeStun = 300;
        public const int ZapRest = 900, ZapDamage = 8, ZapStun = 240, NumbStun = 90;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static int sneezeDay = -1, sneezes;
        static bool gapeTold, sneezeTold, slimeTold, zapTold, numbTold;
        static Map last;

        static readonly Color Frill = new Color(1f, 0.86f, 0.3f), Salt = new Color(0.95f, 0.95f, 0.9f), Slime = new Color(0.85f, 0.95f, 0.8f), Spark = new Color(0.7f, 0.9f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); sneezes = 0; sneezeDay = -1; gapeTold = sneezeTold = slimeTold = zapTold = numbTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Fringehead && d != Iguana && d != Hagfish && d != Torpedo) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || Stunned(f)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Fringehead) Gape(f, all, now);
                    else if (d == Iguana) Sneeze(f, all, now);
                    else if (d == Hagfish) SlimeOut(f, all, now);
                    else Zap(f, all, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer four's new life (" + d + "): " + e, 81241098); }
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

        static void Stun(Pawn p, int ticks, Thing by)
        {
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, by, false, true, false);
        }

        // ---- the sarcastic fringehead: gapes at whoever comes near its shell
        static void Gape(FishPawn g, IReadOnlyList<Pawn> all, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == g || p == null || !p.Spawned || p.Dead || p.Downed || !p.Position.InHorDistOf(g.Position, GapeReach)) continue;
                if (Diver(p))
                {
                    rest[g.thingIDNumber] = now + GapeRest;
                    if (g.rotationTracker != null) g.rotationTracker.FaceTarget(p);
                    MoteMaker.ThrowText(g.DrawPos, g.Map, "GAPE!", Frill, 2.5f);
                    p.TakeDamage(new DamageInfo(DamageDefOf.Bite, GapeBite, 0f, -1f, g));
                    if (!gapeTold)
                    {
                        gapeTold = true;
                        Messages.Message("A sarcastic fringehead, a fish no longer than a finger, came out of its shell by a vent at " + p.LabelShort + " with its mouth open wider than its whole body, frilled yellow inside, and bit them for coming near. They are best given room.",
                            new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    return;
                }
                FishPawn f = p as FishPawn;
                if (f == null || !Wild(f) || f.BodySize > g.BodySize || PitLeviathan.Of(f) != null || f.Fish.defName == Fringehead) continue;
                rest[g.thingIDNumber] = now + GapeRest;
                MoteMaker.ThrowText(g.DrawPos, g.Map, "GAPE!", Frill, 2.5f);
                IntVec3 away = f.Position + (f.Position - g.Position) * 3;
                if (f.jobs != null && away.InBounds(f.Map) && away.Standable(f.Map) && f.CanReach(away, PathEndMode.OnCell, Danger.Deadly))
                    f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, away), JobCondition.InterruptForced);
                return;
            }
        }

        // ---- the marine iguana: sneezes out the salt from the weed it ate
        static void Sneeze(FishPawn ig, IReadOnlyList<Pawn> all, int now)
        {
            rest[ig.thingIDNumber] = now + SneezeRest + Rand.Range(-600, 600);
            int day = GenDate.DaysPassed;
            if (day != sneezeDay) { sneezeDay = day; sneezes = 0; }
            if (sneezes >= SneezesADay || HunterNear(all, ig, SneezeClear) != null) return;
            ThingDef salt = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaSalt");
            if (salt == null) return;
            Thing pinch = ThingMaker.MakeThing(salt);
            pinch.stackCount = 1;
            if (!GenPlace.TryPlaceThing(pinch, ig.Position, ig.Map, ThingPlaceMode.Near)) return;
            sneezes++;
            MoteMaker.ThrowText(ig.DrawPos, ig.Map, "ACHOO", Salt, 2.5f);
            if (!sneezeTold)
            {
                sneezeTold = true;
                Messages.Message("A marine iguana basking on the warm black rock of the lava gardens sneezed, and left a white crust of salt beside it: the salt of the weed it dives for, which it blows out of its nose. It can be picked up.",
                    new LookTargets(pinch), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- the hagfish: chokes a hunter with slime and slides away
        static void SlimeOut(FishPawn h, IReadOnlyList<Pawn> all, int now)
        {
            FishPawn hunter = HunterNear(all, h, SlimeReach);
            if (hunter == null) return;
            rest[h.thingIDNumber] = now + SlimeRest;
            Map map = h.Map;
            MoteMaker.ThrowText(hunter.DrawPos, map, "slimed", Slime, 3f);
            Stun(hunter, SlimeStun, h);
            ThingDef filth = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Slime") ?? DefDatabase<ThingDef>.GetNamedSilentFail("Filth_AnimalFilth");
            if (filth != null) for (int k = 0; k < 2; k++) FilthMaker.TryMakeFilth(h.Position + GenAdj.AdjacentCellsAndInside[Rand.Range(0, 9)], map, filth);
            string what = hunter.LabelShort;
            if (!slimeTold)
            {
                slimeTold = true;
                Messages.Message("A hagfish in the bones by the tar choked the " + what + " that came for it: a bucket of slime in a moment, mouth and gills full of it, and the hagfish tied itself in a knot and slid out of the mess. The hunter will be a while getting it out.",
                    new LookTargets(hunter), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---- the torpedo ray: shocks a hunter, numbs a diver who steps beside it
        static void Zap(FishPawn r, IReadOnlyList<Pawn> all, int now)
        {
            Map map = r.Map;
            FishPawn hunter = HunterNear(all, r, ZapReach);
            if (hunter != null)
            {
                rest[r.thingIDNumber] = now + ZapRest;
                string what = hunter.LabelShort;
                MoteMaker.ThrowText(hunter.DrawPos, map, "ZAP", Spark, 3f);
                FleckMaker.ThrowMicroSparks(hunter.DrawPos, map);
                hunter.TakeDamage(new DamageInfo(DamageDefOf.Burn, ZapDamage, 0f, -1f, r));
                if (!hunter.Dead && hunter.Spawned) Stun(hunter, ZapStun, r);
                if (!zapTold)
                {
                    zapTold = true;
                    Messages.Message("A torpedo ray buried in the sulphur mud shocked the " + what + " that came over it: a crack, a spark in the water, and the hunter hanging there stiff.",
                        new LookTargets(r), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !p.Position.InHorDistOf(r.Position, NumbReach)) continue;
                rest[r.thingIDNumber] = now + ZapRest;
                MoteMaker.ThrowText(p.DrawPos, map, "numbed", Spark, 2.5f);
                FleckMaker.ThrowMicroSparks(p.DrawPos, map);
                Stun(p, NumbStun, r);
                if (!numbTold)
                {
                    numbTold = true;
                    Messages.Message(p.LabelShort + " stepped right beside a torpedo ray lying buried in the sulphur mud and got a jolt through the boots that numbed them to the knees for a moment. Walk wide of the round shapes in the mud.",
                        new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
        }
    }
}
