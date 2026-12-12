// THE DROWNED SMITHY (round 1050), a stratum below the unbottom. A village smithy sunk whole: a forge with its fire
// out, an anvil on its elm block (OS_PitFeature_Anvil), a quenching trough, bellows, tongs and hammers on the wall, a
// horseshoe nailed over the door, a cobbled floor gone black with scale (OS_PitSmithyCobbles), and on a nail by the
// forge sixteen jobs chalked on slates and never done, each with a name. By day anvil bellbirds, bellows prairie
// chickens and horseshoe geckos; at night tongs dobsonflies, quench desmans, and the farrier rattlesnake, which hunts
// by heat. Very rarely the shire brontotherium.
// Redesign 42 (9 Dec): these were a crab, a jelly, a snail, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A JOB DONE (round 1050). A diver who stands at the anvil (within Reach) JobLooks looks, once a dive each
//    (smithedBy), reads one of Slates, one the colony has not done yet if any (PitLog.slatesDone), and does it at last
//    on the anvil, for whoever brought it in. SmithJoy recreation and OS_PitThought_Smithed (+3). The first job the
//    colony ever does, the anvil rings on by itself after the last stroke, a long clear note, all through the smithy.
//    ErrorOnce 81224309 (the tick hook in PitHunt).
//  - Luck (round 1051). By day a diver who comes within LuckReach of a horseshoe gecko, once a dive each (luckyBy), finds
//    it on the door curled the right way up, the way a horseshoe is hung so the luck does not run out, and picks up its luck:
//    OS_PitLucky for a long while. The first time anything would start hunting them on any layer of the cesspit while
//    they have it, it does not, and the luck is used up (Lucky, a per-pair skip in PitHunt that removes the hediff).
//    Unlike the ballroom's mask, which works once on each hunter, this is one escape, carried. ErrorOnce 81224310.
//  - Ring (round 1052). By day a diver who comes within RingReach of an anvil bellbird, once a dive each (rungBy), taps it,
//    and it calls, a clang like a hammer on an anvil, and things answer. Every anvil on the layer rings back (a mote on each), so they can hear where the
//    work is; and every farrier rattlesnake alive on the layer answers too, with a rattle from wherever it is lying up, so they
//    can hear where the danger is. The message looks at the nearest anvil they have not yet worked at if there is one,
//    else at the nearest farrier rattlesnake. It tells, it does not move anything. ErrorOnce 81224311.
//  - Bellows (round 1053). When a diver does a job at an anvil (Smith) and a bellows prairie chicken is within BellowsReach of
//    that anvil, it booms at the cold forge, its orange neck sacs blown up like coals, and they light it, and the forge draws up white-hot
//    for the first time since the water came. The job comes out the best the smith ever did, and the diver goes up
//    wanting to make something: a crafting or work inspiration if one can start (Inspired_Creativity first, else any
//    that can), and OS_PitThought_Bellows. ErrorOnce 81224312.
//  - Tongs (round 1054). By night a tongs dobsonfly takes hold of a hunting farrier rattlesnake that comes within TongsReach of it
//    while a colonist is within TongsGuard of the snake, the way the smith's tongs take hold of hot iron, with its tong-like jaws, and holds it:
//    a stun of TongsHold ticks. Each rattlesnake only every TongsCool ticks (tongsAt); the first hold of a dive has a message
//    (tongsShown), the rest only a mote. ErrorOnce 81224313.
//  - Quench (round 1055). By night a diver who comes within QuenchReach of a quench desman, once a dive each (quenchedBy),
//    is quenched like hot iron in the trough: any scald (OS_PitScald) and heatstroke goes, and they are cold to the
//    touch for a while (OS_PitQuenched). A farrier rattlesnake hunts by the heat of a thing, the way a farrier feels for the
//    hot shoe, so while they are quenched it sees them at QuenchSight (Quenched, a seen multiplier in PitHunt, after
//    the slip archerfish's). ErrorOnce 81224314.
//  - Shod (round 1056, the farrier rattlesnake's danger). A hunting farrier rattlesnake that gets within ShoeReach of a diver, each
//    snake every ShoeCool ticks (shoeAt), brings its strike down like a farrier's hammer on a nail and shoes them: a
//    red-hot iron shoe nailed on, OS_PitHotShod (Moving -0.25), and while it is on they clank, and every farrier rattlesnake on
//    the layer hears it and sees them at ShodSight (Shod, a seen multiplier in PitHunt after Quenched). A quenched
//    diver is spared: cold iron will not take a shoe. The first shoeing of a dive has a message (shoeShown).
//    ErrorOnce 81224315.
//  - Half-day closing (round 1057). At ClosingHour, once a dive (halfDay), with any diver on the layer, the smith shuts
//    up for the half-day, the way village shops shut one afternoon a week: every shoe comes off (OS_PitHotShod removed
//    from every colonist on the layer), and every diver within ClosingReach of an anvil sits out on the bench by the
//    door in the sun with the smith's half-day: ClosingJoy recreation and OS_PitThought_HalfDay (+3). ErrorOnce 81224316.
//  - The shire brontotherium (round 1058). The first time in a dive a standing diver comes within WhaleReach of it (shireSeen),
//    it stands in the drowned smithy like a great shire horse waiting to be shod, and every colonist on the layer takes
//    a slate down and does a job (a slate each into slatesDone; smithedBy; SmithJoy and OS_PitThought_Smithed). Every
//    hot shoe comes off (OS_PitHotShod), and every farrier rattlesnake on the layer comes out of its hunt to stand and shoe
//    it instead, the work it was made for. One message. ErrorOnce 81224317.
//  - The last job (round 1059, the finale). When every slate is done (PitLog.slatesDone reaches Slates.Length), the next
//    time divers are on the layer the last slate, chalked up on the night the water came, has been done in the night by
//    nobody: a horseshoe on the anvil, still warm, with the colony's name punched round it where the nail holes are, and
//    the slate wiped. Every hunter on the layer recovers, every diver there has their recreation filled and is
//    remembered (PitLog.smithyCrew), every colonist has OS_PitThought_LastSlate (+6 there, +3 at home), and a letter tells
//    it. The horseshoe is given to one of them, minified, as OS_PitHomeHorseshoe (Building_PitHomeHorseshoe: every
//    morning at DoorHour, the hour the smithy door opened, everyone awake in its room has OS_PitThought_Horseshoe, +3 for
//    the smithy's crew and +2 for the rest). Then the smithy is closed (PitLog.smithyClosed; Closed, a hush in PitHunt).
//    ErrorOnce 81224318.
//  - Pull the nails (round 1518). By night a shod diver (OS_PitHotShod) who comes within PullReach of a tongs dobsonfly
//    has the shoe drawn off: it takes hold of the shoe with its crossed jaws the way the smith's pincers drew an old
//    shoe, nail by nail, and the clanking stops (the hediff goes, so the Shod sight multiplier goes with it).
//    OS_PitThought_NailsPulled (+2). Any number of times, as often as the snakes shoe them; the first of a dive has a
//    message (nailsShown), the rest only a mote. Until now a shoe put on at night stayed on until it worked loose or
//    the half-day came at noon. ErrorOnce 81237370.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitSmithy
    {
        public const string HomeDef = "OS_PitHomeHorseshoe";
        public const string Key = "Smithy", AnvilDef = "OS_PitFeature_Anvil", Floor = "OS_PitSmithyCobbles", WhaleDef = "Fish_Pit_ShireWhale";
        public const float WhaleReach = 6f;
        public const float Reach = 2.5f, SmithJoy = 0.15f;
        public const int JobLooks = 2;
        public const string LuckDef = "Fish_Pit_HorseshoeSnail", LuckyDef = "OS_PitLucky";
        public const float LuckReach = 1.9f;
        public const string RingDef = "Fish_Pit_AnvilCrab", SharkDef = "Fish_Pit_FarrierShark";
        public const float RingReach = 1.9f;
        public const string BellowsDef = "Fish_Pit_BellowsJelly";
        public const float BellowsReach = 5f;
        public const string TongsDef = "Fish_Pit_TongsEel";
        public const float TongsReach = 2.5f, TongsGuard = 8f;
        public const int TongsHold = 360, TongsCool = 3000;
        public const string QuenchDef = "Fish_Pit_QuenchCuttle", QuenchedDef = "OS_PitQuenched";
        public const float QuenchReach = 1.9f, QuenchSight = 0.4f;
        public const string ShodDef = "OS_PitHotShod";
        public const float ShoeReach = 1.5f, ShodSight = 1.6f;
        public const int ShoeCool = 2500;
        public const float PullReach = 1.9f;
        public const int ClosingHour = 12;
        public const float ClosingReach = 6f, ClosingJoy = 0.25f;

        // "whose job|what it was"
        public static readonly string[] Slates = {
            "Bramley's carthorse|four new shoes, the old ones worn to nothing",
            "the widow at the mill|a hinge for her gate, so it would shut against the wind",
            "the rector|a new weathercock for the church, the old one shot through by boys",
            "Tom Fletcher|his grandfather's scythe, to be ground and set and put back as it was",
            "the school|a bell bracket, the bell having fallen on the inspector",
            "the coal merchant|a hoop for a cart wheel, and to be quick about it",
            "a little girl|a shoe for her pony, the small one, for the show",
            "the inn|a sign bracket shaped like a bunch of grapes, very fancy",
            "the doctor|a new tyre for his trap, on account of the hills",
            "two old sisters|a pair of fire irons, one each, exactly the same, or there would be trouble",
            "the blacksmith's own boy|his first horseshoe, to nail over his own door one day",
            "the carrier|a chain mended, three links gone",
            "a stranger|a key, to a lock he did not say where",
            "the lifeboat crew|a new ring for the boat's bow, to take the tow rope",
            "nobody|a slate with no name on it, only a horseshoe drawn the right way up for luck",
            "the last horse brought in on the night the water came|the slate is half wiped, and the forge is still warm"
        };

        public static string Whose(int i) { string s = Slates[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string What(int i) { string s = Slates[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last slate (the last of Slates) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Slates.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.slatesDone.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.smithyClosed && Known(fin) >= Ordinary) { LastJob(map, fin); return; }
            if (!mem.shireSeen)
            {
                try { Shire(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Shire: " + e, 81224317); } catch { } }
            }
            if (!PitBiomes.NightNow()) Luck(map, mem);
            if (PitBiomes.NightNow())
            {
                try { Quench(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Quench: " + e, 81237027); } catch { } }
                try { Shoe(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Shoe: " + e, 81237028); } catch { } }
                try { Tongs(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Tongs: " + e, 81237026); } catch { } }
                try { PullNails(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.PullNails: " + e, 81237370); } catch { } }
            }
            if (!PitBiomes.NightNow())
            {
                try { Ring(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Ring: " + e, 81237024); } catch { } }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(AnvilDef);
            if (def == null) return;
            List<Thing> anvils = map.listerThings.ThingsOfDef(def);
            if (anvils.Count == 0) return;
            if (!mem.halfDay && GenLocalDate.HourOfDay(map) == ClosingHour)
            {
                try { HalfDay(map, mem, anvils); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.HalfDay: " + e, 81224316); } catch { } }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.smithedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(anvils, p.Position, Reach);
                if (t == null) { mem.anvilNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.anvilNear.TryGetValue(p.thingIDNumber, out n);
                mem.anvilNear[p.thingIDNumber] = ++n;
                if (n < JobLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*chalk on a slate*", 3f); continue; }
                mem.anvilNear.Remove(p.thingIDNumber);
                mem.smithedBy.Add(p.thingIDNumber);
                Smith(p, t, map);
            }
        }

        // ---------------------------------------------------------------- luck (round 1051)
        static void Luck(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(LuckyDef);
            if (hd == null) return;
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.luckyBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, LuckDef); if (snails.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, LuckReach)) { c = snails[i]; break; }
                if (c == null) continue;
                mem.luckyBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Luck: " + e, 81224310); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, "*the right way up*", 4f);
                Messages.Message(p.LabelShort + " found a horseshoe gecko on the door of the drowned smithy, curled the right way up, the way a horseshoe is hung so the luck does not run out of it, and touched its back for luck, the way the smith's customers touched the shoe over the door. The next time something down here goes to hunt them, it will not.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the ring (round 1052)
        static void Ring(Map map, PitMapMemory mem)
        {
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.rungBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, RingDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, RingReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.rungBy.Add(p.thingIDNumber);
                MoteMaker.ThrowText(c.DrawPos, map, "*tinggg*", 5f);
                Thing look = null; float best = 999999f; int rang = 0;
                ThingDef ad = DefDatabase<ThingDef>.GetNamedSilentFail(AnvilDef);
                if (ad != null)
                {
                    List<Thing> anvils = map.listerThings.ThingsOfDef(ad);
                    bool worked = mem.smithedBy.Contains(p.thingIDNumber);
                    for (int i = 0; i < anvils.Count; i++)
                    {
                        rang++;
                        MoteMaker.ThrowText(anvils[i].DrawPos, map, "*ting*", 5f);
                        float dd = anvils[i].Position.DistanceToSquared(p.Position);
                        if (!worked && dd < best) { best = dd; look = anvils[i]; }
                    }
                }
                List<Pawn> sharks = PitLido.Alive(map, SharkDef);
                Pawn near = null; float bs = 999999f;
                for (int i = 0; i < sharks.Count; i++)
                {
                    MoteMaker.ThrowText(sharks[i].DrawPos, map, "*rattle*", 5f);
                    float dd = sharks[i].Position.DistanceToSquared(p.Position);
                    if (dd < bs) { bs = dd; near = sharks[i]; }
                }
                if (look == null) look = near;
                string s = p.LabelShort + " tapped an anvil bellbird in the drowned smithy, and it called, a single ringing clang like a hammer on a cold anvil, and things answered it.";
                if (rang > 0) s += " " + (rang == 1 ? "The anvil rang back" : "Every anvil on the layer rang back, " + rang + " of them,") + " where the work is waiting" + (mem.smithedBy.Contains(p.thingIDNumber) ? "." : ", and " + p.LabelShort + " can go and find a job there.");
                if (sharks.Count > 0) s += " And from somewhere out in the dark " + (sharks.Count == 1 ? "a farrier rattlesnake" : sharks.Count + " farrier rattlesnakes") + " answered too, with a dry buzzing rattle like a shoe clanking, from where " + (sharks.Count == 1 ? "it is" : "they are") + " lying up.";
                else s += " Nothing with teeth answered. The smithy is quiet.";
                Messages.Message(s, look != null ? new LookTargets(look) : new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        public static bool Lucky(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || d.health == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map) return false;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(LuckyDef);
            if (hd == null) return false;
            Hediff h = d.health.hediffSet.GetFirstHediffOfDef(hd);
            if (h == null) return false;
            try { d.health.RemoveHediff(h); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Lucky: " + e, 81237023); } catch { } }
            MoteMaker.ThrowText(d.DrawPos, map, "*lucky*", 4f);
            Messages.Message("The " + f.LabelNoCount + " turned to go after " + d.LabelShort + ", and something caught its eye the other way, and it went off after that instead. " + d.LabelShort + "'s luck from the horseshoe gecko has run out now, but it held when it mattered.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.slatesDone.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Smith(Pawn p, Thing anvil, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.slatesDone.Count == 0;
            bool isNew = log != null && !log.slatesDone.Contains(Whose(i));
            if (isNew) log.slatesDone.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += SmithJoy;
            PitThoughts.Give(p, "OS_PitThought_Smithed");
            MoteMaker.ThrowText(anvil.DrawPos, map, "*ting, ting, ting*", 5f);
            Messages.Message(p.LabelShort + " took a slate off the nail by the forge of the drowned smithy, a job chalked up and never done: " + Whose(i) + ", " + What(i) + ". " + p.LabelShort + " took a hammer down off the wall and did it, there on the anvil, ting, ting, ting, and the iron came up red under the hammer with no fire in the forge at all, and when it was done they wiped the slate. Done at last." + (first ? " And after the last stroke the anvil rang on by itself, a long clear note, all through the smithy and out of the door." : "") + (isNew ? " (" + log.slatesDone.Count + " of " + Slates.Length + " jobs.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            try { Bellows(p, anvil, map); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.Bellows: " + e, 81237025); } catch { } }
        }

        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        // ---------------------------------------------------------------- the last job (round 1059, the finale)
        static void LastJob(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.smithyClosed = true;
            if (!log.slatesDone.Contains(Whose(Slates.Length - 1))) log.slatesDone.Add(Whose(Slates.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitSmithy.LastJob: " + e, 81224318); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
                if (!log.smithyCrew.Contains(p.LabelShort)) log.smithyCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastSlate", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*one last ring*", 6f);
            Find.LetterStack.ReceiveLetter("The last job", col + " has done every job chalked on the slates by the forge of the drowned smithy now, from " + Whose(0) + "'s to " + Whose(Slates.Length - 2) + "'s, and wiped every slate clean, and every one of them has rung on the anvil, ting, ting, ting.\n\nAll but one: the last slate, chalked up on the night the water came, with no name on it at all. When " + names.ToCommaList(true) + " came down, it had been done. Somebody, nobody, had lit the forge in the night and done the job, and wiped the slate, and left the work on the anvil still warm: a horseshoe, new and black, with " + col + " punched round it in little letters between the nail holes.\n\nThe farrier rattlesnake lay coiled on the cold forge with its rattle still, and did not hunt anyone. The tongs dobsonflies lay still on the rack among the tongs. And the anvil rang on by itself, one last long note, out of the door and up through the water, and the smithy went quiet for good, and " + by.LabelShort + " picked up the shoe.\n\nAt home, hung over a door the right way up so the luck does not run out, it catches the light every morning at the hour the smithy opened.\n\nThe smithy is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.smithyClosed;
        }

        // ---------------------------------------------------------------- the shire brontotherium (round 1058)
        static void Shire(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.shireSeen = true;
                PitLog log = PitLog.Get;
                HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ShodDef);
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.slatesDone.Contains(Whose(i));
                    if (isNew) log.slatesDone.Add(Whose(i));
                    if (!mem.smithedBy.Contains(p.thingIDNumber)) mem.smithedBy.Add(p.thingIDNumber);
                    mem.anvilNear.Remove(p.thingIDNumber);
                    done.Add(p.LabelShort + " did " + Whose(i) + "'s" + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += SmithJoy;
                    PitThoughts.Give(p, "OS_PitThought_Smithed");
                    if (hd != null && p.health != null)
                    {
                        Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hd);
                        if (h != null) p.health.RemoveHediff(h);
                    }
                }
                int stood = 0;
                foreach (Pawn s in PitLido.Alive(map, SharkDef))
                {
                    if (s.MentalState != null) { s.MentalState.RecoverFromState(); stood++; }
                    MoteMaker.ThrowText(s.DrawPos, map, "*ting, ting*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*a great horse, waiting*", 6f);
                Messages.Message("The shire brontotherium came into the drowned smithy, vast and bay-brown, its great feet feathered pale like a shire horse's, and stood there, patient, the way the big horses stood in the doorway waiting to be shod, and the whole smithy came alive round it. Everyone down there took a slate off the nail and did a job: " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + log.slatesDone.Count + " of " + Slates.Length + " jobs.)" : "") + " Every hot shoe came off." + (stood > 0 ? " And the farrier rattlesnakes left off hunting and came and shod the brontotherium instead, ting, ting, ting, the work they were made for." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- half-day closing (round 1057)
        static void HalfDay(Map map, PitMapMemory mem, List<Thing> anvils)
        {
            List<Pawn> all = map.mapPawns.FreeColonistsSpawned;
            if (all.Count == 0) return;
            mem.halfDay = true;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ShodDef);
            var unshod = new List<string>();
            var bench = new List<Pawn>();
            foreach (Pawn p in all)
            {
                if (p.health == null) continue;
                if (hd != null)
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hd);
                    if (h != null) { p.health.RemoveHediff(h); unshod.Add(p.LabelShort); MoteMaker.ThrowText(p.DrawPos, map, "*the shoe comes off*", 3f); }
                }
                if (!p.Downed && Near(anvils, p.Position, ClosingReach) != null) bench.Add(p);
            }
            var names = new List<string>();
            foreach (Pawn p in bench)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ClosingJoy;
                PitThoughts.Give(p, "OS_PitThought_HalfDay");
            }
            Thing at = Near(anvils, bench.Count > 0 ? bench[0].Position : all[0].Position, 9999f);
            if (at != null) MoteMaker.ThrowText(at.DrawPos, map, "*CLOSED*", 5f);
            Messages.Message("Twelve o'clock in the drowned smithy, and it is half-day closing: the fire is banked, the hammers are hung up and the door is pulled to, the way the village shops all shut one afternoon a week." + (names.Count > 0 ? " " + names.ToCommaList(true) + (names.Count == 1 ? " sat" : " sat together") + " out on the bench by the door in the sun with nothing to do, the way the smith did." : "") + (unshod.Count > 0 ? " And before the smith went, every shoe was taken off: " + unshod.ToCommaList(true) + (unshod.Count == 1 ? " is" : " are") + " clanking no more." : ""), at != null ? new LookTargets(at) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the quench (round 1055)
        static void Quench(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(QuenchedDef);
            if (hd == null) return;
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.quenchedBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, QuenchDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, QuenchReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.quenchedBy.Add(p.thingIDNumber);
                bool cooled = false;
                HediffDef sc = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitScald");
                Hediff h = sc == null ? null : p.health.hediffSet.GetFirstHediffOfDef(sc);
                if (h != null) { p.health.RemoveHediff(h); cooled = true; }
                h = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Heatstroke);
                if (h != null) { p.health.RemoveHediff(h); cooled = true; }
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(c.DrawPos, map, "*hsssss*", 4f);
                Messages.Message("A quench desman came up out of the trough of the drowned smithy and pressed its cold wet fur round " + p.LabelShort + ", the way the smith plunged a hot shoe into the trough, and " + (cooled ? "the heat went out of them all at once in a hiss of bubbles, and " : "") + p.LabelShort + " has gone cold to the touch. The farrier rattlesnakes hunt by the heat of a thing, and for a while they will hardly be able to find " + p.LabelShort + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static float Quenched(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || d.health == null || PitHunt.FishName(f) != SharkDef) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(QuenchedDef);
            return hd != null && d.health.hediffSet.HasHediff(hd) ? QuenchSight : 1f;
        }

        // ---------------------------------------------------------------- shod (round 1056, the farrier rattlesnake's danger)
        static void Shoe(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ShodDef);
            if (hd == null) return;
            List<Pawn> sharks = PitLido.Alive(map, SharkDef);
            if (sharks.Count == 0) return;
            HediffDef qd = DefDatabase<HediffDef>.GetNamedSilentFail(QuenchedDef);
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                if (s.stances != null && s.stances.stunner != null && s.stances.stunner.Stunned) continue;
                int at;
                if (mem.shoeAt.TryGetValue(s.thingIDNumber, out at) && now - at < ShoeCool) continue;
                Pawn p = null;
                foreach (Pawn c in map.mapPawns.FreeColonistsSpawned)
                    if (!c.Dead && c.health != null && c.Position.InHorDistOf(s.Position, ShoeReach) && !c.health.hediffSet.HasHediff(hd)) { p = c; break; }
                if (p == null) continue;
                mem.shoeAt[s.thingIDNumber] = now;
                if (qd != null && p.health.hediffSet.HasHediff(qd))
                {
                    MoteMaker.ThrowText(p.DrawPos, map, "*cold iron*", 3f);
                    continue;
                }
                p.health.AddHediff(hd);
                MoteMaker.ThrowText(s.DrawPos, map, "*CLANG*", 5f);
                if (!mem.shoeShown)
                {
                    mem.shoeShown = true;
                    Messages.Message("A farrier rattlesnake caught up with " + p.LabelShort + " in the drowned smithy and struck like a farrier's hammer on a nail, and when it let go there was a shoe on them, red-hot iron nailed on the way the smith shod a horse. It will clank with every step until it works loose, and every farrier rattlesnake on the layer can hear it. (A diver quenched cold by a quench desman will not take a shoe, and a tongs dobsonfly will draw one off.)", new LookTargets(p), MessageTypeDefOf.ThreatSmall, false);
                }
            }
        }

        public static float Shod(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || d.health == null || PitHunt.FishName(f) != SharkDef) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ShodDef);
            return hd != null && d.health.hediffSet.HasHediff(hd) ? ShodSight : 1f;
        }

        // ---------------------------------------------------------------- the tongs (round 1054)
        static void Tongs(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SharkDef);
            if (sharks.Count == 0) return;
            List<Pawn> eels = null;
            int now = Find.TickManager.TicksGame;
            for (int i = 0; i < sharks.Count; i++)
            {
                Pawn s = sharks[i];
                if (!Hunting(s) || s.stances == null || s.stances.stunner == null || s.stances.stunner.Stunned) continue;
                int at;
                if (mem.tongsAt.TryGetValue(s.thingIDNumber, out at) && now - at < TongsCool) continue;
                Pawn guarded = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Dead && p.Position.InHorDistOf(s.Position, TongsGuard)) { guarded = p; break; }
                if (guarded == null) continue;
                if (eels == null) { eels = PitLido.Alive(map, TongsDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int k = 0; k < eels.Count; k++) if (!eels[k].Downed && eels[k].Position.InHorDistOf(s.Position, TongsReach)) { e = eels[k]; break; }
                if (e == null) continue;
                mem.tongsAt[s.thingIDNumber] = now;
                s.stances.stunner.StunFor(TongsHold, e, false, false);
                MoteMaker.ThrowText(e.DrawPos, map, "*clamp*", 4f);
                if (!mem.tongsShown)
                {
                    mem.tongsShown = true;
                    Messages.Message("A farrier rattlesnake went for " + guarded.LabelShort + " across the drowned smithy, and a tongs dobsonfly lying along the tool rack took hold of it with its great crossed jaws, the way the smith's tongs take hold of a shoe out of the fire, and held it there, thrashing, while the iron cooled. The tongs dobsonflies will do that, at night, to any farrier rattlesnake that comes near them hunting.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // ---------------------------------------------------------------- pull the nails (round 1518)
        static void PullNails(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ShodDef);
            if (hd == null) return;
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Dead || p.health == null) continue;
                Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hd);
                if (h == null) continue;
                if (eels == null) { eels = PitLido.Alive(map, TongsDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int k = 0; k < eels.Count; k++) if (!eels[k].Downed && eels[k].Position.InHorDistOf(p.Position, PullReach)) { e = eels[k]; break; }
                if (e == null) continue;
                p.health.RemoveHediff(h);
                PitThoughts.Give(p, "OS_PitThought_NailsPulled");
                MoteMaker.ThrowText(p.DrawPos, map, "*the nails come out*", 4f);
                if (mem.nailsShown) continue;
                mem.nailsShown = true;
                Messages.Message("A tongs dobsonfly crept down off the tool rack of the drowned smithy to " + p.LabelShort + "'s foot and took hold of the hot shoe the farrier rattlesnake had nailed there, with its great crossed jaws, the way the smith drew an old shoe with the pincers, one nail at a time, and the shoe came away and dropped on the cobbles and went cold. " + p.LabelShort + " has stopped clanking. The tongs dobsonflies will do that, at night, for anyone who comes to them shod.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the bellows (round 1053)
        static void Bellows(Pawn p, Thing anvil, Map map)
        {
            List<Pawn> jellies = PitLido.Alive(map, BellowsDef);
            Pawn j = null;
            for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(anvil.Position, BellowsReach)) { j = jellies[i]; break; }
            if (j == null) return;
            MoteMaker.ThrowText(j.DrawPos, map, "*whoomf*", 5f);
            PitThoughts.Give(p, "OS_PitThought_Bellows");
            string inspired = null;
            if (p.mindState != null && p.mindState.inspirationHandler != null && !p.mindState.inspirationHandler.Inspired)
            {
                InspirationHandler ih = p.mindState.inspirationHandler;
                InspirationDef pick = DefDatabase<InspirationDef>.GetNamedSilentFail("Inspired_Creativity");
                if (pick == null || pick.Worker == null || !pick.Worker.InspirationCanOccur(p))
                {
                    List<InspirationDef> can = new List<InspirationDef>();
                    foreach (InspirationDef d in DefDatabase<InspirationDef>.AllDefsListForReading)
                        if (d.Worker != null && d.Worker.InspirationCanOccur(p)) can.Add(d);
                    pick = can.Count > 0 ? can.RandomElement() : null;
                }
                if (pick != null && ih.TryStartInspiration(pick, "the forge of the drowned smithy, drawing white-hot", false)) inspired = pick.label;
            }
            Messages.Message("While " + p.LabelShort + " worked, a bellows prairie chicken strutted up to the cold forge and boomed at it, slow and deep, its orange neck sacs blown up like coals, the way the bellows did when the smith's boy worked the handle, and the glow of them caught the forge alight. It drew up white-hot for the first time since the water came, and the job came out the best the smith ever did." + (inspired != null ? " " + p.LabelShort + " has come away wanting to make something (" + inspired + ")." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // ---------------------------------------------------------------- the horseshoe, at home (round 1059)
    public class Building_PitHomeHorseshoe : Building
    {
        public const int DoorHour = 6;
        int lastDay = -1, mornings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeHorseshoeDay", -1);
            Scribe_Values.Look(ref mornings, "osHomeHorseshoeMornings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != DoorHour) return;
                lastDay = day;
                mornings++;
                MoteMaker.ThrowText(DrawPos, Map, "*catches the light*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.smithyCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_Horseshoe", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the smithy's horseshoe: " + e, 81237029); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Mornings it has caught the light: " + mornings + (log != null ? "\nThe smithy's crew: " + log.smithyCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
