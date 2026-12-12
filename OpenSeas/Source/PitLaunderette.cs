// THE DROWNED LAUNDERETTE (round 780), a stratum below the unbottom. A long room of black and white lino
// (OS_PitLaunderetteLino), rows of washing machines (OS_PitFeature_WashingMachine) with round glass doors, all still
// turning, forever, warm, the light on inside. By day odd-sock cucumbers creep in and out of the machines, suds salps
// drift and lint mice shuffle in the corners; at night spin dolphins go round in the drums, ironing lobsters press flat
// whatever they walk over, and the tumble sea snake, white as a sheet, hunts. Very rarely the dryer bear is asleep in
// the biggest dryer, and should not be woken. (Redesign 1, 9 Dec: these were a crab, a jelly, a fish, a squid, a ray,
// a shark and a seal, the same seven as every other floor; their code names are unchanged.)
//  - A LOST SOCK IN EVERY ONE (round 780). A diver who stands at a washing machine (within Reach) OpenLooks looks
//    opens it: there is one sock inside, one of Socks. Each machine opens once a dive (machinesOpened). The colony
//    keeps its odd socks (PitLog.socksOdd): a sock whose other one is already waiting there makes a pair at last
//    (PitLog.socksPaired; "a pair at last", +4), otherwise it is one more odd sock ("found an odd sock", +1).
//  - DO NOT WAKE THE DRYER BEAR (round 781). When the dryer bear is asleep in the launderette it is warm as a dryer:
//    a diver within WarmReach of it, but not too close, is "warm as a dryer" (+2). A diver who goes within WakeReach
//    WakeLooks looks wakes it (sealWoken): it is not pleased, and it hunts whoever is nearest (a manhunter), and every
//    diver on the floor is "woke the dryer bear" (-3). Asleep, it says so ("*zzz*").
//  - PRESSED (round 782). An ironing lobster that comes within PressReach of a diver walks over them, once a dive each
//    (pressed): everything they are wearing is pressed, mended by PressMend of its hit points, and they are "neatly
//    pressed" (+2); but it is hot, and BurnOdds of the time they come away with a small burn (PressBurn).
//  - THE SPIN CYCLE (round 783). Every SpinEvery hours (spinHour) every machine in the launderette goes into its spin
//    cycle at once: the floor shakes, and everything within SpinReach of a machine, diver or fish, hunter or not, is
//    thrown off its feet for SpinStun ticks. Divers who know it is coming lure the hunters to the machines; the
//    machines start filling the hour before ("*gurgle*"), as a warning.
//  - THE SOCK DRAWER (round 784). The first pair the colony ever makes comes up with a sock drawer for it
//    (OS_PitSockDrawer, Building_PitSockDrawer; PitLog.sockDrawer): its inspection lists every pair and how many odd
//    socks are waiting. On a cold morning (outdoors below freezing, ColdFrom to ColdTo) everyone awake in its room puts
//    on a pair and has "warm socks" (+2, +1 more for every PairsPerStep pairs, up to +5).
//  - A WARM TOWEL (round 786). A diver who stays warm by the sleeping dryer bear (within WarmReach, not WakeReach)
//    TowelLooks looks reaches in and slides a towel out from under it, once a dive (towelTaken): StirOdds of the time
//    it stirs, and wakes, as above; otherwise they have a warm towel (OS_PitWarmTowel), still warm, that stays warm.
//    Used at home (CompUseEffect_PitWarmTowel) it takes away hypothermia and is "wrapped in a warm towel" (+4).
//  - A SERVICE WASH (round 787). A diver who stays WashLooks looks at a machine already opened (the sock out), with
//    WashCost silver in their pack, feeds it the coins and puts their clothes through, once a dive each (washed):
//    everything they wear comes out whole and clean (hit points back to full, and no longer worn by a corpse), and
//    they are "fresh from the wash" (+3).
//  - ONE SHORT OF A PAIR (round 788). An odd-sock cucumber's body holds a sock: the other one of one of the colony's odd
//    socks, if it has any, and that is a pair at last, at once (CrabSock, from PitKeepsakes; the first pair brings the
//    sock drawer with it, in the body). And a suds salp hung in a dining room is a clean kitchen: SudsStars at a sushi
//    bar within its stock radius (Suds, from the bar's stars).
//  - EVERY SOCK PAIRED (round 789), the end of the launderette. When every one of Socks has been paired at least once
//    (PitLog.allPaired, once ever; AllPairedCheck after any pair), every machine in the launderette stops at once, for
//    the first time ever, and in the silence there is a laundry basket on the folding table (OS_PitLaundryBasket,
//    Building_PitLaundryBasket); every colonist is "every sock paired" (+6). At home, every morning at BasketHour, the
//    basket is full of everyone's washing, clean and folded: everything every colonist on the map wears is mended by
//    BasketMend of its hit points and no longer worn by a corpse.
//  - A PAIR FOR YOU (round 785). Every GiftDays days, of a morning, someone in the sock drawer's room takes out a pair
//    and gives it to another colonist: the one given them thinks the better of the giver ("gave me socks", an opinion
//    memory, OS_PitThought_GiftSocks), and the giver is pleased with themselves ("gave a pair of socks", +2).
//  - TUMBLED (round 1487). A hunting tumble sea snake that gets within TumbleReach of a standing diver does not bite:
//    it throws its coils round them and tumbles over and over with them across the floor, like a load in a dryer, and
//    lets go TumbleFrom to TumbleTo cells away, somewhere they can still walk back from (Landing). They are stunned
//    TumbleStun ticks, "tumbled" (-3), and dizzy and sick for an hour or so (OS_PitTumbled: slower, a little dazed,
//    and liable to be sick); a dizzy diver is not tumbled again until it wears off. The snake stays where it was.
//  - A PAIR WHEN YOU'RE LOW (round 1488). When a colonist on the sock drawer's map is in a minor break (sad wandering,
//    a food binge, hiding in their room and the like: any break the game counts as minor), now and then (ComfortOdds a
//    check) someone else awake takes a pair out of the drawer and brings it to them, at most once in ComfortDays days:
//    they put the socks on and the break passes. They have "a pair when I was low" (+3) and think the better of the
//    giver ("gave me socks", OS_PitThought_GiftSocks), and the giver has "gave a pair of socks" (+2).
//  - THE WASH GOING ROUND (round 1592). At night a diver who stands still (not walking) within Reach of a washing
//    machine calls a spin dolphin over (one within CallReach swims to the machine and into its drum), and once one is
//    going round in it (within DrumReach of the machine) WatchLooks looks, they have watched the wash go round, once a
//    dive each (spinWatched): the most restful thing in the cesspit, rest +WatchRest and recreation +WatchJoy, and the
//    dizziness of a tumble (OS_PitTumbled) passes, the room going round letting the drum do it instead. They have
//    "watched the wash go round" (+3).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLaunderette
    {
        public const string Key = "Launderette", MachineDef = "OS_PitFeature_WashingMachine", Lino = "OS_PitLaunderetteLino", SealDef = "Fish_Pit_DryerSeal";
        public const float Reach = 1.5f;
        public const int OpenLooks = 2;
        public const float WarmReach = 6f, WakeReach = 2.5f;
        public const int WakeLooks = 2, TowelLooks = 3;
        public const float StirOdds = 0.3f;
        public const string TowelDef = "OS_PitWarmTowel";
        public const int WashLooks = 3, WashCost = 5;
        public const string SudsDef = "Fish_Pit_SudsJelly";
        public const float SudsStars = 0.05f;
        public const string BasketDef = "OS_PitLaundryBasket";
        public const string RayDef = "Fish_Pit_IroningRay";
        public const float PressReach = 1.5f, PressMend = 0.25f, BurnOdds = 0.3f, PressBurn = 3f;
        public const int SpinEvery = 3, SpinStun = 180;
        public const float SpinReach = 2.5f;
        public const string DrawerDef = "OS_PitSockDrawer";
        public const string TumbleDef = "Fish_Pit_TumbleShark", TumbledDef = "OS_PitTumbled";
        public const float TumbleReach = 1.5f;
        public const int TumbleFrom = 5, TumbleTo = 9, TumbleStun = 120;
        public const string DolphinDef = "Fish_Pit_SpinSquid";
        public const float DrumReach = 2f, CallReach = 8f, WatchRest = 0.15f, WatchJoy = 0.2f;
        public const int WatchLooks = 3;

        // The socks of the drowned launderette. Every one of them has a pair, somewhere in some machine.
        public static readonly string[] Socks =
        {
            "a red and green argyle sock",
            "a grey school sock with a darned heel",
            "a long striped stocking, black and white",
            "a baby's bootee with a pompom",
            "a thick oiled-wool sea sock",
            "a pink sock with a cat's face on it",
            "a silk evening sock, gone transparent",
            "a football sock in faded blue",
            "a bed sock knitted in four colours",
            "a sock with every toe separate, in yellow",
            "a sock with a hole in exactly the shape of a heart",
            "a sock with someone's name sewn into it",
            "a tiny sock, for a dog",
            "a very large sock, for something with one foot",
            "a sock embroidered with little anchors",
            "a lilac sock that smells faintly of the ballroom",
        };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            Seal(map, mem);
            Press(map, mem);
            Tumble(map);
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(MachineDef);
            if (def == null) return;
            List<Thing> machines = map.listerThings.ThingsOfDef(def);
            if (machines.Count == 0) return;
            Spin(map, mem, machines);
            try { Watch(map, mem, machines); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] watching the wash go round: " + e, 81237735); }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing m = Shut(machines, p.Position, mem);
                if (m == null) { mem.machineNear.Remove(p.thingIDNumber); Wash(p, machines, map, mem); continue; }
                int n;
                mem.machineNear.TryGetValue(p.thingIDNumber, out n);
                mem.machineNear[p.thingIDNumber] = ++n;
                if (n < OpenLooks) { MoteMaker.ThrowText(m.DrawPos, map, "*whirr, slosh*", 2f); continue; }
                mem.machineNear.Remove(p.thingIDNumber);
                mem.machinesOpened.Add(m.thingIDNumber);
                Sock(p, m, map);
            }
        }

        static void Sock(Pawn p, Thing machine, Map map)
        {
            PitLog log = PitLog.Get;
            string sock = Socks[Rand.Range(0, Socks.Length)];
            bool pair = log != null && log.socksOdd.Contains(sock);
            if (log != null)
            {
                if (pair) { log.socksOdd.Remove(sock); log.socksPaired.Add(sock); }
                else log.socksOdd.Add(sock);
            }
            MoteMaker.ThrowText(machine.DrawPos, map, pair ? "*a pair!*" : "*one sock*", 3f);
            int odd = log != null ? log.socksOdd.Count : 0, pairs = log != null ? log.socksPaired.Count : 0;
            if (pair)
            {
                PitThoughts.Give(p, "OS_PitThought_PairAtLast");
                if (log != null && !log.sockDrawer) Drawer(p, map, log);
                if (log != null) AllPairedCheck(log, p, map, null);
                Messages.Message(p.LabelShort + " has opened a washing machine in the drowned launderette, still going round, and inside was one sock: " + sock + ". And the colony has its other one, found dives ago, still waiting. They match. A pair at last. (" + pairs + " pairs; " + odd + " odd socks still waiting.)", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                PitThoughts.Give(p, "OS_PitThought_OddSock");
                Messages.Message(p.LabelShort + " has opened a washing machine in the drowned launderette, still going round, and inside was one sock: " + sock + ". Only the one. The colony keeps it, with the other odd socks (" + odd + "), in case the other turns up.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // THE BATHHOUSE LOST-AND-FOUND (round 1359): by the drowned bathhouse's boiler room door there is a wicker basket,
        // LOST PROPERTY, with one sock in it, whatever came off in the pools and went down the drains. The first time a
        // diver warms at the furnace each dive they look in it. If the colony is keeping odd socks, half the time it is
        // the other one of one of them (a pair at last); otherwise one of Socks, like a machine's.
        public static void LostAndFound(Pawn p, Thing at, Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null) return;
            string sock = log.socksOdd.Count > 0 && Rand.Chance(0.5f) ? log.socksOdd[Rand.Range(0, log.socksOdd.Count)] : Socks[Rand.Range(0, Socks.Length)];
            bool pair = log.socksOdd.Contains(sock);
            if (pair) { log.socksOdd.Remove(sock); log.socksPaired.Add(sock); }
            else log.socksOdd.Add(sock);
            MoteMaker.ThrowText(at.DrawPos, map, pair ? "*a pair!*" : "*lost property*", 3f);
            string found = p.LabelShort + " has looked in the wicker basket by the bathhouse's boiler room door, LOST PROPERTY on a tin label, and in it, steaming a little from the furnace, was one sock: " + sock + ".";
            if (pair)
            {
                PitThoughts.Give(p, "OS_PitThought_PairAtLast");
                if (!log.sockDrawer) Drawer(p, map, log);
                AllPairedCheck(log, p, map, null);
                Messages.Message(found + " It came off in a pool, somewhere, years ago, and the colony found the other one in the launderette. A pair at last. (" + log.socksPaired.Count + " pairs; " + log.socksOdd.Count + " odd socks still waiting.)", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                PitThoughts.Give(p, "OS_PitThought_OddSock");
                Messages.Message(found + " The colony keeps it, with its other odd socks (" + log.socksOdd.Count + "), in case the other one turns up in the launderette.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- the sock drawer (round 784)
        static void Drawer(Pawn p, Map map, PitLog log)
        {
            log.sockDrawer = true;
            ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DrawerDef);
            if (dd == null) return;
            Thing d = ThingMaker.MakeThing(dd, dd.MadeFromStuff ? GenStuff.DefaultStuffFor(dd) : null);
            Thing mini = dd.Minifiable ? MinifyUtility.MakeMinified(d) : d;
            if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            Find.LetterStack.ReceiveLetter("A sock drawer", "The colony's first pair of socks, found one sock at a time, dives apart, in the drowned launderette. And when " + p.LabelShort + " shut the machine there was a little chest of drawers on the folding table that had not been there before, painted white, with a paper label on the top drawer in careful handwriting: PAIRS.\n\n" + p.LabelShort + " has it. At home it keeps every pair the colony finds, and on a cold morning everyone in its room puts a pair on.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // ---------------------------------------------------------------- every sock paired (round 789)
        static void AllPairedCheck(PitLog log, Pawn by, Map map, List<Thing> made)
        {
            if (log.allPaired) return;
            for (int i = 0; i < Socks.Length; i++) if (!log.socksPaired.Contains(Socks[i])) return;
            log.allPaired = true;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists) PitThoughts.Give(c, "OS_PitThought_AllPaired");
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BasketDef);
            if (bd != null)
            {
                Thing b = ThingMaker.MakeThing(bd, bd.MadeFromStuff ? GenStuff.DefaultStuffFor(bd) : null);
                Thing mini = bd.Minifiable ? MinifyUtility.MakeMinified(b) : b;
                if (made != null) made.Add(mini);
                else if (by == null || by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) { if (by != null) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near); }
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("Every sock paired", "Every sock of the drowned launderette has its pair now, all sixteen, found a sock at a time, dives apart, out of the machines and out of cucumbers: the argyle and the bed sock and the one for something with one foot and the lilac one that smells of the ballroom.\n\nAnd down in the launderette every machine stopped. All at once. For the first time since the water came in, nothing was going round. In the silence the lights in the drums went out one by one, and on the folding table there was a laundry basket that had not been there before, wicker, with a card tucked in the handle: THANK YOU. WE WERE ONLY WAITING FOR EVERYONE TO BE PAIRED.\n\n" + col + " has it. At home, every morning, it is full of everyone's washing, clean and folded, and nobody puts it there.", LetterDefOf.PositiveEvent, by != null ? new LookTargets(by) : LookTargets.Invalid);
        }

        // ---------------------------------------------------------------- one short of a pair (round 788)
        public static void CrabSock(Pawn crab, List<Thing> made)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.socksOdd.Count == 0) return;
            string sock = log.socksOdd[Rand.Range(0, log.socksOdd.Count)];
            log.socksOdd.Remove(sock);
            log.socksPaired.Add(sock);
            if (!log.sockDrawer)
            {
                log.sockDrawer = true;
                ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DrawerDef);
                if (dd != null)
                {
                    Thing d = ThingMaker.MakeThing(dd, dd.MadeFromStuff ? GenStuff.DefaultStuffFor(dd) : null);
                    made.Add(dd.Minifiable ? MinifyUtility.MakeMinified(d) : d);
                }
            }
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_PairAtLast");
            AllPairedCheck(log, null, null, made);
            Messages.Message("Inside the odd-sock cucumber, folded small, was a sock: " + sock + ". The other one of a sock the colony has been keeping. They match. A pair at last. (" + log.socksPaired.Count + " pairs; " + log.socksOdd.Count + " odd socks still waiting.)", MessageTypeDefOf.PositiveEvent, false);
        }

        public static float Suds(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SudsDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and there was a suds salp from the drowned launderette in a bowl by the sink, so that every plate and cup came back squeaking clean";
                return SudsStars;
            }
            return 0f;
        }

        // ---------------------------------------------------------------- a service wash (round 787)
        static void Wash(Pawn p, List<Thing> machines, Map map, PitMapMemory mem)
        {
            if (mem.washed.Contains(p.thingIDNumber)) return;
            Thing m = null;
            for (int i = 0; i < machines.Count; i++)
                if (mem.machinesOpened.Contains(machines[i].thingIDNumber) && machines[i].Position.InHorDistOf(p.Position, Reach)) { m = machines[i]; break; }
            if (m == null || Silver(p) < WashCost) { mem.washNear.Remove(p.thingIDNumber); return; }
            int n;
            mem.washNear.TryGetValue(p.thingIDNumber, out n);
            mem.washNear[p.thingIDNumber] = ++n;
            if (n < WashLooks) { MoteMaker.ThrowText(m.DrawPos, map, "*clink*", 2f); return; }
            mem.washNear.Remove(p.thingIDNumber);
            mem.washed.Add(p.thingIDNumber);
            Pay(p, WashCost);
            int clean = 0;
            if (p.apparel != null)
                foreach (Apparel a in p.apparel.WornApparel)
                {
                    if (a.def.useHitPoints) a.HitPoints = a.MaxHitPoints;
                    if (a.WornByCorpse) { Untaint(a); clean++; }
                }
            PitThoughts.Give(p, "OS_PitThought_FreshWash");
            MoteMaker.ThrowText(m.DrawPos, map, "*slosh, spin, ding*", 3f);
            Messages.Message(p.LabelShort + " has fed " + WashCost + " silver into a washing machine in the drowned launderette and put everything through a service wash. It all came out whole, clean and warm" + (clean > 0 ? ", and smelling of nothing at all, not even of the dead" : "") + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static int Silver(Pawn p)
        {
            if (p.inventory == null) return 0;
            int n = 0;
            ThingOwner held = p.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++) if (held[i].def == ThingDefOf.Silver) n += held[i].stackCount;
            return n;
        }

        static void Pay(Pawn p, int cost)
        {
            ThingOwner held = p.inventory.innerContainer;
            for (int i = held.Count - 1; i >= 0 && cost > 0; i--)
            {
                Thing t = held[i];
                if (t.def != ThingDefOf.Silver) continue;
                int take = Math.Min(cost, t.stackCount);
                t.SplitOff(take).Destroy();
                cost -= take;
            }
        }

        static void Untaint(Apparel a)
        {
            System.Reflection.FieldInfo f = typeof(Apparel).GetField("wornByCorpseInt", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
            if (f != null) f.SetValue(a, false);
        }

        // ---------------------------------------------------------------- the spin cycle (round 783)
        static void Spin(Map map, PitMapMemory mem, List<Thing> machines)
        {
            int hour = GenLocalDate.HourOfDay(map);
            if (hour % SpinEvery == SpinEvery - 1)
            {
                if (Rand.Chance(0.25f)) MoteMaker.ThrowText(machines.RandomElement().DrawPos, map, "*gurgle*", 2f);
                return;
            }
            if (hour % SpinEvery != 0 || mem.spinHour == hour) return;
            mem.spinHour = hour;
            int divers = 0, fish = 0;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (p.Dead || p.stances == null) continue;
                bool near = false;
                for (int i = 0; i < machines.Count; i++) if (machines[i].Position.InHorDistOf(p.Position, SpinReach)) { near = true; break; }
                if (!near) continue;
                p.stances.stunner.StunFor(SpinStun, null, false, false);
                MoteMaker.ThrowText(p.DrawPos, map, "*whoa*", 2f);
                if (p.IsColonist) divers++; else fish++;
            }
            foreach (Thing m in machines) MoteMaker.ThrowText(m.DrawPos, map, "*RRRRRRR*", 3f);
            Messages.Message("Every machine in the drowned launderette has gone into its spin cycle at once, and the whole floor is shaking" + (divers + fish > 0 ? ": " + (divers > 0 ? divers + " diver" + (divers == 1 ? "" : "s") : "") + (divers > 0 && fish > 0 ? " and " : "") + (fish > 0 ? fish + " of the launderette's creatures" : "") + " near the machines are thrown off their feet." : "."), new LookTargets(machines[0]), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the wash going round (round 1592)
        static void Watch(Map map, PitMapMemory mem, List<Thing> machines)
        {
            if (!PitBiomes.NightNow()) { mem.spinWatchNear.Clear(); return; }
            List<Pawn> dolphins = PitLido.Alive(map, DolphinDef);
            if (dolphins.Count == 0) { mem.spinWatchNear.Clear(); return; }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.spinWatched.Contains(p.thingIDNumber)) continue;
                Thing m = null;
                if (p.pather == null || !p.pather.Moving)
                    for (int i = 0; i < machines.Count; i++) if (machines[i].Position.InHorDistOf(p.Position, Reach)) { m = machines[i]; break; }
                if (m == null) { mem.spinWatchNear.Remove(p.thingIDNumber); continue; }
                Pawn d = null;
                for (int i = 0; i < dolphins.Count; i++) if (dolphins[i].Position.InHorDistOf(m.Position, DrumReach)) { d = dolphins[i]; break; }
                if (d == null)
                {
                    mem.spinWatchNear.Remove(p.thingIDNumber);
                    Call(dolphins, m, map);
                    continue;
                }
                int n;
                mem.spinWatchNear.TryGetValue(p.thingIDNumber, out n);
                mem.spinWatchNear[p.thingIDNumber] = ++n;
                if (n < WatchLooks) { MoteMaker.ThrowText(m.DrawPos, map, n == 1 ? "*round*" : "*and round*", 2f); continue; }
                mem.spinWatchNear.Remove(p.thingIDNumber);
                mem.spinWatched.Add(p.thingIDNumber);
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += WatchRest;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(WatchJoy, JoyKindDefOf.Meditative);
                bool dizzy = false;
                HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(TumbledDef);
                if (hd != null && p.health != null)
                {
                    Hediff h = p.health.hediffSet.GetFirstHediffOfDef(hd);
                    if (h != null) { p.health.RemoveHediff(h); dizzy = true; }
                }
                PitThoughts.Give(p, "OS_PitThought_WatchedWash");
                MoteMaker.ThrowText(m.DrawPos, map, "*round and round*", 3f);
                Messages.Message(p.LabelShort + " has stood a while at a washing machine in the drowned launderette in the night, watching a spin dolphin go round and round in the drum behind the round glass, grey and blue, a little light inside, slosh, turn, slosh, and has thought about nothing at all, for the first time in a long time" + (dizzy ? ", and the room, which had not stopped going round since the tumble sea snake, has stopped, as if the drum were doing it for them now" : "") + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // the nearest spin dolphin not already in a drum swims over and in
        static void Call(List<Pawn> dolphins, Thing m, Map map)
        {
            Pawn best = null;
            float far = CallReach * CallReach;
            for (int i = 0; i < dolphins.Count; i++)
            {
                Pawn d = dolphins[i];
                if (d.jobs == null || d.InMentalState) continue;
                if (d.CurJob != null && d.CurJob.def == JobDefOf.Goto && d.CurJob.targetA.Cell.InHorDistOf(m.Position, DrumReach)) return;
                float dd = (d.Position - m.Position).LengthHorizontalSquared;
                if (dd < far) { far = dd; best = d; }
            }
            if (best == null) return;
            IntVec3 to = CellFinder.RandomClosewalkCellNear(m.Position, map, 1);
            if (!to.IsValid || !to.InHorDistOf(m.Position, DrumReach) || !best.CanReach(to, PathEndMode.OnCell, Danger.Deadly)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Walk;
            best.jobs.StartJob(job, JobCondition.InterruptForced);
            MoteMaker.ThrowText(best.DrawPos, map, "*click click*", 2f);
        }

        // ---------------------------------------------------------------- pressed (round 782)
        static void Press(Map map, PitMapMemory mem)
        {
            List<Pawn> rays = PitLido.Alive(map, RayDef);
            if (rays.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Dead || mem.pressed.Contains(p.thingIDNumber)) continue;
                Pawn ray = null;
                for (int i = 0; i < rays.Count; i++) if (rays[i].Position.InHorDistOf(p.Position, PressReach)) { ray = rays[i]; break; }
                if (ray == null) continue;
                mem.pressed.Add(p.thingIDNumber);
                int mended = 0;
                if (p.apparel != null)
                    foreach (Apparel a in p.apparel.WornApparel)
                    {
                        if (!a.def.useHitPoints || a.HitPoints >= a.MaxHitPoints) continue;
                        a.HitPoints = Math.Min(a.MaxHitPoints, a.HitPoints + (int)Math.Ceiling(a.MaxHitPoints * PressMend));
                        mended++;
                    }
                bool burnt = Rand.Chance(BurnOdds);
                if (burnt) p.TakeDamage(new DamageInfo(DamageDefOf.Burn, PressBurn, 0f, -1f, ray));
                PitThoughts.Give(p, "OS_PitThought_Pressed");
                MoteMaker.ThrowText(p.DrawPos, map, burnt ? "*tssss* ow" : "*tssss*", 3f);
                Messages.Message("An ironing lobster has walked over " + p.LabelShort + " in the drowned launderette, warm as a hot iron, and pressed them flat, and everything they have on is crisp and neat" + (mended > 0 ? " and mended where it was worn" : "") + (burnt ? ". It was a little too hot." : "."), new LookTargets(p), burnt ? MessageTypeDefOf.NeutralEvent : MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- tumbled (round 1487)
        static void Tumble(Map map)
        {
            List<Pawn> snakes = PitLido.Alive(map, TumbleDef);
            if (snakes.Count == 0) return;
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(TumbledDef);
            if (hd == null) return;
            foreach (Pawn snake in snakes)
            {
                if (!snake.InMentalState || snake.Faction == Faction.OfPlayer) continue;
                Pawn p = null;
                foreach (Pawn c in map.mapPawns.FreeColonistsSpawned)
                    if (!c.Dead && !c.Downed && c.health != null && !c.health.hediffSet.HasHediff(hd) && c.Position.InHorDistOf(snake.Position, TumbleReach)) { p = c; break; }
                if (p == null) continue;
                IntVec3 to;
                if (!Landing(p, map, out to)) continue;
                try { p.Position = to; p.Notify_Teleported(true, true); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] PitLaunderette.Tumble: " + e, 81237220); continue; }
                p.health.AddHediff(hd);
                if (p.stances != null) p.stances.stunner.StunFor(TumbleStun, snake, false, false);
                PitThoughts.Give(p, "OS_PitThought_Tumbled");
                MoteMaker.ThrowText(snake.DrawPos, map, "*whump whump whump*", 3f);
                MoteMaker.ThrowText(p.DrawPos, map, "*urgh*", 3f);
                Messages.Message("A tumble sea snake has thrown its coils round " + p.LabelShort + " in the drowned launderette and rolled over and over with them across the lino, the way a load goes round in a dryer, and let go of them " + (int)Math.Round(p.Position.DistanceTo(snake.Position)) + " cells away. They are dizzy and sick, and the room will not stop going round. It is still hunting.", new LookTargets(p), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // where a tumbled diver comes to a stop: a standing cell TumbleFrom to TumbleTo cells off, empty, that they can
        // walk back from
        static bool Landing(Pawn p, Map map, out IntVec3 to)
        {
            IntVec3 from = p.Position;
            for (int i = 0; i < 12; i++)
            {
                float a = Rand.Range(0f, 360f) * (float)Math.PI / 180f, d = Rand.Range((float)TumbleFrom, (float)TumbleTo);
                IntVec3 aim = new IntVec3(from.x + (int)Math.Round(Math.Cos(a) * d), 0, from.z + (int)Math.Round(Math.Sin(a) * d)).ClampInsideMap(map);
                IntVec3 c;
                if (!CellFinder.TryFindRandomCellNear(aim, map, 1, x => x != from && x.Standable(map) && !x.Fogged(map) && x.GetFirstPawn(map) == null && map.reachability.CanReach(from, x, PathEndMode.OnCell, TraverseParms.For(TraverseMode.PassDoors)), out c)) continue;
                if (c.InHorDistOf(from, TumbleFrom - 1)) continue;
                to = c;
                return true;
            }
            to = IntVec3.Invalid;
            return false;
        }

        // ---------------------------------------------------------------- the dryer bear (round 781; a seal until redesign 1)
        static void Seal(Map map, PitMapMemory mem)
        {
            if (mem.sealWoken) return;
            List<Pawn> seals = PitLido.Alive(map, SealDef);
            if (seals.Count == 0) return;
            Pawn seal = seals[0];
            if (seal.InMentalState) { mem.sealWoken = true; return; }
            if (Rand.Chance(0.3f)) MoteMaker.ThrowText(seal.DrawPos, map, "*zzz*", 2f);
            Pawn waker = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                if (p.Position.InHorDistOf(seal.Position, WakeReach))
                {
                    int n;
                    mem.dryerNear.TryGetValue(p.thingIDNumber, out n);
                    mem.dryerNear[p.thingIDNumber] = ++n;
                    if (n >= WakeLooks && waker == null) waker = p;
                    else MoteMaker.ThrowText(p.DrawPos, map, "*shh*", 2f);
                    continue;
                }
                mem.dryerNear.Remove(p.thingIDNumber);
                if (!p.Position.InHorDistOf(seal.Position, WarmReach)) { mem.towelNear.Remove(p.thingIDNumber); continue; }
                PitThoughts.Give(p, "OS_PitThought_WarmDryer");
                if (mem.towelTaken || waker != null) continue;
                int t;
                mem.towelNear.TryGetValue(p.thingIDNumber, out t);
                mem.towelNear[p.thingIDNumber] = ++t;
                if (t < TowelLooks) continue;
                mem.towelTaken = true;
                if (Rand.Chance(StirOdds)) { waker = p; continue; }
                ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(TowelDef);
                if (td != null)
                {
                    Thing towel = ThingMaker.MakeThing(td);
                    if (p.inventory == null || !p.inventory.innerContainer.TryAdd(towel)) GenPlace.TryPlaceThing(towel, p.PositionHeld, map, ThingPlaceMode.Near);
                }
                MoteMaker.ThrowText(p.DrawPos, map, "*a warm towel*", 3f);
                Messages.Message(p.LabelShort + " has tiptoed up to the dryer in the drowned launderette and, very slowly, slid a towel out from under the sleeping dryer bear. It didn't stir. The towel is still warm, and it stays warm.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
            if (waker == null) return;
            mem.sealWoken = true;
            mem.dryerNear.Clear();
            seal.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true);
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) PitThoughts.Give(p, "OS_PitThought_WokeTheSeal");
            MoteMaker.ThrowText(seal.DrawPos, map, "*HRRMPH*", 5f);
            Messages.Message(waker.LabelShort + " has gone too close to the dryer in the drowned launderette and woken the dryer bear, which was asleep in it, warm, and had been asleep for a very long time. It is not pleased. It is coming out.", new LookTargets(seal), MessageTypeDefOf.ThreatBig, false);
        }

        // the nearest machine to a cell that has not been opened this dive, or null
        static Thing Shut(List<Thing> machines, IntVec3 at, PitMapMemory mem)
        {
            for (int i = 0; i < machines.Count; i++)
                if (!mem.machinesOpened.Contains(machines[i].thingIDNumber) && machines[i].Position.InHorDistOf(at, Reach)) return machines[i];
            return null;
        }
    }

    // The sock drawer, from the colony's first pair (round 784): keeps the pairs, and warm socks on a cold morning.
    public class Building_PitSockDrawer : Building
    {
        public const int ColdFrom = 6, ColdTo = 9, PairsPerStep = 4;
        public const float Freezing = 0f;
        public const int GiftDays = 4, GiftFrom = 7, GiftTo = 10;
        public const int ComfortDays = 1;
        public const float ComfortOdds = 0.1f;
        int lastGift = -1, lastComfort = -1;
        static HashSet<MentalStateDef> minor;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastGift, "osSockGiftDay", -1);
            Scribe_Values.Look(ref lastComfort, "osSockComfortDay", -1);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                PitLog log = PitLog.Get;
                if (log == null || log.socksPaired.Count == 0) return;
                int hour = GenLocalDate.HourOfDay(Map);
                Gift(log, hour);
                Comfort(log);
                if (hour < ColdFrom || hour > ColdTo || Map.mapTemperature.OutdoorTemp >= Freezing) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                int stage = Math.Min(3, log.socksPaired.Count / PairsPerStep);
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                    if (p.Awake() && p.GetRoom() == room) PitThoughts.Give(p, "OS_PitThought_WarmSocks", stage);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sock drawer: " + e, 81224158); }
        }

        void Gift(PitLog log, int hour)
        {
            int day = GenDate.DaysPassed;
            if (lastGift < 0) { lastGift = day; return; }
            if (day - lastGift < GiftDays || hour < GiftFrom || hour > GiftTo) return;
            Room room = this.GetRoom();
            if (room == null) return;
            var here = new List<Pawn>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned) if (p.Awake() && !p.Downed && p.GetRoom() == room) here.Add(p);
            if (here.Count == 0) return;
            Pawn giver = here.RandomElement();
            var others = new List<Pawn>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned) if (p != giver && p.needs != null && p.needs.mood != null) others.Add(p);
            if (others.Count == 0) return;
            Pawn to = others.RandomElement();
            lastGift = day;
            ThoughtDef gd = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_GiftSocks");
            if (gd != null) to.needs.mood.thoughts.memories.TryGainMemory(gd, giver);
            PitThoughts.Give(giver, "OS_PitThought_GaveSocks");
            string pair = log.socksPaired[Rand.Range(0, log.socksPaired.Count)];
            MoteMaker.ThrowText(DrawPos, Map, "*a pair for you*", 3f);
            Messages.Message(giver.LabelShort + " has taken a pair of socks out of the sock drawer (" + pair + ", and its other one, found dives apart in the drowned launderette) and given them to " + to.LabelShort + ".", new LookTargets(to), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- a pair when you're low (round 1488)
        void Comfort(PitLog log)
        {
            int day = GenDate.DaysPassed;
            if (lastComfort >= 0 && day - lastComfort < ComfortDays) return;
            Pawn low = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                if (!p.Dead && p.MentalState != null && Minor(p.MentalState.def)) { low = p; break; }
            if (low == null || !Rand.Chance(ComfortOdds)) return;
            var givers = new List<Pawn>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                if (p != low && p.Awake() && !p.Downed && !p.InMentalState) givers.Add(p);
            if (givers.Count == 0) return;
            Pawn giver = givers.RandomElement();
            string state = low.MentalState.def.label;
            try { low.MentalState.RecoverFromState(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the sock drawer's comfort: " + e, 81237221); return; }
            lastComfort = day;
            PitThoughts.Give(low, "OS_PitThought_SocksWhenLow");
            ThoughtDef gd = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_PitThought_GiftSocks");
            if (gd != null && low.needs != null && low.needs.mood != null) low.needs.mood.thoughts.memories.TryGainMemory(gd, giver);
            PitThoughts.Give(giver, "OS_PitThought_GaveSocks");
            string pair = log.socksPaired[Rand.Range(0, log.socksPaired.Count)];
            MoteMaker.ThrowText(low.DrawPos, Map, "*socks*", 3f);
            Messages.Message(giver.LabelShort + " has seen how low " + low.LabelShort + " is" + (string.IsNullOrEmpty(state) ? "" : " (" + state + ")") + ", and gone to the sock drawer and taken out a pair (" + pair + ", and its other one) and put them in " + low.LabelShort + "'s hands without a word. " + low.LabelShort + " sat down and put them on, and it has passed.", new LookTargets(low), MessageTypeDefOf.PositiveEvent, false);
        }

        static bool Minor(MentalStateDef def)
        {
            if (minor == null)
            {
                minor = new HashSet<MentalStateDef>();
                foreach (MentalBreakDef b in DefDatabase<MentalBreakDef>.AllDefs)
                    if (b.intensity == MentalBreakIntensity.Minor && b.mentalState != null) minor.Add(b.mentalState);
            }
            return def != null && minor.Contains(def);
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Pairs: " + (log != null ? log.socksPaired.Count : 0) + "; odd socks waiting: " + (log != null ? log.socksOdd.Count : 0);
            if (log != null && log.socksPaired.Count > 0) mine += "\n" + string.Join("; ", log.socksPaired.ToArray());
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }

    // A warm towel from under the dryer bear (round 786): used, it takes away hypothermia and is a comfort.
    public class CompUseEffect_PitWarmTowel : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                if (usedBy.health != null)
                {
                    Hediff cold = usedBy.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                    if (cold != null) usedBy.health.RemoveHediff(cold);
                }
                PitThoughts.Give(usedBy, "OS_PitThought_WarmTowel");
                if (usedBy.MapHeld != null) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.MapHeld, "*ahh*", 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a warm towel: " + e, 81224159); }
        }
    }

    // The launderette's last basket (round 789): every morning, everyone's washing, clean and folded.
    public class Building_PitLaundryBasket : Building
    {
        public const int BasketHour = 7;
        public const float BasketMend = 0.1f;
        int lastDay = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osBasketDay", -1);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != BasketHour) return;
                lastDay = day;
                int pieces = 0;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.apparel == null) continue;
                    foreach (Apparel a in p.apparel.WornApparel)
                    {
                        if (a.def.useHitPoints && a.HitPoints < a.MaxHitPoints) { a.HitPoints = Math.Min(a.MaxHitPoints, a.HitPoints + (int)Math.Ceiling(a.MaxHitPoints * BasketMend)); pieces++; }
                        if (a.WornByCorpse)
                        {
                            System.Reflection.FieldInfo f = typeof(Apparel).GetField("wornByCorpseInt", System.Reflection.BindingFlags.Instance | System.Reflection.BindingFlags.NonPublic | System.Reflection.BindingFlags.Public);
                            if (f != null) { f.SetValue(a, false); pieces++; }
                        }
                    }
                }
                if (pieces > 0) MoteMaker.ThrowText(DrawPos, Map, "*clean washing*", 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the laundry basket: " + e, 81224161); }
        }
    }
}
