// THE DROWNED ROLLER RINK (round 860), a stratum below the unbottom. A roller rink sunk whole: an oval of pale maple
// boards gone soft and silvery (OS_PitRinkMaple), a rail worn smooth by hands, a mirrorball hanging dark from the
// roof, a rink organ with its pipes full of sea, and here and there a skate-hire counter with pairs of old skates in
// pigeonholes behind it (OS_PitFeature_SkateHire). By day roller stoats go about so low and smooth they seem on wheels,
// disco-ball dragonflies hover and turn overhead and organist lyrebirds play the organ; at night couples-skate sugar
// gliders go round hand in hand, skate-key crickets tighten what is loose, and the speed-skate wolf hunts the floor in
// circles. Very rarely the mirrorball arapaima turns over the rink, and everything on the floor is dancing.
// Redesign 23 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - SKATE HIRE (round 860). A diver who waits at a skate-hire counter (within Reach) CounterLooks looks is handed
//    a pair of skates across it, once a dive each (skatesFor): one of Pairs, one the colony has not been handed yet if
//    any (PitLog.skatesHired), with the name of whoever wore them last inked inside the tongue (OS_PitRinkSkates, new
//    art). They lace up and go once round the rink. OS_PitThought_LacedUp (+2). ErrorOnce 81224187 (PitHunt).
//  - THE COUPLES' SKATE (round 861). At night two divers within CoupleReach of a couples-skate sugar glider, both carrying
//    skates (OS_PitRinkSkates), once a dive (couplesSkated), are taken arm in arm round the rink while the lights go
//    down to one pink spot: OS_PitThought_CouplesSkate stage 0 (+3), stage 1 (+6) for two lovers, and
//    OS_PitThought_SkatedWithMe for each other (+8 opinion). Lovers are preferred if there are any. A diver there
//    without skates is shown the counter (*no skates?*).
//  - OUTSKATED (round 862). The first time in a dive that the speed-skate wolf would start after a diver carrying
//    skates, it does not: the diver laces up and the two of them go a lap of the rink flat out, and the diver wins, by
//    a nose (outskated). For LapTicks after (lapUntil, diver -> until) the wolf does not start after them
//    (PitRink.Outskated, in PitHunt). OS_PitThought_Outskated (+3). A diver without skates is fair game.
//  - THE SKATE KEY (round 863). At night a skate-key cricket that comes within KeyReach of a diver, once a dive each
//    (keyTightened), finds the loosest thing about them, the worn apparel or the weapon in hand with the least of its
//    hit points left (below KeyBelow), and tightens it, a turn of the key, back to whole. OS_PitThought_Tightened (+1).
//    Nothing loose: it tightens their laces and goes.
//  - THEIR SONG (round 864). By day an organist lyrebird that comes within OrganReach of a diver, once a dive each
//    (songPlayed), plays their song on the rink organ: one of Tunes, named for their childhood (their backstory's
//    title, or "a child" if none), the one they went round to as a child; they go round to it once more. Recreation
//    +SongJoy; OS_PitThought_TheirSong (+3). Each diver's song goes in PitLog.songsPlayed ("name|tune"), for the end.
//  - THE HOKEY-COKEY (round 865). By day, when HokeyDivers divers or more are within HokeyReach of a disco-ball dragonfly,
//    once a dive (hokeyDone), the organ strikes up the hokey-cokey and the whole floor joins in: in, out, in, out, shake
//    it all about, and turn around. For HokeyTicks (hokeyUntil) every hunter on the layer, dazzled by the spinning
//    spots, sees HokeySight as far (PitRink.Dazzled, in PitHunt's sight). Every diver within HokeyReach * 2 has
//    OS_PitThought_HokeyCokey (+3).
//  - THE RACE (round 866). By day a roller stoat that comes within CrabReach of a diver carrying skates, once a dive
//    each (raced), lines up beside them and they race a lap of the rink. The diver wins with a chance of their moving
//    capacity times RaceOdds (at most RaceMax): an enamel speed-skating badge pins itself to them (OS_PitSpeedBadge,
//    new art; PitLog.racesWon), OS_PitThought_RollerRace stage 1 (+3); else beaten by a stoat, fair and square, stage 0
//    (+1). A diver without skates is looked at, and the stoat rolls off.
//  - THE WRONG WAY ROUND (round 867). Everything on a rink goes round the same way, anticlockwise, and so does the
//    speed-skate wolf, which cannot turn the other way at speed. Every tick the rink notes where each diver is
//    (rinkLast) and which way round the middle of the layer they went since (rinkWay: -1 clockwise, the wrong way,
//    moved at least WayStep). The speed-skate wolf does not start after a diver going the wrong way round
//    (PitRink.WrongWayRound, in PitHunt); the first time a dive it saves someone (wrongWay), OS_PitThought_WrongWay
//    (+2) and a message.
//  - THE MIRRORBALL ARAPAIMA (round 868). When a diver comes within BallReach of the mirrorball arapaima, once a dive
//    (mirrorballDanced), it turns, and the whole floor fills with moving spots of light, and everything on it dances:
//    every diver within BallReach has recreation filled and OS_PitThought_LastDance (+4); every hunter within
//    BallReach * 1.5 is caught in the light and dances too, its hunt over (RecoverFromState). ErrorOnce 81224188.
//  - THE LAST SKATE (round 869, the rink finished). When the colony has been handed all sixteen pairs of skates
//    (PitLog.skatesHired), the next time a diver is on the layer the organ plays the last skate: every song it has
//    ever played for the colony (PitLog.songsPlayed), one after another, and everyone goes round, and then the lights
//    go down one by one. Every hunt on the layer ends; every colonist has OS_PitThought_LastSkate (+6 there, +3
//    elsewhere); a letter; and a diver is given the rink's little mirrorball, OS_PitMirrorball (Building_PitMirrorball,
//    new art): every evening at BallHour it turns by itself, and everyone awake in its room gains recreation (BallJoy)
//    and OS_PitThought_UnderTheMirrorball (+2). From then on nothing hunts on the rink (PitRink.Closed, in PitHunt).
//    PitLog.rinkClosed. ErrorOnce 81224189.
//  - SKATES AT HOME (round 1493). A pair of rink skates (OS_PitRinkSkates) can be used at home, "Lace up the rink
//    skates" (CompUseEffect_PitRinkSkates): the colonist laces up somebody else's skates and goes round and round the
//    room holding on to the furniture. SkateJoy recreation and OS_PitThought_SkatedAtHome (+2, a day), or stage 1 (+4)
//    if the rink's little mirrorball (OS_PitMirrorball) is in the same room. Once a day each (while the thought lasts).
//    The skates are not used up. ErrorOnce 81237250.
//  - PINNED ON (round 1549). The speed-skating badge (OS_PitSpeedBadge) can be pinned on at home, "Pin on the
//    speed-skating badge" (CompUseEffect_PitSpeedBadge; the badge is used up): the colonist wears it from then on,
//    OS_PitSpeedBadgePinned (a hediff, MoveSpeed +0.05), and OS_PitThought_SpeedBadgePinned (+1, ThoughtWorker_Hediff,
//    for as long as they wear it). One badge each. ErrorOnce 81237520.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitRink
    {
        public const string Key = "Rink", CounterDef = "OS_PitFeature_SkateHire", Floor = "OS_PitRinkMaple", WhaleDef = "Fish_Pit_MirrorballWhale";
        public const string SkatesDef = "OS_PitRinkSkates";
        public const float Reach = 1.5f;
        public const int CounterLooks = 2;
        public const string SquidDef = "Fish_Pit_CouplesSkateSquid";
        public const float CoupleReach = 3f;
        public const string SharkDef = "Fish_Pit_SpeedSkateShark";
        public const int LapTicks = 2500;
        public const string CuttleDef = "Fish_Pit_SkateKeyCuttle";
        public const float KeyReach = 2f, KeyBelow = 0.95f;
        public const string OrganistDef = "Fish_Pit_OrganistSnail";
        public const float OrganReach = 4f, SongJoy = 0.3f;
        public const string DiscoDef = "Fish_Pit_DiscoBallJelly";
        public const float HokeyReach = 5f, HokeySight = 0.5f;
        public const int HokeyDivers = 2, HokeyTicks = 2500;
        public const string CrabDef = "Fish_Pit_RollerCrab", BadgeDef = "OS_PitSpeedBadge";
        public const float CrabReach = 2f, RaceOdds = 0.6f, RaceMax = 0.85f;
        public const int WayStep = 2;
        public const float BallReach = 8f;
        public const string HomeBallDef = "OS_PitMirrorball";
        // what the organ plays: "{0}" is the diver's childhood, with "a" or "an"
        public static readonly string[] Tunes =
        {
            "the waltz they skated to on Saturday afternoons as {0}, slow, with a wobble in the middle where the organist always fluffs it",
            "the march the rink played to clear the floor at the end of the session, when they were {0} and never wanted to leave",
            "a song from the radio the summer they were {0}, that they had forgotten they knew every word of",
            "the birthday tune the rink played when they were {0}, with everyone's name in it, and this time only theirs",
            "the slow one, the last one, that they went round to as {0} while somebody waited at the rail with their coat",
            "a tune with no name that they went round to as {0} until they could do it without holding on",
        };

        // The pairs: "size and name inside|what they are like".
        public static readonly string[] Pairs =
        {
            "size 2, Little Bea|tiny white boots with pink pompoms on the laces, the toes scuffed grey from a great many falls",
            "size 4, Dotty|white boots with red wheels, a darned place on one heel, and a sweet wrapper still in the toe",
            "size 5, Mags & Tom|one pair between two names, the leather worn through where two people took turns",
            "size 6, Sister Agnes|plain black boots, very well kept, the wheels oiled, laced in a double knot",
            "size 7, the Flash|red racing boots with a lightning bolt painted down each side, the paint almost gone",
            "size 7, Ivy|cream boots with a little bell sewn on each lace that still rings, under the water",
            "size 8, Mr. Pettigrew|brown brogues somebody bolted to a skate plate, very carefully, with a spanner",
            "size 8, Ruth|white boots with the laces swapped for ribbons, blue on the left and green on the right",
            "size 9, Big Lenny|enormous black boots, the plates bent from carrying a great deal of weight very gracefully",
            "size 9, Coach|grey boots with a whistle on a string tied to one of them, and the whistle still works",
            "size 10, Fergus|boots with a hole worn in one toe from braking the wrong way for years",
            "size 3, nobody's|a pair with no name inside at all, very new, as if waiting for somebody who has not been born",
            "size 6, Rosa|gold-painted boots for the couples' skate, a little paper heart pinned inside one",
            "size 11, the Organist|boots that have hardly been skated in at all, from a person who was always at the organ",
            "size 5, June|white boots with a birthday badge pinned to the laces, the number worn off",
            "size 0, the Mirrorball|boots made entirely of little square mirrors, which nobody could ever have worn",
        };
        public static string Pair(int i) { string s = Pairs[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Like(int i) { string s = Pairs[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.rinkClosed && fin.skatesHired.Count >= Pairs.Length) { LastSkate(map, fin); return; }
            if (!mem.couplesSkated) CouplesSkate(map, mem);
            SkateKey(map, mem);
            TheirSong(map, mem);
            if (!mem.hokeyDone) Hokey(map, mem);
            Race(map, mem);
            Ways(map, mem);
            if (!mem.mirrorballDanced) Mirrorball(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CounterDef);
            if (def == null) return;
            List<Thing> counters = map.listerThings.ThingsOfDef(def);
            if (counters.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.skatesFor.Contains(p.thingIDNumber)) continue;
                Thing c = Near(counters, p.Position, Reach);
                if (c == null) { mem.counterNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.counterNear.TryGetValue(p.thingIDNumber, out n);
                mem.counterNear[p.thingIDNumber] = ++n;
                if (n < CounterLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*what size?*", 3f); continue; }
                mem.counterNear.Remove(p.thingIDNumber);
                mem.skatesFor.Add(p.thingIDNumber);
                Hire(p, c, map);
            }
        }

        // ---------------------------------------------------------------- skate hire (round 860)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Pairs.Length; i++) if (log == null || !log.skatesHired.Contains(Pair(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Pairs.Length);
        }

        static void Hire(Pawn p, Thing counter, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.skatesHired.Contains(Pair(i));
            if (isNew) log.skatesHired.Add(Pair(i));
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(SkatesDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_LacedUp");
            MoteMaker.ThrowText(counter.DrawPos, map, "*" + Pair(i) + "*", 4f);
            Messages.Message(p.LabelShort + " waited at the skate-hire counter of the drowned roller rink, and after a while a pair of skates was pushed across it through the hatch, though nobody was behind it: " + Pair(i) + ", " + Like(i) + ". They fitted. " + p.LabelShort + " laced them up and went once round the rink, slowly, holding the rail, and somewhere the organ started up." + (isNew ? " (" + log.skatesHired.Count + " of " + Pairs.Length + " pairs.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the couples' skate (round 861)
        public static int Skates(Pawn p)
        {
            int n = 0;
            if (p == null || p.inventory == null) return 0;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == SkatesDef) n += t.stackCount;
            return n;
        }

        static void CouplesSkate(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            foreach (Pawn s in squids)
            {
                var shod = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || !p.Position.InHorDistOf(s.Position, CoupleReach)) continue;
                    if (Skates(p) > 0) shod.Add(p);
                    else if (Rand.Chance(0.25f)) MoteMaker.ThrowText(s.DrawPos, map, "*no skates?*", 3f);
                }
                if (shod.Count < 2) continue;
                Pawn a = shod[0], b = shod[1];
                bool lovers = false;
                for (int i = 0; i < shod.Count && !lovers; i++)
                    for (int j = i + 1; j < shod.Count; j++)
                        if (LovePartnerRelationUtility.LovePartnerRelationExists(shod[i], shod[j])) { a = shod[i]; b = shod[j]; lovers = true; break; }
                mem.couplesSkated = true;
                Pawn[] two = { a, b };
                ThoughtDef od = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_SkatedWithMe");
                for (int i = 0; i < 2; i++)
                {
                    Pawn p = two[i], other = two[1 - i];
                    PitThoughts.Give(p, "OS_PitThought_CouplesSkate", lovers ? 1 : 0);
                    if (od != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(od, other);
                }
                MoteMaker.ThrowText(s.DrawPos, map, "*couples only*", 5f);
                Messages.Message("The lights in the drowned roller rink went down to one pink spot, and the organ slowed, and a pair of couples-skate sugar gliders came gliding up to " + a.LabelShort + " and " + b.LabelShort + " hand in hand and parted, and took one each, and the four of them went round the rink together, slowly, the gliders on the outside, " + a.LabelShort + " and " + b.LabelShort + " in the middle, holding hands" + (lovers ? ", as they have before, and will again." : ", which they had not meant to do, and did not let go of.") + " Couples only.", new LookTargets(a, b), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the last skate (round 869)
        static void LastSkate(Map map, PitLog log)
        {
            Pawn by = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) { by = p; break; }
            if (by == null) return;
            log.rinkClosed = true;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && f.InMentalState && f.MentalState != null) f.MentalState.RecoverFromState();
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastSkate", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeBallDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var songs = new List<string>();
            for (int i = log.songsPlayed.Count - 1; i >= 0 && songs.Count < 5; i--)
            {
                string s = log.songsPlayed[i];
                int k = s.IndexOf('|');
                songs.Add(k < 0 ? s : "for " + s.Substring(0, k) + ", " + s.Substring(k + 1));
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The last skate", "Every pair of skates the drowned roller rink had to hire, " + col + " has been handed now, all sixteen of them: Little Bea's, and Big Lenny's, and the pair with nobody's name in, and the pair made of mirrors that nobody could ever have worn.\n\nAnd the organ knew. The organist lyrebird turned round on its stool, its great tail spread, and looked at the floor, and began to play the last skate, which is every song at once, one after another, without stopping: " + (songs.Count > 0 ? string.Join("; ", songs.ToArray()) + (log.songsPlayed.Count > songs.Count ? "; and all the others" : "") : "every song anybody ever went round to") + ".\n\nEveryone went round. The roller stoats, and the dragonflies turning overhead, and the sugar gliders in their pairs, and the speed-skate wolf on the outside, quite slowly for once, and the divers in the middle, holding hands with whoever was next to them. Round, and round.\n\nThen the lights went down, one by one, from the far end, and the organ stopped in the middle of a bar, and somebody, nobody, unhooked the little mirrorball from over the snack bar and put it in " + by.LabelShort + "'s hands.\n\nAt home, every evening, it turns by itself, and the room it is in is full of moving spots of light.\n\nThe rink is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.rinkClosed;
        }

        // ---------------------------------------------------------------- the mirrorball arapaima (round 868)
        static void Mirrorball(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                var near = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, BallReach)) near.Add(p);
                if (near.Count == 0) continue;
                mem.mirrorballDanced = true;
                foreach (Pawn p in near)
                {
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                    PitThoughts.Give(p, "OS_PitThought_LastDance");
                }
                int calmed = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = a as FishPawn;
                    if (f == null || f.Dead || !f.InMentalState || f.MentalState == null || !f.Position.InHorDistOf(w.Position, BallReach * 1.5f)) continue;
                    try { f.MentalState.RecoverFromState(); calmed++; }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] PitRink.Mirrorball: " + e, 81224188); }
                }
                var names = new List<string>();
                foreach (Pawn p in near) names.Add(p.LabelShort);
                MoteMaker.ThrowText(w.DrawPos, map, "*the last dance*", 6f);
                Messages.Message("The mirrorball arapaima turned over the drowned roller rink, slowly, and the whole floor filled with moving spots of light, and everything on it was dancing whether it meant to or not: " + string.Join(", ", names.ToArray()) + ", the stoats, the dragonflies, the sugar gliders in their pairs" + (calmed > 0 ? ", and " + (calmed == 1 ? "the thing that had been hunting them" : calmed + " things that had been hunting them") + ", which forgot all about it" : "") + ". The last dance. Nobody wanted it to end.", new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the wrong way round (round 867)
        static void Ways(Map map, PitMapMemory mem)
        {
            IntVec3 mid = map.Center;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber, was;
                IntVec3 now = p.Position;
                if (mem.rinkLast.TryGetValue(id, out was))
                {
                    IntVec3 then = map.cellIndices.IndexToCell(was);
                    int dx = now.x - then.x, dz = now.z - then.z;
                    if (Math.Abs(dx) + Math.Abs(dz) >= WayStep)
                    {
                        int rx = then.x - mid.x, rz = then.z - mid.z;
                        int cross = rx * dz - rz * dx;
                        mem.rinkWay[id] = cross < 0 ? -1 : (cross > 0 ? 1 : 0);
                    }
                    else mem.rinkWay[id] = 0;
                }
                mem.rinkLast[id] = map.cellIndices.CellToIndex(now);
            }
        }

        public static bool WrongWayRound(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int way;
            if (mem == null || !mem.rinkWay.TryGetValue(d.thingIDNumber, out way) || way >= 0) return false;
            if (!mem.wrongWay.Contains(d.thingIDNumber))
            {
                mem.wrongWay.Add(d.thingIDNumber);
                PitThoughts.Give(d, "OS_PitThought_WrongWay");
                MoteMaker.ThrowText(f.DrawPos, map, "*wrong way round!*", 4f);
                Messages.Message("The speed-skate wolf came round the drowned roller rink and saw " + d.LabelShort + ", and came for them, and could not: " + d.LabelShort + " was going the wrong way round, and at that speed the wolf cannot turn against the floor. It went by them on the outside, close enough to touch, its yellow eyes glaring.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
            return true;
        }

        // ---------------------------------------------------------------- the race (round 866)
        static void Race(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.raced.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, CrabReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                if (Skates(p) == 0) { if (Rand.Chance(0.25f)) MoteMaker.ThrowText(c.DrawPos, map, "*no skates?*", 2f); continue; }
                mem.raced.Add(p.thingIDNumber);
                float moving = p.health != null && p.health.capacities != null ? p.health.capacities.GetLevel(PawnCapacityDefOf.Moving) : 1f;
                bool won = Rand.Chance(Math.Min(RaceMax, moving * RaceOdds));
                if (won)
                {
                    ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BadgeDef);
                    if (bd != null)
                    {
                        Thing t = ThingMaker.MakeThing(bd);
                        if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                    }
                    PitLog log = PitLog.Get;
                    if (log != null) log.racesWon++;
                }
                PitThoughts.Give(p, "OS_PitThought_RollerRace", won ? 1 : 0);
                MoteMaker.ThrowText(c.DrawPos, map, won ? "*photo finish*" : "*stoat by a whisker*", 4f);
                Messages.Message("A roller stoat in the drowned roller rink came rolling up beside " + p.LabelShort + " and looked at their skates and then at them, and they understood each other, and raced a lap of the rink, leaning into the turns, the organ going faster and faster. " + (won ? p.LabelShort + " won, just, and a little enamel badge, a winged wheel, was pinned to them by nobody." : "The stoat won, by a whisker, fair and square, and did a little war dance, round and round, and rolled off."), new LookTargets(p), won ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the hokey-cokey (round 865)
        static void Hokey(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            foreach (Pawn j in PitLido.Alive(map, DiscoDef))
            {
                int n = 0;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(j.Position, HokeyReach)) n++;
                if (n < HokeyDivers) continue;
                mem.hokeyDone = true;
                mem.hokeyUntil = Find.TickManager.TicksGame + HokeyTicks;
                var danced = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || !p.Position.InHorDistOf(j.Position, HokeyReach * 2f)) continue;
                    PitThoughts.Give(p, "OS_PitThought_HokeyCokey");
                    danced.Add(p.LabelShort);
                }
                MoteMaker.ThrowText(j.DrawPos, map, "*knees bend, arms stretch*", 5f);
                Messages.Message("The organ in the drowned roller rink struck up the hokey-cokey, and the disco-ball dragonfly over the floor began to turn, and " + string.Join(", ", danced.ToArray()) + " found they were doing it: in, out, in, out, shake it all about, and turn around, roller stoats and all. The spots of light went whirling round the walls, and for an hour nothing on the layer that hunts can see straight.", new LookTargets(j), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // the hunters, dazzled by the spinning spots after the hokey-cokey
        public static bool Dazzled(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && Find.TickManager.TicksGame < mem.hokeyUntil;
        }

        // ---------------------------------------------------------------- their song (round 864)
        static void TheirSong(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, OrganistDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.songPlayed.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, OrganReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.songPlayed.Add(p.thingIDNumber);
                string child = p.story != null && p.story.Childhood != null ? p.story.Childhood.TitleShortFor(p.gender) : null;
                if (string.IsNullOrEmpty(child)) child = "child";
                child = child.ToLower();
                string tune = string.Format(Tunes[Rand.Range(0, Tunes.Length)], Find.ActiveLanguageWorker != null ? Find.ActiveLanguageWorker.WithIndefiniteArticle(child) : "a " + child);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Math.Min(1f, p.needs.joy.CurLevel + SongJoy);
                PitLog log = PitLog.Get;
                if (log != null) log.songsPlayed.Add(p.LabelShort + "|" + tune);
                PitThoughts.Give(p, "OS_PitThought_TheirSong");
                MoteMaker.ThrowText(s.DrawPos, map, "*their song*", 4f);
                Messages.Message("The organist lyrebird at the drowned roller rink's organ saw " + p.LabelShort + " come onto the floor and spread its tail and began to play their song, exactly as they remembered it: " + tune + ". " + p.LabelShort + " went round to it once more, all the way, without holding on.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the skate key (round 863)
        static Thing Loosest(Pawn p)
        {
            Thing best = null;
            float worst = KeyBelow;
            var gear = new List<Thing>();
            if (p.apparel != null) foreach (Apparel a in p.apparel.WornApparel) gear.Add(a);
            if (p.equipment != null && p.equipment.Primary != null) gear.Add(p.equipment.Primary);
            foreach (Thing t in gear)
            {
                if (!t.def.useHitPoints || t.MaxHitPoints <= 0) continue;
                float f = (float)t.HitPoints / t.MaxHitPoints;
                if (f < worst) { worst = f; best = t; }
            }
            return best;
        }

        static void SkateKey(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.keyTightened.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, KeyReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.keyTightened.Add(p.thingIDNumber);
                Thing t = Loosest(p);
                MoteMaker.ThrowText(c.DrawPos, map, "*click, click*", 4f);
                if (t == null)
                {
                    Messages.Message("A skate-key cricket in the drowned roller rink went all over " + p.LabelShort + " in the dark looking for something loose, feelers going, and found nothing, and tightened their laces instead, and went.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                t.HitPoints = t.MaxHitPoints;
                PitThoughts.Give(p, "OS_PitThought_Tightened");
                Messages.Message("A skate-key cricket in the drowned roller rink went all over " + p.LabelShort + " in the dark, feelers going, the way you go over a skate before a race, and found the loosest thing about them, their " + t.LabelNoCount + ", and gave it a turn of the key, click, click, and it was whole again.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- outskated (round 862)
        public static bool Outskated(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            FishPawn fp = f as FishPawn;
            if (fp == null || fp.Fish == null || fp.Fish.defName != SharkDef) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            int now = Find.TickManager.TicksGame, until;
            if (mem.lapUntil.TryGetValue(d.thingIDNumber, out until) && now < until) return true;
            if (mem.outskated.Contains(d.thingIDNumber) || Skates(d) == 0) return false;
            mem.outskated.Add(d.thingIDNumber);
            mem.lapUntil[d.thingIDNumber] = now + LapTicks;
            PitThoughts.Give(d, "OS_PitThought_Outskated");
            MoteMaker.ThrowText(f.DrawPos, map, "*by a nose*", 5f);
            Messages.Message("The speed-skate wolf came round the turn of the drowned roller rink and saw " + d.LabelShort + ", and " + d.LabelShort + " had their skates on before it was halfway across the floor. They went a lap of the rink together, flat out, the wolf on the outside, leaning into the turns, and " + d.LabelShort + " won, by a nose. The wolf went on round, and round, and did not come back for them.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The rink's little mirrorball, at home (round 869): every evening at BallHour it turns, and its room dances.
    public class Building_PitMirrorball : Building
    {
        public const int BallHour = 20;
        public const float BallJoy = 0.25f;
        int lastDay = -1, nights;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osMirrorballDay", -1);
            Scribe_Values.Look(ref nights, "osMirrorballNights", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != BallHour) return;
                lastDay = day;
                nights++;
                MoteMaker.ThrowText(DrawPos, Map, "*sparkle*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(BallJoy, JoyKindDefOf.Social);
                    PitThoughts.Give(p, "OS_PitThought_UnderTheMirrorball");
                    there.Add(p.LabelShort);
                }
                if (there.Count > 0) Messages.Message("The little mirrorball from the drowned roller rink turned by itself, and the room filled with moving spots of light, and " + string.Join(", ", there.ToArray()) + (there.Count == 1 ? " was" : " were") + " dancing before they knew it.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the rink's mirrorball: " + e, 81224189); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Skates from the drowned rink: " + (log != null ? log.skatesHired.Count : 0) + " of " + PitRink.Pairs.Length + "\nSongs the organ played: " + (log != null ? log.songsPlayed.Count : 0) + "\nRaces won against stoats: " + (log != null ? log.racesWon : 0) + "\nEvenings it has turned: " + nights;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // A pair of rink skates, at home (round 1493): lace them up and go round the room, holding on to the furniture.
    public class CompUseEffect_PitRinkSkates : CompUseEffect
    {
        public const string ThoughtName = "OS_PitThought_SkatedAtHome";
        public const float SkateJoy = 0.25f;

        static bool SkatedToday(Pawn p)
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(ThoughtName);
            return th != null && p.needs != null && p.needs.mood != null && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(th) != null;
        }

        static Thing BallIn(Room room, Map map)
        {
            if (room == null || map == null || room.PsychologicallyOutdoors) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(PitRink.HomeBallDef);
            if (def == null) return null;
            foreach (Thing t in map.listerThings.ThingsOfDef(def)) if (t.Spawned && t.GetRoom() == room) return t;
            return null;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (SkatedToday(p)) return "Has been round in the skates already today; their ankles are still telling them about it.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                Room room = usedBy.Spawned ? usedBy.GetRoom() : null;
                Thing ball = BallIn(room, map);
                bool outside = room == null || room.PsychologicallyOutdoors;
                if (usedBy.needs != null && usedBy.needs.joy != null)
                {
                    JoyKindDef kind = DefDatabase<JoyKindDef>.GetNamedSilentFail("Gaming_Dexterity");
                    usedBy.needs.joy.GainJoy(SkateJoy, kind != null ? kind : JoyKindDefOf.Social);
                }
                PitThoughts.Give(usedBy, ThoughtName, ball != null ? 1 : 0);
                if (usedBy.Spawned) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.Map, ball != null ? "*sparkle*" : "*round and round*", 4f);
                string where = outside ? "round and round outside, wobbling on the bumps, arms out" : "round and round the room, holding on to the furniture, the wheels rumbling on the floor";
                Messages.Message(usedBy.LabelShort + " laced up a pair of skates from the drowned roller rink, somebody else's, with the name still inked inside the tongue, and went " + where + (ball != null ? "; and the little mirrorball from the rink turned over them once, by itself, though it was not evening, and the walls filled with moving spots of light." : ", humming the organ's tune under their breath.") + " They had forgotten they could do that.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the rink skates at home: " + e, 81237250); } catch { } }
        }
    }

    // The speed-skating badge, at home (round 1549): pinned on, and worn from then on, a winged wheel at the collar.
    public class CompUseEffect_PitSpeedBadge : CompUseEffect
    {
        public const string HediffName = "OS_PitSpeedBadgePinned";

        static bool Wearing(Pawn p)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(HediffName);
            return hd != null && p != null && p.health != null && p.health.hediffSet != null && p.health.hediffSet.HasHediff(hd);
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p == null || p.RaceProps == null || !p.RaceProps.Humanlike) return false;
            if (Wearing(p)) return "Already wears a speed-skating badge; one is enough, and two would look like boasting.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(HediffName);
                if (hd == null || usedBy.health == null || Wearing(usedBy)) return;
                usedBy.health.AddHediff(hd);
                if (usedBy.Spawned) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.Map, "*pinned on*", 4f);
                PitLog log = PitLog.Get;
                int won = log != null ? log.racesWon : 0;
                Messages.Message(usedBy.LabelShort + " pinned the little enamel badge from the drowned roller rink to their collar, the winged wheel, red and white, and stood a moment in front of the nearest reflective surface. They have been leaning into the corners ever since." + (won > 0 ? " (Races won against stoats: " + won + ".)" : ""), new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] pinning on the speed-skating badge: " + e, 81237520); } catch { } }
        }
    }
}
