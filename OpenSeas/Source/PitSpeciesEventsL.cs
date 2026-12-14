// SPECIES EVENTS, L (14 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first forty-nine sets (PitSpeciesEvents.cs, II to XLIX): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. Four of the
// seven are for the brine lake and the salt cathedral, now that Old Fourlegs walks there; the others for the beating
// heart, the bone choir and the aurora shelf.
//
//  - THE RUNNING (the brine sanderling, by day): a brine sanderling within eight cells of a diver, one check in six:
//    the little flock runs the line where the brine meets the sea, out after each slop of brine and back before the
//    next, never once wetting its feet in it, and the diver laughs out loud (joy +RunJoy). A message.
//  - THE LEECH (the brine leech, by night): a brine leech within three cells of a diver, one check in eight: it comes up
//    out of the brine and fastens on them, and drinks before they can pull it off (blood loss +LeechDrain;
//    OS_PitThought_LeechOnMe, -2, a day). A message.
//  - THE RUN ACROSS (the brine skater, by night): a brine skater within eight cells of a diver, one check in six: it
//    runs right across the brine lake on its hind legs, its crests up, on the heavy brine as if it were ice, and does not
//    sink (OS_PitThought_SkaterRan, +2, a day). A message.
//  - THE SALT TOOTH (the brine shark, by night): a brine shark within eight cells of a diver, one check in six: it
//    scrapes its saw along a pillar of the salt cathedral to sharpen it, and a shower of salt teeth and grit comes down
//    at the diver's feet, clean salt for the kitchen (OS_SeaSalt, ToothSalt). A message.
//  - THE PULSE (the bloodworm, by day): a bloodworm within six cells of a diver, one check in six: it slides in and out
//    of the beating heart's floor in time with the heartbeat, and the diver, counting along with it, understands at last
//    how a heart pumps (Medicine, PulseXp). A message.
//  - THE FEATHERS (the bone worm, by day): a bone worm within six cells of a diver, one check in six: the diver finds a
//    bone of the choir the red feathery worms have eaten hollow, light as paper, and sees in its broken end how bone is
//    built from the inside, like a honeycomb (Crafting, FeatherXp). A message.
//  - THE CIRCLE (the aurora orca, by night): an aurora orca within ten cells of a diver, one check in eight: the pack
//    circles the diver in the dark, their white patches glowing green and flashing to each other, closer and closer,
//    and then, for no reason anyone will ever know, lets them go (OS_PitThought_OrcasLetMeGo, +3, a day). A message.
//
// ErrorOnce 81241544 (81241545 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsL
    {
        public const string Sanderling = "Fish_Pit_BrineCrab", Leech = "Fish_Pit_BrineLeech", Skater = "Fish_Pit_BrineSkater",
            Saw = "Fish_Pit_BrineShark", Blood = "Fish_Pit_Bloodworm", Bone = "Fish_Pit_BoneWorm", Orca = "Fish_Pit_AuroraOrca";
        public const string LeechThought = "OS_PitThought_LeechOnMe", SkaterThought = "OS_PitThought_SkaterRan", OrcaThought = "OS_PitThought_OrcasLetMeGo";
        public const float RunJoy = 0.18f, LeechDrain = 0.08f, PulseXp = 220f, FeatherXp = 220f;
        public const int ToothSalt = 10;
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
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn sanderling = null, leech = null, skater = null, saw = null, blood = null, bone = null, orca = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Sanderling) { if (sanderling == null || Nearest(divers, f) < Nearest(divers, sanderling)) sanderling = f; }
                else if (d == Leech) { if (leech == null || Nearest(divers, f) < Nearest(divers, leech)) leech = f; }
                else if (d == Skater) { if (skater == null || Nearest(divers, f) < Nearest(divers, skater)) skater = f; }
                else if (d == Saw) { if (saw == null || Nearest(divers, f) < Nearest(divers, saw)) saw = f; }
                else if (d == Blood) { if (blood == null || Nearest(divers, f) < Nearest(divers, blood)) blood = f; }
                else if (d == Bone) { if (bone == null || Nearest(divers, f) < Nearest(divers, bone)) bone = f; }
                else if (d == Orca) { if (orca == null || Nearest(divers, f) < Nearest(divers, orca)) orca = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (sanderling != null && day) Running(map, sanderling, divers);
                if (leech != null && !day) LeechOn(map, leech, divers);
                if (skater != null && !day) RunAcross(map, skater, divers);
                if (saw != null && !day) SaltTooth(map, saw, divers);
                if (blood != null && day) Pulse(map, blood, divers);
                if (bone != null && day) Feathers(map, bone, divers);
                if (orca != null && !day) Circle(map, orca, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (L): " + e, 81241544); }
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

        // ---- the running
        static void Running(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sanderling")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("sanderling");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + RunJoy);
            MoteMaker.ThrowText(f.DrawPos, map, "*pitter-patter*", new Color(0.95f, 0.85f, 0.85f), 3.5f);
            Messages.Message("Along the shore of the brine lake a little flock of brine sanderlings was running the line where the brine meets the sea: out after each slow slop of the brine, and back before the next, all together, their legs a blur, never once wetting their feet in it. " + who.LabelShort + " laughed out loud, under water.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the leech
        static void LeechOn(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("leech")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 8f) || who.health == null) return;
            seen.Add("leech");
            HealthUtility.AdjustSeverity(who, HediffDefOf.BloodLoss, LeechDrain);
            Remember(who, LeechThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*urgh!*", new Color(0.7f, 0.15f, 0.15f), 3.5f);
            Messages.Message("A brine leech as long as an arm came up out of the brine lake in the dark and fastened on " + who.LabelShort + " before they knew it was there, and drank, and by the time they had prised it off it was fat and dark and they were dizzy. The bite will not stop bleeding for a while.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }

        // ---- the run across
        static void RunAcross(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("skater")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("skater");
            Remember(who, SkaterThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*skitter*", new Color(0.8f, 0.9f, 0.8f), 3.5f);
            Messages.Message("In the dark a brine skater, a grey-green lizard salted white, ran right past " + who.LabelShort + " and out onto the brine lake on its hind legs, crests up, tail out behind it, and on across the heavy surface of the brine as if it were ice, all the way to the far shore, without once sinking. " + who.LabelShort + " has never seen anything so ridiculous or so wonderful.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the salt tooth
        static void SaltTooth(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("saw")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("saw");
            Give(map, who.Position, "OS_SeaSalt", ToothSalt);
            MoteMaker.ThrowText(f.DrawPos, map, "*rasp, rasp*", new Color(0.95f, 0.85f, 0.85f), 3.5f);
            Messages.Message("Near " + who.LabelShort + " a brine shark was scraping its long saw up and down a pillar of the salt cathedral in the dark, the way a cook steels a knife, and a shower of broken salt teeth and grit came down at their feet. It is clean salt, rock salt pink as the shark. The kitchen will have it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the pulse
        static void Pulse(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("blood")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("blood");
            Learn(who, SkillDefOf.Medicine, PulseXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*ba-dum*", new Color(0.9f, 0.3f, 0.3f), 3.5f);
            Messages.Message("A bloodworm as thick as a leg slid out of the beating heart's floor near " + who.LabelShort + ", and back in, and out, in time with the beat that shakes the whole layer, as if it were the heart's own blood going round. " + who.LabelShort + " counted along with it for a long while, and understands at last how a heart pumps.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the feathers
        static void Feathers(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("bone")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("bone");
            Learn(who, SkillDefOf.Crafting, FeatherXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*hollow*", new Color(0.95f, 0.5f, 0.5f), 3.5f);
            Messages.Message("Among the bones of the bone choir " + who.LabelShort + " picked up one that the little red feathery bone worms had been at, and it weighed nothing: they had eaten it hollow from the inside, and in its broken end was the bone's own lattice, light and strong, like a honeycomb. " + who.LabelShort + " has a better idea now how to make a thing both.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the circle
        static void Circle(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("orca")) return;
            Pawn who = Near(divers, f.Position, 10f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("orca");
            Remember(who, OrcaThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*they let you go*", new Color(0.5f, 1f, 0.6f), 3.5f);
            Messages.Message("In the dark of the aurora shelf the pack of aurora orcas found " + who.LabelShort + " and circled them, black against black, only their white patches showing, glowing green and flashing from one to the next as they talked about it; closer, and closer. And then, for no reason anyone will ever know, they turned away together and let " + who.LabelShort + " go.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
