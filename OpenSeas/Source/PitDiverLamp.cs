// THE DIVER'S LAMP (round 1193). A diver's lamp (OS_PitDiverLamp, made at a machining table) carried in a colonist's
// pack lights the way at night on a cesspit layer: a warm white light of radius 6 goes with them (OS_PitDiverLight,
// moved to where they are every 250 ticks, as PitLiveLight moves the creatures' lights). But a light in the dark is
// seen: at night, the hunters see a diver with a lit lamp from LitSight times as far (PitHunt). A button on the
// colonist, "Lamp: lit" / "Lamp: dark", puts it out to go dark and slip by, and lights it again. Lamps start lit;
// which are put out is kept for the session only (a loaded game has them lit).
// DRAWN TO THE LAMP (round 1205): at night the small wild things of a layer that do not hunt (a body under half a
// person's, as the sea angels, comb jellies and shrimp are) come in to a lit lamp from up to 12 cells, as moths do,
// one look in three each, until six of them hang round it: a little drifting cloud about the diver. The first time
// on a layer a message says so. From PitHunt's 250-tick list,
// ErrorOnce 81224435 and 81224436. Not tested in the game. C# 5.
// Round 1636: the lights and the lamps put out belong to one game. Loading another (or the same save again) used to
// keep the old game's lights in the list, so the loaded map's own leftover light was never swept and went on glowing
// where the diver had stood.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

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

        public static bool Lit(Pawn p) { if (!Has(p)) return false; Fresh(); return !dark.Contains(p.thingIDNumber); }
        // THE LANTERN THIEF (PitLeviathans.cs): its snuff puts a lamp out, as the button does
        public static void PutOut(Pawn p) { if (p == null) return; Fresh(); dark.Add(p.thingIDNumber); }

        // PitHunt: at night a lit lamp is seen from further off
        public static float Seen(Pawn d, bool night)
        {
            return night && Lit(d) ? LitSight : 1f;
        }

        public const float MothReach = 12f, MothSize = 0.5f;
        public const int MothCloud = 6;
        static readonly HashSet<int> toldMoths = new HashSet<int>();      // layer maps where the cloud has been told
        static Game game;                                                 // round 1636: the game these belong to

        static void Fresh()
        {
            if (Current.Game != game) { game = Current.Game; byMap.Clear(); dark.Clear(); toldMoths.Clear(); }
        }

        static bool Moth(FishPawn f)
        {
            return f != null && f.Spawned && !f.Dead && !f.Downed && f.Faction == null && f.Fish != null && !f.InMentalState && f.BodySize <= MothSize
                && PitCreatures.Sight(f.Fish.defName, true) <= 0f && PitCreatures.Sight(f.Fish.defName, false) <= 0f;
        }

        // the small things come in to a lit lamp at night, until a little cloud hangs round it
        static void Moths(Map map, Pawn p)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var near = new List<FishPawn>();
            int round = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Moth(f) || !f.Position.InHorDistOf(p.Position, MothReach)) continue;
                if (f.Position.InHorDistOf(p.Position, 3f)) round++; else near.Add(f);
            }
            for (int i = 0; i < near.Count && round < MothCloud; i++)
            {
                FishPawn f = near[i];
                if (!Rand.Chance(0.35f)) continue;
                if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell.InHorDistOf(p.Position, 3f)) { round++; continue; }
                IntVec3 to = IntVec3.Invalid;
                for (int k = 0; k < 8 && !to.IsValid; k++)
                {
                    IntVec3 c = p.Position + GenRadial.RadialPattern[Rand.Range(1, GenRadial.NumCellsInRadius(2.5f))];
                    if (c.InBounds(map) && c.Standable(map)) to = c;
                }
                if (!to.IsValid || !f.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) continue;
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobCondition.InterruptForced);
                round++;
                if (!toldMoths.Contains(map.uniqueID))
                {
                    toldMoths.Add(map.uniqueID);
                    Messages.Message("Little things are coming in out of the dark to " + p.LabelShort + "'s lamp, the way moths come to a window.", p, MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || !Has(p)) return null;
            if (CesspitLayers.DepthOf(p.Map) < 1) return null;
            Fresh();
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
            Fresh();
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
                Moths(map, p);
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
