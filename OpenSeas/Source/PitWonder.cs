// WONDER, HEARD (round 1201). A few soft glassy notes rising over a shimmer, through water (OS_Pit_Wonder, three clips
// from Source/AudioGen/cloud/PitWonderAudio.py): played when a diver meets one of the rare creatures (PitRareMeet) and
// when a landmark is found (PitLandmarks). One voice at a time. Not tested in the game. C# 5.
using RimWorld;
using Verse;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitWonder
    {
        public const string Sound = "OS_Pit_Wonder";

        public static void Play(IntVec3 at, Map map)
        {
            if (map == null) return;
            SoundDef s = DefDatabase<SoundDef>.GetNamedSilentFail(Sound);
            if (s == null) return;
            try { s.PlayOneShot(new TargetInfo(at, map)); } catch { }
        }
    }
}
