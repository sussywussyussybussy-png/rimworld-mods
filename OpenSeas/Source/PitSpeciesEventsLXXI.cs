// SPECIES EVENTS, LXXI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXX): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight night creatures of the deeper natural places with no event of their own, all in the first hours of the night
// (seven to ten), when the night life has just come out.
//
//  - THE SLOUGH (the lava newt, the lava gardens): one within six cells of a diver, one check in six: it hisses at the
//    diver and backs off, and the ring of cracked skin it was shedding on the hot crack cools into black glass (pit
//    glass, SloughMin to SloughMax).
//  - THE WHEEL (the tar croc, the tar pits): one within six cells of a diver, one check in six: it rolls in the tar and
//    heaves up the iron tyre of a cart that went in long ago (steel, WheelMin to WheelMax).
//  - THE HALO (the vent shrimp, the vents): one within six cells of a diver, one check in six: the swarm finds the warm
//    of the diver's suit and crowds onto it, their back-eyes glowing, a halo (OS_PitThought_ShrimpHalo, +3, a day).
//  - THE THREADS (the bigfin squid, the pressing dark): one within six cells of a diver, one check in six: the threads of
//    its elbowed arms lie out in the lamplight along the water's every turn, a map of the currents (Intellectual,
//    ThreadsXp).
//  - THE PICKING (the giant amphipod, the unbottom): one within six cells of a diver, one check in six: a swarm of them
//    picks clean an old kit that has stopped moving and leaves what they cannot open (survival meals, PackMin to
//    PackMax).
//  - THE EARTHRISE (the earthshine, the hollow moon): one within six cells of a diver, one check in six: it rises over
//    the rim of a crater in front of them, blue and white, the way the earth rises over the moon (joy +Rise).
//  - THE GOLD TOOTH (the tooth hermit, the black maw): one within six cells of a diver, one check in six: it moves into a
//    new tooth and leaves its old one, which had a gold crown (gold, ToothMin to ToothMax).
//  - THE PRISM RING (the crystal jelly, the prism caves): one within six cells of a diver, one check in six: it takes
//    the diver's lamp light and throws it back as a ring of colour all round them, and they see how colours sit
//    together (Artistic, RingXp).
//
// ErrorOnce 81241727 (81241728 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXI
    {
        public const string Newt = "Fish_Pit_LavaNewt", Croc = "Fish_Pit_TarCroc", Shrimp = "Fish_Pit_VentShrimp", Bigfin = "Fish_Pit_BigfinSquid",
            Amphipod = "Fish_Pit_GiantAmphipod", Earth = "Fish_Pit_Earthshine", Hermit = "Fish_Pit_ToothHermit", Crystal = "Fish_Pit_CrystalJelly";
        public const string HaloThought = "OS_PitThought_ShrimpHalo";
        public const float ThreadsXp = 300f, RingXp = 300f, Rise = 0.3f;
        public const int SloughMin = 3, SloughMax = 6, WheelMin = 15, WheelMax = 25, PackMin = 2, PackMax = 3, ToothMin = 2, ToothMax = 4;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1100; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 19 || hour >= 22) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Newt, Croc, Shrimp, Bigfin, Amphipod, Earth, Hermit, Crystal };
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
                if (best[0] != null) Slough(map, best[0], divers);
                if (best[1] != null) Wheel(map, best[1], divers);
                if (best[2] != null) Halo(map, best[2], divers);
                if (best[3] != null) Threads(map, best[3], divers);
                if (best[4] != null) Picking(map, best[4], divers);
                if (best[5] != null) Earthrise(map, best[5], divers);
                if (best[6] != null) GoldTooth(map, best[6], divers);
                if (best[7] != null) PrismRing(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXI): " + e, 81241727); }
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

        static bool Once(string key, List<Pawn> divers, FishPawn f, float r, out Pawn who)
        {
            who = null;
            if (seen.Contains(key)) return false;
            who = Near(divers, f.Position, r);
            if (who == null || !Rand.Chance(1f / 6f)) return false;
            seen.Add(key);
            return true;
        }

        static void Say(Map map, FishPawn f, Pawn who, string mote, Color c, string text)
        {
            MoteMaker.ThrowText(f.DrawPos, map, mote, c, 3.5f);
            Messages.Message(text, new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Slough(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("newt", divers, f, 6f, out who)) return;
            Give(map, who.Position, "OS_PitGlass", Rand.RangeInclusive(SloughMin, SloughMax));
            Say(map, f, who, "*hss*", new Color(1f, 0.55f, 0.2f),
                "A lava newt as long as a dog was lying along a hot crack shedding its skin when " + who.LabelShort + " came up on it. It hissed, its cracks flaring orange, and backed off into the dark, and the ring of cracked skin it had left on the crack cooled while they watched into a husk of black glass, every crack of it kept.");
        }

        static void Wheel(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("croc", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Steel", Rand.RangeInclusive(WheelMin, WheelMax));
            Say(map, f, who, "*a roll*", new Color(0.4f, 0.4f, 0.45f),
                "The tar croc rolled in the tar pit near " + who.LabelShort + ", slowly, the way a crocodile rolls to tear a thing, and when it came up it had heaved up with it the iron tyre of a cart that went into the pit long before anyone now alive, and left it on the edge, and sank again. The iron under the tar is bright.");
        }

        static void Halo(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("ventshrimp", divers, f, 6f, out who)) return;
            Remember(who, HaloThought);
            Say(map, f, who, "*a halo*", new Color(1f, 0.75f, 0.6f),
                "A swarm of vent shrimp left their chimney and came to " + who.LabelShort + ", and found where their suit was warmest, round the helmet, and crowded onto it, hundreds of them, the pale-orange eye patches on their backs that see heat as light all glowing at once, so that for a while " + who.LabelShort + " walked the vents with a halo.");
        }

        static void Threads(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("bigfin", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, ThreadsXp);
            Say(map, f, who, "*threads*", new Color(0.9f, 0.5f, 0.45f),
                "A bigfin squid hung in " + who.LabelShort + "'s lamplight with its arms bent down at the elbow, and the threads of them trailed away further than the lamp could reach, and every one of them lay along the water's turn exactly, this way here and that way there: a map of every current in the pressing dark, drawn in thread. " + who.LabelShort.CapitalizeFirst() + " copied as much as they could.");
        }

        static void Picking(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("amphipod", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MealSurvivalPack", Rand.RangeInclusive(PackMin, PackMax));
            Say(map, f, who, "*picked clean*", new Color(0.95f, 0.92f, 0.85f),
                "A swarm of giant amphipods, pale and curled and as long as a forearm, came up out of the unbottom to an old canvas kitbag that had stopped moving a long time ago and picked it clean, the canvas, the straps, the leather, everything, and went back down, and left on the stone beside " + who.LabelShort + " the sealed meals they could not open.");
        }

        static void Earthrise(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("earthshine", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + Rise);
            Say(map, f, who, "*earthrise*", new Color(0.6f, 0.8f, 1f),
                "An earthshine rose over the rim of a crater in front of " + who.LabelShort + ", slowly, round and blue and white and glowing, the way the earth rises over the moon in the old photographs, and hung there over the grey dust, and " + who.LabelShort + " forgot for a while that they were at the bottom of the sea.");
        }

        static void GoldTooth(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("toothhermit", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Gold", Rand.RangeInclusive(ToothMin, ToothMax));
            Say(map, f, who, "*moving house*", new Color(1f, 0.85f, 0.35f),
                "A tooth hermit came out of the fallen tooth it lived in on the black maw, looked about, and moved into a bigger one beside " + who.LabelShort + ", and left its old one standing empty at their feet. The old one had a gold crown on it, a real one, as if the maw had once had a dentist.");
        }

        static void PrismRing(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("crystaljelly", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Artistic, RingXp);
            Say(map, f, who, "*a ring of colour*", new Color(0.6f, 1f, 0.75f),
                "A crystal jelly drifted into " + who.LabelShort + "'s lamp beam and took the light and threw it back split, a ring of every colour there is, all round them on the cave walls, and turned slowly so the ring turned. " + who.LabelShort.CapitalizeFirst() + " watched the colours slide past each other and came away knowing which go together and why.");
        }
    }
}
