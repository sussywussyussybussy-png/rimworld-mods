// SEA FIRE IN THE SHALLOWS (round 1175). On the cesspit's surface, two nights in three, the crystal water is full of the
// tiny things that light up when they are stirred. Each 250 ticks from PitHunt, on the surface at night, on a sea-fire
// night: a colonist moving through crystal water leaves blue light in the water behind them (a glow at their feet); the
// first time each night each one has "the sea lit up under my feet" (+2 for a day). The first night a colonist is there
// to see it gets a message. Not saved (the night is worked out from the date). ErrorOnce 81224425. Not tested in the
// game. C# 5.
// THE FISH WRITE IN LIGHT (Surface round 2). The sea fire only ever lit up round the colonists' feet, once every 250
// ticks, in a white flash. Now everything that moves through the crystal water on a sea-fire night stirs it: every
// TrailEvery ticks (the map component PitSeaFireTrail, on screen only), each colonist, fish and animal swimming or wading
// there leaves a blue glow where it is, sized to it, so the shallows' fish draw moving lines of light in the dark, a
// shoal that bolts from a wader goes off all at once, and the minnows' dusk boil on the
// evening before a sea-fire night lasts two hours, on into the dark, frothing blue (PitBoil). And
// it can be watched from the dry sand: a colonist awake with WatchCount or more fish moving in the crystal water within
// WatchRange, in sight, has "the fish wrote in light" (OS_PitThought_SeaFireFish, +2 for a day), once a night, as well
// as the wading one. ErrorOnce 81237211 (the trail). Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSeaFire
    {
        public const string Thought = "OS_PitThought_SeaFire", Watched = "OS_PitThought_SeaFireFish";
        public const int TrailEvery = 30, MostGlows = 48, WatchCount = 3;
        public const float WatchRange = 9f;
        public static readonly Color Blue = new Color(0.35f, 0.78f, 1f, 0.7f);
        static int toldNight = -1;
        static readonly Dictionary<int, int> lit = new Dictionary<int, int>();        // pawn id -> night they last had it
        static readonly Dictionary<int, int> watched = new Dictionary<int, int>();    // pawn id -> night they last watched the fish

        // nights counted so one does not split at midnight, as the snow crab march counts them
        static int Night() { return (Find.TickManager.TicksGame + 60000 / 6) / 60000; }

        public static bool Tonight() { return PitBiomes.NightNow() && Night() % 3 != 0; }

        // the night that is coming (asked in the evening, two hours ahead): is it a sea-fire night
        public static bool Coming() { return (Find.TickManager.TicksGame + 5000 + 60000 / 6) / 60000 % 3 != 0; }

        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map) || !Tonight()) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            int night = Night();
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Spawned) continue;
                if (p.pather != null && p.pather.Moving && CesspitFish.IsCrystal(p.Position, map))
                {
                    int had;
                    if (!lit.TryGetValue(p.thingIDNumber, out had) || had != night)
                    {
                        lit[p.thingIDNumber] = night;
                        PitThoughts.Give(p, Thought);
                        Tell(night, "The sea fire is in tonight: every step " + p.LabelShort + " takes through the crystal water lights it up blue around their feet.", p);
                    }
                }
                int saw;
                if (p.Downed || !p.Awake() || (watched.TryGetValue(p.thingIDNumber, out saw) && saw == night)) continue;
                if (FishLitNear(map, p) < WatchCount) continue;
                watched[p.thingIDNumber] = night;
                PitThoughts.Give(p, Watched);
                Tell(night, "The sea fire is in tonight: out in the dark crystal water the fish are drawing lines of blue light behind them, and " + p.LabelShort + " has stopped to watch.", p);
            }
        }

        static void Tell(int night, string text, Pawn p)
        {
            if (toldNight == night) return;
            toldNight = night;
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // fish on the move in the crystal water near a colonist, that they can see
        static int FishLitNear(Map map, Pawn p)
        {
            int n = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count && n < WatchCount; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.pather == null || !f.pather.Moving || !f.Position.InHorDistOf(p.Position, WatchRange)) continue;
                if (!CesspitFish.IsCrystal(f.Position, map) || !GenSight.LineOfSight(p.Position, f.Position, map, true)) continue;
                n++;
            }
            return n;
        }

        // every TrailEvery ticks, on screen: a blue glow where each thing moving through the crystal water is
        public static void Trail(Map map)
        {
            if (map != Find.CurrentMap || !Cesspit.IsSurface(map) || !Tonight()) return;
            CellRect view = Find.CameraDriver.CurrentViewRect.ExpandedBy(2);
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int made = 0;
            for (int i = 0; i < all.Count && made < MostGlows; i++)
            {
                Pawn p = all[i];
                if (p.Dead || p.pather == null || !p.pather.Moving || !view.Contains(p.Position) || !CesspitFish.IsCrystal(p.Position, map)) continue;
                if (!p.Position.ShouldSpawnMotesAt(map)) continue;
                float size = p.RaceProps != null && p.RaceProps.Humanlike ? 1f : Mathf.Clamp(p.BodySize * 1.4f, 0.35f, 1.6f);
                Glow(map, p.DrawPos, size);
                made++;
            }
        }

        public static void Glow(Map map, Vector3 at, float size)
        {
            FleckCreationData f = FleckMaker.GetDataStatic(at + new Vector3(Rand.Range(-0.25f, 0.25f), 0f, Rand.Range(-0.25f, 0.25f)) * size, map, FleckDefOf.LightningGlow, Rand.Range(1.6f, 2.4f) * size);
            f.instanceColor = Blue;
            f.rotationRate = Rand.Range(-3f, 3f);
            f.velocityAngle = Rand.Range(0, 360);
            f.velocitySpeed = 0.3f;
            map.flecks.CreateFleck(f);
        }
    }

    // the sea fire's trail, on screen, every PitSeaFire.TrailEvery ticks (Surface round 2)
    public class PitSeaFireTrail : MapComponent
    {
        public PitSeaFireTrail(Map map) : base(map) { }

        public override void MapComponentTick()
        {
            if (Find.TickManager.TicksGame % PitSeaFire.TrailEvery != 11) return;
            try { PitSeaFire.Trail(map); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the sea fire's trail: " + e, 81237211); }
        }
    }
}
