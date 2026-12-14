// SPECIES EVENTS, XLII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first forty-one sets (PitSpeciesEvents.cs, II to XLI): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Three are
// for the sulphur springs' day creatures and two for the pressing dark's, which had none of their own (the torpedo
// ray's and the fangtooth's are elsewhere).
//
//  - THE SHRIMP'S CHIMNEY (the brimstone shrimp, by day): a brimstone shrimp within four cells of a diver, one check in
//    six: the swarm that grazes a sulphur chimney all leaves it at once, and the chimney, eaten hollow underneath,
//    breaks off at the diver's feet (ShrimpSulphurMin to ShrimpSulphurMax OS_PitSulphurCrystals). A message.
//  - THE SLUG'S BALM (the sulphur slug, by day): a sulphur slug within three cells of a diver who has a burn, one check
//    in five: it crawls up onto the burn and lies on it, and its cold slime takes the sting out (every open burn heals
//    SlugHeal). A message.
//  - THE WORMS' BLINK (the giant tubeworm, by day): a giant tubeworm within five cells of a diver, one check in six: the
//    diver's shadow goes over the bed and every red plume in it snaps back into its tube at once, a ripple going out
//    across the bed, and the diver, who has been wondering what they eat with no mouths, works it out (Intellectual,
//    WormXp). A message.
//  - THE HUSH (the hush ray, by day): a hush ray within four cells of a diver, not hunting them, one check in six: it
//    goes over them without a sound, and for a moment every sound in the dark stops, the creak of the rock and the
//    blood in their ears; they come out of it rested (OS_PitThought_Hush, +3, a day, and rest topped up by HushRest).
//    A message.
//  - THE RED LAMP (the dragonfish, by night): a dragonfish within five cells of a diver, one check in six: it turns on
//    the red lamp under its eye that nothing else in the dark can see, and by it the diver sees what it is hunting, a
//    shrimp holding still a long way off, and learns something about looking (Shooting, DragonXp). A message.
//
// ErrorOnce 81241461 (81241462 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXLII
    {
        public const string Shrimp = "Fish_Pit_BrimstoneShrimp", Slug = "Fish_Pit_SulphurSlug", Worm = "Fish_Pit_GiantTubeworm",
            Hush = "Fish_Pit_HushRay", Dragon = "Fish_Pit_Dragonfish";
        public const string Sulphur = "OS_PitSulphurCrystals", HushThought = "OS_PitThought_Hush";
        public const float SlugHeal = 4f, WormXp = 500f, HushRest = 0.3f, DragonXp = 400f;
        public const int ShrimpSulphurMin = 2, ShrimpSulphurMax = 4;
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
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn shrimp = null, slug = null, worm = null, hush = null, dragon = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Shrimp) { if (shrimp == null || Nearest(divers, f) < Nearest(divers, shrimp)) shrimp = f; }
                else if (d == Slug) { if (slug == null || Nearest(divers, f) < Nearest(divers, slug)) slug = f; }
                else if (d == Worm) { if (worm == null || Nearest(divers, f) < Nearest(divers, worm)) worm = f; }
                else if (d == Hush) { if (hush == null || Nearest(divers, f) < Nearest(divers, hush)) hush = f; }
                else if (d == Dragon) { if (dragon == null || Nearest(divers, f) < Nearest(divers, dragon)) dragon = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (shrimp != null && day) ShrimpChimney(map, shrimp, divers);
                if (slug != null && day) SlugBalm(map, slug, divers);
                if (worm != null && day) WormsBlink(map, worm, divers);
                if (hush != null && day) TheHush(map, hush, divers);
                if (dragon != null && !day) RedLamp(map, dragon, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XLII): " + e, 81241461); }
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

        // ---- the shrimp's chimney
        static void ShrimpChimney(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("shrimp")) return;
            Pawn who = Near(divers, f.Position, 4f);
            ThingDef sul = DefDatabase<ThingDef>.GetNamedSilentFail(Sulphur);
            if (who == null || sul == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("shrimp");
            Thing t = ThingMaker.MakeThing(sul);
            t.stackCount = Mathf.Min(Rand.RangeInclusive(ShrimpSulphurMin, ShrimpSulphurMax), sul.stackLimit);
            GenPlace.TryPlaceThing(t, who.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(f.DrawPos, map, "*crack*", new Color(1f, 0.9f, 0.4f), 3.5f);
            Messages.Message("The cloud of brimstone shrimp grazing a sulphur chimney by " + who.LabelShort + " left it all at once, like starlings off a roof, and the chimney, eaten hollow underneath, leaned over and broke off at " + who.LabelShort + "'s feet in a shower of yellow needles.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the slug's balm
        static void SlugBalm(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("slug")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || who.health == null || who.health.hediffSet == null) return;
            List<Hediff_Injury> hurt = new List<Hediff_Injury>();
            who.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            bool burnt = false;
            for (int i = 0; i < hurt.Count; i++) if (hurt[i].def.defName == "Burn" && !hurt[i].IsPermanent() && hurt[i].Severity > 0f) burnt = true;
            if (!burnt || !Rand.Chance(1f / 5f)) return;
            seen.Add("slug");
            for (int i = 0; i < hurt.Count; i++) if (hurt[i].def.defName == "Burn" && !hurt[i].IsPermanent() && hurt[i].Severity > 0f) hurt[i].Heal(SlugHeal);
            MoteMaker.ThrowText(who.DrawPos, map, "*cold slime*", new Color(0.9f, 0.95f, 0.6f), 3.5f);
            Messages.Message("A sulphur slug crawled up " + who.LabelShort + "'s leg, slow and yellow and frilled, and lay down on their burn as if it had been looking for it all day. Its slime is cold, colder than the water, and the sting went out of the burn under it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the worms' blink
        static void WormsBlink(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("worm")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("worm");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Intellectual, WormXp, false, false);
            MoteMaker.ThrowText(f.DrawPos, map, "*snap*", new Color(1f, 0.4f, 0.4f), 3.5f);
            Messages.Message(who.LabelShort + "'s shadow went over the tubeworm bed and every red plume in it snapped back into its tube at once, a ripple going out across the bed to the far side. They have no mouths, the worms, and no guts; " + who.LabelShort + " had been wondering what they eat. Watching the plumes come back out, red with blood to drink the vent water, they worked it out: they don't. Something inside them does.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the hush
        static void TheHush(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("hush")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || (f.mindState != null && f.mindState.enemyTarget == who) || !Rand.Chance(1f / 6f)) return;
            seen.Add("hush");
            Remember(who, HushThought);
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + HushRest);
            MoteMaker.ThrowText(f.DrawPos, map, "*...*", new Color(0.7f, 0.7f, 0.8f), 3.5f);
            Messages.Message("A hush ray went over " + who.LabelShort + " in the dark without a sound, and for a moment every sound there was stopped: the creak of the rock, the hiss of their air, the blood in their ears. When it had gone by and the sounds came back " + who.LabelShort + " felt as if they had slept.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the red lamp
        static void RedLamp(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dragon")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("dragon");
            if (who.skills != null) who.skills.Learn(SkillDefOf.Shooting, DragonXp, false, false);
            MoteMaker.ThrowText(f.DrawPos, map, "*a red lamp*", new Color(1f, 0.3f, 0.25f), 3.5f);
            Messages.Message("A dragonfish beside " + who.LabelShort + " turned on the lamp under its eye, a red one, a colour nothing else in the dark can see; but " + who.LabelShort + "'s faceplate could, and in the red light they saw what it was looking at: a shrimp a long way off, holding perfectly still, thinking itself hidden. The dragonfish had seen it long before " + who.LabelShort + " had. They have been thinking about that since, about how to look.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
