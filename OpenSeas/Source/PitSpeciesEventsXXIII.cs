// SPECIES EVENTS, XXIII (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-two sets (PitSpeciesEvents.cs, II to XXII): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXXI, all by day) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE CROSSED LINE (the croaker, the drowned telephone exchange): two croakers or more on the layer and one within
//    five cells of a diver, one check in eight: they croak into the old receivers all at once, and every line in the
//    exchange carries it, a drumming chorus from every handset at once; every diver within eight cells laughs till it
//    hurts (joy +ChorusJoy). A message.
//  - THE ANTIDOTE (the cone snail, the drowned chemist's): a cone snail within five cells of a diver who is poisoned
//    (toxic buildup or food poisoning), one check in six: it puts out its harpoon, very gently, and gives them a drop of
//    the other thing its venom is; the poisoning lessens by Antidote. A message.
//  - THE PURPLE BROADSIDE (the sea hare, the drowned printworks): a sea hare within five cells of a diver, one check in
//    eight: it lets its ink go over a forme still locked up on the stone, and the press, nudged, prints one sheet,
//    purple: a broadside from the day the town went under, a fair and a lost dog and a sale of hats; every diver within
//    eight cells reads it over the others' shoulders (OS_PitThought_PurpleBroadside, +4, a day). A message.
//  - THE BELL (the firefish, the drowned fire station): a firefish within five cells of a diver, one check in eight: the
//    firefish go down the pole all together and one of them knocks the station's bell, once, and every diver within
//    eight cells is wide awake (rest +BellRest). A message.
//
// ErrorOnce 81241316 (81241317 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXIII
    {
        public const string Croak = "Fish_Pit_Croaker", Cone = "Fish_Pit_ConeSnail", Hare = "Fish_Pit_SeaHare", Fire = "Fish_Pit_Firefish";
        public const string BroadsideThought = "OS_PitThought_PurpleBroadside";
        public const float ChorusJoy = 0.12f, Antidote = 0.3f, BellRest = 0.2f, Wide = 8f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 300; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn croak = null, cone = null, hare = null, fire = null;
            int croakers = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Croak) { croakers++; if (croak == null || Nearest(divers, f) < Nearest(divers, croak)) croak = f; }
                else if (d == Cone) { if (cone == null || Nearest(divers, f) < Nearest(divers, cone)) cone = f; }
                else if (d == Hare) { if (hare == null || Nearest(divers, f) < Nearest(divers, hare)) hare = f; }
                else if (d == Fire) { if (fire == null || Nearest(divers, f) < Nearest(divers, fire)) fire = f; }
            }
            try
            {
                if (croak != null && croakers >= 2) Chorus(map, croak, divers);
                if (cone != null) Cure(map, cone, divers);
                if (hare != null) Broadside(map, hare, divers);
                if (fire != null) Bell(map, fire, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXIII): " + e, 81241316); }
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

        static void Teach(List<Pawn> divers, IntVec3 at, SkillDef skill, float xp)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || p.skills == null || !p.Position.InHorDistOf(at, Wide)) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(xp, true);
            }
        }

        // ---- the crossed line
        static void Chorus(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("chorus")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("chorus");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.needs == null || p.needs.joy == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + ChorusJoy);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*croak croak croak*", new Color(0.85f, 0.75f, 0.55f), 3.5f);
            Messages.Message("The croakers in the drowned exchange all croaked into the old receivers at once, and every line on the board carried it: a drumming chorus out of every handset hanging off every hook in the room, like a whole town ringing up to complain at the same moment. " + who.LabelShort + " laughed first, and then nobody near enough could stop.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the antidote
        static bool Poisoned(Hediff h) { return h != null && (h.def == HediffDefOf.ToxicBuildup || h.def == HediffDefOf.FoodPoisoning); }

        static void Cure(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("cure")) return;
            Pawn who = null; Hediff bad = null;
            for (int i = 0; i < divers.Count && who == null; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.health == null || !p.Position.InHorDistOf(f.Position, 5f)) continue;
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count; k++) if (Poisoned(hs[k])) { who = p; bad = hs[k]; break; }
            }
            if (who == null || !Rand.Chance(1f / 6f)) return;
            seen.Add("cure");
            bad.Severity = Mathf.Max(0f, bad.Severity - Antidote);
            if (bad.Severity <= 0.001f) who.health.RemoveHediff(bad);
            MoteMaker.ThrowText(who.DrawPos, map, "*just a drop*", new Color(0.7f, 1f, 0.8f), 3.5f);
            Messages.Message("A cone snail in the drowned chemist's put its harpoon out at " + who.LabelShort + ", very slowly, and touched them with it, and did not strike: a drop, no more, of the other thing its venom is. The sickness in them has eased.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the purple broadside
        static void Broadside(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("broadside")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("broadside");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], BroadsideThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*purple ink*", new Color(0.75f, 0.55f, 1f), 3.5f);
            Messages.Message("A sea hare let its ink go over a forme still locked up on the stone in the drowned printworks, and when " + who.LabelShort + " leant on the press it came down and printed one sheet, purple: a broadside from the week the town went under. A fair on the green, a lost dog answering to Biscuit, a great sale of hats. Everyone near enough read it over the others' shoulders.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the bell
        static void Bell(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("bell")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("bell");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || p.needs == null || p.needs.rest == null || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + BellRest);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*CLANG*", new Color(1f, 0.6f, 0.3f), 3.5f);
            Messages.Message("The firefish went down the pole hole in the drowned fire station all together, lemon and flame, and the last of them struck the station's old bell on the way past: once, very loud, the whole building ringing with it. Every diver near enough is wide awake now, " + who.LabelShort + " most of all.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
