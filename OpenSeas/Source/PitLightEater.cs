// THE LIGHT-EATERS DARKEN THE GARDEN (round 1140). The light-eater taps the glass garden's flowers with its long thin
// finger at night and drinks the light out of them. Every 250 ticks on a cesspit layer, from PitHunt: at night, each
// light-eater beside a lit glass flower (within 1.5 cells) drinks it, and that flower goes dark ("sip" over it now and
// then) until dawn, when every flower drunk dark lights again. So the garden goes dark in trails behind them as the
// night goes on. The glass flower's glower is CompGlower_GlassFlower (its ShouldBeLitNow asks Dark). Kept per map,
// not saved: a game loaded in the night has its garden lit again. ErrorOnce 81224396. Not tested in the game. C# 5.
// Round 1645, the drunk flowers look dark: a glass flower drunk dark is drawn dark too (Building_PitGlassFlower, the
// glass flower's thing class now: its cups black and its glass smoky, art Features/GlassFlowerDark, each the twin of
// its lit one) until dawn, and says so when it is looked at. The first time a light-eater drinks one on a layer while a
// diver is there, a message says what has happened. ErrorOnce 81238000 (the dark picture).
using System;
using System.Collections.Generic;
using System.Linq;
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

    // round 1645: the glass flower drawn dark while a light-eater has drunk its light (its art in GlassFlowerDark A to C
    // matches GlassFlower A to C, so Graphic_Random picks each flower's own twin)
    public class Building_PitGlassFlower : Building
    {
        static Graphic dark;
        static bool darkFailed;

        static Graphic Dark(ThingDef def)
        {
            if (dark != null || darkFailed) return dark;
            try
            {
                if (ContentFinder<Texture2D>.GetAllInFolder("OpenSeas/Cesspit/Features/GlassFlowerDark").Any())
                    dark = GraphicDatabase.Get<Graphic_Random>("OpenSeas/Cesspit/Features/GlassFlowerDark", ShaderDatabase.Cutout, def.graphicData.drawSize, Color.white);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drunk glass flowers' picture: " + e, 81238000); }
            if (dark == null) darkFailed = true;
            return dark;
        }

        public override void Print(SectionLayer layer)
        {
            Graphic g = PitLightEater.Dark(this) ? Dark(def) : null;
            if (g == null) { base.Print(layer); return; }
            g.Print(layer, this, 0f);
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            if (!PitLightEater.Dark(this)) return b;
            string s = "A light-eater has drunk its light. It will light again at dawn.";
            return b.NullOrEmpty() ? s : b + "\n" + s;
        }
    }

    public static class PitLightEater
    {
        public const string Eater = "Fish_Pit_Lighteater", Flower = "OS_PitFeature_GlassFlower";
        public const float Reach = 1.5f;
        static readonly HashSet<int> drunk = new HashSet<int>();
        static Map last;
        static bool told;                                   // round 1645: the message, once a layer

        public static bool Dark(Thing t) { return t != null && drunk.Contains(t.thingIDNumber); }

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (map != last) { drunk.Clear(); last = map; told = false; }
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
                    if (!told && map.mapPawns.FreeColonistsSpawnedCount > 0)
                    {
                        told = true;
                        Messages.Message("A light-eater aye-aye has tapped a glass flower with its long finger and drunk the light out of it. The flower has gone dark, and will stay dark until dawn.",
                            new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                    }
                    break;      // one flower a time
                }
            }
        }

        static void Relight(Thing t, Map map)
        {
            ThingWithComps tc = t as ThingWithComps;
            CompGlower g = tc == null ? null : tc.GetComp<CompGlower>();
            if (g != null) g.UpdateLit(map);
            if (t is Building_PitGlassFlower && t.Spawned) map.mapDrawer.MapMeshDirty(t.Position, (ulong)MapMeshFlagDefOf.Things);     // round 1645: drawn dark, or lit again
        }
    }
}
