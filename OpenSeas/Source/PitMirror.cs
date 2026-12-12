// THE MIRROR FLOOR'S REFLECTIONS (round 1163). "The floor shines like a mirror, and every diver walks on their own
// reflection." Each 250 ticks from PitHunt, on the mirror floor biome:
//  - A diver standing on the mirror floor (OS_PitMirror) may (one chance in forty a look) see their reflection a moment
//    late: it looks up after they have looked down. Once a visit each, with a message and "my reflection was late" (-1).
//  - The pale sole is the one thing there with no reflection: the first time a diver comes within two cells of one on
//    the mirror floor, "*no reflection*" over it and a message, once a visit to the layer.
// Per layer map, not saved. ErrorOnce 81224415.
// LOOKING ONESELF IN THE EYE (round 1556). A diver standing on the mirror floor has a button, "Look into the mirror
// floor" (Button, from CesspitDiving's buttons): they stand still and look down (a wait job of an hour and a little).
// If they stay on the mirror floor without moving for GazeTicks (an hour; PitMapMemory.mirrorGaze), they come to be
// looking themselves in the eye, and make their peace with whatever has been weighing on them most: their worst bad
// memory (the most negative mood memory they have) is gone, with a message naming it, and "looked myself in the eye"
// (+4, 3 days); with no bad memory to put down, "nothing in my own face" (+2). Once a dive each (mirrorLooked).
// Standing still on the mirror floor for an hour is its own risk: the reflections lie flat in it at night.
// Saved with the layer (PitMapMemory). ErrorOnce 81237551 (the gaze), 81237552 (the button). Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitMirror
    {
        public const string Place = "Mirror", Floor = "OS_PitMirror", Sole = "Fish_Pit_PaleSole", Thought = "OS_PitThought_LateReflection";
        public const float Chance = 1f / 40f, SoleNear = 2f;
        static readonly HashSet<string> late = new HashSet<string>();   // map id / pawn id
        static readonly HashSet<int> soleSeen = new HashSet<int>();    // layer maps
        static readonly Color Silver = new Color(0.86f, 0.88f, 0.92f);

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            TerrainDef mirror = DefDatabase<TerrainDef>.GetNamedSilentFail(Floor);
            if (mirror == null) return;
            try { Gazes(map, mirror); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] looking into the mirror floor: " + e, 81237551); }
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake() || p.Position.GetTerrain(map) != mirror) continue;
                string key = map.uniqueID + "/" + p.thingIDNumber;
                if (late.Contains(key) || !Rand.Chance(Chance)) continue;
                late.Add(key);
                MoteMaker.ThrowText(p.DrawPos, map, "*late*", Silver, 3f);
                Messages.Message(p.LabelShort + " looked down at the mirror floor, and their reflection looked up a moment after they did.",
                    new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                PitThoughts.Give(p, Thought);
            }
            if (soleSeen.Contains(map.uniqueID)) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != Sole || f.Position.GetTerrain(map) != mirror) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Position.InHorDistOf(f.Position, SoleNear)) continue;
                    soleSeen.Add(map.uniqueID);
                    MoteMaker.ThrowText(f.DrawPos, map, "*no reflection*", Silver, 3f);
                    Messages.Message("A pale sole slides past " + p.LabelShort + " over the mirror floor, and the floor under it shows nothing at all.",
                        new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
            }
        }

        // ---------------------------------------------------------------- looking oneself in the eye (round 1556)
        public const string LookedThought = "OS_PitThought_LookedInTheEye";
        public const int GazeTicks = 2500;

        static bool OnMirrorFloor(Pawn p)
        {
            if (p == null || !p.Spawned) return false;
            int depth = CesspitLayers.DepthOf(p.Map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return false;
            TerrainDef mirror = DefDatabase<TerrainDef>.GetNamedSilentFail(Floor);
            return mirror != null && p.Position.GetTerrain(p.Map) == mirror;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.IsColonistPlayerControlled || !OnMirrorFloor(p)) return null;
            PitMapMemory mem = PitMapMemory.Of(p.Map);
            if (mem == null) return null;
            Pawn who = p;
            var c = new Command_Action
            {
                defaultLabel = "Look into the mirror floor",
                defaultDesc = "The mirror floor shows whoever stands on it exactly as they are. " + p.LabelShort + " could stand still and look down into it for an hour, until they are looking themselves in the eye, and perhaps put down whatever has been weighing on them most.\n\nThey must not move from the spot until it is done.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitMirrorGaze", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { StartGaze(who); }
                    catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the look-into-the-mirror-floor button: " + e, 81237552); }
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " is down.");
            else if (mem.mirrorLooked.Contains(p.thingIDNumber)) c.Disable(p.LabelShort + " has looked themselves in the eye once already this dive. Once is enough.");
            else if (mem.mirrorGaze.ContainsKey(p.thingIDNumber)) c.Disable(p.LabelShort + " is looking into the floor now.");
            return c;
        }

        static void StartGaze(Pawn p)
        {
            if (!OnMirrorFloor(p) || p.Downed) return;
            PitMapMemory mem = PitMapMemory.Of(p.Map);
            if (mem == null || mem.mirrorLooked.Contains(p.thingIDNumber)) return;
            mem.mirrorGaze[p.thingIDNumber] = Find.TickManager.TicksGame;
            if (p.pather != null) p.pather.StopDead();
            Job j = JobMaker.MakeJob(JobDefOf.Wait_MaintainPosture);
            j.expiryInterval = GazeTicks + 300;
            j.playerForced = true;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
            MoteMaker.ThrowText(p.DrawPos, p.Map, "*looks down*", Silver, 3f);
        }

        static void Gazes(Map map, TerrainDef mirror)
        {
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || mem.mirrorGaze.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            var ids = new List<int>(mem.mirrorGaze.Keys);
            for (int k = 0; k < ids.Count; k++)
            {
                int id = ids[k];
                Pawn p = null;
                for (int i = 0; i < ours.Count && p == null; i++) if (ours[i].thingIDNumber == id) p = ours[i];
                if (p == null) { mem.mirrorGaze.Remove(id); continue; }      // gone up, or away
                if (p.Dead || p.Downed || (p.pather != null && p.pather.Moving) || p.Position.GetTerrain(map) != mirror)
                {
                    mem.mirrorGaze.Remove(id);
                    if (!p.Dead) MoteMaker.ThrowText(p.DrawPos, map, "*looked away*", Silver, 3f);
                    continue;
                }
                if (now - mem.mirrorGaze[id] < GazeTicks) continue;
                mem.mirrorGaze.Remove(id);
                mem.mirrorLooked.Add(id);
                Looked(p);
            }
        }

        static void Looked(Pawn p)
        {
            if (p.needs == null || p.needs.mood == null) return;
            MemoryThoughtHandler memories = p.needs.mood.thoughts.memories;
            Thought_Memory worst = null;
            float low = 0f;
            List<Thought_Memory> all = memories.Memories;
            for (int i = 0; i < all.Count; i++)
            {
                Thought_Memory m = all[i];
                if (m == null || m.def == null || m.def.defName == LookedThought) continue;
                float o = m.MoodOffset();
                if (o < low) { low = o; worst = m; }
            }
            MoteMaker.ThrowText(p.DrawPos, p.Map, "*eye to eye*", Silver, 4f);
            if (worst != null)
            {
                string what = worst.LabelCap;
                memories.RemoveMemory(worst);
                PitThoughts.Give(p, LookedThought, 0);
                Messages.Message(p.LabelShort + " stood on the mirror floor looking down into it until they were looking themselves in the eye, and there, quietly, they put down what had been weighing on them most (" + what + "). It is still down there, under the floor, but it is not on them.",
                    new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                PitThoughts.Give(p, LookedThought, 1);
                Messages.Message(p.LabelShort + " stood on the mirror floor looking down into it until they were looking themselves in the eye, and found nothing in their own face they did not already know. It was restful.",
                    new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }
}
