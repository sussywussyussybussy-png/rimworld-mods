// THE PEARLED PEARLFISH SLEEPS IN THE BEDROOM (round 1675). A pearled pearlfish (OS_PitPearledPearlfish, one giant
// clam in fifty, PitClams, round 1244) crept into a clam to sleep and never came out, and at home it did nothing but sit
// on a shelf being worth a good deal. Now, set down indoors in a room with a bed in it, it sleeps along with whoever
// sleeps there: every 1000 ticks each colonist asleep in a bed in its room has "slept by the pearled pearlfish"
// (OS_PitThought_SleptByPearlfish, +2, a day; renewed while they sleep, one at a time however many fish). The inspect
// line says whether it is in a room where people sleep. ErrorOnce 81238150. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using System.Linq;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitPearledPearlfish : CompProperties
    {
        public CompProperties_PitPearledPearlfish() { compClass = typeof(CompPitPearledPearlfish); }
    }

    public class CompPitPearledPearlfish : ThingComp
    {
        public const string Thought = "OS_PitThought_SleptByPearlfish";
        public const int Interval = 1000;

        // an indoor room with a bed in it, or null
        Room Bedroom()
        {
            if (!parent.Spawned) return null;
            Room room = parent.GetRoom();
            if (room == null || room.PsychologicallyOutdoors || !room.ContainedBeds.Any()) return null;
            return room;
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned || Find.TickManager.TicksGame % Interval >= 250) return;
            try
            {
                Room room = Bedroom();
                if (room == null) return;
                IReadOnlyList<Pawn> ours = parent.Map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++)
                {
                    Pawn p = ours[i];
                    if (p.Dead || p.Awake() || !p.InBed() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, Thought);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pearled pearlfish asleep in the bedroom: " + e, 81238150); }
        }

        public override string CompInspectStringExtra()
        {
            if (!parent.Spawned) return null;
            if (Bedroom() != null) return "Asleep in a room where people sleep. They sleep the deeper for it.";
            return "It crept in to sleep. Kept in a bedroom, it would sleep along with whoever sleeps there.";
        }
    }
}
