// THE BRINICLES FREEZE (round 1160). On the brinicle field the icicles of brine hang down to the floor and freeze
// whatever they touch. Every 250 ticks on a layer, from PitHunt, for things beside a brinicle (within a cell and a half):
//  - A diver: one chance in eight, at most once an hour each: they brush it and are frozen to it a moment (a second's
//    hold, a little hypothermia), "frozen!".
//  - A small creature (body size up to 1.5, wild, not flying): one chance in ten: frozen where it stands for twenty
//    seconds, held like a fly in ice, "frozen in": easy to take before it thaws. The first time each layer, a message.
//  - And the field creaks: now and then "creak" over a brinicle near a diver.
// ErrorOnce 81224412. Not tested in the game. C# 5.
//
// THE BRINICLE'S FINGER (round 1650). A real brinicle, when it reaches the floor, runs a finger of ice out across it
// that freezes whatever it finds (the "web of death"). On the brinicle field, one look in 120 each 250 ticks while none
// is running (about twice a day), a brinicle within 18 cells of a diver reaches the floor: a message, and from its foot
// a finger of ice creeps out in one of the eight directions, a cell each 250 ticks (about four seconds), five to eight
// cells, stopping at rock. Frost smokes up off each cell it reaches, and whatever stands on it or beside it is frozen
// where it stands: a diver for three seconds, with a little hypothermia, "frozen!"; a small wild creature for half a
// minute, "frozen in"; anything bigger, hunters too, for five seconds. So a diver who sees it coming steps aside, and
// a hunter that is where it reaches is held a moment. Per layer map, not saved. ErrorOnce 81238021.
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
        public const float FingerChance = 1f / 120f, FingerNear = 18f;
        public const int FingerDiver = 180, FingerBig = 300;
        static readonly Dictionary<int, Finger> fingers = new Dictionary<int, Finger>();     // layer map -> the finger running on it

        class Finger
        {
            public IntVec3 at, step;
            public int left;
        }

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(Brinicle);
            if (bd == null) return;
            List<Thing> ice = map.listerThings.ThingsOfDef(bd);
            if (ice.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            try { Fingers(map, ice); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the brinicle's finger: " + e, 81238021); }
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

        // THE BRINICLE'S FINGER (round 1650): start one now and then, and grow the one that is running
        static void Fingers(Map map, List<Thing> ice)
        {
            Finger f;
            if (!fingers.TryGetValue(map.uniqueID, out f))
            {
                PitBiome b = PitBiomes.Of(CesspitLayers.DepthOf(map));
                if (b == null || b.key != "Brinicle" || !Rand.Chance(FingerChance)) return;
                IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                if (ours.Count == 0) return;
                Pawn saw = ours[Rand.Range(0, ours.Count)];
                List<Thing> near = new List<Thing>();
                for (int i = 0; i < ice.Count; i++) if (ice[i].Position.InHorDistOf(saw.Position, FingerNear)) near.Add(ice[i]);
                if (near.Count == 0) return;
                Thing from = near.RandomElement();
                IntVec3 step = IntVec3.Invalid;
                int first = Rand.Range(0, 8);
                for (int k = 0; k < 8 && !step.IsValid; k++)
                {
                    IntVec3 d = GenAdj.AdjacentCells[(first + k) % 8], c = from.Position + d;
                    if (c.InBounds(map) && c.Standable(map) && (c + d).InBounds(map) && (c + d).Standable(map)) step = d;     // room to run
                }
                if (!step.IsValid) return;
                f = new Finger();
                f.at = from.Position;
                f.step = step;
                f.left = Rand.RangeInclusive(5, 8);
                fingers[map.uniqueID] = f;
                MoteMaker.ThrowText(from.DrawPos, map, "creak", new Color(0.85f, 0.92f, 1f), 3f);
                Messages.Message("A brinicle has reached the floor, and a finger of ice is creeping out from its foot across the salt, freezing whatever lies in its way. It will not go round anyone.",
                    new LookTargets(from), MessageTypeDefOf.NegativeEvent, false);
                return;
            }
            IntVec3 next = f.at + f.step;
            if (f.left <= 0 || !next.InBounds(map) || !next.Standable(map))
            {
                fingers.Remove(map.uniqueID);
                return;
            }
            f.at = next;
            f.left--;
            Color frost = new Color(0.86f, 0.94f, 1f, 0.8f);
            for (int k = 0; k < 3; k++)
                FleckMaker.ThrowDustPuffThick(next.ToVector3Shifted() + new Vector3(Rand.Range(-0.4f, 0.4f), 0f, Rand.Range(-0.4f, 0.4f)), map, Rand.Range(0.8f, 1.4f), frost);
            if (Rand.Chance(0.4f)) MoteMaker.ThrowText(next.ToVector3Shifted(), map, "crackle", new Color(0.85f, 0.92f, 1f), 2f);
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || !p.Spawned || p.Flying || p.stances == null || p.stances.stunner == null) continue;
                if (!p.Position.InHorDistOf(next, 1f)) continue;
                bool diver = p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
                FishPawn fish = p as FishPawn;
                if (diver)
                {
                    p.stances.stunner.StunFor(FingerDiver, null, false);
                    HealthUtility.AdjustSeverity(p, HediffDefOf.Hypothermia, 0.08f);
                    MoteMaker.ThrowText(p.DrawPos, map, "frozen!", new Color(0.7f, 0.85f, 1f), 2.5f);
                }
                else if (fish != null && fish.Faction == null && fish.BodySize <= SmallMax)
                {
                    p.stances.stunner.StunFor(Held, null, false);
                    MoteMaker.ThrowText(p.DrawPos, map, "frozen in", new Color(0.7f, 0.85f, 1f), 2.5f);
                }
                else
                {
                    p.stances.stunner.StunFor(FingerBig, null, false);
                    MoteMaker.ThrowText(p.DrawPos, map, "frozen", new Color(0.7f, 0.85f, 1f), 2f);
                }
            }
        }
    }
}
