// THE STONE CARP AS A STATUE (round 1253). Standing still, the stone carp (the drowned hall's rare visitor) is a statue
// again (FishPawn.PreApplyDamage). A colonist right beside it while it stands still has "Lift the stone carp": it is
// lifted off the floor as it is, a statue (OS_PitStoneCarpStatue, minified), to be carried up or sent up the line.
// But it is only being a statue: left lying on any cesspit layer with no colonist beside it, now and then it has had
// enough (WakeChance a check), and swims off again as a stone carp. Once on the surface it stays still for good, a
// statue for the pit bar's beach. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitStoneCarp
    {
        public const string Carp = "Fish_Pit_StoneCarp", Statue = "OS_PitStoneCarpStatue";
        public const float WakeChance = 0.04f;

        static FishPawn Still(Pawn p)
        {
            IReadOnlyList<Pawn> all = p.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != Carp || !f.Position.AdjacentTo8WayOrInside(p.Position)) continue;
                if (f.pather != null && f.pather.Moving) continue;
                return f;
            }
            return null;
        }

        // from CesspitDive's colonist buttons
        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1) return null;
            FishPawn f = Still(p);
            if (f == null) return null;
            FishPawn carp = f;
            var c = new Command_Action
            {
                defaultLabel = "Lift the stone carp",
                defaultDesc = "The stone carp is standing still, and while it stands still it is a statue. " + p.LabelShort + " could lift it off the floor as it is, and get it to the surface before it remembers it is a fish.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitStoneCarpStatue", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Lift(p, carp); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] lifting the stone carp: " + e, 81224473); }
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " is down.");
            return c;
        }

        static void Lift(Pawn p, FishPawn carp)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Statue);
            if (def == null || carp == null || !carp.Spawned) return;
            Map map = carp.Map;
            IntVec3 at = carp.Position;
            carp.Destroy(DestroyMode.Vanish);
            Thing statue = MinifyUtility.MakeMinified(ThingMaker.MakeThing(def));
            GenPlace.TryPlaceThing(statue, at, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos, map, "*heave*", 2.5f);
            Messages.Message(p.LabelShort + " has lifted the stone carp off the floor while it was being a statue. It is very heavy, and it has not moved. Yet. Get it up to the surface, and do not leave it lying.",
                new LookTargets(statue), MessageTypeDefOf.PositiveEvent, false);
        }

        // from PitHunt, each layer, every 250 ticks: left lying alone, now and then it swims off again
        public static void Tick(Map map)
        {
            if (CesspitLayers.DepthOf(map) < 1) return;
            List<Thing> minis = map.listerThings.ThingsInGroup(ThingRequestGroup.MinifiedThing);
            for (int i = minis.Count - 1; i >= 0; i--)
            {
                MinifiedThing m = minis[i] as MinifiedThing;
                if (m == null || !m.Spawned || m.InnerThing == null || m.InnerThing.def.defName != Statue) continue;
                bool watched = false;
                IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
                for (int j = 0; j < ours.Count; j++) if (ours[j].Position.InHorDistOf(m.Position, 1.5f)) { watched = true; break; }
                if (watched || !Rand.Chance(WakeChance)) continue;
                Pawn carp = PitTricks.Make(Carp);
                if (carp == null) continue;
                IntVec3 at = m.Position;
                m.Destroy(DestroyMode.Vanish);
                GenSpawn.Spawn(carp, at, map, Rot4.Random);
                MoteMaker.ThrowText(carp.DrawPos, map, "*grind*", 2.5f);
                Messages.Message("The stone carp, left lying on the floor, has had enough of being a statue. It has swum off.", new LookTargets(carp), MessageTypeDefOf.NegativeEvent, false);
            }
        }
    }
}
