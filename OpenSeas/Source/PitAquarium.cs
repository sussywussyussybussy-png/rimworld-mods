// THE UPTURNED AQUARIUM (round 623), a stratum below the unbottom. Here the fish keep the tanks: long glass walls,
// and behind the glass dry rooms of air with chairs and lamps and a painted town on the back wall, all empty, labelled
// in no language. Crowds of fish drift along the glass looking in. Every 250 ticks on a cesspit layer, from PitHunt:
//  - VISITING HOURS. By day, the layer's fish that do not hunt come to look at the divers, a few at a time: they swim
//    up and hover close (a Goto). A diver with a crowd round them is on show, and does not much like it (-1).
//  - THE DRY TANKS. A diver standing against one of the tanks (within a step) breathes the air through a crack in the
//    glass: their breath comes back a little every few seconds (CesspitBody.Gulp), as if somebody meant them to.
//  - FEEDING TIME. Once a day at noon, something far above shakes a tin, and flakes come drifting down over one of the
//    divers (OS_PitFlakes, edible, plain). A message says so.
//  - THE CURATOR (round 624, Inspect). When the curator ray (the rare visitor) stays within three cells of a diver for
//    eight looks (about half a minute), it has inspected them, and they are labelled: a letter gives the label, in no
//    language, and what it seems to say (their name, their kind, where they live, what they eat). For the rest of the
//    dive the aquarium's fish come to look at a labelled diver first, three at a time, and a labelled diver does not
//    mind it: being looked at is no longer "on show" but "admired" (+3). Once a dive.
//  - THE LABEL, BROUGHT HOME (round 625). The curator leaves a second label, a little brass plaque, lying at the
//    labelled diver's feet (OS_PitCuratorLabel, CompCuratorLabel keeps whose it is). Taken up to the surface and set down
//    in reach of a sushi bar, diners read it: a quarter star better, "under the curator's label for (name)" (Plaque,
//    from the bar's review). It is a pretty thing besides (Beauty).
//  - BEHIND THE GLASS (round 626, Refuge, Sheltered). A diver with their back to a dry tank is, as far as the
//    aquarium's hunters are concerned, an exhibit, and exhibits are not food: a hunter on sight does not turn on them
//    (PitHunt.Watch), and any hunter already after something that comes within five cells of them loses interest and
//    swims off. Except the turnkey crab, which has the key: it is the one thing in the aquarium a tank does not stop,
//    and a message says so the first time it comes for a diver at the glass.
// What it remembers is kept with the layer (PitMapMemory.fedDay, labelled). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitAquarium
    {
        public const string Key = "Aquarium", Tank = "OS_PitFeature_DryTank", Flakes = "OS_PitFlakes", Curator = "Fish_Pit_CuratorRay";
        public const int Inspection = 8;
        public const string Label = "OS_PitCuratorLabel", Turnkey = "Fish_Pit_Turnkey";
        public const float Shelter = 1.9f, Calm = 5f;

        // a diver with their back to a dry tank, on the aquarium
        public static bool Sheltered(Pawn d, Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (d == null || map == null || cd == null || cd.layer != map || cd.biome != Key) return false;
            ThingDef tankDef = DefDatabase<ThingDef>.GetNamedSilentFail(Tank);
            if (tankDef == null) return false;
            List<Thing> tanks = map.listerThings.ThingsOfDef(tankDef);
            for (int i = 0; i < tanks.Count; i++) if (tanks[i].Position.InHorDistOf(d.Position, Shelter)) return true;
            return false;
        }

        // for PitHunt.Watch: this hunter will not turn on this diver (everything but the turnkey crab)
        public static bool Refuge(Pawn d, FishPawn hunter, Map map)
        {
            if (hunter == null || hunter.Fish == null || hunter.Fish.defName == Turnkey) return false;
            return Sheltered(d, map);
        }

        static void Calming(Map map, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                if (!Sheltered(d, map)) continue;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || !f.Spawned || f.Dead || f.Fish == null || !f.Position.InHorDistOf(d.Position, Calm)) continue;
                    if (f.MentalStateDef != MentalStateDefOf.Manhunter && f.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                    if (f.Fish.defName == Turnkey)
                    {
                        if (!mem.toldKey)
                        {
                            mem.toldKey = true;
                            Messages.Message("The turnkey crab comes for " + d.LabelShort + " at the glass, and does not stop. It has the key. Nothing else in the aquarium will touch a diver at a tank; the turnkey will.", new LookTargets(f), MessageTypeDefOf.ThreatBig, false);
                        }
                        continue;
                    }
                    f.mindState.mentalStateHandler.CurState.RecoverFromState();
                    if (!mem.toldGlass)
                    {
                        mem.toldGlass = true;
                        Messages.Message("The " + f.LabelNoCount + " comes for " + d.LabelShort + ", sees the tank behind them, and stops, and turns away, as if from an exhibit. A diver with their back to the glass is not food here.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
        }

        // a curator's label in reach of a sushi bar: diners read it (round 625)
        public static float Plaque(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Label);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                CompCuratorLabel cl = all[i].TryGetComp<CompCuratorLabel>();
                why += ", under the curator's label for " + (cl != null && !cl.who.NullOrEmpty() ? cl.who : "somebody") + ", which every diner reads";
                return 0.25f;
            }
            return 0f;
        }
        static readonly Dictionary<int, int> inspecting = new Dictionary<int, int>();      // diver -> looks the curator has had (not saved)
        public const float Look = 12f, Air = 0.04f;
        public const int Crowd = 3;

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count == 0) return;
            bool night = PitBiomes.NightNow();
            try { Calming(map, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] behind the aquarium's glass: " + e, 81224016); }
            try { Inspect(map, ours, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the curator's inspection: " + e, 81224014); }
            if (!night) Visit(map, ours, mem);
            ThingDef tankDef = DefDatabase<ThingDef>.GetNamedSilentFail(Tank);
            if (tankDef != null)
            {
                List<Thing> tanks = map.listerThings.ThingsOfDef(tankDef);
                for (int j = 0; j < ours.Count; j++)
                    for (int i = 0; i < tanks.Count; i++)
                        if (tanks[i].Position.InHorDistOf(ours[j].Position, 1.9f))
                        {
                            if (CesspitBody.Gulp(ours[j], Air) && !mem.toldTank)
                            {
                                mem.toldTank = true;
                                Messages.Message(ours[j].LabelShort + " has found a crack in one of the dry tanks' glass, and air coming through it, fresh. Standing against a tank, a diver can breathe.", new LookTargets(ours[j]), MessageTypeDefOf.PositiveEvent, false);
                            }
                            break;
                        }
            }
            int hour = GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map);
            if (hour == 12 && mem.fedDay != GenDate.DaysPassed)
            {
                mem.fedDay = GenDate.DaysPassed;
                ThingDef fd = DefDatabase<ThingDef>.GetNamedSilentFail(Flakes);
                Pawn p = ours.RandomElement();
                if (fd != null)
                {
                    Thing t = ThingMaker.MakeThing(fd);
                    t.stackCount = Rand.RangeInclusive(8, 14);
                    if (GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near))
                        Messages.Message("Feeding time in the upturned aquarium. Somewhere far above, something shakes a tin, and flakes come drifting down through the water over " + p.LabelShort + ". Every fish in the place comes to look.", new LookTargets(t), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        static void Inspect(Map map, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            if (mem.labelled >= 0) return;
            FishPawn ray = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && f.Spawned && !f.Dead && f.Fish != null && f.Fish.defName == Curator) { ray = f; break; }
            }
            if (ray == null) { inspecting.Clear(); return; }
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (!p.Position.InHorDistOf(ray.Position, 3f)) { inspecting.Remove(p.thingIDNumber); continue; }
                int n;
                inspecting.TryGetValue(p.thingIDNumber, out n);
                n++;
                if (n < Inspection) { inspecting[p.thingIDNumber] = n; continue; }
                inspecting.Clear();
                mem.labelled = p.thingIDNumber;
                PitThoughts.Give(p, "OS_PitThought_Labelled");
                ThingDef plaqueDef = DefDatabase<ThingDef>.GetNamedSilentFail(Label);
                if (plaqueDef != null)
                {
                    Thing plaque = ThingMaker.MakeThing(plaqueDef);
                    CompCuratorLabel cl = plaque.TryGetComp<CompCuratorLabel>();
                    if (cl != null) { cl.who = p.LabelShort; cl.kind = Kind(p); cl.feeds = Feeds(p); }
                    GenPlace.TryPlaceThing(plaque, p.Position, map, ThingPlaceMode.Near);
                }
                Find.LetterStack.ReceiveLetter("Inspected by the curator",
                    "The curator ray has stopped in front of " + p.LabelShort + " and looked for a long time, the way it looks into the tanks, and when it moved on there was a label on " + p.LabelShort + "'s suit, small and brass, in no language at all. Somehow everybody can read it:\n\n"
                    + "    " + p.LabelShort.ToUpper() + "\n    " + Kind(p) + "\n    Habitat: " + Habitat(p) + "\n    Feeds on: " + Feeds(p) + "\n    Not to be tapped on.\n\n"
                    + "For the rest of the dive the aquarium's fish come to look at " + p.LabelShort + " before anybody else, and " + p.LabelShort + " finds they do not mind.",
                    LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        static string Kind(Pawn p)
        {
            string g = p.gender == Gender.Female ? "female" : p.gender == Gender.Male ? "male" : "adult";
            return "Diver, land-dwelling (" + g + (p.ageTracker != null ? ", about " + p.ageTracker.AgeBiologicalYears + " years" : "") + ")";
        }

        static string Habitat(Pawn p)
        {
            Faction f = Faction.OfPlayer;
            return f != null && !f.Name.NullOrEmpty() ? f.Name + ", above the cesspit" : "somewhere above the cesspit";
        }

        static string Feeds(Pawn p)
        {
            TraitDef cannibal = DefDatabase<TraitDef>.GetNamedSilentFail("Cannibal");
            if (cannibal != null && p.story != null && p.story.traits != null && p.story.traits.HasTrait(cannibal)) return "best not asked";
            if (p.skills != null && p.skills.GetSkill(SkillDefOf.Cooking).Level >= 10) return "what it cooks, which is very good";
            return "fish, mostly, which is rude";
        }

        static void Visit(Map map, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            // the labelled diver first
            var order = new List<Pawn>(ours);
            int star = order.FindIndex(x => x.thingIDNumber == mem.labelled);
            if (star > 0) { Pawn s = order[star]; order.RemoveAt(star); order.Insert(0, s); }
            for (int j = 0; j < order.Count; j++)
            {
                Pawn diver = order[j];
                bool famous = diver.thingIDNumber == mem.labelled;
                if (diver.Downed || (!famous && !Rand.Chance(0.33f))) continue;
                int near = 0, sent = 0;
                for (int i = 0; i < all.Count && sent < (famous ? 3 : 2); i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || !f.Spawned || f.Dead || f.Downed || f.Faction != null || f.InMentalState || f.Fish == null) continue;
                    if (PitCreatures.Sight(f.Fish.defName, false) > 0f) continue;          // the hunters do not come to look
                    if (!f.Position.InHorDistOf(diver.Position, Look)) continue;
                    if (f.Position.InHorDistOf(diver.Position, 3f)) { near++; continue; }
                    if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto) continue;
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomReachableNearbyCell(diver.Position, map, 2, TraverseParms.For(f), c => c.Standable(map) && c != diver.Position, null, out to)) continue;
                    Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                    job.locomotionUrgency = LocomotionUrgency.Walk;
                    f.jobs.StartJob(job, JobCondition.InterruptForced);
                    sent++;
                }
                if (near >= Crowd) PitThoughts.Give(diver, famous ? "OS_PitThought_Admired" : "OS_PitThought_OnShow");
            }
        }
    }

    // whose the curator's label is (round 625)
    public class CompProperties_CuratorLabel : CompProperties { public CompProperties_CuratorLabel() { compClass = typeof(CompCuratorLabel); } }

    public class CompCuratorLabel : ThingComp
    {
        public string who, kind, feeds;

        public override void PostExposeData()
        {
            Scribe_Values.Look(ref who, "osLabelWho");
            Scribe_Values.Look(ref kind, "osLabelKind");
            Scribe_Values.Look(ref feeds, "osLabelFeeds");
        }

        public override string CompInspectStringExtra()
        {
            if (who.NullOrEmpty()) return "The label is blank.";
            return "It reads: " + who.ToUpper() + ". " + (kind ?? "Diver, land-dwelling") + ". Feeds on: " + (feeds ?? "fish") + ". Not to be tapped on.";
        }

        public override string TransformLabel(string label) { return who.NullOrEmpty() ? label : label + " (" + who + ")"; }

        public override bool AllowStackWith(Thing other) { return false; }
    }
}
