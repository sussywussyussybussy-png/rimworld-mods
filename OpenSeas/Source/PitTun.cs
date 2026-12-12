// THE DUST BEAR WAITS IT OUT (round 1149). The dust bear of the hollow moon is very hard to kill: the first time it
// dies, it has only dried up into a barrel. From FishPawn.Kill (after the game's own kill): a dust bear that has not come
// back before leaves a corpse that is marked, with "dries up" over it; and every 250 ticks on a cesspit layer, from
// PitHunt, a marked corpse still lying there an hour later (not butchered, not carried off a layer) uncurls and comes
// back to life, with a message. The second time, it is dead. Kept per game session, not saved. ErrorOnce 81224403 /
// 81224404. Not tested in the game. C# 5.
// THE HUSK (round 1648). A dried-up dust bear gives warning: a quarter of an hour before it wakes one of its legs moves
// ("a leg twitches", a puff of dust, and a message once for each bear), so there is still time to butcher it. Left to
// wake, it climbs out of its dried skin and leaves it lying where it was (OS_PitDustBearHusk, a light sellable curio),
// and every colonist within twelve cells who can see it gets "saw the dust bear get up" (OS_PitThought_DustBearUp, +3,
// a day). Fix: what it remembers now belongs to one game (after loading a save, a new bear sharing an old id never
// dried, and old bodies were held on to). ErrorOnce 81238011, 81238012.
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
        public const int Twitch = 625;                                  // round 1648: the warning, this long before it wakes
        public const float Saw = 12f;
        public const string Husk = "OS_PitDustBearHusk", SawUp = "OS_PitThought_DustBearUp";
        static readonly HashSet<int> twitched = new HashSet<int>();
        static Game game;                                               // round 1648: the game these belong to
        static readonly Dictionary<int, int> drying = new Dictionary<int, int>();     // the bear pawn's id -> tick it died
        static readonly Dictionary<int, Corpse> bodies = new Dictionary<int, Corpse>();
        static readonly HashSet<int> cameBack = new HashSet<int>();

        // after the game's kill
        public static void Died(FishPawn f)
        {
            Fresh();
            if (f == null || f.Fish == null || f.Fish.defName != Bear || cameBack.Contains(f.thingIDNumber)) return;
            Corpse c = f.Corpse;
            if (c == null || !c.Spawned || CesspitLayers.DepthOf(c.Map) < 1) return;
            drying[f.thingIDNumber] = Find.TickManager.TicksGame;
            bodies[f.thingIDNumber] = c;
            MoteMaker.ThrowText(c.DrawPos, c.Map, "dries up", new Color(0.8f, 0.78f, 0.7f), 2.5f);
        }

        static void Fresh()
        {
            if (Current.Game == game) return;
            game = Current.Game; drying.Clear(); bodies.Clear(); cameBack.Clear(); twitched.Clear();
        }

        public static void Tick(Map map)
        {
            Fresh();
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
                if (c.MapHeld != map || !c.Spawned) continue;
                if (now - kv.Value < Wait)
                {
                    if (now - kv.Value >= Wait - Twitch && !twitched.Contains(kv.Key))
                    {
                        twitched.Add(kv.Key);
                        try { Twitches(c); }
                        catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the dust bear twitching: " + e, 81238011); }
                    }
                    continue;
                }
                if (done == null) done = new List<int>();
                done.Add(kv.Key);
                Pawn p = c.InnerPawn;
                cameBack.Add(p.thingIDNumber);
                IntVec3 at = c.Position;
                if (ResurrectionUtility.TryResurrect(p))
                {
                    Messages.Message("The dried-up dust bear has drunk the water and uncurled, and climbed out of its own dried skin. It was never dead, only waiting, and now it ambles off.",
                        new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    try { Up(map, at); }
                    catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the dust bear's husk: " + e, 81238012); }
                }
            }
            if (done != null) for (int i = 0; i < done.Count; i++) { drying.Remove(done[i]); bodies.Remove(done[i]); twitched.Remove(done[i]); }
        }

        // round 1648: a leg moves, a little before it wakes
        static void Twitches(Corpse c)
        {
            FleckMaker.ThrowDustPuffThick(c.DrawPos, c.Map, 1.1f, new Color(0.8f, 0.78f, 0.7f));
            MoteMaker.ThrowText(c.DrawPos, c.Map, "a leg twitches", new Color(0.8f, 0.78f, 0.7f), 3f);
            Messages.Message("One of the dried-up dust bear's legs has moved. Whatever it is waiting for, it has nearly finished waiting.",
                new LookTargets(c), MessageTypeDefOf.NeutralEvent, false);
        }

        // round 1648: it leaves its dried skin behind, and whoever saw it get up will not forget it
        static void Up(Map map, IntVec3 at)
        {
            ThingDef hd = DefDatabase<ThingDef>.GetNamedSilentFail(Husk);
            if (hd != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(hd), at, map, ThingPlaceMode.Near);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Position.InHorDistOf(at, Saw) || !GenSight.LineOfSight(p.Position, at, map)) continue;
                PitThoughts.Give(p, SawUp);
            }
        }
    }
}
