// SPECIES EVENTS, X (13 Dec). More things that happen in the cesspit because of one kind of creature and no other, the
// same way as the first nine sets (PitSpeciesEvents.cs, II to IX): rare, seen at most once a dive, and only while a
// diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved.
//
//  - THE CLICK (the sperm whale, the kraken's garden, by day): a sperm whale within eight cells of a diver, one check in
//    fourteen: it turns its great square head on the diver and clicks, the loudest sound any animal makes, and the click
//    goes through them like a hammer on a bell. The diver is stunned a moment (ClickStun ticks) and remembers it
//    (OS_PitThought_SpermWhaleClick, +3, a day). A message.
//  - THE PICKING (the ocean sunfish, the jellyfish bloom, by day): a mola within four cells of a diver, one check in ten: it
//    turns flat on its side and hangs there to be cleaned, and lets the diver pick the parasites off its skin. The diver
//    learns how it is done (Animals +MolaXp) and remembers it (OS_PitThought_MolaPicked, +2, half a day). A message.
//  - THE BOOM (the goliath grouper, the ship graveyard, by day): a goliath grouper within six cells of a diver, one
//    check in twelve: it booms at them out of its hole in a hull, a sound felt in the chest more than heard. Every diver
//    within ten cells remembers it (OS_PitThought_GrouperBoom, +2, half a day), and laughs about it after. A message.
//  - THE RED FLASH (the Humboldt squid, the kraken's garden, by night): two Humboldt squid within eight cells of each other
//    and a diver within five, one check in ten: the squid flash red and white at the diver, and one darts in and bites
//    (BiteDamage, a bite, from the squid). The diver remembers it (OS_PitThought_RedDevils, -3, a day). A message.
//
// ErrorOnce 81241230 (81241231 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsX
    {
        public const string Sperm = "Fish_Pit_SpermWhale", Mola = "Fish_Pit_Mola", Grouper = "Fish_Pit_GoliathGrouper", Humboldt = "Fish_Pit_HumboldtSquid";
        public const string ClickThought = "OS_PitThought_SpermWhaleClick", MolaThought = "OS_PitThought_MolaPicked", BoomThought = "OS_PitThought_GrouperBoom", DevilThought = "OS_PitThought_RedDevils";
        public const float MolaXp = 300f, BiteDamage = 4f;
        public const int ClickStun = 150;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 2400; return; }     // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn sperm = null, mola = null, grouper = null; List<FishPawn> devils = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Sperm) { if (sperm == null || Nearest(divers, f) < Nearest(divers, sperm)) sperm = f; }
                else if (d == Mola) { if (mola == null || Nearest(divers, f) < Nearest(divers, mola)) mola = f; }
                else if (d == Grouper) { if (grouper == null || Nearest(divers, f) < Nearest(divers, grouper)) grouper = f; }
                else if (d == Humboldt) { if (devils == null) devils = new List<FishPawn>(); devils.Add(f); }
            }
            try
            {
                if (sperm != null) Click(map, sperm, divers);
                if (mola != null) Picked(map, mola, divers);
                if (grouper != null) Boom(map, grouper, divers);
                if (devils != null && devils.Count >= 2) RedFlash(map, devils, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (X): " + e, 81241230); }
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

        // ---- the click
        static void Click(Map map, FishPawn w, List<Pawn> divers)
        {
            if (seen.Contains("click")) return;
            Pawn who = Near(divers, w.Position, 8f);
            if (who == null || !Rand.Chance(1f / 14f)) return;
            seen.Add("click");
            if (who.stances != null && who.stances.stunner != null) who.stances.stunner.StunFor(ClickStun, w, false, false);
            Remember(who, ClickThought);
            MoteMaker.ThrowText(w.DrawPos, map, "*CLACK*", new Color(1f, 0.95f, 0.85f), 4f);
            Messages.Message("A sperm whale came slowly out of the dark of the kraken's garden and turned its great square head on " + who.LabelShort + ", and clicked: once, the loudest sound any animal makes, and it went through " + who.LabelShort + " like a hammer through a bell. For a moment they could not move at all. The whale looked at whatever the click had told it about them, and went on down.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the picking
        static void Picked(Map map, FishPawn m, List<Pawn> divers)
        {
            if (seen.Contains("mola")) return;
            Pawn who = Near(divers, m.Position, 4f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("mola");
            if (who.skills != null)
            {
                SkillRecord sk = who.skills.GetSkill(SkillDefOf.Animals);
                if (sk != null && !sk.TotallyDisabled) sk.Learn(MolaXp, true);
            }
            Remember(who, MolaThought);
            MoteMaker.ThrowText(m.DrawPos, map, "*flat on its side, waiting*", new Color(0.8f, 0.85f, 0.9f), 3.5f);
            Messages.Message("An ocean sunfish, a great grey disc of a fish taller than a man with no tail to speak of, came up to " + who.LabelShort + " and turned slowly flat on its side and hung there, the way it does for the little fish that clean it, with one round eye looking up at them. Its skin was crusted with parasites. " + who.LabelShort + " picked them off it one by one, and it did not move until they had finished, and then it righted itself and drifted away.",
                new LookTargets(m), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the boom
        static void Boom(Map map, FishPawn g, List<Pawn> divers)
        {
            if (seen.Contains("boom")) return;
            Pawn who = Near(divers, g.Position, 6f);
            if (who == null || !Rand.Chance(1f / 12f)) return;
            seen.Add("boom");
            int n = RememberAll(divers, who.Position, 10f, BoomThought, 0f);
            MoteMaker.ThrowText(g.DrawPos, map, "*BOOM*", new Color(0.75f, 0.7f, 0.55f), 4f);
            Messages.Message("Out of a hole in a hull in the ship graveyard, where " + who.LabelShort + " was looking, a goliath grouper the size of a small car looked back, and boomed: a sound felt in the chest more than heard, that shook the silt off the wreck and set " + who.LabelShort + "'s heart going. " + (n > 1 ? "The other divers felt it too, and they are all still laughing about it." : who.LabelShort + " has been laughing about it since."),
                new LookTargets(g), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the red flash
        static void RedFlash(Map map, List<FishPawn> squid, List<Pawn> divers)
        {
            if (seen.Contains("devils")) return;
            FishPawn lead = null;
            for (int i = 0; i < squid.Count && lead == null; i++)
            {
                if (squid[i].Downed) continue;
                for (int j = 0; j < squid.Count; j++)
                    if (j != i && squid[j].Position.InHorDistOf(squid[i].Position, 8f)) { lead = squid[i]; break; }
            }
            if (lead == null) return;
            Pawn who = Near(divers, lead.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("devils");
            who.TakeDamage(new DamageInfo(DamageDefOf.Bite, BiteDamage, 0f, -1f, lead));
            Remember(who, DevilThought);
            MoteMaker.ThrowText(lead.DrawPos, map, "*red, white, red*", new Color(1f, 0.35f, 0.3f), 3.5f);
            Messages.Message("The Humboldt squid came round " + who.LabelShort + " in the dark, flashing: red, white, red, white, all of them at once, the colour going over their bodies like a hand closing and opening, which is how they talk; and then one of them darted in and bit, and they were gone. The fishermen call them red devils.",
                new LookTargets(who), MessageTypeDefOf.NegativeEvent, false);
        }
    }
}
