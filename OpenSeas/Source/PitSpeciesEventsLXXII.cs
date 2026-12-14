// SPECIES EVENTS, LXXII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LXXI): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. This set is for
// eight day creatures of the deeper natural places with no event of their own, all in the afternoon (two to five),
// when the day life is slowest.
//
//  - THE CRACK (the whipnose, the pressing dark): one within six cells of a diver, one check in six: it flicks the long
//    whip of its lure out at the diver's lamp and back, again and again, exactly as far as the light, and they learn
//    to judge a distance in the dark by it (Shooting, CrackXp).
//  - THE CALCITE EYES (the trilobite, the fossil bed): one within six cells of a diver, one check in six: it moults in
//    front of them and walks out of its old shell, and the shell's eyes, which were stone already, lenses of calcite,
//    have gone green as jade (jade, EyesMin to EyesMax).
//  - THE STARE (the ratfish, the fallen stars): one within six cells of a diver, one check in six: its great green eyes
//    catch the diver's lamp and it stares, and swims off, and stares back, until they follow it to a nest of star-iron
//    the sledge-men missed (steel, IronMin to IronMax).
//  - THE TRIPOD (the tripod fish, the hollow moon): one within six cells of a diver, one check in six: it stands up on
//    the three long rays of its fins like a surveyor's tripod, level, facing straight into the current, and stays there
//    so steady that they learn what plumb is (Construction, TripodXp).
//  - THE GRIN (the sabretooth fish, the black maw): one within six cells of a diver, one check in six: it opens its
//    mouth all the way to show its two sabres, and its face goes into what can only be a grin, at the diver
//    (OS_PitThought_SabreGrin, +3, a day).
//  - THE BONE GARDEN (the osedax, the leviathan's road): one within six cells of a diver, one check in six: a whole bone
//    of the road is furred red with their plumes, a garden, and the diver sees how it is tended, root and flower
//    (Plants, GardenXp).
//  - THE FACEPLATE RAINBOW (the prism goby, the prism caves): one within six cells of a diver, one check in six: a goby
//    no bigger than a fingernail settles on the diver's faceplate and throws a rainbow across the inside of it (joy
//    +Rainbow).
//  - THE DRIFT (the drifter, the unbottom): one within six cells of a diver, one check in six: it drifts down into a
//    crack between the slabs in front of them, and shows them, going down, how the stone has split, and where it would
//    split next (Mining, DriftXp).
//
// ErrorOnce 81241736 (81241737 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLXXII
    {
        public const string Whip = "Fish_Pit_Whipnose", Trilo = "Fish_Pit_Trilobite", Rat = "Fish_Pit_Ratfish", Tripod = "Fish_Pit_TripodFish",
            Sabre = "Fish_Pit_SabretoothFish", Osedax = "Fish_Pit_Osedax", Goby = "Fish_Pit_PrismGoby", Drifter = "Fish_Pit_Drifter";
        public const string GrinThought = "OS_PitThought_SabreGrin";
        public const float CrackXp = 300f, TripodXp = 300f, GardenXp = 300f, DriftXp = 300f, Rainbow = 0.25f;
        public const int EyesMin = 2, EyesMax = 4, IronMin = 8, IronMax = 14;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1300; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 14 || hour >= 17) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            string[] kinds = { Whip, Trilo, Rat, Tripod, Sabre, Osedax, Goby, Drifter };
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
                if (best[0] != null) Crack(map, best[0], divers);
                if (best[1] != null) CalciteEyes(map, best[1], divers);
                if (best[2] != null) Stare(map, best[2], divers);
                if (best[3] != null) TripodStand(map, best[3], divers);
                if (best[4] != null) Grin(map, best[4], divers);
                if (best[5] != null) BoneGarden(map, best[5], divers);
                if (best[6] != null) FaceplateRainbow(map, best[6], divers);
                if (best[7] != null) Drift(map, best[7], divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LXXII): " + e, 81241736); }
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

        static void Crack(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("whipnose", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Shooting, CrackXp);
            Say(map, f, who, "*crack*", new Color(0.7f, 0.9f, 1f),
                "A whipnose hung in the pressing dark in front of " + who.LabelShort + " and flicked the long whip of its lure out at their lamp and back, and out, and back, every time exactly as far as the light reached and no further. " + who.LabelShort.CapitalizeFirst() + " found after a while that they could tell how far a thing was in the dark by it.");
        }

        static void CalciteEyes(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("trilobite", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Jade", Rand.RangeInclusive(EyesMin, EyesMax));
            Say(map, f, who, "*a moult*", new Color(0.5f, 0.9f, 0.6f),
                "A trilobite split its old shell along the back in front of " + who.LabelShort + " and walked out of it new and soft and pale, and left the shell standing on the fossil bed. Its eyes, which had been stone already, little lenses of calcite, had gone in the shell a deep green, as green as jade, and came away in " + who.LabelShort + "'s glove.");
        }

        static void Stare(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("ratfish", divers, f, 6f, out who)) return;
            Give(map, who.Position, "Steel", Rand.RangeInclusive(IronMin, IronMax));
            Say(map, f, who, "*a stare*", new Color(0.5f, 1f, 0.6f),
                "A ratfish caught " + who.LabelShort + "'s lamp in its great green eyes and stared, and swam off a little way, and stared back, and swam off, and stared, until " + who.LabelShort + " followed it, out across the black dust to a little nest of star-iron the sledge-men had missed, where it stopped staring and went.");
        }

        static void TripodStand(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("tripodfish", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Construction, TripodXp);
            Say(map, f, who, "*level*", new Color(0.85f, 0.85f, 0.8f),
                "A tripod fish stood up on the three long rays of its fins in front of " + who.LabelShort + ", on the grey dust of the hollow moon, like a surveyor's tripod, its head straight into the current, and stayed there so perfectly still and so perfectly level that " + who.LabelShort + " understood for the first time what plumb means.");
        }

        static void Grin(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("sabretooth", divers, f, 6f, out who)) return;
            Remember(who, GrinThought);
            Say(map, f, who, "*a grin*", new Color(1f, 0.85f, 0.7f),
                "A sabretooth fish came out between the teeth of the black maw and opened its mouth at " + who.LabelShort + ", all the way, wider than its head, to show its two long sabres, and the way its face went then can only be called a grin. Then it shut its mouth and went. " + who.LabelShort.CapitalizeFirst() + " has been grinning since.");
        }

        static void BoneGarden(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("osedax", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Plants, GardenXp);
            Say(map, f, who, "*a garden*", new Color(1f, 0.45f, 0.45f),
                "One whole bone of the leviathan's road, as long as a boat, was furred red from end to end with the plumes of the bone-eating worms, thick as a lawn, swaying, and " + who.LabelShort + " knelt and saw how it was done: the green roots into the bone, the red flowers up into the water, every worm its own gardener. They came away knowing more about gardens.");
        }

        static void FaceplateRainbow(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("prismgoby", divers, f, 6f, out who)) return;
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + Rainbow);
            Say(map, f, who, "*a rainbow*", new Color(1f, 0.75f, 0.95f),
                "A prism goby no bigger than a fingernail settled on " + who.LabelShort + "'s faceplate and sat there, clear as glass, and the light of the crystals went through it and threw a little rainbow across the inside of the glass, right in front of " + who.LabelShort + "'s eyes, and it stayed until they laughed.");
        }

        static void Drift(Map map, FishPawn f, List<Pawn> divers)
        {
            Pawn who;
            if (!Once("drifter", divers, f, 6f, out who)) return;
            Learn(who, SkillDefOf.Mining, DriftXp);
            Say(map, f, who, "*a drift down*", new Color(0.6f, 0.65f, 0.8f),
                "A drifter went slowly down into a crack between the black slabs of the unbottom in front of " + who.LabelShort + ", lit faintly from inside, and in its light going down " + who.LabelShort + " saw how the stone had split, layer by layer, and where it would split next, and where it never would.");
        }
    }
}
