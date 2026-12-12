// THE DROWNED CANAL LOCK (round 1100), a stratum below the unbottom. A lock-keeper's cottage and a flight of locks sunk
// whole: the stone chambers with their heavy oak gates, the balance beams worn smooth by a hundred years of backs, the
// paddle gear with its rack and pawl, the windlass on its hook by the cottage door, the lock-keeper's ledger on the
// sill, a floor of towpath cobbles (OS_PitTowpath), and at the lock gates (OS_PitFeature_LockGate), waiting in the
// pound above, sixteen narrowboats that were never let through, each with its name painted on the cabin side and its
// load under a sheet, entered in the ledger and never signed out. By day windlass bilbies, sluice dippers and puddle
// flamingos; at night legger stick insects, tiller spider monkeys, and the paddle shoebill, which hunts. Very rarely the
// painted iguanodon.
// Redesign 47 (9 Dec): these were a crab, a jelly, a snail, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - LET THROUGH (round 1100). A diver who stands at the lock gates (within Reach) WorkLooks looks, once a dive each
//    (boatThroughBy), reads one of Boats in the ledger, one the colony has not let through yet if any
//    (PitLog.boatsThrough), and works it through the lock at last: shuts the gates behind it, winds the paddles, lets the
//    chamber fill, leans on the beam, and signs it out in the ledger. WorkJoy recreation and OS_PitThought_LetThrough
//    (+3). The first boat the colony ever lets through, every gate on the flight swings open at once, as if the whole
//    canal were moving again. ErrorOnce 81224358 (the tick hook in PitHunt).
//  - Put your back into it (round 1101). By day a diver who comes within WindlassReach of a windlass bilby, once a dive
//    each (windlassBy), watches it dig, round and round, slow and steady, never snatching at it, the way the lock-keepers
//    wound the paddles and the navvies who dug the cut hauled up the spoil, and goes away with the swing of it:
//    OS_PitBackIntoIt for a good while (MiningSpeed +0.25, in the hediff), long enough to bring home and dig with
//    there. (The apiary's comb hamerkop makes building quicker; this is the digging.) ErrorOnce 81224359.
//  - Bracing (round 1102). By day a diver who comes within SluiceReach of a sluice dipper, once a dive each (bracedBy),
//    is caught in the cold green shower it shakes off, like standing under an opened paddle, and comes out of it
//    gasping and wide awake: SluiceRest rest at once, and OS_PitThought_Braced (+2, half a day). ErrorOnce 81224360.
//  - Puddled (round 1103). By day a diver who comes within PuddleReach of a puddle flamingo, once a dive each
//    (puddledBy), has it dab every bruise and graze they have with a cool poultice of blue-grey puddling
//    clay, the clay a canal is lined with to keep the water in, the old cure the boat people used on a horse's
//    galls: OS_PitClayPoultice for a good while (InjuryHealingFactor +0.3, in the hediff), and their wounds knit
//    quicker. (Bleeding less was the hospital's; a temperature coat was the pottery's; this is the healing.)
//    ErrorOnce 81224361.
//  - Legged through (round 1104). At night a diver who comes within LeggerReach of a legger stick insect, once a dive each
//    (leggedBy), lies back beside it the way the leggers lay on a plank across the bow, and walks with it along the
//    brick wall of the chamber in the dark, step after step, the way the boats were legged through the tunnels; and
//    the wall under their boots goes smooth, as the tunnel walls did under a hundred years of leggers: they come away
//    with the feel of it, OS_PitLeggedThrough for a good while (SmoothingSpeed +0.4, in the hediff), and any stone they
//    smooth at home goes quicker. ErrorOnce 81224362.
//  - A hip on the tiller (round 1105). At night a diver who comes within TillerReach of a tiller spider monkey, once a dive
//    each (steeredBy), finds it hanging at the stern of a drowned boat with its tail on the tiller and its hands busy at
//    the little cabin range, steering and cooking at once, the way the boat women did, with a hip against the tiller
//    and the pot on the stove and never a bump on the bank: they pick up the trick of doing two things at once in a
//    small space, OS_PitHipOnTheTiller for a good while (CookSpeed +0.3, in the hediff). ErrorOnce 81224363.
//  - Dragged under (round 1106). A hunting paddle shoebill that comes within DragReach of a diver drags them down into the
//    rush of the sluice, round and over in the cold green roar of an opened paddle: OS_PitSluiceDragged for a while
//    (breathing and moving down, a little pain), and it does not come back to them for DragCool ticks (draggedAt, per
//    bird). A diver braced by a sluice dipper that dive (bracedBy, round 1102) is wide awake to it and kicks free.
//    ErrorOnce 81224364.
//  - The keeper's horn (round 1107). At OpenHour (nine in the morning), once a dive (lockOpened), if any awake diver is
//    within OpenReach of the lock gates: somewhere up the flight the lock-keeper's horn sounds for the lock opening,
//    and they work the first boat of the day through together, all hands on the beams. Every diver there: OpenJoy
//    recreation, anyone dragged under shakes it off (OS_PitSluiceDragged gone), OS_PitThought_KeepersHorn (+3); one
//    more boat goes through for the log (PitLog.boatsThrough); and the paddles are wound shut for the day, so every
//    paddle shoebill on the layer has no rush to drag anyone into and stops hunting. ErrorOnce 81224365.
//  - The painted iguanodon (round 1108). The first time in a dive a standing diver comes within WhaleReach of it
//    (paintedSeen), it comes up the flight, deep green and cream and dotted with painted roses, and as it passes every
//    gate on the flight swings open at once and the water in every pound rises; every colonist on the layer works a
//    boat through on the rising water (one for the log each, PitLog.boatsThrough, a new one if any are left;
//    boatThroughBy, so the gates' own boat is theirs already this dive), WorkJoy recreation, OS_PitThought_LetThrough,
//    and anyone dragged under is lifted clear (OS_PitSluiceDragged gone). The paddle shoebills are carried off up the cut
//    on the rising water and stop hunting. ErrorOnce 81224366.
//  - THE LAST BOAT (round 1109, the finale). Once the colony has let every one of Boats through (PitLog.boatsThrough),
//    the next time divers are on the layer the boat that was in the chamber on the night the water came, with the gates
//    shut behind it and the paddles half wound, has been worked through in the night by nobody, the chamber filled and
//    the top gate opened and the boat gone on up the cut, and in the lock-keeper's ledger, signed out at last in the
//    keeper's careful hand, the colony's name. Hung on the balance beam, the keeper's brass horn. Every hunter on the
//    layer recovers, every diver there has their recreation filled and is remembered (PitLog.canalCrew), every
//    colonist has OS_PitThought_LastBoat (+6 there, +3 at home), and a letter tells it. The horn is given to one of
//    them, minified, as OS_PitHomeLockHorn (Building_PitHomeLockHorn: every morning at OpenHour, nine o'clock, it
//    sounds by itself for the lock opening, and whoever is awake in its room has OS_PitThought_LockHorn, +3 for the
//    lock's crew and +2 for the rest). Then the lock is closed (PitLog.canalClosed; Closed, a hush in PitHunt).
//    ErrorOnce 81224367.
//  - Also (round 1517): The boat in the chamber, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.boatsThrough at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
//  - Washed up at the gates (round 1535). A diver the paddle shoebill drags under for the WashUpAfter-th time in a
//    dive (dragCount, by diver) is torn out of its bill by the rush of the sluice and carried the length of the
//    chamber, and washed up against the nearest lock gate (to a free cell within Reach of it), once a dive each
//    (washedUpBy). Being there counts as standing at the gates: if they are on their feet and have not let a boat
//    through yet this dive, they take the windlass down and do (LetThrough, the log, WorkJoy and
//    OS_PitThought_LetThrough). Either way they are out of the shoebill's reach for now. ErrorOnce 81237451.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitCanal
    {
        public const string Key = "Canal", GateDef = "OS_PitFeature_LockGate", Floor = "OS_PitTowpath", WhaleDef = "Fish_Pit_PaintedWhale";
        public const float Reach = 2.5f, WorkJoy = 0.15f, WhaleReach = 6f;
        public const int WorkLooks = 2;
        public const string WindlassDef = "Fish_Pit_WindlassCrab", BackDef = "OS_PitBackIntoIt";
        public const float WindlassReach = 1.9f;
        public const string SluiceDef = "Fish_Pit_SluiceJelly";
        public const float SluiceReach = 1.9f, SluiceRest = 0.25f;
        public const string PuddleDef = "Fish_Pit_PuddleSnail", ClayDef = "OS_PitClayPoultice";
        public const float PuddleReach = 1.9f;
        public const string LeggerDef = "Fish_Pit_LeggerEel", LeggedDef = "OS_PitLeggedThrough";
        public const float LeggerReach = 2.5f;
        public const string TillerDef = "Fish_Pit_TillerCuttle", HipDef = "OS_PitHipOnTheTiller";
        public const float TillerReach = 1.9f;
        public const string SharkDef = "Fish_Pit_PaddleShark", DraggedDef = "OS_PitSluiceDragged";
        public const float DragReach = 2.5f;
        public const int DragCool = 3000;
        public const int OpenHour = 9;
        public const int WashUpAfter = 3;
        public const string HomeDef = "OS_PitHomeLockHorn";
        public const float OpenReach = 6f, OpenJoy = 0.2f;

        // "whose|what": the boat's name and its load, as it stands in the ledger
        public static readonly string[] Boats = {
            "the Mary Ellen|forty ton of coal for the gasworks, and a cage of canaries for the publican's wife",
            "the Two Sisters|bricks for the new chapel, every one of them stamped",
            "the Kingfisher|a piano under a tarpaulin, for a schoolroom up the cut",
            "the Perseverance|salt from the flashes, and a sack of letters nobody would carry by road",
            "the Rose of Sharon|pottery packed in straw, and a christening mug wrapped on its own",
            "the Lady Margaret|timber for a lock-gate that was never fitted",
            "the Hope|lime for the fields, and the boatman's mother, going to see the sea",
            "the Comet|a wedding party, in their best, with the cake in a hatbox on the cabin roof",
            "the Sparrow|grain for the mill, and a dog that would not get off",
            "the Endeavour|cast-iron railings for a park that never opened",
            "the Water Lily|nothing at all, coming home empty and light and fast",
            "the Bonny Jean|china clay, white as a sheet, and a boy who had run away to the boats",
            "the Grace Darling|a doctor going up the flight in a hurry, with his bag",
            "the Unity|stone for a bridge, numbered block by block",
            "the Little Wonder|apples from the orchards, the whole boat smelling of them",
            "the night the water came|a boat in the chamber with the gates shut behind it, the paddles half wound, waiting for the water to rise"
        };

        public static string Whose(int i) { string s = Boats[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Boats[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The boat in the chamber (the last of Boats) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Boats.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.boatsThrough.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.canalClosed && Known(fin) >= Ordinary) { LastBoat(map, fin); return; }
            if (!PitBiomes.NightNow())
            {
                try { Windlass(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.Windlass: " + e, 81224359); } catch { } }
                try { Sluice(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.Sluice: " + e, 81224360); } catch { } }
                try { Puddle(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.Puddle: " + e, 81224361); } catch { } }
            }
            else
            {
                try { Legging(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.Legging: " + e, 81224362); } catch { } }
                try { Tiller(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.Tiller: " + e, 81224363); } catch { } }
            }
            if (!mem.paintedSeen)
            {
                try { PaintedWhale(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.PaintedWhale: " + e, 81224366); } catch { } }
            }
            try { Drag(map, mem); }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.Drag: " + e, 81224364); } catch { } }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GateDef);
            if (def == null) return;
            List<Thing> gates = map.listerThings.ThingsOfDef(def);
            if (gates.Count == 0) return;
            if (!mem.lockOpened && GenLocalDate.HourOfDay(map) == OpenHour)
            {
                try { KeepersHorn(map, mem, gates); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.KeepersHorn: " + e, 81224365); } catch { } }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.boatThroughBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(gates, p.Position, Reach);
                if (t == null) { mem.gateNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.gateNear.TryGetValue(p.thingIDNumber, out n);
                mem.gateNear[p.thingIDNumber] = ++n;
                if (n < WorkLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*a name in the ledger*", 3f); continue; }
                mem.gateNear.Remove(p.thingIDNumber);
                mem.boatThroughBy.Add(p.thingIDNumber);
                LetThrough(p, t, map);
            }
        }

        // ---------------------------------------------------------------- put your back into it (round 1101)
        static void Windlass(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BackDef);
            if (hd == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.windlassBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, WindlassDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, WindlassReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.windlassBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(c.DrawPos, map, "*scrape, scrape, scrape*", 4f);
                Messages.Message(p.LabelShort + " crouched by a windlass bilby digging under the paddle gear of the drowned canal lock and watched it dig, round and round, slow and steady, the soil coming up behind it, never snatching at it and never stopping, the way the lock-keepers wound the paddles and the navvies who dug the cut hauled up the spoil. " + p.LabelShort + " has the swing of it now, and for a good while any digging they do will go quicker: put your back into it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- bracing (round 1102)
        static void Sluice(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.bracedBy.Contains(p.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, SluiceDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, SluiceReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.bracedBy.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += SluiceRest;
                PitThoughts.Give(p, "OS_PitThought_Braced");
                MoteMaker.ThrowText(j.DrawPos, map, "*whoosh*", 4f);
                Messages.Message(p.LabelShort + " came too close to a sluice dipper as it came bobbing out from under the rush of the sluice in the drowned canal lock, and was caught in the cold green shower it shook off, like standing right under a paddle as it is wound open, and came out of it gasping, and laughing, and wide awake.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- puddled (round 1103)
        static void Puddle(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(ClayDef);
            if (hd == null) return;
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.puddledBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, PuddleDef); if (snails.Count == 0) return; }
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, PuddleReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.puddledBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(s.DrawPos, map, "*dab, dab*", 4f);
                Messages.Message("A puddle flamingo stalked up to " + p.LabelShort + " on the bed of the drowned canal lock, caked to the knees, and wherever there was a bruise or a graze it dabbed on with its bill a cool poultice of blue-grey puddling clay, the clay a canal is lined with to keep the water in, the old cure the boat people put on a horse's galls. For a good while " + p.LabelShort + "'s hurts will knit quicker.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- legged through (round 1104)
        static void Legging(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(LeggedDef);
            if (hd == null) return;
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.leggedBy.Contains(p.thingIDNumber)) continue;
                if (eels == null) { eels = PitLido.Alive(map, LeggerDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, LeggerReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.leggedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(e.DrawPos, map, "*step, step, step*", 4f);
                Messages.Message(p.LabelShort + " lay back beside a legger stick insect in the dark of the drowned canal lock, the way the leggers lay on a plank across the bow, and walked with it along the brick wall of the chamber, step for its slow step, step after step on their back, the way the boats were legged through the tunnels before there were engines. Under their boots the bricks went smooth, as the tunnel walls did under a hundred years of leggers, and " + p.LabelShort + " has the feel of it now: any stone they smooth will go quicker for a good while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a hip on the tiller (round 1105)
        static void Tiller(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(HipDef);
            if (hd == null) return;
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.steeredBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, TillerDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, TillerReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.steeredBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(c.DrawPos, map, "*steady as she goes*", 4f);
                Messages.Message(p.LabelShort + " found a tiller spider monkey at the stern of a drowned narrowboat in the canal lock, its tail curled round the tiller and its hands busy at the little cabin range below, steering and cooking at once, the way the boat women did, a hip against the tiller and the pot on the stove and never a bump on the bank. " + p.LabelShort + " watched until they had the trick of it, and for a good while anything they cook will go quicker.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the last boat (round 1109, the finale)
        static void LastBoat(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.canalClosed = true;
            if (!log.boatsThrough.Contains(Whose(Boats.Length - 1))) log.boatsThrough.Add(Whose(Boats.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.LastBoat: " + e, 81224367); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
                if (!log.canalCrew.Contains(p.LabelShort)) log.canalCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastBoat", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*a horn, up the flight*", 6f);
            Find.LetterStack.ReceiveLetter("The last boat", col + " has let every boat in the lock-keeper's ledger through the drowned canal lock now, from " + Whose(0) + ", with " + ForWhat(0) + ", to " + Whose(Boats.Length - 2) + ", with " + ForWhat(Boats.Length - 2) + ", and signed every one of them out, through at last, late as it was.\n\nAll but one, it seemed: the boat that was in the chamber on the night the water came, with the gates shut behind it and the paddles half wound, waiting for the water to rise. When " + names.ToCommaList(true) + " came down, it had been worked through in the night by nobody: the paddles wound up, the chamber filled, the top gate open, and the boat gone on up the cut, and in the ledger on the sill, signed out at last in the keeper's careful hand, was " + col + ". Hung on the end of the balance beam was the lock-keeper's brass horn.\n\nThe paddle shoebill stood still on the bottom of the empty chamber and did not hunt anyone. Every gate on the flight swung shut, slow and heavy, one after another, all the way up. And the canal went quiet for good, and " + by.LabelShort + " took the horn down off the beam and brought it up.\n\nAt home, every morning at nine, the hour the lock opened, it sounds by itself for the start of the working day.\n\nThe lock is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.canalClosed;
        }

        // ---------------------------------------------------------------- the painted iguanodon (round 1108)
        static void PaintedWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.paintedSeen = true;
                PitLog log = PitLog.Get;
                HediffDef dragged = DefDatabase<HediffDef>.GetNamedSilentFail(DraggedDef);
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.boatsThrough.Contains(Whose(i));
                    if (isNew) log.boatsThrough.Add(Whose(i));
                    if (!mem.boatThroughBy.Contains(p.thingIDNumber)) mem.boatThroughBy.Add(p.thingIDNumber);
                    mem.gateNear.Remove(p.thingIDNumber);
                    done.Add(p.LabelShort + " worked " + Whose(i) + " through" + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += WorkJoy;
                    if (dragged != null && p.health != null)
                    {
                        Hediff h = p.health.hediffSet.GetFirstHediffOfDef(dragged);
                        if (h != null) p.health.RemoveHediff(h);
                    }
                    PitThoughts.Give(p, "OS_PitThought_LetThrough");
                }
                int off = 0;
                foreach (Pawn s in PitLido.Alive(map, SharkDef))
                {
                    if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                    MoteMaker.ThrowText(s.DrawPos, map, "*carried off up the cut*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*every gate on the flight swings open*", 6f);
                Messages.Message("The painted iguanodon came up the flight of the drowned canal lock, vast and deep green and cream, dotted all over with painted roses like the cabin doors of the boats, and as it passed every gate on the flight swung open at once and the water in every pound rose, slow and green and full of light. Everyone down there worked a boat through on the rising water: " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " boats.)" : "") + (off > 0 ? " And the paddle shoebill was carried off up the cut on the rising water, and has stopped hunting." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the keeper's horn (round 1107)
        static void KeepersHorn(Map map, PitMapMemory mem, List<Thing> gates)
        {
            var hands = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && p.Awake() && Near(gates, p.Position, OpenReach) != null) hands.Add(p);
            if (hands.Count == 0) return;
            mem.lockOpened = true;
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.boatsThrough.Contains(Whose(i));
            if (isNew) log.boatsThrough.Add(Whose(i));
            HediffDef dragged = DefDatabase<HediffDef>.GetNamedSilentFail(DraggedDef);
            var names = new List<string>();
            foreach (Pawn p in hands)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += OpenJoy;
                if (dragged != null && p.health != null)
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(dragged);
                    if (h != null) p.health.RemoveHediff(h);
                }
                PitThoughts.Give(p, "OS_PitThought_KeepersHorn");
            }
            int off = 0;
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                MoteMaker.ThrowText(s.DrawPos, map, "*the paddles are shut*", 3f);
            }
            Thing at = Near(gates, hands[0].Position, OpenReach);
            MoteMaker.ThrowText(at.DrawPos, map, "*a horn, up the flight*", 5f);
            Messages.Message("Nine in the morning in the drowned canal lock, and somewhere up the flight the lock-keeper's horn sounded for the lock opening, long and low, the way it did every morning, and " + names.ToCommaList(true) + " worked the first boat of the day through together, all hands on the beams: " + Whose(i) + ", with " + ForWhat(i) + ", signed out in the ledger at last." + (isNew ? " (" + Known(log) + " of " + Ordinary + " boats.)" : "") + " Anyone still choking from the sluice got their breath back on the beam. And when the boat was through they wound the paddles shut for the day" + (off > 0 ? ", and the paddle shoebill, with no rush to drag anyone into, folded its neck and stood on the bottom of the chamber and has stopped hunting." : "."), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- dragged under (round 1106)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void Drag(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, SharkDef);
            if (sharks.Count == 0) return;
            HediffDef dragged = DefDatabase<HediffDef>.GetNamedSilentFail(DraggedDef);
            if (dragged == null) return;
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                if (s.stances != null && s.stances.stunner != null && s.stances.stunner.Stunned) continue;
                int at;
                if (mem.draggedAt.TryGetValue(s.thingIDNumber, out at) && now - at < DragCool) continue;
                Pawn d = null; float best = DragReach * DragReach + 0.01f;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead || p.health == null) continue;
                    float dd = p.Position.DistanceToSquared(s.Position);
                    if (dd <= best) { best = dd; d = p; }
                }
                if (d == null) continue;
                mem.draggedAt[s.thingIDNumber] = now;
                if (mem.bracedBy.Contains(d.thingIDNumber))
                {
                    MoteMaker.ThrowText(d.DrawPos, map, "*kicks free*", 4f);
                    Messages.Message("The paddle shoebill lunged out of the dark of the drowned canal lock and took " + d.LabelShort + " by the ankle in its great bill to drag them down into the rush of the sluice, but " + d.LabelShort + " was wide awake to it, braced by a sluice dipper's cold shower earlier, and kicked free before it could pull them under. The paddle shoebill went back to standing still in the dark.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                Hediff old = d.health.hediffSet.GetFirstHediffOfDef(dragged);
                if (old != null) d.health.RemoveHediff(old);
                d.health.AddHediff(dragged);
                int times;
                mem.dragCount.TryGetValue(d.thingIDNumber, out times);
                mem.dragCount[d.thingIDNumber] = ++times;
                if (times >= WashUpAfter && !mem.washedUpBy.Contains(d.thingIDNumber))
                {
                    bool washed = false;
                    try { washed = WashUp(d, map, mem, times); }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitCanal.WashUp: " + e, 81237451); } catch { } }
                    if (washed) continue;
                }
                MoteMaker.ThrowText(d.DrawPos, map, "*dragged under*", 4f);
                Messages.Message("The paddle shoebill lunged out of the dark of the drowned canal lock and took " + d.LabelShort + " by the ankle in its great bill and dragged them down into the rush of the sluice, round and over in the cold green roar of an opened paddle, before it let them go. They came up choking and bruised and hardly able to stand. (A diver braced by a sluice dipper's shower that dive would have kicked free.)", new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        // ---------------------------------------------------------------- washed up at the gates (round 1535)
        static bool WashUp(Pawn d, Map map, PitMapMemory mem, int times)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GateDef);
            if (def == null) return false;
            List<Thing> gates = map.listerThings.ThingsOfDef(def);
            if (gates.Count == 0) return false;
            Thing gate = null; float best = float.MaxValue;
            for (int i = 0; i < gates.Count; i++)
            {
                float dd = gates[i].Position.DistanceToSquared(d.Position);
                if (dd < best) { best = dd; gate = gates[i]; }
            }
            IntVec3 to;
            if (!CellFinder.TryFindRandomCellNear(gate.Position, map, 2, x => x.Standable(map) && x.GetFirstPawn(map) == null && x.InHorDistOf(gate.Position, Reach), out to)) return false;
            mem.washedUpBy.Add(d.thingIDNumber);
            d.Position = to;
            d.Notify_Teleported(true, true);
            MoteMaker.ThrowText(d.DrawPos, map, "*washed up at the gates*", 4f);
            string lead = "The paddle shoebill dragged " + d.LabelShort + " down into the rush of the sluice for the " + (times == 3 ? "third" : Find.ActiveLanguageWorker.OrdinalNumber(times)) + " time this dive, and this time the rush took them clean out of its bill and carried them the whole length of the chamber, round and over in the cold green roar, and washed them up against the lock gates, choking, with the windlass hanging on its hook in front of their face.";
            if (!d.Downed && !mem.boatThroughBy.Contains(d.thingIDNumber))
            {
                mem.gateNear.Remove(d.thingIDNumber);
                mem.boatThroughBy.Add(d.thingIDNumber);
                LetThrough(d, gate, map, lead + " Since they were there,");
                return true;
            }
            Messages.Message(lead + (d.Downed ? " They lay there by the gates a long while, too knocked about to work a boat, but out of the shoebill's reach." : " They had let a boat through already this dive, so they only sat against the gate a while getting their breath back, out of the shoebill's reach."), new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
            return true;
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.boatsThrough.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void LetThrough(Pawn p, Thing gate, Map map) { LetThrough(p, gate, map, null); }

        static void LetThrough(Pawn p, Thing gate, Map map, string lead)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.boatsThrough.Count == 0;
            bool isNew = log != null && !log.boatsThrough.Contains(Whose(i));
            if (isNew) log.boatsThrough.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += WorkJoy;
            PitThoughts.Give(p, "OS_PitThought_LetThrough");
            MoteMaker.ThrowText(gate.DrawPos, map, "*the gates swing open*", 5f);
            Messages.Message((lead != null ? lead + " " + p.LabelShort : p.LabelShort) + " found " + Whose(i) + " in the lock-keeper's ledger at the drowned canal lock, entered and never signed out: " + ForWhat(i) + ". Still waiting in the pound above the top gate. " + p.LabelShort + " took the windlass down off its hook and worked her through at last: shut the gates behind her, wound the paddles up until the water roared, let the chamber fill, leaned on the beam until the gate gave, and watched her go on up the cut, slow and low in the water, and signed her out in the ledger. Through at last." + (first ? " And as the first boat went through, every gate on the flight swung open at once, slow and heavy, as if the whole canal were moving again." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " boats.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // the lock-keeper's horn, given at the last boat (round 1109); not built, only given
    public class Building_PitHomeLockHorn : Building
    {
        int lastDay = -1, mornings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeLockHornDay", -1);
            Scribe_Values.Look(ref mornings, "osHomeLockHornMornings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != PitCanal.OpenHour) return;
                lastDay = day;
                mornings++;
                MoteMaker.ThrowText(DrawPos, Map, "*paaarp: the lock is open*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.canalCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_LockHorn", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the lock-keeper's horn: " + e, 81237042); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Mornings it has sounded: " + mornings + (log != null ? "\nThe lock's crew: " + log.canalCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
