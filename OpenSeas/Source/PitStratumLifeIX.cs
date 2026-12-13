// THE STRATUM'S NEW LIFE, IX (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II to VIII, for the first thirty-two). Every
// 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE BOTTLE OCTOPUS (the sea's post office, at night): a little octopus that lives in a green glass bottle, the way
//    the coconut octopus lives in a shell, and carries it about the sorting hall. Its bottle has a letter rolled up in
//    it. One within five cells of a diver now and then lets them draw the letter out and read it (a good memory,
//    OS_PitThought_BottleLetter, and recreation +0.05), "*pop*". Once half a day to each diver; the octopus rests an
//    hour after. The first time, a message.
//  - THE STARRY FLOUNDER (the drowned planetarium, by day): a starry flounder, flat on the floor under the dome, dark
//    with white spots and its fins barred orange and black, and the spots, a diver finds, are the dome's stars, the same
//    sky that never was. A diver within five cells who works it out (Intellectual +200 experience) says so, "*Orion,
//    nearly*". Once a quarter of a day to each diver. The first time, a message.
//  - THE LEAF SLUG (the drowned greenhouse, by day): a leaf sea slug, green as a lettuce and shaped like a leaf, that
//    keeps the green of the weed it eats alive in its own skin and lives on the light like a plant. Where it lies the
//    beds grow: every plant within three cells of it grows a little faster (Growth + LeafGrow now and then), "*green*".
//    No diver needed; it rests two hours after. The first time it is seen at it, a message.
//  - THE PUMP CUCUMBER (the drowned fire station, at night): a great sea cucumber, brick red, that draws water in at one
//    end and lets it out at the other in a jet, and lies in the engine bays like a dropped hose. Any fire within eight
//    cells of it is put out, "*fssh*" (the first time, a message); and when there is none, it hoses the floor round it
//    clean of filth within two cells now and then. It rests an hour after either.
//
// ErrorOnce 81241181 (81241182 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeIX
    {
        public const string Bottle = "Fish_Pit_BottleOctopus", Flounder = "Fish_Pit_StarryFlounder", Leaf = "Fish_Pit_LeafSlug", Pump = "Fish_Pit_PumpCucumber";
        public const string LetterThought = "OS_PitThought_BottleLetter";
        public const float Reach = 5f, LetterJoy = 0.05f, StarXp = 200f, LeafReach = 3f, LeafGrow = 0.04f, FireReach = 8f, WashReach = 2f;
        public const int PerQuarter = 15000, PerHalf = 30000, FishRest = 2500, LeafRest = 5000, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool bottleTold, flounderTold, leafTold, pumpTold;
        static Map last;

        static readonly Color Glass = new Color(0.6f, 0.9f, 0.6f), Star = new Color(0.85f, 0.9f, 1f), Green = new Color(0.55f, 0.95f, 0.45f), Spray = new Color(0.7f, 0.85f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); bottleTold = flounderTold = leafTold = pumpTold = false; last = map; }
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
                    if (d == Bottle) Letter(f, divers, now);
                    else if (d == Flounder) Stars(f, divers, now);
                    else if (d == Leaf) Grow(f, divers, now);
                    else Hose(f, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, IX (" + d + "): " + e, 81241181); }
            }
        }

        static bool Mine(string d) { return d == Bottle || d == Flounder || d == Leaf || d == Pump; }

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

        // ---- the bottle octopus: the letter in its bottle
        static void Letter(FishPawn o, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(o.Position, Reach) || Recently(p, 1, now, PerHalf)) continue;
                if (!Rand.Chance(0.3f)) break;
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(LetterThought);
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + LetterJoy);
                Served(p, 1, now);
                rest[o.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(o.DrawPos, o.Map, "*pop*", Glass, 3f);
                if (!bottleTold)
                {
                    bottleTold = true;
                    Messages.Message("A little octopus came along the sorting counter in a green glass bottle, the way a hermit crab goes in a shell, and stopped by " + p.LabelShort + " and came half out and held still. There was a letter rolled up in the bottle behind it. " + p.LabelShort + " drew it out and read it, and put it back, and the octopus went in after it.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[o.thingIDNumber] = now + Idle;
        }

        // ---- the starry flounder: the dome's sky on its back
        static void Stars(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(f.Position, Reach) || Recently(p, 2, now, PerQuarter)) continue;
                if (p.skills != null)
                {
                    SkillRecord s = p.skills.GetSkill(SkillDefOf.Intellectual);
                    if (s != null && !s.TotallyDisabled) s.Learn(StarXp, true);
                }
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(f.DrawPos, f.Map, "*Orion, nearly*", Star, 3f);
                if (!flounderTold)
                {
                    flounderTold = true;
                    Messages.Message("A flounder lay on the floor of the planetarium under the dome, dark with white spots, and " + p.LabelShort + " looked from it to the dome and back for a long time: the spots on its back are the dome's stars, the same sky, every one in its place.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[f.thingIDNumber] = now + Idle;
        }

        // ---- the leaf slug: the beds grow where it lies
        static void Grow(FishPawn s, List<Pawn> divers, int now)
        {
            if (!Rand.Chance(0.3f)) { rest[s.thingIDNumber] = now + Idle; return; }
            int grown = 0;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(s.Position, LeafReach, true))
            {
                if (!c.InBounds(s.Map)) continue;
                Plant pl = c.GetPlant(s.Map);
                if (pl == null || pl.Destroyed || pl.LifeStage == PlantLifeStage.Mature) continue;
                pl.Growth = Mathf.Min(1f, pl.Growth + LeafGrow);
                grown++;
            }
            rest[s.thingIDNumber] = now + LeafRest + Rand.Range(-300, 300);
            if (grown == 0) return;
            s.Map.mapDrawer.MapMeshDirty(s.Position, MapMeshFlagDefOf.Things);
            MoteMaker.ThrowText(s.DrawPos, s.Map, "*green*", Green, 3f);
            if (leafTold) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(s.Position, 10f)) continue;
                leafTold = true;
                Messages.Message("A sea slug as green as a lettuce leaf and shaped like one lay along the edge of a bed in the drowned greenhouse with its wings open to the light, and " + p.LabelShort + " saw that the bed round it was greener than the rest, and taller. It lives on the light, like the plants do, and they seem to like the company.",
                    new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---- the pump cucumber: fires out, the floor washed
        static void Hose(FishPawn c, int now)
        {
            Map map = c.Map;
            List<Thing> fires = map.listerThings.ThingsOfDef(ThingDefOf.Fire);
            List<Thing> near = null;
            for (int i = 0; i < fires.Count; i++)
                if (fires[i] != null && fires[i].Spawned && fires[i].Position.InHorDistOf(c.Position, FireReach)) { if (near == null) near = new List<Thing>(); near.Add(fires[i]); }
            if (near != null)
            {
                for (int i = 0; i < near.Count; i++) if (!near[i].Destroyed) near[i].Destroy(DestroyMode.Vanish);
                rest[c.thingIDNumber] = now + FishRest;
                MoteMaker.ThrowText(c.DrawPos, map, "*fssh*", Spray, 3f);
                if (!pumpTold)
                {
                    pumpTold = true;
                    Messages.Message("A great brick-red sea cucumber lying in an engine bay of the drowned fire station like a dropped hose drew itself in and let go a jet of water at the fire, and the fire went out. It is still a fire station.",
                        new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (!Rand.Chance(0.2f)) { rest[c.thingIDNumber] = now + Idle; return; }
            List<Filth> dirt = new List<Filth>();
            foreach (IntVec3 q in GenRadial.RadialCellsAround(c.Position, WashReach, true))
            {
                if (!q.InBounds(map)) continue;
                List<Thing> here = q.GetThingList(map);
                for (int k = 0; k < here.Count; k++) { Filth fl = here[k] as Filth; if (fl != null) dirt.Add(fl); }
            }
            for (int i = 0; i < dirt.Count; i++) if (!dirt[i].Destroyed) dirt[i].Destroy(DestroyMode.Vanish);
            rest[c.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            if (dirt.Count > 0) MoteMaker.ThrowText(c.DrawPos, map, "*fssh*", Spray, 3f);
        }
    }
}
