// THE KEEPER'S FANG, TOLD AGAIN (round 1625). A dead lair keeper's fang (OS_PitKeeperFang, PitLandmarks.Trophies,
// round 1186) did nothing at home but sit there being beautiful. Now, set down indoors in a room people sit in (a
// dining room, rec room, bedroom, barracks or the sushi bar's room), it gets picked up: looked over every 2500 ticks,
// and when two or more colonists are awake in the room with it and it has not been told in the last day, the one
// standing nearest it tells the story of the keeper again (OS_PitThought_ToldKeeperTale, +3, a day) and everyone
// else in the room hears it (OS_PitThought_HeardKeeperTale, +2, a day). CompPitKeeperFang.toldAt is saved.
// ErrorOnce 81237900. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitKeeperFang : CompProperties
    {
        public int againTicks = 60000;
        public CompProperties_PitKeeperFang() { compClass = typeof(CompPitKeeperFang); }
    }

    public class CompPitKeeperFang : ThingComp
    {
        public const string Told = "OS_PitThought_ToldKeeperTale", Heard = "OS_PitThought_HeardKeeperTale";
        static readonly string[] Rooms = { "DiningRoom", "RecRoom", "Bedroom", "Barracks", "OS_SushiBarRoom" };
        int toldAt = -999999;

        CompProperties_PitKeeperFang Props { get { return (CompProperties_PitKeeperFang)props; } }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref toldAt, "osFangToldAt", -999999);
        }

        static bool Listening(Pawn p, Room room)
        {
            return p != null && !p.Dead && !p.Downed && p.Awake() && !p.Drafted && !p.InMentalState && p.needs != null && p.needs.mood != null && p.GetRoom() == room;
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (!parent.Spawned || Find.TickManager.TicksGame % 2500 >= 250) return;
            if (Find.TickManager.TicksGame - toldAt < Props.againTicks) return;
            try
            {
                Room room = parent.GetRoom();
                if (room == null || room.PsychologicallyOutdoors || room.Role == null || Array.IndexOf(Rooms, room.Role.defName) < 0) return;
                List<Pawn> here = new List<Pawn>();
                foreach (Pawn p in parent.Map.mapPawns.FreeColonistsSpawned) if (Listening(p, room)) here.Add(p);
                if (here.Count < 2) return;
                Pawn teller = here[0];
                for (int i = 1; i < here.Count; i++)
                    if (here[i].Position.DistanceToSquared(parent.Position) < teller.Position.DistanceToSquared(parent.Position)) teller = here[i];
                toldAt = Find.TickManager.TicksGame;
                PitThoughts.Give(teller, Told);
                for (int i = 0; i < here.Count; i++) if (here[i] != teller) PitThoughts.Give(here[i], Heard);
                MoteMaker.ThrowText(teller.DrawPos, parent.Map, "*the keeper*", 3f);
                Messages.Message(teller.LabelShort + " has picked up the keeper's fang and is telling the story of the lair again. " + (here.Count == 2 ? "One other is" : (here.Count - 1) + " others are") + " listening.",
                    new LookTargets(teller), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the keeper's fang, told again: " + e, 81237900); }
        }

        public override string CompInspectStringExtra()
        {
            int ago = Find.TickManager.TicksGame - toldAt;
            if (ago < Props.againTicks) return "Its story was told " + (ago < 2500 ? "within the hour." : "about " + (ago / 2500) + " hours ago.");
            return "Set down indoors where people sit, and someone will pick it up and tell the story.";
        }
    }
}
