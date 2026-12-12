// THE BENDS (round 1118). Coming up a layer from layer 3 or deeper as soon as the minute's wait is over, without
// lingering on that layer a second minute, gives the diver the bends (OS_PitBends): aching joints, worse the deeper the
// layer they left, and worse again for each quick climb after it. It wears off within a day. A reason to linger on the
// way up, and to take the slow way home. From CesspitDive's SurfaceUp.
// THE DECOMPRESSION CHAMBER (round 1119): a bed built only on the cesspit's beach (OS_PitDecompressionChamber). The bends
// are tendable, so a diver who has them lies down to be seen to; lying in the chamber, they come out of it many times
// quicker (Building_PitChamber, every rare tick). Not tested in the game. C# 5.
// KNOWING WHEN IT IS SAFE (round 1667). On layer 3 or deeper the Surface button now says who would get the bends if the
// party came up now, and how much longer lets the pressure out (SurfaceNote; or that everyone has lingered long
// enough). And the moment a diver has been on such a layer two minutes, their ears pop ("ears pop", a mote, from
// PitHunt's 250-tick list, Tick), so the safe moment can be seen as well as read. ErrorOnce 81238110-81238111.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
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
                Messages.Message(p.LabelShort + " came up from " + CesspitLayers.Label(fromDepth) + " too quickly and has the bends. Two minutes on each layer on the way up lets the pressure out slowly; the ears pop when it has.",
                    new LookTargets(p), MessageTypeDefOf.NegativeHealthEvent, false);
            }
            else h.Severity += add;
        }

        // Who would come up with the bends if the party surfaced now, for the Surface button (round 1667); null above layer 3.
        public static string SurfaceNote(Map map, int depth)
        {
            CesspitDive d = CesspitDive.Get;
            if (map == null || d == null || depth < 3) return null;
            var bent = new List<string>();
            int longest = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p.Dead || p.Faction != Faction.OfPlayer || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                int on = d.OnLayer(p);
                if (on >= Linger) continue;
                bent.Add(p.LabelShort);
                longest = Mathf.Max(longest, Linger - on);
            }
            if (bent.Count == 0) return "Everyone has lingered here long enough to come up without the bends.";
            return "Coming up now from " + CesspitLayers.Label(depth) + ", " + bent.ToCommaList(true) + " would get the bends. Another "
                + Mathf.CeilToInt(longest / 60f) + "s here lets the pressure out.";
        }

        // Two minutes on layer 3 or deeper: the diver's ears pop, and the climb from here is safe (round 1667).
        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (map == null || d == null || d.Layer != map || d.depth < 3) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                int on = d.OnLayer(p);
                if (on >= Linger && on < Linger + 250) MoteMaker.ThrowText(p.DrawPos, map, "ears pop", new Color(0.75f, 0.9f, 1f), 2.5f);
            }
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
