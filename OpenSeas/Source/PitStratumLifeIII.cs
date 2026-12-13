// THE STRATUM'S NEW LIFE, III (sea-life variety round, 13 Dec). Four more places of the ninth layer get a fourth
// creature, each with a use of its own to a diver (see PitStratumLife.cs and PitStratumLifeII.cs for the first eight).
// Every 250 ticks on a cesspit layer, from PitHunt. Kept while the layer is (not saved).
//
//  - THE RINK SKATE (the drowned roller rink, by day): a thornback skate, a flat brown diamond of a ray the colour of the
//    rink's maple, with a row of thorns down its tail like the hooks of a laced boot, that glides round the boards in
//    long smooth curves without seeming to move at all. A diver within four cells watches how and goes after it: for an
//    hour they glide too (OS_PitGlide, moving +0.5), "*the skate shows them how*". Once every twenty-five seconds or so
//    each, not twice to the same diver within forty. The first time, a message.
//  - THE PROVING PUFFER (the drowned bakery, by day): a pufferfish with a golden-brown crust, scored across the top like
//    a loaf, that swells up slowly as it warms by the ovens and sheds crumbs. A hungry diver within three cells (food
//    under 60%) picks at the crumbs: food +12%, "*warm crumbs*". Once every twenty seconds or so each, not twice to the
//    same diver within forty. The first time, a message.
//  - THE ESCAPEMENT CRAB (the drowned clockworks, at night): a brass-shelled crab that rocks its two claws in turn like
//    the anchor of an escapement, tick, tock, slow and even. A tired diver within five cells (rest under 50%) finds
//    their breathing slowing to it: rest +5%, "*tick... tock...*". Once every twenty seconds or so each.
//  - THE VALVE CLAM (the beating heart, at night): a red clam as big as two hands that opens and shuts in time with the
//    layer's beat, and the water through it goes in time too. A diver within three cells who has lost blood finds their
//    own heart falling into the beat: blood loss -0.06, "*the valve clam beats in time*". Once every fifteen seconds
//    or so each. The first time, a message.
//
// ErrorOnce 81241140 (81241141 in PitHunt.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStratumLifeIII
    {
        public const string Skate = "Fish_Pit_RinkSkate", Puffer = "Fish_Pit_ProvingPuffer", Escapement = "Fish_Pit_EscapementCrab", Valve = "Fish_Pit_ValveClam";
        public const string GlideDef = "OS_PitGlide";
        public const float GlideReach = 4f, CrumbReach = 3f, Crumbs = 0.12f, Hungry = 0.6f, TickReach = 5f, Rested = 0.05f, Tired = 0.5f, ValveReach = 3f, Beat = 0.06f;
        public const int GlideRest = 1500, CrumbRest = 1200, TickRest = 1200, ValveRest = 900, PerDiver = 2400;
        static readonly Dictionary<int, int> rest = new Dictionary<int, int>();       // creature id -> tick it may act again
        static readonly Dictionary<int, int> helped = new Dictionary<int, int>();     // diver id and kind -> tick last served
        static bool glideTold, crumbTold, valveTold;
        static Map last;

        static readonly Color Maple = new Color(0.95f, 0.85f, 0.65f), Crust = new Color(1f, 0.8f, 0.45f), Brass = new Color(1f, 0.85f, 0.55f), Blood = new Color(1f, 0.55f, 0.55f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { rest.Clear(); helped.Clear(); glideTold = crumbTold = valveTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Skate && d != Puffer && d != Escapement && d != Valve) continue;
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
                    if (d == Skate) Glide(f, divers, now);
                    else if (d == Puffer) Crumb(f, divers, now);
                    else if (d == Escapement) Ticking(f, divers, now);
                    else Beating(f, divers, now);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the stratum's new life, III (" + d + "): " + e, 81241140); }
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

        // ---- the rink skate: a diver who watches it glides after it for an hour
        static void Glide(FishPawn s, List<Pawn> divers, int now)
        {
            HediffDef glide = DefDatabase<HediffDef>.GetNamedSilentFail(GlideDef);
            if (glide == null) return;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(s.Position, GlideReach) || Recently(p, 1, now)) continue;
                Hediff had = p.health.hediffSet.GetFirstHediffOfDef(glide);
                if (had != null) p.health.RemoveHediff(had);
                p.health.AddHediff(glide);
                Served(p, 1, now);
                rest[s.thingIDNumber] = now + GlideRest + Rand.Range(-250, 250);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*the skate shows them how*", Maple, 3f);
                if (!glideTold)
                {
                    glideTold = true;
                    Messages.Message("On the drowned rink a skate went past " + p.LabelShort + ", a flat brown diamond of a ray the colour of the boards, gliding round the curve without seeming to move at all, and " + p.LabelShort + " watched how it did it and went after it, and for a while they glide too.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the proving puffer: a hungry diver picks at the warm crumbs it sheds
        static void Crumb(FishPawn f, List<Pawn> divers, int now)
        {
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.needs == null || p.needs.food == null || !p.Position.InHorDistOf(f.Position, CrumbReach) || Recently(p, 2, now)) continue;
                if (p.needs.food.CurLevelPercentage >= Hungry) continue;
                p.needs.food.CurLevelPercentage = Mathf.Min(1f, p.needs.food.CurLevelPercentage + Crumbs);
                Served(p, 2, now);
                rest[f.thingIDNumber] = now + CrumbRest + Rand.Range(-200, 200);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*warm crumbs*", Crust, 3f);
                if (!crumbTold)
                {
                    crumbTold = true;
                    Messages.Message("In the drowned bakery a pufferfish with a golden crust, scored across the top like a loaf, swelled up slowly by the oven and shed crumbs, and " + p.LabelShort + ", who was hungry, picked at them. They were warm, and they tasted of bread.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the escapement crab: a tired diver's breathing slows to its tick
        static void Ticking(FishPawn c, List<Pawn> divers, int now)
        {
            bool any = false;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || p.needs == null || p.needs.rest == null || !p.Position.InHorDistOf(c.Position, TickReach) || Recently(p, 3, now)) continue;
                if (p.needs.rest.CurLevelPercentage >= Tired) continue;
                p.needs.rest.CurLevelPercentage = Mathf.Min(1f, p.needs.rest.CurLevelPercentage + Rested);
                Served(p, 3, now);
                any = true;
            }
            if (!any) { rest[c.thingIDNumber] = now + 250; return; }
            rest[c.thingIDNumber] = now + TickRest + Rand.Range(-200, 200);
            MoteMaker.ThrowText(c.DrawPos, c.Map, "*tick... tock...*", Brass, 3f);
        }

        // ---- the valve clam: a diver who has lost blood falls into the beat
        static void Beating(FishPawn v, List<Pawn> divers, int now)
        {
            HediffDef loss = HediffDefOf.BloodLoss;
            if (loss == null) return;
            bool any = false;
            for (int i = 0; i < divers.Count; i++)
            {
                Pawn p = divers[i];
                if (!Diver(p) || !p.Position.InHorDistOf(v.Position, ValveReach)) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(loss);
                if (h == null || h.Severity <= 0f) continue;
                h.Severity = Mathf.Max(0f, h.Severity - Beat);
                any = true;
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*the valve clam beats in time*", Blood, 3f);
                if (!valveTold)
                {
                    valveTold = true;
                    Messages.Message("In the beating heart " + p.LabelShort + " knelt by a red clam that opened and shut in time with the floor, and found their own heart falling into the beat, slow and strong, and some of the blood they had lost came back.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            rest[v.thingIDNumber] = now + (any ? ValveRest : ValveRest / 3) + Rand.Range(-150, 150);
        }
    }
}
