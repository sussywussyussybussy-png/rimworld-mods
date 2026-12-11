// THE BENDS (round 1118). Coming up a layer from layer 3 or deeper as soon as the minute's wait is over, without
// lingering on that layer a second minute, gives the diver the bends (OS_PitBends): aching joints, worse the deeper the
// layer they left, and worse again for each quick climb after it. It wears off within a day. A reason to linger on the
// way up, and to take the slow way home. From CesspitDive's SurfaceUp.
// THE DECOMPRESSION CHAMBER (round 1119): a bed built only on the cesspit's beach (OS_PitDecompressionChamber). The bends
// are tendable, so a diver who has them lies down to be seen to; lying in the chamber, they come out of it many times
// quicker (Building_PitChamber, every rare tick). Not tested in the game. C# 5.
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBends
    {
        public const string Def = "OS_PitBends";
        public const int Linger = CesspitDive.SurfaceWait * 2;     // on a layer this long, the climb from it is slow enough

        public static void Ascent(Pawn p, int fromDepth, int onLayer)
        {
            if (p == null || p.Dead || p.health == null || fromDepth < 3 || onLayer >= Linger) return;
            if (p.RaceProps == null || !p.RaceProps.Humanlike) return;
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail(Def);
            if (def == null) return;
            float add = 0.06f * (fromDepth - 2);
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(def);
            if (h == null)
            {
                h = HediffMaker.MakeHediff(def, p);
                h.Severity = add;
                p.health.AddHediff(h);
                Messages.Message(p.LabelShort + " came up from " + CesspitLayers.Label(fromDepth) + " too quickly and has the bends. Lingering a while on each layer on the way up lets the pressure out slowly.",
                    new LookTargets(p), MessageTypeDefOf.NegativeHealthEvent, false);
            }
            else h.Severity += add;
        }
    }

    public class Building_PitChamber : Building_Bed
    {
        public const float PerRareTick = 0.025f;        // about six a day: the worst of it gone in four hours

        public override void TickRare()
        {
            base.TickRare();
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail(PitBends.Def);
            if (def == null) return;
            foreach (Pawn p in CurOccupants)
            {
                if (p == null || p.health == null) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(def);
                if (h == null) continue;
                h.Severity -= PerRareTick;
                if (h.Severity <= 0.001f) p.health.RemoveHediff(h);
            }
        }
    }
}
