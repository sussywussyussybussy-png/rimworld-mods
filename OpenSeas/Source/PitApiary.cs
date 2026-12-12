// THE DROWNED APIARY (round 1090), a stratum below the unbottom. A cottage apiary sunk whole: a walled garden with lime
// trees, a row of straw skeps and white wooden hives on their benches, the smoker and the veil on a nail by the door, the
// honey extractor in the shed, a floor of old brick paths between the beds (OS_PitApiaryPaths), and on the bench by the
// skeps (OS_PitFeature_Skep) sixteen jars of honey put by for somebody and never fetched, each with a name on its label
// and a cloth cap tied on with string. By day comb hamerkops, smoke chimney swifts and propolis honey possums; at night drone
// hummingbirds, swarm budgerigars, and the queen honey buzzard, which hunts. Very rarely the hive mammoth.
// Redesign 46 (9 Dec): these were a crab, a jelly, a snail, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A JAR OPENED (round 1090). A diver who stands at the skeps (within Reach) OpenLooks looks, once a dive each
//    (jarOpenedBy), reads the label on one of Jars, one the colony has not opened yet if any (PitLog.jarsOpened), and
//    takes it down and opens it at last, for whoever it was put by for, and it is clear and golden and smells of the
//    lime trees in flower. OpenJoy recreation and OS_PitThought_JarOpened (+3). The first jar the colony ever opens,
//    every skep in the garden hums at once, as if the bees were home. ErrorOnce 81224348 (the tick hook in PitHunt).
//  - Busy as a bee (round 1091). By day a diver who comes within CombReach of a comb hamerkop, once a dive each
//    (combBuiltBy), watches it build, stick by stick, each one fitted to the last without a gap,
//    the way the bees build comb, and goes away with the knack of it: OS_PitBusyAsABee for a good while
//    (ConstructionSpeed +0.3, in the hediff), long enough to bring home and build with there. (The bathhouse teaches
//    Construction by stoking; this makes the building go quicker.) ErrorOnce 81224349.
//  - Smoked (round 1092). By day a diver who comes within SmokeReach of a smoke chimney swift, once a dive each (smokedBy),
//    is wreathed in the flock's cool grey cloud, like the beekeeper's smoke that calms a hive before it is opened: OS_PitSmoked for
//    a while, and while it lasts the queen honey buzzard finds them hard to tell from the smoke (seen x SmokeSight in PitHunt,
//    PitApiary.Smoked, the queen honey buzzard only). Any queen honey buzzard already hunting within SmokeCalm of them when the smoke
//    goes up is calmed at once and leaves off. ErrorOnce 81224350.
//  - Polished (round 1093). By day a diver who comes within PolishReach of a propolis honey possum, once a dive each
//    (polishedBy), has it lick them over the way it licks over the hive boxes, and where it has been they shine, the
//    deep glossy shine of old wood rubbed with propolis and beeswax: OS_PitPolished for a good while (PawnBeauty +1, in
//    the hediff), so people look at them twice. (The launderette mends clothes and the barber hones blades; this
//    polishes the diver.) ErrorOnce 81224351.
//  - The hum (round 1094). At night a diver who comes within HumReach of a drone hummingbird, once a dive each (hummedBy),
//    hears the deep low hum of its wings, the sound of a hive at work over a field in flower, and goes away humming it, and whatever
//    they grow comes on the better for it, as if the bees had been at it: OS_PitPollinated for a good while
//    (PlantHarvestYield +0.15, in the hediff), and HumJoy recreation. Long enough to bring home to the fields. (The
//    greenhouse teaches Plants; this is a better harvest.) ErrorOnce 81224352.
//  - Gathered in (round 1095). At night a diver who comes within GatherReach of a swarm budgerigar, once a dive each
//    (gatheredBy), has it gather in everything lying loose round about the way a swarm gathers in at dusk: up to
//    GatherMax loose things (items, not bodies) within GatherRange of the flock and not already at the diver's feet are
//    brought in and set down round them, ready to carry, the way the flock comes in. OS_PitThought_GatheredIn (+1). Nothing lying about, nothing
//    gathered, and the diver can come back. (The hall's sexton crabs carry the carcasses off to a heap; this brings the
//    loose things to the diver.) ErrorOnce 81224353.
//  - Stung all over (round 1096), the apiary's danger. The queen honey buzzard, when it is hunting and not stunned, comes
//    down on the nearest diver within StingReach and the whole hive comes roaring after it, and they are stung all over:
//    OS_PitStungAllOver for a while (sore and swollen: pain, and sight a little down), and it does not come back to
//    them for StingCool ticks (stungAt, per bird). A diver smoked by a smoke chimney swift (OS_PitSmoked, round 1092) is spared:
//    smoked bees do not sting. ErrorOnce 81224354.
//  - Telling the bees (round 1097). At TellHour (ten in the morning), once a dive (toldBees), if any awake diver is
//    within TellReach of the skeps: they tell the bees the colony's news, the old custom, knocking on each skep and
//    saying it quietly into the little door, so the bees will stay, and the skeps answer with a hum. Every diver there:
//    TellJoy recreation, any stings soothed (OS_PitStungAllOver gone), OS_PitThought_ToldTheBees (+3); one more jar is
//    opened for the log (PitLog.jarsOpened), for the news; and every queen honey buzzard on the layer goes back to the hive and
//    stops hunting. ErrorOnce 81224355.
//  - The hive mammoth (round 1098). The first time in a dive a standing diver comes within WhaleReach of it (hiveSeen),
//    it comes over the wall of the garden, straw-gold and humming like a whole hive at once, and the skeps all answer
//    it; every colonist on the layer takes a jar down off the bench and opens it at last (one for the log each,
//    PitLog.jarsOpened, a new one if any are left; jarOpenedBy, so the skeps' own jar is theirs already this dive),
//    OpenJoy recreation, OS_PitThought_JarOpened, and any stings are soothed (OS_PitStungAllOver gone). The queen
//    honey buzzards go back to the hive and stop hunting. ErrorOnce 81224356.
//  - THE LAST JAR (round 1099, the finale). Once the colony has opened every one of Jars (PitLog.jarsOpened), the next
//    time divers are on the layer the jar that was still on the extractor on the night the water came, half full, its
//    label not yet written, has been filled to the brim in the night by nobody and capped with a clean cloth and tied
//    with string, and its label written at last in the beekeeper's round hand: the colony's name. Beside it on the
//    bench, a little straw skep, as if the bees had sent it. Every hunter on the layer recovers, every diver there has
//    their recreation filled and is remembered (PitLog.apiaryCrew), every colonist has OS_PitThought_LastJar (+6 there,
//    +3 at home), and a letter tells it. The skep is given to one of them, minified, as OS_PitHomeLittleSkep
//    (Building_PitHomeLittleSkep: every morning at TellHour, ten o'clock, it hums, and whoever is awake in its room
//    tells it the news and has OS_PitThought_LittleSkep, +3 for the apiary's crew and +2 for the rest). Then the
//    apiary is closed (PitLog.apiaryClosed; Closed, a hush in PitHunt). ErrorOnce 81224357.
//  - Honey at the bar (round 1526). A diver who opens a jar at the skeps brings up what is left in it: HoneyTake
//    of lime honey (OS_PitLimeHoney) into their inventory, or at their feet. Kept in a sushi bar's stock ring (not
//    forbidden), it goes over the plates a drizzle at a time, one a plate: HoneyStars on the review, which names whose
//    jar it came out of (PitLog.jarsOpened). PitApiary.Drizzle, from Building_SushiBar.Finished beside the drowned
//    bakery's bread. ErrorOnce 81237410 (bringing it up) and 81237411 (at the bar).
//  - Real news (round 1616). Telling the bees (round 1097) now tells them the colony's real news when there is any:
//    the most recent, within NewsWindow, of a colonist's death (a memory one of the living keeps of a dead colonist,
//    KnowColonistDied, PawnWithGoodOpinionDied and the rest whose defName holds "Died"), a wedding (TaleDefOf.Marriage)
//    or a birth (TaleDefOf.GaveBirth), from the game's own records (RealNews). Each is told the old way: for a death a
//    strip of black is tied to every skep and the hum comes back low; for a wedding a white favour and a crumb of the
//    cake; for a birth the baby's name. With nothing new to tell, the old News stand in. ErrorOnce 81237851.
//  - Also (round 1517): The jar on the extractor, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.jarsOpened at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitApiary
    {
        public const string Key = "Apiary", SkepDef = "OS_PitFeature_Skep", Floor = "OS_PitApiaryPaths", WhaleDef = "Fish_Pit_HiveWhale";
        public const float Reach = 2.5f, OpenJoy = 0.15f, WhaleReach = 6f;
        public const int OpenLooks = 2;
        public const string CombDef = "Fish_Pit_CombCrab", BusyDef = "OS_PitBusyAsABee";
        public const float CombReach = 1.9f;
        public const string SmokeDef = "Fish_Pit_SmokeJelly", SmokedDef = "OS_PitSmoked", SharkDef = "Fish_Pit_QueenShark";
        public const float SmokeReach = 1.9f, SmokeSight = 0.4f, SmokeCalm = 10f;
        public const string PolishDef = "Fish_Pit_PropolisSnail", PolishedDef = "OS_PitPolished";
        public const float PolishReach = 1.9f;
        public const string HumDef = "Fish_Pit_DroneEel", PollinatedDef = "OS_PitPollinated";
        public const float HumReach = 2.5f, HumJoy = 0.05f;
        public const string GatherDef = "Fish_Pit_SwarmCuttle";
        public const float GatherReach = 1.9f, GatherRange = 10f;
        public const int GatherMax = 12;
        public const string StungDef = "OS_PitStungAllOver";
        public const float StingReach = 2.5f;
        public const int StingCool = 3000;
        public const int TellHour = 10;
        public const string HomeDef = "OS_PitHomeLittleSkep";
        public const float TellReach = 6f, TellJoy = 0.2f;
        public const string HoneyDef = "OS_PitLimeHoney";
        public const int HoneyTake = 3;
        public const float HoneyStars = 0.25f;
        public const int NewsWindow = 900000;   // fifteen days: older news the bees have heard already
        static readonly string[] News = { "that the harvest is in", "that there is a new face at the table", "that we came through the winter", "who has been walking out with whom", "that the roof is mended at last", "that nobody has been lost this season", "that the dog had puppies", "that we have been down here before, and will come again" };

        // "whose it was|what it was put by for"
        public static readonly string[] Jars = {
            "the vicar|his Sunday tea, a spoonful in it, the way his mother made it",
            "the schoolchildren|the summer fete, to be sold by the spoonful for the new roof",
            "the beekeeper's sister|her sore throat, every winter, with lemon and hot water",
            "the miller's wife|the harvest supper, to go on the bread straight from the oven",
            "the doctor|his patients who could not afford a tonic, a jar left on the step",
            "the bride and groom|their wedding breakfast, the first comb of the year",
            "the old soldier|his pipe, a drop in the tobacco, the way they did it in the army",
            "the baby not yet born|its christening, put by a year early to be sure",
            "the lighthouse keeper|the long winter on the rock, when no boat could get out",
            "the travelling tinker|in fair exchange for mending the smoker, as every year",
            "the hospital|the children's ward, a spoon each after their medicine",
            "the squire|the hunt breakfast, which he never came to again after the fall",
            "the woman across the green|her husband's funeral tea, put by and never asked for",
            "the bees themselves|the hungry gap in early spring, the old way, so they would not starve",
            "the beekeeper's son|to take with him when he went to sea, and he never came back for it",
            "the night the water came|a jar still on the extractor, half full, its label not yet written"
        };

        public static string Whose(int i) { string s = Jars[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Jars[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The jar on the extractor (the last of Jars) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Jars.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.jarsOpened.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.apiaryClosed && Known(fin) >= Ordinary) { LastJar(map, fin); return; }
            if (!PitBiomes.NightNow())
            {
                try { Comb(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.Comb: " + e, 81224349); } catch { } }
                try { Smoke(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.Smoke: " + e, 81224350); } catch { } }
                try { Polish(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.Polish: " + e, 81224351); } catch { } }
            }
            else
            {
                try { Hum(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.Hum: " + e, 81224352); } catch { } }
                try { Gather(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.Gather: " + e, 81224353); } catch { } }
            }
            if (!mem.hiveSeen)
            {
                try { HiveWhale(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.HiveWhale: " + e, 81224356); } catch { } }
            }
            try { Sting(map, mem); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.Sting: " + e, 81224354); } catch { } }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SkepDef);
            if (def == null) return;
            List<Thing> skeps = map.listerThings.ThingsOfDef(def);
            if (skeps.Count == 0) return;
            if (!mem.toldBees && GenLocalDate.HourOfDay(map) == TellHour)
            {
                try { TellTheBees(map, mem, skeps); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.TellTheBees: " + e, 81224355); } catch { } }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.jarOpenedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(skeps, p.Position, Reach);
                if (t == null) { mem.skepNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.skepNear.TryGetValue(p.thingIDNumber, out n);
                mem.skepNear[p.thingIDNumber] = ++n;
                if (n < OpenLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name on the label*", 3f); continue; }
                mem.skepNear.Remove(p.thingIDNumber);
                mem.jarOpenedBy.Add(p.thingIDNumber);
                Open(p, t, map);
            }
        }

        // ---------------------------------------------------------------- busy as a bee (round 1091)
        static void Comb(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BusyDef);
            if (hd == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.combBuiltBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, CombDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, CombReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.combBuiltBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(c.DrawPos, map, "*stick by stick*", 4f);
                Messages.Message(p.LabelShort + " crouched by a comb hamerkop among the skeps of the drowned apiary and watched it build its great domed nest, stick by stick, each one fitted to the last without a gap, the way the bees build comb, never stopping and never hurrying. " + p.LabelShort + " has the knack of it now, and for a good while anything they build will go up quicker: busy as a bee.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- smoked (round 1092)
        static void Smoke(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(SmokedDef);
            if (hd == null) return;
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.smokedBy.Contains(p.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, SmokeDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, SmokeReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.smokedBy.Add(p.thingIDNumber);
                Hediff old = p.health.hediffSet.GetFirstHediffOfDef(hd);
                if (old != null) p.health.RemoveHediff(old);
                p.health.AddHediff(hd);
                int calmed = 0;
                foreach (Pawn s in PitLido.Alive(map, SharkDef))
                {
                    if (s.MentalState == null || !s.Position.InHorDistOf(p.Position, SmokeCalm)) continue;
                    s.MentalState.RecoverFromState(); calmed++;
                    MoteMaker.ThrowText(s.DrawPos, map, "*calmed*", 3f);
                }
                MoteMaker.ThrowText(j.DrawPos, map, "*a puff of smoke*", 4f);
                Messages.Message("A cloud of smoke chimney swifts wheeled round " + p.LabelShort + " between the hives of the drowned apiary, twittering, and wreathed them in a cool grey cloud like the beekeeper's smoke that calms a hive before it is opened. For a while the queen honey buzzard will hardly tell " + p.LabelShort + " from the smoke." + (calmed > 0 ? " And the queen honey buzzard, which had been hunting close by, lost them in it and went quiet, and left off." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- polished (round 1093)
        static void Polish(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(PolishedDef);
            if (hd == null) return;
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.polishedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, PolishDef); if (snails.Count == 0) return; }
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, PolishReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.polishedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(s.DrawPos, map, "*a deep shine*", 4f);
                Messages.Message("A propolis honey possum climbed up over " + p.LabelShort + " in the drowned apiary and licked them over with its brush tongue the way it licks over the hive boxes, slow and thorough, and where it had been " + p.LabelShort + " shone, the deep glossy shine of old wood rubbed with propolis and beeswax. For a good while, people will look at them twice.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the hum (round 1094)
        static void Hum(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(PollinatedDef);
            if (hd == null) return;
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.hummedBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, HumDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, HumReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.hummedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += HumJoy;
                MoteMaker.ThrowText(e.DrawPos, map, "*mmmmmmm*", 4f);
                Messages.Message("A drone hummingbird hung in the air by " + p.LabelShort + " in the walled garden of the drowned apiary, its wings humming, deep and low, the sound of a hive at work over a field in flower on a hot afternoon, and " + p.LabelShort + " went away humming it too. For a good while, whatever they grow will come on the better for it, as if the bees had been at it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- gathered in (round 1095)
        static void Gather(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.gatheredBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, GatherDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, GatherReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                var loose = new List<Thing>();
                List<Thing> all = map.listerThings.ThingsInGroup(ThingRequestGroup.HaulableEver);
                for (int i = 0; i < all.Count && loose.Count < GatherMax; i++)
                {
                    Thing t = all[i];
                    if (!t.Spawned || t.def.category != ThingCategory.Item || t is Corpse) continue;
                    if (!t.Position.InHorDistOf(c.Position, GatherRange) || t.Position.InHorDistOf(p.Position, 1.9f)) continue;
                    loose.Add(t);
                }
                if (loose.Count == 0) continue;
                mem.gatheredBy.Add(p.thingIDNumber);
                int moved = 0;
                IntVec3 at = p.Position;
                for (int i = 0; i < loose.Count; i++)
                {
                    Thing t = loose[i];
                    IntVec3 cell;
                    if (!CellFinder.TryFindRandomCellNear(at, map, 3, x => x != at && x.Standable(map) && x.GetFirstItem(map) == null, out cell)) break;
                    t.DeSpawn();
                    GenSpawn.Spawn(t, cell, map);
                    moved++;
                }
                if (moved == 0) continue;
                PitThoughts.Give(p, "OS_PitThought_GatheredIn");
                MoteMaker.ThrowText(c.DrawPos, map, "*gathered in*", 4f);
                Messages.Message("A flock of swarm budgerigars roosting in the lime trees of the drowned apiary stirred as " + p.LabelShort + " came under them, and everything lying loose round about came in to them the way a swarm gathers in at dusk, and settled round " + p.LabelShort + "'s feet, ready to carry (" + moved + (moved == 1 ? " thing" : " things") + ").", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- telling the bees (round 1097)
        static void TellTheBees(Map map, PitMapMemory mem, List<Thing> skeps)
        {
            var tellers = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && p.Awake() && Near(skeps, p.Position, TellReach) != null) tellers.Add(p);
            if (tellers.Count == 0) return;
            mem.toldBees = true;
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.jarsOpened.Contains(Whose(i));
            if (isNew) log.jarsOpened.Add(Whose(i));
            HediffDef stung = DefDatabase<HediffDef>.GetNamedSilentFail(StungDef);
            var names = new List<string>();
            foreach (Pawn p in tellers)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += TellJoy;
                if (stung != null && p.health != null)
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(stung);
                    if (h != null) p.health.RemoveHediff(h);
                }
                PitThoughts.Give(p, "OS_PitThought_ToldTheBees");
            }
            int off = 0;
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                MoteMaker.ThrowText(s.DrawPos, map, "*back to the hive*", 3f);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Thing at = Near(skeps, tellers[0].Position, TellReach);
            MoteMaker.ThrowText(at.DrawPos, map, "*telling the bees*", 5f);
            int kind = 0;
            string news = null;
            try { news = RealNews(out kind); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.RealNews: " + e, 81237851); } catch { } news = null; }
            string told;
            if (news == null) told = "They told them " + News.RandomElement() + " at " + col + ", and every skep in the garden hummed back.";
            else if (kind == 1) told = "They told them " + news + ", and tied a strip of black to every skep, as you must when there is a death, or the bees will go after the one who is gone; and every skep in the garden hummed back, low.";
            else if (kind == 2) told = "They told them " + news + ", and tied a white favour on every skep and left a crumb of the cake on each bench, as you do for a wedding, so the bees will not feel left out; and every skep in the garden hummed back, glad.";
            else told = "They told them " + news + ", so the bees will know the new one and not sting them when they are grown; and every skep in the garden hummed back.";
            Messages.Message("Ten in the morning in the drowned apiary, and " + names.ToCommaList(true) + " told the bees, the old way: a knock on each skep, and the news said quietly into the little door, so the bees will know and will stay. " + told + " Any stings went down at once. And a jar came down off the bench for the news: " + Whose(i) + "'s, put by for " + ForWhat(i) + "." + (isNew ? " (" + Known(log) + " of " + Ordinary + " jars.)" : "") + (off > 0 ? " And the queen honey buzzard went back to the hive to hear it, and has stopped hunting." : ""), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- real news (round 1616)
        // The colony's latest news from the game's own records, within NewsWindow, or null: kind 1 a death, 2 a wedding, 3 a birth.
        static string RealNews(out int kind)
        {
            kind = 0;
            string news = null;
            int bestAgo = NewsWindow + 1;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
            {
                if (c.needs == null || c.needs.mood == null || c.needs.mood.thoughts == null) continue;
                List<Thought_Memory> mems = c.needs.mood.thoughts.memories.Memories;
                for (int i = 0; i < mems.Count; i++)
                {
                    Thought_Memory m = mems[i];
                    Pawn o = m.otherPawn;
                    if (o == null || !o.Dead || o.RaceProps == null || !o.RaceProps.Humanlike || o.Faction != Faction.OfPlayer) continue;
                    if (m.def == null || m.def.defName.IndexOf("Died") < 0 || m.age >= bestAgo) continue;
                    bestAgo = m.age; kind = 1;
                    news = "that " + o.LabelShort + " has died";
                }
            }
            if (Find.TaleManager != null)
            {
                List<Tale> tales = Find.TaleManager.AllTalesListForReading;
                for (int i = 0; i < tales.Count; i++)
                {
                    Tale t = tales[i];
                    if (t == null || t.def == null || t.AgeTicks >= bestAgo) continue;
                    bool wed = t.def == TaleDefOf.Marriage, born = t.def == TaleDefOf.GaveBirth;
                    if (!wed && !born) continue;
                    string a = null, b = null;
                    Tale_DoublePawn d = t as Tale_DoublePawn;
                    Tale_SinglePawn one = t as Tale_SinglePawn;
                    if (d != null) { a = Called(d.firstPawnData); b = Called(d.secondPawnData); }
                    else if (one != null) a = Called(one.pawnData);
                    if (a == null) continue;
                    if (!Ours(d != null ? d.firstPawnData : one != null ? one.pawnData : null)) continue;
                    bestAgo = t.AgeTicks;
                    if (wed) { kind = 2; news = b != null ? "that " + a + " and " + b + " are married" : "that " + a + " is married"; }
                    else { kind = 3; news = b != null ? "that " + a + " has had a baby, and its name is " + b : "that " + a + " has had a baby"; }
                }
            }
            return news;
        }

        static string Called(TaleData_Pawn d)
        {
            if (d == null) return null;
            if (d.pawn != null) return d.pawn.LabelShort;
            return d.name != null ? d.name.ToStringShort : null;
        }

        static bool Ours(TaleData_Pawn d)
        {
            if (d == null) return false;
            if (d.pawn != null) return d.pawn.Faction == Faction.OfPlayer && d.pawn.RaceProps != null && d.pawn.RaceProps.Humanlike;
            return d.faction == Faction.OfPlayer && d.kind != null && d.kind.RaceProps != null && d.kind.RaceProps.Humanlike;
        }

        // ---------------------------------------------------------------- stung all over (round 1096, the queen honey buzzard's danger)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void Sting(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SharkDef);
            if (sharks.Count == 0) return;
            HediffDef stung = DefDatabase<HediffDef>.GetNamedSilentFail(StungDef);
            if (stung == null) return;
            HediffDef smoked = DefDatabase<HediffDef>.GetNamedSilentFail(SmokedDef);
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                if (s.stances != null && s.stances.stunner != null && s.stances.stunner.Stunned) continue;
                int at;
                if (mem.stungAt.TryGetValue(s.thingIDNumber, out at) && now - at < StingCool) continue;
                Pawn d = null; float best = StingReach * StingReach + 0.01f;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead || p.health == null) continue;
                    float dd = p.Position.DistanceToSquared(s.Position);
                    if (dd <= best) { best = dd; d = p; }
                }
                if (d == null) continue;
                mem.stungAt[s.thingIDNumber] = now;
                if (smoked != null && d.health.hediffSet.HasHediff(smoked))
                {
                    MoteMaker.ThrowText(d.DrawPos, map, "*smoked bees do not sting*", 4f);
                    Messages.Message("The queen honey buzzard came down on " + d.LabelShort + " in the drowned apiary with the whole hive humming after it, and the hive smelled the smoke on them and went quiet, and not one of them stung: " + d.LabelShort + " was smoked by the chimney swifts, and smoked bees do not sting. The queen honey buzzard turned away.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                Hediff old = d.health.hediffSet.GetFirstHediffOfDef(stung);
                if (old != null) d.health.RemoveHediff(old);
                d.health.AddHediff(stung);
                MoteMaker.ThrowText(d.DrawPos, map, "*stung all over*", 4f);
                Messages.Message("The queen honey buzzard came down on " + d.LabelShort + " in the drowned apiary, tearing at the hives, and the whole hive came roaring out after it, and " + d.LabelShort + " was stung all over before they could get away, hands and face and neck. They are sore and swollen, and their eyes half shut. (A diver smoked by the chimney swifts would not have been stung.)", new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        // the queen honey buzzard finds a smoked diver hard to tell from the smoke (PitHunt's seen multiplier)
        public static float Smoked(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || d.health == null || PitHunt.FishName(f) != SharkDef) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(SmokedDef);
            return hd != null && d.health.hediffSet.HasHediff(hd) ? SmokeSight : 1f;
        }

        // ---------------------------------------------------------------- the hive mammoth (round 1098)
        static void HiveWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.hiveSeen = true;
                PitLog log = PitLog.Get;
                HediffDef stung = DefDatabase<HediffDef>.GetNamedSilentFail(StungDef);
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.jarsOpened.Contains(Whose(i));
                    if (isNew) log.jarsOpened.Add(Whose(i));
                    if (!mem.jarOpenedBy.Contains(p.thingIDNumber)) mem.jarOpenedBy.Add(p.thingIDNumber);
                    mem.skepNear.Remove(p.thingIDNumber);
                    done.Add(p.LabelShort + " opened " + Whose(i) + "'s" + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += OpenJoy;
                    if (stung != null && p.health != null)
                    {
                        Hediff h = p.health.hediffSet.GetFirstHediffOfDef(stung);
                        if (h != null) p.health.RemoveHediff(h);
                    }
                    PitThoughts.Give(p, "OS_PitThought_JarOpened");
                }
                int off = 0;
                foreach (Pawn s in PitLido.Alive(map, SharkDef))
                {
                    if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                    MoteMaker.ThrowText(s.DrawPos, map, "*back to the hive*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the whole hive, humming*", 6f);
                Messages.Message("The hive mammoth came over the wall of the drowned apiary, vast and woolly and straw-gold and banded like a skep, and as it stood under the lime trees it hummed, low and warm, like every hive in the world at once, and every skep on the bench hummed back. Everyone down there took a jar of honey down and opened it at last: " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " jars.)" : "") + (off > 0 ? " And the queen honey buzzard turned and went back to the hive." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the last jar (round 1099, the finale)
        static void LastJar(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.apiaryClosed = true;
            if (!log.jarsOpened.Contains(Whose(Jars.Length - 1))) log.jarsOpened.Add(Whose(Jars.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.LastJar: " + e, 81224357); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
                if (!log.apiaryCrew.Contains(p.LabelShort)) log.apiaryCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastJar", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*hmmmmm*", 6f);
            Find.LetterStack.ReceiveLetter("The last jar", col + " has opened every jar of honey on the bench in the drowned apiary now, from " + Whose(0) + "'s, for " + ForWhat(0) + ", to " + Whose(Jars.Length - 2) + "'s, and had a spoonful from every one for whoever it was put by for, fetched at last, late as it was.\n\nAll but one, it seemed: the jar that was still on the extractor on the night the water came, half full, with its label not yet written. When " + names.ToCommaList(true) + " came down, it had been filled to the brim in the night by nobody, clear and golden right through, and capped with a clean cloth tied on with string, and its label had been written at last in the beekeeper's round hand: " + col + ". Beside it on the bench sat a little straw skep, no bigger than a loaf, as if the bees had sent it.\n\nThe queen honey buzzard went back to the hive and did not hunt anyone. Every skep in the walled garden hummed once more, low and warm, and then was still. And the apiary went quiet for good, and " + by.LabelShort + " took the little skep and brought it up.\n\nAt home, every morning at ten, the hour the bees were told the news, it hums, and whoever is about tells it how things are.\n\nThe apiary is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.apiaryClosed;
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.jarsOpened.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Open(Pawn p, Thing skep, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.jarsOpened.Count == 0;
            bool isNew = log != null && !log.jarsOpened.Contains(Whose(i));
            if (isNew) log.jarsOpened.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += OpenJoy;
            PitThoughts.Give(p, "OS_PitThought_JarOpened");
            MoteMaker.ThrowText(skep.DrawPos, map, "*lime flowers*", 5f);
            bool brought = false;
            try { brought = BringHoney(p, map); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitApiary.BringHoney: " + e, 81237410); } catch { } }
            Messages.Message(p.LabelShort + " took a jar of honey down off the bench by the skeps in the drowned apiary, its cloth cap still tied on with string, and read the label: " + Whose(i) + ", for " + ForWhat(i) + ". Put by for them and never fetched. " + p.LabelShort + " untied the string and opened it at last, and it was clear and golden right through, and smelled of the lime trees in flower, and they had a spoonful for whoever it was meant for. Fetched at last." + (brought ? " What was left in the jar, " + p.LabelShort + " is bringing up." : "") + (first ? " And as the first jar was opened, every skep in the walled garden hummed at once, low and warm, as if the bees were home." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " jars.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- honey at the bar (round 1526)
        static bool BringHoney(Pawn p, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HoneyDef);
            if (def == null) return false;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = HoneyTake;
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            return true;
        }

        // A drizzle of lime honey over the plate, from a jar kept in the bar's stock ring; one a plate.
        public static float Drizzle(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HoneyDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer) || !t.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                if (t.stackCount > 1) t.SplitOff(1).Destroy(DestroyMode.Vanish); else t.Destroy(DestroyMode.Vanish);
                string whose = null;
                PitLog log = PitLog.Get;
                if (log != null && log.jarsOpened.Count > 0)
                {
                    whose = log.jarsOpened[Rand.Range(0, log.jarsOpened.Count)];
                    if (whose == Whose(Jars.Length - 1)) whose = null;
                }
                why += ", with a drizzle of lime honey over it from the drowned apiary" + (whose != null ? ", out of the jar put by for " + whose : "") + ", which turned it sweet";
                return HoneyStars;
            }
            return 0f;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // the apiary's little skep, given at the last jar (round 1099); not built, only given
    public class Building_PitHomeLittleSkep : Building
    {
        int lastDay = -1, mornings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeLittleSkepDay", -1);
            Scribe_Values.Look(ref mornings, "osHomeLittleSkepMornings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != PitApiary.TellHour) return;
                lastDay = day;
                mornings++;
                MoteMaker.ThrowText(DrawPos, Map, "*hmmm: any news?*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.apiaryCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_LittleSkep", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the apiary's little skep: " + e, 81237041); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Mornings it has hummed: " + mornings + (log != null ? "\nThe apiary's crew: " + log.apiaryCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
