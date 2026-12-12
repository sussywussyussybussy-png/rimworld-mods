// THE DROWNED BREWERY (round 1060), a stratum below the unbottom. A country brewery sunk whole: the copper cold, the
// mash tun still full, the cooling trays, a dray in the yard with no horse, flagstones sticky with spilt wort
// (OS_PitBreweryFlags), and down in the cellar sixteen casks laid down on their stillages for an occasion and never
// tapped (OS_PitFeature_Cask), each chalked on its head with whose it was and what it was for. By day cask bowerbirds, froth
// cockatoos and malt aphids; at night bung nuthatches, copper snub-nosed monkeys, and the drayman lammergeier, which
// hunts. Very rarely the vat glyptodon.
// Redesign 43 (9 Dec): these were a crab, a jelly, a snail, an eel, a cuttle, a shark and a whale. The defNames stay.
//  - A CASK TAPPED (round 1060). A diver who stands at a cask (within Reach) TapLooks looks, once a dive each
//    (tappedBy), reads the chalk on one of Casks, one the colony has not tapped yet if any (PitLog.casksTapped), and taps
//    it at last, for the occasion it was laid down for. TapJoy recreation and OS_PitThought_Tapped (+3). The first cask
//    the colony ever taps, the smell of malt comes up through the whole brewery and the copper ticks as if it were
//    warming. ErrorOnce 81224319 (the tick hook in PitHunt).
//  - Rolled up (round 1061). By day a diver who comes within RollReach of a cask bowerbird, once a dive each (rolledBy), has a
//    little firkin rolled up to their feet by it, the way it rolls treasures along the cellar floor to its bower, one that was never
//    broached and is sound, and they bring it up: RollBeer bottles of beer into their inventory (or at their feet if
//    it will not take them). ErrorOnce 81224320.
//  - A good head (round 1062). By day a diver who comes within FrothReach of a froth cockatoo, once a dive each (frothedBy),
//    watches it raise its crest the way the head rises on a pint drawn properly, and their spirits rise with it:
//    OS_PitGoodCheer for a long while (MentalBreakThreshold -0.06, so it takes more to break them), and a mote and a
//    message. ErrorOnce 81224321.
//  - Malt (round 1063). By day a diver who comes within MaltReach of a malt aphid, once a dive each (maltedBy), breaks
//    off a little of the sweet crust of honeydew it leaves on the malting floor and eats it like toffee, the way the brewery
//    children used to: MaltFood food, MaltJoy recreation and OS_PitThought_Malt (+2). No new ErrorOnce.
//  - Bunged (round 1064). By night a diver who comes within BungReach of a bung nuthatch, once a dive each (bungedBy), has it
//    nose round their diving gear the way it noses out of a cask's bung hole and stop up every little leak with mud, so their air
//    goes further: OS_PitBunged for a while, which carries PitGear air (CesspitBody.Gear reads hediffs), so the diver's
//    air lasts longer while it is on. When it works loose the extra goes. ErrorOnce 81224322.
//  - On the boil (round 1065). By night a diver who comes within CopperReach of a copper snub-nosed monkey, once a dive each
//    (copperedBy), has it curl round them, warm as a copper on the boil: any of the pit's own chill (OS_PitChill)
//    goes, and they carry the warmth for a while (OS_PitOnTheBoil, PitGear warm +CopperWarm, read by CesspitBody, so
//    colder layers do not bite until it fades). Unlike the hot springs and the fire station, which take away cold the
//    diver has already caught, this keeps it off ahead. ErrorOnce 81224323.
//  - Hauled off (round 1066, the drayman lammergeier's danger). A hunting drayman lammergeier within HaulReach of a diver, each bird
//    every HaulCool ticks (haulAt), takes hold of them the way a drayman takes a barrel and hauls them off, away from
//    the others: the diver is moved HaulDist cells further from the nearest other colonist (or any way, if alone),
//    and the lammergeier comes with them, alongside. The catch: a drayman only lifts empties, and a diver who has tapped a
//    cask this dive (tappedBy) is a full cask, too heavy to shift. ErrorOnce 81224324.
//  - The beanfeast (round 1067). At FeastHour, once a dive (beanfeast), if any awake diver is within FeastReach of a
//    cask, it is the brewery's beanfeast, the works outing and supper the brewer stood his men once a year: trestles in
//    the yard, a cask on the end of every table. One more cask is tapped for the log (PitLog.casksTapped), every diver
//    there has FeastFood food, FeastJoy recreation and OS_PitThought_Beanfeast (+4), and every drayman lammergeier on the layer
//    has the evening off (RecoverFromState). One diver is enough. ErrorOnce 81224325.
//  - The vat glyptodon (round 1068). The first time in a dive a standing diver comes within WhaleReach of it (vatSeen), it
//    comes through the vat house vast and round as the great vat, and every cask in the cellar answers it, every tap
//    running at once: every colonist on the layer taps a cask (a cask each into casksTapped; tappedBy, so the drayman
//    cannot lift them; TapJoy and OS_PitThought_Tapped), and every drayman lammergeier on the layer leaves off hunting.
//    One message. ErrorOnce 81224326.
//  - The last cask (round 1069, the finale). When every cask is tapped (PitLog.casksTapped reaches Casks.Length), the
//    next time divers are on the layer the last cask, chalked only with the date of the morning the water came, has been
//    tapped in the night by nobody, and on its head stands a pewter tankard, full, with the colony's name on it. Every
//    hunter on the layer recovers, every diver there has their recreation filled and is remembered
//    (PitLog.breweryCrew), every colonist has OS_PitThought_LastCask (+6 there, +3 at home), and a letter tells it. The
//    tankard is given to one of them, minified, as OS_PitHomeTankard (Building_PitHomeTankard: every evening at
//    ToastHour, the hour of the beanfeast, everyone awake in its room raises a toast and has OS_PitThought_Toast, +3
//    for the brewery's crew and +2 for the rest). Then the brewery is closed (PitLog.breweryClosed; Closed, a hush in
//    PitHunt). ErrorOnce 81224327.
//  - The drowned best (round 1527). The firkin a cask bowerbird rolls up (round 1061) is the brewery's own best bitter,
//    not the colony's beer: RollBeer bottles of OS_PitDrownedBest, made Excellent (BestQuality; plain Beer if the def
//    is missing). At the sushi bar it is poured as beer (BarDrinks.Classify in Integration.cs): its worth is twice a
//    beer's, so diners pay more for it, the review tells the story of where it came up from (BarDrinks.Said), and its
//    quality lifts the review as any good pour does. ErrorOnce 81237412 (the quality).
//  - Boiling over (round 1615). By night a hunting, unstunned drayman lammergeier that comes within ScaldReach of a
//    copper snub-nosed monkey, and is not resting from a haul (haulAt, HaulCool), noses at it, and the monkey goes hot
//    all at once, the way a copper boils over: the bird is scalded (ScaldBurn burn), stunned ScaldStun ticks and backs
//    off ScaldBack cells from the monkey, and its haul cooldown starts again (haulAt), so it carries nobody off for a
//    while. Checked before Haul, so a lammergeier near a monkey is scalded rather than hauling. Gives the monkey a night
//    behaviour of its own against the hunter. ErrorOnce 81237850.
//  - Also (round 1517): The cask with no name, the last of the list, is the finale's own and can no longer come up
//    before the end. Everything that picks one (Pick) picks only from the others (Ordinary); the finale comes when
//    those are all done (Known), and the last one goes into PitLog.casksTapped at the finale. Saved lists keep them by
//    name, so an old save that already had the last one simply needs the ordinary ones it is missing.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitBrewery
    {
        public const string HomeDef = "OS_PitHomeTankard";
        public const string Key = "Brewery", CaskDef = "OS_PitFeature_Cask", Floor = "OS_PitBreweryFlags", WhaleDef = "Fish_Pit_VatWhale";
        public const float Reach = 2.5f, TapJoy = 0.15f, WhaleReach = 6f;
        public const int TapLooks = 2;
        public const string RollDef = "Fish_Pit_CaskCrab";
        public const float RollReach = 1.9f;
        public const int RollBeer = 3;
        public const string BestDef = "OS_PitDrownedBest";
        public const QualityCategory BestQuality = QualityCategory.Excellent;
        public const string FrothDef = "Fish_Pit_FrothJelly", CheerDef = "OS_PitGoodCheer";
        public const float FrothReach = 1.9f;
        public const string MaltDef = "Fish_Pit_MaltSnail";
        public const float MaltReach = 1.9f, MaltFood = 0.2f, MaltJoy = 0.1f;
        public const string BungDef = "Fish_Pit_BungEel", BungedDef = "OS_PitBunged";
        public const float BungReach = 1.9f;
        public const string CopperDef = "Fish_Pit_CopperCuttle", BoilDef = "OS_PitOnTheBoil";
        public const float CopperReach = 1.9f;
        public const string DraymanDef = "Fish_Pit_DraymanShark";
        public const float HaulReach = 1.5f;
        public const int HaulCool = 3000, HaulDist = 7;
        public const int FeastHour = 19;
        public const float ScaldReach = 2.5f, ScaldBurn = 4f;
        public const int ScaldStun = 600, ScaldBack = 4;
        public const float FeastReach = 6f, FeastFood = 0.3f, FeastJoy = 0.3f;

        // "whose it was|what it was for"
        public static readonly string[] Casks = {
            "the squire|his son's coming of age, to be broached on the day and not before",
            "the Harvest Home|the supper in the tithe barn, the year the wheat came in so heavy",
            "the bell-ringers|the night they rang the full peal at last, all five thousand changes",
            "a young couple at the mill cottages|their wedding, laid down the week he asked her",
            "the cricket club|the match against the next village, win or lose",
            "the brewer's old mother|her ninetieth birthday, which she said she would not see, and did",
            "the lifeboat crew|the first rescue of the winter, whenever it came",
            "the hop-pickers|the last day of picking, when the bins are emptied and everyone is paid",
            "the schoolmaster|the day the new schoolroom opened, with a half-day for the children",
            "the drayman|his last round before he gave up the horses, after forty years",
            "the village|the coronation, with a bonfire on the green",
            "the choir|Christmas Eve, after the carols round the houses",
            "a sailor's widow|the day her boy came home from sea, which she was sure would be soon",
            "the band|the first summer concert on the new bandstand",
            "the brewer himself|the day his own boy was old enough to learn the trade",
            "the night the water came|a cask with no name, only a date, chalked the morning of the flood"
        };

        public static string Whose(int i) { string s = Casks[i]; int k = s.IndexOf('|'); return k < 0 ? s : s.Substring(0, k); }
        public static string ForWhat(int i) { string s = Casks[i]; int k = s.IndexOf('|'); return k < 0 ? "" : s.Substring(k + 1); }

        // The cask with no name (the last of Casks) only comes at the end; everything else picks from the others (round 1517).
        public static int Ordinary { get { return Casks.Length - 1; } }
        public static int Known(PitLog log)
        {
            if (log == null) return 0;
            int n = 0;
            for (int i = 0; i < Ordinary; i++) if (log.casksTapped.Contains(Whose(i))) n++;
            return n;
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            PitLog fin = PitLog.Get;
            if (fin != null && !fin.breweryClosed && Known(fin) >= Ordinary) { LastCask(map, fin); return; }
            if (!mem.vatSeen)
            {
                try { VatWhale(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.VatWhale: " + e, 81224326); } catch { } }
            }
            if (PitBiomes.NightNow())
            {
                try { Bung(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Bung: " + e, 81224322); } catch { } }
                try { Boil(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Boil: " + e, 81237033); } catch { } }
                try { Scald(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Scald: " + e, 81237850); } catch { } }
                Haul(map, mem);
            }
            if (!PitBiomes.NightNow())
            {
                try { Roll(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Roll: " + e, 81237030); } catch { } }
                Malt(map, mem);
                try { Froth(map, mem); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Froth: " + e, 81224321); } catch { } }
            }
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CaskDef);
            if (def == null) return;
            List<Thing> casks = map.listerThings.ThingsOfDef(def);
            if (casks.Count == 0) return;
            if (!mem.beanfeast && GenLocalDate.HourOfDay(map) == FeastHour)
            {
                try { Beanfeast(map, mem, casks); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Beanfeast: " + e, 81224325); } catch { } }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.tappedBy.Contains(p.thingIDNumber)) continue;
                Thing t = Near(casks, p.Position, Reach);
                if (t == null) { mem.caskNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.caskNear.TryGetValue(p.thingIDNumber, out n);
                mem.caskNear[p.thingIDNumber] = ++n;
                if (n < TapLooks) { MoteMaker.ThrowText(t.DrawPos, map, "*chalk on a cask head*", 3f); continue; }
                mem.caskNear.Remove(p.thingIDNumber);
                mem.tappedBy.Add(p.thingIDNumber);
                Tap(p, t, map);
            }
        }

        // ---------------------------------------------------------------- rolled up (round 1061)
        static void Roll(Map map, PitMapMemory mem)
        {
            ThingDef beer = DefDatabase<ThingDef>.GetNamedSilentFail(BestDef);
            if (beer == null) beer = DefDatabase<ThingDef>.GetNamedSilentFail("Beer");
            if (beer == null) return;
            List<Pawn> crabs = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.rolledBy.Contains(p.thingIDNumber)) continue;
                if (crabs == null) { crabs = PitLido.Alive(map, RollDef); if (crabs.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < crabs.Count; i++) if (crabs[i].Position.InHorDistOf(p.Position, RollReach)) { c = crabs[i]; break; }
                if (c == null) continue;
                mem.rolledBy.Add(p.thingIDNumber);
                Thing t = ThingMaker.MakeThing(beer);
                t.stackCount = RollBeer;
                try { CompQuality cq = t.TryGetComp<CompQuality>(); if (cq != null) cq.SetQuality(BestQuality, ArtGenerationContext.Outsider); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Roll, the drowned best: " + e, 81237412); } catch { } }
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(t)) GenPlace.TryPlaceThing(t, p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(c.DrawPos, map, "*rumble, rumble*", 4f);
                Messages.Message("A cask bowerbird came hopping across the cellar floor of the drowned brewery, rolling something along with its beak the way it rolls treasures to its bower, and rolled it up to " + p.LabelShort + "'s feet with it: a little firkin, never broached, the bung still tight and the beer in it sound" + (beer.defName == BestDef ? ", the brewery's own best bitter, laid down before the water came" : "") + ". " + p.LabelShort + " is bringing it up (" + RollBeer + " bottles of " + beer.label + ").", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the last cask (round 1069, the finale)
        static void LastCask(Map map, PitLog log)
        {
            var there = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed) there.Add(p);
            if (there.Count == 0) return;
            Pawn by = there[0];
            log.breweryClosed = true;
            if (!log.casksTapped.Contains(Whose(Casks.Length - 1))) log.casksTapped.Add(Whose(Casks.Length - 1));
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f == null || f.Dead || !f.InMentalState || f.MentalState == null) continue;
                try { f.MentalState.RecoverFromState(); }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.LastCask: " + e, 81224327); } catch { } }
            }
            var names = new List<string>();
            foreach (Pawn p in there)
            {
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = 1f;
                names.Add(p.LabelShort);
                if (!log.breweryCrew.Contains(p.LabelShort)) log.breweryCrew.Add(p.LabelShort);
            }
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastCask", c.Map == map ? 1 : 0);
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(HomeDef);
            if (td != null)
            {
                Thing t = ThingMaker.MakeThing(td);
                Thing mini = td.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            MoteMaker.ThrowText(by.DrawPos, map, "*your very good health*", 6f);
            Find.LetterStack.ReceiveLetter("The last cask", col + " has tapped every cask in the cellar of the drowned brewery now, from " + Whose(0) + "'s, laid down for " + ForWhat(0) + ", to " + Whose(Casks.Length - 2) + "'s, and drunk to every one of them, late as it was.\n\nAll but one: the last cask, at the end of the row, with no name chalked on its head at all, only a date, the date of the morning the water came. When " + names.ToCommaList(true) + " came down, it had been tapped. Somebody, nobody, had knocked the tap in during the night, and on its head stood a pewter tankard, full to the brim with a good head on it, and round the tankard, engraved in a careful hand, " + col + ".\n\nThe drayman lammergeier lay by the empty dray and did not hunt anyone. The bung nuthatches lay still in their casks. And somewhere above, the cold copper ticked once more, as if it were cooling after the last brew of all, and the brewery went quiet for good, and " + by.LabelShort + " drank what was in the tankard and brought it up.\n\nAt home, every evening at seven, the hour of the beanfeast, whoever is about raises it.\n\nThe brewery is closed. Nothing in it will hunt anyone again.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        public static bool Closed(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitLog log = PitLog.Get;
            return log != null && log.breweryClosed;
        }

        // ---------------------------------------------------------------- the vat glyptodon (round 1068)
        static void VatWhale(Map map, PitMapMemory mem)
        {
            foreach (Pawn w in PitLido.Alive(map, WhaleDef))
            {
                bool near = false;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned) if (!p.Downed && p.Position.InHorDistOf(w.Position, WhaleReach)) { near = true; break; }
                if (!near) continue;
                mem.vatSeen = true;
                PitLog log = PitLog.Get;
                var done = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Dead) continue;
                    int i = Pick();
                    bool isNew = log != null && !log.casksTapped.Contains(Whose(i));
                    if (isNew) log.casksTapped.Add(Whose(i));
                    if (!mem.tappedBy.Contains(p.thingIDNumber)) mem.tappedBy.Add(p.thingIDNumber);
                    mem.caskNear.Remove(p.thingIDNumber);
                    done.Add(p.LabelShort + " drank to " + Whose(i) + (isNew ? " (new)" : ""));
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += TapJoy;
                    PitThoughts.Give(p, "OS_PitThought_Tapped");
                }
                int off = 0;
                foreach (Pawn s in PitLido.Alive(map, DraymanDef))
                {
                    if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                    MoteMaker.ThrowText(s.DrawPos, map, "*stands and stares*", 4f);
                }
                MoteMaker.ThrowText(w.DrawPos, map, "*vast and round as the great vat*", 6f);
                Messages.Message("The vat glyptodon came through the vat house of the drowned brewery, its domed shell vast and round and dark as the great vat itself, speckled like old oak, and as it passed every cask in the cellar answered it, every tap running at once, and the whole brewery smelled of malt. Everyone down there drew a tankard and drank: " + string.Join("; ", done.ToArray()) + "." + (log != null ? " (" + Known(log) + " of " + Ordinary + " casks.)" : "") + (off > 0 ? " And the drayman lammergeier sat and stared after it and forgot what it was carrying." : ""), new LookTargets(w), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- the beanfeast (round 1067)
        static void Beanfeast(Map map, PitMapMemory mem, List<Thing> casks)
        {
            var guests = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && p.Awake() && Near(casks, p.Position, FeastReach) != null) guests.Add(p);
            if (guests.Count == 0) return;
            mem.beanfeast = true;
            int i = Pick();
            PitLog log = PitLog.Get;
            bool isNew = log != null && !log.casksTapped.Contains(Whose(i));
            if (isNew) log.casksTapped.Add(Whose(i));
            var names = new List<string>();
            foreach (Pawn p in guests)
            {
                names.Add(p.LabelShort);
                if (p.needs != null && p.needs.food != null) p.needs.food.CurLevel += FeastFood;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += FeastJoy;
                PitThoughts.Give(p, "OS_PitThought_Beanfeast");
            }
            int off = 0;
            foreach (Pawn s in PitLido.Alive(map, DraymanDef))
            {
                if (s.MentalState != null) { s.MentalState.RecoverFromState(); off++; }
                MoteMaker.ThrowText(s.DrawPos, map, "*the evening off*", 3f);
            }
            Thing at = Near(casks, guests[0].Position, FeastReach);
            MoteMaker.ThrowText(at.DrawPos, map, "*the beanfeast*", 5f);
            Messages.Message("Seven o'clock in the drowned brewery, and it is the beanfeast, the supper the brewer stood his men once a year: trestles out in the yard, a white cloth, a ham, and a cask on the end of every table. " + names.ToCommaList(true) + (guests.Count == 1 ? " sat down to it" : " sat down to it together") + ", and somebody tapped " + Whose(i) + "'s cask, laid down for " + ForWhat(i) + ", since they would never come for it now, and everyone drank to them." + (isNew ? " (" + Known(log) + " of " + Ordinary + " casks.)" : "") + (off > 0 ? " And the drayman lammergeier had the evening off, like the draymen always did, and lay in the yard by the empty dray." : ""), new LookTargets(at), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- hauled off (round 1066, the drayman lammergeier's danger)
        static bool Hunting(Pawn f) { return f != null && !f.Dead && f.Spawned && f.Faction == null && f.MentalStateDef == MentalStateDefOf.ManhunterPermanent; }

        static void Haul(Map map, PitMapMemory mem)
        {
            List<Pawn> sharks = PitLido.Alive(map, DraymanDef);
            if (sharks.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < sharks.Count; k++)
            {
                Pawn s = sharks[k];
                if (!Hunting(s) || s.Downed) continue;
                if (s.stances != null && s.stances.stunner != null && s.stances.stunner.Stunned) continue;
                int at;
                if (mem.haulAt.TryGetValue(s.thingIDNumber, out at) && now - at < HaulCool) continue;
                Pawn d = null;
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    if (!p.Dead && p.Position.InHorDistOf(s.Position, HaulReach)) { d = p; break; }
                if (d == null) continue;
                mem.haulAt[s.thingIDNumber] = now;
                if (mem.tappedBy.Contains(d.thingIDNumber))
                {
                    MoteMaker.ThrowText(d.DrawPos, map, "*a full cask*", 4f);
                    Messages.Message("The drayman lammergeier took hold of " + d.LabelShort + " in the drowned brewery the way a drayman takes hold of a barrel, and beat its great wings, and could not lift them: " + d.LabelShort + " has tapped a cask today and drunk to it, and a full cask is too heavy to lift. A drayman only takes the empties.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                try
                {
                    Pawn other = null; float best = 999999f;
                    foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                    {
                        if (p == d || p.Dead) continue;
                        float dd = p.Position.DistanceToSquared(d.Position);
                        if (dd < best) { best = dd; other = p; }
                    }
                    UnityEngine.Vector3 v = other != null && other.Position != d.Position ? (d.Position - other.Position).ToVector3() : new UnityEngine.Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f));
                    if (v.sqrMagnitude < 0.01f) v = new UnityEngine.Vector3(1f, 0f, 0f);
                    v.Normalize();
                    IntVec3 aim = (d.Position.ToVector3Shifted() + v * HaulDist).ToIntVec3().ClampInsideMap(map);
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomCellNear(aim, map, 2, x => x.Standable(map) && x.GetFirstPawn(map) == null, out to)) continue;
                    IntVec3 beside;
                    d.Position = to; d.Notify_Teleported(true, true);
                    if (CellFinder.TryFindRandomCellNear(to, map, 1, x => x != to && x.Standable(map) && x.GetFirstPawn(map) == null, out beside)) { s.Position = beside; s.Notify_Teleported(true, true); }
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitBrewery.Haul: " + e, 81224324); } catch { } continue; }
                MoteMaker.ThrowText(d.DrawPos, map, "*hauled off*", 5f);
                Messages.Message("The drayman lammergeier took hold of " + d.LabelShort + " in the drowned brewery the way a drayman takes hold of a barrel, and swung them up and carried them off across the yard, away from everyone, the way the empties go out to the dray. Get to them. (A diver who has tapped a cask today is a full cask, and too heavy for it.)", new LookTargets(d), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        // ---------------------------------------------------------------- boiling over (round 1615)
        static void Scald(Map map, PitMapMemory mem)
        {
            List<Pawn> birds = PitLido.Alive(map, DraymanDef);
            if (birds.Count == 0) return;
            List<Pawn> monkeys = PitLido.Alive(map, CopperDef);
            if (monkeys.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            for (int k = 0; k < birds.Count; k++)
            {
                Pawn s = birds[k];
                if (!Hunting(s) || s.Downed) continue;
                if (s.stances != null && s.stances.stunner != null && s.stances.stunner.Stunned) continue;
                int at;
                if (mem.haulAt.TryGetValue(s.thingIDNumber, out at) && now - at < HaulCool) continue;
                Pawn m = null;
                for (int i = 0; i < monkeys.Count; i++)
                    if (!monkeys[i].Downed && monkeys[i].Position.InHorDistOf(s.Position, ScaldReach)) { m = monkeys[i]; break; }
                if (m == null) continue;
                mem.haulAt[s.thingIDNumber] = now;
                UnityEngine.Vector3 v = s.Position != m.Position ? (s.Position - m.Position).ToVector3() : new UnityEngine.Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f));
                if (v.sqrMagnitude < 0.01f) v = new UnityEngine.Vector3(1f, 0f, 0f);
                v.Normalize();
                IntVec3 aim = (s.Position.ToVector3Shifted() + v * ScaldBack).ToIntVec3().ClampInsideMap(map);
                IntVec3 to;
                if (CellFinder.TryFindRandomCellNear(aim, map, 1, x => x.Standable(map) && x.GetFirstPawn(map) == null, out to))
                {
                    s.Position = to;
                    s.Notify_Teleported(true, true);
                }
                if (s.stances != null && s.stances.stunner != null) s.stances.stunner.StunFor(ScaldStun, null, false, false);
                s.TakeDamage(new DamageInfo(DamageDefOf.Burn, ScaldBurn));
                MoteMaker.ThrowText(m.DrawPos, map, "*boiling over*", 4f);
                if (!s.Dead) MoteMaker.ThrowText(s.DrawPos, map, "*scalded*", 4f);
                Messages.Message("The drayman lammergeier came down in the yard of the drowned brewery and put its bearded face to a copper snub-nosed monkey, the way a drayman leans over the copper to see if the brew is on, and the monkey went hot all at once, hot as a copper boiling over, and the lammergeier flapped back off it, scalded" + (s.Dead ? ", and did not get up again." : ", and sat a while shaking its beard, and will carry nobody off for a time."), new LookTargets(s.Dead ? (Thing)m : s), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- on the boil (round 1065)
        static void Boil(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BoilDef);
            if (hd == null) return;
            HediffDef chill = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitChill");
            List<Pawn> cuttles = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.copperedBy.Contains(p.thingIDNumber)) continue;
                if (cuttles == null) { cuttles = PitLido.Alive(map, CopperDef); if (cuttles.Count == 0) return; }
                Pawn c = null;
                for (int i = 0; i < cuttles.Count; i++) if (cuttles[i].Position.InHorDistOf(p.Position, CopperReach)) { c = cuttles[i]; break; }
                if (c == null) continue;
                mem.copperedBy.Add(p.thingIDNumber);
                bool thawed = false;
                Hediff h = chill == null ? null : p.health.hediffSet.GetFirstHediffOfDef(chill);
                if (h != null) { p.health.RemoveHediff(h); thawed = true; }
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(c.DrawPos, map, "*on the boil*", 4f);
                Messages.Message("A copper snub-nosed monkey came down off the cold copper of the drowned brewery and curled itself round " + p.LabelShort + ", warm as the copper on brewing day with the wort at a rolling boil" + (thawed ? ", and the chill the water had put into them went out all at once" : "") + ". " + p.LabelShort + " will carry the warmth with them for a while, and the cold of the deeper water will not bite until it fades.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- bunged (round 1064)
        static void Bung(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(BungedDef);
            if (hd == null) return;
            List<Pawn> eels = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.bungedBy.Contains(p.thingIDNumber)) continue;
                if (CesspitBody.Breathes(p)) continue;
                if (eels == null) { eels = PitLido.Alive(map, BungDef); if (eels.Count == 0) return; }
                Pawn e = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, BungReach)) { e = eels[i]; break; }
                if (e == null) continue;
                mem.bungedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(e.DrawPos, map, "*pop*", 4f);
                Messages.Message("A bung nuthatch in the cellar of the drowned brewery popped its head out of a cask's bung hole and came nosing round " + p.LabelShort + "'s diving gear, the way it plasters round the hole it lives in, and stopped up every little leak there was with mud, tight as a cask. " + p.LabelShort + "'s air will go further until the stopping works loose.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- malt (round 1063)
        static void Malt(Map map, PitMapMemory mem)
        {
            List<Pawn> snails = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.needs == null || mem.maltedBy.Contains(p.thingIDNumber)) continue;
                if (snails == null) { snails = PitLido.Alive(map, MaltDef); if (snails.Count == 0) return; }
                Pawn s = null;
                for (int i = 0; i < snails.Count; i++) if (snails[i].Position.InHorDistOf(p.Position, MaltReach)) { s = snails[i]; break; }
                if (s == null) continue;
                mem.maltedBy.Add(p.thingIDNumber);
                if (p.needs.food != null) p.needs.food.CurLevel += MaltFood;
                if (p.needs.joy != null) p.needs.joy.CurLevel += MaltJoy;
                PitThoughts.Give(p, "OS_PitThought_Malt");
                MoteMaker.ThrowText(s.DrawPos, map, "*sweet as toffee*", 4f);
                Messages.Message(p.LabelShort + " found the honeydew a malt aphid had left over the malting floor of the drowned brewery, dried to a thin brown crust, sweet-smelling, and broke a little off and ate it, the way the brewery children used to when nobody was looking. Sweet as toffee, and warm in the belly.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- a good head (round 1062)
        static void Froth(Map map, PitMapMemory mem)
        {
            HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(CheerDef);
            if (hd == null) return;
            List<Pawn> jellies = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.health == null || mem.frothedBy.Contains(p.thingIDNumber)) continue;
                if (jellies == null) { jellies = PitLido.Alive(map, FrothDef); if (jellies.Count == 0) return; }
                Pawn j = null;
                for (int i = 0; i < jellies.Count; i++) if (jellies[i].Position.InHorDistOf(p.Position, FrothReach)) { j = jellies[i]; break; }
                if (j == null) continue;
                mem.frothedBy.Add(p.thingIDNumber);
                if (!p.health.hediffSet.HasHediff(hd)) p.health.AddHediff(hd);
                MoteMaker.ThrowText(j.DrawPos, map, "*a good head on it*", 4f);
                Messages.Message("A froth cockatoo came down beside " + p.LabelShort + " in the drowned brewery, creamy white, and slowly raised its amber crest, the way the head rises on a pint drawn properly, and settled it, and " + p.LabelShort + "'s spirits rose with it. They are in good cheer, and it will take more than usual to get them down for a while.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        static int Pick()
        {
            PitLog log = PitLog.Get;
            var fresh = new List<int>();
            for (int i = 0; i < Ordinary; i++) if (log == null || !log.casksTapped.Contains(Whose(i))) fresh.Add(i);
            return fresh.Count > 0 ? fresh.RandomElement() : Rand.Range(0, Ordinary);
        }

        static void Tap(Pawn p, Thing cask, Map map)
        {
            int i = Pick();
            PitLog log = PitLog.Get;
            bool first = log != null && log.casksTapped.Count == 0;
            bool isNew = log != null && !log.casksTapped.Contains(Whose(i));
            if (isNew) log.casksTapped.Add(Whose(i));
            if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel += TapJoy;
            PitThoughts.Give(p, "OS_PitThought_Tapped");
            MoteMaker.ThrowText(cask.DrawPos, map, "*tap, tap, and the spile out*", 5f);
            Messages.Message(p.LabelShort + " wiped the silt off the head of a cask in the cellar of the drowned brewery and read the chalk on it: " + Whose(i) + ", for " + ForWhat(i) + ". Laid down for the occasion and never tapped. " + p.LabelShort + " took the mallet down off its hook and knocked the tap in, the way the cellarman did, and drew off a little into a pewter tankard from the shelf, and drank to it. Tapped at last." + (first ? " And as the first cask was broached the smell of malt came up through the whole brewery, warm and sweet, and somewhere above, the cold copper ticked, as if it were warming for a brew." : "") + (isNew ? " (" + Known(log) + " of " + Ordinary + " casks.)" : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // ---------------------------------------------------------------- the pewter tankard, at home (round 1069)
    public class Building_PitHomeTankard : Building
    {
        public const int ToastHour = 19;
        int lastDay = -1, evenings;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastDay, "osHomeTankardDay", -1);
            Scribe_Values.Look(ref evenings, "osHomeTankardEvenings", 0);
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int day = GenDate.DaysPassed;
                if (day == lastDay || GenLocalDate.HourOfDay(Map) != ToastHour) return;
                lastDay = day;
                evenings++;
                MoteMaker.ThrowText(DrawPos, Map, "*your very good health*", 4f);
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                PitLog log = PitLog.Get;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    bool crew = log != null && log.breweryCrew.Contains(p.LabelShort);
                    PitThoughts.Give(p, "OS_PitThought_Toast", crew ? 1 : 0);
                }
            }
            catch (Exception e) { try { Log.ErrorOnce("[Open Seas] the brewery's tankard: " + e, 81237037); } catch { } }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Evenings it has been raised: " + evenings + (log != null ? "\nThe brewery's crew: " + log.breweryCrew.Count : "");
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
