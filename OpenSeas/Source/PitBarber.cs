// THE DROWNED BARBER'S SHOP (round 880), a stratum below the unbottom. A barber's shop sunk whole: green linoleum
// (OS_PitBarberLino) with drifts of cut hair in the corners, jars of blue disinfectant with combs standing in them,
// mirrors facing mirrors so that the shop goes on for ever, a striped pole that still turns, and here and there a
// cracked red leather barber's chair that still tips back (OS_PitFeature_BarberChair). By day lather froghoppers potter
// under the chairs, pole red pandas climb up and down in front of the mirrors and moustache-wax bumblebees bumble among
// the jars; at night strop colugos hang from the chairs, quiff hoopoes admire themselves in the glass, and the
// cut-throat trout hunts out of the mirrors. Very rarely the hot-towel yak lies down over the chairs.
// Redesign 25 (9 Dec): these were a crab, a jelly, a snail, a squid, a cuttle, a shark and a whale. The defNames stay.
//  - A HAIRCUT (round 880). A diver who sits a while by a barber's chair (within Reach) ChairLooks looks has their hair
//    cut, once a dive each (cutFor), by nobody, with a great deal of snipping: one of Styles, one the colony has not
//    had yet if any (PitLog.stylesCut), and their hair really is a new style afterwards (a HairDef that suits them,
//    picked at random). They get OS_PitThought_FreshCut (+3) and a barber's lollipop (OS_PitLollipop, a sweet, new art).
//  - IN THE MIRROR (round 881). When a hunting cut-throat trout comes within MirrorReach of a diver, once a dive for
//    each diver (mirrorWarned), the diver sees it coming in the mirrors facing mirrors, a hundred of it, and turns
//    round; and the trout, seen, loses its nerve: its hunt is over (RecoverFromState) and it is stunned MirrorStun.
//    OS_PitThought_SawItComing (+1). ErrorOnce 81224195.
//  - THE STROP (round 882). At night a diver carrying a melee weapon who comes within StropReach of a strop colugo,
//    once a dive (stropped), has it stropped: the colugo hangs itself flat from a chair and the blade goes up and down
//    it, slap, slap, and comes back one quality better (CompQuality); already legendary, it comes back whole instead.
//    ErrorOnce 81224196.
//  - A CLOSE SHAVE (round 883). By day a diver who comes within LatherReach of a lather froghopper, once a dive (latherFor),
//    is lathered all over, and stays lathered (lathered) until the first time a hunter turns on them: then it cannot
//    get hold of them at all and slides off, stunned SlipStun, and the lather is gone (PitBarber.Slippery, per pair,
//    in PitHunt). OS_PitThought_CloseShave (+2) when it saves them.
//  - THE HOT TOWEL (round 884). When a diver comes within TowelReach of the hot-towel yak, once a dive (towelled),
//    it lies down over the shop like a hot towel over a face: every diver within TowelReach gets TowelRest rest and
//    OS_PitThought_HotTowel (+3), and every hunter on the layer has its hunt end (RecoverFromState) and dozes off
//    under the steam (stunned TowelStun). ErrorOnce 81224197.
//  - THE QUIFF (round 885). At night a diver who has had their haircut this dive and comes within QuiffReach of a quiff
//    hoopoe, once a dive (quiffed), is shown in the mirrors how to wear it: the hoopoe combs it up into a quiff like its
//    own, which counts as a style had (Style 12, "The Quiff", PitLog.stylesCut), and their hair is restyled again.
//    OS_PitThought_LookingSharp (+2).
//  - WAXED TO POINTS (round 886). By day a diver who comes within WaxReach of a moustache-wax bumblebee, once a dive
//    (waxed), has the bumblebee fly up and wax their moustache (or, failing a moustache, their eyebrows) out into two
//    fine curled points. They get OS_PitThought_Waxed (+2), and every other colonist on the layer who sees it within
//    WaxSeen has OS_PitThought_FineMoustache of them (+5 opinion) and a laugh (WaxJoy recreation).
//  - UP THE POLE (round 887). A pole red panda that has a hunter within PoleReach of it while a diver is within PoleWatch,
//    once a dive for each red panda (poleUsed), wraps the hunter in its striped tail and takes it up the pole with it, round and
//    round and up for ever, never getting anywhere: its hunt is over (RecoverFromState) and it is stunned PoleStun.
//    ErrorOnce 81224198.
//  - NEXT! (round 888). A diver who has had their haircut this dive and sits by a chair ChairLooks looks again
//    after getting up and going away from it first (turnNear), once a dive (turned), is spun round in it to face the other way, and the snipping starts again from
//    the back, where the barber left off when the shop went under: a second haircut, a fresh style if any
//    (Haircut with again), so that a dive can bring the colony two styles nearer the last customer.
//  - THE LAST CUSTOMER (round 889, the shop finished). When the colony has had all sixteen styles (PitLog.stylesCut),
//    the next time a diver is on the layer the far end of the mirrors comes near: the last customer, who has been
//    sitting in the last chair under a sheet since the shop went under, has their haircut finished at last, and gets
//    up, and pays, and goes out through the door. Every hunt on the layer ends; every colonist has
//    OS_PitThought_LastCustomer (+6 there, +3 elsewhere); a letter; and a diver is given the shop's striped pole,
//    OS_PitBarberPole (Building_PitBarberPole, new art): every morning at PoleHour it turns by itself, and everyone
//    awake in its room smartens up, OS_PitThought_SmartenedUp (+2) and PoleJoy recreation. From then on nothing hunts in
//    the shop (PitBarber.Closed, in PitHunt). PitLog.barberClosed. ErrorOnce 81224199.
//  - Also (round 1516): nobody can be given The Last Customer at a chair, or at Next!, before the end. Haircuts pick only
//    from the ordinary styles (Pick, Cuttable), of which there are sixteen again, as the letter always said (The Parting
//    of the Waves was added after The Mirror Image; The Quiff is still Style 12); the finale comes when those sixteen
//    are cut (Known), and The Last Customer goes into PitLog.stylesCut at the finale. Saved lists keep the styles by
//    name, so an old save that already had The Last Customer from a chair simply needs the ordinary ones it is missing.
//  - A SECOND CHAIR FOR THE REGULARS (round 1532). The shop remembers who comes back: every dive a colonist has their
//    first haircut there goes down in PitLog.barberVisits (by name, once a dive). On their RegularDives-th dive in the
//    chair they are made a regular: a brass plate with their name on it turns up on the back of the second chair along,
//    and they get OS_PitThought_BarberRegular. From then on a regular's chair is ready for them (one look, not
//    ChairLooks), and after the cut there is a hot towel round their neck, RegularRest rest, and the thought again. The
//    pole at home names the regulars. Still works after the shop is closed. ErrorOnce 81237440.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBarber
    {
        public const string Key = "Barber", ChairDef = "OS_PitFeature_BarberChair", Floor = "OS_PitBarberLino", WhaleDef = "Fish_Pit_HotTowelWhale";
        public const string LollipopDef = "OS_PitLollipop";
        public const float Reach = 1.5f;
        public const int ChairLooks = 2;
        public const string SharkDef = "Fish_Pit_CutThroatShark";
        public const float MirrorReach = 9f;
        public const int MirrorStun = 240;
        public const string SquidDef = "Fish_Pit_StropSquid";
        public const float StropReach = 2f;
        public const string CrabDef = "Fish_Pit_LatherCrab";
        public const float LatherReach = 1.5f;
        public const int SlipStun = 180;
        public const float TowelReach = 6f, TowelRest = 0.4f;
        public const int TowelStun = 900;
        public const string CuttleDef = "Fish_Pit_QuiffCuttle";
        public const float QuiffReach = 2f;
        public const int QuiffStyle = 12;
        public const string SnailDef = "Fish_Pit_WaxSnail";
        public const float WaxReach = 1.5f, WaxSeen = 12f, WaxJoy = 0.1f;
        public const string JellyDef = "Fish_Pit_PoleJelly";
        public const float PoleReach = 3f, PoleWatch = 12f;
        public const int PoleStun = 2500;
        public const string HomePoleDef = "OS_PitBarberPole";
        public const int RegularDives = 3;
        public const float RegularRest = 0.2f;

        // "name|what it is": sixteen styles nobody has ever asked for by name.
        public static readonly string[] Styles =
        {
            "The Usual|exactly what they had before, only somehow more so",
            "Short Back and Sides|short at the back and the sides, and at the top a small surprise",
            "The Admiral|swept back hard, as if into a strong headwind on the bridge of a sinking ship",
            "The Tide Line|a straight line all the way round, as level as the high-water mark",
            "A Little Off the Top|a little off the top, and a little more off one side to even it up, and so on",
            "The Sunday Best|parted so sharply you could post a letter through it",
            "The Weather Vane|a single tuft at the crown that turns to point wherever the wind is coming from",
            "The Undertow|everything combed forward and down, as if pulled by the sea",
            "The Lighthouse|tall and narrow, with something at the very top that catches the light",
            "Number Nine|which is like a number eight, only nobody remembers what a number eight was",
            "The Interview|very neat, very sensible, and so forgettable that nobody can describe it afterwards",
            "The Mermaid|long, and moving slightly by itself, even out of the water",
            "The Quiff|swept up and back in a great glossy wave, like the quiff hoopoe's crest",
            "The Mirror Image|the same as the person in the next chair, though there was nobody in the next chair",
            "The Parting of the Waves|a parting straight down the middle, and the hair held back on either side like the sea",
            "The Hot Towel|soft and warm and steaming slightly, which does not stop",
            "The Last Customer|the one the barber was cutting when the shop went under, finished at last",
        };
        public static string Style(int i) { string s = Styles[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string Look(int i) { string s = Styles[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The Last Customer (the last of Styles) is only finished at the end; the chairs cut the other sixteen (round 1516).
        public static int Cuttable { get { return Styles.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Cuttable; i++) if (log.stylesCut.Contains(Style(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.barberClosed && Known(fin) >= Cuttable) { LastCustomer(map, fin); return; }
            InTheMirror(map, mem);
            Strop(map, mem);
            Lather(map, mem);
            if (!mem.towelled) HotTowel(map, mem);
            Quiff(map, mem);
            Wax(map, mem);
            UpThePole(map, mem);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ChairDef);
            if (def == null) return;
            List<Thing> chairs = map.listerThings.ThingsOfDef(def);
            if (chairs.Count == 0) return;
            Next(map, mem, chairs);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.cutFor.Contains(p.thingIDNumber)) continue;
                Thing c = Near(chairs, p.Position, Reach);
                if (c == null) { mem.chairNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.chairNear.TryGetValue(p.thingIDNumber, out n);
                mem.chairNear[p.thingIDNumber] = ++n;
                if (n < (Visits(fin, p) >= RegularDives ? 1 : ChairLooks)) { MoteMaker.ThrowText(c.DrawPos, map, "*snip snip*", 3f); continue; }     // a regular's chair is ready for them (round 1532)
                mem.chairNear.Remove(p.thingIDNumber);
                mem.cutFor.Add(p.thingIDNumber);
                mem.turnNear[p.thingIDNumber] = -1;     // they must get up and come back for a second cut (round 888)
                Haircut(p, c, map, false);
            }
        }

        // ---------------------------------------------------------------- the last customer (round 889)
        static void LastCustomer(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.barberClosed = true;
            if (!log.stylesCut.Contains(Style(Styles.Length - 1))) log.stylesCut.Add(Style(Styles.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBarber.LastCustomer: " + e, 81224199); } catch { } }
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastCustomer", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomePoleDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            var names = new List<string>();
            foreach (Pawn p in there) names.Add(p.LabelShort);
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*the last customer*", 6f);
            Find.LetterStack.ReceiveLetter("The last customer", col + " has had every style the drowned barber's shop could cut now, all sixteen of them, from The Usual to The Hot Towel, and nobody ever asked for one of them by name.\n\nAnd the shop knew. When " + string.Join(", ", names.ToArray()) + " came in, the mirrors on both walls, which have always gone on for ever, began to come in closer, chair by chair, until the far end of them was right there in the shop: the last chair, and in it, under a sheet, the last customer, who has been sitting there since the shop went under, with half a haircut.\n\nThe scissors finished it. It took a long time. Nobody could see whose hands. The lather froghoppers came out from under the chairs to watch, and the pole red pandas hung still on their poles, and the cut-throat trout lay along the floor at the back with its chin on the linoleum.\n\nThen the last customer sat up, and looked in the mirror, and nodded, and got up, and put a coin on the counter, and went out through the door with the little bell, and did not come back.\n\nThe mirrors went dark after that, one by one, from the far end. Somebody, nobody, took the striped pole down from outside the door and put it in " + by.LabelShort + "'s hands.\n\nAt home, every morning, it turns by itself, and everyone in the room it is in finds they have smartened themselves up.\n\nThe shop is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.barberClosed;
        }

        // ---------------------------------------------------------------- up the pole (round 887)
        static void UpThePole(Map map, PitMapMemory mem)
        {
            List<Pawn> jellies = PitLido.Alive(map, JellyDef);
            if (jellies.Count == 0) return;
            List<Pawn> hunters = null;
            foreach (Pawn j in jellies)
            {
                if (mem.poleUsed.Contains(j.thingIDNumber)) continue;
                if (hunters == null)
                {
                    hunters = new List<Pawn>();
                    foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                    if (hunters.Count == 0) return;
                }
                Pawn f = null;
                for (int i = 0; i < hunters.Count; i++) if (hunters[i].Position.InHorDistOf(j.Position, PoleReach)) { f = hunters[i]; break; }
                if (f == null) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(j.Position, PoleWatch)) { d = p; break; }
                if (d == null) continue;
                mem.poleUsed.Add(j.thingIDNumber);
                try
                {
                    f.MentalState.RecoverFromState();
                    if (f.stances != null) f.stances.stunner.StunFor(PoleStun, j, false, false);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBarber.UpThePole: " + e, 81224198); } catch { } }
                hunters.Remove(f);
                MoteMaker.ThrowText(j.DrawPos, map, "*round and round*", 5f);
                Messages.Message("A pole red panda came down its pole onto " + f.LabelShort + " as it came for " + d.LabelShort + " in the drowned barber's shop, and wrapped it round in its red and white tail, and took it up with it, round and round and up, the way the stripes go up a barber's pole, for ever, and never getting anywhere at all. It will be a long while coming down.", new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- waxed to points (round 886)
        static void Wax(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> snails = PitLido.Alive(map, SnailDef);
            if (snails.Count == 0) return;
            ThoughtDef od = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_FineMoustache");
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.waxed.Contains(p.thingIDNumber)) continue;
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, WaxReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.waxed.Add(p.thingIDNumber);
                bool tache = p.style != null && p.style.beardDef != null && p.style.beardDef != BeardDefOf.NoBeard;
                PitThoughts.Give(p, "OS_PitThought_Waxed");
                var saw = new List<string>();
                foreach (Pawn o in map.mapPawns.FreeColonistsSpawned)
                {
                    if (o == p || o.Downed || !o.Awake() || !o.Position.InHorDistOf(p.Position, WaxSeen)) continue;
                    saw.Add(o.LabelShort);
                    if (o.needs != null && o.needs.joy != null) o.needs.joy.GainJoy(WaxJoy, JoyKindDefOf.Social);
                    if (od != null && o.needs != null && o.needs.mood != null) o.needs.mood.thoughts.memories.TryGainMemory(od, p);
                }
                MoteMaker.ThrowText(p.DrawPos, map, "*twirl*", 4f);
                Messages.Message("A moustache-wax bumblebee bumbled up to " + p.LabelShort + " in the drowned barber's shop, right up to their face, and went along " + (tache ? "their moustache" : "their eyebrows, there being no moustache to be had") + " from the middle outwards, once each way, and left it waxed out into two fine curled points that will not come down." + (saw.Count > 0 ? " " + string.Join(", ", saw.ToArray()) + (saw.Count == 1 ? " has" : " have") + " not stopped looking at it, and laughing, kindly." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the quiff (round 885)
        static void Quiff(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> cuttles = PitLido.Alive(map, CuttleDef);
            if (cuttles.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || !mem.cutFor.Contains(id) || mem.quiffed.Contains(id)) continue;
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, QuiffReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.quiffed.Add(id);
                PitLog log = PitLog.Get;
                string q = Style(QuiffStyle);
                bool isNew = log != null && !log.stylesCut.Contains(q);
                if (isNew) log.stylesCut.Add(q);
                Restyle(p);
                PitThoughts.Give(p, "OS_PitThought_LookingSharp");
                MoteMaker.ThrowText(c.DrawPos, map, "*looking sharp*", 4f);
                Messages.Message("A quiff hoopoe came up beside " + p.LabelShort + " at the mirrors of the drowned barber's shop, in the dark, and looked at their new haircut, and at itself, and at their haircut again, and then with the tip of its long bill combed it all up and back into a great glossy quiff exactly like its own, and they both turned their heads this way and that in the glass, a hundred of them, admiring." + (isNew ? " (" + Known(log) + " of " + Cuttable + " styles.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the hot towel (round 884)
        static void HotTowel(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                var near = new List<Pawn>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, TowelReach)) near.Add(p);
                if (near.Count == 0) continue;
                mem.towelled = true;
                var names = new List<string>();
                foreach (Pawn p in near)
                {
                    names.Add(p.LabelShort);
                    if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += TowelRest;
                    PitThoughts.Give(p, "OS_PitThought_HotTowel");
                }
                var hunters = new List<Pawn>();
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (Hunting(a)) hunters.Add(a);
                int dozed = 0;
                foreach (Pawn f in hunters)
                {
                    try
                    {
                        f.MentalState.RecoverFromState();
                        if (f.stances != null) f.stances.stunner.StunFor(TowelStun, w, false, false);
                        dozed++;
                    }
                    catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBarber.HotTowel: " + e, 81224197); } catch { } }
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*ahh*", 6f);
                Messages.Message("The hot-towel yak lay down over the chairs of the drowned barber's shop as gently as a towel over a face, steaming, and settled there, and " + string.Join(", ", names.ToArray()) + " lay back under the warmth of it with their eyes shut and felt every ache go out of them." + (dozed > 0 ? " The steam went all through the shop, into the corners and down the mirrors, and " + (dozed == 1 ? "the thing that was hunting them" : "the " + dozed + " things that were hunting them") + " stopped, and sighed, and dozed off where they were." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- a close shave (round 883)
        static void Lather(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> crabs = PitLido.Alive(map, CrabDef);
            if (crabs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.latherFor.Contains(p.thingIDNumber)) continue;
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, LatherReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.latherFor.Add(p.thingIDNumber);
                if (!mem.lathered.Contains(p.thingIDNumber)) mem.lathered.Add(p.thingIDNumber);
                MoteMaker.ThrowText(c.DrawPos, map, "*lather*", 4f);
                Messages.Message("A lather froghopper hopped out from under a chair in the drowned barber's shop onto " + p.LabelShort + " and went over them like a shaving brush, round and round, until they were white with lather from head to foot, bubbles and all, and it would not come off. It is very slippery.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        public static bool Slippery(Pawn d, Pawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || !mem.lathered.Contains(d.thingIDNumber)) return false;
            mem.lathered.Remove(d.thingIDNumber);
            if (f.stances != null) f.stances.stunner.StunFor(SlipStun, d, false, false);
            PitThoughts.Give(d, "OS_PitThought_CloseShave");
            if (f.Spawned) MoteMaker.ThrowText(f.DrawPos, map, "*slip*", 4f);
            Messages.Message(f.LabelShort.CapitalizeFirst() + " came for " + d.LabelShort + " and could not get hold of them at all for the lather, and slid off, and went round and round on the linoleum. A close shave. The lather is gone now.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // ---------------------------------------------------------------- the strop (round 882)
        static void Strop(Map map, PitMapMemory mem)
        {
            if (!PitBiomes.NightNow()) return;
            List<Pawn> squids = PitLido.Alive(map, SquidDef);
            if (squids.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.stropped.Contains(p.thingIDNumber) || p.equipment == null) continue;
                ThingWithComps w = p.equipment.Primary;
                if (w == null || !w.def.IsMeleeWeapon) continue;
                Pawn s = null;
                for (int i = 0; i < squids.Count; i++) if (squids[i].Position.InHorDistOf(p.Position, StropReach)) { s = squids[i]; break; }
                if (s == null) continue;
                mem.stropped.Add(p.thingIDNumber);
                string how;
                try
                {
                    CompQuality cq = w.TryGetComp<CompQuality>();
                    if (cq != null && cq.Quality < QualityCategory.Legendary)
                    {
                        cq.SetQuality(cq.Quality + 1, ArtGenerationContext.Colony);
                        how = "it came back " + cq.Quality.GetLabel() + ", with an edge on it like a cut-throat razor's";
                    }
                    else
                    {
                        w.HitPoints = w.MaxHitPoints;
                        how = "it came back without a nick or a notch in it anywhere";
                    }
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBarber.Strop: " + e, 81224196); } catch { } continue; }
                MoteMaker.ThrowText(s.DrawPos, map, "*slap, slap*", 4f);
                Messages.Message("A strop colugo hung itself flat from the arm of a chair in the drowned barber's shop, its skin spread brown as old leather, and held still, and somehow " + p.LabelShort + " knew what it wanted, and drew " + w.LabelShort + " up and down it, slap, slap, the way a barber strops a razor, a long time; and " + how + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- in the mirror (round 881)
        static bool Hunting(Pawn f)
        {
            return f != null && !f.Dead && !f.Downed && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent;
        }

        static void InTheMirror(Map map, PitMapMemory mem)
        {
            foreach (Pawn s in PitLido.Alive(map, SharkDef))
            {
                if (!Hunting(s)) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Downed && !mem.mirrorWarned.Contains(p.thingIDNumber) && p.Position.InHorDistOf(s.Position, MirrorReach)) { d = p; break; }
                if (d == null) continue;
                mem.mirrorWarned.Add(d.thingIDNumber);
                try
                {
                    s.MentalState.RecoverFromState();
                    if (s.stances != null) s.stances.stunner.StunFor(MirrorStun, d, false, false);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBarber.InTheMirror: " + e, 81224195); } catch { } }
                PitThoughts.Give(d, "OS_PitThought_SawItComing");
                MoteMaker.ThrowText(s.DrawPos, map, "*seen*", 4f);
                Messages.Message(d.LabelShort + " glanced up into the mirrors of the drowned barber's shop and saw the cut-throat trout coming, behind them, a hundred times over, all the way along the glass to the end of the world, and turned round. And the trout, seen, stopped dead, the way a thing does that has only ever come at people from behind, and turned aside, and lay still. It does not like to be seen coming.", new LookTargets(s), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a haircut (round 880)
        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Cuttable; i++) if (log == null || !log.stylesCut.Contains(Style(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Cuttable);
        }

        // ---------------------------------------------------------------- next! (round 888)
        static void Next(Map map, PitMapMemory mem, List<Thing> chairs)
        {
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || !mem.cutFor.Contains(id) || mem.turned.Contains(id)) continue;
                Thing c = Near(chairs, p.Position, Reach);
                if (c == null) { mem.turnNear.Remove(id); continue; }
                int n;
                mem.turnNear.TryGetValue(id, out n);
                if (n < 0) continue;                    // still in the chair from the first cut
                mem.turnNear[id] = ++n;
                if (n < ChairLooks) { MoteMaker.ThrowText(c.DrawPos, map, "*next!*", 3f); continue; }
                mem.turnNear.Remove(id);
                mem.turned.Add(id);
                Haircut(p, c, map, true);
            }
        }

        static void Haircut(Pawn p, Thing chair, Map map, bool again)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.stylesCut.Contains(Style(i));
            if (isNew) log.stylesCut.Add(Style(i));
            bool restyled = Restyle(p);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(LollipopDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            PitThoughts.Give(p, "OS_PitThought_FreshCut");
            string regular = again ? "" : Regular(p, log);
            MoteMaker.ThrowText(chair.DrawPos, map, "*" + Style(i) + "*", 4f);
            string how = again
                ? "Somebody, nobody, called \"Next!\" in the drowned barber's shop, and the chair " + p.LabelShort + " had already had their hair cut in spun them round by itself to face the other way, and the snipping started again from the back, where the barber left off when the shop went under, for a long time."
                : p.LabelShort + " sat down in one of the cracked red chairs of the drowned barber's shop to rest a moment, and it tipped back by itself, and a sheet settled over them, and there was a great deal of snipping from nobody at all, all round their head, for a long time.";
            Messages.Message(how + " When the chair tipped them upright again, the mirrors on both walls showed them, over and over, all the way along, with " + Style(i) + ": " + Look(i) + "." + (restyled ? "" : " It looks, to anybody else, exactly the same as before.") + " There was a lollipop on the arm of the chair." + regular + (isNew ? " (" + Known(log) + " of " + Cuttable + " styles.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- a second chair for the regulars (round 1532)
        // How many dives this colonist has had their hair cut at the shop (PitLog.barberVisits, by name, once a dive).
        public static int Visits(PitLog log, Pawn p)
        {
            if (log == null || p == null || log.barberVisits == null) return 0;
            string name = p.LabelShort;
            int n = 0;
            for (int i = 0; i < log.barberVisits.Count; i++) if (log.barberVisits[i] == name) n++;
            return n;
        }

        // The colonists with a brass plate on the second chair, for the pole's inspect pane.
        public static List<string> Regulars(PitLog log)
        {
            var seen = new List<string>();
            var regs = new List<string>();
            if (log == null || log.barberVisits == null) return regs;
            foreach (string name in log.barberVisits)
            {
                if (seen.Contains(name)) continue;
                seen.Add(name);
                int n = 0;
                for (int i = 0; i < log.barberVisits.Count; i++) if (log.barberVisits[i] == name) n++;
                if (n >= RegularDives) regs.Add(name);
            }
            return regs;
        }

        // Counts this dive's first cut; makes a regular of them, or looks after one. The words to add to the message.
        static string Regular(Pawn p, PitLog log)
        {
            if (log == null || log.barberVisits == null) return "";
            try
            {
                log.barberVisits.Add(p.LabelShort);
                int n = Visits(log, p);
                if (n < RegularDives) return "";
                PitThoughts.Give(p, "OS_PitThought_BarberRegular");
                if (n == RegularDives)
                    return " When they got up, there was a small brass plate on the back of the second chair along that had not been there before, and on it, engraved, " + p.LabelShort + ". The shop keeps a chair for its regulars.";
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += RegularRest;
                return " Their chair was ready for them, the second one along, with their name on the brass plate on the back, and afterwards there was a hot towel round their neck, which there is not for everybody. The shop looks after its regulars. (" + n + " dives in the chair.)";
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBarber.Regular: " + e, 81237440); } catch { } return ""; }
        }

        // A new hairstyle that suits them, at random; false if there was none to give.
        static bool Restyle(Pawn p)
        {
            if (p.story == null) return false;
            var pool = new List<HairDef>();
            foreach (HairDef h in DefDatabase<HairDef>.AllDefsListForReading)
            {
                if (h == p.story.hairDef || h.defName == "Bald") continue;
                if (p.gender == Gender.Male && (h.styleGender == StyleGender.Female || h.styleGender == StyleGender.FemaleUsually)) continue;
                if (p.gender == Gender.Female && (h.styleGender == StyleGender.Male || h.styleGender == StyleGender.MaleUsually)) continue;
                pool.Add(h);
            }
            if (pool.Count == 0) return false;
            p.story.hairDef = pool.RandomElement();
            try { if (p.Drawer != null && p.Drawer.renderer != null) p.Drawer.renderer.SetAllGraphicsDirty(); } catch { }
            return true;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // The barber's shop's striped pole, at home (round 889): every morning at PoleHour it turns, and its room smartens up.
    public class Building_PitBarberPole : Building
    {
        public const int PoleHour = 8;
        public const float PoleJoy = 0.15f;
        int lastDay = -1, mornings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osBarberPoleDay", -1);
            Scribe_Values.Look(ref mornings, "osBarberPoleMornings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != PoleHour) return;
                lastDay = day;
                mornings++;
                MoteMaker.ThrowText(DrawPos, Map, "*round and round*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                var there = new List<string>();
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(PoleJoy, JoyKindDefOf.Social);
                    PitThoughts.Give(p, "OS_PitThought_SmartenedUp");
                    there.Add(p.LabelShort);
                }
                if (there.Count > 0) Messages.Message("The striped pole from the drowned barber's shop began to turn by itself, as it does every morning, red and white going up for ever, and " + string.Join(", ", there.ToArray()) + (there.Count == 1 ? " found they had" : " found they had all") + " straightened their collars and smoothed their hair without meaning to.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the barber's striped pole: " + e, 81237003); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            List<string> regs = PitBarber.Regulars(log);
            string mine = "Styles cut in the drowned barber's shop: " + PitBarber.Known(log) + " of " + PitBarber.Cuttable + "\nMornings it has turned: " + mornings + (regs.Count > 0 ? "\nRegulars: " + string.Join(", ", regs.ToArray()) : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
