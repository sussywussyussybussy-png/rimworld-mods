// THE STRAND (the cesspit's surface). At dawn, on about two days in three, the crystal water leaves something on the
// cesspit's beach, at the edge of the water: what is growing and swimming in the first layer down as it is this
// season, so a colonist walking the sand can tell what is below before anyone dives.
//  - Mostly a handful of layer 1's own plant, torn loose (the harvest of the plant of the biome layer 1 is now).
//  - Sometimes one of layer 1's day fish, washed up dead (never a rare visitor).
//  - Now and then a little of a deeper layer's plant (layers 2 to 4, as they are this season), come up a long way.
// A message names the find and the place below it came from. From PitBottles' hourly tick, at six in the morning.
// THE FALLEN (round 1117). A colonist who dies on a layer and is left there when the layer goes is not lost with it: the
// body is kept (PitBottles.fallen) and floats up to the cesspit's beach three to eight hours later, so it can be buried.
// LAID TO REST AT HOME (round 1602). Each one given back is remembered (PitBottles.givenBack, twenty at most) until they
// lie in a grave or sarcophagus on a home map. Then, the first hour they do, a message, and every colonist on that map
// who did not think ill of them is glad of it (OS_PitThought_LaidToRestAtHome, +5 for ten days, up to three), and their
// grief for that colonist ("my friend died" and the like) wears off half again as fast (PitLost.Soften, as for a lost
// thing on a grave). From GiveBack, hourly. ErrorOnce 81237781.
// ErrorOnce 81224378 to 81224380. Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitStrand
    {
        public static void Dawn()
        {
            Map m = CesspitDiving.Surface();
            if (m == null || GenLocalDate.HourOfDay(m) != 6) return;
            if (!Rand.Chance(0.65f)) return;
            int season = PitBiomes.SeasonNow();
            PitBiome top = PitBiomes.For(1, season);
            if (top == null) return;

            Thing t = null;
            PitBiome from = top;
            float r = Rand.Value;
            if (r < 0.25f) t = DeadFish(top);
            else if (r < 0.35f)
            {
                from = PitBiomes.For(Rand.RangeInclusive(2, 4), season);
                t = from == null ? null : Harvest(from, 1, 2);
            }
            if (t == null) { from = top; t = Harvest(top, 2, 5); }
            if (t == null) return;

            IntVec3 at;
            if (!PitBottles.Shore(m, out at)) return;
            if (!GenPlace.TryPlaceThing(t, at, m, ThingPlaceMode.Near)) return;
            string what = t.stackCount > 1 ? t.stackCount + " " + t.def.label : Find.ActiveLanguageWorker.WithIndefiniteArticle(t.def.label);
            string deep = from.depth > 1 ? ", come up a long way from " + from.name + " on layer " + from.depth : ", washed up from " + from.name + " below";
            Messages.Message("At dawn the cesspit has left something on its strand: " + what + deep + ".", new LookTargets(t), MessageTypeDefOf.NeutralEvent, false);
        }

        // the layer is going: its fallen colonists are taken off it, to come up later
        public static void Sink(List<Corpse> corpses)
        {
            PitBottles b = PitBottles.Get;
            if (b == null || corpses == null) return;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < corpses.Count; i++)
            {
                Corpse c = corpses[i];
                if (c == null || c.Destroyed || !c.Spawned) continue;
                try { PitLostStatue.Remember(c.InnerPawn); }        // the drowned hall remembers them (round 1262)
                catch (System.Exception e) { Log.ErrorOnce("[Open Seas] remembering a lost diver: " + e, 81237051); }
                c.DeSpawn();
                b.fallen.Add(c);
                b.fallenAt.Add(now + Rand.Range(3, 9) * GenDate.TicksPerHour);
            }
        }

        // the hour has come: each one due floats up onto the beach, at the water's edge
        public static void GiveBack()
        {
            PitBottles b = PitBottles.Get;
            if (b == null) return;
            try { Buried(b); }
            catch (System.Exception e) { Log.ErrorOnce("[Open Seas] the fallen laid to rest at home: " + e, 81237781); }
            if (b.fallen.Count == 0) return;
            Map m = CesspitDiving.Surface();
            if (m == null) return;
            int now = Find.TickManager.TicksGame;
            for (int i = b.fallen.Count - 1; i >= 0; i--)
            {
                if (now < b.fallenAt[i]) continue;
                Corpse c = b.fallen[i] as Corpse;
                IntVec3 at = IntVec3.Invalid;
                if (c != null && !c.Destroyed && !PitBottles.Shore(m, out at)) continue;      // no room on the sand yet: next hour
                b.fallen.RemoveAt(i);
                b.fallenAt.RemoveAt(i);
                if (c == null || c.Destroyed || !GenPlace.TryPlaceThing(c, at, m, ThingPlaceMode.Near)) continue;
                if (c.InnerPawn != null && !b.givenBack.Contains(c.InnerPawn.thingIDNumber))
                {
                    b.givenBack.Add(c.InnerPawn.thingIDNumber);
                    while (b.givenBack.Count > GivenBackMax) b.givenBack.RemoveAt(0);
                }
                string name = c.InnerPawn == null ? "one of the colony's dead" : c.InnerPawn.LabelShort;
                Find.LetterStack.ReceiveLetter("The cesspit gives back " + name,
                    "The crystal water has brought " + name + " up from below and laid them on the cesspit's beach, at the edge of the water, as gently as the tide could manage. They can be carried home and buried.",
                    LetterDefOf.NeutralEvent, new LookTargets(c));
            }
        }

        // ---------------------------------------------------------------- laid to rest at home (round 1602)
        public const int GivenBackMax = 20;
        public const string RestThought = "OS_PitThought_LaidToRestAtHome";

        // one the cesspit gave back now lies in a grave at home: those who were fond of them are glad of it
        static void Buried(PitBottles b)
        {
            if (b.givenBack.Count == 0) return;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (!map.IsPlayerHome) continue;
                List<Building> all = map.listerBuildings.allBuildingsColonist;
                for (int i = 0; i < all.Count; i++)
                {
                    Building_Grave g = all[i] as Building_Grave;
                    if (g == null || !g.Spawned || !g.HasCorpse || g.Corpse.InnerPawn == null) continue;
                    Pawn dead = g.Corpse.InnerPawn;
                    if (!b.givenBack.Remove(dead.thingIDNumber)) continue;
                    int glad = 0;
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    {
                        int op = 0;
                        try { if (p.relations != null) op = p.relations.OpinionOf(dead); } catch { }
                        if (op < 0) continue;
                        PitThoughts.Give(p, RestThought);
                        PitLost.Soften(p, dead);
                        glad++;
                    }
                    Messages.Message(dead.LabelShort + " is laid to rest at home. The cesspit gave them back, and they lie under the sky now, not down there in the dark."
                        + (glad > 0 ? " Those who were fond of them are glad of that." : ""), new LookTargets(g), MessageTypeDefOf.PositiveEvent, false);
                    if (b.givenBack.Count == 0) return;
                }
            }
        }

        // a handful of the harvest of the biome's own plant
        public static Thing Harvest(PitBiome b, int min, int max)
        {
            ThingDef plant = PlantOf(b);
            if (plant == null || plant.plant == null || plant.plant.harvestedThingDef == null) return null;
            Thing t = ThingMaker.MakeThing(plant.plant.harvestedThingDef);
            t.stackCount = UnityEngine.Mathf.Min(Rand.RangeInclusive(min, max), t.def.stackLimit);
            return t;
        }

        // one of the biome's day fish, dead on the sand (as its fish item); never its rare visitor
        static Thing DeadFish(PitBiome b)
        {
            var l = new List<ThingDef>();
            for (int i = 0; i < b.day.Length; i++)
            {
                if (PitBiomes.IsRare(b.day[i])) continue;
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(b.day[i]);
                if (d != null && d.category == ThingCategory.Item) l.Add(d);
            }
            if (l.Count == 0) return null;
            return ThingMaker.MakeThing(l.RandomElement());
        }

        // the plant the biome's map generator grows (GenStep_CesspitLayer.plant)
        static ThingDef PlantOf(PitBiome b)
        {
            MapGeneratorDef g = b.Generator;
            if (g == null || g.genSteps == null) return null;
            for (int i = 0; i < g.genSteps.Count; i++)
            {
                GenStepDef s = g.genSteps[i];
                GenStep_CesspitLayer gl = s == null ? null : s.genStep as GenStep_CesspitLayer;
                if (gl != null && !gl.plant.NullOrEmpty()) return DefDatabase<ThingDef>.GetNamedSilentFail(gl.plant);
            }
            return null;
        }
    }
}
