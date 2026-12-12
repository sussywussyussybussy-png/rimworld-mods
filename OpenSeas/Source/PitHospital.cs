// THE DROWNED COTTAGE HOSPITAL (round 980), a stratum below the unbottom. A small country hospital sunk whole: long wards
// of iron beds made up with drowned sheets (OS_PitFeature_WardBed), screens on wheels, drip stands, a matron's desk, a
// dispensary of brown bottles, green-and-cream linoleum (OS_PitHospitalLino), and at the foot of every bed a chart with a
// name on it, a patient who was in that bed on the night the water came and never went home. By day bedpan spoonbills,
// thermometer tarsiers and bandage webspinners; at night drip mosquitoes, starch mountain goats, and the night-sister
// fossa, which hunts. Very rarely the linen chalicothere, white as a starched sheet.
// Redesign 35 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - DISCHARGED (round 980). A diver who sits by a ward bed (within Reach) BedLooks looks, once a dive each (dischargedBy),
//    reads the chart at its foot, one of Patients, one the colony has not discharged yet if any
//    (PitLog.patientsDischarged), and writes DISCHARGED, WELL under it, as the doctor never got to. DischargeJoy
//    recreation and OS_PitThought_Discharged (+3).
//  - SCREENS (round 981). The screens on wheels are still standing about the wards. A diver who is hurt (not at full
//    health) and comes within ScreenReach of a ward bed has the screens drawn round them, as round a patient, and
//    anything hunting on the layer sees them only ScreenSight as well while they stay there (Screened, a seen
//    multiplier in PitHunt). The first time each dive for each diver (screenedFor), "*screens drawn*" and a message.
//  - THE NIGHT SISTER LOOKS IN (round 982). The night-sister fossa hunts the wards, but she keeps them too: while one is
//    alive on the layer, a diver lying downed within BedSide of a ward bed is a patient, and nothing on the layer starts
//    to hunt them (LooksIn, a per-pair skip in PitHunt). The first time each dive a downed diver lies by a bed with a
//    night sister about (tuckedIn), she looks in, and everything already hunting within ShooReach of them is shooed off,
//    stunned for ShooStun ticks, and the diver is tucked in (OS_PitThought_TuckedIn, +2).
//  - BOUND UP (round 983). A bandage webspinner within BandageReach of a diver who is bleeding, once a dive each diver
//    (boundUp), spins its pale silk round the place from its front feet, firm, like a field dressing: OS_PitBandaged for a while,
//    bleeding halved and pain halved, so they can keep going. It does not tend the wound (the tailor's shears tailorbird
//    does that, round 906); it only holds them together until they are home.
//  - OFF DUTY (round 984). A thermometer tarsier within ThermoReach of a diver, once a dive (offDutyAt, -1 until then),
//    climbs the chart at the foot of the nearest bed and reads the night's temperatures off it, every one taken at the
//    same hours, and the last one each night in another hand: so the divers learn the hour the night sister goes off
//    duty (OffFrom to OffTo, one hour of them a dive). From that hour until dawn (OffUntil) the night-sister fossa does
//    not start to hunt anyone (OffDuty, a per-pair skip in PitHunt); and the first time that hour comes in the dive
//    (offDutyDone), every night sister that is hunting gives it up and goes off down the ward. Nobody who did not read
//    the chart knows the hour, so she keeps it only once it is known.
//  - VISITING HOURS (round 985). Every afternoon at VisitHour the hospital is full of visitors for an hour, the drowned
//    ones, in their Sunday coats, with flowers and paper bags, and nothing on the layer starts to hunt anyone while they
//    are there (Visiting, a hush in PitHunt). A bell goes at the start of it, once a dive (visitBell). A diver who sits by
//    a ward bed in visiting hours, once a dive each (visitedBy), has somebody come and sit with them, one of Visitors, as
//    though they were the patient: VisitJoy recreation, OS_PitThought_Visited (+3), and the paper bag of fruit left on
//    the locker, VisitFruit berries.
//  - PUT UNDER (round 986). A drip mosquito hangs from a drip stand like the line from a bottle. When something hunting comes
//    within DripReach of one with a diver within DripDanger of it, the mosquito, once a dive each (dripUsed), drops on it and
//    puts its needle in, and it goes under: the game's own anaesthetic (HediffDefOf.Anesthetic), so it lies down asleep for
//    a while, where a diver can deal with it or go round. It does not slow or stun it as the wax and the hydrants do: it
//    puts it out.
//  - THE LINEN CHALICOTHERE (round 987). The first time a diver comes within WhaleReach of the linen chalicothere in a dive
//    (linenSeen), it goes down the wards so slowly that every bed it passes is made up fresh behind it, the sheets
//    turned down with hospital corners, and every chart at every foot is turned to a clean page: every diver on the
//    layer reads one, one each, one the colony has not discharged yet if any (the quickest way through the sixteen),
//    and signs it off. DischargeJoy and OS_PitThought_Discharged for each.
//  - THE NIGHT ROUND (round 988). A starch mountain goat at night walks down the middle of the wards as a nurse does on
//    her round, and a diver out of their place is put back in it: a diver within StarchReach of one, with something hunting
//    within StarchDanger of them, and not already by a ward bed, once a dive each (shownTheWay), is shown briskly to
//    the nearest bed (a Goto beside it), where the screens (981), the night sister (982) and the drowned visitors (985)
//    look after patients.
//  - THE LAST PATIENT (round 989, the hospital finished). When the colony has discharged all sixteen patients
//    (PitLog.patientsDischarged), the next time a diver is on the layer the last chart, the one with a bed number and
//    nothing else, has a name on it at last, in the rounder hand: the night sister's own. She was admitted on the night
//    the water came and would not leave her ward. Somebody has written DISCHARGED, WELL under it. Every hunt on the layer
//    ends; every diver there has their recreation filled; every colonist has OS_PitThought_LastPatient (+6 there, +3
//    elsewhere); a letter; and the diver who came in first is given her lamp, OS_PitHomeNightLamp
//    (Building_PitHomeNightLamp, new art, a warm glow): every night at LampHour it is carried round, and everyone asleep
//    in its room is looked in on (OS_PitThought_LookedInOn, +2), and anyone hurt among them sleeps a little better
//    (LampRest). From then on nothing hunts in the hospital (PitHospital.Closed, in PitHunt). PitLog.hospitalClosed.
//    ErrorOnce 81224263.
//  - Also (round 1517): The last patient admitted, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.patientsDischarged at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - LOST PROPERTY (round 1531). The bedpan spoonbill had nothing to do but sweep; now it sweeps something out. By day a
//    diver within SweepReach of one, once a dive each (sweptBy), watches it sweep its enamel bill under the nearest bed
//    and bring out something a patient left behind (LeftBehind, one for each patient but the last; whose it is, Pick,
//    one the colony has not discharged yet if any), and the chart says which bed it belongs to: a far one, LostFar or
//    more away if there is one (propertyBed, propertyWhat; a mote over that bed). A diver who carries it there (within
//    Reach) puts it back on the locker and finds a thank-you note under the water jug, signed, and DISCHARGED, WELL under
//    it: the patient counts as discharged (PitLog.patientsDischarged), ThankJoy recreation and OS_PitThought_ThankYouNote
//    (+3). ErrorOnce 81237431.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitHospital
    {
        public const string Key = "Hospital", BedDef = "OS_PitFeature_WardBed", Floor = "OS_PitHospitalLino", WhaleDef = "Fish_Pit_LinenWhale";
        public const float Reach = 2f, DischargeJoy = 0.15f, WhaleReach = 6f;
        public const int BedLooks = 2;
        public const float ScreenReach = 1.9f, ScreenSight = 0.25f;
        public const string SisterDef = "Fish_Pit_NightSisterShark";
        public const float BedSide = 2.5f, ShooReach = 10f;
        public const int ShooStun = 360;
        public const string BandageDef = "Fish_Pit_BandageJelly", BoundDef = "OS_PitBandaged";
        public const float BandageReach = 2f;
        public const string ThermoDef = "Fish_Pit_ThermometerSnail";
        public const float ThermoReach = 2f;
        public const int OffFrom = 1, OffTo = 4, OffUntil = 6;
        public const int VisitHour = 15, VisitFruit = 6;
        public const string DripDef = "Fish_Pit_DripEel";
        public const float DripReach = 2.5f, DripDanger = 9f;
        public const string StarchDef = "Fish_Pit_StarchCuttle";
        public const float StarchReach = 3f, StarchDanger = 10f;
        public const string HomeDef = "OS_PitHomeNightLamp";
        public const float VisitJoy = 0.15f;
        public const string SpoonbillDef = "Fish_Pit_BedpanCrab";
        public const float SweepReach = 2f, LostFar = 12f, ThankJoy = 0.1f;
        // What each patient (but the last) left under the bed, in the order of Patients (round 1531).
        public static readonly string[] LeftBehind =
        {
            "a catapult with a knot in the elastic",
            "a pair of spectacles on a chain",
            "a knitted bootee, very small",
            "the key to the churchyard gate",
            "a tobacco tin with a fishhook in it",
            "a blue hair ribbon",
            "a bundle of letters in children's writing, tied with string",
            "a cap badge, polished",
            "a tin soldier, one of a pair",
            "a horseshoe nail bent into a ring",
            "a paper bag of humbugs, all stuck together",
            "a hymn book with a pressed primrose in it",
            "one boot",
            "a clockwork mouse that still goes",
            "a button, not the one she swallowed, another one"
        };
        public static string Left(int i) { return i >= 0 && i < LeftBehind.Length ? LeftBehind[i] : "a handkerchief with an initial on it"; }
        public static readonly string[] Visitors =
        {
            "an old man in a bowler hat, who talked about the weather and held their hand",
            "a woman with a bunch of daffodils, who said they were looking better already",
            "two little boys who were told not to sit on the bed and sat on the bed",
            "a vicar, who read them the cricket scores",
            "a girl with a plait who had brought her homework to show them",
            "a large woman with a larger handbag, who straightened everything on the locker",
            "a young man who did not know what to say and brought a jigsaw",
            "somebody's grandmother, who knitted the whole hour and left them the scarf"
        };

        // "who was in the bed|what they were in for": sixteen patients the water kept.
        public static readonly string[] Patients =
        {
            "a farmer's boy who fell off a hayrick|a broken arm, set and splinted, and very nearly mended",
            "the postmistress|a chill on the chest, and her letters brought to her bed every morning",
            "a young mother|her first baby, born the day before, asleep in the cot beside her",
            "the old sexton|his heart, and he would not stop asking who was minding the churchyard",
            "a fisherman pulled out of the harbour|half drowned, and he swore it would never happen twice",
            "a girl from the mill|her hand, caught in a loom, and she meant to go back to it",
            "the schoolmaster|his eyes, bandaged, and the children wrote him letters he could not read yet",
            "a soldier home from somewhere far off|a wound that had healed and a cough that had not",
            "twin boys|the measles, both of them, in beds side by side, scratching",
            "the blacksmith|a burn on his arm, and he was the worst patient the ward had ever had",
            "a very old lady who had been there longest of all|nothing anybody could name; she liked the company",
            "the vicar's wife|an ankle broken on the bell-tower stairs",
            "a tramp brought in off the road|frostbite, and a bath, which he objected to",
            "the doctor's own son|the fever, and the doctor sat up with him every night",
            "a little girl who had swallowed a button|a button, and she was very proud of it",
            "the last patient admitted on the night the water came|nobody knows: the chart has a bed number and nothing else, not even a name"
        };

        public static string Who(int i) { string s = Patients[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string InFor(int i) { string s = Patients[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last patient (the last of Patients) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Patients.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.patientsDischarged.Contains(Who(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.hospitalClosed && Known(fin) >= Ordinary) { LastPatient(map, fin); return; }
            if (!mem.linenSeen) LinenWhale(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BedDef);
            if (def == null) return;
            List<Thing> beds = map.listerThings.ThingsOfDef(def);
            if (beds.Count == 0) return;
            Screens(map, mem, beds);
            LooksInOnThem(map, mem, beds);
            BindUp(map, mem);
            PutUnder(map, mem);
            if (PitBiomes.NightNow()) NightRound(map, mem, beds);
            if (GenLocalDate.HourOfDay(map) == VisitHour) VisitingHours(map, mem, beds);
            if (!PitBiomes.NightNow()) Sweep(map, mem, beds);
            ReturnProperty(map, mem, beds);
            if (mem.offDutyAt < 0) ReadTheChart(map, mem, beds);
            else if (!mem.offDutyDone) GoesOff(map, mem);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.dischargedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(beds, p.Position, Reach);
                if (t == null) { mem.bedNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.bedNear.TryGetValue(p.thingIDNumber, out n);
                mem.bedNear[p.thingIDNumber] = ++n;
                if (n < BedLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a chart rustles*", 3f); continue; }
                mem.bedNear.Remove(p.thingIDNumber);
                mem.dischargedBy.Add(p.thingIDNumber);
                Discharge(p, t, map);
            }
        }

        // ---------------------------------------------------------------- discharged (round 980)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.patientsDischarged.Contains(Who(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Discharge(Pawn p, Thing bed, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.patientsDischarged.Contains(Who(i));
            if (isNew) log.patientsDischarged.Add(Who(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += DischargeJoy;
            PitThoughts.Give(p, "OS_PitThought_Discharged");
            MoteMaker.ThrowText(bed.DrawPos, map, "*DISCHARGED, WELL*", 5f);
            Messages.Message(p.LabelShort + " sat a while by a bed in the drowned cottage hospital and read the chart at its foot: " + Who(i) + ", in for " + InFor(i) + ", and a line of temperatures coming down, and down, that stopped on the night the water came. Under it, where the doctor never got to, " + p.LabelShort + " wrote DISCHARGED, WELL, and the sheets went flat, as a bed does when somebody gets up out of it to go home." + (isNew ? " (" + Known(log) + " of " + Ordinary + " patients.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- lost property (round 1531)
        static void Sweep(Map map, PitMapMemory mem, List<Thing> beds)
        {
            if (beds.Count < 2) return;
            List<Pawn> birds = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sweptBy.Contains(p.thingIDNumber)) continue;
                if (birds == null) { birds = PitLido.Alive(map, SpoonbillDef); if (birds.Count == 0) return; }
                Pawn b = null;
                for (int i = 0; i < birds.Count; i++) if (birds[i].Position.InHorDistOf(p.Position, SweepReach)) { b = birds[i]; break; }
                if (b == null) continue;
                var far = new List<Thing>();
                Thing farthest = null;
                float fd = -1f;
                foreach (Thing t in beds)
                {
                    float d = t.Position.DistanceTo(p.Position);
                    if (d >= LostFar) far.Add(t);
                    if (d > fd) { fd = d; farthest = t; }
                }
                Thing bed = far.Count > 0 ? far.RandomElement() : farthest;
                if (bed == null || fd <= Reach) continue;
                int k = Pick();
                mem.sweptBy.Add(p.thingIDNumber);
                mem.propertyBed[p.thingIDNumber] = bed.thingIDNumber;
                mem.propertyWhat[p.thingIDNumber] = k;
                MoteMaker.ThrowText(b.DrawPos, map, "*sweep, sweep*", 4f);
                MoteMaker.ThrowText(bed.DrawPos, map, "*this bed*", 6f);
                Messages.Message("A bedpan spoonbill came down the ward of the drowned cottage hospital sweeping its white enamel bill from side to side under the beds, as a nurse sweeps, and swept out from under the nearest one " + Left(k) + ", and left it at " + p.LabelShort + "'s feet and walked on. It belonged, said a label tied to it in the rounder hand, to " + Who(k) + ", in a bed down the far end, and it ought to go back on their locker.", new LookTargets(new TargetInfo[] { p, bed }), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static void ReturnProperty(Map map, PitMapMemory mem, List<Thing> beds)
        {
            if (mem.propertyBed.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int bedId;
                if (p.Downed || !mem.propertyBed.TryGetValue(p.thingIDNumber, out bedId)) continue;
                Thing bed = null;
                foreach (Thing t in beds) if (t.thingIDNumber == bedId) { bed = t; break; }
                if (bed == null || !bed.Position.InHorDistOf(p.Position, Reach)) continue;
                int k;
                if (!mem.propertyWhat.TryGetValue(p.thingIDNumber, out k)) k = -1;
                mem.propertyBed.Remove(p.thingIDNumber);
                mem.propertyWhat.Remove(p.thingIDNumber);
                try
                {
                    PitLog log = PitLog.Get;
                    bool isNew = k >= 0 && k < Ordinary && log != null && !log.patientsDischarged.Contains(Who(k));
                    if (isNew) log.patientsDischarged.Add(Who(k));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ThankJoy;
                    PitThoughts.Give(p, "OS_PitThought_ThankYouNote");
                    MoteMaker.ThrowText(bed.DrawPos, map, "*thank you*", 5f);
                    string who = k >= 0 && k < Ordinary ? Who(k) : "the patient";
                    Messages.Message(p.LabelShort + " put " + Left(k) + " back on the locker by the bed at the far end of the drowned cottage hospital's ward, where it belonged, and under the water jug there was a note, folded twice, that had not been there before: Thank you so much for bringing it back, I had looked everywhere. And signed, " + who + "; and under that, in the doctor's hand, DISCHARGED, WELL." + (isNew ? " (" + Known(log) + " of " + Ordinary + " patients.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitHospital.ReturnProperty: " + e, 81237431); } catch { } }
            }
        }

        // ---------------------------------------------------------------- screens (round 981)
        static bool Hurt(Pawn p)
        {
            return p != null && p.health != null && p.health.summaryHealth != null && p.health.summaryHealth.SummaryHealthPercent < 0.999f;
        }

        static void Screens(Map map, PitMapMemory mem, List<Thing> beds)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.screenedFor.Contains(p.thingIDNumber) || !Hurt(p)) continue;
                Thing t = Near(beds, p.Position, ScreenReach);
                if (t == null) continue;
                mem.screenedFor.Add(p.thingIDNumber);
                MoteMaker.ThrowText(p.DrawPos, map, "*screens drawn*", 4f);
                Messages.Message(p.LabelShort + " came hurt to a bed in the drowned cottage hospital, and the old screens on wheels came gliding through the water of their own accord and drew round " + p.LabelShort + ", rattling on their castors, as they were drawn round every patient who was hurt; and behind them, while " + p.LabelShort + " stays by the bed, nothing that hunts the wards can see much of anybody.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static float Screened(Pawn d, Pawn f, Map map)
        {
            if (d == null || map == null) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            if (!Hurt(d)) return 1f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BedDef);
            if (def == null) return 1f;
            return Near(map.listerThings.ThingsOfDef(def), d.Position, ScreenReach) != null ? ScreenSight : 1f;
        }

        // ---------------------------------------------------------------- the last patient (round 989)
        static void LastPatient(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.hospitalClosed = true;
            if (!log.patientsDischarged.Contains(Who(Patients.Length - 1))) log.patientsDischarged.Add(Who(Patients.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitHospital.LastPatient: " + e, 81224263); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastPatient", c.Map == map ? 1 : 0);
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
            MoteMaker.ThrowText(by.DrawPos, map, "*the last patient*", 6f);
            Find.LetterStack.ReceiveLetter("The last patient", col + " has discharged every patient in the drowned cottage hospital now, from the farmer's boy with the broken arm to the little girl who swallowed a button, and written DISCHARGED, WELL at the foot of every chart, as the doctor never got to, and every bed is made up and empty.\n\nAll but one. When " + names.ToCommaList(true) + " came down, the last chart, the one with a bed number and nothing else, had a name on it at last, in the rounder hand, the one that took the last temperature every night: the night sister's own. She was admitted on the night the water came, it said, and would not leave her ward. And under it, in another hand, somebody had written DISCHARGED, WELL.\n\nThe night-sister fossa went once down the whole length of the ward, looking in on every empty bed, and then went off duty, for good. And on the matron's desk her lamp was left burning, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every night, it goes round, and looks in on whoever is asleep.\n\nThe hospital is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.hospitalClosed;
        }

        // ---------------------------------------------------------------- the night round (round 988)
        static void NightRound(Map map, PitMapMemory mem, List<Thing> beds)
        {
            List<Pawn> cuttles = PitLido.Alive(map, StarchDef);
            if (cuttles.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.jobs == null || mem.shownTheWay.Contains(p.thingIDNumber)) continue;
                if (Near(beds, p.Position, Reach) != null) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, StarchReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a) && !a.Downed) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                bool hunted = false;
                foreach (Pawn a in hunters) if (a.Position.InHorDistOf(p.Position, StarchDanger)) { hunted = true; break; }
                if (!hunted) continue;
                Thing bed = null;
                float bd = float.MaxValue;
                foreach (Thing t in beds) { float dd = t.Position.DistanceToSquared(p.Position); if (dd < bd) { bd = dd; bed = t; } }
                if (bed == null) return;
                mem.shownTheWay.Add(p.thingIDNumber);
                try
                {
                    IntVec3 go;
                    Thing at = bed;
                    if (CellFinder.TryFindRandomCellNear(at.Position, map, 2, x => x.Standable(map) && !at.OccupiedRect().Contains(x), out go))
                        p.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, go), JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitHospital.NightRound: " + e, 81224262); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*back to bed*", 4f);
                Messages.Message("A starch mountain goat came clattering down the middle of the dark ward of the drowned cottage hospital on its night round, crisp and white as a nurse's cap, its beard like a starched bib, and found " + p.LabelShort + " out of their place with something hunting them, and put them back in it: it shooed them, briskly, the way a nurse does, to the nearest bed, where patients are looked after.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the linen chalicothere (round 987)
        static void LinenWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.linenSeen = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.patientsDischarged.Contains(Who(i));
                    if (isNew) log.patientsDischarged.Add(Who(i));
                    read.Add(p.LabelShort + " discharged " + Who(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += DischargeJoy;
                    PitThoughts.Give(p, "OS_PitThought_Discharged");
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*fresh sheets*", 6f);
                Messages.Message("The linen chalicothere went down the wards of the drowned cottage hospital so slowly that it seemed not to move at all, white as a starched sheet, and every bed it passed was made up fresh behind it, the sheets turned down with hospital corners, and every chart at every foot turned over to a clean page; and everyone down there read one and signed it off. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " patients.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- put under (round 986)
        static void PutUnder(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = PitLido.Alive(map, DripDef);
            if (eels.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn e in eels)
            {
                if (mem.dripUsed.Contains(e.thingIDNumber) || Hunting(e)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a) && !a.Downed && a.health != null) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn h = null, d = null;
                foreach (Pawn a in hunters)
                {
                    if (a.Downed || !a.Position.InHorDistOf(e.Position, DripReach)) continue;
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(a.Position, DripDanger)) { d = p; break; }
                    if (d != null) { h = a; break; }
                }
                if (h == null) continue;
                mem.dripUsed.Add(e.thingIDNumber);
                try { h.health.AddHediff(HediffDefOf.Anesthetic); }
                catch (Exception ex) { try { Log.ErrorOnce("[Open Seas] PitHospital.PutUnder: " + ex, 81224261); } catch { } }
                MoteMaker.ThrowText(h.DrawPos, map, "*count back from ten*", 5f);
                Messages.Message("A drip mosquito let go of its drip stand in the drowned cottage hospital and dropped on " + h.LabelShort + " as it came for " + d.LabelShort + ", and put its needle in, quick and neat, as a line goes into the back of a hand, and " + h.LabelShort + " went slow, and slower, and lay down on the linoleum, and went under. It will sleep a while.", new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- visiting hours (round 985)
        public static bool Visiting(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            return GenLocalDate.HourOfDay(map) == VisitHour;
        }

        static void VisitingHours(Map map, PitMapMemory mem, List<Thing> beds)
        {
            if (!mem.visitBell)
            {
                mem.visitBell = true;
                Messages.Message("A handbell went in the drowned cottage hospital: visiting hours. And the wards filled, softly, with visitors, the drowned ones, in Sunday coats, with flowers and paper bags, and sat down by the beds, and nothing down there will start on anybody until the hour is over.", MessageTypeDefOf.PositiveEvent, false);
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.visitedBy.Contains(p.thingIDNumber)) continue;
                Thing bed = Near(beds, p.Position, Reach);
                if (bed == null) continue;
                mem.visitedBy.Add(p.thingIDNumber);
                string who = Visitors[Rand.Range(0, Visitors.Length)];
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += VisitJoy;
                PitThoughts.Give(p, "OS_PitThought_Visited");
                try
                {
                    ThingDef fruit = DefDatabase<ThingDef>.GetNamedSilentFail("RawBerries");
                    if (fruit != null)
                    {
                        Thing bag = ThingMaker.MakeThing(fruit);
                        bag.stackCount = VisitFruit;
                        GenPlace.TryPlaceThing(bag, bed.Position, map, ThingPlaceMode.Near);
                    }
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitHospital.VisitingHours: " + e, 81224260); } catch { } }
                MoteMaker.ThrowText(p.DrawPos, map, "*a visitor*", 4f);
                Messages.Message(p.LabelShort + " sat down by a bed in the drowned cottage hospital in visiting hours, and somebody came and sat with them as if they were the patient: " + who + ". When the bell went for the end of the hour they left a paper bag of fruit on the locker.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- off duty (round 984)
        static bool InOffHours(Map map, int from)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= from && h < OffUntil;
        }

        static void ReadTheChart(Map map, PitMapMemory mem, List<Thing> beds)
        {
            List<Pawn> snails = PitLido.Alive(map, ThermoDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, ThermoReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.offDutyAt = Rand.RangeInclusive(OffFrom, OffTo);
                MoteMaker.ThrowText(s.DrawPos, map, "*" + mem.offDutyAt + " a.m.*", 5f);
                Messages.Message("A thermometer tarsier climbed the chart at the foot of a bed in the drowned cottage hospital while " + p.LabelShort + " watched, slow as mercury going up, and stopped against the night's temperatures: taken every two hours, the same hand every time, and then the last one every night at " + mem.offDutyAt + " in the morning in a different, rounder hand. That is when the night sister goes off duty. From " + mem.offDutyAt + " until dawn, the night-sister fossa will not start on anyone.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static void GoesOff(Map map, PitMapMemory mem)
        {
            if (!InOffHours(map, mem.offDutyAt)) return;
            mem.offDutyDone = true;
            int n = 0;
            Pawn last = null;
            foreach (Pawn a in PitLido.Alive(map, SisterDef))
            {
                if (!Hunting(a)) continue;
                try { a.MentalState.RecoverFromState(); n++; last = a; }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitHospital.GoesOff: " + e, 81224259); } catch { } }
            }
            if (n == 0) return;
            MoteMaker.ThrowText(last.DrawPos, map, "*off duty*", 5f);
            Messages.Message("It came " + mem.offDutyAt + " in the morning in the drowned cottage hospital, and the night sister went off duty, as the chart said she would: " + (n == 1 ? "she" : "all " + n + " of them") + " left off what " + (n == 1 ? "she was" : "they were") + " hunting and went away down the dark ward to wherever night sisters go, and will not start on anyone again until the night is over.", new LookTargets(last), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool OffDuty(Pawn f, Map map)
        {
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SisterDef || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.offDutyAt >= 0 && InOffHours(map, mem.offDutyAt);
        }

        // ---------------------------------------------------------------- bound up (round 983)
        static void BindUp(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BoundDef);
            if (hd == null) return;
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (mem.boundUp.Contains(p.thingIDNumber) || p.health == null || p.health.hediffSet == null) continue;
                if (p.health.hediffSet.BleedRateTotal <= 0.001f) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, BandageDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, BandageReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.boundUp.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitHospital.BindUp: " + e, 81224258); } catch { } }
                MoteMaker.ThrowText(j.DrawPos, map, "*bound up*", 4f);
                Messages.Message("A bandage webspinner ran down the ward of the drowned cottage hospital to " + p.LabelShort + ", who was bleeding, and spun its pale silk round the place from its front feet, round and round and firm, like a field dressing done by somebody who has done a great many, and tucked the end in. It will not mend anything; but it will hold " + p.LabelShort + " together until they are home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the night sister looks in (round 982)
        static bool Hunting(Pawn f)
        {
            return f != null && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void LooksInOnThem(Map map, PitMapMemory mem, List<Thing> beds)
        {
            List<Pawn> sisters = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Downed || mem.tuckedIn.Contains(p.thingIDNumber)) continue;
                if (Near(beds, p.Position, BedSide) == null) continue;
                if (sisters == null) { sisters = PitLido.Alive(map, SisterDef); if (sisters.Count == 0) return; }
                mem.tuckedIn.Add(p.thingIDNumber);
                int shooed = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (!Hunting(a) || !a.Position.InHorDistOf(p.Position, ShooReach)) continue;
                    try { if (a.stances != null) { a.stances.stunner.StunFor(ShooStun, p, false, false); shooed++; } }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitHospital.LooksIn: " + e, 81224257); } catch { } }
                }
                PitThoughts.Give(p, "OS_PitThought_TuckedIn");
                MoteMaker.ThrowText(p.DrawPos, map, "*shh*", 4f);
                Messages.Message(p.LabelShort + " went down beside a bed in the drowned cottage hospital, and somewhere down the dark ward the night sister turned, and came, and looked in on them, as she looks in on every patient, and tucked the drowned sheet round them with hospital corners" + (shooed > 0 ? "; and " + (shooed == 1 ? "the thing that was hunting there" : "the " + shooed + " things that were hunting there") + " she shooed off down the ward, shh, as a night sister shoos off anybody who has no business there after hours" : "") + ". While she is about, nothing will start on a patient in a bed.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool LooksIn(Pawn d, Map map)
        {
            if (d == null || map == null || !d.Downed) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BedDef);
            if (def == null || Near(map.listerThings.ThingsOfDef(def), d.Position, BedSide) == null) return false;
            return PitLido.Alive(map, SisterDef).Count > 0;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The night sister's lamp, given at the last patient (round 989).
    public class Building_PitHomeNightLamp : Building
    {
        public const int LampHour = 23;
        public const float LampRest = 0.1f;
        int lastDay = -1, nights, lookedIn;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeNightLampDay", -1);
            Scribe_Values.Look(ref nights, "osHomeNightLampNights", 0);
            Scribe_Values.Look(ref lookedIn, "osHomeNightLampLookedIn", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != LampHour) return;
                lastDay = day;
                nights++;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Awake() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_LookedInOn");
                    if (p.health != null && p.health.summaryHealth != null && p.health.summaryHealth.SummaryHealthPercent < 0.999f && p.needs != null && p.needs.rest != null)
                        p.needs.rest.CurLevel += LampRest;
                    there.Add(p.LabelShort);
                }
                if (there.Count == 0) return;
                lookedIn += there.Count;
                MoteMaker.ThrowText(DrawPos, Map, "*looking in*", 4f);
                Messages.Message("The night sister's lamp from the drowned cottage hospital went round at eleven, as it does, and looked in on " + string.Join(", ", there.ToArray()) + ", asleep.", new LookTargets(this), MessageTypeDefOf.SilentInput, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the night sister's lamp: " + e, 81237014); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Nights it has gone round: " + nights + "\nSleepers looked in on: " + lookedIn;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
