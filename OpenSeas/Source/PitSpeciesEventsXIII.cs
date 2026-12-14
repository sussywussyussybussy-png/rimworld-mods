// SPECIES EVENTS, XIII (13 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twelve sets (PitSpeciesEvents.cs, II to XII): rare, seen at most once a dive, and only while
// a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four had
// ways of their own, but nothing that happened because of them.
//
//  - THE TIMBER (the shipworm, the ship graveyard): a shipworm within four cells of a diver, one check in ten: the
//    plank it came out of falls apart in the diver's hands, bored to lace, and inside it the heartwood the worms never
//    reached, sound; it comes away (TimberMin to TimberMax wood at the diver's feet). A message.
//  - THE SILENT WING (the owlfish, the drowned sky): an owlfish within five cells of a diver, one check in eight: it
//    comes down past the diver on fringed fins without a sound, takes a sprat out of the shoal by their head and is
//    gone. The diver has been thinking how it did it (Animals +WingXp). A message.
//  - THE SWEET SHELF (the sugarfish, the drowned kitchen): a sugarfish within five cells of a diver, one check in ten:
//    the shoal scatters off a shelf and leaves a jar it was licking, the old sugar in it set to a crust; the diver
//    breaks a corner off and eats it (food +SugarFood, OS_PitThought_SugarCrust, +2, half a day). A message.
//  - THE TICKING (the pocket-watch scallop, the lost property office): one within four cells of a diver, one
//    check in ten: the diver follows its ticking along a shelf to a real pocket watch lying among the lost things with
//    a tag on it, stopped, and takes the works out (a component at the diver's feet). A message.
//
// ErrorOnce 81241251 (81241252 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXIII
    {
        public const string Shipworm = "Fish_Pit_Shipworm", Owlfish = "Fish_Pit_Owlfish", Sugar = "Fish_Pit_Sugarfish", Watch = "Fish_Pit_WatchSnail";
        public const string SugarThought = "OS_PitThought_SugarCrust";
        public const float WingXp = 200f, SugarFood = 0.2f;
        public const int TimberMin = 6, TimberMax = 12;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1900; return; }       // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn worm = null, owl = null, sugar = null, watch = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Shipworm) { if (worm == null || Nearest(divers, f) < Nearest(divers, worm)) worm = f; }
                else if (d == Owlfish) { if (owl == null || Nearest(divers, f) < Nearest(divers, owl)) owl = f; }
                else if (d == Sugar) { if (sugar == null || Nearest(divers, f) < Nearest(divers, sugar)) sugar = f; }
                else if (d == Watch) { if (watch == null || Nearest(divers, f) < Nearest(divers, watch)) watch = f; }
            }
            try
            {
                if (worm != null) Timber(map, worm, divers);
                if (owl != null) Wing(map, owl, divers);
                if (sugar != null) Shelf(map, sugar, divers);
                if (watch != null) Ticking(map, watch, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XIII): " + e, 81241251); }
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

        // ---- the timber
        static void Timber(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("timber")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("timber");
            Drop(map, ThingDefOf.WoodLog, Rand.RangeInclusive(TimberMin, TimberMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*bored to lace*", new Color(0.9f, 0.8f, 0.6f), 3.5f);
            Messages.Message("A shipworm put its pale head out of a plank in the ship graveyard by " + who.LabelShort + " and drew it in again, and when " + who.LabelShort + " took hold of the plank it fell apart in their hands, bored through and through to lace, a tunnel for every worm. But in the middle of it, where the worms had not got to yet, the heartwood was sound, and came away in lengths.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the silent wing
        static void Wing(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("wing")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("wing");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Animals);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(WingXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*not a sound*", new Color(0.8f, 0.7f, 0.55f), 3.5f);
            Messages.Message("An owlfish came down the drowned sky past " + who.LabelShort + "'s head, big-eyed and brown, on fins fringed soft at the edges like an owl's feathers, and there was not a sound, not a ripple; it took a sprat out of the shoal by " + who.LabelShort + "'s ear and was gone into the pale blue before the shoal knew. " + who.LabelShort + " has been thinking about how it did that ever since.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the sweet shelf
        static void Shelf(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sugar")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("sugar");
            if (who.needs != null && who.needs.food != null) who.needs.food.CurLevel = Mathf.Min(who.needs.food.MaxLevel, who.needs.food.CurLevel + SugarFood * who.needs.food.MaxLevel);
            Remember(who, SugarThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*old sugar*", new Color(1f, 0.85f, 0.9f), 3.5f);
            Messages.Message("The shoal of sugarfish scattered off a shelf in the drowned kitchen as " + who.LabelShort + " came by, plump and pink and speckled white, and left behind the jar they had been at: old sugar, set to a crust inside, sweet still through all that water. " + who.LabelShort + " broke a corner off and ate it. It tasted of somebody's kitchen a long time ago.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the ticking
        static void Ticking(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("tick")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("tick");
            Drop(map, ThingDefOf.ComponentIndustrial, 1, who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*tick*", new Color(0.95f, 0.8f, 0.45f), 3.5f);
            Messages.Message("A pocket-watch scallop went clapping along a shelf of the lost property office past " + who.LabelShort + ", its round brass-coloured shell ticking as it went, and " + who.LabelShort + " followed the ticking to the end of the shelf; and there among the lost things, with a brown paper tag tied to its chain, was a real pocket watch, stopped at twenty to four. Nobody will come for it now. " + who.LabelShort + " took the works out.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
