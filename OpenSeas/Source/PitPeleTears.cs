// PELE'S TEARS ON THE COUNTER (13 Dec, backlog 337). Pele's tears gathered from the lava field (OS_PeleTears: taking
// apart the PeleTears feature or its night twin gives a few, PitSalvage.cs) glow faintly with the ember still in them.
// A bar with some in its reach (Building_SushiBar.InReach) has a dish of them on the counter: in the evening and at
// night (from EveningHour to MorningHour) every diner notices it, and one in two asks what they are and is told, about
// the volcano and the fire goddess whose tears they are, and the evening is TearsStars better for the story. Not in the
// day: by daylight they are only black glass. Said in the inspect pane. ErrorOnce 81241217 (in SushiBar.cs). Not tested
// in the game. C# 5.
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitPeleTears
    {
        public const string Def = "OS_PeleTears";
        public const float TearsStars = 0.25f, AskChance = 0.5f;
        public const int EveningHour = 18, MorningHour = 6;

        public static bool Night(Map map)
        {
            if (map == null) return false;
            int h = GenLocalDate.HourInteger(map);
            return h >= EveningHour || h < MorningHour;
        }

        // a diner's evening at a bar with Pele's tears on the counter: the stars for the story, if they asked
        public static float Counter(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || !Night(bar.Map) || bar.InReach(Def) == null) return 0f;
            if (!Rand.Chance(AskChance)) { why += ", by the light of the dish of Pele's tears on the counter"; return 0f; }
            why += ", and they asked what the little glowing drops in the dish on the counter were, and were told: tears of black glass the fire goddess wept into the lava field, each with an ember in it that never went out, and they held one up to the lamp";
            return TearsStars;
        }

        public static string Inspect(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned || bar.InReach(Def) == null) return null;
            return Night(bar.Map) ? "A dish of Pele's tears glows on the counter: diners who ask about it are a quarter star the better for the story." : "A dish of Pele's tears on the counter: by night they glow, and diners ask about them.";
        }
    }
}
