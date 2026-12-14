// SPECIES EVENTS, XXVI (14 Dec). More things that happen in the cesspit because of one kind of creature and no other,
// the same way as the first twenty-five sets (PitSpeciesEvents.cs, II to XXV): rare, seen at most once a dive, and
// only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer, from PitHunt. Not saved. These
// four (stratum life XXXIV, all by day) had ways and uses of their own, but nothing that happened because of them.
//
//  - THE PROCESSION (the bannerfish, the drowned town hall): a bannerfish within five cells of a diver, one check in
//    eight: every bannerfish on the layer forms up behind the first, banners streaming, and goes once round the council
//    chamber and out on to the balcony; every diver within eight cells falls in at the back
//    (OS_PitThought_Procession, +4, a day). A message.
//  - THE LAST FIRING (the potter's angelfish, the drowned pottery): a potter's angelfish within five cells of a diver,
//    one check in eight: it swims into the mouth of the cold bottle kiln and comes out again, and behind it on the
//    kiln floor is the last firing, never drawn: a glazed jug worth FiringMin to FiringMax silver. A message.
//  - THE ANVIL CHORUS (the blacksmith, the drowned smithy): three blacksmiths or more on the layer and one within five
//    cells of a diver, one check in eight: they tap out a rhythm on the anvil together, and every weapon carried by a
//    diver within eight cells is struck true again (to full hit points). A message.
//  - LAST ORDERS (the barrelfish, the drowned brewery): a barrelfish within five cells of a diver, one check in eight:
//    it backs into the last full cask in the cellar and knocks out the bung, and the beer runs; the diver catches
//    OrdersBeer bottles of it, and every diver within eight cells drinks a health (OS_PitThought_LastOrders, +3, a day).
//    A message.
//
// ErrorOnce 81241336 (81241337 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEventsXXVI
    {
        public const string Banner = "Fish_Pit_Bannerfish", Potter = "Fish_Pit_PotterAngel", Smith = "Fish_Pit_Blacksmith", Barrel = "Fish_Pit_Barrelfish";
        public const string ProcessionThought = "OS_PitThought_Procession", OrdersThought = "OS_PitThought_LastOrders";
        public const int FiringMin = 10, FiringMax = 22, OrdersBeer = 2, ChorusNeed = 3;
        public const float Wide = 8f;
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every + 1300; return; }      // out of step with the others
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn banner = null, potter = null, smith = null, barrel = null;
            int banners = 0, smiths = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Wild(f) || f.Downed) continue;
                string d = f.Fish.defName;
                if (d == Banner) { banners++; if (banner == null || Nearest(divers, f) < Nearest(divers, banner)) banner = f; }
                else if (d == Potter) { if (potter == null || Nearest(divers, f) < Nearest(divers, potter)) potter = f; }
                else if (d == Smith) { smiths++; if (smith == null || Nearest(divers, f) < Nearest(divers, smith)) smith = f; }
                else if (d == Barrel) { if (barrel == null || Nearest(divers, f) < Nearest(divers, barrel)) barrel = f; }
            }
            try
            {
                if (banner != null) Procession(map, banner, banners, divers);
                if (potter != null) Firing(map, potter, divers);
                if (smith != null && smiths >= ChorusNeed) Chorus(map, smith, smiths, divers);
                if (barrel != null) Orders(map, barrel, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event (XXVI): " + e, 81241336); }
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

        // ---- the procession
        static void Procession(Map map, FishPawn f, int n, List<Pawn> divers)
        {
            if (seen.Contains("procession")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("procession");
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], ProcessionThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*hear ye, hear ye*", new Color(1f, 0.95f, 0.6f), 3.5f);
            Messages.Message((n > 1 ? "All " + n + " bannerfish in the drowned town hall formed up" : "The bannerfish in the drowned town hall formed up") + " behind the first, banners streaming back, and went once round the council chamber in procession and out on to the balcony under the bunting; and " + who.LabelShort + " and everyone near enough fell in at the back. Nobody knows what was being celebrated. It was celebrated anyway.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the last firing
        static void Firing(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("firing")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("firing");
            Drop(map, ThingDefOf.Silver, Rand.RangeInclusive(FiringMin, FiringMax), who.Position);
            MoteMaker.ThrowText(f.DrawPos, map, "*the last firing*", new Color(0.5f, 0.7f, 1f), 3.5f);
            Messages.Message("A potter's angelfish swam into the mouth of the drowned pottery's cold bottle kiln, and out again, and " + who.LabelShort + " looked in after it: on the kiln floor stood the last firing, never drawn, a jug glazed exactly the orange and blue of the fish itself. It will fetch something from someone.",
                new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the anvil chorus
        static void Chorus(Map map, FishPawn f, int n, List<Pawn> divers)
        {
            if (seen.Contains("chorus")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("chorus");
            int done = 0;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Able(p) || !p.Position.InHorDistOf(f.Position, Wide) || p.equipment == null) continue;
                List<ThingWithComps> eq = p.equipment.AllEquipmentListForReading;
                for (int k = 0; k < eq.Count; k++)
                    if (eq[k] != null && eq[k].def.useHitPoints && eq[k].HitPoints < eq[k].MaxHitPoints) { eq[k].HitPoints = eq[k].MaxHitPoints; done++; }
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*tink tank tink tank*", new Color(1f, 0.6f, 0.25f), 3.5f);
            Messages.Message("The " + n + " blacksmiths of the drowned smithy lined up along the anvil and tapped out a rhythm on it together, tink tank, tink tank, the old smiths' rhythm, and " + who.LabelShort + " felt it in the teeth" + (done > 0 ? "; and every weapon carried near enough rang with it and came out of it true, " + done + (done == 1 ? " of them." : " of them in all.") : ". Nothing near was worn enough to need it."),
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- last orders
        static void Orders(Map map, FishPawn f, List<Pawn> divers)
        {
            if (seen.Contains("orders")) return;
            Pawn who = Near(divers, f.Position, 5f);
            if (who == null || !Rand.Chance(1f / 8f)) return;
            seen.Add("orders");
            ThingDef beer = DefDatabase<ThingDef>.GetNamedSilentFail("Beer");
            if (beer != null) Drop(map, beer, OrdersBeer, who.Position);
            for (int i = 0; i < divers.Count; i++)
                if (Able(divers[i]) && divers[i].Position.InHorDistOf(f.Position, Wide)) Remember(divers[i], OrdersThought);
            MoteMaker.ThrowText(f.DrawPos, map, "*glug glug glug*", new Color(0.95f, 0.8f, 0.4f), 3.5f);
            Messages.Message("A barrelfish backed into the last full cask in the drowned brewery's cellar and knocked the bung out with its tail, and the beer ran out into the sea in a long brown ribbon; " + who.LabelShort + " caught what they could in bottles, and everyone near enough drank a health to the brewery. Last orders.",
                new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
