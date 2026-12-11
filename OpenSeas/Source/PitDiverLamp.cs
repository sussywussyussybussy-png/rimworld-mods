// THE DIVER'S LAMP (round 1193). A diver's lamp (OS_PitDiverLamp, made at a machining table) carried in a colonist's
// pack lights the way at night on a cesspit layer: a warm white light of radius 6 goes with them (OS_PitDiverLight,
// moved to where they are every 250 ticks, as PitLiveLight moves the creatures' lights). But a light in the dark is
// seen: at night, the hunters see a diver with a lit lamp from LitSight times as far (PitHunt). A button on the
// colonist, "Lamp: lit" / "Lamp: dark", puts it out to go dark and slip by, and lights it again. Lamps start lit;
// which are put out is kept for the session only (a loaded game has them lit). From PitHunt's 250-tick list,
// ErrorOnce 81224435 and 81224436. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitDiverLamp
    {
        public const string LampDef = "OS_PitDiverLamp", LightDef = "OS_PitDiverLight";
        public const float LitSight = 1.4f;
        static readonly HashSet<int> dark = new HashSet<int>();                                   // colonists whose lamp is put out
        static readonly Dictionary<int, Dictionary<int, Thing>> byMap = new Dictionary<int, Dictionary<int, Thing>>();   // map -> colonist -> light

        public static bool Has(Pawn p)
        {
            if (p == null || p.inventory == null) return false;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == LampDef) return true;
            return false;
        }

        static bool Lit(Pawn p) { return Has(p) && !dark.Contains(p.thingIDNumber); }

        // PitHunt: at night a lit lamp is seen from further off
        public static float Seen(Pawn d, bool night)
        {
            return night && Lit(d) ? LitSight : 1f;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || !Has(p)) return null;
            if (CesspitLayers.DepthOf(p.Map) < 1) return null;
            bool on = !dark.Contains(p.thingIDNumber);
            return new Command_Action
            {
                defaultLabel = on ? "Lamp: lit" : "Lamp: dark",
                defaultDesc = on
                    ? p.LabelShort + "'s lamp is lit: at night on a layer it lights the way, but the hunters see it from further off. Put it out to go dark."
                    : p.LabelShort + "'s lamp is out: in the dark nothing sees it. Light it again to see by.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitDiverLamp", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    if (dark.Contains(p.thingIDNumber)) dark.Remove(p.thingIDNumber); else dark.Add(p.thingIDNumber);
                    if (p.Spawned) MoteMaker.ThrowText(p.DrawPos, p.Map, dark.Contains(p.thingIDNumber) ? "*dark*" : "*lit*", 2f);
                }
            };
        }

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            ThingDef ld = DefDatabase<ThingDef>.GetNamedSilentFail(LightDef);
            if (ld == null) return;
            Dictionary<int, Thing> lights;
            if (!byMap.TryGetValue(map.uniqueID, out lights))
            {
                lights = new Dictionary<int, Thing>();
                byMap[map.uniqueID] = lights;
                List<Thing> old = new List<Thing>(map.listerThings.ThingsOfDef(ld));       // left lying from before a load
                for (int i = 0; i < old.Count; i++) Out(old[i]);
            }
            bool night = PitBiomes.NightNow();
            var keep = new HashSet<int>();
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count && night; i++)
            {
                Pawn p = ours[i];
                if (!Lit(p)) continue;
                keep.Add(p.thingIDNumber);
                Thing l;
                if (lights.TryGetValue(p.thingIDNumber, out l) && l != null && l.Spawned)
                {
                    if (l.Position == p.Position) continue;
                    l.DeSpawn();
                    GenSpawn.Spawn(l, p.Position, map);
                    continue;
                }
                l = GenSpawn.Spawn(ThingMaker.MakeThing(ld), p.Position, map);
                lights[p.thingIDNumber] = l;
            }
            List<int> gone = null;
            foreach (KeyValuePair<int, Thing> kv in lights)
                if (!keep.Contains(kv.Key)) { if (gone == null) gone = new List<int>(); gone.Add(kv.Key); }
            if (gone != null) for (int i = 0; i < gone.Count; i++) { Out(lights[gone[i]]); lights.Remove(gone[i]); }
        }

        static void Out(Thing l)
        {
            if (l != null && !l.Destroyed) l.Destroy(DestroyMode.Vanish);
        }
    }
}
