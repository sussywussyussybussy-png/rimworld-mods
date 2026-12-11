// THE DEEP'S OWN SOUNDS (round 1202). A cesspit layer on screen is never quite silent: now and then (about one look in
// twelve, a little under once a game hour), quietly, on the camera, one of the deep's sounds (OS_Pit_Deep, seven clips
// from Source/AudioGen/cloud/PitDeepAudio.py): rock settling far off, something huge and far away calling once, a
// stream of bubbles going past, or the dry crackle of snapping shrimp all round. Never twice the same in a row.
// THE SHALLOWS (round 1203): the cesspit's own sea on screen has its own, as often: small waves lapping the sand,
// glass minnows jumping in the crystal water with a faint glassy ring, and the storm gulls' far cries
// (OS_Pit_Shallows, Source/AudioGen/cloud/PitShallowsAudio.py and the gulls' own clips).
// From PitHunt's 250-tick list, ErrorOnce 81224439. Not tested in the game. C# 5.
using RimWorld;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitDeepSounds
    {
        public const string Sound = "OS_Pit_Deep", Shallows = "OS_Pit_Shallows";
        public const float Chance = 1f / 12f;

        public static void Tick(Map map)
        {
            if (map == null || Find.CurrentMap != map || !Rand.Chance(Chance)) return;
            bool top = Cesspit.IsSurface(map);
            if (!top && CesspitLayers.DepthOf(map) < 1) return;
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(top ? Shallows : Sound);
            if (s != null) s.PlayOneShotOnCamera(map);
        }
    }
}
