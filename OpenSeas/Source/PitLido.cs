// THE DROWNED LIDO (round 740), a stratum below the unbottom. An open-air lido from a seaside town, sunk whole: white
// terraces, striped changing huts, a café with its awning up, turnstiles, and diving boards (OS_PitFeature_DivingBoard)
// on their high iron frames; and under each board a pool, tiled pale blue, full not of water but of AIR
// (OS_PitLidoPool, which PitLandmarks.IsAir counts as air: a diver in it breathes). By day bathing-cap sea pansies bob,
// costume humbugs (damselfish) do lengths and deckchair plaice lounge; at night turnstile caecilians click, chlorine
// gobies (cleaners) go over divers, and the drain snakehead comes up out of the deep end and hunts (it breathes air).
// Very rarely the lifeguard, a great red-brown capybara, sits in the high chair and whistles.
// Redesign 12 (9 Dec): these were a jelly, a mullet, a crab, an eel, a ray, a shark and a sea lion; the defNames stay.
//  - THE POOLS OF AIR (round 740). The first look of a dive lays a pool of air (PoolW by PoolH) beside every diving
//    board (poolsLaid), on open floor only.
//  - DIVING IN. A diver who stands on a diving board (within Reach) BoardLooks looks dives off it into the pool of air,
//    once a dive each (dived): they land in the pool (moved there), breathe, and are "dived into a pool of air" (+5).
//  - THE LIFEGUARD (round 741). While the lifeguard (the rare visitor) is alive on the layer, nothing that hunts turns
//    on a diver in a pool of air or at its edge (within PoolEdge): it blows its whistle, PHWEEE, and they keep away
//    (Guarded, from PitHunt). Butchered, it leaves its whistle (OS_PitLifeguardWhistle, PitKeepsakes): a diver carrying
//    it, on any layer, blows it once a dive (whistled) the first time something turns on them, and that hunter is
//    stopped and stunned for WhistleStun ticks.
//  - DECKCHAIRS (round 742). A deckchair plaice, butchered, now and then (ChairOdds) leaves a folded deckchair
//    (OS_PitDeckchair, minified, PitKeepsakes): striped canvas on a wooden frame, a comfortable seat at home; a colonist
//    sitting in it (on its cell, awake) is "a sit in a deckchair" (+3) (Building_PitDeckchair).
//    Round 1444: SeafrontCount or more deckchairs within SeafrontReach of each other are a seafront, and sitting in one
//    of them is "a sit on the seafront" (+5) instead. And one time in FoldOdds a look a deckchair folds up on whoever
//    sits in it (*CLACK*): "the deckchair folded up on me" (-1), they stagger up laughing (a little joy), the chair
//    is fine. Round 1461: with the gala cup on show in the same room, the sit is "a sit by the gala cup" (+6) instead.
//  - OUT BEFORE CLOSING (round 1452). The party that goes up out of the lido while it is still open (CesspitDive calls
//    OutBefore as the layer is left) is "out before closing" (+1): towels round the shoulders, wet hair, the walk home.
//  - THE CAFE FREEZER (round 1451). Once ever (PitLog.freezerGot), when the café opens on a dive after the colony's
//    FreezerDives-th dive off the boards, FreezerOdds, the café's chest freezer is left out by the hatch for the divers
//    (OS_PitCafeFreezer, minified). At home it is a little food store that needs no power: what is in it keeps,
//    melting only very slowly (CompPitFreezer lets a tenth of the rot through).
//  - TODAY'S SPECIAL (round 1450). When the café opens (IceHour) the menu board has a special chalked up, a different
//    one each dive, and one diver orders it (Special): a bubble wafer (full of air: breath topped right up), a
//    sixpence sundae (a coin in it: a little silver), an ink ripple (their tongue goes black, "my tongue's gone
//    black", +1), or a knickerbocker gloom (it tastes of rain, "the knickerbocker gloom", -1).
//  - THE TICKET MACHINE (round 1465, Print). A diver with no ticket but PrintFare silver in their pack feeds the
//    turnstile caecilian instead of being held: it prints two platform tickets, punches one, lets them through ("let
//    in at the turnstile", +2), and the other goes in their pack for the drowned station.
//  - THE SCOREBOARD (round 1464, Scoreboard). The humbugs' scores are kept on the big scoreboard by the deep end,
//    across every dive ever (PitLog.bestIds, bestScores, lidoRecord, lidoRecordBy): a diver who beats their own best,
//    or the lido record, is told so and gets "a personal best" (+3).
//  - THE COIN BOX (round 1463). A turnstile caecilian butchered leaves the turnstile's coin box (OS_PitCoinBox,
//    PitKeepsakes, CompPitCoinBox). Set down at home, it fills slowly: every CoinDays days a few silver (CoinDrop) turn
//    up in it, spilled at its foot, change from bathers a hundred years gone.
//  - VERRUCAS (round 1462, Feet). The first time in a dive a diver stands in a pool, VerrucaOdds, they pick up a verruca
//    off the tiles (OS_PitVerruca, on a foot): a tiny nagging pain that never goes away on its own and that no doctor
//    can touch. A chlorine goby going over them cleans it off (Cleans), and so does a loofah star in the drowned bathhouse (round 1585).
//  - THE HIGH CHAIR (round 1449). Laying each pool also stands a lifeguard's chair (OS_PitFeature_LifeguardChair) at
//    its far corner. A diver who comes within Reach of one climbs up, once a dive each (chairSat), and from up there
//    sees the whole lido: every wild hunter on the layer is marked (*seen*) and named in a message, and they are "up in
//    the lifeguard's chair" (+2).
//  - PULLED OUT (round 1448). Once ever (PitLog.lidoPulled), while the lifeguard is in the high chair and on duty, a
//    colonist drowning (OS_PitDrowning at PullAt or worse) within PullReach of a pool is hauled out by the scruff and
//    dumped in the pool of air: drowning gone, "pulled out by the lifeguard" (+6), and a letter.
//  - EVERYBODY OUT (round 1447). The lifeguard's whistle, blown at home (CompUseEffect_PitLidoWhistle, used like an
//    item): PHWEEEE, and every colonist on the map who is standing in water and not drafted comes straight out of it
//    to the nearest dry ground, at a jog.
//  - STALE AIR (round 1446). After closing (Stale) the pools' air goes flat: PitLandmarks.IsAir stops counting the pool
//    floor as air until OpenHour, so a diver left in a pool after the bell is drowning again. Not once the gala is won.
//  - FIRST IN THE POOL (round 1445). While the lido is open, the first colonist in a dive to stand in a pool (FirstIn,
//    mem.firstIn) gets "first in the pool" (+3), a *SPLASH* and a message: the water's never better than first thing.
//  - CLOSING TIME (round 743). The lido is open from OpenHour to CloseHour. At CloseHour, once a dive (lidoClosed),
//    the closing bell rings: a message, and a drain snakehead comes up out of the deep end of a pool (spawned there). The
//    lifeguard keeps the pools only while the lido is open (Open): after closing, anyone still in is on their own.
//  - THE CAFÉ (round 744). At IceHour, once a dive (iceUp), the café on the terrace opens: every diver on the layer has
//    an ice ("an ice at the lido", +3). At home, a bathing-cap sea pansy in stock by the sushi bar makes pansy ices for
//    afters (Ices, a review hook): IceStars.
//  - CHLORINE (round 745). A diver who keeps beside a chlorine goby (within Reach + 1) RayLooks looks has it go
//    over them, once a dive each (chlorinated): every jelly sting and pitch lamprey on them is gone (Cleans), and they
//    are "smell of swimming baths" (+2).
//  - THE TURNSTILES (round 746). A turnstile caecilian lets nobody in without a ticket. The first time a diver comes within
//    Reach + 1 of one in a dive (turnstiled): with a ticket from the drowned station (PitStation.Board: a season
//    ticket shown, a platform ticket used up) it clicks round and lets them through, and the coin box under it, rusted
//    open, spills Change silver (a random amount) at their feet: "let in at the turnstile" (+2). Without one it winds
//    round their ankle, CLUNK, and holds them for Held ticks.
//  - THE WAVE MACHINE (round 747). At WaveHour, once a dive (wavesOn), a siren whoops and the wave machine starts, in
//    pools that hold no water: a swell of AIR rolls down every pool, and everything standing in one, diver or fish,
//    is carried up to WaveShove cells towards the far end (staying in the pool). Divers carried are "rode the wave
//    machine" (+4); a costume humbug carried surfs (a mote).
//  - LOST PROPERTY (round 748). Everything ever dropped in a pool went down the drain, and the drain snakehead lives in
//    the drain. Butchered (PitKeepsakes), it gives up the lido's lost property: wedding rings (RingGold gold) and one
//    thing a bather lost, from LostThings (a pocket watch, a rattle, a season ticket, a tank key or a wishing coin).
//  - THE DIVING GALA (round 749, the end of the lido). Every dive off a board is counted, ever (PitLog.galaDives),
//    and a costume humbug alive on the layer holds up a scorecard for it (Scores: three judges, a mean). At GalaDives
//    dives, the next one is the gala: the stands fill with fish, the band plays, every colonist everywhere is "we won
//    the diving gala" (+6), the diver is handed the gala cup (OS_PitGalaCup, minified: a silver trophy for a room),
//    and from then on (PitLog.galaWon) the lifeguard keeps the pools for the colony after closing too.
//  - THE SECOND GALA (round 1466, GoldGala). After the gala is won, at GoldDives dives off the boards, ever, a visiting
//    team of seals in old striped costumes comes up the drowned coast to dive against the colony, and loses: every
//    colonist everywhere is "champions of the coast" (+6), the diver is handed a gold cup (OS_PitGalaGoldCup,
//    minified), and a deckchair sit by it counts as a sit by the gala cup.
//  - THE WINDBREAK (round 1485, Plaice, Building_PitWindbreak). A deckchair plaice butchered that leaves no deckchair
//    now and then (WindbreakOdds) leaves a rolled windbreak instead: WindbreakPanels panels of striped canvas on poles
//    (OS_PitWindbreak, minified, rotatable, blocks the wind like a wall does). At home, a colonist sitting outdoors in
//    any seat within Shelter of a panel is "a sit behind the windbreak" (+2), or, when the wind is up (Windy), "out
//    of the wind" (+4) instead.
//  - THE CHANGING HUTS (round 1486, Huts, ChangeBack). Laying each pool also stands a striped changing hut
//    (OS_PitFeature_ChangingHut) by its near side. A diver who comes within Reach of one, once a dive each
//    (hutChanged), goes in and comes out in a striped bathing costume (OS_PitBathingCostume, their own from an earlier
//    dive if they have it in their pack), pulled on over everything as on a beach under a towel: it sits on a layer of
//    its own (OS_PitCostumeLayer) so it never takes off the diving gear. "changed in a striped hut" (+2). The humbugs
//    give a diver in costume a point more on each card (to ten). Going up out of the lido (OutBefore) they change back,
//    and the costume is folded into their pack to keep.
//  - LYING OUT (round 1600, Lounge). The deckchair plaice did nothing alive of its own. Now, while the lido is open, a
//    diver who keeps still beside one (within LoungeReach) LoungeLooks looks, once a dive each (lounged), lies out flat
//    on the terrace beside it, as flat as it is, for LoungeTicks (LayDownAwake on their own cell, not if drafted):
//    LoungeRest rest and OS_PitThought_LidoLounge (+2), or, in a striped costume from the huts (InCostume), +4.
//    ErrorOnce 81237771 (81237772 for the job).
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitLido
    {
        public const string Key = "Lido", BoardDef = "OS_PitFeature_DivingBoard", PoolFloor = "OS_PitLidoPool", GuardDef = "Fish_Pit_Lifeguard";
        public const float Reach = 1.5f;
        public const int BoardLooks = 2, PoolW = 7, PoolH = 4, WhistleStun = 600;
        public const float PoolEdge = 2f;
        public const string WhistleDef = "OS_PitLifeguardWhistle", ChairDef = "OS_PitDeckchair";
        public const float ChairOdds = 0.35f;
        public const int OpenHour = 8, CloseHour = 18, IceHour = 11;
        public const string CapJellyDef = "Fish_Pit_BathingCapJelly";
        public const float IceStars = 0.1f;
        public const string RayDef = "Fish_Pit_ChlorineRay";
        public const int RayLooks = 2;
        static readonly string[] Cleans = { "OS_PitSting", "OS_PitLamprey", "OS_PitVerruca" };
        public const string DrainDef = "Fish_Pit_DrainShark";
        public const string TurnstileDef = "Fish_Pit_TurnstileEel";
        public const string CoinBoxDef = "OS_PitCoinBox";
        public const int Held = 240;
        public const int WaveHour = 15, WaveShove = 4;
        public const string MulletDef = "Fish_Pit_CostumeMullet";
        public const int RingGold = 2;
        public const int GalaDives = 8;
        public const string CupDef = "OS_PitGalaCup";
        static readonly string[] LostThings = { PitClock.WatchDef, PitNursery.RattleDef, PitStation.SeasonDef, PitAquarium.KeyDef, PitWishes.Coin };
        static readonly IntRange Change = new IntRange(12, 40);

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(BoardDef);
            if (def == null) return;
            List<Thing> boards = map.listerThings.ThingsOfDef(def);
            if (boards.Count == 0) return;
            if (!mem.poolsLaid)
            {
                mem.poolsLaid = true;
                for (int i = 0; i < boards.Count; i++) Lay(map, boards[i].Position);
            }
            if (!mem.iceUp && GenLocalDate.HourOfDay(map) == IceHour)
            {
                mem.iceUp = true;
                var had = new List<string>();
                foreach (Pawn d in map.mapPawns.FreeColonistsSpawned)
                {
                    if (d.Downed) continue;
                    PitThoughts.Give(d, "OS_PitThought_LidoIce");
                    MoteMaker.ThrowText(d.DrawPos, map, "*lick*", 3f);
                    had.Add(d.LabelShort);
                }
                try { Freezer(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the lido cafe's freezer: " + e, 81237131); }
                try { Special(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the lido café's special: " + e, 81237130); }
                if (had.Count > 0) Messages.Message("Eleven o'clock at the drowned lido: the shutters of the café on the terrace went up, rattling, and there was a freezer, humming, at the bottom of the sea, and ices in it. " + string.Join(", ", had.ToArray()) + (had.Count == 1 ? " had one" : " had one each") + ": a wafer, or a cone, or a lolly on a stick that tasted of strawberries and salt.", MessageTypeDefOf.PositiveEvent, false);
            }
            try { Turnstiles(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a turnstile caecilian: " + e, 81224131); }
            try { Huts(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lido's changing huts: " + e, 81237182); }
            try { HighChair(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lido's high chair: " + e, 81237129); }
            try { Pulled(map, boards); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lifeguard pulling a diver out: " + e, 81237127); }
            try { Feet(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a verruca at the lido: " + e, 81237141); }
            try { FirstIn(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] first in the pool: " + e, 81237125); }
            try { Lounge(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] lying out by a deckchair plaice: " + e, 81237771); }
            try { Chlorine(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a chlorine goby: " + e, 81224130); }
            if (!mem.wavesOn && GenLocalDate.HourOfDay(map) == WaveHour)
            {
                mem.wavesOn = true;
                try { Waves(map, boards); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the wave machine: " + e, 81224132); }
            }
            if (!mem.lidoClosed && GenLocalDate.HourOfDay(map) == CloseHour)
            {
                mem.lidoClosed = true;
                try { Closing(map, boards); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] closing time at the lido: " + e, 81224128); }
            }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.dived.Contains(p.thingIDNumber)) continue;
                Thing board = null;
                for (int i = 0; i < boards.Count; i++) if (boards[i].Position.InHorDistOf(p.Position, Reach)) { board = boards[i]; break; }
                if (board == null) { mem.boardStand.Remove(p.thingIDNumber); continue; }
                int n;
                mem.boardStand.TryGetValue(p.thingIDNumber, out n);
                mem.boardStand[p.thingIDNumber] = ++n;
                if (n < BoardLooks) { MoteMaker.ThrowText(board.DrawPos, map, "*boing*", 2f); continue; }
                mem.boardStand.Remove(p.thingIDNumber);
                mem.dived.Add(p.thingIDNumber);
                Dive(p, map, board);
            }
        }

        static IEnumerable<IntVec3> PoolCells(IntVec3 board)
        {
            for (int x = 1; x <= PoolW; x++)
                for (int z = -PoolH / 2; z < PoolH - PoolH / 2; z++) yield return new IntVec3(board.x + x, 0, board.z + z);
        }

        static void Lay(Map map, IntVec3 board)
        {
            TerrainDef pool = DefDatabase<TerrainDef>.GetNamedSilentFail(PoolFloor);
            if (pool == null) return;
            IntVec3 first = new IntVec3(board.x + 1, 0, board.z);
            if (first.InBounds(map) && first.GetTerrain(map) == pool) return;      // the layout laid this pool, its chairs and huts (PitLayouts.LidoLayout)
            foreach (IntVec3 c in PoolCells(board))
            {
                if (!c.InBounds(map) || c.GetEdifice(map) != null) continue;
                map.terrainGrid.SetTerrain(c, pool);
            }
            try
            {
                ThingDef chair = DefDatabase<ThingDef>.GetNamedSilentFail(HighChairDef);
                IntVec3 at = new IntVec3(board.x + PoolW + 1, 0, board.z + PoolH - PoolH / 2);
                if (chair != null && at.InBounds(map) && at.GetEdifice(map) == null && at.Standable(map)) GenSpawn.Spawn(ThingMaker.MakeThing(chair), at, map);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lido's high chair: " + e, 81237128); }
            try
            {
                ThingDef hut = DefDatabase<ThingDef>.GetNamedSilentFail(HutDef);
                IntVec3 at = new IntVec3(board.x + 2, 0, board.z - PoolH / 2 - 1);
                if (hut != null && at.InBounds(map) && at.GetEdifice(map) == null && at.Standable(map)) GenSpawn.Spawn(ThingMaker.MakeThing(hut), at, map);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lido's changing hut: " + e, 81237181); }
        }

        // ---------------------------------------------------------------- the changing huts (round 1486)
        public const string HutDef = "OS_PitFeature_ChangingHut", CostumeDef = "OS_PitBathingCostume";
        public static bool InCostume(Pawn p)
        {
            if (p == null || p.apparel == null) return false;
            List<Apparel> worn = p.apparel.WornApparel;
            for (int i = 0; i < worn.Count; i++) if (worn[i].def.defName == CostumeDef) return true;
            return false;
        }

        static void Huts(Map map, PitMapMemory mem)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HutDef), cd = DefDatabase<ThingDef>.GetNamedSilentFail(CostumeDef);
            if (def == null || cd == null) return;
            List<Thing> huts = map.listerThings.ThingsOfDef(def);
            if (huts.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.Drafted || p.apparel == null || mem.hutChanged.Contains(p.thingIDNumber)) continue;
                Thing hut = null;
                for (int i = 0; i < huts.Count; i++) if (huts[i].Position.InHorDistOf(p.Position, Reach)) { hut = huts[i]; break; }
                if (hut == null) continue;
                mem.hutChanged.Add(p.thingIDNumber);
                if (InCostume(p) || !p.apparel.CanWearWithoutDroppingAnything(cd)) continue;
                Apparel costume = null;
                if (p.inventory != null)
                {
                    ThingOwner<Thing> inv = p.inventory.innerContainer;
                    for (int i = 0; i < inv.Count; i++) if (inv[i].def == cd) { costume = inv[i] as Apparel; break; }
                    if (costume != null && !inv.Remove(costume)) costume = null;
                }
                bool own = costume != null;
                if (costume == null) costume = ThingMaker.MakeThing(cd) as Apparel;
                if (costume == null) continue;
                p.apparel.Wear(costume, false, false);
                PitThoughts.Give(p, "OS_PitThought_ChangingHut");
                MoteMaker.ThrowText(hut.DrawPos, map, "*BANG* *bump* *thud*", 3.5f);
                Messages.Message(p.LabelShort + " went into a striped changing hut beside the pool at the drowned lido and banged the door, and there was a good deal of bumping about and an elbow against the boards, and came out in " + (own ? "their bathing costume from last time, out of their pack" : "a bathing costume that had been hanging on the peg, red and cream stripes to the knee") + ", pulled on over everything the way people change on a beach under a towel.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // going up out of the lido, a diver in costume changes back, and it goes in their pack to keep
        static void ChangeBack(List<Pawn> party)
        {
            var names = new List<string>();
            for (int i = 0; i < party.Count; i++)
            {
                Pawn p = party[i];
                if (p == null || p.Dead || p.apparel == null) continue;
                Apparel costume = null;
                List<Apparel> worn = p.apparel.WornApparel;
                for (int k = 0; k < worn.Count; k++) if (worn[k].def.defName == CostumeDef) { costume = worn[k]; break; }
                if (costume == null) continue;
                p.apparel.Remove(costume);
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(costume))
                {
                    if (p.MapHeld == null || !GenPlace.TryPlaceThing(costume, p.PositionHeld, p.MapHeld, ThingPlaceMode.Near)) costume.Destroy(DestroyMode.Vanish);
                }
                names.Add(p.LabelShort);
            }
            if (names.Count > 0) Messages.Message(string.Join(", ", names.ToArray()) + " changed back on the way up out of the drowned lido, hopping on one foot under a towel, and folded " + (names.Count == 1 ? "the striped costume away into their pack" : "the striped costumes away into their packs") + ", damp, for next time.", MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the high chair (round 1449)
        public const string HighChairDef = "OS_PitFeature_LifeguardChair";
        static void HighChair(Map map, PitMapMemory mem)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HighChairDef);
            if (def == null) return;
            List<Thing> chairs = map.listerThings.ThingsOfDef(def);
            if (chairs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.chairSat.Contains(p.thingIDNumber)) continue;
                Thing chair = null;
                for (int i = 0; i < chairs.Count; i++) if (chairs[i].Position.InHorDistOf(p.Position, Reach)) { chair = chairs[i]; break; }
                if (chair == null) continue;
                mem.chairSat.Add(p.thingIDNumber);
                bool night = PitBiomes.NightNow();
                var hunters = new List<Pawn>();
                var names = new List<string>();
                foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
                {
                    FishPawn f = a as FishPawn;
                    if (f == null || f.Dead || f.Faction != null || f.Fish == null) continue;
                    if (PitCreatures.Sight(f.Fish.defName, night) <= 0f && !f.InMentalState) continue;
                    hunters.Add(f);
                    names.Add(f.LabelShort + " (" + (int)f.Position.DistanceTo(p.Position) + " away)");
                    MoteMaker.ThrowText(f.DrawPos, map, "*seen*", 4f);
                }
                PitThoughts.Give(p, "OS_PitThought_HighChair");
                MoteMaker.ThrowText(chair.DrawPos, map, "*up*", 3f);
                if (hunters.Count == 0)
                    Messages.Message(p.LabelShort + " climbed up into the lifeguard's high chair at the drowned lido and looked out over the whole place, terraces and huts and pools and all, under the striped shade. Nothing hunting, anywhere. A quiet day at the baths.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                else
                    Messages.Message(p.LabelShort + " climbed up into the lifeguard's high chair at the drowned lido, under the striped shade, and from up there could see everything moving in the whole place: " + names.ToCommaList(true) + ".", new LookTargets(hunters.ToArray()), MessageTypeDefOf.ThreatSmall, false);
            }
        }

        static void Dive(Pawn p, Map map, Thing board)
        {
            IntVec3 at = IntVec3.Invalid;
            foreach (IntVec3 c in PoolCells(board.Position))
            {
                if (!c.InBounds(map) || !c.Standable(map)) continue;
                TerrainDef t = c.GetTerrain(map);
                if (t != null && t.defName == PoolFloor) { at = c; if (Rand.Chance(0.4f)) break; }
            }
            if (at.IsValid)
            {
                if (p.pather != null) p.pather.StopDead();
                p.Position = at;
                p.Notify_Teleported(false, false);
            }
            PitThoughts.Give(p, "OS_PitThought_DiveIntoAir");
            MoteMaker.ThrowText(p.DrawPos, map, "*SPLOSH*", 4f);
            string cards = Scores(p, map);
            Messages.Message(p.LabelShort + " has climbed the diving board at the drowned lido, at the bottom of the sea, walked to the end, bounced once, twice, and dived: through the water, and into the pool, which is full of air, and come up gasping, laughing, breathing. A diver in the pool of air breathes." + cards, new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            PitLog log = PitLog.Get;
            if (log == null) return;
            log.galaDives++;
            if (!log.galaWon && log.galaDives >= GalaDives) Gala(p, map, log);
            else if (log.galaWon && !log.galaGold && log.galaDives >= GoldDives)
            {
                try { GoldGala(p, map, log); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the second diving gala: " + e, 81237144); }
            }
        }

        // ---------------------------------------------------------------- the diving gala (round 749)
        // Three costume humbugs hold up scorecards, if there are any about.
        static string Scores(Pawn p, Map map)
        {
            List<Pawn> judges = Alive(map, MulletDef);
            if (judges.Count == 0) return "";
            var cards = new List<string>();
            float sum = 0f;
            bool style = InCostume(p);
            for (int i = 0; i < 3; i++)
            {
                float c = Rand.RangeInclusive(10, 20) / 2f;
                if (style) c = Math.Min(10f, c + 1f);       // a point for the costume (round 1486)
                sum += c;
                cards.Add(c.ToString("0.#"));
                Pawn j = judges[i % judges.Count];
                MoteMaker.ThrowText(j.DrawPos + new UnityEngine.Vector3(i * 0.4f - 0.4f, 0f, 0.4f), map, cards[i], 4f);
            }
            float mean = sum / 3f;
            string board = "";
            try { board = Scoreboard(p, mean); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lido's scoreboard: " + e, 81237143); }
            return " The costume humbugs by the pool, in their striped costumes, held up their scorecards: " + string.Join(", ", cards.ToArray()) + ". " + mean.ToString("0.0") + "." + (style ? " (A point on every card for the bathing costume.)" : "") + board;
        }

        // the scoreboard by the deep end remembers every diver's best, and the lido record (round 1464)
        static string Scoreboard(Pawn p, float mean)
        {
            PitLog log = PitLog.Get;
            if (log == null) return "";
            string s = "";
            int k = log.bestIds.IndexOf(p.thingIDNumber);
            if (k < 0) { log.bestIds.Add(p.thingIDNumber); log.bestScores.Add(mean); }
            else if (mean > log.bestScores[k] + 0.001f)
            {
                s += " On the big black scoreboard by the deep end, the little white numbers beside " + p.LabelShort + "'s name rattled round: a personal best (it was " + log.bestScores[k].ToString("0.0") + ").";
                log.bestScores[k] = mean;
                PitThoughts.Give(p, "OS_PitThought_PersonalBest");
            }
            if (mean > log.lidoRecord + 0.001f)
            {
                bool had = log.lidoRecordBy != null;
                s += had ? " And it beats the lido record, " + log.lidoRecord.ToString("0.0") + " by " + log.lidoRecordBy + ": the top line of the scoreboard turns over to " + p.LabelShort.ToUpper() + ", " + mean.ToString("0.0") + ", and somewhere a bell rings." : " The scoreboard's top line, LIDO RECORD, blank for a hundred years, turns over to " + p.LabelShort.ToUpper() + ", " + mean.ToString("0.0") + ".";
                log.lidoRecord = mean;
                log.lidoRecordBy = p.LabelShort;
                if (had) PitThoughts.Give(p, "OS_PitThought_PersonalBest");
            }
            return s;
        }

        // the second gala (round 1466): at GoldDives, against a visiting team of seals, for the gold cup
        public const int GoldDives = 16;
        public const string GoldCupDef = "OS_PitGalaGoldCup";
        static void GoldGala(Pawn p, Map map, PitLog log)
        {
            log.galaGold = true;
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_GoldGala");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(GoldCupDef);
            if (def != null)
            {
                Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The gold cup", "The colony's " + log.galaDives + "th dive off the boards at the drowned lido, and the terraces were full again, and this time there was another team: seals, a dozen of them, sleek and grey, in old-fashioned striped costumes, who had come from somewhere down the coast that drowned a long time ago, and who had been diving off these boards since before the sea came in.\n\nThey dived well. They dived very well. " + p.LabelShort + " dived better, and the humbugs held up their cards, and the seals barked, which is how seals applaud, and their captain, a big old bull with a scar, came up out of the pool of air and shook " + p.LabelShort + "'s hand with his flipper.\n\nThe capybara handed down a gold cup this time, with a little diver on the lid: " + col.ToUpper() + ", CHAMPIONS OF THE COAST.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        static void Gala(Pawn p, Map map, PitLog log)
        {
            log.galaWon = true;
            foreach (Map m in Find.Maps)
                foreach (Pawn c in m.mapPawns.FreeColonistsSpawned) PitThoughts.Give(c, "OS_PitThought_DivingGala");
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CupDef);
            if (def != null)
            {
                Thing t = ThingMaker.MakeThing(def, def.MadeFromStuff ? GenStuff.DefaultStuffFor(def) : null);
                Thing mini = def.Minifiable ? MinifyUtility.MakeMinified(t) : t;
                if (p.inventory == null || !p.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, p.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The diving gala", p.LabelShort + " came up out of the pool of air at the drowned lido and the terraces were full. Fish, hundreds of them, packed along the white steps in the dark water, humbugs in their striped bathing costumes, plaice on deckchairs, sea pansies bobbing like caps; and a band of something playing on the café roof, all brass and bubbles; and a banner strung between two diving boards that had not been there before:\n\nGRAND DIVING GALA\n\nIt was the colony's " + log.galaDives + "th dive off those boards, and it seems somebody had been keeping count. The lifeguard capybara came down from the high chair, slowly, as capybaras do everything, and handed " + p.LabelShort + " a silver cup, dented and engraved: " + col.ToUpper() + ", CHAMPIONS. Then it went back up, and whistled, once, very long.\n\nThe lido is the colony's now. The lifeguard keeps the pools for them even after closing.", LetterDefOf.PositiveEvent, new LookTargets(p));
        }

        // ---------------------------------------------------------------- the lifeguard (round 741)
        // From PitHunt: true if this hunter is not to turn on this diver.
        public static bool Guarded(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            PitLog log = PitLog.Get;
            bool kept = Open(map) || (log != null && log.galaWon);
            if (cd != null && cd.layer == map && cd.biome == Key && kept && NearPool(d.Position, map) && GuardOn(map) != null)
            {
                if (Rand.Chance(0.2f)) { Pawn g = GuardOn(map); MoteMaker.ThrowText(g.DrawPos, map, "*PHWEEE*", 3f); }
                return true;
            }
            if (d.inventory == null) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || mem.whistled.Contains(d.thingIDNumber)) return false;
            ThingOwner held = d.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != WhistleDef) continue;
                mem.whistled.Add(d.thingIDNumber);
                f.stances.stunner.StunFor(WhistleStun, d, false, false, false);
                MoteMaker.ThrowText(d.DrawPos, map, "*PHWEEEEEE*", 4f);
                Messages.Message("The " + f.LabelNoCount + " came at " + d.LabelShort + ", and " + d.LabelShort + " blew the lifeguard's whistle, long and shrill, and it stopped dead in the water as if it had been told off, and stayed stopped. (Once a dive.)", new LookTargets(d), MessageTypeDefOf.PositiveEvent, false);
                return true;
            }
            return false;
        }

        public static List<Pawn> Alive(Map map, string defName)
        {
            var found = new List<Pawn>();
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == defName) found.Add(f);
            }
            return found;
        }

        // ---------------------------------------------------------------- the turnstiles (round 746)
        static void Turnstiles(Map map, PitMapMemory mem)
        {
            List<Pawn> eels = Alive(map, TurnstileDef);
            if (eels.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.turnstiled.Contains(p.thingIDNumber)) continue;
                Pawn eel = null;
                for (int i = 0; i < eels.Count; i++) if (eels[i].Position.InHorDistOf(p.Position, Reach + 1f)) { eel = eels[i]; break; }
                if (eel == null) continue;
                mem.turnstiled.Add(p.thingIDNumber);
                if (PitStation.Board(p))
                {
                    int n = Change.RandomInRange;
                    Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                    silver.stackCount = n;
                    GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near);
                    PitThoughts.Give(p, "OS_PitThought_Turnstile");
                    MoteMaker.ThrowText(eel.DrawPos, map, "*click*", 3f);
                    Messages.Message("A turnstile caecilian at the drowned lido put its little feelers to " + p.LabelShort + "'s ticket from the drowned station, and clicked round, and let them through. The coin box under it, rusted open these many years, spilled out " + n + " silver at their feet: everybody's change.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                else if (Print(p, eel, map)) { }
                else
                {
                    if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(Held, eel, false, false);
                    MoteMaker.ThrowText(eel.DrawPos, map, "*CLUNK*", 3f);
                    Messages.Message("A turnstile caecilian at the drowned lido wound round " + p.LabelShort + "'s ankle, CLUNK, and held on. No ticket, no entry. (A ticket from the drowned station would do.)", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                }
            }
        }

        // a diver with no ticket but silver in their pack feeds the caecilian, and it prints them two platform tickets
        // through its little mouth, punches one and lets them in; the other is for the station (round 1465)
        public const int PrintFare = 10;
        static bool Print(Pawn p, Pawn eel, Map map)
        {
            if (p.inventory == null) return false;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PitStation.TicketDef);
            if (td == null || p.inventory.innerContainer.TotalStackCountOfDef(ThingDefOf.Silver) < PrintFare) return false;
            int left = PrintFare;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = inv.Count - 1; i >= 0 && left > 0; i--)
            {
                if (inv[i].def != ThingDefOf.Silver) continue;
                int take = Math.Min(left, inv[i].stackCount);
                inv[i].SplitOff(take).Destroy(DestroyMode.Vanish);
                left -= take;
            }
            Thing ticket = ThingMaker.MakeThing(td);
            if (!inv.TryAdd(ticket)) GenPlace.TryPlaceThing(ticket, p.Position, map, ThingPlaceMode.Near);
            PitThoughts.Give(p, "OS_PitThought_Turnstile");
            MoteMaker.ThrowText(eel.DrawPos, map, "*whirr* *chk-chk*", 3.5f);
            Messages.Message(p.LabelShort + " had no ticket for the turnstile caecilian at the drowned lido, but fed it " + PrintFare + " silver, a coin at a time, and it swallowed them, and whirred, and printed two platform tickets out of its mouth, chk-chk, the kind the drowned station takes. It punched one and clicked round to let them through. The other is theirs to keep.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // ---------------------------------------------------------------- chlorine (round 745)
        static void Chlorine(Map map, PitMapMemory mem)
        {
            List<Pawn> rays = Alive(map, RayDef);
            if (rays.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.chlorinated.Contains(p.thingIDNumber)) continue;
                Pawn ray = null;
                for (int i = 0; i < rays.Count; i++) if (rays[i].Position.InHorDistOf(p.Position, Reach + 1f)) { ray = rays[i]; break; }
                if (ray == null) { mem.rayNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.rayNear.TryGetValue(p.thingIDNumber, out n);
                mem.rayNear[p.thingIDNumber] = ++n;
                if (n < RayLooks) continue;
                mem.rayNear.Remove(p.thingIDNumber);
                mem.chlorinated.Add(p.thingIDNumber);
                int gone = 0;
                for (int k = 0; k < Cleans.Length; k++)
                {
                    HediffDef hd = DefDatabase<HediffDef>.GetNamedSilentFail(Cleans[k]);
                    if (hd == null) continue;
                    Hediff h;
                    while ((h = p.health.hediffSet.GetFirstHediffOfDef(hd)) != null) { p.health.RemoveHediff(h); gone++; }
                }
                PitThoughts.Give(p, "OS_PitThought_Chlorine");
                MoteMaker.ThrowText(p.DrawPos, map, "*so clean*", 3f);
                Messages.Message("A chlorine goby has gone over " + p.LabelShort + " in the drowned lido, quick and thorough, its green stripe glowing, nose to toes, smelling of swimming baths, and left them clean, very clean" + (gone > 0 ? ": every sting, lamprey and verruca on them is gone (" + gone + ")." : "."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // ---------------------------------------------------------------- the café (round 744)
        public static float Ices(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(CapJellyDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                why += ", and for afters there were pansy ices made from a bathing-cap sea pansy from the drowned lido, pink and white and petalled, that tasted of strawberries and the seaside";
                return IceStars;
            }
            return 0f;
        }

        // after closing the pools' air goes stale and breathes like water until opening time, unless the colony won the
        // gala and the lifeguard keeps the pools for them (round 1446)
        public static bool Stale(Map map)
        {
            if (map == null || Open(map)) return false;
            PitLog log = PitLog.Get;
            return log == null || !log.galaWon;
        }

        public static bool Open(Map map)
        {
            int h = GenLocalDate.HourOfDay(map);
            return h >= OpenHour && h < CloseHour;
        }

        // ---------------------------------------------------------------- out before closing (round 1452)
        public static void OutBefore(Map from, string biome, List<Pawn> party)
        {
            if (from == null || biome != Key || party == null) return;
            try { ChangeBack(party); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] changing back out of a bathing costume: " + e, 81237183); }
            if (!Open(from)) return;
            var names = new List<string>();
            for (int i = 0; i < party.Count; i++)
            {
                Pawn p = party[i];
                if (p == null || p.Dead || !p.IsColonist) continue;
                PitThoughts.Give(p, "OS_PitThought_OutBefore");
                names.Add(p.LabelShort);
            }
            if (names.Count > 0) Messages.Message(string.Join(", ", names.ToArray()) + " came up out of the drowned lido before the bell, towels round their shoulders and their hair still wet, the way you leave the baths on a summer afternoon with the whole evening still to go.", MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the cafe freezer (round 1451)
        public const string FreezerDef = "OS_PitCafeFreezer";
        public const int FreezerDives = 3;
        public const float FreezerOdds = 0.4f;
        static void Freezer(Map map)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.freezerGot || log.galaDives < FreezerDives || !Rand.Chance(FreezerOdds)) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FreezerDef);
            if (def == null || !def.Minifiable) return;
            Pawn p = null;
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned) if (!d.Downed) { p = d; break; }
            if (p == null) return;
            Thing mini = MinifyUtility.MakeMinified(ThingMaker.MakeThing(def));
            if (!GenPlace.TryPlaceThing(mini, p.Position, map, ThingPlaceMode.Near)) return;
            log.freezerGot = true;
            Find.LetterStack.ReceiveLetter("The café freezer", "When the shutters of the café went up at the drowned lido, the freezer was not behind the counter where it always was. It was out by the hatch, on the terrace, beside " + p.LabelShort + ", humming, with its lid frosted shut and a card propped on it in the café's round hand: FOR THE REGULARS.\n\nIt needs no plugging in. Nobody knows what it runs on. It keeps things cold all the same.", LetterDefOf.PositiveEvent, new LookTargets(mini));
        }

        // ---------------------------------------------------------------- today's special (round 1450)
        static readonly string[] Specials = { "BUBBLE WAFER", "SIXPENCE SUNDAE", "INK RIPPLE", "KNICKERBOCKER GLOOM" };
        static void Special(Map map)
        {
            var ours = new List<Pawn>();
            foreach (Pawn d in map.mapPawns.FreeColonistsSpawned) if (!d.Downed) ours.Add(d);
            if (ours.Count == 0) return;
            Pawn p = ours[Rand.Range(0, ours.Count)];
            int k = Rand.Range(0, Specials.Length);
            string what;
            if (k == 0)
            {
                HediffDef bd = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitBreath");
                Hediff b = bd == null ? null : p.health.hediffSet.GetFirstHediffOfDef(bd);
                if (b != null) p.health.RemoveHediff(b);
                PitThoughts.Give(p, "OS_PitThought_CafeSpecial", 0);
                MoteMaker.ThrowText(p.DrawPos, map, "*burp*", 3f);
                what = "It was a wafer blown up like a balloon, all air, good clean air from somewhere, and " + p.LabelShort + " breathed the whole thing in. Their lungs are full again.";
            }
            else if (k == 1)
            {
                Thing coin = ThingMaker.MakeThing(ThingDefOf.Silver);
                coin.stackCount = Rand.Range(5, 16);
                GenPlace.TryPlaceThing(coin, p.Position, map, ThingPlaceMode.Near);
                PitThoughts.Give(p, "OS_PitThought_CafeSpecial", 0);
                MoteMaker.ThrowText(p.DrawPos, map, "*clink*", 3f);
                what = "There was a coin at the bottom of the glass, as there always used to be, and " + p.LabelShort + " fished it out with the long spoon. It was " + coin.stackCount + " silver, somehow.";
            }
            else if (k == 2)
            {
                PitThoughts.Give(p, "OS_PitThought_CafeSpecial", 1);
                MoteMaker.ThrowText(p.DrawPos, map, "*bleh*", 3f);
                what = "It was vanilla with squid ink rippled through it, and very good, and " + p.LabelShort + "'s tongue and teeth went black as a boot and will stay that way all day.";
            }
            else
            {
                PitThoughts.Give(p, "OS_PitThought_CafeSpecial", 2);
                MoteMaker.ThrowText(p.DrawPos, map, "*...*", 3f);
                what = "It came in a tall glass, grey layer on grey layer, and tasted of rain on a promenade and a holiday that didn't go well. " + p.LabelShort + " ate it all anyway. It was the special.";
            }
            Messages.Message("Chalked on the menu board by the café hatch at the drowned lido, under the prices, in a round hand: TODAY'S SPECIAL, " + Specials[k] + ". " + p.LabelShort + " ordered it. " + what, new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- pulled out (round 1448)
        public const float PullAt = 0.4f, PullReach = 30f;
        static void Pulled(Map map, List<Thing> boards)
        {
            PitLog log = PitLog.Get;
            if (log == null || log.lidoPulled || Stale(map)) return;
            Pawn guard = GuardOn(map);
            if (guard == null) return;
            HediffDef drown = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitDrowning");
            if (drown == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                Hediff dr = p.health.hediffSet.GetFirstHediffOfDef(drown);
                if (dr == null || dr.Severity < PullAt) continue;
                IntVec3 to = IntVec3.Invalid;
                float best = PullReach * PullReach;
                for (int i = 0; i < boards.Count; i++)
                    foreach (IntVec3 c in PoolCells(boards[i].Position))
                    {
                        if (!InPool(c, map) || !c.Standable(map)) continue;
                        float d = (c - p.Position).LengthHorizontalSquared;
                        if (d <= best) { best = d; to = c; }
                    }
                if (!to.IsValid) continue;
                log.lidoPulled = true;
                p.health.RemoveHediff(dr);
                if (p.jobs != null) p.jobs.StopAll();
                p.Position = to;
                p.Notify_Teleported(true, false);
                PitThoughts.Give(p, "OS_PitThought_PulledOut");
                MoteMaker.ThrowText(guard.DrawPos, map, "*PHWEEE*", 4f);
                MoteMaker.ThrowText(p.DrawPos, map, "*cough cough*", 4f);
                Find.LetterStack.ReceiveLetter("Pulled out", p.LabelShort + " was going under, out of air, the black water coming in, when something took them by the scruff: big teeth, very gently. The lifeguard. The great capybara came down off the high chair at a run, which nobody had ever seen, and hauled " + p.LabelShort + " up and over the tiles and dropped them, coughing, into the pool of air, and stood over them dripping until they breathed. Then it went back up the ladder, slowly, and blew its whistle at nobody in particular.", LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        // ---------------------------------------------------------------- verrucas (round 1462)
        public const float VerrucaOdds = 0.15f;
        static void Feet(Map map, PitMapMemory mem)
        {
            HediffDef hd = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.poolFeet.Contains(p.thingIDNumber) || !InPool(p.Position, map)) continue;
                mem.poolFeet.Add(p.thingIDNumber);
                if (!Rand.Chance(VerrucaOdds)) continue;
                if (hd == null) hd = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitVerruca");
                if (hd == null || p.health.hediffSet.HasHediff(hd)) continue;
                BodyPartRecord foot = null;
                foreach (BodyPartRecord r in p.health.hediffSet.GetNotMissingParts())
                    if (r.def.defName == "Foot") { foot = r; break; }
                if (foot == null) continue;
                p.health.AddHediff(hd, foot);
                MoteMaker.ThrowText(p.DrawPos, map, "*ow*", 3f);
                Messages.Message(p.LabelShort + " has picked up a verruca off the tiles of the drowned lido, the way everybody did at the baths. It will not go away on its own. A chlorine goby might see to it.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // ---------------------------------------------------------------- lying out (round 1600)
        public const string PlaiceDef = "Fish_Pit_DeckchairCrab";
        public const float LoungeReach = 2.5f, LoungeRest = 0.2f;
        public const int LoungeLooks = 2, LoungeTicks = 900;

        static void Lounge(Map map, PitMapMemory mem)
        {
            if (!Open(map)) return;
            List<Pawn> plaice = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                int id = p.thingIDNumber;
                if (p.Downed || p.Drafted || mem.lounged.Contains(id)) continue;
                if (plaice == null) { plaice = Alive(map, PlaiceDef); if (plaice.Count == 0) return; }
                Pawn f = null;
                for (int i = 0; i < plaice.Count; i++) if (plaice[i].Position.InHorDistOf(p.Position, LoungeReach)) { f = plaice[i]; break; }
                if (f == null || InPool(p.Position, map)) { mem.loungeNear.Remove(id); continue; }
                if (p.pather != null && p.pather.MovingNow) continue;
                int n;
                mem.loungeNear.TryGetValue(id, out n);
                mem.loungeNear[id] = ++n;
                if (n < LoungeLooks) continue;
                mem.loungeNear.Remove(id);
                mem.lounged.Add(id);
                bool costume = InCostume(p);
                if (p.needs != null && p.needs.rest != null) p.needs.rest.CurLevel += LoungeRest;
                PitThoughts.Give(p, "OS_PitThought_LidoLounge", costume ? 1 : 0);
                try
                {
                    Job job = JobMaker.MakeJob(JobDefOf.LayDownAwake, p.Position);
                    job.expiryInterval = LoungeTicks;
                    p.jobs.StartJob(job, JobCondition.InterruptForced);
                }
                catch (Exception e) { try { Log.ErrorOnce("[Open Seas] PitLido.Lounge: " + e, 81237772); } catch { } }
                MoteMaker.ThrowText(f.DrawPos, map, "*flat out*", 4f);
                Messages.Message(p.LabelShort + " lay down on the white terrace of the drowned lido beside a deckchair plaice, which was lying there already, flat out, spotted red and cream like deckchair canvas, and did not shift up. The two of them lay out together for a while in a light that came down through the sea the colour of an August afternoon" + (costume ? ", " + p.LabelShort + " in a striped costume from the huts, which is the proper way to do it." : ", nobody saying anything, which is the proper way to do it."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- first in the pool (round 1445)
        static void FirstIn(Map map, PitMapMemory mem)
        {
            if (mem.firstIn || !Open(map)) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !InPool(p.Position, map)) continue;
                mem.firstIn = true;
                PitThoughts.Give(p, "OS_PitThought_FirstIn");
                MoteMaker.ThrowText(p.DrawPos, map, "*SPLASH*", 3.5f);
                Messages.Message(p.LabelShort + " was first in the pool at the drowned lido: the air in it still flat and clean as a sheet, not a ripple, and the humbugs not yet up. It's never better than first thing.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        // ---------------------------------------------------------------- closing time (round 743)
        static void Closing(Map map, List<Thing> boards)
        {
            for (int i = 0; i < boards.Count; i++) MoteMaker.ThrowText(boards[i].DrawPos, map, "*DING DING DING*", 4f);
            Thing board = boards[Rand.Range(0, boards.Count)];
            IntVec3 at = IntVec3.Invalid;
            foreach (IntVec3 c in PoolCells(board.Position))
                if (c.InBounds(map) && c.Standable(map)) at = c;
            FishPawn shark = null;
            ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(DrainDef);
            FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
            if (at.IsValid && info != null && info.kind != null)
            {
                Pawn pawn = PawnGenerator.GeneratePawn(info.kind, null);
                if (pawn != null)
                {
                    int grade = FishGrade.RollGrade();
                    FishGrade.Give(pawn, grade, FishGrade.RollLook(grade));
                    GenSpawn.Spawn(pawn, at, map, Rot4.Random);
                    shark = pawn as FishPawn;
                }
            }
            Messages.Message("Six o'clock at the drowned lido: a bell on a pole by the turnstiles rang, DING DING DING, closing time, everybody out, and the lifeguard is off duty." + (Stale(map) ? " The air in the pools went flat and stale with the bell; there's no breathing it now till eight." : "") + (shark != null ? " Down at the deep end of one of the pools of air, the drain cover lifted, and a drain snakehead slid out, gulping air." : ""), shark != null ? new LookTargets(shark) : new LookTargets(board), MessageTypeDefOf.ThreatSmall, false);
        }

        // ---------------------------------------------------------------- the wave machine (round 747)
        static bool InPool(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainDef t = c.GetTerrain(map);
            return t != null && t.defName == PoolFloor;
        }

        static void Waves(Map map, List<Thing> boards)
        {
            for (int i = 0; i < boards.Count; i++) MoteMaker.ThrowText(boards[i].DrawPos, map, "*WHOOP WHOOP*", 4f);
            var riders = new List<string>();
            int fish = 0;
            var all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            foreach (Pawn p in all)
            {
                if (p.Dead || p.Downed || !InPool(p.Position, map)) continue;
                IntVec3 to = p.Position;
                for (int k = 0; k < WaveShove; k++)
                {
                    IntVec3 next = to + IntVec3.East;
                    if (!InPool(next, map) || !next.Standable(map)) break;
                    to = next;
                }
                if (to == p.Position) continue;
                if (p.pather != null) p.pather.StopDead();
                p.Position = to;
                p.Notify_Teleported(false, false);
                FishPawn f = p as FishPawn;
                if (p.IsColonist)
                {
                    PitThoughts.Give(p, "OS_PitThought_WaveMachine");
                    MoteMaker.ThrowText(p.DrawPos, map, "*wheee*", 3f);
                    riders.Add(p.LabelShort);
                }
                else if (f != null)
                {
                    fish++;
                    if (f.Fish != null && f.Fish.defName == MulletDef) MoteMaker.ThrowText(p.DrawPos, map, "*surfs*", 3f);
                }
            }
            string msg = "Three o'clock at the drowned lido: a siren on the terrace whooped, WHOOP WHOOP, and the wave machine started, in pools with no water in them, and great slow swells of air came rolling down every pool, end to end.";
            if (riders.Count > 0) msg += " " + string.Join(", ", riders.ToArray()) + (riders.Count == 1 ? " was" : " were") + " in, and rode them, shrieking, to the far end.";
            if (fish > 0) msg += " " + (fish == 1 ? "A fish" : fish + " fish") + " went tumbling along with " + (riders.Count > 0 ? "them" : "it") + ".";
            Messages.Message(msg, new LookTargets(boards[0]), riders.Count > 0 ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the windbreak (round 1485)
        // From PitKeepsakes: a deckchair plaice leaves a deckchair now and then, and failing that, now and then a windbreak.
        public const string WindbreakDef = "OS_PitWindbreak";
        public const float WindbreakOdds = 0.3f;
        public const int WindbreakPanels = 3;
        public static void Plaice(List<Thing> made)
        {
            if (Rand.Chance(ChairOdds))
            {
                ThingDef dc = DefDatabase<ThingDef>.GetNamedSilentFail(ChairDef);
                if (dc != null) made.Add(MinifyUtility.MakeMinified(ThingMaker.MakeThing(dc)));
                return;
            }
            if (!Rand.Chance(WindbreakOdds)) return;
            ThingDef wb = DefDatabase<ThingDef>.GetNamedSilentFail(WindbreakDef);
            if (wb == null || !wb.Minifiable) return;
            for (int i = 0; i < WindbreakPanels; i++) made.Add(MinifyUtility.MakeMinified(ThingMaker.MakeThing(wb)));
        }

        // ---------------------------------------------------------------- lost property (round 748)
        public static void LostProperty(Pawn shark, List<Thing> made)
        {
            Thing rings = ThingMaker.MakeThing(ThingDefOf.Gold);
            rings.stackCount = RingGold;
            made.Add(rings);
            var can = new List<ThingDef>();
            for (int i = 0; i < LostThings.Length; i++)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(LostThings[i]);
                if (d != null) can.Add(d);
            }
            ThingDef lost = can.Count > 0 ? can.RandomElement() : null;
            if (lost != null)
            {
                Thing t = ThingMaker.MakeThing(lost, lost.MadeFromStuff ? GenStuff.DefaultStuffFor(lost) : null);
                made.Add(t);
            }
            Messages.Message("Opened up, the drain snakehead from the drowned lido held the lido's lost property: a hundred years of everything dropped in a pool and gone down the drain. Wedding rings" + (lost != null ? ", and " + Find.ActiveLanguageWorker.WithIndefiniteArticle(lost.label) + " somebody cried about once" : "") + ".", shark != null && shark.Spawned ? new LookTargets(shark) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        static Pawn GuardOn(Map map)
        {
            foreach (Pawn a in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = a as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == GuardDef) return f;
            }
            return null;
        }

        static bool NearPool(IntVec3 at, Map map)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(at, PoolEdge, true))
            {
                if (!c.InBounds(map)) continue;
                TerrainDef t = c.GetTerrain(map);
                if (t != null && t.defName == PoolFloor) return true;
            }
            return false;
        }
    }

    // A deckchair from the drowned lido (round 742): whoever sits in it has a little seaside.
    public class Building_PitDeckchair : Building
    {
        public const int SeafrontCount = 4;
        public const float SeafrontReach = 3.5f, FoldOdds = 0.01f;

        // the gala cup on show in the same room (round 1461)
        bool CupBy()
        {
            ThingDef cup = DefDatabase<ThingDef>.GetNamedSilentFail(PitLido.CupDef), gold = DefDatabase<ThingDef>.GetNamedSilentFail(PitLido.GoldCupDef);
            Room room = this.GetRoom();
            if (room == null || room.PsychologicallyOutdoors) return false;
            if (cup != null) foreach (Thing t in room.ContainedThings(cup)) return true;
            if (gold != null) foreach (Thing t in room.ContainedThings(gold)) return true;
            return false;
        }

        // four or more deckchairs together make a seafront (round 1444)
        bool Seafront()
        {
            List<Thing> all = Map.listerThings.ThingsOfDef(def);
            int n = 0;
            for (int i = 0; i < all.Count; i++) if (all[i].Spawned && all[i].Position.InHorDistOf(Position, SeafrontReach)) n++;
            return n >= SeafrontCount;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                Pawn p = Position.GetFirstPawn(Map);
                if (p == null || !p.IsColonist || !p.Awake() || p.pather == null || p.pather.Moving) return;
                if (Rand.Chance(FoldOdds))
                {
                    PitThoughts.Give(p, "OS_PitThought_DeckchairFolded");
                    if (p.needs != null && p.needs.joy != null) p.needs.joy.GainJoy(0.05f, JoyKindDefOf.Social);
                    if (p.jobs != null) p.jobs.StopAll();
                    MoteMaker.ThrowText(DrawPos, Map, "*CLACK*", 3.5f);
                    return;
                }
                if (CupBy())
                {
                    PitThoughts.Give(p, "OS_PitThought_DeckchairCup");
                    if (Rand.Chance(0.1f)) MoteMaker.ThrowText(DrawPos, Map, "*champions*", 2f);
                    return;
                }
                bool front = Seafront();
                PitThoughts.Give(p, front ? "OS_PitThought_Seafront" : "OS_PitThought_Deckchair");
                if (Rand.Chance(0.1f)) MoteMaker.ThrowText(DrawPos, Map, front ? "*sea air*" : "*aaah*", 2f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a deckchair: " + e, 81224127); }
        }
    }

    // A panel of the lido's striped windbreak (round 1485): whoever sits outdoors behind it is out of the wind.
    public class Building_PitWindbreak : Building
    {
        public const float Shelter = 2.5f, Windy = 1f;
        public const string CalmThought = "OS_PitThought_Windbreak", WindyThought = "OS_PitThought_OutOfWind";

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                Room room = this.GetRoom();
                if (room != null && !room.PsychologicallyOutdoors) return;
                bool windy = Map.windManager != null && Map.windManager.WindSpeed >= Windy;
                IReadOnlyList<Pawn> ours = Map.mapPawns.FreeColonistsSpawned;
                for (int i = 0; i < ours.Count; i++)
                {
                    Pawn p = ours[i];
                    if (!p.Position.InHorDistOf(Position, Shelter) || !p.Awake() || p.pather == null || p.pather.Moving || !Sitting(p)) continue;
                    Swap(p, windy ? CalmThought : WindyThought);
                    PitThoughts.Give(p, windy ? WindyThought : CalmThought);
                    if (Rand.Chance(0.08f)) MoteMaker.ThrowText(DrawPos, Map, windy ? "*flap flap*" : "*snug*", 2f);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a windbreak: " + e, 81237180); }
        }

        // the calm sit and the windy one are one or the other, not both
        static void Swap(Pawn p, string gone)
        {
            if (p.needs == null || p.needs.mood == null) return;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(gone);
            if (t != null) p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(t);
        }

        static bool Sitting(Pawn p)
        {
            List<Thing> here = p.Position.GetThingList(p.Map);
            for (int i = 0; i < here.Count; i++)
                if (here[i].def.building != null && here[i].def.building.isSittable) return true;
            return false;
        }
    }

    // the lifeguard's whistle blown at home: everybody out of the water (round 1447)
    public class CompUseEffect_PitLidoWhistle : CompUseEffect
    {
        public const int Search = 40;

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                Map map = usedBy.MapHeld;
                if (map == null) return;
                MoteMaker.ThrowText(usedBy.DrawPos, map, "*PHWEEEEEE*", 4f);
                var outs = new List<string>();
                foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                {
                    if (p.Downed || p.Drafted || p.jobs == null || !Wet(p.Position, map)) continue;
                    IntVec3 dry = Dry(p, map);
                    if (!dry.IsValid) continue;
                    Job job = JobMaker.MakeJob(JobDefOf.Goto, dry);
                    job.locomotionUrgency = LocomotionUrgency.Jog;
                    p.jobs.StartJob(job, JobCondition.InterruptForced);
                    outs.Add(p.LabelShort);
                }
                Messages.Message(usedBy.LabelShort + " blew the lifeguard's whistle, PHWEEEEEE, long and shrill, the way it used to go over the drowned lido at closing." + (outs.Count > 0 ? " " + string.Join(", ", outs.ToArray()) + (outs.Count == 1 ? " came" : " all came") + " straight out of the water without arguing." : " Nobody was in the water, but everybody looked round."), new LookTargets(usedBy), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lifeguard's whistle at home: " + e, 81237126); }
        }

        static bool Wet(IntVec3 c, Map map)
        {
            if (!c.InBounds(map)) return false;
            TerrainDef t = c.GetTerrain(map);
            return t != null && t.IsWater;
        }

        static IntVec3 Dry(Pawn p, Map map)
        {
            int n = GenRadial.NumCellsInRadius(Search);
            for (int i = 1; i < n; i++)
            {
                IntVec3 c = p.Position + GenRadial.RadialPattern[i];
                if (!c.InBounds(map) || Wet(c, map) || !c.Standable(map)) continue;
                if (!p.CanReach(c, PathEndMode.OnCell, Danger.Deadly)) continue;
                return c;
            }
            return IntVec3.Invalid;
        }
    }

    // the lido cafe's freezer at home: food in it keeps, the rot let through at a tenth (round 1451)
    public class CompProperties_PitFreezer : CompProperties
    {
        public CompProperties_PitFreezer() { compClass = typeof(CompPitFreezer); }
    }

    public class CompPitFreezer : ThingComp
    {
        public const float Melt = 0.1f;
        readonly Dictionary<int, float> last = new Dictionary<int, float>();

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned) return;
                var seen = new HashSet<int>();
                foreach (IntVec3 c in parent.OccupiedRect())
                {
                    List<Thing> here = c.GetThingList(parent.Map);
                    for (int i = 0; i < here.Count; i++)
                    {
                        CompRottable r = here[i].TryGetComp<CompRottable>();
                        if (r == null) continue;
                        int id = here[i].thingIDNumber;
                        seen.Add(id);
                        float was;
                        if (last.TryGetValue(id, out was) && r.RotProgress > was) r.RotProgress = was + (r.RotProgress - was) * Melt;
                        last[id] = r.RotProgress;
                    }
                }
                var gone = new List<int>();
                foreach (int id in last.Keys) if (!seen.Contains(id)) gone.Add(id);
                for (int i = 0; i < gone.Count; i++) last.Remove(gone[i]);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cafe freezer: " + e, 81237132); }
        }

        public override string CompInspectStringExtra()
        {
            return "Humming. Cold inside.";
        }
    }

    // the turnstile's coin box at home: a little silver now and then (round 1463)
    public class CompProperties_PitCoinBox : CompProperties
    {
        public CompProperties_PitCoinBox() { compClass = typeof(CompPitCoinBox); }
    }

    public class CompPitCoinBox : ThingComp
    {
        public const float CoinDays = 2f;
        static readonly IntRange CoinDrop = new IntRange(3, 9);
        int next = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref next, "osCoinNext", -1);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned) return;
                int now = Find.TickManager.TicksGame;
                if (next < 0) { next = now + (int)(CoinDays * GenDate.TicksPerDay); return; }
                if (now < next) return;
                next = now + (int)(CoinDays * GenDate.TicksPerDay);
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = CoinDrop.RandomInRange;
                GenPlace.TryPlaceThing(silver, parent.Position, parent.Map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(parent.DrawPos, parent.Map, "*clink*", 2.5f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the turnstile's coin box: " + e, 81237142); }
        }

        public override string CompInspectStringExtra()
        {
            return "Something rattles in it.";
        }
    }
}
