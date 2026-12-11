// SUIT WEAR (round 1210). Down the hole to a layer whose pressure is two or more past what a diver can stand, their
// suit (the worn pit gear that adds the most pressure, or air) takes a seventh of its hit points ("*creak*", a
// message). A suit under 40% of its hit points is cracked: its wearer uses air twice as fast (CesspitBody, in the air
// step and in AirLeft), and the inspect line of air shows it. Mend a suit as any apparel is mended. From
// CesspitDiving.Deeper, ErrorOnce 81224442. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitSuitWear
    {
        public const float Past = 2f, Wear = 1f / 7f, Cracked = 0.4f, CrackedLeak = 2f;

        // the suit: the worn pit gear that adds the most pressure (or, with none, air)
        public static Apparel Suit(Pawn p)
        {
            if (p == null || p.apparel == null) return null;
            Apparel best = null;
            float score = 0f;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++)
            {
                PitGear g = worn[i].def.GetModExtension<PitGear>();
                if (g == null || !worn[i].def.useHitPoints) continue;
                float s = g.pressure * 1000f + g.air;
                if (s > score) { score = s; best = worn[i]; }
            }
            return best;
        }

        public static bool IsCracked(Pawn p)
        {
            Apparel s = Suit(p);
            return s != null && s.HitPoints < s.MaxHitPoints * Cracked;
        }

        // how much faster than usual a diver uses air (a cracked suit leaks)
        public static float Leak(Pawn p) { return IsCracked(p) ? CrackedLeak : 1f; }

        public static void Dove(List<Pawn> party, int depth)
        {
            float pressure = CesspitLayers.Pressure(depth);
            for (int i = 0; i < party.Count; i++)
            {
                Pawn p = party[i];
                if (p == null || p.Dead || !p.Spawned || !p.IsColonist) continue;
                if (pressure < CesspitBody.Rating(p) + Past) continue;
                Apparel s = Suit(p);
                if (s == null) continue;
                bool was = IsCracked(p);
                s.HitPoints = Mathf.Max(1, s.HitPoints - Mathf.CeilToInt(s.MaxHitPoints * Wear));
                MoteMaker.ThrowText(p.DrawPos, p.Map, "*creak*", 2.5f);
                if (!was && IsCracked(p))
                    Messages.Message(p.LabelShort + "'s " + s.def.label + " has cracked under the weight of the water. It leaks: they use air twice as fast until it is mended.", p, MessageTypeDefOf.NegativeEvent, false);
                else
                    Messages.Message("The depth is too much for " + p.LabelShort + "'s " + s.def.label + ": it creaks, and gives a little.", p, MessageTypeDefOf.CautionInput, false);
            }
        }
    }
}
