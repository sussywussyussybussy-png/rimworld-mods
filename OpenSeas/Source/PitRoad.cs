// THE LEVIATHAN'S ROAD SHAKES (round 1145). Something enormous still passes along the trench, far below. Each 250 ticks
// on a layer that is the leviathan's road, from PitHunt, while a colonist is there: one chance in sixty by day and one
// in twenty-five by night (it goes about at night), the ground shakes. The screen shakes if it is looked at, a message
// says so, dust goes up round every diver, divers stagger a moment, and up to a dozen loose things lying on the floor
// slide a cell along. Nothing is hurt. ErrorOnce 81224400.
// THE PILOTFISH'S OMEN (round 1146). Pilotfish swim ahead of the leviathan. By day, the first time a diver comes within
// ten cells of a pilotfish on the road, a message: they are an omen, and the leviathan will pass tonight. And it does:
// that night, if no leviathan is on the layer, one comes in from near the edge (once), with a message, and the road
// shakes at once. Remembered per layer map, not saved. ErrorOnce 81224401.
// THE RUMBLE (round 1196): each shake is heard, a deep rumble with stones rattling (OS_Pit_Rumble, two clips from
// Source/AudioGen/cloud/PitRumbleAudio.py).
// Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitRoad
    {
        public const string Place = "Leviathan";
        public const float DayChance = 1f / 60f, NightChance = 1f / 25f;
        public const int Loose = 12;
        static readonly string[] says =
        {
            "The ground shakes along the leviathan's road: something enormous is passing far below. Loose things slide.",
            "The road trembles under the divers, a long slow shudder from one end to the other, and the bones on either side rattle.",
            "Far below, something drags itself along the trench. The floor shakes, and settles."
        };

        public const string Pilot = "Fish_Pit_Pilotfish", Leviathan = "Fish_Pit_Leviathan", Rumble = "OS_Pit_Rumble";
        public const float OmenSight = 10f;
        static readonly HashSet<int> omened = new HashSet<int>(), came = new HashSet<int>();     // layer maps

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            bool night = PitBiomes.NightNow();
            try { if (!night) Omen(map, ours); else if (Comes(map)) { Shake(map, ours); return; } }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the pilotfish's omen: " + e, 81237043); }
            if (!Rand.Chance(night ? NightChance : DayChance)) return;
            Shake(map, ours);
        }

        static void Omen(Map map, IReadOnlyList<Pawn> ours)
        {
            if (omened.Contains(map.uniqueID)) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != Pilot) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    if (!ours[j].Position.InHorDistOf(f.Position, OmenSight)) continue;
                    omened.Add(map.uniqueID);
                    Messages.Message(ours[j].LabelShort + " has seen pilotfish on the road, a striped school swimming ahead of nothing. They go before the leviathan: it will pass along the road tonight.",
                        new LookTargets(f), MessageTypeDefOf.ThreatSmall, false);
                    return;
                }
            }
        }

        // the night after the omen: the leviathan comes, once, if it is not here already
        static bool Comes(Map map)
        {
            if (!omened.Contains(map.uniqueID) || came.Contains(map.uniqueID)) return false;
            came.Add(map.uniqueID);
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == Leviathan) return false;
            }
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(Leviathan);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (info == null || info.kind == null) return false;
            IntVec3 at = IntVec3.Invalid;
            for (int tries = 0; tries < 120 && !at.IsValid; tries++)
            {
                IntVec3 c = CellFinder.RandomCell(map);
                int fromEdge = Mathf.Min(Mathf.Min(c.x, map.Size.x - 1 - c.x), Mathf.Min(c.z, map.Size.z - 1 - c.z));
                if (fromEdge <= 8 && CesspitFish.Swims(c, map) && !c.Fogged(map)) at = c;
            }
            if (!at.IsValid) return false;
            Pawn p = PawnGenerator.GeneratePawn(info.kind, null);
            if (p == null) return false;
            int grade = FishGrade.RollGrade();
            FishGrade.Give(p, grade, FishGrade.RollLook(grade));
            GenSpawn.Spawn(p, at, map, Rot4.Random);
            Messages.Message("Night on the road, and the pilotfish were right: the leviathan has come, along the trench from the dark.",
                new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
            return true;
        }

        static void Shake(Map map, IReadOnlyList<Pawn> ours)
        {
            if (Find.CurrentMap == map) Find.CameraDriver.shaker.DoShake(1.2f);
            SoundDef rumble = DefDatabase<SoundDef>.GetNamedSilentFail(Rumble);            // the deep rumble (round 1196)
            if (rumble != null && ours.Count > 0) try { rumble.PlayOneShot(new TargetInfo(ours[0].Position, map)); } catch { }
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 1.6f, new Color(0.5f, 0.47f, 0.42f));
                if (p.stances != null && p.stances.stagger != null) p.stances.stagger.StaggerFor(90);
            }
            List<Thing> items = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            int moved = 0;
            for (int tries = 0; tries < 40 && moved < Loose && items.Count > 0; tries++)
            {
                Thing t = items[Rand.Range(0, items.Count)];
                if (t == null || !t.Spawned || t.def.category != ThingCategory.Item) continue;
                IntVec3 to = t.Position + GenAdj.AdjacentCells[Rand.Range(0, 8)];
                if (!to.InBounds(map) || !to.Standable(map) || to.GetFirstItem(map) != null) continue;
                t.DeSpawn();
                GenSpawn.Spawn(t, to, map);
                moved++;
            }
            Messages.Message(says[Rand.Range(0, says.Length)], MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
