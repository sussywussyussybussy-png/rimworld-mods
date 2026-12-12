// THE DROWNED BANDSTAND (round 910), a stratum below the unbottom, out of the shops at last and into a drowned park:
// long dark municipal grass with the mower's stripes still in it (OS_PitParkLawn), flower beds gone to weed, a park
// keeper's hut, a little lake with a boathouse, rows of folding chairs, and here and there a round cast-iron bandstand
// with a striped roof and music stands on it (OS_PitFeature_Bandstand). By day cornet geese honk among the chairs,
// sheet-music butterflies settle on the music stands and park-bench wombats amble along the flower beds; at night
// baton mantises beat time on the water, cymbal cicadas crash, and the tuba lion hunts the park to an oom-pah it
// grunts itself. Very rarely the euphonium parasaurolophus sings round the bandstand.
// Redesign 28 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A TUNE (round 910). A diver who waits at the steps of a bandstand (within Reach) RequestLooks looks, as if making
//    a request, once a dive each (requestedBy), has the band strike up, though there is nobody on the bandstand: one
//    of Tunes, one the colony has not heard yet if any (PitLog.tunesHeard). Everyone on the layer hears it: TuneJoy
//    recreation each and OS_PitThought_ATune (+3).
//  - THE CRASH (round 911). At night, when something hunting comes within CrashReach of a cymbal cicada while a diver
//    is within CrashWatch of it, the cicada buckles both its cymbals at once, once a dive each (crashUsed), with a crash that
//    goes right across the park: every hunter within CrashReach of it is stunned CrashStun ticks, as anyone would be
//    who was not expecting the cymbals. Their hunts go on afterwards. ErrorOnce 81224210.
//  - IN TIME (round 912). At night, when a diver comes within BatonReach of a baton mantis, once a dive each mantis
//    (batonUsed), it holds up its two white forelegs and beats time, and every diver within BatonReach falls into step with
//    a band nobody else can hear: OS_PitInTime, a hediff that makes them quicker on their feet for a couple of hours
//    and then wears off, the way a tune does.
//  - OOM-PAH (round 913). The tuba lion hunts to an oom-pah it makes itself, and it cannot stop making it: when one
//    that is hunting comes within OompahHear of a diver, once a dive each diver (oompahHeard), they hear it coming,
//    oom-pah, oom-pah, out of the dark, and know exactly where it is (a warning that points at it), and step lively
//    to the beat without meaning to: OS_PitInTime, as from a baton mantis.
//  - SHEET MUSIC (round 914). By day a diver who comes within PageReach of a sheet-music butterfly, once a dive each
//    (sheetGiven), has the butterfly settle on them for a moment and fly off again, and leave behind it a page of sheet
//    music, the part for second cornet, damp and a little foxed: one of Tunes, one the colony has not heard yet if any,
//    which the colony learns from it (PitLog.tunesHeard), and OS_PitSheetMusic in their pocket (new art), to take home.
//  - CLOSING TIME (round 915). Once a dive (gatesLocked), at GatesHour, if a diver is on the layer, the park keeper,
//    whom nobody sees, goes round blowing his whistle and rattling his keys and locks the gates, and there is to be no
//    nonsense in the park after closing: every hunt on the layer ends (RecoverFromState), and for GatesTicks nothing
//    starts one (gatesUntil; PitBandstand.GatesShut, a hush in PitHunt). OS_PitThought_LockedIn (+2), for being locked
//    in the park after dark, which everyone always wanted to be. ErrorOnce 81224211.
//  - A FANFARE (round 916). By day, when a diver comes within FanfareReach of FanfareCrabs or more cornet geese at
//    once, once a dive (fanfarePlayed), the geese honk a fanfare for them, ta-ta-ta-taaa, as for somebody
//    important arriving in the park, and they are inspired by it: a random inspiration that can come to them now, if
//    they have none already (InspirationHandler), and OS_PitThought_Fanfare (+3) whether or not. ErrorOnce 81224212.
//  - THE EUPHONIUM PARASAUROLOPHUS'S SONG (round 917). When a diver comes within WhaleReach of the euphonium parasaurolophus, once a dive
//    (euphoniumSang), it sings round the bandstand in a voice so low and warm that everyone in the park sits down
//    where they are: every hunt on the layer ends (RecoverFromState), every diver on the layer gets SongRest rest and
//    SongJoy recreation and OS_PitThought_Euphonium (+4), and the colony learns a tune from it for each diver within
//    WhaleReach, a fresh one if any (PitLog.tunesHeard): the quickest way through the sixteen. ErrorOnce 81224213.
//  - A PLAQUE (round 918). By day a diver who comes within PlaqueReach of a park-bench wombat, once a dive each
//    (plaqueRead), sits down on it for a moment, as on a park bench, and reads the little brass plaque on its rump, as
//    on a park bench: "In loving memory of ..., who loved this park", with the name of one of the colony's dead on it
//    if there are any (or a stranger's), and gets PlaqueRest rest. OS_PitThought_Plaque: +1 for a stranger, +3 for one
//    of the colony's dead, +5 for somebody they thought well of (OpinionOf at least PlaqueFond). ErrorOnce 81224214.
//  - THE LAST TUNE (round 919, the park finished). When the colony has heard all sixteen tunes (PitLog.tunesHeard),
//    the next time a diver is on the layer every music stand on every bandstand turns over its page at once, and the
//    band plays the last tune, the one it never got to play because the water came, all the way through. Every hunt on
//    the layer ends; every diver there has their recreation filled; every colonist has OS_PitThought_LastTune (+6
//    there, +3 elsewhere); a letter; and a diver is given a little bandstand, OS_PitHomeBandstand
//    (Building_PitHomeBandstand, new art): every evening at Building_PitHomeBandstand.PlayHour it plays a tune, and
//    everyone awake in its room gets EveningJoy recreation and OS_PitThought_EveningTune (+2). From then on nothing
//    hunts in the park (PitBandstand.Closed, in PitHunt). PitLog.bandstandClosed. ErrorOnce 81224215.
//  - DECKCHAIRS, TWOPENCE (round 1494). By day a diver who stands about DeckLooks looks among the folding chairs round
//    a bandstand (within ChairReach of it, but not at its steps), once a dive each (deckchairFor; deckNear counts), is
//    hired a deckchair by the attendant, whom nobody sees: one is unfolded behind them, they sit down in it facing the
//    bandstand for SitTicks (a Wait job, not if drafted) and get DeckRest rest, OS_PitThought_Deckchair (+2), and a
//    ticket torn off his roll, OS_PitDeckchairTicket (new art), to take home. If the colony has not heard "Deckchairs,
//    Twopence" (DeckTune), he whistles it as he goes, and the colony learns it (PitLog.tunesHeard). ErrorOnce 81237251.
//    Also (round 1494): the band can no longer play The Last Tune before the end. Requests, sheet music and the
//    euphonium pick only from the other fifteen (Pick), the finale comes when those fifteen are heard (Known, Playable),
//    and The Last Tune goes into PitLog.tunesHeard at the finale, as the letter always said.
//  - HUMMED OFF THE PAGE (round 1546). The sheet-music butterfly's page (round 914) had nothing to do at home. Now a
//    page of it set down at home (CompPitSheetMusic) is read: now and then a colonist awake within HumReach of it
//    picks it up, once a day each, and hums the tune off it, one of the tunes the colony has heard
//    (PitLog.tunesHeard), and gets HumJoy recreation and OS_PitThought_HummedTune (+1). If the little bandstand from
//    the finale (Building_PitHomeBandstand) is in the same room, it plays along, very small, and the thought is
//    stage 1 (+2). ErrorOnce 81237501.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitBandstand
    {
        public const string Key = "Bandstand", StandDef = "OS_PitFeature_Bandstand", Floor = "OS_PitParkLawn", WhaleDef = "Fish_Pit_EuphoniumWhale";
        public const float Reach = 2f, TuneJoy = 0.15f;
        public const int RequestLooks = 2;
        public const string CuttleDef = "Fish_Pit_CymbalCuttle";
        public const float CrashReach = 7f, CrashWatch = 12f;
        public const int CrashStun = 420;
        public const string SquidDef = "Fish_Pit_BatonSquid", InTimeDef = "OS_PitInTime";
        public const float BatonReach = 4f;
        public const string SharkDef = "Fish_Pit_TubaShark";
        public const float OompahHear = 16f;
        public const string JellyDef = "Fish_Pit_SheetMusicJelly", SheetDef = "OS_PitSheetMusic";
        public const float PageReach = 1.5f;
        public const int GatesHour = 19, GatesTicks = 2500;
        public const string CrabDef = "Fish_Pit_CornetCrab";
        public const float FanfareReach = 4f;
        public const int FanfareCrabs = 2;
        public const float WhaleReach = 8f, SongRest = 0.25f, SongJoy = 0.25f;
        public const string SnailDef = "Fish_Pit_BenchSnail";
        public const float PlaqueReach = 1.5f, PlaqueRest = 0.2f;
        public const int PlaqueFond = 20;
        public const string HomeDef = "OS_PitHomeBandstand";
        public const float ChairReach = 7f, DeckRest = 0.2f;
        public const int DeckLooks = 3, SitTicks = 600;
        public const string TicketDef = "OS_PitDeckchairTicket", DeckTune = "Deckchairs, Twopence";
        static readonly string[] Strangers = { "Albert Pringle", "Doris May Harker", "Mr and Mrs Fenwick", "Little Tom", "Edith, who fed the ducks", "The 3rd Borough Silver Band" };

        // "the tune|what it is": sixteen tunes the band on the drowned bandstand plays.
        public static readonly string[] Tunes =
        {
            "The Esplanade March|which everyone walks in step to without meaning to",
            "Under the Lime Trees|a waltz for a hot afternoon",
            "The Boating Lake Polka|played a little faster every time round",
            "Sunday in the Gardens|slow, with a solo for the cornet",
            "The Park Keeper's Lament|about a key that was lost",
            "Deckchairs, Twopence|a comic song with a part for the audience",
            "The Floral Clock|which keeps time to the minute",
            "Selections from an Operetta Nobody Remembers|in four parts, with cuts",
            "The Last Tram Home|which always ends too soon",
            "Brass on the Breeze|a quickstep",
            "Rain Stopped Play|played under the bandstand roof while it pours",
            "The Bandmaster's Daughter|a gavotte, very correct",
            "Ices at the Interval|a novelty number with a whistle in it",
            "Over the Weir|a galop",
            "Evening Hymn|played while the lamps come on",
            "The Last Tune|which the band never got to play, because the water came",
        };
        public static string Tune(int i) { string s = Tunes[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string What(int i) { string s = Tunes[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The Last Tune (the last of Tunes) is only played at the end; the band plays the other fifteen (round 1494).
        public static int Playable { get { return Tunes.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Playable; i++) if (log.tunesHeard.Contains(Tune(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.bandstandClosed && Known(fin) >= Playable) { LastTune(map, fin); return; }
            Crash(map, mem);
            InTime(map, mem);
            Oompah(map, mem);
            SheetMusic(map, mem);
            if (!mem.gatesLocked) Gates(map, mem);
            if (!mem.fanfarePlayed) Fanfare(map, mem);
            if (!mem.euphoniumSang) Euphonium(map, mem);
            Plaque(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(StandDef);
            if (def == null) return;
            List<Thing> stands = map.listerThings.ThingsOfDef(def);
            if (stands.Count == 0) return;
            Deckchairs(map, mem, stands);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.requestedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(stands, p.Position, Reach);
                if (t == null) { mem.requestNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.requestNear.TryGetValue(p.thingIDNumber, out n);
                mem.requestNear[p.thingIDNumber] = ++n;
                if (n < RequestLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a cough*", 3f); continue; }
                mem.requestNear.Remove(p.thingIDNumber);
                mem.requestedBy.Add(p.thingIDNumber);
                Play(p, t, map);
                return;
            }
        }

        // ---------------------------------------------------------------- the last tune (round 919)
        static void LastTune(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.bandstandClosed = true;
            if (!log.tunesHeard.Contains(Tune(Tunes.Length - 1))) log.tunesHeard.Add(Tune(Tunes.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBandstand.LastTune: " + e, 81224215); } catch { } }
            }
            foreach (Pawn p in there) if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastTune", c.Map == map ? 1 : 0);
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
            MoteMaker.ThrowText(by.DrawPos, map, "*the last tune*", 6f);
            Find.LetterStack.ReceiveLetter("The last tune", col + " has heard every tune the band on the drowned bandstand knew now, all fifteen of them, from The Esplanade March to Evening Hymn, played by nobody to a park full of folding chairs.\n\nAll but one. And the park knew. When " + string.Join(", ", names.ToArray()) + " came down, every music stand on every bandstand turned over its page at once, with a sound like a flock of birds getting up, and somebody, nobody, tapped a baton twice, and the band played the last tune: the one it had been rehearsing all that summer for the end of the season, and never got to play, because the water came.\n\nIt went all the way through, this time, to the end. The cornet geese stood in a row on the steps. The sheet-music butterflies sat still on the stands. The cymbal cicadas waited for their one crash, and got it right. The tuba lion lay on the grass with its paws folded and kept the oom-pah going very softly, and did not hunt anyone. And at the end there was applause, from the folding chairs, from nobody, for a long time.\n\nWhen it was over the bandstands went quiet, all but one, a little one, no bigger than a music box, which somebody, nobody, put into " + by.LabelShort + "'s hands.\n\nAt home, every evening, it plays a tune.\n\nThe park is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.bandstandClosed;
        }

        // ---------------------------------------------------------------- a tune (round 910)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Playable; i++) if (log == null || !log.tunesHeard.Contains(Tune(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Playable);
        }

        static void Play(Pawn p, Thing stand, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.tunesHeard.Contains(Tune(i));
            if (isNew) log.tunesHeard.Add(Tune(i));
            int heard = 0;
            foreach (Pawn c in map.mapPawns.FreeColonistsSpawned)
            {
                if (c.Dead) continue;
                if (c.needs != null && c.needs.joy != null) c.needs.joy.CurLevel += TuneJoy;
                PitThoughts.Give(c, "OS_PitThought_ATune");
                heard++;
            }
            MoteMaker.ThrowText(stand.DrawPos, map, "*" + Tune(i) + "*", 5f);
            Messages.Message(p.LabelShort + " stood at the steps of the drowned bandstand and waited, as if they had asked for something, and after a while the sheet music on the stands turned over by itself, and somebody, nobody, tapped a baton twice on a music stand, and the band struck up " + Tune(i) + ", " + What(i) + ". There was nobody on the bandstand, and " + (heard == 1 ? "only " + p.LabelShort + " to hear it" : "everyone in the park heard it") + "." + (isNew ? " (" + Known(log) + " of " + Playable + " tunes.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the crash (round 911)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void Crash(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn c in cuttles)
            {
                if (mem.crashUsed.Contains(c.thingIDNumber)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                var hit = new List<Pawn>();
                foreach (Pawn f in hunters) if (f.Position.InHorDistOf(c.Position, CrashReach)) hit.Add(f);
                if (hit.Count == 0) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(c.Position, CrashWatch)) { d = p; break; }
                if (d == null) continue;
                mem.crashUsed.Add(c.thingIDNumber);
                foreach (Pawn f in hit)
                {
                    try { if (f.stances != null) f.stances.stunner.StunFor(CrashStun, c, false, false); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBandstand.Crash: " + e, 81224210); } catch { } }
                }
                MoteMaker.ThrowText(c.DrawPos, map, "*CRASH*", 5f);
                Messages.Message("A cymbal cicada near " + d.LabelShort + " in the drowned park buckled both its cymbals at once, with a crash that went right across the grass and rang on in the bandstand roof for a long time afterwards, and " + (hit.Count == 1 ? hit[0].LabelShort + ", which was hunting, stopped dead where it was" : hit.Count + " things that were hunting stopped dead where they were") + ", as anyone would who was not expecting the cymbals. " + (hit.Count == 1 ? "It will" : "They will") + " get over it; but not just yet.", new LookTargets(c), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- in time (round 912)
        static void InTime(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            if (squids.Count == 0) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(InTimeDef);
            if (h == null) return;
            foreach (Pawn s in squids)
            {
                if (mem.batonUsed.Contains(s.thingIDNumber)) continue;
                var near = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(s.Position, BatonReach)) near.Add(p);
                if (near.Count == 0) continue;
                mem.batonUsed.Add(s.thingIDNumber);
                var names = new List<string>();
                foreach (Pawn p in near)
                {
                    Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
                    if (had != null) p.health.RemoveHediff(had);
                    p.health.AddHediff(h);
                    names.Add(p.LabelShort);
                }
                MoteMaker.ThrowText(s.DrawPos, map, "*one, two, three, four*", 4f);
                Messages.Message("A baton mantis reared up in front of " + string.Join(", ", names.ToArray()) + " in the drowned park and held up its two long white forelegs, and beat time, one, two, three, four, very strictly, to a band nobody else could hear; and " + (near.Count == 1 ? "they fell" : "they all fell") + " into step with it. For a while now they will be quicker on their feet, in time, until the tune wears off.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- oom-pah (round 913)
        static void Oompah(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SharkDef);
            if (sharks.Count == 0) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(InTimeDef);
            foreach (Pawn s in sharks)
            {
                if (!Hunting(s)) continue;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || mem.oompahHeard.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(s.Position, OompahHear)) continue;
                    mem.oompahHeard.Add(p.thingIDNumber);
                    if (h != null && !p.health.hediffSet.HasHediff(h)) p.health.AddHediff(h);
                    MoteMaker.ThrowText(s.DrawPos, map, "*oom-pah, oom-pah*", 5f);
                    Messages.Message(p.LabelShort + " heard it before they saw it: oom-pah, oom-pah, slow and heavy, out of the dark of the drowned park, getting nearer. The tuba lion is hunting, and it cannot stop making the noise; they know exactly where it is, and they have started stepping lively to the beat without meaning to.", new LookTargets(s), MessageTypeDefOf.ThreatSmall, false);
                }
            }
        }

        // ---------------------------------------------------------------- sheet music (round 914)
        static void SheetMusic(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.sheetGiven.Contains(p.thingIDNumber)) continue;
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, PageReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.sheetGiven.Add(p.thingIDNumber);
                int k = Pick();
                PitLog log = PitLog.Get;
                bool isNew = log != null && !log.tunesHeard.Contains(Tune(k));
                if (isNew) log.tunesHeard.Add(Tune(k));
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(SheetDef);
                if (td != null)
                {
                    Thing t = ThingMaker.MakeThing(td);
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                MoteMaker.ThrowText(j.DrawPos, map, "*a page*", 4f);
                Messages.Message("A sheet-music butterfly floated down onto " + p.LabelShort + " in the drowned park and settled on them for a moment, like a page blown off a music stand, and flew off again; and it left behind it a real page, damp and a little foxed, the part for second cornet of " + Tune(k) + ", " + What(k) + ". " + (isNew ? "Nobody in the colony had heard it before; now somebody can hum it. (" + Known(log) + " of " + Playable + " tunes.)" : "The colony knows that one already, but it is nice to have it written down."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- closing time (round 915)
        static void Gates(Map map, PitMapMemory mem)
        {
            if (GenLocalDate.HourOfDay(map) != GatesHour) return;
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Dead) there.Add(p);
            if (there.Count == 0) return;
            mem.gatesLocked = true;
            mem.gatesUntil = Find.TickManager.TicksGame + GatesTicks;
            int ended = 0;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                if (!Hunting(a)) continue;
                try { a.MentalState.RecoverFromState(); ended++; }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBandstand.Gates: " + e, 81224211); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there) { PitThoughts.Give(p, "OS_PitThought_LockedIn"); names.Add(p.LabelShort); }
            MoteMaker.ThrowText(there[0].DrawPos, map, "*peep! peep!*", 5f);
            Messages.Message("At closing time somebody went round the drowned park blowing a whistle, peep, peep, and rattling a great bunch of keys, though nobody saw who, and the gates clanged shut one after another all round the railings and were locked. There is to be no nonsense in the park after closing: " + (ended > 0 ? (ended == 1 ? "the one thing that was hunting stopped at once, and " : "the " + ended + " things that were hunting stopped at once, and ") : "") + "nothing will start for a while. " + string.Join(", ", names.ToArray()) + (there.Count == 1 ? " is" : " are") + " locked in the park after dark, which everyone has always wanted to be.", new LookTargets(there[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool GatesShut(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.gatesLocked && Find.TickManager.TicksGame < mem.gatesUntil;
        }

        // ---------------------------------------------------------------- a fanfare (round 916)
        static void Fanfare(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count < FanfareCrabs) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                int n = 0;
                foreach (Pawn c in crabs) if (c.Position.InHorDistOf(p.Position, FanfareReach)) n++;
                if (n < FanfareCrabs) continue;
                mem.fanfarePlayed = true;
                string inspired = null;
                try
                {
                    InspirationHandler ih = p.mindState != null ? p.mindState.inspirationHandler : null;
                    if (ih != null && !ih.Inspired)
                    {
                        var can = new List<InspirationDef>();
                        foreach (InspirationDef d in DefDatabase<InspirationDef>.AllDefsListForReading)
                            if (d.Worker != null && d.Worker.InspirationCanOccur(p)) can.Add(d);
                        if (can.Count > 0)
                        {
                            InspirationDef pick = can.RandomElement();
                            if (ih.TryStartInspiration(pick, "a fanfare from the cornet geese", false)) inspired = pick.label;
                        }
                    }
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBandstand.Fanfare: " + e, 81224212); } catch { } }
                PitThoughts.Give(p, "OS_PitThought_Fanfare");
                MoteMaker.ThrowText(p.DrawPos, map, "*ta-ta-ta-taaa!*", 5f);
                Messages.Message(n + " cornet geese came waddling out from between the folding chairs of the drowned park as " + p.LabelShort + " went by, and lined up, and honked a fanfare for them, ta-ta-ta-taaa, very brassy and a little out of tune, as for somebody important arriving in the park" + (inspired != null ? "; and " + p.LabelShort + ", who has never had a fanfare in their life, came away from it inspired (" + inspired + ")." : "; and " + p.LabelShort + ", who has never had a fanfare in their life, came away from it walking taller."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the euphonium parasaurolophus's song (round 917)
        static void Euphonium(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                var near = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) near.Add(p);
                if (near.Count == 0) continue;
                mem.euphoniumSang = true;
                int ended = 0;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (!Hunting(a)) continue;
                    try { a.MentalState.RecoverFromState(); ended++; }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBandstand.Euphonium: " + e, 81224213); } catch { } }
                }
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += SongRest;
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += SongJoy;
                    PitThoughts.Give(p, "OS_PitThought_Euphonium");
                }
                PitLog log = PitLog.Get;
                var learned = new List<string>();
                foreach (Pawn p in near)
                {
                    int i = Pick();
                    if (log != null && !log.tunesHeard.Contains(Tune(i))) { log.tunesHeard.Add(Tune(i)); learned.Add(Tune(i)); }
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*a long low note*", 6f);
                Messages.Message("The euphonium parasaurolophus came round the drowned bandstand, very slowly, and sang through its crest, in a voice so low and warm and silver that everyone in the park sat down where they were to listen, on the grass, on the steps, on the folding chairs" + (ended > 0 ? ", and " + (ended == 1 ? "the one thing that was hunting lay down too" : "the " + ended + " things that were hunting lay down too") : "") + ". " + (learned.Count > 0 ? "There were tunes in it the colony had never heard: " + string.Join(", ", learned.ToArray()) + ". (" + Known(log) + " of " + Playable + " tunes.)" : "Nobody could have said what it was; only that they knew it."), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- a plaque (round 918)
        static void Plaque(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.plaqueRead.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, PlaqueReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.plaqueRead.Add(p.thingIDNumber);
                Pawn who = null;
                int stage = 0;
                try
                {
                    var dead = new List<Pawn>();
                    foreach (Pawn w in Find.WorldPawns.AllPawnsDead) if (w.RaceProps.Humanlike && w.Faction == Faction.OfPlayer) dead.Add(w);
                    if (dead.Count > 0)
                    {
                        Pawn fond = null; int best = PlaqueFond - 1;
                        if (p.relations != null) foreach (Pawn w in dead) { int o = p.relations.OpinionOf(w); if (o > best) { best = o; fond = w; } }
                        who = fond != null ? fond : dead.RandomElement();
                        stage = fond != null ? 2 : 1;
                    }
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBandstand.Plaque: " + e, 81224214); } catch { } }
                string name = who != null ? who.Name.ToStringFull : Strangers.RandomElement();
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += PlaqueRest;
                PitThoughts.Give(p, "OS_PitThought_Plaque", stage);
                MoteMaker.ThrowText(s.DrawPos, map, "*in loving memory*", 4f);
                Messages.Message(p.LabelShort + " sat down for a moment on a park-bench wombat in the drowned park, as you would on a park bench, and it did not seem to mind; and there was a little brass plaque on its rump, as there is on a park bench, and it said: In loving memory of " + name + ", who loved this park." + (stage == 2 ? " They sat a while longer than they meant to." : stage == 1 ? " It was one of ours." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- deckchairs, twopence (round 1494)
        static void Deckchairs(Map map, PitMapMemory mem, List<Thing> stands)
        {
            if (PitBiomes.NightNow()) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || mem.deckchairFor.Contains(id)) continue;
                Thing t = Near(stands, p.Position, ChairReach);
                if (t == null || p.Position.InHorDistOf(t.Position, Reach)) { mem.deckNear.Remove(id); continue; }
                if (p.pather != null && p.pather.MovingNow) continue;
                int n;
                mem.deckNear.TryGetValue(id, out n);
                mem.deckNear[id] = ++n;
                if (n < DeckLooks) continue;
                mem.deckNear.Remove(id);
                mem.deckchairFor.Add(id);
                Deckchair(p, t, map);
                return;
            }
        }

        static void Deckchair(Pawn p, Thing stand, Map map)
        {
            PitLog log = PitLog.Get;
            bool tune = log != null && !log.tunesHeard.Contains(DeckTune);
            if (tune) log.tunesHeard.Add(DeckTune);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TicketDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += DeckRest;
            PitThoughts.Give(p, "OS_PitThought_HiredDeckchair");
            if (!p.Drafted)
            {
                try
                {
                    Job job = JobMaker.MakeJob(JobDefOf.Wait);
                    job.expiryInterval = SitTicks;
                    job.overrideFacing = Rot4.FromAngleFlat((stand.Position.ToVector3() - p.Position.ToVector3()).AngleFlat());
                    p.jobs.StartJob(job, JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBandstand.Deckchair: " + e, 81237251); } catch { } }
            }
            MoteMaker.ThrowText(p.DrawPos, map, tune ? "*" + DeckTune + "*" : "*twopence*", 4f);
            Messages.Message(p.LabelShort + " stood about among the folding chairs of the drowned park long enough to be taken for a customer, and somebody, nobody, unfolded a deckchair behind them with a clack and a creak, and they sat down in it, facing the bandstand, because what else do you do. A ticket was torn off a roll, twopence, and tucked into their hand, damp, and the attendant went off along the rows " + (tune ? "whistling a comic song with a part for the audience, Deckchairs, Twopence, which nobody in the colony had heard before; now somebody can hum it. (" + Known(log) + " of " + Playable + " tunes.)" : "whistling, and did not come back for the chair."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // HUMMED OFF THE PAGE (round 1546): a page of drowned sheet music at home. Now and then a colonist awake within HumReach
    // hums the tune off it, once a day each: HumJoy recreation and OS_PitThought_HummedTune, stage 1 if the little
    // bandstand is in the same room and plays along.
    public class CompPitSheetMusic : ThingComp
    {
        public const float HumReach = 2f, HumJoy = 0.05f, HumChance = 0.3f;
        int day = -1;
        List<int> hummed = new List<int>();

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref day, "osSheetHumDay", -1);
            Scribe_Collections.Look(ref hummed, "osSheetHummed", LookMode.Value);
            if (hummed == null) hummed = new List<int>();
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned || !Rand.Chance(HumChance)) return;
                Map map = parent.Map;
                CesspitDive cd = CesspitDive.Get;
                if (cd != null && cd.layer == map) return;      // at home, not down a layer
                int today = GenLocalDate.DayOfYear(map) + 60 * GenLocalDate.Year(map);
                if (today != day) { day = today; hummed.Clear(); }
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.Downed || hummed.Contains(p.thingIDNumber) || !p.Position.InHorDistOf(parent.Position, HumReach)) continue;
                    hummed.Add(p.thingIDNumber);
                    PitLog log = PitLog.Get;
                    string tune = log != null && log.tunesHeard.Count > 0 ? log.tunesHeard.RandomElement() : null;
                    bool along = false;
                    Room room = parent.GetRoom();
                    if (room != null && !room.PsychologicallyOutdoors)
                        foreach (Building_PitHomeBandstand b in map.listerBuildings.AllBuildingsColonistOfClass<Building_PitHomeBandstand>())
                            if (b.GetRoom() == room) { along = true; break; }
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += HumJoy;
                    PitThoughts.Give(p, "OS_PitThought_HummedTune", along ? 1 : 0);
                    MoteMaker.ThrowText(p.DrawPos, map, tune != null ? "*hums " + tune + "*" : "*hums*", 3f);
                    if (along) MoteMaker.ThrowText(parent.DrawPos, map, "*the little bandstand plays along*", 3f);
                    return;
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the drowned sheet music: " + e, 81237501); } catch { } }
        }
    }

    public class CompProperties_PitSheetMusic : CompProperties { public CompProperties_PitSheetMusic() { compClass = typeof(CompPitSheetMusic); } }

    // A little bandstand from the drowned park, at home (round 919): every evening at PlayHour it plays one of the
    // band's tunes, and everyone awake in its room listens.
    public class Building_PitHomeBandstand : Building
    {
        public const int PlayHour = 19;
        public const float EveningJoy = 0.15f;
        int lastDay = -1, evenings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeBandstandDay", -1);
            Scribe_Values.Look(ref evenings, "osHomeBandstandEvenings", 0);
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
                evenings++;
                int i = Rand.Range(0, PitBandstand.Tunes.Length);
                MoteMaker.ThrowText(DrawPos, Map, "*" + PitBandstand.Tune(i) + "*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += EveningJoy;
                    PitThoughts.Give(p, "OS_PitThought_EveningTune");
                    there.Add(p.LabelShort);
                }
                if (there.Count > 0) Messages.Message("The little bandstand from the drowned park played " + PitBandstand.Tune(i) + " this evening, very small and very clear, as it does every evening, and " + string.Join(", ", there.ToArray()) + (there.Count == 1 ? " stopped what they were doing to listen." : " stopped what they were doing to listen."), new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the little bandstand: " + e, 81237007); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Tunes from the drowned bandstand: " + (log != null ? log.tunesHeard.Count : 0) + " of " + PitBandstand.Tunes.Length + "\nEvenings it has played: " + evenings;
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
