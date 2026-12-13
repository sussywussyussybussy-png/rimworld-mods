// THE STRATUM'S NEW LIFE, VI (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to V, for the first twenty). Every 250
// ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BELL SPIDER (the field of bells, at night): a diving bell spider, the one spider that lives under water, in a
//    silver bubble of air it spins a web round and carries down to fill, strung up inside a fallen bell. A diver within
//    four cells puts their face in the bubble and takes a breath of real air (rest +0.12), "*a breath of air*". Once a
//    quarter of a day to each diver. The first time, a message.
//  - THE ORCHARD ARCHERFISH (the egg orchard, by day): an archerfish that spits jets of water up into the egg trees and
//    knocks the ripe eggs down to eat. One within five cells of a diver now and then shoots one down at their feet
//    (one pit egg, OS_PitEggs), "*pft*". Once a quarter of a day to each diver; the fish rests an hour after. The first
//    time, a message.
//  - THE WARD LEECH (the drowned cottage hospital, at night): a medicinal leech, olive with rust-red stripes, from the
//    dispensary's leech jar, put to the bruises the hospital's doctors put leeches to. A diver within four cells who has
//    bruises (Bruise injuries) has up to three of them eased (healed by 4 each), "*it draws the bruise*". Once a quarter
//    of a day to each diver. The first time, a message.
//  - THE HONEYGUIDE GOBY (the drowned apiary, by day): a goby that calls a diver after it, chattering, and leads them to
//    a comb, and waits for its share of the wax. One within five cells of a diver now and then leads them to some lime
//    honey (OS_PitLimeHoney, two, at their feet), "*chatter, chatter*". Once half a day to each diver; the goby rests
//    an hour after. The first time, a message.
//
// ErrorOnce 81241167 (81241168 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeVI
    {
        public const string Spider = "Fish_Pit_BellSpider", Archer = "Fish_Pit_OrchardArcher", Leech = "Fish_Pit_WardLeech", Goby = "Fish_Pit_HoneyguideGoby";
        public const float AirReach = 4f, AirRest = 0.12f, ArcherReach = 5f, LeechReach = 4f, LeechHeal = 4f, GobyReach = 5f;
        public const int LeechMost = 3, HoneyCount = 2;
        public const int PerQuarter = 15000, PerHalf = 30000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool airTold, archerTold, leechTold, gobyTold;
        static Map last;

        static readonly Color Silver = new Color(0.8f, 0.9f, 1f), Spit = new Color(0.6f, 0.85f, 1f), Draw = new Color(0.85f, 0.45f, 0.4f), Honey = new Color(1f, 0.85f, 0.4f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); airTold = archerTold = leechTold = gobyTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (!Mine(f.Fish.defName)) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            List<Pawn> divers = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead || f.Downed || (f.stances != null && f.stances.stunner != null && f.stances.stunner.Stunned)) continue;
                string d = f.Fish.defName;
                try
                {
                    int at;
                    if (rest.TryGetValue(f.thingIDNumber, out at) && now < at) continue;
                    if (d == Spider) Air(f, divers, now);
                    else if (d == Archer) Shoot(f, divers, now);
                    else if (d == Leech) Bruises(f, divers, now);
                    else Guide(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, VI (" + d + "): " + e, 81241167); }
            }
        }

        static bool Mine(string d) { return d == Spider || d == Archer || d == Leech || d == Goby; }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now, int within)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < within;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        static void Drop(ThingDef def, int count, Pawn p)
        {
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Mathf.Min(count, def.stackLimit);
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
        }

        // ---- the bell spider: a breath of real air out of its bubble
        static void Air(FishPawn s, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.needs == null || p.needs.rest == null || !p.Position.InHorDistOf(s.Position, AirReach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs.rest.CurLevel > 0.95f) continue;
                p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + AirRest);
                Served(p, 1, now);
                rest[s.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*a breath of air*", Silver, 3f);
                if (!airTold)
                {
                    airTold = true;
                    Messages.Message("Inside a fallen bell on the field of bells a spider has strung a web round a bubble of air, silver as mercury, and keeps it full, carrying air down to it a bead at a time on its hairs. " + p.LabelShort + " put " + p.Possessive() + " face in it and took a breath of real air, and felt the better for it.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[s.thingIDNumber] = now + Idle;
        }

        // ---- the orchard archerfish: it shoots a ripe egg down at a diver's feet
        static void Shoot(FishPawn a, List<Pawn> divers, int now)
        {
            ThingDef eggs = DefDatabase<ThingDef>.GetNamedSilentFail(PitLandmarks.Eggs);
            if (eggs == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(a.Position, ArcherReach) || Recently(p, 2, now, PerQuarter)) continue;
                if (!Rand.Chance(0.25f)) break;
                Drop(eggs, 1, p);
                Served(p, 2, now);
                rest[a.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(a.DrawPos, a.Map, "*pft*", Spit, 3f);
                if (!archerTold)
                {
                    archerTold = true;
                    Messages.Message("An archerfish in the egg orchard spat a jet of water straight up into a tree, pft, and a ripe egg came down at " + p.LabelShort + "'s feet. It meant it for itself, but it can always shoot another.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[a.thingIDNumber] = now + Idle;
        }

        // ---- the ward leech: up to three bruises eased
        static void Bruises(FishPawn l, List<Pawn> divers, int now)
        {
            HediffDef bruise = DefDatabase<HediffDef>.GetNamedSilentFail("Bruise");
            if (bruise == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(l.Position, LeechReach) || Recently(p, 3, now, PerQuarter)) continue;
                var hurts = new List<Hediff_Injury>();
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int k = 0; k < hs.Count; k++)
                {
                    Hediff_Injury inj = hs[k] as Hediff_Injury;
                    if (inj != null && inj.def == bruise && !inj.IsPermanent()) hurts.Add(inj);
                }
                if (hurts.Count == 0) continue;
                hurts.Sort(delegate(Hediff_Injury x, Hediff_Injury y) { return y.Severity.CompareTo(x.Severity); });
                int eased = 0;
                for (int k = 0; k < hurts.Count && eased < LeechMost; k++) { hurts[k].Heal(LeechHeal); eased++; }
                Served(p, 3, now);
                rest[l.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*it draws the bruise*", Draw, 3f);
                if (!leechTold)
                {
                    leechTold = true;
                    Messages.Message("A leech, olive with rust-red stripes, out of the drowned hospital's leech jar, came to " + p.LabelShort + " in the dark ward and put itself to " + (eased == 1 ? "a bruise" : "the worst of " + p.Possessive() + " bruises") + ", as the doctors there used to, and drew " + (eased == 1 ? "it" : "them") + ". It hardly hurt.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[l.thingIDNumber] = now + Idle;
        }

        // ---- the honeyguide goby: it leads a diver to a comb
        static void Guide(FishPawn g, List<Pawn> divers, int now)
        {
            ThingDef honey = DefDatabase<ThingDef>.GetNamedSilentFail(PitApiary.HoneyDef);
            if (honey == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(g.Position, GobyReach) || Recently(p, 4, now, PerHalf)) continue;
                if (!Rand.Chance(0.25f)) break;
                Drop(honey, HoneyCount, p);
                Served(p, 4, now);
                rest[g.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(g.DrawPos, g.Map, "*chatter, chatter*", Honey, 3f);
                if (!gobyTold)
                {
                    gobyTold = true;
                    Messages.Message("A little goby in the drowned apiary came chattering round " + p.LabelShort + " and darted off and back and off again until " + p.LabelShort + " followed it, to a comb in a broken hive, dripping, and waited while the honey was taken, for its share of the wax.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[g.thingIDNumber] = now + Idle;
        }
    }
}
