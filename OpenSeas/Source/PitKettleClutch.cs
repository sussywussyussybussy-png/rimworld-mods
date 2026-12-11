// THE KETTLE OCTOPUS'S EGGS (round 1247). The kettle octopus (PitBiomes.Rares, the brine vents) broods a clutch in the
// hottest crack of the vents. Layers are not kept, so her clutch is remembered by the colony instead: once a diver has
// met her over her eggs (PitRareMeet), the clutch counts down HatchDays. If a colonist kills her before then, the eggs go
// cold. If she is left alone, the eggs hatch: a letter says so, every colonist is glad of it (OS_PitKettleHatched), and
// the next dive to the brine vents sees the shoal of young rise from the crack (a cloud of purple motes) and finds her
// empty egg cases there to bring home (OS_PitKettleEggCases, a little keepsake for a shelf). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitKettleClutch : GameComponent
    {
        public const string Kettle = "Fish_Pit_KettleOctopus", Cases = "OS_PitKettleEggCases", Glad = "OS_PitKettleHatched";
        public const int HatchDays = 5;
        public int metAt = -1;          // tick a diver first saw her over this clutch; -1 none brooding
        public bool young;              // hatched, and the next vents dive will see the young rise

        public PitKettleClutch(Game g) { }
        public static PitKettleClutch Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitKettleClutch>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref metAt, "osKettleMetAt", -1);
            Scribe_Values.Look(ref young, "osKettleYoung", false);
        }

        // from PitRareMeet: a diver has met her over the eggs
        public static void Met(string defName)
        {
            PitKettleClutch c = Get;
            if (c == null || defName != Kettle || c.metAt >= 0 || c.young) return;
            c.metAt = Find.TickManager.TicksGame;
        }

        // from FishPawn.Kill: killed by the colony before they hatched, the eggs go cold
        public static void Killed(FishPawn f, DamageInfo? dinfo)
        {
            PitKettleClutch c = Get;
            if (c == null || c.metAt < 0 || f == null || f.Fish == null || f.Fish.defName != Kettle) return;
            Pawn by = dinfo.HasValue ? dinfo.Value.Instigator as Pawn : null;
            if (by == null || by.Faction != Faction.OfPlayer) return;
            c.metAt = -1;
            Messages.Message("With the kettle octopus gone, her eggs will go cold in the crack of the vents. They will not hatch now.", new LookTargets(f), MessageTypeDefOf.NegativeEvent, false);
        }

        public override void GameComponentTick()
        {
            if (metAt < 0 || Find.TickManager.TicksGame % 2500 != 0) return;
            if (Find.TickManager.TicksGame - metAt < HatchDays * 60000) return;
            metAt = -1;
            young = true;
            Find.LetterStack.ReceiveLetter("The kettle's eggs have hatched",
                "Far down on the brine vents, the kettle octopus's eggs have hatched. Everyone has heard it somehow: a shoal of young no bigger than a thumbnail, rising out of the hottest crack in the floor, and their mother, who never ate the whole time, let them go.\n\nThe next diver down to the brine vents may still see them.",
                LetterDefOf.PositiveEvent);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Glad);
            if (t == null) return;
            foreach (Pawn p in PawnsFinder.AllMaps_FreeColonistsSpawned)
                if (p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }

        // from PitHunt, each layer: the next vents dive sees the young rise and finds the empty cases
        public static void Tick(Map map)
        {
            PitKettleClutch c = Get;
            if (c == null || !c.young) return;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return;
            PitBiome b = PitBiomes.Of(depth);
            if (b == null || b.key != PitVents.Place) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            Pawn who = null;
            for (int i = 0; i < ours.Count; i++) if (!ours[i].Dead && !ours[i].Downed && ours[i].Awake()) { who = ours[i]; break; }
            if (who == null) return;
            c.young = false;
            IntVec3 at = who.Position;
            for (int i = 0; i < 12; i++)
            {
                IntVec3 cell = at + GenRadial.RadialPattern[Rand.Range(2, 40)];
                if (cell.InBounds(map)) FleckMaker.ThrowSmoke(cell.ToVector3Shifted(), map, 0.4f);
                if (i % 3 == 0 && cell.InBounds(map)) MoteMaker.ThrowText(cell.ToVector3Shifted(), map, "*", new Color(0.75f, 0.45f, 0.9f), 2.5f);
            }
            ThingDef cases = DefDatabase<ThingDef>.GetNamedSilentFail(Cases);
            Thing left = null;
            if (cases != null) left = GenSpawn.Spawn(ThingMaker.MakeThing(cases), at, map);
            Messages.Message(who.LabelShort + " has come down onto the brine vents into a cloud of young kettle octopuses, hundreds, each the size of a thumbnail, rising purple from the hottest crack and scattering up into the dark. Their empty egg cases are still stuck to the stone.",
                left != null ? new LookTargets(left) : new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
