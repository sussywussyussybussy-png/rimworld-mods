// THE PROWLER'S TEETH (round 1192). Butchered, a reef prowler gives up a few of its teeth (OS_PitProwlerTooth,
// PitKeepsakes). Five of them strung on a cord at a crafting spot make a shark tooth necklace (OS_PitToothNecklace,
// worn at the neck). On the blazing reef, the reef's smaller hunters (anything but a reef prowler itself) know what
// those teeth were, and do not turn on whoever wears it (PitHunt). Elsewhere it is only a necklace.
// Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitToothNecklace
    {
        public const string ToothDef = "OS_PitProwlerTooth", NecklaceDef = "OS_PitToothNecklace", Reef = "Reef", Prowler = "Fish_Pit_ReefProwler";

        public static bool Wears(Pawn p)
        {
            if (p == null || p.apparel == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (worn[i].def.defName == NecklaceDef) return true;
            return false;
        }

        // PitHunt: a reef hunter smaller than a prowler does not turn on a diver wearing the prowler's teeth
        public static bool Warded(Pawn d, FishPawn f, Map map)
        {
            if (f == null || f.Fish == null || f.Fish.defName == Prowler || !Wears(d)) return false;
            PitBiome b = PitBiomes.Of(CesspitLayers.DepthOf(map));
            return b != null && b.key == Reef;
        }
    }
}
