// TASTING THE LAYERS (round 1232). Whoever eats a general pit dish (OS_PitGeneral_*) gets a thought that names the
// layers of the cesspit its creatures came from ("tasted the twilight shelf and the brine vents"): from the dish's
// ingredients where the game kept them (CompIngredients), else the one creature it was mostly made of (CompDish.fish).
// One layer +2, two +3, three or more +5, for a day (OS_PitLayerTaste, a Thought_PitLayers that carries the words).
// A new one replaces the last. From PitFeast.Ate. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class Thought_PitLayers : Thought_Memory
    {
        public string layers;

        public override string LabelCap
        {
            get { return layers.NullOrEmpty() ? base.LabelCap : ("tasted " + layers).CapitalizeFirst(); }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref layers, "osLayers");
        }
    }

    public static class PitLayerTaste
    {
        public const string Prefix = "OS_PitGeneral_", Thought = "OS_PitLayerTaste";

        public static void Ate(Pawn p, Thing eaten)
        {
            if (p == null || eaten == null || p.needs == null || p.needs.mood == null) return;
            string n = eaten.def.defName;
            if (n == null || !n.StartsWith(Prefix) || n.StartsWith(PitImagine.GeneralPrefix)) return;
            ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (def == null) return;
            var depths = new List<int>();
            CompIngredients ci = eaten.TryGetComp<CompIngredients>();
            if (ci != null && ci.ingredients != null)
                for (int i = 0; i < ci.ingredients.Count; i++) Add(depths, ci.ingredients[i]);
            if (depths.Count == 0)
            {
                CompDish cd = eaten.TryGetComp<CompDish>();
                if (cd != null) Add(depths, cd.fish);
            }
            if (depths.Count == 0) return;
            depths.Sort();
            var names = new List<string>();
            for (int i = 0; i < depths.Count; i++) names.Add(depths[i] > CesspitLayers.Unbottom ? "somewhere below the unbottom" : CesspitLayers.BaseName(depths[i]));
            string words = names.Count == 1 ? names[0] : names.Count == 2 ? names[0] + " and " + names[1] : string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
            Thought_PitLayers t = ThoughtMaker.MakeThought(def, Math.Min(depths.Count, 3) - 1) as Thought_PitLayers;
            if (t == null) return;
            t.layers = words;
            p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(def);
            p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        static void Add(List<int> depths, ThingDef d)
        {
            if (d == null || !CesspitFish.IsPitFish(d)) return;
            int at = CesspitFish.LayerOf(d);
            if (at < 0) at = CesspitLayers.Unbottom + 1;
            if (!depths.Contains(at)) depths.Add(at);
        }
    }
}
