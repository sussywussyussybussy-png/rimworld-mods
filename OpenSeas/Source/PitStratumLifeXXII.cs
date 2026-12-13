// THE STRATUM'S NEW LIFE, XXII (sea-life variety round, 13 Dec). One creature more by night for four places that had
// three by night (see PitStratumLife.cs, II to XXI, for the first eighty-four), each with a use of its own to a diver.
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE VENT SHRIMP (the brine vents, by night): a pale pink-white shrimp in swarms on the chimneys, with no eyes on
//    stalks but a wide pale-orange patch on its back that sees the vents' heat as light. A diver within five cells
//    watches where the swarm crowds, on the chimneys where the rock is freshest and the ore runs near (Mining
//    +ShrimpXp), "*it sees the heat*". Once a quarter of a day to each diver. The first time, a message.
//  - THE BIGFIN SQUID (the pressing dark, by night): a small red mantle with two great fins like ears, and arms that go
//    out straight and then bend down at the elbow and trail far below in threads, further than the lamp reaches. Seen
//    a handful of times ever. A diver within five cells sees it (OS_PitThought_BigfinSquid, +3, a day), "*elbows*".
//    Once a day to each diver. The first time, a message.
//  - THE SUPERGIANT AMPHIPOD (the unbottom, by night): a scavenging sandhopper as long as a forearm, pale, curled, that
//    comes to whatever has fallen and strips it. Where it goes, the floor is picked clean: up to AmphipodClean filth
//    within AmphipodReach cells is eaten, "*picked clean*". The first time, a message.
//  - THE GLOWING SUCKER OCTOPUS (the kraken's garden, by night): a little red-violet jelly of an octopus with a web
//    between its arms, where every sucker has turned into a blue-green light. A diver within five cells watches it
//    open its hand of lights (joy +SuckerJoy), "*a hand of lights*". Once a quarter of a day to each diver. The first
//    time, a message.
//
// ErrorOnce 81241249 (81241250 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeXXII
    {
        public const string Shrimp = "Fish_Pit_VentShrimp", Bigfin = "Fish_Pit_BigfinSquid", Amphipod = "Fish_Pit_GiantAmphipod", Sucker = "Fish_Pit_SuckerOctopus";
        public const string BigfinThought = "OS_PitThought_BigfinSquid";
        public const float Reach = 5f, AmphipodReach = 3f, SuckerJoy = 0.12f, ShrimpXp = 200f;
        public const int AmphipodClean = 4;
        public const int PerQuarter = 15000, PerDay = 60000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool shrimpTold, bigfinTold, amphipodTold, suckerTold;
        static Map last;

        static readonly Color Ember = new Color(1f, 0.7f, 0.45f), Red = new Color(0.95f, 0.5f, 0.45f), Pale = new Color(0.95f, 0.88f, 0.85f), Glow = new Color(0.5f, 1f, 0.85f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); shrimpTold = bigfinTold = amphipodTold = suckerTold = false; last = map; }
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
                    if (d == Shrimp) Taught(f, divers, now, 2, SkillDefOf.Mining, ShrimpXp, "*it sees the heat*", Ember, ref shrimpTold, "On the black chimneys of the vents by {0} the shrimp were packed so thick the rock moved: pale pink-white shrimp with no eyes on stalks at all, but on each back a wide pale-orange patch, and every patch turned to the vent. They see its heat as light. They crowd where the mineral is freshest and the rock thinnest, and {0} has been marking where, and where the ore must run under it.");
                    else if (d == Bigfin) Bigfins(f, divers, now);
                    else if (d == Amphipod) Clean(f, now);
                    else Hand(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, XXII (" + d + "): " + e, 81241249); }
            }
        }

        static bool Mine(string d) { return d == Shrimp || d == Bigfin || d == Amphipod || d == Sucker; }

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

        static void Told(ref bool told, string text, Pawn p)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the vent shrimp: something learnt
        static void Taught(FishPawn f, List<Pawn> divers, int now, int kind, SkillDef skill, float xp, string mote, Color col, ref bool told, string text)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, kind, now, PerQuarter) || p.skills == null) continue;
                SkillRecord sk = p.skills.GetSkill(skill);
                if (sk == null || sk.TotallyDisabled) continue;
                sk.Learn(xp, true);
                Served(p, kind, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
                Told(ref told, string.Format(text, p.LabelShort), p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the bigfin squid: elbows
        static void Bigfins(FishPawn f, List<Pawn> divers, int now)
        {
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BigfinThought);
            if (t == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 4, now, PerDay)) continue;
                if (p.needs == null || p.needs.mood == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(t);
                Served(p, 4, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*elbows*", Red, 3f);
                Told(ref bigfinTold, "Something hung in the pressing dark at the edge of " + p.LabelShort + "'s lamp: a small red squid with two great round fins at its end like ears, and its arms held straight out from it and then bent down sharp at the elbow, all of them, and going on down below in threads, further than the light. A bigfin squid. It has been seen a handful of times, ever. It did not move while " + p.LabelShort + " watched, and then it was not there.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the supergiant amphipod: picked clean
        static void Clean(FishPawn f, int now)
        {
            Map map = f.Map;
            List<Thing> eaten = null;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(f.Position, AmphipodReach, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    if (!(here[i] is Filth)) continue;
                    if (eaten == null) eaten = new List<Thing>();
                    eaten.Add(here[i]);
                    if (eaten.Count >= AmphipodClean) break;
                }
                if (eaten != null && eaten.Count >= AmphipodClean) break;
            }
            if (eaten == null) { rest[f.thingIDNumber] = now + Idle * 4; return; }
            for (int i = 0; i < eaten.Count; i++) if (!eaten[i].Destroyed) eaten[i].Destroy(DestroyMode.Vanish);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, map, "*picked clean*", Pale, 3f);
            if (amphipodTold) return;
            amphipodTold = true;
            Messages.Message("A pale thing as long as a forearm came curling across the unbottom's floor, a sandhopper the size of a cat, all plates and legs: a supergiant amphipod, come to what had fallen. Where it went the floor was picked clean. They come to anything down here that stops moving, and they leave nothing.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---- the glowing sucker octopus: a hand of lights
        static void Hand(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 1, now, PerQuarter)) continue;
                if (p.needs == null || p.needs.joy == null) continue;
                p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + SuckerJoy);
                Served(p, 1, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*a hand of lights*", Glow, 3f);
                Told(ref suckerTold, "Among the kraken's garden's great tentacles a little octopus no bigger than a hand drifted down in front of " + p.LabelShort + ", red-violet and soft as jelly, with two fins like ears and a web between its arms; and then it opened, and every sucker on every arm was a blue-green light. It hung there open like a hand of lights, and " + p.LabelShort + " held still until it closed and went.", p);
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }
    }
}
