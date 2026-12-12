// THE KETTLE EGG CASES KEEP THEIR WARMTH (round 1676). The kettle octopus's empty egg cases (OS_PitKettleEggCases,
// brought home from the brine vents after her clutch hatched, PitKettleClutch, round 1247) did nothing at home but sit
// on a shelf. The flake of black vent stone they are glued to is still warm from the hottest crack, where she sat over
// them for years: set down anywhere, it gives off a little heat, about a torch's (3 heat a second, up to 21C), so a
// cold room is a little less cold. CompPitKettleEggCases is a CompHeatPusher (ticked rare) with its own inspect line.
// No ErrorOnce needed. Not tested in the game. C# 5.
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitKettleEggCases : CompProperties_HeatPusher
    {
        public CompProperties_PitKettleEggCases()
        {
            compClass = typeof(CompPitKettleEggCases);
            heatPerSecond = 3f;
            heatPushMaxTemperature = 21f;
        }
    }

    public class CompPitKettleEggCases : CompHeatPusher
    {
        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned) return null;
            if (ShouldPushHeatNow) return "The flake of vent stone is still warm from the hottest crack. It takes the chill off the room a little, as she kept it off her eggs.";
            return "The flake of vent stone is still warm, like a cup someone has just put down.";
        }
    }
}
