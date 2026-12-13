// SPICULE GLASS (13 Dec, backlog 340). Taking apart a spicule drift in the sponge cathedral (or its night twin) gives a
// bundle of its glass needles (OS_Spicules, PitSalvage.cs); twelve of them, washed and melted at a smithy, make a pair
// of little sake glasses (OS_SpiculeGlasses, a recipe on the smithies). A bar with spicule glasses in its reach pours its
// cold sake into them, sake over ice on a hot day or chilled in the ice box: GlassStars more, and the review says they
// rang when tapped and that the glass was grown, not blown. The inspect pane says so. From Building_SushiBar.Finished.
// Not tested in the game. C# 5.
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitSpiculeGlass
    {
        public const string Def = "OS_SpiculeGlasses";
        public const float GlassStars = 0.25f;

        // cold sake for this diner: into the spicule glasses, if the bar has them
        public static float Pour(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || bar.InReach(Def) == null) return 0f;
            why += ", poured into a little glass of the bar's own, melted from the needles of the pit's glass sponges, fibres of them running up the glass, that rang when " + diner.LabelShort + " tapped it; the glass was grown, not blown";
            return GlassStars;
        }

        public static string Inspect(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned || bar.InReach(Def) == null) return null;
            return "Glasses of spicule glass on the shelf: cold sake poured into them is a quarter star the better.";
        }
    }
}
