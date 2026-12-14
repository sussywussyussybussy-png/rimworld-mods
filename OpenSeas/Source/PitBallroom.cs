// THE DROWNED BALLROOM (round 770), a stratum below the unbottom. A great sprung floor of herringbone parquet gone dark
// and swollen (OS_PitParquet), gilt mirrors and little gold chairs down the walls, and the chandeliers
// (OS_PitFeature_Chandelier), still lit somehow, swaying in the slow water as if the room were still turning under them.
// By day waltz grebes dance in pairs across the floor, chandelier gnats (cave glowworms) hang their beaded threads
// among the drops and sequin sardines turn in time to music nobody else can hear; at night tango lionfish come out,
// masquerade angelfish drift about never the same twice, and the cutting-in frigatebird, in tailcoat black and
// shirtfront white, hunts. Very rarely the wallflower tapir sits by the wall all night and nobody asks it to dance.
// Redesign 15 (9 Dec): these were a crab, a jelly, a fish, a squid, a cuttle, a shark and a whale; the defNames stay.
//  - THE DANCE CARD (round 770). A diver who stands under a chandelier (within Reach) StepLooks looks has their dance,
//    once a dive each (danced). The band strikes up one of Dances (one not yet on the colony's dance card, if there is
//    one; PitLog.danceCard keeps those danced, ever). Their partner is another diver under a chandelier who has not
//    danced yet, if there is one: they dance it together, and both are "danced together" (+5). Otherwise it is one of
//    the ballroom's dancers that is about (a waltz grebe, a sequin sardine, a tango lionfish, a masquerade angelfish), or, with
//    nobody, they dance it alone, which is allowed in a drowned ballroom; "had a dance" (+3) either way.
//  - MAY I CUT IN? (round 771). At night, two divers dancing together where a cutting-in frigatebird is about: it
//    cuts in. The partner is spun away across the floor (SpinMin to SpinMax cells, stunned a moment, "cut in on", -2)
//    and the frigatebird dances the rest of the dance with the other ("danced with a frigatebird", +6). A cutting-in
//    frigatebird does not hunt a diver it has danced with, for the rest of that dive (sharkDanced; Partnered, checked in PitHunt).
//  - THE BAND (round 772). Somewhere in the drowned ballroom a band of fish plays, a new number every hour (bandHour),
//    from Tunes for the season, slow and fast by turns. During a slow number the hunters sway and do not hunt
//    (Slow, checked in PitHunt with the other hushes); the fast numbers are when they hunt. Each number is called out
//    over the chandeliers, and a fast one with a message, so divers know when to keep still.
//  - THE MASQUERADE (round 773). A masquerade angelfish's body holds a gold mask on a stick, MaskOdds of the time
//    (PitKeepsakes). A diver carrying one, on any layer of the cesspit, is not known at first: each hunter that sees
//    them is fooled for MaskTicks, once a dive ("who is that?"; maskFooled keeps when each hunter was fooled), and
//    after that knows them (Masked, checked in PitHunt).
//  - MIDNIGHT (round 774). At midnight, once a dive (chandelierFell), one of the chandeliers creaks on its chain
//    (fallingId, falling at fallAt, FallWarn ticks on): a diver under it has that long to get out. Then it comes down:
//    everything within Crush cells, diver or fish, takes CrushDamage, the chandelier is gone, and DropsMin to DropsMax
//    cut-glass drops (OS_PitChandelierDrops) lie scattered on the parquet where it fell.
//  - A CHANDELIER AT HOME (round 775). Thirty cut-glass drops and some steel make a chandelier for a room at home
//    (OS_PitHomeChandelier, Building_PitHomeChandelier: a warm light, beauty, hung overhead so it can be walked under).
//    Of an evening (EveningFrom to EveningTo) everyone awake in its room has "an evening under the chandelier" (+3), and
//    now and then the drops throw little rainbows about.
//  - THE WALLFLOWER (round 776). When the wallflower tapir is in the ballroom, a diver who stands by it (within
//    AskReach) AskLooks looks asks it to dance, once a dive (whaleAsked). Nobody ever has. It dances, very slowly, and
//    the diver is "asked the wallflower" (+8); it gives them its dance card (OS_PitWallflowerCard), blank but for their
//    name. A diver carrying the card who dances alone in the ballroom is never alone: they are "danced together".
//    PitLog.wallflowerDances counts the times.
//  - THE GILT MIRRORS (round 777). At the start of a dive MirrorCount gilt mirrors (OS_PitFeature_GiltMirror) are
//    hung on the ballroom's walls (mirrorsHung). A diver who stands at one MirrorLooks looks sees themselves in it,
//    once a dive each (giltLooked), dancing with someone who is not there: a colonist who died (PitStage.Mourned: one
//    they grieve for first), or the one they love, at home, or, with nobody, a stranger they have not met yet.
//    "danced in the mirror" (OS_PitThought_MirrorDance), at a stage for each.
//  - THE DINNER DANCE (round 778). A drowned chandelier at home within a sushi bar's stock radius is a dinner dance:
//    DinnerStars, and DancePerStep more for every dance on the colony's dance card, and after dinner somebody hums one
//    of them and somebody else gets up (Dinner, from the bar's stars).
//  - THE LAST WALTZ (round 779), the end of the ballroom. When the dance card holds all of Dances (PitLog.lastWaltz,
//    once ever), every chandelier blazes at once and the band plays a seventeenth dance nobody wrote, the Last Waltz;
//    every colonist is "the last waltz" (+6, those on the dive more), and the band's gramophone comes up with the
//    divers (OS_PitGramophone, Building_PitGramophone): at home, of an evening (EveningFrom to EveningTo), it plays a
//    dance off the colony's card, and everyone awake in its room has some recreation (GramophoneJoy) and moves a little.
//  - THE LITTLE GOLD CHAIRS (round 1479). At the start of a dive ChairRows rows of up to ChairsInRow little gold chairs
//    (OS_PitFeature_GoldChair, standable) are set out along the ballroom's walls (chairsSet). A diver on or beside one
//    when the band strikes up a new number has sat that number out (satOut); after SitOut numbers they are a
//    wallflower ("a wallflower", OS_PitThought_Wallflower stage 0, -2), and once a dive (wallflowerCame) the wallflower
//    tapir comes across the floor, from wherever it is or in from the dark, and sits down beside them (whaleSitBy):
//    "sat out with the wallflower" (stage 1, +4), and of course it is right there to be asked.
//  - FIND THE BAND (round 1480). A diver at a gilt mirror, once they have had their reflection, feels behind its frame
//    (mirrorsTried). The band is always behind the last mirror anyone tries: it swings open like a door and the band
//    shuffles out with its music stands (OS_PitFeature_DrownedBand, bandFound). A diver who stands by it BandLooks looks
//    asks for a number, once a dive (numberAsked): a dance not yet on the colony's card if there is one (it goes on
//    the card, and can bring on the last waltz), and then slow ones for RequestTicks (requestUntil), when the hunters
//    sway and do not hunt (Slow). "asked the band for a number" (OS_PitThought_AskedTheBand, +5).
//  - A MASKED BALL AT HOME (round 1581). The masquerade masks had no use at home. Now masks set out where a party is
//    (anywhere in a gathering's area, on the floor or a shelf) are worn: one guest to each mask, in a fixed order
//    (CompPitMaskedBall, a rare tick on the mask), and each of them has "a masked ball" (OS_PitThought_MaskedBall, +5)
//    and a little more recreation (BallJoy) while the party lasts, and now and then says "who is that?". A message
//    once a party (lordSeen). ErrorOnce 81237680.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.AI.Group;

