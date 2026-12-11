// BANK'S NOTEBOOK (round 1234). Bank's own notebook, grease-spotted, on a little stand on the cesspit's beach by the pit
// bar (OS_PitBankNotebook). Its button, "Read Bank's notebook", opens it: every creature Bank has imagined, with the
// dishes it gave so far, first to best; then the general pit dishes opened, and how many imaginings to the next.
// Kept in PitImagine.imagined; nothing new is saved. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitBankNotebook : CompProperties
    {
        public CompProperties_PitBankNotebook() { compClass = typeof(CompPitBankNotebook); }
    }

    public class CompPitBankNotebook : ThingComp
    {
        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            yield return new Command_Action
            {
                defaultLabel = "Read Bank's notebook",
                defaultDesc = "Every creature Bank has imagined, and what each became.",
                icon = parent.def.uiIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_MessageBox(PitBankNotebook.Text())); }
            };
        }
    }

    public static class PitBankNotebook
    {
        public static string Text()
        {
            var sb = new StringBuilder();
            sb.AppendLine("BANK'S NOTEBOOK");
            sb.AppendLine();
            PitImagine g = PitImagine.Get;
            if (g == null || g.imagined.Count == 0)
            {
                sb.AppendLine("The pages are empty but for a drawing of a knife, done very carefully, and under it: \"soon\".");
                return sb.ToString();
            }
            var rows = new List<string>();
            foreach (KeyValuePair<string, int> kv in g.imagined)
            {
                ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(kv.Key);
                if (fish == null || kv.Value <= 0) continue;
                var dishes = new List<string>();
                for (int k = 1; k <= Math.Min(3, kv.Value); k++)
                {
                    ThingDef d = PitDishes.DishOf(fish, k);
                    if (d != null) dishes.Add(d.label);
                }
                rows.Add(fish.LabelCap + (kv.Value >= 3 ? " (done)" : "") + ": " + (dishes.Count == 0 ? "something, not yet written down" : string.Join("; then ", dishes.ToArray())) + ".");
            }
            rows.Sort();
            sb.AppendLine(g.Dishes() + " dishes imagined, from " + rows.Count + " creatures of the cesspit.");
            sb.AppendLine();
            for (int i = 0; i < rows.Count; i++) sb.AppendLine(rows[i]);
            var general = new List<string>();
            RecipeDef next = null;
            for (int n = 1; n < 100; n++)
            {
                RecipeDef r = DefDatabase<RecipeDef>.GetNamedSilentFail(PitImagine.GeneralPrefix + n);
                if (r == null) break;
                if (g.Dishes() >= PitImagine.Every * n) { if (r.products != null && r.products.Count > 0) general.Add(r.products[0].thingDef.label); }
                else { next = r; break; }
            }
            sb.AppendLine();
            sb.AppendLine("On the last page, the dishes anything will go into: " + (general.Count == 0 ? "none yet." : string.Join(", ", general.ToArray()) + "."));
            if (next != null)
            {
                int left = PitImagine.Every * int.Parse(next.defName.Substring(PitImagine.GeneralPrefix.Length)) - g.Dishes();
                sb.AppendLine("And a heading with nothing under it yet, " + left + " imagining" + (left == 1 ? "" : "s") + " away.");
            }
            return sb.ToString();
        }
    }
}
