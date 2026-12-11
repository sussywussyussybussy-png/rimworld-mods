// TAKEN INTO THE TAR (round 1182). The tar crocodile "lies in the tar pits at night with only its eyes showing, and it
// takes divers who come close". Each 250 ticks from PitHunt, on any layer:
//  - A tar crocodile beside a downed colonist who is not in tar drags them into the nearest tar (OS_PitTar) within four
//    cells, with a message. Once per crocodile a visit.
//  - A colonist lying downed in tar is sinking (OS_PitTarSinking): it grows every look while they lie there, and kills
//    in about four hours. Carried out, or standing again, or out of the tar, it is gone at once. Somebody has to go in
//    after them. ErrorOnce 81224429. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitTarCroc
    {
        public const string Croc = "Fish_Pit_TarCroc", Sinking = "OS_PitTarSinking";
        public const float DragRange = 4f, SinkPerLook = 0.025f;
        static readonly HashSet<int> dragged = new HashSet<int>();      // crocodiles that have taken someone

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            TerrainDef tar = DefDatabase<TerrainDef>.GetNamedSilentFail(PitTarPools.Tar);
            HediffDef sink = DefDatabase<HediffDef>.GetNamedSilentFail(Sinking);
            if (tar == null || sink == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++) Sink(ours[i], map, tar, sink);
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != Croc || dragged.Contains(f.thingIDNumber)) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (!p.Downed || p.Dead || !p.Spawned || p.Position.GetTerrain(map) == tar || !p.Position.AdjacentTo8WayOrInside(f.Position)) continue;
                    IntVec3 to = NearestTar(p.Position, map, tar);
                    if (!to.IsValid) continue;
                    dragged.Add(f.thingIDNumber);
                    p.Position = to;
                    p.Notify_Teleported(true, true);
                    FleckMaker.ThrowDustPuffThick(to.ToVector3Shifted(), map, 1.4f, new Color(0.1f, 0.08f, 0.06f, 0.8f));
                    Messages.Message("The tar crocodile has dragged " + p.LabelShort + " into the tar. They are sinking: somebody has to go in and pull them out.",
                        new LookTargets(p), MessageTypeDefOf.ThreatBig, false);
                    break;
                }
            }
        }

        static void Sink(Pawn p, Map map, TerrainDef tar, HediffDef sink)
        {
            if (p.Dead || p.health == null) return;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(sink);
            bool sinking = p.Spawned && p.Downed && p.Position.GetTerrain(map) == tar;
            if (!sinking) { if (h != null) p.health.RemoveHediff(h); return; }
            if (h == null)
            {
                h = HediffMaker.MakeHediff(sink, p);
                h.Severity = SinkPerLook;
                p.health.AddHediff(h);
                MoteMaker.ThrowText(p.DrawPos, map, "sinking!", new Color(0.9f, 0.5f, 0.3f), 3f);
            }
            else h.Severity += SinkPerLook;
        }

        static IntVec3 NearestTar(IntVec3 from, Map map, TerrainDef tar)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(from, DragRange, false))
                if (c.InBounds(map) && c.GetTerrain(map) == tar && c.GetFirstPawn(map) == null && c.Standable(map)) return c;
            return IntVec3.Invalid;
        }
    }
}
