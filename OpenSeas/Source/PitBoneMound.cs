// THE SEXTONS' HEAP AS A PLACE (round 1254). The sextons carry the hall's carcasses off to a heap (PitTidy). Every one
// they ever carried is counted here, across all dives (PitBoneMound.swept). Once they have carried Mound or more, every
// later drowned hall has the heap grown into a bone mound (OS_PitBoneMound, Building_PitBoneMound), years of the
// sextons' tidying, with bone worms (the bone choir's little red plumes) grown out of it, more the more was swept, up to
// MostWorms. A message the first time a diver comes near one. A colonist right beside it has "Sift the bone mound",
// once a mound: the sextons sweep up everything, so there is silver in it, and sometimes a megalodon's tooth.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitBoneMound : GameComponent
    {
        public const string MoundDef = "OS_PitBoneMound", Worm = "Fish_Pit_BoneWorm";
        public const int Mound = 6, MostWorms = 6;
        public int swept;
        public bool told;

        public PitBoneMound(Game g) { }
        public static PitBoneMound Get { get { return Current.Game == null ? null : Current.Game.GetComponent<PitBoneMound>(); } }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref swept, "osSextonsSwept", 0);
            Scribe_Values.Look(ref told, "osBoneMoundTold", false);
        }

        // from PitTidy: one more carcass carried to the heap
        public static void Swept()
        {
            PitBoneMound g = Get;
            if (g != null) g.swept++;
        }

        // from PitTidy, on the drowned hall, any time: raise the mound once, if enough was ever swept
        public static void Tick(Map map, PitMapMemory mem)
        {
            PitBoneMound g = Get;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(MoundDef);
            if (g == null || def == null || g.swept < Mound) return;
            List<Thing> have = map.listerThings.ThingsOfDef(def);
            if (have.Count == 0)
            {
                IntVec3 at = mem.heap;
                if (!at.IsValid && !CellFinder.TryFindRandomCell(map, delegate(IntVec3 c) { return CesspitFish.Swims(c, map) && c.Standable(map); }, out at)) return;
                mem.heap = at;
                if (at.GetEdifice(map) != null) return;
                GenSpawn.Spawn(ThingMaker.MakeThing(def), at, map);
                int worms = Math.Min(MostWorms, 1 + g.swept / 6);
                for (int i = 0; i < worms; i++)
                {
                    Pawn w = PitTricks.Make(Worm);
                    IntVec3 c;
                    if (w == null || !CellFinder.TryFindRandomCellNear(at, map, 2, delegate(IntVec3 x) { return x.Standable(map) && x != at; }, out c)) continue;
                    GenSpawn.Spawn(w, c, map, Rot4.Random);
                }
                return;
            }
            if (g.told) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
                if (ours[i].Position.InHorDistOf(have[0].Position, 10f))
                {
                    g.told = true;
                    Messages.Message(ours[i].LabelShort + " has found where the sextons take everything: a mound of bones higher than a person, years of tidying, grown over with little red bone worms. It is very neat.",
                        new LookTargets(have[0]), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
        }

        // from CesspitDive's colonist buttons
        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(MoundDef);
            if (def == null) return null;
            List<Thing> have = p.Map.listerThings.ThingsOfDef(def);
            Building_PitBoneMound m = null;
            for (int i = 0; i < have.Count; i++)
                if (have[i].Position.AdjacentTo8WayOrInside(p.Position)) { m = have[i] as Building_PitBoneMound; break; }
            if (m == null) return null;
            Building_PitBoneMound mound = m;
            var c = new Command_Action
            {
                defaultLabel = "Sift the bone mound",
                defaultDesc = "The sextons sweep up everything that falls in the hall, not only bones. " + p.LabelShort + " could sift through the mound for whatever else they carried here.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitBoneMound", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { mound.Sift(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] sifting the bone mound: " + e, 81224476); }
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " is down.");
            else if (mound.sifted) c.Disable("Someone has sifted this mound already.");
            return c;
        }
    }

    public class Building_PitBoneMound : Building
    {
        public bool sifted;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref sifted, "osSifted", false);
        }

        public void Sift(Pawn p)
        {
            if (sifted || !Spawned) return;
            sifted = true;
            var found = new List<string>();
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = Rand.RangeInclusive(15, 45);
            GenPlace.TryPlaceThing(silver, p.Position, Map, ThingPlaceMode.Near);
            found.Add(silver.LabelShort);
            ThingDef tooth = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitMegalodonTooth");
            if (tooth != null && Rand.Chance(0.3f))
            {
                GenPlace.TryPlaceThing(ThingMaker.MakeThing(tooth), p.Position, Map, ThingPlaceMode.Near);
                found.Add("a megalodon's tooth");
            }
            MoteMaker.ThrowText(p.DrawPos, Map, "*rattle*", 2.5f);
            Messages.Message(p.LabelShort + " has sifted the bone mound and found " + string.Join(" and ", found.ToArray()) + ", swept up with the rest.",
                new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            PitBoneMound g = PitBoneMound.Get;
            string add = (g != null ? g.swept + " carcasses carried here by the sextons, over all the colony's dives." : "") + (sifted ? " Sifted." : "");
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }
    }
}
