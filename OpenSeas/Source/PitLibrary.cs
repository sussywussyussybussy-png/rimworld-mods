// READING THE DROWNED BOOKS (round 1165). The drowned library's books are "written in nothing anyone can read"; a clever
// enough diver who stands by a shelf (OS_PitFeature_Bookshelf) long enough makes out something between the lines all
// the same. Each 250 ticks from PitHunt, on the drowned library: a diver with Intellectual 8 or more who keeps within a
// cell and a half of the same shelf for six looks (about half an hour) reads it ("*reading*"), learns from it
// (Intellectual experience) and, once a visit to the layer, learns the next piece of the cesspit's history
// (PitHistory.Learn, "made out, between the lines of a drowned book,"). Each shelf is read once. Per layer map, not saved.
// ErrorOnce 81224417. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLibrary
    {
        public const string Place = "Library", Shelf = "OS_PitFeature_Bookshelf";
        public const int MinSkill = 8, Read = 6;
        public const float Near = 1.5f, Xp = 600f;
        static readonly HashSet<int> readShelves = new HashSet<int>();                       // shelf thing ids
        static readonly HashSet<int> pieceGiven = new HashSet<int>();                        // layer map ids
        static readonly Dictionary<int, KeyValuePair<int, int>> reading = new Dictionary<int, KeyValuePair<int, int>>(); // pawn -> (shelf, looks)

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            ThingDef shelfDef = DefDatabase<ThingDef>.GetNamedSilentFail(Shelf);
            if (shelfDef == null) return;
            List<Thing> shelves = map.listerThings.ThingsOfDef(shelfDef);
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake() || p.skills == null || p.skills.GetSkill(SkillDefOf.Intellectual).Level < MinSkill) { reading.Remove(p.thingIDNumber); continue; }
                Thing at = null;
                for (int j = 0; j < shelves.Count; j++)
                    if (!readShelves.Contains(shelves[j].thingIDNumber) && shelves[j].Position.InHorDistOf(p.Position, Near)) { at = shelves[j]; break; }
                if (at == null) { reading.Remove(p.thingIDNumber); continue; }
                KeyValuePair<int, int> was;
                int n = reading.TryGetValue(p.thingIDNumber, out was) && was.Key == at.thingIDNumber ? was.Value + 1 : 1;
                if (n < Read) { reading[p.thingIDNumber] = new KeyValuePair<int, int>(at.thingIDNumber, n); continue; }
                reading.Remove(p.thingIDNumber);
                readShelves.Add(at.thingIDNumber);
                MoteMaker.ThrowText(p.DrawPos, map, "*reading*", new Color(0.9f, 0.86f, 0.74f), 3f);
                p.skills.Learn(SkillDefOf.Intellectual, Xp);
                if (!pieceGiven.Contains(map.uniqueID) && PitHistory.Known < PitHistory.Lines.Length)
                {
                    pieceGiven.Add(map.uniqueID);
                    PitHistory.Learn(p, "made out, between the lines of a drowned book,");
                }
                else Messages.Message(p.LabelShort + " has stood a long while at a drowned bookshelf, turning the swollen pages. None of it is writing anyone knows, and still they come away thinking.",
                    new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }
    }
}
