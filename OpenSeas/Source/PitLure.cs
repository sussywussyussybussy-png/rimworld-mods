// THE LAMP-JAW'S LURE (round 1133). "It waits in the dark of the twilight shelf for whatever comes to look at the light.
// Divers have." A diver who comes within two steps of a lamp-jaw, in its sight, has come to look at the little lamp,
// and the mouth behind it strikes first: a bite and a moment's stun ("lured!"), before any fight starts. Once for each
// lamp-jaw and each diver. Every 250 ticks on a cesspit layer, from PitHunt. Its dishes glow yellow (PitGlow).
// ErrorOnce 81224389.
// THE DEEP ANGLER'S LURE (round 1150). In the sponge garden at night the deep angler waits behind a glowing lure, and the
// lure leads divers on: each 250 ticks, a diver within nine cells who can see it (and is not already beside it) drifts
// a cell toward it, one chance in three ("drawn to the light"; the first time for each angler and diver, a message).
// Drawn to within two steps, the angler strikes as the lamp-jaw does: a bite and a moment's stun, once.
// THE RED LIGHT (round 1636). In a burning flare's light a lure is only a little lamp (PitFlares.InLight): the deep
// angler cannot lead on a diver standing in it, and a diver in it (or the fish in it) who comes up to a lamp-jaw or an
// angler sees the teeth behind the lamp ("*teeth*") and is not struck first: that lure is spent on them, as if it had
// struck, and the first time on a layer a message says so. A downed diver does not come to look at anything, and is
// not struck either. Who has been lured now belongs to one game (a reload used to remember it).
// Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLure
    {
        public const string LampJaw = "Fish_Pit_LampJaw", Angler = "Fish_Pit_DeepAngler";
        public const float Pull = 9f, PullChance = 1f / 3f;
        static readonly HashSet<long> drawn = new HashSet<long>();
        public const float Reach = 2.2f;
        public const int StunTicks = 45;
        static readonly HashSet<long> lured = new HashSet<long>();
        static readonly HashSet<int> toldRed = new HashSet<int>();       // round 1636: layer maps where the red light has been told
        static Game game;                                                // round 1636: the game these sets belong to

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1) return;
            if (Current.Game != game) { game = Current.Game; lured.Clear(); drawn.Clear(); toldRed.Clear(); }
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null) continue;
                bool angler = f.Fish.defName == Angler;
                if (!angler && f.Fish.defName != LampJaw) continue;
                if (angler && PitBiomes.NightNow() && !f.InMentalState) for (int j = 0; j < ours.Count; j++) Draw(f, ours[j]);
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn p = ours[j];
                    if (p.Dead || p.Downed || !p.Spawned || !p.Position.InHorDistOf(f.Position, Reach) || !GenSight.LineOfSight(f.Position, p.Position, map)) continue;
                    long key = ((long)f.thingIDNumber << 32) | (uint)p.thingIDNumber;
                    if (lured.Contains(key)) continue;
                    if (lured.Count > 2000) lured.Clear();
                    lured.Add(key);
                    if (PitFlares.InLight(p.Position, map) || PitFlares.InLight(f.Position, map)) { Seen(f, p); continue; }     // round 1636
                    Strike(f, p);
                }
            }
        }

        // the angler's lure leads a diver a cell nearer
        static void Draw(FishPawn f, Pawn p)
        {
            Map map = f.Map;
            if (PitTether.Holds(map)) return;                     // clipped on to the tether line, they cannot drift (round 1207)
            if (PitFlares.InLight(p.Position, map)) return;       // in a flare's red light the little one is nothing (round 1636)
            if (p.Dead || p.Downed || !p.Spawned || p.InMentalState || !p.Position.InHorDistOf(f.Position, Pull) || p.Position.InHorDistOf(f.Position, 1.5f)) return;
            if (!Rand.Chance(PullChance) || !GenSight.LineOfSight(p.Position, f.Position, map)) return;
            IntVec3 d = f.Position - p.Position;
            IntVec3 to = p.Position + new IntVec3(System.Math.Sign(d.x), 0, System.Math.Sign(d.z));
            if (!to.InBounds(map) || !to.Standable(map) || to.GetFirstPawn(map) != null) return;
            p.Position = to;
            p.Notify_Teleported(false, false);
            MoteMaker.ThrowText(p.DrawPos, map, "drawn to the light", new Color(0.6f, 0.95f, 0.85f), 2f);
            long key = ((long)f.thingIDNumber << 32) | (uint)p.thingIDNumber;
            if (!drawn.Contains(key))
            {
                if (drawn.Count > 2000) drawn.Clear();
                drawn.Add(key);
                Messages.Message(p.LabelShort + " has seen a little light among the sponges, and keeps drifting toward it without quite meaning to.", new LookTargets(p), MessageTypeDefOf.CautionInput, false);
            }
        }

        // round 1636: in a flare's light the diver sees what is behind the lamp
        static void Seen(FishPawn f, Pawn p)
        {
            Map map = p.Map;
            MoteMaker.ThrowText(f.DrawPos, map, "*teeth*", new Color(1f, 0.45f, 0.35f), 3f);
            if (toldRed.Contains(map.uniqueID) || !p.IsColonist) return;
            if (toldRed.Count > 200) toldRed.Clear();
            toldRed.Add(map.uniqueID);
            Messages.Message("In the flare's red light the little lamp is only a little lamp, and " + p.LabelShort + " can see the "
                + (f.Fish.defName == Angler ? "deep angler" : "lamp-jaw") + "'s teeth behind it. " + p.LabelShort + " does not go any closer.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Strike(FishPawn f, Pawn p)
        {
            MoteMaker.ThrowText(p.DrawPos, p.Map, "lured!", new Color(1f, 0.85f, 0.45f), 3f);
            p.TakeDamage(new DamageInfo(DamageDefOf.Bite, 7f, 0f, -1f, f));
            if (!p.Dead && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(StunTicks, f, false);
            if (p.IsColonist && !p.Dead)
                Messages.Message(f.Fish.defName == Angler ? p.LabelShort + " followed the little light all the way to it, and the deep angler's teeth were behind it."
                    : p.LabelShort + " came to look at the little yellow lamp, and the lamp-jaw was behind it.", new LookTargets(p), MessageTypeDefOf.NegativeEvent, false);
        }
    }
}
