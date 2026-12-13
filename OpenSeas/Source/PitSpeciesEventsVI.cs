// SPECIES EVENTS, VI (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first five sets (PitSpeciesEvents.cs, II to V): rare, seen at most once a dive, and only while a diver
// is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved.
//
//  - THE IMPRESSIONS (the mimic octopus, the blazing reef, by day): a mimic octopus within six cells of a diver, one
//    check in twenty: it does its whole act for them, a lionfish, a sea snake, a sole, a jellyfish, one after another,
//    and then is an octopus again. The nearest diver learns something of the hand from it (Artistic +ImpressionXp), and
//    every diver within six cells remembers it (OS_PitThought_MimicShow, +3, half a day). A message.
//  - THE SCOLDING (the garibaldi, the kelp cathedral, by day): a garibaldi within four cells of a diver, one check in
//    fifteen: the diver has stepped on its red weed garden, and it comes straight at their mask, thump, and again,
//    thump, clicking, a fish the size of a hand seeing off a diver as big as a door. Every diver within six cells
//    remembers it (OS_PitThought_GaribaldiScold, +2, half a day: it is funny afterwards). A message.
//  - THE MARCH (the snow crab, the ice grotto, at night): four snow crabs within six cells of each other and a diver
//    within ten, one check in twenty: the march goes by, crabs and crabs and crabs, all walking slowly the same way in
//    the cold, and the diver stands among them while they part round their boots. Every diver within ten cells
//    remembers it (OS_PitThought_SnowCrabMarch, +3, half a day) and is the better for the wonder of it (recreation
//    +MarchJoy). A message.
//  - THE BOOT (the lumpsucker, the ice grotto, at night): a lumpsucker within two cells of a diver, one check in
//    fifteen: it takes the diver's boot for the ice and sticks itself to it with its sucker, and will not come off, and
//    rides along a while, and drops off when it is ready. That diver remembers it (OS_PitThought_LumpsuckerBoot, +3,
//    a day). A message.
//
// ErrorOnce 81241192 (81241193 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsVI
    {
        public const string Mimic = "Fish_Pit_MimicOctopus", Garibaldi = "Fish_Pit_Garibaldi", SnowCrab = "Fish_Pit_SnowCrab", Lumpsucker = "Fish_Pit_Lumpsucker";
        public const string ShowThought = "OS_PitThought_MimicShow", ScoldThought = "OS_PitThought_GaribaldiScold", MarchThought = "OS_PitThought_SnowCrabMarch", BootThought = "OS_PitThought_LumpsuckerBoot";
        public const float ImpressionXp = 200f, MarchJoy = 0.08f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1200; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn mimic = null, gari = null, lump = null; List<FishPawn> crabs = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Mimic) mimic = f;
                else if (d == Garibaldi) gari = f;
                else if (d == Lumpsucker) { if (lump == null || Nearest(divers, f) < Nearest(divers, lump)) lump = f; }
                else if (d == SnowCrab) { if (crabs == null) crabs = new List<FishPawn>(); crabs.Add(f); }
            }
            try
            {
                if (mimic != null) Impressions(map, mimic, divers);
                if (gari != null) Scolding(map, gari, divers);
                if (crabs != null && crabs.Count >= 4) March(map, crabs, divers);
                if (lump != null) Boot(map, lump, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (VI): " + e, 81241192); }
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

        static int RememberAll(List<Pawn> divers, IntVec3 c, float r, string def, float joy)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            int n = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(c, r)) continue;
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
                if (joy > 0f && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + joy);
                n++;
            }
            return n;
        }

        static void Remember(Pawn p, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // a group of at least `need` of them within `r` of the first, or null
        static FishPawn Group(List<FishPawn> fs, int need, float r)
        {
            for (int i = 0; i < fs.Count; i++)
            {
                int n = 0;
                for (int j = 0; j < fs.Count; j++) if (fs[j].Position.InHorDistOf(fs[i].Position, r)) n++;
                if (n >= need) return fs[i];
            }
            return null;
        }

        // ---- the impressions
        static void Impressions(Map map, FishPawn o, List<Pawn> divers)
        {
            if (seen.Contains("mimic")) return;
            Pawn who = Near(divers, o.Position, 6f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("mimic");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Artistic);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(ImpressionXp, true);
            }
            RememberAll(divers, o.Position, 6f, ShowThought, 0f);
            MoteMaker.ThrowText(o.DrawPos, map, "*a lionfish... a sea snake... a sole*", new Color(0.95f, 0.85f, 0.65f), 4f);
            Messages.Message("On the reef's sand a mimic octopus did its whole act for " + who.LabelShort + ": it spread its arms out striped and was a lionfish, then put six down a hole and waved the other two and was a sea snake, then went flat and rippled off along the bottom and was a sole, then pulsed up off the sand and was a jellyfish. Then it was an octopus again, and went off. " + who.LabelShort + " has been thinking since about how it is done.",
                new LookTargets(o), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the scolding
        static void Scolding(Map map, FishPawn g, List<Pawn> divers)
        {
            if (seen.Contains("gari")) return;
            Pawn who = Near(divers, g.Position, 4f);
            if (who == null || !Rand.Chance(1f / 15f)) return;
            seen.Add("gari");
            RememberAll(divers, g.Position, 6f, ScoldThought, 0f);
            MoteMaker.ThrowText(who.DrawPos, map, "*thump! thump!*", new Color(1f, 0.55f, 0.15f), 3.5f);
            Messages.Message(who.LabelShort + " stepped on a garibaldi's garden, a patch of red weed it keeps clean on the cathedral floor, and the garibaldi came straight at their mask, bright orange, thump, and backed off, and came again, thump, clicking at them, a fish the size of a hand seeing off a diver as big as a door. " + who.LabelShort + " got off its garden.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the march
        static void March(Map map, List<FishPawn> crabs, List<Pawn> divers)
        {
            if (seen.Contains("march")) return;
            FishPawn c = Group(crabs, 4, 6f);
            if (c == null) return;
            Pawn who = Near(divers, c.Position, 10f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("march");
            int n = RememberAll(divers, c.Position, 10f, MarchThought, MarchJoy);
            MoteMaker.ThrowText(c.DrawPos, map, "*click click click click*", new Color(1f, 0.7f, 0.5f), 4f);
            Messages.Message("Across the floor of the ice grotto the snow crabs came by on their march, crabs and crabs and crabs, pale orange, all walking slowly the same way in the cold as if they had somewhere to be, and they parted round " + who.LabelShort + "'s boots like water round a stone and closed up again behind. It took a long time for them all to go by. " + (n > 1 ? "Nobody said anything." : who.LabelShort + " stood still for all of it."),
                new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the boot
        static void Boot(Map map, FishPawn l, List<Pawn> divers)
        {
            if (seen.Contains("boot")) return;
            Pawn who = Near(divers, l.Position, 2.5f);
            if (who == null || !Rand.Chance(1f / 15f)) return;
            seen.Add("boot");
            Remember(who, BootThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*schlup*", new Color(0.55f, 0.85f, 0.8f), 3f);
            Messages.Message("A lumpsucker took " + who.LabelShort + "'s boot for the ice and stuck itself on to it with the sucker on its belly, schlup, a little round blue-green lump of a fish, and would not come off. It rode along on the boot for a while, looking pleased with itself, and dropped off when it was ready.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
