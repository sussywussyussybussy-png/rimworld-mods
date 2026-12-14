// THE AMBER WINDOWS (round 544, 14 Dec). The amber trench's description says of the shapes in its stone: "Some of them
// still are" alive. On its ledges stand amber windows (OS_PitFeature_AmberWindow, PitPlacesG.cs AmberLayout), each with a
// creature caught in it; at night some have moved (OS_PitFeature_AmberWindowWaking, PitNightShift). Break a waking one
// and what was in it gets out: one of the trench's own creatures by day (Freed), with a mote, and a message the first
// time on a layer. Break the great inclusion, the boulder with the fish-lizard curled in it, at any hour, and the
// fish-lizard gets out too: an ichthyosaur, which hunts divers (a letter). Called from CompPitSalvage (PitSalvage.cs).
// Not saved. ErrorOnce 81241576 (in PitSalvage.cs). Not tested in the game. C# 5.
using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitAmberWaking
    {
        public const string Waking = "OS_PitFeature_AmberWindowWaking", Great = "OS_PitFeature_GreatInclusion", Lizard = "Fish_Pit_Ichthyosaur";
        static readonly string[] Freed = { "Fish_Pit_AmberAmmonite", "Fish_Pit_Anomalocaris", "Fish_Pit_Orthocone", "Fish_Pit_HorseshoeCrab", "Fish_Pit_Placodus" };
        static Map told;

        public static void Broken(Map map, IntVec3 at, string defName)
        {
            if (map == null || defName == null) return;
            if (defName == Waking)
            {
                FishPawn f = PitMenagerie.Spawn(Freed[Rand.Range(0, Freed.Length)], map, at);
                if (f == null) return;
                MoteMaker.ThrowText(f.DrawPos, map, "*it moves*", new Color(0.7f, 1f, 0.75f), 3.5f);
                if (told == map) return;
                told = map;
                Messages.Message("The amber window came away from the trench wall in pieces, and what was caught in it, that had moved since the morning, was not dead: the " + f.LabelShort + " shook the last of the amber off itself and swam away down the trench.",
                    new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (defName == Great)
            {
                FishPawn f = PitMenagerie.Spawn(Lizard, map, at);
                if (f == null) return;
                MoteMaker.ThrowText(f.DrawPos, map, "*CRACK*", new Color(1f, 0.75f, 0.35f), 4f);
                Find.LetterStack.ReceiveLetter("The great inclusion", "The boulder of clear amber came apart under the picks, and the fish-lizard curled up in it uncurled. It has been in there since before there were people, and it is hungry.",
                    LetterDefOf.ThreatSmall, new LookTargets(f));
            }
        }
    }
}
