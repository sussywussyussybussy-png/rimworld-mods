// THE KRAKEN'S ARMS (round 1148). The great tentacles of the kraken's garden lie still, until the kraken is near. Every
// 250 ticks on a cesspit layer, from PitHunt: while a kraken (awake, not downed) is on the layer, the tentacles within
// twenty cells of it stir (a swirl of silt rises off them now and then), and the first time each visit a message says
// the garden has begun to move. A diver who passes within a cell and a half of a stirring tentacle may be grabbed (one
// chance in four each 250 ticks; each tentacle at most once an hour): it curls round them and squeezes (a little
// crushing, a three-second hold), "grabbed!". With no kraken near, the tentacles never move. Remembered per layer map,
// not saved. ErrorOnce 81224402. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitKrakenArms
    {
        public const string Kraken = "Fish_Pit_Kraken", Tentacle = "OS_PitFeature_Tentacle";
        public const float Stir = 20f, Reach = 1.5f, GrabChance = 0.25f;
        public const int Hold = 180, Rest = 2500;
        static readonly Dictionary<int, int> grabbed = new Dictionary<int, int>();     // tentacle id -> tick
        static readonly HashSet<int> told = new HashSet<int>();                        // layer maps

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(Tentacle);
            if (td == null) return;
            List<Thing> arms = map.listerThings.ThingsOfDef(td);
            if (arms.Count == 0) return;
            var krakens = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == Kraken) krakens.Add(f);
            }
            if (krakens.Count == 0) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count > 0 && !told.Contains(map.uniqueID))
            {
                told.Add(map.uniqueID);
                Messages.Message("The great tentacles of the garden have begun to move, slowly, all together, the way fingers do when the hand is waking. The kraken is near.",
                    new LookTargets(krakens[0]), MessageTypeDefOf.ThreatSmall, false);
            }
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < arms.Count; i++)
            {
                Thing a = arms[i];
                bool near = false;
                for (int k = 0; k < krakens.Count && !near; k++) if (krakens[k].Position.InHorDistOf(a.Position, Stir)) near = true;
                if (!near) continue;
                if (Rand.Chance(0.15f)) FleckMaker.ThrowDustPuffThick(a.DrawPos, map, 1.4f, new Color(0.3f, 0.25f, 0.28f));
                int at;
                if (grabbed.TryGetValue(a.thingIDNumber, out at) && now - at < Rest) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || p.Downed || !p.Position.InHorDistOf(a.Position, Reach) || !Rand.Chance(GrabChance)) continue;
                    grabbed[a.thingIDNumber] = now;
                    Grab(p, a);
                    break;
                }
            }
        }

        static void Grab(Pawn p, Thing arm)
        {
            Map map = p.Map;
            p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(3, 7), 0f, -1f, null));
            if (p.Dead || !p.Spawned) return;
            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(Hold, null);
            MoteMaker.ThrowText(p.DrawPos, map, "grabbed!", new Color(0.85f, 0.35f, 0.35f), 3f);
            Messages.Message("A great tentacle has curled round " + p.LabelShort + " and is squeezing. It lets go, slowly, as if it had only wanted to know what they were.",
                new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
        }
    }
}
