// SPECIES EVENTS, LIV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the sets before (PitSpeciesEvents.cs, II to LIII): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One each for the
// reef, the ice shelf, the drowned city (two), the whale fall, the twilight shelf and the aurora shelf (two), from the
// creatures there that had nothing of their own yet, most of them the hunters of the night.
//
//  - THE TASTE (the reef prowler, by night): a reef prowler within five cells of a diver, one check in six: it comes in
//    out of the dark and bumps them with its snout, the way sharks taste a thing, and the diver is knocked about
//    (a stun of TasteStun); it does not like the taste of the suit and goes, and leaves one of its teeth stuck in it
//    (OS_PitProwlerTooth).
//  - THE SCRAPE (the dunkleosteus, by night): a dunkleosteus within eight cells of a diver, one check in six: it scrapes
//    its armoured head along the underside of the ice to clean it, and a piece of its bone plate comes away and sinks
//    at the diver's feet (OS_PitFossil): a fossil, fresh.
//  - THE TELLING-OFF (the sergeant major, by day): a sergeant major within four cells of a diver, one check in six: the
//    little fish comes off its patch of eggs on the wall and nips the diver all over until they back off (a stun of
//    NipStun), and they come away laughing (OS_PitThought_SergeantMajor, +2, half a day).
//  - THE CARVING (the gargoyle ray, by night): a gargoyle ray within eight cells of a diver, one check in six: a carving
//    on a roof over the diver lifts off and glides away down the street, and the diver nearly drops (a stun of
//    CarvingStun); afterwards they look at the old roofs a good deal more carefully (Construction, CarvingXp).
//  - THE PASS (the megalodon, by night): a megalodon within ten cells of a diver, one check in eight: it goes past them
//    so close they could touch it, the length of a whale, and they cannot move until it has gone (a stun of PassStun);
//    in the bones where it turned, one of its teeth (OS_PitMegalodonTooth).
//  - THE GREEN EYES (the sixgill shark, by night): a sixgill within ten cells of a diver, one check in six, and wild
//    things after the divers within EyesReach of the diver: the sixgill hangs at the edge of the light with its green
//    eyes, and the smaller hunters think better of it and leave off (up to EyesCalmed of them stop hunting).
//  - THE RIDE (the aurora longneck, by night): an aurora longneck within six cells of a diver, one check in eight: it
//    puts its long neck down under them and lifts them and carries them a way through the lights before it lets them
//    off (joy +RideJoy; Animals, RideXp).
//  - THE HATCH (the glimmer mayfly, by night): glimmer mayflies within eight cells of a diver, one check in eight: the
//    swarm rises over the shelf, and by the small hours the spent mayflies are coming down like snow, and the diver
//    sweeps up armfuls (insect meat, HatchMeat).
//
// ErrorOnce 81241581 (81241582 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLIV
    {
        public const string Prowler = "Fish_Pit_ReefProwler", Dunkle = "Fish_Pit_Dunkleosteus", Sergeant = "Fish_Pit_SergeantMajor",
            Gargoyle = "Fish_Pit_GargoyleRay", Megalodon = "Fish_Pit_Megalodon", Sixgill = "Fish_Pit_SixgillShark", Longneck = "Fish_Pit_AuroraLongneck",
            Mayfly = "Fish_Pit_GlimmerSquid";
        public const string SergeantThought = "OS_PitThought_SergeantMajor";
        public const float CarvingXp = 160f, RideJoy = 0.15f, RideXp = 150f, EyesReach = 12f;
        public const int TasteStun = 30, NipStun = 15, CarvingStun = 50, PassStun = 90, EyesCalmed = 3, HatchMeat = 10;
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
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn prowler = null, dunkle = null, sergeant = null, gargoyle = null, mega = null, sixgill = null, longneck = null, mayfly = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Prowler) { if (prowler == null || Nearest(divers, f) < Nearest(divers, prowler)) prowler = f; }
                else if (d == Dunkle) { if (dunkle == null || Nearest(divers, f) < Nearest(divers, dunkle)) dunkle = f; }
                else if (d == Sergeant) { if (sergeant == null || Nearest(divers, f) < Nearest(divers, sergeant)) sergeant = f; }
                else if (d == Gargoyle) { if (gargoyle == null || Nearest(divers, f) < Nearest(divers, gargoyle)) gargoyle = f; }
                else if (d == Megalodon) { if (mega == null || Nearest(divers, f) < Nearest(divers, mega)) mega = f; }
                else if (d == Sixgill) { if (sixgill == null || Nearest(divers, f) < Nearest(divers, sixgill)) sixgill = f; }
                else if (d == Longneck) { if (longneck == null || Nearest(divers, f) < Nearest(divers, longneck)) longneck = f; }
                else if (d == Mayfly) { if (mayfly == null || Nearest(divers, f) < Nearest(divers, mayfly)) mayfly = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (prowler != null && !day) Taste(map, prowler, divers);
                if (dunkle != null && !day) Scrape(map, dunkle, divers);
                if (sergeant != null && day) TellingOff(map, sergeant, divers);
                if (gargoyle != null && !day) Carving(map, gargoyle, divers);
                if (mega != null && !day) Pass(map, mega, divers);
                if (sixgill != null && !day) GreenEyes(map, sixgill, divers, all);
                if (longneck != null && !day) Ride(map, longneck, divers);
                if (mayfly != null && !day) Hatch(map, mayfly, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LIV): " + e, 81241581); }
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

        // ---- the taste
        static void Taste(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("prowler")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("prowler");
            Stun(who, TasteStun);
            Give(map, who.Position, "OS_PitProwlerTooth", 1);
            MoteMaker.ThrowText(f.DrawPos, map, "*bump*", new Color(0.75f, 0.78f, 0.8f), 3.5f);
            Messages.Message("A reef prowler came in out of the dark coral at " + who.LabelShort + " and bumped them hard with its snout, the way a shark tastes a thing before it bites, and knocked them about. It did not care for the taste of the suit and was gone again, and it left one of its teeth stuck in the suit's shoulder.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the scrape
        static void Scrape(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("dunkle")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("dunkle");
            Give(map, who.Position, "OS_PitFossil", 1);
            MoteMaker.ThrowText(f.DrawPos, map, "*scrrrape*", new Color(0.8f, 0.85f, 0.9f), 3.5f);
            Messages.Message("A dunkleosteus scraped its armoured head along the underside of the ice over " + who.LabelShort + " to clean it, a long grinding scrape like a sledge on gravel, and a piece of its bone plate came away and sank at " + who.LabelShort + "'s feet. It is the same as the fossils, the same old bone, only fresh.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the telling-off
        static void TellingOff(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("sergeant")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("sergeant");
            Stun(who, NipStun);
            Remember(who, SergeantThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*nip nip nip*", new Color(1f, 0.9f, 0.3f), 3.5f);
            Messages.Message(who.LabelShort + " put a hand on a wall in the drowned city too near a sergeant major's patch of eggs, and the little striped fish came off the eggs at them and nipped them all over, hands and mask and knees, until they had backed right off into the street. It went back to its eggs, and " + who.LabelShort + " went off laughing.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the carving
        static void Carving(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("gargoyle")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("gargoyle");
            Stun(who, CarvingStun);
            Learn(who, SkillDefOf.Construction, CarvingXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*it moves*", new Color(0.7f, 0.7f, 0.72f), 3.5f);
            Messages.Message("A carving on a roof over " + who.LabelShort + ", a horned stone thing on the gutter that they had walked under twice, spread its wings and lifted off and went gliding away down the street: a gargoyle ray. " + who.LabelShort + " nearly dropped. Afterwards they went round looking at the old roofs a good deal more carefully, and learnt a lot about how they were built.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the pass
        static void Pass(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("mega")) return;
            Pawn who = Near(divers, f.Position, 10f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("mega");
            Stun(who, PassStun);
            Give(map, f.Position, "OS_PitMegalodonTooth", 1);
            MoteMaker.ThrowText(f.DrawPos, map, "*...*", new Color(0.6f, 0.62f, 0.66f), 3.5f);
            Messages.Message("The megalodon went past " + who.LabelShort + " at the whale fall so close they could have put out a hand and touched it, and it went on going past for a long time, the length of the whale, scar after scar, and " + who.LabelShort + " could not have moved if they had wanted to. Where it had turned among the bones, after, there was one of its teeth.",
                new LookTargets(f.Position, map), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the green eyes
        static void GreenEyes(Map map, FishPawn f, List<Pawn> divers, IReadOnlyList<Pawn> all)
        {
            if (seen.Contains("sixgill")) return;
            Pawn who = Near(divers, f.Position, 10f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            int calmed = 0;
            for (int i = 0; i < all.Count && calmed < EyesCalmed; i++)
            {
                Pawn a = all[i];
                if (a == null || a.Dead || !a.Spawned || a == f || a.Faction != null || a.BodySize >= f.BodySize) continue;
                if (a.MentalStateDef != MentalStateDefOf.Manhunter && a.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                if (!a.Position.InHorDistOf(who.Position, EyesReach)) continue;
                a.MentalState.RecoverFromState();
                calmed++;
            }
            if (calmed == 0) return;
            seen.Add("sixgill");
            MoteMaker.ThrowText(f.DrawPos, map, "*two green eyes*", new Color(0.5f, 1f, 0.6f), 3.5f);
            Messages.Message("A sixgill shark hung at the edge of " + who.LabelShort + "'s light on the twilight shelf, only its two green eyes showing, and the smaller hunters that had been coming for the divers thought better of it, one after another, and turned and went off into the dark.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the ride
        static void Ride(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("longneck")) return;
            Pawn who = Near(divers, f.Position, 6f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("longneck");
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + RideJoy);
            Learn(who, SkillDefOf.Animals, RideXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*up*", new Color(0.4f, 1f, 0.7f), 3.5f);
            Messages.Message("An aurora longneck put its long neck down under " + who.LabelShort + " on the shelf and lifted them, before they knew what it was doing, and carried them a long way through the lights at the height of a house, its stripes glowing green under them, before it put its head down and let them off again.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the hatch
        static void Hatch(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("mayfly")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("mayfly");
            Give(map, who.Position, "Meat_Megaspider", HatchMeat);
            MoteMaker.ThrowText(f.DrawPos, map, "*a snow of wings*", new Color(1f, 0.9f, 0.5f), 3.5f);
            Messages.Message("The glimmer mayflies rose over the aurora shelf round " + who.LabelShort + " in their thousands, gold and green and violet, and danced all night, and by the small hours the spent ones were coming down like snow. " + who.LabelShort + " swept up armfuls of them. They live one night. They are, at least, food.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
