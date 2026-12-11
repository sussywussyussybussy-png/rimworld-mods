// THE LAVA NEWT'S HIDE (round 1191). "Pale, firm, faintly hot to the tongue long after it is cooked": its skin keeps
// its heat too. Butchered, a lava newt gives up its hide (OS_PitNewtHide, PitKeepsakes), black and cracked with orange
// that still glows. A colonist with one in their pack is kept warm: a cold bite (PitWays' Chill) does not chill them,
// and on a cesspit layer (and on the surface) any hypothermia they have eases a little every few seconds. From
// PitHunt's 250-tick list (ErrorOnce 81224434). Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitNewtHide
    {
        public const string HideDef = "OS_PitNewtHide";
        public const float Ease = 0.02f;

        public static bool Warms(Pawn p)
        {
            if (p == null || p.inventory == null) return false;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == HideDef) return true;
            return false;
        }

        public static void Tick(Map map)
        {
            if (map == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (cold == null || !Warms(p)) continue;
                cold.Severity -= Ease;
                if (Rand.Chance(0.25f)) FleckMaker.ThrowHeatGlow(p.Position, map, 0.6f);
            }
        }
    }
}
