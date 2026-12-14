// SPECIES EVENTS, LII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the sets before (PitSpeciesEvents.cs, II to LI): rare, seen at most once a dive, and only while a diver is
// there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. One each for the sunken
// garden, the ice shelf, the drowned city, the whale fall, the vents, the dark and the pearl beds, from the creatures on
// them that had nothing of their own yet.
//
//  - THE GREEN ARM (the lettuce slug, by day): a lettuce slug within five cells of a diver, one check in six: it climbs
//    onto their arm and spreads its frilled green back open in the light coming down, and the diver, standing still for
//    it, feels fed, as if they had stood in the sun themselves (food +SunFood). A message.
//  - THE PUP (the harp seal, by day): a harp seal within eight cells of a diver, one check in six: a white pup comes up
//    to them over the ice with its black eyes, and looks at them, and flops down against their boots
//    (OS_PitThought_HarpSealPup, +3, a day). A message.
//  - THE ROUND (the lamplighter octopus, by night): a lamplighter octopus within ten cells of a diver, one check in
//    eight: it goes ahead of them down the drowned street lighting the lamps one by one with the glow on the tips of
//    its arms, as far as the corner (OS_PitThought_LamplightersRound, +3, half a day; joy +RoundJoy). A message.
//  - THE DRUMMING (the rattail, by night): a rattail within eight cells of a diver, one check in eight: the rattails at
//    the whale fall drum on their swim bladders all round them, low and slow, and the diver nods off against a rib for
//    a while and wakes rested (rest +DrumRest). A message.
//  - THE MOUTH-OFF (the sarcastic fringehead, by day): a fringehead within three cells of a diver, one check in six: it
//    flares its mouth at them wider than its whole body, bright as a flag, and the diver jumps back (a stun of
//    MouthStun), and then argues with it, and loses, and learns something from it (Social, MouthXp). A message.
//  - THE INK (the inkwing, by day): an inkwing within four cells of a diver, one check in six: it inks all over them
//    and they can see nothing (a stun of InkStun), and when it has cleared they scrape a little of it into a flask
//    (OS_SquidInk, InkGot). A message.
//  - THE LODGER (the pea crab, by night): a pea crab within four cells of a diver, one check in eight: the diver opens
//    an oyster in the beds and finds a pea crab living in it, soft and pink and no bigger than a pea, and under it, where
//    it has been rubbing all its life, a pearl (OS_CrabPearl, one). They put the crab back. A message.
//
// ErrorOnce 81241562 (81241563 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsLII
    {
        public const string Slug = "Fish_Pit_LettuceSlug", Seal = "Fish_Pit_HarpSeal", Lamp = "Fish_Pit_LamplighterOctopus",
            Rattail = "Fish_Pit_Rattail", Fringe = "Fish_Pit_SarcasticFringehead", Ink = "Fish_Pit_Inkwing", Pea = "Fish_Pit_PeaCrab";
        public const string PupThought = "OS_PitThought_HarpSealPup", RoundThought = "OS_PitThought_LamplightersRound";
        public const float SunFood = 0.15f, RoundJoy = 0.1f, DrumRest = 0.2f, MouthXp = 180f;
        public const int MouthStun = 60, InkStun = 150, InkGot = 3;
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
            FishPawn slug = null, seal = null, lamp = null, rat = null, fringe = null, ink = null, pea = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Slug) { if (slug == null || Nearest(divers, f) < Nearest(divers, slug)) slug = f; }
                else if (d == Seal) { if (seal == null || Nearest(divers, f) < Nearest(divers, seal)) seal = f; }
                else if (d == Lamp) { if (lamp == null || Nearest(divers, f) < Nearest(divers, lamp)) lamp = f; }
                else if (d == Rattail) { if (rat == null || Nearest(divers, f) < Nearest(divers, rat)) rat = f; }
                else if (d == Fringe) { if (fringe == null || Nearest(divers, f) < Nearest(divers, fringe)) fringe = f; }
                else if (d == Ink) { if (ink == null || Nearest(divers, f) < Nearest(divers, ink)) ink = f; }
                else if (d == Pea) { if (pea == null || Nearest(divers, f) < Nearest(divers, pea)) pea = f; }
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool day = hour >= 6 && hour < 19;
            try
            {
                if (slug != null && day) GreenArm(map, slug, divers);
                if (seal != null && day) Pup(map, seal, divers);
                if (lamp != null && !day) Round(map, lamp, divers);
                if (rat != null && !day) Drumming(map, rat, divers);
                if (fringe != null && day) MouthOff(map, fringe, divers);
                if (ink != null && day) Inked(map, ink, divers);
                if (pea != null && !day) Lodger(map, pea, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (LII): " + e, 81241562); }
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

        // ---- the green arm
        static void GreenArm(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("slug")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("slug");
            if (who.needs != null && who.needs.food != null) who.needs.food.CurLevelPercentage = Mathf.Min(1f, who.needs.food.CurLevelPercentage + SunFood);
            MoteMaker.ThrowText(f.DrawPos, map, "*it basks*", new Color(0.55f, 0.85f, 0.45f), 3.5f);
            Messages.Message("A lettuce slug climbed onto " + who.LabelShort + "'s arm in the sunken garden and spread its frilled green back open in the light coming down through the water, and lay there drinking it. " + who.LabelShort + " stood still for it, arm held up to the light, and by the time it slid off they felt fed, as if they had been standing in the sun themselves.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the pup
        static void Pup(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("seal")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("seal");
            Remember(who, PupThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*mrrp*", new Color(0.95f, 0.97f, 1f), 3.5f);
            Messages.Message("A harp seal pup came humping over the ice shelf to " + who.LabelShort + ", white all over, with two black eyes too big for it, and looked up at them for a long time, and then flopped down against their boots and went to sleep there.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the round
        static void Round(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lamp")) return;
            Pawn who = Near(divers, f.Position, 10f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("lamp");
            Remember(who, RoundThought);
            if (who.needs != null && who.needs.joy != null) who.needs.joy.CurLevel = Mathf.Min(1f, who.needs.joy.CurLevel + RoundJoy);
            MoteMaker.ThrowText(f.DrawPos, map, "*one by one*", new Color(1f, 0.85f, 0.5f), 3.5f);
            Messages.Message("In the dark of the drowned city a lamplighter octopus went ahead of " + who.LabelShort + " down the street, reaching up to each of the old iron lamps with the glowing tip of an arm and leaving it lit, one after another, as far as the corner; then it went round the corner, and " + who.LabelShort + " walked down the lit street after it.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the drumming
        static void Drumming(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("rattail")) return;
            Pawn who = Near(divers, f.Position, 8f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("rattail");
            if (who.needs != null && who.needs.rest != null) who.needs.rest.CurLevel = Mathf.Min(1f, who.needs.rest.CurLevel + DrumRest);
            MoteMaker.ThrowText(f.DrawPos, map, "*dum... dum...*", new Color(0.75f, 0.75f, 0.85f), 3.5f);
            Messages.Message("At the whale fall in the dark the rattails began drumming all round " + who.LabelShort + ", on the swim bladders inside them, low and slow, a sound felt more than heard; " + who.LabelShort + " sat down against one of the whale's ribs to listen, and nodded off, and woke a while later rested, with the rattails gone quiet.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the mouth-off
        static void MouthOff(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("fringe")) return;
            Pawn who = Near(divers, f.Position, 3f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("fringe");
            Stun(who, MouthStun);
            Learn(who, SkillDefOf.Social, MouthXp);
            MoteMaker.ThrowText(f.DrawPos, map, "*HAH*", new Color(1f, 0.6f, 0.3f), 3.5f);
            Messages.Message("A sarcastic fringehead came out of its old shell at the vents and flared its mouth at " + who.LabelShort + ", wider than its whole body and bright yellow and blue inside, like a flag, and " + who.LabelShort + " jumped back. Then they tried arguing with it, and it flared at them again, and again, and they lost, and backed off, and feel they have learned something about holding your ground.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the ink
        static void Inked(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ink")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("ink");
            Stun(who, InkStun);
            Give(map, who.Position, "OS_SquidInk", InkGot);
            MoteMaker.ThrowText(who.DrawPos, map, "*FWOOMP*", new Color(0.2f, 0.2f, 0.25f), 3.5f);
            Messages.Message("An inkwing in the dark took fright at " + who.LabelShort + " and inked all over them, a cloud blacker than the dark round it, and for a while they could see nothing at all. When it had cleared they had the presence of mind to scrape some of it into a flask.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the lodger
        static void Lodger(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("pea")) return;
            Pawn who = Near(divers, f.Position, 4f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("pea");
            Give(map, who.Position, "OS_CrabPearl", 1);
            MoteMaker.ThrowText(f.DrawPos, map, "*a pearl*", new Color(0.95f, 0.92f, 0.9f), 3.5f);
            Messages.Message(who.LabelShort + " opened an oyster on the pearl beds and found a pea crab living in it, soft and pink and no bigger than a pea, and under it, where it had rubbed against the shell all its life, a pearl. They took the pearl and put the oyster back with its lodger still inside.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
