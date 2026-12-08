// THE DROWNED OBSERVATORY (round 670), a stratum below the unbottom. A great round hall under a dome that opens on
// nothing, brass telescopes everywhere (OS_PitFeature_Telescope), all pointing down at the floor: dark slate set with
// points of light in patterns, a night sky seen from above. By day lensfish look through the lenses, orrery crabs walk
// with planets in their shells and a chart ray lies spotted like a star map; at night comet eels cross, moon snails
// wax and wane, and the eclipse shark hunts (the night roster). Every 250 ticks on a cesspit layer, from PitHunt:
//  - CHARTING. At night (the lights in the floor are brighter then), a diver with their eye to a telescope (within a
//    step and a half of one) four looks running (PitMapMemory.gazing) charts a constellation in the floor: one the
//    colony has not charted before, from twelve (PitLog.charted), named in a message ("the Kettle, 3 of 12"); a good
//    deal of Intellectual learned, and "charted a constellation in the floor" (+3 for two days). Once a dive for each
//    diver (charting). With all twelve charted, they find only old friends: the learning, and no new name. Stepping away
//    loses the count. By day the floor is too faint: the first time, a message says to come back at night.
//  - STAR CHARTS (round 671). Charting leaves a star chart of that constellation at the diver's feet
//    (OS_PitStarChart, named for it). At home any colonist can study it once (CompPitStarChart keeps the readers):
//    Intellectual, and "studied a star chart" (+2 for a day). The chart is not used up.
//  - THE ASTRONOMER, ALIVE (round 672). While the astronomer is on the layer, alive and up, its glow lights the floor
//    by day as well (charting works at any hour), and it points: two looks to chart, not four ("*points*"). The first
//    time, a letter (PitMapMemory.toldAstronomer).
//  - THE ASTRONOMER, DEAD (round 673). Butchered, it leaves its eye (OS_PitAstronomerEye, PitKeepsakes), a great grey
//    lens; with steel it makes a star lamp (OS_PitStarLamp, Building_PitStarLamp). At night the lamp throws the
//    observatory's lights onto the ceiling of its room and colonists asleep there sleep under the drowned stars (+2,
//    +4 with six constellations charted, +6 with all twelve). Not outdoors. Behind the bar unlock like the others.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStars
    {
        public const string Key = "Stars", ScopeDef = "OS_PitFeature_Telescope";
        public const float Reach = 1.9f;
        public const int Looks = 4;
        public static readonly string[] Constellations = { "the Kettle", "the Little Diver", "the Eel and Ladder", "the Drowned Cook", "the Lantern", "the Two Anchors",
            "the Sleeping Whale", "the Open Hand", "the Crab's Crown", "the Lost Glove", "the Bell", "the Ladle" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ScopeDef);
            if (def == null) return;
            List<Thing> scopes = map.listerThings.ThingsOfDef(def);
            if (scopes.Count == 0) return;
            bool night = PitBiomes.NightNow();
            FishPawn astro = Astronomer(map);
            bool lit = night || astro != null;
            int looks = astro != null ? AstroLooks : Looks;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.charting.Contains(p.thingIDNumber)) continue;
                Thing scope = null;
                for (int i = 0; i < scopes.Count; i++) if (scopes[i].Position.InHorDistOf(p.Position, Reach)) { scope = scopes[i]; break; }
                if (scope == null) { mem.gazing.Remove(p.thingIDNumber); continue; }
                if (!lit)
                {
                    if (!mem.toldStars)
                    {
                        mem.toldStars = true;
                        Messages.Message(p.LabelShort + " has put their eye to one of the drowned observatory's telescopes, all of which point down at the floor. There are lights down there, in patterns, but by day they are too faint to make anything of. At night they would be brighter.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.gazing.TryGetValue(p.thingIDNumber, out n);
                mem.gazing[p.thingIDNumber] = ++n;
                if (n < looks) { MoteMaker.ThrowText(p.DrawPos, map, "*looks down*", 2f); continue; }
                mem.gazing.Remove(p.thingIDNumber);
                mem.charting.Add(p.thingIDNumber);
                if (astro != null) Helped(p, astro, map, mem, night);
                Chart(p, scope, map);
            }
        }

        // the astronomer, alive (round 672): while it is on the layer, its own glow lights the floor, by day too, and
        // it leans over the diver's telescope and points; charting takes two looks instead of four
        public const string AstronomerDef = "Fish_Pit_Astronomer";
        public const int AstroLooks = 2;

        static FishPawn Astronomer(Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == AstronomerDef) return f;
            }
            return null;
        }

        static void Helped(Pawn p, FishPawn astro, Map map, PitMapMemory mem, bool night)
        {
            MoteMaker.ThrowText(astro.DrawPos, map, "*points*", 3f);
            if (mem.toldAstronomer) return;
            mem.toldAstronomer = true;
            Find.LetterStack.ReceiveLetter("The astronomer points", "While " + p.LabelShort + " had their eye to a telescope in the drowned observatory, the astronomer came: a vast grey squid, glowing faintly all over" + (night ? "" : ", bright enough to light the floor in the middle of the day") + ". It leaned one long arm over " + p.LabelShort + "'s shoulder, very gently, and pointed down the telescope, at a shape in the lights.\n\nWhile the astronomer is on the layer, its light shows the floor by day as well as by night, and it helps: a constellation takes two looks to chart instead of four.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        static void Chart(Pawn p, Thing scope, Map map)
        {
            if (p.skills != null) p.skills.Learn(SkillDefOf.Intellectual, 2000f, true);
            PitLog log = PitLog.Get;
            var left = new List<string>();
            for (int i = 0; i < Constellations.Length; i++) if (log == null || !log.charted.Contains(Constellations[i])) left.Add(Constellations[i]);
            if (left.Count == 0)
            {
                MoteMaker.ThrowText(p.DrawPos, map, "*old friends*", 3f);
                Messages.Message(p.LabelShort + " has spent a while at a telescope in the drowned observatory, looking down at the lights in the floor, and found only old friends there: every one of the twelve is charted.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            string name = left[Rand.Range(0, left.Count)];
            if (log != null) log.charted.Add(name);
            PitThoughts.Give(p, "OS_PitThought_Charted");
            MoteMaker.ThrowText(p.DrawPos, map, "*" + name + "*", 4f);
            Messages.Message(p.LabelShort + " has kept their eye to a telescope in the drowned observatory long enough to see a shape in the lights of the floor, and has charted it: " + name + " (" + (log != null ? log.charted.Count : 1) + " of " + Constellations.Length + "). They have drawn it out on a sheet, to bring home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            try { Drop(name, p.Position, map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] star chart: " + e, 81224062); }
        }

        // round 671: the diver draws the constellation out, and the chart comes home in their hands
        public const string ChartDef = "OS_PitStarChart", EyeDef = "OS_PitAstronomerEye", LampDef = "OS_PitStarLamp";
        public const float ReadXp = 1200f;

        public static void Drop(string name, IntVec3 at, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ChartDef);
            if (def == null) return;
            Thing chart = ThingMaker.MakeThing(def);
            CompPitStarChart c = chart.TryGetComp<CompPitStarChart>();
            if (c != null) c.constellation = name;
            GenPlace.TryPlaceThing(chart, at, map, ThingPlaceMode.Near);
        }
    }

    // the astronomer's eye on a brass stand (round 673): at night it throws the drowned observatory's lights up onto the
    // ceiling of its room, and anyone asleep in that room sleeps under them; the more constellations the colony has
    // charted, the more of the sky it shows (three stages: a few, most, all twelve)
    public class Building_PitStarLamp : Building
    {
        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned || !PitBiomes.NightNow()) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int stage = Stage();
                if (Rand.Chance(0.1f)) MoteMaker.ThrowText(DrawPos, Map, stage == 2 ? "*all twelve, turning*" : "*stars on the ceiling*", 2f);
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    if (!p.Awake() && p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_StarLamp", stage);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] star lamp: " + e, 81224064); }
        }

        public static int Stage()
        {
            PitLog log = PitLog.Get;
            int n = log != null ? log.charted.Count : 0;
            return n >= PitStars.Constellations.Length ? 2 : n >= 6 ? 1 : 0;
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            PitLog log = PitLog.Get;
            int n = log != null ? log.charted.Count : 0;
            string mine = "At night, it shows " + (n == 0 ? "only loose stars, none of them charted yet" : n + " of the " + PitStars.Constellations.Length + " constellations the colony has charted") + " on the ceiling.";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }
    }

    // a star chart of one of the floor's constellations (round 671): each colonist may read it once
    public class CompPitStarChart : ThingComp
    {
        public string constellation;
        public List<int> readers = new List<int>();

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref constellation, "osConstellation", null);
            Scribe_Collections.Look(ref readers, "osChartReaders", LookMode.Value);
            if (readers == null) readers = new List<int>();
        }

        public override string TransformLabel(string label) { return constellation.NullOrEmpty() ? label : label + ": " + constellation; }

        public override string CompInspectStringExtra()
        {
            if (constellation.NullOrEmpty()) return null;
            return "The constellation " + constellation + ", charted in the floor of the drowned observatory. Read by " + readers.Count + (readers.Count == 1 ? " colonist." : " colonists.");
        }
    }

    public class CompProperties_PitStarChart : CompProperties { public CompProperties_PitStarChart() { compClass = typeof(CompPitStarChart); } }

    public class CompUseEffect_PitStarChart : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            CompPitStarChart c = parent.TryGetComp<CompPitStarChart>();
            if (c != null && c.readers.Contains(p.thingIDNumber)) return "Has already read this chart.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                CompPitStarChart c = parent.TryGetComp<CompPitStarChart>();
                if (c != null) c.readers.Add(usedBy.thingIDNumber);
                string name = c != null && !c.constellation.NullOrEmpty() ? c.constellation : "a constellation";
                if (usedBy.skills != null) usedBy.skills.Learn(SkillDefOf.Intellectual, PitStars.ReadXp, true);
                PitThoughts.Give(usedBy, "OS_PitThought_ReadStarChart");
                if (usedBy.MapHeld != null) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.MapHeld, "*" + name + "*", 3f);
                Messages.Message(usedBy.LabelShort + " has studied a star chart of " + name + ", drawn from the lights in the floor of the drowned observatory, and could find it now with their eyes shut.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reading a star chart: " + e, 81224063); }
        }
    }
}
