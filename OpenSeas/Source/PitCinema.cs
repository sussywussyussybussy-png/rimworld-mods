// THE DROWNED CINEMA (round 810), a stratum below the unbottom. A picture house sunk whole: red patterned carpet
// (OS_PitCinemaCarpet) down the aisles, rows of tip-up velvet seats (OS_PitFeature_CinemaSeats) gone soft and dark,
// a screen at the far end that is still lit, and on it, flickering, a film that nobody ever made. By day popcorn earwigs
// creep under the seats, ices cone worms go up and down the aisles and reel millipedes wind round the projection room;
// at night newsreel parrots read the news before the screen, usherette lanternflies show nobody to their seats, and the
// late show tarpon, silver as the screen, hunts the aisles. Very rarely the silver screen gorilla sits before the screen
// and the film plays on its back instead.
// Redesign 18 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - THE FILM NOBODY MADE (round 810). Each dive the screen shows one of Films (film, chosen when the first diver sits,
//    one the colony has not seen if any; PitLog.filmsSeen). A diver who stands at a row of seats (within Reach)
//    SeatLooks looks sits and watches it, once a dive each (watched): the film's story in a message, "a film nobody
//    made" (OS_PitThought_FilmNobodyMade, +3), and FilmJoy recreation.
//  - THE USHERETTE'S TORCH (round 811). A diver who comes within UsherReach of an usherette lanternfly is shown to a seat,
//    once a dive (shownToSeat): "*this way, please*", "shown to my seat" (OS_PitThought_ShownToSeat, +2). From then on,
//    for the dive, while they are at a row of seats (within Reach) nothing hunts them: they have a ticket and they are
//    in their seat (PitCinema.Seated, a per-pair skip in PitHunt).
//  - THE INTERVAL (round 812). At IntervalHour, once a dive (interval), the lights come up in the drowned cinema: any
//    hunt stops and for IntervalTicks nothing starts one (PitCinema.Interval, a map-wide hush in PitHunt). If any ices cone
//    worms are about they come round, and every diver on the layer gets a tub of ices (OS_PitIcesTub, a snack). Every
//    diver has "the interval" (OS_PitThought_Interval, +2).
//  - THE PROJECTION ROOM (round 813). Once a dive (reelChanged), a diver within ReelReach of a reel millipede follows it
//    up to the projection room and changes the reel: the film on the screen becomes another, one the colony
//    has not seen if any, and every diver may sit and watch again this dive. OS_PitThought_ChangedTheReel (+2) and
//    ReelXp Crafting.
//  - THE LATE SHOW (round 814). At LateShowHour, once a dive (lateShow), the late show starts and runs LateShowTicks: a
//    new film goes up (one the colony has not seen if any) and every diver may watch again. While it runs, a late show
//    tarpon never starts after a diver within Reach of a row of seats (PitCinema.InTheirSeat, in PitHunt) - it is the
//    ones out of their seats it takes. A diver in a seat when it starts has OS_PitThought_LateShow (+3).
//  - LARGER THAN LIFE (round 815). While the silver screen gorilla lives on the layer, a diver within WhaleReach of it, in
//    its line of sight, once a dive each (whaleWatched), watches the films that play on its back: WhaleFilms of them one
//    after another, the ones the colony has not seen first, every one counted as seen (PitLog.filmsSeen). Joy, and
//    OS_PitThought_LargerThanLife (+4).
//  - POPCORN (round 816). A diver at a row of seats with a popcorn earwig within PopcornReach reaches down into the dark
//    for popcorn, once a dive each (popcorn). Mostly it is popcorn: PopcornHandful OS_PitPopcorn, a snack, and
//    OS_PitThought_Popcorn stage 0 (+1). PinchChance of the time it is the earwig: a pinch on the hand (a scratch) and
//    stage 1 (-2), and no popcorn. ErrorOnce 81224171.
//  - THE NEWSREEL (round 817). At night, once a dive (newsreel), a newsreel parrot within NewsReach of a diver reads the
//    news, and the news is the colony's: NewsItems headlines made from home (the colony's best hands, its days, its
//    numbers, its dead, what the divers have seen down here). Every diver on the layer has OS_PitThought_Newsreel (+3).
//  - A REEL TO TAKE HOME (round 818). The diver who changes the reel keeps the old one, OS_PitFilmReel (a reel of a
//    film nobody made, a little beautiful); and half the time a butchered reel millipede gives one (PitCinema.SnailReel, from
//    PitKeepsakes). PitLog.reelsTaken counts them, for the projector at home.
//  - THE END (round 819, the finale). Once all sixteen films are seen (PitLog.filmsSeen), the next tick a diver is on
//    the layer (PitLog.theEnd, once ever) the seventeenth film plays: the one about the colony, cast list and all, to an
//    empty cinema, and then THE END, and the lights come up for good. Every colonist has OS_PitThought_TheEnd (+6 there,
//    +3 elsewhere); a diver is given the projector, OS_PitHomeProjector (Building_PitHomeProjector): of an evening it
//    plays a film nobody made in its room, ProjectorJoy recreation and ReelJoy more for every reel of film on the map
//    (at most ProjectorJoyMax). From then on nothing hunts in the drowned cinema (PitCinema.TheEnd, in PitHunt).
//    ErrorOnce 81224172.
//  - CHOOSING THE REEL (round 1497, CompPitCinemaScreen on the seats). A row of seats says what is on the screen, what
//    is asked for next and how many films are seen; its button, "Choose the next reel", lists the sixteen (the unseen
//    marked) and sets PitMapMemory.reelWanted: the next diver to change the reel this dive threads that film, an old
//    favourite or a new one. Disabled once the reel is changed, or with no reel millipede alive. ErrorOnce 81237270-1.
//  - THE TICKET STUB (round 1565). The usherette who shows a diver to a seat (round 811) tears their ticket on the way
//    and gives them back the stub, OS_PitCinemaTicket (ADMIT ONE, new art). At the drowned toyshop's penny arcade it
//    pays for a go like a penny (PitToyshop.Tickets). At home (CompUseEffect_PitCinemaTicket) a colonist turns it over
//    and finds a film's title pencilled on the back, one the colony has seen if any, and remembers it: StubJoy recreation
//    (Television) and OS_PitThought_CinemaTicket (+1), once a day; the stub is kept. And the late show no longer warns
//    of the tarpon after THE END, when nothing in the cinema hunts. ErrorOnce 81237600.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitCinema
    {
        public const string Key = "Cinema", SeatsDef = "OS_PitFeature_CinemaSeats", Carpet = "OS_PitCinemaCarpet", WhaleDef = "Fish_Pit_SilverScreenWhale";
        public const float Reach = 1.5f, FilmJoy = 0.3f;
        public const int SeatLooks = 2;
        public const string UsheretteDef = "Fish_Pit_UsheretteCuttle";
        public const float UsherReach = 3f;
        public const int IntervalHour = 15, IntervalTicks = 1250;
        public const string IcesDef = "Fish_Pit_IcesJelly", TubDef = "OS_PitIcesTub";
        public const string ReelDef = "Fish_Pit_ReelSnail";
        public const float ReelReach = 1.5f, ReelXp = 300f;
        public const string SharkDef = "Fish_Pit_LateShowShark";
        public const int LateShowHour = 23, LateShowTicks = 7500;
        public const float WhaleReach = 6f;
        public const int WhaleFilms = 3;
        public const string PopcornCrabDef = "Fish_Pit_PopcornCrab", PopcornDef = "OS_PitPopcorn";
        public const float PopcornReach = 2f, PinchChance = 0.3f;
        public const int PopcornHandful = 3;
        public const string FilmReelDef = "OS_PitFilmReel";
        public const float SnailReelOdds = 0.5f;
        public const string ProjectorDef = "OS_PitHomeProjector";
        public const string NewsreelDef = "Fish_Pit_NewsreelSquid";
        public const float NewsReach = 5f;
        public const int NewsItems = 3;
        public const string StubDef = "OS_PitCinemaTicket";

        // The films on the drowned cinema's screen: "title|what happens in it". Nobody made them.
        public static readonly string[] Films =
        {
            "The Long Way Down|a diver goes down a hole forever, and at the bottom is a kitchen, and someone is making tea, and says: there you are",
            "Lighthouse Keeper's Daughter|a girl waits at a lamp for a ship that never comes, and the film does not mind, and neither, in the end, does she",
            "Thirteen Fathoms|a submarine crew play cards for three hours, in real time, and nobody wins",
            "The Colony|people who look very like the people watching build a house, and fall out, and make up, and it is hard to watch and you cannot look away",
            "Whale Song|the whole film is the sea, from underneath, and a sound, and it is the best film anyone has ever seen",
            "A Matinee for One|an empty cinema shows a film to one fish, and the fish cries",
            "Here Be Dragons|a map comes to life and the dragons at its edges turn out to be shy",
            "The Last Train|a train goes through a dark country with its windows lit and nobody gets off; there is a seat on it with your name",
            "Upstairs|people walk about on a ceiling, and look down, and wave",
            "The Drowning of the Town|a town goes under the sea one street at a time, the band playing in the square to the last",
            "Cartoon: Popcorn Pete|an earwig steals popcorn from under the seats, and is chased, and gets away, and the audience cheers",
            "Interval|it is just the word INTERVAL for ninety minutes, and somehow it is gripping",
            "The Mermaid Who Was Not|a woman with a fish's tail insists she is a fish with a woman's top half, and wins the argument",
            "Newsreel, Year Unknown|a parade in a city that does not exist, for a victory in a war nobody fought, and everyone is so happy",
            "Coming Soon|every trailer for every film that was never made, one after another, each better than the last",
            "The End|the end of a film; just the ending, the music swelling, the couple turning, the words THE END, again and again, gently, for ever",
        };

        public static string Title(int i) { string s = Films[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Plot(int i) { string s = Films[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The reel millipede the reel order needs is on the layer every dive (the user, 12 Dec: "there's still no reel
        // millipede on the cinema layer"): if none is alive at the first look, two come out from under the seats.
        static readonly HashSet<int> reelEnsured = new HashSet<int>();
        static void EnsureReel(Map map, List<Thing> seats)
        {
            if (reelEnsured.Contains(map.uniqueID)) return;
            reelEnsured.Add(map.uniqueID);
            try
            {
                if (PitLido.Alive(map, ReelDef).Count > 0) return;
                ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(ReelDef);
                FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
                if (info == null || info.kind == null) return;
                for (int n = 0, tries = 0; n < 2 && tries < 60; tries++)
                {
                    IntVec3 c = seats.RandomElement().Position + GenRadial.RadialPattern[Rand.Range(1, GenRadial.NumCellsInRadius(4f))];
                    if (!c.InBounds(map) || !c.Standable(map) || c.GetFirstPawn(map) != null) continue;
                    Pawn r = PawnGenerator.GeneratePawn(info.kind, null);
                    if (r == null) return;
                    int grade = FishGrade.RollGrade();
                    FishGrade.Give(r, grade, FishGrade.RollLook(grade));
                    GenSpawn.Spawn(r, c, map, Rot4.Random);
                    n++;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cinema's reel millipede: " + e.Message, 0x5EE1A11); }
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SeatsDef);
            if (def == null) return;
            List<Thing> seats = map.listerThings.ThingsOfDef(def);
            if (seats.Count == 0) return;
            EnsureReel(map, seats);
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.theEnd && fin.filmsSeen.Count >= Films.Length) { Finale(map, fin); return; }
            Usherettes(map, mem);
            Interval_(map, mem);
            ChangeTheReel(map, mem);
            LateShow(map, mem, seats);
            LargerThanLife(map, mem);
            Popcorn(map, mem, seats);
            Newsreel(map, mem);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.watched.Contains(p.thingIDNumber)) continue;
                Thing s = Near(seats, p.Position, Reach);
                if (s == null) { mem.seatNear.Remove(p.thingIDNumber); continue; }
                // the screening rooms (PitCinemaScreens.cs): the film on this room's own screen; static, nothing to watch
                Building_PitCinemaScreen scr = ScreenFor(s.Position, map);
                int f;
                if (scr != null)
                {
                    if (scr.Static) { mem.seatNear.Remove(p.thingIDNumber); if (Rand.Chance(0.3f)) MoteMaker.ThrowText(s.DrawPos, map, "*static*", 2.5f); continue; }
                    f = scr.film;
                }
                else { if (mem.film < 0) mem.film = Pick(); f = mem.film; }
                int n;
                mem.seatNear.TryGetValue(p.thingIDNumber, out n);
                mem.seatNear[p.thingIDNumber] = ++n;
                if (n < SeatLooks) { MoteMaker.ThrowText(s.DrawPos, map, "*" + Title(f) + "*", 3f); continue; }
                mem.seatNear.Remove(p.thingIDNumber);
                mem.watched.Add(p.thingIDNumber);
                Watch(p, map, f);
            }
        }

        // ---------------------------------------------------------------- the film nobody made (round 810)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Films.Length; i++) if (log == null || !log.filmsSeen.Contains(Title(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Films.Length);
        }

        static void Watch(Pawn p, Map map, int f)
        {
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.filmsSeen.Contains(Title(f));
            if (isNew) log.filmsSeen.Add(Title(f));
            if (p.needs != null && p.needs.joy != null)
            {
                JoyKindDef jk = DefDatabase<JoyKindDef>.GetNamedSilentFail("Television");
                p.needs.joy.GainJoy(FilmJoy, jk ?? JoyKindDefOf.Meditative);
            }
            PitThoughts.Give(p, "OS_PitThought_FilmNobodyMade");
            MoteMaker.ThrowText(p.DrawPos, map, "*watches*", 3f);
            Messages.Message(p.LabelShort + " sat down in a soft wet velvet seat in the drowned cinema, and the screen flickered, and the film began: \"" + Title(f) + "\". Nobody made it. In it, " + Plot(f) + "." + (isNew ? " (" + log.filmsSeen.Count + " of " + Films.Length + " films seen.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the newsreel (round 817)
        static void Newsreel(Map map, PitMapMemory mem)
        {
            if (mem.newsreel || !PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, NewsreelDef);
            if (squids.Count == 0) return;
            List<Pawn> divers = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            Pawn who = null, sq = null;
            foreach (Pawn p in divers)
            {
                if (p.Downed) continue;
                for (int i = 0; i < squids.Count; i++) if (squids[i].Position.InHorDistOf(p.Position, NewsReach)) { sq = squids[i]; break; }
                if (sq != null) { who = p; break; }
            }
            if (who == null) return;
            mem.newsreel = true;
            List<string> heads = Headlines(map);
            heads.Shuffle();
            var shown = new List<string>();
            for (int i = 0; i < NewsItems && i < heads.Count; i++) shown.Add(heads[i]);
            foreach (Pawn p in divers) PitThoughts.Give(p, "OS_PitThought_Newsreel");
            MoteMaker.ThrowText(sq.DrawPos, map, "*NEWS*", 4f);
            Messages.Message("A newsreel parrot perched in front of the drowned cinema's screen, grey as an old film, and the screen went grey and jumped, and the parrot did the brass fanfare itself, and read the news in a clipped bright newsreel voice. It was our news. " + string.Join(" ", shown.ToArray()), new LookTargets(who), MessageTypeDefOf.PositiveEvent, false);
        }

        static List<string> Headlines(Map here)
        {
            var h = new List<string>();
            Map home = null;
            try { home = Find.AnyPlayerHomeMap; } catch { }
            List<Pawn> folk = new List<Pawn>();
            if (home != null) folk.AddRange(home.mapPawns.FreeColonistsSpawned);
            folk.AddRange(here.mapPawns.FreeColonistsSpawned);
            h.Add("COLONY STILL STANDING, DAY " + GenDate.DaysPassed + "!");
            if (folk.Count > 0) h.Add("A COLONY OF " + folk.Count + ", AND NOT ONE OF THEM WHERE THEY OUGHT TO BE!");
            Pawn best = null; SkillRecord bestSk = null;
            foreach (Pawn p in folk)
            {
                if (p.skills == null) continue;
                foreach (SkillRecord sk in p.skills.skills)
                    if (!sk.TotallyDisabled && (bestSk == null || sk.Level > bestSk.Level)) { best = p; bestSk = sk; }
            }
            if (best != null) h.Add(best.LabelShort.ToUpper() + ": FINEST " + bestSk.def.label.ToUpper() + " HAND ON THE RIM, SAY EXPERTS!");
            Pawn oldest = null;
            foreach (Pawn p in folk) if (p.ageTracker != null && (oldest == null || p.ageTracker.AgeBiologicalYears > oldest.ageTracker.AgeBiologicalYears)) oldest = p;
            if (oldest != null) h.Add(oldest.LabelShort.ToUpper() + ", " + oldest.ageTracker.AgeBiologicalYears + ", \"NOT DONE YET\"!");
            if (home != null)
            {
                try { h.Add("COLONY WORTH " + ((int)home.wealthWatcher.WealthTotal) + " SILVER! WHERE DOES IT ALL GO?"); } catch { }
            }
            PitLog log = PitLog.Get;
            if (log != null)
            {
                h.Add("DIVERS SEE " + log.seen.Count + " KINDS OF CREATURE IN THE PIT! " + (log.seen.Count > 100 ? "SCIENTISTS BAFFLED!" : "MORE TO COME!"));
                h.Add(log.filmsSeen.Count + " FILMS SEEN THAT NOBODY MADE! CRITICS: \"WHO?\"");
            }
            int dead = 0;
            try { foreach (Pawn p in Find.WorldPawns.AllPawnsDead) if (p.Faction == Faction.OfPlayer) dead++; } catch { }
            if (dead > 0) h.Add("AND WE REMEMBER " + dead + " WHO ARE NOT WITH US. A MINUTE'S QUIET.");
            return h;
        }

        // ---------------------------------------------------------------- popcorn (round 816)
        static void Popcorn(Map map, PitMapMemory mem, List<Thing> seats)
        {
            List<Pawn> crabs = PitLido.Alive(map, PopcornCrabDef);
            if (crabs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.popcorn.Contains(p.thingIDNumber) || Near(seats, p.Position, Reach) == null) continue;
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, PopcornReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.popcorn.Add(p.thingIDNumber);
                if (Rand.Chance(PinchChance))
                {
                    try { p.TakeDamage(new DamageInfo(DamageDefOf.Scratch, 1f, 0f, -1f, c)); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] popcorn: " + e, 81224171); } catch { } }
                    PitThoughts.Give(p, "OS_PitThought_Popcorn", 1);
                    MoteMaker.ThrowText(c.DrawPos, map, "*snip*", 4f);
                    Messages.Message(p.LabelShort + " reached down into the dark beside their seat in the drowned cinema for a bit of dropped popcorn, and picked up a pale, puffed, buttery piece of it, and the piece of it pinched them. It was a popcorn earwig. It went off under the seats, offended.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PopcornDef);
                if (td != null)
                {
                    Thing t = ThingMaker.MakeThing(td);
                    t.stackCount = PopcornHandful;
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                PitThoughts.Give(p, "OS_PitThought_Popcorn", 0);
                MoteMaker.ThrowText(p.DrawPos, map, "*crunch*", 3f);
                Messages.Message(p.LabelShort + " reached down into the dark beside their seat in the drowned cinema and found a box of popcorn, still full, still warm, which is impossible. Something pale under the seat in front watched them take it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- larger than life (round 815)
        static void LargerThanLife(Map map, PitMapMemory mem)
        {
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            if (whales.Count == 0) return;
            PitLog log = PitLog.Get;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.whaleWatched.Contains(p.thingIDNumber)) continue;
                Pawn w = null;
                for (int i = 0; i < whales.Count; i++)
                    if (whales[i].Position.InHorDistOf(p.Position, WhaleReach) && GenSight.LineOfSight(p.Position, whales[i].Position, map)) { w = whales[i]; break; }
                if (w == null) continue;
                mem.whaleWatched.Add(p.thingIDNumber);
                var order = new List<int>();
                var seen = new List<int>();
                for (int i = 0; i < Films.Length; i++) { if (log == null || !log.filmsSeen.Contains(Title(i))) order.Add(i); else seen.Add(i); }
                order.Shuffle(); seen.Shuffle();
                order.AddRange(seen);
                var titles = new List<string>();
                int fresh = 0;
                for (int k = 0; k < WhaleFilms && k < order.Count; k++)
                {
                    string t = Title(order[k]);
                    titles.Add("\"" + t + "\"");
                    if (log != null && !log.filmsSeen.Contains(t)) { log.filmsSeen.Add(t); fresh++; }
                }
                if (p.needs != null && p.needs.joy != null)
                {
                    JoyKindDef jk = DefDatabase<JoyKindDef>.GetNamedSilentFail("Television");
                    p.needs.joy.GainJoy(FilmJoy * 1.5f, jk ?? JoyKindDefOf.Meditative);
                }
                PitThoughts.Give(p, "OS_PitThought_LargerThanLife");
                MoteMaker.ThrowText(w.DrawPos, map, "*flicker*", 4f);
                Messages.Message("The silver screen gorilla sat in the dark of the drowned cinema in front of " + p.LabelShort + " and turned its back to them, slowly, and the projector's beam fell on its great silver back, and the films played on it, larger than life, one after another: " + string.Join(", ", titles.ToArray()) + ". Nobody made any of them." + (fresh > 0 && log != null ? " (" + log.filmsSeen.Count + " of " + Films.Length + " films seen.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the late show (round 814)
        static void LateShow(Map map, PitMapMemory mem, List<Thing> seats)
        {
            if (mem.lateShow || GenLocalDate.HourOfDay(map) != LateShowHour) return;
            List<Pawn> divers = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            if (divers.Count == 0) return;
            mem.lateShow = true;
            mem.lateShowUntil = Find.TickManager.TicksGame + LateShowTicks;
            int old = mem.film;
            int f = Pick();
            for (int k = 0; k < 8 && f == old; k++) f = Pick();
            if (f == old) f = (old + 1) % Films.Length;
            mem.film = f;
            Thread(map, f, divers[0]);
            mem.watched.Clear();
            mem.seatNear.Clear();
            int seated = 0;
            foreach (Pawn p in divers)
            {
                if (p.Downed || Near(seats, p.Position, Reach) == null) continue;
                seated++;
                PitThoughts.Give(p, "OS_PitThought_LateShow");
            }
            PitLog log = PitLog.Get;
            bool sharks = (log == null || !log.theEnd) && PitLido.Alive(map, SharkDef).Count > 0;   // after the end nothing hunts (round 1565)
            Messages.Message("Eleven o'clock. The lights in the drowned cinema went down to nothing, and the screen flickered, and the late show began: \"" + Title(f) + "\". Anyone may sit and watch it." + (sharks ? " Something long and pale has started down the aisles. The late show tarpon leaves alone anyone in their seat. Anyone out of their seat, it takes." : "") + (seated > 0 ? " (" + seated + " in their seats already.)" : ""), new LookTargets(divers[0]), sharks ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.NeutralEvent, false);
        }

        public static bool LateShowOn(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.lateShow && Find.TickManager.TicksGame < mem.lateShowUntil;
        }

        public static bool InTheirSeat(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || f.Fish == null || f.Fish.defName != SharkDef || !LateShowOn(map)) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SeatsDef);
            if (def == null || Near(map.listerThings.ThingsOfDef(def), d.Position, Reach) == null) return false;
            if (Rand.Chance(0.1f)) MoteMaker.ThrowText(f.DrawPos, map, "*passes by*", 2f);
            return true;
        }

        // ---------------------------------------------------------------- the projection room (round 813)
        static void ChangeTheReel(Map map, PitMapMemory mem)
        {
            if (mem.reelChanged) return;
            List<Pawn> snails = PitLido.Alive(map, ReelDef);
            if (snails.Count == 0) return;
            PitLog log = PitLog.Get;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, ReelReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.reelChanged = true;
                int old = mem.film;
                int f;
                bool asked = mem.reelWanted >= 0 && mem.reelWanted < Films.Length && mem.reelWanted != old;      // chosen at the seats (round 1497)
                bool again = asked && log != null && log.filmsSeen.Contains(Title(mem.reelWanted));
                if (asked) f = mem.reelWanted;
                else
                {
                    f = Pick();
                    for (int k = 0; k < 8 && f == old; k++) f = Pick();
                    if (f == old) f = (old + 1) % Films.Length;
                }
                mem.reelWanted = -1;
                mem.film = f;
                Thread(map, f, p);
                mem.watched.Clear();
                mem.seatNear.Clear();
                PitThoughts.Give(p, "OS_PitThought_ChangedTheReel");
                bool kept = GiveReel(p, map);
                if (p.skills != null) p.skills.Learn(SkillDefOf.Crafting, ReelXp, false);
                MoteMaker.ThrowText(s.DrawPos, map, "*click, whirr*", 4f);
                Messages.Message(p.LabelShort + " followed a reel millipede up a wet iron ladder into the drowned cinema's projection room, where the projector was still running, clicking, its beam full of drifting specks. The millipede wound itself up beside it, like a reel. " + p.LabelShort + " took the old reel off" + (old >= 0 ? " (\"" + Title(old) + "\")" : "") + " and " + (asked ? "went along the shelf, tin by tin, reading the labels, until they found the one the colony had asked for" + (again ? ", an old favourite" : "") : "threaded on a new one from the shelf") + ", and the beam flickered, and " + (asked ? "the film began" : "a new film began") + " down there on the screen: \"" + Title(f) + "\". Anyone may sit and watch again." + (kept ? " " + p.LabelShort + " kept the old reel." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the end (round 819)
        static void Finale(Map map, PitLog log)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            log.theEnd = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            var cast = new List<string>();
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
            {
                cast.Add(c.LabelShort + " as " + (c.story != null && c.story.TitleShort != null ? c.story.TitleShort.ToLower() : "themselves"));
                PitThoughts.Give(c, "OS_PitThought_TheEnd", c.Map == map ? 1 : 0);
            }
            int dead = 0;
            try { foreach (Pawn p in Find.WorldPawns.AllPawnsDead) if (p.Faction == Faction.OfPlayer) dead++; } catch { }
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(ProjectorDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(SeatsDef);
            if (sd != null) foreach (Thing s in map.listerThings.ThingsOfDef(sd)) MoteMaker.ThrowText(s.DrawPos, map, "*THE END*", 6f);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The End", "Every film the drowned cinema had to show, " + col + " has seen now, all sixteen of the films nobody made. And then the projector, up in the dark of the projection room, with nobody at it, threaded one more.\n\nThe seventeenth film played to an empty cinema, every seat folded up, the usherettes standing at the ends of the rows with their torches down. It was about " + col + ". It was about the place you built and the people in it, and how you came here, and the water, and the pit, and going down. It was quite good. Some of it was very sad. Nobody made it.\n\nThe cast, in order of appearance: " + string.Join(", ", cast.ToArray()) + "." + (dead > 0 ? " And " + dead + " more, at the end, who were in it once." : "") + "\n\nThen the words THE END, and the lights came up, gold and dim, for good.\n\n" + by.LabelShort + " was given the projector on the way out. At home, of an evening, it plays a film nobody made to whoever is in its room, and the more reels of film the colony has brought home, the better the evening.\n\nThe pictures are over. Nothing in the drowned cinema will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool TheEnd(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.theEnd;
        }

        // ---------------------------------------------------------------- a reel to take home (round 818)
        static bool GiveReel(Pawn p, Map map)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(FilmReelDef);
            if (td == null) return false;
            Thing t = ThingMaker.MakeThing(td);
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            PitLog log = PitLog.Get;
            if (log != null) log.reelsTaken++;
            return true;
        }

        public static void SnailReel(Pawn snail, List<Thing> made)
        {
            if (made == null || !Rand.Chance(SnailReelOdds)) return;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(FilmReelDef);
            if (td == null) return;
            made.Add(ThingMaker.MakeThing(td));
            PitLog log = PitLog.Get;
            if (log != null) log.reelsTaken++;
            Messages.Message("Wound tight in the coil of the reel millipede, as if it had been keeping it, was a reel of film. Held up to the light, the frames are of a film nobody made.", MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the interval (round 812)
        static void Interval_(Map map, PitMapMemory mem)
        {
            if (mem.interval || GenLocalDate.HourOfDay(map) != IntervalHour) return;
            List<Pawn> divers = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            if (divers.Count == 0) return;
            mem.interval = true;
            mem.intervalUntil = Find.TickManager.TicksGame + IntervalTicks;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            bool ices = PitLido.Alive(map, IcesDef).Count > 0;
            ThingDef td = ices ? DefDatabase<ThingDef>.GetNamedSilentFail(TubDef) : null;
            foreach (Pawn p in divers)
            {
                PitThoughts.Give(p, "OS_PitThought_Interval");
                MoteMaker.ThrowText(p.DrawPos, map, ices ? "*an ice*" : "*INTERVAL*", 3f);
                if (td == null) continue;
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            Messages.Message("The film stopped. The word INTERVAL came up on the screen, and the lights came up in the drowned cinema, dim and gold, and everything in the place stopped what it was doing and sat, waiting, as you do at the interval." + (ices ? " Down the aisles came the ices cone worms, in a tray-shaped crowd, and every diver found a little tub of ices in their hand, with a wooden spoon." : "") + " For half an hour, nothing in here will hunt anybody.", new LookTargets(divers[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Interval(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.interval && Find.TickManager.TicksGame < mem.intervalUntil;
        }

        // ---------------------------------------------------------------- the usherette's torch (round 811)
        static void Usherettes(Map map, PitMapMemory mem)
        {
            List<Pawn> ush = PitLido.Alive(map, UsheretteDef);
            if (ush.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.shownToSeat.Contains(p.thingIDNumber)) continue;
                Pawn u = null;
                for (int i = 0; i < ush.Count; i++) if (ush[i].Position.InHorDistOf(p.Position, UsherReach)) { u = ush[i]; break; }
                if (u == null) continue;
                mem.shownToSeat.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_ShownToSeat");
                bool stub = GiveStub(p, map);
                MoteMaker.ThrowText(u.DrawPos, map, "*this way, please*", 4f);
                Messages.Message("An usherette lanternfly in the drowned cinema came up the aisle to " + p.LabelShort + " and looked at them, and turned, and went ahead of them down the dark aisle, slowly, lighting the way with the lamp on the end of its snout, and stopped at a row of seats, and waited. " + p.LabelShort + " has been shown to a seat. While they are in it, nothing in here will touch them." + (stub ? " On the way it took their ticket, which they had not known they had, tore it neatly in half, and gave them back the stub: ADMIT ONE." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the ticket stub (round 1565)
        static bool GiveStub(Pawn p, Map map)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(StubDef);
            if (td == null) return false;
            Thing t = ThingMaker.MakeThing(td);
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            return true;
        }

        public static bool Seated(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || !mem.shownToSeat.Contains(d.thingIDNumber)) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SeatsDef);
            if (def == null) return false;
            Thing s = Near(map.listerThings.ThingsOfDef(def), d.Position, Reach);
            if (s == null) return false;
            if (Rand.Chance(0.1f)) MoteMaker.ThrowText(d.DrawPos, map, "*shh*", 2f);
            return true;
        }

        // ---------------------------------------------------------------- the screening rooms (PitCinemaScreens.cs)
        // The screen in front of this cell: the screening room's own, on its north wall a few rows up and not further
        // across than the room is wide (PitLayouts.Auditorium), else the nearest within ScreenReach; null on a layer
        // without screens (an old save's cinema). The rooms' doorways are open, so the game's rooms do not tell them apart.
        public const float ScreenReach = 16f;
        // every screen on the map: the screening rooms' and the great hall's
        static List<Thing> Screens(Map map)
        {
            List<Thing> all = new List<Thing>();
            if (map == null) return all;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(Building_PitCinemaScreen.Def), grand = DefDatabase<ThingDef>.GetNamedSilentFail(Building_PitCinemaScreen.GrandDef);
            if (grand != null) all.AddRange(map.listerThings.ThingsOfDef(grand));
            if (def != null) all.AddRange(map.listerThings.ThingsOfDef(def));
            return all;
        }

        public static Building_PitCinemaScreen ScreenFor(IntVec3 at, Map map)
        {
            if (map == null) return null;
            List<Thing> all = Screens(map);
            if (all.Count == 0) return null;
            Building_PitCinemaScreen best = null, ahead = null; float bestD = ScreenReach * ScreenReach, aheadD = float.MaxValue;
            for (int i = 0; i < all.Count; i++)
            {
                Building_PitCinemaScreen s = all[i] as Building_PitCinemaScreen;
                if (s == null) continue;
                int dx = Math.Abs(s.Position.x - at.x), dz = s.Position.z - at.z;
                float d = s.Position.DistanceToSquared(at);
                bool grand = s.Grand;       // the great hall's screen: its rows go further back and further across
                if (dz >= 0 && dz <= (grand ? 45 : 12) && dx <= (grand ? 32 : 7) && d < aheadD) { aheadD = d; ahead = s; }
                if (d < bestD) { bestD = d; best = s; }
            }
            return ahead ?? best;
        }

        // a new reel goes up on the great hall's screen (the projector at the back is threaded with it); on a layer
        // without one, on a screen of static if there is one (the nearest to whoever threaded it), and its room lights
        static void Thread(Map map, int f, Pawn by)
        {
            try
            {
                List<Thing> all = Screens(map);
                if (all.Count == 0) return;
                Building_PitCinemaScreen pick = null; float bestD = float.MaxValue;
                foreach (Thing t in all) { Building_PitCinemaScreen g = t as Building_PitCinemaScreen; if (g != null && g.Grand) { pick = g; break; } }
                if (pick == null) foreach (Thing t in all)
                {
                    Building_PitCinemaScreen s = t as Building_PitCinemaScreen;
                    if (s == null || !s.Static) continue;
                    float d = by != null ? s.Position.DistanceToSquared(by.Position) : 0f;
                    if (d < bestD) { bestD = d; pick = s; }
                }
                if (pick == null && by != null) pick = ScreenFor(by.Position, map);
                if (pick == null) return;
                pick.Show(f);
                MoteMaker.ThrowText(pick.DrawPos, map, "*" + Title(f) + "*", new Color(0.95f, 0.93f, 0.85f), 4f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] threading a reel onto a drowned cinema screen: " + e, 81240133); }
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // CHOOSING THE REEL (round 1497): a row of the drowned cinema's seats says what is on the screen, and its button
    // asks for a film on the next reel (PitMapMemory.reelWanted): the next diver who follows a reel millipede up to the
    // projection room this dive (ChangeTheReel) threads that one, not one off the shelf at random.
    public class CompProperties_PitCinemaScreen : CompProperties
    {
        public CompProperties_PitCinemaScreen() { compClass = typeof(CompPitCinemaScreen); }
    }

    public class CompPitCinemaScreen : ThingComp
    {
        static Texture2D icon;

        PitMapMemory Mem()
        {
            if (!parent.Spawned) return null;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != parent.Map || cd.biome != PitCinema.Key) return null;
            return PitMapMemory.Of(parent.Map);
        }

        public override string CompInspectStringExtra()
        {
            try
            {
                PitMapMemory mem = Mem();
                if (mem == null) return null;
                PitLog log = PitLog.Get;
                Building_PitCinemaScreen scr = PitCinema.ScreenFor(parent.Position, parent.Map);
                string s = scr != null ? (scr.Static ? "On this room's screen: nothing but static" : "On this room's screen: \"" + PitCinema.Title(scr.film) + "\"")
                    : mem.film >= 0 && mem.film < PitCinema.Films.Length ? "On the screen: \"" + PitCinema.Title(mem.film) + "\"" : "On the screen: a flicker, waiting for somebody to sit down";
                if (mem.reelWanted >= 0 && mem.reelWanted < PitCinema.Films.Length) s += "\nAsked for on the next reel: \"" + PitCinema.Title(mem.reelWanted) + "\"";
                s += "\nFilms seen: " + (log != null ? log.filmsSeen.Count : 0) + " of " + PitCinema.Films.Length;
                return s;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the drowned cinema's screen: " + e, 81237270); return null; }
        }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            PitMapMemory mem = Mem();
            if (mem == null) yield break;
            if (icon == null) icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitFilmReel", false) ?? BaseContent.BadTex;
            Map map = parent.Map;
            var cmd = new Command_Action
            {
                defaultLabel = "Choose the next reel",
                defaultDesc = "Ask for a film on the next reel. Whoever follows a reel millipede up to the projection room this dive will thread the one asked for, and everyone may sit and watch again. The reel is changed once a dive.",
                icon = icon,
                action = delegate
                {
                    try { Find.WindowStack.Add(new FloatMenu(Options(map))); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] choosing the next reel: " + e, 81237271); }
                }
            };
            if (mem.reelChanged) cmd.Disable("The reel has been changed once already this dive. The projection room is shut.");
            else if (PitLido.Alive(map, PitCinema.ReelDef).Count == 0) cmd.Disable("There is no reel millipede on this layer to show anybody up to the projection room.");
            yield return cmd;
        }

        static List<FloatMenuOption> Options(Map map)
        {
            var opts = new List<FloatMenuOption>();
            PitLog log = PitLog.Get;
            for (int i = 0; i < PitCinema.Films.Length; i++)
            {
                int f = i;
                string t = PitCinema.Title(f);
                PitMapMemory now = PitMapMemory.Of(map);
                bool seen = log != null && log.filmsSeen.Contains(t);
                string label = "\"" + t + "\"" + (seen ? "" : " (not seen yet)");
                if (now != null && now.film == f) { opts.Add(new FloatMenuOption(label + " (on the screen now)", null)); continue; }
                if (now != null && now.reelWanted == f) label += " (asked for)";
                opts.Add(new FloatMenuOption(label, delegate
                {
                    PitMapMemory m = PitMapMemory.Of(map);
                    if (m == null) return;
                    m.reelWanted = f;
                    Messages.Message("The colony has asked for \"" + PitCinema.Title(f) + "\" on the next reel. Whoever follows a reel millipede up to the projection room will find it on the shelf.", MessageTypeDefOf.SilentInput, false);
                }));
            }
            return opts;
        }
    }

    // The projector from the drowned cinema at home (round 819): of an evening it plays a film nobody made in its room.
    public class Building_PitHomeProjector : Building
    {
        public const float ProjectorJoy = 0.02f, ReelJoy = 0.003f, ProjectorJoyMax = 0.05f;

        int Reels()
        {
            ThingDef rd = DefDatabase<ThingDef>.GetNamedSilentFail(PitCinema.FilmReelDef);
            if (rd == null) return 0;
            int n = 0;
            foreach (Thing t in Map.listerThings.ThingsOfDef(rd)) n += t.stackCount;
            return n;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int hour = GenLocalDate.HourOfDay(Map);
                if (hour < Building_PitHomeChandelier.EveningFrom || hour > Building_PitHomeChandelier.EveningTo) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                float joy = Math.Min(ProjectorJoyMax, ProjectorJoy + ReelJoy * Reels());
                JoyKindDef jk = DefDatabase<JoyKindDef>.GetNamedSilentFail("Television");
                bool anyone = false;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room || p.needs == null || p.needs.joy == null) continue;
                    p.needs.joy.GainJoy(joy, jk ?? JoyKindDefOf.Meditative);
                    anyone = true;
                }
                if (!anyone || !Rand.Chance(0.2f)) return;
                MoteMaker.ThrowText(DrawPos, Map, "*" + PitCinema.Title(Rand.Range(0, PitCinema.Films.Length)) + "*", 4f);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the projector from the drowned cinema: " + e, 81224172); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Films seen: " + (log != null ? log.filmsSeen.Count : 0) + " of " + PitCinema.Films.Length + ", and the one about us\nReels of film here: " + (Spawned ? Reels() : 0);
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // A cinema ticket stub at home (round 1565): turn it over, and the film is pencilled on the back.
    public class CompUseEffect_PitCinemaTicket : CompUseEffect
    {
        public const string ThoughtName = "OS_PitThought_CinemaTicket";
        public const float StubJoy = 0.12f;

        static bool RememberedToday(Pawn p)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(ThoughtName);
            return th != null && p.needs != null && p.needs.mood != null && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(th) != null;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (RememberedToday(p)) return "Has remembered the pictures already today.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                // a film the colony has seen; any film if it has seen none
                PitLog log = PitLog.Get;
                var seen = new List<int>();
                for (int i = 0; i < PitCinema.Films.Length; i++) if (log != null && log.filmsSeen.Contains(PitCinema.Title(i))) seen.Add(i);
                int f = seen.Count > 0 ? seen.RandomElement() : Rand.Range(0, PitCinema.Films.Length);
                if (usedBy.needs != null && usedBy.needs.joy != null)
                {
                    JoyKindDef jk = DefDatabase<JoyKindDef>.GetNamedSilentFail("Television");
                    usedBy.needs.joy.GainJoy(StubJoy, jk ?? JoyKindDefOf.Meditative);
                }
                PitThoughts.Give(usedBy, ThoughtName);
                if (usedBy.Spawned) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.Map, "*" + PitCinema.Title(f) + "*", 4f);
                Messages.Message(usedBy.LabelShort + " found a ticket stub from the drowned cinema in a pocket, soft as cloth, ADMIT ONE, and turned it over. On the back somebody had written in pencil the name of the film: \"" + PitCinema.Title(f) + "\". And they remembered it, all of it, sitting there: " + PitCinema.Plot(f) + ". They put the stub back where they keep it.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] a cinema ticket stub at home: " + e, 81237600); } catch { } }
        }
    }
}
