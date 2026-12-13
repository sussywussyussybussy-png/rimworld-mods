// LAYER TWO'S NEW LIFE (sea-life variety round, 13 Dec: "some layers still have too little variety of sea life"). Four
// creatures join the second layer, one to each of its seasons, and each one does a thing of its own. Every 250 ticks on
// a cesspit layer, from PitHunt. Kept while the layer is (not saved), like layer one's.
//
//  - THE PISTOL SHRIMP (the glass forest, by day). A thumb of a shrimp with one claw as big as the rest of it. It snaps
//    the claw shut so fast the water boils, and the crack knocks out every small fish near it: a small creature that is
//    not a hunter within two and a half cells is stunned for a few seconds, easy to catch ("SNAP!"). Once a minute or
//    so each; the first time it knocks out two or more in a dive, a message.
//  - THE CLEANER SHRIMP (the sunken city, by day). A yellow shrimp with a red-and-white stripe down its back that keeps a
//    cleaning station in a doorway. A diver who stands still beside it gets cleaned: it climbs onto their glove and
//    picks at their cuts, and the worst of their wounds mends a little ("cleaned"). Once a minute or so a diver; a
//    message the first time in a dive.
//  - THE GIANT ISOPOD (the whale fall, at night). A woodlouse as long as a dog, that eats what dies. It walks to a corpse
//    of anything wild that has been lying a while (rotting, or dead half a day) within ten cells, eats it (a small one
//    gone, a big one rotted on by a day), and then has eaten so much it cannot move: stunned for two hours or so
//    ("gorged"), and easy to take. The first gorging in a dive, a message.
//  - THE EMPEROR PENGUIN (the brinicle field, at night, in a few). Birds that live in the cold by standing together. A
//    diver who stands still in the brinicle field with the cold in them (hypothermia) draws the penguins in, and they
//    huddle round them: each one within two cells takes a little of the cold off ("huddle"). The first time three
//    huddle round a diver in a dive, a message.
//
// ErrorOnce 81241079 to 81241080. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLayerTwoLife
    {
        public const string Pistol = "Fish_Pit_PistolShrimp", Cleaner = "Fish_Pit_CleanerShrimp", Isopod = "Fish_Pit_GiantIsopod", Penguin = "Fish_Pit_EmperorPenguin";
        public const float SnapReach = 2.5f, SnapChance = 0.3f, SmallFish = 0.6f, Beside = 1.5f, CleanChance = 0.25f, CleanHeal = 2f;
        public const float SmellReach = 10f, HuddleReach = 2f, DrawReach = 8f, HuddleWarm = 0.012f;
        public const int SnapRest = 1500, SnapStun = 300, CleanRest = 1250, GorgeStun = 5000, CorpseAge = 30000;
        static readonly Dictionary<int, int> lastSnap = new Dictionary<int, int>();     // shrimp id -> tick
        static readonly Dictionary<int, int> lastClean = new Dictionary<int, int>();    // diver id -> tick
        static bool snapTold, cleanTold, gorgeTold, huddleTold;
        static Map last;

        static readonly Color Crack = new Color(1f, 0.85f, 0.7f), Clean = new Color(1f, 0.92f, 0.5f), Lilac = new Color(0.85f, 0.78f, 0.95f), Ice = new Color(0.75f, 0.9f, 1f);

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { lastSnap.Clear(); lastClean.Clear(); snapTold = cleanTold = gorgeTold = huddleTold = false; last = map; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            List<FishPawn> mine = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                string d = f.Fish.defName;
                if (d != Pistol && d != Cleaner && d != Isopod && d != Penguin) continue;
                if (mine == null) mine = new List<FishPawn>();
                mine.Add(f);
            }
            if (mine == null) return;
            int huddled = 0; Pawn huddledAt = null;
            for (int i = 0; i < mine.Count; i++)
            {
                FishPawn f = mine[i];
                if (!f.Spawned || f.Dead) continue;
                string d = f.Fish.defName;
                try
                {
                    if (d == Pistol) Snap(f, all);
                    else if (d == Cleaner) CleanStation(f, all);
                    else if (d == Isopod) Scavenge(f);
                    else { Pawn at = Huddle(f, all); if (at != null) { huddled++; huddledAt = at; } }
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] layer two's new life (" + d + "): " + e, 81241079); }
            }
            if (huddled >= 3 && !huddleTold && huddledAt != null)
            {
                huddleTold = true;
                Messages.Message("The emperor penguins have come in round " + huddledAt.LabelShort + " out of the dark and pressed up close, the way they stand together through the winter, and the cold is going out of " + huddledAt.LabelShort + ".",
                    new LookTargets(huddledAt), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static bool Diver(Pawn p)
        {
            return p != null && !p.Dead && !p.Downed && p.Spawned && p.Faction == Faction.OfPlayer && p.RaceProps.Humanlike;
        }

        static bool Still(Pawn p)
        {
            return p.pather == null || !p.pather.Moving;
        }

        static bool Stunned(Pawn p)
        {
            return p.stances != null && p.stances.stunner != null && p.stances.stunner.Stunned;
        }

        // ---- the pistol shrimp: the snap knocks out the small fish round it
        static void Snap(FishPawn s, IReadOnlyList<Pawn> all)
        {
            int now = Find.TickManager.TicksGame;
            int t;
            if (lastSnap.TryGetValue(s.thingIDNumber, out t) && now - t < SnapRest) return;
            List<Pawn> hit = null;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == s || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null) continue;
                if (f.Fish.defName == Pistol || f.RaceProps.predator || f.BodySize > SmallFish || PitLeviathan.Of(f) != null) continue;
                if (!f.Position.InHorDistOf(s.Position, SnapReach) || Stunned(f) || f.stances == null || f.stances.stunner == null) continue;
                if (hit == null) hit = new List<Pawn>();
                hit.Add(f);
            }
            if (hit == null || !Rand.Chance(SnapChance)) return;
            lastSnap[s.thingIDNumber] = now;
            Map map = s.Map;
            MoteMaker.ThrowText(s.DrawPos, map, "SNAP!", Crack, 2.5f);
            FleckMaker.ThrowLightningGlow(s.DrawPos, map, 0.5f);
            for (int i = 0; i < hit.Count; i++) hit[i].stances.stunner.StunFor(SnapStun, s, false, true, false);
            if (hit.Count >= 2 && !snapTold)
            {
                snapTold = true;
                Messages.Message("A pistol shrimp in the glass forest snapped its big claw shut, and the crack of it knocked out " + hit.Count + " small fish at once. They will lie stunned for a few seconds: easy to catch.",
                    new LookTargets(hit[0]), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---- the cleaner shrimp: picks a still diver's wounds clean
        static void CleanStation(FishPawn c, IReadOnlyList<Pawn> all)
        {
            if (!Still(c)) return;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !Still(p) || !p.Position.InHorDistOf(c.Position, Beside)) continue;
                int t;
                if (lastClean.TryGetValue(p.thingIDNumber, out t) && now - t < CleanRest) continue;
                List<Hediff_Injury> hurts = new List<Hediff_Injury>();
                p.health.hediffSet.GetHediffs(ref hurts);
                Hediff_Injury worst = null;
                for (int k = 0; k < hurts.Count; k++)
                    if (!hurts[k].IsPermanent() && (worst == null || hurts[k].Severity > worst.Severity)) worst = hurts[k];
                if (worst == null) continue;
                if (!Rand.Chance(CleanChance)) return;
                lastClean[p.thingIDNumber] = now;
                worst.Heal(CleanHeal);
                MoteMaker.ThrowText(p.DrawPos, p.Map, "cleaned", Clean, 2.5f);
                if (!cleanTold)
                {
                    cleanTold = true;
                    Messages.Message("A cleaner shrimp has climbed onto " + p.LabelShort + "'s glove from its doorway in the sunken city and is picking their cuts clean, as it does for the fish that queue at its station.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
        }

        // ---- the giant isopod: walks to what has died, eats it, and cannot move after
        static void Scavenge(FishPawn g)
        {
            if (Stunned(g) || g.CurJobDef == JobDefOf.Flee || g.InMentalState || g.jobs == null) return;
            Map map = g.Map;
            Corpse best = null; float bd = 1e9f;
            List<Thing> corpses = map.listerThings.ThingsInGroup(ThingRequestGroup.Corpse);
            for (int i = 0; i < corpses.Count; i++)
            {
                Corpse c = corpses[i] as Corpse;
                if (c == null || !c.Spawned || c.InnerPawn == null || c.InnerPawn.RaceProps.Humanlike || c.InnerPawn.Faction != null) continue;
                if (c.Age < CorpseAge && c.GetRotStage() == RotStage.Fresh) continue;
                float dd = (c.Position - g.Position).LengthHorizontalSquared;
                if (dd > SmellReach * SmellReach || dd >= bd) continue;
                best = c; bd = dd;
            }
            if (best == null) return;
            if (!best.Position.InHorDistOf(g.Position, Beside))
            {
                if (g.CurJobDef != JobDefOf.Goto && Rand.Chance(0.5f) && g.CanReach(best.Position, PathEndMode.Touch, Danger.Deadly))
                    g.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, best.Position), JobCondition.InterruptForced);
                return;
            }
            string what = best.InnerPawn.LabelShort;
            if (best.InnerPawn.BodySize <= g.BodySize * 1.5f) best.Destroy(DestroyMode.Vanish);
            else
            {
                CompRottable rot = best.TryGetComp<CompRottable>();
                if (rot != null) rot.RotProgress += 60000f;
            }
            MoteMaker.ThrowText(g.DrawPos, map, "gorged", Lilac, 3f);
            if (g.stances != null && g.stances.stunner != null) g.stances.stunner.StunFor(GorgeStun, null, false, false, false);
            if (!gorgeTold)
            {
                gorgeTold = true;
                Messages.Message("A giant isopod came up out of the dark of the whale fall to the dead " + what + " and ate until it could not move. It will lie there, gorged, for a couple of hours.",
                    new LookTargets(g), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---- the emperor penguin: huddles round a cold diver who stands still; returns the diver it is warming
        static Pawn Huddle(FishPawn b, IReadOnlyList<Pawn> all)
        {
            Pawn cold = null; float cd = 1e9f;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (!Diver(p) || !Still(p)) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (h == null || h.Severity <= 0.04f) continue;
                float dd = (p.Position - b.Position).LengthHorizontalSquared;
                if (dd > DrawReach * DrawReach || dd >= cd) continue;
                cold = p; cd = dd;
            }
            if (cold == null) return null;
            if (!cold.Position.InHorDistOf(b.Position, HuddleReach))
            {
                if (b.jobs != null && b.CurJobDef != JobDefOf.Goto && b.CurJobDef != JobDefOf.Flee && !Stunned(b))
                {
                    IntVec3 to;
                    if (CellFinder.TryFindRandomReachableNearbyCell(cold.Position, b.Map, 1.5f, TraverseParms.For(b), delegate(IntVec3 c) { return c.Standable(b.Map) && c != cold.Position; }, null, out to))
                        b.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced);
                }
                return null;
            }
            Hediff chill = cold.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
            if (chill == null) return null;
            chill.Severity = Mathf.Max(0f, chill.Severity - HuddleWarm);
            if (Rand.Chance(0.2f)) MoteMaker.ThrowText(b.DrawPos, b.Map, "huddle", Ice, 2f);
            return cold;
        }
    }
}
