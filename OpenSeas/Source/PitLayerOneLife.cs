// LAYER ONE'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). Four
// creatures join the first layer, one to each of its seasons, and each one does a thing of its own. Every 250 ticks on
// a cesspit layer, from PitHunt. Kept while the layer is (not saved), like the garibaldi's patch.
//
//  - THE LETTUCE SLUG (the drowned garden, by day). A sea slug that keeps the green of the weed it eats and lives on
//    the light, frilled like a lettuce. Sitting still it basks, and a hurt one mends a little each time. And it takes a
//    diver who stands still beside it for a sunny rock: now and then one climbs up onto their helmet to bask under
//    their lamp, and comes home with them (a lettuce slug in their pack, "basking" over it).
//  - THE HAIRY FROGFISH (the blazing reef, by day). A shaggy ball of weed with a lure on its nose, that sits so still
//    nothing knows it is there. A small fish (no bigger than it is) that comes within a cell and a half is gone: the
//    fastest strike in the sea, swallowed whole ("gulp!"). Once an hour each at most; a message now and then.
//  - THE SUNFLOWER STAR (the kelp cathedral, at night). A sea star of twenty-four arms as wide as a cartwheel, that runs
//    across the floor faster than a diver walks. Everything small and slow that crawls runs from it: a small creature
//    that is not a hunter within three and a half cells of a moving one flees ("run!" now and then), and the first
//    time in a dive that three run at once there is a message: the rout. It leaves an arm and gets away when hurt
//    (Shed, PitWays).
//  - THE LUMPSUCKER (the ice grotto, at night). A round bumpy fish with a sucker on its belly that sticks it fast to
//    the ice. Beside a diver who stands still it now and then sticks itself to their boot instead
//    (OS_PitLumpsuckerStuck: a little slower) and stays there for an hour or so; then it lets go, and they have it.
//
// ErrorOnce 81241071 to 81241074. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerOneLife
    {
        public const string Slug = "Fish_Pit_LettuceSlug", Frogfish = "Fish_Pit_HairyFrogfish", Star = "Fish_Pit_SunflowerStar", Lump = "Fish_Pit_Lumpsucker";
        public const string StuckDef = "OS_PitLumpsuckerStuck";
        public const float Beside = 1.5f, StarReach = 3.5f;
        public const float BaskHeal = 0.6f, ClimbChance = 0.12f, StickChance = 0.1f, GulpChance = 0.35f;
        public const int GulpRest = 2500, ClimbRest = 2500, GulpNews = 60000;
        static readonly Dictionary<int, int> lastGulp = new Dictionary<int, int>();     // frogfish id -> tick
        static readonly Dictionary<int, int> lastClimb = new Dictionary<int, int>();    // diver id -> tick
        static bool routTold;
        static int gulpTold = -999999;
        static Map last;

        static readonly Color Green = new Color(0.55f, 0.95f, 0.5f), Sand = new Color(1f, 0.8f, 0.55f), Ice = new Color(0.7f, 0.9f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { lastGulp.Clear(); lastClimb.Clear(); routTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            // a copy: a slug that climbs on or a fish that is swallowed leaves the list
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Slug && d != Frogfish && d != Star && d != Lump) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead) continue;
                string d = f.Fish.defName;
                try
                {
                    if (d == Slug) Bask(f, all);
                    else if (d == Frogfish) Lurk(f, all);
                    else if (d == Star) Run(f, all);
                    else Stick(f, all);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer one's new life (" + d + "): " + e, 81241071); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
        }

        static bool Still(Pawn p)
        {
            return p.pather == null || !p.pather.Moving;
        }

        // ---- the lettuce slug: basks, mends, and climbs up onto a still diver
        static void Bask(FishPawn s, IReadOnlyList<Pawn> all)
        {
            if (!Still(s)) return;
            List<Hediff_Injury> hurts = new List<Hediff_Injury>();
            s.health.hediffSet.GetHediffs(ref hurts);
            if (hurts.Count > 0) hurts[0].Heal(BaskHeal);
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !Still(p) || !p.Position.InHorDistOf(s.Position, Beside)) continue;
                int t;
                if (lastClimb.TryGetValue(p.thingIDNumber, out t) && now - t < ClimbRest) continue;
                if (!Rand.Chance(ClimbChance)) return;
                lastClimb[p.thingIDNumber] = now;
                Map map = s.Map;
                MoteMaker.ThrowText(p.DrawPos, map, "basking", Green, 3f);
                Thing item = ThingMaker.MakeThing(s.Fish);
                s.Destroy(DestroyMode.Vanish);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(item)) GenPlace.TryPlaceThing(item, p.Position, map, ThingPlaceMode.Near);
                Messages.Message("A lettuce slug has climbed up onto " + p.LabelShort + "'s helmet to bask under the lamp. It does not want to get down, so it is coming home.",
                    new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---- the hairy frogfish: sits still and swallows what comes too near
        static void Lurk(FishPawn g, IReadOnlyList<Pawn> all)
        {
            int now = Find.TickManager.TicksGame;
            int t;
            if (lastGulp.TryGetValue(g.thingIDNumber, out t) && now - t < GulpRest) return;
            if (g.CurJobDef == JobDefOf.Flee || g.InMentalState) return;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == g || f.Dead || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (f.Fish.defName == Frogfish || f.BodySize > g.BodySize || PitLeviathan.Of(f) != null) continue;
                if (!f.Position.InHorDistOf(g.Position, Beside)) continue;
                if (!Rand.Chance(GulpChance)) return;
                lastGulp[g.thingIDNumber] = now;
                Map map = g.Map;
                string what = f.LabelShort;
                MoteMaker.ThrowText(g.DrawPos, map, "gulp!", Sand, 2.5f);
                FleckMaker.ThrowDustPuff(f.DrawPos, map, 0.6f);
                f.Destroy(DestroyMode.Vanish);
                if (now - gulpTold > GulpNews)
                {
                    gulpTold = now;
                    Messages.Message("A hairy frogfish swallowed a " + what + " whole. It was a shaggy lump of weed on the reef, and then the " + what + " came near it, and then there was only the lump of weed.",
                        new LookTargets(g), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
        }

        // ---- the sunflower star: everything small and slow runs from it
        static void Run(FishPawn s, IReadOnlyList<Pawn> all)
        {
            if (Still(s)) return;
            int fled = 0;
            Map map = s.Map;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == s || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null || f.jobs == null) continue;
                if (f.Fish.defName == Star || f.RaceProps.predator || f.BodySize > s.BodySize || f.CurJobDef == JobDefOf.Flee) continue;
                if (PitLeviathan.Of(f) != null || !f.Position.InHorDistOf(s.Position, StarReach)) continue;
                IntVec3 to = CellFinderLoose.GetFleeDest(f, new List<Thing> { s }, 9f);
                if (!to.IsValid || to == f.Position) continue;
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Flee, to, s), JobCondition.InterruptForced);
                if (Rand.Chance(0.25f)) MoteMaker.ThrowText(f.DrawPos, map, "run!", Sand, 2f);
                fled++;
            }
            if (fled >= 3 && !routTold)
            {
                routTold = true;
                Messages.Message("A sunflower star is crossing the kelp cathedral's floor on its twenty-four arms, and everything small that crawls there is running from it at once.",
                    new LookTargets(s), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---- the lumpsucker: sticks itself to a still diver's boot
        static void Stick(FishPawn l, IReadOnlyList<Pawn> all)
        {
            HediffDef stuck = DefDatabase<HediffDef>.GetNamedSilentFail(StuckDef);
            if (stuck == null) return;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !Still(p) || !p.Position.InHorDistOf(l.Position, Beside)) continue;
                if (p.health.hediffSet.HasHediff(stuck)) continue;
                if (!Rand.Chance(StickChance)) return;
                MoteMaker.ThrowText(p.DrawPos, p.Map, "stuck!", Ice, 2.5f);
                l.Destroy(DestroyMode.Vanish);
                p.health.AddHediff(stuck);
                Messages.Message("A lumpsucker has stuck itself to " + p.LabelShort + "'s boot with the sucker on its belly, as if the boot were a lump of ice. It will let go when it is ready.",
                    new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }
    }

    // The lumpsucker on a boot: when it lets go (the hediff runs out), the diver has it.
    public class Hediff_PitLumpsucker : HediffWithComps
    {
        public override void PostRemoved()
        {
            base.PostRemoved();
            try
            {
                if (pawn == null || pawn.Dead) return;
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(PitLayerOneLife.Lump);
                if (d == null) return;
                Thing item = ThingMaker.MakeThing(d);
                if (pawn.inventory != null && pawn.inventory.innerContainer.TryAdd(item)) { }
                else if (pawn.MapHeld != null) GenPlace.TryPlaceThing(item, pawn.PositionHeld, pawn.MapHeld, ThingPlaceMode.Near);
                else return;
                if (pawn.Spawned) MoteMaker.ThrowText(pawn.DrawPos, pawn.Map, "pop", new Color(0.7f, 0.9f, 1f), 2f);
                if (pawn.Faction == Faction.OfPlayer)
                    Messages.Message("The lumpsucker on " + pawn.LabelShort + "'s boot has let go at last, with a pop. " + pawn.LabelShort + " has kept it.",
                        new LookTargets(pawn), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lumpsucker letting go: " + e, 81241072); }
        }
    }
}
