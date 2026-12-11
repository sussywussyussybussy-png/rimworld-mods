// THE DUST BEAR WAITS IT OUT (round 1149). The dust bear of the hollow moon is very hard to kill: the first time it
// dies, it has only dried up into a barrel. From FishPawn.Kill (after the game's own kill): a dust bear that has not come
// back before leaves a corpse that is marked, with "dries up" over it; and every 250 ticks on a cesspit layer, from
// PitHunt, a marked corpse still lying there an hour later (not butchered, not carried off a layer) uncurls and comes
// back to life, with a message. The second time, it is dead. Kept per game session, not saved. ErrorOnce 81224403 /
// 81224404. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitTun
    {
        public const string Bear = "Fish_Pit_DustBear";
        public const int Wait = 2500;
        static readonly Dictionary<int, int> drying = new Dictionary<int, int>();     // the bear pawn's id -> tick it died
        static readonly Dictionary<int, Corpse> bodies = new Dictionary<int, Corpse>();
        static readonly HashSet<int> cameBack = new HashSet<int>();

        // after the game's kill
        public static void Died(FishPawn f)
        {
            if (f == null || f.Fish == null || f.Fish.defName != Bear || cameBack.Contains(f.thingIDNumber)) return;
            Corpse c = f.Corpse;
            if (c == null || !c.Spawned || CesspitLayers.DepthOf(c.Map) < 1) return;
            drying[f.thingIDNumber] = Find.TickManager.TicksGame;
            bodies[f.thingIDNumber] = c;
            MoteMaker.ThrowText(c.DrawPos, c.Map, "dries up", new Color(0.8f, 0.78f, 0.7f), 2.5f);
        }

        public static void Tick(Map map)
        {
            if (drying.Count == 0 || map == null) return;
            int now = Find.TickManager.TicksGame;
            List<int> done = null;
            foreach (KeyValuePair<int, int> kv in drying)
            {
                Corpse c;
                if (!bodies.TryGetValue(kv.Key, out c) || c == null || c.Destroyed || c.InnerPawn == null)
                {
                    if (done == null) done = new List<int>();
                    done.Add(kv.Key);
                    continue;
                }
                if (c.MapHeld != map || !c.Spawned || now - kv.Value < Wait) continue;
                if (done == null) done = new List<int>();
                done.Add(kv.Key);
                Pawn p = c.InnerPawn;
                cameBack.Add(p.thingIDNumber);
                if (ResurrectionUtility.TryResurrect(p))
                    Messages.Message("The dried-up dust bear has drunk the water and uncurled. It was never dead, only waiting, and now it ambles off.",
                        new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
            if (done != null) for (int i = 0; i < done.Count; i++) { drying.Remove(done[i]); bodies.Remove(done[i]); }
        }
    }
}
