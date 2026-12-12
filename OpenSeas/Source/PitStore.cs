// THE DROWNED DEPARTMENT STORE (round 750), a stratum below the unbottom. A great department store, sunk whole: six
// floors of it with the sea in all its windows, glass and mahogany counters, rails of coats, hatstands, a grand
// staircase nobody uses, and the escalators (OS_PitFeature_Escalator), which still run, clattering softly, always and
// only down. Its floor is shop carpet (OS_PitStoreCarpet). By day mannequin egrets pose in the windows, hatbox lamp
// shells stack themselves on the counters and price-tag butterflyfish drift between the rails; at night the
// lift-operator spider (a diving bell spider, its bell the lift car) rides the shaft calling the floors, fur-coat
// sloths hang among the coats, and the floorwalker crocodile patrols the aisles and hunts. Very rarely the grotto
// reindeer sits in the grotto at the back of the toy floor.
// Redesign 13 (9 Dec): these were a crab, a snail, a squid, an angler, a cuttle, a shark and a seal; the defNames stay.
//  - DOWN ONLY (round 750). A diver who stands at an escalator (within Reach) StepLooks looks is carried down: moved
//    to another escalator on the layer (a random one), at most once every RideGap ticks each (rode). Every ride goes
//    down one more floor (storeFloor, this dive), and a voice calls what is on it (Floors, and past the end of the
//    list, only the number). The diver "went down the escalator" (+2). The deepest floor the colony has ever reached
//    is kept (PitLog.storeDeepest), and a ride below it says so.
//  - THE LIFT (round 751). The only way up in the store is the lift, and the lift-operator spider's bell is the lift
//    car: a diver who comes within LiftReach of one alive is taken in, the brass gate clangs, "Going up", and they
//    are set down by another escalator a floor higher (storeFloor goes back one; the same RideGap as the escalators).
//    From the ground floor it goes to the top: the restaurant and the roof garden, where, once a dive (roofTea), there
//    is tea, "tea in the roof garden" (+3), and the floors start again from the ground.
//  - THE GROTTO REINDEER (round 752). While the grotto reindeer (the rare visitor) is alive on the layer, a diver who keeps
//    beside it (within SealReach) SealLooks looks is asked, in a voice like the sea going out, what they want, and,
//    once a dive each (presented), given a present (OS_PitPresent, wrapped in red paper with a gold ribbon) to open at
//    home (CompUseEffect_PitPresent): a painted toy boat, a rattle, chocolate, wishing coins, or a cog music box. A
//    diver who has been naughty (Naughty: abrasive, a psychopath, or a pyromaniac) gets an ever-coal from the drowned
//    station instead, which, in fairness, never goes out.
//  - THE WINDOWS AND THE RAILS (round 753). By day a diver who keeps beside a mannequin egret (within Reach) PoseLooks
//    looks strikes the same pose, once a dive each (posed): "posed in the shop window" (+2). By night a diver standing
//    still (not walking) within Reach of a fur-coat sloth, among the coats on the rails, is taken for a coat: nothing
//    that hunts on the store's layer turns on them (AmongCoats, from PitHunt). The first time it saves a diver in a
//    dive (coated) there is a message.
//  - EVERYTHING MUST GO (round 754). The first ride in a dive that lands on the bargain basement or below
//    (BargainFloor) finds a bargain bin (bargained): one of Bargains, a price tag on it crossed out and crossed out
//    again, picked up for nothing. At home, a price-tag butterflyfish in stock by the sushi bar puts up a specials board,
//    everything marked down (Specials, a review hook): SpecialStars.
//  - STAFF ONLY (round 755). A floorwalker crocodile, butchered (PitKeepsakes), leaves its name badge
//    (OS_PitFloorwalkerBadge): a diver carrying it, on any layer, is staff, and no floorwalker crocodile turns on them
//    (Staff, from PitHunt). The grotto reindeer, butchered, leaves its sack (Sack): SackPresents grotto presents, every one
//    with a name on it, none of them the butcher's; and every colonist but the hard-hearted is "the grotto reindeer is
//    dead" (-3).
//  - MILLINERY (round 756). A hatbox lamp shell, butchered, now and then (HatboxOdds) leaves its shell, which is a hatbox
//    (OS_PitHatbox): opened at home (CompUseEffect_PitHatbox), tissue paper, and a hat from Hats, good or better, and
//    whoever opened it is "a new hat" (+2).
//  - THE DEEP FLOORS (round 757). Below the bargain basement each floor has its own bin, searched the first time a
//    ride lands on that floor in a dive (deepFinds): under the bargain basement, change (DeepChange silver); odd gloves
//    and lids without jars, lids (steel); things nobody wanted, a fruitcake (a fine meal, still good, it always is);
//    returns brought back by the sea, one thing the colony has had from an earlier stratum (Returns); and on the floor
//    with no bottom, nothing at all, and a long way down, "the floor with no bottom" (-1).
//  - THE TANNOY (round 758). At MusicHour (eleven at night), once a dive (liftMusic), the store's tannoy crackles and
//    plays its tune, lift music, tinny and slow, through every floor: every wild thing on the layer that has turned
//    on someone forgets about it (recovers), the floorwalker crocodiles stop where they are a while (MusicStun), and every
//    diver is "lift music" (+1).
//  - THE CLOSING-DOWN SALE (round 759, the end of the store). The first time anyone from the colony rides down to the
//    floor with no bottom (the last of Floors), the store closes down (PitLog.storeClosed): every light on every floor
//    comes on at once, a letter, every colonist everywhere is "the closing-down sale" (+5), and the diver is given the
//    store's till (OS_PitTill, minified, Building_PitTill): a brass cash register for home that, once a day, rings
//    itself up, ka-ching, and its drawer has TillSilver silver in it that nobody put there.
//  - THE LUCKY NUMBER (round 1467, Building_PitTill.Lucky). Once a season (a quarter of the days it rings, at most one
//    a season), the till rings up a number that is exactly a colonist's age: it is their lucky day, "the till rang up
//    my age" (+4).
//  - THE LOYALTY CARD (round 1473). A diver who rides an escalator with no loyalty card on them is handed one at
//    the bottom (OS_PitLoyaltyCard, CompPitLoyalty), and every escalator ride stamps the card they carry, LoyaltyFull
//    stamps to a card. A diver carrying a full card who takes the lift to the top floor hands it in at the gift counter
//    in the roof restaurant (Redeem) and is given a store gift (Gifts), and is "a full loyalty card" (+3).
//  - THE HATBOX TOWER (round 1474). By day (DayFrom to DayTo) a diver who keeps beside a hatbox lamp shell (within
//    Reach) TowerLooks looks climbs the tower the shells have stacked themselves into, once a dive for the whole layer
//    (mem.towerSeen): the fog on the layer clears, the message says how many floorwalker crocodiles and escalators they
//    saw from the top (and the grotto reindeer, if it is there), and they are "up the hatbox tower" (+2).
//  - STUCK IN THE LIFT (round 1591). Once a dive, StuckOdds of the time the lift is called, it sticks between floors
//    (Stick): the diver and the lift-operator spider are held where they are (a Wait job) for StuckTicks, an hour, and
//    nothing that hunts turns on a diver shut in the bell (InTheLift, from PitHunt). A diver drafted away climbs out
//    through the roof hatch, and that is that. Otherwise the lift moves on at the end of the hour (Stuck), the diver
//    is "stuck in the lift" (+3), and the spider is their friend (mem.liftFriendOf): it keeps by them for the rest of
//    the dive (Friend, Keep; it gives nobody lifts while it does), and once (liftRescued), when something hunting
//    comes within RescueReach of them, downed or not, it takes them into its bell and up a floor, out of reach.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitStore
    {
        public const string Key = "Store", EscalatorDef = "OS_PitFeature_Escalator", Carpet = "OS_PitStoreCarpet", SealDef = "Fish_Pit_GrottoSeal";
        public const float Reach = 1.5f;
        public const int StepLooks = 2, RideGap = 2500;
        public const string LiftDef = "Fish_Pit_LiftAngler";
        public const float LiftReach = 2f;
        public const string PresentDef = "OS_PitPresent";
        public const float SealReach = 2f;
        public const int SealLooks = 2;
        public const string MannequinDef = "Fish_Pit_MannequinCrab", CoatDef = "Fish_Pit_FurCuttle";
        public const int PoseLooks = 2;
        public const int BargainFloor = 4;
        public const int MusicHour = 23, MusicStun = 600;
        public const string BadgeDef = "OS_PitFloorwalkerBadge", FloorwalkerDef = "Fish_Pit_FloorwalkerShark";
        public const int SackPresents = 3;
        public const string HatboxDef = "OS_PitHatbox";
        public const float HatboxOdds = 0.4f;
        static readonly string[] Returns = { PitLighthouse.LensDef, PitStation.CoalDef, PitLido.WhistleDef, PitFair.PipeDef, PitClock.CogDef, PitStars.MoonShellDef, PitStation.TicketDef };
        public static readonly IntRange DeepChange = new IntRange(30, 70);
        public static readonly string[] Hats = { "Apparel_BowlerHat", "Apparel_CowboyHat", "Apparel_Tuque", "Apparel_TribalHeaddress", "Apparel_HatTop", "Apparel_Beret" };
        public const string TagSquidDef = "Fish_Pit_PriceTagSquid";
        public const float SpecialStars = 0.1f;
        static readonly string[] Bargains = { "ComponentIndustrial", "MedicineIndustrial", "Cloth", "Chocolate", "Apparel_Parka", "Apparel_CowboyHat" };
        static readonly int[] BargainCounts = { 2, 2, 25, 8, 1, 1 };
        public const string LoyaltyDef = "OS_PitLoyaltyCard";
        public const int LoyaltyFull = 10;
        static readonly string[] Gifts = { "OS_PitHatbox", "OS_PitMusicBox", "Chocolate" };
        static readonly int[] GiftCounts = { 1, 1, 10 };
        public const string HatboxShellDef = "Fish_Pit_HatboxSnail";
        public const int TowerLooks = 3, DayFrom = 6, DayTo = 19;
        public const float StuckOdds = 0.25f, FriendKeep = 2.5f, RescueReach = 5f;
        public const int StuckTicks = 2500;

        // What is on each floor, going down from the ground floor.
        static readonly string[] Floors =
        {
            "Ground floor: perfumery, gloves, umbrellas",
            "Lower ground floor: haberdashery, buttons, ribbons, thread",
            "Basement: kitchenware, china and glass",
            "Lower basement: hardware, lamps, keys cut while you wait",
            "Bargain basement: everything must go",
            "The bargain basement under the bargain basement: everything has gone, and come back",
            "The floor under that: odd gloves, single shoes, lids without jars",
            "Further down: things nobody wanted, at prices nobody can pay",
            "Further still: returns. Things brought back. Some of them by the sea",
            "The bottom floor: there is no bottom floor",
        };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(EscalatorDef);
            if (def == null) return;
            List<Thing> escalators = map.listerThings.ThingsOfDef(def);
            if (escalators.Count < 2) return;
            if (!mem.liftMusic && GenLocalDate.HourOfDay(map) == MusicHour)
            {
                mem.liftMusic = true;
                try { Tannoy(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the store's tannoy: " + e, 81224141); }
            }
            try { Poses(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a mannequin egret: " + e, 81224136); }
            try { Tower(map, mem, escalators.Count); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hatbox tower: " + e, 81237172); }
            try { Grotto(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the grotto reindeer: " + e, 81224134); }
            try { Stuck(map, mem, escalators); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lift stuck between floors: " + e, 81237730); }
            try { Friend(map, mem, escalators); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lift-operator spider's friend: " + e, 81237731); }
            int now = Find.TickManager.TicksGame;
            var divers = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            foreach (Pawn p in divers)
            {
                if (p.Downed || mem.stuckDiver == p.thingIDNumber) continue;
                int last;
                if (mem.rode.TryGetValue(p.thingIDNumber, out last) && now - last < RideGap) continue;
                Pawn lift = LiftNear(map, p.Position, mem);
                if (lift != null)
                {
                    mem.stepOn.Remove(p.thingIDNumber);
                    mem.rode[p.thingIDNumber] = now;
                    if (!mem.liftStuck && mem.liftFriendOf < 0 && Rand.Chance(StuckOdds)) Stick(p, map, mem, lift);
                    else Up(p, map, mem, lift, escalators, null);
                    continue;
                }
                Thing on = Near(escalators, p.Position, Reach);
                if (on == null) { mem.stepOn.Remove(p.thingIDNumber); continue; }
                int n;
                mem.stepOn.TryGetValue(p.thingIDNumber, out n);
                mem.stepOn[p.thingIDNumber] = ++n;
                if (n < StepLooks) { MoteMaker.ThrowText(on.DrawPos, map, "*clatter*", 2f); continue; }
                mem.stepOn.Remove(p.thingIDNumber);
                mem.rode[p.thingIDNumber] = now;
                Ride(p, map, mem, on, escalators);
            }
        }

        static void Ride(Pawn p, Map map, PitMapMemory mem, Thing from, List<Thing> escalators)
        {
            var others = new List<Thing>();
            for (int i = 0; i < escalators.Count; i++) if (escalators[i] != from) others.Add(escalators[i]);
            Thing to = others.RandomElement();
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(to.Position, map, 2, c => c.Standable(map) && !c.Fogged(map), out at)) return;
            if (p.pather != null) p.pather.StopDead();
            p.Position = at;
            p.Notify_Teleported(false, false);
            int floor = mem.storeFloor++;
            string called = floor < Floors.Length ? Floors[floor] : "Floor " + (floor + 1) + " below the ground: nothing for sale, and the escalator goes on down";
            PitThoughts.Give(p, "OS_PitThought_Escalator");
            try { Stamp(p, map); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the store's loyalty card: " + e, 81237170); }
            if (floor > BargainFloor && floor < Floors.Length && !mem.deepFinds.Contains(floor))
            {
                mem.deepFinds.Add(floor);
                try { Deep(p, map, floor); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a deep floor's bin: " + e, 81224140); }
            }
            if (floor >= BargainFloor && !mem.bargained)
            {
                mem.bargained = true;
                try { Bargain(p, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the bargain bin: " + e, 81224138); }
            }
            MoteMaker.ThrowText(p.DrawPos, map, "*going down*", 3f);
            PitLog log = PitLog.Get;
            bool deeper = false;
            if (log != null && floor + 1 > log.storeDeepest) { deeper = log.storeDeepest > 0; log.storeDeepest = floor + 1; }
            if (floor == Floors.Length - 1 && log != null && !log.storeClosed)
            {
                try { ClosingDown(p, map, log); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the closing-down sale: " + e, 81224142); }
            }
            Messages.Message(p.LabelShort + " stepped onto an escalator in the drowned department store, and it carried them down, clattering, through the dark, and set them off on another floor, and a voice from nowhere, bubbling, said: \"" + called + ".\"" + (deeper ? " Nobody from the colony has been this far down the store before." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the windows and the rails (round 753)
        static List<Pawn> Alive(Map map, string defName)
        {
            var found = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == defName) found.Add(f);
            }
            return found;
        }

        static void Poses(Map map, PitMapMemory mem)
        {
            List<Pawn> crabs = Alive(map, MannequinDef);
            if (crabs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.posed.Contains(p.thingIDNumber)) continue;
                Pawn crab = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, Reach)) { crab = crabs[i]; break; }
                if (crab == null) { mem.poseNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.poseNear.TryGetValue(p.thingIDNumber, out n);
                mem.poseNear[p.thingIDNumber] = ++n;
                if (n < PoseLooks) continue;
                mem.poseNear.Remove(p.thingIDNumber);
                mem.posed.Add(p.thingIDNumber);
                PitThoughts.Give(p, "OS_PitThought_Posed");
                MoteMaker.ThrowText(p.DrawPos, map, "*strikes a pose*", 3f);
                Messages.Message(p.LabelShort + " has stood a while beside a mannequin egret in a window of the drowned department store, and the egret lifted one wing a little, and turned its long neck just so, and " + p.LabelShort + " did the same, and for a moment there were two figures in the window, posed, very elegant, modelling nothing at all for nobody at the bottom of the sea.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the hatbox tower (round 1474)
        static void Tower(Map map, PitMapMemory mem, int escalators)
        {
            if (mem.towerSeen) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < DayFrom || hour >= DayTo) return;
            List<Pawn> shells = Alive(map, HatboxShellDef);
            if (shells.Count == 0) { mem.towerNear.Clear(); return; }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Pawn shell = null;
                for (int i = 0; i < shells.Count; i++) if (shells[i].Position.InHorDistOf(p.Position, Reach)) { shell = shells[i]; break; }
                if (shell == null) { mem.towerNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.towerNear.TryGetValue(p.thingIDNumber, out n);
                mem.towerNear[p.thingIDNumber] = ++n;
                if (n < TowerLooks) { MoteMaker.ThrowText(shell.DrawPos, map, n == 1 ? "*stack*" : "*wobble*", 2f); continue; }
                mem.towerNear.Clear();
                mem.towerSeen = true;
                try { map.fogGrid.ClearAllFog(); } catch { }
                PitThoughts.Give(p, "OS_PitThought_HatboxTower");
                MoteMaker.ThrowText(p.DrawPos, map, "*up the hatboxes*", 3f);
                int walkers = Alive(map, FloorwalkerDef).Count;
                bool reindeer = Alive(map, SealDef).Count > 0;
                string saw = (walkers == 0 ? "no floorwalker crocodiles anywhere, for once" : walkers == 1 ? "one floorwalker crocodile, lying very still in an aisle with its eyes open" : walkers + " floorwalker crocodiles, lying very still in the aisles with their eyes open")
                    + ", and " + (escalators == 1 ? "one escalator" : escalators + " escalators") + ", all going down"
                    + (reindeer ? ", and right at the back, among the paper snow, the grotto reindeer in its grotto, looking up at them" : "");
                Messages.Message("The hatbox lamp shells in the drowned department store had stacked themselves into a tower, one on another, cream and pink, all the way up to the chandeliers, and " + p.LabelShort + " climbed it, slowly, each box giving a little underfoot, and from the top they could see the whole floor laid out below like a plan of itself: every counter and rail, " + saw + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // From PitHunt: true if this hunter is not to turn on this diver, who is standing still among the coats.
        public static bool AmongCoats(Pawn d, FishPawn f, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            if (d.pather != null && d.pather.Moving) return false;
            List<Pawn> coats = Alive(map, CoatDef);
            Pawn coat = null;
            for (int i = 0; i < coats.Count; i++) if (coats[i].Position.InHorDistOf(d.Position, Reach)) { coat = coats[i]; break; }
            if (coat == null) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem != null && !mem.coated.Contains(d.thingIDNumber))
            {
                mem.coated.Add(d.thingIDNumber);
                MoteMaker.ThrowText(d.DrawPos, map, "*very still*", 3f);
                Messages.Message("Something that hunts went down the aisle of the drowned department store, slow, looking, and " + d.LabelShort + " stood very still among the coats on the rail, beside a fur-coat sloth, and was a coat, and it went by.", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
            }
            return true;
        }

        // ---------------------------------------------------------------- the grotto reindeer (round 752)
        static void Grotto(Map map, PitMapMemory mem)
        {
            Pawn seal = null;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == SealDef) { seal = f; break; }
            }
            if (seal == null) return;
            ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail(PresentDef);
            if (pd == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.presented.Contains(p.thingIDNumber)) continue;
                if (!seal.Position.InHorDistOf(p.Position, SealReach)) { mem.sealNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.sealNear.TryGetValue(p.thingIDNumber, out n);
                mem.sealNear[p.thingIDNumber] = ++n;
                if (n < SealLooks) { MoteMaker.ThrowText(seal.DrawPos, map, "*and what would you like?*", 3f); continue; }
                mem.sealNear.Remove(p.thingIDNumber);
                mem.presented.Add(p.thingIDNumber);
                Thing gift = ThingMaker.MakeThing(pd);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(gift)) GenPlace.TryPlaceThing(gift, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(seal.DrawPos, map, "*ho*", 3f);
                Messages.Message(p.LabelShort + " has sat a while by the grotto reindeer in the drowned department store, in its grotto at the back of the toy floor among the paper snow, and it turned its great antlered head, tinsel swinging, and asked them, in a voice like the sea going out, what they wanted. They told it. It looked at them a long time, as if it knew everything they had done, and then it gave them a present, wrapped in red paper with a gold ribbon. Not to be opened until they get home.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        public static bool Naughty(Pawn p)
        {
            if (p == null || p.story == null || p.story.traits == null) return false;
            string[] bad = { "Abrasive", "Psychopath", "Pyromaniac" };
            for (int i = 0; i < bad.Length; i++)
            {
                TraitDef t = DefDatabase<TraitDef>.GetNamedSilentFail(bad[i]);
                if (t != null && p.story.traits.HasTrait(t)) return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- the lift (round 751)
        // a lift-operator spider within LiftReach, not one stuck between floors or keeping by its friend (round 1591)
        static Pawn LiftNear(Map map, IntVec3 at, PitMapMemory mem)
        {
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Fish == null || f.Fish.defName != LiftDef || !f.Position.InHorDistOf(at, LiftReach)) continue;
                if (f.thingIDNumber == mem.stuckLift || f.thingIDNumber == mem.liftFriend) continue;
                return f;
            }
            return null;
        }

        // lead: what brought them up, said first instead of the usual ride (round 1591)
        static bool Up(Pawn p, Map map, PitMapMemory mem, Pawn lift, List<Thing> escalators, string lead)
        {
            Thing to = escalators.RandomElement();
            IntVec3 at;
            if (!CellFinder.TryFindRandomCellNear(to.Position, map, 2, c => c.Standable(map) && !c.Fogged(map), out at)) return false;
            MoteMaker.ThrowText(lift.DrawPos, map, "*CLANG* going up", 3f);
            if (p.pather != null) p.pather.StopDead();
            p.Position = at;
            p.Notify_Teleported(false, false);
            string called;
            bool tea = false;
            if (mem.storeFloor >= 2)
            {
                mem.storeFloor--;
                called = Floors[Math.Min(mem.storeFloor - 1, Floors.Length - 1)];
                if (mem.storeFloor - 1 >= Floors.Length) called = "Floor " + mem.storeFloor + " below the ground";
            }
            else
            {
                mem.storeFloor = 0;
                called = "Top floor: the restaurant, and the roof garden";
                if (!mem.roofTea) { mem.roofTea = true; tea = true; PitThoughts.Give(p, "OS_PitThought_RoofTea"); }
                try { Redeem(p, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the store's gift counter: " + e, 81237171); }
            }
            string head = lead != null ? lead + " The gate opened, and the spider said: \"" + called + ".\""
                : "The lift-operator spider in the drowned department store took " + p.LabelShort + " into its bell of air, silver, as big as a lift car, and drew a brass gate of silk across, CLANG, and said in its voice like bubbles, \"Going up,\" and up they went, the only way up there is in the store, and the gate opened, and it said: \"" + called + ".\"";
            Messages.Message(head + (tea ? " There were tables out under the dark water, white cloths floating, and a pot of tea, still hot, and a plate of little cakes. Nobody else was there. " + p.LabelShort + " had tea." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // ---------------------------------------------------------------- stuck in the lift (round 1591)
        static readonly string[] StuckTalk = { "*drip*", "*the cable creaks*", "*and on two, the haberdashery...*", "*tick, tick*", "*it won't be long*", "*the gloves were lovely*" };

        static void Stick(Pawn p, Map map, PitMapMemory mem, Pawn lift)
        {
            mem.liftStuck = true;
            mem.stuckDiver = p.thingIDNumber;
            mem.stuckLift = lift.thingIDNumber;
            mem.stuckUntil = Find.TickManager.TicksGame + StuckTicks;
            mem.stuckAt = p.Position;
            Hold(p, StuckTicks);
            Hold(lift, StuckTicks);
            MoteMaker.ThrowText(lift.DrawPos, map, "*CLANG* going up... *clunk*", 3f);
            Messages.Message("The lift-operator spider in the drowned department store took " + p.LabelShort + " into its bell of air and drew the brass gate of silk across, CLANG, \"Going up,\" and halfway up, between floors, the bell stopped with a clunk and hung there in the dark of the shaft. The spider pressed a button with one leg, and then another, and then said, in its voice like bubbles, that it was very sorry, these things happen, and it would not be long. They are stuck in the lift.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        static void Hold(Pawn a, int ticks)
        {
            if (a == null || a.jobs == null || ticks <= 0) return;
            if (a.pather != null) a.pather.StopDead();
            Job job = JobMaker.MakeJob(JobDefOf.Wait);
            job.expiryInterval = ticks;
            a.jobs.StartJob(job, JobCondition.InterruptForced);
        }

        static Pawn Diver(Map map, int id)
        {
            if (id < 0) return null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (p.thingIDNumber == id) return p;
            return null;
        }

        static Pawn Spider(Map map, int id)
        {
            if (id < 0) return null;
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned) if (a.thingIDNumber == id && a is FishPawn) return a;
            return null;
        }

        // set the spider down by its diver
        static void Beside(Pawn s, Pawn p, Map map)
        {
            if (s == null || p == null || !p.Spawned || p.Map != map) return;
            IntVec3 c;
            if (!CellFinder.TryFindRandomCellNear(p.Position, map, 1, x => x != p.Position && x.Standable(map), out c)) return;
            if (s.pather != null) s.pather.StopDead();
            s.Position = c;
            s.Notify_Teleported(true, false);
        }

        static void Stuck(Map map, PitMapMemory mem, List<Thing> escalators)
        {
            if (mem.stuckDiver < 0) return;
            Pawn p = Diver(map, mem.stuckDiver), lift = Spider(map, mem.stuckLift);
            if (p == null || p.Dead || lift == null || lift.Dead || lift.Downed) { Unstick(mem); return; }
            if (!mem.stuckAt.IsValid || !p.Position.InHorDistOf(mem.stuckAt, 2f))
            {
                Unstick(mem);
                MoteMaker.ThrowText(p.DrawPos, map, "*out through the hatch*", 3f);
                Messages.Message(p.LabelShort + " would not wait, and climbed out of the stuck lift through the hatch in the roof of the bell and down the shaft, and left the lift-operator spider hanging there between floors, pressing its buttons, very sorry.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            int now = Find.TickManager.TicksGame, left = mem.stuckUntil - now;
            if (left > 0)
            {
                if (!lift.Position.InHorDistOf(p.Position, LiftReach)) Beside(lift, p, map);
                if (!p.Drafted && !p.Downed && p.CurJobDef != JobDefOf.Wait) Hold(p, left);
                if (lift.CurJobDef != JobDefOf.Wait) Hold(lift, left);
                if (Rand.Chance(0.2f)) MoteMaker.ThrowText(lift.DrawPos, map, StuckTalk[Rand.Range(0, StuckTalk.Length)], 2.5f);
                return;
            }
            Unstick(mem);
            if (p.CurJobDef == JobDefOf.Wait && p.jobs != null) p.jobs.EndCurrentJob(JobCondition.Succeeded);
            if (lift.CurJobDef == JobDefOf.Wait && lift.jobs != null) lift.jobs.EndCurrentJob(JobCondition.Succeeded);
            mem.liftFriendOf = p.thingIDNumber;
            mem.liftFriend = lift.thingIDNumber;
            mem.rode[p.thingIDNumber] = now;
            PitThoughts.Give(p, "OS_PitThought_LiftStuck");
            Up(p, map, mem, lift, escalators, "An hour later, with a jolt, the stuck lift in the drowned department store moved again. " + p.LabelShort + " and the lift-operator spider had talked the whole time, in the dark between floors, about every floor and what used to be on it, and everyone it had ever taken up, and when the bell set down the spider came out too. It is " + p.LabelShort + "'s friend now, and it keeps by them, and will for the rest of the dive.");
            Beside(lift, p, map);
        }

        static void Unstick(PitMapMemory mem)
        {
            mem.stuckDiver = -1;
            mem.stuckLift = -1;
            mem.stuckAt = IntVec3.Invalid;
        }

        // From PitHunt: a diver shut in the stuck lift's bell, between floors, is out of reach of everything.
        public static bool InTheLift(Pawn d, FishPawn f, Map map)
        {
            if (d == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.stuckDiver == d.thingIDNumber;
        }

        static void Friend(Map map, PitMapMemory mem, List<Thing> escalators)
        {
            if (mem.liftFriendOf < 0) return;
            Pawn s = Spider(map, mem.liftFriend);
            if (s == null || s.Dead) { mem.liftFriendOf = -1; mem.liftFriend = -1; return; }
            Pawn p = Diver(map, mem.liftFriendOf);
            if (p == null || p.Dead || s.Downed) return;
            if (!mem.liftRescued)
            {
                Pawn hunter = null;
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    if (a == s || a.Dead || a.Faction != null || a.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                    if (a.Position.InHorDistOf(p.Position, RescueReach)) { hunter = a; break; }
                }
                if (hunter != null)
                {
                    int now = Find.TickManager.TicksGame;
                    string lead = Find.ActiveLanguageWorker.WithIndefiniteArticle(hunter.LabelShort).CapitalizeFirst() + " came for " + p.LabelShort + " in the drowned department store" + (p.Downed ? ", where they lay" : "") + ", and their friend the lift-operator spider, keeping by them, took them into its bell without a word and pulled the gate across, CLANG, and up they went, out of reach.";
                    if (Up(p, map, mem, s, escalators, lead))
                    {
                        mem.liftRescued = true;
                        mem.rode[p.thingIDNumber] = now;
                        Beside(s, p, map);
                        MoteMaker.ThrowText(p.DrawPos, map, "*going up*", 3f);
                        return;
                    }
                }
            }
            Keep(p, s, map);
        }

        // the friend comes back to its diver whenever it falls more than FriendKeep behind
        static void Keep(Pawn p, Pawn s, Map map)
        {
            if (s.jobs == null || p.Downed || s.Position.InHorDistOf(p.Position, FriendKeep))
            {
                if (Rand.Chance(0.04f)) MoteMaker.ThrowText(s.DrawPos, map, "*mind the gap*", 2f);
                return;
            }
            IntVec3 to = CellFinder.RandomClosewalkCellNear(p.Position, map, 1);
            if (!to.IsValid || to == s.Position) return;
            if (s.CurJob != null && s.CurJob.def == JobDefOf.Goto && s.CurJob.targetA.Cell.InHorDistOf(p.Position, FriendKeep)) return;
            if (!s.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Jog;
            s.jobs.StartJob(job, JobCondition.InterruptForced);
        }

        // ---------------------------------------------------------------- the loyalty card (round 1473)
        static CompPitLoyalty CardOn(Pawn p, bool fullOnly)
        {
            if (p == null || p.inventory == null) return null;
            ThingOwner held = p.inventory.innerContainer;
            CompPitLoyalty best = null;
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != LoyaltyDef) continue;
                CompPitLoyalty c = held[i].TryGetComp<CompPitLoyalty>();
                if (c == null) continue;
                if (fullOnly) { if (c.stamps >= LoyaltyFull) return c; continue; }
                if (c.stamps < LoyaltyFull && (best == null || c.stamps > best.stamps)) best = c;
            }
            return best;
        }

        static void Stamp(Pawn p, Map map)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(LoyaltyDef);
            if (def == null || p.inventory == null) return;
            CompPitLoyalty card = CardOn(p, false);
            if (card == null)
            {
                if (CardOn(p, true) != null) return;            // a full card, not yet handed in: nothing to stamp
                Thing t = ThingMaker.MakeThing(def);
                if (!p.inventory.innerContainer.TryAdd(t)) { t.Destroy(); return; }
                card = t.TryGetComp<CompPitLoyalty>();
                if (card == null) return;
                card.stamps = 1;
                MoteMaker.ThrowText(p.DrawPos, map, "*stamp*", 3f);
                Messages.Message("At the foot of the escalator in the drowned department store a price-tag butterflyfish came and hung in front of " + p.LabelShort + "'s face with a little card on its thread, cream, in the store's red and gold, ten boxes on the back, and " + p.LabelShort + "'s name already written on it in copperplate. Do you have our loyalty card? They do now. The first box is stamped.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            card.stamps++;
            MoteMaker.ThrowText(p.DrawPos, map, "*stamp*", 3f);
            if (card.stamps >= LoyaltyFull)
                Messages.Message("The escalator stamped the last box on " + p.LabelShort + "'s loyalty card for the drowned department store, the tenth, a little gold crown, and on the back, under the boxes, it says: present this card at the gift counter, top floor.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void Redeem(Pawn p, Map map)
        {
            CompPitLoyalty card = CardOn(p, true);
            if (card == null) return;
            int k = Rand.Range(0, Gifts.Length);
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Gifts[k]);
            int n = GiftCounts[k];
            if (d == null) { d = ThingDefOf.Silver; n = 60; }
            Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
            t.stackCount = Math.Max(1, Math.Min(n, d.stackLimit));
            Thing gift = d.Minifiable ? MinifyUtility.MakeMinified(t) : t;
            card.parent.Destroy();
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(gift)) GenPlace.TryPlaceThing(gift, p.PositionHeld, map, ThingPlaceMode.Near);
            PitThoughts.Give(p, "OS_PitThought_LoyaltyGift");
            MoteMaker.ThrowText(p.DrawPos, map, "*thank you for shopping with us*", 3f);
            Messages.Message("At the top of the drowned department store, by the roof restaurant, there is a gift counter, and behind it, in the dark, something with a great many arms took " + p.LabelShort + "'s loyalty card, all ten boxes stamped, and punched a hole in it, and gave them their gift, wrapped in the store's paper: " + (t.stackCount > 1 ? t.stackCount + " " + d.label : Find.ActiveLanguageWorker.WithIndefiniteArticle(d.label)) + ". Thank you for shopping with us.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- everything must go (round 754)
        static void Bargain(Pawn p, Map map)
        {
            int k = Rand.Range(0, Bargains.Length);
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(Bargains[k]);
            if (d == null) return;
            Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
            t.stackCount = Math.Min(BargainCounts[k], d.stackLimit);
            int was = Rand.RangeInclusive(3, 30) * 10;
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos, map, "*bargain*", 3f);
            Messages.Message("Down in the drowned department store's bargain basement there was a bin, EVERYTHING MUST GO, and in it, under the water, " + p.LabelShort + " found " + (t.stackCount > 1 ? t.stackCount + " " + d.label : Find.ActiveLanguageWorker.WithIndefiniteArticle(d.label)) + " with a price tag on: " + was + ", crossed out, " + (was / 2) + ", crossed out, " + (was / 10) + ", crossed out, and at the bottom, in a different pen, FREE.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the closing-down sale (round 759)
        public const string TillDef = "OS_PitTill";
        public const int TillSilver = 6;

        static void ClosingDown(Pawn p, Map map, PitLog log)
        {
            log.storeClosed = true;
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_ClosingDown");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TillDef);
            if (def != null)
            {
                Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("Closing down", p.LabelShort + " rode the last escalator in the drowned department store down to the floor with no bottom, and as they stepped off, every light in the store came on at once: every floor, every counter, every chandelier, every window, all the way up to the roof garden, blazing yellow through the dark water, so that the whole store stood lit at the bottom of the sea like a ship.\n\nThe tannoy crackled. \"Ladies and gentlemen. The store is closing down. Thank you for shopping with us. We have so enjoyed having " + col + ".\" And all through the store the fish came out, the mannequin egrets from the windows, the hatbox lamp shells from the counters, the price-tag butterflyfish from the rails, the sloths down from among the coats, and the floorwalkers in their long dark lines, and they lined the aisles.\n\nThe lift-operator spider came down the shaft on a thread, slowly, in its bell, with something in it: the store's till, brass, scrolled, heavy, its drawer shut. It gave it to " + p.LabelShort + ". Then the lights went out, floor by floor, from the top.\n\nThe till still rings itself up, once a day. There is always a little silver in the drawer.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // ---------------------------------------------------------------- the tannoy (round 758)
        static void Tannoy(Map map)
        {
            int calmed = 0;
            var all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Faction != null || f.Fish == null) continue;
                bool walker = f.Fish.defName == FloorwalkerDef;
                if (f.InMentalState && f.mindState != null && f.mindState.mentalStateHandler != null && f.mindState.mentalStateHandler.CurState != null)
                {
                    f.mindState.mentalStateHandler.CurState.RecoverFromState();
                    calmed++;
                }
                if (walker && f.stances != null && f.stances.stunner != null) f.stances.stunner.StunFor(MusicStun, null, false, false, false);
                if (walker || Rand.Chance(0.2f)) MoteMaker.ThrowText(f.DrawPos, map, "*bom bom, ba-dah*", 3f);
            }
            var heard = new List<string>();
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
            {
                PitThoughts.Give(d, "OS_PitThought_LiftMusic");
                heard.Add(d.LabelShort);
            }
            Messages.Message("Eleven at night in the drowned department store: the tannoy crackled, on every floor at once, and a tune came out of it, tinny and slow, the sort of tune they play in lifts, with a little xylophone in it. " + (calmed > 0 ? "Everything that was hunting forgot what it was doing and drifted, listening (" + calmed + "). " : "") + "The floorwalker crocodiles stopped where they were, as if they knew the tune, and swayed their long tails. " + (heard.Count > 0 ? string.Join(", ", heard.ToArray()) + (heard.Count == 1 ? " found themself humming it." : " found themselves humming it.") : ""), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the deep floors (round 757)
        static void Deep(Pawn p, Map map, int floor)
        {
            ThingDef d = null; int n = 1; string what;
            switch (floor)
            {
                case 5: d = ThingDefOf.Silver; n = DeepChange.RandomInRange; what = "a till drawer, left open, full of everybody's change: " + n + " silver"; break;
                case 6: d = ThingDefOf.Steel; n = Rand.RangeInclusive(10, 20); what = "a bin of lids without jars, tin, hundreds of them, and " + n + " were worth taking (steel)"; break;
                case 7: d = DefDatabase<ThingDef>.GetNamedSilentFail("MealFine"); what = "a fruitcake in a tin, that nobody wanted, ever, at any price. It is still good. It always is"; break;
                case 8:
                {
                    var can = new List<ThingDef>();
                    for (int i = 0; i < Returns.Length; i++) { ThingDef r = DefDatabase<ThingDef>.GetNamedSilentFail(Returns[i]); if (r != null) can.Add(r); }
                    d = can.Count > 0 ? can.RandomElement() : null;
                    what = d == null ? "nothing" : Find.ActiveLanguageWorker.WithIndefiniteArticle(d.label) + ", brought back by the sea from somewhere else in the cesspit, with a returns slip on it: REASON FOR RETURN: none given";
                    break;
                }
                default:
                    PitThoughts.Give(p, "OS_PitThought_NoBottom");
                    Messages.Message("On the floor with no bottom in the drowned department store, " + p.LabelShort + " found the bin, and looked in, and it went down, and down, and there was nothing in it, and no bottom to it either, and they stood there a long time looking.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    return;
            }
            if (d == null) return;
            Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
            t.stackCount = Math.Max(1, Math.Min(n, d.stackLimit));
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
            MoteMaker.ThrowText(p.DrawPos, map, "*rummage*", 3f);
            Messages.Message("Every floor below the drowned department store's bargain basement has its own bin. On this one " + p.LabelShort + " found " + what + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        public static float Specials(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TagSquidDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and there was a specials board up by the door, chalked in the marks off a price-tag butterflyfish from the drowned department store: everything reduced, and reduced again";
                return SpecialStars;
            }
            return 0f;
        }

        // ---------------------------------------------------------------- staff only (round 755)
        public static bool Staff(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || f.Fish == null || f.Fish.defName != FloorwalkerDef || d.inventory == null) return false;
            ThingOwner held = d.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != BadgeDef) continue;
                if (Rand.Chance(0.1f)) MoteMaker.ThrowText(f.DrawPos, map, "*nods*", 2f);
                return true;
            }
            return false;
        }

        public static void Sack(Pawn seal, List<Thing> made)
        {
            ThingDef pd = DefDatabase<ThingDef>.GetNamedSilentFail(PresentDef);
            if (pd != null) for (int i = 0; i < SackPresents; i++) made.Add(ThingMaker.MakeThing(pd));
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned)
                {
                    if (c.story != null && c.story.traits != null && c.story.traits.HasTrait(TraitDefOf.Psychopath)) continue;
                    PitThoughts.Give(c, "OS_PitThought_SealDead");
                }
            Messages.Message("Cut open, the grotto reindeer from the drowned department store had a sack in it, or under it, red, tied at the neck, and in the sack were presents, wrapped, each with a name on its tag in careful brown ink. None of them is the name of whoever did the cutting. Word has got round the colony, and most of them would rather not have known.", seal != null && seal.Spawned ? new LookTargets(seal) : LookTargets.Invalid, MessageTypeDefOf.NegativeEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // A present from the grotto reindeer (round 752): opened at home.
    public class CompUseEffect_PitPresent : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null) return;
                string what;
                Thing got;
                if (PitStore.Naughty(usedBy))
                {
                    ThingDef coal = DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.CoalDef);
                    got = coal != null ? ThingMaker.MakeThing(coal) : ThingMaker.MakeThing(ThingDefOf.WoodLog);
                    what = "a lump of coal. The grotto reindeer knew. (It is an ever-coal from the drowned station, though, and it never goes out, so it is not the worst present.)";
                }
                else
                {
                    string[] defs = { PitNursery.RattleDef, "OS_PitToyBoat", "Chocolate", PitWishes.Coin, "OS_PitMusicBox" };
                    int[] counts = { 1, 1, 6, 2, 1 };
                    int k = Rand.Range(0, defs.Length);
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(defs[k]);
                    if (d == null) { d = ThingDefOf.Silver; counts[k] = 20; }
                    Thing t = ThingMaker.MakeThing(d, d.MadeFromStuff ? GenStuff.DefaultStuffFor(d) : null);
                    t.stackCount = Math.Min(counts[k], d.stackLimit);
                    got = d.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                    what = (t.stackCount > 1 ? t.stackCount + " " + d.label : Find.ActiveLanguageWorker.WithIndefiniteArticle(d.label)) + ", exactly what they had asked for, though they had never said it out loud.";
                }
                GenPlace.TryPlaceThing(got, usedBy.PositionHeld, map, ThingPlaceMode.Near);
                PitThoughts.Give(usedBy, "OS_PitThought_Present");
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*rip*", 3f);
                Messages.Message(usedBy.LabelShort + " has opened the present from the grotto reindeer: red paper, gold ribbon, a little tag in brown ink with their name on it, which they had not told it. Inside: " + what, new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] opening a grotto present: " + e, 81224135); }
        }
    }

    // A hatbox from a hatbox lamp shell (round 756): a hat inside.
    public class CompUseEffect_PitHatbox : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null) return;
                var can = new List<ThingDef>();
                for (int i = 0; i < PitStore.Hats.Length; i++)
                {
                    ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(PitStore.Hats[i]);
                    if (d != null && d.IsApparel) can.Add(d);
                }
                if (can.Count == 0) return;
                ThingDef hd = can.RandomElement();
                Thing hat = ThingMaker.MakeThing(hd, hd.MadeFromStuff ? GenStuff.DefaultStuffFor(hd) : null);
                CompQuality q = hat.TryGetComp<CompQuality>();
                if (q != null) q.SetQuality(Rand.Chance(0.25f) ? QualityCategory.Excellent : QualityCategory.Good, ArtGenerationContext.Outsider);
                GenPlace.TryPlaceThing(hat, usedBy.PositionHeld, map, ThingPlaceMode.Near);
                PitThoughts.Give(usedBy, "OS_PitThought_NewHat");
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*rustle*", 3f);
                Messages.Message(usedBy.LabelShort + " has lifted the lid off the hatbox from the drowned department store: tissue paper, dry, rustling, and folded in it, " + Find.ActiveLanguageWorker.WithIndefiniteArticle(hat.LabelNoCount) + ", never worn, with the store's little paper label still on the band.", new LookTargets(usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] opening a hatbox: " + e, 81224139); }
        }
    }

    // The drowned department store's loyalty card (round 1473): its stamps, LoyaltyFull to a card.
    public class CompPitLoyalty : ThingComp
    {
        public int stamps;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref stamps, "osLoyaltyStamps", 0);
        }

        public override string TransformLabel(string label)
        {
            return label + " (" + stamps + "/" + PitStore.LoyaltyFull + ")";
        }

        public override string CompInspectStringExtra()
        {
            if (stamps >= PitStore.LoyaltyFull) return "Every box stamped. Present this card at the gift counter, top floor.";
            return "Stamped " + stamps + " of " + PitStore.LoyaltyFull + ".";
        }
    }

    // The drowned department store's till (round 759): once a day it rings itself up, and there is silver in it.
    public class Building_PitTill : Building
    {
        int lastDay = -1, luckyQuadrum = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osTillDay", -1);
            Scribe_Values.Look(ref luckyQuadrum, "osTillLucky", -1);
        }

        // once a season the till rings up a colonist's age, and it is their lucky day (round 1467)
        void Lucky()
        {
            int q = GenDate.Year(Find.TickManager.TicksAbs, 0f) * 4 + (int)GenDate.Quadrum(Find.TickManager.TicksAbs, 0f);
            if (q == luckyQuadrum || !Rand.Chance(0.25f)) return;
            var ours = new List<Pawn>();
            foreach (Pawn c in Map.mapPawns.FreeColonistsSpawned) if (c.ageTracker != null) ours.Add(c);
            if (ours.Count == 0) return;
            luckyQuadrum = q;
            Pawn p = ours[Rand.Range(0, ours.Count)];
            int age = p.ageTracker.AgeBiologicalYears;
            PitThoughts.Give(p, "OS_PitThought_TillLucky");
            MoteMaker.ThrowText(DrawPos, Map, age.ToString(), 4f);
            Messages.Message("The till from the drowned department store rang itself up, ka-ching, and the little numbers that flip up in its window said " + age + ", which is exactly how old " + p.LabelShort + " is. In the store that meant the customer's lucky day. It's " + p.LabelShort + "'s lucky day.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (lastDay < 0) { lastDay = day; return; }
                if (day == lastDay) return;
                lastDay = day;
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = PitStore.TillSilver;
                GenPlace.TryPlaceThing(silver, Position, Map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(DrawPos, Map, "*ka-ching*", 3f);
                try { Lucky(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the till's lucky number: " + e, 81237145); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the store's till: " + e, 81224143); }
        }
    }
}
