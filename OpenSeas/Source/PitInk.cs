// GLOWING INK (round 1239). The ink squid's ink sac and the quillfish's black nib, butchered, give pit ink
// (OS_PitInk: the squid 3 to 6, the quillfish 1 to 2; PitKeepsakes.FromBody). Pit ink glows a faint blue-green in the
// dark. With it a pit menu board can be put up (OS_PitMenuBoard: a slate written in the ink, glowing, beauty), and its
// inspect line lists, in the ink, what the pit sushi counter can cook of Bank's dishes. Not tested in the game. C# 5.
// THE BOARD TAKES THE COLOUR OF THE DISHES (round 1306): every rare tick the board looks at the glowing pit dishes
// lying on its map, and its ink lights up in the colour of whichever creature's light is stocked most (PitGlow.LightOf);
// with none, it goes back to its own blue-green. The inspect line says whose light it is.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitMenuBoard : CompProperties
    {
        public CompProperties_PitMenuBoard() { compClass = typeof(CompPitMenuBoard); }
    }

    public class CompPitMenuBoard : ThingComp
    {
        string litBy;           // the creature whose light the board has taken; not saved, looked at again every rare tick
        ColorInt? litAs;

        public override void CompTickRare()
        {
            base.CompTickRare();
            try { Recolour(); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the menu board's colour: " + e, 81224522); }
        }

        void Recolour()
        {
            if (!parent.Spawned) return;
            CompGlower g = parent.GetComp<CompGlower>();
            if (g == null) return;
            var count = new Dictionary<ThingDef, int>();
            List<Thing> all = parent.Map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t.def.ingestible == null || !PitGlow.Lit(t.def)) continue;
                ThingDef c = PitFeast.CreatureOf(t.def);
                if (c == null) continue;
                int n;
                count.TryGetValue(c, out n);
                count[c] = n + t.stackCount;
            }
            ThingDef best = null; int most = 0;
            foreach (KeyValuePair<ThingDef, int> kv in count) if (kv.Value > most) { most = kv.Value; best = kv.Key; }
            ColorInt? want = best == null ? (ColorInt?)null : PitGlow.LightOf(best.defName);
            if (want.HasValue == litAs.HasValue && (!want.HasValue || (want.Value.r == litAs.Value.r && want.Value.g == litAs.Value.g && want.Value.b == litAs.Value.b))) { litBy = want.HasValue ? best.label : null; return; }
            litAs = want;
            litBy = want.HasValue ? best.label : null;
            CompProperties_Glower own = g.props as CompProperties_Glower;
            g.GlowColor = want.HasValue ? want.Value : (own != null ? own.glowColor : new ColorInt(110, 230, 200, 0));
        }

        public override string CompInspectStringExtra()
        {
            string lit = litBy == null ? "" : "\nThe ink has taken the light of the " + litBy + ", the glowing dish most in stock.";
            return Menu() + lit;
        }

        string Menu()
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
