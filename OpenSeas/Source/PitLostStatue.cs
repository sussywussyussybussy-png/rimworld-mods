// THE ONES WHO STAYED DOWN (round 1262). Every colonist whose body was left on a layer when it went (PitStrand.Sink) is
// remembered, with the cesspit gear they had on (PitBottles.lost). On every other dive into the drowned hall, one of
// its stone divers is one of them: a statue (OS_PitLostStatue, Building_PitLostStatue) stands among the others,
// named, in stone copies of the helmet and suit they wore. The first time a colonist comes within six cells and can
// see it, the whole party on the layer is told and takes it to heart (OS_PitThought_LostStatue). It goes with the
// layer like everything else. ErrorOnce 81224485. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitLostStatue
    {
        public const string Def = "OS_PitLostStatue", Feature = "OS_PitFeature_Statue", Thought = "OS_PitThought_LostStatue";
        public const float Chance = 0.5f, Sees = 6f;
        static readonly HashSet<int> rolled = new HashSet<int>();        // hall maps already rolled for (not saved: a reload rolls once more, at most)

        public static void Remember(Pawn p)
        {
            PitBottles b = PitBottles.Get;
            if (b == null || p == null || p.Faction != Faction.OfPlayer || p.RaceProps == null || !p.RaceProps.Humanlike) return;
            var gear = new List<string>();
            if (p.apparel != null)
                foreach (Apparel a in p.apparel.WornApparel)
                    if (a != null && a.def.defName.StartsWith("OS_Pit")) gear.Add(a.def.label);
            string name = p.Name != null ? p.Name.ToStringShort : p.LabelShort;
            b.lost.Add(name.Replace("|", " ") + "|" + string.Join(" and ", gear.ToArray()));
        }

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != "Hall") return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (def == null) return;
            List<Thing> mine = map.listerThings.ThingsOfDef(def);
            if (mine.Count == 0 && !rolled.Contains(map.uniqueID))
            {
                rolled.Add(map.uniqueID);
                Raise(map, def);
                return;
            }
            for (int i = 0; i < mine.Count; i++)
            {
                Building_PitLostStatue s = mine[i] as Building_PitLostStatue;
                if (s == null || s.found || !s.Spawned) continue;
                Pawn by = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.Position.InHorDistOf(s.Position, Sees) && GenSight.LineOfSight(p.Position, s.Position, map, true)) { by = p; break; }
                if (by == null) continue;
                s.found = true;
                Found(s, by);
            }
        }

        static void Raise(Map map, ThingDef def)
        {
            PitBottles b = PitBottles.Get;
            ThingDef feat = DefDatabase<ThingDef>.GetNamedSilentFail(Feature);
            if (b == null || b.lost.Count == 0 || feat == null || !Rand.Chance(Chance)) return;
            List<Thing> statues = map.listerThings.ThingsOfDef(feat);
            if (statues.Count == 0) return;
            Thing near = statues.RandomElement();
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(near.Position, map, 3, delegate(IntVec3 c)
                { return c.Standable(map) && c.GetEdifice(map) == null && c.GetFirstPawn(map) == null && c.GetFirstItem(map) == null; }, out at)) return;
            Building_PitLostStatue s = ThingMaker.MakeThing(def) as Building_PitLostStatue;
            if (s == null) return;
            string[] parts = b.lost.RandomElement().Split('|');
            s.who = parts[0];
            s.gear = parts.Length > 1 ? parts[1] : "";
            GenSpawn.Spawn(s, at, map);
        }

        static void Found(Building_PitLostStatue s, Pawn by)
        {
            Map map = s.Map;
            Messages.Message(by.LabelShort + " has stopped in front of one of the drowned hall's stone divers. It has " + s.who + "'s face"
                + (string.IsNullOrEmpty(s.gear) ? "." : ", and it is wearing " + s.gear + ", in stone.")
                + " " + s.who + " never came up. Nobody carved this.", new LookTargets(s), MessageTypeDefOf.NeutralEvent, false);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            if (t == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
        }
    }

    public class Building_PitLostStatue : Building
    {
        public string who = "a diver", gear = "";
        public bool found;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref who, "osLostWho", "a diver");
            Scribe_Values.Look(ref gear, "osLostGear", "");
            Scribe_Values.Look(ref found, "osLostFound", false);
        }

        public override string LabelNoCount { get { return "statue of " + who; } }

        public override string DescriptionFlavor
        {
            get
            {
                return "A stone diver among the others in the drowned hall, facing down. This one has " + who + "'s face"
                    + (string.IsNullOrEmpty(gear) ? ", and the old suit the others wear." : ", and stone copies of the " + gear + " " + who + " had on the last time anyone saw them.");
            }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string add = who + " went down and never came up.";
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }
    }
}
