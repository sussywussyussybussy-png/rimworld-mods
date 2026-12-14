// SPECIES EVENTS, IV (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first three sets (PitSpeciesEvents.cs, II, III): rare, seen at most once a dive (once a creature, where
// it says so), and only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt.
// Not saved: a new dive can see it all again.
//
//  - THE KING OF HERRINGS (the oarfish, the pearl beds, at night): an oarfish within ten cells of a diver, one check in
//    twenty-five: it rises straight up through the dark, the whole silver length of it, the red mane streaming, and hangs
//    there upright, the oldest sea serpent there is. Every diver within ten cells remembers it (OS_PitThought_
//    SawOarfish, +3, a day). Once a dive. A message.
//  - THE JAWS (the goblin shark, the brine lake, at night): a goblin shark within six cells of a diver, one check in
//    twenty-five: its jaws shoot out of its face and snatch the nearest small wild creature within five cells of it (a
//    creature of body size under 0.5), and are back in again before anybody sees them go. Every diver within six cells
//    is shaken (OS_PitThought_GoblinJaws, -2, half a day). Once a shark. A message.
//  - THE OLD PAIR (the wolf eel, the kelp forest, at night): two wolf eels within three cells of each other and of a
//    diver within eight, one check in twenty: wolf eels pair for life, and these two have the same den, and twine at the
//    mouth of it, one grumpy face over the other. Every diver within eight cells is touched by it (OS_PitThought_
//    WolfEelPair, +3, a day). Once a dive. A message.
//  - THE SHOW (the flamboyant cuttle, the kraken's garden, by day): a flamboyant cuttlefish within five cells of a
//    diver, one check in twenty: it walks up on its arms and puts on its colours for them, purple and yellow and white,
//    rippling, a warning that it is poison and a show both. The nearest diver learns something of colour from it
//    (Artistic +200 experience), and every diver within five cells enjoys it (OS_PitThought_FlamboyantShow, +2, half a
//    day). Once a dive. A message.
//
// ErrorOnce 81241175 (81241176 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsIV
    {
        public const string Oarfish = "Fish_Pit_Oarfish", Goblin = "Fish_Pit_GoblinShark", WolfEel = "Fish_Pit_WolfEel", Cuttle = "Fish_Pit_FlamboyantCuttle";
        public const string OarThought = "OS_PitThought_SawOarfish", JawsThought = "OS_PitThought_GoblinJaws", PairThought = "OS_PitThought_WolfEelPair", ShowThought = "OS_PitThought_FlamboyantShow";
        public const float ShowXp = 200f, SnatchSize = 0.5f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1250; return; }      // half a check after the first set's
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn oar = null, cuttle = null; List<FishPawn> goblins = null, eels = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Oarfish) oar = f;
                else if (d == Cuttle) cuttle = f;
                else if (d == Goblin) { if (goblins == null) goblins = new List<FishPawn>(); goblins.Add(f); }
                else if (d == WolfEel) { if (eels == null) eels = new List<FishPawn>(); eels.Add(f); }
            }
            try
            {
                if (oar != null) King(map, oar, divers);
                if (goblins != null) Jaws(map, goblins, divers);
                if (eels != null && eels.Count >= 2) Pair(map, eels, divers);
                if (cuttle != null) Show(map, cuttle, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (IV): " + e, 81241175); }
        }

        static bool Wild(FishPawn f) { return f != null && !f.Dead && f.Spawned && f.Fish != null && f.Faction == null; }

        static bool Able(Pawn p) { return p != null && p.Spawned && !p.Dead && !p.Downed && p.RaceProps.Humanlike; }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            for (int i = 0; i < divers.Count; i++) if (Able(divers[i]) && divers[i].Position.InHorDistOf(c, r)) return divers[i];
            return null;
        }

        static int RememberAll(List<Pawn> divers, IntVec3 c, float r, string def)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            int n = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(c, r)) continue;
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
                n++;
            }
            return n;
        }

        // ---- the king of herrings
        static void King(Map map, FishPawn o, List<Pawn> divers)
        {
            if (seen.Contains("king")) return;
            Pawn who = Near(divers, o.Position, 10f);
            if (who == null || !Rand.Chance(1f / 25f)) return;
            seen.Add("king");
            int n = RememberAll(divers, o.Position, 10f, OarThought);
            MoteMaker.ThrowText(o.DrawPos, map, "*it rises*", new Color(0.9f, 0.9f, 1f), 3.5f);
            Messages.Message("Over the pearl beds an oarfish rose straight up through the dark, the whole silver ribbon of it, longer than a street, its red mane streaming, and hung there upright, quite still, the way the old sailors saw sea serpents. " + (n > 1 ? "Nobody" : who.LabelShort) + " said anything for a while.",
                new LookTargets(o), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the jaws
        static void Jaws(Map map, List<FishPawn> sharks, List<Pawn> divers)
        {
            for (int i = 0; i < sharks.Count; i++)
            {
                FishPawn s = sharks[i];
                string key = "jaws" + s.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, s.Position, 6f);
                if (who == null || !Rand.Chance(1f / 25f)) continue;
                FishPawn prey = null; float best = 26f;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int k = 0; k < all.Count; k++)
                {
                    FishPawn q = all[k] as FishPawn;
                    if (q == s || !Wild(q) || q.def.race == null || q.def.race.baseBodySize >= SnatchSize || PitLeviathan.Is(q.Fish.defName)) continue;
                    float d2 = (q.Position - s.Position).LengthHorizontalSquared;
                    if (d2 < best) { best = d2; prey = q; }
                }
                if (prey == null) continue;
                seen.Add(key);
                string what = prey.LabelShort;
                prey.Kill(new DamageInfo(DamageDefOf.Bite, 99f, 0f, -1f, s));
                RememberAll(divers, s.Position, 6f, JawsThought);
                MoteMaker.ThrowText(s.DrawPos, map, "*snap*", new Color(1f, 0.7f, 0.75f), 3f);
                Messages.Message("In the dark of the brine lake a goblin shark went by " + who.LabelShort + ", pink as a skinned thing, and its jaws shot out of its face on their hinges and took the " + what + " and were back in again before anybody saw them go. " + who.LabelShort + " is not quite right for a while after.",
                    new LookTargets(s), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // ---- the old pair
        static void Pair(Map map, List<FishPawn> eels, List<Pawn> divers)
        {
            if (seen.Contains("pair")) return;
            for (int i = 0; i < eels.Count; i++)
                for (int j = i + 1; j < eels.Count; j++)
                {
                    if (!eels[i].Position.InHorDistOf(eels[j].Position, 3f)) continue;
                    Pawn who = Near(divers, eels[i].Position, 8f);
                    if (who == null || !Rand.Chance(1f / 20f)) return;
                    seen.Add("pair");
                    RememberAll(divers, eels[i].Position, 8f, PairThought);
                    MoteMaker.ThrowText(eels[i].DrawPos, map, "*an old pair*", new Color(0.85f, 0.85f, 0.75f), 3f);
                    Messages.Message("Under the kelp two wolf eels came to the mouth of the same den, grey and spotted, with the same grumpy old faces, and twined there, one over the other. Wolf eels pair for life, and these two have been at it a long time. " + who.LabelShort + " found it hard to look away.",
                        new LookTargets(eels[i]), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
        }

        // ---- the show
        static void Show(Map map, FishPawn c, List<Pawn> divers)
        {
            if (seen.Contains("show")) return;
            Pawn who = Near(divers, c.Position, 5f);
            if (who == null || !Rand.Chance(1f / 20f)) return;
            seen.Add("show");
            if (who.skills != null)
            {
                SkillRecord s = who.skills.GetSkill(SkillDefOf.Artistic);
                if (s != null && !s.TotallyDisabled) s.Learn(ShowXp, true);
            }
            RememberAll(divers, c.Position, 5f, ShowThought);
            MoteMaker.ThrowText(c.DrawPos, map, "*purple, yellow, white*", new Color(0.9f, 0.6f, 1f), 3.5f);
            Messages.Message("A little cuttlefish in the kraken's garden got up on its arms and walked to " + who.LabelShort + " and put on its colours, purple and yellow and white rippling over it in waves, a warning that its flesh is poison and a show at the same time. " + who.LabelShort + " has never seen colours move like that.",
                new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
