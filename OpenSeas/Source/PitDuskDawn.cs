// DUSK AND DAWN BELOW (round 1181). The day's life and the night's change over in the two hours after 20:00 and 06:00
// (PitBiomes.ChangingNow). The first time ever a party is down on a layer when the night life comes up, a letter says
// what is happening, naming the place; and the first time they are down when it goes back, another. Once a game each
// (PitLog.duskTold, dawnTold). Each 250 ticks from PitHunt. ErrorOnce 81224428. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitDuskDawn
    {
        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1 || !PitBiomes.ChangingNow()) return;
            PitLog log = PitLog.Get;
            if (log == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            PitBiome b = PitBiomes.Of(depth);
            string place = b == null ? "the layer" : b.name;
            bool night = PitBiomes.NightNow();
            if (night && !log.duskTold)
            {
                log.duskTold = true;
                Find.LetterStack.ReceiveLetter("Night comes down",
                    "It is dusk up above, and down here in " + place + " the day's life is going: one by one the creatures the divers have come to know slip away out of sight, into the rock and the dark, and others come up that were not there before. The night life of the cesspit is different, every layer of it, and some of it hunts.\n\nIt goes again at dawn.",
                    LetterDefOf.NeutralEvent, new LookTargets(ours[0]));
            }
            else if (!night && !log.dawnTold)
            {
                log.dawnTold = true;
                Find.LetterStack.ReceiveLetter("Morning comes down",
                    "It is dawn up above, and in " + place + " the night's creatures are going back to wherever they spend the day. The day's life is coming in after them. Nobody has ever seen where either of them goes.",
                    LetterDefOf.NeutralEvent, new LookTargets(ours[0]));
            }
        }
    }
}
