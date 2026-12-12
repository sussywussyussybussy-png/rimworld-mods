// THE DROWNED BATHHOUSE (round 640), a stratum below the unbottom. A bathhouse bigger than a town, its tiles green and
// white, its pools round and deep, and in them, by day, the water is hot: it steams, even down here. At night the pools
// go cold and the pipes knock. Every 250 ticks on a cesspit layer, from PitHunt:
//  - THE HOT POOLS. By day, a diver standing in or beside one of the pools (within a step) soaks: their wounds close a
//    little each look (every injury heals a little, scars aside), and they come out pink and easy (+5 for half a day).
//    The first time each dive, a message says so.
//  - COLD AT NIGHT. From dusk the pools are cold and do nothing; the scald barracuda, furious about it, hunts the place
//    (the night roster). A message the first night a diver stands at a cold pool.
//  - THE BATH MATRON (round 641, Order, Matron). While the bath matron (the rare visitor) is on the layer, alive and
//    up, she keeps order: nothing in the bathhouse turns on a diver (PitHunt.Watch stops, as for the pacemaker jelly),
//    and anything already hunting gives it up and behaves (a message the first time). And a diver who soaks in a hot
//    pool in her sight (within eight steps) is scrubbed, thoroughly, by a hippopotamus, which nobody forgets (+6 for three
//    days, in place of the plain hot bath).
//  - BATH SALTS (round 642, CompUseEffect_PitBathSalts, Washroom). The soapfish's lather, scraped off and dried, is bath
//    salts (OS_PitBathSalts: three from every soapfish butchered, PitKeepsakes; two from a loofah star's skin). A
//    colonist can take a long soak with a handful, anywhere at home (an hour): a good deal of recreation, a little rest,
//    and the bathhouse comes back to them (+4 for a day). And a jar of them in reach of a sushi bar and the washroom
//    smells of the drowned bathhouse: a little better review ("the washroom smelled of hot water and soap").
//  - THE TOWEL FLATWORM (round 643, Towel). While a diver soaks by day, a towel flatworm nearby (within twelve steps) comes over
//    and waits by the pool. When the diver climbs out (within an hour of soaking, and within three steps of a towel
//    flatworm), it wraps itself round them: any cold they had (hypothermia) is mostly gone, and they are wrapped in a warm
//    towel at the bottom of the sea (+3), once a soak.
//  - PULLING THE PLUG (round 644, Plug). At night, a diver who comes within a step of a plug sea squirt sitting in a cold
//    pool's plughole (the snail within two steps of the pool) pulls it out, and the pool drains, gurgling, into
//    somewhere, and shows what has fallen into it over the years: a little silver, a bathhouse token or two (gold), and,
//    one time in three, a ring somebody lost in the bath (Swallowed.RingName, the ring a sushi bar can give back to a
//    regular). Three pools a dive (PitMapMemory.drained).
//  - THE BOILER ROOM (round 645, Knocks, Furnace). The pipes that knock at night knock in a pattern. A diver who stands
//    at a cold pool listening (twelve looks in all, about an hour, PitMapMemory.knocks) learns it, and it leads them to
//    the bathhouse's boiler room: the furnace that heats the pools, still lit (OS_PitFeature_Furnace, spawned near them
//    once a dive, with a letter). By its fire a diver warms through (hypothermia going, and +3), and raw cesspit fish
//    left beside it (within two steps) bake: one fish a look turned into a simple meal, twelve a dive. A cooking fire at
//    the bottom of the sea.
//  - THE STOKER (round 646, Stoker). At three in the morning whoever keeps the furnace going comes: a huge old eel with a
//    head like a coal shovel, out of a pipe. If a diver is standing by the furnace then (within three steps), it looks at
//    them, puts the shovel in their hands, and goes back into the pipe, and they stoke till dawn: a good deal of
//    Construction learned, "stoked the bathhouse furnace" (+4), and for the next day the pools run hotter: they heal
//    twice as fast (PitMapMemory.hotUntil). Once a night (stokerNight).
//  - THE HOT SPRING (round 647, Building_PitHotSpring). Up top, the colony can build a hot spring on the cesspit's beach
//    (OS_PitHotSpring, 2x2, stone and six handfuls of bath salts, only on the beach's sand): it taps the same pipes. Anyone
//    standing in it (every rare tick) has their wounds close a little, their cold go, and feels it (+4, "a hot spring on
//    the beach"). While somebody down in the drowned bathhouse has stoked the furnace (hotUntil, on any layer) the spring
//    runs hot too, and heals twice as fast. And once a day, about midday, the pipes cough, and the spring burps up
//    something that went down a bathhouse drain: a few coins, a gold token, a handful of bath salts, and once in a while a
//    ring (a message, with the spring in it).
//  - THE MATRON COMES UP (round 648, Building_PitHotSpring.Matron). The bath matron remembers everyone she has scrubbed
//    (PitLog.scrubbed). Once one of them is home, she comes up the pipes: once a day, when one of them sits in the beach
//    spring, her grey whiskered head comes up through the crack in the bottom, and she scrubs them, thoroughly, there and
//    then (+6 for three days, in place of the plain spring). And she cannot abide the state of the
//    place: she tidies up every bit of filth within four steps of the spring before she goes back down, harrumphing.
//    The first time, a letter.
//  - BATHHOUSE TOKENS (round 649, PitBath.Token, CompUseEffect_PitBathToken). The gold that comes out of the drains (a
//    pulled plug, the spring's burp) is the bathhouse's own entry tokens (OS_PitBathToken: gold with a brass rim, a pool
//    on one side and the matron's face on the other; they sell). A colonist can drop one down the crack in a beach hot
//    spring, the old way of paying: the pipes knock their thanks, the spring runs hot for a day (PitLog.springHotUntil,
//    as if the furnace below had been stoked), and its next burp is generous (springTipped: more coins, a token back
//    for certain, salts for certain, and a much better chance of a ring).
//  - THE LOOFAH STAR'S SCRUB (round 1585, Loofahs). By day a loofah star comes over to a diver who keeps still and,
//    after a few looks, scrubs them all over, once a dive each: +3, it counts as a bath, and it scrubs off a verruca
//    from the drowned lido's tiles, which no doctor can touch.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitBath
    {
        public const string Key = "Bath", Pool = "OS_PitFeature_HotPool";
        public const float Heal = 0.12f, Reach = 2.4f;     // the pools are basins three cells across (11 Dec)

        public const string MatronDef = "Fish_Pit_BathMatron";     // a hippopotamus since redesign 5 (a seal before)

        // the bath matron, alive and up on the bathhouse, or null
        public static FishPawn Matron(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (map == null || cd == null || cd.layer != map || cd.biome != Key) return null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Fish != null && f.Fish.defName == MatronDef) return f;
            }
            return null;
        }

        // for PitHunt.Watch: nothing hunts while she is here
        public static bool Order(Map map) { return Matron(map) != null || Favoured(map); }

        // THE MATRON'S FAVOUR (round 1360): a diver who comes up to the bath matron (within 3) with a bathhouse token in
        // their pocket tips her one, once a dive, the old way. She takes it in her whiskers and harrumphs, and for a day her
        // order holds in the bathhouse even when she is not in it: nothing hunts there (PitMapMemory.favourUntil). The
        // diver is "in the matron's favour" (+3).
        public const int FavourTicks = 60000;

        public static bool Favoured(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (map == null || cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && Find.TickManager.TicksGame < mem.favourUntil;
        }

        static void Tip(Map map, FishPawn matron, PitMapMemory mem)
        {
            if (Find.TickManager.TicksGame < mem.favourUntil) return;
            ThingDef token = DefDatabase<ThingDef>.GetNamedSilentFail(TokenDef);
            if (token == null) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || p.inventory == null || !p.Position.InHorDistOf(matron.Position, 3f)) continue;
                Thing t = null;
                foreach (Thing x in p.inventory.innerContainer) if (x.def == token) { t = x; break; }
                if (t == null) continue;
                t.SplitOff(1).Destroy(DestroyMode.Vanish);
                mem.favourUntil = Find.TickManager.TicksGame + FavourTicks;
                MoteMaker.ThrowText(matron.DrawPos, map, "*harrumph*", 3.5f);
                PitThoughts.Give(p, "OS_PitThought_MatronFavour");
                Messages.Message(p.LabelShort + " has tipped the bath matron a gold token, the old way, and she has taken it in her whiskers, and looked at it, and at them, and harrumphed. For a day the bathhouse keeps her order even when she is not in it: nothing will hunt here.", new LookTargets(matron), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            FishPawn matron = Matron(map);
            if (matron != null)
            {
                try { Tip(map, matron, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] tipping the matron: " + e, 81224559); }
            }
            if (matron != null || Find.TickManager.TicksGame < mem.favourUntil) Behave(map, matron, mem);
            try { Pedlar(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the token pedlar: " + e, 81237064); }
            try { Furnace(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bathhouse furnace: " + e, 81224038); }
            try { Loofahs(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the loofah stars: " + e, 81237700); }
            ThingDef poolDef = DefDatabase<ThingDef>.GetNamedSilentFail(Pool);
            if (poolDef == null) return;
            List<Thing> pools = map.listerThings.ThingsOfDef(poolDef);
            bool night = PitBiomes.NightNow();
            Thing priv = PrivatePool(pools);
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                Thing pool = null;
                for (int i = 0; i < pools.Count; i++) if (pools[i].Position.InHorDistOf(p.Position, Reach)) { pool = pools[i]; break; }
                if (pool == null)
                {
                    try { Towel(p, map); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the towel flatworm: " + e, 81224035); }
                    continue;
                }
                try { Bobbing(p, pool, map, mem); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] a bottle down the spring: " + e, 81237086); }
                if (night)
                {
                    try { Plug(p, pool, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] pulling the plug: " + e, 81224036); }
                    try { Knocks(p, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the knocking pipes: " + e, 81224037); }
                    if (!mem.toldColdBath)
                    {
                        mem.toldColdBath = true;
                        Messages.Message("The pool by " + p.LabelShort + " has gone cold with the dark, and the pipes are knocking. The hot water comes by day. Something in the bathhouse is very angry about it.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                    }
                    continue;
                }
                bool privately = false;
                if (pool == priv)
                {
                    bool open = false;
                    try { open = Private(p, pool, map, mem); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the private pool: " + e, 81224557); }
                    if (!open) continue;       // roped off
                    privately = true;
                    Soak(p);                   // the private pool's water is the best in the house
                }
                Soak(p);
                soaked[p.thingIDNumber] = Find.TickManager.TicksGame;
                Bathed(p);
                try { Fetch(p, map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the towel flatworm: " + e, 81224035); }
                if (matron != null && matron.Position.InHorDistOf(p.Position, 8f) && GenSight.LineOfSight(matron.Position, p.Position, map))
                {
                    PitThoughts.Give(p, "OS_PitThought_Scrubbed");
                    PitLog log = PitLog.Get;
                    if (log != null && !log.scrubbed.Contains(p.thingIDNumber)) log.scrubbed.Add(p.thingIDNumber);     // she remembers them (round 648)
                }
                else PitThoughts.Give(p, privately ? "OS_PitThought_PrivatePool" : "OS_PitThought_HotBath");
                if (!mem.toldBath)
                {
                    mem.toldBath = true;
                    Messages.Message(p.LabelShort + " has found the water in the bathhouse's pool hot, really hot, steaming even at this depth, and is soaking in it. Wounds close faster in it, and it is the best they have felt in a long time.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
            }
        }

        // THE PRIVATE POOL (round 1358): one pool in the bathhouse (the first, when there are two or more) is roped off
        // with a red velvet rope, and beside it a little brass slot, the old price on an enamel plate: PrivateFee tokens. A
        // diver with that many bathhouse tokens in their pockets who comes to it by day pays them in, one by one, clink, and
        // the rope comes down for the rest of the dive (PitMapMemory.privateOpen). Its water heals twice as fast as the
        // others and soaking in it is "the private pool" (+6) instead of the plain hot bath. Until it is paid, nobody soaks.
        public const int PrivateFee = 5;

        // THE TOKEN PEDLAR (round 1379). Once a dive, now and then, a diver carrying the bathhouse's gold tokens is
        // stopped by a pedlar from further down: an old hermit crab with a whole shop on its back instead of a shell,
        // drawers and hooks and a striped awning, that takes nothing but bathhouse tokens. Bath salts (two tokens),
        // a cake of the matron's own soap (three), or a rummage in the bottom drawer for something somebody lost (four).
        // One purchase each time it comes; it is gone once the diver has chosen.
        public const float PedlarChance = 0.03f;

        static int Tokens(Pawn p, ThingDef token)
        {
            int have = 0;
            if (token != null && p.inventory != null)
                foreach (Thing t in p.inventory.innerContainer) if (t.def == token) have += t.stackCount;
            return have;
        }

        static void Pay(Pawn p, ThingDef token, int owed)
        {
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = inv.Count - 1; i >= 0 && owed > 0; i--)
            {
                if (inv[i].def != token) continue;
                int n = Math.Min(owed, inv[i].stackCount);
                inv[i].SplitOff(n).Destroy(DestroyMode.Vanish);
                owed -= n;
            }
        }

        static void Pedlar(Map map, PitMapMemory mem)
        {
            if (mem.pedlarCame || !Rand.Chance(PedlarChance)) return;
            ThingDef token = DefDatabase<ThingDef>.GetNamedSilentFail(TokenDef);
            if (token == null) return;
            Pawn diver = null;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
                if (!p.Downed && !p.InMentalState && Tokens(p, token) >= 2) { diver = p; break; }
            if (diver == null) return;
            mem.pedlarCame = true;
            int have = Tokens(diver, token);
            MoteMaker.ThrowText(diver.DrawPos, map, "*a little bell rings*", 3.5f);
            DiaNode root = new DiaNode("Something has come clicking up the bathhouse steps behind " + diver.LabelShort + ": an old hermit crab the size of a wheelbarrow, that has given up shells and wears a shop instead, a tall cabinet of little drawers with a striped awning gone grey, hooks all round it hung with sponges and brushes and loofahs, and a small brass bell on top.\n\nIt has heard the tokens. It will take nothing else: not silver, not fish, not a smile. " + diver.LabelShort + " has " + have + ".");
            AddWare(root, diver, token, have, 2, "Bath salts, a paper twist of them (2 tokens)", SaltsDef, 3, "It opens a drawer low down, all its legs busy, and hands up a paper twist of bath salts, warm and smelling of the hot pools.");
            AddWare(root, diver, token, have, 3, "A cake of the matron's own soap (3 tokens)", SoapDef, 1, "It looks both ways before it opens the drawer, and passes it over quickly: a pale cake of the matron's own soap, stamped with her initial. Nobody is to know where it came from.");
            AddWare(root, diver, token, have, 4, "A rummage in the bottom drawer (4 tokens)", null, 1, "The bottom drawer is the size of the crab, and full of things the bathhouse's drains brought up over the years. It feels about in it with one long claw for a while, and brings out ");
            DiaOption no = new DiaOption("Nothing today");
            no.link = new DiaNode("It waits a little, in case, then rings its bell once, offended, and goes clicking back down the steps into the dark.");
            no.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(no);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The token pedlar"));
        }

        static void AddWare(DiaNode root, Pawn diver, ThingDef token, int have, int price, string label, string def, int count, string after)
        {
            DiaOption o = new DiaOption(label);
            if (have < price) { o.Disable("not enough tokens"); root.options.Add(o); return; }
            Thing made = null;
            if (def != null)
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
                if (d == null) return;
                made = ThingMaker.MakeThing(d);
                made.stackCount = Math.Min(count, d.stackLimit);
            }
            else made = PitLost.Gift();
            if (made == null) return;
            o.action = delegate
            {
                try
                {
                    if (!diver.Spawned) return;
                    Pay(diver, token, price);
                    if (diver.inventory == null || !diver.inventory.innerContainer.TryAdd(made)) GenPlace.TryPlaceThing(made, diver.Position, diver.Map, ThingPlaceMode.Near);
                    MoteMaker.ThrowText(diver.DrawPos, diver.Map, "*clink*", 3f);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] buying from the token pedlar: " + e, 81237065); }
            };
            o.link = new DiaNode(def == null ? after + made.LabelNoCount + ", a little damp, which it seems to think is a bargain." : after);
            o.link.options.Add(DiaOption.DefaultOK);
            root.options.Add(o);
        }

        static Thing PrivatePool(List<Thing> pools)
        {
            if (pools.Count < 2) return null;
            Thing first = pools[0];
            for (int i = 1; i < pools.Count; i++) if (pools[i].thingIDNumber < first.thingIDNumber) first = pools[i];
            return first;
        }

        static bool Private(Pawn p, Thing pool, Map map, PitMapMemory mem)
        {
            if (mem.privateOpen) return true;
            ThingDef token = DefDatabase<ThingDef>.GetNamedSilentFail(TokenDef);
            int have = 0;
            if (token != null && p.inventory != null)
                foreach (Thing t in p.inventory.innerContainer) if (t.def == token) have += t.stackCount;
            if (token == null || have < PrivateFee)
            {
                if (!mem.toldPrivate)
                {
                    mem.toldPrivate = true;
                    Messages.Message("One pool in the drowned bathhouse is roped off, a red velvet rope gone black with the wet, and beside it there is a little brass slot and an enamel plate: PRIVATE POOL, " + PrivateFee + " TOKENS. " + p.LabelShort + " has " + (have == 0 ? "none" : have.ToString()) + ". The bathhouse's gold tokens come up out of the drains.", new LookTargets(pool), MessageTypeDefOf.NeutralEvent, false);
                }
                return false;
            }
            int owed = PrivateFee;
            ThingOwner<Thing> inv = p.inventory.innerContainer;
            for (int i = inv.Count - 1; i >= 0 && owed > 0; i--)
            {
                if (inv[i].def != token) continue;
                int n = Math.Min(owed, inv[i].stackCount);
                inv[i].SplitOff(n).Destroy(DestroyMode.Vanish);
                owed -= n;
            }
            mem.privateOpen = true;
            MoteMaker.ThrowText(pool.DrawPos, map, "*clink clink clink clink clink*", 3.5f);
            FleckMaker.WaterSplash(pool.DrawPos, map, 2f, 4f);
            Messages.Message(p.LabelShort + " has paid " + PrivateFee + " gold tokens into the little brass slot by the roped-off pool, one by one, clink, and the velvet rope has dropped by itself into the water. The private pool: deeper, hotter, the tiles gold and green, and the water in it the best in the house.", new LookTargets(pool), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }

        // A BOTTLE DOWN THE SPRING (round 1407). At home, a bottle of drink set down beside the hot spring can be poured
        // down its crack (Building_PitHotSpring's gizmo; PitLog.springBottles keeps what went down, up to MaxBottles).
        // On the next bathhouse dive, the first diver to reach a pool sees them come bobbing up out of the pipes, still
        // cold, and they lie at the pool's edge for whoever wants them (once a dive, mem.bottleBobbed).
        public const int MaxBottles = 6;

        public static bool IsBottle(Thing t)
        {
            return t != null && t.def.ingestible != null && t.def.IsDrug && ((t.def.ingestible.foodType & FoodTypeFlags.Liquor) != 0 || t.def.defName == "Beer");
        }

        static void Bobbing(Pawn p, Thing pool, Map map, PitMapMemory mem)
        {
            PitLog log = PitLog.Get;
            if (mem.bottleBobbed || log == null || log.springBottles.Count == 0) return;
            mem.bottleBobbed = true;
            var names = new List<string>();
            foreach (string n in log.springBottles)
            {
                ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(n);
                if (def == null) continue;
                Thing t = ThingMaker.MakeThing(def);
                GenPlace.TryPlaceThing(t, pool.Position, map, ThingPlaceMode.Near);
                names.Add(t.LabelNoCount);
            }
            log.springBottles.Clear();
            if (names.Count == 0) return;
            MoteMaker.ThrowText(pool.DrawPos, map, "*bloop*", 3f);
            Messages.Message("Something has come bobbing up out of the pipes into the pool beside " + p.LabelShort + ", neck first: " + GenText.ToCommaList(names, true) + ", poured down the hot spring at home and come all this way, and still cold. Somebody up there was thinking of the next diver.", new LookTargets(pool), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string SaltsDef = "OS_PitBathSalts";
        public const string TokenDef = "OS_PitBathToken";

        // bathhouse tokens, or plain gold if the def is missing (round 649)
        public static Thing Token(int n)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(TokenDef) ?? ThingDefOf.Gold;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = Math.Max(1, n);
            return t;
        }

        // bath salts in reach of a sushi bar: the washroom (round 642)
        public static float Washroom(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(SaltsDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
                if (all[i].Spawned && all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius))
                {
                    why += ", and the washroom smelled of hot water and soap";
                    return 0.15f;
                }
            return 0f;
        }

        public const string SoapDef = "OS_PitMatronSoap";

        // a hot bath had, anywhere (round 1328: the matron keeps count)
        public static void Bathed(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || p == null || !p.IsColonist) return;
            log.bathedLast[p.thingIDNumber] = Find.TickManager.TicksGame;
        }

        public const string TowelDef = "Fish_Pit_TowelRay";
        static readonly Dictionary<int, int> soaked = new Dictionary<int, int>();       // diver -> tick last soaked (not saved)

        static FishPawn TowelNear(Pawn p, Map map, float within)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn best = null;
            float bd = within * within;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != TowelDef) continue;
                float dist = (f.Position - p.Position).LengthHorizontalSquared;
                if (dist <= bd) { bd = dist; best = f; }
            }
            return best;
        }

        // A TOWEL RAY BROUGHT HOME (round 1325): a tame towel ray at the sushi bar (alive, the colony's own, within the
        // bar's reach) or one in a tank by it. Every diner gets a warm towel before the meal: "a warm towel" over them,
        // +2 for a few hours, and +0.15 star in the review. The live one goes over to the diner first.
        public const string TowelBarThought = "OS_PitThought_TowelAtTheBar";
        public static float TowelAtBar(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null) return 0f;
            Map map = bar.Map;
            FishPawn ray = null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.InMentalState || f.Fish == null || f.Fish.defName != TowelDef) continue;
                if (f.Faction != Faction.OfPlayer || !f.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                ray = f; break;
            }
            bool inTank = false;
            if (ray == null)
            {
                List<ThingDef> kinds = BarProgress.TankFish(bar);
                for (int i = 0; i < kinds.Count; i++) if (kinds[i] != null && kinds[i].defName == TowelDef) { inTank = true; break; }
            }
            if (ray == null && !inTank) return 0f;
            if (ray != null && (ray.CurJob == null || ray.CurJob.def != JobDefOf.Goto) && diner.Spawned && diner.Map == map && !ray.Position.InHorDistOf(diner.Position, 2f))
            {
                IntVec3 to;
                if (CellFinder.TryFindRandomReachableNearbyCell(diner.Position, map, 1.9f, TraverseParms.For(ray), c => c.Standable(map), null, out to))
                    ray.jobs.TryTakeOrderedJob(JobMaker.MakeJob(JobDefOf.Goto, to), JobTag.Misc);
            }
            if (diner.Spawned) MoteMaker.ThrowText(diner.DrawPos, diner.Map, "a warm towel", new UnityEngine.Color(0.95f, 0.92f, 0.85f));
            PitThoughts.Give(diner, TowelBarThought);
            why += ray != null ? ", and the towel ray brought a warm towel first" : ", with a warm towel from the ray in the tank";
            return 0.15f;
        }

        // a soaking diver: a towel flatworm comes over and waits
        static void Fetch(Pawn p, Map map)
        {
            FishPawn ray = TowelNear(p, map, 12f);
            if (ray == null || ray.Position.InHorDistOf(p.Position, 3f) || (ray.CurJob != null && ray.CurJob.def == JobDefOf.Goto)) return;
            IntVec3 to;
            if (!CellFinder.TryFindRandomReachableNearbyCell(p.Position, map, 2, TraverseParms.For(ray), c => c.Standable(map) && c != p.Position, null, out to)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Walk;
            ray.jobs.StartJob(job, JobCondition.InterruptForced);
        }

        // out of the pool: the towel flatworm wraps itself round them
        static void Towel(Pawn p, Map map)
        {
            int at;
            if (!soaked.TryGetValue(p.thingIDNumber, out at)) return;
            if (Find.TickManager.TicksGame - at > 2500) { soaked.Remove(p.thingIDNumber); return; }
            FishPawn ray = TowelNear(p, map, 3f);
            if (ray == null) return;
            soaked.Remove(p.thingIDNumber);
            Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
            if (cold != null) { cold.Severity -= 0.3f; if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold); }
            PitThoughts.Give(p, "OS_PitThought_Towelled");
            MoteMaker.ThrowText(p.DrawPos, map, "wrapped up", 3f);
        }

        public const string FurnaceDef = "OS_PitFeature_Furnace";
        public const int Listen = 12, Bakes = 12;

        // a diver at a cold pool listens to the pipes knocking (round 645)
        static void Knocks(Pawn p, Map map, PitMapMemory mem)
        {
            if (mem.knocks >= Listen) return;
            mem.knocks++;
            if (mem.knocks < Listen) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FurnaceDef);
            IntVec3 at;
            if (def == null || !CellFinder.TryFindRandomCellNear(p.Position, map, 8, c => c.Standable(map) && c.GetFirstBuilding(map) == null && !c.InHorDistOf(p.Position, 3f), out at)) return;
            Thing f = GenSpawn.Spawn(ThingMaker.MakeThing(def), at, map, Rot4.North);
            Find.LetterStack.ReceiveLetter("The boiler room",
                p.LabelShort + " has stood by the cold pools long enough to hear it: the pipes do not knock anyhow. They knock in a pattern, three and two and one, over and over, and the pattern goes somewhere. " + p.LabelShort + " followed it along the pipes, through a door in the tiles nobody had noticed, down three steps, and found the boiler room.\n\n"
                + "The furnace that heats the bathhouse's pools is still lit. Its door glows. It is warm, really warm, and anything cold near it is less cold. Raw fish from the cesspit left beside it bake through.",
                LetterDefOf.PositiveEvent, new LookTargets(f));
        }

        // by the furnace: warmth, and raw cesspit fish baked (round 645)
        static void Furnace(Map map, PitMapMemory mem)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FurnaceDef);
            if (def == null) return;
            List<Thing> furnaces = map.listerThings.ThingsOfDef(def);
            if (furnaces.Count == 0) return;
            Thing fur = furnaces[0];
            try { Stoker(map, fur, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stoker: " + e, 81224039); }
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (!p.Position.InHorDistOf(fur.Position, 3f)) continue;
                Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                if (cold != null) { cold.Severity -= 0.05f; if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold); }
                PitThoughts.Give(p, "OS_PitThought_Furnace");
                if (!mem.basketLooked)
                {
                    mem.basketLooked = true;
                    try { PitLaunderette.LostAndFound(p, fur, map); }      // the lost-and-found basket by the boiler room door (round 1359)
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the bathhouse lost-and-found: " + e, 81224558); }
                }
            }
            if (mem.baked >= Bakes) return;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(fur.Position, 2f, true))
            {
                if (!c.InBounds(map)) continue;
                List<Thing> here = c.GetThingList(map);
                for (int i = 0; i < here.Count; i++)
                {
                    Thing t = here[i];
                    if (t.def.category != ThingCategory.Item || !CesspitFish.IsPitFish(t.def)) continue;
                    Thing one = t.stackCount > 1 ? t.SplitOff(1) : t;
                    one.Destroy(DestroyMode.Vanish);
                    Thing meal = ThingMaker.MakeThing(ThingDefOf.MealSimple);
                    GenPlace.TryPlaceThing(meal, fur.Position, map, ThingPlaceMode.Near);
                    mem.baked++;
                    MoteMaker.ThrowText(fur.DrawPos, map, "baked", 2f);
                    return;
                }
            }
        }

        // three in the morning: the stoker hands the shovel to a diver at the furnace (round 646)
        static void Stoker(Map map, Thing fur, PitMapMemory mem)
        {
            if (GenLocalDate.HourOfDay(PitBiomes.Clock() ?? map) != 3 || mem.stokerNight == GenDate.DaysPassed) return;
            Pawn p = null;
            foreach (Pawn x in map.mapPawns.FreeColonistsSpawned)
                if (!x.Downed && x.Awake() && x.Position.InHorDistOf(fur.Position, 3f)) { p = x; break; }
            if (p == null) return;
            mem.stokerNight = GenDate.DaysPassed;
            mem.hotUntil = Find.TickManager.TicksGame + 60000;
            if (p.skills != null) { SkillRecord sk = p.skills.GetSkill(SkillDefOf.Construction); if (sk != null && !sk.TotallyDisabled) sk.Learn(3000f); }
            PitThoughts.Give(p, "OS_PitThought_Stoked");
            FleckMaker.ThrowLightningGlow(fur.DrawPos, map, 1.5f);
            Find.LetterStack.ReceiveLetter("The stoker",
                "At three in the morning something came out of the biggest pipe in the boiler room: an eel, huge and old and black with soot, with a head like a coal shovel. It looked at " + p.LabelShort + " for a long moment, standing there by its furnace. Then it put the shovel in their hands, which was its head, somehow, and also was not, and went back into the pipe.\n\n"
                + p.LabelShort + " has stoked the furnace till dawn. Their arms ache, they know a great deal more about fires and flues than they did, and tomorrow the bathhouse's pools will run hotter than they have in years: they will heal twice as fast.",
                LetterDefOf.PositiveEvent, new LookTargets(fur));
        }

        public const string PlugDef = "Fish_Pit_PlugSnail";

        // at night: a plug sea squirt in a cold pool's plughole, pulled out (round 644)
        static void Plug(Pawn p, Thing pool, Map map, PitMapMemory mem)
        {
            if (mem.drained.Count >= 3 || mem.drained.Contains(pool.thingIDNumber)) return;
            FishPawn snail = null;
            foreach (Pawn x in map.mapPawns.AllPawnsSpawned)
            {
                FishPawn f = x as FishPawn;
                if (f != null && !f.Dead && f.Fish != null && f.Fish.defName == PlugDef && f.Position.InHorDistOf(pool.Position, 2f) && f.Position.InHorDistOf(p.Position, 1.9f)) { snail = f; break; }
            }
            if (snail == null) return;
            mem.drained.Add(pool.thingIDNumber);
            var found = new List<string>();
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = Rand.RangeInclusive(15, 45);
            if (GenPlace.TryPlaceThing(silver, pool.Position, map, ThingPlaceMode.Near)) found.Add(silver.LabelNoCount + " in coins");
            Thing gold = Token(Rand.RangeInclusive(1, 3));
            if (GenPlace.TryPlaceThing(gold, pool.Position, map, ThingPlaceMode.Near)) found.Add(gold.stackCount == 1 ? "a gold bathhouse token" : gold.stackCount + " gold bathhouse tokens");
            ThingDef ringDef = DefDatabase<ThingDef>.GetNamedSilentFail(Swallowed.RingName);
            if (ringDef != null && Rand.Chance(0.33f))
            {
                Thing ring = ThingMaker.MakeThing(ringDef);
                if (GenPlace.TryPlaceThing(ring, pool.Position, map, ThingPlaceMode.Near)) found.Add("a ring somebody lost in the bath, a long time ago");
            }
            FleckMaker.WaterSplash(pool.DrawPos, map, 2.5f, 4f);
            MoteMaker.ThrowText(pool.DrawPos, map, "glug", 3f);
            Messages.Message(p.LabelShort + " has pulled a plug sea squirt out of a cold pool's plughole, and the pool has drained, gurgling, into somewhere far below. On the tiles at the bottom: " + string.Join(", ", found.ToArray()) + ".", new LookTargets(pool), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE LOOFAH STAR'S SCRUB (round 1585, Loofahs). By day a loofah star (Fish_Pit_LoofahCrab) comes over to a diver
        // who has stood still in one place a look (within LoofahCall) and settles at their feet, and once they have kept
        // still StillLooks looks with one within LoofahReach, it scrubs them all over, once a dive each (mem.loofahed):
        // "scrubbed by a loofah star" (OS_PitThought_LoofahScrubbed, +3), and it counts as a bath for the matron's count.
        // It has no patience with a verruca: one picked up off the drowned lido's tiles (OS_PitVerruca, which no doctor
        // can touch) is scrubbed clean away, the second cure after the chlorine goby's.
        public const string LoofahDef = "Fish_Pit_LoofahCrab", VerrucaDef = "OS_PitVerruca";
        public const float LoofahCall = 10f, LoofahReach = 1.9f;
        public const int StillLooks = 3;
        static readonly Dictionary<int, IntVec3> stillAt = new Dictionary<int, IntVec3>();     // diver -> where they stood last look (not saved)
        static readonly Dictionary<int, int> stillFor = new Dictionary<int, int>();            // diver -> looks stood there

        static void Loofahs(Map map, PitMapMemory mem)
        {
            if (PitBiomes.NightNow()) return;
            List<Pawn> stars = PitLido.Alive(map, LoofahDef);
            if (stars.Count == 0) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                int id = p.thingIDNumber;
                if (p.Downed || mem.loofahed.Contains(id)) continue;
                IntVec3 was;
                int looks = stillAt.TryGetValue(id, out was) && was == p.Position && stillFor.ContainsKey(id) ? stillFor[id] + 1 : 0;
                stillAt[id] = p.Position;
                stillFor[id] = looks;
                if (looks == 0) continue;
                Pawn star = null, near = null;
                float bd = LoofahCall * LoofahCall;
                for (int i = 0; i < stars.Count; i++)
                {
                    Pawn f = stars[i];
                    if (f.InMentalState) continue;
                    float dd = (f.Position - p.Position).LengthHorizontalSquared;
                    if (dd <= LoofahReach * LoofahReach) { star = f; break; }
                    if (dd <= bd) { bd = dd; near = f; }
                }
                if (star == null)
                {
                    // it comes gliding over to settle at their feet
                    if (near == null || (near.CurJob != null && near.CurJob.def == JobDefOf.Goto)) continue;
                    IntVec3 to;
                    if (!CellFinder.TryFindRandomReachableNearbyCell(p.Position, map, 1.5f, TraverseParms.For(near), c => c.Standable(map) && c != p.Position, null, out to)) continue;
                    Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
                    job.locomotionUrgency = LocomotionUrgency.Walk;
                    near.jobs.StartJob(job, JobCondition.InterruptForced);
                    continue;
                }
                if (looks < StillLooks) { MoteMaker.ThrowText(star.DrawPos, map, "*scrub*", 2.5f); continue; }
                mem.loofahed.Add(id);
                bool verruca = false;
                HediffDef vd = DefDatabase<HediffDef>.GetNamedSilentFail(VerrucaDef);
                if (vd != null && p.health != null)
                {
                    Hediff h;
                    while ((h = p.health.hediffSet.GetFirstHediffOfDef(vd)) != null) { p.health.RemoveHediff(h); verruca = true; }
                }
                Bathed(p);
                PitThoughts.Give(p, "OS_PitThought_LoofahScrubbed");
                MoteMaker.ThrowText(p.DrawPos, map, "*scrub, scrub, scrub*", 3.5f);
                Messages.Message(p.LabelShort + " has stood still long enough on the drowned bathhouse's tiles for a loofah star to glide over and start on them: behind the ears, the backs of the knees, between the toes, slowly and very thoroughly, the way somebody's grandmother used to." + (verruca ? " It found the verruca from the lido's tiles, and stayed on it, and went at it, and when it had finished the verruca was gone." : " They come up pink and new."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // anything hunting gives it up while she is here
        static void Behave(Map map, FishPawn matron, PitMapMemory mem)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f == matron || f.Dead || !f.Spawned) continue;
                if (f.MentalStateDef != MentalStateDefOf.Manhunter && f.MentalStateDef != MentalStateDefOf.ManhunterPermanent) continue;
                f.mindState.mentalStateHandler.CurState.RecoverFromState();
                n++;
            }
            if (n > 0 && matron != null && !mem.toldMatron)
            {
                mem.toldMatron = true;
                Messages.Message("The bath matron has heaved herself into the bathhouse, and looked round, slowly, with her whiskers forward, and everything that was hunting has stopped, and gone quiet, and is behaving. Nothing hunts in her bathhouse while she is in it.", new LookTargets(matron), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // stoked: the pools run hotter for a day (round 646)
        static bool Hot(Map map)
        {
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && Find.TickManager.TicksGame < mem.hotUntil;
        }

        // every open injury heals a little
        static void Soak(Pawn p)
        {
            if (p.health == null || p.health.hediffSet == null) return;
            var hurt = new List<Hediff_Injury>();
            p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
            for (int i = 0; i < hurt.Count; i++)
                if (!hurt[i].IsPermanent() && hurt[i].Severity > 0f) hurt[i].Heal(Hot(p.Map) ? Heal * 2f : Heal);
        }
    }

    // a handful of bath salts in a long soak (round 642)
    public class CompUseEffect_PitBathSalts : CompUseEffect
    {
        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (p.MapHeld == null || !p.MapHeld.IsPlayerHome) return "Only at home, where there is a bath to be had.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null || usedBy.needs == null) return;
            if (usedBy.needs.joy != null) usedBy.needs.joy.GainJoy(0.4f, JoyKindDefOf.Meditative);
            if (usedBy.needs.rest != null) usedBy.needs.rest.CurLevel = Math.Min(1f, usedBy.needs.rest.CurLevel + 0.1f);
            PitThoughts.Give(usedBy, "OS_PitThought_SaltBath");
            PitBath.Bathed(usedBy);
            MoteMaker.ThrowText(usedBy.DrawPos, usedBy.Map, "a long soak", 3f);
        }
    }

    // the matron's bar of soap: a wash with it (round 1328)
    public class CompUseEffect_PitMatronSoap : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            if (usedBy == null) return;
            PitThoughts.Give(usedBy, "OS_PitThought_MatronSoap");
            PitBath.Bathed(usedBy);
            if (usedBy.Spawned) MoteMaker.ThrowText(usedBy.DrawPos, usedBy.Map, "scrub scrub", 3f);
        }
    }

    // a hot spring on the cesspit's beach, on the bathhouse's pipes (round 647)
    public class Building_PitHotSpring : Building
    {
        public const float Warm = 0.08f;
        int lastBurp = -1;

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref lastBurp, "osLastBurp", -1);
            Scribe_Values.Look(ref lastMatron, "osLastMatron", -1);
            Scribe_Values.Look(ref lastEel, "osLastSteamEel", -1);
            Scribe_Values.Look(ref lastSoap, "osLastMatronSoap", -1);
        }

        // THE STEAM EEL (round 1314): once a night or so, late, a steam eel from the drowned bathhouse comes up the pipe
        // and puts its head out of the spring, all white breath and pale eyes, looks round the beach, hisses, and goes
        // back down. Anybody in the spring, and anybody awake within ten steps who sees it, is glad of the visit (+3).
        int lastEel = -1;
        public const float EelChance = 1f / 40f;

        void SteamEel()
        {
            int h = GenLocalDate.HourOfDay(Map);
            if (h >= 4 && h < 21) return;
            int night = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map) - (h < 4 ? 1 : 0);
            if (night == lastEel || !Rand.Chance(EelChance)) return;
            lastEel = night;
            for (int k = 0; k < 4; k++) FleckMaker.ThrowSmoke(DrawPos + new UnityEngine.Vector3(Rand.Range(-0.6f, 0.6f), 0f, Rand.Range(-0.6f, 0.6f)), Map, 1.4f);
            FleckMaker.WaterSplash(DrawPos, Map, 1.5f, 2f);
            MoteMaker.ThrowText(DrawPos, Map, "*hsssss*", new UnityEngine.Color(0.85f, 0.9f, 0.95f), 3f);
            int saw = 0;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Dead || !p.Awake() || !p.Position.InHorDistOf(Position, 10f) || !GenSight.LineOfSight(p.Position, Position, Map)) continue;
                PitThoughts.Give(p, "OS_PitThought_SteamEel");
                saw++;
            }
            PitLog log = PitLog.Get;
            if (saw > 0 && log != null && !log.steamEel)
            {
                log.steamEel = true;
                Messages.Message("A long pale head has come up out of the hot spring in a cloud of its own steam: a steam eel, all the way up the pipe from the drowned bathhouse. It looked round the beach with its pale eyes, hissed at the night, and went back down. It will come up again, some nights.", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        // somebody, somewhere below, has stoked the bathhouse furnace
        public static bool Stoked()
        {
            int now = Find.TickManager.TicksGame;
            PitLog log = PitLog.Get;
            if (log != null && now < log.springHotUntil) return true;          // a token down the crack (round 649)
            List<Map> maps = Find.Maps;
            for (int i = 0; i < maps.Count; i++)
            {
                PitMapMemory mem = PitMapMemory.Of(maps[i]);
                if (mem != null && now < mem.hotUntil) return true;
            }
            return false;
        }

        public override IEnumerable<Gizmo> GetGizmos()
        {
            foreach (Gizmo g in base.GetGizmos()) yield return g;
            if (Faction != Faction.OfPlayer) yield break;
            Thing bottle = Bottle();
            PitLog log = PitLog.Get;
            var pour = new Command_Action();
            pour.defaultLabel = "Pour a bottle down";
            pour.defaultDesc = "Pour a bottle of drink set down beside the spring down the crack, into the drowned bathhouse's pipes, for the next diver to find.";
            pour.icon = ContentFinder<UnityEngine.Texture2D>.Get("OpenSeas/Cesspit/PitHotSpring", false) ?? BaseContent.BadTex;
            pour.action = delegate { Pour(); };
            if (bottle == null) pour.Disable("No bottle of drink beside the spring.");
            else if (log == null || log.springBottles.Count >= PitBath.MaxBottles) pour.Disable("The pipes are full of bottles already.");
            yield return pour;
        }

        Thing Bottle()
        {
            if (!Spawned) return null;
            foreach (IntVec3 c in this.OccupiedRect().ExpandedBy(1))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++) if (PitBath.IsBottle(here[i]) && !here[i].IsForbidden(Faction.OfPlayer)) return here[i];
            }
            return null;
        }

        void Pour()
        {
            try
            {
                Thing bottle = Bottle();
                PitLog log = PitLog.Get;
                if (bottle == null || log == null) return;
                log.springBottles.Add(bottle.def.defName);
                string what = bottle.LabelNoCount;
                if (bottle.stackCount > 1) bottle.SplitOff(1).Destroy(DestroyMode.Vanish); else bottle.Destroy(DestroyMode.Vanish);
                MoteMaker.ThrowText(DrawPos, Map, "*glug glug glug*", 3f);
                Messages.Message("Down the crack in the hot spring goes a " + what + ", glug, glug, and a long way below the pipes knock once, as if to say thank you.", new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] pouring a bottle down the spring: " + e, 81237087); }
        }

        public override string GetInspectString()
        {
            string s = base.GetInspectString();
            string add = Stoked() ? "Running hot: somebody has stoked the furnace below, or paid the pipes a token." : "Warm, and steaming a little.";
            return string.IsNullOrEmpty(s) ? add : s + "\n" + add;
        }

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                bool hot = Stoked();
                CellRect rect = this.OccupiedRect();
                IReadOnlyList<Pawn> ps = Map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < ps.Count; i++)
                {
                    Pawn p = ps[i];
                    if (p.Dead || !p.RaceProps.Humanlike || !rect.Contains(p.Position)) continue;
                    var hurt = new List<Hediff_Injury>();
                    p.health.hediffSet.GetHediffs<Hediff_Injury>(ref hurt);
                    for (int k = 0; k < hurt.Count; k++)
                        if (!hurt[k].IsPermanent() && hurt[k].Severity > 0f) hurt[k].Heal(hot ? Warm * 2f : Warm);
                    Hediff cold = p.health.hediffSet.GetFirstHediffOfDef(HediffDefOf.Hypothermia);
                    if (cold != null) { cold.Severity -= 0.1f; if (cold.Severity <= 0.001f) p.health.RemoveHediff(cold); }
                    if (!Matron(p)) PitThoughts.Give(p, "OS_PitThought_HotSpring");
                    PitBath.Bathed(p);
                    if (Rand.Chance(0.2f)) MoteMaker.ThrowText(p.DrawPos, Map, hot ? "ahh, hot" : "ahh", 2f);
                }
                Burp();
                SteamEel();
                try { Soap(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the matron's soap: " + e, 81237059); }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hot spring: " + e, 81224040); }
        }

        int lastMatron = -1;

        // THE MATRON'S SOAP (round 1328): once the bath matron has come up the pipe, she keeps an eye on the colony. A
        // colonist who has not had a hot bath (the beach spring, a bathhouse pool, a salt soak) for fifteen days, asleep
        // in their own bed between one and four in the morning, wakes to a bar of her soap beside it, and wet whiskery
        // footprints of no animal anybody keeps. One a night; she gives them another fortnight after.
        public const int SoapDays = 15;
        int lastSoap = -1;

        void Soap()
        {
            PitLog log = PitLog.Get;
            if (log == null || !log.matronUp) return;
            int h = GenLocalDate.HourOfDay(Map);
            if (h < 1 || h >= 4) return;
            int day = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map);
            if (day == lastSoap) return;
            ThingDef soap = DefDatabase<ThingDef>.GetNamedSilentFail(PitBath.SoapDef);
            if (soap == null) return;
            int now = Find.TickManager.TicksGame;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                int last;
                if (!log.bathedLast.TryGetValue(p.thingIDNumber, out last)) { log.bathedLast[p.thingIDNumber] = now; continue; }
                if (now - last < SoapDays * GenDate.TicksPerDay) continue;
                Building_Bed bed = p.CurrentBed();
                if (bed == null || p.Awake() || !bed.OwnersForReading.Contains(p)) continue;
                lastSoap = day;
                log.bathedLast[p.thingIDNumber] = now;
                Thing bar = ThingMaker.MakeThing(soap);
                if (!GenPlace.TryPlaceThing(bar, bed.Position, Map, ThingPlaceMode.Near)) return;
                ThingDef wet = DefDatabase<ThingDef>.GetNamedSilentFail("Filth_Water");
                if (wet != null) FilthMaker.TryMakeFilth(bar.Position, Map, wet, 2);
                Messages.Message("In the night somebody came up the pipe from the drowned bathhouse and left a bar of soap by " + p.LabelShort + "'s bed, with a wet whiskery footprint beside it. It has been a fortnight since " + p.LabelShort + " had a bath, and the bath matron has noticed.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
        }

        // the bath matron comes up the drain for someone she has scrubbed before (round 648)
        bool Matron(Pawn p)
        {
            PitLog log = PitLog.Get;
            if (log == null || !log.scrubbed.Contains(p.thingIDNumber)) return false;
            int day = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map);
            if (day == lastMatron) return false;
            lastMatron = day;
            PitThoughts.Give(p, "OS_PitThought_ScrubbedAgain");
            int tidied = 0;
            var filth = new List<Thing>();
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, 4f, true))
            {
                if (!c.InBounds(Map)) continue;
                List<Thing> here = c.GetThingList(Map);
                for (int i = 0; i < here.Count; i++) if (here[i] is Filth) filth.Add(here[i]);
            }
            for (int i = 0; i < filth.Count; i++) if (!filth[i].Destroyed) { filth[i].Destroy(DestroyMode.Vanish); tidied++; }
            FleckMaker.WaterSplash(DrawPos, Map, 2.5f, 3f);
            MoteMaker.ThrowText(DrawPos, Map, tidied > 0 ? "harrumph" : "scrub scrub", 3f);
            if (!log.matronUp)
            {
                log.matronUp = true;
                Find.LetterStack.ReceiveLetter("The matron comes up", "As " + p.LabelShort + " sat in the hot spring on the beach, a grey whiskered head came up through the crack in the bottom: the bath matron, from the drowned bathhouse far below, who remembers everyone she has ever scrubbed. She scrubbed " + p.LabelShort + " there and then, thoroughly, behind the ears too." + (tidied > 0 ? " Then she looked round at the beach, tidied up " + tidied + " bits of filth near the spring, harrumphing," : " Then she looked round at the beach, harrumphed,") + " and went back down the pipe.\n\nShe will come up once a day for anyone she has scrubbed before.", LetterDefOf.PositiveEvent, new LookTargets(this));
            }
            return true;
        }

        // once a day, about midday, the pipes cough something up
        void Burp()
        {
            int day = GenLocalDate.DayOfYear(Map) + 60 * GenLocalDate.Year(Map);
            if (day == lastBurp || GenLocalDate.HourOfDay(Map) != 12) return;
            lastBurp = day;
            PitLog log = PitLog.Get;
            bool generous = log != null && log.springTipped;
            if (generous) log.springTipped = false;
            var found = new List<string>();
            Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
            silver.stackCount = generous ? Rand.RangeInclusive(20, 50) : Rand.RangeInclusive(3, 12);
            if (GenPlace.TryPlaceThing(silver, Position, Map, ThingPlaceMode.Near)) found.Add(silver.stackCount + " coins");
            if (generous || Rand.Chance(0.4f))
            {
                Thing gold = PitBath.Token(generous ? 2 : 1);
                if (GenPlace.TryPlaceThing(gold, Position, Map, ThingPlaceMode.Near)) found.Add(gold.stackCount == 1 ? "a gold bathhouse token" : gold.stackCount + " gold bathhouse tokens");
            }
            ThingDef salts = DefDatabase<ThingDef>.GetNamedSilentFail(PitBath.SaltsDef);
            if (salts != null && (generous || Rand.Chance(0.5f)))
            {
                Thing h = ThingMaker.MakeThing(salts);
                if (GenPlace.TryPlaceThing(h, Position, Map, ThingPlaceMode.Near)) found.Add("a handful of bath salts");
            }
            ThingDef ringDef = DefDatabase<ThingDef>.GetNamedSilentFail(Swallowed.RingName);
            if (ringDef != null && Rand.Chance(generous ? 0.3f : 0.08f))
            {
                Thing ring = ThingMaker.MakeThing(ringDef);
                if (GenPlace.TryPlaceThing(ring, Position, Map, ThingPlaceMode.Near)) found.Add("a ring somebody lost in the bath");
            }
            if (found.Count == 0) return;
            FleckMaker.WaterSplash(DrawPos, Map, 2f, 3f);
            MoteMaker.ThrowText(DrawPos, Map, "blorp", 3f);
            Messages.Message("The pipes under the hot spring have coughed, and the spring has burped up something that went down a drain in the drowned bathhouse: " + string.Join(", ", found.ToArray()) + ".", new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
    }

    // a bathhouse token dropped down the beach spring's crack (round 649)
    public class CompUseEffect_PitBathToken : CompUseEffect
    {
        static Thing Spring(Map map)
        {
            if (map == null) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitHotSpring");
            if (def == null) return null;
            List<Thing> all = map.listerThings.ThingsOfDef(def);
            return all.Count > 0 ? all[0] : null;
        }

        public override AcceptanceReport CanBeUsedBy(Pawn p)
        {
            if (Spring(p.MapHeld) == null) return "There is no hot spring here to pay.";
            return true;
        }

        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            try
            {
                PitLog log = PitLog.Get;
                if (log == null) return;
                log.springHotUntil = Find.TickManager.TicksGame + 60000;
                log.springTipped = true;
                Thing spring = Spring(usedBy.MapHeld);
                if (spring != null) MoteMaker.ThrowText(spring.DrawPos, spring.Map, "knock knock knock", 3f);
                Messages.Message(usedBy.LabelShort + " has dropped a bathhouse token down the crack in the hot spring. Far below, the pipes knock three times, and the water comes up hotter. For a day the spring runs hot.", new LookTargets(spring != null ? spring : (Thing)usedBy), MessageTypeDefOf.PositiveEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a bathhouse token: " + e, 81224041); }
        }
    }
}
