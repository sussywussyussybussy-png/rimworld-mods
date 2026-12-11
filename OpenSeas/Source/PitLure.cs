// THE LAMP-JAW'S LURE (round 1133). "It waits in the dark of the twilight shelf for whatever comes to look at the light.
// Divers have." A diver who comes within two steps of a lamp-jaw, in its sight, has come to look at the little lamp,
// and the mouth behind it strikes first: a bite and a moment's stun ("lured!"), before any fight starts. Once for each
// lamp-jaw and each diver. Every 250 ticks on a cesspit layer, from PitHunt. Its dishes glow yellow (PitGlow).
// ErrorOnce 81224389. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLure
    {
        public const string LampJaw = "Fish_Pit_LampJaw";
        public const float Reach = 2.2f;
        public const int StunTicks = 45;
        static readonly HashSet<long> lured = new HashSet<long>();

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != LampJaw) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || !p.Spawned || !p.Position.InHorDistOf(f.Position, Reach) || !GenSight.LineOfSight(f.Position, p.Position, map)) continue;
                    long key = ((long)f.thingIDNumber << 32) | (uint)p.thingIDNumber;
                    if (lured.Contains(key)) continue;
                    if (lured.Count > 2000) lured.Clear();
                    lured.Add(key);
                    Strike(f, p);
                }
            }
        }

        static void Strike(FishPawn f, Pawn p)
        {
            MoteMaker.ThrowText(p.DrawPos, p.Map, "lured!", new Color(1f, 0.85f, 0.45f), 3f);
            p.TakeDamage(new DamageInfo(DamageDefOf.Bite, 7f, 0f, -1f, f));
            if (!p.Dead && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(StunTicks, f, false);
            if (p.IsColonist && !p.Dead)
                Messages.Message(p.LabelShort + " came to look at the little yellow lamp, and the lamp-jaw was behind it.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
        }
    }
}
