// THE VENTS' CURRENT (round 1236). Now and then on the brine vents (one look in 120 while none runs, about twice a day)
// the hot water rising from the vents draws a current across the floor toward the hole, for about half an hour (1500
// ticks): a message says so, and every other look (500 ticks) each diver on their feet is tugged a cell toward the
// hole ("*tug*"), never onto it, unless they wear weighted boots (StatPart_PitBoots), which hold them where they stand. Per layer
// map, not saved. From PitVents.Tick. ErrorOnce 81224459. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitVentCurrent
    {
        public const float StartChance = 1f / 120f;
        public const int Lasts = 1500;
        static readonly Dictionary<int, int> until = new Dictionary<int, int>();    // layer map id -> current ends

        public static void Tick(Map map, IReadOnlyList<Pawn> ours)
        {
            int now = Find.TickManager.TicksGame;
            int end;
            if (!until.TryGetValue(map.uniqueID, out end) || now >= end)
            {
                if (!Rand.Chance(StartChance)) return;
                Thing h = CesspitDiving.HoleOn(map);
                if (h == null) return;
                end = now + Lasts;
                until[map.uniqueID] = end;
                Messages.Message("The vents are breathing hard: a warm current has started across the floor toward the hole. Weighted boots would hold a diver where they stand.", new LookTargets(h), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (now % 500 >= 250) return;
            Thing hole = CesspitDiving.HoleOn(map);
            if (hole == null) return;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p == null || p.Dead || p.Downed || !p.Spawned || Booted(p)) continue;
                IntVec3 d = hole.Position - p.Position;
                if (d.LengthHorizontalSquared <= 4) continue;
                IntVec3 step = new IntVec3(System.Math.Sign(d.x), 0, System.Math.Sign(d.z));
                IntVec3 to = p.Position + step;
                if (!to.InBounds(map) || !to.Standable(map) || to == hole.Position || to.GetFirstPawn(map) != null) continue;
                p.Position = to;
                p.Notify_Teleported(false, false);
                MoteMaker.ThrowText(p.DrawPos, map, "*tug*", new Color(1f, 0.75f, 0.55f), 1.5f);
            }
        }

        static bool Booted(Pawn p)
        {
            if (p.apparel == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (worn[i].def.defName == StatPart_PitBoots.BootsDef) return true;
            return false;
        }
    }
}
