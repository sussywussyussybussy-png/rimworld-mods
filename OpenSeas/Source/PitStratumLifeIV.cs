// THE STRATUM'S NEW LIFE, IV (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs, II and III for the first twelve).
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE SHANTY MIDSHIPMAN (the drowned boatyard, by day): a plainfin midshipman, a toadfish with rows of little lights
//    down its belly like the brass buttons of a midshipman's coat, that sits under the slips and hums, one long low
//    note for hours, the way a gang hauling a boat up the slip sings to keep time. Divers within five cells keep time
//    to it: for an hour their hands work together (OS_PitShanty, manipulation +10%), "*heave away, haul away*". Once
//    every twenty-five seconds or so, all of those near at once; not twice to the same diver within forty. The first
//    time, a message.
//  - THE ROSE SHRIMP (the salt cathedral, by day): a cloud of little rose-pink shrimp that lives in water too salt for
//    anything else. A diver within three cells who has an infected wound is gone over by them, and the salt and the
//    picking clean it: the infection -0.04, "*picked clean*". Once every fifteen seconds or so each. The first time, a
//    message.
//  - THE WHEEL OCTOPUS (the drowned pottery, at night): an octopus the colour of wet red clay, streaked with slip, that
//    sits at the kick wheels and throws little pots with four arms while it turns the wheel with the others. A diver
//    within four cells who watches learns a little of the turn (Artistic +150 experience), "*it shows them the turn*".
//    Once every twenty seconds or so; not twice to the same diver within forty. The first time, a message.
//  - THE SHAGREEN DOGFISH (the drowned smithy, at night): a little spotted catshark whose skin is as rough as a file,
//    the shagreen the smiths used to finish a hilt. It comes nosing along whatever a diver holds and rubs on it, and a
//    worn blade comes away keener: the diver's weapon gets back 3% of its hit points, "*rasp, rasp*". Once every
//    twenty seconds or so; not twice to the same diver within forty. The first time, a message.
//
// ErrorOnce 81241148 (81241149 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeIV
    {
        public const string Midshipman = "Fish_Pit_ShantyMidshipman", Shrimp = "Fish_Pit_RoseShrimp", Octopus = "Fish_Pit_WheelOctopus", Dogfish = "Fish_Pit_ShagreenDogfish";
        public const string ShantyDef = "OS_PitShanty", InfectionDef = "WoundInfection";
        public const float HumReach = 5f, PickReach = 3f, Cleaned = 0.04f, TurnReach = 4f, TurnXp = 150f, RaspReach = 3f, Rasp = 0.03f;
        public const int HumRest = 1500, PickRest = 900, TurnRest = 1200, RaspRest = 1200, PerDiver = 2400;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool humTold, pickTold, turnTold, raspTold;
        static Map last;

        static readonly Color Brass = new Color(1f, 0.88f, 0.55f), Rose = new Color(1f, 0.7f, 0.72f), Clay = new Color(0.95f, 0.65f, 0.5f), Steel = new Color(0.8f, 0.85f, 0.9f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); humTold = pickTold = turnTold = raspTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Midshipman && d != Shrimp && d != Octopus && d != Dogfish) continue;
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
                    if (d == Midshipman) Hum(f, divers, now);
                    else if (d == Shrimp) Pick(f, divers, now);
                    else if (d == Octopus) Turn(f, divers, now);
                    else Hone(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, IV (" + d + "): " + e, 81241148); }
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike && p.health != null;
        }

        static bool Recently(Pawn p, int kind, int now)
        {
            int at;
            return helped.TryGetValue(p.thingIDNumber * 8 + kind, out at) && now - at < PerDiver;
        }
        static void Served(Pawn p, int kind, int now) { helped[p.thingIDNumber * 8 + kind] = now; }

        // ---- the shanty midshipman: those near keep time to its hum
        static void Hum(FishPawn m, List<Pawn> divers, int now)
        {
            HediffDef shanty = DefDatabase<HediffDef>.GetNamedSilentFail(ShantyDef);
            if (shanty == null) return;
            Pawn first = null;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(m.Position, HumReach) || Recently(p, 1, now)) continue;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(shanty);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(shanty);
                Served(p, 1, now);
                if (first == null) first = p;
            }
            if (first == null) { rest[m.thingIDNumber] = now + 250; return; }
            rest[m.thingIDNumber] = now + HumRest + Rand.Range(-250, 250);
            MoteMaker.ThrowText(m.DrawPos, m.Map, "*heave away, haul away*", Brass, 3f);
            if (!humTold)
            {
                humTold = true;
                Messages.Message("Under the drowned slipway a midshipman fish, a toadfish with rows of little lights down its belly like a coat's brass buttons, is humming: one long low note, on and on, the way a gang hauling a boat up the slip sings to keep time. " + first.LabelShort + " finds their hands keeping time to it, and working together better for it.",
                    new LookTargets(first), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- the brine shrimp: an infected wound picked clean
        static void Pick(FishPawn s, List<Pawn> divers, int now)
        {
            HediffDef inf = DefDatabase<HediffDef>.GetNamedSilentFail(InfectionDef);
            if (inf == null) return;
            bool any = false;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(s.Position, PickReach)) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(inf);
                if (h == null || h.Severity <= 0f) continue;
                h.Severity = Mathf.Max(0.001f, h.Severity - Cleaned);
                any = true;
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*picked clean*", Rose, 3f);
                if (!pickTold)
                {
                    pickTold = true;
                    Messages.Message("In the salt cathedral a cloud of little rose-pink shrimp, the only thing that lives in water so salt, found the infected wound on " + p.LabelShort + " and went over it, and between the salt and the picking it is cleaner than it was.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            rest[s.thingIDNumber] = now + (any ? PickRest : PickRest / 3) + Rand.Range(-150, 150);
        }

        // ---- the wheel octopus: a diver who watches learns the turn
        static void Turn(FishPawn o, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.skills == null || !p.Position.InHorDistOf(o.Position, TurnReach) || Recently(p, 3, now)) continue;
                SkillRecord art = p.skills.GetSkill(SkillDefOf.Artistic);
                if (art == null || art.TotallyDisabled) continue;
                art.Learn(TurnXp, false);
                Served(p, 3, now);
                rest[o.thingIDNumber] = now + TurnRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*it shows them the turn*", Clay, 3f);
                if (!turnTold)
                {
                    turnTold = true;
                    Messages.Message("At a kick wheel in the drowned pottery an octopus the colour of wet clay is throwing a little pot with four arms and turning the wheel with the others, and " + p.LabelShort + " watched how it drew the wall up, and learned something of the turn.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[o.thingIDNumber] = now + 250;
        }

        // ---- the shagreen dogfish: a worn blade rubbed keener on its skin
        static void Hone(FishPawn g, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.equipment == null || !p.Position.InHorDistOf(g.Position, RaspReach) || Recently(p, 4, now)) continue;
                ThingWithComps w = p.equipment.Primary;
                if (w == null || !w.def.useHitPoints || w.HitPoints >= w.MaxHitPoints) continue;
                w.HitPoints = Mathf.Min(w.MaxHitPoints, w.HitPoints + Mathf.Max(1, Mathf.RoundToInt(w.MaxHitPoints * Rasp)));
                Served(p, 4, now);
                rest[g.thingIDNumber] = now + RaspRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*rasp, rasp*", Steel, 3f);
                if (!raspTold)
                {
                    raspTold = true;
                    Messages.Message("In the drowned smithy a little spotted dogfish came nosing along " + p.LabelShort + "'s " + w.LabelNoCount + " and rubbed itself on it, and its skin is as rough as a file, the shagreen smiths finished hilts with: the " + w.LabelNoCount + " came away a little keener.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            rest[g.thingIDNumber] = now + 250;
        }
    }
}
