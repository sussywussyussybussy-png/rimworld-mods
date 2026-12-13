// SPECIES EVENTS, I (13 Dec). Things that happen in the cesspit because of one kind of creature and no other: rare, seen
// at most once a dive each, and only while a diver is there to see them. Checked every 2500 ticks on a cesspit layer,
// from PitHunt. What has happened is kept while the layer is (not saved): a new dive can see it all again.
//
//  - THE BROOD LET GO (the mouthbrooder, layer eight): a mouthbrooder within ten cells of a diver, one check in thirty,
//    opens its mouth and lets its brood go: two or three young of its kind (the smallest grade) come out round it.
//    A message.
//  - THE TORN BLANKET (the blanket octopus, layer three): a blanket octopus within eight cells of a diver, one check in
//    twenty-five, tears off a corner of the long web it trails behind it, as they do when something comes near, and it
//    sinks: a strip of it, fine as silk, lies on the floor beside it (cloth, 4 to 8). A message.
//  - THE TUSKING (the narwhal, layer three): with two narwhals on the layer within twelve cells of each other and a
//    diver within fifteen of them, one check in twenty, they cross tusks, rattling them together, and a broken tip
//    falls (an elephant tusk's worth of ivory, if the game has the def). A message.
//  - THE CHORUS (the drumfish, layer nine's bandstand, and the black drum, layer six): two or more drummers on the layer
//    at dusk (18 to 20 at the cesspit) drum together, all at once, and the whole layer hears: every diver on it is
//    cheered as by one drumfish (OS_PitHeardDrum, a little joy). Once a dive. A message.
//
// ErrorOnce 81241155 (81241156 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSpeciesEvents
    {
        public const string Brooder = "Fish_Pit_Mouthbrooder", Blanket = "Fish_Pit_BlanketOctopus", Narwhal = "Fish_Pit_Narwhal", Drum = "Fish_Pit_Drumfish", BlackDrum = "Fish_Pit_BlackDrum";
        public const int Every = 2500;
        static readonly HashSet<string> seen = new HashSet<string>();      // event keys this dive (one per creature for the brood)
        static Map last;
        static int nextAt;

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            int now = Find.TickManager.TicksGame;
            if (map != last) { seen.Clear(); last = map; nextAt = now + Every; return; }
            if (now < nextAt) return;
            nextAt = now + Every;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            if (divers.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<FishPawn> brooders = null, blankets = null, narwhals = null; int drummers = 0; FishPawn aDrummer = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d == Brooder) { if (brooders == null) brooders = new List<FishPawn>(); brooders.Add(f); }
                else if (d == Blanket) { if (blankets == null) blankets = new List<FishPawn>(); blankets.Add(f); }
                else if (d == Narwhal) { if (narwhals == null) narwhals = new List<FishPawn>(); narwhals.Add(f); }
                else if (d == Drum || d == BlackDrum) { drummers++; aDrummer = f; }
            }
            try
            {
                if (brooders != null) Brood(map, brooders, divers);
                if (blankets != null) Torn(map, blankets, divers);
                if (narwhals != null && narwhals.Count >= 2) Tusking(map, narwhals, divers);
                if (drummers >= 2) Chorus(map, aDrummer, divers);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a species event: " + e, 81241155); }
        }

        static Pawn Near(List<Pawn> divers, IntVec3 c, float r)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p != null && p.Spawned && !p.Dead && !p.Downed && p.Position.InHorDistOf(c, r)) return p;
            }
            return null;
        }

        // ---- the brood let go
        static void Brood(Map map, List<FishPawn> brooders, List<Pawn> divers)
        {
            for (int i = 0; i < brooders.Count; i++)
            {
                FishPawn m = brooders[i];
                string key = "brood" + m.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, m.Position, 10f);
                if (who == null || !Rand.Chance(1f / 30f)) continue;
                seen.Add(key);
                FishInfo info = FishKinds.OfFish(m.Fish);
                if (info == null || info.kind == null) return;
                int n = Rand.RangeInclusive(2, 3), made = 0;
                for (int k = 0; k < n; k++)
                {
                    IntVec3 at;
                    if (!CellFinder.TryFindRandomCellNear(m.Position, map, 2, delegate(IntVec3 c) { return c.Standable(map) && c.GetFirstPawn(map) == null; }, out at)) continue;
                    Pawn young = PawnGenerator.GeneratePawn(info.kind, null);
                    if (young == null) continue;
                    FishGrade.Give(young, 0, FishGrade.RollLook(0));
                    GenSpawn.Spawn(young, at, map, Rot4.Random);
                    made++;
                }
                if (made == 0) return;
                MoteMaker.ThrowText(m.DrawPos, map, "*the brood let go*", new Color(1f, 0.9f, 0.7f), 3.5f);
                Messages.Message(who.LabelShort + " watched a mouthbrooder open its mouth wide and hold it so, and " + made + " young of its kind came out of it one after another, each one already its parent in little, and swam off. It had been carrying them in its mouth all this time, and eating nothing.",
                    new LookTargets(m), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---- the torn blanket
        static void Torn(Map map, List<FishPawn> blankets, List<Pawn> divers)
        {
            for (int i = 0; i < blankets.Count; i++)
            {
                FishPawn o = blankets[i];
                string key = "blanket" + o.thingIDNumber;
                if (seen.Contains(key)) continue;
                Pawn who = Near(divers, o.Position, 8f);
                if (who == null || !Rand.Chance(1f / 25f)) continue;
                seen.Add(key);
                ThingDef cloth = DefDatabase<ThingDef>.GetNamedSilentFail("Cloth");
                if (cloth == null) return;
                Thing strip = ThingMaker.MakeThing(cloth);
                strip.stackCount = Rand.RangeInclusive(4, 8);
                GenPlace.TryPlaceThing(strip, o.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(o.DrawPos, map, "*torn away*", new Color(0.95f, 0.75f, 1f), 3.5f);
                Messages.Message("A blanket octopus, its long web trailing behind it like a cloak of violet and blue, felt " + who.LabelShort + " come near and tore a corner of the web away and let it go, as they do to anything that comes too close. It sank, and lies on the floor there: fine as silk.",
                    new LookTargets(strip), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---- the tusking
        static void Tusking(Map map, List<FishPawn> narwhals, List<Pawn> divers)
        {
            if (seen.Contains("tusking")) return;
            for (int i = 0; i < narwhals.Count; i++)
                for (int j = i + 1; j < narwhals.Count; j++)
                {
                    FishPawn a = narwhals[i], b = narwhals[j];
                    if (!a.Position.InHorDistOf(b.Position, 12f)) continue;
                    Pawn who = Near(divers, a.Position, 15f);
                    if (who == null || !Rand.Chance(1f / 20f)) continue;
                    seen.Add("tusking");
                    MoteMaker.ThrowText(a.DrawPos, map, "*clack, clack*", new Color(0.9f, 0.92f, 1f), 3.5f);
                    MoteMaker.ThrowText(b.DrawPos, map, "*clack*", new Color(0.9f, 0.92f, 1f), 3.5f);
                    ThingDef tusk = DefDatabase<ThingDef>.GetNamedSilentFail("ElephantTusk");
                    Thing tip = null;
                    if (tusk != null)
                    {
                        tip = ThingMaker.MakeThing(tusk);
                        GenPlace.TryPlaceThing(tip, a.Position, map, ThingPlaceMode.Near);
                    }
                    Messages.Message("Two narwhals met in front of " + who.LabelShort + " and crossed their tusks, rattling the long spirals together over and over, nobody knows why: to measure, to fight, to talk." + (tip != null ? " The tip of one broke off and fell, a length of twisted ivory." : ""),
                        tip != null ? new LookTargets(tip) : new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
        }

        // ---- the chorus
        static void Chorus(Map map, FishPawn one, List<Pawn> divers)
        {
            if (seen.Contains("chorus")) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 18 || hour > 20) return;
            seen.Add("chorus");
            ThoughtDef heard = DefDatabase<ThoughtDef>.GetNamedSilentFail(PitStratumLifeII.DrumMemory);
            Pawn first = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (p == null || p.Dead || !p.Spawned || !p.RaceProps.Humanlike || p.needs == null) continue;
                if (heard != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(heard);
                if (p.needs.joy != null) p.needs.joy.GainJoy(PitStratumLifeII.DrumJoy, JoyKindDefOf.Social);
                if (first == null) first = p;
            }
            if (first == null) return;
            if (one != null && one.Spawned) MoteMaker.ThrowText(one.DrawPos, map, "*DRUM, DRUM, DRUM*", new Color(0.85f, 0.9f, 1f), 4f);
            Messages.Message("At dusk the drummers of the layer all began at once, every one of them drumming on its swim bladder in time with the others, and the whole layer hummed with it, the floor and the water and the divers' teeth. Everybody down there heard it, and felt better for it.",
                new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
