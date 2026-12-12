// THE DROWNED POTTERY (round 1040), a stratum below the unbottom. A country pottery sunk whole: a bottle kiln whose
// fire was never lit for its last firing (OS_PitFeature_BottleKiln), kick wheels with a pot still on each, drying
// racks of greenware, a slip tank, a clay store, a brick floor gone soft with slip (OS_PitPotteryBrick), and along the
// shelves sixteen pots made to order and never fired, each with a name scratched into its foot. By day clay potter wasps,
// glaze silverfish and slip archerfish; at night throwing genets, sagger malleefowl, and the kiln clouded leopard, which
// hunts. Very rarely the bottle-kiln gigantopithecus.
// Redesign 41 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A POT FIRED (round 1040). A diver who stands at the kiln (within Reach) FireLooks looks, once a dive each
//    (firedBy), reads the name on the foot of one of Pots, one the colony has not fired yet if any (PitLog.potsFired),
//    sets it in the kiln and fires it at last, for whoever ordered it. FireJoy recreation and OS_PitThought_Fired (+3).
//    The first pot the colony ever fires, smoke comes out of the top of the cold kiln, once, in a ring.
//    ErrorOnce 81224300 (the tick hook in PitHunt).
//  - Glazed (round 1041). By day a diver who comes within GlazeReach of a glaze silverfish, once a dive each (glazedBy), walks
//    through the hard shining trail of shed scales it leaves and comes out glazed, like a pot out of the kiln: OS_PitGlazed for a good
//    while (comfortable over a much wider range of temperatures, the heat and the cold not getting in). It lasts long
//    enough to come home with. ErrorOnce 81224301.
//  - A handprint (round 1042). By day a diver who comes within PrintReach of a clay potter wasp, once ever each (by name,
//    PitLog.handprints), is led by it to a slab of soft clay on the wedging bench, where it sets one of its tiny clay pots, and
//    presses their hand into it beside the pot, and the slab goes up on the shelf with the pots to be fired with
//    them. OS_PitThought_Handprint (+2). The handprints are kept for the finale: whoever has one on the shelf counts as
//    the pottery's own. No new ErrorOnce.
//  - Caked (round 1043). Any wild creature (not a slip archerfish) that comes within SlipReach of a slip archerfish is spat at:
//    a jet of slip in its face, which dries and cakes and cracks, worst of all over its eyes: OS_PitSlipCaked for a
//    while (Sight down), and not again until it has worn off (the hediff is the cooldown). While it lasts it sees
//    divers only CakedSight as far (Caked, a seen multiplier in PitHunt). Not a diver-side hiding place, like the
//    garage's goggles or the weather station's sea-fret: the hunter's own eyes. The first of a dive gets a message
//    (slipCaked). ErrorOnce 81224302.
//  - Centred (round 1044). A throwing genet within ThrowReach of a standing diver, once a dive each (centredBy), winds
//    round and round them the way it winds round the kick wheels, and the diver turns with it, slowly, until they are
//    true and still in the middle of the turning, the way a potter centres clay before anything else: OS_PitCentred for
//    a good while (work goes quicker), long enough to come home with. ErrorOnce 81224303.
//  - In the sagger (round 1045). A sagger malleefowl within SaggerReach of a standing diver, once a dive each (saggeredBy),
//    spreads its wings round them the way a sagger closes round a pot in the kiln to keep the flames off it:
//    OS_PitInSagger for a while (much harder for heat and fire to get through). It is the catch for the kiln clouded leopard's
//    heat (round 1046). ErrorOnce 81224304.
//  - The kiln's breath (round 1046, a danger with a catch). A hunting kiln clouded leopard, every HeatCool ticks each (heatAt),
//    opens its jaws like a kiln door, and the water round it goes hot: every standing diver within HeatReach of it takes a
//    small burn (HeatBurn), all at once, the way the heat comes out at you when the door is opened. Unless they are in
//    a sagger (OS_PitInSagger, round 1045): then it does not get through. Unlike the launderette's press ray, which
//    burns the one diver it catches, this is round the leopard like an oven. The first of a dive gets a message
//    (heatShown). ErrorOnce 81224305.
//  - Sitting up with the kiln (round 1047). At FiringHour, once a dive (nightFiring), if any diver is within
//    FiringReach of a kiln, the kiln lights itself for a firing and they sit up with it as the potters did, feeding it
//    and watching the colours in the spy-hole: one of Pots is fired for the log (PitLog.potsFired), every diver there
//    has FiringJoy recreation, FiringWarm rest and OS_PitThought_NightFiring (+4), and every kiln clouded leopard on the layer
//    comes and lies along the warm bricks like a cat by a stove and stops hunting (RecoverFromState). One diver is
//    enough. ErrorOnce 81224306.
//  - The bottle-kiln gigantopithecus (round 1048). The first time in a dive a standing diver comes within WhaleReach of it, it
//    glows from inside like a kiln at full fire as it passes, and every pot on the shelves glows with it (whaleKilnSeen).
//    Every diver on the layer takes one down and finds it fired: a fresh pot for the log where one is left, recreation,
//    OS_PitThought_Fired, and they count as having fired one (firedBy). Every kiln clouded leopard on the layer cools and stops
//    hunting (RecoverFromState). One message. ErrorOnce 81224307.
//  - The last firing (round 1049, the finale). When every pot has been fired (PitLog.potsFired reaches Pots.Length), the
//    next time divers are on the layer the last pot, thrown on the night the water came and still soft on its turning
//    wheel, has been fired in the night by nobody, with the handprints off the shelf (PitLog.handprints) pressed round its
//    belly: every hunter on the layer recovers, every diver there has their recreation filled, every colonist has
//    OS_PitThought_LastFiring (+6 there, +3 at home), and a letter tells it. The jug is given to one of them, minified,
//    as OS_PitHomeHandprintJug (Building_PitHomeHandprintJug: every morning at WarmHour it is warm as if fresh from the
//    kiln, and every awake colonist in its room has OS_PitThought_WarmJug, +3 for those whose handprint is on it and +2
//    for the rest). Then the pottery is closed (PitLog.potteryClosed; Closed, a hush in PitHunt). ErrorOnce 81224308.
//  - Also (round 1517): The last pot, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.potsFired at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - A pot of their own (round 1524, Throw). A diver who has fired a pot this dive (firedBy), is still centred from a
//    throwing genet (OS_PitCentred, round 1044) and is still at the kiln (within Reach), once ever each (by name,
//    PitLog.potsThrown), sits down at the little kick wheel in the corner and throws a pot of their own, lopsided, and the
//    cold kiln fires it while they watch. OS_PitThought_ThrewPot (+3), and they bring it home, minified, as
//    OS_PitThumbPot (Building_PitThumbPot, which keeps its maker's name): once a day, when its maker is awake in the
//    same room, OS_PitThought_MyThumbPot (+2). Centred had been only a work speed; this is what it is for down there.
//    ErrorOnce 81237400 (the throw) and 81237401 (the pot at home).
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitPottery
    {
        public const string Key = "Pottery", KilnDef = "OS_PitFeature_BottleKiln", Floor = "OS_PitPotteryBrick", WhaleDef = "Fish_Pit_BottleKilnWhale";
        public const float Reach = 2.5f, FireJoy = 0.15f, WhaleReach = 6f;
        public const string HomeDef = "OS_PitHomeHandprintJug";
        public const int FireLooks = 2;
        public const string GlazeDef = "Fish_Pit_GlazeSnail", GlazedDef = "OS_PitGlazed";
        public const float GlazeReach = 1.5f;
        public const string PrintDef = "Fish_Pit_ClayCrab";
        public const float PrintReach = 1.9f;
        public const string SlipDef = "Fish_Pit_SlipJelly", CakedDef = "OS_PitSlipCaked";
        public const float SlipReach = 2f, CakedSight = 0.5f;
        public const string ThrowDef = "Fish_Pit_ThrowingEel", CentredDef = "OS_PitCentred";
        public const float ThrowReach = 1.9f;
        public const string SaggerDef = "Fish_Pit_SaggerCuttle", InSaggerDef = "OS_PitInSagger";
        public const float SaggerReach = 1.9f;
        public const string KilnSharkDef = "Fish_Pit_KilnShark";
        public const float HeatReach = 3f, HeatBurn = 3f;
        public const int HeatCool = 1200;
        public const int FiringHour = 22;
        public const float FiringReach = 6f, FiringJoy = 0.2f, FiringWarm = 0.15f;

        // "whose order|what it was for"
        public static readonly string[] Pots = {
            "the vicarage|a christening bowl, with the baby's name round the rim",
            "the dairy at Holm Farm|a cream pan, wide and shallow, the third they had ordered that year",
            "a sailor's mother|a jug with a ship on it, for when he came home",
            "the inn on the bridge|two dozen tankards, to replace the ones broken at the fair",
            "old Mrs Kettle|a teapot, because she would not have one without a chip in the spout and wanted one without",
            "the schoolroom|inkwells, forty of them, all the same",
            "a young couple|a set of plates with their two initials twined together",
            "the doctor|a row of jars for his ointments, with lids",
            "the potter's daughter|a money box shaped like a pig, that she had made herself on the small wheel",
            "the almshouses|a bread crock for each of the six cottages",
            "a farmer who never paid|a rhubarb forcer, and he did not pay for that one either",
            "the chapel|a vase for the window, for flowers on Sundays",
            "a boy saving up|a marble, one, glazed blue, for a penny",
            "the potter himself|a pot he had thrown just to see if he still could, the best he ever made",
            "nobody|a pot with no name on its foot, only a thumbprint",
            "the last pot thrown on the night the water came|the clay is still soft, and the wheel is still turning under it"
        };

        public static string Whose(int i) { string s = Pots[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Pots[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last pot (the last of Pots) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Pots.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.potsFired.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.potteryClosed && Known(fin) >= Ordinary) { LastFiring(map, fin); return; }
            if (!PitBiomes.NightNow()) { Glaze(map, mem); Handprint(map); }
            Cake(map, mem);
            Centre(map, mem);
            Sagger(map, mem);
            Heat(map, mem);
            if (!mem.whaleKilnSeen) KilnWhale(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(KilnDef);
            if (def == null) return;
            List<Thing> kilns = map.listerThings.ThingsOfDef(def);
            if (kilns.Count == 0) return;
            if (!mem.nightFiring && GenLocalDate.HourOfDay(map) == FiringHour) NightFiring(map, mem, kilns);
            try { Throw(map, mem, kilns); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.Throw: " + e, 81237400); } catch { } }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.firedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(kilns, p.Position, Reach);
                if (t == null) { mem.kilnNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.kilnNear.TryGetValue(p.thingIDNumber, out n);
                mem.kilnNear[p.thingIDNumber] = ++n;
                if (n < FireLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name on a pot's foot*", 3f); continue; }
                mem.kilnNear.Remove(p.thingIDNumber);
                mem.firedBy.Add(p.thingIDNumber);
                Fire(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a pot of their own (round 1524)
        public const string ThumbPotDef = "OS_PitThumbPot";

        static void Throw(Map map, PitMapMemory mem, List<Thing> kilns)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CentredDef);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ThumbPotDef);
            if (hd == null || td == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || !mem.firedBy.Contains(p.thingIDNumber) || log.potsThrown.Contains(p.LabelShort)) continue;
                if (!p.health.hediffSet.HasHediff(hd)) continue;
                Thing k = Near(kilns, p.Position, Reach);
                if (k == null) continue;
                log.potsThrown.Add(p.LabelShort);
                Thing t = ThingMaker.MakeThing(td);
                Building_PitThumbPot pot = t as Building_PitThumbPot;
                if (pot != null) pot.maker = p.LabelShort;
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
                PitThoughts.Give(p, "OS_PitThought_ThrewPot");
                MoteMaker.ThrowText(k.DrawPos, map, "*a pot of their own*", 5f);
                Messages.Message(p.LabelShort + " had set a pot in the bottle kiln of the drowned pottery and was still true and still from the throwing genet, and their hands wanted something to do, so they sat down at the little kick wheel in the corner, the one the potter's daughter learned on, and threw a pot of their own. It leans to one side and the rim is not quite round. The cold kiln fired it for them while they watched, and it rang when they tapped it, and they are taking it home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the last firing (round 1049, the finale)
        static void LastFiring(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.potteryClosed = true;
            if (!log.potsFired.Contains(Whose(Pots.Length - 1))) log.potsFired.Add(Whose(Pots.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.LastFiring: " + e, 81224308); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastFiring", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            int hands = log.handprints.Count;
            MoteMaker.ThrowText(by.DrawPos, map, "*it rings like a bell*", 6f);
            Find.LetterStack.ReceiveLetter("The last firing", col + " has fired every pot on the shelves of the drowned pottery now, from the christening bowl for the vicarage to the blue marble the boy saved up a penny for, and the potter's own best pot that he threw just to see if he still could, and every one of them has rung like a bell when it was tapped.\n\nAll but one: the last pot, thrown on the night the water came, still soft, on a wheel that never stopped turning. When " + names.ToCommaList(true) + " came down, the wheel had stopped. Somebody, nobody, had taken the pot off it and set it in the kiln and fired it in the night, and it was standing on the kiln step, still warm: a brown jug, salt-glazed, with " + (hands > 0 ? (hands == 1 ? "a handprint" : hands + " handprints") + " pressed round its belly, the ones off the shelf, and in among them a potter wasp's tiny clay pot" : "a potter wasp's tiny clay pot set into its belly") + ".\n\nThe kiln clouded leopard lay along the cold bricks like a cat on a cold night and did not hunt anyone. The throwing genets lay curled still on the wheels. And the great bottle kiln let out one last ring of smoke from the top, and went cold for good, and " + by.LabelShort + " picked up the jug.\n\nAt home, every morning, it is warm, as if it had just come out of the kiln.\n\nThe pottery is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.potteryClosed;
        }

        // ---------------------------------------------------------------- the bottle-kiln gigantopithecus (round 1048)
        static void KilnWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.whaleKilnSeen = true;
                PitLog log = PitLog.Get;
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.potsFired.Contains(Whose(i));
                    if (isNew) log.potsFired.Add(Whose(i));
                    if (!mem.firedBy.Contains(p.thingIDNumber)) mem.firedBy.Add(p.thingIDNumber);
                    done.Add(p.LabelShort + " found " + Whose(i) + "'s fired" + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FireJoy;
                    PitThoughts.Give(p, "OS_PitThought_Fired");
                }
                int cooled = 0;
                foreach (Pawn s in PitLido.Alive(map, KilnSharkDef))
                {
                    try { if (s.MentalState != null) { s.MentalState.RecoverFromState(); cooled++; } }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.KilnWhale: " + e, 81224307); } catch { } }
                    MoteMaker.ThrowText(s.DrawPos, map, "*cools*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*a kiln at full fire*", 6f);
                Messages.Message("The bottle-kiln gigantopithecus came through the drowned pottery, vast and brick-red and round-shouldered as a kiln, glowing from inside like a kiln at full fire seen through the dark, and as it passed every pot on the shelves glowed with it, red and then orange and then white, and went dark again. Everyone down there took one down, and it rang like a bell. " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " pots.)" : "") + (cooled > 0 ? " And the kiln clouded leopard cooled, grey as a cold kiln, and forgot all about the hunt." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- sitting up with the kiln (round 1047)
        static void NightFiring(Map map, PitMapMemory mem, List<Thing> kilns)
        {
            var guests = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && p.Awake() && Near(kilns, p.Position, FiringReach) != null) guests.Add(p);
            if (guests.Count == 0) return;
            mem.nightFiring = true;
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.potsFired.Contains(Whose(i));
            if (isNew) log.potsFired.Add(Whose(i));
            var names = new List<string>();
            foreach (Pawn p in guests)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FiringJoy;
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += FiringWarm;
                PitThoughts.Give(p, "OS_PitThought_NightFiring");
            }
            int lay = 0;
            foreach (Pawn s in PitLido.Alive(map, KilnSharkDef))
            {
                try { if (s.MentalState != null) { s.MentalState.RecoverFromState(); lay++; } }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.NightFiring: " + e, 81224306); } catch { } }
                MoteMaker.ThrowText(s.DrawPos, map, "*lies by the kiln*", 3f);
            }
            Thing at = Near(kilns, guests[0].Position, FiringReach);
            MoteMaker.ThrowText(at.DrawPos, map, "*the kiln is lit*", 5f);
            Messages.Message("Ten o'clock at night in the drowned pottery, and the bottle kiln lit itself for a firing, and " + names.ToCommaList(true) + (guests.Count == 1 ? " sat up with it" : " sat up with it together") + ", the way the potters did, feeding it and watching the colours in the spy-hole go from red to orange to white, and telling each other stories. In the morning, one more pot was fired: " + Whose(i) + ", " + ForWhat(i) + "." + (isNew ? " (" + Known(log) + " of " + Ordinary + " pots.)" : "") + (lay > 0 ? " And the kiln clouded leopard came and lay along the warm bricks like a cat by a stove, and did not hunt anyone." : ""), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the kiln's breath (round 1046)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void Heat(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, KilnSharkDef);
            if (sharks.Count == 0) return;
            HediffDef sag = DefDatabase<HediffDef>.GetNamedSilentFail(InSaggerDef);
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                int at;
                if (mem.heatAt.TryGetValue(s.thingIDNumber, out at) && now - at < HeatCool) continue;
                var hit = new List<Pawn>();
                var safe = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || p.Dead || !p.Position.InHorDistOf(s.Position, HeatReach)) continue;
                    if (sag != null && p.health != null && p.health.hediffSet.HasHediff(sag)) safe.Add(p); else hit.Add(p);
                }
                if (hit.Count == 0 && safe.Count == 0) continue;
                mem.heatAt[s.thingIDNumber] = now;
                MoteMaker.ThrowText(s.DrawPos, map, "*a breath of heat*", 4f);
                foreach (Pawn p in hit)
                {
                    try { p.TakeDamage(new DamageInfo(DamageDefOf.Burn, HeatBurn, 0f, -1f, s)); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.Heat: " + e, 81224305); } catch { } }
                }
                foreach (Pawn p in safe) MoteMaker.ThrowText(p.DrawPos, map, "*safe in the sagger*", 3f);
                if (!mem.heatShown)
                {
                    mem.heatShown = true;
                    var names = new List<string>();
                    foreach (Pawn p in hit) names.Add(p.LabelShort);
                    Messages.Message("The kiln clouded leopard opened its jaws like a kiln door in the drowned pottery, and the water round it went hot all at once, the way the heat comes out at you when the door is opened at the end of a firing." + (names.Count > 0 ? " " + names.ToCommaList(true) + (names.Count == 1 ? " was" : " were") + " too close and got scorched." : "") + (safe.Count > 0 ? " Whoever was under a sagger malleefowl's wings felt nothing at all." : " (A sagger malleefowl's wings keep it off.)") + " Keep back from it.", new LookTargets(s), MessageTypeDefOf.ThreatSmall, false);
                }
            }
        }

        // ---------------------------------------------------------------- in the sagger (round 1045)
        static void Sagger(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(InSaggerDef);
            if (hd == null) return;
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.saggeredBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, SaggerDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, SaggerReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.saggeredBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.Sagger: " + e, 81224304); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*a sagger closes*", 4f);
                Messages.Message("A sagger malleefowl came up to " + p.LabelShort + " in the dark of the drowned pottery and spread its wings round them, buff and thick as fireclay, the way a sagger closes round a pot in the kiln to keep the flames off it. For a while, heat and fire will have a hard time getting through to them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- centred (round 1044)
        static void Centre(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CentredDef);
            if (hd == null) return;
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.centredBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, ThrowDef); if (eels.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, ThrowReach)) { c = eels[i]; break; }
                if (c == null) continue;
                mem.centredBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.Centre: " + e, 81224303); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*round and round*", 4f);
                Messages.Message("A throwing genet wound round " + p.LabelShort + " in the dark of the drowned pottery, round and round, its ringed tail going round like the throwing rings on a pot, the way it winds round the kick wheels, and " + p.LabelShort + " turned with it, slowly, until they were true and still in the middle of the turning, the way a potter centres the clay before anything else. Whatever they turn their hand to will go quicker for a good while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- caked (round 1043)
        static void Cake(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CakedDef);
            if (hd == null) return;
            List<Pawn> jellies = PitLido.Alive(map, SlipDef);
            if (jellies.Count == 0) return;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int k = 0; k < all.Count; k++)
            {
                FishPawn f = all[k] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || f.health == null || PitHunt.FishName(f) == SlipDef) continue;
                if (f.health.hediffSet.HasHediff(hd)) continue;
                bool near = false;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(f.Position, SlipReach)) { near = true; break; }
                if (!near) continue;
                try { f.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.Cake: " + e, 81237021); } catch { } }
                MoteMaker.ThrowText(f.DrawPos, map, "*caked in slip*", 3f);
                if (!mem.slipCaked && PitHunt.FishName(f) == "Fish_Pit_KilnShark")
                {
                    mem.slipCaked = true;
                    Messages.Message("The " + f.LabelShort + " came past the slip archerfish in the drowned pottery and they spat slip at it, a jet of it in its face, and the slip dried and caked and cracked, worst of all over its eyes. For a while it will see a diver only half as far.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        public static float Caked(Pawn d, Pawn f, Map map)
        {
            if (f == null || map == null || f.health == null) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CakedDef);
            return hd != null && f.health.hediffSet.HasHediff(hd) ? CakedSight : 1f;
        }

        // ---------------------------------------------------------------- a handprint (round 1042)
        static void Handprint(Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || log.handprints.Contains(p.LabelShort)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, PrintDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, PrintReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                log.handprints.Add(p.LabelShort);
                PitThoughts.Give(p, "OS_PitThought_Handprint");
                MoteMaker.ThrowText(c.DrawPos, map, "*a print in the clay*", 4f);
                Messages.Message("A clay potter wasp buzzed up to " + p.LabelShort + " in the drowned pottery and led them to the wedging bench, where there was a slab of clay still soft, and set one of its tiny clay pots in the corner of it, round, with a flared neck, and waited. So " + p.LabelShort + " pressed their hand in beside it, and the slab went up on the shelf with the pots, to be fired with them. (" + log.handprints.Count + (log.handprints.Count == 1 ? " handprint" : " handprints") + " on the shelf.)", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- glazed (round 1041)
        static void Glaze(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(GlazedDef);
            if (hd == null) return;
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.glazedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, GlazeDef); if (snails.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, GlazeReach)) { c = snails[i]; break; }
                if (c == null) continue;
                mem.glazedBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitPottery.Glaze: " + e, 81237020); } catch { } }
                MoteMaker.ThrowText(p.DrawPos, map, "*glazed*", 4f);
                Messages.Message(p.LabelShort + " walked through the trail of shed scales a glaze silverfish had left across the brick floor of the drowned pottery, hard and shining and blue-green, and came out the other side glazed all over, thin as an eggshell, like a pot out of the kiln. For a good while the heat and the cold will not get in.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.potsFired.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Fire(Pawn p, Thing kiln, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.potsFired.Count == 0;
            bool isNew = log != null && !log.potsFired.Contains(Whose(i));
            if (isNew) log.potsFired.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FireJoy;
            PitThoughts.Give(p, "OS_PitThought_Fired");
            MoteMaker.ThrowText(kiln.DrawPos, map, "*the kiln glows*", 5f);
            Messages.Message(p.LabelShort + " took a pot down from the shelves of the drowned pottery, made to order and never fired, and turned it over to read the name scratched into its foot: " + Whose(i) + ", " + ForWhat(i) + ". " + p.LabelShort + " set it in the bottle kiln and shut the door on it, and the kiln glowed for them, red and then orange and then white, without a stick of fuel, and when it cooled the pot rang like a bell when they tapped it. Fired at last." + (first ? " And out of the top of the cold kiln, once, came a ring of smoke, as if somebody had lit it after all." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " pots.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // ---------------------------------------------------------------- a pot of their own, at home (round 1524)
    public class Building_PitThumbPot : Building
    {
        public string maker;
        int lastDay = -1, looked;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref maker, "osThumbPotMaker", null);
            Scribe_Values.Look(ref lastDay, "osThumbPotDay", -1);
            Scribe_Values.Look(ref looked, "osThumbPotLooked", 0);
        }

        public override string LabelNoCount
        {
            get { return string.IsNullOrEmpty(maker) ? base.LabelNoCount : maker + "'s " + base.LabelNoCount; }
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned || string.IsNullOrEmpty(maker)) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.LabelShort != maker || !p.Awake() || p.GetRoom() != room) continue;
                    lastDay = day;
                    looked++;
                    PitThoughts.Give(p, "OS_PitThought_MyThumbPot");
                    MoteMaker.ThrowText(DrawPos, Map, "*lopsided, and theirs*", 3f);
                    return;
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the pottery's thumb pot: " + e, 81237401); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Thrown by " + (string.IsNullOrEmpty(maker) ? "somebody" : maker) + " on the little wheel in the drowned pottery." + (looked > 0 ? "\nDays they have stopped to look at it: " + looked : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // ---------------------------------------------------------------- the handprint jug, at home (round 1049)
    public class Building_PitHomeHandprintJug : Building
    {
        public const int WarmHour = 7;
        int lastDay = -1, mornings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeHandprintJugDay", -1);
            Scribe_Values.Look(ref mornings, "osHomeHandprintJugMornings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != WarmHour) return;
                lastDay = day;
                mornings++;
                MoteMaker.ThrowText(DrawPos, Map, "*warm from the kiln*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool hand = log != null && log.handprints.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_WarmJug", hand ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the pottery's handprint jug: " + e, 81237022); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Mornings it has been warm: " + mornings + (log != null ? "\nHandprints round its belly: " + log.handprints.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
