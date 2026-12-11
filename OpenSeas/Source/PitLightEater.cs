// THE LIGHT-EATERS DARKEN THE GARDEN (round 1140). The light-eater taps the glass garden's flowers with its long thin
// finger at night and drinks the light out of them. Every 250 ticks on a cesspit layer, from PitHunt: at night, each
// light-eater beside a lit glass flower (within 1.5 cells) drinks it, and that flower goes dark ("sip" over it now and
// then) until dawn, when every flower drunk dark lights again. So the garden goes dark in trails behind them as the
// night goes on. The glass flower's glower is CompGlower_GlassFlower (its ShouldBeLitNow asks Dark). Kept per map,
// not saved: a game loaded in the night has its garden lit again. ErrorOnce 81224396. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompGlower_GlassFlower : CompGlower
    {
        protected override bool ShouldBeLitNow
        {
            get { return base.ShouldBeLitNow && !PitLightEater.Dark(parent); }
        }
    }

    public static class PitLightEater
    {
        public const string Eater = "Fish_Pit_Lighteater", Flower = "OS_PitFeature_GlassFlower";
        public const float Reach = 1.5f;
        static readonly HashSet<int> drunk = new HashSet<int>();
        static Map last;

        public static bool Dark(Thing t) { return t != null && drunk.Contains(t.thingIDNumber); }

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { drunk.Clear(); last = map; }
            List<Thing> flowers = null;
            ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(Flower);
            if (fd == null) return;
            if (!PitBiomes.NightNow())
            {
                if (drunk.Count == 0) return;
                flowers = map.listerThings.ThingsOfDef(fd);
                drunk.Clear();
                for (int i = 0; i < flowers.Count; i++) Relight(flowers[i], map);
                return;
            }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Eater) continue;
                if (flowers == null) flowers = map.listerThings.ThingsOfDef(fd);
                for (int j = 0; j < flowers.Count; j++)
                {
                    Thing fl = flowers[j];
                    if (drunk.Contains(fl.thingIDNumber) || !fl.Position.InHorDistOf(f.Position, Reach)) continue;
                    drunk.Add(fl.thingIDNumber);
                    Relight(fl, map);
                    if (Rand.Chance(0.35f)) MoteMaker.ThrowText(f.DrawPos, map, "sip", new Color(0.75f, 0.7f, 0.9f), 2f);
                    break;      // one flower a time
                }
            }
        }

        static void Relight(Thing t, Map map)
        {
            ThingWithComps tc = t as ThingWithComps;
            CompGlower g = tc == null ? null : tc.GetComp<CompGlower>();
            if (g != null) g.UpdateLit(map);
        }
    }
}
