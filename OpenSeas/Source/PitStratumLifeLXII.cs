// THE STRATUM'S NEW LIFE, LXII (sea-life variety round, 14 Dec). A fifth creature by day for four more places that had
// only eight, the drowned smithy, the drowned brewery, the drowned ropewalk and the drowned apiary, each with a use of its
// own to a diver, the same way as LI to LXI (PitStratumLifeLI.cs ... PitStratumLifeLXI.cs). Every 250 ticks on a cesspit
// layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE RASP FILEFISH (the drowned smithy, by day): a deep flat filefish of dull steel crosshatched all over like a
//    farrier's rasp, its tail stalk brown and grained like the rasp's handle with a brass ferrule; when a diver whose
//    weapon is worn comes within five cells it rubs itself along the edge until it is true again (the weapon gets back
//    RaspShare of its full strength), "*rasp rasp*". Once a quarter of a day to each diver. The first time, a message.
//  - THE HOP PIPEFISH (the drowned brewery, by day): a long thin pipefish clad in pale green bracts like a hop cone; when
//    a tired diver comes within five cells it drifts round their head and the smell of hops makes them drowsy and calm,
//    and they rest a little on their feet (rest need HopRest more), "*yawn*". Once a quarter of a day to each diver. The
//    first time, a message.
//  - THE SPINNER'S GUNNEL (the drowned ropewalk, by day): a long eel-like gunnel of hemp tan laid in spiral strands like
//    rope, its tail frayed like a rope's end; when a diver comes within five cells it swims backwards down the walk
//    spinning loose hemp off the hanks into a yarn and leaves the hank of it at their feet (Cloth, YarnCloth), "*spun*".
//    Once a quarter of a day to each diver. The first time, a message.
//  - THE HONEYCOMB MORAY (the drowned apiary, by day): a moray of honey gold netted all over in dark hexagons like comb;
//    when a diver comes within five cells it coils once round them, warm as a hive in summer (hypothermia eases by
//    CombWarm; otherwise comfort CombComfort more), "*hum*". Once a quarter of a day to each diver. The first time, a
//    message.
//
// ErrorOnce 81241619 (81241620 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeLXII
    {
        public const string Filefish = "Fish_Pit_RaspFilefish", Pipefish = "Fish_Pit_HopPipefish", Gunnel = "Fish_Pit_SpinnersGunnel", Moray = "Fish_Pit_HoneycombMoray";
        public const float Reach = 5f, RaspShare = 0.3f, HopRest = 0.15f, CombWarm = 0.12f, CombComfort = 0.2f;
        public const int YarnCloth = 6;
        public const int PerQuarter = 15000, FishRest = 2500, Idle = 250;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool raspTold, hopTold, yarnTold, combTold;
        static Map last;

        static readonly Color Steel = new Color(0.75f, 0.78f, 0.82f), Hop = new Color(0.65f, 0.85f, 0.45f), Hemp = new Color(0.85f, 0.75f, 0.5f), Honey = new Color(0.95f, 0.72f, 0.2f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); raspTold = hopTold = yarnTold = combTold = false; last = map; }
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
                    if (d == Filefish) Rasp(f, divers, now, 1);
                    else if (d == Pipefish) Hops(f, divers, now, 2);
                    else if (d == Gunnel) Yarn(f, divers, now, 3);
                    else if (d == Moray) Comb(f, divers, now, 4);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, LXII (" + d + "): " + e, 81241619); }
            }
        }

        static bool Mine(string d) { return d == Filefish || d == Pipefish || d == Gunnel || d == Moray; }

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

        static void Told(ref bool told, string text, Thing at)
        {
            if (told) return;
            told = true;
            Messages.Message(text, new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Acted(FishPawn f, Pawn p, int kind, int now, string mote, Color col)
        {
            Served(p, kind, now);
            rest[f.thingIDNumber] = now + FishRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(f.DrawPos, f.Map, mote, col, 3f);
        }

        static Pawn Near(FishPawn f, List<Pawn> divers, int kind, int now, Predicate<Pawn> wants)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (Diver(p) && p.Position.InHorDistOf(f.Position, Reach) && !Recently(p, kind, now, PerQuarter) && (wants == null || wants(p))) return p;
            }
            return null;
        }

        // ---- the filefish: a worn weapon trued
        static ThingWithComps Worn(Pawn p)
        {
            if (p.equipment == null || p.equipment.Primary == null) return null;
            ThingWithComps w = p.equipment.Primary;
            return w.def.useHitPoints && w.HitPoints < w.MaxHitPoints ? w : null;
        }

        static void Rasp(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return Worn(q) != null; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            ThingWithComps w = Worn(p);
            w.HitPoints = Mathf.Min(w.MaxHitPoints, w.HitPoints + Mathf.CeilToInt(w.MaxHitPoints * RaspShare));
            Acted(f, p, kind, now, "*rasp rasp*", Steel);
            Told(ref raspTold, "A deep, flat filefish of dull steel, crosshatched all over like a farrier's rasp, with a tail stalk like the rasp's wooden handle, came off the drowned smithy's anvil to " + p.LabelShort + " and rubbed itself, slowly, up and down the worn edge of their " + w.LabelNoCount + ", the way the smith would have, until it was true again. Then it went back to the anvil.", p);
        }

        // ---- the pipefish: a tired diver rests
        static void Hops(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return q.needs != null && q.needs.rest != null && q.needs.rest.CurLevel < 0.8f; });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            p.needs.rest.CurLevel = Mathf.Min(1f, p.needs.rest.CurLevel + HopRest);
            Acted(f, p, kind, now, "*yawn*", Hop);
            Told(ref hopTold, "A long thin pipefish clad all over in pale green bracts like a hop cone drifted up out of the drowned brewery's hop loft and round and round " + p.LabelShort + "'s head, and the smell of the hops came through their mask, drowsy and green, and they stood quite still with their eyes half shut for a while and rested on their feet. They feel better for it.", p);
        }

        // ---- the gunnel: a hank of yarn
        static void Yarn(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            ThingDef cloth = ThingDefOf.Cloth;
            Pawn p = cloth != null ? Near(f, divers, kind, now, null) : null;
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Thing t = ThingMaker.MakeThing(cloth);
            t.stackCount = YarnCloth;
            GenPlace.TryPlaceThing(t, p.Position, p.Map, ThingPlaceMode.Near);
            Acted(f, p, kind, now, "*spun*", Hemp);
            Told(ref yarnTold, "A long gunnel of hemp tan, laid in spiral strands like rope and frayed at the tail like a rope's end, took a mouthful of loose hemp off a hank in the drowned ropewalk and swam backwards away down the long walk with it, twisting as it went, spinning, the way the spinners walked backwards from the wheel; and came back with a hank of good yarn and left it at " + p.LabelShort + "'s feet.", p);
        }

        // ---- the moray: warm as a hive
        static void Comb(FishPawn f, List<Pawn> divers, int now, int kind)
        {
            Pawn p = Near(f, divers, kind, now, delegate(Pawn q) { return Cold(q) != null || (q.needs != null && q.needs.comfort != null && q.needs.comfort.CurLevel < 0.8f); });
            if (p == null) { rest[f.thingIDNumber] = now + Idle; return; }
            Hediff cold = Cold(p);
            if (cold != null) cold.Severity = Mathf.Max(0f, cold.Severity - CombWarm);
            else p.needs.comfort.CurLevel = Mathf.Min(1f, p.needs.comfort.CurLevel + CombComfort);
            Acted(f, p, kind, now, "*hum*", Honey);
            Told(ref combTold, "A honeycomb moray, gold netted all over in dark hexagons like comb, came out from under the bee benches of the drowned apiary and coiled once, loosely, round " + p.LabelShort + ", and it was warm, warm as a hive in summer, and through its side they could feel a hum like a hive's. It stayed until they had stopped shivering.", p);
        }

        static Hediff Cold(Pawn p)
        {
            return p.health != null && p.health.hediffSet != null ? p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia) : null;
        }
    }
}
