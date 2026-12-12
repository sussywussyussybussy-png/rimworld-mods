// THE FISH IN THE GLASS FINISHES ITS TURN (round 1642). A fish in glass (OS_PitGlassFish, from a caught spire in the
// glass forest, PitCaughtGlass, round 1553) has been about to finish its turn for longer than anyone has been alive,
// and at home it did nothing but sit there being about to. Now, set down indoors, it is looked at every 2500 ticks:
// when a colonist is awake in its room, one time in 150 the colonist nearest it sees it finish the turn
// (OS_PitThought_GlassFishTurned, +4, two days), and a message says nobody else saw it move. It happens once to each
// fish: after that it faces the other way (Thing_PitGlassFish draws PitGlassFishTurned, PitArt_HomeKeepsakes2.py),
// its label says "turned" and its inspect line names who saw it. Out of a stack only one turns (split off beside it);
// turned and unturned fish do not stack. CompPitGlassFish.turned and .seenBy are saved.
// ErrorOnce 81237982. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class CompProperties_PitGlassFish : CompProperties
    {
        public float odds = 1f / 150f;
        public CompProperties_PitGlassFish() { compClass = typeof(CompPitGlassFish); }
    }

    public class CompPitGlassFish : ThingComp
    {
        public const string Thought = "OS_PitThought_GlassFishTurned";
        public bool turned;
        public string seenBy;

        CompProperties_PitGlassFish Props { get { return (CompProperties_PitGlassFish)props; } }

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref turned, "osGlassFishTurned", false);
            Scribe_Values.Look(ref seenBy, "osGlassFishSeenBy");
        }

        public override bool AllowStackWith(Thing other)
        {
            CompPitGlassFish o = other.TryGetComp<CompPitGlassFish>();
            return o == null || o.turned == turned;
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompPitGlassFish o = piece.TryGetComp<CompPitGlassFish>();
            if (o != null) { o.turned = turned; o.seenBy = seenBy; }
        }

        public override string TransformLabel(string label)
        {
            return turned ? label + " (turned)" : label;
        }

        static bool Looking(Pawn p, Room room)
        {
            return p != null && !p.Dead && !p.Downed && p.Awake() && !p.Drafted && !p.InMentalState && p.GetRoom() == room;
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (turned || !parent.Spawned || Find.TickManager.TicksGame % 2500 >= 250) return;
            try
            {
                Room room = parent.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                Pawn seer = null;
                foreach (Pawn p in parent.Map.mapPawns.FreeColonistsSpawned)
                    if (Looking(p, room) && (seer == null || p.Position.DistanceToSquared(parent.Position) < seer.Position.DistanceToSquared(parent.Position))) seer = p;
                if (seer == null || !Rand.Chance(Props.odds)) return;
                Turn(seer);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fish in the glass finishing its turn: " + e, 81237982); }
        }

        void Turn(Pawn seer)
        {
            Map map = parent.Map;
            Thing fish = parent;
            CompPitGlassFish c = this;
            if (parent.stackCount > 1)
            {
                fish = parent.SplitOff(1);
                c = fish.TryGetComp<CompPitGlassFish>();
                if (c == null) return;
            }
            c.turned = true;
            c.seenBy = seer.LabelShort;
            if (fish != parent && !GenPlace.TryPlaceThing(fish, parent.Position, map, ThingPlaceMode.Near))
            {
                c.turned = false; c.seenBy = null;
                parent.TryAbsorbStack(fish, false);
                return;
            }
            if (fish == parent) parent.DirtyMapMesh(map);
            PitThoughts.Give(seer, Thought);
            MoteMaker.ThrowText(fish.DrawPos, map, "*it moved*", 3f);
            Messages.Message(seer.LabelShort + " swears the fish in the glass has finished its turn. It faces the other way now, and its mouth is shut. Nobody else saw it move.",
                new LookTargets(fish), MessageTypeDefOf.PositiveEvent, false);
        }

        public override string CompInspectStringExtra()
        {
            if (turned) return "It has finished its turn and faces the other way." + (string.IsNullOrEmpty(seenBy) ? "" : " " + seenBy + " saw it happen.");
            return "Still about to finish its turn. Kept indoors where people are about, someone may yet see it.";
        }
    }

    // the fish in the glass facing the other way, once it has turned
    public class Thing_PitGlassFish : ThingWithComps
    {
        public const string TurnedTex = "OpenSeas/Cesspit/PitGlassFishTurned";
        static Graphic turnedGraphic;

        public override Graphic Graphic
        {
            get
            {
                CompPitGlassFish c = GetComp<CompPitGlassFish>();
                if (c == null || !c.turned || def.graphicData == null) return base.Graphic;
                if (turnedGraphic == null) turnedGraphic = GraphicDatabase.Get<Graphic_Single>(TurnedTex, ShaderDatabase.Cutout, def.graphicData.drawSize, Color.white);
                return turnedGraphic;
            }
        }
    }
}
