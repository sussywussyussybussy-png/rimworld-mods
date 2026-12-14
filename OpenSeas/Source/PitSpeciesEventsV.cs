// SPECIES EVENTS, V (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first four sets (PitSpeciesEvents.cs, II, III, IV): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved.
//
//  - THE SHOAL TURNS (the coinfish, the wishing floor, by day): three coinfish within four cells of each other and a
//    diver within eight, one check in twenty: the shoal turns all at once and flashes gold like a thrown handful of new
//    coins, and when it has gone a real coin or two lies on the floor where it turned (one to three silver, at the
//    diver's feet). Every diver within eight cells remembers it (OS_PitThought_CoinShoal, +2, half a day). A message.
//  - THE CORKSCREW (the horn shark, the kelp cathedral, at night): a horn shark within six cells of a diver, one check
//    in twenty: it takes its egg case, a brown spiral like a corkscrew, in its mouth and screws it into a crack in the
//    rock to keep it safe. The nearest diver learns something of the creatures from it (Animals +200 experience), and
//    every diver within six cells remembers it (OS_PitThought_HornCorkscrew, +2, half a day). A message.
//  - THE BREATH (the frost muskrat, the ice grotto, by day): two frost muskrats within four cells of each other and a
//    diver within eight, one check in twenty: the family comes up under the ice to the air caught in a crack and takes
//    turns at it, the little ones first, noses up, the old one last. Every diver within eight cells remembers it
//    (OS_PitThought_MuskratBreath, +2, half a day). A message.
//  - THE GRAZING (Steller's sea cow, the kelp cathedral): a sea cow within ten cells of a diver, one check in
//    twenty-five: it grazes the kelp, slowly, enormous and unafraid, and the calm of it goes into everybody watching:
//    every diver within ten cells remembers it (OS_PitThought_SeaCowCalm, +4, a day) and is rested in mind
//    (recreation +0.1). A message.
//
// ErrorOnce 81241184 (81241185 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsV
    {
        public const string Coinfish = "Fish_Pit_Coinfish", HornShark = "Fish_Pit_HornShark", Muskrat = "Fish_Pit_Tuskwhale", SeaCow = "Fish_Pit_StellerSeaCow";
        public const string ShoalThought = "OS_PitThought_CoinShoal", CorkThought = "OS_PitThought_HornCorkscrew", BreathThought = "OS_PitThought_MuskratBreath", CalmThought = "OS_PitThought_SeaCowCalm";
        public const float CorkXp = 200f, CalmJoy = 0.1f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 600; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn shark = null, cow = null; List<FishPawn> coins = null, rats = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == HornShark) shark = f;
                else if (d == SeaCow) cow = f;
                else if (d == Coinfish) { if (coins == null) coins = new List<FishPawn>(); coins.Add(f); }
                else if (d == Muskrat) { if (rats == null) rats = new List<FishPawn>(); rats.Add(f); }
            }
            try
            {
                if (coins != null && coins.Count >= 3) Shoal(map, coins, divers);
                if (shark != null) Corkscrew(map, shark, divers);
                if (rats != null && rats.Count >= 2) Breath(map, rats, divers);
                if (cow != null) Grazing(map, cow, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (V): " + e, 81241184); }
        }

        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            for (int i = 0; i < divers.Count; i++) if (Able(divers[i]) && divers[i].Position.InHorDistOf(c, r)) return divers[i];
            return null;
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

        // ---- the shoal turns
        static void Shoal(Map map, List<FishPawn> coins, List<Pawn> divers)
        {
            if (seen.Contains("shoal")) return;
            FishPawn c = Group(coins, 3, 4f);
            if (c == null) return;
            Pawn who = Near(divers, c.Position, 8f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("shoal");
            ThingDef silver = ThingDefOf.Silver;
            if (silver != null)
            {
                Thing t = ThingMaker.MakeThing(silver);
                t.stackCount = Rand.RangeInclusive(1, 3);
                GenPlace.TryPlaceThing(t, who.Position, map, ThingPlaceMode.Near);
            }
            RememberAll(divers, c.Position, 8f, ShoalThought, 0f);
            MoteMaker.ThrowText(c.DrawPos, map, "*a flash of gold*", new Color(1f, 0.85f, 0.35f), 3.5f);
            Messages.Message("Over the wishing floor the shoal of coinfish turned all at once, every one of them, and flashed gold like a handful of new coins thrown up into the light. When it had gone there was a real coin lying on the floor at " + who.LabelShort + "'s feet, where the shoal had turned.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the corkscrew
        static void Corkscrew(Map map, FishPawn s, List<Pawn> divers)
        {
            if (seen.Contains("cork")) return;
            Pawn who = Near(divers, s.Position, 6f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("cork");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Animals);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(CorkXp, true);
            }
            RememberAll(divers, s.Position, 6f, CorkThought, 0f);
            MoteMaker.ThrowText(s.DrawPos, map, "*screwed in tight*", new Color(0.85f, 0.75f, 0.55f), 3f);
            Messages.Message("Among the kelp trunks a little horn shark came by " + who.LabelShort + " with something in its mouth, a brown spiral like a corkscrew, and set it in a crack in the rock and turned it, and turned it, until it was screwed in tight: its egg, to keep it safe from everything in the cathedral that would eat it.",
                new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the breath
        static void Breath(Map map, List<FishPawn> rats, List<Pawn> divers)
        {
            if (seen.Contains("breath")) return;
            FishPawn r = Group(rats, 2, 4f);
            if (r == null) return;
            Pawn who = Near(divers, r.Position, 8f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("breath");
            RememberAll(divers, r.Position, 8f, BreathThought, 0f);
            MoteMaker.ThrowText(r.DrawPos, map, "*turn and turn about*", new Color(0.8f, 0.9f, 1f), 3f);
            Messages.Message("Under the grotto's roof a family of frost muskrats came up to a crack in the ice where a little air is caught, and took turns at it: the young ones first, noses up into the bubble, then the mother, and the old one last of all. " + who.LabelShort + " watched them do it twice round.",
                new LookTargets(r), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the grazing
        static void Grazing(Map map, FishPawn c, List<Pawn> divers)
        {
            if (seen.Contains("graze")) return;
            Pawn who = Near(divers, c.Position, 10f);
            if (who == null || !Rand.Chance(1f / 25f)) return;
            seen.Add("graze");
            int n = RememberAll(divers, c.Position, 10f, CalmThought, CalmJoy);
            MoteMaker.ThrowText(c.DrawPos, map, "*it grazes*", new Color(0.75f, 0.85f, 0.7f), 3.5f);
            Messages.Message("The sea cow came down the nave of the kelp cathedral as big as a boat, its hide like old bark, and stopped and grazed, pulling the kelp down a mouthful at a time and chewing, slowly, not minding anybody. Hunted out of the world above, the last of them. " + (n > 1 ? "Everybody watching" : who.LabelShort) + " came away calmer than they went.",
                new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
