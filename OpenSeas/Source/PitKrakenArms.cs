// THE KRAKEN'S ARMS (round 1148). The great tentacles of the kraken's garden lie still, until the kraken is near. Every
// 250 ticks on a cesspit layer, from PitHunt: while a kraken (awake, not downed) is on the layer, the tentacles within
// twenty cells of it stir (a swirl of silt rises off them now and then), and the first time each visit a message says
// the garden has begun to move. A diver who passes within a cell and a half of a stirring tentacle may be grabbed (one
// chance in four each 250 ticks; each tentacle at most once an hour): it curls round them and squeezes (a little
// crushing, a three-second hold), "grabbed!". With no kraken near, the tentacles never move. Remembered per layer map,
// not saved. ErrorOnce 81224402. Not tested in the game. C# 5.
// WHAT THE ARMS LEAVE (round 1647). The grab now stays with the diver: "held by the garden" (OS_PitThought_TentacleHeld,
// -2, a day), and one grab in three a horn ring off one of the great suckers comes away on their sleeve and goes into
// their pack (OS_PitSuckerRing, a sellable curio). Fixes: the garden's message is now once each time the kraken comes
// (it was once per layer map, so a second night on the same layer was silent), and what the arms remember belongs to
// one game (after loading a save, a tentacle could stay still for good, its old tick in the future). ErrorOnce 81238010.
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
        public const string Held = "OS_PitThought_TentacleHeld", Ring = "OS_PitSuckerRing";     // round 1647
        public const float RingChance = 1f / 3f;
        static Game game;                                                               // round 1647: the game these belong to
        static readonly Dictionary<int, int> grabbed = new Dictionary<int, int>();     // tentacle id -> tick
        static readonly HashSet<int> told = new HashSet<int>();                        // layer maps

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (Current.Game != game) { game = Current.Game; grabbed.Clear(); told.Clear(); }
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(Tentacle);
            if (td == null) return;
            List<Thing> arms = map.listerThings.ThingsOfDef(td);
            if (arms.Count == 0) return;
            var krakens = new List<Pawn>();
            bool anyKraken = false;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != Kraken) continue;
                anyKraken = true;
                if (!f.Downed) krakens.Add(f);
            }
            if (!anyKraken) told.Remove(map.uniqueID);       // round 1647: gone, so the next time it comes is told again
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
            try { Leaves(p); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] what the kraken's arms leave: " + e, 81238010); }
        }

        // round 1647: the hold stays with them, and now and then a sucker's horn ring comes away on their sleeve
        static void Leaves(Pawn p)
        {
            PitThoughts.Give(p, Held);
            if (!Rand.Chance(RingChance)) return;
            ThingDef rd = DefDatabase<ThingDef>.GetNamedSilentFail(Ring);
            if (rd == null) return;
            Thing ring = ThingMaker.MakeThing(rd);
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(ring)) GenPlace.TryPlaceThing(ring, p.Position, p.Map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos + new Vector3(0f, 0f, 0.5f), p.Map, "a sucker ring", new Color(0.9f, 0.85f, 0.75f), 3f);
        }
    }
}
