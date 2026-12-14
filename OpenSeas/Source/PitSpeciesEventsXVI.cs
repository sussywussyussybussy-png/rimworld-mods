// SPECIES EVENTS, XVI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first fifteen sets (PitSpeciesEvents.cs, II to XV): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXIV) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE SITTING (the sea toad, the brine lake): a sea toad within five cells of a diver, one check in ten: it walks off
//    across the shore on its hand-fins with the diver after it, and sits down on a crust of salt, and will not move;
//    and when the diver lifts it off, under it the salt has grown in one clear block (SaltMin to SaltMax sea salt at
//    the diver's feet). A message.
//  - THE SPECTRUM (the sea sapphire, the prism): a cloud of sea sapphires within five cells of a diver, one check in
//    eight: every one of them turns at once to the light, and for a moment the diver sees every colour there is, in
//    one flash, and some there are no names for (Artistic +SpectrumXp). A message.
//  - THE TRAIL (the sea firefly, starfall): sea fireflies within five cells of a diver, one check in ten: the cloud
//    follows the diver a long way, squirting blue light behind it, and leaves a trail of it across the dark that the
//    diver can see all the way back (OS_PitThought_BlueTrail, +3, a day). A message.
//  - THE BOOT (the peacock flounder, the hollow): a peacock flounder within four cells of a diver, one check in ten:
//    the diver looks down and finds it has been lying beside their boot so long it has copied it, rings and all, a
//    boot-shaped flounder on the moonlit sand (joy +BootJoy). A message.
//
// ErrorOnce 81241276 (81241277 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXVI
    {
        public const string Toad = "Fish_Pit_SeaToad", Sapphire = "Fish_Pit_SeaSapphire", Firefly = "Fish_Pit_SeaFirefly", Flounder = "Fish_Pit_Flounder";
        public const string TrailThought = "OS_PitThought_BlueTrail";
        public const float SpectrumXp = 250f, BootJoy = 0.2f;
        public const int SaltMin = 4, SaltMax = 8;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 400; return; }       // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn toad = null, sapph = null, fly = null, flat = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Toad) { if (toad == null || Nearest(divers, f) < Nearest(divers, toad)) toad = f; }
                else if (d == Sapphire) { if (sapph == null || Nearest(divers, f) < Nearest(divers, sapph)) sapph = f; }
                else if (d == Firefly) { if (fly == null || Nearest(divers, f) < Nearest(divers, fly)) fly = f; }
                else if (d == Flounder) { if (flat == null || Nearest(divers, f) < Nearest(divers, flat)) flat = f; }
            }
            try
            {
                if (toad != null) Sitting(map, toad, divers);
                if (sapph != null) Spectrum(map, sapph, divers);
                if (fly != null) Trail(map, fly, divers);
                if (flat != null) Boot(map, flat, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XVI): " + e, 81241276); }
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

        // ---- the sitting
        static void Sitting(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sitting")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            ThingDef salt = DefDatabase<ThingDef>.GetNamedSilentFail("OS_SeaSalt");
            if (salt == null) return;
            seen.Add("sitting");
            Drop(map, salt, Rand.RangeInclusive(SaltMin, SaltMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*sat on it*", new Color(1f, 0.75f, 0.6f), 3.5f);
            Messages.Message("A sea toad set off across the shore of the brine lake on its little hand-fins, and " + who.LabelShort + " went after it to see where, and it sat down on a crust of salt and would not move, and blew itself up when they tried. When " + who.LabelShort + " lifted it off at last, the salt under it had grown in one clear block, as if it had been sitting on it for years for just that.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the spectrum
        static void Spectrum(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("spectrum")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("spectrum");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Artistic);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(SpectrumXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*every colour*", new Color(0.8f, 0.7f, 1f), 3.5f);
            Messages.Message("The cloud of sea sapphires round " + who.LabelShort + " in the prism turned all at once to the light, every one of them, and for a moment " + who.LabelShort + " saw every colour there is in one flash, and some there are no names for. Then they turned edge on and were gone. " + who.LabelShort + " has been trying to mix some of them since.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the trail
        static void Trail(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("trail")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("trail");
            Remember(who, TrailThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*a trail of blue*", new Color(0.5f, 0.75f, 1f), 3.5f);
            Messages.Message("A cloud of sea fireflies took up with " + who.LabelShort + " in starfall and followed them a long way, squirting little puffs of blue light behind as they went, so that when " + who.LabelShort + " looked back there was a trail of it lying across the dark all the way to where they had started, slowly going out.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the boot
        static void Boot(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("boot")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("boot");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + BootJoy);
            MoteMaker.ThrowText(f.DrawPos, map, "*a boot*", new Color(0.75f, 0.85f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " looked down in the hollow and found a peacock flounder lying flat on the moonlit sand beside their boot, and it had lain there so long it had copied the boot: the dark of it, the laces, the scuff on the toe, a boot-shaped flounder with its two eyes on top. " + who.LabelShort + " moved the boot. The flounder thought about it for a while.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