namespace OpenSeas
{
    public static class PitBallroom
    {
        public const string Key = "Ballroom", ChandelierDef = "OS_PitFeature_Chandelier", Parquet = "OS_PitParquet", WhaleDef = "Fish_Pit_WallflowerWhale";
        public const float Reach = 1.9f;
        public const int StepLooks = 2;
        public const string CutInDef = "Fish_Pit_CutInShark";
        public const int SpinMin = 7, SpinMax = 14, SpinStun = 120;
        public const string MaskDef = "OS_PitMasqueradeMask";
        public const float MaskOdds = 0.5f;
        public const int MaskTicks = 2500;
        public const string DropsDef = "OS_PitChandelierDrops";
        public const int FallHour = 0, FallWarn = 600, DropsMin = 4, DropsMax = 9;
        public const float Crush = 1.5f, CrushDamage = 14f;
        public const string CardDef = "OS_PitWallflowerCard";
        public const float AskReach = 3.5f;
        public const int AskLooks = 2;
        public const string MirrorDef = "OS_PitFeature_GiltMirror";
        public const int MirrorCount = 4, MirrorLooks = 2;
        public const string HomeChandelierDef = "OS_PitHomeChandelier";
        public const float DinnerStars = 0.04f, DancePerStep = 0.004f;
        public const string GramophoneDef = "OS_PitGramophone";
        public const string ChairDef = "OS_PitFeature_GoldChair";
        public const int ChairRows = 3, ChairsInRow = 3, SitOut = 3;
        public const float ChairReach = 1.5f, SitBeside = 2.5f;
        public const string BandDef = "OS_PitFeature_DrownedBand";
        public const int BandLooks = 2, RequestTicks = 5000;

        // The dances of the drowned ballroom: a name, and how it goes.
        public static readonly string[] Dances =
        {
            "the Drowned Waltz|one-two-three, very slowly, round and round, the way the water goes",
            "the Slow Barnacle|you find a spot and you stay on it, swaying, for as long as the tune lasts",
            "the Lobster Quadrille|four couples, all sideways, and nobody is ever sure who is leading",
            "the Sinking Foxtrot|slow, slow, quick-quick, down; each bar a little lower than the last",
            "the Undertow|it pulls you out to the middle of the floor and will not let you back to the wall",
            "the Lantern Gavotte|a stately one, holding a light up between you, that must not go out",
            "the Last Bell Polka|very fast, all the way round the room, before the bell for the last boat",
            "the Kelp Reel|lines facing lines, and everyone tangled by the end of it, laughing",
            "the Pearl Minuet|tiny steps and deep bows, as if the floor might crack",
            "the Tidewater Two-Step|two steps in, two steps out, and nobody knows which is which",
            "the Mirror Tango|you dance with your own reflection in the gilt mirrors, and it leads",
            "the Lost Glove Galop|a gallop up the room and back, looking for a glove dropped in the first figure",
            "the Ninth Hour Mazurka|played only once, when the chandeliers dim, and nobody remembers learning it",
            "the Whalesong Schottische|hop, hop, and a long low turn, slow as a whale",
            "the Grand March of the Drowned|everyone, two by two, round the whole floor, under every chandelier",
            "the Wallflower's Waltz|for the ones by the wall; the band plays it very softly, and nobody watches",
        };

        public static string Name(string d) { int i = d.IndexOf('|'); return i < 0 ? d : d.Substring(0, i); }
        public static string How(string d) { int i = d.IndexOf('|'); return i < 0 ? "" : d.Substring(i + 1); }

        // The band's numbers, by season (spring, summer, autumn, winter), four each, slow and fast by turns: S| or F|.
        public static readonly string[][] Tunes =
        {
            new[] { "S|Blossom on the Water, a slow waltz", "F|the Frogspawn Rag", "S|Lilac Time Under the Sea", "F|the Spring Tide Gallop" },
            new[] { "S|Moonlight on the Lido, a slow foxtrot", "F|the Hot Sand Quickstep", "S|A Long Day Down", "F|the Sunburnt Samba" },
            new[] { "S|Leaves on the Ceiling, a slow waltz", "F|the Gale Force Jig", "S|Last Apples", "F|the Harvest Hornpipe" },
            new[] { "S|Snow That Never Lands, a very slow waltz", "F|the Ice Floe Polka", "S|The Lamps Are Lit Early", "F|the Frostbite Fandango" },
        };

        static readonly string[] Partners = { "Fish_Pit_WaltzCrab", "Fish_Pit_SequinFish", "Fish_Pit_TangoSquid", "Fish_Pit_MaskCuttle" };

