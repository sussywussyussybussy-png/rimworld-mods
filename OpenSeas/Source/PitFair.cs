// THE DROWNED FAIRGROUND (round 700), a stratum below the unbottom. A fairground sunk whole with the lights still on:
// a carousel of painted horses on twisted brass poles (OS_PitFeature_Galloper) that is the whole floor, turning so
// slowly it hardly moves, stalls with striped canopies, a big wheel turning in the current, and a steam organ playing
// three notes over and over. By day candyfloss coral drifts in pink clouds, hoopla penguins waddle about with their
// flippers out, and dodgem porcupinefish bump into everything; at night ghost-train olms come out of the dark into a
// diver's face, mirror sea moths hang everywhere showing the divers themselves, and the barker cormorant (it hunts
// divers) circles the stalls. Very rarely, the calliope iguana, whose snort plays the organ.
//  - THE CAROUSEL (round 700). A diver who stays by a carousel horse (within Reach) Looks looks running, by day, rides
//    it: joy (Ride), "rode the drowned carousel" (+4, stacking to three at half), one ride per horse a dive (ridden).
//    At night the horses go round on their own, empty, and nobody can get on (toldFair, once a dive).
//  - HOOPLA (round 701). By day a diver within RingReach of a living hoopla penguin throws rings at it, a ring a look
//    (Hoopla); each lands with chance RingLands, and at most Throws a go. A ring over the penguin wins the fairground's
//    prize, a goldfish in a bag (OS_PitGoldfish), once a dive each (hooplaWon); the goldfish keeps the day it was won
//    (CompPitGoldfish) and goes on going round its bag at home.
//  - CANDYFLOSS FOR AFTERS (round 702, Afters, from SushiBar's review). Candyfloss coral stocked within the bar's
//    reach is served for afters, spun up on a stick (+0.15); and a goldfish in a bag on the counter, going round,
//    is something to look at while waiting (+0.05).
//  - THE CALLIOPE IGUANA ALIVE (round 703, Calliope). While it is on the layer its breath plays the steam organ
//    properly, whole tunes: the carousel turns for riders at night as well as by day, and a ride needs only one look;
//    the barker cormorants stop circling to listen (stunned Listen ticks each look); and a few times a dive (TuneChance a
//    look, Tunes at most) a whole tune comes out, and every colonist on the layer gets TuneJoy. A letter the first time.
//  - THE STEAM ORGAN (round 704). The calliope iguana butchered gives up its nose-pipe, a brass-ringed pipe that plays
//    one note when breathed through (OS_PitCalliopePipe); at home it makes a steam organ (OS_PitSteamOrgan, gated
//    behind the pit bar like the other pit furniture). From six to nine in the evening the organ plays the fairground's
//    tunes, and every colonist awake within Earshot gets "the steam organ's playing" (+3) and a little joy each hour.
//  - NIGHT AT THE FAIR (round 705, Ghosts, Mirrors). A ghost-train olm coming within Boo of a diver at night makes
//    them jump ("jumped out of my skin", -1, once a dive each); a diver who follows one (within Follow) GhostLooks
//    looks running has ridden the ghost train ("rode the ghost train", +4, once a dive). A diver at night among
//    MirrorCount or more mirror sea moths (within MirrorReach) is in the hall of mirrors, once a dive: seven times in ten
//    they laugh at themselves stretched and squashed (+2); otherwise one of the reflections is not them (-2).
//    Round 1432 (Carried): the ride really goes round. The rider comes out at the far side of the layer (a standable
//    cell CarryMin to CarryMax away, with the olm that led them), and one time in BesideOdds a seat beside them was
//    taken all the way round, by one of the colony's dead ("someone rode beside me", +2).
//  - THE GOLDFISH GROWS (round 706). A goldfish won at hoopla has a name (Names) from the day it is won. After
//    Outgrow days it has outgrown its bag, and somebody puts it in a bowl: it becomes a goldfish bowl
//    (OS_PitGoldfishBowl, minified where it was), named and remembering who won it, Beauty 15, blowing bubbles.
//  - THE DODGEMS (round 707, Dodgems). By day a dodgem porcupinefish within BumpReach of a diver bumps them, one time in
//    BumpOdds a look: they are knocked a cell sideways ("*bonk!*", BumpJoy), and the first bump of a dive gives
//    "bumped by a dodgem porcupinefish" (+2). And a dodgem porcupinefish within BumpReach of a barker cormorant bumps it too, knocking it
//    still (SharkBonk ticks): the dodgem porcupinefish keep the sharks off the divers, mostly by accident.
//  - TICKETS (round 708, Ticket). Every go at the fair pays out a ticket (OS_PitFairTicket, dropped at the diver's
//    feet): a carousel ride, a hoopla win, the ghost train, the hall of mirrors, a first bump on the dodgems. At home,
//    PrizeCost tickets are cashed in at once for a prize off the drowned fair's top shelf (CompUseEffect_PitTickets):
//    a goldfish in a bag, a drowned stamp, chocolate, beer, or candyfloss coral.
//    Round 1430: every ticket cashed is counted (PitLog.ticketsCashed); the prize that makes a hundred is the top
//    shelf's, once ever: a second carousel horse, boxed, and a letter.
//  - THE BIG WHEEL (round 709), the finale. Once ever, when the colony has had a go at all five things (PitLog.fairGone),
//    the big wheel stops for the last diver: "we did the whole fair" (+5) for everyone, a letter, and a carousel horse
//    to take home (OS_PitCarouselHorse), which turns beside a playing steam organ and doubles its listeners' joy.
//  - TEST YOUR STRENGTH (round 1507, StrikerUp, Strongman). A strongman's bell (OS_PitFeature_HighStriker) is put up near a
//    carousel horse each dive. By day a diver within Reach has one go a dive: Melee times Manipulation plus luck; enough
//    rings the bell ("rang the strongman's bell", +4, joy, three tickets); the lowest, WEAKLING, gives "only got to
//    WEAKLING" (-1). Its ticket is not one of the big wheel's five goes (Ticket ignores goes outside Goes).
//  - THE COCONUT SHY (round 1569, ShyUp, Shy). A coconut shy (OS_PitFeature_CoconutShy) is put up on the boardwalk each
//    dive, like the strongman's bell. By day a diver within Reach has one go a dive (shied): Balls balls, each hitting on
//    Aim (Shooting and sight). Every coconut knocked off its cup is theirs, a barnacle coconut (OS_PitBarnacleCoconut, a
//    sweet food with a little joy at home), with a ticket (not one of the big wheel's five) and "knocked a coconut off"
//    (+3), or "three coconuts, three balls" (+5). A ball that misses while a barker cormorant is within ShyBarker of the
//    stall may go on and hit it instead, and it hangs there stunned (ShyStun ticks), once a go.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitFair
    {
        public const string Key = "Fair", HorseDef = "OS_PitFeature_Galloper", WhaleDef = "Fish_Pit_CalliopeWhale";
        public const string PipeDef = "OS_PitCalliopePipe", OrganDef = "OS_PitSteamOrgan";
        public const float Reach = 1.9f, Ride = 0.25f;
        public const int Looks = 3;

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            try { WheelView(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the view from the big wheel: " + e, 81237077); }
            try { StrikerUp(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] putting up the strongman's bell: " + e, 81237311); }
            try { ShyUp(map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] putting up the coconut shy: " + e, 81237620); }
            // CLOSED FOR WINTER (round 1342): in the cesspit's winter, unless the calliope iguana is there to play, the
            // fairground is shut: no carousel, no hoopla, no dodgems, no hall of mirrors; the horses stand still and
            // the stalls have their shutters down. Only the ghost train runs, at night. A message once a dive.
            if (PitBiomes.SeasonNow() == 3 && Whale(map) == null)
            {
                if (!mem.toldFairWinter)
                {
                    mem.toldFairWinter = true;
                    Messages.Message("The drowned fairground is closed for the winter: the lights along the stalls are out, the shutters are down, the carousel horses stand still on their poles with frost-white silt on their saddles, and the organ is silent. Only the ghost train runs, at night, round and round in the dark with nobody in it.", MessageTypeDefOf.NeutralEvent, false);
                }
                if (PitBiomes.NightNow())
                {
                    try { Ghosts(map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] night at the drowned fairground: " + e, 81224094); }
                }
                return;
            }
            if (!PitBiomes.NightNow())
            {
                try { Hoopla(map, mem); Dodgems(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] hoopla at the drowned fairground: " + e, 81224090); }
                try { Strongman(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the strongman's bell: " + e, 81237312); }
                try { Shy(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the coconut shy: " + e, 81237621); }
            }
            if (PitBiomes.NightNow())
            {
                try { Ghosts(map, mem); Mirrors(map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] night at the drowned fairground: " + e, 81224094); }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HorseDef);
            if (def == null) return;
            List<Thing> horses = map.listerThings.ThingsOfDef(def);
            if (horses.Count == 0) return;
            bool night = PitBiomes.NightNow();
            FishPawn whale = Whale(map);
            if (whale != null)
            {
                try { Calliope(map, mem, whale); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the calliope iguana: " + e, 81224092); }
                night = false;                                  // the organ plays: the horses take riders, night or day
            }
            int looks = whale != null ? 1 : Looks;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing horse = null;
                for (int i = 0; i < horses.Count; i++)
                    if (horses[i].Position.InHorDistOf(p.Position, Reach) && !mem.ridden.Contains(horses[i].thingIDNumber)) { horse = horses[i]; break; }
                if (horse == null) { mem.riding.Remove(p.thingIDNumber); continue; }
                if (night)
                {
                    if (!mem.toldFair)
                    {
                        mem.toldFair = true;
                        Messages.Message(p.LabelShort + " has reached for a carousel horse in the drowned fairground, and it has moved away: at night the horses go round on their own, up and down, empty, faster than by day, to the organ's three notes. Nobody can get on. By day they could be ridden.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                int n;
                mem.riding.TryGetValue(p.thingIDNumber, out n);
                mem.riding[p.thingIDNumber] = ++n;
                if (n < looks) { MoteMaker.ThrowText(horse.DrawPos, map, "*climbing on*", 2f); continue; }
                mem.riding.Remove(p.thingIDNumber);
                mem.ridden.Add(horse.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + Ride);
                PitThoughts.Give(p, "OS_PitThought_Carousel");
                Ticket(p, "carousel");
                MoteMaker.ThrowText(horse.DrawPos, map, "*round and round*", 3f);
                Messages.Message(p.LabelShort + " has climbed onto a painted horse in the drowned fairground and ridden it, round and up and down, holding the brass pole, to the steam organ's three notes.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public const string BarkerDef = "Fish_Pit_BarkerShark";
        public const int Listen = 400, Tunes = 3;
        public const float TuneChance = 0.08f, TuneJoy = 0.12f;
        static readonly string[] TuneNames = { "the one about the girl at the seaside", "a waltz nobody can remember the name of", "the galop the carousels always play", "the march the band plays when the fair comes into town" };

        static FishPawn Whale(Map map)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == WhaleDef) return f;
            }
            return null;
        }

        static void Calliope(Map map, PitMapMemory mem, FishPawn whale)
        {
            int listening = 0;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != BarkerDef || f.stances == null || f.stances.stunner == null) continue;
                f.stances.stunner.StunFor(Listen, null, false, false, false);
                listening++;
            }
            if (Rand.Chance(0.25f)) MoteMaker.ThrowText(whale.DrawPos, map, Rand.Bool ? "*oom-pah-pah*" : "*wheeze, toot*", 2.5f);
            if (!mem.toldCalliope)
            {
                mem.toldCalliope = true;
                Find.LetterStack.ReceiveLetter("The calliope iguana", "The calliope iguana has come to the drowned fairground: a vast old marine iguana, cream and gilt like a carousel dragon, and when it snorts, its nose plays. Not three notes now; whole tunes, wheezing and bright, the way a steam organ does.\n\nWhile it is here the carousel turns properly, night and day, and a diver need only climb on; " + (listening > 0 ? "the barker cormorants have stopped circling and hang in the water, listening; " : "") + "and now and then it plays a whole tune, and everyone down here feels it.", LetterDefOf.PositiveEvent, new LookTargets(whale));
            }
            if (mem.tunes >= Tunes || !Rand.Chance(TuneChance)) return;
            mem.tunes++;
            string tune = TuneNames[Rand.Range(0, TuneNames.Length)];
            // round 1340: a diver on a carousel horse when a whole tune comes out has ridden the carousel to a whole tune
            // (+5); and everyone who heard it is humming it for a day after (+1)
            ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitFeature_Galloper");
            List<Thing> horses = gd != null ? map.listerThings.ThingsOfDef(gd) : new List<Thing>();
            var riders = new List<string>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + TuneJoy);
                if (p.Downed) continue;
                PitThoughts.Give(p, "OS_PitThought_HummingTheTune");
                for (int i = 0; i < horses.Count; i++)
                    if (horses[i].Position.InHorDistOf(p.Position, Reach)) { PitThoughts.Give(p, "OS_PitThought_WholeTuneRide"); riders.Add(p.LabelShort); break; }
            }
            MoteMaker.ThrowText(whale.DrawPos, map, "*a whole tune*", 4f);
            if (riders.Count > 0) Messages.Message(string.Join(" and ", riders.ToArray()) + (riders.Count == 1 ? " was" : " were") + " on a carousel horse when the tune came, and rode it round to the whole thing, start to finish, up and down, the way a carousel is meant to go.", MessageTypeDefOf.PositiveEvent, false);
            Messages.Message("The calliope iguana snorted long and slow, and the whole drowned fairground heard " + tune + ", start to finish, on the steam organ. Everybody down here stopped what they were doing for it.", new LookTargets(whale), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string EelDef = "Fish_Pit_GhostTrainEel", CarpDef = "Fish_Pit_MirrorCarp";
        public const float Boo = 2f, Follow = 3f, MirrorReach = 3f;
        public const int GhostLooks = 4, MirrorCount = 3;

        static List<FishPawn> All(Map map, string defName)
        {
            var list = new List<FishPawn>();
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == defName) list.Add(f);
            }
            return list;
        }

        static FishPawn Within(List<FishPawn> list, IntVec3 at, float r)
        {
            for (int i = 0; i < list.Count; i++) if (list[i].Position.InHorDistOf(at, r)) return list[i];
            return null;
        }

        static void Ghosts(Map map, PitMapMemory mem)
        {
            List<FishPawn> eels = All(map, EelDef);
            if (eels.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                int id = p.thingIDNumber;
                FishPawn boo = Within(eels, p.Position, Boo);
                if (boo != null && !mem.jumped.Contains(id))
                {
                    mem.jumped.Add(id);
                    PitThoughts.Give(p, "OS_PitThought_GhostTrain", 0);
                    MoteMaker.ThrowText(p.DrawPos, map, "*AAH*", 3f);
                    MoteMaker.ThrowText(boo.DrawPos, map, "*whoooo*", 2.5f);
                }
                if (mem.ghostRode.Contains(id)) continue;
                FishPawn eel = Within(eels, p.Position, Follow);
                if (eel == null) { mem.ghostFollow.Remove(id); continue; }
                int n;
                mem.ghostFollow.TryGetValue(id, out n);
                mem.ghostFollow[id] = ++n;
                if (n < GhostLooks) continue;
                mem.ghostFollow.Remove(id);
                mem.ghostRode.Add(id);
                PitThoughts.Give(p, "OS_PitThought_GhostTrain", 1);
                string beside = null;
                try { beside = Carried(p, eel, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] carried round on the ghost train: " + e, 81237114); }
                Ticket(p, "ghost train");
                Messages.Message(p.LabelShort + " has followed a ghost-train olm through the drowned fairground in the dark, and been carried off, clatter, clatter, round the back of the stalls and under the big wheel, while things loomed and pale faces came at them and went, and came out the other side of the fair shrieking with laughter." + (beside != null ? " All the way round, the seat beside them was taken. It was " + beside + ". They're sure of it." : "") + " That's the ghost train ridden.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public const int CarryMin = 25, CarryMax = 45;
        public const float BesideOdds = 0.25f;

        // the ghost train carries its rider round to the far side of the fair (round 1432); the name of whoever sat
        // beside them, or null
        static string Carried(Pawn p, FishPawn eel, Map map)
        {
            IntVec3 from = p.Position, to;
            if (CellFinder.TryFindRandomCellNear(from, map, CarryMax, delegate (IntVec3 c) { return c.Standable(map) && !c.InHorDistOf(from, CarryMin) && map.reachability.CanReach(from, c, Verse.AI.PathEndMode.OnCell, TraverseParms.For(p)); }, out to))
            {
                if (p.jobs != null) p.jobs.StopAll();
                p.Position = to; p.Notify_Teleported(true, false);
                IntVec3 e = CellFinder.StandableCellNear(to, map, 2f);
                if (eel != null && eel.Spawned && e.IsValid) { eel.Position = e; eel.Notify_Teleported(true, false); }
                MoteMaker.ThrowText(p.DrawPos, map, "*clatter, clatter*", 3f);
            }
            if (!Rand.Chance(BesideOdds)) return null;
            Pawn dead = TheirDead(p);
            if (dead == null) return null;
            PitThoughts.Give(p, "OS_PitThought_GhostBeside");
            return dead.LabelShort;
        }

        // one of the colony's dead whom p thought well of (or did not know), at random, or null
        static Pawn TheirDead(Pawn p)
        {
            var dead = new List<Pawn>();
            foreach (Pawn x in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead)
            {
                if (x == null || !x.Dead || x == p || x.Faction != Faction.OfPlayer || !x.RaceProps.Humanlike) continue;
                int op = 0;
                try { if (p.relations != null) op = p.relations.OpinionOf(x); } catch { }
                if (op >= 0) dead.Add(x);
            }
            return dead.Count > 0 ? dead.RandomElement() : null;
        }

        static void Mirrors(Map map, PitMapMemory mem)
        {
            List<FishPawn> carp = All(map, CarpDef);
            if (carp.Count < MirrorCount) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.mirrored.Contains(p.thingIDNumber)) continue;
                int near = 0;
                for (int i = 0; i < carp.Count; i++) if (carp[i].Position.InHorDistOf(p.Position, MirrorReach)) near++;
                if (near < MirrorCount) continue;
                mem.mirrored.Add(p.thingIDNumber);
                bool laugh = Rand.Chance(0.7f);
                Pawn dead = laugh ? null : TheirDead(p);
                if (dead != null)
                {
                    // round 1344: the someone in the mirror is one of the colony's dead, by name, and seeing them is not
                    // only sad: "saw them in the mirror" (+2), and the grief for them eases a little (PitLost.Soften)
                    PitThoughts.Give(p, "OS_PitThought_MirrorDead");
                    PitLost.Soften(p, dead);
                    Ticket(p, "hall of mirrors");
                    MoteMaker.ThrowText(p.DrawPos, map, "*" + dead.LabelShort + "?*", 3f);
                    Messages.Message(p.LabelShort + " is in among the mirror sea moths in the drowned fairground, and in every one of them there's " + p.LabelShort + ", stretched and squashed. Except one. In one of them, standing just where " + p.LabelShort + " is standing, is " + dead.LabelShort + ", who died. " + dead.LabelShort + " looked well. They smiled, and lifted a hand. Then the moth turned, and it was gone.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    continue;
                }
                PitThoughts.Give(p, "OS_PitThought_HallOfMirrors", laugh ? 0 : 1);
                Ticket(p, "hall of mirrors");
                MoteMaker.ThrowText(p.DrawPos, map, laugh ? "*ha!*" : "*...who's that?*", 3f);
                Messages.Message(laugh
                    ? p.LabelShort + " is in among the mirror sea moths in the drowned fairground, and in every one of them there's " + p.LabelShort + ", stretched tall and thin, or squashed short and wide, or with a head like a pumpkin. " + p.LabelShort + " is laughing so hard the helmet's fogging up."
                    : p.LabelShort + " is in among the mirror sea moths in the drowned fairground, and in every one of them there's " + p.LabelShort + ", stretched and squashed. Except one. In one of them there's someone else, standing just where " + p.LabelShort + " is standing, looking back. Then the carp turns, and it's gone.",
                    new LookTargets(p), laugh ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
            }
        }

        public const string RayDef = "Fish_Pit_DodgemRay";
        public const float BumpReach = 1.5f, BumpOdds = 3f, BumpJoy = 0.05f;
        public const int SharkBonk = 300;

        static void Knock(Pawn p, IntVec3 from, Map map)
        {
            IntVec3 away = p.Position + new IntVec3(Math.Sign(p.Position.x - from.x), 0, Math.Sign(p.Position.z - from.z));
            if (away == p.Position) away = p.Position + GenAdj.CardinalDirections[Rand.Range(0, 4)];
            if (!away.InBounds(map) || !away.Standable(map)) return;
            if (p.pather != null) p.pather.StopDead();
            p.Position = away;
            p.Notify_Teleported(false, false);
        }

        static void Dodgems(Map map, PitMapMemory mem)
        {
            List<FishPawn> rays = All(map, RayDef);
            if (rays.Count == 0) return;
            List<FishPawn> sharks = All(map, BarkerDef);
            for (int i = 0; i < sharks.Count; i++)
            {
                FishPawn r = Within(rays, sharks[i].Position, BumpReach);
                if (r == null || sharks[i].stances == null || sharks[i].stances.stunner == null || sharks[i].stances.stunner.Stunned) continue;
                sharks[i].stances.stunner.StunFor(SharkBonk, null, false, false, false);
                MoteMaker.ThrowText(sharks[i].DrawPos, map, "*BONK*", 2.5f);
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                FishPawn r = Within(rays, p.Position, BumpReach);
                if (r == null || !Rand.Chance(1f / BumpOdds)) continue;
                Knock(p, r.Position, map);
                MoteMaker.ThrowText(p.DrawPos, map, "*bonk!*", 2f);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + BumpJoy);
                BumpBack(p, r, map, mem);
                if (mem.bumped.Contains(p.thingIDNumber)) continue;
                mem.bumped.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Dodgem");
                Ticket(p, "dodgems");
                Messages.Message("A dodgem porcupinefish has bumbled up to " + p.LabelShort + " in the drowned fairground and bumped right into them, bonk, on purpose, and puffed up round, and gone off, and come back round for another go. The dodgem porcupinefish bump everything: divers, each other, and, now and then, a barker cormorant, which doesn't like it at all.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // A DIVER WHO BUMPS BACK (round 1346): a diver good at melee, once bumped, squares up and bumps the porcupinefish back,
        // once a dive. It is a proper contest, melee against a coin: the loser is knocked flat and laughing, the fish stunned
        // or the diver sat down for a moment. Both ways the diver gets the laugh.
        public const int BumpBackMelee = 10;
        public const int BumpBackDown = 180;

        static void BumpBack(Pawn p, FishPawn r, Map map, PitMapMemory mem)
        {
            try
            {
                if (p.skills == null || mem.bumpedBack.Contains(p.thingIDNumber)) return;
                SkillRecord melee = p.skills.GetSkill(SkillDefOf.Melee);
                if (melee == null || melee.TotallyDisabled || melee.Level < BumpBackMelee) return;
                mem.bumpedBack.Add(p.thingIDNumber);
                bool won = Rand.Chance(Math.Min(0.9f, 0.3f + melee.Level * 0.03f));
                if (won)
                {
                    if (r.stances != null && r.stances.stunner != null) r.stances.stunner.StunFor(SharkBonk, null, false, false, false);
                    Knock(r, p.Position, map);
                    MoteMaker.ThrowText(r.DrawPos, map, "*BONK!*", 3f);
                    PitThoughts.Give(p, "OS_PitThought_BumpedBack", 0);
                    Messages.Message(p.LabelShort + " has squared up to the dodgem porcupinefish and bumped it back, hard, shoulder to spines, and the porcupinefish has gone spinning off round as a ball, dizzy, with a look of great respect. " + p.LabelShort + " can't stop laughing.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                else
                {
                    if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(BumpBackDown, null, false, false, false);
                    MoteMaker.ThrowText(p.DrawPos, map, "*oof!*", 3f);
                    PitThoughts.Give(p, "OS_PitThought_BumpedBack", 1);
                    Messages.Message(p.LabelShort + " has squared up to the dodgem porcupinefish and bumped it back, and the porcupinefish has bumped back harder, and " + p.LabelShort + " has sat down hard on the fairground floor, laughing too much to get up.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[OpenSeas] dodgem bump back: " + e, 81224544); }
        }

        public const string TicketDef = "OS_PitFairTicket";

        // THE BARKER COMES FOR ITS DUE (round 1343): a barker cormorant sees a diver carrying anything won at the fair
        // (tickets, a goldfish in a bag) from OwedSight times as far, as if they owed it: from PitHunt.Watch.
        public const float OwedSight = 1.75f;

        public static float Owed(Pawn d, FishPawn f)
        {
            if (f == null || f.Fish == null || f.Fish.defName != BarkerDef || d == null || d.inventory == null) return 1f;
            foreach (Thing t in d.inventory.innerContainer)
                if (t.def.defName == TicketDef || t.def.defName == GoldfishDef) return OwedSight;
            return 1f;
        }
        public const int PrizeCost = 10;

        public static void Ticket(Pawn p, string go)
        {
            try
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TicketDef);
                if (def == null || p.MapHeld == null) return;
                if (Rand.Chance(1f / GoldenOdds) && Golden(p, go)) return;
                GenPlace.TryPlaceThing(ThingMaker.MakeThing(def), p.PositionHeld, p.MapHeld, ThingPlaceMode.Near);
                MoteMaker.ThrowText(p.DrawPos, p.MapHeld, "*a ticket*", 2f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a fair ticket: " + e, 81224096); }
            if (Array.IndexOf(Goes, go) < 0) return;      // a go that isn't one of the big wheel's five (the strongman's bell, round 1507) counts for nothing there
            try
            {
                PitLog log = PitLog.Get;
                if (log != null && log.fairDone)
                {
                    if (log.fairAgain.Contains(go)) return;
                    log.fairAgain.Add(go);
                    if (log.fairAgain.Count >= Goes.Length) { log.fairAgain.Clear(); log.fairRounds++; Again(p, log.fairRounds); }
                    return;
                }
                if (log == null || log.fairGone.Contains(go)) return;
                log.fairGone.Add(go);
                if (log.fairGone.Count >= Goes.Length && !log.fairDone) { log.fairDone = true; BigWheel(p); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the big wheel: " + e, 81224098); }
        }

        // THE WHOLE FAIR AGAIN (round 1396). After the big wheel, every time the colony has had a go at everything once more
        // (PitLog.fairAgain, then fairRounds), another carousel horse comes down off its pole for whoever finished it, a
        // different colour each time; with the big wheel's, the fourth is a whole carousel's worth, and the letter says so.
        public const int CarouselOfOwn = 4;
        static readonly string[] HorseColours = { "dapple grey and silver", "black and scarlet", "white and sky blue", "chestnut and gold", "palomino and green" };

        static void Again(Pawn p, int rounds)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HomeHorseDef);
            if (def == null || p.MapHeld == null) return;
            Thing horse = ThingMaker.MakeThing(def);
            Thing put = def.Minifiable ? MinifyUtility.MakeMinified(horse) : horse;
            if (!GenPlace.TryPlaceThing(put, p.PositionHeld, p.MapHeld, ThingPlaceMode.Near)) return;
            int horses = rounds + 1;
            string colour = HorseColours[(rounds - 1) % HorseColours.Length];
            MoteMaker.ThrowText(p.DrawPos, p.MapHeld, "*another horse!*", 4f);
            Find.LetterStack.ReceiveLetter("The whole fair, again", "The colony's divers have had a go at everything in the drowned fairground all over again, and as " + p.LabelShort + " finished, another carousel horse came down off its pole, " + colour + " this time, and stood waiting for them." + (horses == CarouselOfOwn ? "\n\nThat is four, with the one the big wheel gave: a whole carousel's worth of horses. The colony could have a carousel of its own, if somebody put them in a ring round a steam organ." : horses > CarouselOfOwn ? "\n\nThe colony's carousel has " + horses + " horses now." : ""), LetterDefOf.PositiveEvent, new LookTargets(put));
        }

        // A GOLDEN TICKET (round 1362): one ticket in GoldenOdds comes out of the machine gold, with a lucky number on it,
        // and the fairground's bell rings for it: it wins the top prize at once, a carousel horse off its pole (OS_PitCarouselHorse,
        // minified at the diver's feet), and the diver has "a golden ticket" (+6). It can happen again; every one is a horse.
        public const int GoldenOdds = 50;

        static bool Golden(Pawn p, string go)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HomeHorseDef);
            if (def == null) return false;
            Thing horse = ThingMaker.MakeThing(def);
            Thing put = def.Minifiable ? MinifyUtility.MakeMinified(horse) : horse;
            if (!GenPlace.TryPlaceThing(put, p.PositionHeld, p.MapHeld, ThingPlaceMode.Near)) return false;
            int lucky = Rand.RangeInclusive(1, 999);
            MoteMaker.ThrowText(p.DrawPos, p.MapHeld, "*a GOLDEN ticket!*", 4f);
            PitThoughts.Give(p, "OS_PitThought_GoldenTicket");
            Find.LetterStack.ReceiveLetter("A golden ticket", "The ticket that came out for " + p.LabelShort + " at the " + go + " was gold, not paper, with a lucky number stamped on it, " + lucky + ", and somewhere in the drowned fairground a bell began to ring, and would not stop.\n\nThe top prize. A carousel horse came down off its pole by itself, cream and gold, and stood there waiting for " + p.LabelShort + " to take it home.", LetterDefOf.PositiveEvent, new LookTargets(put));
            return true;
        }

        // THE BIG WHEEL (round 709), the fairground's finale. Once ever (PitLog.fairDone), when the colony's divers have had
        // a go at everything the drowned fairground has (Goes, counted across all dives in PitLog.fairGone), the big wheel
        // stops with a car at the bottom for whoever had the last go: everyone in the colony gets "we did the whole fair"
        // (+5, three days), a letter tells it, and a carousel horse comes home (OS_PitCarouselHorse, minified at the
        // diver's feet): Beauty 25, and beside a steam organ that's playing it turns, and the organ's listeners get twice
        // the joy (Building_PitSteamOrgan).
        public static readonly string[] Goes = { "carousel", "hoopla", "ghost train", "hall of mirrors", "dodgems" };
        public const string HomeHorseDef = "OS_PitCarouselHorse";

        // THE VIEW FROM THE TOP (round 1395). The ride to the top of the big wheel shows the whole fairground: the fog over
        // the layer lifts at once. And whoever has been up there knows the place from above ever after: on any later dive
        // to the drowned fairground with its rare visitor about, a message points straight to it, once a dive (wheelShown).
        static void WheelView(Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            if (mem.wheelShown || log == null || !log.fairDone) return;
            string rare = PitBiomes.RareNow(map);
            if (rare == null) return;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f == null || f.Dead || f.Fish == null || f.Fish.defName != rare) continue;
                mem.wheelShown = true;
                try { FloodFillerFog.FloodUnfog(f.Position, map); } catch { }
                Messages.Message("Whoever has been up the big wheel knows the drowned fairground from above, every stall and path of it, and where a thing like that would be: " + Find.ActiveLanguageWorker.WithIndefiniteArticle(f.Fish.label) + " is about this dive, over there.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static void BigWheel(Pawn p)
        {
            if (p.MapHeld != null) { try { p.MapHeld.fogGrid.ClearAllFog(); } catch { } }      // the whole layer from the top (round 1395)
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_WholeFair");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HomeHorseDef);
            if (def != null && p.MapHeld != null)
            {
                Thing horse = ThingMaker.MakeThing(def);
                GenPlace.TryPlaceThing(def.Minifiable ? MinifyUtility.MakeMinified(horse) : horse, p.PositionHeld, p.MapHeld, ThingPlaceMode.Near);
            }
            Find.LetterStack.ReceiveLetter("The big wheel", "The colony's divers have had a go at everything the drowned fairground has: the carousel, the hoopla, the ghost train, the hall of mirrors and the dodgems. And just now, as " + p.LabelShort + " finished the last of them, the big wheel, which has turned in the current with nobody in it for longer than anyone knows, stopped, with a car at the bottom, its little door open.\n\n" + p.LabelShort + " got in, and went up, all the way, slowly, to the top, and looked out over the whole fairground, all its lights, the carousel going round below and the stalls and the dark beyond, and then came down again, and the wheel let them out and went on turning.\n\nWhen " + p.LabelShort + " got out there was a carousel horse standing by the wheel's foot, off its pole, cream and gold, as if someone had left it there for them to take home.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        public const string JellyDef = "Fish_Pit_CandyflossJelly";
        public const string FlossMachineDef = "OS_PitCandyflossMachine";   // round 1405: a workbench at home (defs only; gated behind the pit bar in PitBar)
        public const float JellyStars = 0.15f, GoldfishStars = 0.05f;

        static bool Near(Building_SushiBar bar, string defName)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null) return false;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Spawned && all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) return true;
            return false;
        }

        // FAIR NIGHT AT THE BAR (round 1371): a carousel horse, candyfloss coral and a goldfish (in its bag or its bowl)
        // all in reach of the bar and the bar holds a fair night: FairNightStars more, and the diner (a colonist or a
        // guest) has "a fair night at the bar" (+3).
        public const float FairNightStars = 0.2f;

        public static float Afters(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            float stars = 0f;
            if (Near(bar, HomeHorseDef) && Near(bar, JellyDef) && (Near(bar, GoldfishDef) || Near(bar, "OS_PitGoldfishBowl")))
            {
                stars += FairNightStars;
                why += ", and it was a fair night at the bar: a carousel horse by the door, cream and gold, candyfloss going round on sticks and a goldfish going round in its water, and everyone a little giddy";
                if (diner != null) PitThoughts.Give(diner, "OS_PitThought_FairNight");
            }
            if (Near(bar, JellyDef))
            {
                stars += JellyStars;
                why += ", and for afters candyfloss coral from the drowned fairground, spun up pink on a stick, which was gone the moment it touched the tongue, sweet and then salt";
            }
            if (Near(bar, GoldfishDef))
            {
                stars += GoldfishStars;
                why += ", and a goldfish in a bag on the counter, going round and round, to watch while they waited";
            }
            return stars;
        }

        // TEST YOUR STRENGTH (round 1507). One strongman's bell stands on the drowned fairground's boardwalk each dive
        // (OS_PitFeature_HighStriker, put up near a carousel horse on the first look). By day a diver who comes within Reach
        // of it has one go a dive (strongman): Melee level times Manipulation (at most StrongHands) plus up to StrikeLuck of
        // luck. BellAt or more rings the bell: "rang the strongman's bell" (+4), BellJoy, a ticket (not one of the big
        // wheel's five goes) and BellTickets more besides, the prize. Short of it the puck stops at a painted level, and the
        // lowest, WEAKLING, gives "only got to WEAKLING" (-1). Closed in winter, with the rest of the fair.
        public const string StrikerDef = "OS_PitFeature_HighStriker", StrikerGo = "strongman's bell";
        public const float StrongHands = 1.2f, StrikeLuck = 8f, BellAt = 16f, BellJoy = 0.2f, MissJoy = 0.05f;
        public const int BellTickets = 2;
        static readonly string[] StrikerLevels = { "WEAKLING", "NOT BAD", "STRONG ARM", "MIGHTY" };

        static void StrikerUp(Map map)
        {
            PutUp(map, StrikerDef);
        }

        // one of a stall (the strongman's bell, the coconut shy) put up on open boardwalk near a carousel horse, if this
        // layer has none yet
        static void PutUp(Map map, string defName)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            ThingDef horse = DefDatabase<ThingDef>.GetNamedSilentFail(HorseDef);
            if (def == null || horse == null || map.listerThings.ThingsOfDef(def).Count > 0) return;
            List<Thing> horses = map.listerThings.ThingsOfDef(horse);
            IntVec3 near = horses.Count > 0 ? horses[Rand.Range(0, horses.Count)].Position : map.Center;
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(near, map, 10, delegate(IntVec3 c) { return Clear(c, map) && !c.InHorDistOf(near, 2.5f); }, out at)
                && !CellFinder.TryFindRandomCellNear(map.Center, map, 30, delegate(IntVec3 c) { return Clear(c, map); }, out at)) return;
            GenSpawn.Spawn(ThingMaker.MakeThing(def), at, map);
        }

        // a cell the post can stand in without blocking anyone's way: it and everything round it open boardwalk
        static bool Clear(IntVec3 c, Map map)
        {
            if (!c.InBounds(map) || !c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstPawn(map) != null) return false;
            for (int i = 0; i < 8; i++)
            {
                IntVec3 n = c + GenAdj.AdjacentCells[i];
                if (!n.InBounds(map) || !n.Standable(map)) return false;
            }
            return true;
        }

        static float Strength(Pawn p)
        {
            if (p.skills == null) return 0f;
            SkillRecord melee = p.skills.GetSkill(SkillDefOf.Melee);
            if (melee == null || melee.TotallyDisabled) return 0f;
            float hands = p.health != null && p.health.capacities != null ? p.health.capacities.GetLevel(PawnCapacityDefOf.Manipulation) : 1f;
            return melee.Level * Math.Min(hands, StrongHands);
        }

        static void Strongman(Map map, PitMapMemory mem)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StrikerDef);
            if (def == null) return;
            List<Thing> posts = map.listerThings.ThingsOfDef(def);
            if (posts.Count == 0) return;
            Thing post = posts[0];
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.strongman.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(post.Position, Reach)) continue;
                mem.strongman.Add(p.thingIDNumber);
                float s = Strength(p) + Rand.Range(0f, StrikeLuck);
                if (s >= BellAt)
                {
                    MoteMaker.ThrowText(post.DrawPos + new UnityEngine.Vector3(0f, 0f, 1f), map, "*DING!*", 4f);
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + BellJoy);
                    PitThoughts.Give(p, "OS_PitThought_StrikerBell");
                    Ticket(p, StrikerGo);
                    ThingDef ticket = DefDatabase<ThingDef>.GetNamedSilentFail(TicketDef);
                    if (ticket != null)
                    {
                        Thing prize = ThingMaker.MakeThing(ticket);
                        prize.stackCount = BellTickets;
                        GenPlace.TryPlaceThing(prize, p.Position, map, ThingPlaceMode.Near);
                    }
                    Messages.Message(p.LabelShort + " has picked up the big wooden mallet at the drowned fairground's strongman's bell, swung it right over, and brought it down on the pad, and the iron puck went up the post past WEAKLING and NOT BAD and STRONG ARM and MIGHTY, and hit the bell, and the bell rang out over the whole sunken fair, the way it must have on a summer night. Out of a slot in the post came the prize: tickets.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                    continue;
                }
                int level = Math.Max(0, Math.Min(StrikerLevels.Length - 1, (int)(s / BellAt * StrikerLevels.Length)));
                MoteMaker.ThrowText(post.DrawPos, map, "*clunk* " + StrikerLevels[level], 3f);
                if (level == 0)
                {
                    PitThoughts.Give(p, "OS_PitThought_StrikerWeakling");
                    Messages.Message(p.LabelShort + " has had a go at the drowned fairground's strongman's bell, and the puck went up the post about a hand's width, to WEAKLING, painted in green, and slid back down. Somewhere a barker cormorant made a noise very like a laugh.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
                else
                {
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + MissJoy);
                    Messages.Message(p.LabelShort + " has had a go at the drowned fairground's strongman's bell, and the puck went up the post as far as " + StrikerLevels[level] + ", and hung there, and came down again. The bell is still waiting for somebody stronger.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        // THE COCONUT SHY (round 1569). One coconut shy stands on the boardwalk each dive (OS_PitFeature_CoconutShy, put up
        // like the strongman's bell). By day a diver who comes within Reach of it has one go a dive (shied): Balls wooden
        // balls, each hitting with Aim (HitBase and HitPerLevel a level of Shooting, times sight, at most HitMost). Every
        // hit knocks a barnacle coconut off its cup, and it is theirs (OS_PitBarnacleCoconut); any hit is a ticket (not
        // one of the big wheel's five) and ShyJoy, and "knocked a coconut off" (+3), or for all three "three coconuts,
        // three balls" (+5). And the stall is a fair way to keep a barker cormorant off: if one is within ShyBarker of the
        // shy when a ball misses, that ball may go on (Aim again) and hit the bird instead, stunned ShyStun ticks, once a go.
        // Closed in winter, with the rest of the fair.
        public const string ShyDef = "OS_PitFeature_CoconutShy", CoconutDef = "OS_PitBarnacleCoconut", ShyGo = "coconut shy";
        public const int Balls = 3, ShyStun = 600;
        public const float HitBase = 0.12f, HitPerLevel = 0.035f, HitMost = 0.75f, ShyJoy = 0.1f, ShyBarker = 7f;

        static void ShyUp(Map map)
        {
            PutUp(map, ShyDef);
        }

        static float Aim(Pawn p)
        {
            float aim = HitBase;
            if (p.skills != null)
            {
                SkillRecord shoot = p.skills.GetSkill(SkillDefOf.Shooting);
                if (shoot != null && !shoot.TotallyDisabled) aim += shoot.Level * HitPerLevel;
            }
            float sight = p.health != null && p.health.capacities != null ? p.health.capacities.GetLevel(PawnCapacityDefOf.Sight) : 1f;
            return Math.Min(HitMost, aim * Math.Min(1f, sight));
        }

        static void Shy(Map map, PitMapMemory mem)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ShyDef);
            if (def == null) return;
            List<Thing> shies = map.listerThings.ThingsOfDef(def);
            if (shies.Count == 0) return;
            Thing shy = shies[0];
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.shied.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(shy.Position, Reach)) continue;
                mem.shied.Add(p.thingIDNumber);
                float aim = Aim(p);
                int hits = 0;
                for (int i = 0; i < Balls; i++) if (Rand.Chance(aim)) hits++;
                // a ball gone wide, with a barker cormorant hanging about the stall, may find it instead
                FishPawn bird = null;
                if (hits < Balls)
                {
                    FishPawn b = Within(All(map, BarkerDef), shy.Position, ShyBarker);
                    if (b != null && b.stances != null && b.stances.stunner != null && !b.stances.stunner.Stunned && Rand.Chance(aim))
                    {
                        b.stances.stunner.StunFor(ShyStun, null, false, false, false);
                        MoteMaker.ThrowText(b.DrawPos, map, "*THOCK*", 3.5f);
                        bird = b;
                    }
                }
                string birdNote = bird != null ? " One of the balls that missed went on over the back of the stall and hit a barker cormorant square on the head, THOCK, and it is hanging there in the water now, quite still, with its eyes crossed." : "";
                if (hits == 0)
                {
                    MoteMaker.ThrowText(shy.DrawPos, map, "*whiff, whiff, whiff*", 3f);
                    Messages.Message(p.LabelShort + " has had three balls at the drowned fairground's coconut shy, and all three went wide or thumped into the sacking at the back, and the barnacle coconuts sat on in their cups as if nothing had happened." + birdNote, new LookTargets(p), bird != null ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                ThingDef nut = DefDatabase<ThingDef>.GetNamedSilentFail(CoconutDef);
                if (nut != null)
                {
                    Thing won = ThingMaker.MakeThing(nut);
                    won.stackCount = hits;
                    GenPlace.TryPlaceThing(won, p.Position, map, ThingPlaceMode.Near);
                }
                MoteMaker.ThrowText(shy.DrawPos, map, hits == Balls ? "*clonk, clonk, clonk!*" : "*clonk!*", 3.5f);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + ShyJoy);
                PitThoughts.Give(p, "OS_PitThought_CoconutShy", hits == Balls ? 1 : 0);
                Ticket(p, ShyGo);
                Messages.Message(hits == Balls
                    ? p.LabelShort + " has had three balls at the drowned fairground's coconut shy, and knocked a coconut off its cup with every one, clonk, clonk, clonk, one after another, the way nobody ever does. All three are theirs: barnacle coconuts, hairy and crusted over with little white shells." + birdNote
                    : p.LabelShort + " has had three balls at the drowned fairground's coconut shy, and " + (hits == 1 ? "one of them" : "two of them") + " knocked a coconut clean off its cup, clonk, and it rolled to their feet. " + (hits == 1 ? "It is theirs: a barnacle coconut" : "They are theirs: barnacle coconuts") + ", hairy and crusted over with little white shells." + birdNote,
                    new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public const string CrabDef = "Fish_Pit_HooplaCrab", GoldfishDef = "OS_PitGoldfish";
        public const float RingReach = 2.5f, RingLands = 0.35f;
        public const int Throws = 5;

        static FishPawn Crab(Map map, IntVec3 at)
        {
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == CrabDef && f.Position.InHorDistOf(at, RingReach)) return f;
            }
            return null;
        }

        static void Hoopla(Map map, PitMapMemory mem)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.hooplaWon.Contains(p.thingIDNumber)) continue;
                FishPawn crab = Crab(map, p.Position);
                if (crab == null) continue;
                int n;
                mem.throwing.TryGetValue(p.thingIDNumber, out n);
                if (n >= Throws) continue;
                mem.throwing[p.thingIDNumber] = ++n;
                if (!Rand.Chance(RingLands))
                {
                    MoteMaker.ThrowText(crab.DrawPos, map, n >= Throws ? "*out of rings*" : "*clink, missed*", 2f);
                    continue;
                }
                mem.hooplaWon.Add(p.thingIDNumber);
                MoteMaker.ThrowText(crab.DrawPos, map, "*a ringer!*", 3f);
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GoldfishDef);
                if (def == null) continue;
                Thing fish = ThingMaker.MakeThing(def);
                CompPitGoldfish c = fish.TryGetComp<CompPitGoldfish>();
                if (c != null) { c.wonTick = Find.TickManager.TicksGame; c.winner = p.LabelShort; c.name = CompPitGoldfish.Names[Rand.Range(0, CompPitGoldfish.Names.Length)]; }
                GenPlace.TryPlaceThing(fish, p.Position, map, ThingPlaceMode.Near);
                Ticket(p, "hoopla");
                Messages.Message(p.LabelShort + " has thrown a ring of old cane at a hoopla penguin in the drowned fairground, and it went right over, and the penguin stood still under it, which is the rule. Somebody behind the stall that isn't there handed over the prize: a goldfish in a bag of water, at the bottom of the sea.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }
    }

    // the steam organ at home, made from the calliope iguana's nose-pipe (round 704)
    public class Building_PitSteamOrgan : Building
    {
        public const float Earshot = 12f, Joy = 0.04f;
        public const int From = 18, To = 21;
        int lastHour = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastHour, "osOrganHour", -1);
            Scribe_Values.Look(ref danceDay, "osOrganDance", -1);
            Scribe_Values.Look(ref wokeDay, "osOrganWokeDay", -1);
            Scribe_Collections.Look(ref woke, "osOrganWoke", LookMode.Value);
            if (woke == null) woke = new List<int>();
        }

        // THE ORGAN WAKES THE EARLY SLEEPERS (round 1361): built too near the bedrooms, it is a nuisance. While it plays, a
        // colonist asleep within Earshot, and either in its room or within LoudReach through the walls, is woken by it once
        // an evening (the walls let the rest through, muffled), and is "kept awake by the steam organ" (-3).
        public const float LoudReach = 6f;
        int wokeDay = -1;
        List<int> woke = new List<int>();

        void Wake()
        {
            int day = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map);
            if (day != wokeDay) { wokeDay = day; woke.Clear(); }
            Room here = this.GetRoom();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Awake() || p.Downed || woke.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(Position, Earshot)) continue;
                if (p.GetRoom() != here && !p.Position.InHorDistOf(Position, LoudReach)) continue;
                woke.Add(p.thingIDNumber);
                RestUtility.WakeUp(p);
                PitThoughts.Give(p, "OS_PitThought_OrganWoke");
                MoteMaker.ThrowText(p.DrawPos, Map, "*groan*", 2.5f);
            }
        }

        // A DANCE (round 1341): once an evening, while it plays, two colonists awake and free within earshot, now and
        // then (DanceChance a rare tick), take each other's hands and dance a turn: a social memory each way, "danced
        // with me to the steam organ" (+8 opinion, +3 mood, ten days), and a message.
        public const float DanceChance = 0.06f;
        int danceDay = -1;

        void Dance(List<Pawn> heard)
        {
            int day = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map);
            if (day == danceDay || heard.Count < 2 || !Rand.Chance(DanceChance)) return;
            ThoughtDef td = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_OrganDance");
            if (td == null) return;
            danceDay = day;
            heard.Shuffle();
            Pawn a = heard[0], b = heard[1];
            if (a.needs != null && a.needs.mood != null) a.needs.mood.thoughts.memories.TryGainMemory(td, b);
            if (b.needs != null && b.needs.mood != null) b.needs.mood.thoughts.memories.TryGainMemory(td, a);
            MoteMaker.ThrowText(a.DrawPos, Map, "*one-two-three*", 3f);
            Messages.Message(a.LabelShort + " and " + b.LabelShort + " have taken each other's hands and danced a turn to the steam organ, round and round, badly and gladly, while it played the galop the carousels always play.", new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool Playing(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= From && h < To;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned || !Playing(Map)) return;
                if (Rand.Chance(0.2f)) MoteMaker.ThrowText(DrawPos, Map, Rand.Bool ? "*oom-pah-pah*" : "*toot, wheeze*", 2f);
                Thing horse = null;
                ThingDef hd = DefDatabase<ThingDef>.GetNamedSilentFail(PitFair.HomeHorseDef);
                if (hd != null)
                {
                    List<Thing> hs = Map.listerThings.ThingsOfDef(hd);
                    for (int i = 0; i < hs.Count; i++) if (hs[i].Position.InHorDistOf(Position, Earshot)) { horse = hs[i]; break; }
                }
                if (horse != null && Rand.Chance(0.2f)) MoteMaker.ThrowText(horse.DrawPos, Map, "*round and round*", 2f);
                float joyNow = horse != null ? Joy * 2f : Joy;
                int hour = GenLocalDate.HourOfDay(Map) + 24 * GenLocalDate.DayOfYear(Map);
                bool joy = hour != lastHour;
                lastHour = hour;
                var heard = new List<Pawn>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || !p.Position.InHorDistOf(Position, Earshot)) continue;
                    PitThoughts.Give(p, "OS_PitThought_SteamOrgan");
                    if (joy && p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + joyNow);
                    if (!p.Downed && !p.Drafted && !p.InMentalState && p.RaceProps.Humanlike) heard.Add(p);
                }
                Dance(heard);
                try { Wake(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the steam organ waking sleepers: " + e, 81224560); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the steam organ: " + e, 81224093); }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string mine = Spawned && Playing(Map) ? "Playing the fairground's tunes, wheezing and bright, until nine." : "It plays from six in the evening until nine.";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }
    }

    // A HAND MIRROR (round 1345): a butchered mirror sea moth's silver plates, polished, make a hand mirror
    // (OS_PitHandMirror, PitKeepsakes). Set down at home, a colonist awake within two cells now and then looks in it, once
    // a day each: "checked myself in the hand mirror" (+1), or, for the good-looking (the Beauty trait above zero),
    // stage 1 (+3: they like what they see). The ugly do not look.
    public class CompPitHandMirror : ThingComp
    {
        int day = -1;
        List<int> looked = new List<int>();

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref day, "osMirrorDay", -1);
            Scribe_Collections.Look(ref looked, "osMirrorLooked", LookMode.Value);
            if (looked == null) looked = new List<int>();
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned || !Rand.Chance(0.3f)) return;
                Map map = parent.Map;
                int today = GenLocalDate.DayOfYear(map) + 60 * GenLocalDate.Year(map);
                if (today != day) { day = today; looked.Clear(); }
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.Downed || looked.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(parent.Position, 2f)) continue;
                    int looks = 0;
                    if (p.story != null && p.story.traits != null)
                    {
                        TraitDef beauty = DefDatabase<TraitDef>.GetNamedSilentFail("Beauty");
                        if (beauty != null && p.story.traits.HasTrait(beauty)) looks = p.story.traits.DegreeOfTrait(beauty);
                    }
                    looked.Add(p.thingIDNumber);
                    if (looks < 0) continue;
                    PitThoughts.Give(p, "OS_PitThought_HandMirror", looks > 0 ? 1 : 0);
                    MoteMaker.ThrowText(p.DrawPos, map, looks > 0 ? "*hello, you*" : "*tidies hair*", 2f);
                    return;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hand mirror: " + e, 81224543); }
        }
    }

    public class CompProperties_PitHandMirror : CompProperties { public CompProperties_PitHandMirror() { compClass = typeof(CompPitHandMirror); } }

    // a goldfish bowl, the hoopla goldfish grown out of its bag (round 706)
    public class Building_PitGoldfishBowl : Building
    {
        public string fishName, winner;
        public int wonTick = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref fishName, "osBowlName", null);
            Scribe_Values.Look(ref winner, "osBowlWinner", null);
            Scribe_Values.Look(ref wonTick, "osBowlWon", -1);
            Scribe_Values.Look(ref greetDay, "osBowlGreetDay", -1);
            Scribe_Values.Look(ref gone, "osBowlGone", false);
            Scribe_Collections.Look(ref greeted, "osBowlGreeted", LookMode.Value);
            if (greeted == null) greeted = new List<int>();
        }

        public override string LabelNoCount { get { return fishName.NullOrEmpty() ? base.LabelNoCount : base.LabelNoCount + " (" + fishName + ")"; } }

        // GOOD MORNING (round 1337): between six and nine in the morning, a colonist awake within five cells of the bowl,
        // in its room, says good morning to the goldfish, once a day each ("said good morning to the goldfish", +1).
        // And two bowls in one room: the goldfish swim to the near sides of their bowls and look at each other.
        int greetDay = -1;
        List<int> greeted = new List<int>();

        // OLD AGE (round 1339): years on (between two and four years after it was won, fixed by the bowl), the goldfish
        // dies. The colony holds a little funeral: every colonist on the map "a goldfish funeral" (+1, bittersweet), its
        // winner "the goldfish died, of old age" (-2, three days), and a letter. The bowl stays, empty (gone).
        public bool gone;
        public const int MinLife = 120, MaxLife = 240;

        void OldAge()
        {
            if (gone || wonTick < 0) return;
            int life = MinLife + (thingIDNumber * 7919 % (MaxLife - MinLife + 1) + (MaxLife - MinLife + 1)) % (MaxLife - MinLife + 1);
            if ((Find.TickManager.TicksGame - wonTick) / GenDate.TicksPerDay < life) return;
            gone = true;
            string nm = fishName.NullOrEmpty() ? "the goldfish" : fishName;
            Pawn won = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (!winner.NullOrEmpty() && p.LabelShort == winner) { won = p; PitThoughts.Give(p, "OS_PitThought_GoldfishOldAge"); }
                else PitThoughts.Give(p, "OS_PitThought_GoldfishFuneral");
            }
            Find.LetterStack.ReceiveLetter("A goldfish funeral", nm.CapitalizeFirst() + ", the goldfish won at hoopla at the bottom of the sea" + (winner.NullOrEmpty() ? "" : " by " + winner) + ", " + life + " days ago, has died, of nothing but being a goldfish for a very long time. It was found at the top of its bowl in the morning, very still, and very gold.\n\nThe colony held a little funeral for it." + (won != null ? " " + won.LabelShort + " said a few words." : "") + " The bowl is empty now. Nobody has wanted to move it.", LetterDefOf.NeutralEvent, new LookTargets(this));
        }

        public override void TickRare()
        {
            base.TickRare();
            if (!Spawned) return;
            try
            {
                OldAge();
                if (gone) return;
                Building_PitGoldfishBowl other = Other();
                if (other != null && Rand.Chance(0.06f)) MoteMaker.ThrowText(DrawPos, Map, "*looks at " + (other.fishName.NullOrEmpty() ? "the other one" : other.fishName) + "*", 2.5f);
                else if (Rand.Chance(0.05f)) MoteMaker.ThrowText(DrawPos, Map, "*blub*", 1.5f);
                int h = GenLocalDate.HourOfDay(Map);
                if (h < 6 || h >= 9) return;
                int day = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map);
                if (day != greetDay) { greetDay = day; greeted.Clear(); }
                Room room = this.GetRoom();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.Downed || greeted.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(Position, 5f) || p.GetRoom() != room) continue;
                    greeted.Add(p.thingIDNumber);
                    PitThoughts.Give(p, "OS_PitThought_GoodMorningFish");
                    MoteMaker.ThrowText(p.DrawPos, Map, "morning, " + (fishName.NullOrEmpty() ? "fish" : fishName), 2.5f);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] good morning to the goldfish: " + e, 81224542); }
        }

        Building_PitGoldfishBowl Other()
        {
            Room room = this.GetRoom();
            if (room == null || room.PsychologicallyOutdoors) return null;
            foreach (Thing t in Map.listerThings.ThingsOfDef(def))
                if (t != this && t.Spawned && t.GetRoom() == room && !((Building_PitGoldfishBowl)t).gone) return t as Building_PitGoldfishBowl;
            return null;
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string mine = (fishName.NullOrEmpty() ? "A goldfish" : fishName) + ", won at hoopla at the bottom of the sea" + (winner.NullOrEmpty() ? "" : " by " + winner) + (wonTick >= 0 ? ", " + (Find.TickManager.TicksGame - wonTick) / GenDate.TicksPerDay + " days ago" : "") + ". It goes round and round, and blows bubbles.";
            if (gone) mine = "The bowl of " + (fishName.NullOrEmpty() ? "a goldfish" : fishName) + ", won at hoopla at the bottom of the sea" + (winner.NullOrEmpty() ? "" : " by " + winner) + ". It is empty now. Nobody has wanted to move it.";
            Building_PitGoldfishBowl other = Spawned && !gone ? Other() : null;
            if (other != null) mine += " It spends a lot of time at the near side of its bowl, looking at " + (other.fishName.NullOrEmpty() ? "the other goldfish" : other.fishName) + ".";
            return s.NullOrEmpty() ? mine : s + "\n" + mine;
        }
    }

    // a fairground goldfish in a bag, won at hoopla in the drowned fairground (round 701)
    public class CompPitGoldfish : ThingComp
    {
        public const int Outgrow = 30;
        public const string BowlDef = "OS_PitGoldfishBowl";
        public static readonly string[] Names = { "Captain", "Goldie", "Mr Bubbles", "Wobble", "Lucky", "Tango", "Admiral", "Sunny", "Nibbles", "Big Steve", "Marmalade", "Duchess" };
        public int wonTick = -1;
        public string winner, name;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref wonTick, "osGoldfishWon", -1);
            Scribe_Values.Look(ref winner, "osGoldfishWinner", null);
            Scribe_Values.Look(ref name, "osGoldfishName", null);
            Scribe_Values.Look(ref badAir, "osGoldfishBadAir", 0);
        }

        // TOO COLD, TOO HOT (round 1338): a goldfish still in its bag, lying somewhere below freezing or above forty
        // degrees for BadChecks rare ticks running (about an hour), dies. Whoever won it is sad ("the fairground
        // goldfish died", -3 for three days), and a message names it. A bowl is safe; a bag is not.
        public const int BadChecks = 10;
        public const float Cold = 0f, Hot = 40f;
        int badAir;

        bool Died()
        {
            float t = parent.AmbientTemperature;
            if (t > Cold && t < Hot) { badAir = 0; return false; }
            if (++badAir < BadChecks) return false;
            Map map = parent.Map;
            Pawn won = null;
            if (!winner.NullOrEmpty())
                foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists) if (p.LabelShort == winner) { won = p; break; }
            if (won != null) PitThoughts.Give(won, "OS_PitThought_GoldfishDied");
            Messages.Message((name.NullOrEmpty() ? "The fairground goldfish" : name + ", the fairground goldfish,") + " has died in its bag, left out in the " + (t <= Cold ? "cold" : "heat") + ". It was won at hoopla at the bottom of the sea" + (winner.NullOrEmpty() ? "" : " by " + winner + ", who is taking it badly") + ".", new LookTargets(parent.Position, map), MessageTypeDefOf.NegativeEvent, false);
            parent.Destroy(DestroyMode.Vanish);
            return true;
        }

        public override string TransformLabel(string label) { return name.NullOrEmpty() ? label : label + " (" + name + ")"; }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned) return;
                if (Died()) return;
                if (wonTick < 0 || (Find.TickManager.TicksGame - wonTick) / GenDate.TicksPerDay < Outgrow) return;
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BowlDef);
                if (def == null) return;
                Map map = parent.Map; IntVec3 at = parent.Position;
                Building_PitGoldfishBowl bowl = ThingMaker.MakeThing(def) as Building_PitGoldfishBowl;
                if (bowl == null) return;
                bowl.fishName = name; bowl.winner = winner; bowl.wonTick = wonTick;
                parent.Destroy(DestroyMode.Vanish);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(bowl) : (Thing)bowl;
                GenPlace.TryPlaceThing(mini, at, map, ThingPlaceMode.Near);
                Messages.Message((name.NullOrEmpty() ? "The fairground goldfish" : name + ", the fairground goldfish,") + " has outgrown the bag it was won in" + (winner.NullOrEmpty() ? "" : " by " + winner) + ", a month ago, at the bottom of the sea, and somebody has found it a proper bowl. Put it somewhere it can be seen.", new LookTargets(mini), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the goldfish outgrowing its bag: " + e, 81224095); }
        }

        public override string CompInspectStringExtra()
        {
            if (wonTick < 0) return null;
            int days = (Find.TickManager.TicksGame - wonTick) / GenDate.TicksPerDay;
            return "Won at hoopla" + (winner.NullOrEmpty() ? "" : " by " + winner) + ", " + (days == 0 ? "today" : days == 1 ? "a day ago" : days + " days ago") + ". It is still going round its bag" + (days >= Outgrow - 5 ? ", and it is getting rather big for it." : ".");
        }
    }

    // cashing in the drowned fair's tickets for a prize (round 708)
    public class CompUseEffect_PitTickets : CompUseEffect
    {
        public const int TopShelfAt = 100;

        // THE TOP SHELF (round 1430). Every ticket cashed in is counted, ever (PitLog.ticketsCashed); the prize
        // that takes it to TopShelfAt is the big one off the top shelf, once ever (PitLog.topShelf): a carousel horse,
        // boxed (minified) by the winner's feet.
        static bool TopShelf(Pawn usedBy, Map map, IntVec3 at)
        {
            PitLog log = PitLog.Get;
            if (log == null) return false;
            log.ticketsCashed += PitFair.PrizeCost;
            if (log.topShelf || log.ticketsCashed < TopShelfAt) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitFair.HomeHorseDef);
            if (def == null) return false;
            log.topShelf = true;
            Thing horse = ThingMaker.MakeThing(def);
            GenPlace.TryPlaceThing(def.Minifiable ? MinifyUtility.MakeMinified(horse) : horse, at, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(usedBy.DrawPos, map, "*THE TOP SHELF!*", 5f);
            Find.LetterStack.ReceiveLetter("The top shelf", usedBy.LabelShort + " has counted out ten more tickets from the drowned fairground, and that makes a hundred, ever, and somewhere a bell rang, the big brass one they ring at a fair when somebody wins the thing nobody wins.\n\nIt's the prize off the top shelf: a carousel horse, mid-gallop on its brass pole, cream and gold, that has stood up there over every other prize all these years for people to point at.", LetterDefOf.PositiveEvent, new LookTargets(usedBy));
            return true;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (parent.stackCount < PitFair.PrizeCost) return "It takes " + PitFair.PrizeCost + " tickets in one stack for a prize.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null || parent.stackCount < PitFair.PrizeCost) return;
                IntVec3 at = usedBy.PositionHeld;
                if (parent.stackCount == PitFair.PrizeCost) parent.Destroy(DestroyMode.Vanish); else parent.SplitOff(PitFair.PrizeCost).Destroy(DestroyMode.Vanish);
                try { if (TopShelf(usedBy, map, at)) return; }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the fair's top shelf: " + e, 81237112); }
                Thing prize = null; string what;
                int k = Rand.Range(0, 5);
                if (k == 0)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(PitFair.GoldfishDef);
                    prize = d != null ? ThingMaker.MakeThing(d) : null;
                    CompPitGoldfish c = prize != null ? prize.TryGetComp<CompPitGoldfish>() : null;
                    if (c != null) { c.wonTick = Find.TickManager.TicksGame; c.winner = usedBy.LabelShort; c.name = CompPitGoldfish.Names[Rand.Range(0, CompPitGoldfish.Names.Length)]; }
                    what = "a goldfish in a bag" + (c != null ? ", which " + usedBy.LabelShort + " has called " + c.name : "");
                }
                else if (k == 1)
                {
                    var made = new List<Thing>();
                    PitPost.Peel(made);
                    prize = made.Count > 0 ? made[0] : null;
                    CompPitStamp s = prize != null ? prize.TryGetComp<CompPitStamp>() : null;
                    what = "a drowned stamp" + (s != null && s.Name != null ? ", " + s.Name : "");
                }
                else
                {
                    string[] defs = { "Chocolate", "Beer", PitFair.JellyDef };
                    string[] words = { "a box of chocolates", "a crate of beer", "a stick of candyfloss coral" };
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defs[k - 2]);
                    if (d != null) { prize = ThingMaker.MakeThing(d); prize.stackCount = Math.Min(d.stackLimit, k == 4 ? 4 : 6); }
                    what = words[k - 2];
                }
                if (prize != null) GenPlace.TryPlaceThing(prize, at, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*a prize!*", 3f);
                Messages.Message(usedBy.LabelShort + " has counted out " + PitFair.PrizeCost + " tickets from the drowned fairground, damp and stuck together, and handed them over to nobody, and there on the table is the prize: " + what + ".", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] cashing in fair tickets: " + e, 81224097); }
        }
    }

    // THE DODGEM PLATE (round 1429). A whole dodgem porcupinefish, puffed, on a plate with a rubber bumper (OS_PitBumperPlate,
    // cooked at the pit sushi counter). Lying about it now and then goes "*bonk*" against whatever it is next to; whoever
    // eats it gets "my dinner bumped me" (+3) and a little laughter (joy).
    public class CompProperties_PitBumperPlate : CompProperties
    {
        public CompProperties_PitBumperPlate() { compClass = typeof(CompPitBumperPlate); }
    }

    public class CompPitBumperPlate : ThingComp
    {
        public const float BonkOdds = 0.08f, Laugh = 0.12f;

        public override void CompTickRare()
        {
            base.CompTickRare();
            if (parent.Spawned && Rand.Chance(BonkOdds)) MoteMaker.ThrowText(parent.DrawPos, parent.Map, Rand.Bool ? "*bonk*" : "*boing*", 2f);
        }

        public override void PostIngested(Pawn ingester)
        {
            base.PostIngested(ingester);
            try
            {
                if (ingester == null || ingester.RaceProps == null || !ingester.RaceProps.Humanlike) return;
                PitThoughts.Give(ingester, "OS_PitThought_BumperPlate");
                if (ingester.needs != null && ingester.needs.joy != null) ingester.needs.joy.GainJoy(Laugh, JoyKindDefOf.Social);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the dodgem plate: " + e, 81237111); }
        }
    }
}
