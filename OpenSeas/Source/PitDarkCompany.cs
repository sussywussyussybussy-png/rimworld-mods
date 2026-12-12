// COMPANY IN THE PRESSING DARK (round 1170). "Dark, and heavy: the water presses on the chest and the ears. The rock walls
// lean in close." Down there nobody wants to be on their own. Each 250 ticks from PitHunt, on the pressing dark, for
// every awake diver: with no other colonist within six cells they are "alone in the pressing dark" (-3); with one within
// three they have "a hand on my shoulder in the dark" (+1). Each is renewed while it holds and fades soon after (a tenth of
// a day). A reason to dive the pressing dark in pairs. Round 1564: the blind maw loses a diver who holds still
// (PitBlindMaw.Tick, from here). ErrorOnce 81224422. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitDarkCompany
    {
        public const string Place = "Dark", Alone = "OS_PitThought_AloneInDark", Together = "OS_PitThought_HandInDark";
        public const float Lonely = 6f, Close = 3f;

        public static void Tick(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (map == null || depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            try { PitBlindMaw.Tick(map, ours); }          // the blind maw loses a diver who holds still (round 1564)
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the blind maw: " + e, 81237591); }
            ThoughtDef alone = DefDatabase<ThoughtDef>.GetNamedSilentFail(Alone), together = DefDatabase<ThoughtDef>.GetNamedSilentFail(Together);
            if (alone == null || together == null) return;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || !p.Awake() || p.needs == null || p.needs.mood == null) continue;
                float nearest = 9999f;
                for (int j = 0; j < ours.Count; j++)
                {
                    if (j == i || ours[j].Dead) continue;
                    float d = p.Position.DistanceTo(ours[j].Position);
                    if (d < nearest) nearest = d;
                }
                if (nearest > Lonely) Renew(p, alone);
                else if (nearest <= Close) Renew(p, together);
            }
        }

        static void Renew(Pawn p, ThoughtDef def)
        {
            Thought_Memory had = p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(def);
            if (had != null) had.Renew(); else PitThoughts.Give(p, def.defName);
        }
    }
}
