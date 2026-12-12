// THE DROWNED TELEPHONE EXCHANGE (round 920), a stratum below the unbottom. A telephone exchange sunk whole: brown
// linoleum worn through where the operators' stools stood (OS_PitExchangeLino), a long room of switchboards gone green
// with brass jacks in rows and the cords still plugged in (OS_PitFeature_Switchboard), headsets on the backs of high
// stools, a little lamp over every jack, a supervisor's desk on a dais and a wall of swollen directories. By day jack
// woodpeckers poke their bills into the jacks, cord velvet worms trail their cords along the boards and bakelite
// jerboas hop along the desks; at night dial kinkajous turn slowly where they hang by their tails, lamp nightjars light
// up row by row, and the party-line serval hunts the exchange, listening. Very rarely the trunk-call macrauchenia
// calls along the switchboards from very far away.
// Redesign 29 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A CALL PUT THROUGH (round 920). A diver who sits at a switchboard (within Reach) CallLooks looks, once a dive each
//    (calledFor), finds a lamp lighting over a jack, and a call coming in from somebody who rang long ago and never got
//    through: one of Calls, one the colony has not put through yet if any (PitLog.callsPut). They put it through, at
//    last, and hear what was said. CallJoy recreation and OS_PitThought_PutThrough (+3).
//  - CROSSED LINES (round 921). A hunter that comes within CordReach of a cord velvet worm while a diver is within
//    CordWatch has the worm shoot one of its sticky cords into it, and gets a crossed line: it is put through to somewhere
//    else entirely. Its hunt ends (RecoverFromState) and it goes off across the exchange to a place at least
//    WrongWay from the diver, as if somebody there had asked for it. Each worm crosses one line a dive (crossedUsed).
//    ErrorOnce 81224217.
//  - HOLD THE LINE (round 922). At night a hunter that comes within HoldReach of a dial kinkajou while a diver is within
//    HoldWatch has the kinkajou turn slowly round on its tail in front of it like a dial going back, and say, in an operator's voice,
//    hold the line, please: and it holds. Its hunt ends (RecoverFromState) and for HoldTicks it will not start another
//    on anyone (holdUntil; PitExchange.OnHold, per hunter, in PitHunt), waiting to be put through, listening to a
//    little tune. Each kinkajou holds one hunter a dive (holdUsed). ErrorOnce 81224218.
//  - THE LAMPS (round 923). At night a diver who comes within LampReach of a lamp nightjar, once a dive each nightjar
//    (lampUsed), sees it light up row by row, and then every lamp on every switchboard in the exchange lights at once,
//    as if all the calls in the world were coming in, and in their amber light the diver can see everything lying in
//    wait within LampShow of them: anything hidden there is revealed (PitAmbush.Reveal), and everything hunting or
//    hiding there is pointed out to them, in a warning that names it. ErrorOnce 81224219.
//  - A CALL HOME (round 924). By day a diver who comes within SnailReach of a bakelite jerboa, once a dive each
//    (calledHome), picks it up, as you would a receiver, and holds its ear to their ear, and hears it ringing at home, and
//    somebody picks up: the colonist on another map who thinks best of them (OpinionOf), or anyone up there. They talk
//    for a minute about nothing much. OS_PitThought_CallHome: +3 for the diver (stage 0), +3 for whoever answered
//    (stage 1). If nobody is up there, it rings and rings, and the diver puts the jerboa down gently.
//  - LISTENING IN (round 925). The party-line serval hunts by ear: it hears everything that is said in the exchange.
//    A diver going about their business, chatting, humming, muttering to themselves, is heard from ListenLoud times
//    as far as they would be seen; a diver who keeps quiet (drafted: on business, saying nothing) is heard only
//    ListenQuiet as far (PitExchange.Listening, per pair, in PitHunt's seen; only the party-line serval). The first time
//    one is hunting on the layer in a dive (listenWarned), the divers are told: it is listening; keep quiet.
//  - PUT THROUGH TO SOMEWHERE BETTER (round 926). A diver who comes within JackReach of a jack woodpecker while something is
//    hunting within JackDanger of them, once a dive each woodpecker (jackUsed), has the woodpecker plug its bill into
//    the nearest jack, click: and the diver is put through, as a call is, to somewhere better. They are moved, at once,
//    to a cell they can reach within JackHop of where they stood and at least JackClear from every hunter on the layer.
//    If there is nowhere better, the woodpecker unplugs and nothing happens. ErrorOnce 81224220.
//  - THE ENGAGED TONE (round 927). A diver who has just put a call through stays on the line for EngagedTicks
//    (engagedUntil), and while they are on it, and still within EngagedStay of a switchboard, nothing can start a hunt
//    on them: whatever tries to get through to them gets the engaged tone, brr-brr, brr-brr, and has to try again later
//    (PitExchange.Engaged, per diver, in PitHunt). Once a dive each diver, as the call is.
//  - THE TRUNK CALL (round 928). The first time a diver comes within WhaleReach of the trunk-call macrauchenia in a dive
//    (trunkCalled), it calls, from very far away, along every switchboard in the exchange at once, and every lamp lights:
//    a trunk call, with a call on it for every diver on the layer. Each of them hears one (one the colony has not put
//    through yet, if any: the quickest way through the sixteen), gets CallJoy and OS_PitThought_PutThrough, and their
//    line is engaged for EngagedTicks as if they had put it through themselves.
//  - THE LAST CALL (round 929, the exchange finished). When the colony has put all sixteen calls through
//    (PitLog.callsPut), the next time a diver is on the layer every lamp on every switchboard lights at once and then
//    goes out, one by one, until there is only one left: the last call, the one that was put in on the night the water
//    came and has been waiting on the board ever since, and it is for the colony. Every hunt on the layer ends; every
//    diver there has their recreation filled; every colonist has OS_PitThought_LastCall (+6 there, +3 elsewhere); a
//    letter; and a diver is given a candlestick telephone, OS_PitHomeTelephone (Building_PitHomeTelephone, new art):
//    every day at Building_PitHomeTelephone.RingHour it rings, and whoever is awake in its room picks up, and it is a
//    colonist who is away (the one who thinks best of them), who has OS_PitThought_HomeCall too, or, if nobody is away,
//    one of the exchange's old calls, still coming through (OS_PitThought_HomeCall, +2). From then on nothing hunts in
//    the exchange (PitExchange.Closed, in PitHunt). PitLog.exchangeClosed. ErrorOnce 81224221.
//  - CALL WAITING (round 1520). A diver still on the line (engagedUntil) who stays within EngagedStay of a switchboard
//    for WaitLooks checks running hears the pips of a second call waiting, once a dive each (waited; waitNear counts the
//    checks, and resets if they leave the boards). They put that one through too: one of Calls the colony has not put
//    through yet if any (PitLog.callsPut, so it counts towards the sixteen), CallJoy and OS_PitThought_CallWaiting
//    (+2), and their line is engaged for EngagedTicks again. A trunk call engages the line too, so it counts.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitExchange
    {
        public const string Key = "Exchange", BoardDef = "OS_PitFeature_Switchboard", Floor = "OS_PitExchangeLino", WhaleDef = "Fish_Pit_TrunkCallWhale";
        public const float Reach = 1.5f, CallJoy = 0.15f;
        public const int CallLooks = 2;
        public const string JellyDef = "Fish_Pit_CordJelly";
        public const float CordReach = 3f, CordWatch = 12f, WrongWay = 20f;
        public const string SquidDef = "Fish_Pit_DialSquid";
        public const float HoldReach = 3f, HoldWatch = 12f;
        public const int HoldTicks = 7500;
        public const string CuttleDef = "Fish_Pit_LampCuttle";
        public const float LampReach = 3f, LampShow = 25f;
        public const string SnailDef = "Fish_Pit_BakeliteSnail";
        public const float SnailReach = 1.5f;
        public const string SharkDef = "Fish_Pit_PartyLineShark";
        public const float ListenLoud = 1.5f, ListenQuiet = 0.5f;
        public const string CrabDef = "Fish_Pit_JackCrab";
        public const float JackReach = 1.5f, JackDanger = 12f, JackClear = 20f;
        public const int JackHop = 30;
        public const int EngagedTicks = 2500;
        public const float EngagedStay = 3f;
        public const float WhaleReach = 6f;
        public const string HomeDef = "OS_PitHomeTelephone";
        public const int WaitLooks = 4;

        // "who rang|what they wanted to say": sixteen calls from people who rang long ago and never got through.
        public static readonly string[] Calls =
        {
            "a woman ringing from a call box by the sea|to say the train was late, and not to wait up, and that she loved him",
            "a boy ringing his grandmother|to say he had passed, he had passed, he had passed",
            "a doctor ringing a farmhouse at night|to say it was a girl, and both of them were well",
            "a man ringing the fire station|to say it was all right after all, it was only the toast",
            "somebody ringing a wrong number|who stayed on the line anyway, and talked about the weather for twenty minutes",
            "a sailor ringing from the docks|to say he was home, he was home, put the kettle on",
            "an old man ringing his brother|after thirty years, to say he was sorry, and he was",
            "a girl ringing the wireless station|with a request for her mother's birthday",
            "a shopkeeper ringing a supplier|to cancel the order for umbrellas, because it had stopped raining at last",
            "a woman ringing the hospital|to ask how he was, and the answer was: better",
            "a child ringing the speaking clock|over and over, just to hear the lady's voice",
            "a man ringing the newspaper|to say the cat had come home, and could they take the notice out",
            "a mother ringing a boarding house|to say happy birthday, and that the parcel was on its way",
            "somebody ringing the exchange itself|just to say thank you, to all the girls, for everything",
            "a voice ringing from nowhere anyone could trace|asking for a number that was never in the book",
            "The Last Call|which was put in on the night the water came, and is still waiting on the board",
        };
        public static string Caller(int i) { string s = Calls[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Said(int i) { string s = Calls[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The Last Call (the last of Calls) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Calls.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.callsPut.Contains(Caller(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.exchangeClosed && Known(fin) >= Ordinary) { LastCall(map, fin); return; }
            CrossedLines(map, mem);
            HoldTheLine(map, mem);
            Lamps(map, mem);
            CallHome(map, mem);
            if (!mem.listenWarned) ListenWarn(map, mem);
            JackCrabs(map, mem);
            if (!mem.trunkCalled) TrunkCall(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            CallWaiting(map, mem, boards);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.calledFor.Contains(p.thingIDNumber)) continue;
                Thing t = Near(boards, p.Position, Reach);
                if (t == null) { mem.callNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.callNear.TryGetValue(p.thingIDNumber, out n);
                mem.callNear[p.thingIDNumber] = ++n;
                if (n < CallLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*brrring*", 3f); continue; }
                mem.callNear.Remove(p.thingIDNumber);
                mem.calledFor.Add(p.thingIDNumber);
                PutThrough(p, t, map);
            }
        }

        // ---------------------------------------------------------------- the last call (round 929)
        static void LastCall(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.exchangeClosed = true;
            if (!log.callsPut.Contains(Caller(Calls.Length - 1))) log.callsPut.Add(Caller(Calls.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitExchange.LastCall: " + e, 81224221); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastCall", c.Map == map ? 1 : 0);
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
            MoteMaker.ThrowText(by.DrawPos, map, "*the last call*", 6f);
            Find.LetterStack.ReceiveLetter("The last call", col + " has put through every call that was waiting on the boards of the drowned telephone exchange now, all fifteen of them, from the woman in the call box by the sea to the sailor home from the docks, every one of them said at last to somebody.\n\nAnd when " + string.Join(", ", names.ToArray()) + " came down, every lamp on every switchboard in the exchange lit at once, hundreds of them, amber in the dark water, and then went out, one by one, down the long room, until there was only one left. It was the last call: the one that was put in on the night the water came, and was still waiting on the board.\n\nIt was for " + col + ". " + by.LabelShort + " sat down and put on the headset and put it through, and on the line there was nobody, only the sound of a great many people, very far off, all saying at once, thank you, thank you, it's all right now, you can hang up.\n\nThe cord velvet worms coiled their cords. The dial kinkajous stopped turning. The party-line serval laid down its great ears, click, and did not hunt anyone. And on the supervisor's desk there was a telephone, an old candlestick one in black and brass, with its cord neatly wound, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every day, it rings.\n\nThe exchange is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.exchangeClosed;
        }

        // ---------------------------------------------------------------- a call put through (round 920)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.callsPut.Contains(Caller(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void PutThrough(Pawn p, Thing board, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.callsPut.Contains(Caller(i));
            if (isNew) log.callsPut.Add(Caller(i));
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem != null) mem.engagedUntil[p.thingIDNumber] = Find.TickManager.TicksGame + EngagedTicks;
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += CallJoy;
            PitThoughts.Give(p, "OS_PitThought_PutThrough");
            MoteMaker.ThrowText(board.DrawPos, map, "*putting you through*", 4f);
            Messages.Message(p.LabelShort + " sat down at a switchboard in the drowned telephone exchange and put on the headset hanging there, and after a while a lamp lit over one of the jacks, and there was a call coming in: " + Caller(i) + ", who rang long ago and never got through. " + p.LabelShort + " took up a plug and put it through, at last, and heard it said: " + Said(i) + "." + (isNew ? " (" + Known(log) + " of " + Ordinary + " calls.)" : "") + " For a while, as long as " + p.LabelShort + " stays at the switchboards, the line is engaged: nothing can get through to them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- call waiting (round 1520)
        static void CallWaiting(Map map, PitMapMemory mem, List<Thing> boards)
        {
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (mem.waited.Contains(id)) continue;
                int until;
                if (p.Downed || !mem.engagedUntil.TryGetValue(id, out until) || now >= until) { mem.waitNear.Remove(id); continue; }
                Thing t = Near(boards, p.Position, EngagedStay);
                if (t == null) { mem.waitNear.Remove(id); continue; }
                int n;
                mem.waitNear.TryGetValue(id, out n);
                mem.waitNear[id] = ++n;
                if (n < WaitLooks) { if (n == WaitLooks - 1) MoteMaker.ThrowText(t.DrawPos, map, "*pip-pip... pip-pip*", 3f); continue; }
                mem.waitNear.Remove(id);
                mem.waited.Add(id);
                int i = Pick();
                PitLog log = PitLog.Get;
                bool isNew = log != null && !log.callsPut.Contains(Caller(i));
                if (isNew) log.callsPut.Add(Caller(i));
                mem.engagedUntil[id] = now + EngagedTicks;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += CallJoy;
                PitThoughts.Give(p, "OS_PitThought_CallWaiting");
                MoteMaker.ThrowText(t.DrawPos, map, "*call waiting*", 4f);
                Messages.Message(p.LabelShort + " was still on the line at a switchboard in the drowned telephone exchange when there came a pip-pip in the headset: call waiting. A second lamp had lit beside the first. " + p.LabelShort + " stayed put, took up another plug and put that one through too: " + Caller(i) + ", who rang long ago and never got through. And they heard it said: " + Said(i) + "." + (isNew ? " (" + log.callsPut.Count + " of " + Calls.Length + " calls.)" : "") + " The line is engaged a while longer.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- crossed lines (round 921)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void CrossedLines(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn j in jellies)
            {
                if (mem.crossedUsed.Contains(j.thingIDNumber)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn f = null;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(j.Position, CordReach)) { f = hunters[i]; break; }
                if (f == null) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(f.Position, CordWatch)) { d = p; break; }
                if (d == null) continue;
                mem.crossedUsed.Add(j.thingIDNumber);
                hunters.Remove(f);
                Pawn diver = d;
                try
                {
                    f.MentalState.RecoverFromState();
                    IntVec3 away;
                    if (CellFinder.TryFindRandomCellNear(f.Position, map, 40, c => c.Standable(map) && !c.InHorDistOf(diver.Position, WrongWay), out away) && f.jobs != null)
                        f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, away), JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitExchange.CrossedLines: " + e, 81224217); } catch { } }
                MoteMaker.ThrowText(f.DrawPos, map, "*wrong number*", 4f);
                Messages.Message("A cord velvet worm in the drowned telephone exchange shot one of its sticky cords into " + f.LabelShort + " as it came for " + d.LabelShort + ", click, and it got a crossed line: it was put through to somewhere else entirely, and went off across the exchange to see who had asked for it. Nobody had. It is a wrong number, and it will be a while working that out.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- hold the line (round 922)
        static void HoldTheLine(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            if (squids.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn s in squids)
            {
                if (mem.holdUsed.Contains(s.thingIDNumber)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn f = null;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(s.Position, HoldReach)) { f = hunters[i]; break; }
                if (f == null) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(f.Position, HoldWatch)) { d = p; break; }
                if (d == null) continue;
                mem.holdUsed.Add(s.thingIDNumber);
                mem.holdUntil[f.thingIDNumber] = Find.TickManager.TicksGame + HoldTicks;
                hunters.Remove(f);
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitExchange.HoldTheLine: " + e, 81224218); } catch { } }
                MoteMaker.ThrowText(s.DrawPos, map, "*hold the line, please*", 4f);
                Messages.Message("A dial kinkajou hanging by its tail turned slowly round in front of " + f.LabelShort + " as it came for " + d.LabelShort + " through the drowned telephone exchange, the way a dial goes back after a number, and said, in an operator's voice, very politely: hold the line, please. And it held. It is waiting to be put through, listening to a little tune, and it will not be hunting anyone for some hours yet.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the lamps (round 923)
        static void Lamps(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn c in cuttles)
            {
                if (mem.lampUsed.Contains(c.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, LampReach)) { d = p; break; }
                if (d == null) continue;
                mem.lampUsed.Add(c.thingIDNumber);
                var shown = new List<Thing>();
                var names = new List<string>();
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (!(a is FishPawn) || a.Dead || a.Faction != null || !a.Position.InHorDistOf(d.Position, LampShow)) continue;
                    bool hidden = false;
                    try { hidden = PitAmbush.Hidden(a); if (hidden) PitAmbush.Reveal(a); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitExchange.Lamps: " + e, 81224219); } catch { } }
                    if (!hidden && !Hunting(a)) continue;
                    shown.Add(a);
                    names.Add(a.LabelShort + (hidden ? " (lying in wait)" : " (hunting)"));
                }
                MoteMaker.ThrowText(c.DrawPos, map, "*every lamp at once*", 5f);
                if (shown.Count == 0)
                {
                    Messages.Message("A lamp nightjar lit up row by row in front of " + d.LabelShort + " in the drowned telephone exchange, and then every lamp on every switchboard lit at once, amber, all the way down the room, as if all the calls in the world were coming in; and in that light there was nothing anywhere near them lying in wait. They could see that for themselves.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                    continue;
                }
                shown.Insert(0, d);
                Messages.Message("A lamp nightjar lit up row by row in front of " + d.LabelShort + " in the drowned telephone exchange, and then every lamp on every switchboard lit at once, amber, all the way down the room, as if all the calls in the world were coming in; and in that light " + d.LabelShort + " could see everything that was out there: " + string.Join(", ", names.ToArray()) + ".", new LookTargets(shown), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // ---------------------------------------------------------------- a call home (round 924)
        static void CallHome(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.calledHome.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, SnailReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.calledHome.Add(p.thingIDNumber);
                Pawn home = null; int best = int.MinValue;
                foreach (Pawn h in PawnsFinder.AllMaps_FreeColonistsSpawned)
                {
                    if (h.Map == map || h.Dead || h.Downed) continue;
                    int o = h.relations != null ? h.relations.OpinionOf(p) : 0;
                    if (home == null || o > best) { home = h; best = o; }
                }
                MoteMaker.ThrowText(s.DrawPos, map, "*brrring, brrring*", 4f);
                if (home == null)
                {
                    Messages.Message(p.LabelShort + " picked up a bakelite jerboa in the drowned telephone exchange, as you would a receiver, and held its ear to their ear, and heard it ringing at home, brrring, brrring, a long way up; but there was nobody up there to answer, and after a while they put the jerboa down again, gently.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                PitThoughts.Give(p, "OS_PitThought_CallHome", 0);
                PitThoughts.Give(home, "OS_PitThought_CallHome", 1);
                MoteMaker.ThrowText(home.DrawPos, home.Map, "*hello? hello?*", 4f);
                Messages.Message(p.LabelShort + " picked up a bakelite jerboa in the drowned telephone exchange, as you would a receiver, and held its ear to their ear, and heard it ringing at home, a long way up; and " + home.LabelShort + " picked up. They talked for a minute about nothing much, the weather up there and the weather down here, and then the line went, and " + p.LabelShort + " put the jerboa down again, gently.", new LookTargets(p, home), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- somewhere better (round 926)
        static void JackCrabs(Map map, PitMapMemory mem)
        {
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn c in crabs)
            {
                if (mem.jackUsed.Contains(c.thingIDNumber)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, JackReach)) { d = p; break; }
                if (d == null) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                bool danger = false;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(d.Position, JackDanger)) { danger = true; break; }
                if (!danger) continue;
                mem.jackUsed.Add(c.thingIDNumber);
                Pawn diver = d;
                List<Pawn> hs = hunters;
                IntVec3 to = IntVec3.Invalid;
                try
                {
                    IntVec3 found;
                    if (CellFinder.TryFindRandomCellNear(diver.Position, map, JackHop, x =>
                        {
                            if (!x.Standable(map) || x.Fogged(map)) return false;
                            for (int i = 0; i < hs.Count; i++) if (hs[i].Position.InHorDistOf(x, JackClear)) return false;
                            return diver.CanReach(x, PathEndMode.OnCell, Danger.Deadly);
                        }, out found))
                    {
                        to = found;
                        FleckMaker.ThrowDustPuff(diver.Position, map, 1f);
                        diver.Position = to;
                        diver.Notify_Teleported(true, true);
                        FleckMaker.ThrowDustPuff(to, map, 1f);
                    }
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitExchange.JackCrabs: " + e, 81224220); } catch { } }
                MoteMaker.ThrowText(c.DrawPos, map, to.IsValid ? "*click*" : "*no line*", 4f);
                if (to.IsValid)
                    Messages.Message("A jack woodpecker on the switchboards of the drowned telephone exchange saw what was coming for " + diver.LabelShort + ", and plugged its bill into the nearest jack, click: and " + diver.LabelShort + " was put through, as a call is, to somewhere better, a long way down the exchange from anything hunting.", new LookTargets(diver), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- listening in (round 925)
        static void ListenWarn(Map map, PitMapMemory mem)
        {
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (!Hunting(s)) continue;
                mem.listenWarned = true;
                MoteMaker.ThrowText(s.DrawPos, map, "*click*", 4f);
                Messages.Message("Somewhere along the switchboards of the drowned telephone exchange there was a soft click, the sound of somebody picking up an extension to listen in. The party-line serval is hunting, and it hunts by ear, with those great ears: it hears everything that is said down here, from a long way off. A diver who keeps quiet (drafted, about their business, saying nothing) is much harder for it to hear.", new LookTargets(s), MessageTypeDefOf.ThreatSmall, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the trunk call (round 928)
        static void TrunkCall(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.trunkCalled = true;
                PitLog log = PitLog.Get;
                var heard = new List<string>();
                int now = Find.TickManager.TicksGame;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.callsPut.Contains(Caller(i));
                    if (isNew) log.callsPut.Add(Caller(i));
                    heard.Add(p.LabelShort + " heard " + Caller(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += CallJoy;
                    PitThoughts.Give(p, "OS_PitThought_PutThrough");
                    mem.engagedUntil[p.thingIDNumber] = now + EngagedTicks;
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*trunk call*", 6f);
                Messages.Message("The trunk-call macrauchenia came along the switchboards of the drowned telephone exchange and called down its trunk, from so far away that the call had been on its way for years, and every lamp on every board lit at once: a trunk call, with somebody on it for every diver down here. " + string.Join("; ", heard.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " calls.)" : "") + " While they stay at the switchboards, their lines are engaged.", new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the engaged tone (round 927)
        // True while a diver is still on the line after putting a call through, and still at the switchboards.
        public static bool Engaged(Pawn d, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            if (mem == null || !mem.engagedUntil.TryGetValue(d.thingIDNumber, out until)) return false;
            if (Find.TickManager.TicksGame >= until) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return false;
            if (Near(map.listerThings.ThingsOfDef(def), d.Position, EngagedStay) == null) return false;
            if (Rand.Chance(0.1f)) MoteMaker.ThrowText(d.DrawPos, map, "*brr-brr*", 2f);
            return true;
        }

        // How much further (or less far) the party-line serval finds a diver than it would see them; 1 for anything else.
        public static float Listening(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null || PitHunt.FishName(f) != SharkDef) return 1f;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return 1f;
            return d.Drafted ? ListenQuiet : ListenLoud;
        }

        public static bool OnHold(Pawn f, Map map)
        {
            if (f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            return mem != null && mem.holdUntil.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // A candlestick telephone from the drowned exchange, at home (round 929): every day at RingHour it rings, and
    // whoever is awake in its room picks up. It is somebody who is away, or one of the exchange's old calls.
    public class Building_PitHomeTelephone : Building
    {
        public const int RingHour = 12;
        int lastDay = -1, calls;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeTelephoneDay", -1);
            Scribe_Values.Look(ref calls, "osHomeTelephoneCalls", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != RingHour) return;
                lastDay = day;
                MoteMaker.ThrowText(DrawPos, Map, "*brrring*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                Pawn by = null;
                float best = float.MaxValue;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.Downed || p.GetRoom() != room) continue;
                    float dist = p.Position.DistanceToSquared(Position);
                    if (dist < best) { best = dist; by = p; }
                }
                if (by == null) return;
                calls++;
                Pawn away = null;
                int fond = int.MinValue;
                foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                {
                    if (c == by || c.Map == Map) continue;
                    int o = c.relations != null ? c.relations.OpinionOf(by) : 0;
                    if (o > fond) { fond = o; away = c; }
                }
                PitThoughts.Give(by, "OS_PitThought_HomeCall");
                if (away != null)
                {
                    PitThoughts.Give(away, "OS_PitThought_HomeCall");
                    Messages.Message("The candlestick telephone from the drowned exchange rang at noon, as it does, and " + by.LabelShort + " picked up, and it was " + away.LabelShort + ", a long way off, ringing for no reason, just to talk. They talked for a while about nothing much.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
                else
                {
                    int i = Rand.Range(0, PitExchange.Ordinary);
                    Messages.Message("The candlestick telephone from the drowned exchange rang at noon, as it does, and " + by.LabelShort + " picked up, and it was one of the old calls, still coming through from very far away: " + PitExchange.Caller(i) + ", " + PitExchange.Said(i) + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the candlestick telephone: " + e, 81237008); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Rings every day at noon.\nCalls answered: " + calls;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
