// SEA FIRE IN THE SHALLOWS (round 1175). On the cesspit's surface, two nights in three, the crystal water is full of the
// tiny things that light up when they are stirred. Each 250 ticks from PitHunt, on the surface at night, on a sea-fire
// night: a colonist moving through crystal water leaves blue light in the water behind them (a glow at their feet); the
// first time each night each one has "the sea lit up under my feet" (+2 for a day). The first night a colonist is there
// to see it gets a message. Not saved (the night is worked out from the date). ErrorOnce 81224425. Not tested in the
// game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSeaFire
    {
        public const string Thought = "OS_PitThought_SeaFire";
        static int toldNight = -1;
        static readonly Dictionary<int, int> lit = new Dictionary<int, int>();    // pawn id -> night they last had it

        // nights counted so one does not split at midnight, as the snow crab march counts them
        static int Night() { return (Find.TickManager.TicksGame + 60000 / 6) / 60000; }

        public static bool Tonight() { return PitBiomes.NightNow() && Night() % 3 != 0; }

        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map) || !Tonight()) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int night = Night();
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Spawned || p.pather == null || !p.pather.Moving || !CesspitFish.IsCrystal(p.Position, map)) continue;
                if (p.Position.ShouldSpawnMotesAt(map)) FleckMaker.ThrowLightningGlow(p.DrawPos, map, 0.9f);
                int had;
                if (lit.TryGetValue(p.thingIDNumber, out had) && had == night) continue;
                lit[p.thingIDNumber] = night;
                PitThoughts.Give(p, Thought);
                if (toldNight != night)
                {
                    toldNight = night;
                    Messages.Message("The sea fire is in tonight: every step " + p.LabelShort + " takes through the crystal water lights it up blue around their feet.",
                        new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }
    }
}
