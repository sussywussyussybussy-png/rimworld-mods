// THE BOUNTY BOARD (round 1246). A cork board on a post on the cesspit's beach by the pit bar (OS_PitBountyBoard): Bank's
// bounty notice is pinned up on it (PitBounty.Line, in its inspect line), and every bounty paid stays pinned beside it
// with the creature, the silver and who brought it in (PitBounty.pinned, saved), as a trophy. Its button, "Read the
// bounty board", shows them all. Beauty rises with the bounties pinned (+1 each, up to +15; StatPart_PitBountyBoard).
// Not tested in the game. C# 5.
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitBountyBoard : CompProperties
    {
        public CompProperties_PitBountyBoard() { compClass = typeof(CompPitBountyBoard); }
    }

    public class CompPitBountyBoard : ThingComp
    {
        public override string CompInspectStringExtra()
        {
            PitBounty b = PitBounty.Get;
            if (b == null) return null;
            string now = b.Line();
            return (now.NullOrEmpty() ? "No notice up just now." : now) + (b.pinned.Count > 0 ? "\nBounties pinned up: " + b.pinned.Count + "." : "");
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            yield return new Command_Action
            {
                defaultLabel = "Read the bounty board",
                defaultDesc = "Bank's notice, and every bounty paid, pinned up.",
                icon = parent.def.uiIcon,
                action = delegate { Find.WindowStack.Add(new Dialog_MessageBox(Text())); }
            };
        }

        static string Text()
        {
            var sb = new StringBuilder();
            sb.AppendLine("THE BOUNTY BOARD");
            sb.AppendLine();
            PitBounty b = PitBounty.Get;
            string now = b == null ? null : b.Line();
            sb.AppendLine(now.NullOrEmpty() ? "No notice up just now." : now);
            if (b == null || b.pinned.Count == 0) return sb.ToString();
            sb.AppendLine();
            sb.AppendLine("Paid, and pinned up:");
            for (int i = b.pinned.Count - 1; i >= 0; i--)
            {
                string[] p = b.pinned[i].Split('|');
                if (p.Length < 3) continue;
                sb.AppendLine("  " + p[0].CapitalizeFirst() + ", " + p[1] + " silver, brought in by " + p[2] + ".");
            }
            return sb.ToString();
        }
    }

    public class StatPart_PitBountyBoard : StatPart
    {
        public const string Def = "OS_PitBountyBoard";

        public override void TransformValue(StatRequest req, ref float val)
        {
            int n = Count(req);
            if (n > 0) val += n;
        }

        public override string ExplanationPart(StatRequest req)
        {
            int n = Count(req);
            return n > 0 ? "Bounties pinned up: +" + n : null;
        }

        static int Count(StatRequest req)
        {
            if (!req.HasThing || req.Thing.def.defName != Def) return 0;
            PitBounty b = PitBounty.Get;
            return b == null ? 0 : Mathf.Min(15, b.pinned.Count);
        }

        public static void Add()
        {
            StatDef beauty = StatDefOf.Beauty;
            if (beauty.parts == null) beauty.parts = new List<StatPart>();
            for (int i = 0; i < beauty.parts.Count; i++) if (beauty.parts[i] is StatPart_PitBountyBoard) return;
            var part = new StatPart_PitBountyBoard();
            part.parentStat = beauty;
            beauty.parts.Add(part);
        }
    }
}
