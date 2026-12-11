// WEIGHTED BOOTS (round 1211). Diver's boots with lead in the soles (OS_PitWeightedBoots, feet, made at a tailor's bench
// from leather and steel). On land they drag: move speed -0.5 while worn (the def's equippedStatOffsets). On a cesspit
// layer they keep the diver's feet on the floor instead of bobbing, and they walk the floor faster than anyone: +1.1
// move speed there (StatPart_PitBoots, added to MoveSpeed at startup by Cooking), +0.6 in all. Not tested in the game.
// C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class StatPart_PitBoots : StatPart
    {
        public const string BootsDef = "OS_PitWeightedBoots";
        public const float OnLayer = 1.1f;

        static bool Applies(StatRequest req)
        {
            Pawn p = req.HasThing ? req.Thing as Pawn : null;
            if (p == null || p.apparel == null || !p.Spawned || CesspitLayers.DepthOf(p.Map) < 1) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (worn[i].def.defName == BootsDef) return true;
            return false;
        }

        public override void TransformValue(StatRequest req, ref float val)
        {
            if (Applies(req)) val += OnLayer;
        }

        public override string ExplanationPart(StatRequest req)
        {
            return Applies(req) ? "Weighted boots on the cesspit's floor: +" + OnLayer.ToString("0.#") : null;
        }

        public static void Add()
        {
            StatDef stat = StatDefOf.MoveSpeed;
            if (stat == null) return;
            if (stat.parts == null) stat.parts = new List<StatPart>();
            for (int i = 0; i < stat.parts.Count; i++) if (stat.parts[i] is StatPart_PitBoots) return;
            var p = new StatPart_PitBoots();
            p.parentStat = stat;
            stat.parts.Add(p);
        }
    }
}
