// THE DROWNED MOTOR GARAGE (round 1010), a stratum below the unbottom. A motor garage sunk whole on the corner of the
// square: two petrol pumps on the forecourt (OS_PitFeature_PetrolPump) with their glass globes still on top, a workshop
// with an inspection pit and a car still up on the ramp, stacks of tyres, oil-stained concrete (OS_PitGarageConcrete),
// and on the office wall a job board with sixteen job cards for cars booked in and never collected. By day spanner
// keas, sump oilbirds and inner-tube moose; at night dipstick echidnas, goggle tree frogs, and the tow-truck leopard,
// which hunts. Very rarely the charabanc paraceratherium.
// Redesign 38 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A JOB DONE (round 1010). A diver who stands at a petrol pump (within Reach) JobLooks looks, once a dive each
//    (servicedBy), finds one of Jobs in the pump's little brass card holder, one the colony has not done yet if any
//    (PitLog.jobsDone), and does it at last, for whoever's car it was. JobJoy recreation and OS_PitThought_JobDone
//    (+3). The first job the colony ever does, out in the workshop the car on the ramp starts at the first turn and
//    sounds its horn once. ErrorOnce 81224277 (the tick hook in PitHunt).
//  - The oil trail (round 1011). A sump oilbird is so oily it leaves a black, slippery trail wherever it goes. Anything hunting that
//    comes within SlickReach of a sump oilbird skids on it and goes down in a heap: stunned SkidStun ticks, and not again
//    for SkidCool ticks (skidAt, by hunter). The first skid of a dive gets a message (oilSkid); after that, a mote.
//    The divers know where the oilbirds are and step round. ErrorOnce 81224278.
//  - Tightened up (round 1012). A spanner kea within TightenReach of a standing diver, once a dive each diver
//    (tightenedBy), goes over their kit like a mechanic, a quarter-turn on every buckle and strap: OS_PitTightened for a
//    while (a little armour against bites and blows, everything done up properly), and a mote. ErrorOnce 81224279.
//  - Afloat (round 1013). Once a dive (floatedUp), an inner-tube moose within FloatReach of a downed diver slips its
//    broad back under their arms and floats them up: OS_PitAfloat for FloatTicks (the ring takes the weight: pain much less,
//    consciousness and moving held up), enough to get most divers back on their feet and to the rope before it lets
//    go. When it lets go, anything not mended still is. ErrorOnce 81224280.
//  - Towed away (round 1014, a danger). A hunting tow-truck leopard that reaches a downed diver (within HookReach) takes
//    them by their kit in its jaws and drags them off: the diver and the leopard are moved to a standable
//    cell TowMin to TowMax cells away, as far as it can find from the other divers, who must go after them. Then the
//    leopard lets go to turn round (a short stun, TowStun) and will not tow again for TowCool ticks (towedAt, by leopard).
//    A diver still tightened up by a spanner kea (OS_PitTightened) has nothing loose to grab, and is left where they
//    are. ErrorOnce 81224281.
//  - The goggles (round 1015). The goggle tree frog comes out at night, and its great gold-ringed red eyes catch every
//    glint in the dark. At night, a diver within GoggleReach of a goggle tree frog is seen by hunters only GoggleSight as far
//    (Goggles, a seen multiplier in PitHunt): the frog flashes its eyes in theirs, and they see no better than by day.
//    The first time in a dive a frog does it with something hunting near (gogglesShone), a message.
//  - The annual test (round 1016). A diver who has done a job at a pump this dive (servicedBy) and stays at a pump
//    TestLooks more looks (testNear) takes the garage's annual test, once a dive each (testedBy), on whatever car is
//    up on the ramp: TestItems, each passed on a roll that gets better with the diver's Construction and Crafting
//    (TestBase + TestPerLevel a level, of the two levels' average). All passed: a test certificate, OS_PitThought_Test
//    stage 1 (+4), and the diver's name goes in the log once ever (PitLog.testsPassed). Any failed: stage 0 (-1),
//    "failed on the" first item that failed, and they can take it again next dive.
//  - The works outing (round 1017). The first time in a dive a standing diver comes within WhaleReach of the charabanc
//    paraceratherium (charabancSeen), it pulls up on the forecourt like the motor coach on the day of the works outing, and every
//    job card on the board comes loose: every diver on the layer catches one and does the job (Pick, the log, JobJoy,
//    OS_PitThought_JobDone, and they count as having done one, servicedBy, so they can take the annual test). And the
//    tow-truck leopard is left behind at the garage: every tow-truck leopard on the layer stops hunting (RecoverFromState).
//    ErrorOnce 81224282.
//  - Checking the level (round 1018). A dipstick echidna within DipReach of a standing diver, once a dive each diver
//    (dipstickedBy), slides its snout in beside them and checks their levels like an engine's oil: food, rest and recreation. If
//    the lowest is under DipMin it tops that one up by DipTopUp and says so; if not, it reads them out as between MIN and
//    MAX, which is reassuring. A mote either way.
//  - The last job (round 1019, the finale). When every job has been done (PitLog.jobsDone reaches Jobs.Length), the
//    next time divers are on the layer the last car is collected: every hunter on the layer recovers, every diver there
//    has their recreation filled, every colonist has OS_PitThought_LastJob (+6 there, +3 at home), and a letter tells how
//    the blank job card filled itself in. The glass globe off the top of a petrol pump is given to one of them,
//    minified, as OS_PitHomePumpGlobe (Building_PitHomePumpGlobe, a warm glow: at DuskHour every day the forecourt
//    lights come on, and every awake colonist in its room has OS_PitThought_Forecourt, +3 for those who passed the
//    annual test, PitLog.testsPassed, and +2 for the rest). Then the garage is closed (PitLog.garageClosed; Closed, a
//    hush in PitHunt). ErrorOnce 81224283.
//  - Also (round 1517): The car brought in on the night the water came, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.jobsDone at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - A loose wheel (round 1537). A spanner kea does not only tighten. One that comes within TightenReach of a hunting
//    tow-truck leopard, once a dive each kea (loosenedBy), gets at it like a wheel nut and gives it a few turns the
//    wrong way: OS_PitLooseWheel on the leopard for a while (Moving much less: it drags on one side and turns slowly),
//    and while the wheel is loose it cannot tow anyone (TowAway: it takes hold, goes round in a slow circle and lets
//    go, and has its TowCool all the same). ErrorOnce 81237461.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitGarage
    {
        public const string Key = "Garage", PumpDef = "OS_PitFeature_PetrolPump", Floor = "OS_PitGarageConcrete", WhaleDef = "Fish_Pit_CharabancWhale";
        public const float Reach = 2f, JobJoy = 0.15f, WhaleReach = 6f;
        public const int JobLooks = 2;
        public const string SumpDef = "Fish_Pit_SumpSnail";
        public const float SlickReach = 1.9f;
        public const int SkidStun = 240, SkidCool = 1500;
        public const string SpannerDef = "Fish_Pit_SpannerCrab", TightDef = "OS_PitTightened";
        public const float TightenReach = 1.9f;
        public const string LooseDef = "OS_PitLooseWheel";
        public const string TubeDef = "Fish_Pit_InnerTubeJelly", AfloatDef = "OS_PitAfloat";
        public const float FloatReach = 1.9f;
        public const string TowDef = "Fish_Pit_TowTruckShark";
        public const float HookReach = 1.5f;
        public const int TowMin = 6, TowMax = 12, TowStun = 120, TowCool = 3000;
        public const string GoggleDef = "Fish_Pit_GoggleCuttle";
        public const float GoggleReach = 4f, GoggleSight = 0.45f, GoggleNotice = 14f;
        public const int TestLooks = 2;
        public const float TestBase = 0.55f, TestPerLevel = 0.04f;
        public const string HomeDef = "OS_PitHomePumpGlobe";
        public const string DipDef = "Fish_Pit_DipstickEel";
        public const float DipReach = 1.9f, DipMin = 0.3f, DipTopUp = 0.25f;
        public static readonly string[] TestItems = { "lights", "brakes", "tyres", "steering", "horn", "wipers" };

        // "whose car|what it needed": sixteen jobs booked in and never collected.
        public static readonly string[] Jobs =
        {
            "the doctor's little black saloon|new brake shoes, because she drove too fast to every birth",
            "the baker's van|a new clutch, from all the stopping and starting on the round",
            "the vicar's motorcycle and sidecar|a puncture mended, for the third time that month",
            "the bus to the next town|a new fan belt, before the hill",
            "the coal merchant's lorry|its springs seen to, under all that weight",
            "a young couple's first car, second-hand|everything, and they could pay for half of it",
            "the mayor's car, the one with the little flag|a polish for the carnival, no charge",
            "the ice-cream van|its chimes mended, which only played half a tune",
            "the fire engine|a new bell, and quick about it",
            "a salesman's car, not from round here|whatever would get him to the next town by nightfall",
            "the lifeboat's tractor|a new starter motor, before the winter",
            "the milk float|new batteries, because it had stopped halfway up the front",
            "an old lady's car she never drove|a run round the block every week, to keep it going",
            "the brass band's charabanc|a new tyre, before the outing",
            "the garage owner's own car|the service he never got round to, for twenty years",
            "the car brought in on the night the water came|nobody knows: the keys are still in it, and the job card is blank"
        };

        public static string Whose(int i) { string s = Jobs[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Needed(int i) { string s = Jobs[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The car brought in on the night the water came (the last of Jobs) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Jobs.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.jobsDone.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.garageClosed && Known(fin) >= Ordinary) { LastJob(map, fin); return; }
            OilTrail(map, mem);
            Tighten(map, mem);
            Loosen(map, mem);
            if (!mem.floatedUp) FloatUp(map, mem);
            TowAway(map, mem);
            if (!mem.charabancSeen) Outing(map, mem);
            Dipstick(map, mem);
            if (!mem.gogglesShone && PitBiomes.NightNow()) GogglesShine(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PumpDef);
            if (def == null) return;
            List<Thing> pumps = map.listerThings.ThingsOfDef(def);
            if (pumps.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                if (mem.servicedBy.Contains(p.thingIDNumber)) { if (!mem.testedBy.Contains(p.thingIDNumber)) Test(p, pumps, map, mem); continue; }
                Thing t = Near(pumps, p.Position, Reach);
                if (t == null) { mem.pumpNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.pumpNear.TryGetValue(p.thingIDNumber, out n);
                mem.pumpNear[p.thingIDNumber] = ++n;
                if (n < JobLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a card in the holder*", 3f); continue; }
                mem.pumpNear.Remove(p.thingIDNumber);
                mem.servicedBy.Add(p.thingIDNumber);
                DoJob(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the last job (round 1019, the finale)
        static void LastJob(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.garageClosed = true;
            if (!log.jobsDone.Contains(Whose(Jobs.Length - 1))) log.jobsDone.Add(Whose(Jobs.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitGarage.LastJob: " + e, 81224283); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastJob", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*all done*", 6f);
            Find.LetterStack.ReceiveLetter("The last job", col + " has done every job on the board of the drowned motor garage now, from the doctor's brake shoes to the garage owner's own service that he never got round to, and every card is signed off DONE and hung back up.\n\nAll but one: the card for the car brought in on the night the water came, blank, with the keys still in it. When " + names.ToCommaList(true) + " came down, the card had filled itself in, in the garage owner's square capitals: COLLECTED. And the car was gone off the ramp, and there were tyre marks across the forecourt, out into the dark, as if somebody had come for it at last and driven it home.\n\nThe pumps rang up NO CHARGE. The tow-truck leopard lay along the back wall with its chin on its paws like a tow truck parked up at the end of the day, and did not hunt anyone. The spanner keas put the tools back on the board, each in its painted outline, and for once did not take anything apart. And somebody, nobody, lifted the glass globe off the top of the nearest pump, still glowing, and put it into " + by.LabelShort + "'s hands.\n\nAt home, every evening at dusk, it lights up like a forecourt with the lights coming on.\n\nThe garage is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.garageClosed;
        }

        // ---------------------------------------------------------------- checking the level (round 1018)
        static void Dipstick(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.needs == null || mem.dipstickedBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, DipDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, DipReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.dipstickedBy.Add(p.thingIDNumber);
                Need low = null; string what = null;
                if (p.needs.food != null) { low = p.needs.food; what = "food"; }
                if (p.needs.rest != null && (low == null || p.needs.rest.CurLevel < low.CurLevel)) { low = p.needs.rest; what = "rest"; }
                if (p.needs.joy != null && (low == null || p.needs.joy.CurLevel < low.CurLevel)) { low = p.needs.joy; what = "recreation"; }
                if (low == null) continue;
                if (low.CurLevel < DipMin)
                {
                    low.CurLevel += DipTopUp;
                    MoteMaker.ThrowText(e.DrawPos, map, "*below MIN: topped up*", 4f);
                    Messages.Message("A dipstick echidna came snuffling up to " + p.LabelShort + " in the drowned motor garage and checked their levels with its long thin snout the way a mechanic checks the oil, out, wipe, in, out again, and held it up to the light: " + what + " below MIN. It went away and came back and topped them up, a little, and checked again. Better.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                else
                {
                    MoteMaker.ThrowText(e.DrawPos, map, "*between MIN and MAX*", 4f);
                }
            }
        }

        // ---------------------------------------------------------------- the works outing (round 1017)
        static void Outing(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.charabancSeen = true;
                PitLog log = PitLog.Get;
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.jobsDone.Contains(Whose(i));
                    if (isNew) log.jobsDone.Add(Whose(i));
                    if (!mem.servicedBy.Contains(p.thingIDNumber)) mem.servicedBy.Add(p.thingIDNumber);
                    done.Add(p.LabelShort + " saw to " + Whose(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += JobJoy;
                    PitThoughts.Give(p, "OS_PitThought_JobDone");
                }
                int left = 0;
                foreach (Pawn s in PitLido.Alive(map, TowDef))
                {
                    try { if (s.MentalState != null) { s.MentalState.RecoverFromState(); left++; } }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitGarage.Outing: " + e, 81224282); } catch { } }
                    MoteMaker.ThrowText(s.DrawPos, map, "*left behind*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*parp parp*", 6f);
                Messages.Message("The charabanc paraceratherium pulled up on the forecourt of the drowned motor garage, long and slow and tall and cream and green, like the motor coach on the morning of the works outing with everybody's sandwiches packed, and every job card on the board came loose and drifted down, and everyone down there caught one and saw to it before they set off. " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " jobs.)" : "") + (left > 0 ? " And the tow-truck leopard, which was never asked on the outing, was left behind at the garage, and forgot all about the hunt." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the annual test (round 1016)
        static void Test(Pawn p, List<Thing> pumps, Map map, PitMapMemory mem)
        {
            Thing t = Near(pumps, p.Position, Reach);
            if (t == null) { mem.testNear.Remove(p.thingIDNumber); return; }
            int n;
            mem.testNear.TryGetValue(p.thingIDNumber, out n);
            mem.testNear[p.thingIDNumber] = ++n;
            if (n < TestLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a blank test card*", 3f); return; }
            mem.testNear.Remove(p.thingIDNumber);
            mem.testedBy.Add(p.thingIDNumber);
            float lv = 0f;
            if (p.skills != null)
            {
                SkillRecord a = p.skills.GetSkill(SkillDefOf.Construction), b = p.skills.GetSkill(SkillDefOf.Crafting);
                lv = ((a != null ? a.Level : 0) + (b != null ? b.Level : 0)) / 2f;
            }
            float chance = Math.Min(0.98f, TestBase + TestPerLevel * lv);
            string failed = null;
            for (int i = 0; i < TestItems.Length; i++) if (!Rand.Chance(chance)) { failed = TestItems[i]; break; }
            PitLog log = PitLog.Get;
            if (failed == null)
            {
                bool isNew = log != null && !log.testsPassed.Contains(p.LabelShort);
                if (isNew) log.testsPassed.Add(p.LabelShort);
                PitThoughts.Give(p, "OS_PitThought_Test", 1);
                MoteMaker.ThrowText(t.DrawPos, map, "*PASS*", 5f);
                Messages.Message(p.LabelShort + " took a blank test card from the holder on a petrol pump in the drowned motor garage and gave the car up on the ramp its annual test, the way the garage did every year: lights, brakes, tyres, steering, horn, wipers. Every one passed. " + p.LabelShort + " filled in the certificate and signed it, and the horn sounded, once, all by itself." + (log != null ? " (" + log.testsPassed.Count + " passed the test.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                PitThoughts.Give(p, "OS_PitThought_Test", 0);
                MoteMaker.ThrowText(t.DrawPos, map, "*FAIL: " + failed + "*", 5f);
                Messages.Message(p.LabelShort + " took a blank test card from the holder on a petrol pump in the drowned motor garage and gave the car up on the ramp its annual test, and it failed on the " + failed + ". " + p.LabelShort + " can try again next dive.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the goggles (round 1015)
        static Pawn GoggleNear(Map map, IntVec3 at)
        {
            List<Pawn> cs = PitLido.Alive(map, GoggleDef);
            for (int i = 0; i < cs.Count; i++) if (cs[i].Position.InHorDistOf(at, GoggleReach)) return cs[i];
            return null;
        }

        public static float Goggles(Pawn d, Pawn f, Map map)
        {
            if (d == null || map == null) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            if (!PitBiomes.NightNow()) return 1f;
            return GoggleNear(map, d.Position) != null ? GoggleSight : 1f;
        }

        static void GogglesShine(Map map, PitMapMemory mem)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn c = GoggleNear(map, p.Position);
                if (c == null) continue;
                Pawn h = null;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a) && a.Position.InHorDistOf(p.Position, GoggleNotice)) { h = a; break; }
                if (h == null) continue;
                mem.gogglesShone = true;
                MoteMaker.ThrowText(c.DrawPos, map, "*flash*", 4f);
                Messages.Message("A goggle tree frog clinging to a car by " + p.LabelShort + " in the dark of the drowned motor garage opened its great gold-ringed red eyes at the " + h.LabelShort + " out there, all at once, like headlamps dipped and raised. While " + p.LabelShort + " keeps near a goggle tree frog tonight, the things that hunt here see them no better than they would by day.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- towed away (round 1014)
        static void TowAway(Map map, PitMapMemory mem)
        {
            List<Pawn> trucks = PitLido.Alive(map, TowDef);
            if (trucks.Count == 0) return;
            HediffDef tight = DefDatabase<HediffDef>.GetNamedSilentFail(TightDef);
            HediffDef loose = DefDatabase<HediffDef>.GetNamedSilentFail(LooseDef);
            int now = Find.TickManager.TicksGame;
            for (int t = 0; t < trucks.Count; t++)
            {
                Pawn s = trucks[t];
                if (!Hunting(s) || s.Downed) continue;
                int at;
                if (mem.towedAt.TryGetValue(s.thingIDNumber, out at) && now - at < TowCool) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (p.Downed && !p.Dead && p.Position.InHorDistOf(s.Position, HookReach)) { d = p; break; }
                if (d == null) continue;
                mem.towedAt[s.thingIDNumber] = now;
                if (loose != null && s.health != null && s.health.hediffSet.HasHediff(loose))
                {
                    MoteMaker.ThrowText(s.DrawPos, map, "*wobble, wobble*", 4f);
                    Messages.Message("The tow-truck leopard took " + d.LabelShort + " by their kit where they lay on the concrete of the drowned motor garage and tried to drag them off, and could not: a spanner kea had been at it, and with a wheel loose it only went round in a slow circle on the spot, dragging on one side, and let go again.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                if (tight != null && d.health != null && d.health.hediffSet.HasHediff(tight))
                {
                    MoteMaker.ThrowText(s.DrawPos, map, "*nothing to grab*", 4f);
                    Messages.Message("The tow-truck leopard came round " + d.LabelShort + " where they lay on the concrete of the drowned motor garage and tried to take them by their kit in its jaws, and could not: a spanner kea had done everything up too tight, and there was nothing loose to catch.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                IntVec3 to = FarCell(map, d);
                if (!to.IsValid) continue;
                try
                {
                    d.Position = to; d.Notify_Teleported(true, true);
                    IntVec3 by;
                    if (CellFinder.TryFindRandomCellNear(to, map, 2, x => x != to && x.Standable(map), out by)) { s.Position = by; s.Notify_Teleported(true, true); }
                    if (s.stances != null && s.stances.stunner != null) s.stances.stunner.StunFor(TowStun, d, false, false);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitGarage.TowAway: " + e, 81224281); } catch { } }
                MoteMaker.ThrowText(d.DrawPos, map, "*towed away*", 5f);
                Messages.Message("The tow-truck leopard reached " + d.LabelShort + " where they lay on the concrete of the drowned motor garage, took them by their kit in its jaws, and dragged them off across the forecourt, away from the others, the way it hauled off every car that broke down on the front. It has let go to turn round. Go and get them, quickly.", new LookTargets(d), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // The standable cell between TowMin and TowMax of the diver that is furthest from every other standing diver.
        static IntVec3 FarCell(Map map, Pawn d)
        {
            IntVec3 best = IntVec3.Invalid;
            float bestDist = -1f;
            for (int k = 0; k < 24; k++)
            {
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(d.Position, map, TowMax, x => x.Standable(map) && x.GetFirstPawn(map) == null && !x.InHorDistOf(d.Position, TowMin), out c)) continue;
                float near = 9999f;
                foreach (Pawn o in map.mapPawns.FreeColonistsSpawned)
                {
                    if (o == d || o.Downed) continue;
                    float r = o.Position.DistanceTo(c);
                    if (r < near) near = r;
                }
                if (near > bestDist) { bestDist = near; best = c; }
            }
            return best;
        }

        // ---------------------------------------------------------------- afloat (round 1013)
        static void FloatUp(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(AfloatDef);
            if (hd == null) return;
            List<Pawn> tubes = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Downed || p.Dead || p.health == null) continue;
                if (tubes == null) { tubes = PitLido.Alive(map, TubeDef); if (tubes.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < tubes.Count; i++) if (tubes[i].Position.InHorDistOf(p.Position, FloatReach)) { j = tubes[i]; break; }
                if (j == null) continue;
                mem.floatedUp = true;
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitGarage.FloatUp: " + e, 81224280); } catch { } }
                bool up = !p.Downed;
                MoteMaker.ThrowText(j.DrawPos, map, "*whoomp*", 4f);
                Messages.Message("An inner-tube moose came across the forecourt of the drowned motor garage to " + p.LabelShort + ", where they lay on the concrete, lowered itself, and slipped its broad hollow-haired back under their arms like a rubber ring at the baths, and floated them up." + (up ? " " + p.LabelShort + " is back on their feet, held up by it. It will not hold them for long: get them to the rope." : " It could not lift them all the way, but it is taking the weight. It will not hold them for long."), new LookTargets(p), up ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- a loose wheel (round 1537)
        static void Loosen(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(LooseDef);
            if (hd == null) return;
            List<Pawn> trucks = PitLido.Alive(map, TowDef);
            if (trucks.Count == 0) return;
            foreach (Pawn k in PitLido.Alive(map, SpannerDef))
            {
                if (Hunting(k) || k.Downed || mem.loosenedBy.Contains(k.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < trucks.Count; i++)
                {
                    Pawn t = trucks[i];
                    if (t == k || !Hunting(t) || t.Downed || t.health == null || t.health.hediffSet.HasHediff(hd)) continue;
                    if (t.Position.InHorDistOf(k.Position, TightenReach)) { s = t; break; }
                }
                if (s == null) continue;
                mem.loosenedBy.Add(k.thingIDNumber);
                try { s.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitGarage.Loosen: " + e, 81237461); } catch { } }
                MoteMaker.ThrowText(s.DrawPos, map, "*a nut comes loose*", 4f);
                Messages.Message("A spanner kea in the drowned motor garage got in under the tow-truck leopard as it went by, the way a mechanic gets in under a lorry on the ramp, and gave something a few turns the wrong way with its beak, squeak, squeak, squeak, and hopped off. The leopard is dragging on one side now and turning slowly, like a tow truck with a wheel loose, and it will not be towing anybody until it has worked the nut tight again.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- tightened up (round 1012)
        static void Tighten(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(TightDef);
            if (hd == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.tightenedBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, SpannerDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, TightenReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.tightenedBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitGarage.Tighten: " + e, 81224279); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*click, click, click*", 4f);
                Messages.Message("A spanner kea hopped up on " + p.LabelShort + "'s shoulder in the drowned motor garage as if " + p.LabelShort + " were up on the ramp, and went over their kit with its beak like a mechanic, a quarter-turn on every buckle, strap and clasp, click, click, click, and hopped down again. Everything is done up properly now; a bite or a blow will find less to get hold of, for a while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the oil trail (round 1011)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void OilTrail(Map map, PitMapMemory mem)
        {
            List<Pawn> snails = PitLido.Alive(map, SumpDef);
            if (snails.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn h in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(h) || h.Downed) continue;
                int at;
                if (mem.skidAt.TryGetValue(h.thingIDNumber, out at) && now - at < SkidCool) continue;
                Pawn snail = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i] != h && snails[i].Position.InHorDistOf(h.Position, SlickReach)) { snail = snails[i]; break; }
                if (snail == null) continue;
                mem.skidAt[h.thingIDNumber] = now;
                try { if (h.stances != null && h.stances.stunner != null) h.stances.stunner.StunFor(SkidStun, snail, false, false); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitGarage.OilTrail: " + e, 81224278); } catch { } }
                MoteMaker.ThrowText(h.DrawPos, map, "*skids*", 3f);
                if (!mem.oilSkid)
                {
                    mem.oilSkid = true;
                    Messages.Message("The " + h.LabelShort + " came across the floor of the drowned motor garage after the divers and hit the trail a sump oilbird had left, black and slick as the floor of an inspection pit, and its feet went out from under it, and it went round twice and down in a heap among the tyres. The divers know where the oilbirds go, and step round.", new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // ---------------------------------------------------------------- a job done (round 1010)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.jobsDone.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void DoJob(Pawn p, Thing pump, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.jobsDone.Count == 0;
            bool isNew = log != null && !log.jobsDone.Contains(Whose(i));
            if (isNew) log.jobsDone.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += JobJoy;
            PitThoughts.Give(p, "OS_PitThought_JobDone");
            MoteMaker.ThrowText(pump.DrawPos, map, "*clank, clank*", 5f);
            Messages.Message(p.LabelShort + " found a job card, soft as cloth, in the little brass holder on a petrol pump on the forecourt of the drowned motor garage, for a car booked in and never collected: " + Whose(i) + ", which needed " + Needed(i) + ". " + p.LabelShort + " found the tools still laid out on the bench, and did the job at last, and signed the card, and hung it back up: DONE." + (first ? " And out in the workshop, the car up on the ramp, that nobody had touched since the night the water came, started at the first turn and sounded its horn once, as if to say thank you." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " jobs.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // ---------------------------------------------------------------- the pump globe, at home (round 1019)
    public class Building_PitHomePumpGlobe : Building
    {
        public const int DuskHour = 18;
        int lastDay = -1, evenings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomePumpGlobeDay", -1);
            Scribe_Values.Look(ref evenings, "osHomePumpGlobeEvenings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != DuskHour) return;
                lastDay = day;
                evenings++;
                MoteMaker.ThrowText(DrawPos, Map, "*the forecourt lights come on*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool passed = log != null && log.testsPassed.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_Forecourt", passed ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the garage's pump globe: " + e, 81237017); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Evenings it has lit up at dusk: " + evenings + (log != null ? "\nPassed the garage's annual test: " + log.testsPassed.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
