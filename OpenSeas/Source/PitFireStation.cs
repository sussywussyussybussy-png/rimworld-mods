// THE DROWNED FIRE STATION (round 950), a stratum below the unbottom. A fire station sunk whole: red quarry tiles
// (OS_PitFireStationTiles), a brass pole coming down through a hole in the ceiling from the dormitory above, fire
// engines with their ladders up and their brass gone green (OS_PitFeature_FireEngine), hoses in coils, buckets on hooks,
// helmets on pegs, a great alarm bell on the wall, and the station's day book left open on an engine's running board.
// By day hydrant barrel sponges, helmet hornbills with casques like brass firemen's helmets and bucket quokkas; at
// night hose spitting cobras, ember binturongs that glow like coals, and the alarm terror bird, which hunts. Very rarely
// the engine stegosaurus, red and brass.
// Redesign 32 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A RESCUE THANKED (round 950). A diver who stands at a fire engine (within Reach) EngineLooks looks, once a dive each
//    (thankedBy), finds the day book on the running board and reads an entry in it: a rescue the station made that
//    nobody was ever thanked for, one of Rescues, one the colony has not read yet if any (PitLog.rescuesThanked). They
//    say thank you, out loud, to the empty station. ThankJoy recreation and OS_PitThought_Thanked (+3).
//  - DOWN THE POLE (round 951). The station counts a diver who has thanked a rescue (thankedBy) as one of the watch, and
//    once a dive (poleSlid), when something hunting comes within PoleDanger of them, the watch's way out is theirs: they
//    are down the brass pole and standing by the fire engine farthest from every hunter, as firemen are at their engines
//    the moment the bell goes, so long as that engine is at least PoleClear from every hunter and they can get there.
//  - THE BELL GOES (round 952). The first time in a dive (alarmRung) that the alarm terror bird turns on a diver, it brushes the
//    great alarm bell on the wall and the bell goes, all through the station. Every other hunter on the layer turns
//    towards the bell and goes to it, to the engine farthest from the diver, where the bell would send an engine out:
//    they are still hunting when they get there, but they are a long way off. Called from PitHunt when a hunt starts.
//  - THE HOSE (round 953). A hose spitting cobra within HoseReach of a diver that something hunting has come within HoseDanger
//    of, once a dive each cobra (hoseUsed), spits a jet of water like a hose at the hunter the way the watch turned the hoses on a
//    fire: the hunter is washed back HosePush cells, straight away from the diver, and stands there streaming water,
//    stunned for HoseStun ticks.
//  - THE EMBER (round 954). A diver who stays within EmberReach of an ember binturong for EmberLooks looks, once a dive each
//    (warmedBy), warms their hands at it as at the station's stove: the cold of the deep goes out of them (EmberWarm off
//    any hypothermia), EmberComfort comfort, and OS_PitThought_Warmed (+2). The binturong glows brighter while it does it.
//  - UP THE LADDER (round 955). A diver at a fire engine (within Reach) when something hunting comes within LadderDanger
//    of them, once a dive each (ladderUsed), goes up the engine's ladder out of reach: for LadderTicks, so long as they
//    stay at an engine, nothing turns to hunt them (UpTheLadder, a per-pair skip in PitHunt), and what was already
//    hunting close by circles below, unable to reach, stunned for LadderStun ticks.
//  - THE HYDRANT (round 956). A diver who comes within HydrantReach of a hydrant barrel sponge, once a dive each sponge
//    (hydrantOpened), turns the sponge's cap like a hydrant's, and the water comes: the floor within FloodRadius of where
//    the sponge stands floods for FloodTicks (floodAt, floodUntil). Anything hunting that wades into it is slowed
//    (OS_PitWading, MoveSpeed x0.6, put on again every tick it is still in the water, gone soon after it gets out).
//  - THE HELMET AND THE BUCKETS (round 957). A helmet hornbill that flies within HelmetReach of a diver perches on their head
//    like a fireman's brass helmet, once a dive each diver (helmeted): OS_PitHelmeted, brave as the watch, a mental break
//    threshold lower by a tenth, for a while. And when BucketDivers or more divers are within BucketReach of a bucket
//    quokka together, once a dive each quokka (bucketPassed), they pass it hand to hand down the line as the watch passed
//    the buckets, and each of them gets OS_PitThought_BucketChain (+3), part of something.
//  - THE ENGINE STEGOSAURUS (round 958). The first time a diver comes within WhaleReach of the engine stegosaurus in a dive
//    (engineWhaleSeen), it goes out through the station as an engine goes out to a call, red and brass, its bell going,
//    and the pages of the day book come loose and ride its wake, and every diver on the layer catches one and reads a
//    rescue, one each, one the colony has not thanked yet if any (the quickest way through the sixteen), and thanks it.
//    ThankJoy and OS_PitThought_Thanked for each, and each of them is one of the watch now (thankedBy: down the pole).
//  - THE LAST RESCUE (round 959, the fire station finished). When the colony has thanked all sixteen rescues
//    (PitLog.rescuesThanked), the next time a diver is on the layer the great alarm bell rings once, softly, and the last
//    page of the day book writes itself: the last call-out, the night the water came, and this time the book says that
//    they came back, every one, and hung their helmets on the pegs. Every hunt on the layer ends; every diver there has
//    their recreation filled; every colonist has OS_PitThought_LastRescue (+6 there, +3 elsewhere); a letter; and the
//    diver who came in first is given a little brass fire bell, OS_PitHomeFireBell (Building_PitHomeFireBell, new art):
//    every morning at RollHour it rings the roll call and everyone awake in its room gets OS_PitThought_FireBell (+2),
//    and whenever there is a fire in the home area it rings by itself, the alarm, no more often than every AlarmGap
//    ticks. From then on nothing hunts in the fire station (PitFireStation.Closed, in PitHunt).
//    PitLog.fireStationClosed. ErrorOnce 81224241.
//  - Also (round 1517): The last call-out, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.rescuesThanked at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - THE STATION STOVE (round 1523). At the start of a dive a cold iron stove (OS_PitFeature_StationStove, new art)
//    stands in the watch room, an open cell near one of the engines (stovePlaced), a kettle on top. While a diver is
//    within StoveCall of it and it is cold, the nearest ember binturong within StoveFetch that is not hunting pads over
//    to it, and when one gets within StoveLight it crawls into the firebox and curls up, and the stove is lit for
//    StoveTicks (stoveLitUntil). While it burns, every diver within StoveWarm is warm (StoveWarmth off any hypothermia
//    and StoveComfort comfort each look), and each of them, once a dive (stoveTea), has the kettle come to the boil
//    and makes the last tea of the watch from the caddy on the shelf: StoveJoy recreation and OS_PitThought_WatchTea
//    (+3). ErrorOnce 81237391, 81237392.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitFireStation
    {
        public const string HomeDef = "OS_PitHomeFireBell";
        public const string Key = "FireStation", EngineDef = "OS_PitFeature_FireEngine", Floor = "OS_PitFireStationTiles", WhaleDef = "Fish_Pit_EngineWhale";
        public const float Reach = 2f, ThankJoy = 0.15f, WhaleReach = 6f;
        public const int EngineLooks = 2;
        public const float PoleDanger = 8f, PoleClear = 15f;
        public const string AlarmDef = "Fish_Pit_AlarmShark", HoseDef = "Fish_Pit_HoseSquid";
        public const float HoseReach = 3f, HoseDanger = 5f;
        public const int HosePush = 7, HoseStun = 240;
        public const string EmberDef = "Fish_Pit_EmberCuttle";
        public const float EmberReach = 2f, EmberWarm = 0.4f, EmberComfort = 0.3f;
        public const int EmberLooks = 2;
        public const float LadderDanger = 6f;
        public const int LadderTicks = 1500, LadderStun = 400;
        public const string HydrantDef = "Fish_Pit_HydrantCrab", WadingDef = "OS_PitWading";
        public const float HydrantReach = 1.5f, FloodRadius = 6f;
        public const int FloodTicks = 5000;
        public const string HelmetJellyDef = "Fish_Pit_HelmetJelly", HelmetedDef = "OS_PitHelmeted", BucketDef = "Fish_Pit_BucketSnail";
        public const float HelmetReach = 1.5f, BucketReach = 4f;
        public const int BucketDivers = 2;
        public const string StoveDef = "OS_PitFeature_StationStove";
        public const float StoveCall = 4f, StoveFetch = 40f, StoveLight = 2f, StoveWarm = 5f, StoveWarmth = 0.1f, StoveComfort = 0.05f, StoveJoy = 0.12f;
        public const int StoveTicks = 5000;

        // "who was rescued|by whom, and how": sixteen rescues in the day book that nobody was ever thanked for.
        public static readonly string[] Rescues =
        {
            "the harbourmaster's cat|brought down from the top of the gasworks chimney by Fireman Price, who was not fond of cats",
            "the whole of the infants' class|carried out of the school one by one by the night watch, the night the boiler went",
            "Mr and Mrs Oddie and their piano|got out of the flood in the low town, the piano last, by six men and a rope",
            "a boy stuck in the park railings|freed with soap, patience and a song by Station Officer Grey",
            "the bakery|saved from its own ovens on Christmas Eve, and the bread with it",
            "a dog that had fallen down the old well|fetched up in a bucket by the youngest on the watch",
            "the lighthouse keeper|taken off the rock in a gale in the station's boat, which nobody knew it could sail",
            "three sisters and a parrot|got down the ladder from the burning hat shop, the parrot complaining all the way",
            "the church bells|stopped from ringing themselves off their frame in the great wind, by a man on a rope in the dark",
            "a horse in the river|swum out to and brought in by Fireman Hale, who could not swim",
            "the town's records|carried out of the burning town hall in armfuls, so that everybody's name was kept",
            "a man on the cinema roof|talked down, gently, over the course of a whole film",
            "a baby in a pram on the pier in a storm|run back for by somebody who never gave her name",
            "the fair's carousel horses|saved from the fire in the winter store, every one, and painted again",
            "the whole of Fen Lane|woken up and got out, door by door, before the gas went",
            "the last call-out|which came in on the night the water came: the station went out to it, all of them, and the book does not say whether they came back"
        };

        public static string Who(int i) { string s = Rescues[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string How(int i) { string s = Rescues[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The last call-out (the last of Rescues) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Rescues.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.rescuesThanked.Contains(Who(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.fireStationClosed && Known(fin) >= Ordinary) { LastRescue(map, fin); return; }
            if (!mem.engineWhaleSeen) EngineWhale(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(EngineDef);
            if (def == null) return;
            List<Thing> engines = map.listerThings.ThingsOfDef(def);
            if (engines.Count == 0) return;
            DownThePole(map, mem, engines);
            Hoses(map, mem);
            Embers(map, mem);
            Ladders(map, mem, engines);
            Hydrants(map, mem);
            Helmets(map, mem);
            Buckets(map, mem);
            try { Stove(map, mem, engines); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.Stove: " + e, 81237391); } catch { } }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.thankedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(engines, p.Position, Reach);
                if (t == null) { mem.engineNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.engineNear.TryGetValue(p.thingIDNumber, out n);
                mem.engineNear[p.thingIDNumber] = ++n;
                if (n < EngineLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a page turns*", 3f); continue; }
                mem.engineNear.Remove(p.thingIDNumber);
                mem.thankedBy.Add(p.thingIDNumber);
                Thank(p, t, map);
            }
        }

        // ---------------------------------------------------------------- a rescue thanked (round 950)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.rescuesThanked.Contains(Who(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Thank(Pawn p, Thing engine, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.rescuesThanked.Contains(Who(i));
            if (isNew) log.rescuesThanked.Add(Who(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ThankJoy;
            PitThoughts.Give(p, "OS_PitThought_Thanked");
            MoteMaker.ThrowText(engine.DrawPos, map, "*thank you*", 5f);
            Messages.Message(p.LabelShort + " found the day book of the drowned fire station open on the running board of an engine, and read an entry in it, in a hurried hand: " + Who(i) + ", " + How(i) + ". Nobody ever thanked them for it. " + p.LabelShort + " said thank you, out loud, to the empty station." + (isNew ? " (" + Known(log) + " of " + Ordinary + " rescues.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- down the pole (round 951)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void DownThePole(Map map, PitMapMemory mem, List<Thing> engines)
        {
            if (mem.thankedBy.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !mem.thankedBy.Contains(p.thingIDNumber) || mem.poleSlid.Contains(p.thingIDNumber)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                bool danger = false;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(p.Position, PoleDanger)) { danger = true; break; }
                if (!danger) continue;
                try
                {
                    Thing best = null;
                    float bestD = PoleClear * PoleClear;
                    foreach (Thing e in engines)
                    {
                        float d = float.MaxValue;
                        for (int i = 0; i < hunters.Count; i++) d = Math.Min(d, (hunters[i].Position - e.Position).LengthHorizontalSquared);
                        if (d >= bestD) { bestD = d; best = e; }
                    }
                    if (best == null) continue;
                    Pawn diver = p;
                    Thing eng = best;
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomCellNear(eng.Position, map, 3, x => x.Standable(map) && !x.Fogged(map) && !eng.OccupiedRect().Contains(x) && diver.CanReach(x, PathEndMode.OnCell, Danger.Deadly), out to)) continue;
                    mem.poleSlid.Add(p.thingIDNumber);
                    FleckMaker.ThrowDustPuff(p.Position, map, 1f);
                    p.Position = to;
                    p.Notify_Teleported(true, true);
                    FleckMaker.ThrowDustPuff(to, map, 1f);
                    MoteMaker.ThrowText(eng.DrawPos, map, "*down the pole*", 4f);
                    Messages.Message("Something came hunting for " + p.LabelShort + " in the drowned fire station, and the station, which has counted " + p.LabelShort + " one of the watch since they said thank you, did what the watch did when the bell went: " + p.LabelShort + " was down the brass pole in a moment and standing by the engine farthest from anything hunting, ready.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.DownThePole: " + e, 81224234); } catch { } }
            }
        }

        // ---------------------------------------------------------------- the hose (round 953)
        static void Hoses(Map map, PitMapMemory mem)
        {
            List<Pawn> squids = PitLido.Alive(map, HoseDef);
            if (squids.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn s in squids)
            {
                if (mem.hoseUsed.Contains(s.thingIDNumber) || Hunting(s)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
                {
                    if (d.Downed || !d.Position.InHorDistOf(s.Position, HoseReach)) continue;
                    Pawn h = null;
                    for (int i = 0; i < hunters.Count; i++) if (hunters[i].Spawned && hunters[i].Position.InHorDistOf(d.Position, HoseDanger)) { h = hunters[i]; break; }
                    if (h == null) continue;
                    try
                    {
                        mem.hoseUsed.Add(s.thingIDNumber);
                        IntVec3 dir = h.Position - d.Position;
                        float len = dir.LengthHorizontal;
                        if (len < 0.5f) dir = new IntVec3(1, 0, 0);
                        float k = HosePush / Math.Max(len, 1f);
                        IntVec3 aim = new IntVec3(h.Position.x + (int)Math.Round(dir.x * k), 0, h.Position.z + (int)Math.Round(dir.z * k));
                        Pawn hunter = h, diver = d;
                        IntVec3 to;
                        if (!CellFinder.TryFindRandomCellNear(aim, map, 2, c => c.InBounds(map) && c.Standable(map) && c.GetFirstPawn(map) == null && c.DistanceToSquared(diver.Position) > hunter.Position.DistanceToSquared(diver.Position), out to)) to = hunter.Position;
                        if (to != h.Position)
                        {
                            FleckMaker.ThrowDustPuff(h.Position, map, 1f);
                            h.Position = to;
                            h.Notify_Teleported(true, true);
                        }
                        if (h.stances != null) h.stances.stunner.StunFor(HoseStun, s, false, false);
                        MoteMaker.ThrowText(s.DrawPos, map, "*WHOOSH*", 4f);
                        Messages.Message("A hose spitting cobra in the drowned fire station reared up, spread its hood and spat a jet of water as hard as a hose's at what was hunting " + d.LabelShort + ", the way the watch turned the hoses on a fire, and washed it back the length of an engine, where it stood streaming and could not think what had happened.", new LookTargets(h), MessageTypeDefOf.PositiveEvent, false);
                    }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.Hoses: " + e, 81224236); } catch { } }
                    break;
                }
            }
        }

        // ---------------------------------------------------------------- the ember (round 954)
        static void Embers(Map map, PitMapMemory mem)
        {
            List<Pawn> cuttles = PitLido.Alive(map, EmberDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.warmedBy.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (!Hunting(cuttles[i]) && cuttles[i].Position.InHorDistOf(p.Position, EmberReach)) { c = cuttles[i]; break; }
                if (c == null) { mem.emberNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.emberNear.TryGetValue(p.thingIDNumber, out n);
                mem.emberNear[p.thingIDNumber] = ++n;
                if (n < EmberLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*glowing*", 3f); continue; }
                mem.emberNear.Remove(p.thingIDNumber);
                mem.warmedBy.Add(p.thingIDNumber);
                bool wasCold = false;
                try
                {
                    Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                    if (cold != null) { wasCold = true; cold.Severity -= EmberWarm; if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold); }
                    if (p.needs != null && p.needs.comfort != null) p.needs.comfort.CurLevel += EmberComfort;
                    FleckMaker.ThrowFireGlow(c.DrawPos, map, 1f);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.Embers: " + e, 81224237); } catch { } }
                PitThoughts.Give(p, "OS_PitThought_Warmed");
                MoteMaker.ThrowText(c.DrawPos, map, "*warm*", 4f);
                Messages.Message(p.LabelShort + " crouched by an ember binturong in the drowned fire station and held out their hands to it, as the watch must have held theirs out to the station stove on cold nights, and the tips of its shaggy fur glowed up like coals when they are blown on, and it smelt of warm popcorn" + (wasCold ? ", and the cold of the deep went out of " + p.LabelShort + "'s fingers" : "") + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- up the ladder (round 955)
        static void Ladders(Map map, PitMapMemory mem, List<Thing> engines)
        {
            List<Pawn> hunters = null;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.ladderUsed.Contains(p.thingIDNumber)) continue;
                Thing eng = Near(engines, p.Position, Reach);
                if (eng == null) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                List<Pawn> close = new List<Pawn>();
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Spawned && hunters[i].Position.InHorDistOf(p.Position, LadderDanger)) close.Add(hunters[i]);
                if (close.Count == 0) continue;
                mem.ladderUsed.Add(p.thingIDNumber);
                mem.ladderUntil[p.thingIDNumber] = now + LadderTicks;
                try { foreach (Pawn h in close) if (h.stances != null) h.stances.stunner.StunFor(LadderStun, p, false, false); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.Ladders: " + e, 81224238); } catch { } }
                MoteMaker.ThrowText(eng.DrawPos, map, "*up the ladder*", 4f);
                Messages.Message("Something came hunting for " + p.LabelShort + " at a fire engine in the drowned fire station, and " + p.LabelShort + " went up the engine's ladder, rung over rung, out of reach, and " + (close.Count == 1 ? "it circled" : "they circled") + " below, unable to get at them. For a while, so long as " + p.LabelShort + " stays at the engines, nothing will think to hunt them.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the hydrant (round 956)
        static void Hydrants(Map map, PitMapMemory mem)
        {
            int now = Find.TickManager.TicksGame;
            List<Pawn> crabs = PitLido.Alive(map, HydrantDef);
            foreach (Pawn c in crabs)
            {
                if (mem.hydrantOpened.Contains(c.thingIDNumber)) continue;
                Pawn by = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, HydrantReach)) { by = p; break; }
                if (by == null) continue;
                mem.hydrantOpened.Add(c.thingIDNumber);
                mem.floodAt.Add(c.Position);
                mem.floodUntil.Add(now + FloodTicks);
                MoteMaker.ThrowText(c.DrawPos, map, "*FWOOSH*", 5f);
                Messages.Message(by.LabelShort + " turned the cap on top of a hydrant barrel sponge in the drowned fire station, the way the watch turned a hydrant on, and the water came out of it as if the station were still on the mains, and the floor all round flooded. Anything hunting that wades into it will be slow.", new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
            }
            for (int i = mem.floodAt.Count - 1; i >= 0; i--)
                if (now >= mem.floodUntil[i]) { mem.floodAt.RemoveAt(i); mem.floodUntil.RemoveAt(i); }
            if (mem.floodAt.Count == 0) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(WadingDef);
            if (hd == null) return;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(a) || a.health == null) continue;
                bool wet = false;
                for (int i = 0; i < mem.floodAt.Count; i++) if (a.Position.InHorDistOf(mem.floodAt[i], FloodRadius)) { wet = true; break; }
                if (!wet) continue;
                try
                {
                    Hediff h = a.health.hediffSet.GetFirstHediffOfDef(hd);
                    if (h != null) a.health.RemoveHediff(h);
                    a.health.AddHediff(hd);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.Hydrants: " + e, 81224239); } catch { } }
            }
        }

        // ---------------------------------------------------------------- the last rescue (round 959)
        static void LastRescue(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.fireStationClosed = true;
            if (!log.rescuesThanked.Contains(Who(Rescues.Length - 1))) log.rescuesThanked.Add(Who(Rescues.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.LastRescue: " + e, 81224241); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastRescue", c.Map == map ? 1 : 0);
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
            MoteMaker.ThrowText(by.DrawPos, map, "*the last rescue*", 6f);
            Find.LetterStack.ReceiveLetter("The last rescue", col + " has thanked every rescue in the day book of the drowned fire station now, from the harbourmaster's cat on the gasworks chimney to the whole of Fen Lane, woken and got out door by door, and every one of them has been thanked at last, out loud, by somebody.\n\nAnd when " + string.Join(", ", names.ToArray()) + " came down, the great alarm bell on the wall rang once, softly, not an alarm, and the day book on the running board turned to its last page by itself. The last call-out: the night the water came, when the station went out to it, all of them, and the book did not say whether they came back.\n\nIt says so now, in the same hurried hand. They came back, every one. They got everybody out that night that could be got out, and came back, and hung their helmets on the pegs, and went up to bed.\n\nThe helmets are on the pegs. The engines' brass is bright. The hoses are coiled, and the alarm terror bird sat down under the bell like a station dog and did not hunt anyone. And on the hook by the bell there was a little brass one, no bigger than a fist, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every morning, it rings the roll call; and if ever there is a fire, it rings the alarm.\n\nThe fire station is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.fireStationClosed;
        }

        // ---------------------------------------------------------------- the engine stegosaurus (round 958)
        static void EngineWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.engineWhaleSeen = true;
                PitLog log = PitLog.Get;
                var read = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.rescuesThanked.Contains(Who(i));
                    if (isNew) log.rescuesThanked.Add(Who(i));
                    read.Add(p.LabelShort + " thanked them for " + Who(i) + (isNew ? " (new)" : ""));
                    if (!mem.thankedBy.Contains(p.thingIDNumber)) mem.thankedBy.Add(p.thingIDNumber);
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += ThankJoy;
                    PitThoughts.Give(p, "OS_PitThought_Thanked");
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*the engine stegosaurus*", 6f);
                Messages.Message("The engine stegosaurus went out through the drowned fire station as an engine goes out to a call, red and brass, its plates up like an engine's ladder and a bell going somewhere among them, and the pages of the day book came loose and rode out in its wake, and everyone down there caught one and read a rescue on it, and said thank you. " + string.Join("; ", read.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " rescues.)" : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the helmet and the buckets (round 957)
        static void Helmets(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = PitLido.Alive(map, HelmetJellyDef);
            if (jellies.Count == 0) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(HelmetedDef);
            if (hd == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.helmeted.Contains(p.thingIDNumber)) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, HelmetReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.helmeted.Add(p.thingIDNumber);
                try { if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.Helmets: " + e, 81224240); } catch { } }
                MoteMaker.ThrowText(p.DrawPos, map, "*a helmet*", 4f);
                Messages.Message("A helmet hornbill in the drowned fire station flew down and perched on " + p.LabelShort + "'s head, its casque on top brass and dented like the helmets on the pegs, and sat there as a helmet sits. " + p.LabelShort + " feels as brave as the watch, for a while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static void Buckets(Map map, PitMapMemory mem)
        {
            List<Pawn> snails = PitLido.Alive(map, BucketDef);
            foreach (Pawn s in snails)
            {
                if (mem.bucketPassed.Contains(s.thingIDNumber)) continue;
                List<Pawn> line = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(s.Position, BucketReach)) line.Add(p);
                if (line.Count < BucketDivers) continue;
                mem.bucketPassed.Add(s.thingIDNumber);
                var names = new List<string>();
                foreach (Pawn p in line) { PitThoughts.Give(p, "OS_PitThought_BucketChain"); names.Add(p.LabelShort); }
                MoteMaker.ThrowText(s.DrawPos, map, "*hand to hand*", 4f);
                Messages.Message(names.ToCommaList(true) + " stood in a line in the drowned fire station and passed a bucket quokka along it, hand to hand, smiling all the way down the line, the way the watch passed the buckets down to a fire, and none of them could have said why, but each of them felt part of something.", new LookTargets(line[0]), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the station stove (round 1523)
        static void Stove(Map map, PitMapMemory mem, List<Thing> engines)
        {
            ThingDef sd = DefDatabase<ThingDef>.GetNamedSilentFail(StoveDef);
            if (sd == null) return;
            if (!mem.stovePlaced)
            {
                mem.stovePlaced = true;
                if (map.listerThings.ThingsOfDef(sd).Count > 0) return;      // the layout put it in the watch room already
                Thing eng = engines.RandomElement();
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(eng.Position, map, 10, x => x.Standable(map) && x.GetEdifice(map) == null && x.GetFirstItem(map) == null && x.GetFirstPawn(map) == null && !x.InHorDistOf(eng.Position, 3f), out c)
                    && !CellFinder.TryFindRandomCell(map, x => x.Standable(map) && x.GetEdifice(map) == null && x.GetFirstItem(map) == null && x.GetFirstPawn(map) == null, out c)) return;
                GenSpawn.Spawn(sd, c, map);
                return;
            }
            List<Thing> stoves = map.listerThings.ThingsOfDef(sd);
            if (stoves.Count == 0) return;
            Thing stove = stoves[0];
            int now = Find.TickManager.TicksGame;
            if (now >= mem.stoveLitUntil)
            {
                bool wanted = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(stove.Position, StoveCall)) { wanted = true; break; }
                if (!wanted) return;
                Pawn best = null;
                float bd = StoveFetch * StoveFetch;
                foreach (Pawn b in PitLido.Alive(map, EmberDef))
                {
                    if (Hunting(b)) continue;
                    float dd = b.Position.DistanceToSquared(stove.Position);
                    if (dd < bd) { bd = dd; best = b; }
                }
                if (best == null) return;
                if (!best.Position.InHorDistOf(stove.Position, StoveLight))
                {
                    if (best.jobs == null || (best.CurJob != null && best.CurJob.def == JobDefOf.Goto)) return;
                    Pawn ember = best;
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomCellNear(stove.Position, map, 1, x => x.Standable(map) && x != stove.Position && ember.CanReach(x, PathEndMode.OnCell, Danger.Deadly), out to)) return;
                    Job go = JobMaker.MakeJob(JobDefOf.Goto, to);
                    go.locomotionUrgency = LocomotionUrgency.Jog;
                    best.jobs.StartJob(go, JobCondition.InterruptForced);
                    MoteMaker.ThrowText(best.DrawPos, map, "*pad pad pad*", 3f);
                    return;
                }
                mem.stoveLitUntil = now + StoveTicks;
                if (best.jobs != null)
                {
                    Job wait = JobMaker.MakeJob(JobDefOf.Wait);
                    wait.expiryInterval = StoveTicks;
                    best.jobs.StartJob(wait, JobCondition.InterruptForced);
                }
                MoteMaker.ThrowText(stove.DrawPos, map, "*the stove is lit*", 5f);
                Messages.Message("An ember binturong in the drowned fire station padded over to the cold iron stove in the watch room, where somebody was standing, opened the little door with its nose, crawled into the firebox and curled up there, glowing, and the stove was lit, and ticked, and began to get warm, as if the watch had come in off a call and wanted their tea.", new LookTargets(stove), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            FleckMaker.ThrowFireGlow(stove.DrawPos, map, 1f);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(stove.Position, StoveWarm)) continue;
                try
                {
                    Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                    if (cold != null) { cold.Severity -= StoveWarmth; if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold); }
                    if (p.needs != null && p.needs.comfort != null) p.needs.comfort.CurLevel += StoveComfort;
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitFireStation.Stove warmth: " + e, 81237392); } catch { } }
                if (mem.stoveTea.Contains(p.thingIDNumber)) continue;
                mem.stoveTea.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += StoveJoy;
                PitThoughts.Give(p, "OS_PitThought_WatchTea");
                MoteMaker.ThrowText(p.DrawPos, map, "*tea*", 3f);
                Messages.Message("The kettle on the station stove came to the boil, and " + p.LabelShort + " found the caddy on the shelf with the last of the watch's tea still in it, dry after everything, and a mug off the hooks with somebody's name on it, and made a cup, and drank it by the stove. The last tea of the watch.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool UpTheLadder(Pawn d, Map map)
        {
            if (d == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            int until;
            if (mem == null || !mem.ladderUntil.TryGetValue(d.thingIDNumber, out until) || Find.TickManager.TicksGame >= until) return false;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(EngineDef);
            return def != null && Near(map.listerThings.ThingsOfDef(def), d.Position, Reach) != null;
        }

        // ---------------------------------------------------------------- the bell goes (round 952)
        public static void BellGoes(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || PitHunt.FishName(f) != AlarmDef) return;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || mem.alarmRung) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(EngineDef);
            if (def == null) return;
            List<Thing> engines = map.listerThings.ThingsOfDef(def);
            if (engines.Count == 0) return;
            mem.alarmRung = true;
            Thing far = null;
            float fd = -1f;
            foreach (Thing e in engines) { float dd = e.Position.DistanceToSquared(d.Position); if (dd > fd) { fd = dd; far = e; } }
            int turned = 0;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (a == f || !Hunting(a) || a.jobs == null) continue;
                IntVec3 go;
                if (!CellFinder.TryFindRandomCellNear(far.Position, map, 3, c => c.Standable(map) && !far.OccupiedRect().Contains(c), out go)) continue;
                a.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, go), JobCondition.InterruptForced);
                turned++;
            }
            MoteMaker.ThrowText(f.DrawPos, map, "*CLANG CLANG CLANG*", 6f);
            Messages.Message("The alarm terror bird came for " + d.LabelShort + " through the drowned fire station, and on its way it brushed the great alarm bell on the wall, and the bell went, all through the station, as it used to go for a call-out" + (turned > 0 ? ": and " + (turned == 1 ? "the one other thing hunting turned towards it and went" : "the " + turned + " other things hunting turned towards it and went") + ", as an engine would, to the far end of the station, a long way from " + d.LabelShort : "") + ".", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // A little brass fire bell from the drowned fire station, at home (round 959): every morning at RollHour it rings the
    // roll call, and everyone awake in its room is glad the watch is on; and whenever there is a fire in the home area it
    // rings by itself, the alarm, no more often than every AlarmGap ticks.
    public class Building_PitHomeFireBell : Building
    {
        public const int RollHour = 7, AlarmGap = 7500;
        int lastDay = -1, mornings, alarms, lastAlarm = -99999;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeFireBellDay", -1);
            Scribe_Values.Look(ref mornings, "osHomeFireBellMornings", 0);
            Scribe_Values.Look(ref alarms, "osHomeFireBellAlarms", 0);
            Scribe_Values.Look(ref lastAlarm, "osHomeFireBellLastAlarm", -99999);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int now = Find.TickManager.TicksGame;
                if (now - lastAlarm >= AlarmGap)
                {
                    List<Thing> fires = Map.listerThings.ThingsOfDef(ThingDefOf.Fire);
                    Area home = Map.areaManager.Home;
                    for (int i = 0; i < fires.Count; i++)
                    {
                        if (home == null || !home[fires[i].Position]) continue;
                        lastAlarm = now;
                        alarms++;
                        MoteMaker.ThrowText(DrawPos, Map, "*FIRE! FIRE!*", 6f);
                        Messages.Message("The little brass fire bell from the drowned fire station rang by itself, the alarm, hard and fast, the way the great bell rang for a call-out: there is a fire.", new LookTargets(fires[i]), MessageTypeDefOf.ThreatSmall, false);
                        break;
                    }
                }
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != RollHour) return;
                lastDay = day;
                mornings++;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_FireBell");
                    there.Add(p.LabelShort);
                }
                MoteMaker.ThrowText(DrawPos, Map, "*ding*", 4f);
                if (there.Count > 0) Messages.Message("The little brass fire bell from the drowned fire station rang the roll call this morning, once, as it does, and " + string.Join(", ", there.ToArray()) + " answered to their names, and the watch is on.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the little brass fire bell: " + e, 81237011); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            string mine = "Mornings it has rung the roll call: " + mornings + "\nFires it has rung the alarm for: " + alarms;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
