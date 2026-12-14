// SPECIES EVENTS, LX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LIX): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight more of the newest creatures of the drowned places (stratum life LIX and LXII), each of which already has a
// daytime habit of its own; these are what they do at dusk (16 to 20), the last of their day, before day life slips
// away at night (PitBiomes.cs).
//
//  - THE LAST EDITION (the compositor blenny, the drowned printing works, at dusk): one within six cells of a diver,
//    one check in six: the blennies set a whole front page in the chase, backwards, and the diver reads in it the
//    edition that was on the press the night the works went under (OS_PitThought_LastEdition, +3, a day).
//  - THE SEALED POTS (the wax angelfish, the drowned waxworks, at dusk): one within six cells of a diver, one check in
//    six: it leads them to the modellers' larder, where the food was kept under wax, and it kept (Pemmican, WaxPots).
//  - THE BELL (the firehouse molly, the drowned fire station, at dusk): one within eight cells of a diver, one check
//    in six: the station bell gives one stroke as the light goes, and the molly runs the old route round the engine
//    with the diver after it (OS_PitThought_RanTheBell, +4, a day).
//  - THE RING (the loupe goby, the drowned pawnshop, at dusk): one within six cells of a diver, one check in six: it
//    brings out the last pledge of all, a ring that was never redeemed, and drops it in the diver's glove (Gold,
//    RingGold).
//  - THE SHOEING (the rasp filefish, the drowned smithy, at dusk): one within six cells of a diver, one check in six:
//    it shows them, on the ghost of a hoof left in the clay of the smithy floor, how a farrier trims and fits a shoe
//    (Animals, ShoeingXp).
//  - THE CELLAR CASK (the hop pipefish, the drowned brewery, at dusk): one within six cells of a diver, one check in
//    six: it drifts down into the cellar and the diver follows, to a cask whose bung has held (Beer, CaskBeer).
//  - THE LONG WALK (the spinner's gunnel, the drowned ropewalk, at dusk): one within eight cells of a diver, one check
//    in six: it lays a rope the length of the walk, backwards, three strands into one, and the diver walks it with it
//    (Crafting, WalkXp).
//  - THE LAST COMB (the honeycomb moray, the drowned apiary, at dusk): one within six cells of a diver, one check in
//    six: it coils off a skep it has been lying round all day, and the comb inside is whole and full (OS_PitLimeHoney,
//    CombHoney).
//
// ErrorOnce 81241626 (81241627 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLX
    {
        public const string Blenny = "Fish_Pit_CompositorBlenny", Angel = "Fish_Pit_WaxAngelfish", Molly = "Fish_Pit_FirehouseMolly",
            Goby = "Fish_Pit_LoupeGoby", Filefish = "Fish_Pit_RaspFilefish", Pipefish = "Fish_Pit_HopPipefish",
            Gunnel = "Fish_Pit_SpinnersGunnel", Moray = "Fish_Pit_HoneycombMoray";
        public const string EditionThought = "OS_PitThought_ReadLastEdition", BellThought = "OS_PitThought_RanTheBell";
        public const float ShoeingXp = 300f, WalkXp = 300f;
        public const int WaxPots = 12, RingGold = 4, CaskBeer = 8, CombHoney = 6;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1900; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 16 || hour >= 20) return;                                                    // all of these are at dusk, the last of their day
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Blenny, Angel, Molly, Goby, Filefish, Pipefish, Gunnel, Moray };
            FishPawn[] best = new FishPawn[kinds.Length];
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                int k = Array.IndexOf(kinds, f.Fish.defName);
                if (k < 0) continue;
                if (best[k] == null || Nearest(divers, f) < Nearest(divers, best[k])) best[k] = f;
            }
            try
            {
                if (best[0] != null) LastEdition(map, best[0], divers);
                if (best[1] != null) SealedPots(map, best[1], divers);
                if (best[2] != null) Bell(map, best[2], divers);
                if (best[3] != null) Ring(map, best[3], divers);
                if (best[4] != null) Shoeing(map, best[4], divers);
                if (best[5] != null) CellarCask(map, best[5], divers);
                if (best[6] != null) LongWalk(map, best[6], divers);
                if (best[7] != null) LastComb(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LX): " + e, 81241626); }
        }

        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static float Nearest(List<Pawn> divers, Thing t)
        {
            float best = 9999f;
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i])) best = Mathf.Min(best, (divers[i].Position - t.Position).LengthHorizontal);
            return best;
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            Pawn best = null; float bd = r + 1f;
            for (int i = 0; i < divers.Count; i++)
            {
                if (!Able(divers[i])) continue;
                float dd = (divers[i].Position - c).LengthHorizontal;
                if (dd <= r && dd < bd) { best = divers[i]; bd = dd; }
            }
            return best;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Give(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (d == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }

        static void Learn(Pawn p, SkillDef sk, float xp)
        {
            if (p.skills != null) p.skills.Learn(sk, xp, true);
        }

        static void Stun(Pawn p, int ticks)
        {
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, null, false, true);
        }

        static bool Once(string key, List<Pawn> divers, FishPawn f, float r, out Pawn who)
        {
            who = null;
            if (seen.Contains(key)) return false;
            who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            return true;
        }

        static void LastEdition(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("blenny", divers, f, 6f, out who)) return;
            Remember(who, EditionThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*click click click*", new Color(0.75f, 0.75f, 0.8f), 3.5f);
            Messages.Message("As the light went in the drowned printing works the compositor blennies set a whole front page in the chase, every one of them at once, backwards, the way compositors do, and " + who.LabelShort + " read it in the mirror of an old ink slab. It was the edition that was on the press the night the works went under: the weather, the prices at market, a lost dog, a wedding. Nobody ever read it but them.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void SealedPots(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("angel", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Pemmican", WaxPots);
            MoteMaker.ThrowText(f.DrawPos, map, "*a seal of wax*", new Color(0.95f, 0.88f, 0.7f), 3.5f);
            Messages.Message("A wax angelfish led " + who.LabelShort + " past the figures in the drowned waxworks, in the last of the light, to the modellers' little larder at the back, where they kept their food the way they kept everything: under a good thick seal of wax. The seals had held. It was all still good.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Bell(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("molly", divers, f, 8f, out who)) return;
            Remember(who, BellThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*DING*", new Color(0.95f, 0.3f, 0.25f), 4f);
            Messages.Message("At dusk the bell of the drowned fire station gave a single stroke on its own, as the current moved it, and the firehouse molly was off at once, round and round the old engine, the way the station dog ran when the bell went. " + who.LabelShort + " ran after it, the whole route, laughing into their helmet. The bell did not ring again.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Ring(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("goby", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", RingGold);
            MoteMaker.ThrowText(f.DrawPos, map, "*the last pledge*", new Color(1f, 0.85f, 0.4f), 3.5f);
            Messages.Message("At dusk the loupe goby in the drowned pawnshop went in under the counter and came out with the last pledge of all, the one at the very back of the drawer: a gold wedding ring with a ticket tied to it, never redeemed. It looked at " + who.LabelShort + " through its great brass eye for a long time, and then dropped the ring in their glove.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Shoeing(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("filefish", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Animals, ShoeingXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*rasp*", new Color(0.7f, 0.72f, 0.75f), 3.5f);
            Messages.Message("Pressed in the clay floor of the drowned smithy is the print of a horse's hoof, from the last horse that was shod there, and at dusk a rasp filefish went over it, slowly, edge to edge, trimming the ghost of the hoof flat and true the way a farrier does, while " + who.LabelShort + " watched. They know now how a hoof is kept, and where a shoe goes, and where it must not.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void CellarCask(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("pipefish", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Beer", CaskBeer);
            MoteMaker.ThrowText(f.DrawPos, map, "*hops*", new Color(0.7f, 0.9f, 0.5f), 3.5f);
            Messages.Message("A hop pipefish drifted down the cellar steps of the drowned brewery as the light went, and " + who.LabelShort + " followed it, to a cask at the back whose bung had held all this time. What was in it had gone on quietly being beer.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void LongWalk(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("gunnel", divers, f, 8f, out who)) return;
            Learn(who, SkillDefOf.Crafting, WalkXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*three into one*", new Color(0.8f, 0.68f, 0.45f), 3.5f);
            Messages.Message("At dusk the spinner's gunnel laid a rope the whole length of the drowned ropewalk, swimming backwards, three strands twisting into one behind it, and " + who.LabelShort + " walked it with it from the wheel to the far end, the way the ropemakers walked it every day of their lives. By the end they had the lay of it in their hands.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void LastComb(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("moray", divers, f, 6f, out who)) return;
            Give(map, who.Position, "OS_PitLimeHoney", CombHoney);
            MoteMaker.ThrowText(f.DrawPos, map, "*hum*", new Color(1f, 0.8f, 0.3f), 3.5f);
            Messages.Message("The honeycomb moray of the drowned apiary had lain coiled round one old skep all day, and at dusk it uncoiled and went, and left " + who.LabelShort + " to look inside. The comb was whole, every cell capped, and full. It had been keeping it warm.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
