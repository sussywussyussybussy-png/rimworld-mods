// THE PIT LOG ON A SHELF (round 1233). A fair copy of the pit log, bound in sealskin and set on a little shelf on the
// cesspit's beach by the pit bar (OS_PitLogShelf). Anyone who sits or stands within five cells of it, colonist or
// diner, leafs through it and comes away pleased (OS_PitLogRead, a day), the more so the more of the cesspit's
// creatures are written in: under a quarter +1, under half +2, under three quarters +3, more +5. Looked over every
// 2500 ticks; a new reading replaces the last. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitLogShelf : CompProperties
    {
        public float radius = 5f;
        public CompProperties_PitLogShelf() { compClass = typeof(CompPitLogShelf); }
    }

    public class CompPitLogShelf : ThingComp
    {
        public const string Thought = "OS_PitLogRead";
        CompProperties_PitLogShelf Props { get { return (CompProperties_PitLogShelf)props; } }

        static int Stage(out int n, out int total)
        {
            n = 0; total = 0;
            PitLog log = PitLog.Get;
            if (log == null) return -1;
            n = log.Counted(); total = PitLog.AllCreatures().Count;
            if (n <= 0 || total <= 0) return -1;
            float s = (float)n / total;
            return s < 0.25f ? 0 : s < 0.5f ? 1 : s < 0.75f ? 2 : 3;
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned || Find.TickManager.TicksGame % 2500 >= 250) return;
            try
            {
                int n, total;
                int stage = Stage(out n, out total);
                if (stage < 0) return;
                ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
                if (def == null) return;
                IReadOnlyList<Pawn> all = parent.Map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn p = all[i];
                    if (p == null || p.Dead || p.Downed || !p.RaceProps.Humanlike || p.needs == null || p.needs.mood == null || !p.Awake()) continue;
                    if (p.Faction == null || p.Faction.HostileTo(Faction.OfPlayer) || p.IsPrisoner) continue;
                    if (!p.Position.InHorDistOf(parent.Position, Props.radius)) continue;
                    p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(def);
                    p.needs.mood.thoughts.memories.TryGainMemory(ThoughtMaker.MakeThought(def, stage));
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pit log on its shelf: " + e, 81224457); }
        }

        public override string CompInspectStringExtra()
        {
            int n, total;
            Stage(out n, out total);
            return total <= 0 ? null : n + " of " + total + " of the cesspit's creatures written in.";
        }
    }
}
