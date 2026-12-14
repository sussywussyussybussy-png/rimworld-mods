// SPECIES EVENTS, XVIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first seventeen sets (PitSpeciesEvents.cs, II to XVII): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXVI) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE GULP (the pelican eel, the black maw): a pelican eel within five cells of a diver, one check in ten: it comes
//    gaping out at the diver's lamp and swallows the light whole, and when the diver gets it by the neck it coughs up
//    what it had in its pouch from long before (GulpMin to GulpMax gold at the diver's feet). A message.
//  - THE MARGIN (the telescope octopus, the drowned library): a telescope octopus within five cells of a diver, one
//    check in ten: it stops on a line of an open book and turns both its eyes on the margin, and there in pencil is a
//    note that answers a question the diver has had for years (Intellectual +MarginXp). A message.
//  - THE CREST (the cockatoo squid, the glass garden): a cockatoo squid within five cells of a diver, one check in eight:
//    it raises its arms into a crest and flushes dark all over, then pale, then dark, a display for the whole garden,
//    and every diver within CrestReach cells stops to watch (joy +CrestJoy each). A message.
//  - THE RED LANTERN (the bloodbelly, the egg orchard): a bloodbelly within five cells of a diver, one check in ten:
//    something it swallowed is still glowing inside its red gut, and it hangs over the diver like a red paper lantern
//    and goes with them down the rows of eggs (OS_PitThought_RedLantern, +3, a day). A message.
//
// ErrorOnce 81241284 (81241285 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXVIII
    {
        public const string Pelican = "Fish_Pit_PelicanEel", Scope = "Fish_Pit_TelescopeOctopus", Cockatoo = "Fish_Pit_CockatooSquid", Blood = "Fish_Pit_Bloodbelly";
        public const string LanternThought = "OS_PitThought_RedLantern";
        public const float MarginXp = 250f, CrestJoy = 0.15f, CrestReach = 8f;
        public const int GulpMin = 1, GulpMax = 4;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1000; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn eel = null, oct = null, squid = null, jelly = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Pelican) { if (eel == null || Nearest(divers, f) < Nearest(divers, eel)) eel = f; }
                else if (d == Scope) { if (oct == null || Nearest(divers, f) < Nearest(divers, oct)) oct = f; }
                else if (d == Cockatoo) { if (squid == null || Nearest(divers, f) < Nearest(divers, squid)) squid = f; }
                else if (d == Blood) { if (jelly == null || Nearest(divers, f) < Nearest(divers, jelly)) jelly = f; }
            }
            try
            {
                if (eel != null) Gulp(map, eel, divers);
                if (oct != null) Margin(map, oct, divers);
                if (squid != null) Crest(map, squid, divers);
                if (jelly != null) RedLantern(map, jelly, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XVIII): " + e, 81241284); }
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

        // ---- the gulp
        static void Gulp(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("gulp")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("gulp");
            Drop(map, ThingDefOf.Gold, Rand.RangeInclusive(GulpMin, GulpMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*gulp*", new Color(1f, 0.85f, 0.4f), 3.5f);
            Messages.Message("A pelican eel came gaping out from between the teeth of the black maw at " + who.LabelShort + "'s lamp and swallowed the light whole, pouch and all, so that for a moment there was nothing in the dark but the faint glow of it through the eel's skin. " + who.LabelShort + " got it by the neck, and it coughed up the light, and with it what it had been carrying in its pouch since long before: a little gold, worn smooth.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the margin
        static void Margin(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("margin")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("margin");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Intellectual);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(MarginXp, true);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*a note in the margin*", new Color(0.8f, 0.85f, 1f), 3.5f);
            Messages.Message("A telescope octopus on an open book in the drowned library stopped on a line and turned both its eyes on the margin, and " + who.LabelShort + " leaned in to see why. There in pencil, in somebody's small neat hand, was a note answering a question " + who.LabelShort + " had been turning over for years. Nobody else would have understood it. " + who.LabelShort + " has been thinking about little else since.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the crest
        static void Crest(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("crest")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("crest");
            int n = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(f.Position, CrestReach) || p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + CrestJoy);
                n++;
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*a crest*", new Color(1f, 0.55f, 0.4f), 4f);
            Messages.Message("In the glass garden a cockatoo squid rose up in front of " + who.LabelShort + " and lifted all its arms over its head into a crest, and flushed dark rust all over, then clear as the glass, then dark again, over and over, for the whole garden to see. " + (n > 1 ? "Everyone near enough stopped to watch it." : who.LabelShort + " stopped to watch it.") + " Nobody knows who it was for.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the red lantern
        static void RedLantern(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("lantern")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("lantern");
            Remember(who, LanternThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*a red lantern*", new Color(1f, 0.4f, 0.35f), 3.5f);
            Messages.Message("Something a bloodbelly had swallowed in the egg orchard was still glowing inside it, and through its red gut the light came out soft and red, like a paper lantern; and it came down off its branch and hung over " + who.LabelShort + " and went with them down the rows of eggs, lighting the way, until they were out of the orchard. Then it went back.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
