// THE SHOAL BOILS (round 1156). On the cesspit's own sea, at dawn and at dusk (the hour from 6 and from 19), one day in
// two, a shoal of glass minnows comes up in the shallow crystal water near the beach and boils there for an hour: the
// water froths silver over a patch of it (splashes every few seconds), six to ten glass minnows are in it, and a
// message says so if anyone is on the map. While it boils, the cesspit's fishing (PitShoreFishing) lands a full catch
// instead of half: a reason to have a fisher on the beach at dawn. From PitHunt's 250-tick list on the surface. Kept
// per map, not saved. ErrorOnce 81224408. Not tested in the game. C# 5.
// round 1484: on the evening before a sea-fire night the dusk boil lasts two hours, on into the dark, and froths
// blue light there instead of silver (PitSeaFire.Glow).
// round 1608: by day the gulls come down on it, wheel over it and dive into it (PitGulls.cs).
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitBoil
    {
        public const string Minnow = "Fish_Pit_GlassMinnow";
        public const int Lasts = 2500;
        public const float Chance = 0.5f, Spread = 4f;
        static readonly Dictionary<int, int> until = new Dictionary<int, int>();       // surface map id -> tick the boil ends
        static readonly Dictionary<int, IntVec3> at = new Dictionary<int, IntVec3>();
        static readonly Dictionary<int, int> tried = new Dictionary<int, int>();       // map id -> the half-day last tried

        public static bool Boiling(Map map)
        {
            int u;
            return map != null && until.TryGetValue(map.uniqueID, out u) && Find.TickManager.TicksGame < u;
        }

        // where the shoal is boiling now, or Invalid (round 1608: the gulls come to it, PitGulls.cs)
        public static IntVec3 Where(Map map)
        {
            IntVec3 c;
            return Boiling(map) && at.TryGetValue(map.uniqueID, out c) ? c : IntVec3.Invalid;
        }

        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map)) return;
            int now = Find.TickManager.TicksGame;
            if (Boiling(map)) { Froth(map, at[map.uniqueID]); return; }
            int h = GenLocalDate.HourOfDay(map);
            if (h != 6 && h != 19) return;
            int half = GenDate.DaysPassed * 2 + (h == 19 ? 1 : 0), t;
            if (tried.TryGetValue(map.uniqueID, out t) && t == half) return;
            tried[map.uniqueID] = half;
            if (!Rand.Chance(Chance)) return;
            IntVec3 c;
            if (!Spot(map, out c)) return;
            bool intoFire = h == 19 && PitSeaFire.Coming();                          // the sea fire keeps it going into the dark
            until[map.uniqueID] = now + (intoFire ? Lasts * 2 : Lasts);
            at[map.uniqueID] = c;
            Shoal(map, c);
            Froth(map, c);
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message(intoFire
                    ? "A shoal of glass minnows has come up in the shallows by the beach, and the water boils silver with them. The sea fire is in tonight: they will go on boiling into the dark, blue, and fishing there will be good for two hours."
                    : "A shoal of glass minnows has come up in the shallows by the beach, and the water boils silver with them. Fishing there will be good for an hour.",
                    new LookTargets(new TargetInfo(c, map)), MessageTypeDefOf.PositiveEvent, false);
        }

        // shallow crystal water with land within six cells
        static bool Spot(Map map, out IntVec3 c)
        {
            for (int tries = 0; tries < 300; tries++)
            {
                IntVec3 x = CellFinder.RandomCell(map);
                if (!CesspitFish.IsCrystal(x, map) || x.GetTerrain(map).defName != Cesspit.WaterDef || !x.Standable(map)) continue;
                bool shore = false;
                for (int k = 0; k < GenRadial.NumCellsInRadius(6f) && !shore; k++)
                {
                    IntVec3 y = x + GenRadial.RadialPattern[k];
                    if (y.InBounds(map) && !y.GetTerrain(map).IsWater && y.Standable(map)) shore = true;
                }
                if (!shore) continue;
                c = x;
                return true;
            }
            c = IntVec3.Invalid;
            return false;
        }

        static void Shoal(Map map, IntVec3 c)
        {
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Minnow);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return;
            int n = Rand.RangeInclusive(6, 10);
            for (int i = 0; i < n; i++)
            {
                IntVec3 x = c + GenRadial.RadialPattern[Rand.Range(0, GenRadial.NumCellsInRadius(Spread))];
                if (!CesspitFish.Swims(x, map)) continue;
                Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
                if (p == null) return;
                int grade = FishGrade.RollGrade();
                FishGrade.Give(p, grade, FishGrade.RollLook(grade));
                GenSpawn.Spawn(p, x, map, Rot4.Random);
            }
        }

        static void Froth(Map map, IntVec3 c)
        {
            if (Rand.Chance(0.6f))                                                     // heard (round 1198, PitWaterAudio.py)
            {
                SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_ShoalSplash");
                if (s != null) try { s.PlayOneShot(new TargetInfo(c, map)); } catch { }
            }
            bool fire = PitSeaFire.Tonight();                                         // past dusk on a sea-fire night it froths blue (round 1484)
            for (int i = 0; i < 4; i++)
            {
                IntVec3 x = c + GenRadial.RadialPattern[Rand.Range(0, GenRadial.NumCellsInRadius(Spread))];
                if (!x.InBounds(map) || !x.ShouldSpawnMotesAt(map)) continue;
                if (fire) PitSeaFire.Glow(map, x.ToVector3Shifted(), 1.3f);
                else FleckMaker.ThrowDustPuffThick(x.ToVector3Shifted(), map, 1.1f, new Color(0.85f, 0.95f, 1f, 0.8f));
            }
        }
    }
}
