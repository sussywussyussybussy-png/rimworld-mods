// STINGS (round 572). The cesspit's jellies sting a diver who brushes against one (within a cell): OS_PitSting, a
// hediff that hurts and, worse, clouds the head and the breath, and fades over about a day. How much depends on who:
// the box jelly worst by far, then the man o' war, the lion's mane, the ghost net and the rain jelly. A diver is stung
// by the same one at most every half hour or so. Round 597: the blue dragon too, sharper than a lion's mane, with the
// blue buttons' stings it keeps for its own.
//  - THE GHOST NET also TANGLES (round 572): a diver it catches is held a few seconds, unless another diver is beside
//    them to cut them out.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStings
    {
        static readonly Dictionary<string, float> Sting = new Dictionary<string, float>
        {
            { "Fish_Pit_BoxJelly", 0.5f }, { "Fish_Pit_ManOWar", 0.35f }, { "Fish_Pit_LionsMane", 0.2f },
            { "Fish_Pit_GhostNet", 0.15f }, { "Fish_Pit_RainJelly", 0.08f },     // the rain jelly is a rain pitohui since redesign 70: its poison feathers burn and numb
            { "Fish_Pit_BlueDragon", 0.25f },      // round 597: it keeps the stings of the blue buttons it eats
            { "Fish_Pit_StarWhale", 0.1f },        // redesign 2: the star siphonophore's trailing threads
            { "Fish_Pit_SockEel", 0.05f },         // redesign 4: the odd-sock nudibranch, with stings it stole
        };
        public const int Again = 1250;          // the same jelly, the same diver: not again for half an hour
        public const int TangleTicks = 300, CutOutTicks = 60;
        static readonly Dictionary<long, int> last = new Dictionary<long, int>();

        static HediffDef def;
        static HediffDef Def
        {
            get
            {
                if (def == null) def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitSting");
                return def;
            }
        }

        // every 250 ticks on a cesspit layer, from PitHunt
        public static void Tick(Map map)
        {
            if (Def == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                float how;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Faction != null || !Sting.TryGetValue(f.Fish.defName, out how)) continue;
                for (int j = 0; j < ours.Count; j++)
                {
                    Pawn d = ours[j];
                    if (d.Dead || !d.Position.InHorDistOf(f.Position, 1.5f)) continue;
                    if (Shielded(d, all)) continue;     // a leatherback near: the jellies keep away (round 589)
                    long key = ((long)f.thingIDNumber << 32) | (uint)d.thingIDNumber;
                    int at;
                    if (last.TryGetValue(key, out at) && now - at < Again) continue;
                    last[key] = now;
                    Stung(f, d, how, ours);
                }
            }
        }

        // THE LEATHERBACK'S SHADOW (round 589): it eats jellies all night, stings and all, and a diver who keeps within
        // a few cells of one is never stung.
        public const float ShadowRange = 4f;
        static bool Shielded(Pawn d, IReadOnlyList<Pawn> all)
        {
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn t = all[i] as FishPawn;
                if (t != null && !t.Dead && t.Spawned && t.Fish != null && t.Fish.defName == "Fish_Pit_Leatherback" && t.Position.InHorDistOf(d.Position, ShadowRange)) return true;
            }
            return false;
        }

        static void Stung(FishPawn f, Pawn d, float how, IReadOnlyList<Pawn> ours)
        {
            HealthUtility.AdjustSeverity(d, Def, how);
            MoteMaker.ThrowText(d.DrawPos, d.Map, "Stung!", new Color(1f, 0.6f, 0.8f), 2.5f);
            bool net = f.Fish.defName == "Fish_Pit_GhostNet";
            if (net || how >= 0.35f) PitHardened.Mark(d, net ? "caught in a ghost net" : "stung");
            if (net && d.stances != null && d.stances.stunner != null)
            {
                Pawn helper = null;
                for (int k = 0; k < ours.Count; k++)
                    if (ours[k] != d && !ours[k].Dead && !ours[k].Downed && ours[k].Position.AdjacentTo8WayOrInside(d.Position)) { helper = ours[k]; break; }
                d.stances.stunner.StunFor(helper != null ? CutOutTicks : TangleTicks, f);
                Messages.Message(helper != null
                    ? "A ghost net has caught " + d.LabelShort + ", and " + helper.LabelShort + " cuts them out of it."
                    : "A ghost net has caught " + d.LabelShort + ": tangled and stung, and nobody near enough to cut them out.",
                    new LookTargets(d), MessageTypeDefOf.ThreatSmall, false);
            }
            else if (how >= 0.35f)
                Messages.Message("The " + f.LabelNoCount + " has stung " + d.LabelShort + ". It is bad.", new LookTargets(d), MessageTypeDefOf.ThreatSmall, false);
        }
    }
}
