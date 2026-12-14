// SPECIES EVENTS, XXXII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first thirty-one sets (PitSpeciesEvents.cs, II to XXXI): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// are for creatures of the layers worked on in rounds 501 to 506.
//
//  - FAIR WEATHER (the barometer crab, the drowned weather station): a barometer crab within five cells of a diver, one
//    check in eight, while it is raining or foggy on the colony's home map: it pops up, looks at the sky that is not
//    there, and whistles for fair weather; and up top the weather clears. A message.
//  - THE WEDDING (the basket shrimp, the sponge cathedral): two basket shrimp or more on the layer and one within six
//    cells of a diver, and two divers within eight of it who are lovers or wed, one check in six: the pair in the sponge
//    are seen together, as they will be all their lives, and the two divers take it as meant for them
//    (OS_PitThought_ShrimpWedding, +5, two days, both). A message.
//  - IT SETTLES (the dumbo octopus, the twilight shelf): a dumbo octopus within three cells of a diver standing still,
//    one check in six: it flies to their lamp and settles on their helmet, flapping its ears, and stays a while
//    (OS_PitThought_DumboHelmet, +3, a day; recreation +0.3). A message.
//  - THE LONG FAST (the giant isopod, the whale fall): a giant isopod within five cells of a diver, one check in eight:
//    it has eaten until it cannot move, and the diver sits with it a while and watches how it lives, which is slowly:
//    animals +LearnXp. A message.
//
// ErrorOnce 81241372 (81241373 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXXII
    {
        public const string Barometer = "Fish_Pit_BarometerCrab", Basket = "Fish_Pit_BasketShrimp", Dumbo = "Fish_Pit_DumboOctopus", Isopod = "Fish_Pit_GiantIsopod";
        public const string WeddingThought = "OS_PitThought_ShrimpWedding", DumboThought = "OS_PitThought_DumboHelmet";
        public const float LearnXp = 200f, Wide = 8f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1100; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn baro = null, basket = null, dumbo = null, isopod = null;
            int baskets = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Barometer) { if (baro == null || Nearest(divers, f) < Nearest(divers, baro)) baro = f; }
                else if (d == Basket) { baskets++; if (basket == null || Nearest(divers, f) < Nearest(divers, basket)) basket = f; }
                else if (d == Dumbo) { if (dumbo == null || Nearest(divers, f) < Nearest(divers, dumbo)) dumbo = f; }
                else if (d == Isopod) { if (isopod == null || Nearest(divers, f) < Nearest(divers, isopod)) isopod = f; }
            }
            try
            {
                if (baro != null) Fair(map, baro, divers);
                if (basket != null && baskets >= 2) Wedding(map, basket, divers);
                if (dumbo != null) Settles(map, dumbo, divers);
                if (isopod != null) Fast(map, isopod, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXXII): " + e, 81241372); }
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

        static void Drop(Map map, ThingDef def, int count, IntVec3 at)
        {
            if (def == null || count <= 0) return;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = count;
            GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
        }

        // ---- fair weather
        static void Fair(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("fair")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null) return;
            Map home = Find.AnyPlayerHomeMap;
            if (home == null || home == map || home.weatherManager == null || home.weatherManager.curWeather == null) return;
            WeatherDef w = home.weatherManager.curWeather;
            bool foul = w.rainRate > 0.01f || w.snowRate > 0.01f || w.defName.Contains("Fog");
            if (!foul || w == WeatherDefOf.Clear || !Rand.Chance(1f / 8f)) return;
            seen.Add("fair");
            home.weatherManager.TransitionTo(WeatherDefOf.Clear);
            MoteMaker.ThrowText(f.DrawPos, map, "*whistles*", new Color(0.9f, 0.95f, 1f), 3.5f);
            Messages.Message("The barometer crab popped up out of the drowned weather station's wall beside " + who.LabelShort + ", looked hard at a sky that is not there, and whistled for fair weather; and at home, far overhead, the " + w.label + " is clearing.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the wedding
        static void Wedding(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("wedding")) return;
            if (Near(divers, f.Position, 6f) == null) return;
            Pawn a = null, b = null;
            for (int i = 0; i < divers.Count && a == null; i++)
            {
                if (!Able(divers[i]) || !divers[i].Position.InHorDistOf(f.Position, Wide)) continue;
                for (int k = i + 1; k < divers.Count; k++)
                {
                    if (!Able(divers[k]) || !divers[k].Position.InHorDistOf(f.Position, Wide)) continue;
                    if (LovePartnerRelationUtility.LovePartnerRelationExists(divers[i], divers[k])) { a = divers[i]; b = divers[k]; break; }
                }
            }
            if (a == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("wedding");
            Remember(a, WeddingThought); Remember(b, WeddingThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*always two*", new Color(1f, 0.85f, 0.9f), 3.5f);
            Messages.Message("In the lattice of a glass sponge " + a.LabelShort + " and " + b.LabelShort + " saw the two basket shrimp who live in it, shut in together for life, the way the old wedding gift is given; and they looked at each other, and took it as meant.",
                new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- it settles
        static void Settles(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dumbo")) return;
            Pawn who = null;
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, 3f) && (divers[i].pather == null || !divers[i].pather.Moving)) { who = divers[i]; break; }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("dumbo");
            Remember(who, DumboThought);
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + 0.3f);
            MoteMaker.ThrowText(who.DrawPos, map, "*flap flap*", new Color(1f, 0.8f, 0.85f), 3.5f);
            Messages.Message("A dumbo octopus came out of the dark to " + who.LabelShort + "'s lamp, flapping its two ear-fins, and settled on top of their helmet, and stayed there, soft and pink and the size of a fist, while they stood very still.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the long fast
        static void Fast(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("isopod")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || who.skills == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("isopod");
            who.skills.Learn(SkillDefOf.Animals, LearnXp, true);
            MoteMaker.ThrowText(f.DrawPos, map, "*too full to move*", new Color(0.85f, 0.85f, 0.8f), 3.5f);
            Messages.Message("A giant isopod at the whale fall had eaten until it could not move, and lay on its back with its legs folded, digesting. " + who.LabelShort + " sat with it a while and watched how it lives, which is slowly, and learned a good deal about patience and animals.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
