// THE BRINICLES FREEZE (round 1160). On the brinicle field the icicles of brine hang down to the floor and freeze
// whatever they touch. Every 250 ticks on a layer, from PitHunt, for things beside a brinicle (within a cell and a half):
//  - A diver: one chance in eight, at most once an hour each: they brush it and are frozen to it a moment (a second's
//    hold, a little hypothermia), "frozen!".
//  - A small creature (body size up to 1.5, wild, not flying): one chance in ten: frozen where it stands for twenty
//    seconds, held like a fly in ice, "frozen in": easy to take before it thaws. The first time each layer, a message.
//  - And the field creaks: now and then "creak" over a brinicle near a diver.
// ErrorOnce 81224412. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitBrinicle
    {
        public const string Brinicle = "OS_PitFeature_Brinicle";
        public const float Touch = 1.5f, SmallMax = 1.5f;
        public const int DiverRest = 2500, Held = 1200, DiverHold = 60;
        static readonly Dictionary<int, int> brushed = new Dictionary<int, int>();
        static readonly HashSet<int> told = new HashSet<int>();

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(Brinicle);
            if (bd == null) return;
            List<Thing> ice = map.listerThings.ThingsOfDef(bd);
            if (ice.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || !p.Spawned || p.Flying || p.stances == null || p.stances.stunner == null) continue;
                bool diver = p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
                FishPawn f = p as FishPawn;
                bool small = f != null && f.Faction == null && f.BodySize <= SmallMax;
                if (!diver && !small) continue;
                Thing by = Beside(p, ice);
                if (by == null) continue;
                if (diver)
                {
                    if (Rand.Chance(0.1f)) MoteMaker.ThrowText(by.DrawPos, map, "creak", new Color(0.85f, 0.92f, 1f), 2f);
                    int at;
                    if ((brushed.TryGetValue(p.thingIDNumber, out at) && now - at < DiverRest) || !Rand.Chance(1f / 8f)) continue;
                    brushed[p.thingIDNumber] = now;
                    p.stances.stunner.StunFor(DiverHold, null, false);
                    HealthUtility.AdjustSeverity(p, HediffDefOf.Hypothermia, 0.06f);
                    MoteMaker.ThrowText(p.DrawPos, map, "frozen!", new Color(0.7f, 0.85f, 1f), 2.5f);
                }
                else
                {
                    if (p.stances.stunner.Stunned || !Rand.Chance(0.1f)) continue;
                    p.stances.stunner.StunFor(Held, null, false);
                    MoteMaker.ThrowText(p.DrawPos, map, "frozen in", new Color(0.7f, 0.85f, 1f), 2.5f);
                    if (!told.Contains(map.uniqueID) && map.mapPawns.FreeColonistsSpawnedCount > 0)
                    {
                        told.Add(map.uniqueID);
                        Messages.Message("A brinicle has touched " + Find.ActiveLanguageWorker.WithIndefiniteArticle(p.def.label) + " and frozen it where it stands. It can be taken before it thaws.",
                            new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
        }

        static Thing Beside(Pawn p, List<Thing> ice)
        {
            for (int i = 0; i < ice.Count; i++) if (ice[i].Position.InHorDistOf(p.Position, Touch)) return ice[i];
            return null;
        }
    }
}
