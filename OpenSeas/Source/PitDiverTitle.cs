// THE PIT DIVER (round 1213). A colonist who comes down the hole to layer 5 or deeper earns the name: a lasting mark
// on them (hediff OS_PitDiverTitle, "pit diver"), and their body has learned the depth: it stands a quarter more
// pressure for good (the hediff carries PitGear pressure 0.25, which CesspitBody.Rating counts like gear). A letter
// names them, once each. From CesspitDiving.Deeper, ErrorOnce 81224443. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitDiverTitle
    {
        public const string Def = "OS_PitDiverTitle";
        public const int Depth = 5;

        public static void Earn(List<Pawn> party, int depth)
        {
            if (depth < Depth) return;
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail(Def);
            if (def == null) return;
            var named = new List<Pawn>();
            for (int i = 0; i < party.Count; i++)
            {
                Pawn p = party[i];
                if (p == null || p.Dead || !p.IsColonist || p.health == null || p.health.hediffSet.HasHediff(def)) continue;
                p.health.AddHediff(HediffMaker.MakeHediff(def, p));
                named.Add(p);
            }
            if (named.Count == 0) return;
            string who = named.Count == 1 ? named[0].LabelShort : GenText.ToCommaList(named.ConvertAll(delegate(Pawn x) { return x.LabelShort; }), true);
            Find.LetterStack.ReceiveLetter(named.Count == 1 ? "A pit diver" : "Pit divers",
                who + (named.Count == 1 ? " has" : " have") + " come down to " + CesspitLayers.Label(depth) + ", further than most ever go, and come back to tell it. Up top they call "
                + (named.Count == 1 ? "them a pit diver" : "them pit divers") + " now.\n\nTheir body has learned the depth: it stands a little more of the water's weight than it did, for good.",
                LetterDefOf.PositiveEvent, new LookTargets(named[0]));
        }
    }
}
