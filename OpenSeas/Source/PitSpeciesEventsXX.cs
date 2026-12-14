// SPECIES EVENTS, XX (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first nineteen sets (PitSpeciesEvents.cs, II to XIX): rare, seen at most once a dive, and only
// while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These four
// (stratum life XXVIII) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE CUTLERY DRAWER (the butterfish, the drowned kitchen): a butterfish within five cells of a diver, one check in
//    ten: it slips into a dresser drawer the diver had not seen and out again, and the drawer is the good cutlery, the
//    silver for Sundays (DrawerMin to DrawerMax silver at the diver's feet). A message.
//  - THE BROOD LET GO (the cardinalfish, the salt cathedral): a cardinalfish within five cells of a diver, one check in
//    ten: the fathers in the rows open their mouths all at once and the fry they have been carrying go up into the
//    nave like smoke from a censer (OS_PitThought_BroodLetGo, +4, a day). A message.
//  - THE ONE GOLD COIN (the goldfish, the wishing floor): a goldfish within five cells of a diver, one check in eight:
//    among all the coppers it noses up, one that is gold, somebody's whole wish (GoldMin to GoldMax gold). A message.
//  - THE REGROWTH (the axolotl, the upturned aquarium): an axolotl within five cells of a diver who has an open wound,
//    one check in eight: it settles beside them and the wound closes over a little faster than it should, as if some of
//    what the axolotl has were catching (each open injury heals by RegrowHeal). A message.
//
// ErrorOnce 81241293 (81241294 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXX
    {
        public const string Butter = "Fish_Pit_Butterfish", Cardinal = "Fish_Pit_Cardinalfish", Gold = "Fish_Pit_Goldfish", Axo = "Fish_Pit_Axolotl";
        public const string BroodThought = "OS_PitThought_BroodLetGo";
        public const float RegrowHeal = 4f;
        public const int DrawerMin = 8, DrawerMax = 20, GoldMin = 1, GoldMax = 2;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1400; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn butter = null, cardinal = null, gold = null, axo = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Butter) { if (butter == null || Nearest(divers, f) < Nearest(divers, butter)) butter = f; }
                else if (d == Cardinal) { if (cardinal == null || Nearest(divers, f) < Nearest(divers, cardinal)) cardinal = f; }
                else if (d == Gold) { if (gold == null || Nearest(divers, f) < Nearest(divers, gold)) gold = f; }
                else if (d == Axo) { if (axo == null || Nearest(divers, f) < Nearest(divers, axo)) axo = f; }
            }
            try
            {
                if (butter != null) Drawer(map, butter, divers);
                if (cardinal != null) Brood(map, cardinal, divers);
                if (gold != null) GoldCoin(map, gold, divers);
                if (axo != null) Regrowth(map, axo, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XX): " + e, 81241293); }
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

        // ---- the cutlery drawer
        static void Drawer(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("drawer")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("drawer");
            Drop(map, ThingDefOf.Silver, Rand.RangeInclusive(DrawerMin, DrawerMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*the good silver*", new Color(1f, 0.92f, 0.6f), 3.5f);
            Messages.Message("A butterfish slipped in at the side of a dresser in the drowned kitchen, through a gap " + who.LabelShort + " had not seen, and out again; and behind the gap was a drawer that had been papered over, lined with green baize, and in it the good cutlery, the silver kept for Sundays and never used, every fork in its place.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the brood let go
        static void Brood(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("brood")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 10f)) return;
            seen.Add("brood");
            Remember(who, BroodThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*like incense*", new Color(1f, 0.75f, 0.75f), 3.5f);
            Messages.Message("In the nave of the salt cathedral the cardinalfish in their rows all opened their mouths at once, the fathers, and the fry they had been carrying all this while went up out of them into the dark, thousands, like smoke from a censer, and " + who.LabelShort + " stood in the middle of it as it rose.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the one gold coin
        static void GoldCoin(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("gold")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            ThingDef goldD = DefDatabase<ThingDef>.GetNamedSilentFail("Gold");
            if (goldD == null) return;
            seen.Add("gold");
            Drop(map, goldD, Rand.RangeInclusive(GoldMin, GoldMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*somebody's whole wish*", new Color(1f, 0.8f, 0.3f), 3.5f);
            Messages.Message("Among all the green pennies the goldfish nosed up off the wishing floor there was one that did not go green, and it was gold. Somebody, once, had thrown in everything they had for one wish. " + who.LabelShort + " held it a long time before they put it away.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the regrowth
        static void Regrowth(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("regrow")) return;
            Pawn who = null;
            List<Hediff_Injury> hurt = new List<Hediff_Injury>();
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || p.health == null || !p.Position.InHorDistOf(f.Position, 5f)) continue;
                hurt.Clear();
                p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
                bool open = false;
                for (int k = 0; k < hurt.Count; k++) if (!hurt[k].IsPermanent() && hurt[k].Severity > 0f) open = true;
                if (open) { who = p; break; }
            }
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("regrow");
            hurt.Clear();
            who.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            for (int k = 0; k < hurt.Count; k++) if (!hurt[k].IsPermanent() && hurt[k].Severity > 0f) hurt[k].Heal(RegrowHeal);
            MoteMaker.ThrowText(who.DrawPos, map, "*closing over*", new Color(1f, 0.75f, 0.8f), 3.5f);
            Messages.Message("An axolotl came out of the dry rooms of the upturned aquarium and settled by " + who.LabelShort + ", who was hurt, close against them, smiling, and stayed there; and the wounds closed over while it sat, a little faster than wounds should, as if what the axolotl has were catching.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
