// THE ONES WHO STAYED DOWN (round 1262). Every colonist whose body was left on a layer when it went (PitStrand.Sink) is
// remembered, with the cesspit gear they had on (PitBottles.lost). On every other dive into the drowned hall, one of
// its stone divers is one of them: a statue (OS_PitLostStatue, Building_PitLostStatue) stands among the others,
// named, in stone copies of the helmet and suit they wore. The first time a colonist comes within six cells and can
// see it, the whole party on the layer is told and takes it to heart (OS_PitThought_LostStatue). It goes with the
// layer like everything else. ErrorOnce 81224485. Not tested in the game. C# 5.
// BROUGHT HOME (round 1622). A colonist right beside a lost statue that has been found has "Bring <name> home": it is
// worked loose from the hall floor and comes away as it is, a minified statue (OS_PitLostStatueHome, the same class,
// with its name and gear), to be carried up or sent up the line. Set up at home (on a player home map), the colony
// is told, the "one of ours in the drowned hall" thought goes from everyone, they all get "brought them home"
// (OS_PitThought_LostStatueHome, +4, six days), and the name leaves PitBottles.lost, so the hall raises them no more.
// At home it is a memorial with a brass plate (beauty 20). ErrorOnce 81237881-81237883.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLostStatue
    {
        public const string Def = "OS_PitLostStatue", Feature = "OS_PitFeature_Statue", Thought = "OS_PitThought_LostStatue";
        public const string HomeDef = "OS_PitLostStatueHome", HomeThought = "OS_PitThought_LostStatueHome";   // round 1622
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

        // round 1622: from CesspitDive's colonist buttons, beside a found lost statue in the hall
        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Def);
            if (def == null || DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef) == null) return null;
            Building_PitLostStatue s = null;
            List<Thing> mine = p.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < mine.Count; i++)
            {
                Building_PitLostStatue b = mine[i] as Building_PitLostStatue;
                if (b != null && b.Spawned && b.found && b.Position.AdjacentTo8WayOrInside(p.Position)) { s = b; break; }
            }
            if (s == null) return null;
            Building_PitLostStatue statue = s;
            var c = new Command_Action
            {
                defaultLabel = "Bring " + s.who + " home",
                defaultDesc = "The hall has kept " + s.who + " in stone among its divers. " + p.LabelShort + " could work the statue loose from the floor and get it up to the surface, so that " + s.who + " comes home after all.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitLostStatueHome", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Bring(p, statue); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] bringing a lost statue home: " + e, 81237882); }
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " is down.");
            return c;
        }

        static void Bring(Pawn p, Building_PitLostStatue s)
        {
            ThingDef home = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (home == null || s == null || !s.Spawned) return;
            Map map = s.Map;
            IntVec3 at = s.Position;
            Building_PitLostStatue moved = ThingMaker.MakeThing(home) as Building_PitLostStatue;
            if (moved == null) return;
            moved.who = s.who;
            moved.gear = s.gear;
            moved.found = true;
            if (s.def.destroyable) s.Destroy(DestroyMode.Vanish); else s.DeSpawn(DestroyMode.Vanish);   // hall features cannot be destroyed
            Thing mini = MinifyUtility.MakeMinified(moved);
            GenPlace.TryPlaceThing(mini, at, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos, map, "*grind*", 2.5f);
            Messages.Message(p.LabelShort + " has worked the statue of " + moved.who + " loose from the floor of the drowned hall. The other stone divers have not turned to watch. Get " + moved.who + " up to the surface.",
                new LookTargets(mini), MessageTypeDefOf.PositiveEvent, false);
        }

        // round 1622: set up at home for the first time (Building_PitLostStatue.SpawnSetup)
        public static void Home(Building_PitLostStatue s)
        {
            Map map = s.Map;
            PitBottles b = PitBottles.Get;
            if (b != null) b.lost.Remove(s.who + "|" + s.gear);
            ThoughtDef old = DefDatabase<ThoughtDef>.GetNamedSilentFail(Thought);
            foreach (Pawn p in PawnsFinder.AllMaps_FreeColonists)
            {
                if (p.needs == null || p.needs.mood == null) continue;
                if (old != null) p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(old);
                PitThoughts.Give(p, HomeThought);
            }
            Messages.Message(s.who + " is home. The statue from the drowned hall stands in the air now, with the weed drying on it, and someone has already left flowers.",
                new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
        }
    }

    public class Building_PitLostStatue : Building
    {
        public string who = "a diver", gear = "";
        public bool found;
        public bool home;          // round 1622: set up at home once

        bool AtHome { get { return def.defName == PitLostStatue.HomeDef; } }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            base.SpawnSetup(map, respawningAfterLoad);
            if (home || respawningAfterLoad || !AtHome || map == null || !map.IsPlayerHome || CesspitLayers.DepthOf(map) >= 1) return;
            home = true;
            try { PitLostStatue.Home(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lost statue set up at home: " + e, 81237883); }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref who, "osLostWho", "a diver");
            Scribe_Values.Look(ref gear, "osLostGear", "");
            Scribe_Values.Look(ref found, "osLostFound", false);
            Scribe_Values.Look(ref home, "osLostHome", false);
        }

        public override string LabelNoCount { get { return "statue of " + who; } }

        public override string DescriptionFlavor
        {
            get
            {
                if (AtHome)
                    return "A stone diver from the drowned hall with " + who + "'s face, brought up into the air and set on a plinth with a small brass plate. "
                        + (string.IsNullOrEmpty(gear) ? "It still wears the old suit the others wear." : "It still wears stone copies of the " + gear + " " + who + " had on.")
                        + " There is dried weed on its legs that nobody has quite liked to pick off.";
                return "A stone diver among the others in the drowned hall, facing down. This one has " + who + "'s face"
                    + (string.IsNullOrEmpty(gear) ? ", and the old suit the others wear." : ", and stone copies of the " + gear + " " + who + " had on the last time anyone saw them.");
            }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string add = who + " went down and never came up." + (home ? " They are home now." : "");
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }
    }
}
