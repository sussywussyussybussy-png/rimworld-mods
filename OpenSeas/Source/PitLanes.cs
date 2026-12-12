// THE DROWNED BOWLING ALLEY (round 970), a stratum below the unbottom. A bowling alley sunk whole: long maple lanes gone
// dull under the water (OS_PitLanesMaple), gutters either side, pins still standing at the far ends, a ball return, racks
// of balls, hired shoes in pigeonholes, and over every lane a scoreboard with an unfinished game chalked on it
// (OS_PitFeature_BowlingLane). By day tenpin cranes, ball dung beetles and shoe shrews; at night gutter coypus, score
// numbats banded like chalk, and the strike Cape buffalo, which hunts. Very rarely the perfect-game uintatherium,
// maple-pale, spotted red.
// Redesign 34 (9 Dec): these were a crab, a snail, a jelly, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - THE LAST FRAME (round 970). A diver who stands at the head of a lane (within Reach) LaneLooks looks, once a dive each
//    (bowledBy), finds a ball on the approach and an unfinished game on the scoreboard over it, one of Games, one the
//    colony has not finished yet if any (PitLog.gamesFinished), and bowls the last frame of it, the frame the water
//    stopped, and gets whoever it was what they needed. FrameJoy recreation and OS_PitThought_LastFrame (+3).
//  - THE GUTTER (round 971). A gutter coypu within GutterReach of something hunting a diver (a diver within GutterDanger of
//    it), once a dive each coypu (gutterUsed), shoves it into the gutter, and it goes the way a bad ball goes, the whole
//    length of the alley and out of sight among the pins at the far end: it is put down beside the lane farthest from
//    that diver, stunned for GutterStun ticks. A gutter ball.
//  - STRIKE (round 972). Tenpin cranes stand in rows like pins. When something hunting comes within StrikeReach of
//    StrikePins or more of them standing together (none of them knocked down yet this dive, pinsDown), they all go down
//    with a crash, and so does it, and so does everything else hunting within StrikeScatter: stunned for StrikeStun
//    ticks. Every diver within StrikeCheer sees it and gets StrikeJoy recreation. STRIKE.
//  - THE BALL RETURN (round 973). Whatever goes down a lane comes back up the return in the end. A diver who comes within
//    ReturnReach of a ball dung beetle, once a dive each (returnedTo), watches it come rolling its ball up the return to them, and with
//    it what they had lost on the way down: ReturnBlood off any blood loss, ReturnRest rest, and their breath back
//    (OS_PitThought_CameBack, +2).
//  - THE SCOREBOARD (round 974). A score numbat within ScoreReach of a diver, once a dive each diver (scoredBy), changes
//    the chalk bands on its back, slowly, and keeps the colony's score: one for every game finished, pledge redeemed, rescue thanked,
//    figure named, headline printed, call put through, skate hired, flavour tasted, sock paired and room key found, ever,
//    and ten for every stratum the colony has finished below the unbottom (ColonyScore). The diver reads it and is glad:
//    OS_PitThought_OnTheBoard, stage by score (+1 under ScoreGood, +2 under ScoreGreat, +3 above).
//  - HIRED SHOES (round 975). A shoe shrew within ShoeReach of a diver, once a dive each diver (shodBy), curls round their
//    feet like a pair of hired bowling shoes, red and cream: OS_PitShod for a while, light on the boards (MoveSpeed +0.3)
//    and quiet on them, so that anything hunting on the lanes sees a shod diver only ShodSight as well (Shod, a seen
//    multiplier in PitHunt).
//  - THE STRIKE BUFFALO (round 976). The strike Cape buffalo comes at what it hunts the way a ball comes down a lane, straight and
//    heavy and all at once, and like a ball it cannot turn. When it comes within RollReach of a diver who is on the move,
//    the diver steps aside, and it goes straight on past them RollPast cells and into whatever is there, stunned for
//    RollStun ticks. A diver who stands still is a pin. Each buffalo only once every RollCool ticks (rolledAt).
//  - THE PERFECT GAME (round 977). The first time a diver comes within WhaleReach of the perfect-game uintatherium in a dive
//    (perfectSeen), it goes the whole length of the alley in one long, straight, perfect roll, and every pin at the end of
//    every lane goes down at once, and every scoreboard chalks up a strike in its last frame: every diver on the layer
//    reads one, one each, one the colony has not finished yet if any (the quickest way through the sixteen), and
//    finishes it. FrameJoy and OS_PitThought_LastFrame for each.
//  - SETTING UP (round 978). Nobody reset the pins on the night the water came. A diver who comes within SetReach of a
//    tenpin crane knocked down in a strike (pinsDown), once a dive each diver (pinsSet), stands it and every other
//    knocked-down one within SetGather of it back up in a triangle, as the pin boys did, and they stay: they can take
//    another strike. SetJoy recreation.
//  - THE LAST GAME (round 979, the bowling alley finished). When the colony has finished all sixteen games
//    (PitLog.gamesFinished), the next time a diver is on the layer every pin on every lane stands up at once, and every
//    scoreboard is wiped clean, and the name on the last one, the game of the night the water came, the one rubbed out,
//    is chalked in again: the colony's. Every hunt on the layer ends; every diver there has their recreation filled; every
//    colonist has OS_PitThought_LastGame (+6 there, +3 elsewhere); a letter; and the diver who came in first is given the
//    alley's skittles, OS_PitHomeSkittles (Building_PitHomeSkittles, new art): every evening at PlayHour, if two or more
//    are awake in its room, they play a game of skittles, PlayJoy recreation each, and OS_PitThought_Skittles (+2), or +3
//    for whoever beats the house record, which it keeps. From then on nothing hunts in the bowling alley
//    (PitLanes.Closed, in PitHunt). PitLog.lanesClosed. ErrorOnce 81224255.
//  - Also (round 1517): The last game of the night the water came, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.gamesFinished at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - THE SEVEN-TEN SPLIT (round 1536). Two tenpin cranes standing (not knocked down) SplitMin to SplitMax apart are the
//    seven-ten split, the one nobody makes. A diver who is between them (in the middle of the line from one to the
//    other, within SplitLane of it, and not within SplitClear of either), once a dive each diver (splitBy), has made
//    the impossible spare: SplitJoy recreation, OS_PitThought_SevenTen (+3), and they are lucky for the rest of the
//    dive: the strike Cape buffalo goes on past them even when they stand still (RollPastThem). ErrorOnce 81237460.
//    Also: the score numbats' ColonyScore now counts every stratum built since the bowling alley (the hospital to the
//    canal, the tailor, chemist, barber and bandstand lists), and ten for each of those finished; ScoreGood and
//    ScoreGreat raised to match.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLanes
    {
        public const string Key = "Lanes", LaneDef = "OS_PitFeature_BowlingLane", Floor = "OS_PitLanesMaple", WhaleDef = "Fish_Pit_PerfectGameWhale";
        public const float Reach = 2f, FrameJoy = 0.15f, WhaleReach = 6f;
        public const int LaneLooks = 2;
        public const string GutterDef = "Fish_Pit_GutterEel";
        public const float GutterReach = 2.5f, GutterDanger = 8f;
        public const int GutterStun = 300;
        public const string PinDef = "Fish_Pit_TenpinCrab";
        public const float StrikeReach = 2f, StrikeScatter = 5f, StrikeCheer = 12f, StrikeJoy = 0.1f;
        public const int StrikePins = 3, StrikeStun = 400;
        public const string BallDef = "Fish_Pit_BallSnail";
        public const float ReturnReach = 1.5f, ReturnBlood = 0.3f, ReturnRest = 0.25f;
        public const string ScoreDef = "Fish_Pit_ScoreCuttle";
        public const float ScoreReach = 2f;
        public const int ScoreGood = 100, ScoreGreat = 300;
        public const string ShoeDef = "Fish_Pit_ShoeJelly", ShodDef = "OS_PitShod";
        public const float ShoeReach = 1.5f, ShodSight = 0.6f;
        public const string StrikeSharkDef = "Fish_Pit_StrikeShark";
        public const float RollReach = 2.5f;
        public const int RollPast = 8, RollStun = 240, RollCool = 1200;
        public const float SetReach = 2f, SetGather = 6f, SetJoy = 0.1f;
        public const float SplitMin = 4f, SplitMax = 9f, SplitLane = 1.5f, SplitClear = 1.5f, SplitJoy = 0.12f;
        public const string HomeDef = "OS_PitHomeSkittles";

        // "whose game|what they needed in the last frame": sixteen games the water stopped.
        public static readonly string[] Games =
        {
            "the Tuesday ladies' league final|a spare, to beat the postmen's wives by one pin",
            "two old brothers who had bowled each other every Friday for fifty years|a strike, for the elder to win at last, once",
            "a boy on his twelfth birthday|anything over a hundred, for the first time",
            "the fire station against the police|seven pins, for the fire station, who had never won",
            "a couple on their first evening out|nothing at all; they had stopped keeping score an hour before",
            "the alley's own owner, bowling alone after closing|the perfect game, which he was two frames from",
            "a grandmother who had never bowled before|to knock down one pin, any pin",
            "the night shift from the gasworks|a spare, so the loser would buy the chips",
            "a girl who bowled left-handed and was told not to|a strike, left-handed, in front of everybody",
            "the vicar and the publican|a tie, which is what they had both secretly hoped for",
            "a team of four sisters in matching shirts|the split, the seven-ten, which no sister had ever made",
            "a sailor home on leave|a turkey, three strikes running, to tell the ship about",
            "the school team against the teachers|nine pins, and the headmaster said he would let them off homework for a week",
            "a man bowling for his late wife, as she always had|her average, exactly, to the pin",
            "the champion of the county, going for the record|a strike, and the record was his",
            "the last game of the night the water came|nobody knows: the scoreboard was wiped clean, all but the name, and the name is rubbed out too"
        };

        public static string Whose(int i) { string s = Games[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Needed(int i) { string s = Games[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last game (the last of Games) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Games.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.gamesFinished.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.lanesClosed && Known(fin) >= Ordinary) { LastGame(map, fin); return; }
            if (!mem.perfectSeen) PerfectGame(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LaneDef);
            if (def == null) return;
            List<Thing> lanes = map.listerThings.ThingsOfDef(def);
            if (lanes.Count == 0) return;
            Gutters(map, mem, lanes);
            Strikes(map, mem);
            SetUp(map, mem);
            Split(map, mem);
            BallReturn(map, mem);
            Scoreboard(map, mem);
            Shoes(map, mem);
            RollPastThem(map, mem);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.bowledBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(lanes, p.Position, Reach);
                if (t == null) { mem.laneNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.laneNear.TryGetValue(p.thingIDNumber, out n);
                mem.laneNear[p.thingIDNumber] = ++n;
                if (n < LaneLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*chalk squeaks*", 3f); continue; }
                mem.laneNear.Remove(p.thingIDNumber);
                mem.bowledBy.Add(p.thingIDNumber);
                Bowl(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the last frame (round 970)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.gamesFinished.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Bowl(Pawn p, Thing lane, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.gamesFinished.Contains(Whose(i));
            if (isNew) log.gamesFinished.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FrameJoy;
            PitThoughts.Give(p, "OS_PitThought_LastFrame");
            MoteMaker.ThrowText(lane.DrawPos, map, "*CRASH*", 5f);
            Messages.Message(p.LabelShort + " found a ball on the approach of a lane in the drowned bowling alley, and over the lane a game chalked on the scoreboard, all but the last frame: " + Whose(i) + ", who needed " + Needed(i) + ". " + p.LabelShort + " bowled it for them, the frame the water stopped, slow and heavy down the drowned boards, and the pins went down, and the score chalked itself in." + (isNew ? " (" + Known(log) + " of " + Ordinary + " games.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the last game (round 979)
        static void LastGame(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.lanesClosed = true;
            if (!log.gamesFinished.Contains(Whose(Games.Length - 1))) log.gamesFinished.Add(Whose(Games.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLanes.LastGame: " + e, 81224255); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastGame", c.Map == map ? 1 : 0);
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
            MoteMaker.ThrowText(by.DrawPos, map, "*the last game*", 6f);
            Find.LetterStack.ReceiveLetter("The last game", col + " has finished every game on the scoreboards of the drowned bowling alley now, from the Tuesday ladies' league final to the county champion's record, and bowled the last frame of every one of them, the frame the water stopped, and got whoever it was what they needed.\n\nAnd when " + names.ToCommaList(true) + " came down, every pin on every lane stood up at once, with a sound like a whole alley taking a breath, and every scoreboard was wiped clean, as they are at closing. All but the last one: the game of the night the water came, whose name had been rubbed out. On that one, slowly, in chalk, somebody wrote a name in again, and it was " + col + "'s, and under it, in every frame, a strike.\n\nThe strike Cape buffalo lay down at the end of the farthest lane like a ball in the return and did not move. The shoe shrews curled up asleep in their pigeonholes. And in the rack where the balls are kept there was a little set of skittles that had not been there before, nine pins and a ball on a board, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every evening, whoever is about plays a game.\n\nThe bowling alley is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.lanesClosed;
        }

        // ---------------------------------------------------------------- the perfect game (round 977)
        static void PerfectGame(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.perfectSeen = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.gamesFinished.Contains(Whose(i));
                    if (isNew) log.gamesFinished.Add(Whose(i));
                    read.Add(p.LabelShort + " finished the game of " + Whose(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FrameJoy;
                    PitThoughts.Give(p, "OS_PitThought_LastFrame");
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*a perfect game*", 6f);
                Messages.Message("The perfect-game uintatherium went the whole length of the drowned bowling alley in one long, straight, perfect roll, maple-pale and spotted red, and at the end of every lane every pin went down at once, and every scoreboard chalked up a strike in its last frame, and everyone down there read one. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " games.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the gutter (round 971)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void Gutters(Map map, PitMapMemory mem, List<Thing> lanes)
        {
            List<Pawn> eels = PitLido.Alive(map, GutterDef);
            if (eels.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn e in eels)
            {
                if (mem.gutterUsed.Contains(e.thingIDNumber) || Hunting(e)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn h = null, d = null;
                foreach (Pawn a in hunters)
                {
                    if (!a.Spawned || !a.Position.InHorDistOf(e.Position, GutterReach)) continue;
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(a.Position, GutterDanger)) { d = p; break; }
                    if (d != null) { h = a; break; }
                }
                if (h == null) continue;
                Thing far = null;
                float fd = -1f;
                foreach (Thing l in lanes) { float dd = l.Position.DistanceToSquared(d.Position); if (dd > fd) { fd = dd; far = l; } }
                if (far == null) continue;
                Thing lane = far;
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(lane.Position, map, 3, x => x.Standable(map) && !lane.OccupiedRect().Contains(x) && x.GetFirstPawn(map) == null, out to)) continue;
                mem.gutterUsed.Add(e.thingIDNumber);
                try
                {
                    FleckMaker.ThrowDustPuff(h.Position, map, 1f);
                    h.Position = to;
                    h.Notify_Teleported(true, true);
                    if (h.stances != null) h.stances.stunner.StunFor(GutterStun, e, false, false);
                }
                catch (Exception ex) { try { Log.ErrorOnce("[Open Seas] PitLanes.Gutters: " + ex, 81224250); } catch { } }
                MoteMaker.ThrowText(lane.DrawPos, map, "*gutter ball*", 5f);
                Messages.Message("A gutter coypu in the drowned bowling alley came up under what was hunting " + d.LabelShort + " and shoved it into the gutter, and it went the way a bad ball goes, the whole length of the alley and out of sight among the pins at the far end, and lay there, stunned. A gutter ball.", new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- strike (round 972)
        static void Strikes(Map map, PitMapMemory mem)
        {
            List<Pawn> pins = PitLido.Alive(map, PinDef);
            if (pins.Count < StrikePins) return;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(a)) continue;
                var hit = new List<Pawn>();
                foreach (Pawn c in pins) if (!mem.pinsDown.Contains(c.thingIDNumber) && !Hunting(c) && c.Position.InHorDistOf(a.Position, StrikeReach)) hit.Add(c);
                if (hit.Count < StrikePins) continue;
                int stunned = 0;
                try
                {
                    foreach (Pawn c in hit)
                    {
                        mem.pinsDown.Add(c.thingIDNumber);
                        if (c.stances != null) c.stances.stunner.StunFor(StrikeStun, a, false, false);
                    }
                    foreach (Pawn b in map.mapPawns.AllPawnsSpawned)
                        if (Hunting(b) && b.Position.InHorDistOf(a.Position, StrikeScatter) && b.stances != null) { b.stances.stunner.StunFor(StrikeStun, a, false, false); stunned++; }
                    FleckMaker.ThrowDustPuff(a.Position, map, 2f);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLanes.Strikes: " + e, 81224251); } catch { } }
                var saw = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.Position.InHorDistOf(a.Position, StrikeCheer)) { if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += StrikeJoy; saw.Add(p.LabelShort); }
                MoteMaker.ThrowText(a.DrawPos, map, "*STRIKE!*", 6f);
                Messages.Message("Something hunting in the drowned bowling alley came barrelling into " + hit.Count + " tenpin cranes standing in a row, and they all went down with a crash of wings like a whole frame of pins, and so did it" + (stunned > 1 ? ", and so did everything else hunting near it" : "") + ". STRIKE." + (saw.Count > 0 ? " " + saw.ToCommaList(true) + " saw it, and could not help cheering." : ""), new LookTargets(a), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- setting up (round 978)
        static void SetUp(Map map, PitMapMemory mem)
        {
            if (mem.pinsDown.Count == 0) return;
            List<Pawn> pins = PitLido.Alive(map, PinDef);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.pinsSet.Contains(p.thingIDNumber)) continue;
                Pawn first = null;
                foreach (Pawn c in pins) if (mem.pinsDown.Contains(c.thingIDNumber) && c.Position.InHorDistOf(p.Position, SetReach)) { first = c; break; }
                if (first == null) continue;
                mem.pinsSet.Add(p.thingIDNumber);
                int n = 0;
                foreach (Pawn c in pins)
                    if (mem.pinsDown.Contains(c.thingIDNumber) && c.Position.InHorDistOf(first.Position, SetGather)) { mem.pinsDown.Remove(c.thingIDNumber); n++; }
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += SetJoy;
                MoteMaker.ThrowText(first.DrawPos, map, "*set up*", 4f);
                Messages.Message(p.LabelShort + " stood " + (n == 1 ? "a tenpin crane" : n + " tenpin cranes") + " back up in the drowned bowling alley, in a triangle, the way the pin boys did, since nobody reset the pins on the night the water came. " + (n == 1 ? "It stays" : "They stay") + " standing, ready for the next thing to come barrelling through.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the seven-ten split (round 1536)
        static void Split(Map map, PitMapMemory mem)
        {
            List<Pawn> pins = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.splitBy.Contains(p.thingIDNumber)) continue;
                if (pins == null)
                {
                    pins = new List<Pawn>();
                    foreach (Pawn c in PitLido.Alive(map, PinDef)) if (!Hunting(c) && !mem.pinsDown.Contains(c.thingIDNumber)) pins.Add(c);
                    if (pins.Count < 2) return;
                }
                Pawn a = null, b = null;
                for (int i = 0; i < pins.Count && a == null; i++)
                    for (int j = i + 1; j < pins.Count; j++)
                        if (Between(p.Position, pins[i].Position, pins[j].Position)) { a = pins[i]; b = pins[j]; break; }
                if (a == null) continue;
                mem.splitBy.Add(p.thingIDNumber);
                try
                {
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += SplitJoy;
                    PitThoughts.Give(p, "OS_PitThought_SevenTen");
                    MoteMaker.ThrowText(p.DrawPos, map, "*the seven-ten*", 5f);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLanes.Split: " + e, 81237460); } catch { } }
                int apart = (int)Math.Round(a.Position.DistanceTo(b.Position));
                Messages.Message(p.LabelShort + " went between two tenpin cranes standing " + apart + " cells apart in the drowned bowling alley, one at each far corner like the seven and the ten pin left after a bad first ball, and brushed neither, and up on the nearest scoreboard the chalk moved by itself and drew a spare, a little slash in the corner of the frame. The seven-ten split, the spare that nobody makes. " + p.LabelShort + " has made it, and is lucky for the rest of the dive: even the strike Cape buffalo will miss them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // Whether at is in the middle of the line from a to b (a split SplitMin to SplitMax wide), near the line, and clear of both pins.
        static bool Between(IntVec3 at, IntVec3 a, IntVec3 b)
        {
            float abx = b.x - a.x, abz = b.z - a.z;
            float len2 = abx * abx + abz * abz;
            if (len2 < SplitMin * SplitMin || len2 > SplitMax * SplitMax) return false;
            if (at.InHorDistOf(a, SplitClear) || at.InHorDistOf(b, SplitClear)) return false;
            float apx = at.x - a.x, apz = at.z - a.z;
            float t = (apx * abx + apz * abz) / len2;
            if (t < 0.25f || t > 0.75f) return false;
            float px = apx - t * abx, pz = apz - t * abz;
            return px * px + pz * pz <= SplitLane * SplitLane;
        }

        // ---------------------------------------------------------------- the ball return (round 973)
        static void BallReturn(Map map, PitMapMemory mem)
        {
            List<Pawn> balls = PitLido.Alive(map, BallDef);
            if (balls.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Dead || mem.returnedTo.Contains(p.thingIDNumber)) continue;
                Pawn b = null;
                for (int i = 0; i < balls.Count; i++) if (balls[i].Position.InHorDistOf(p.Position, ReturnReach)) { b = balls[i]; break; }
                if (b == null) continue;
                mem.returnedTo.Add(p.thingIDNumber);
                bool blood = false;
                try
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.BloodLoss);
                    if (h != null) { blood = true; h.Severity -= ReturnBlood; if (h.Severity <= 0.001f) p.health.RemoveHediff(h); }
                    if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += ReturnRest;
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLanes.BallReturn: " + e, 81224252); } catch { } }
                PitThoughts.Give(p, "OS_PitThought_CameBack");
                MoteMaker.ThrowText(b.DrawPos, map, "*rumble*", 4f);
                Messages.Message("A ball dung beetle in the drowned bowling alley came rolling its ball up the ball return to " + p.LabelShort + ", rumbling, the way the balls always come back, and with it came what " + p.LabelShort + " had lost on the way down: " + (blood ? "some of the blood, " : "") + "their breath, and their nerve. Whatever goes down comes back up the return, in the end.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the scoreboard (round 974)
        public static int ColonyScore()
        {
            PitLog l = PitLog.Get;
            if (l == null) return 0;
            int s = l.gamesFinished.Count + l.pledgesRedeemed.Count + l.rescuesThanked.Count + l.figuresNamed.Count + l.headlinesPrinted.Count
                + l.callsPut.Count + l.skatesHired.Count + l.flavoursTasted.Count + l.socksPaired.Count + l.roomKeys.Count;
            // Round 1536: and everything built since the bowling alley, which the board had never been told about.
            s += l.tunesHeard.Count + l.suitsMeasured.Count + l.remediesGiven.Count + l.stylesCut.Count + l.patientsDischarged.Count
                + l.forecastsRead.Count + l.noticesRead.Count + l.jobsDone.Count + l.boatsLaunched.Count + l.sacksGround.Count
                + l.potsFired.Count + l.slatesDone.Count + l.casksTapped.Count + l.cheesesUnwrapped.Count + l.coilsLaidOut.Count
                + l.jarsOpened.Count + l.boatsThrough.Count + l.birdsHome.Count;
            bool[] closed =
            {
                l.pawnshopClosed, l.fireStationClosed, l.waxworksClosed, l.printworksClosed, l.exchangeClosed, l.bandstandClosed,
                l.tailorClosed, l.chemistClosed, l.barberClosed, l.parlourClosed, l.rinkClosed, l.lanesClosed, l.hospitalClosed,
                l.weatherClosed, l.townHallClosed, l.garageClosed, l.boatyardClosed, l.millClosed, l.potteryClosed, l.smithyClosed,
                l.breweryClosed, l.dairyClosed, l.ropewalkClosed, l.apiaryClosed, l.canalClosed
            };
            for (int i = 0; i < closed.Length; i++) if (closed[i]) s += 10;
            return s;
        }

        static void Scoreboard(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = PitLido.Alive(map, ScoreDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.scoredBy.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (!Hunting(cuttles[i]) && cuttles[i].Position.InHorDistOf(p.Position, ScoreReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.scoredBy.Add(p.thingIDNumber);
                int score = ColonyScore();
                int stage = score < ScoreGood ? 0 : score < ScoreGreat ? 1 : 2;
                PitThoughts.Give(p, "OS_PitThought_OnTheBoard", stage);
                string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
                MoteMaker.ThrowText(c.DrawPos, map, "*" + score + "*", 5f);
                Messages.Message("A score numbat in the drowned bowling alley changed the chalk bands on its back for " + p.LabelShort + ", slowly, the way a scoreboard is kept, and they read the colony's score off its back: " + col + ", " + score + ". One for every game finished and pledge redeemed and rescue thanked and all the rest of it, down here, ever, and ten for every place below the unbottom the colony has seen to the end. " + (stage == 2 ? "A score to be proud of." : stage == 1 ? "A good score, and climbing." : "A start."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- hired shoes (round 975)
        static void Shoes(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = PitLido.Alive(map, ShoeDef);
            if (jellies.Count == 0) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ShodDef);
            if (hd == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.shodBy.Contains(p.thingIDNumber)) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, ShoeReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.shodBy.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLanes.Shoes: " + e, 81224253); } catch { } }
                MoteMaker.ThrowText(p.DrawPos, map, "*size nine*", 4f);
                Messages.Message("A pair of shoe shrews in the drowned bowling alley ran up and curled round " + p.LabelShort + "'s feet, one on each, like a pair of hired bowling shoes, red and cream, a size too big, as they always are. " + p.LabelShort + " is light and quiet on the boards in them, for a while: anything hunting on the lanes will hardly hear them coming.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the strike buffalo (round 976)
        static void RollPastThem(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, StrikeSharkDef);
            if (sharks.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn s in sharks)
            {
                if (!Hunting(s)) continue;
                int last;
                if (mem.rolledAt.TryGetValue(s.thingIDNumber, out last) && now - last < RollCool) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && p.pather != null && (p.pather.Moving || mem.splitBy.Contains(p.thingIDNumber)) && p.Position.InHorDistOf(s.Position, RollReach)) { d = p; break; }
                if (d == null) continue;
                IntVec3 dir = d.Position - s.Position;
                float len = dir.LengthHorizontal;
                if (len < 0.5f) dir = new IntVec3(1, 0, 0);
                float k = (len + RollPast) / Math.Max(len, 1f);
                IntVec3 aim = new IntVec3(s.Position.x + (int)Math.Round(dir.x * k), 0, s.Position.z + (int)Math.Round(dir.z * k));
                Pawn shark = s, diver = d;
                IntVec3 to;
                if (!CellFinder.TryFindRandomCellNear(aim, map, 2, c => c.InBounds(map) && c.Standable(map) && c.GetFirstPawn(map) == null && c.DistanceToSquared(diver.Position) > 4, out to)) continue;
                mem.rolledAt[s.thingIDNumber] = now;
                try
                {
                    FleckMaker.ThrowDustPuff(s.Position, map, 1f);
                    s.Position = to;
                    s.Notify_Teleported(true, true);
                    FleckMaker.ThrowDustPuff(to, map, 1.5f);
                    if (s.stances != null) s.stances.stunner.StunFor(RollStun, d, false, false);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLanes.RollPastThem: " + e, 81224254); } catch { } }
                MoteMaker.ThrowText(d.DrawPos, map, "*whoosh*", 4f);
                bool lucky = !d.pather.Moving;
                Messages.Message("The strike Cape buffalo came at " + d.LabelShort + " the way a ball comes down a lane, straight and heavy and all at once, and " + (lucky ? d.LabelShort + " did not even move, and it missed them anyway, the way a ball misses the one pin left standing after a split, and went" : d.LabelShort + ", who was on the move, stepped aside, and it went") + " straight on past them and into whatever was there, CRASH, and lay among it, stunned. A ball cannot turn." + (lucky ? " (Whoever makes the seven-ten is lucky all dive.)" : " (A diver who stands still is a pin.)"), new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static float Shod(Pawn d, Pawn f, Map map)
        {
            if (d == null || map == null || d.health == null) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ShodDef);
            return hd != null && d.health.hediffSet.HasHediff(hd) ? ShodSight : 1f;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The alley's skittles, given at the last game (round 979).
    public class Building_PitHomeSkittles : Building
    {
        public const int PlayHour = 19, Pins = 9;
        public const float PlayJoy = 0.15f;
        int lastDay = -1, games, best = -1;
        string bestBy;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeSkittlesDay", -1);
            Scribe_Values.Look(ref games, "osHomeSkittlesGames", 0);
            Scribe_Values.Look(ref best, "osHomeSkittlesBest", -1);
            Scribe_Values.Look(ref bestBy, "osHomeSkittlesBestBy", null);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != PlayHour) return;
                lastDay = day;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var players = new List<Pawn>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Awake() && p.GetRoom() == room) players.Add(p);
                if (players.Count < 2) return;
                games++;
                Pawn top = null;
                int topScore = -1;
                var scores = new List<string>();
                foreach (Pawn p in players)
                {
                    int n = 0;
                    for (int ball = 0; ball < 3; ball++) n += Rand.RangeInclusive(0, Pins);
                    if (Rand.Chance(0.05f)) n = Pins * 3;
                    scores.Add(p.LabelShort + " " + n);
                    if (n > topScore) { topScore = n; top = p; }
                }
                bool record = topScore > best;
                if (record) { best = topScore; bestBy = top.LabelShort; }
                foreach (Pawn p in players)
                {
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += PlayJoy;
                    PitThoughts.Give(p, "OS_PitThought_Skittles", record && p == top ? 1 : 0);
                }
                MoteMaker.ThrowText(DrawPos, Map, topScore >= Pins * 3 ? "*all nine, three times*" : "*clatter*", 4f);
                Messages.Message("After supper " + players.Count + " of them set up the skittles from the drowned bowling alley and played a game: " + string.Join(", ", scores.ToArray()) + ". " + (record ? top.LabelShort + " set a new house record, " + topScore + ", and it was chalked on the board." : "The house record stands: " + best + ", " + bestBy + "."), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the alley's skittles: " + e, 81237013); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Games played: " + games + (best >= 0 ? "\nHouse record: " + best + " (" + bestBy + ")" : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
