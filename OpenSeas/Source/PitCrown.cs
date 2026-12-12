// THE CROWNFISH'S LOOK (round 1126). "Divers who have seen one say it looked at them." The first time in their life a
// diver comes within four cells of a crownfish (in the unbottom), it turns and looks at them (PitLog.crowned). Most
// come away with something: an inspiration, as if it had found them worth keeping (one the game would allow them
// now). Some are only frightened: OS_PitThought_CrownStare (-4 for two days). A message either way. Every 250 ticks
// on a cesspit layer, from PitHunt. ErrorOnce 81224384. Not tested in the game. C# 5.
// THE CROWNFISH'S FAVOUR (round 1668). When the look finds a diver worth keeping, the crownfish lets fall one of its
// gold-tipped spines at their feet, which they pick up (OS_PitCrownSpine, a light curio to keep or sell). Fix: a
// crownfish asleep in the dark no longer turns to look at anyone. ErrorOnce 81238112.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitCrown
    {
        public const string Crownfish = "Fish_Pit_Crownfish";
        public const float Range = 4f, Kept = 0.7f;

        public static void Tick(Map map)
        {
            PitLog log = PitLog.Get;
            if (map == null || log == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Crownfish || !f.Awake()) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Awake() || log.crowned.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(f.Position, Range)) continue;
                    if (!GenSight.LineOfSight(f.Position, p.Position, map)) continue;
                    log.crowned.Add(p.thingIDNumber);
                    Look(f, p);
                }
            }
        }

        static void Look(Pawn f, Pawn p)
        {
            MoteMaker.ThrowText(f.DrawPos, f.Map, "it looks", new Color(0.85f, 0.7f, 1f), 3f);
            InspirationDef ins = null;
            if (Rand.Chance(Kept) && p.mindState != null && p.mindState.inspirationHandler != null && !p.mindState.inspirationHandler.Inspired)
                ins = p.mindState.inspirationHandler.GetRandomAvailableInspirationDef();
            if (ins != null && p.mindState.inspirationHandler.TryStartInspiration(ins, "Looked at by a crownfish in the unbottom.", false))
            {
                bool spine = false;
                try { spine = Favour(p); }
                catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the crownfish's favour: " + e, 81238112); }
                Messages.Message("A crownfish turned in the dark and looked at " + p.LabelShort + ", slowly, the whole of them, as if it had found something worth keeping. "
                    + (spine ? "It lets fall one of its gold-tipped spines at their feet, and swims on; " + p.LabelShort + " keeps it. " : "")
                    + p.LabelShort + " comes away from it inspired: " + ins.label + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            PitThoughts.Give(p, "OS_PitThought_CrownStare");
            Messages.Message("A crownfish turned in the dark and looked at " + p.LabelShort + ", slowly, the whole of them, the way a thing looks at what it owns. "
                + p.LabelShort + " cannot shake it off.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
        }

        // One of its spines, dropped at the diver's feet and picked up (round 1668; left on the floor if they cannot
        // carry it). True if one was given.
        static bool Favour(Pawn p)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitCrownSpine");
            Map map = p.Map;
            if (def == null || map == null) return false;
            FleckMaker.ThrowMicroSparks(p.DrawPos, map);
            Thing t = ThingMaker.MakeThing(def);
            if (p.inventory != null && p.inventory.innerContainer.TryAdd(t)) return true;
            return GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
        }
    }
}
