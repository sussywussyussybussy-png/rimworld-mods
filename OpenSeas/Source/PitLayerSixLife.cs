// LAYER SIX'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). Four
// creatures join the sixth layer, one to each of its seasons, and each one does a thing of its own. Every 250 ticks on a
// cesspit layer, from PitHunt. Kept while the layer is (not saved), like the layers above.
//
//  - THE BLACK DRUM (the bone choir, at night). A deep-bodied barred fish with a beard of barbels, that drums with a
//    muscle against its swim bladder, and down in the bone choir the hum takes the drumming up. When a diver is within
//    six cells, or a hunter within eight is attacking anything, it drums ("THRUM"): every hunter within eight that is
//    attacking (and not mad) breaks off and turns away, lulled by the choir, and every diver within six has a good
//    memory of the song (OS_PitDrumSong, +3, a day; once a day a diver). Once every forty-five seconds or so each.
//  - THE WRECKFISH (the ship graveyard, by day). A heavy grouper of the wrecks with a great underslung jaw, that grew up
//    under flotsam and knows every wreck by heart. A diver within three cells has it lead them: it swims off to the
//    nearest wreck that can still be taken apart (within eighteen cells, not one beside the diver) and hangs over it
//    ("this way"). That wreck, when it is taken apart, gives half as much again (LedBonus, from CompPitSalvage): the
//    wreckfish knows where the good parts are. Once a minute or so each. The first time, a message.
//  - THE COCK-EYED SQUID (the kraken's garden, by day). A strawberry squid studded with lights, one eye huge and yellow
//    and looking up, the other small and looking down. When a hunter within eight of it is attacking a diver within ten,
//    it flashes every light on its body at once ("FLASH"): the hunter, its eyes made for the dark, is stunned for two
//    and a half seconds. Once every forty seconds or so each. The first time, a message.
//  - THE PEA CRAB (the pearl beds, at night). A tiny soft crab that lives inside the giant clams, and comes out at night
//    carrying the seed pearls it has stolen from its host. A diver within a cell and a half has one in three chances of
//    being given one (a sea pearl, OS_SeaPearl): it sets it down at their feet and scuttles off, and the diver has a
//    good memory of it (OS_PitPeaCrabGift, +3, a day). Each crab gives once.
//
// ErrorOnce 81241111 to 81241113 (113 in PitSalvage.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerSixLife
    {
        public const string Drum = "Fish_Pit_BlackDrum", Wreck = "Fish_Pit_Wreckfish", Cockeye = "Fish_Pit_Cockeye", PeaCrab = "Fish_Pit_PeaCrab";
        public const string DrumMemory = "OS_PitDrumSong", PearlMemory = "OS_PitPeaCrabGift", PearlDef = "OS_SeaPearl";
        public const float DrumDiver = 6f, DrumCalm = 8f, LeadReach = 3f, LeadFar = 18f, FlashReach = 8f, FlashVictim = 10f, GiftReach = 1.5f, GiftChance = 0.33f, LedBonusFactor = 1.5f;
        public const int DrumRest = 2700, LeadRest = 3600, FlashRest = 2400, FlashStun = 150, GiftRest = 1500, SongRest = 60000;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> sang = new Dictionary<int, int>();       // diver id -> tick the drum's song last counted
        static readonly HashSet<int> gave = new HashSet<int>();                       // pea crabs that have given their pearl
        static readonly HashSet<int> led = new HashSet<int>();                        // wrecks a wreckfish has led a diver to
        static bool drumTold, leadTold, flashTold, giftTold;
        static Map last;

        static readonly Color Bronze = new Color(0.95f, 0.82f, 0.55f), Rust = new Color(0.95f, 0.7f, 0.45f), Red = new Color(1f, 0.45f, 0.5f), Pearl = new Color(0.95f, 0.93f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); sang.Clear(); gave.Clear(); led.Clear(); drumTold = leadTold = flashTold = giftTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Drum && d != Wreck && d != Cockeye && d != PeaCrab) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || Stunned(f)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Drum) Thrum(f, all, now);
                    else if (d == Wreck) Lead(f, all, now);
                    else if (d == Cockeye) Flash(f, all, now);
                    else Gift(f, all, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer six's new life (" + d + "): " + e, 81241111); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
        }

        static bool Stunned(Pawn p)
        {
            return p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned;
        }

        // a hunter: a wild predator that is not a leviathan
        static bool Hunter(FishPawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Faction == null && f.RaceProps.predator && PitLeviathan.Of(f) == null;
        }

        static bool Attacking(Pawn p)
        {
            return p.CurJobDef == JobDefOf.AttackMelee && p.CurJob != null && p.CurJob.targetA.Thing != null;
        }

        static Pawn DiverNear(IReadOnlyList<Pawn> all, IntVec3 at, float r)
        {
            for (int i = 0; i < all.Count; i++) if (Diver(all[i]) && all[i].Position.InHorDistOf(at, r)) return all[i];
            return null;
        }

        static void TurnAway(Pawn f, IntVec3 from, int far)
        {
            if (f.jobs == null || f.InMentalState) return;
            IntVec3 d = f.Position - from;
            if (d.x == 0 && d.z == 0) d = new IntVec3(Rand.Bool ? 1 : -1, 0, Rand.Bool ? 1 : -1);
            IntVec3 away = f.Position + new IntVec3(Math.Sign(d.x) * far, 0, Math.Sign(d.z) * far);
            if (away.InBounds(f.Map) && away.Standable(f.Map) && f.CanReach(away, PathEndMode.OnCell, Danger.Deadly))
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, away), JobCondition.InterruptForced);
        }

        static void Remember(Pawn diver, string def)
        {
            ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(def);
            if (memory != null && diver.needs != null && diver.needs.mood != null) diver.needs.mood.thoughts.memories.TryGainMemory(memory);
        }

        // ---- the black drum: it drums, the choir hums along, and the hunters near it lose the will to bite
        static void Thrum(FishPawn k, IReadOnlyList<Pawn> all, int now)
        {
            Pawn diver = DiverNear(all, k.Position, DrumDiver);
            List<FishPawn> calm = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn h = all[i] as FishPawn;
                if (h == null || h == k || !Hunter(h) || h.InMentalState || !Attacking(h) || !h.Position.InHorDistOf(k.Position, DrumCalm)) continue;
                if (calm == null) calm = new List<FishPawn>();
                calm.Add(h);
            }
            if (diver == null && calm == null) return;
            rest[k.thingIDNumber] = now + DrumRest + Rand.Range(-300, 300);
            Map map = k.Map;
            MoteMaker.ThrowText(k.DrawPos, map, "THRUM", Bronze, 3f);
            if (calm != null)
                for (int i = 0; i < calm.Count; i++)
                {
                    calm[i].jobs.EndCurrentJob(JobCondition.InterruptForced);
                    TurnAway(calm[i], k.Position, 5);
                    MoteMaker.ThrowText(calm[i].DrawPos, map, "lulled", Bronze, 2.5f);
                }
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !p.Position.InHorDistOf(k.Position, DrumDiver)) continue;
                int t;
                if (sang.TryGetValue(p.thingIDNumber, out t) && now - t < SongRest) continue;
                sang[p.thingIDNumber] = now;
                Remember(p, DrumMemory);
            }
            if (!drumTold)
            {
                drumTold = true;
                Messages.Message("A black drum in the bone choir drummed, a deep thrum like a heart against a door, and the hum of the bone choir took it up" + (calm != null ? ": the " + calm[0].LabelShort + " that was attacking nearby broke off and drifted away, lulled." : ", and every diver near it felt it in their chest.") + " Where one drums, the hunters lose the will to bite.",
                    new LookTargets(k), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- the wreckfish: it leads a diver to the wreck with the good parts in it
        static void Lead(FishPawn w, IReadOnlyList<Pawn> all, int now)
        {
            Pawn diver = DiverNear(all, w.Position, LeadReach);
            if (diver == null) return;
            Map map = w.Map;
            Thing best = null; float bd = 1e9f;
            foreach (Thing t in GenRadial.RadialDistinctThingsAround(w.Position, map, LeadFar, true))
            {
                if (t.def.category != ThingCategory.Building || led.Contains(t.thingIDNumber) || t.TryGetComp<CompPitSalvage>() == null) continue;
                if (t.Position.InHorDistOf(diver.Position, 3f)) continue;
                float dd = (t.Position - w.Position).LengthHorizontalSquared;
                if (dd < bd) { best = t; bd = dd; }
            }
            rest[w.thingIDNumber] = now + LeadRest + Rand.Range(-400, 400);
            if (best == null) return;
            IntVec3 to = IntVec3.Invalid;
            foreach (IntVec3 c in GenAdj.CellsAdjacent8Way(best))
                if (c.InBounds(map) && c.Standable(map) && w.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) { to = c; break; }
            if (!to.IsValid) return;
            led.Add(best.thingIDNumber);
            if (w.jobs != null && !w.InMentalState) w.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced);
            MoteMaker.ThrowText(w.DrawPos, map, "this way", Rust, 3f);
            MoteMaker.ThrowText(best.DrawPos, map, "here", Rust, 5f);
            FleckMaker.ThrowLightningGlow(best.DrawPos, map, 1.5f);
            if (!leadTold)
            {
                leadTold = true;
                Messages.Message("A wreckfish in the ship graveyard turned when " + diver.LabelShort + " came near it, and swam off slowly to the " + best.LabelShort + ", and hung over it, looking back. It grew up under the wrecks and knows where the good parts are: taken apart, that one gives half as much again.",
                    new LookTargets(best), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // a wreck a wreckfish led a diver to gives half as much again when it is taken apart (CompPitSalvage)
        public static float LedBonus(Thing t)
        {
            if (t == null || !led.Contains(t.thingIDNumber)) return 1f;
            led.Remove(t.thingIDNumber);
            return LedBonusFactor;
        }

        // ---- the cock-eyed squid: every light at once in the face of a hunter going for a diver
        static void Flash(FishPawn s, IReadOnlyList<Pawn> all, int now)
        {
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn h = all[i] as FishPawn;
                if (h == null || !Hunter(h) || Stunned(h) || !Attacking(h) || !h.Position.InHorDistOf(s.Position, FlashReach)) continue;
                Pawn victim = h.CurJob.targetA.Thing as Pawn;
                if (!Diver(victim) || !victim.Position.InHorDistOf(s.Position, FlashVictim)) continue;
                rest[s.thingIDNumber] = now + FlashRest + Rand.Range(-300, 300);
                Map map = s.Map;
                MoteMaker.ThrowText(s.DrawPos, map, "FLASH", Red, 3f);
                FleckMaker.ThrowLightningGlow(s.DrawPos, map, 3f);
                if (h.stances != null && h.stances.stunner != null) h.stances.stunner.StunFor(FlashStun, s, false, true, false);
                if (!flashTold)
                {
                    flashTold = true;
                    Messages.Message("A cock-eyed squid in the kraken's garden lit every light on its body at once in the face of the " + h.LabelShort + " that was going for " + victim.LabelShort + ", and the hunter, its eyes made for the dark, reeled away blind. It keeps its big eye on the water above, and sees what is coming.",
                        new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the pea crab: out of the clam at night with a seed pearl it stole, and it sets it down at a diver's feet
        static void Gift(FishPawn c, IReadOnlyList<Pawn> all, int now)
        {
            if (gave.Contains(c.thingIDNumber)) return;
            Pawn diver = DiverNear(all, c.Position, GiftReach);
            if (diver == null) return;
            rest[c.thingIDNumber] = now + GiftRest;
            if (!Rand.Chance(GiftChance)) return;
            ThingDef pearl = DefDatabase<ThingDef>.GetNamedSilentFail(PearlDef);
            if (pearl == null) return;
            gave.Add(c.thingIDNumber);
            Map map = c.Map;
            GenPlace.TryPlaceThing(ThingMaker.MakeThing(pearl), diver.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(c.DrawPos, map, "a pearl", Pearl, 3f);
            TurnAway(c, diver.Position, 3);
            Remember(diver, PearlMemory);
            if (!giftTold)
            {
                giftTold = true;
                Messages.Message("A pea crab no bigger than a thumbnail came out of a giant clam in the pearl beds with a seed pearl held in both claws, and set it down at " + diver.LabelShort + "'s feet, and scuttled back. It stole it from the clam it lives in. Each one gives only once.",
                    new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
