// THE UPTURNED AQUARIUM (round 623), a stratum below the unbottom. Here the fish keep the tanks: long glass walls,
// and behind the glass dry rooms of air with chairs and lamps and a painted town on the back wall, all empty, labelled
// in no language. Crowds of fish drift along the glass looking in. Every 250 ticks on a cesspit layer, from PitHunt:
//  - VISITING HOURS. By day, the layer's fish that do not hunt come to look at the divers, a few at a time: they swim
//    up and hover close (a Goto). A diver with a crowd round them is on show, and does not much like it (-1).
//  - THE DRY TANKS. A diver standing against one of the tanks (within a step) breathes the air through a crack in the
//    glass: their breath comes back a little every few seconds (CesspitBody.Gulp), as if somebody meant them to.
//  - FEEDING TIME. Once a day at noon, something far above shakes a tin, and flakes come drifting down over one of the
//    divers (OS_PitFlakes, edible, plain). A message says so.
//  - THE CURATOR (round 624, Inspect). When the curator ibis (the rare visitor; was the curator ray, redesign 87) stays within three cells of a diver for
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
//    swims off. Except the turnkey crab (a turnkey dimetrodon since redesign 80), which has the key: it is the one thing in the aquarium a tank does not stop,
//    and a message says so the first time it comes for a diver at the glass.
//  - THE TURNKEY'S KEY (round 627, Open, CompUseEffect_PitTankKey). The turnkey crab, butchered, gives up its key
//    (PitKeepsakes): a heavy iron key, bent to fit a claw. Brought back down to the upturned aquarium (it comes round
//    again) and used within two steps of a dry tank, it opens it. The painted town on the back wall has a painted
//    door, and the key fits it. The first time, behind that door, there is somebody: the last exhibit, a person who has
//    sat in the dry room so long that nobody remembers putting them there. They join the colony, and are found sitting
//    on the cesspit's beach when the divers come up (they do not need to be carried: they have never once got wet),
//    with their own label and a few hundred years on their age that their body did not notice. After that (PitLog
//    keeps count), the rooms behind the doors are only furnished: the lamp, the chair, and the label of whoever lived
//    there before, all brought out, and the room's air comes out in a rush that every diver near the tank breathes.
//  - THE LAST EXHIBIT, AFTER (round 628, Noon, Exhibited). The person out of the tank (PitLog.exhibit) misses the glass.
//    On the surface, on about half the days, at noon, they stop what they are doing, go and stand very still in the
//    nearest doorway, and wait an hour to be fed, as they were fed for a few hundred years. Colonists near the door
//    find it unsettling (-2). But at a sushi bar it is the best show in the place: with the last exhibit within reach of
//    the bar, diners spend the meal watching them sit very still and be looked at, and the review is a quarter of a star
//    better (half a star for the impresario, who has never seen a better act).
//  - FED AT THE DOOR (round 629, Fed, Cooks). If, while the last exhibit is waiting at noon, somebody sets a meal down by
//    them (within two steps), or a colonist stands beside them with a meal in their pockets, at one o'clock they eat it,
//    and that is the end of it: somebody brought it to the door. The habit is broken for good (+8 for them, +4 for
//    whoever had the meal on them). If nobody does, a hint says what might. After that, on about half the days at noon,
//    the last exhibit cooks instead: a simple meal, left by the door for whoever is waiting there, and a little cooking
//    learned (unless they cannot cook, in which case they only lay a place).
//  - ALREADY TAGGED (round 634). A diver who woke up tagged in the lost property office (the night porter's brown paper
//    tag round the ankle, PitLost) is, as far as the curator ibis is concerned, already catalogued: it labels them as soon
//    as it comes near, without the long look.
//  - THE DOCENT'S TOUR (round 1513, Tour). By day, a diver who keeps within three cells of a docent (the solemn slate-blue
//    fish that leads the shoals from tank to tank; calm, on its feet) for four looks (about a quarter of a minute) is
//    taken round: a letter gives the labels on the three tanks nearest the docent (the old exhibits: THE LAMPLIGHTER,
//    feeds on lamp oil and patience, and so on), and the docent and the diver walk to the last of them. Guides finish at
//    the best bit: it shows them the cracks in the glass, and for the rest of the dive that diver's breath comes back
//    twice as fast at the dry tanks (Air x2, PitMapMemory.toured). "shown round the tanks" (OS_PitThought_DocentsTour,
//    +3, two days). Once a dive. ErrorOnce 81237341.
//  - THE SNORER (round 1584, Snoring, Snores). At night the snorer grouper sleeps on the floor and snores. The turnkey
//    hunts by listening at the glass for breathing, and a diver keeping still beside a sleeping snorer (SnoreCover)
//    cannot be heard over it: the turnkey does not turn on them, and one already hunting that comes near them loses
//    them ("hid in the snoring", +2; a message once a dive, PitMapMemory.toldSnore).
// What it remembers is kept with the layer (PitMapMemory.fedDay, labelled, toured). Not tested in the game. C# 5.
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

        // for PitHunt.Watch: this hunter will not turn on this diver (everything but the turnkey, at a tank; the turnkey, beside a snorer at night)
        public static bool Refuge(Pawn d, FishPawn hunter, Map map)
        {
            if (hunter == null || hunter.Fish == null) return false;
            if (hunter.Fish.defName == Turnkey) return Snoring(d, map);        // the turnkey listens; the snorer drowns them out (round 1584)
            return Sheltered(d, map);
        }

        // ---------------------------------------------------------------- the snorer (round 1584)
        // At night the snorer grouper sleeps on the aquarium floor and snores, and the snoring fills the aisles. The turnkey
        // dimetrodon, which a tank does not stop, goes round at night listening at the glass for anybody breathing; a diver
        // keeping still beside a sleeping snorer (within SnoreCover) cannot be heard over it. The turnkey does not turn on them
        // (Refuge, for PitHunt.Watch), and one already hunting that comes within Calm of them loses them and goes off
        // (Snores). "hid in the snoring" (OS_PitThought_HidInSnoring, +2), a message once a dive (PitMapMemory.toldSnore),
        // and the snorers snore ("*hrrrnk*") now and then. ErrorOnce 81237692.
        public const string SnorerDef = "Fish_Pit_Snorer", SnoreThought = "OS_PitThought_HidInSnoring";
        public const float SnoreCover = 2.5f, SnoreMote = 0.2f;

        static FishPawn SnorerNear(Map map, IntVec3 at)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != SnorerDef || f.InMentalState) continue;
                if (f.Position.InHorDistOf(at, SnoreCover)) return f;
            }
            return null;
        }

        // a diver beside a sleeping snorer, at night, on the aquarium
        public static bool Snoring(Pawn d, Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (d == null || map == null || cd == null || cd.layer != map || cd.biome != Key || !PitBiomes.NightNow()) return false;
            return SnorerNear(map, d.Position) != null;
        }

        static void Snores(Map map, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn s = all[i] as FishPawn;
                if (s != null && !s.Dead && !s.Downed && s.Fish != null && s.Fish.defName == SnorerDef && Rand.Chance(SnoreMote))
                    MoteMaker.ThrowText(s.DrawPos, map, Rand.Bool ? "*hrrrnk*" : "*hrrr... phew*", 2.5f);
            }
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn d = ours[j];
                FishPawn snorer = SnorerNear(map, d.Position);
                if (snorer == null) continue;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || !f.Spawned || f.Dead || f.Fish == null || f.Fish.defName != Turnkey || !f.Position.InHorDistOf(d.Position, Calm)) continue;
                    if (f.MentalStateDef != MentalStateDefOf.Manhunter && f.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                    f.mindState.mentalStateHandler.CurState.RecoverFromState();
                    PitThoughts.Give(d, SnoreThought);
                    MoteMaker.ThrowText(f.DrawPos, map, "*listens*", 3f);
                    if (!mem.toldSnore)
                    {
                        mem.toldSnore = true;
                        Messages.Message("The turnkey dimetrodon came down the aisle in the dark, slowly, listening at the glass for breathing, the key in its jaws. " + d.LabelShort + " kept very still beside the snorer, which did not wake, and it snored, and the turnkey stood a long time listening to it, and went on past.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                    }
                }
            }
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
                        if (Snoring(d, map)) continue;        // the snoring hides them from it (round 1584, Snores)
                        if (!mem.toldKey)
                        {
                            mem.toldKey = true;
                            Messages.Message("The turnkey dimetrodon comes for " + d.LabelShort + " at the glass, and does not stop. It has the key. Nothing else in the aquarium will touch a diver at a tank; the turnkey will.", new LookTargets(f), MessageTypeDefOf.ThreatBig, false);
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

        public const string KeyDef = "OS_PitTankKey";
        static readonly string[] Former = { "THE LAMPLIGHTER", "A WIDOW, VERY PATIENT", "TWO BROTHERS (ONE LEFT)", "THE MAN WHO HUMMED", "A CLERK, STILL CLERKING", "THE GIRL WITH THE KITE", "A SAILOR, DRY AT LAST", "THE LAST POSTMAN" };
        static readonly string[] FormerFeeds = { "lamp oil and patience", "letters, read twice", "biscuits, one a day", "nothing, for a long time", "whatever the town brought", "the light, mostly" };

        // the key turned in a dry tank's painted door (round 627)
        public static void Open(Pawn by, Thing tank)
        {
            Map map = tank.Map;
            PitLog log = PitLog.Get;
            bool first = log != null && log.tanks == 0;
            if (log != null) log.tanks++;
            PitThoughts.Give(by, "OS_PitThought_OpenedTank");
            if (first && Exhibit(by, tank)) return;
            var made = new List<Thing>();
            ThingDef lamp = DefDatabase<ThingDef>.GetNamedSilentFail("StandingLamp");
            if (lamp != null && lamp.Minifiable) made.Add(MinifyUtility.MakeMinified(ThingMaker.MakeThing(lamp)));
            ThingDef chair = DefDatabase<ThingDef>.GetNamedSilentFail("Armchair");
            if (chair != null && chair.Minifiable) made.Add(MinifyUtility.MakeMinified(ThingMaker.MakeThing(chair, chair.MadeFromStuff ? GenStuff.DefaultStuffFor(chair) : null)));
            ThingDef labelDef = DefDatabase<ThingDef>.GetNamedSilentFail(Label);
            string who = Former.RandomElement();
            if (labelDef != null)
            {
                Thing l = ThingMaker.MakeThing(labelDef);
                CompCuratorLabel cl = l.TryGetComp<CompCuratorLabel>();
                if (cl != null) { cl.who = who; cl.kind = "Diver, land-dwelling (long ago)"; cl.feeds = FormerFeeds.RandomElement(); }
                made.Add(l);
            }
            for (int i = 0; i < made.Count; i++) GenPlace.TryPlaceThing(made[i], tank.Position, map, ThingPlaceMode.Near);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (p.Position.InHorDistOf(tank.Position, 6f)) CesspitBody.Gulp(p, 1f);
            Find.LetterStack.ReceiveLetter("The painted door",
                by.LabelShort + " has turned the turnkey's key in the little painted door on the back wall of the tank, and it opened, which a painted door should not. Behind it the dry room goes on: a lamp, an armchair, a rug worn through at the place where feet rest. Nobody. On the glass outside is the old label: " + who + ".\n\n"
                + "The room's air came out all at once in a great silver bubble, and every diver near the tank got a lungful. " + by.LabelShort + " has brought out the lamp, the chair and the label. Whoever lived there will not mind now.",
                LetterDefOf.PositiveEvent, new LookTargets(tank));
        }

        public static Pawn LastExhibit(Map m)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.exhibit < 0 || m == null) return null;
            IReadOnlyList<Pawn> ps = m.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ps.Count; i++) if (ps[i].thingIDNumber == log.exhibit) return ps[i];
            return null;
        }

        // hourly from PitBottles: at noon, on about half the days, the last exhibit waits in a doorway to be fed (round 628)
        public static void Noon()
        {
            Map m = CesspitDiving.Surface();
            Pawn p = LastExhibit(m);
            if (p == null) return;
            PitLog lg = PitLog.Get;
            int hour = GenLocalDate.HourOfDay(m);
            if (hour == 13 && lg.noonDay == GenDate.DaysPassed && !lg.noonFed) { Fed(p, m, lg); return; }
            if (hour != 12 || !Rand.Chance(0.5f)) return;
            if (lg.noonFed) { Cooks(p, m); return; }
            if (p.Downed || p.Drafted || p.InMentalState || !p.Awake() || p.InBed()) return;
            Building_Door door = null;
            float best = 15f * 15f;
            foreach (Building_Door d in m.listerBuildings.AllBuildingsColonistOfClass<Building_Door>())
            {
                float dist = (d.Position - p.Position).LengthHorizontalSquared;
                if (dist < best && p.CanReach(d, PathEndMode.OnCell, Danger.None)) { best = dist; door = d; }
            }
            IntVec3 at = door != null ? door.Position : p.Position;
            lg.noonDay = GenDate.DaysPassed;
            lg.noonCell = at;
            Job wait = JobMaker.MakeJob(JobDefOf.Wait_MaintainPosture);
            wait.expiryInterval = 2500;
            if (at != p.Position)
            {
                p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, at), JobCondition.InterruptForced);
                p.jobs.jobQueue.EnqueueLast(wait);
            }
            else p.jobs.StartJob(wait, JobCondition.InterruptForced);
            foreach (Pawn o in m.mapPawns.FreeColonistsSpawned)
                if (o != p && o.Awake() && o.Position.InHorDistOf(at, 8f) && GenSight.LineOfSight(o.Position, at, m)) PitThoughts.Give(o, "OS_PitThought_ExhibitAtNoon");
            PitLog log = PitLog.Get;
            if (log != null && !log.noonTold)
            {
                log.noonTold = true;
                Messages.Message("It is noon, and " + p.LabelShort + " has stopped what they were doing and gone to stand in " + (door != null ? "the doorway" : "one place") + ", very still, hands at their sides, looking out. For a few hundred years somebody fed them at noon through the glass. They will wait an hour, and then remember, and go back to work.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        static bool IsMeal(Thing t)
        {
            return t != null && t.def.IsIngestible && t.def.ingestible.preferability >= FoodPreferability.MealAwful && t.def.ingestible.preferability <= FoodPreferability.MealLavish && !t.def.IsDrug;
        }

        // one o'clock: was the last exhibit fed at the door? (round 629)
        static void Fed(Pawn p, Map m, PitLog lg)
        {
            Thing meal = null;
            Pawn giver = null;
            IntVec3 at = lg.noonCell.IsValid ? lg.noonCell : p.Position;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, 2f, true))
            {
                if (!c.InBounds(m)) continue;
                List<Thing> here = c.GetThingList(m);
                for (int i = 0; i < here.Count && meal == null; i++) if (IsMeal(here[i]) && !here[i].IsForbidden(Faction.OfPlayer)) meal = here[i];
                if (meal != null) break;
            }
            if (meal == null)
                foreach (Pawn o in m.mapPawns.FreeColonistsSpawned)
                {
                    if (o == p || o.inventory == null || !o.Position.InHorDistOf(p.Position, 1.9f)) continue;
                    foreach (Thing t in o.inventory.innerContainer) if (IsMeal(t)) { meal = t; giver = o; break; }
                    if (meal != null) break;
                }
            if (meal == null)
            {
                if (!lg.noonHint)
                {
                    lg.noonHint = true;
                    Messages.Message("One o'clock. Nobody fed " + p.LabelShort + ", and they have remembered where they are and gone back to work, a little quieter. (A meal set down by them while they wait, or somebody standing beside them with one in their pocket, might be what they are waiting for.)", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
            Thing one = meal.SplitOff(1);
            if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel = p.needs.food.MaxLevel;
            string what = one.LabelNoCount;
            one.Destroy(DestroyMode.Vanish);
            lg.noonFed = true;
            PitThoughts.Give(p, "OS_PitThought_FedAtTheDoor");
            if (giver != null) PitThoughts.Give(giver, "OS_PitThought_FedTheExhibit");
            Find.LetterStack.ReceiveLetter("Fed at the door",
                (giver != null ? giver.LabelShort + " stood beside " + p.LabelShort + " in the doorway and handed them " + Find.ActiveLanguageWorker.WithIndefiniteArticle(what) : "Somebody left " + Find.ActiveLanguageWorker.WithIndefiniteArticle(what) + " by the door where " + p.LabelShort + " waits at noon, and at one o'clock they bent and picked it up")
                + ", and they ate it standing there, slowly, looking at it the whole time.\n\nThen they said, quite clearly, \"Thank you. That is enough now.\" They will not wait at the door again. They have a feeling, though, that somebody ought to be fed at noon, and they mean to see to it.",
                LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // after: at noon the last exhibit cooks, for whoever is waiting (round 629)
        static void Cooks(Pawn p, Map m)
        {
            if (p.Downed || p.Drafted || p.InMentalState || !p.Awake() || p.InBed()) return;
            SkillRecord sk = p.skills != null ? p.skills.GetSkill(SkillDefOf.Cooking) : null;
            if (sk == null || sk.TotallyDisabled) return;
            Thing meal = ThingMaker.MakeThing(ThingDefOf.MealSimple);
            if (!GenPlace.TryPlaceThing(meal, p.Position, m, ThingPlaceMode.Near)) return;
            sk.Learn(400f);
            MoteMaker.ThrowText(p.DrawPos, m, "noon", 3f);
        }

        // the last exhibit within reach of a sushi bar: the best show in the place (round 628)
        public static float Exhibited(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            Pawn p = LastExhibit(bar.Map);
            if (p == null || p == diner || p.Downed || !p.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) return 0f;
            why += ", watching " + p.LabelShort + ", the last exhibit, sit very still at the next table and be looked at";
            return Reviewers.Is(diner) && Reviewers.Impresario(diner) ? 0.5f : 0.25f;
        }

        // the first door: somebody behind it
        static bool Exhibit(Pawn by, Thing tank)
        {
            PitLog log = PitLog.Get;
            Map up = CesspitDiving.Surface();
            if (up == null) return false;
            Pawn p = PawnGenerator.GeneratePawn(new PawnGenerationRequest(PawnKindDefOf.Villager, Faction.OfPlayer, PawnGenerationContext.NonPlayer, -1, true));
            if (p == null) return false;
            p.ageTracker.AgeChronologicalTicks += 3600000L * Rand.RangeInclusive(180, 420);
            Thing hole = CesspitDiving.HoleOn(up);
            IntVec3 at = hole != null ? hole.Position : up.Center, cell;
            if (!CellFinder.TryFindRandomCellNear(at, up, 6, c => c.Standable(up) && !c.Fogged(up), out cell)) cell = CellFinder.RandomClosewalkCellNear(at, up, 8);
            GenSpawn.Spawn(p, cell, up);
            if (log != null) log.exhibit = p.thingIDNumber;
            PitThoughts.Give(p, "OS_PitThought_OutOfTheTank");
            ThingDef labelDef = DefDatabase<ThingDef>.GetNamedSilentFail(Label);
            if (labelDef != null)
            {
                Thing l = ThingMaker.MakeThing(labelDef);
                CompCuratorLabel cl = l.TryGetComp<CompCuratorLabel>();
                if (cl != null) { cl.who = p.LabelShort; cl.kind = Kind(p); cl.feeds = "what it was given, through the glass, at noon"; }
                GenPlace.TryPlaceThing(l, cell, up, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("The last exhibit",
                by.LabelShort + " has turned the turnkey's key in the little painted door on the back wall of the tank, and it opened, which a painted door should not, and somebody was sitting just behind it, in an armchair, with their hands in their lap. " + p.LabelShort + ".\n\n"
                + "They do not know how long they were in there. Their label says " + p.LabelShort.ToUpper() + ", " + Kind(p) + ", and the brass is green with age. Their body is " + p.ageTracker.AgeBiologicalYears + "; the calendar says " + p.ageTracker.AgeChronologicalYears + ".\n\n"
                + "They stood up, said thank you, and walked out through the water as if it were not there. When the divers come up, " + p.LabelShort + " will be sitting on the beach by the hole, perfectly dry, waiting to be told where they sleep. They have joined the colony.",
                LetterDefOf.PositiveEvent, new LookTargets(p));
            return true;
        }

        // a curator's label in reach of a sushi bar: diners read it (round 625)
        // A WALL OF LABELS (round 1309): three or more curator's labels for different people in reach of one bar, and
        // the bar itself is labelled in the curator's hand ("Sushi bar, land-dwelling, still in use"): the whole room is
        // an exhibit. Half a star instead of a quarter, and the diner is glad to have been part of it (+3 for a day).
        public const int Wall = 3;

        public static float Plaque(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Label);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            var whose = new List<string>();
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                CompCuratorLabel cl = all[i].TryGetComp<CompCuratorLabel>();
                string who = cl != null && !cl.who.NullOrEmpty() ? cl.who : "somebody";
                if (!whose.Contains(who)) whose.Add(who);
            }
            if (whose.Count == 0) return 0f;
            if (whose.Count < Wall)
            {
                why += ", under the curator's label for " + whose[0] + ", which every diner reads";
                return 0.25f;
            }
            why += ", in a room that is itself an exhibit: the curator's labels for " + whose[0] + ", " + whose[1] + " and " + (whose.Count > 3 ? "others" : whose[2]) + " along the wall, and one on the bar in the same hand, \"Sushi bar, land-dwelling, still in use\"";
            if (diner != null) PitThoughts.Give(diner, "OS_PitThought_WallOfLabels");
            return 0.5f;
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
            if (night)
            {
                try { Snores(map, ours, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the snorer's snoring: " + e, 81237692); }
            }
            if (!night) Visit(map, ours, mem);
            if (!night && mem.toured < 0)
            {
                try { Tour(map, ours, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the docent's tour: " + e, 81237341); }
            }
            ThingDef tankDef = DefDatabase<ThingDef>.GetNamedSilentFail(Tank);
            if (tankDef != null)
            {
                List<Thing> tanks = map.listerThings.ThingsOfDef(tankDef);
                for (int j = 0; j < ours.Count; j++)
                    for (int i = 0; i < tanks.Count; i++)
                        if (tanks[i].Position.InHorDistOf(ours[j].Position, 1.9f))
                        {
                            if (CesspitBody.Gulp(ours[j], ours[j].thingIDNumber == mem.toured ? Air * 2f : Air) && !mem.toldTank)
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
            if (Known(map, ours, mem, ray)) return;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (!p.Position.InHorDistOf(ray.Position, 3f)) { inspecting.Remove(p.thingIDNumber); continue; }
                int n;
                inspecting.TryGetValue(p.thingIDNumber, out n);
                n++;
                if (n < (Tagged(p) ? 1 : Inspection)) { inspecting[p.thingIDNumber] = n; continue; }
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
                    (Tagged(p) ? "The curator ibis came up to " + p.LabelShort + ", saw the brown paper tag the night porter had tied round their ankle, and nodded, as if it had been expecting them: already catalogued. And then" : "The curator ibis has stopped in front of " + p.LabelShort + " and looked for a long time, first with one eye and then with the other, the way it looks into the tanks, and") + " when it moved on there was a label on " + p.LabelShort + "'s suit, small and brass, in no language at all. Somehow everybody can read it:\n\n"
                    + "    " + p.LabelShort.ToUpper() + "\n    " + Kind(p) + "\n    Habitat: " + Habitat(p) + "\n    Feeds on: " + Feeds(p) + "\n    Not to be tapped on.\n\n"
                    + "For the rest of the dive the aquarium's fish come to look at " + p.LabelShort + " before anybody else, and " + p.LabelShort + " finds they do not mind.",
                    LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        // THE CURATOR KNOWS THEM (round 1310): the last exhibit, back down on the upturned aquarium, does not need the
        // long look. As soon as the curator ray comes within six steps of them it knows them, and gives them back their
        // old label (green with age, as it was), and every fish on the layer that does not hunt comes to the glass to
        // look: the star of the collection, home. They are the labelled diver for the rest of the dive. +6 for them.
        static bool Known(Map map, IReadOnlyList<Pawn> ours, PitMapMemory mem, FishPawn ray)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.exhibit < 0) return false;
            Pawn p = null;
            for (int j = 0; j < ours.Count; j++) if (ours[j].thingIDNumber == log.exhibit) { p = ours[j]; break; }
            if (p == null || p.Downed || !p.Position.InHorDistOf(ray.Position, 6f)) return false;
            inspecting.Clear();
            mem.labelled = p.thingIDNumber;
            PitThoughts.Give(p, "OS_PitThought_CuratorKnows");
            ThingDef plaqueDef = DefDatabase<ThingDef>.GetNamedSilentFail(Label);
            if (plaqueDef != null)
            {
                Thing plaque = ThingMaker.MakeThing(plaqueDef);
                CompCuratorLabel cl = plaque.TryGetComp<CompCuratorLabel>();
                if (cl != null) { cl.who = p.LabelShort; cl.kind = Kind(p); cl.feeds = "what it was given, through the glass, at noon"; }
                GenPlace.TryPlaceThing(plaque, p.Position, map, ThingPlaceMode.Near);
            }
            int came = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == ray || !f.Spawned || f.Dead || f.Downed || f.Faction != null || f.InMentalState || f.Fish == null) continue;
                if (PitCreatures.Sight(f.Fish.defName, false) > 0f) continue;
                IntVec3 to;
                if (!CellFinder.TryFindRandomReachableNearbyCell(p.Position, map, 4, TraverseParms.For(f), c => c.Standable(map) && c != p.Position, null, out to)) continue;
                Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                job.locomotionUrgency = LocomotionUrgency.Walk;
                f.jobs.StartJob(job, JobCondition.InterruptForced);
                came++;
            }
            Find.LetterStack.ReceiveLetter("The curator knows them",
                "The curator ibis turned its head, saw " + p.LabelShort + ", and stopped dead. It did not need to look twice. It came straight over, as fast as it ever moves, and when it went on there was a label on " + p.LabelShort + "'s suit again, the old one, the brass gone green exactly as it was:\n\n"
                + "    " + p.LabelShort.ToUpper() + "\n    " + Kind(p) + "\n    THE LAST EXHIBIT\n    Returned.\n\n"
                + (came > 0 ? "All over the aquarium the fish have left whatever they were doing and are coming, " + came + " of them, to look at " + p.LabelShort + ": the star of the collection, home for a visit." : "There are no fish here to come and look, but " + p.LabelShort + " stands very still anyway, out of habit."),
                LetterDefOf.PositiveEvent, new LookTargets(p));
            return true;
        }

        // woke up tagged in the lost property office (round 634)
        static bool Tagged(Pawn p)
        {
            if (p.needs == null || p.needs.mood == null) return false;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_WokeTagged");
            return t != null && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(t) != null;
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

        // ---------------------------------------------------------------- the docent's tour (round 1513)
        public const string Docent = "Fish_Pit_Docent", TourThought = "OS_PitThought_DocentsTour";
        public const int TourLooks = 4, Stops = 3;
        static readonly Dictionary<int, int> following = new Dictionary<int, int>();       // diver -> looks beside a docent (not saved)

        static void Tour(Map map, IReadOnlyList<Pawn> ours, PitMapMemory mem)
        {
            FishPawn docent = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && f.Spawned && !f.Dead && !f.Downed && f.Faction == null && !f.InMentalState && f.Fish != null && f.Fish.defName == Docent) { docent = f; break; }
            }
            if (docent == null) { following.Clear(); return; }
            ThingDef tankDef = DefDatabase<ThingDef>.GetNamedSilentFail(Tank);
            if (tankDef == null) return;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (p.Downed || !p.Awake() || !p.Position.InHorDistOf(docent.Position, 3f)) { following.Remove(p.thingIDNumber); continue; }
                int n;
                following.TryGetValue(p.thingIDNumber, out n);
                n++;
                if (n < TourLooks) { following[p.thingIDNumber] = n; MoteMaker.ThrowText(docent.DrawPos, map, "*this way*", 2.5f); continue; }
                following.Clear();
                // the tanks nearest the docent, in order
                var tanks = new List<Thing>(map.listerThings.ThingsOfDef(tankDef));
                if (tanks.Count == 0) return;
                IntVec3 from = docent.Position;
                tanks.Sort((a, b) => (a.Position - from).LengthHorizontalSquared.CompareTo((b.Position - from).LengthHorizontalSquared));
                int stops = Math.Min(Stops, tanks.Count);
                var who = new List<string>(Former);
                var feeds = new List<string>(FormerFeeds);
                var labels = new System.Text.StringBuilder();
                for (int k = 0; k < stops; k++)
                {
                    string w = who.RandomElement(); who.Remove(w);
                    string fd = feeds.RandomElement(); feeds.Remove(fd);
                    labels.Append("    " + w + ". Feeds on: " + fd + ".\n");
                }
                Thing last = tanks[stops - 1];
                mem.toured = p.thingIDNumber;
                PitThoughts.Give(p, TourThought);
                Walk(docent, last.Position, map);
                if (!p.Drafted) Walk(p, last.Position, map);
                MoteMaker.ThrowText(docent.DrawPos, map, "*and on your left*", 4f);
                Find.LetterStack.ReceiveLetter("The docent's tour",
                    "The docent, the solemn slate-blue fish that leads the shoals from tank to tank, has looked at " + p.LabelShort + " long enough to decide they are a party, and has taken them round. At each tank it stopped and turned to the glass and waited, the way a guide waits for the back of the group, and " + p.LabelShort + " read the labels:\n\n"
                    + labels.ToString() + "\n"
                    + "It finished, as guides do, at the best bit: a tank whose glass is cracked in a dozen places, too fine to see unless you are shown. It showed " + p.LabelShort + " every one. For the rest of the dive, " + p.LabelShort + " breathes twice as easily against the dry tanks.",
                    LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        static void Walk(Pawn who, IntVec3 near, Map map)
        {
            IntVec3 to;
            if (!CellFinder.TryFindRandomReachableNearbyCell(near, map, 2, TraverseParms.For(who), c => c.Standable(map), null, out to)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Walk;
            who.jobs.StartJob(job, JobCondition.InterruptForced);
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

    // the turnkey crab's key (round 627): used at a dry tank on the upturned aquarium
    public class CompUseEffect_PitTankKey : CompUseEffect
    {
        Thing TankNear()
        {
            Map m = parent.MapHeld;
            CesspitDive cd = CesspitDive.Get;
            if (m == null || cd == null || cd.layer != m || cd.biome != PitAquarium.Key) return null;
            ThingDef tankDef = DefDatabase<ThingDef>.GetNamedSilentFail(PitAquarium.Tank);
            if (tankDef == null) return null;
            List<Thing> tanks = m.listerThings.ThingsOfDef(tankDef);
            for (int i = 0; i < tanks.Count; i++) if (tanks[i].Spawned && tanks[i].Position.InHorDistOf(parent.PositionHeld, 2.9f)) return tanks[i];
            return null;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (TankNear() == null) return "Only beside a dry tank, in the upturned aquarium.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            Thing tank = TankNear();
            if (tank == null || usedBy == null) return;
            try { PitAquarium.Open(usedBy, tank); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the painted door: " + e, 81224017); }
        }
    }
}
