// THE DROWNED CANAL LOCK (round 1100), a stratum below the unbottom. A lock-keeper's cottage and a flight of locks sunk
// whole: the stone chambers with their heavy oak gates, the balance beams worn smooth by a hundred years of backs, the
// paddle gear with its rack and pawl, the windlass on its hook by the cottage door, the lock-keeper's ledger on the
// sill, a floor of towpath cobbles (OS_PitTowpath), and at the lock gates (OS_PitFeature_LockGate), waiting in the
// pound above, sixteen narrowboats that were never let through, each with its name painted on the cabin side and its
// load under a sheet, entered in the ledger and never signed out. By day windlass crabs, sluice jellies and puddle
// snails; at night legger eels, tiller cuttles, and the paddle shark, which hunts. Very rarely the painted whale.
//  - LET THROUGH (round 1100). A diver who stands at the lock gates (within Reach) WorkLooks looks, once a dive each
//    (boatThroughBy), reads one of Boats in the ledger, one the colony has not let through yet if any
//    (PitLog.boatsThrough), and works it through the lock at last: shuts the gates behind it, winds the paddles, lets the
//    chamber fill, leans on the beam, and signs it out in the ledger. WorkJoy recreation and OS_PitThought_LetThrough
//    (+3). The first boat the colony ever lets through, every gate on the flight swings open at once, as if the whole
//    canal were moving again. ErrorOnce 81224358 (the tick hook in PitHunt).
//  - Put your back into it (round 1101). By day a diver who comes within WindlassReach of a windlass crab, once a dive
//    each (windlassBy), watches it turn and turn, slow and steady, never snatching at it, the way the lock-keepers
//    wound the paddles and the navvies who dug the cut hauled up the spoil, and goes away with the swing of it:
//    OS_PitBackIntoIt for a good while (MiningSpeed +0.25, in the hediff), long enough to bring home and dig with
//    there. (The apiary's comb crab makes building quicker; this is the digging.) ErrorOnce 81224359.
//  - Bracing (round 1102). By day a diver who comes within SluiceReach of a sluice jelly, once a dive each (bracedBy),
//    is caught in the cold green rush that streams off it, like standing under an opened paddle, and comes out of it
//    gasping and wide awake: SluiceRest rest at once, and OS_PitThought_Braced (+2, half a day). ErrorOnce 81224360.
//  - Puddled (round 1103). By day a diver who comes within PuddleReach of a puddle snail, once a dive each
//    (puddledBy), has it creep over every bruise and graze they have and lay on a cool poultice of blue-grey puddling
//    clay, the clay a canal is lined with to keep the water in, the old cure the boat people used on a horse's
//    galls: OS_PitClayPoultice for a good while (InjuryHealingFactor +0.3, in the hediff), and their wounds knit
//    quicker. (Bleeding less was the hospital's; a temperature coat was the pottery's; this is the healing.)
//    ErrorOnce 81224361.
//  - Legged through (round 1104). At night a diver who comes within LeggerReach of a legger eel, once a dive each
//    (leggedBy), lies back beside it the way the leggers lay on a plank across the bow, and walks with it along the
//    brick wall of the chamber in the dark, step after step, the way the boats were legged through the tunnels; and
//    the wall under their boots goes smooth, as the tunnel walls did under a hundred years of leggers: they come away
//    with the feel of it, OS_PitLeggedThrough for a good while (SmoothingSpeed +0.4, in the hediff), and any stone they
//    smooth at home goes quicker. ErrorOnce 81224362.
//  - A hip on the tiller (round 1105). At night a diver who comes within TillerReach of a tiller cuttle, once a dive
//    each (steeredBy), finds it hanging at the stern of a drowned boat with one arm on the tiller and the rest busy at
//    the little cabin range, steering and cooking at once, the way the boat women did, with a hip against the tiller
//    and the pot on the stove and never a bump on the bank: they pick up the trick of doing two things at once in a
//    small space, OS_PitHipOnTheTiller for a good while (CookSpeed +0.3, in the hediff). ErrorOnce 81224363.
//  - Dragged under (round 1106). A hunting paddle shark that comes within DragReach of a diver drags them down into the
//    rush of the sluice, round and over in the cold green roar of an opened paddle: OS_PitSluiceDragged for a while
//    (breathing and moving down, a little pain), and it does not come back to them for DragCool ticks (draggedAt, per
//    shark). A diver braced by a sluice jelly that dive (bracedBy, round 1102) is wide awake to it and kicks free.
//    ErrorOnce 81224364.
//  - The keeper's horn (round 1107). At OpenHour (nine in the morning), once a dive (lockOpened), if any awake diver is
//    within OpenReach of the lock gates: somewhere up the flight the lock-keeper's horn sounds for the lock opening,
//    and they work the first boat of the day through together, all hands on the beams. Every diver there: OpenJoy
//    recreation, anyone dragged under shakes it off (OS_PitSluiceDragged gone), OS_PitThought_KeepersHorn (+3); one
//    more boat goes through for the log (PitLog.boatsThrough); and the paddles are wound shut for the day, so every
//    paddle shark on the layer has no rush to drag anyone into and stops hunting. ErrorOnce 81224365.
//  - The painted whale (round 1108). The first time in a dive a standing diver comes within WhaleReach of it
//    (paintedSeen), it comes up the flight, deep green and cream and dotted with painted roses, and as it passes every
//    gate on the flight swings open at once and the water in every pound rises; every colonist on the layer works a
//    boat through on the rising water (one for the log each, PitLog.boatsThrough, a new one if any are left;
//    boatThroughBy, so the gates' own boat is theirs already this dive), WorkJoy recreation, OS_PitThought_LetThrough,
//    and anyone dragged under is lifted clear (OS_PitSluiceDragged gone). The paddle sharks are carried off up the cut
//    on the rising water and stop hunting. ErrorOnce 81224366.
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

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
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
                MoteMaker.ThrowText(c.DrawPos, map, "*click, click, click*", 4f);
                Messages.Message(p.LabelShort + " crouched by a windlass crab on the paddle gear of the drowned canal lock and watched it turn, and turn, slow and steady, the pawl clicking over the rack, never snatching at it and never stopping, the way the lock-keepers wound the paddles and the navvies who dug the cut hauled up the spoil. " + p.LabelShort + " has the swing of it now, and for a good while any digging they do will go quicker: put your back into it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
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
                Messages.Message(p.LabelShort + " came too close to a sluice jelly in the chamber of the drowned canal lock and was caught in the cold green rush that streams off it, like standing right under a paddle as it is wound open, and came out of it gasping, and laughing, and wide awake.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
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
                MoteMaker.ThrowText(s.DrawPos, map, "*squelch*", 4f);
                Messages.Message("A puddle snail crept up over " + p.LabelShort + " on the bed of the drowned canal lock, slow and thorough, and wherever there was a bruise or a graze it stopped and laid on a cool poultice of blue-grey puddling clay, the clay a canal is lined with to keep the water in, the old cure the boat people put on a horse's galls. For a good while " + p.LabelShort + "'s hurts will knit quicker.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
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
                Messages.Message(p.LabelShort + " lay back beside a legger eel in the dark of the drowned canal lock, the way the leggers lay on a plank across the bow, and walked with it along the brick wall of the chamber, step after step on their back, the way the boats were legged through the tunnels before there were engines. Under their boots the bricks went smooth, as the tunnel walls did under a hundred years of leggers, and " + p.LabelShort + " has the feel of it now: any stone they smooth will go quicker for a good while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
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
                Messages.Message(p.LabelShort + " found a tiller cuttle at the stern of a drowned narrowboat in the canal lock, one arm on the tiller and the rest busy at the little cabin range below, steering and cooking at once, the way the boat women did, a hip against the tiller and the pot on the stove and never a bump on the bank. " + p.LabelShort + " watched until they had the trick of it, and for a good while anything they cook will go quicker.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the painted whale (round 1108)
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
                Messages.Message("The painted whale came up the flight of the drowned canal lock, vast and deep green and cream, dotted all over with painted roses like the cabin doors of the boats, and as it passed every gate on the flight swung open at once and the water in every pound rose, slow and green and full of light. Everyone down there worked a boat through on the rising water: " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + log.boatsThrough.Count + " of " + Boats.Length + " boats.)" : "") + (off > 0 ? " And the paddle shark was carried off up the cut on the rising water, and has stopped hunting." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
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
            Messages.Message("Nine in the morning in the drowned canal lock, and somewhere up the flight the lock-keeper's horn sounded for the lock opening, long and low, the way it did every morning, and " + names.ToCommaList(true) + " worked the first boat of the day through together, all hands on the beams: " + Whose(i) + ", with " + ForWhat(i) + ", signed out in the ledger at last." + (isNew ? " (" + log.boatsThrough.Count + " of " + Boats.Length + " boats.)" : "") + " Anyone still choking from the sluice got their breath back on the beam. And when the boat was through they wound the paddles shut for the day" + (off > 0 ? ", and the paddle shark, with no rush to drag anyone into, sank to the bottom of the chamber and has stopped hunting." : "."), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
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
                    Messages.Message("The paddle shark came out of the dark of the drowned canal lock and took " + d.LabelShort + " by the ankle to drag them down into the rush of the sluice, but " + d.LabelShort + " was wide awake to it, braced by a sluice jelly's cold rush earlier, and kicked free before it could pull them under. The paddle shark turned away into the dark.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                Hediff old = d.health.hediffSet.GetFirstHediffOfDef(dragged);
                if (old != null) d.health.RemoveHediff(old);
                d.health.AddHediff(dragged);
                MoteMaker.ThrowText(d.DrawPos, map, "*dragged under*", 4f);
                Messages.Message("The paddle shark came out of the dark of the drowned canal lock and took " + d.LabelShort + " by the ankle and dragged them down into the rush of the sluice, round and over in the cold green roar of an opened paddle, before it let them go. They came up choking and bruised and hardly able to stand. (A diver braced by a sluice jelly that dive would have kicked free.)", new LookTargets(d), MessageTypeDefOf.NegativeEvent, false);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Boats.Length; i++) if (log == null || !log.boatsThrough.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Boats.Length);
        }

        static void LetThrough(Pawn p, Thing gate, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.boatsThrough.Count == 0;
            bool isNew = log != null && !log.boatsThrough.Contains(Whose(i));
            if (isNew) log.boatsThrough.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += WorkJoy;
            PitThoughts.Give(p, "OS_PitThought_LetThrough");
            MoteMaker.ThrowText(gate.DrawPos, map, "*the gates swing open*", 5f);
            Messages.Message(p.LabelShort + " found " + Whose(i) + " in the lock-keeper's ledger at the drowned canal lock, entered and never signed out: " + ForWhat(i) + ". Still waiting in the pound above the top gate. " + p.LabelShort + " took the windlass down off its hook and worked her through at last: shut the gates behind her, wound the paddles up until the water roared, let the chamber fill, leaned on the beam until the gate gave, and watched her go on up the cut, slow and low in the water, and signed her out in the ledger. Through at last." + (first ? " And as the first boat went through, every gate on the flight swung open at once, slow and heavy, as if the whole canal were moving again." : "") + (isNew ? " (" + log.boatsThrough.Count + " of " + Boats.Length + " boats.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }
}
