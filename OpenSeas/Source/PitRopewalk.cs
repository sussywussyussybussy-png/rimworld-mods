// THE DROWNED ROPEWALK (round 1080), a stratum below the unbottom. A ropewalk sunk whole: the long low shed a quarter of
// a mile end to end, the spinning wheel at the top, the hooks of the jack and the sledge, the hemp in hanks, the tar
// kettle, a floor of old tarred boards (OS_PitRopewalkBoards), and along the wall on the pegs (OS_PitFeature_RopeCoil)
// sixteen coils of rope made to order for somebody and never collected, each with a brown paper tag. By day hemp prairie dogs,
// twine opossums and oakum ovenbirds; at night hawser muskoxen, knot ravens, and the ropemaker python, which hunts,
// paying itself out down the shed. Very rarely the bell triceratops.
// Redesign 45 (9 Dec): these were a crab, a jelly, a snail, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A COIL LAID OUT (round 1080). A diver who stands at the rope pegs (within Reach) LayLooks looks, once a dive each
//    (laidOutBy), reads the tag on one of Coils, one the colony has not laid out yet if any (PitLog.coilsLaidOut), and
//    takes it down and lays it out at last, the whole length of the shed, for whoever ordered it, and it is sound end
//    to end, not a strand slack. LayJoy recreation and OS_PitThought_LaidOut (+3). The first coil the colony ever lays
//    out, the spinning wheel at the top of the walk turns once by itself and every hook on the jack spins.
//    ErrorOnce 81224338 (the tick hook in PitHunt).
//  - Spinning a yarn (round 1081). By day a diver who comes within YarnReach of a hemp prairie dog, once a dive each
//    (spunBy), falls into the spinners' rhythm beside it, feeding out yarn and walking backwards, and the way spinners
//    did, starts spinning a yarn as well, a long tale that goes on as long as the walk: YarnXp Social experience and
//    OS_PitThought_SpunAYarn (+2), and every other awake colonist within YarnHear of them hears it, YarnJoy recreation
//    and OS_PitThought_HeardAYarn (+2). (The stage teaches Social by performing; this is the shared tale.)
//    ErrorOnce 81224339.
//  - Bundled (round 1082). By day a diver who comes within BindReach of a twine opossum, once a dive each (boundBy), has
//    its tail wind round everything they carry and bind it into neat tight bundles, the way a carrier ties
//    up parcels, so it all sits snug and they can carry far more: OS_PitBundled for a good while (CarryingCapacity
//    +BindCarry, in the hediff). Long enough to bring a full load home. ErrorOnce 81224340.
//  - Sealed tight (round 1083). By day a diver carrying anything that rots (food, a catch) who comes within SealReach
//    of an oakum ovenbird, once a dive each (sealedBy), has it plaster over their pack and stop up every gap with tarry
//    oakum, the way the ropewalk packed rope for a long voyage, and whatever was going off inside is sealed tight and
//    fresh again: every rottable thing they carry has its rot set back to nothing. OS_PitThought_SealedTight (+1). A
//    diver with nothing to seal is passed by and can come back. (The salt cathedral keeps whatever lies on its floor;
//    this freshens what a diver carries, once.) ErrorOnce 81224341.
//  - Hauled in (round 1084). At night a hawser muskox within HawserReach of a downed colonist, once a dive for each
//    diver (hauledInBy), takes hold of them the way the herd draws a calf into the ring and brings them in, step by step, the
//    length of the shed to the nearest colonist still on their feet, and leaves them at their side. The garage's
//    inner-tube moose gets a downed diver up; this one brings them to a friend. OS_PitThought_HauledIn (+2) for the one
//    hauled, once they come round. No one standing, no haul. ErrorOnce 81224342.
//  - A knot to remember by (round 1085). At night a diver who comes within KnotReach of a knot raven, once a dive each
//    (knottedBy), watches it tie a knot they have never seen with its beak and feet, and ties the same knot in the corner of their
//    handkerchief, the old way of making sure a thing is not forgotten, and for a good while they forget nothing they
//    learn: OS_PitKnotToRemember (GlobalLearningFactor +0.3, in the hediff). Long enough to take home and use there.
//    ErrorOnce 81224343.
//  - Wound up (round 1086), the ropewalk's danger. The ropemaker python, when it is hunting and not stunned, pays
//    itself out past the nearest diver within WindReach the way the spinners paid out yarn, and winds them up in
//    its coils, round and round, like a spindle: OS_PitWoundUp for a short while (moving and manipulation well down), and it
//    does not come back to them for WindCool ticks (woundUpAt, per snake). A diver who has a knot to remember by (the
//    knot raven, round 1085) knows how the coils are laid and slips straight out of them. ErrorOnce 81224344.
//  - Knocking-off time (round 1087). At KnockOffHour (six in the evening), once a dive (knockedOff), if any awake
//    diver is within KnockReach of the rope pegs: the bell at the gate rings for knocking-off time, the big wheel stops,
//    and every diver there downs tools: KnockRest rest and KnockJoy recreation, any yarn they were wound up in falls
//    away (OS_PitWoundUp gone), OS_PitThought_KnockingOff (+3); one more coil is laid out for the log
//    (PitLog.coilsLaidOut), the last job of the day; and every ropemaker python on the layer stops hunting and goes
//    home with the spinners. ErrorOnce 81224345.
//  - The bell triceratops (round 1088). The first time in a dive a standing diver comes within WhaleReach of it (bellSeen),
//    it turns, and somewhere far above a bell rings once, and every coil on the pegs shivers on its peg: every colonist
//    on the layer takes a coil down and lays it out (PitLog.coilsLaidOut; each joins laidOutBy so the pegs are done
//    with them this dive), with LayJoy recreation and OS_PitThought_LaidOut, and every ropemaker python stops hunting
//    and stands still to listen. ErrorOnce 81224346.
//  - The last coil (round 1089, the finale). When every coil is laid out (PitLog.coilsLaidOut reaches Coils.Length),
//    the next time divers are on the layer the coil that was still on the jack on the night the water came, half laid,
//    has been finished in the night by nobody, laid up hard and coiled down on the boards with a brown paper tag on it at
//    last, and on the tag, in the ropemaker's hand, the colony's name; and tied to its end the little brass bell off the
//    ropewalk gate. Every hunter on the layer recovers, every diver there has their recreation filled and is remembered
//    (PitLog.ropewalkCrew), every colonist has OS_PitThought_LastCoil (+6 there, +3 at home), and a letter tells it. The
//    bell is given to one of them, minified, as OS_PitHomeGateBell (Building_PitHomeGateBell: every day at
//    KnockOffHour, six in the evening, it rings for knocking-off time, and whoever is awake in its room has
//    OS_PitThought_GateBell, +3 for the ropewalk's crew and +2 for the rest). Then the ropewalk is closed
//    (PitLog.ropewalkClosed; Closed, a hush in PitHunt). ErrorOnce 81224347.
//  - Cut loose (round 1519). A diver wound up in the ropemaker python's yarn (OS_PitWoundUp) for at least CutAfter
//    ticks, with a friend beside them (another colonist within CutReach, awake, standing and not wound up themselves),
//    is cut loose by that friend with the pocket knife every spinner carried: the hediff goes, and the one cut loose
//    thinks better of whoever did it (OS_PitThought_CutMeLoose, a social memory, opinion +8 for 15 days, once per friend).
//    Checked before the python winds anyone, so a fresh winding always holds a little while. ErrorOnce 81237371.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitRopewalk
    {
        public const string Key = "Ropewalk", CoilDef = "OS_PitFeature_RopeCoil", Floor = "OS_PitRopewalkBoards", WhaleDef = "Fish_Pit_BellWhale";
        public const float Reach = 2.5f, LayJoy = 0.15f, WhaleReach = 6f;
        public const string HomeDef = "OS_PitHomeGateBell";
        public const int LayLooks = 2;
        public const string YarnDef = "Fish_Pit_HempCrab";
        public const float YarnReach = 1.9f, YarnHear = 8f, YarnXp = 1000f, YarnJoy = 0.08f;
        public const string BindDef = "Fish_Pit_TwineJelly", BundledDef = "OS_PitBundled";
        public const float BindReach = 1.9f;
        public const string SealDef = "Fish_Pit_OakumSnail";
        public const float SealReach = 1.9f;
        public const string HawserDef = "Fish_Pit_HawserEel";
        public const float HawserReach = 2.5f;
        public const string KnotDef = "Fish_Pit_KnotCuttle", RememberDef = "OS_PitKnotToRemember";
        public const float KnotReach = 1.9f;
        public const string SharkDef = "Fish_Pit_RopemakerShark", WoundDef = "OS_PitWoundUp";
        public const float WindReach = 2.5f;
        public const int WindCool = 3000;
        public const float CutReach = 1.9f;
        public const int CutAfter = 250;
        public const int KnockOffHour = 18;
        public const float KnockReach = 6f, KnockRest = 0.15f, KnockJoy = 0.2f;

        // "who ordered it|what it was for"
        public static readonly string[] Coils = {
            "the parish clerk|a new bell rope for the tenor bell, with a red and white sally",
            "the farmer at the top of the lane|a well rope, sixty feet, to reach the water in a dry summer",
            "the harbourmaster|a mooring hawser for the new pier, the thickest ever laid on the walk",
            "the schoolmistress|a skipping rope for the playground, long enough for six to jump at once",
            "the master of the brig Constance|a set of halyards, to sail on the spring tide",
            "the circus that came every summer|a tightrope, tested to the weight of an elephant",
            "the colliery|a winding rope for the pit cage, that men's lives would hang on",
            "the bride's father|a rope for the bell to be rung at her wedding, all the bells at once",
            "the lifeboat station|a heaving line and a lifeline, for the worst night of the year",
            "the hay merchant|cart ropes to bring the harvest in, before the rain",
            "the lamplighter|a pulley rope to lower the big lamp in the square to be lit",
            "the old sailor in the almshouse|a bit of rope to practise his knots on, every day",
            "the brewer|a sling rope for lowering casks into the cellar",
            "the travelling show|a rope for the swing boats at the fair",
            "the ropemaker's own children|a swing for the oak tree in the yard, made with his own hands",
            "the night the water came|a coil still on the jack, half laid, with no tag on it yet"
        };

        public static string Whose(int i) { string s = Coils[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Coils[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The rope on the jack (the last of Coils) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Coils.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.coilsLaidOut.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.ropewalkClosed && Known(fin) >= Ordinary) { LastCoil(map, fin); return; }
            if (!PitBiomes.NightNow())
            {
                try { Yarn(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.Yarn: " + e, 81224339); } catch { } }
                try { Bind(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.Bind: " + e, 81224340); } catch { } }
                try { Seal(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.Seal: " + e, 81224341); } catch { } }
            }
            else
            {
                try { HaulIn(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.HaulIn: " + e, 81224342); } catch { } }
                try { Knot(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.Knot: " + e, 81224343); } catch { } }
            }
            if (!mem.bellSeen)
            {
                try { BellWhale(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.BellWhale: " + e, 81224346); } catch { } }
            }
            try { CutLoose(map); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.CutLoose: " + e, 81237371); } catch { } }
            try { Wind(map, mem); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.Wind: " + e, 81224344); } catch { } }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CoilDef);
            if (def == null) return;
            List<Thing> pegs = map.listerThings.ThingsOfDef(def);
            if (pegs.Count == 0) return;
            if (!mem.knockedOff && GenLocalDate.HourOfDay(map) == KnockOffHour)
            {
                try { KnockOff(map, mem, pegs); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.KnockOff: " + e, 81224345); } catch { } }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.laidOutBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(pegs, p.Position, Reach);
                if (t == null) { mem.ropeCoilNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.ropeCoilNear.TryGetValue(p.thingIDNumber, out n);
                mem.ropeCoilNear[p.thingIDNumber] = ++n;
                if (n < LayLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name on a brown paper tag*", 3f); continue; }
                mem.ropeCoilNear.Remove(p.thingIDNumber);
                mem.laidOutBy.Add(p.thingIDNumber);
                LayOut(p, t, map);
            }
        }

        // ---------------------------------------------------------------- spinning a yarn (round 1081)
        static void Yarn(Map map, PitMapMemory mem)
        {
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.spunBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, YarnDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, YarnReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.spunBy.Add(p.thingIDNumber);
                if (p.skills != null) p.skills.Learn(SkillDefOf.Social, YarnXp, false);
                PitThoughts.Give(p, "OS_PitThought_SpunAYarn");
                var heard = new List<string>();
                foreach (Pawn o in map.mapPawns.FreeColonistsSpawned)
                {
                    if (o == p || o.Downed || !o.Awake() || !o.Position.InHorDistOf(p.Position, YarnHear)) continue;
                    if (o.needs != null && o.needs.joy != null) o.needs.joy.CurLevel += YarnJoy;
                    PitThoughts.Give(o, "OS_PitThought_HeardAYarn");
                    heard.Add(o.LabelShort);
                }
                MoteMaker.ThrowText(c.DrawPos, map, "*and then, you'll never guess*", 4f);
                Messages.Message(p.LabelShort + " fell in beside a hemp prairie dog chattering at the top of the drowned ropewalk, feeding out yarn and walking slowly backwards down the walk in time with its calls, the way the spinners went, and the way the spinners did, started spinning a yarn as they went, a long one, that went on as long as the walk." + (heard.Count > 0 ? " " + heard.ToCommaList(true) + (heard.Count == 1 ? " was" : " were") + " near enough to hear every word of it." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- bundled (round 1082)
        static void Bind(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BundledDef);
            if (hd == null) return;
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.boundBy.Contains(p.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, BindDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, BindReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.boundBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(j.DrawPos, map, "*tied up neat*", 4f);
                Messages.Message("A twine opossum came across " + p.LabelShort + " in the drowned ropewalk, and its long bare tail wound round everything " + p.LabelShort + " was carrying and bound it all up in neat tight bundles, the way the carrier ties up parcels at the ropewalk gate, so it all sits snug. " + p.LabelShort + " can carry a great deal more, for a good while: long enough to bring a full load home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- sealed tight (round 1083)
        static void Seal(Map map, PitMapMemory mem)
        {
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sealedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, SealDef); if (snails.Count == 0) return; }
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, SealReach)) { s = snails[i]; break; }
                if (s == null) continue;
                var going = new List<CompRottable>();
                if (p.inventory != null)
                    foreach (Thing t in p.inventory.innerContainer)
                    {
                        CompRottable r = t.TryGetComp<CompRottable>();
                        if (r != null && r.RotProgress > 0f) going.Add(r);
                    }
                if (p.carryTracker != null && p.carryTracker.CarriedThing != null)
                {
                    CompRottable r = p.carryTracker.CarriedThing.TryGetComp<CompRottable>();
                    if (r != null && r.RotProgress > 0f) going.Add(r);
                }
                if (going.Count == 0) continue;
                mem.sealedBy.Add(p.thingIDNumber);
                for (int i = 0; i < going.Count; i++) going[i].RotProgress = 0f;
                PitThoughts.Give(p, "OS_PitThought_SealedTight");
                MoteMaker.ThrowText(s.DrawPos, map, "*stopped up tight*", 4f);
                Messages.Message("An oakum ovenbird hopped up onto " + p.LabelShort + "'s pack in the drowned ropewalk and plastered up every gap in it with dark tarry oakum, the way it plasters its oven, the way the ropewalk packed a coil for a long voyage, and whatever " + p.LabelShort + " was carrying that had begun to go off is sealed tight and fresh again, as if it had only just been packed (" + going.Count + (going.Count == 1 ? " thing" : " things") + ").", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- hauled in (round 1084)
        static void HaulIn(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = null;
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
            {
                if (!d.Downed || d.Dead || mem.hauledInBy.Contains(d.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, HawserDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(d.Position, HawserReach)) { e = eels[i]; break; }
                if (e == null) continue;
                Pawn friend = null; float best = 999999f;
                foreach (Pawn o in map.mapPawns.FreeColonistsSpawned)
                {
                    if (o == d || o.Dead || o.Downed) continue;
                    float dd = o.Position.DistanceToSquared(d.Position);
                    if (dd < best) { best = dd; friend = o; }
                }
                if (friend == null) continue;
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(friend.Position, map, 1, x => x != friend.Position && x.Standable(map) && x.GetFirstPawn(map) == null, out to)) continue;
                mem.hauledInBy.Add(d.thingIDNumber);
                d.Position = to; d.Notify_Teleported(true, true);
                PitThoughts.Give(d, "OS_PitThought_HauledIn");
                MoteMaker.ThrowText(d.DrawPos, map, "*step by step*", 4f);
                Messages.Message("A hawser muskox found " + d.LabelShort + " down on the boards of the drowned ropewalk, and took them by the collar the way the herd draws a calf into the ring, and brought them in, step by heavy step, the length of the shed, and laid them down at " + friend.LabelShort + "'s side.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a knot to remember by (round 1085)
        static readonly string[] Knots = { "a sheepshank", "a carrick bend", "a monkey's fist", "a Turk's head", "a rolling hitch", "a figure of eight", "a bowline on the bight", "a fisherman's bend" };

        static void Knot(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(RememberDef);
            if (hd == null) return;
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.knottedBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, KnotDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, KnotReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.knottedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                string k = Knots.RandomElement();
                MoteMaker.ThrowText(c.DrawPos, map, "*" + k + "*", 4f);
                Messages.Message(p.LabelShort + " watched a knot raven on the knotting bench in the drowned ropewalk tie " + k + " in a rope's end with its beak and feet, slowly, so it could be followed, and tied the same knot in the corner of their handkerchief, the old way of making sure a thing is not forgotten. For a good while, " + p.LabelShort + " will forget nothing they learn.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the last coil (round 1089, the finale)
        static void LastCoil(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.ropewalkClosed = true;
            if (!log.coilsLaidOut.Contains(Whose(Coils.Length - 1))) log.coilsLaidOut.Add(Whose(Coils.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitRopewalk.LastCoil: " + e, 81224347); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
                if (!log.ropewalkCrew.Contains(p.LabelShort)) log.ropewalkCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastCoil", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*ting*", 6f);
            Find.LetterStack.ReceiveLetter("The last coil", col + " has laid out every coil on the pegs of the drowned ropewalk now, from " + Whose(0) + "'s, for " + ForWhat(0) + ", to " + Whose(Coils.Length - 2) + "'s, and seen every one of them sound end to end, collected at last, late as it was.\n\nAll but one, it seemed: the rope that was still on the jack on the night the water came, half laid, with no tag on it yet. When " + names.ToCommaList(true) + " came down, it had been finished in the night by nobody, laid up hard and true the whole length of the walk, and coiled down neatly on the boards, and it had a brown paper tag on it at last, written in the ropemaker's square hand: " + col + ". Tied to its end was the little brass bell off the ropewalk gate.\n\nThe ropemaker python lay coiled still at the bottom of the walk and did not hunt anyone. The big wheel at the top turned once more, slowly, and stopped. Somewhere far above, a bell rang once. And the ropewalk went quiet for good, and " + by.LabelShort + " untied the little bell and brought it up.\n\nAt home, every evening at six, the hour the ropewalk knocked off, it rings by itself for knocking-off time.\n\nThe ropewalk is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.ropewalkClosed;
        }

        // ---------------------------------------------------------------- the bell triceratops (round 1088)
        static void BellWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.bellSeen = true;
                PitLog log = PitLog.Get;
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.coilsLaidOut.Contains(Whose(i));
                    if (isNew) log.coilsLaidOut.Add(Whose(i));
                    if (!mem.laidOutBy.Contains(p.thingIDNumber)) mem.laidOutBy.Add(p.thingIDNumber);
                    mem.ropeCoilNear.Remove(p.thingIDNumber);
                    done.Add(p.LabelShort + " laid out " + Whose(i) + "'s" + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += LayJoy;
                    PitThoughts.Give(p, "OS_PitThought_LaidOut");
                }
                int off = 0;
                foreach (Pawn s in PitLido.Alive(map, SharkDef))
                {
                    if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                    MoteMaker.ThrowText(s.DrawPos, map, "*lies still to listen*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*a bell, far above*", 6f);
                Messages.Message("The bell triceratops came down the length of the drowned ropewalk, vast and dark gold and mottled green like a church bell that has hung out in the weather, its great frill flared like a bell's mouth, and as it turned, somewhere far above, a bell rang once, and every coil on the pegs shivered on its peg as if somebody had pulled on the end of it. Everyone down there took one down and laid it out at last: " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + log.coilsLaidOut.Count + " of " + Coils.Length + " coils.)" : "") + (off > 0 ? " And the ropemaker python stopped winding and lay still to listen." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- knocking-off time (round 1087)
        static void KnockOff(Map map, PitMapMemory mem, List<Thing> pegs)
        {
            var hands = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && p.Awake() && Near(pegs, p.Position, KnockReach) != null) hands.Add(p);
            if (hands.Count == 0) return;
            mem.knockedOff = true;
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.coilsLaidOut.Contains(Whose(i));
            if (isNew) log.coilsLaidOut.Add(Whose(i));
            HediffDef wound = DefDatabase<HediffDef>.GetNamedSilentFail(WoundDef);
            var names = new List<string>();
            foreach (Pawn p in hands)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += KnockRest;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += KnockJoy;
                if (wound != null && p.health != null)
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(wound);
                    if (h != null) p.health.RemoveHediff(h);
                }
                PitThoughts.Give(p, "OS_PitThought_KnockingOff");
            }
            int off = 0;
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                MoteMaker.ThrowText(s.DrawPos, map, "*downs tools*", 3f);
            }
            Thing at = Near(pegs, hands[0].Position, KnockReach);
            MoteMaker.ThrowText(at.DrawPos, map, "*knocking-off time*", 5f);
            Messages.Message("Six o'clock in the drowned ropewalk, and the bell at the gate rings for knocking-off time: the big wheel at the top of the walk slows and stops, and the yarn hangs still down the whole length of the shed. " + names.ToCommaList(true) + " downed tools with the spinners, and somebody laid out one last coil before the light went, the last job of the day: " + Whose(i) + "'s, for " + ForWhat(i) + "." + (isNew ? " (" + log.coilsLaidOut.Count + " of " + Coils.Length + " coils.)" : "") + (off > 0 ? " And the ropemaker python stopped winding and went home with the spinners, and has stopped hunting." : ""), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- wound up (round 1086, the ropemaker python's danger)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void Wind(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SharkDef);
            if (sharks.Count == 0) return;
            HediffDef wound = DefDatabase<HediffDef>.GetNamedSilentFail(WoundDef);
            if (wound == null) return;
            HediffDef knot = DefDatabase<HediffDef>.GetNamedSilentFail(RememberDef);
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                if (s.stances != null && s.stances.stunner != null && s.stances.stunner.Stunned) continue;
                int at;
                if (mem.woundUpAt.TryGetValue(s.thingIDNumber, out at) && now - at < WindCool) continue;
                Pawn d = null; float best = WindReach * WindReach + 0.01f;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead || p.health == null) continue;
                    float dd = p.Position.DistanceToSquared(s.Position);
                    if (dd <= best) { best = dd; d = p; }
                }
                if (d == null) continue;
                mem.woundUpAt[s.thingIDNumber] = now;
                if (knot != null && d.health.hediffSet.HasHediff(knot))
                {
                    MoteMaker.ThrowText(d.DrawPos, map, "*slipped the knot*", 4f);
                    Messages.Message("The ropemaker python paid itself out past " + d.LabelShort + " down the drowned ropewalk, and wound its coils round them, and " + d.LabelShort + " slipped straight out of them: they have a knot in their handkerchief from the knot raven, and know how the coils are laid. The python slid on, winding nothing.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                Hediff old = d.health.hediffSet.GetFirstHediffOfDef(wound);
                if (old != null) d.health.RemoveHediff(old);
                d.health.AddHediff(wound);
                MoteMaker.ThrowText(d.DrawPos, map, "*wound up*", 4f);
                Messages.Message("The ropemaker python paid itself out past " + d.LabelShort + " down the drowned ropewalk, the way the spinners paid out yarn, and wound them up in its coils, round and round like a spindle, arms and all. " + d.LabelShort + " can hardly move until it works loose. (A diver with a knot to remember by, from the knot raven, would have slipped out of them, and a friend standing by can cut them loose.)", new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        // ---------------------------------------------------------------- cut loose (round 1519)
        static void CutLoose(Map map)
        {
            HediffDef wound = DefDatabase<HediffDef>.GetNamedSilentFail(WoundDef);
            if (wound == null) return;
            List<Pawn> all = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn d = all[i];
                if (d.Dead || d.health == null) continue;
                Hediff h = d.health.hediffSet.GetFirstHediffOfDef(wound);
                if (h == null || h.ageTicks < CutAfter) continue;
                Pawn friend = null;
                for (int k = 0; k < all.Count; k++)
                {
                    Pawn o = all[k];
                    if (o == d || o.Dead || o.Downed || !o.Awake() || o.InMentalState || o.health == null) continue;
                    if (!o.Position.InHorDistOf(d.Position, CutReach) || o.health.hediffSet.HasHediff(wound)) continue;
                    friend = o; break;
                }
                if (friend == null) continue;
                d.health.RemoveHediff(h);
                ThoughtDef td = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_CutMeLoose");
                if (td != null && d.needs != null && d.needs.mood != null) d.needs.mood.thoughts.memories.TryGainMemory(td, friend);
                MoteMaker.ThrowText(d.DrawPos, map, "*snick*", 4f);
                Messages.Message(friend.LabelShort + " took out a pocket knife, the kind every spinner on the walk carried for a broken end, and cut " + d.LabelShort + " out of the ropemaker python's yarn, strand by strand, and unwound the last of it from their arms. " + d.LabelShort + " will not forget it.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.coilsLaidOut.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void LayOut(Pawn p, Thing peg, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.coilsLaidOut.Count == 0;
            bool isNew = log != null && !log.coilsLaidOut.Contains(Whose(i));
            if (isNew) log.coilsLaidOut.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += LayJoy;
            PitThoughts.Give(p, "OS_PitThought_LaidOut");
            MoteMaker.ThrowText(peg.DrawPos, map, "*not a strand slack*", 5f);
            Messages.Message(p.LabelShort + " took a coil of new rope down off its peg on the wall of the drowned ropewalk and read the brown paper tag: " + Whose(i) + ", for " + ForWhat(i) + ". Made to order and never collected. " + p.LabelShort + " walked it out the whole length of the shed, and it was sound end to end, not a strand slack, as good a rope as was ever laid on the walk, and they coiled it down again neatly, ready for whoever ordered it. Collected at last." + (first ? " And as the first coil was laid out, the big spinning wheel at the top of the walk turned once by itself, and every hook on the jack spun." : "") + (isNew ? " (" + log.coilsLaidOut.Count + " of " + Coils.Length + " coils.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // the ropewalk's gate bell, given at the last coil (round 1089); not built, only given
    public class Building_PitHomeGateBell : Building
    {
        int lastDay = -1, evenings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeGateBellDay", -1);
            Scribe_Values.Look(ref evenings, "osHomeGateBellEvenings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != PitRopewalk.KnockOffHour) return;
                lastDay = day;
                evenings++;
                MoteMaker.ThrowText(DrawPos, Map, "*ting, ting: knocking-off time*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.ropewalkCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_GateBell", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the ropewalk's gate bell: " + e, 81237040); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Evenings it has rung: " + evenings + (log != null ? "\nThe ropewalk's crew: " + log.ropewalkCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