        public static void Tick(Map map)
        {
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ChandelierDef);
            if (def == null) return;
            List<Thing> chandeliers = map.listerThings.ThingsOfDef(def);
            if (chandeliers.Count == 0) return;
            Band(map, mem, chandeliers);
            Midnight(map, mem, chandeliers);
            Wallflower(map, mem);
            Mirrors(map, mem);
            try { TheBand(map, mem); } catch (Exception e) { Log.ErrorOnce("[Open Seas] asking the band for a number: " + e, 81237202); }
            try { Chairs(map, mem); } catch (Exception e) { Log.ErrorOnce("[Open Seas] the little gold chairs: " + e, 81237200); }
            if (chandeliers.Count == 0) return;
            var ready = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || mem.danced.Contains(p.thingIDNumber)) continue;
                Thing ch = Near(chandeliers, p.Position, Reach);
                if (ch == null) { mem.danceNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.danceNear.TryGetValue(p.thingIDNumber, out n);
                mem.danceNear[p.thingIDNumber] = ++n;
                if (n < StepLooks) { MoteMaker.ThrowText(ch.DrawPos, map, "*tinkle*", 2f); continue; }
                ready.Add(p);
            }
            while (ready.Count > 0)
            {
                Pawn p = ready[0];
                ready.RemoveAt(0);
                Pawn with = null;
                for (int i = 0; i < ready.Count; i++)
                    if (ready[i] != p) { with = ready[i]; ready.RemoveAt(i); break; }
                Dance(p, with, map, mem);
            }
        }

        static void Dance(Pawn p, Pawn with, Map map, PitMapMemory mem)
        {
            mem.danceNear.Remove(p.thingIDNumber);
            mem.danced.Add(p.thingIDNumber);
            try { Chaperone.Danced(map, p.Position); }      // nobody asked her (PitChaperone.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Chaperone's dance: " + e, 81241722); }
            if (with != null) { mem.danceNear.Remove(with.thingIDNumber); mem.danced.Add(with.thingIDNumber); }
            PitLog log = PitLog.Get;
            bool isNew;
            string d = CardDance(p, map, out isNew);
            string partner;
            Pawn shark = with != null && PitBiomes.NightNow() ? Shark(map) : null;
            if (shark != null)
            {
                IntVec3 to = SpinTo(with, map);
                if (to.IsValid)
                {
                    if (with.pather != null) with.pather.StopDead();
                    with.Position = to;
                    with.Notify_Teleported(false, false);
                    if (with.stances != null) with.stances.stunner.StunFor(SpinStun, null, false, false);
                }
                PitThoughts.Give(with, "OS_PitThought_CutInOn");
                PitThoughts.Give(p, "OS_PitThought_SharkWaltz");
                if (!mem.sharkDanced.Contains(p.thingIDNumber)) mem.sharkDanced.Add(p.thingIDNumber);
                MoteMaker.ThrowText(shark.DrawPos, map, "*may I cut in?*", 4f);
                MoteMaker.ThrowText(with.DrawPos, map, "*whirled away*", 3f);
                MoteMaker.ThrowText(p.DrawPos, map, "*" + Name(d) + "*", 4f);
                int k = log != null ? log.danceCard.Count : 0;
                Messages.Message(p.LabelShort + " and " + with.LabelShort + " were dancing " + Name(d) + " under the chandeliers of the drowned ballroom when the cutting-in frigatebird glided up, in its tailcoat black and shirtfront white, and cut in. " + with.LabelShort + " was whirled away across the floor, and " + p.LabelShort + " danced the rest of it with a frigatebird, which held them very correctly with the crook of a wing, and will not hunt them now, this dive." + (isNew ? " The colony's dance card has " + k + " of the ballroom's " + Dances.Length + " dances on it." : ""), new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (with != null)
            {
                partner = with.LabelShort;
                PitThoughts.Give(p, "OS_PitThought_DancedTogether");
                PitThoughts.Give(with, "OS_PitThought_DancedTogether");
                MoteMaker.ThrowText(with.DrawPos, map, "*" + Name(d) + "*", 4f);
            }
            else
            {
                Pawn fish = null;
                var order = new List<string>(Partners);
                order.Shuffle();
                foreach (string k in order)
                {
                    List<Pawn> found = PitLido.Alive(map, k);
                    if (found.Count > 0) { fish = found.RandomElement(); break; }
                }
                partner = fish != null ? Find.ActiveLanguageWorker.WithIndefiniteArticle(fish.def.label) : null;
                if (fish == null && Carries(p, CardDef))
                {
                    partner = "the wallflower tapir's dance card, held to their chest";
                    PitThoughts.Give(p, "OS_PitThought_DancedTogether");
                }
                else PitThoughts.Give(p, "OS_PitThought_HadADance");
            }
            MoteMaker.ThrowText(p.DrawPos, map, "*" + Name(d) + "*", 4f);
            int n = log != null ? log.danceCard.Count : 0;
            string who = with != null ? p.LabelShort + " and " + partner + " have danced" : partner != null ? p.LabelShort + " has danced with " + partner : p.LabelShort + " has danced, alone, which is allowed in a drowned ballroom,";
            Messages.Message(who + " under the chandeliers of the drowned ballroom, and the band, wherever it is, played " + Name(d) + ": " + How(d) + "." + (isNew ? " The colony's dance card has " + n + " of the ballroom's " + Dances.Length + " dances on it." : " It is on the colony's dance card already."), new LookTargets(p), isNew ? MessageTypeDefOf.PositiveEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // One of the ballroom's dances, one not yet on the colony's dance card if there is one; a new one goes on the card,
        // and the last of them brings on the last waltz.
        static string CardDance(Pawn by, Map map, out bool isNew)
        {
            PitLog log = PitLog.Get;
            var fresh = new List<string>();
            for (int i = 0; i < Dances.Length; i++)
                if (log == null || !log.danceCard.Contains(Name(Dances[i]))) fresh.Add(Dances[i]);
            string d = fresh.Count > 0 ? fresh.RandomElement() : Dances[Rand.Range(0, Dances.Length)];
            isNew = log != null && !log.danceCard.Contains(Name(d));
            if (isNew) log.danceCard.Add(Name(d));
            if (isNew && log.danceCard.Count >= Dances.Length && !log.lastWaltz) LastWaltz(by, map, log);
            return d;
        }

        // ---------------------------------------------------------------- the band (round 772)
        static string[] TunesNow()
        {
            int s = PitBiomes.SeasonNow();
            return Tunes[s >= 0 && s < Tunes.Length ? s : 0];
        }

        static void Band(Map map, PitMapMemory mem, List<Thing> chandeliers)
        {
            int hour = GenLocalDate.HourOfDay(map);
            if (mem.bandHour == hour) return;
            mem.bandHour = hour;
            string[] tunes = TunesNow();
            string t = tunes[hour % tunes.Length];
            bool slow = t.StartsWith("S|");
            string name = t.Substring(2);
            try { SatOut(map, mem); } catch (Exception e) { Log.ErrorOnce("[Open Seas] sitting a number out: " + e, 81237201); }
            if (Find.TickManager.TicksGame < mem.requestUntil)
            {
                foreach (Thing c in chandeliers) MoteMaker.ThrowText(c.DrawPos, map, "*by request*", 3f);
                return;
            }
            foreach (Thing c in chandeliers) MoteMaker.ThrowText(c.DrawPos, map, slow ? "*slow number*" : "*fast number!*", 3f);
            if (!slow) Messages.Message("The band in the drowned ballroom has struck up " + name + ", a fast number, and the hunters are moving again. They keep still for the slow ones.", new LookTargets(chandeliers[0]), MessageTypeDefOf.NeutralEvent, false);
            else if (map.mapPawns.FreeColonistsSpawnedCount > 0) Messages.Message("The band in the drowned ballroom plays " + name + ". A slow number: the hunters sway where they are, and do not hunt.", new LookTargets(chandeliers[0]), MessageTypeDefOf.NeutralEvent, false);
        }

        // During a slow number the hunters of the drowned ballroom sway and do not hunt.
        public static bool Slow(Map map)
        {
            if (map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem != null && Find.TickManager.TicksGame < mem.requestUntil) return true;     // a slow one, by request
            string[] tunes = TunesNow();
            return tunes[GenLocalDate.HourOfDay(map) % tunes.Length].StartsWith("S|");
        }

        // ---------------------------------------------------------------- the last waltz (round 779)
        static void LastWaltz(Pawn by, Map map, PitLog log)
        {
            log.lastWaltz = true;
            foreach (Pawn c in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists)
                PitThoughts.Give(c, "OS_PitThought_LastWaltz", c.Map == map ? 1 : 0);
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(ChandelierDef);
            if (cd != null) foreach (Thing ch in map.listerThings.ThingsOfDef(cd)) MoteMaker.ThrowText(ch.DrawPos, map, "*the Last Waltz*", 6f);
            ThingDef gd = DefDatabase<ThingDef>.GetNamedSilentFail(GramophoneDef);
            if (gd != null)
            {
                Thing g = ThingMaker.MakeThing(gd, gd.MadeFromStuff ? GenStuff.DefaultStuffFor(gd) : null);
                Thing mini = gd.Minifiable ? MinifyUtility.MakeMinified(g) : g;
                if (by.inventory == null || !by.inventory.innerContainer.TryAdd(mini)) GenPlace.TryPlaceThing(mini, by.PositionHeld, map, ThingPlaceMode.Near);
            }
            string col = Faction.OfPlayer != null ? Faction.OfPlayer.Name : "the colony";
            Find.LetterStack.ReceiveLetter("The last waltz", "Every dance of the drowned ballroom is on " + col + "'s dance card now, all sixteen, and when " + by.LabelShort + " finished the last of them the chandeliers blazed, all of them at once, brighter than they have been since the water came in. Every grebe and lionfish and sardine on the floor stopped where it was.\n\nThen the band played a seventeenth dance. Nobody wrote it. Nobody has ever heard it. It was slow, and very simple, and everyone in the ballroom found they knew the steps, divers and fish alike, and danced it, all together, and the wallflowers too, every one, round and round under the chandeliers until it ended.\n\nIt was the Last Waltz. Afterwards, at the edge of the floor, there was a gramophone that had not been there before, with a brass horn like a lily, and a card on it: FOR " + col.ToUpper() + ", WITH THE BAND'S COMPLIMENTS. " + by.LabelShort + " has it. At home it plays, of an evening, the dances the colony learned down there.", LetterDefOf.PositiveEvent, new LookTargets(by));
        }

        // ---------------------------------------------------------------- the dinner dance (round 778)
        public static float Dinner(Building_SushiBar bar, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(HomeChandelierDef);
            if (def == null) return 0f;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                if (!all[i].Spawned || !all[i].Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                PitLog log = PitLog.Get;
                int n = log != null ? log.danceCard.Count : 0;
                why += ", and they dined under the chandelier from the drowned ballroom, the little rainbows going round the walls";
                if (n > 0) why += ", and after dinner somebody hummed " + log.danceCard[Rand.Range(0, n)] + " and somebody else got up, and then everyone did";
                return DinnerStars + DancePerStep * n;
            }
            return 0f;
        }

        // ---------------------------------------------------------------- the gilt mirrors (round 777)
        static void Mirrors(Map map, PitMapMemory mem)
        {
            ThingDef md = DefDatabase<ThingDef>.GetNamedSilentFail(MirrorDef);
            if (md == null) return;
            if (!mem.mirrorsHung)
            {
                mem.mirrorsHung = true;
                if (map.listerThings.ThingsOfDef(md).Count > 0) return;      // the layout hung them already (PitPlaces5.cs BallroomLayout)
                int hung = 0;
                for (int tries = 0; tries < 400 && hung < MirrorCount; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!c.Standable(map) || c.GetEdifice(map) != null || c.GetFirstItem(map) != null || !ByWall(c, map)) continue;
                    GenSpawn.Spawn(md, c, map);
                    hung++;
                }
                return;
            }
            List<Thing> mirrors = map.listerThings.ThingsOfDef(md);
            if (mirrors.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing m = Near(mirrors, p.Position, 1.5f);
                if (m == null) { mem.mirrorNear.Remove(p.thingIDNumber); continue; }
                bool looked = mem.giltLooked.Contains(p.thingIDNumber);
                bool tried = mem.bandFound || mem.mirrorsTried.Contains(m.thingIDNumber);
                if (looked && tried) continue;
                int n;
                mem.mirrorNear.TryGetValue(p.thingIDNumber, out n);
                mem.mirrorNear[p.thingIDNumber] = ++n;
                if (n < MirrorLooks) { MoteMaker.ThrowText(m.DrawPos, map, looked ? "*feels behind the frame*" : "*a shape behind you*", 2f); continue; }
                mem.mirrorNear.Remove(p.thingIDNumber);
                if (!looked) { mem.giltLooked.Add(p.thingIDNumber); Reflect(p, m, map); }
                else if (!tried) Behind(p, m, mirrors, map, mem);
            }
        }

        // ---------------------------------------------------------------- find the band (12 Dec)
        // The band is always behind the last mirror anyone tries.
        static void Behind(Pawn p, Thing mirror, List<Thing> mirrors, Map map, PitMapMemory mem)
        {
            mem.mirrorsTried.Add(mirror.thingIDNumber);
            int left = 0;
            for (int i = 0; i < mirrors.Count; i++) if (!mem.mirrorsTried.Contains(mirrors[i].thingIDNumber)) left++;
            if (left > 0)
            {
                MoteMaker.ThrowText(mirror.DrawPos, map, left == 1 ? "*only wall; one left*" : "*only wall*", 3f);
                return;
            }
            mem.bandFound = true;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BandDef);
            Thing band = null;
            IntVec3 at;
            if (bd != null && CellFinder.TryFindRandomCellNear(mirror.Position, map, 2, c => c.Standable(map) && c.GetEdifice(map) == null && c.GetFirstPawn(map) == null && c.GetFirstItem(map) == null, out at))
                band = GenSpawn.Spawn(bd, at, map);
            MoteMaker.ThrowText(mirror.DrawPos, map, "*creak*", 4f);
            if (band != null) MoteMaker.ThrowText(band.DrawPos, map, "*a long note*", 4f);
            Messages.Message(p.LabelShort + " felt behind the frame of the last gilt mirror in the drowned ballroom, the only one nobody had tried, and it swung open like a door. Behind it, in a little alcove no bigger than a cupboard, was the band: three little silver sardines with a double bass, a cornet and a drum with a gilt rim, playing, as they have been all along. They blinked at the light, and shuffled out onto the floor with their music stands." + (band != null ? " A diver who goes to them might ask for a number." : ""), band != null ? new LookTargets(band) : new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        static void TheBand(Map map, PitMapMemory mem)
        {
            if (!mem.bandFound || mem.numberAsked) return;
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BandDef);
            if (bd == null) return;
            List<Thing> bands = map.listerThings.ThingsOfDef(bd);
            if (bands.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing band = Near(bands, p.Position, Reach);
                if (band == null) { mem.bandNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.bandNear.TryGetValue(p.thingIDNumber, out n);
                mem.bandNear[p.thingIDNumber] = ++n;
                if (n < BandLooks) { MoteMaker.ThrowText(band.DrawPos, map, "*tuning up*", 2f); continue; }
                mem.bandNear.Clear();
                mem.numberAsked = true;
                mem.requestUntil = Find.TickManager.TicksGame + RequestTicks;
                bool isNew;
                string d = CardDance(p, map, out isNew);
                PitLog log = PitLog.Get;
                int k = log != null ? log.danceCard.Count : 0;
                PitThoughts.Give(p, "OS_PitThought_AskedTheBand");
                MoteMaker.ThrowText(band.DrawPos, map, "*" + Name(d) + ", by request*", 4f);
                Messages.Message(p.LabelShort + " has gone up to the band in the drowned ballroom and asked for a number, " + Name(d) + ": " + How(d) + ". The sardine on the drum counted them in. After it, because they were asked so nicely, the band played slow ones, one after another, and every hunter on the floor stopped where it was and swayed." + (isNew ? " The colony's dance card has " + k + " of the ballroom's " + Dances.Length + " dances on it." : ""), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static bool ByWall(IntVec3 c, Map map)
        {
            for (int i = 0; i < 4; i++)
            {
                IntVec3 n = c + GenAdj.CardinalDirections[i];
                if (n.InBounds(map) && !n.Walkable(map)) return true;
            }
            return false;
        }

        static void Reflect(Pawn p, Thing mirror, Map map)
        {
            Pawn dead = PitStage.Mourned(p);
            Pawn love = dead == null ? LovePartnerRelationUtility.ExistingMostLikedLovePartner(p, false) : null;
            if (love != null && love.Map == map) love = null;
            string text;
            int stage;
            if (dead != null)
            {
                stage = 0;
                text = "In the gilt mirror, " + p.LabelShort + " is dancing, though they are standing quite still, and dancing with " + dead.LabelShort + ", who died. In the glass they are laughing at something. When " + p.LabelShort + " turns round there is only the ballroom.";
            }
            else if (love != null)
            {
                stage = 1;
                text = "In the gilt mirror, " + p.LabelShort + " is dancing, though they are standing quite still, and dancing with " + love.LabelShort + ", who is at home and has never been down here. In the glass " + love.LabelShort + " is treading on their feet, as usual.";
            }
            else
            {
                stage = 2;
                text = "In the gilt mirror, " + p.LabelShort + " is dancing, though they are standing quite still, and dancing with someone they have never met: a stranger, kind-looking, who seems to know them very well. Perhaps they have not met yet.";
            }
            PitThoughts.Give(p, "OS_PitThought_MirrorDance", stage);
            MoteMaker.ThrowText(mirror.DrawPos, map, "*two in the glass*", 4f);
            Messages.Message(text, new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the little gold chairs (12 Dec)
        static void Chairs(Map map, PitMapMemory mem)
        {
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(ChairDef);
            if (cd == null) return;
            if (!mem.chairsSet)
            {
                mem.chairsSet = true;
                int rows = 0;
                for (int tries = 0; tries < 400 && rows < ChairRows; tries++)
                {
                    IntVec3 c = CellFinder.RandomCell(map);
                    if (!ChairCell(c, map)) continue;
                    IntVec3 step = Rand.Bool ? IntVec3.East : IntVec3.North;
                    GenSpawn.Spawn(cd, c, map);
                    for (int k = 1; k < ChairsInRow; k++)
                    {
                        IntVec3 n = c + step * (k * 2);
                        if (!ChairCell(n, map)) break;
                        GenSpawn.Spawn(cd, n, map);
                    }
                    rows++;
                }
                return;
            }
            if (mem.whaleSitBy == 0) return;
            Pawn p = null;
            foreach (Pawn c in map.mapPawns.FreeColonistsSpawned) if (c.thingIDNumber == mem.whaleSitBy) p = c;
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            if (p == null || p.Downed || whales.Count == 0 || Near(map.listerThings.ThingsOfDef(cd), p.Position, ChairReach) == null) { mem.whaleSitBy = 0; return; }
            Pawn whale = whales[0];
            if (whale.Position.InHorDistOf(p.Position, SitBeside))
            {
                if (mem.whaleSat) return;
                mem.whaleSat = true;
                if (whale.pather != null) whale.pather.StopDead();
                Job wait = JobMaker.MakeJob(JobDefOf.Wait);
                wait.expiryInterval = 2500;
                whale.jobs.StartJob(wait, JobCondition.InterruptForced);
                PitThoughts.Give(p, "OS_PitThought_Wallflower", 1);
                MoteMaker.ThrowText(whale.DrawPos, map, "*sits down, not too close*", 4f);
                Messages.Message("The wallflower tapir has sat down beside " + p.LabelShort + " on the little gold chairs, not too close, and is looking at the dancers, and so is " + p.LabelShort + ". Neither of them says anything. Neither of them needs to.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (whale.CurJob != null && whale.CurJob.def == JobDefOf.Goto) return;
            IntVec3 to;
            if (!CellFinder.TryFindRandomReachableNearbyCell(p.Position, map, 2f, TraverseParms.For(whale), c => c.Standable(map) && c != p.Position, null, out to)) return;
            Job job = JobMaker.MakeJob(JobDefOf.Goto, to);
            job.locomotionUrgency = LocomotionUrgency.Walk;
            whale.jobs.StartJob(job, JobCondition.InterruptForced);
        }

        static bool ChairCell(IntVec3 c, Map map)
        {
            return c.InBounds(map) && c.Standable(map) && !c.Fogged(map) && c.GetEdifice(map) == null && c.GetFirstItem(map) == null && c.GetFirstPawn(map) == null && ByWall(c, map);
        }

        // The band has struck up a new number: every diver on the little gold chairs has sat that one out.
        static void SatOut(Map map, PitMapMemory mem)
        {
            ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(ChairDef);
            if (cd == null) return;
            List<Thing> chairs = map.listerThings.ThingsOfDef(cd);
            if (chairs.Count == 0) return;
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed) continue;
                Thing ch = Near(chairs, p.Position, ChairReach);
                if (ch == null) continue;
                int n;
                mem.satOut.TryGetValue(p.thingIDNumber, out n);
                mem.satOut[p.thingIDNumber] = ++n;
                if (n < SitOut) { MoteMaker.ThrowText(p.DrawPos, map, n == 1 ? "*sits this one out*" : "*and this one*", 2.5f); continue; }
                if (n > SitOut || mem.wallflowerCame) continue;
                mem.wallflowerCame = true;
                Wallflowered(p, map, mem);
            }
        }

        static void Wallflowered(Pawn p, Map map, PitMapMemory mem)
        {
            PitThoughts.Give(p, "OS_PitThought_Wallflower", 0);
            MoteMaker.ThrowText(p.DrawPos, map, "*a wallflower*", 4f);
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            Pawn whale = whales.Count > 0 ? whales[0] : null;
            bool came = false;
            if (whale == null)
            {
                ThingDef fish = DefDatabase<ThingDef>.GetNamedSilentFail(WhaleDef);
                FishInfo info = fish == null ? null : FishKinds.OfFish(fish);
                IntVec3 at;
                if (info != null && info.kind != null && CellFinder.TryFindRandomReachableNearbyCell(p.Position, map, 22f, TraverseParms.For(TraverseMode.PassDoors), c => c.Standable(map) && !c.Fogged(map) && !c.InHorDistOf(p.Position, 10f), null, out at))
                {
                    Pawn pawn = PawnGenerator.GeneratePawn(info.kind, null);
                    if (pawn != null)
                    {
                        int grade = FishGrade.RollGrade();
                        FishGrade.Give(pawn, grade, FishGrade.RollLook(grade));
                        GenSpawn.Spawn(pawn, at, map, Rot4.Random);
                        whale = pawn;
                        came = true;
                    }
                }
            }
            if (whale == null)
            {
                Messages.Message(p.LabelShort + " has sat out three dances on the little gold chairs by the wall of the drowned ballroom, and nobody has asked them, not even a sardine. They are a wallflower. Somewhere in the dark the band plays on.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            mem.whaleSitBy = p.thingIDNumber;
            mem.whaleSat = false;
            Messages.Message(p.LabelShort + " has sat out three dances on the little gold chairs by the wall of the drowned ballroom, and nobody has asked them. They are a wallflower. " + (came ? "Out of the dark at the far end of the floor a vast lilac-grey tapir has come, very shyly, the wallflower tapir, and is making its way along the wall towards them." : "The wallflower tapir has seen, and is making its way along the wall towards them, very shyly."), new LookTargets(whale), MessageTypeDefOf.PositiveEvent, false);
        }

        // ---------------------------------------------------------------- the wallflower (round 776)
        static void Wallflower(Map map, PitMapMemory mem)
        {
            if (mem.whaleAsked) return;
            List<Pawn> whales = PitLido.Alive(map, WhaleDef);
            if (whales.Count == 0) return;
            Pawn whale = whales[0];
            foreach (Pawn p in map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Downed || !p.Position.InHorDistOf(whale.Position, AskReach)) { mem.whaleNear.Remove(p.thingIDNumber); continue; }
                int n;
                mem.whaleNear.TryGetValue(p.thingIDNumber, out n);
                mem.whaleNear[p.thingIDNumber] = ++n;
                if (n < AskLooks) { MoteMaker.ThrowText(whale.DrawPos, map, "*looks at the floor*", 2f); continue; }
                mem.whaleAsked = true;
                mem.whaleNear.Clear();
                PitThoughts.Give(p, "OS_PitThought_AskedTheWallflower");
                PitLog log = PitLog.Get;
                if (log != null) log.wallflowerDances++;
                ThingDef cd = DefDatabase<ThingDef>.GetNamedSilentFail(CardDef);
                if (cd != null && !Carries(p, CardDef)) GenPlace.TryPlaceThing(ThingMaker.MakeThing(cd), p.Position, map, ThingPlaceMode.Near);
                MoteMaker.ThrowText(whale.DrawPos, map, "*me?*", 4f);
                MoteMaker.ThrowText(p.DrawPos, map, "*the Wallflower's Waltz*", 4f);
                Messages.Message(p.LabelShort + " has crossed the drowned ballroom to the wallflower tapir, where it sits by the wall, and asked it to dance. Nobody ever has. It looked behind itself to see who they meant. Then it danced, very slowly, the whole length of the floor, and the band, wherever it is, played the Wallflower's Waltz. Afterwards it gave them its dance card: every line blank but one, and on that one, their name.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }

        static bool Carries(Pawn p, string defName)
        {
            if (p == null || p.inventory == null) return false;
            ThingOwner held = p.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++) if (held[i].def.defName == defName) return true;
            return false;
        }

        // ---------------------------------------------------------------- midnight (round 774)
        static void Midnight(Map map, PitMapMemory mem, List<Thing> chandeliers)
        {
            int now = Find.TickManager.TicksGame;
            if (mem.fallingId != 0)
            {
                Thing ch = null;
                for (int i = 0; i < chandeliers.Count; i++) if (chandeliers[i].thingIDNumber == mem.fallingId) ch = chandeliers[i];
                if (ch == null) { mem.fallingId = 0; return; }
                if (now < mem.fallAt) { MoteMaker.ThrowText(ch.DrawPos, map, "*creak*", 2f); return; }
                mem.fallingId = 0;
                Fall(ch, map);
                return;
            }
            if (mem.chandelierFell || GenLocalDate.HourOfDay(map) != FallHour || chandeliers.Count == 0) return;
            mem.chandelierFell = true;
            Thing falling = chandeliers.RandomElement();
            mem.fallingId = falling.thingIDNumber;
            mem.fallAt = now + FallWarn;
            MoteMaker.ThrowText(falling.DrawPos, map, "*CREAK*", 4f);
            Messages.Message("Midnight in the drowned ballroom, and one of the chandeliers is creaking on its chain, swinging wider and wider. Anyone under it had better move.", new LookTargets(falling), MessageTypeDefOf.ThreatSmall, false);
        }

        static void Fall(Thing ch, Map map)
        {
            IntVec3 at = ch.Position;
            var hit = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                if (!p.Dead && p.Position.InHorDistOf(at, Crush)) hit.Add(p);
            ch.Destroy(DestroyMode.Vanish);
            foreach (Pawn p in hit) p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, CrushDamage, 0f, -1f, null));
            ThingDef dd = DefDatabase<ThingDef>.GetNamedSilentFail(DropsDef);
            if (dd != null)
            {
                Thing drops = ThingMaker.MakeThing(dd);
                drops.stackCount = Rand.RangeInclusive(DropsMin, DropsMax);
                GenPlace.TryPlaceThing(drops, at, map, ThingPlaceMode.Near);
            }
            MoteMaker.ThrowText(at.ToVector3Shifted(), map, "*CRASH*", 5f);
            string who = "";
            for (int i = 0; i < hit.Count; i++) who += (i == 0 ? "" : i == hit.Count - 1 ? " and " : ", ") + hit[i].LabelShort;
            Messages.Message("The chandelier has come down in the drowned ballroom with a crash like every glass in the world breaking at once" + (hit.Count > 0 ? ", on " + who : ", and on nobody") + ". Cut-glass drops lie scattered all over the parquet.", new LookTargets(at, map), hit.Count > 0 ? MessageTypeDefOf.NegativeEvent : MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- the masquerade (round 773)
        public static bool Masked(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || map == null || d.inventory == null) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return false;
            int now = Find.TickManager.TicksGame, when;
            if (mem.maskFooled.TryGetValue(f.thingIDNumber, out when)) return now - when < MaskTicks;
            ThingOwner held = d.inventory.innerContainer;
            for (int i = 0; i < held.Count; i++)
            {
                if (held[i].def.defName != MaskDef) continue;
                mem.maskFooled[f.thingIDNumber] = now;
                MoteMaker.ThrowText(f.DrawPos, map, "*who is that?*", 3f);
                Messages.Message("The " + f.LabelNoCount + " has seen " + d.LabelShort + ", masked, and does not know who it is. It will work it out within the hour.", new LookTargets(d), MessageTypeDefOf.NeutralEvent, false);
                return true;
            }
            return false;
        }

        // ---------------------------------------------------------------- may I cut in? (round 771)
        static Pawn Shark(Map map)
        {
            List<Pawn> found = PitLido.Alive(map, CutInDef);
            return found.Count > 0 ? found.RandomElement() : null;
        }

        static IntVec3 SpinTo(Pawn p, Map map)
        {
            for (int tries = 0; tries < 40; tries++)
            {
                float ang = Rand.Range(0f, 360f);
                float r = Rand.Range((float)SpinMin, (float)SpinMax);
                IntVec3 c = p.Position + (Vector3Utility.FromAngleFlat(ang) * r).ToIntVec3();
                if (c.InBounds(map) && c.Standable(map) && !c.Fogged(map)) return c;
            }
            return IntVec3.Invalid;
        }

        // A cutting-in frigatebird does not hunt a diver it has danced with, this dive.
        public static bool Partnered(Pawn d, FishPawn f, Map map)
        {
            if (d == null || f == null || f.Fish == null || f.Fish.defName != CutInDef || map == null) return false;
            CesspitDive cd = CesspitDive.Get;
            if (cd == null || cd.layer != map || cd.biome != Key) return false;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null || !mem.sharkDanced.Contains(d.thingIDNumber)) return false;
            if (Rand.Chance(0.1f)) MoteMaker.ThrowText(f.DrawPos, map, "*bows*", 2f);
            return true;
        }

        static Thing Near(List<Thing> things, IntVec3 at, float r)
        {
            for (int i = 0; i < things.Count; i++) if (things[i].Position.InHorDistOf(at, r)) return things[i];
            return null;
        }
    }

    // A chandelier at home, from the drowned ballroom's cut-glass drops (round 775).
    public class Building_PitHomeChandelier : Building
    {
        public const int EveningFrom = 18, EveningTo = 23;

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int hour = GenLocalDate.HourOfDay(Map);
                if (hour < EveningFrom || hour > EveningTo) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                bool anyone = false;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room) continue;
                    PitThoughts.Give(p, "OS_PitThought_UnderChandelier");
                    anyone = true;
                }
                if (anyone && Rand.Chance(0.15f)) MoteMaker.ThrowText(DrawPos, Map, "*little rainbows*", 3f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a chandelier at home: " + e, 81224154); }
        }
    }


    // A masked ball at home (round 1581): masquerade masks set out at a party are worn, one guest to a mask, and the guests
    // in them have "a masked ball" and a little more fun. Each mask ticks for itself; the masks and the guests are put in
    // the same fixed order (by id) so that no guest wears two.
    public class CompPitMaskedBall : ThingComp
    {
        public const float BallJoy = 0.01f;
        int lordSeen = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref lordSeen, "osMaskedBallLord", -1);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                Thing t = parent;
                if (!t.Spawned || t.Map.lordManager == null) return;
                Map map = t.Map;
                List<Lord> lords = map.lordManager.lords;
                for (int i = 0; i < lords.Count; i++)
                {
                    LordJob_Joinable_Gathering g = lords[i].LordJob as LordJob_Joinable_Gathering;
                    if (g == null) continue;
                    IntVec3 spot = g.Spot;
                    if (!spot.IsValid || !GatheringsUtility.InGatheringArea(t.Position, spot, map)) continue;
                    var masks = new List<Thing>();
                    foreach (Thing m in map.listerThings.ThingsOfDef(t.def))
                        if (m.Spawned && GatheringsUtility.InGatheringArea(m.Position, spot, map)) masks.Add(m);
                    masks.Sort((a, b) => a.thingIDNumber.CompareTo(b.thingIDNumber));
                    var guests = new List<Pawn>();
                    foreach (Pawn p in lords[i].ownedPawns)
                        if (p.Spawned && !p.Dead && p.RaceProps.Humanlike && p.Awake() && GatheringsUtility.InGatheringArea(p.Position, spot, map)) guests.Add(p);
                    guests.Sort((a, b) => a.thingIDNumber.CompareTo(b.thingIDNumber));
                    int idx = masks.IndexOf(t);
                    if (idx < 0 || idx >= guests.Count) return;
                    Pawn guest = guests[idx];
                    PitThoughts.Give(guest, "OS_PitThought_MaskedBall");
                    if (guest.needs != null && guest.needs.joy != null) guest.needs.joy.GainJoy(BallJoy, JoyKindDefOf.Social);
                    if (Rand.Chance(0.15f)) MoteMaker.ThrowText(guest.DrawPos, map, "*who is that?*", 3f);
                    if (idx == 0 && lordSeen != lords[i].loadID)
                    {
                        lordSeen = lords[i].loadID;
                        Messages.Message("There are masquerade masks from the drowned ballroom set out at the party, and " + guest.LabelShort + (masks.Count > 1 ? " and some of the others have" : " has") + " put them on. Nobody is quite sure who anybody is, and people who see each other every day are dancing as if they had only just been introduced.", new LookTargets(guest), MessageTypeDefOf.PositiveEvent, false);
                    }
                    return;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a masked ball at home: " + e, 81237680); }
        }

        public override string CompInspectStringExtra() { return "Set out at a party, one of the guests will wear it."; }
    }

    public class CompProperties_PitMaskedBall : CompProperties { public CompProperties_PitMaskedBall() { compClass = typeof(CompPitMaskedBall); } }

    // The band's gramophone, from the last waltz (round 779): of an evening it plays a dance off the colony's card.
    public class Building_PitGramophone : Building
    {
        public const float GramophoneJoy = 0.02f;

        public override void TickRare()
        {
            base.TickRare();
            try
            {
                if (!Spawned) return;
                int hour = GenLocalDate.HourOfDay(Map);
                if (hour < Building_PitHomeChandelier.EveningFrom || hour > Building_PitHomeChandelier.EveningTo) return;
                Room room = this.GetRoom();
                if (room == null || room.PsychologicallyOutdoors) return;
                bool anyone = false;
                foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
                {
                    if (!p.Awake() || p.GetRoom() != room || p.needs == null || p.needs.joy == null) continue;
                    p.needs.joy.GainJoy(GramophoneJoy, JoyKindDefOf.Social);
                    anyone = true;
                }
                if (!anyone || !Rand.Chance(0.2f)) return;
                PitLog log = PitLog.Get;
                string tune = log != null && log.danceCard.Count > 0 ? log.danceCard[Rand.Range(0, log.danceCard.Count)] : "the Last Waltz";
                MoteMaker.ThrowText(DrawPos, Map, "*" + tune + "*", 4f);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the band's gramophone: " + e, 81224156); }
        }

        public override string GetInspectString()
        {
            string b = base.GetInspectString();
            PitLog log = PitLog.Get;
            string mine = "Records: " + (log != null ? log.danceCard.Count : 0) + " dances, and the Last Waltz";
            return string.IsNullOrEmpty(b) ? mine : b + "\n" + mine;
        }
    }
}
