// SPECIES EVENTS, XXV (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-four sets (PitSpeciesEvents.cs, II to XXIV): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four (stratum life XXXIII, all by day) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE FLOAT (the soda shrimp, the drowned ice-cream parlour): a soda shrimp within five cells of a diver, one check
//    in eight: it blows its fizz up the old soda fountain's tap in a long stream of bubbles, and everyone within eight
//    cells drinks the float it makes in the sundae glasses; their recreation comes up by FloatJoy and they remember it
//    (OS_PitThought_SodaFloat, +4, a day). A message.
//  - THE WAXWORK THAT BLINKED (the blobfish, the drowned waxworks): a blobfish within five cells of a diver, one check
//    in eight: it sits so still among the wax figures that the diver takes it for one of them and leans in close, and
//    then it blinks; the diver jumps out of their skin and everyone within eight cells laughs about it
//    (OS_PitThought_WaxworkBlinked, +3, a day, for the onlookers; OS_PitThought_WaxworkStartled, -2, half a day, for
//    the one who leaned in). A message.
//  - THE PAWN TICKET (the magpie wrasse, the drowned pawnshop): a magpie wrasse within five cells of a diver, one check
//    in eight: it brings the diver a pawn ticket out of the old drawer, and behind the counter, on the hook with the
//    same number, the thing that was pawned is still hanging: TicketGold gold, or a ring of jade. A message.
//  - THE WARD ROUND (the nurse shark, the drowned hospital): a nurse shark within five cells of a diver who has an
//    untended wound, one check in four: it goes round the beds as if it had always done it, nudging, and every diver
//    within eight cells comes away with their untended wounds dressed (tended at WardQuality). A message.
//
// ErrorOnce 81241327 (81241328 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXV
    {
        public const string Soda = "Fish_Pit_SodaShrimp", Blob = "Fish_Pit_Blobfish", Magpie = "Fish_Pit_MagpieWrasse", Nurse = "Fish_Pit_NurseShark";
        public const string FloatThought = "OS_PitThought_SodaFloat", BlinkThought = "OS_PitThought_WaxworkBlinked", StartThought = "OS_PitThought_WaxworkStartled";
        public const float FloatJoy = 0.3f, WardQuality = 0.7f, Wide = 8f;
        public const int TicketGoldMin = 3, TicketGoldMax = 8;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 900; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn soda = null, blob = null, magpie = null, nurse = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Soda) { if (soda == null || Nearest(divers, f) < Nearest(divers, soda)) soda = f; }
                else if (d == Blob) { if (blob == null || Nearest(divers, f) < Nearest(divers, blob)) blob = f; }
                else if (d == Magpie) { if (magpie == null || Nearest(divers, f) < Nearest(divers, magpie)) magpie = f; }
                else if (d == Nurse) { if (nurse == null || Nearest(divers, f) < Nearest(divers, nurse)) nurse = f; }
            }
            try
            {
                if (soda != null) Float(map, soda, divers);
                if (blob != null) Waxwork(map, blob, divers);
                if (magpie != null) Ticket(map, magpie, divers);
                if (nurse != null) WardRound(map, nurse, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXV): " + e, 81241327); }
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

        static List<Hediff_Injury> Untended(Pawn p)
        {
            List<Hediff_Injury> outl = new List<Hediff_Injury>();
            if (p == null || p.health == null || p.health.hediffSet == null) return outl;
            List<Hediff> hs = p.health.hediffSet.hediffs;
            for (int i = 0; i < hs.Count; i++)
            {
                Hediff_Injury w = hs[i] as Hediff_Injury;
                if (w != null && w.TendableNow()) outl.Add(w);
            }
            return outl;
        }

        // ---- the float
        static void Float(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("float")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("float");
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + FloatJoy);
                Remember(p, FloatThought);
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*fsssss*", new Color(1f, 0.75f, 0.85f), 3.5f);
            Messages.Message("A soda shrimp in the drowned ice-cream parlour blew its fizz up the old soda fountain's tap in one long stream of bubbles, and the sundae glasses on the counter filled with a float, pink and foaming. " + who.LabelShort + " and everyone near enough had one. It tasted of the sea, and of strawberries, somehow.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the waxwork that blinked
        static void Waxwork(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("wax")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("wax");
            Remember(who, StartThought);
            for (int i = 0; i < divers.Count; i++)
                if (divers[i] != who && Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], BlinkThought);
            MoteMaker.ThrowText(who.DrawPos, map, "*AAGH*", new Color(1f, 0.9f, 0.6f), 3.5f);
            Messages.Message(who.LabelShort + " leaned in close to look at one of the wax figures in the drowned waxworks, a sad, sagging, very lifelike one sat down among the others, and it blinked. It was a blobfish. " + who.LabelShort + " has not yet stopped hearing about it.",
                new LookTargets(who), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---- the pawn ticket
        static void Ticket(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ticket")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("ticket");
            string what;
            ThingDef jade = DefDatabase<ThingDef>.GetNamedSilentFail("Jade");
            if (jade != null && Rand.Chance(0.35f)) { Drop(map, jade, Rand.RangeInclusive(2, 4), who.Position); what = "a ring of green jade on a string"; }
            else { Drop(map, ThingDefOf.Gold, Rand.RangeInclusive(TicketGoldMin, TicketGoldMax), who.Position); what = "a gold watch and chain, long stopped"; }
            MoteMaker.ThrowText(f.DrawPos, map, "*No. 47*", new Color(0.95f, 0.85f, 0.4f), 3.5f);
            Messages.Message("A magpie wrasse in the drowned pawnshop brought " + who.LabelShort + " a pawn ticket out of the old drawer, number 47, and on the hook behind the counter with the same number, never redeemed, was " + what + ". Nobody is coming back for it now.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the ward round
        static void WardRound(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("ward")) return;
            Pawn who = null;
            for (int i = 0; i < divers.Count && who == null; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, 5f) && Untended(divers[i]).Count > 0) who = divers[i];
            if (who == null || !Rand.Chance(1f / 4f)) return;
            seen.Add("ward");
            int done = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || !p.Position.InHorDistOf(f.Position, Wide)) continue;
                List<Hediff_Injury> ws = Untended(p);
                for (int k = 0; k < ws.Count; k++) { ws[k].Tended(WardQuality, WardQuality, k); done++; }
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*nudge*", new Color(0.7f, 0.9f, 1f), 3.5f);
            Messages.Message("A nurse shark in the drowned hospital went round the beds as if it had always done it, nudging, and " + who.LabelShort + " and everyone near enough found the old dressings in the cupboards and did as they were told. " + done + " wound" + (done == 1 ? " is" : "s are") + " dressed now.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
