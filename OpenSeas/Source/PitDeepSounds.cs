// THE DEEP'S OWN SOUNDS (round 1202). A cesspit layer on screen is never quite silent: now and then (about one look in
// twelve, a little under once a game hour), quietly, on the camera, one of the deep's sounds (OS_Pit_Deep, seven clips
// from Source/AudioGen/cloud/PitDeepAudio.py): rock settling far off, something huge and far away calling once, a
// stream of bubbles going past, or the dry crackle of snapping shrimp all round. Never twice the same in a row.
// From PitHunt's 250-tick list, ErrorOnce 81224439. Not tested in the game. C# 5.
using RimWorld;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitDeepSounds
    {
        public const string Sound = "OS_Pit_Deep";
        public const float Chance = 1f / 12f;

        public static void Tick(Map map)
        {
            if (map == null || Find.CurrentMap != map || CesspitLayers.DepthOf(map) < 1 || !Rand.Chance(Chance)) return;
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
            if (s != null) s.PlayOneShotOnCamera(map);
        }
    }
}
