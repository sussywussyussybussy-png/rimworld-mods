// LIGHTS THAT SWIM (round 1155). The creatures of the cesspit that make their own light (PitGlow's list: the lumenfish,
// the ember goby, the lantern jelly, the firefly squid, the lamp-jaw's lamp and the rest) only lit their dishes. Now,
// at night on a layer, every one of them that is alive carries a small light of its own colour with it: an unseen
// glower (OS_PitCreatureLight) that is moved to where the creature is every 250 ticks (from PitHunt), so the dark of
// the layer is pricked with moving lights. At most MaxLights at once, the nearest to the divers first; by day, and when
// a creature dies or goes, its light goes out. Kept per map, not saved: lights left lying from before (a loaded game) are put out
// first. ErrorOnce 81224407.
// FOLLOWING CLOSELY (user report, 11 Dec: the lights lagged behind and jumped): which creatures have lights is still
// settled every 250 ticks, but each light now follows its creature every FollowEvery ticks (Follow, from the map
// component PitLightFollow), moved the moment the creature is in a new cell. ErrorOnce 81224482.
// THE SUNSUCKER'S SUN (round 1158). On the cesspit's own sea too: the sunsucker lies still on the sand by day drinking
// the sun through its back (kept waiting where it is), and from 19 to 22 o'clock it gives the sun back, a gold light
// moving with it over the dark shallows; the night risers that make light carry it there too. ErrorOnce 81224410.
// Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLiveLight
    {
        public const string LightDef = "OS_PitCreatureLight";
        public const int MaxLights = 24;
        static readonly Dictionary<int, Dictionary<int, Thing>> byMap = new Dictionary<int, Dictionary<int, Thing>>();     // map id -> creature id -> its light
        static readonly Dictionary<int, Pawn> carrier = new Dictionary<int, Pawn>();                                      // creature id -> the creature
        public const int FollowEvery = 5;

        // every few ticks: each light to where its creature is now
        public static void Follow(Map map)
        {
            Dictionary<int, Thing> lights;
            if (map == null || !byMap.TryGetValue(map.uniqueID, out lights) || lights.Count == 0) return;
            foreach (KeyValuePair<int, Thing> kv in lights)
            {
                Thing l = kv.Value;
                Pawn f;
                if (l == null || !l.Spawned || l.Map != map || !carrier.TryGetValue(kv.Key, out f) || f == null || !f.Spawned || f.Map != map) continue;
                if (l.Position == f.Position) continue;
                l.DeSpawn();
                GenSpawn.Spawn(l, f.Position, map);
            }
        }

        public static void Tick(Map map)
        {
            bool surface = Cesspit.IsSurface(map);
            if (map == null || (!surface && CesspitLayers.DepthOf(map) < 1)) return;
            ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(LightDef);
            if (ld == null) return;
            Dictionary<int, Thing> lights;
            if (!byMap.TryGetValue(map.uniqueID, out lights))
            {
                // a map first seen this session (a new layer, or a game loaded): any light left lying from before is nobody's now
                lights = new Dictionary<int, Thing>();
                byMap[map.uniqueID] = lights;
                List<Thing> old = new List<Thing>(map.listerThings.ThingsOfDef(ld));
                for (int i = 0; i < old.Count; i++) Out(old[i]);
            }
            int hour = GenLocalDate.HourOfDay(map);
            bool night = PitBiomes.NightNow();
            if (surface)
            {
                try { Bask(map, night || hour == 19); }
                catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the sunsuckers basking: " + e, 81224410); }
            }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            var glowing = new List<Pawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null || PitGlow.LightOf(f.Fish.defName) == null) continue;
                if (PitLightsOut.Dark(f)) continue;            // round 1554: a lumenfish hiding from the sixgill, its lights out
                bool sun = f.Fish.defName == Sunsucker;
                if (sun ? (hour >= 19 && hour <= 22) : night) glowing.Add(f);
            }
            if (glowing.Count > MaxLights && ours.Count > 0)
                glowing.Sort(delegate(Pawn a, Pawn b) { return Near(a, ours).CompareTo(Near(b, ours)); });
            var keep = new HashSet<int>();
            for (int i = 0; i < glowing.Count && i < MaxLights; i++)
            {
                Pawn f = glowing[i];
                keep.Add(f.thingIDNumber);
                carrier[f.thingIDNumber] = f;
                Thing l;
                if (lights.TryGetValue(f.thingIDNumber, out l) && l != null && l.Spawned)
                {
                    if (l.Position == f.Position) continue;
                    l.DeSpawn();
                    GenSpawn.Spawn(l, f.Position, map);
                    continue;
                }
                l = ThingMaker.MakeThing(ld);
                CompGlower g = ((ThingWithComps)l).GetComp<CompGlower>();
                ColorInt? c = PitGlow.LightOf(((FishPawn)f).Fish.defName);
                if (g != null && c.HasValue) g.GlowColor = c.Value;
                GenSpawn.Spawn(l, f.Position, map);
                lights[f.thingIDNumber] = l;
            }
            List<int> gone = null;
            foreach (KeyValuePair<int, Thing> kv in lights)
                if (!keep.Contains(kv.Key)) { if (gone == null) gone = new List<int>(); gone.Add(kv.Key); }
            if (gone != null) for (int i = 0; i < gone.Count; i++) { Out(lights[gone[i]]); lights.Remove(gone[i]); carrier.Remove(gone[i]); }
        }

        public const string Sunsucker = "Fish_Pit_Sunsucker";

        // by day the sunsuckers lie still on the sand, in the sun
        static void Bask(Map map, bool dark)
        {
            if (dark) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != Sunsucker || f.jobs == null) continue;
                if (f.CurJobDef == JobDefOf.Wait || f.CurJobDef == JobDefOf.Flee || f.Faction != null) continue;
                if (f.CurJobDef != JobDefOf.Wait_Wander && f.CurJobDef != JobDefOf.GotoWander && f.CurJob != null) continue;
                Job lie = JobMaker.MakeJob(JobDefOf.Wait);
                lie.expiryInterval = 1200;
                f.jobs.StartJob(lie, JobCondition.InterruptForced);
            }
        }

        static float Near(Pawn f, IReadOnlyList<Pawn> ours)
        {
            float best = float.MaxValue;
            for (int i = 0; i < ours.Count; i++)
            {
                float d = (ours[i].Position - f.Position).LengthHorizontalSquared;
                if (d < best) best = d;
            }
            return best;
        }

        static void Out(Thing l)
        {
            if (l != null && !l.Destroyed) l.Destroy(DestroyMode.Vanish);
        }
    }

    public class PitLightFollow : MapComponent
    {
        public PitLightFollow(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % PitLiveLight.FollowEvery != 0) return;
            try { PitLiveLight.Follow(map); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the swimming lights following: " + e, 81224482); }
        }
    }
}
