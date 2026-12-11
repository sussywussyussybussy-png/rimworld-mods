// THE RARE VISITORS' TROPHY SHELF (round 1245). A long shelf on the cesspit's beach by the pit bar (OS_PitTrophyShelf)
// with a mounted head, shell or fin for every one of the places' rare visitors the colony has taken (PitLog.taken), each
// on a little brass plate with the name of who took it first. Its inspect line counts them and names the last few;
// anyone within five cells of it admires them (OS_PitTrophiesAdmired, a day): one or two +1, three to five +2, six to
// nine +3, ten or more +5. Looked over every 2500 ticks; a new look replaces the last. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitTrophyShelf : CompProperties
    {
        public float radius = 5f;
        public CompProperties_PitTrophyShelf() { compClass = typeof(CompPitTrophyShelf); }
    }

    public class CompPitTrophyShelf : ThingComp
    {
        public const string Thought = "OS_PitTrophiesAdmired";
        CompProperties_PitTrophyShelf Props { get { return (CompProperties_PitTrophyShelf)props; } }

        static int Taken() { PitLog log = PitLog.Get; return log == null ? 0 : log.taken.Count; }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned || Find.TickManager.TicksGame % 2500 >= 250) return;
            try
            {
                int n = Taken();
                if (n <= 0) return;
                int stage = n <= 2 ? 0 : n <= 5 ? 1 : n <= 9 ? 2 : 3;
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
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the trophy shelf: " + e, 81224463); }
        }

        public override string CompInspectStringExtra()
        {
            PitLog log = PitLog.Get;
            if (log == null || log.taken.Count == 0) return "Empty brass plates, waiting.";
            var rows = new List<string>();
            foreach (KeyValuePair<string, string> kv in log.taken)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(kv.Key);
                if (d != null) rows.Add(d.label + " (" + kv.Value + ")");
            }
            int shown = Math.Min(4, rows.Count);
            return log.taken.Count + " of " + PitBiomes.Rares.Count + " rare visitors mounted: " + string.Join(", ", rows.GetRange(rows.Count - shown, shown).ToArray()) + (rows.Count > shown ? ", and more." : ".");
        }
    }
}
