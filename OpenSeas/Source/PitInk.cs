// GLOWING INK (round 1239). The ink squid's ink sac and the quillfish's black nib, butchered, give pit ink
// (OS_PitInk: the squid 3 to 6, the quillfish 1 to 2; PitKeepsakes.FromBody). Pit ink glows a faint blue-green in the
// dark. With it a pit menu board can be put up (OS_PitMenuBoard: a slate written in the ink, glowing, beauty), and its
// inspect line lists, in the ink, what the pit sushi counter can cook of Bank's dishes. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitMenuBoard : CompProperties
    {
        public CompProperties_PitMenuBoard() { compClass = typeof(CompPitMenuBoard); }
    }

    public class CompPitMenuBoard : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            PitImagine g = PitImagine.Get;
            if (g == null || g.imagined.Count == 0) return "Chalked at the top, \"Today\", and nothing under it yet.";
            var names = new List<string>();
            foreach (KeyValuePair<string, int> kv in g.imagined)
            {
                ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(kv.Key);
                ThingDef d = fish == null ? null : PitDishes.DishOf(fish, System.Math.Min(3, kv.Value));
                if (d != null) names.Add(d.label);
            }
            names.Sort();
            int shown = System.Math.Min(5, names.Count);
            return "Written up in glowing ink: " + string.Join("; ", names.GetRange(0, shown).ToArray()) + (names.Count > shown ? "; and " + (names.Count - shown) + " more." : ".");
        }
    }
}
