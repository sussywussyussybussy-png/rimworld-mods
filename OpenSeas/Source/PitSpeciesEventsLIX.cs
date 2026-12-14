// SPECIES EVENTS, LIX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LVIII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight of the newest creatures of the drowned places (stratum life LVIII and LXI), each of which already has a daytime
// habit of its own; these are what they do at dusk (16 to 20), the last of their day, as the places
// go dark; day life slips away at night (PitBiomes.cs), so they are not there later.
//
//  - THE SPARKS (the spark plug blenny, the drowned motor garage, at dusk): one within eight cells of a diver, one
//    check in six: a shoal of them sparking at once lights the garage in blue flashes, and in one of the flashes the
//    diver sees an old toolbox, and in it a part wrapped in oilcloth that still works (ComponentIndustrial, GaragePart).
//  - THE LAUNCH (the christening sprat, the drowned boatyard, at dusk): one within eight cells of a diver, one check in
//    six: a whole school bursts one after another against the bow of the unfinished hull on the slip, and the diver
//    sees, in the bubbles, how she was meant to be finished (Construction, LaunchXp).
//  - THE MEAL ARK (the miller's thumb, the drowned watermill, at dusk): one within six cells of a diver, one check in
//    six: they nose at the lid of an old meal ark until the diver lifts it, and inside, dry under a skin of air, is
//    corn that was never ground (RawCorn, ArkCorn).
//  - THE PRINT (the thumbprint loach, the drowned pottery, at dusk): one within six cells of a diver, one check in six:
//    it leads the diver to a pot on a shelf whose thumbprints are exactly their own (OS_PitThought_LoachPrint, +2, a day).
//  - THE FITTING (the pinstripe goby, the drowned tailor's shop, at dusk): one within six cells of a diver, one check
//    in six: the gobies swim round them with their tape-measure fins and chalk them all over for a suit, and the diver
//    learns how a body is measured (Crafting, FittingXp).
//  - THE LAST POST (the bandsman cornetfish, the drowned bandstand, at dusk): one within eight cells of a diver, one
//    check in six: alone on the bandstand it plays the last post, slow, to the empty chairs, and the diver stands to
//    hear it out (recreation, PostJoy).
//  - THE SEALED BOTTLE (the tincture seahorse, the drowned chemist's shop, at dusk): one within six cells of a diver,
//    one check in six: it herds them, with little pushes, to the back of a shelf where a box of medicine is still sealed
//    (MedicineIndustrial, SealedMeds).
//  - THE NUMBERS (the line catfish, the drowned telephone exchange, at dusk): one within six cells of a diver, one
//    check in six: it plugs a cord into the board and a flat voice reads out numbers, in fives, until dark, and by
//    the end the diver has the cipher (Intellectual, NumbersXp).
//
// ErrorOnce 81241616 (81241617 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLIX
    {
        public const string Blenny = "Fish_Pit_SparkPlugBlenny", Sprat = "Fish_Pit_ChristeningSprat", Thumb = "Fish_Pit_MillersThumb",
            Loach = "Fish_Pit_ThumbprintLoach", Goby = "Fish_Pit_PinstripeGoby", Cornet = "Fish_Pit_BandsmanCornetfish",
            Seahorse = "Fish_Pit_TinctureSeahorse", Catfish = "Fish_Pit_LineCatfish";
        public const string PrintThought = "OS_PitThought_LoachPrint";
        public const float LaunchXp = 250f, FittingXp = 250f, NumbersXp = 300f, PostJoy = 0.3f;
        public const int GaragePart = 1, ArkCorn = 25, SealedMeds = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2300; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 16 || hour >= 20) return;                                                    // all of these are at dusk, the last of their day
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Blenny, Sprat, Thumb, Loach, Goby, Cornet, Seahorse, Catfish };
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
                if (best[0] != null) Sparks(map, best[0], divers);
                if (best[1] != null) Launch(map, best[1], divers);
                if (best[2] != null) MealArk(map, best[2], divers);
                if (best[3] != null) Print(map, best[3], divers);
                if (best[4] != null) Fitting(map, best[4], divers);
                if (best[5] != null) LastPost(map, best[5], divers);
                if (best[6] != null) SealedBottle(map, best[6], divers);
                if (best[7] != null) Numbers(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LIX): " + e, 81241616); }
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

        static void Sparks(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("blenny", divers, f, 8f, out who)) return;
            Give(map, who.Position, "ComponentIndustrial", GaragePart);
            MoteMaker.ThrowText(f.DrawPos, map, "*crack*", new Color(0.55f, 0.75f, 1f), 3.5f);
            Messages.Message("At dusk in the drowned motor garage a whole shoal of spark plug blennies sparked at once, at nothing, the way they do, and the dim garage jumped out at them in blue flashes: the pit, the hoists, the cars on their rims. In one of the flashes " + who.LabelShort + " saw a toolbox under a bench, and in it, wrapped in oilcloth and quite dry, a part that still works.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Launch(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sprat", divers, f, 8f, out who)) return;
            Learn(who, SkillDefOf.Construction, LaunchXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*fizz*", new Color(0.55f, 0.85f, 0.6f), 3.5f);
            Messages.Message("A school of christening sprats burst, one after another, hundreds of them, against the bow of the unfinished hull on the slip in the drowned boatyard, until the whole of her was wrapped in fizzing silver bubbles. For a moment, lit up in them, " + who.LabelShort + " could see the lines of her as she was meant to be finished: every plank that was never fitted, in its place. They have the shape of her in their head yet.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void MealArk(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("thumb", divers, f, 6f, out who)) return;
            Give(map, who.Position, "RawCorn", ArkCorn);
            MoteMaker.ThrowText(f.DrawPos, map, "*nudge*", new Color(0.9f, 0.85f, 0.7f), 3.5f);
            Messages.Message("Three miller's thumbs in the drowned watermill kept nosing at the lid of an old meal ark as the light went, and would not stop, so " + who.LabelShort + " lifted it for them. A skin of air had been trapped under the lid all these years, and under it, dry, was corn that was never ground. The thumbs looked at it for a while, with their broad flat heads, and went away satisfied.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Print(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("loach", divers, f, 6f, out who)) return;
            Remember(who, PrintThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*whorl*", new Color(0.85f, 0.5f, 0.35f), 3.5f);
            Messages.Message("A thumbprint loach led " + who.LabelShort + " along the shelves of the drowned pottery, nosing at their glove, to one small pot at the back. The thumbprints left in its clay when it was thrown were exactly " + who.LabelShort + "'s own: every whorl, every line, both thumbs. Whoever made it had their hands. They put it back where it was.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        static void Fitting(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("goby", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Crafting, FittingXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*chalk*", new Color(0.95f, 0.95f, 0.9f), 3.5f);
            Messages.Message("The pinstripe gobies of the drowned tailor's shop came out at dusk and swam round " + who.LabelShort + ", round and round, laying their tape-measure fins along an arm, a leg, across the shoulders, and marked them all over with chalk crosses for a suit. " + who.LabelShort + " stood still for it, and watched how it was done, and knows now how a body is measured for cloth.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void LastPost(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("cornet", divers, f, 8f, out who)) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || (p.Position - f.Position).LengthHorizontal > 12f) continue;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(PostJoy, JoyKindDefOf.Social);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*the last post*", new Color(0.9f, 0.3f, 0.25f), 4f);
            Messages.Message("Alone on the drowned bandstand at dusk, a bandsman cornetfish played the last post through its snout, slowly, to the rows of empty chairs, and the sheet music did not lift on the stands for it. " + who.LabelShort + " stood, without quite knowing why, until the last note had gone out over the water.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void SealedBottle(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("seahorse", divers, f, 6f, out who)) return;
            Give(map, who.Position, "MedicineIndustrial", SealedMeds);
            MoteMaker.ThrowText(f.DrawPos, map, "*push*", new Color(0.85f, 0.6f, 0.25f), 3.5f);
            Messages.Message("A tincture seahorse in the drowned chemist's shop, lit amber in the dusk, herded " + who.LabelShort + " along the shelves with small, firm pushes of its snout, the way a chemist steers a customer, to the very back of the bottom shelf, where a box of medicine was still sealed in its wax paper. It watched them take it, and went back to its bottles.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Numbers(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("catfish", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Intellectual, NumbersXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*four. seven. two.*", new Color(0.95f, 0.75f, 0.35f), 4f);
            Messages.Message("At dusk in the drowned telephone exchange a line catfish plugged one of its cords into the board, and a lamp lit, and " + who.LabelShort + " put the headset to their helmet. A flat voice was reading out numbers, in fives, very clearly, over and over. They listened until the light went. By the end they had worked out the cipher, but not who was sending it, or to whom.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
