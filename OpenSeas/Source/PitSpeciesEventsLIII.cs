// SPECIES EVENTS, LIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One each for the
// sunken garden, the ice shelf, the glass caves, the drowned city, the whale fall (two), the aurora shelf and the vents,
// from the creatures there that had nothing of their own yet.
//
//  - THE MOONLIGHT (the moon cuttle, by night): a moon cuttle within six cells of a diver, one check in six: it hangs in
//    front of them and runs its dark bands over itself, slow, like moonlight through moving water, for as long as they
//    watch, and they come away with an eye for it (OS_PitThought_MoonCuttle, +3, half a day; Artistic, MoonXp).
//  - THE BLUE CLOUD (the frost krill, by night): frost krill within eight cells of a diver, one check in eight: the
//    cloud comes up through the grotto round them and lights it blue from the floor to the ice, and they stand inside
//    the light until it goes (joy +CloudJoy).
//  - THE TAIL (the ghost shrimp, by day): a ghost shrimp within three cells of a diver, one check in six: they take
//    hold of it, and the tail breaks off in their hand, wriggling, fin and all, and the rest is gone (a stun of
//    TailStun; Meat_Fish, TailMeat). They keep the tail.
//  - THE SHRIEK (the cobble crab, by day): a cobble crab within six cells of a diver, one check in six: the crabs on the
//    street shriek at them all together, and the diver jumps (a stun of ShriekStun); afterwards they see what the crabs
//    were standing on, a loose cobble, and under it an old coin hoard (silver ShriekSilverMin-Max).
//  - THE SLIME (the grave hag, by night): a grave hag within eight cells of a diver, one check in eight: if a wild thing
//    has gone for the divers within SlimeReach of the hag, it slimes it, a cloud of slime that fills its gills, and it
//    can do nothing for a while (a stun of SlimeStun); if nothing has, it slimes the diver instead (a stun of
//    SlimeDiverStun).
//  - THE PICKING-OVER (the squat lobster, by day): squat lobsters within five cells of a diver, one check in six: the
//    swarm comes off the bones onto them and picks them over with its long claws, every cut and scrape, and leaves them
//    cleaner than it found them (each wound heals by PickHeal, up to PickWounds of them).
//  - THE STARS COUNTED (the aurora star, by day): an aurora star within six cells of a diver, one check in six: they
//    count its lights, and count them again, and find the pattern in them, the same as the aurora's overhead
//    (Intellectual, StarXp).
//  - THE COAL (the ember goby, by night): an ember goby within four cells of a diver, one check in eight: it sits on
//    the vent crust glowing like a coal, and the diver warms their hands at it for a while (OS_PitThought_EmberGoby,
//    +2, half a day).
//
// ErrorOnce 81241571 (81241572 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLIII
    {
        public const string Cuttle = "Fish_Pit_MoonCuttle", Krill = "Fish_Pit_FrostKrill", Ghost = "Fish_Pit_GhostShrimp",
            Cobble = "Fish_Pit_CobbleCrab", Hag = "Fish_Pit_GraveHag", Squat = "Fish_Pit_SquatLobster", Star = "Fish_Pit_AuroraStar",
            Goby = "Fish_Pit_EmberGoby";
        public const string MoonThought = "OS_PitThought_MoonCuttle", CoalThought = "OS_PitThought_EmberGoby";
        public const float MoonXp = 160f, CloudJoy = 0.12f, StarXp = 200f, PickHeal = 2f, SlimeReach = 10f;
        public const int TailStun = 40, TailMeat = 6, ShriekStun = 45, ShriekSilverMin = 8, ShriekSilverMax = 20;
        public const int SlimeStun = 600, SlimeDiverStun = 120, PickWounds = 3;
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
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn cuttle = null, krill = null, ghost = null, cobble = null, hag = null, squat = null, star = null, goby = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Cuttle) { if (cuttle == null || Nearest(divers, f) < Nearest(divers, cuttle)) cuttle = f; }
                else if (d == Krill) { if (krill == null || Nearest(divers, f) < Nearest(divers, krill)) krill = f; }
                else if (d == Ghost) { if (ghost == null || Nearest(divers, f) < Nearest(divers, ghost)) ghost = f; }
                else if (d == Cobble) { if (cobble == null || Nearest(divers, f) < Nearest(divers, cobble)) cobble = f; }
                else if (d == Hag) { if (hag == null || Nearest(divers, f) < Nearest(divers, hag)) hag = f; }
                else if (d == Squat) { if (squat == null || Nearest(divers, f) < Nearest(divers, squat)) squat = f; }
                else if (d == Star) { if (star == null || Nearest(divers, f) < Nearest(divers, star)) star = f; }
                else if (d == Goby) { if (goby == null || Nearest(divers, f) < Nearest(divers, goby)) goby = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (cuttle != null && !day) Moonlight(map, cuttle, divers);
                if (krill != null && !day) BlueCloud(map, krill, divers);
                if (ghost != null && day) Tail(map, ghost, divers);
                if (cobble != null && day) Shriek(map, cobble, divers);
                if (hag != null && !day) Slime(map, hag, divers, all);
                if (squat != null && day) PickingOver(map, squat, divers);
                if (star != null && day) StarsCounted(map, star, divers);
                if (goby != null && !day) Coal(map, goby, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LIII): " + e, 81241571); }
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

        // ---- the moonlight
        static void Moonlight(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cuttle")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("cuttle");
            Remember(who, MoonThought);
            Learn(who, SkillDefOf.Artistic, MoonXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*ripple*", new Color(0.8f, 0.85f, 0.95f), 3.5f);
            Messages.Message("In the drowned garden at night a moon cuttle hung in the water in front of " + who.LabelShort + " and ran its dark bands down over itself, slow, one after another, like moonlight through moving water, and kept on doing it for as long as they stood and watched. " + who.LabelShort + " came away with the way it moved stuck in their head.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the blue cloud
        static void BlueCloud(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("krill")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("krill");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + CloudJoy);
            MoteMaker.ThrowText(f.DrawPos, map, "*blue*", new Color(0.5f, 0.75f, 1f), 3.5f);
            Messages.Message("The frost krill came up through the ice grotto round " + who.LabelShort + " in a cloud, millions of them, and lit the whole grotto blue from the floor to the ice, and " + who.LabelShort + " stood in the middle of the light and turned round slowly in it until the cloud had gone on up and the dark came back.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the tail
        static void Tail(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ghost")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("ghost");
            Stun(who, TailStun);
            Give(map, who.Position, "Meat_Fish", TailMeat);
            MoteMaker.ThrowText(f.DrawPos, map, "*snap*", new Color(0.9f, 0.95f, 1f), 3.5f);
            Messages.Message(who.LabelShort + " grabbed a ghost shrimp in the glass caves by its tail, and the tail came off in their hand, still wriggling, frosted fin and all, and the rest of the shrimp was gone into the glass before they could look up. They kept the tail. It is, at least, meat.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the shriek
        static void Shriek(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cobble")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("cobble");
            Stun(who, ShriekStun);
            Give(map, f.Position, "Silver", Rand.RangeInclusive(ShriekSilverMin, ShriekSilverMax));
            MoteMaker.ThrowText(f.DrawPos, map, "*SKREEE*", new Color(0.75f, 0.78f, 0.82f), 3.5f);
            Messages.Message("The cobble crabs on a street of the drowned city all shrieked at " + who.LabelShort + " together, and " + who.LabelShort + " jumped half out of their suit. When the crabs had scuttled off they saw what they had been standing over: a loose cobble, and under it somebody's old savings, in coins.",
                new LookTargets(f.Position, map), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the slime
        static void Slime(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("hag")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("hag");
            Pawn wild = null;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn a = all[i];
                if (a == null || a.Dead || !a.Spawned || a == f || a.Faction != null) continue;
                MentalStateDef ms = a.MentalStateDef;
                if (ms != MentalStateDefOf.Manhunter && ms != MentalStateDefOf.ManhunterPermanent) continue;
                if (!a.Position.InHorDistOf(f.Position, SlimeReach)) continue;
                wild = a; break;
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*SLIME*", new Color(0.85f, 0.75f, 0.8f), 3.5f);
            if (wild != null)
            {
                Stun(wild, SlimeStun);
                Messages.Message("A grave hag at the whale fall took fright at the " + wild.LabelShort + " coming for " + who.LabelShort + " and slimed it: a cloud of slime out of it the size of a room, that filled the " + wild.LabelShort + "'s gills and mouth, and it hung there choking on it for a good while.",
                    new LookTargets(wild), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                Stun(who, SlimeDiverStun);
                Messages.Message("A grave hag at the whale fall took fright at " + who.LabelShort + " and slimed them: a cloud of slime out of it the size of a room, that got into everything, and " + who.LabelShort + " spent a good while scraping it off their mask before they could see again.",
                    new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---- the picking-over
        static void PickingOver(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("squat")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            if (who.health == null || who.health.hediffSet == null) return;
            List<Hediff_Injury> hurt = new List<Hediff_Injury>();
            who.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            int healed = 0;
            for (int i = 0; i < hurt.Count && healed < PickWounds; i++)
            {
                if (hurt[i].IsPermanent() || hurt[i].Severity <= 0f) continue;
                hurt[i].Heal(PickHeal);
                healed++;
            }
            if (healed == 0) return;
            seen.Add("squat");
            MoteMaker.ThrowText(f.DrawPos, map, "*pick pick*", new Color(0.95f, 0.95f, 0.9f), 3.5f);
            Messages.Message("The squat lobsters at the whale fall came off the bones onto " + who.LabelShort + " in a swarm and picked them over with their long white claws, every cut and graze, the way they pick the bones; " + who.LabelShort + " held still for it, and when they had gone back to the bones the wounds were cleaner than they had been.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the stars counted
        static void StarsCounted(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("star")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("star");
            Learn(who, SkillDefOf.Intellectual, StarXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*seven, eight...*", new Color(0.55f, 0.95f, 0.7f), 3.5f);
            Messages.Message(who.LabelShort + " sat down by an aurora star on the shelf and counted the lights on it, and counted them again, and then saw that they were laid out the same as the bands of the aurora overhead, arm for arm, as if the star were a map of it. They are still working out what that means.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the coal
        static void Coal(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("goby")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("goby");
            Remember(who, CoalThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*glow*", new Color(1f, 0.55f, 0.2f), 3.5f);
            Messages.Message("An ember goby sat on the vent crust in front of " + who.LabelShort + " in the dark, glowing orange like a coal out of a grate, and " + who.LabelShort + " crouched down and held their hands out to it for a while, the way you would at a fire.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
