// The Devil Whale. A vast thing from the deep, 20 tiles long, that very rarely passes by a sea map during storms.
//
// Passing: it crosses the map with only its head breaking the surface and the rest of its body a black shape
// beneath, wailing as it goes, and leaves. It does not care about you - unless you hurt it, or something gets in
// its path. Then it RISES: half its body heaves out of the water with a roar that shakes the screen, and it turns
// on what provoked it.
//
// Fighting: it never bites like an animal. It circles its target - a boat, a swimmer, a group - and attacks in
// turns:
//  - Lunge: it stops swerving, turns, opens its maw, and charges straight through, wrecking everything in the way,
//    then wheels back into its circle on the far side.
//  - Tail slam: it lifts its flukes and brings them down, throwing a huge wave at the target.
//  - Wail: a cry so loud everything nearby freezes in terror.
//  - Undertow: it churns the water into a whirlpool beneath its prey.
// THE OMEN ON THE BOARD (OmenOn, OmenOver, OmenLine). Between the wail and the whale (omenAt set), the catch
// board carries a line saying the wail was heard and whether it is close, and every sushi bar on the map
// says so when selected. Diners are uneasy: a bar's patience is halved for as long as the omen lasts
// (Building_SushiBar.PatienceAt), so those kept waiting leave early.
//
// THE WATCHERS' TALE (taleFactions, taleDays; in Watchers; AskAfter from the map's tick). A visitor or trader
// of another faction who watches the whale go by carries the story home. The first of each faction to watch
// in a passing does it: that faction thinks a little better of the colony at once (goodwill +4, a message).
// And the next time a trader of that faction stands on this map on a later day, they ask whether it is
// true about the whale: a letter says so, and they leave a small present of silver (30 to 60) for the
// telling. Once a faction a passing.
//
// WHALE WATCHERS (Watchers, watched, watchDay, WatchedToday; OS_WatchedWhale; SushiBar.cs, the seating
// chance). While the Devil Whale is passing in peace (mode Passing, not under), people out of doors stop and
// look: every few seconds each colonist and each visitor who is awake, on their feet, not drafted and under
// open sky gains a little recreation, and the first time in a passing they take away the memory of it (a
// good mood for three days). A message says so once. The day it passes this way is a good day for a bar:
// every sushi bar on the map fills half as fast again until midnight. If the whale is made to rise, the
// watching stops; the memory already taken stays.
//
// AMBERGRIS (OS_Ambergris; LeaveAmbergris, from StartWake). A Devil Whale that passed without ever rising
// leaves, one time in two, a lump of ambergris floating in the open sea where it went by: six to twelve
// shavings, each worth a good deal, and wanted at a sushi bar (SushiBar.cs: AMBERGRIS AT THE BAR). A message
// points at it. It has to be fetched from the water by a swimmer or a boat.
// Traders make an offer for it and perfume is made of it: see AmbergrisTrade.cs.
//
// THE RECORD (OceanWorld.whaleSeen, whaleRisen, whaleDriven, whalePilots; RecordLine, PilotLine). The world
// keeps count of the Devil Whale: how often it has come, how often it rose to fight, how often it was driven
// off wounded, and how many pilot fish were taken from its flank. The catch board shows the record, and,
// while it is passing with pilot fish at its side, what kind they are and how many are left.
//
// THE OMEN (omenAt; in MapComponentTick). The Devil Whale no longer arrives the moment the storm calls it. Its
// wail is heard first, far off, and a message says something is coming: one to two hours later it arrives.
// That is the time there is to bring boats and swimmers in. It comes even if the storm has blown over by
// then. A dev summon is not delayed.
//
// PILOT FISH (pilotLeft, pilotFish, pilotSide; SetPilots in Arrive, PilotCheck while passing, drawn by
// LeviathanDrawer.DrawPilots). Two or three fish of one kind, gilded, swim at the passing whale's flank, six
// cells out from its body and well behind its head. One of yours (a swimmer or a boat) who comes within two
// and a half cells of one takes it: a few fish of that kind, prize specimens (one time in five legendary),
// into what they carry. Each one taken, there is one chance in three that the whale notices and rises. They
// are gone when it rises, dives or leaves, and it has none under the sea. The lane it watches ahead of its
// head is four cells either side, so the flank can be reached without crossing it - just.
//
// THE HORN AT THE BOARD (hornChosen; HornOrder, from MapComponentTick every 250 ticks; CanChooseHorn, ChooseHorn;
// the catch board's "Blow the horn" order). While word of the kin stands and nobody has yet blown the horn
// (WORD SENT AHEAD), the catch board can name the colonist who is to do it. From then on nobody else blows it
// at dusk by chance. When dusk comes (19h to 21h) the chosen colonist, if awake and free, goes and takes a shell
// horn into their pack (the nearest one they can reach), then walks to the nearest shore cell (open ground
// beside sea water, unroofed), and there blows it, with everything WORD SENT AHEAD gives: the whale the word
// brings passes calm and calls back to them. If they cannot do it in time it waits for the next dusk. The
// order is dropped when the word lapses, the horn is blown, or the chosen one dies or leaves the colony.
//
// THE HORN AT THE BOARD'S COST (hornMissed, hornMissDay, hornWatchDay, hornWhy; in HornOrder; KinLine;
// HandHornOn; the catch board's "Hand the horn on"). When dusk passes (by 22h) and the chosen colonist has not
// blown the horn, that dusk is counted as missed, with the reason last seen in the window (away from this map,
// drafted, asleep, downed, not in their right mind, no shell horn to be had, no shore to blow it from). Two dusks
// running and the board says so in the kin line, with the reason, and a message says so once. From then on the
// catch board offers "Hand the horn on": one click gives the order to the colonist best placed to do it (awake,
// free, not the one who missed, nearest a shell horn they can reach), and the count starts again. Choosing anyone
// from "Blow the horn" also starts it again.
//
// THE CALL AT SEA (deckCalm, deckUsed; DeckCall, from InPath; OS_CalledFromDeck). A ship of the colony's with
// somebody aboard who knows the call (callers, THE HORN HANDED ON) is not simply run down. The first time the
// passing whale finds that ship right in its way, the one who knows the call blows it from the deck: the horn
// sounds, a message says who blew it, and for the rest of that passing the whale does not take that ship for
// something in its path. Everybody aboard gets a lift for it. It works once a voyage: the ship cannot be
// spared again until it has been off this map and come back. It does nothing for the scarred whale, nothing
// once the whale has risen to fight, and nothing if the ship's crew strike the whale (that provokes it as
// ever). The caller need not have the horn with them.
//
// THE SCRAPER'S NOSE (scrapers, noseDay, nosePawn; Nose, from MapComponentTick every 2500 ticks; NoseLine on
// the catch board). A colonist who has scraped the stained sand (GATHERED OFF THE SAND) knows the smell of
// ambergris for good. On a day a slick is on the water, the first such colonist to be awake out of doors
// catches it on the wind: a note over their head and a message say which way it lies from them (one of eight
// points of the compass). For the rest of that day the catch board carries a line under the slick's own,
// giving its bearing from that colonist as they and the slick now stand. Once a day. A slick already at rest
// against the shore is smelt just the same.
//
// THE WHALE'S OWN TABLE (passDay, fedAtTable; set in Arrive; read in the omen's odds and LeaveAmbergris; the bar's
// side in SushiBar.cs). The bar keeps a stool for the whale and, on a day it passes, leaves it a plate. A plate that
// was taken in the night (fedAtTable) changes the whale's next pass: it comes sooner (its odds on a stormy day are a
// third better) and, when it goes, it leaves its lump of ambergris for certain, not one time in two, so the next
// slick (from that ambergris's perfume) is that much nearer. The whale eats once per plate: a pass uses it up.
//
// THE SLICK IN THE SOUP (breathedPots, breathedDay; StockSimmered from Cooking.MakeProducts_Post, Breathe from
// Dishes.Judge; CompDish.breathed; the bar's review). On a day the slick lies on the water, fish stock simmered by a
// cook on that map, while a sushi bar of the colony stands on the shore there (water within ten cells of it), takes
// the ghost of it on the sea wind: every pot of that batch is counted "breathed on by ambergris" (a message the first
// time that day). The pots are not marked (stock is stock in the pantry); the count is the map's. Each stew then
// made with stock on that map spends one of them: it comes out a step finer again, on top of the stock's own step,
// and is labelled "ambergris-breathed". At the bar such a plate adds half a star to its review ("the broth breathed
// on by ambergris"); the critic names it at the first sip and adds three quarters.
//
// THE WHALE-OIL LAMP (SushiBar.cs: Building_BarLantern, OilLampNear). The whale's sashimi renders into whale oil
// (OS_RenderWhaleOil), and a paper lantern filled with it burns a season blue-green, calling diners from far off.
//
// MENDING THE NETS (in TearNets; see FishingNet.cs). A net the whale tears leaves its wreck, a whale-torn net, on the
// deck where it stood; mended by a crafter, it is rigged again as a whale-mended net that holds more and lands bigger.
//
// THE HORN THAT WAS NOT BLOWN (silentPass, tornNets; SilentTarget in Arrive; TearNets while passing). If the traders'
// word of the kin stood (THE TRADER'S OWN TALE) and nobody answered it on the horn before the whale came, the whale
// remembers the silence. It does not cross wherever it likes: it comes in through the colony's own fishing nets if
// there are any (one at random), else through the water nearest a colonist, and as it passes it tears any of the
// colony's nets within four and a half cells of its head (each destroyed; one message says so). A message on
// arrival says the shore was silent. Not under the sea, not when the scarred whale comes, not for a dev summon
// through a chosen cell. Answering the word on the horn (by chance or by the board's order) prevents it.
//
// THE WAKE'S CATCH AT THE BAR (wakeKinds, wakeKindDay; set in WakeCatch; WakeKindToday, from Building_SushiBar's
// review). A kind of fish landed double in a spared ship's wake (THE SPARED SHIP'S WAKE) is remembered for the rest of
// that day. A dish cut from that kind of fish and served the same day at a sushi bar on the map is told of on the
// plate, "from the wake of the whale": a quarter of a star for any diner, half a star for the critic. The bar cannot
// tell one fish of a kind from another, so any of that kind counts that day: the story is the same.
//
// THE NOSE GOES TO SEA (noseShip, ShipCarrying, NoseGizmos; in Nose and NoseLine; the gizmo from ShipFleet.Gizmos).
// A colonist with the scraper's nose aboard one of the colony's ships (on its deck, which is a map of its own) smells
// the slick from the deck at any distance on the map, as if they stood where the ship lies, and the bearing is
// given from the ship. For the rest of that day the ship has a "Steer for the slick" gizmo: she sails straight to
// where the slick lies now (or the nearest water her hull fits there). Only while that colonist is still aboard her.
//
// THE SPARED SHIP'S WAKE (wakeShips, wakeDay; set in DeckCall; WakeCatch from FisherEye.Catches_Post). A ship the
// whale passed by for the call at sea (THE CALL AT SEA) is followed by fish for the rest of that day: whatever the
// whale stirred up as it turned aside trails after the ship. A colonist fishing within eight cells of such a ship
// (or one of its crew, wherever they fish from) brings up a second fish with one catch in four, the same kind as
// the first, set down beside them. The first time it happens a message says so; a note over their head each time.
//
// FOLLOWING THE NOSE (Following, noseLumps, noseLumpDay; from FisherEye.Catches_Post). The colonist who caught the
// slick on the wind today (THE SCRAPER'S NOSE) fishes it better than anyone: they know where the smell is
// thickest. A catch of theirs landed within ten cells of the slick comes up a grade finer again, on top of what
// the slick itself gives, and one catch in three brings a small lump of ambergris up with it, tangled in the line
// (twice a day at most). A note over their head says so, and the catch board's nose line says how many lumps
// they have brought up today. Only that colonist, only on the day they smelt it, only near the slick.
//
// WORD SENT AHEAD (WordAhead, from MapComponentTick every 2500 ticks beside CallAcross; KinLine on the catch
// board). While a told faction's word of the kin stands (kinWord, THE TRADER'S OWN TALE) the catch board says
// so. At dusk (19h to 21h) on such a day, a colonist awake out of doors with a shell horn to hand (carried,
// or lying within fifteen cells, as for ANSWERING THE SONG) blows it out to sea, and is heard: the whale the
// word brings passes calm, exactly as if the night song had been answered (songAnswered), and calls back to
// the blower as it goes. The blower learns the call if they did not know it. Once blown the board says the
// horn has been heard; nothing more is blown until that whale has come and gone.
//
// THE CALL ACROSS THE WATER (calledAway; CallAcross, from MapComponentTick every 2500 ticks; OS_CallAcrossWater).
// At dusk (19h to 21h), if a colonist who knows the call is awake and out of doors on this map, and another
// who knows it is away with one of the colony's caravans, the one at home blows the call out over the water
// and it is answered from far off. Both get a small lift for three days, and a message says so. It happens
// once a journey for each traveller: they are not called again until they have come home to this map. The
// horn need not be in hand; it is the call that carries. Nothing happens while a whale is here.
//
// GATHERED OFF THE SAND (scrapeTicks, scraper; Scrape, from MapComponentTick beside Stain). On the day the slick
// comes ashore, and only that day, the stained sand can be scraped by hand. There is no order for it: send a
// colonist to stand on the stain (within a cell and a half of its middle; drafting them there is the easy
// way) and they kneel to it. It is slow: about an hour of standing there, counted every 250 ticks, with
// "Scraping the sand" over their head while it goes on. Walking off starts the count again. When it is done
// one lump of ambergris is set down where they stand, and the stain goes with it: no more pleasant sand
// today or tomorrow. One stain, one lump.
//
// THE TRADER'S OWN TALE (kinWord, here; AmbergrisOffers.TraderTale, nextTale, in AmbergrisTrade.cs). A faction
// that was told of the counted circle keeps an eye out for the kin. When a trader on foot of such a faction
// is on the map, now and then (one visit in three, and not within ten days of the last time) they bring word
// back: a letter says where the kin were last seen and which way they were heading. While that word stands
// the next Devil Whale is twice as likely to come in any storm (so, on the whole, it comes sooner), and the
// word is spent when a whale arrives. No word is brought once the whale is slain, or while one is here or
// its omen is on, or while the last word still stands.
//
// THE HORN HANDED ON (callers; Teach, from Answer; in CallBack and Arrive; OS_LearnedCall). A colonist the whale
// has answered back knows the call. The next time such a one answers the song on the horn, somebody standing
// within six cells of them, awake and out of doors, learns it from them: a child first, else whoever has been
// with the colony the shortest time. The learner is pleased for five days, and the shore now has two voices
// (or three: one is taught each time). When a whale that was answered for calls back, every colonist on the
// map who knows the call takes it as meant for them, not only the one who blew; and with two voices or more
// on the shore the whale calls sooner in its passing (after 300 ticks of calm, not 500).
//
// THE SLICK DRIFTS (slickAt, slickDir, stainAt, stainDay; SlickPos, Drift and Stain from MapComponentTick; in
// DrawSlick, SlickAt and SlickLine; OS_StainedSand). The slick does not sit still. When the perfume is poured
// the wind of that day is given a heading, and every few seconds the sheen moves a little along it: some
// seven cells between morning and midnight. The finer fish and the fishers follow it, for they ask where the
// slick is now (the whale still shuns where the bottle went in). Where its middle would leave the sea it
// stops, and the shore it touched is stained: a pale patch on the sand there for the rest of that day and the
// next, and a colonist who walks within three cells of it has a small good memory of it. One stain a slick.
//
// THE COUNTED CIRCLE TOLD (AmbergrisOffers.toldFactions, Tell, offerTold, in AmbergrisTrade.cs; told in the
// bar's Finished, where the host tells the story of the old iron). Once somebody has counted the kin's circle
// (THE CIRCLE COUNTED), the host's story of the iron at the bar has that in it too. A diner of another
// faction who hears it carries it home: that faction is remembered on the map. A trader on foot of a faction
// that has been told asks after the whale's ambergris sooner (eight days after the last offer, not fifteen)
// and pays a tenth more for it (two and three quarter times its price). Trade ships hear nothing of it.
//
// THE WHALE ANSWERS BACK (hornBlower, calmCall; set in Answer and Arrive, CallBack from Passing; OS_HeardWhaleCall,
// OS_WhaleAnsweredBack). The Devil Whale that comes after the song was answered passes more gently, and a little
// way into its passing, while it is at the surface, it calls once: the song, close this time. Every colonist out
// of doors hears it and is the better for it for two days. The one who blew the horn knows what it is, wherever
// they are on the map, and keeps it for eight days. If the whale is angered before it calls, it does not call.
//
// FISHING THE SLICK (SlickLine, on the catch board; SlickOn; FisherEye.Cells_Post in FisherEye.cs, a patch on the
// game's fishing work giver). While today's slick lies on the sea the catch board says so, with the cell at its
// middle and the hours left of the day. A colonist looking for somewhere to fish is offered only the fishing
// cells that lie within the slick, when the zones have any there; when they have none, everything is as before.
//
// THE CIRCLE COUNTED (CircleDone, called in Passing where the slow circle ends; CompOldIron.circleIds, countedBy,
// circles, CircleLine, in Carcass.cs). When a whale has finished its circle off the iron's shore, every colonist
// who watched this passing is noted on the iron. One who had already watched a circle before says so aloud: a
// message and a mote, and from then on the iron's inspect text carries a line with their name and it is a little
// more beautiful (+15), once. Later circles only raise the count in that line.
//
// ANSWERING THE SONG (songAnswered, calmPass; Answer from Song, read in Arrive and InPath; OS_ShellHorn,
// OS_Leviathan_Horn, OS_AnsweredSong). When the song comes in the night, a colonist who is awake, on their feet
// and out of doors with a shell horn within fifteen cells (or carried) takes it up and answers: one long note
// back over the water. They remember having done it, and so does the sea. The next Devil Whale to pass that
// shore is a little slower to anger: what it takes for something in its path to provoke it is three tenths
// nearer, ahead and to the side. One passing, then the answer is spent. The scarred whale is not moved by it.
//
// THE SLICK (slickDay, with scentAt; DrawSlick from MapComponentUpdate; SlickAt, read by CompFishGrade; Slick.png).
// Perfume poured on the water shows. Until midnight of the day it was poured a pale sheen lies on the sea where
// the bottle went in, eighteen cells across, turning slowly, whether or not the whale is still here. And the fish
// know the smell too: a fish that is caught and first set down within nine cells of the pouring that day is a
// grade finer than it was rolled (never past legendary), with a look to match.
//
// THE IRON REMEMBERS (ironKnown, ironAt, ironBest, ironLoop; set in Arrive, used in Passing and Watchers;
// OS_WatchedWhaleKin). The old iron pulled out of the scarred whale hangs on somebody's wall, and its kin know
// it. A Devil Whale that comes by in peace while an old iron is mounted on the map slows at the point of its
// course nearest the iron and swims one slow full circle there, turning to seaward, before it goes on. Those
// who watch that passing take a stronger memory from it (+8 for five days in place of +5 for three). The
// scarred whale itself does not do this, and neither does one passing under the sea.
//
// THE SONG AT NIGHT (songDue; set in StartWake, Song from the map's tick; OS_Leviathan_Song, OS_WhaleDreamGood,
// OS_WhaleDreamBad). A Devil Whale that passed in peace is heard again, far off, in the small hours of the
// next night (between one and four): a long distant call, and a message if this map is being looked at.
// Every colonist asleep under a roof on that map dreams of it. Most take a good dream away (a small good
// mood for a day); the nervous, the volatile and the faint of heart take a bad one. Those awake, or
// sleeping in the open, only hear it. It is heard once for each peaceful passing.
//
// AMBERGRIS ON THE WATER (scentOn, scentAt; PourScent, from CompUseEffect_Perfume; in Passing and InPath). A
// bottle of perfume used by someone standing in the sea, or on a deck afloat on it, while the Devil Whale is
// passing in peace is not worn: it is poured on the water where they are. For the rest of that pass the
// whale turns aside from the place (it bends away while within twenty-two cells of it), and nothing within
// nine cells of it counts as being in the whale's path. One bottle, one place: a second bottle moves it.
// It does nothing once the whale has risen, and nothing under the sea.
//
// SCENT OF THE WHALE (Perfumed; in TakePilot, PickTarget and StartCircling). Ambergris came out of a whale,
// and one who wears the perfume made from it (the OS_Perfumed memory, six days from the bottle) smells of its
// own kind. Such a one, swimming or among the crew of a boat, can take a pilot fish with half the chance of
// being noticed (one in six, not one in three); the risen whale is slower to choose them (they count as half
// as far again away when it picks whom to turn on); and if it does turn on them, an ordinary fight is a fifth
// shorter before it breaks off. None of this moves the scarred whale, which fights to the end.
//
// THE WAKE (wakeUntil; in End, read by FishGrade.RollGrade and the catch board). Shoals follow the Devil Whale
// and feed on what it stirs up. When it leaves a map, for a day (two if it rose and fought, three if it died
// there) fish caught while the wake lasts are finer specimens: each is rolled twice and the better kept. A
// message says so when it goes, and the catch board counts down the hours.
//
// After a while, or when badly hurt, it sinks and swims away. It cannot be killed outright - grievous wounds drive
// it off. Its body is a string of hitbox segments, so every shot at any part of it lands.
using System;
using System.Collections.Generic;
using HarmonyLib;
using LudeonTK;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public class LeviathanPawn : Pawn
    {
        public override void PostApplyDamage(DamageInfo dinfo, float totalDamageDealt)
        {
            base.PostApplyDamage(dinfo, totalDamageDealt);
            LeviathanSea s = LeviathanSea.For(MapHeld);
            if (s != null) s.Hurt(dinfo);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null)
        {
            LeviathanSea s = LeviathanSea.For(MapHeld);
            if (s != null && s.active && Spawned) { if (s.scarredRun) s.Slain(); else s.Wounded(); return; }   // first time: flees; scarred: dies
            base.Kill(dinfo, exactCulprit);
        }

        public override void DeSpawn(DestroyMode mode = DestroyMode.Vanish)
        {
            LeviathanSea s = LeviathanSea.For(MapHeld);
            if (s != null) s.ClearFootprint();
            base.DeSpawn(mode);
        }
    }

    public class LeviathanSegment : Pawn
    {
        public override void PreApplyDamage(ref DamageInfo dinfo, out bool absorbed)
        {
            absorbed = true;
            LeviathanSea s = LeviathanSea.For(MapHeld);
            if (s == null) return;
            Pawn head = s.headPawn;
            if (head != null && head.Spawned && !head.Dead)
                head.TakeDamage(new DamageInfo(dinfo.Def, dinfo.Amount, dinfo.ArmorPenetrationInt, dinfo.Angle, dinfo.Instigator, null, dinfo.Weapon));
            else s.Hurt(dinfo);
        }

        public override void Kill(DamageInfo? dinfo, Hediff exactCulprit = null) { }

        public override string GetInspectString()
        {
            LeviathanSea s = LeviathanSea.For(MapHeld);
            if (s == null || s.headPawn == null) return "";
            return "Part of the Devil Whale's body. Its health: " + Mathf.RoundToInt(s.headPawn.health.summaryHealth.SummaryHealthPercent * 100f) + "%";
        }
    }

    public partial class LeviathanSea : MapComponent      // (what it does under the sea is in LeviathanDeep.cs)
    {
        public enum Mode { None, Passing, Rising, Circling, LungeWindup, Lunge, LungeRecover, Slam, Diving, StalkUnder, Erupt, Maelstrom, Dying, Frenzy, Scythe, Drag, Leap }

        public const float BodyLength = 20f;

        public bool active;
        public Mode mode;
        public int modeTick;
        public Vector3 head;
        public float heading;            // radians
        public bool ironKnown;           // THE IRON REMEMBERS: an old iron was mounted here when this one came
        public Vector3 ironAt;           // where it hangs
        float ironBest = 99999f;         // the nearest the head has come to it this pass
        public int ironLoop;             // ticks left of the slow circle (0: not begun or done; -1: done)
        float ironTurn = 1f;             // which way it circles
        public bool songDue;             // THE SONG AT NIGHT: a peaceful passing not yet sung for
        int songAfter;                   // and not before six hours after it left (not saved)

        // THE SONG AT NIGHT: in the small hours, the far call and the sleepers' dreams.
        // ANSWERING THE SONG: the first colonist out of doors with a shell horn to hand blows it.
        void Answer()
        {
            ThingDef hornDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_ShellHorn");
            if (hornDef == null) return;
            List<Thing> horns = map.listerThings.ThingsOfDef(hornDef);
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn p = col[i];
                if (p == null || p.Dead || p.Downed || !p.Awake() || p.InMentalState || p.Position.Roofed(map)) continue;
                bool has = p.inventory != null && p.inventory.innerContainer != null && p.inventory.innerContainer.Contains(hornDef);
                for (int k = 0; k < horns.Count && !has; k++)
                    if (horns[k].Spawned && !horns[k].IsForbidden(p) && horns[k].Position.InHorDistOf(p.Position, 15f)) has = true;
                if (!has) continue;
                songAnswered = true;
                hornBlower = p;
                Play("OS_Leviathan_Horn");
                MoteMaker.ThrowText(p.DrawPos, map, "Answers on the shell horn", new Color(0.75f, 0.9f, 1f), 5f);
                ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_AnsweredSong");
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                Messages.Message(p.LabelShort + " was out under the sky when the Devil Whale called, and answered it on the shell horn. The next one to pass this shore will be a little slower to anger.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                try { Teach(p); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the horn handed on: " + e, 81223677); }
                return;
            }
        }

        // THE HORN HANDED ON: those the whale has answered, and those they taught
        public List<Pawn> callers = new List<Pawn>();
        void CallersTidy()
        {
            if (callers == null) callers = new List<Pawn>();
            callers.RemoveAll(delegate(Pawn c) { return c == null || c.Dead || c.Destroyed; });
        }
        public int Voices
        {
            get
            {
                CallersTidy();
                int n = 0;
                for (int i = 0; i < callers.Count; i++) if (callers[i].Spawned && callers[i].Map == map && callers[i].Faction == Faction.OfPlayer) n++;
                return n;
            }
        }
        void Teach(Pawn blower)
        {
            CallersTidy();
            if (blower == null || !callers.Contains(blower)) return;
            Pawn learner = null; bool learnerChild = false; float learnerTime = 0f;
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn p = col[i];
                if (p == null || p == blower || p.Dead || p.Downed || !p.Awake() || callers.Contains(p)) continue;
                if (p.Position.Roofed(map) || !p.Position.InHorDistOf(blower.Position, 6f)) continue;
                bool child = p.DevelopmentalStage == DevelopmentalStage.Child;
                float time = p.records == null ? 0f : p.records.GetValue(RecordDefOf.TimeAsColonistOrColonyAnimal);
                if (learner == null || (child && !learnerChild) || (child == learnerChild && time < learnerTime)) { learner = p; learnerChild = child; learnerTime = time; }
            }
            if (learner == null) return;
            callers.Add(learner);
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_LearnedCall");
            if (th != null && learner.needs != null && learner.needs.mood != null) learner.needs.mood.thoughts.memories.TryGainMemory(th);
            MoteMaker.ThrowText(learner.DrawPos, map, "Learns the call", new Color(0.75f, 0.9f, 1f), 5f);
            Messages.Message(learner.LabelShort + " stood by while " + blower.LabelShort + " answered the Devil Whale, and has the call from them now. This shore has " + Voices + " voices: the whale that comes will call back sooner, and to each of them.", new LookTargets(learner), MessageTypeDefOf.PositiveEvent, false);
        }

        // THE SCRAPER'S NOSE
        public List<Pawn> scrapers = new List<Pawn>();
        public int noseDay = -1;
        // THE SLICK IN THE SOUP
        public int breathedPots, breathedDay = -1;
        // THE WHALE'S OWN TABLE
        public int passDay = -1;
        public bool fedAtTable;
        static bool OnShore(Building_SushiBar bar)
        {
            Map m = bar.Map;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(bar.Position, 10f, true))
            {
                if (!c.InBounds(m)) continue;
                TerrainDef t = c.GetTerrain(m);
                if (t != null && t.IsWater) return true;
            }
            return false;
        }
        public static void StockSimmered(Thing pot, Map map)
        {
            LeviathanSea sea = For(map);
            if (pot == null || sea == null || !sea.SlickOn) return;
            bool shore = false;
            foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                if (bar.Spawned && OnShore(bar)) { shore = true; break; }
            if (!shore) return;
            sea.breathedPots += Mathf.Max(1, pot.stackCount);
            if (sea.breathedDay == GenDate.DaysPassed) return;
            sea.breathedDay = GenDate.DaysPassed;
            Messages.Message("The stock simmered today took the ghost of the slick on the sea wind: it is breathed on by ambergris. The next stews made with stock will be a step finer again.", new LookTargets(pot), MessageTypeDefOf.PositiveEvent, false);
        }
        public static bool Breathe(Map map)
        {
            LeviathanSea sea = For(map);
            if (sea == null || sea.breathedPots <= 0) return false;
            sea.breathedPots--;
            return true;
        }
        public Pawn nosePawn;
        static readonly string[] compass = { "east", "north-east", "north", "north-west", "west", "south-west", "south", "south-east" };
        string Bearing(Pawn p)
        {
            Vector3 to = SlickPos;
            IntVec3 from = p.Position;
            if (p.Map != map) { Pawn ship = ShipCarrying(p); if (ship != null) from = ship.Position; }       // THE NOSE GOES TO SEA
            float dx = to.x - from.x, dz = to.z - from.z;
            if (dx * dx + dz * dz < 9f) return null;        // on top of it
            int at = Mathf.RoundToInt(Mathf.Atan2(dz, dx) * Mathf.Rad2Deg / 45f);
            return compass[((at % 8) + 8) % 8];
        }
        void Nose()
        {
            if (!SlickOn || noseDay == GenDate.DaysPassed) return;
            if (scrapers == null) scrapers = new List<Pawn>();
            scrapers.RemoveAll(delegate(Pawn c) { return c == null || c.Dead || c.Destroyed; });
            for (int i = 0; i < scrapers.Count; i++)
            {
                Pawn p = scrapers[i];
                Pawn ship = null;
                if (p.Spawned && p.Map != map) ship = ShipCarrying(p);       // THE NOSE GOES TO SEA
                if (!p.Spawned || (p.Map != map && ship == null) || p.Faction != Faction.OfPlayer || p.Downed || !p.Awake() || p.Position.Roofed(p.Map)) continue;
                noseDay = GenDate.DaysPassed; nosePawn = p; noseShip = ship;
                if (ship != null)
                {
                    string at = Bearing(p);
                    MoteMaker.ThrowText(ship.DrawPos, map, at == null ? "Smells ambergris, close" : "Smells ambergris to the " + at, new Color(0.95f, 0.9f, 0.7f), 5f);
                    Messages.Message(p.LabelShort + " has caught the smell of ambergris from the deck of " + ship.LabelShort + ": there is a slick on the water" + (at == null ? ", close by her." : ", to the " + at + " of her.") + " She can steer straight for it.", new LookTargets(ship), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
                string way = Bearing(p);
                MoteMaker.ThrowText(p.DrawPos, map, way == null ? "Smells ambergris, close" : "Smells ambergris to the " + way, new Color(0.95f, 0.9f, 0.7f), 5f);
                Messages.Message(p.LabelShort + " knows the smell from scraping the sand, and has caught it on the wind: there is a slick of ambergris on the water" + (way == null ? ", close by." : ", to the " + way + " of where they stand."), new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
        }
        // THE NOSE GOES TO SEA
        public Pawn noseShip;
        // The colony ship on this map whose deck (or hold) has this colonist aboard, or null.
        Pawn ShipCarrying(Pawn p)
        {
            if (p == null) return null;
            if (noseShip != null && !noseShip.Destroyed && noseShip.Spawned && noseShip.Map == map && ShipSpawner.CrewOf(noseShip).Contains(p)) return noseShip;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn s = all[i];
                if (s.Faction != Faction.OfPlayer || !Mover.IsVehicle(s)) continue;
                if (ShipSpawner.CrewOf(s).Contains(p)) return s;
            }
            return null;
        }
        public static IEnumerable<Gizmo> NoseGizmos(Pawn ship)
        {
            if (ship == null || !ship.Spawned || ship.Faction != Faction.OfPlayer) yield break;
            LeviathanSea sea = For(ship.Map);
            if (sea == null || !sea.SlickOn || sea.noseDay != GenDate.DaysPassed || sea.nosePawn == null || sea.nosePawn.Dead) yield break;
            if (!ShipSpawner.CrewOf(ship).Contains(sea.nosePawn)) yield break;
            ThingDef amber = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Ambergris");
            Pawn nose = sea.nosePawn;
            yield return new Command_Action
            {
                defaultLabel = "Steer for the slick",
                defaultDesc = nose.LabelShort + " has the smell of ambergris from the deck. Sail straight to where the slick lies now, or the nearest water this hull fits there.",
                icon = amber != null && amber.uiIcon != null ? amber.uiIcon : TexCommand.Install,
                action = delegate
                {
                    if (!sea.SlickOn) { Messages.Message("The smell is gone: the slick has broken up.", MessageTypeDefOf.RejectInput, false); return; }
                    IntVec3 to = sea.SlickPos.ToIntVec3();
                    to.y = 0;
                    PirateShips.Sail(ship, to.ClampInsideMap(ship.Map));
                    MoteMaker.ThrowText(ship.DrawPos, ship.Map, "Following " + nose.LabelShort + "'s nose", new Color(0.95f, 0.9f, 0.7f), 4f);
                }
            };
        }
        // for the catch board, under the slick's line
        public string NoseLine()
        {
            if (!SlickOn || noseDay != GenDate.DaysPassed || nosePawn == null || !nosePawn.Spawned) return null;
            if (nosePawn.Map != map)
            {
                Pawn ship = ShipCarrying(nosePawn);
                if (ship == null) return null;
                string from = Bearing(nosePawn);
                return "By " + nosePawn.LabelShort + "'s nose, from the deck of " + ship.LabelShort + ", the slick lies " + (from == null ? "close by her." : "to the " + from + " of her.");
            }
            string way = Bearing(nosePawn);
            return "By " + nosePawn.LabelShort + "'s nose the slick lies " + (way == null ? "close by them." : "to the " + way + " of them.")
                + (noseLumpDay == GenDate.DaysPassed && noseLumps > 0 ? " Following it, they have brought up " + noseLumps + (noseLumps == 1 ? " lump" : " lumps") + " of ambergris on the line today." : "");
        }

        // THE SPARED SHIP'S WAKE
        public List<Pawn> wakeShips = new List<Pawn>();
        public int wakeDay = -1;
        public bool wakeTold;
        Pawn WakeShipFor(Pawn p)
        {
            if (p == null || wakeShips == null || wakeDay != GenDate.DaysPassed) return null;
            for (int i = 0; i < wakeShips.Count; i++)
            {
                Pawn s = wakeShips[i];
                if (s == null || s.Destroyed || !s.Spawned || s.Map != map) continue;
                if (p.Spawned && p.Map == map && p.Position.InHorDistOf(s.Position, 8f)) return s;
                List<Pawn> crew = ShipSpawner.CrewOf(s);
                if (crew != null && crew.Contains(p)) return s;
            }
            return null;
        }
        public void WakeCatch(Pawn p, List<Thing> got)
        {
            if (got == null || got.Count == 0 || !p.Spawned) return;
            Pawn ship = WakeShipFor(p);
            if (ship == null || !Rand.Chance(0.25f)) return;
            Thing first = null;
            for (int i = 0; i < got.Count; i++) if (got[i] != null && got[i].TryGetComp<CompFishGrade>() != null) { first = got[i]; break; }
            if (first == null) return;
            Thing more = ThingMaker.MakeThing(first.def, first.Stuff);
            more.stackCount = Mathf.Max(1, first.stackCount);
            if (!GenPlace.TryPlaceThing(more, p.Position, map, ThingPlaceMode.Near)) return;
            MoteMaker.ThrowText(p.DrawPos, map, "Fish in the ship's wake", new Color(0.75f, 0.9f, 1f), 3.5f);
            if (wakeKindDay != GenDate.DaysPassed) { wakeKindDay = GenDate.DaysPassed; wakeKinds.Clear(); }      // THE WAKE'S CATCH AT THE BAR
            if (!wakeKinds.Contains(first.def)) wakeKinds.Add(first.def);
            if (wakeTold) return;
            wakeTold = true;
            Messages.Message("The fish the Devil Whale stirred up as it turned aside from " + ship.LabelShort + " are trailing after the ship. " + p.LabelShort + " has brought up a second fish beside the first: fishing near the ship today, one catch in four comes double.", new LookTargets(more), MessageTypeDefOf.PositiveEvent, false);
        }
        // THE HORN THAT WAS NOT BLOWN
        public bool silentPass;
        public int tornNets;
        bool SilentTarget(out Vector2 at)
        {
            at = Vector2.zero;
            var nets = new List<Building_FishingNet>();
            foreach (Building_FishingNet n in map.listerBuildings.AllBuildingsColonistOfClass<Building_FishingNet>()) nets.Add(n);
            if (nets.Count > 0)
            {
                Building_FishingNet pick = nets.RandomElement();
                at = new Vector2(pick.Position.x + 0.5f, pick.Position.z + 0.5f);
                return true;
            }
            List<Pawn> col = new List<Pawn>(map.mapPawns.FreeColonistsSpawned);
            if (col.Count == 0) return false;
            Pawn p = col.RandomElement();
            int cells = GenRadial.NumCellsInRadius(Mathf.Min(50f, GenRadial.MaxRadialPatternRadius - 1f));
            for (int i = 0; i < cells; i++)
            {
                IntVec3 c = p.Position + GenRadial.RadialPattern[i];
                if (!c.InBounds(map)) continue;
                TerrainDef t = c.GetTerrain(map);
                if (t == null || !t.IsWater) continue;
                at = new Vector2(c.x + 0.5f, c.z + 0.5f);
                return true;
            }
            return false;
        }
        void TearNets()
        {
            var torn = new List<Building_FishingNet>();
            foreach (Building_FishingNet n in map.listerBuildings.AllBuildingsColonistOfClass<Building_FishingNet>())
            {
                float dx = n.Position.x + 0.5f - head.x, dz = n.Position.z + 0.5f - head.z;
                if (dx * dx + dz * dz <= 4.5f * 4.5f) torn.Add(n);
            }
            for (int i = 0; i < torn.Count; i++)
            {
                if (torn[i].Destroyed) continue;
                IntVec3 at = torn[i].Position;
                Map netMap = torn[i].Map;
                torn[i].Destroy(DestroyMode.KillFinalize);
                tornNets++;
                try         // MENDING THE NETS (FishingNet.cs): the wreck stays, to be mended
                {
                    ThingDef wreck = DefDatabase<ThingDef>.GetNamedSilentFail("OS_WhaleTornNet");
                    if (wreck != null && netMap != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(wreck), at, netMap, ThingPlaceMode.Near);
                }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the whale-torn net: " + e, 81223911); }
                MoteMaker.ThrowText(at.ToVector3Shifted(), map, "Net torn", new Color(1f, 0.5f, 0.4f), 4f);
                if (tornNets == 1) Messages.Message("The Devil Whale has torn through the colony's fishing nets on its way in. It remembers the silence. What is left of them can be mended at a crafting spot or a tailoring bench, and a net the whale has torn, once mended, is a better net.", new TargetInfo(at, map), MessageTypeDefOf.NegativeEvent, false);
            }
        }
        // THE WAKE'S CATCH AT THE BAR
        public List<ThingDef> wakeKinds = new List<ThingDef>();
        public int wakeKindDay = -1;
        public bool WakeKindToday(ThingDef fish)
        {
            return fish != null && wakeKindDay == GenDate.DaysPassed && wakeKinds != null && wakeKinds.Contains(fish);
        }
        // FOLLOWING THE NOSE
        public int noseLumps;
        public int noseLumpDay = -1;
        public const int NoseLumpsADay = 2;
        public bool Following(Pawn p)
        {
            if (p == null || !SlickOn || noseDay != GenDate.DaysPassed || nosePawn != p || !p.Spawned || p.Map != map) return false;
            Vector3 at = SlickPos;
            float dx = p.Position.x + 0.5f - at.x, dz = p.Position.z + 0.5f - at.z;
            return dx * dx + dz * dz <= 100f;
        }
        public void FollowedCatch(Pawn p, List<Thing> got)
        {
            if (got == null || !Following(p)) return;
            bool finer = false;
            for (int i = 0; i < got.Count; i++)
            {
                CompFishGrade c = got[i] == null ? null : got[i].TryGetComp<CompFishGrade>();
                if (c == null || c.grade >= FishGrade.Legendary) continue;
                c.grade = FishGrade.Clamp(c.grade) + 1;
                c.look = FishGrade.RollLook(c.grade);
                finer = true;
            }
            if (noseLumpDay != GenDate.DaysPassed) { noseLumpDay = GenDate.DaysPassed; noseLumps = 0; }
            ThingDef amber = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Ambergris");
            if (amber != null && noseLumps < NoseLumpsADay && Rand.Chance(1f / 3f))
            {
                Thing lump = ThingMaker.MakeThing(amber);
                lump.stackCount = 1;
                if (GenPlace.TryPlaceThing(lump, p.Position, map, ThingPlaceMode.Near))
                {
                    noseLumps++;
                    MoteMaker.ThrowText(p.DrawPos, map, "Ambergris on the line", new Color(0.95f, 0.9f, 0.7f), 5f);
                    Messages.Message(p.LabelShort + " followed the smell to where the slick is thickest, and a lump of ambergris came up tangled in the line with the catch.", new LookTargets(lump), MessageTypeDefOf.PositiveEvent, false);
                    return;
                }
            }
            if (finer) MoteMaker.ThrowText(p.DrawPos, map, "Following the nose", new Color(0.95f, 0.9f, 0.7f), 3f);
        }

        // WORD SENT AHEAD
        void WordAhead()
        {
            if (!kinWord || songAnswered || WhaleAbout) return;
            if (HornChosenValid) return;                    // THE HORN AT THE BOARD: the chosen one blows it, nobody else
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 19 || hour > 21) return;
            ThingDef hornDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_ShellHorn");
            if (hornDef == null) return;
            List<Thing> horns = map.listerThings.ThingsOfDef(hornDef);
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn p = col[i];
                if (p == null || p.Dead || p.Downed || !p.Awake() || p.InMentalState || p.Position.Roofed(map)) continue;
                bool has = p.inventory != null && p.inventory.innerContainer != null && p.inventory.innerContainer.Contains(hornDef);
                for (int k = 0; k < horns.Count && !has; k++)
                    if (horns[k].Spawned && !horns[k].IsForbidden(p) && horns[k].Position.InHorDistOf(p.Position, 15f)) has = true;
                if (!has) continue;
                songAnswered = true;
                hornBlower = p;
                Play("OS_Leviathan_Horn");
                MoteMaker.ThrowText(p.DrawPos, map, "Blows the shell horn out to sea", new Color(0.75f, 0.9f, 1f), 5f);
                Messages.Message("The traders said the kin were near, and at dusk " + p.LabelShort + " blew the shell horn out to sea to say the shore knows it. The whale that word brings will pass calm.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                try { Teach(p); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] word sent ahead, the call learned: " + e, 81223708); }
                return;
            }
        }
        // for the catch board: the traders' word of the kin, while it stands
        public string KinLine()
        {
            if (!kinWord || WhaleAbout) return null;
            if (!songAnswered && HornChosenValid) return "The traders' word is that the kin are near. " + hornChosen.LabelShort + " is to blow the shell horn from the shore at dusk."       // THE HORN AT THE BOARD
                + (hornMissed >= 2 ? " They have been kept from it " + hornMissed + " dusks running (" + (hornWhy.NullOrEmpty() ? "they could not get to the shore" : hornWhy) + "): the order can be handed on." : "");
            return songAnswered ? "The traders' word is that the kin are near. The shell horn has been blown from the shore: the whale that comes will pass calm."
                                : "The traders' word is that the kin are near. A shell horn blown out of doors at dusk will be heard.";
        }

        // THE HORN AT THE BOARD
        public Pawn hornChosen;
        public bool CanChooseHorn { get { return kinWord && !songAnswered && !WhaleAbout; } }
        public void ChooseHorn(Pawn p)
        {
            if (p == null || !CanChooseHorn) return;
            hornChosen = p;
            hornMissed = 0; hornWhy = null;     // THE HORN AT THE BOARD'S COST
            Messages.Message(p.LabelShort + " is to blow the shell horn out to sea at dusk, from the shore.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }
        // THE HORN AT THE BOARD'S COST
        public int hornMissed, hornMissDay = -1, hornWatchDay = -1;
        public string hornWhy;
        public bool HornStalled { get { return CanChooseHorn && HornChosenValid && hornMissed >= 2; } }
        public void HandHornOn()
        {
            if (!HornStalled) return;
            ThingDef hornDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_ShellHorn");
            List<Thing> horns = hornDef == null ? new List<Thing>() : map.listerThings.ThingsOfDef(hornDef);
            Pawn best = null; float bestD = float.MaxValue;
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn c = col[i];
                if (c == hornChosen || c.Downed || c.Drafted || c.InMentalState) continue;
                float d = 1e6f;
                if (c.inventory != null && c.inventory.innerContainer != null && hornDef != null && c.inventory.innerContainer.Contains(hornDef)) d = 0f;
                else
                    for (int k = 0; k < horns.Count; k++)
                        if (horns[k].Spawned && !horns[k].IsForbidden(c) && c.CanReach(horns[k], PathEndMode.Touch, Danger.Some)) d = Mathf.Min(d, horns[k].Position.DistanceToSquared(c.Position));
                if (!c.Awake()) d += 1e5f;
                if (d < bestD) { bestD = d; best = c; }
            }
            if (best == null) { Messages.Message("There is nobody else free to take the horn.", MessageTypeDefOf.RejectInput, false); return; }
            Pawn was = hornChosen;
            ChooseHorn(best);
            Messages.Message(was.LabelShort + " has handed the horn order on to " + best.LabelShort + ".", new LookTargets(best), MessageTypeDefOf.NeutralEvent, false);
        }
        bool HornChosenValid
        {
            get { return hornChosen != null && !hornChosen.Dead && !hornChosen.Destroyed && hornChosen.Faction == Faction.OfPlayer; }
        }
        IntVec3 ShoreNear(IntVec3 from)
        {
            foreach (IntVec3 c in GenRadial.RadialCellsAround(from, 50f, true))
            {
                if (!c.InBounds(map) || !c.Standable(map) || Sea.IsSeaWater(c, map) || c.Roofed(map)) continue;
                for (int k = 0; k < 4; k++)
                {
                    IntVec3 n = c + GenAdj.CardinalDirections[k];
                    if (n.InBounds(map) && Sea.IsSeaWater(n, map)) return c;
                }
            }
            return IntVec3.Invalid;
        }
        void HornOrder()
        {
            if (hornChosen == null) return;
            if (!CanChooseHorn || !HornChosenValid) { hornChosen = null; return; }
            Pawn p = hornChosen;
            int hour = GenLocalDate.HourOfDay(map);
            int today = GenDate.DaysPassed;
            if (hour >= 22 && hornWatchDay == today && hornMissDay != today)      // THE HORN AT THE BOARD'S COST: this dusk went by
            {
                hornMissDay = today;
                hornMissed++;
                if (hornMissed == 2) Messages.Message(p.LabelShort + " has been kept from blowing the horn two dusks running (" + (hornWhy.NullOrEmpty() ? "they could not get to the shore" : hornWhy) + "). The catch board can hand the order on.", new LookTargets(p), MessageTypeDefOf.CautionInput, false);
            }
            if (hour < 19 || hour > 21) return;
            hornWatchDay = today;
            if (!p.Spawned || p.Map != map) { hornWhy = "away from here"; return; }
            if (p.Downed) { hornWhy = "downed"; return; }
            if (p.Drafted) { hornWhy = "drafted"; return; }
            if (p.InMentalState) { hornWhy = "not in their right mind"; return; }
            if (!p.Awake()) { hornWhy = "asleep"; return; }
            ThingDef hornDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_ShellHorn");
            if (hornDef == null) return;
            bool carried = p.inventory != null && p.inventory.innerContainer != null && p.inventory.innerContainer.Contains(hornDef);
            if (!carried)
            {
                if (p.CurJobDef == JobDefOf.TakeInventory) return;
                Thing horn = null; float best = float.MaxValue;
                List<Thing> horns = map.listerThings.ThingsOfDef(hornDef);
                for (int i = 0; i < horns.Count; i++)
                {
                    Thing h = horns[i];
                    if (h == null || !h.Spawned || h.IsForbidden(p) || !p.CanReserveAndReach(h, PathEndMode.Touch, Danger.Some)) continue;
                    float d = h.Position.DistanceToSquared(p.Position);
                    if (d < best) { best = d; horn = h; }
                }
                if (horn == null) { hornWhy = "no shell horn to be had"; return; }
                Job take = JobMaker.MakeJob(JobDefOf.TakeInventory, horn);
                take.count = 1;
                p.jobs.TryTakeOrderedJob(take, JobTag.Misc);
                return;
            }
            IntVec3 shore = ShoreNear(p.Position);
            if (!shore.IsValid) { hornWhy = "no shore to blow it from"; return; }
            if (!p.Position.InHorDistOf(shore, 2.5f))
            {
                if (p.CurJobDef == JobDefOf.Goto) return;
                Job go = JobMaker.MakeJob(JobDefOf.Goto, shore);
                p.jobs.TryTakeOrderedJob(go, JobTag.Misc);
                return;
            }
            hornChosen = null;
            songAnswered = true;
            hornBlower = p;
            Play("OS_Leviathan_Horn");
            MoteMaker.ThrowText(p.DrawPos, map, "Blows the shell horn from the shore", new Color(0.75f, 0.9f, 1f), 5f);
            Messages.Message("As the board ordered, " + p.LabelShort + " took a shell horn down to the shore at dusk and blew it out to sea. The whale the traders' word brings will pass calm.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
            try { Teach(p); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the horn at the board, the call learned: " + e, 81223744); }
        }

        // THE CALL AT SEA
        public List<Pawn> deckCalm = new List<Pawn>();     // ships this whale passes calm
        public List<Pawn> deckUsed = new List<Pawn>();     // ships that have had their call this voyage
        bool DeckCall(Pawn ship)
        {
            if (deckCalm == null) deckCalm = new List<Pawn>();
            if (deckUsed == null) deckUsed = new List<Pawn>();
            if (deckCalm.Contains(ship)) return true;
            deckUsed.RemoveAll(delegate(Pawn s) { return s == null || s.Destroyed || !s.Spawned || s.Map != map; });
            if (scarredRun || ship.Faction != Faction.OfPlayer || deckUsed.Contains(ship) || callers == null) return false;
            List<Pawn> crew = ShipSpawner.CrewOf(ship);
            if (crew == null) return false;
            Pawn blower = null;
            for (int i = 0; i < crew.Count; i++)
                if (crew[i] != null && !crew[i].Dead && !crew[i].Downed && callers.Contains(crew[i])) { blower = crew[i]; break; }
            if (blower == null) return false;
            deckCalm.Add(ship); deckUsed.Add(ship);
            if (wakeShips == null || wakeDay != GenDate.DaysPassed) { wakeShips = new List<Pawn>(); wakeDay = GenDate.DaysPassed; wakeTold = false; }      // THE SPARED SHIP'S WAKE
            if (!wakeShips.Contains(ship)) wakeShips.Add(ship);
            Play("OS_Leviathan_Horn");
            MoteMaker.ThrowText(ship.DrawPos, map, blower.LabelShort + " blows the call from the deck", new Color(0.75f, 0.9f, 1f), 5f);
            Messages.Message("The Devil Whale was bearing down on " + ship.LabelShort + " when " + blower.LabelShort + " blew the whale's call from the deck. It has turned its eye from the ship and will pass it by. That will not work twice this voyage.", new LookTargets(ship), MessageTypeDefOf.PositiveEvent, false);
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CalledFromDeck");
            if (th != null)
                for (int i = 0; i < crew.Count; i++)
                    if (crew[i] != null && crew[i].needs != null && crew[i].needs.mood != null) crew[i].needs.mood.thoughts.memories.TryGainMemory(th);
            return true;
        }

        // THE CALL ACROSS THE WATER: travellers already called this journey
        public List<Pawn> calledAway = new List<Pawn>();
        void CallAcross()
        {
            CallersTidy();
            if (calledAway == null) calledAway = new List<Pawn>();
            calledAway.RemoveAll(delegate(Pawn c) { return c == null || c.Dead || c.Destroyed || (c.Spawned && c.Map == map); });
            if (active || callers.Count < 2) return;
            int hour = GenLocalDate.HourOfDay(map);
            if (hour < 19 || hour > 21) return;
            Pawn home = null;
            for (int i = 0; i < callers.Count; i++)
            {
                Pawn c = callers[i];
                if (c.Spawned && c.Map == map && c.Faction == Faction.OfPlayer && !c.Downed && c.Awake() && !c.Position.Roofed(map)) { home = c; break; }
            }
            if (home == null) return;
            ThoughtDef far = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_CallAcrossWater");
            for (int i = 0; i < callers.Count; i++)
            {
                Pawn t = callers[i];
                if (t == home || t.Spawned || t.Faction != Faction.OfPlayer || calledAway.Contains(t)) continue;
                Caravan van = t.GetCaravan();
                if (van == null || !van.IsPlayerControlled) continue;
                calledAway.Add(t);
                if (far != null)
                {
                    if (t.needs != null && t.needs.mood != null) t.needs.mood.thoughts.memories.TryGainMemory(far, home);
                    if (home.needs != null && home.needs.mood != null) home.needs.mood.thoughts.memories.TryGainMemory(far, t);
                }
                MoteMaker.ThrowText(home.DrawPos, map, "Calls across the water", new Color(0.75f, 0.9f, 1f), 5f);
                Messages.Message(home.LabelShort + " blew the whale's call out over the water at dusk, and " + t.LabelShort + ", away with " + van.Label + ", heard it and answered. Each knows the other is well.", new LookTargets(home), MessageTypeDefOf.PositiveEvent, false);
                return;                     // one traveller an evening
            }
        }

        // THE WHALE ANSWERS BACK: one call, close, from the whale that was answered for.
        void CallBack()
        {
            Play("OS_Leviathan_Song");
            ThoughtDef heard = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_HeardWhaleCall");
            ThoughtDef mine = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WhaleAnsweredBack");
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            int n = 0;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn p = col[i];
                if (p == null || p.Dead || p == hornBlower || p.needs == null || p.needs.mood == null) continue;
                if (p.Downed || !p.Awake() || p.Position.Roofed(map)) continue;
                if (heard != null) p.needs.mood.thoughts.memories.TryGainMemory(heard);
                n++;
            }
            Pawn b = hornBlower;
            hornBlower = null;
            bool told = b != null && !b.Dead && b.Spawned && b.Map == map && b.needs != null && b.needs.mood != null;
            if (told)
            {
                if (mine != null) b.needs.mood.thoughts.memories.TryGainMemory(mine);
                MoteMaker.ThrowText(b.DrawPos, map, "It answered", new Color(0.75f, 0.9f, 1f), 5f);
                // THE HORN HANDED ON: it is remembered, and the others who know the call take it as theirs too
                CallersTidy();
                if (!callers.Contains(b)) callers.Add(b);
                for (int i = 0; i < callers.Count; i++)
                {
                    Pawn c = callers[i];
                    if (c == b || !c.Spawned || c.Map != map || c.needs == null || c.needs.mood == null) continue;
                    if (mine != null) c.needs.mood.thoughts.memories.TryGainMemory(mine);
                    MoteMaker.ThrowText(c.DrawPos, map, "It answered", new Color(0.75f, 0.9f, 1f), 5f);
                }
            }
            Messages.Message("The Devil Whale calls once as it passes, close in: the song, as it was heard in the night." + (told ? " " + b.LabelShort + ", who answered it on the horn, knows who that was for." : "") + (n > 0 ? " " + n + (n == 1 ? " colonist" : " colonists") + " out of doors heard it." : ""), told ? new LookTargets(b) : LookTargets.Invalid, MessageTypeDefOf.PositiveEvent, false);
        }

        void Song()
        {
            int h = GenLocalDate.HourOfDay(map);
            if (h < 1 || h >= 4) return;
            songDue = false;
            Play("OS_Leviathan_Song");
            ThoughtDef good = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WhaleDreamGood");
            ThoughtDef bad = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WhaleDreamBad");
            TraitDef nerves = DefDatabase<TraitDef>.GetNamedSilentFail("Nerves");
            TraitDef wimp = DefDatabase<TraitDef>.GetNamedSilentFail("Wimp");
            int dreamt = 0, ill = 0;
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < col.Count; i++)
            {
                Pawn p = col[i];
                if (p == null || p.Dead || p.Awake() || !p.Position.Roofed(map) || p.needs == null || p.needs.mood == null) continue;
                bool uneasy = false;
                if (p.story != null && p.story.traits != null)
                    uneasy = (nerves != null && p.story.traits.DegreeOfTrait(nerves) < 0) || (wimp != null && p.story.traits.HasTrait(wimp));
                ThoughtDef th = uneasy ? bad : good;
                if (th == null) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(th);
                dreamt++; if (uneasy) ill++;
            }
            try { Answer(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] answering the song: " + e, 81223622); }
            if (Find.CurrentMap == map)
                Messages.Message("Far out in the dark the Devil Whale is calling, a long way off and going away." + (dreamt > 0 ? " " + dreamt + (dreamt == 1 ? " sleeper dreams" : " sleepers dream") + " of it" + (ill > 0 ? " (" + ill + " uneasily)." : ".") : ""), MessageTypeDefOf.NeutralEvent, false);
        }

        public bool songAnswered;        // ANSWERING THE SONG: somebody answered; the next to pass will know
        Pawn hornBlower;                 // THE WHALE ANSWERS BACK: who answered the song
        int calmCall;                    // ticks of calm passing left before it calls (0: not due, or done)
        public bool calmPass;            // this one was answered for: slower to anger
        public int slickDay = -1;        // THE SLICK: the day (days passed) perfume was poured at scentAt
        // THE SLICK DRIFTS: where the slick is now, its heading in degrees, and the shore it stained and when
        public Vector3 slickAt;
        public float slickDir;
        public IntVec3 stainAt = IntVec3.Invalid;
        public int stainDay = -1;
        public Vector3 SlickPos { get { return slickAt.x == 0f && slickAt.z == 0f ? scentAt : slickAt; } }
        public bool StainOn { get { return stainDay >= 0 && stainAt.IsValid && GenDate.DaysPassed - stainDay <= 1; } }
        // GATHERED OFF THE SAND
        int scrapeTicks;
        public int scrapedDay = -1;         // the day's slick has been scraped off the sand: it does not drift ashore again
        Pawn scraper;
        const int ScrapeNeed = 2500;
        void Scrape()
        {
            if (!StainOn || stainDay != GenDate.DaysPassed) { scrapeTicks = 0; scraper = null; return; }
            Pawn at = null;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p == null || p.Downed || p.Dead || !p.Awake() || p.InMentalState || !p.Position.InHorDistOf(stainAt, 1.5f)) continue;
                if (p.pather != null && p.pather.Moving) continue;
                if (p == scraper) { at = p; break; }
                if (at == null) at = p;
            }
            if (at == null) { scrapeTicks = 0; scraper = null; return; }
            if (at != scraper) { scraper = at; scrapeTicks = 0; }
            scrapeTicks += 250;
            if (scrapeTicks < ScrapeNeed)
            {
                MoteMaker.ThrowText(at.DrawPos, map, "Scraping the sand (" + (100 * scrapeTicks / ScrapeNeed) + "%)", new Color(0.95f, 0.9f, 0.7f), 3f);
                return;
            }
            ThingDef amber = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Ambergris");
            IntVec3 where = at.Position;
            scrapeTicks = 0; scraper = null;
            scrapedDay = GenDate.DaysPassed; stainDay = -1; stainAt = IntVec3.Invalid;
            if (amber == null) return;
            Thing lump = ThingMaker.MakeThing(amber);
            lump.stackCount = 1;
            GenPlace.TryPlaceThing(lump, where, map, ThingPlaceMode.Near);
            if (at.skills != null) at.skills.Learn(SkillDefOf.Plants, 200f, false, false);
            if (scrapers == null) scrapers = new List<Pawn>();
            if (!scrapers.Contains(at)) scrapers.Add(at);       // THE SCRAPER'S NOSE
            Messages.Message(at.LabelShort + " has scraped the stained sand clean and got a small lump of ambergris out of it. The stain is gone with it.", new LookTargets(lump), MessageTypeDefOf.PositiveEvent, false);
        }

        void Drift()
        {
            if (slickDay != GenDate.DaysPassed) return;
            if (slickAt.x == 0f && slickAt.z == 0f) slickAt = scentAt;
            if (stainDay == slickDay || scrapedDay == slickDay) return;         // it has come ashore and stopped (or been scraped up)
            float rad = slickDir * Mathf.Deg2Rad;
            Vector3 next = slickAt + new Vector3(Mathf.Cos(rad), 0f, Mathf.Sin(rad)) * 0.03f;
            IntVec3 cell = next.ToIntVec3();
            if (cell.InBounds(map) && Sea.IsSeaWater(cell, map)) { slickAt = next; return; }
            if (!cell.InBounds(map)) { slickDir += 180f; return; }      // the edge of the map: it turns back
            stainAt = cell;
            stainDay = slickDay;
            Messages.Message("The slick of ambergris has drifted ashore. The sand it touched is stained and smells of it: pleasant to walk on, today and tomorrow. Today only, a colonist left standing on it for an hour will scrape a lump of ambergris out of it, and the stain with it.", new LookTargets(cell, map), MessageTypeDefOf.PositiveEvent, false);
        }

        void Stain()
        {
            if (!StainOn) return;
            ThoughtDef good = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_StainedSand");
            if (good == null) return;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p == null || p.needs == null || p.needs.mood == null || !p.Position.InHorDistOf(stainAt, 2.9f)) continue;
                p.needs.mood.thoughts.memories.TryGainMemory(good);
            }
        }
        public bool scentOn;             // AMBERGRIS ON THE WATER: perfume lies on the sea this pass,
        public Vector3 scentAt;          // here

        // AMBERGRIS ON THE WATER: pour a bottle where this one stands. False if it is not the time or place.
        public bool PourScent(Pawn by)
        {
            if (!active || mode != Mode.Passing || Under || by == null || !by.Spawned) return false;
            Vector3 at = Decks.SeaPos(by);
            IntVec3 cell = at.ToIntVec3();
            if (!cell.InBounds(map) || !Sea.IsSeaWater(cell, map)) return false;
            scentOn = true;
            slickDay = GenDate.DaysPassed;
            scentAt = new Vector3(at.x, 0f, at.z);
            slickAt = scentAt;
            slickDir = Rand.Range(0f, 360f);
            MoteMaker.ThrowText(by.DrawPos, by.Map, "Perfume on the water", new Color(1f, 0.9f, 0.6f), 5f);
            Messages.Message(by.LabelShort + " has poured a bottle of ambergris perfume on the sea. The Devil Whale knows the smell, and will give that water a wide berth for the rest of its pass.", new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
            return true;
        }
        public float speed;
        public Vector3 goal;
        public Thing target;
        public Vector3 orbit;
        public int orbitDir = 1;
        public int nextAttack, fightEnd, nextCall, noTargetTicks;
        public Vector3 lungeDir;
        public float lungeTravel;
        public float surface, jaw, tail;  // visual: 0 = head only .. 1 = half the body; maw open; flukes raised
        public float surfaceTarget, jawTarget, tailTarget;
        public bool announced, roseOnce;
        public bool scarredRun;                  // it came back: scarred, and this time it fights to the death
        public int fightStart = -1;              // when it rose to fight
        public Vector3 breachAt;
        public List<Geyser> geysers = new List<Geyser>();
        public List<Shockwave> rings = new List<Shockwave>();
        public float Rage { get { if (!scarredRun || headPawn == null || headPawn.health == null) return 0f; return Mathf.Clamp01(1f - headPawn.health.summaryHealth.SummaryHealthPercent); } }
        float Might { get { return 1f + 1.6f * Rage; } }
        public List<Vector3> trail = new List<Vector3>();
        public Pawn headPawn;
        public List<Pawn> segs = new List<Pawn>();
        HashSet<int> lungeHit = new HashSet<int>();
        bool partsChecked;

        static readonly Dictionary<int, LeviathanSea> byMap = new Dictionary<int, LeviathanSea>();

        public LeviathanSea(Map map) : base(map) { }

        public static LeviathanSea For(Map map)
        {
            if (map == null) return null;
            LeviathanSea s;
            if (byMap.TryGetValue(map.uniqueID, out s) && s.map == map) return s;
            s = map.GetComponent<LeviathanSea>();
            if (s != null) byMap[map.uniqueID] = s;
            return s;
        }

        public static void Patch(Harmony h, List<string> notes)
        {
            try
            {
                System.Reflection.MethodInfo stays = AccessTools.Method(AccessTools.TypeByName("RimWorldWaves.WavesApi"), "AddStaysInWater");
                if (stays != null) { Func<Pawn, bool> f = IsPart; stays.Invoke(null, new object[] { f }); }
                h.Patch(AccessTools.Method(typeof(ReachabilityImmediate), "CanReachImmediate",
                    new[] { typeof(IntVec3), typeof(LocalTargetInfo), typeof(Map), typeof(PathEndMode), typeof(Pawn) }), null,
                    new HarmonyMethod(typeof(LeviathanSea), "Reach_Post"));
                notes.Add("Devil Whale: lurking");
            }
            catch (Exception e) { Log.Error("[Open Seas] leviathan setup: " + e); notes.Add("Devil Whale: FAILED"); }
        }

        public static bool IsPart(Thing t) { return t is LeviathanPawn || t is LeviathanSegment || t is FeederPart || t is CrabPart; }   // the Feeder's body and the crab's too

        public override void FinalizeInit() { byMap[map.uniqueID] = this; }

        public override void ExposeData()
        {
            Scribe_Values.Look(ref active, "active");
            Scribe_Values.Look(ref watchDay, "watchDay", -1);
            Scribe_Collections.Look(ref taleFactions, "taleFactions", LookMode.Reference);
            Scribe_Collections.Look(ref taleDays, "taleDays", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (taleFactions == null) taleFactions = new List<Faction>();
                if (taleDays == null) taleDays = new List<int>();
                for (int ti = taleFactions.Count - 1; ti >= 0; ti--) if (taleFactions[ti] == null) { taleFactions.RemoveAt(ti); if (ti < taleDays.Count) taleDays.RemoveAt(ti); }
                while (taleDays.Count < taleFactions.Count) taleDays.Add(GenDate.DaysPassed);
                while (taleDays.Count > taleFactions.Count) taleDays.RemoveAt(taleDays.Count - 1);
            }
            Scribe_Values.Look(ref mode, "mode");
            Scribe_Values.Look(ref modeTick, "modeTick");
            Scribe_Values.Look(ref head, "head");
            Scribe_Values.Look(ref heading, "heading");
            Scribe_Values.Look(ref scentOn, "scentOn");
            Scribe_Values.Look(ref slickDay, "slickDay", -1);
            Scribe_Values.Look(ref slickAt, "slickAt");
            Scribe_Values.Look(ref slickDir, "slickDir");
            Scribe_Values.Look(ref stainAt, "stainAt", IntVec3.Invalid);
            Scribe_Values.Look(ref stainDay, "stainDay", -1);
            Scribe_Values.Look(ref scrapedDay, "scrapedDay", -1);
            Scribe_Values.Look(ref songAnswered, "songAnswered");
            Scribe_Values.Look(ref calmPass, "calmPass");
            Scribe_References.Look(ref hornBlower, "hornBlower");
            Scribe_Collections.Look(ref callers, "callers", LookMode.Reference);
            Scribe_Collections.Look(ref calledAway, "calledAway", LookMode.Reference);
            Scribe_Collections.Look(ref deckCalm, "deckCalm", LookMode.Reference);
            Scribe_References.Look(ref hornChosen, "hornChosen");
            Scribe_Values.Look(ref hornMissed, "hornMissed");
            Scribe_Values.Look(ref hornMissDay, "hornMissDay", -1);
            Scribe_Values.Look(ref hornWatchDay, "hornWatchDay", -1);
            Scribe_Values.Look(ref hornWhy, "hornWhy");
            Scribe_Collections.Look(ref deckUsed, "deckUsed", LookMode.Reference);
            Scribe_Collections.Look(ref scrapers, "scrapers", LookMode.Reference);
            Scribe_Values.Look(ref noseDay, "noseDay", -1);
            Scribe_Values.Look(ref breathedPots, "breathedPots");
            Scribe_Values.Look(ref breathedDay, "breathedDay", -1);
            Scribe_Values.Look(ref passDay, "passDay", -1);
            Scribe_Values.Look(ref fedAtTable, "fedAtTable");
            Scribe_References.Look(ref nosePawn, "nosePawn");
            Scribe_References.Look(ref noseShip, "noseShip");
            Scribe_Collections.Look(ref wakeKinds, "wakeKinds", LookMode.Def);
            Scribe_Values.Look(ref wakeKindDay, "wakeKindDay", -1);
            Scribe_Values.Look(ref silentPass, "silentPass");
            Scribe_Values.Look(ref tornNets, "tornNets");
            if (Scribe.mode == LoadSaveMode.PostLoadInit && wakeKinds == null) wakeKinds = new List<ThingDef>();
            Scribe_Values.Look(ref noseLumps, "noseLumps");
            Scribe_Collections.Look(ref wakeShips, "wakeShips", LookMode.Reference);
            Scribe_Values.Look(ref wakeDay, "wakeDay", -1);
            Scribe_Values.Look(ref wakeTold, "wakeTold");
            if (Scribe.mode == LoadSaveMode.PostLoadInit) { if (wakeShips == null) wakeShips = new List<Pawn>(); wakeShips.RemoveAll(delegate(Pawn ws) { return ws == null; }); }
            Scribe_Values.Look(ref noseLumpDay, "noseLumpDay", -1);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && scrapers == null) scrapers = new List<Pawn>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && calledAway == null) calledAway = new List<Pawn>();
            if (Scribe.mode == LoadSaveMode.PostLoadInit && callers == null) callers = new List<Pawn>();
            Scribe_Values.Look(ref calmCall, "calmCall");
            Scribe_Values.Look(ref songDue, "songDue");
            Scribe_Values.Look(ref ironKnown, "ironKnown");
            Scribe_Values.Look(ref ironAt, "ironAt");
            Scribe_Values.Look(ref ironBest, "ironBest", 99999f);
            Scribe_Values.Look(ref ironLoop, "ironLoop");
            Scribe_Values.Look(ref ironTurn, "ironTurn", 1f);
            Scribe_Values.Look(ref scentAt, "scentAt");
            Scribe_Values.Look(ref speed, "speed");
            Scribe_Values.Look(ref goal, "goal");
            Scribe_References.Look(ref target, "target");
            Scribe_Values.Look(ref orbit, "orbit");
            Scribe_Values.Look(ref orbitDir, "orbitDir", 1);
            Scribe_Values.Look(ref nextAttack, "nextAttack");
            Scribe_Values.Look(ref fightEnd, "fightEnd");
            Scribe_Values.Look(ref nextCall, "nextCall");
            Scribe_Values.Look(ref lungeDir, "lungeDir");
            Scribe_Values.Look(ref lungeTravel, "lungeTravel");
            Scribe_Values.Look(ref surfaceTarget, "surfaceTarget");
            Scribe_Values.Look(ref announced, "announced");
            Scribe_Values.Look(ref roseOnce, "roseOnce");
            Scribe_Values.Look(ref scarredRun, "scarredRun");
            Scribe_Values.Look(ref fightStart, "fightStart", -1);
            Scribe_Values.Look(ref wakeUntil, "wakeUntil", -1);
            Scribe_Values.Look(ref omenAt, "omenAt", -1);
            Scribe_Values.Look(ref kinWord, "kinWord");
            Scribe_Values.Look(ref pilotLeft, "pilotLeft");
            Scribe_Values.Look(ref pilotSide, "pilotSide", 1);
            Scribe_Defs.Look(ref pilotFish, "pilotFish");
            Scribe_Values.Look(ref breachAt, "breachAt");
            Scribe_Values.Look(ref leapStage, "leapStage");
            Scribe_Values.Look(ref leapStart, "leapStart");
            Scribe_Values.Look(ref leapLand, "leapLand");
            Scribe_Values.Look(ref leapAngle, "leapAngle");
            Scribe_Values.Look(ref leapTravel, "leapTravel");
            Scribe_Collections.Look(ref trail, "trail", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (trail == null) trail = new List<Vector3>();
                surface = surfaceTarget;
                partsChecked = false;          // parts are rebuilt fresh after loading
            }
        }

        // ------------------------------------------------------------------ arrival and leaving
        public override void MapComponentTick()
        {
            int tick = Find.TickManager.TicksGame;
            if (!partsChecked) { partsChecked = true; ClearStrayParts(); if (active) MakeParts(); }
            if (songDue && !active && tick % 500 == 123 && tick >= songAfter)
            {
                try { Song(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the song at night: " + e, 81223595); }
            }
            if (tick % 250 == 87 && (slickDay == GenDate.DaysPassed || stainDay >= 0))
            {
                try { Scrape(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] gathered off the sand: " + e, 81223685); }
                try { Drift(); Stain(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the slick drifts: " + e, 81223667); }
            }
            if (tick % 250 == 113 && hornChosen != null)
            {
                try { HornOrder(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the horn at the board: " + e, 81223745); }
            }
            if (tick % 2500 == 1337)
            {
                try { CallAcross(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the call across the water: " + e, 81223696); }
                try { Nose(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the scraper's nose: " + e, 81223721); }
                try { WordAhead(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] word sent ahead: " + e, 81223709); }
            }
            if (tick % 500 == 251 && taleFactions.Count > 0)
            {
                try { AskAfter(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the watchers' tale: " + e, 81223569); }
            }
            if (!active)
            {
                OceanWorld ow = OceanWorld.Get;
                if (tick % 250 == 97 && OpenSeasMod.Settings.leviathan > 0f && (ow == null || !ow.leviathanSlain) && Sea.IsSeaMap(map) && Stormy()
                    && !DeepOut() && omenAt < 0 && Rand.MTBEventOccurs((kinWord ? 9f : 18f) * (fedAtTable ? 0.75f : 1f) / OpenSeasMod.Settings.leviathan, 60000f, 250f))      // THE TRADER'S OWN TALE: sooner on their word
                    Omen(tick);
                else if (omenAt >= 0 && tick >= omenAt) { omenAt = -1; if (ow == null || !ow.leviathanSlain) Arrive(); }
                else if (tick % 250 == 97 && Under) DeepArrival(ow);
                return;
            }
            try
            {
                Step(tick);
                if (!active) { watched.Clear(); return; }
                if (mode == Mode.Passing && !Under && tick % 500 == 13)
                {
                    try { Watchers(); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the whale watchers: " + e, 81223546); }
                }
                TickStrikes(tick);
                PlaceParts();
                Calls(tick);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] leviathan: " + e, 81223010); }
        }

        bool Stormy()
        {
            if (SeaWeather.SwellFactor(map) >= 1.7f) return true;
            foreach (GameCondition c in map.gameConditionManager.ActiveConditions)
                if (c.def.defName == "DP_SeaStorm" || c.def.defName == "DP_StormSwell") return true;
            return false;
        }

        // Comes in from just beyond an edge. `through`: a point its path crosses (the dev summon uses the view centre).
        public void Arrive(IntVec3? through = null, bool forceScarred = false)
        {
            if (active) return;
            passDay = GenDate.DaysPassed;      // THE WHALE'S OWN TABLE
            if (through.HasValue) through = Bands.ToSurface(map, through.Value);      // the sea level of a stacked map
            Vector2 c = through.HasValue ? new Vector2(through.Value.x + 0.5f, through.Value.z + 0.5f)
                                         : Bands.SeaCenter(map) + new Vector2(Rand.Range(-0.3f, 0.3f) * Bands.SeaRect(map).Width, Rand.Range(-0.3f, 0.3f) * Bands.SeaRect(map).Height);
            bool silence = false;       // THE HORN THAT WAS NOT BLOWN
            try
            {
                OceanWorld sw = OceanWorld.Get;
                bool scarredNow = forceScarred || (sw != null && sw.leviathanScarred && !sw.leviathanSlain);
                if (kinWord && !songAnswered && !through.HasValue && !Under && !scarredNow)
                {
                    silence = true;
                    Vector2 near;
                    if (SilentTarget(out near)) c = near;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the horn that was not blown, the course: " + e, 81223870); }
            float a = Rand.Range(0f, Mathf.PI * 2f);
            if (Under) a = DeepCourse(c, a);          // under the sea: the way across with the least rock on it
            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
            // Distance from c back along -d to the map edge, and forward along d to the far edge.
            float back = EdgeDistance(c, -d), ahead = EdgeDistance(c, d);
            Vector2 start = c - d * (back + 3f);
            Vector2 end = c + d * (ahead + 40f);
            head = new Vector3(start.x, 0f, start.y);
            goal = new Vector3(end.x, 0f, end.y);
            heading = a;
            speed = 0.065f;
            trail.Clear();
            for (int i = 26; i >= 0; i--) trail.Add(head - new Vector3(d.x, 0f, d.y) * i);
            mode = Mode.Passing; modeTick = 0;
            scentOn = false;
            surface = surfaceTarget = 0f; jaw = jawTarget = 0f; tail = tailTarget = 0f;
            target = null; announced = false; roseOnce = false;
            fightStart = -1;
            OceanWorld w = OceanWorld.Get;
            scarredRun = forceScarred || (w != null && w.leviathanScarred && !w.leviathanSlain);
            geysers.Clear(); rings.Clear();
            if (Under) DeepReset();
            nextCall = Find.TickManager.TicksGame + 300;
            active = true;
            if (w != null) w.whaleSeen++;
            try { SetPilots(); } catch (Exception) { pilotLeft = 0; }
            if (OpenSeasMod.Settings.fightMusic > 0.001f) FightMusic.Prepare(scarredRun);
            calmPass = songAnswered && !scarredRun; songAnswered = false;       // ANSWERING THE SONG
            kinWord = false;                                                    // THE TRADER'S OWN TALE: the word is spent
            silentPass = silence; tornNets = 0;                                 // THE HORN THAT WAS NOT BLOWN
            if (silence) Messages.Message("The traders' word was that the kin were near, and nobody answered it on the horn. The Devil Whale remembers the silence: it is coming in close to the shore, through whatever is in its way.", MessageTypeDefOf.ThreatSmall, false);
            calmCall = calmPass ? (Voices >= 2 ? 300 : 500) : 0;                // THE WHALE ANSWERS BACK (THE HORN HANDED ON: sooner for two voices)
            ironKnown = false; ironLoop = 0; ironBest = 99999f;
            try
            {
                ThingDef ironDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_OldIronTrophy");
                if (!scarredRun && ironDef != null)
                {
                    List<Thing> irons = map.listerThings.ThingsOfDef(ironDef);
                    if (irons.Count > 0) { ironKnown = true; ironAt = irons[0].DrawPos; }
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the iron remembers: " + e, 81223602); }
            MakeParts();
            Log.Message("[Open Seas] the Devil Whale arrives on map " + map.uniqueID + ": head at (" + Mathf.RoundToInt(head.x) + ", " + Mathf.RoundToInt(head.z)
                + "), crossing through (" + Mathf.RoundToInt(c.x) + ", " + Mathf.RoundToInt(c.y) + "), parts " + (headPawn == null ? "MISSING" : (1 + segs.Count).ToString()) + ".");
            if (Under) DeepArrivalLetter();
            else if (scarredRun)
                Find.LetterStack.ReceiveLetter("The Scarred Devil Whale",
                    "The Devil Whale has returned. Its hide is a map of old wounds - torn fins, a clouded eye, rusted iron still buried in its flesh. It remembers.\n\n" +
                    "It has not noticed you yet.",
                    LetterDefOf.ThreatBig, new LookTargets(HeadCell(), map));
            else
            Find.LetterStack.ReceiveLetter("The Devil Whale",
                "Something vast is moving beneath the storm. The Devil Whale - a thing from the lightless deep, longer than any ship - is passing by.\n\n" +
                "It has not noticed you yet.",
                LetterDefOf.ThreatSmall, new LookTargets(HeadCell(), map));
            Play("OS_Leviathan_Wail");
        }

        float EdgeDistance(Vector2 from, Vector2 dir)
        {
            float t = float.MaxValue;
            CellRect r = Bands.SeaRect(map);
            float x0 = r.minX, x1 = r.maxX + 1, z0 = r.minZ, z1 = r.maxZ + 1;
            if (dir.x > 1e-4f) t = Mathf.Min(t, (x1 - from.x) / dir.x);
            if (dir.x < -1e-4f) t = Mathf.Min(t, (x0 - from.x) / dir.x);
            if (dir.y > 1e-4f) t = Mathf.Min(t, (z1 - from.y) / dir.y);
            if (dir.y < -1e-4f) t = Mathf.Min(t, (z0 - from.y) / dir.y);
            return t == float.MaxValue ? 0f : Mathf.Max(0f, t);
        }

        // ---- the record
        public static string RecordLine()
        {
            OceanWorld w = OceanWorld.Get;
            if (w == null || w.whaleSeen <= 0) return null;
            return "The Devil Whale: come " + w.whaleSeen + (w.whaleSeen == 1 ? " time" : " times") + ", risen " + w.whaleRisen + ", driven off " + w.whaleDriven
                + (w.whalePilots > 0 ? ", " + w.whalePilots + (w.whalePilots == 1 ? " pilot fish taken" : " pilot fish taken") : "")
                + (w.leviathanSlain ? ". It is dead." : w.leviathanScarred ? ". It is scarred, and remembers." : ".");
        }

        public string PilotLine()
        {
            if (!active || mode != Mode.Passing || pilotLeft <= 0 || pilotFish == null) return null;
            return "Passing now, with " + pilotLeft + " pilot fish at its flank (" + pilotFish.label + ", epic or legendary): one of yours who comes within reach takes one, and it may notice.";
        }

        // ---- the omen
        public int omenAt = -1;
        public bool kinWord;                // THE TRADER'S OWN TALE: a told faction's trader has said where the kin were last seen
        public bool WhaleAbout { get { return active || omenAt >= 0; } }

        void Omen(int tick)
        {
            omenAt = tick + Rand.RangeInclusive(2500, 5000);
            Play("OS_Leviathan_Wail");
            Messages.Message("Far out under the storm something is wailing, long and low, and it is coming nearer. Whatever it is will be here within an hour or two: bring the boats and the swimmers in.",
                MessageTypeDefOf.ThreatSmall, true);
        }

        // ---- pilot fish
        public int pilotLeft, pilotSide = 1;
        public ThingDef pilotFish;

        void SetPilots()
        {
            pilotLeft = 0; pilotFish = null;
            if (Under) return;
            var kinds = new List<ThingDef>();
            List<ThingDef> all = FishTiers.AllFish;
            for (int i = 0; i < all.Count; i++)
                if (all[i] != null && !FishTiers.IsSashimi(all[i]) && all[i].graphic != null) kinds.Add(all[i]);
            if (kinds.Count == 0) return;
            pilotFish = kinds.RandomElement();
            pilotLeft = Rand.RangeInclusive(2, 3);
            pilotSide = Rand.Bool ? 1 : -1;
        }

        // Where the i-th pilot fish swims.
        public Vector3 PilotPos(int i)
        {
            Vector3 pos, tan;
            Spine(6f + 3.5f * i, out pos, out tan);
            return pos + new Vector3(-tan.z, 0f, tan.x) * (6.5f * pilotSide);
        }

        void PilotCheck()
        {
            if (pilotLeft <= 0 || pilotFish == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int k = 0; k < all.Count; k++)
            {
                Pawn p = all[k];
                if (p == null || p.Dead || p.Faction != Faction.OfPlayer || IsPart(p)) continue;
                if (!(Mover.IsVehicle(p) || (p.RaceProps != null && p.RaceProps.Humanlike))) continue;
                for (int i = 0; i < pilotLeft; i++)
                {
                    Vector3 rel = p.DrawPos - PilotPos(i);
                    rel.y = 0f;
                    if (rel.sqrMagnitude > 2.6f * 2.6f) continue;
                    TakePilot(p);
                    return;
                }
            }
        }

        void TakePilot(Pawn p)
        {
            pilotLeft--;
            OceanWorld record = OceanWorld.Get;
            if (record != null) record.whalePilots++;
            bool legend = Rand.Chance(0.2f);
            Thing fish;
            CompFishGrade.nextGrade = legend ? FishGrade.Legendary : FishGrade.Prize;
            CompFishGrade.nextLook = -1;
            try { fish = ThingMaker.MakeThing(pilotFish); }
            finally { CompFishGrade.nextGrade = -1; }
            fish.stackCount = Mathf.Clamp(Rand.RangeInclusive(3, 6), 1, Mathf.Max(1, pilotFish.stackLimit));
            string what = fish.LabelCap;
            bool carried = false;
            try { carried = p.inventory != null && p.inventory.innerContainer.TryAdd(fish); } catch (Exception) { }
            if (!carried) GenPlace.TryPlaceThing(fish, p.Position, map, ThingPlaceMode.Near);
            bool scent = false;
            try { scent = Perfumed(p); } catch (Exception) { }
            bool noticed = Rand.Chance(scent ? 0.167f : 0.33f);
            Messages.Message(p.LabelShortCap + " has taken a pilot fish from the Devil Whale's flank: " + what + (carried ? ", stowed." : ", in the water beside them.")
                + (scent && !noticed ? " They smell of ambergris." : "") + (noticed ? " The whale has noticed." : pilotLeft > 0 ? " It has not noticed. " + pilotLeft + " still swim there." : " It has not noticed."),
                new LookTargets(p), noticed ? MessageTypeDefOf.ThreatSmall : MessageTypeDefOf.PositiveEvent, true);
            if (noticed) Provoke(p);
        }

        // ---- the wake
        public int wakeUntil = -1;

        public bool WakeOn { get { return wakeUntil > 0 && Find.TickManager.TicksGame < wakeUntil; } }

        // Is the Devil Whale's wake on any map? (A fish does not know which map it was caught on when it is made.)
        public static bool AnyWake()
        {
            try
            {
                List<Map> maps = Find.Maps;
                for (int i = 0; i < maps.Count; i++)
                {
                    LeviathanSea s = For(maps[i]);
                    if (s != null && s.WakeOn) return true;
                }
            }
            catch (Exception) { }
            return false;
        }

        // The catch board's line while it lasts, or null.
        public bool OmenOn { get { return omenAt >= 0; } }

        // WHALE WATCHERS
        List<int> watched = new List<int>();        // ids of those who have the memory of this passing (not saved)
        public int watchDay = -1;                   // the day (days passed) the whale was last watched going by
        public static bool WatchedToday(Map map)
        {
            LeviathanSea s = map == null ? null : For(map);
            return s != null && s.watchDay == GenDate.DaysPassed;
        }

        // THE WATCHERS' TALE: factions whose people watched and have not yet sent a trader to ask, and the day they watched.
        List<Faction> taleFactions = new List<Faction>();
        List<int> taleDays = new List<int>();

        void Tale(Pawn p)
        {
            Faction f = p.Faction;
            if (f == null || f == Faction.OfPlayer || f.IsPlayer || f.defeated || f.def.hidden || f.HostileTo(Faction.OfPlayer)) return;
            int at = taleFactions.IndexOf(f);
            if (at >= 0) { if (taleDays[at] == GenDate.DaysPassed) return; taleDays[at] = GenDate.DaysPassed; }
            else { taleFactions.Add(f); taleDays.Add(GenDate.DaysPassed); }
            try { f.TryAffectGoodwillWith(Faction.OfPlayer, 4, false, true, null, null); } catch (Exception) { }
            Messages.Message(p.LabelShortCap + " of " + f.Name + " has watched the Devil Whale go by from your shore, and will carry the story home. " + f.Name + " thinks a little better of you for it.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }

        void AskAfter()
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || p.Dead || p.Downed || p.Faction == null || p.trader == null || p.RaceProps == null || !p.RaceProps.Humanlike) continue;
                int at = taleFactions.IndexOf(p.Faction);
                if (at < 0 || taleDays[at] >= GenDate.DaysPassed) continue;
                Faction f = p.Faction;
                taleFactions.RemoveAt(at); taleDays.RemoveAt(at);
                Thing silver = ThingMaker.MakeThing(ThingDefOf.Silver);
                silver.stackCount = Rand.RangeInclusive(30, 60);
                GenPlace.TryPlaceThing(silver, p.Position, map, ThingPlaceMode.Near);
                Find.LetterStack.ReceiveLetter("Asked about the whale", p.LabelShortCap + ", trading for " + f.Name + ", wants to know whether it is true: that the Devil Whale went by this shore and people stood and watched it. The story got home before they left. They have put down " + silver.stackCount + " silver for the telling of it.", LetterDefOf.PositiveEvent, new LookTargets(p));
                return;
            }
        }

        // THE CIRCLE COUNTED: the circle off the iron's shore is done; those who watched it are noted on the iron.
        void CircleDone()
        {
            ThingDef ironDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_OldIronTrophy");
            if (ironDef == null) return;
            List<Thing> irons = map.listerThings.ThingsOfDef(ironDef);
            if (irons.Count == 0) return;
            CompOldIron comp = irons[0].TryGetComp<CompOldIron>();
            if (comp == null) return;
            if (comp.circleIds == null) comp.circleIds = new List<int>();
            comp.circles++;
            Pawn teller = null;
            List<Pawn> cols = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p == null || !watched.Contains(p.thingIDNumber)) continue;
                if (comp.circleIds.Contains(p.thingIDNumber)) { if (teller == null) teller = p; }
                else comp.circleIds.Add(p.thingIDNumber);
            }
            if (teller == null || !comp.countedBy.NullOrEmpty()) return;
            comp.countedBy = teller.LabelShortCap;
            MoteMaker.ThrowText(teller.DrawPos, map, "It did that last time", new Color(0.75f, 0.9f, 1f), 4f);
            Messages.Message(teller.LabelShort + " has now twice watched a Devil Whale turn a slow circle off the shore where the old iron hangs, and says so: it is no accident. The iron is looked at differently after that (a line in its inspect text, and a little more beauty).", new LookTargets(irons[0]), MessageTypeDefOf.PositiveEvent, false);
        }

        void Watchers()
        {
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail(ironKnown ? "OS_WatchedWhaleKin" : "OS_WatchedWhale");
            if (th == null) th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_WatchedWhale");
            bool first = watchDay != GenDate.DaysPassed && watched.Count == 0;
            int n = 0;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn p = all[i];
                if (p == null || !p.RaceProps.Humanlike || p.Dead || p.Downed || !p.Awake() || p.Drafted || p.InMentalState) continue;
                if (p.Faction == null || p.HostileTo(Faction.OfPlayer) || p.Position.Roofed(map)) continue;
                n++;
                if (p.needs != null && p.needs.joy != null) p.needs.joy.CurLevel = Mathf.Min(1f, p.needs.joy.CurLevel + 0.02f);
                if (watched.Contains(p.thingIDNumber)) continue;
                watched.Add(p.thingIDNumber);
                if (th != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(th);
                try { Tale(p); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the watchers' tale: " + e, 81223570); }
                MoteMaker.ThrowText(p.DrawPos, map, "Watching the whale", new Color(0.75f, 0.9f, 1f), 3.5f);
            }
            if (n == 0) return;
            watchDay = GenDate.DaysPassed;
            if (first) Messages.Message("People have stopped to watch the Devil Whale go by. Those under open sky will remember it, and it is a good day to keep a bar open: the sushi bars here fill half as fast again until midnight.", MessageTypeDefOf.PositiveEvent, false);
        }

        public static bool OmenOver(Map map)
        {
            LeviathanSea s = map == null ? null : For(map);
            return s != null && s.OmenOn;
        }

        public string OmenLine()
        {
            if (!OmenOn) return null;
            int left = omenAt - Find.TickManager.TicksGame;
            return "A wail has been heard from the deep. Something very large is on its way" + (left > 2500 ? ", though not within the hour." : ", and soon.") + " Diners are uneasy and will not wait long.";
        }

        // FISHING THE SLICK
        public bool SlickOn { get { return slickDay == GenDate.DaysPassed; } }

        public string SlickLine()
        {
            if (!SlickOn) return null;
            int hours = Mathf.Max(1, 24 - GenLocalDate.HourOfDay(map));
            return "A slick of ambergris " + (stainDay == slickDay ? "has come to rest against the shore" : "is drifting on the sea") + " about (" + Mathf.RoundToInt(SlickPos.x) + ", " + Mathf.RoundToInt(SlickPos.z) + ") for " + hours + (hours == 1 ? " more hour" : " more hours") + ": fish first landed within nine cells of it are a grade finer, and fishers go there when a fishing zone reaches it.";
        }

        public string WakeLine()
        {
            if (!WakeOn) return null;
            int hours = Mathf.Max(1, Mathf.CeilToInt((wakeUntil - Find.TickManager.TicksGame) / 2500f));
            return "The Devil Whale's wake: shoals are feeding here for " + hours + (hours == 1 ? " more hour" : " more hours") + ", and what is caught is a finer specimen.";
        }

        void StartWake()
        {
            OceanWorld w = OceanWorld.Get;
            bool died = mode == Mode.Dying || (w != null && w.leviathanSlain);
            int days = died ? 3 : roseOnce ? 2 : 1;
            wakeUntil = Find.TickManager.TicksGame + days * 60000;
            if (!died && !roseOnce)
            {
                if (!Under) { songDue = true; songAfter = Find.TickManager.TicksGame + 15000; }         // THE SONG AT NIGHT
                try { LeaveAmbergris(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the Devil Whale's ambergris: " + e, 81223511); }
            }
            Messages.Message((died ? "Where the Devil Whale died the sea is thick with shoals" : "Shoals have followed the Devil Whale in and stayed to feed on what it stirred up")
                + ": for " + (days == 1 ? "a day" : days + " days") + ", fish caught in its wake are finer specimens.", MessageTypeDefOf.PositiveEvent, false);
        }

        void LeaveAmbergris()
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail("OS_Ambergris");
            bool fed = fedAtTable;      // THE WHALE'S OWN TABLE: fed, it leaves its ambergris for certain
            fedAtTable = false;
            if (def == null || Under || !Rand.Chance(fed ? 1f : 0.5f)) return;
            IntVec3 cell;
            if (!CellFinder.TryFindRandomCellNear(Bands.SeaCenterCell(map), map, 28, delegate(IntVec3 c) { return c.InBounds(map) && Bands.InSea(map, c) && Sea.IsSeaWater(c, map) && !c.Fogged(map); }, out cell)) return;
            Thing lump = ThingMaker.MakeThing(def);
            lump.stackCount = Rand.RangeInclusive(6, 12);
            Thing placed;
            if (!GenPlace.TryPlaceThing(lump, cell, map, ThingPlaceMode.Near, out placed)) return;
            Messages.Message("The Devil Whale has gone by and left something floating where it passed: a grey, waxy lump of ambergris. It is worth a great deal, and a sushi bar's finest guests prize a shaving of it.",
                new LookTargets(cell, map), MessageTypeDefOf.PositiveEvent, true);
        }

        void End()
        {
            try { if (active) StartWake(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Devil Whale's wake: " + e, 81223495); }
            active = false;
            if (deckCalm != null) deckCalm.Clear();         // THE CALL AT SEA
            mode = Mode.None;
            RemoveParts();
            target = null;
        }

        // ------------------------------------------------------------------ parts (head + hitbox segments)
        // One creature: a single pawn at the middle of the body, registered in every cell the body covers, so it
        // is one big hitbox - clicked, selected, targeted, shot (stray shots through the body hit it too) and
        // punched from anywhere along its length.
        void MakeParts()
        {
            RemoveParts();
            StripIsekaiRanks();
            if (Under) DeepProof();
            PawnKindDef hk = DefDatabase<PawnKindDef>.GetNamedSilentFail(scarredRun ? "OS_LeviathanScarred" : "OS_Leviathan");
            PawnKindDef bk = DefDatabase<PawnKindDef>.GetNamedSilentFail("OS_LeviathanBody");
            if (hk == null || bk == null) return;
            headPawn = PawnGenerator.GeneratePawn(hk, null);
            for (int i = 0; i < SegAt.Length + SideAt.GetLength(0); i++) segs.Add(PawnGenerator.GeneratePawn(bk, null));
        }

        public HashSet<IntVec3> foot = new HashSet<IntVec3>();
        readonly HashSet<IntVec3> registered = new HashSet<IntVec3>();
        public CellRect bodyRect;
        static System.Reflection.MethodInfo regIn, deregIn;

        void ComputeFootprint()
        {
            foot.Clear();
            int minX = int.MaxValue, minZ = int.MaxValue, maxX = int.MinValue, maxZ = int.MinValue;
            for (float s = -0.9f; s <= BodyLength + 0.5f; s += 0.5f)
            {
                Vector3 p, t;
                Spine(s, out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x);
                float hw = LeviathanDrawer.WidthAt(s) * 0.5f;
                for (float k = -hw; k <= hw + 0.01f; k += 0.5f)
                {
                    Vector3 q = p + side * k;
                    var c = new IntVec3(Mathf.FloorToInt(q.x), 0, Mathf.FloorToInt(q.z));
                    if (!c.InBounds(map)) continue;
                    if (foot.Add(c))
                    {
                        if (c.x < minX) minX = c.x; if (c.z < minZ) minZ = c.z;
                        if (c.x > maxX) maxX = c.x; if (c.z > maxZ) maxZ = c.z;
                    }
                }
            }
            bodyRect = foot.Count == 0 ? new CellRect(0, 0, 0, 0) : CellRect.FromLimits(minX, minZ, maxX, maxZ);
        }

        void EnsureGridMethods()
        {
            if (regIn != null) return;
            regIn = AccessTools.Method(typeof(ThingGrid), "RegisterInCell");
            deregIn = AccessTools.Method(typeof(ThingGrid), "DeregisterInCell");
        }

        public void ClearFootprint()
        {
            if (registered.Count == 0) return;
            EnsureGridMethods();
            if (headPawn != null && deregIn != null)
                foreach (IntVec3 c in registered)
                    if (c.InBounds(map)) deregIn.Invoke(map.thingGrid, new object[] { headPawn, c });
            registered.Clear();
        }

        void RegisterFootprint()
        {
            EnsureGridMethods();
            if (headPawn == null || !headPawn.Spawned || regIn == null) return;
            foreach (IntVec3 c in foot)
            {
                if (c == headPawn.Position) continue;
                regIn.Invoke(map.thingGrid, new object[] { headPawn, c });
                registered.Add(c);
            }
        }

        void RemoveParts()
        {
            ClearFootprint();
            if (headPawn != null) Discard(headPawn);
            foreach (Pawn p in segs) Discard(p);
            headPawn = null;
            segs.Clear();
        }

        static void Discard(Pawn p)
        {
            if (p == null || p.Destroyed) return;
            if (p.Spawned) p.DeSpawn(DestroyMode.Vanish);
            if (!p.Destroyed) p.Destroy(DestroyMode.Vanish);
        }

        void ClearStrayParts()
        {
            var stray = new List<Pawn>();
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned) if (IsPart(p)) stray.Add(p);
            foreach (Pawn p in stray) Discard(p);
        }

        // The head (the real creature) and a string of hitbox parts along the body, each its own target; damage to
        // any part goes to the head.
        static readonly float[] SegAt = { 3.6f, 6.2f, 8.8f, 11.4f, 14f, 16.6f, 19f };
        static readonly float[,] SideAt = { { 6.5f, 2.6f }, { 6.5f, -2.6f }, { 9.5f, 2.7f }, { 9.5f, -2.7f } };

        void PlaceParts()
        {
            if (headPawn == null || headPawn.Destroyed) return;
            if (Find.TickManager.TicksGame % 3 == 0) ComputeFootprint();      // for melee reach along the body
            Vector3 pos, tan;
            Spine(1.2f, out pos, out tan);
            Place(headPawn, pos);
            int i = 0;
            for (; i < SegAt.Length && i < segs.Count; i++) { Spine(SegAt[i], out pos, out tan); Place(segs[i], pos); }
            for (int k = 0; k < SideAt.GetLength(0) && i < segs.Count; k++, i++)
            {
                Spine(SideAt[k, 0], out pos, out tan);
                Place(segs[i], pos + new Vector3(-tan.z, 0f, tan.x) * SideAt[k, 1]);
            }
            bool fighting = mode != Mode.Passing && mode != Mode.Diving && mode != Mode.None && mode != Mode.Dying;
            SetHostile(headPawn, fighting);
            foreach (Pawn p in segs) SetHostile(p, fighting);
        }

        void Place(Pawn p, Vector3 v)
        {
            if (p == null || p.Destroyed) return;
            IntVec3 c = new IntVec3(Mathf.FloorToInt(v.x), 0, Mathf.FloorToInt(v.z));
            if (Under) c = DeepPartCell(c);           // never into rock, a doorway or a sealed room (invalid: nowhere near)
            if (!c.InBounds(map) || !Bands.InSea(map, c)) { if (p.Spawned) p.DeSpawn(DestroyMode.Vanish); return; }
            if (!p.Spawned) { GenSpawn.Spawn(p, c, map); return; }
            if (p.Position != c)
            {
                if (p.pather != null) p.pather.StopDead();
                p.Position = c;
            }
        }

        // ISEKAI RPG Leveling gives every creature a rank; a leviathan's head and body parts shouldn't each have one.
        static void StripIsekaiRanks()
        {
            foreach (string dn in new[] { "OS_Leviathan", "OS_LeviathanScarred", "OS_LeviathanBody" })
            {
                ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(dn);
                if (d == null || d.comps == null) continue;
                d.comps.RemoveAll(cp => cp != null && cp.GetType().Name == "CompProperties_MobRank");
                if (d.inspectorTabs != null) d.inspectorTabs.RemoveAll(t => t != null && t.FullName != null && t.FullName.StartsWith("IsekaiLeveling"));
                if (d.inspectorTabsResolved != null) d.inspectorTabsResolved.RemoveAll(t => t != null && t.GetType().FullName.StartsWith("IsekaiLeveling"));
            }
        }

        static MentalStateDef wrath;

        static void SetHostile(Pawn p, bool on)
        {
            if (p == null || !p.Spawned || p.mindState == null) return;
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_LeviathanWrath") ?? MentalStateDefOf.Manhunter;
            bool angry = p.MentalStateDef == wrath;
            if (on && !angry) p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
            else if (!on && p.MentalState != null) p.MentalState.RecoverFromState();
        }

        // Clicking or targeting anywhere on the body picks it.
        static void UnderMouse_Post(Vector3 clickPos, TargetingParameters clickParams, ref List<Thing> __result)
        {
            try
            {
                Map map = Find.CurrentMap;
                LeviathanSea s = For(map);
                if (s == null || !s.active || s.headPawn == null || !s.headPawn.Spawned) return;
                if (!s.foot.Contains(clickPos.ToIntVec3())) return;
                if (__result == null) __result = new List<Thing>();
                if (__result.Contains(s.headPawn)) return;
                if (clickParams != null && !clickParams.CanTarget(s.headPawn)) return;
                __result.Insert(0, s.headPawn);
            }
            catch { }
        }

        // Melee: touching any part of the body counts.
        static void Reach_Post(IntVec3 start, LocalTargetInfo target, Map map, PathEndMode peMode, ref bool __result)
        {
            if (__result || !target.HasThing || !IsPart(target.Thing)) return;
            LeviathanSea s = For(map);
            if (s == null || !s.active) return;
            for (int i = 0; i < 9; i++)
                if (s.foot.Contains(start + GenAdj.AdjacentCellsAndInside[i])) { __result = true; return; }
        }

        // ------------------------------------------------------------------ the body's shape
        // Point s cells back along the body from the snout (following the path the head took), and the direction it faces.
        public void Spine(float s, out Vector3 pos, out Vector3 tangent)
        {
            if (s < 0f)
            {
                // Ahead of the head point: the snout, straight out along its heading.
                tangent = HeadDir;
                pos = head + tangent * (-s);
                return;
            }
            Vector3 prev = head;
            float acc = 0f;
            for (int i = trail.Count - 1; i >= 0; i--)
            {
                Vector3 q = trail[i];
                float seg = (prev - q).magnitude;
                if (seg < 0.0001f) continue;
                if (acc + seg >= s)
                {
                    float t = (s - acc) / seg;
                    pos = Vector3.Lerp(prev, q, t);
                    tangent = (prev - q) / seg;
                    return;
                }
                acc += seg;
                prev = q;
            }
            Vector3 dir = new Vector3(Mathf.Cos(heading), 0f, Mathf.Sin(heading));
            tangent = dir;
            pos = prev - dir * (s - acc);
        }

        public Vector3 HeadDir { get { return new Vector3(Mathf.Cos(heading), 0f, Mathf.Sin(heading)); } }

        // ------------------------------------------------------------------ behaviour
        void Step(int tick)
        {
            modeTick++;
            Vector2 c = Bands.SeaCenter(map);
            switch (mode)
            {
                case Mode.Passing:
                {
                    float weave = 0.35f * Mathf.Sin(tick / 700f) + 0.15f * Mathf.Sin(tick / 233f);
                    float bend = 0f;
                    if (scentOn)
                    {
                        // AMBERGRIS ON THE WATER: bend away from the side the scent lies on
                        Vector3 to = scentAt - head;
                        float far = to.magnitude;
                        if (far < 22f)
                        {
                            Vector3 g = goal - head;
                            float cross = g.x * to.z - g.z * to.x;
                            bend = (cross >= 0f ? -1f : 1f) * 0.9f * (1f - far / 22f);
                        }
                    }
                    if (calmPass && calmCall > 0 && !Under)
                    {
                        calmCall--;
                        if (calmCall == 0)
                        {
                            try { CallBack(); }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] the whale answering back: " + e, 81223649); }
                        }
                    }
                    if (ironKnown && ironLoop == 0 && !Under)
                    {
                        // THE IRON REMEMBERS: at the nearest point of its course, begin one slow circle to seaward
                        Vector3 toIron = ironAt - head; toIron.y = 0f;
                        float far = toIron.magnitude;
                        if (far < ironBest) ironBest = far;
                        else if (far > ironBest + 2f)
                        {
                            Vector3 g = goal - head;
                            float cross = g.x * toIron.z - g.z * toIron.x;
                            ironTurn = cross >= 0f ? -1f : 1f;
                            ironLoop = 860;
                            Messages.Message("The Devil Whale has slowed off the shore where the old iron hangs. It is turning a slow circle there, as if it knew what was taken out of its kin.", new TargetInfo(head.ToIntVec3(), map), MessageTypeDefOf.NeutralEvent, false);
                        }
                    }
                    if (ironLoop > 0)
                    {
                        ironLoop--;
                        if (ironLoop == 0)
                        {
                            ironLoop = -1;
                            try { CircleDone(); }
                            catch (Exception e) { Log.ErrorOnce("[Open Seas] the circle counted: " + e, 81223633); }
                        }
                        Steer(heading + ironTurn * 1f, 0.42f);
                        speed = Mathf.MoveTowards(speed, 0.055f, 0.002f);
                    }
                    else
                    {
                        Steer(Mathf.Atan2(goal.z - head.z, goal.x - head.x) + weave + bend, 0.6f);
                        speed = Mathf.MoveTowards(speed, 0.065f, 0.002f);
                    }
                    surfaceTarget = 0f; jawTarget = 0f; tailTarget = 0f;
                    if (modeTick % 15 == 0) { Thing t = InPath(); if (t != null) Provoke(t); }
                    if (silentPass && modeTick % 15 == 4)
                    {
                        try { TearNets(); }      // THE HORN THAT WAS NOT BLOWN
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the horn that was not blown, the nets: " + e, 81223871); }
                    }
                    if (modeTick % 30 == 7 && mode == Mode.Passing)
                    {
                        try { PilotCheck(); }
                        catch (Exception e) { Log.ErrorOnce("[Open Seas] the Devil Whale's pilot fish: " + e, 81223497); }
                    }
                    if (Gone()) { End(); return; }
                    break;
                }
                case Mode.Rising:
                {
                    speed = Mathf.MoveTowards(speed, 0.015f, 0.003f);
                    surfaceTarget = 1f;
                    if (modeTick == 2)
                    {
                        Play("OS_Leviathan_Roar"); Play("OS_Leviathan_Splash");
                        Shake(7f);
                        jawTarget = 1f;
                        Terrify(30f, 150);
                        Splashes(BodyLength * 0.55f, 14, 4f);
                        if (!roseOnce)
                        {
                            roseOnce = true;
                            if (Under) DeepTurnLetter();
                            else
                            Find.LetterStack.ReceiveLetter(scarredRun ? "The Scarred Devil Whale rises" : "The Devil Whale rises",
                                scarredRun
                                ? "The Scarred Devil Whale has turned on " + (target == null ? "you" : target.LabelShort) + ". It heaves out of the sea with a roar that shakes the world. This time, it will not leave."
                                : "The Devil Whale has turned on " + (target == null ? "you" : target.LabelShort) + ". Half its body heaves out of the sea and it roars.",
                                LetterDefOf.ThreatBig, new LookTargets(HeadCell(), map));
                        }
                    }
                    if (modeTick == 130) jawTarget = 0f;
                    if (modeTick >= 220) StartCircling(tick);
                    break;
                }
                case Mode.Circling:
                {
                    surfaceTarget = 0.55f; jawTarget = 0f; tailTarget = 0f;
                    if (!ValidTarget(target)) target = PickTarget();
                    if (target == null)
                    {
                        if (++noTargetTicks > 900) { Dive("It has lost interest."); return; }
                        Steer(Mathf.Atan2(goal.z - head.z, goal.x - head.x), 0.8f);
                        speed = Mathf.MoveTowards(speed, 0.08f, 0.003f);
                        break;
                    }
                    noTargetTicks = 0;
                    Vector3 tp = target.DrawPos;
                    orbit = Vector3.Lerp(orbit, tp, 0.03f);
                    float R = 13f + TargetRadius(target);
                    float a = Mathf.Atan2(head.z - orbit.z, head.x - orbit.x);
                    float dist = new Vector2(head.x - orbit.x, head.z - orbit.z).magnitude;
                    float lead = 0.45f * orbitDir;
                    Vector3 want = orbit + new Vector3(Mathf.Cos(a + lead), 0f, Mathf.Sin(a + lead)) * R;
                    // Drift in or out to hold the ring.
                    want += (orbit - head).normalized * (dist - R) * 0.4f;
                    Steer(Mathf.Atan2(want.z - head.z, want.x - head.x), 1.6f);
                    speed = Mathf.MoveTowards(speed, 0.12f + 0.09f * Rage, 0.003f);
                    if (!scarredRun && headPawn != null && headPawn.Spawned && headPawn.health.summaryHealth.SummaryHealthPercent < 0.5f) { Wounded(); return; }
                    if (tick >= fightEnd) { Dive(Under ? "The Devil Whale breaks off and swims away into the dark." : "The Devil Whale breaks off and sinks back into the deep."); return; }
                    if (Under) DeepFar(tick, dist > R * 1.6f);
                    if (tick >= nextAttack && dist < R * 1.6f && (!Under || DeepCanStrike(tick))) Attack(tick);
                    break;
                }
                case Mode.LungeWindup:
                {
                    speed = Mathf.MoveTowards(speed, 0.02f, 0.004f);
                    jawTarget = 0.7f; surfaceTarget = 0.7f;
                    if (ValidTarget(target)) Steer(Mathf.Atan2(target.DrawPos.z - head.z, target.DrawPos.x - head.x), 2.6f);
                    if (modeTick % 20 == 0) Splashes(5f, 3, 2.5f);
                    if (modeTick >= 100)
                    {
                        lungeDir = HeadDir;
                        lungeTravel = 0f;
                        lungeHit.Clear();
                        mode = Mode.Lunge; modeTick = 0;
                        Play("OS_Leviathan_Splash");
                        Shake(3f);
                    }
                    break;
                }
                case Mode.Lunge:
                {
                    speed = Mathf.MoveTowards(speed, 0.55f, 0.08f);
                    jawTarget = 1f; surfaceTarget = 0.85f;
                    lungeTravel += speed;
                    LungeHits();
                    if (modeTick % 3 == 0) Splashes(4f, 2, 3.5f);
                    float R = 13f + TargetRadius(target);
                    if (lungeTravel > 2f * R + 10f || OutOfReach()) { mode = Mode.LungeRecover; modeTick = 0; Play("OS_Leviathan_Groan"); }
                    break;
                }
                case Mode.LungeRecover:
                {
                    speed = Mathf.MoveTowards(speed, 0.08f, 0.01f);
                    jawTarget = 0f;
                    Steer(heading + 0.04f * orbitDir * 60f * Mathf.Deg2Rad, 2f);
                    if (modeTick >= 90) { if (Rand.Chance(0.3f)) orbitDir = -orbitDir; StartCircling(tick, false); }
                    break;
                }
                case Mode.Slam:
                {
                    speed = Mathf.MoveTowards(speed, 0.04f, 0.004f);
                    tailTarget = modeTick < 70 ? 1f : 0f;
                    if (modeTick == 70) TailSlam();
                    if (modeTick >= 150) StartCircling(tick, false);
                    break;
                }
                case Mode.StalkUnder:
                {
                    // Gone below; only a churning darkness under the target gives it away.
                    surfaceTarget = -0.6f; jawTarget = 0f;
                    if (ValidTarget(target)) breachAt = Vector3.Lerp(breachAt, target.DrawPos, 0.08f);
                    Steer(Mathf.Atan2(breachAt.z - head.z, breachAt.x - head.x), 3f + 2f * Rage);
                    speed = Mathf.MoveTowards(speed, 0.2f + 0.12f * Rage, 0.01f);
                    if (modeTick % 12 == 0) Bubbles(breachAt, 3.5f);
                    float d2 = new Vector2(breachAt.x - head.x, breachAt.z - head.z).magnitude;
                    if (d2 < 2.5f || modeTick > 420) { mode = Mode.Erupt; modeTick = 0; }
                    break;
                }
                case Mode.Erupt:
                {
                    speed = Mathf.MoveTowards(speed, 0.03f, 0.02f);
                    surfaceTarget = 1.3f; jawTarget = 1f;
                    if (modeTick == 1)
                    {
                        surface = Mathf.Max(surface, 0.6f);
                        Play("OS_Leviathan_Roar"); Play("OS_Leviathan_Slam"); Play("OS_Leviathan_Splash");
                        Shake(9f);
                        Blast(head, 6.5f + 1.5f * Rage, 30f, 120f, 5, 160);
                        Splashes(6f, 30, 6f);
                    }
                    if (modeTick >= 100) { jawTarget = 0f; StartCircling(tick, false); }
                    break;
                }
                case Mode.Maelstrom:
                {
                    // Tight, fast circles that drag the sea around its prey, waves converging from all sides.
                    surfaceTarget = 0.7f; jawTarget = 0.3f;
                    if (!ValidTarget(target)) { StartCircling(tick, false); break; }
                    orbit = Vector3.Lerp(orbit, target.DrawPos, 0.05f);
                    float a = Mathf.Atan2(head.z - orbit.z, head.x - orbit.x);
                    Vector3 want = orbit + new Vector3(Mathf.Cos(a + orbitDir * 0.6f), 0f, Mathf.Sin(a + orbitDir * 0.6f)) * 8.5f;
                    Steer(Mathf.Atan2(want.z - head.z, want.x - head.x), 4f);
                    speed = Mathf.MoveTowards(speed, 0.24f + 0.1f * Rage, 0.01f);
                    if (modeTick % 110 == 1) Converge(target.DrawPos, Rage > 0.5f ? 3 : 2, 6);
                    if (modeTick % 20 == 0) Splashes(BodyLength, 4, 3f);
                    if (modeTick >= 380 + (int)(160 * Rage)) StartCircling(tick, false);
                    break;
                }
                case Mode.Frenzy:
                {
                    // Leaps wildly around its circle, then gulps everything inside it and spits it all back out.
                    if (frenzyStage == 0)
                    {
                        surfaceTarget = 1.3f; jawTarget = 0.4f;
                        Steer(Mathf.Atan2(leapTo.z - head.z, leapTo.x - head.x), 7f);
                        speed = Mathf.MoveTowards(speed, 0.5f, 0.05f);
                        if (modeTick % 4 == 0) Splashes(4f, 2, 3f);
                        if (new Vector2(leapTo.x - head.x, leapTo.z - head.z).magnitude < 2.2f || modeTick > 200)
                        {
                            Play("OS_Leviathan_Splash"); Shake(3.5f);
                            Splashes(BodyLength * 0.6f, 14, 5f);
                            modeTick = 0;
                            if (--leapsLeft > 0) PickLeap(); else frenzyStage = 1;
                        }
                    }
                    else if (frenzyStage == 1)
                    {
                        speed = Mathf.MoveTowards(speed, 0.05f, 0.05f);
                        jawTarget = 1f;
                        if (modeTick == 10) Gulp();
                        if (modeTick >= 40) { frenzyStage = 2; modeTick = 0; Play("OS_Leviathan_Groan"); }
                    }
                    else if (frenzyStage == 2)
                    {
                        jawTarget = 0f; speed = 0.03f;
                        HoldGulped();
                        if (modeTick >= 130) { frenzyStage = 3; modeTick = 0; }
                    }
                    else
                    {
                        jawTarget = 1f;
                        if (modeTick == 8) Spit();
                        if (modeTick >= 60) { jawTarget = 0f; StartCircling(tick, false); }
                    }
                    break;
                }
                case Mode.Leap:
                {
                    if (Under) { DeepRam(tick); break; }      // nothing leaps under the sea: there, this is the long charge
                    Vector3 ld = new Vector3(Mathf.Cos(leapAngle), 0f, Mathf.Sin(leapAngle));
                    if (leapStage == 0)
                    {
                        // Sounding: flukes up, down into the black, and around behind where it will launch.
                        surfaceTarget = -1.6f; surface = Mathf.MoveTowards(surface, -1.6f, 0.012f);
                        jawTarget = 0f; tailTarget = modeTick < 40 ? 1f : 0f;
                        if (modeTick == 25) { Play("OS_Leviathan_Splash"); Splashes(BodyLength * 0.6f, 10, 4f); }
                        Vector3 app = leapStart - ld * 14f;
                        Steer(Mathf.Atan2(app.z - head.z, app.x - head.x), 3.5f);
                        speed = Mathf.MoveTowards(speed, 0.32f, 0.01f);
                        if (new Vector2(app.x - head.x, app.z - head.z).magnitude < 3f || modeTick > 320) { leapStage = 1; modeTick = 0; }
                    }
                    else if (leapStage == 1)
                    {
                        // Rushing up from the deep.
                        surfaceTarget = -1.6f;
                        Steer(Mathf.Atan2(leapStart.z - head.z, leapStart.x - head.x), 6f);
                        speed = Mathf.MoveTowards(speed, 0.38f, 0.02f);
                        if (modeTick % 12 == 0) SplashAt(leapStart, 3f, 2);
                        if (new Vector2(leapStart.x - head.x, leapStart.z - head.z).magnitude < 1.5f || modeTick > 160)
                        {
                            head = leapStart; heading = leapAngle;
                            trail.Clear();
                            for (int i = 26; i >= 0; i--) trail.Add(head - ld * i);
                            leapStage = 2; modeTick = 0; leapTravel = 0f; speed = 0.3f;
                            Play("OS_Leviathan_Roar"); Play("OS_Leviathan_Splash");
                            Shake(7f);
                            SplashAt(leapStart, 6f, 26);
                        }
                    }
                    else if (leapStage == 2)
                    {
                        // Airborne: the whole body hurled out of the sea in an arc, jaws agape on the way up.
                        heading = leapAngle; speed = 0.3f;
                        leapTravel += speed;
                        jawTarget = leapTravel < LeapLen * 0.55f ? 1f : 0.2f; tailTarget = 0.6f;
                        surface = surfaceTarget = 1f;
                        if (!leapImpact && leapTravel >= LeapLen + 7f) { leapImpact = true; LeapImpact(); }
                        if (leapTravel >= LeapLen + BodyLength + 1f) { leapStage = 3; modeTick = 0; surface = -0.4f; surfaceTarget = 0.55f; }
                    }
                    else
                    {
                        speed = Mathf.MoveTowards(speed, 0.1f, 0.01f);
                        jawTarget = 0f; tailTarget = 0f; surfaceTarget = 0.55f;
                        if (modeTick >= 90) StartCircling(tick, false);
                    }
                    break;
                }
                case Mode.Scythe:
                {
                    // Whips its whole body around a pivot: the tail sweeps a full circle.
                    surfaceTarget = 1f; jawTarget = 0.5f;
                    float ang = Mathf.Atan2(head.z - spinPivot.z, head.x - spinPivot.x);
                    Vector3 want = spinPivot + new Vector3(Mathf.Cos(ang + 0.5f * orbitDir), 0f, Mathf.Sin(ang + 0.5f * orbitDir)) * 7.5f;
                    Steer(Mathf.Atan2(want.z - head.z, want.x - head.x), 9f);
                    speed = Mathf.MoveTowards(speed, 0.38f + 0.12f * Rage, 0.04f);
                    if (modeTick > 30) ScytheHits();
                    if (modeTick % 3 == 0) Splashes(BodyLength, 3, 3.5f);
                    if (modeTick >= 150) StartCircling(tick, false);
                    break;
                }
                case Mode.Drag:
                {
                    // Drags everyone near toward its jaws, then snaps them shut.
                    speed = Mathf.MoveTowards(speed, 0.02f, 0.01f);
                    surfaceTarget = 0.8f; jawTarget = 0.85f;
                    if (ValidTarget(target)) Steer(Mathf.Atan2(target.DrawPos.z - head.z, target.DrawPos.x - head.x), 2f);
                    if (modeTick % 15 == 0) DragPull(modeTick % 30 == 0);
                    if (modeTick == 230)
                    {
                        Play("OS_Leviathan_Roar"); Shake(5f);
                        jaw = 0f; jawTarget = 0f;
                        Vector3 sp, st;
                        Spine(-1f, out sp, out st);
                        Blast(sp, 3.8f, 24f, 60f, 2, 90);
                    }
                    if (modeTick >= 260) StartCircling(tick, false);
                    break;
                }
                case Mode.Dying:
                {
                    jawTarget = modeTick < 260 ? 1f : 0.3f;
                    speed = Mathf.MoveTowards(speed, 0.01f, 0.004f);
                    Steer(heading + 0.3f * Mathf.Deg2Rad, 0.4f);
                    surfaceTarget = modeTick < 200 ? 1.3f : -1.2f;
                    if (modeTick == 200) { Play("OS_Leviathan_Wail"); Shake(4f); }
                    if (modeTick == 300)
                    {
                        try { LayCarcass(); }
                        catch (Exception e) { Carcass.Close(); Log.Error("[Open Seas] the Devil Whale's carcass: " + e); }
                    }
                    if (modeTick % 15 == 0) Splashes(BodyLength, 3, 3.5f);
                    if (modeTick >= 720) { End(); return; }
                    break;
                }
                case Mode.Diving:
                {
                    surfaceTarget = -0.4f; jawTarget = 0f; tailTarget = 0f;
                    Steer(Mathf.Atan2(goal.z - head.z, goal.x - head.x), 1.2f);
                    speed = Mathf.MoveTowards(speed, 0.1f, 0.003f);
                    if (Gone()) { End(); return; }
                    break;
                }
            }
            // Move.
            // It keeps to the water: it bends along the coast, and comes about where the way is shut. (A leap is in
            // the air; a lunge that meets the shore ends there.)
            bool go = true;
            if (Under) go = DeepWay(tick);            // under the sea it keeps clear of rock instead of land
            else if (mode == Mode.Lunge)
            {
                if (!WaterWay.Clear(map, head, Mathf.Atan2(lungeDir.z, lungeDir.x), 3.5f, 0f))
                { go = false; speed = 0.02f; mode = Mode.LungeRecover; modeTick = 0; Play("OS_Leviathan_Groan"); }
            }
            else if (mode != Mode.Dying && !(mode == Mode.Leap && leapStage == 2))
                go = WaterWay.Guard(map, head, ref heading, speed, 2.5f, 5f);
            Vector3 dir = mode == Mode.Lunge ? lungeDir : HeadDir;
            if (go) head += dir * speed;
            if (trail.Count == 0 || (head - trail[trail.Count - 1]).sqrMagnitude > 0.09f)
            {
                trail.Add(head);
                float total = 0f;
                int keep = trail.Count - 1;
                for (int i = trail.Count - 1; i > 0; i--) { total += (trail[i] - trail[i - 1]).magnitude; keep = i - 1; if (total > BodyLength + 6f) break; }
                if (keep > 0) trail.RemoveRange(0, keep);
            }
            surface = Mathf.MoveTowards(surface, surfaceTarget, 0.008f);
            jaw = Mathf.MoveTowards(jaw, jawTarget, 0.04f);
            tail = Mathf.MoveTowards(tail, tailTarget, 0.03f);
        }

        void Steer(float want, float maxDegPerTick)
        {
            float d = Mathf.DeltaAngle(heading * Mathf.Rad2Deg, want * Mathf.Rad2Deg);
            heading += Mathf.Clamp(d, -maxDegPerTick, maxDegPerTick) * Mathf.Deg2Rad;
        }

        bool Gone()
        {
            Vector3 tailPos, t;
            Spine(BodyLength, out tailPos, out t);
            float m = 8f;
            CellRect r = Bands.SeaRect(map);
            bool headOut = head.x < r.minX - m || head.z < r.minZ - m || head.x > r.maxX + 1 + m || head.z > r.maxZ + 1 + m;
            bool tailOut = tailPos.x < r.minX - m || tailPos.z < r.minZ - m || tailPos.x > r.maxX + 1 + m || tailPos.z > r.maxZ + 1 + m;
            Vector2 sc = Bands.SeaCenter(map);
            bool away = Vector3.Dot(HeadDir, head - new Vector3(sc.x, 0f, sc.y)) > 0f;
            return headOut && tailOut && away;
        }

        bool OutOfReach()
        {
            CellRect r = Bands.SeaRect(map);
            return head.x < r.minX - 6f || head.z < r.minZ - 6f || head.x > r.maxX + 7f || head.z > r.maxZ + 7f;
        }

        IntVec3 HeadCell()
        {
            CellRect r = Bands.SeaRect(map);
            return new IntVec3(Mathf.Clamp(Mathf.FloorToInt(head.x), r.minX, r.maxX), 0, Mathf.Clamp(Mathf.FloorToInt(head.z), r.minZ, r.maxZ));
        }

        void StartCircling(int tick, bool fresh = true)
        {
            mode = Mode.Circling; modeTick = 0;
            if (fresh) { fightEnd = scarredRun ? int.MaxValue : tick + Rand.RangeInclusive(7000, 11000); orbit = ValidTarget(target) ? target.DrawPos : head; }
            if (fresh && !scarredRun)
            {
                // SCENT OF THE WHALE
                bool scent = false;
                try { scent = Perfumed(target); } catch (Exception e) { Log.ErrorOnce("[Open Seas] the scent of the whale: " + e, 81223562); }
                if (scent)
                {
                    fightEnd = tick + (fightEnd - tick) * 4 / 5;
                    Messages.Message("The Devil Whale has the smell of ambergris from " + target.LabelShort + ". It is angry, but not for as long.", new LookTargets(target), MessageTypeDefOf.NeutralEvent, false);
                }
            }
            nextAttack = tick + Rand.RangeInclusive(300, 600);
        }

        public void Dive(string why)
        {
            if (mode == Mode.Diving || !active) return;
            mode = Mode.Diving; modeTick = 0;
            Vector2 c = Bands.SeaCenter(map);
            Vector2 away = new Vector2(head.x - c.x, head.z - c.y);
            if (away.sqrMagnitude < 1f) away = new Vector2(Mathf.Cos(heading), Mathf.Sin(heading));
            away.Normalize();
            float half = Bands.SeaHalfDiagonal(map);
            goal = new Vector3(c.x + away.x * (half + 50f), 0f, c.y + away.y * (half + 50f));
            Play("OS_Leviathan_Wail");
            Messages.Message(why, new LookTargets(HeadCell(), map), MessageTypeDefOf.PositiveEvent, true);
        }

        // Grievously hurt: it heals its worst wounds enough to live and flees.
        public void Wounded()
        {
            OceanWorld w = OceanWorld.Get;
            if (w != null && !scarredRun) w.leviathanScarred = true;        // it will remember this
            if (w != null) w.whaleDriven++;
            if (headPawn != null && headPawn.health != null)
            {
                var heal = new List<Hediff>();
                foreach (Hediff h in headPawn.health.hediffSet.hediffs) if (h is Hediff_Injury || h is Hediff_MissingPart) heal.Add(h);
                foreach (Hediff h in heal) headPawn.health.RemoveHediff(h);
            }
            Play("OS_Leviathan_Roar");
            Shake(5f);
            Dive(Under ? "Grievously wounded, the Devil Whale flees into the black water." : "Grievously wounded, the Devil Whale sinks away into the black water.");
        }

        public void Hurt(DamageInfo dinfo)
        {
            if (!active) return;
            Thing by = dinfo.Instigator;
            if (by != null && by.MapHeld != map) by = VehicleOrSelf(by);
            if (mode == Mode.Dying) return;
            if (mode == Mode.Passing) Provoke(by);
            else if (mode == Mode.Circling && !ValidTarget(target) && ValidTarget(by)) target = by;
        }

        // Someone on a ship's deck counts as the ship.
        Thing VehicleOrSelf(Thing t)
        {
            Thing best = null;
            float bd = float.MaxValue;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (!Mover.IsVehicle(p)) continue;
                float d = (p.DrawPos - head).sqrMagnitude;
                if (d < bd) { bd = d; best = p; }
            }
            return best ?? t;
        }

        void Provoke(Thing by)
        {
            if (mode != Mode.Passing) return;
            target = ValidTarget(by) ? by : PickTarget();
            mode = Mode.Rising; modeTick = 0;
            fightStart = Find.TickManager.TicksGame;
            OceanWorld record = OceanWorld.Get;
            if (record != null) record.whaleRisen++;
        }

        // The Scarred Devil Whale fights with the sea itself: while it fights, the tides are at 500% at least, climbing
        // toward 1000% the longer the fight drags on (full after about ten minutes at normal speed). 0 = no hold on them.
        public const int TideClimbTicks = 36000;
        public static float FightTides(Map map)
        {
            LeviathanSea s = For(map);
            if (s == null || !s.active || !s.scarredRun || !s.roseOnce || s.Under) return 0f;      // (under the sea there are no tides to seize)
            if (s.mode == Mode.Passing || s.mode == Mode.Dying || s.mode == Mode.Diving || s.mode == Mode.None) return 0f;
            if (s.fightStart < 0) s.fightStart = Find.TickManager.TicksGame;      // a save from before this was tracked
            float k = Mathf.Clamp01((Find.TickManager.TicksGame - s.fightStart) / (float)TideClimbTicks);
            return Mathf.Lerp(5f, 10f, k * k * (3f - 2f * k));
        }

        // Anything right in its way while passing.
        Thing InPath()
        {
            Vector3 d = HeadDir;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (IsPart(p) || p.Dead || p.Flying || Mover.IsFish(p)) continue;
                if (scentOn && (p.DrawPos - scentAt).sqrMagnitude < 81f) continue;        // AMBERGRIS ON THE WATER
                Vector3 rel = p.DrawPos - head;
                float ahead = rel.x * d.x + rel.z * d.z;
                float side = Mathf.Abs(rel.x * -d.z + rel.z * d.x);
                float near = calmPass ? 0.7f : 1f;              // ANSWERING THE SONG
                if (ahead > -1f && ahead < 9f * near && side < (4f + (Mover.IsVehicle(p) ? 1.5f : 0f)) * near && (!Under || DeepNotices(p)))
                {
                    bool spared = false;                        // THE CALL AT SEA
                    try { spared = Mover.IsVehicle(p) && DeckCall(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the call at sea: " + e, 81223735); }
                    if (spared) continue;
                    return p;
                }
            }
            return null;
        }

        bool ValidTarget(Thing t)
        {
            if (t == null || !t.Spawned || t.Map != map || !Bands.InSea(map, t.Position)) return false;
            Pawn p = t as Pawn;
            if (p != null && (p.Dead || IsPart(p))) return false;
            return Under ? DeepPrey(t.Position) : Sea.IsSeaWater(t.Position, map);
        }

        Thing PickTarget()
        {
            Thing best = null;
            float bestScore = float.MaxValue;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (IsPart(p) || p.Dead || p.Flying || Mover.IsFish(p) || !(Under ? DeepPrey(p.Position) : Sea.IsSeaWater(p.Position, map)) || !Bands.InSea(map, p.Position)) continue;
                float d = (p.DrawPos - head).magnitude;
                if (d > 90f) continue;
                float score = d * (p.Faction == Faction.OfPlayer || PirateShips.IsPirateShip(p) ? 0.6f : 1f) * (Mover.IsVehicle(p) ? 0.8f : 1f);
                try { if (!scarredRun && Perfumed(p)) score *= 1.5f; } catch (Exception) { }     // SCENT OF THE WHALE
                if (score < bestScore) { bestScore = score; best = p; }
            }
            return best;
        }

        // SCENT OF THE WHALE: this one, or somebody in this boat's crew, wears ambergris perfume.
        public static bool Perfumed(Thing t)
        {
            Pawn p = t as Pawn;
            if (p == null) return false;
            ThoughtDef th = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_Perfumed");
            if (th == null) return false;
            if (Mover.IsVehicle(p))
            {
                List<Pawn> crew = ShipSpawner.CrewOf(p);
                if (crew == null) return false;
                for (int i = 0; i < crew.Count; i++)
                    if (crew[i] != null && crew[i].needs != null && crew[i].needs.mood != null && crew[i].needs.mood.thoughts.memories.GetFirstMemoryOfDef(th) != null) return true;
                return false;
            }
            return p.needs != null && p.needs.mood != null && p.needs.mood.thoughts.memories.GetFirstMemoryOfDef(th) != null;
        }

        static float TargetRadius(Thing t)
        {
            if (t == null) return 0f;
            try { CellRect r = t.OccupiedRect(); return Mathf.Max(r.Width, r.Height) * 0.5f; } catch { return 0.5f; }
        }

        // ------------------------------------------------------------------ attacks
        void Attack(int tick)
        {
            if (scarredRun) { ScarredAttack(tick); return; }
            float r = Rand.Value;
            if (r < 0.4f) { mode = Mode.LungeWindup; modeTick = 0; Play("OS_Leviathan_Roar"); Shake(2.5f); }
            else if (r < 0.65f) { mode = Mode.Slam; modeTick = 0; Play("OS_Leviathan_Groan"); }
            else if (r < 0.85f) { WailAttack(); }
            else { Undertow(); }
            nextAttack = tick + Rand.RangeInclusive(420, 760);
        }

        // ------------------------------------------------------------------ the scarred one's moveset
        // Breach (from below), geyser barrage, shockwave roar, maelstrom - and near death, the abyssal tide. Every
        // wound makes it faster, more frequent and harder-hitting (Rage 0 at full health .. 1 near death).
        void ScarredAttack(int tick)
        {
            float rage = Rage;
            if (rage >= 0.9f && tick >= nextLastStand) LastStand(tick);          // below 10%: the drowning dark
            var options = new List<KeyValuePair<int, float>>
            {
                new KeyValuePair<int, float>(0, 0.32f),                    // breach
                new KeyValuePair<int, float>(1, 0.26f),                    // geyser barrage
                new KeyValuePair<int, float>(2, 0.2f),                     // shockwave roar
                new KeyValuePair<int, float>(3, 0.22f),                    // maelstrom
            };
            if (rage > 0.55f) options.Add(new KeyValuePair<int, float>(4, 0.2f + 0.3f * rage));   // abyssal tide
            options.Add(new KeyValuePair<int, float>(5, 0.16f));                 // leaping frenzy (no damage)
            options.Add(new KeyValuePair<int, float>(6, 0.2f));                  // tail scythe
            options.Add(new KeyValuePair<int, float>(7, 0.2f));                  // undertow drag
            options.Add(new KeyValuePair<int, float>(8, 0.2f + 0.15f * rage));   // the leap: sounds deep, then hurls itself out of the sea
            KeyValuePair<int, float> pick;
            options.TryRandomElementByWeight(o => o.Value, out pick);
            switch (pick.Key)
            {
                case 0:
                    breachAt = ValidTarget(target) ? target.DrawPos : head;
                    mode = Mode.StalkUnder; modeTick = 0;
                    Play("OS_Leviathan_Groan");
                    break;
                case 1:
                    GeyserBarrage(tick);
                    break;
                case 2:
                    Play("OS_Leviathan_Roar"); Play("OS_Leviathan_Wail");
                    Shake(5f + 3f * rage);
                    jaw = Mathf.Max(jaw, 0.8f);
                    rings.Add(new Shockwave { center = head, radius = 0f, maxRadius = 22f + 10f * rage });
                    break;
                case 3:
                    mode = Mode.Maelstrom; modeTick = 0;
                    if (ValidTarget(target)) orbit = target.DrawPos;
                    Events ev = Events.For(map);
                    if (Under) { if (ValidTarget(target)) DeepVortex(target.DrawPos, 9f, 700 + (int)(400 * rage), orbitDir > 0); }
                    else
                    if (ev != null && ValidTarget(target))
                    {
                        var w = new Whirlpool { center = target.Position, radius = 9f, clockwise = orbitDir > 0 };
                        w.totalTicks = w.ticksLeft = 700 + (int)(400 * rage);
                        ev.whirlpools.Add(w);
                    }
                    Play("OS_Leviathan_Groan");
                    break;
                case 4:
                    AbyssalTide();
                    break;
                case 5:
                    mode = Mode.Frenzy; modeTick = 0; frenzyStage = 0;
                    leapsLeft = 3 + (rage > 0.7f ? 1 : 0);
                    if (ValidTarget(target)) orbit = target.DrawPos;
                    PickLeap();
                    break;
                case 8:
                    StartLeap();
                    break;
                case 6:
                    mode = Mode.Scythe; modeTick = 0;
                    { Vector3 pv, pt; Spine(9.5f, out pv, out pt); spinPivot = pv; }
                    scytheHit.Clear();
                    Play("OS_Leviathan_Roar"); Shake(3f);
                    break;
                case 7:
                    mode = Mode.Drag; modeTick = 0;
                    Play("OS_Leviathan_Groan"); Play("OS_Leviathan_Wail");
                    break;
            }
            // Frenzy: near death, it strikes again almost at once.
            float gap = Mathf.Lerp(560f, 170f, rage);
            nextAttack = tick + Mathf.RoundToInt(gap * Rand.Range(0.8f, 1.2f));
            if (rage > 0.7f && pick.Key != 0 && pick.Key != 3 && Rand.Chance(0.4f)) GeyserBarrage(tick + 40);
        }

        // ---- leaping frenzy (no damage: it only scatters formations)
        int frenzyStage, leapsLeft;
        // The Leap (Scarred only): 0 sounding into the deep, 1 rushing up, 2 airborne, 3 settling after the crash.
        public int leapStage;
        public Vector3 leapStart, leapLand;
        public float leapAngle, leapTravel;
        public const float LeapLen = 28f;        // launch to landing, along the water
        bool leapImpact;

        // How high (0..1) the body is at `s` cells behind the snout, mid-leap.
        public float LeapHeight(float s)
        {
            if (mode != Mode.Leap || leapStage != 2) return 0f;
            float u = leapTravel - s;
            if (u <= 0f || u >= LeapLen) return 0f;
            return Mathf.Sin(Mathf.PI * u / LeapLen);
        }

        public void StartLeap()
        {
            if (Under) { DeepStartRam(); return; }            // nothing leaps under the sea: the long charge
            Vector3 aim = ValidTarget(target) ? target.DrawPos : head;
            CellRect r = Bands.SeaRect(map).ContractedBy(4);
            float a = Rand.Range(0f, Mathf.PI * 2f);
            for (int i = 0; i < 16; i++)
            {
                float t = Rand.Range(0f, Mathf.PI * 2f);
                Vector3 d = new Vector3(Mathf.Cos(t), 0f, Mathf.Sin(t));
                Vector3 st = aim - d * LeapLen, ap = st - d * 14f;
                if (r.Contains(st.ToIntVec3()) && r.Contains(ap.ToIntVec3()) && Sea.IsSeaWater(st.ToIntVec3(), map)) { a = t; break; }
            }
            leapAngle = a;
            Vector3 ld = new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a));
            leapLand = aim;
            leapStart = aim - ld * LeapLen;
            leapStage = 0; leapTravel = 0f; leapImpact = false;
            mode = Mode.Leap; modeTick = 0;
            Play("OS_Leviathan_Groan");
        }

        void LeapImpact()
        {
            Vector3 ld = new Vector3(Mathf.Cos(leapAngle), 0f, Mathf.Sin(leapAngle));
            Vector3 at = leapLand + ld * 2f;
            Play("OS_Leviathan_Slam"); Play("OS_Leviathan_Splash"); Play("OS_Leviathan_Roar");
            Shake(12f);
            Blast(at, 8f + 2f * Rage, 34f, 140f, 6, 180);
            rings.Add(new Shockwave { center = at, radius = 0f, maxRadius = 34f + 10f * Rage });
            SplashAt(at, 11f, 45);
            // Monstrous waves out in every direction.
            Events ev = Events.For(map);
            if (ev != null)
            {
                int n = 16;
                float off = Rand.Range(0f, Mathf.PI * 2f);
                for (int k = 0; k < n; k++)
                    SwellSystem.SpawnFrom(ev, new Vector2(at.x, at.z), off + k * Mathf.PI * 2f / n, 4, 26f + 8f * Rage);
            }
        }

        void SplashAt(Vector3 c, float radius, int count)
        {
            if (Find.CurrentMap != map) return;
            if (Under) { Deep.Bubbles(c, map, radius, count); Deep.Silt(c, map, radius, Mathf.Max(1, count / 6)); return; }
            for (int i = 0; i < count; i++)
            {
                Vector2 o = Rand.InsideUnitCircle * radius;
                Vector3 p = c + new Vector3(o.x, 0f, o.y);
                IntVec3 cell = p.ToIntVec3();
                if (cell.InBounds(map) && cell.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(3f, 6.5f), Rand.Range(4f, 10f));
            }
        }
        Vector3 leapTo;
        readonly List<Thing> gulped = new List<Thing>();
        public Vector3 spinPivot;
        readonly HashSet<int> scytheHit = new HashSet<int>();

        float CircleRadius { get { return 13f + TargetRadius(target); } }

        void PickLeap()
        {
            float a = Rand.Range(0f, Mathf.PI * 2f);
            leapTo = orbit + new Vector3(Mathf.Cos(a), 0f, Mathf.Sin(a)) * CircleRadius * Rand.Range(0.4f, 0.9f);
            CellRect r = Bands.SeaRect(map);
            leapTo.x = Mathf.Clamp(leapTo.x, r.minX + 2, r.maxX - 2);
            leapTo.z = Mathf.Clamp(leapTo.z, r.minZ + 2, r.maxZ - 2);
            if (Under) leapTo = DeepDartPoint(leapTo);
            Play("OS_Leviathan_Roar");
        }

        void Gulp()
        {
            gulped.Clear();
            Play("OS_Leviathan_Splash"); Play("OS_Leviathan_Roar");
            Shake(6f);
            float R = CircleRadius;
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (IsPart(p) || p.Dead || Favor.Has(p) || !Bands.InSea(map, p.Position)) continue;
                if ((p.DrawPos - orbit).sqrMagnitude > R * R) continue;
                if (Under && DeepSheltered(head, p)) continue;
                if (Mover.IsVehicle(p))
                {
                    Vector3 o = p.DrawPos - orbit;
                    Mover.TryShove(p, Mover.StepFor(new Vector2(o.x, o.z)), Rand.RangeInclusive(4, 8), true);    // too big to swallow: tossed
                    continue;
                }
                gulped.Add(p);
            }
            foreach (Thing t in new List<Thing>(GenRadial.RadialDistinctThingsAround(orbit.ToIntVec3(), map, R, true)))
                if (t.def.category == ThingCategory.Item && t.Spawned && Bands.InSea(map, t.Position) && !(Under && DeepSheltered(head, t))) gulped.Add(t);
            HoldGulped();
            if (gulped.Count > 0)
                Messages.Message("The Devil Whale swallows everything in its circle!", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatSmall, false);
        }

        // Inside its mouth: kept at its head, helpless.
        void HoldGulped()
        {
            Vector3 hp, ht;
            Spine(0.8f, out hp, out ht);
            foreach (Thing t in gulped)
            {
                if (t == null || !t.Spawned) continue;
                IntVec3 c = (hp + new Vector3(Rand.Range(-1.2f, 1.2f), 0f, Rand.Range(-1.2f, 1.2f))).ToIntVec3();
                Pawn p = t as Pawn;
                if (p != null)
                {
                    if (p.Position != c) Mover.Teleport(p, c);
                    if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(60, headPawn, false, false, false);
                }
            }
        }

        // Spat back out in every direction - no harm done, but the formation is gone.
        void Spit()
        {
            Play("OS_Leviathan_Roar"); Play("OS_Leviathan_Splash");
            Shake(4f);
            foreach (Thing t in gulped)
            {
                if (t == null || !t.Spawned) continue;
                float a = Rand.Range(0f, Mathf.PI * 2f);
                Mover.TryShove(t, Mover.StepFor(new Vector2(Mathf.Cos(a), Mathf.Sin(a))), Rand.RangeInclusive(6, 13), true);
                Pawn p = t as Pawn;
                if (p != null && p.Spawned && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(70, headPawn, false, true, false);
                if (Under) { if (t.Spawned) Deep.Splash(t.DrawPos, map, 2.5f, 5f); }
                else
                if (t.Spawned && t.Position.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(t.DrawPos, map, 2.5f, 5f);
            }
            gulped.Clear();
        }

        // ---- tail scythe
        void ScytheHits()
        {
            float m = Might;
            for (float s = 11f; s <= BodyLength; s += 2.5f)
            {
                Vector3 p, t;
                Spine(s, out p, out t);
                IntVec3 c = p.ToIntVec3();
                if (!c.InBounds(map)) continue;
                foreach (Thing th in new List<Thing>(GenRadial.RadialDistinctThingsAround(c, map, 3.2f, true)))
                {
                    Pawn pw = th as Pawn;
                    if (pw == null || IsPart(pw) || pw.Dead || scytheHit.Contains(pw.thingIDNumber)) continue;
                    if (Under && DeepSheltered(p, pw)) continue;
                    scytheHit.Add(pw.thingIDNumber);
                    Vector3 o = pw.DrawPos - spinPivot;
                    IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z));
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, (Mover.IsVehicle(pw) ? 50f : 18f) * m * Rand.Range(0.8f, 1.2f), 0.3f, -1f, headPawn));
                    if (pw.Spawned && !pw.Dead)
                    {
                        if (!Mover.IsVehicle(pw) && pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(90, headPawn, false, true, false);
                        Mover.TryShove(pw, step, Mover.IsVehicle(pw) ? 3 : Rand.RangeInclusive(4, 6), true);
                        if (Under) DeepCrush(pw, step);
                    }
                    Play("OS_Leviathan_Splash");
                }
            }
        }

        // ---- undertow drag
        void DragPull(bool vehiclesToo)
        {
            Vector3 hp, ht;
            Spine(-1f, out hp, out ht);
            foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
            {
                if (IsPart(p) || p.Dead || Favor.Has(p) || !Bands.InSea(map, p.Position)) continue;
                Vector3 o = hp - p.DrawPos;
                if (o.sqrMagnitude > 17f * 17f || o.sqrMagnitude < 2.5f) continue;
                if (Mover.IsVehicle(p) && !vehiclesToo) continue;
                if (Under && DeepSheltered(hp, p)) continue;
                Mover.TryShove(p, Mover.StepFor(new Vector2(o.x, o.z)), 1, true);
                if (!Mover.IsVehicle(p) && p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(20, headPawn, false, false, false);
                if (Under) { if (p.Spawned && Rand.Chance(0.4f)) Deep.Splash(p.DrawPos, map, 1.4f, 2.5f); }
                else
                if (p.Spawned && p.Position.ShouldSpawnMotesAt(map) && Rand.Chance(0.4f)) FleckMaker.WaterSplash(p.DrawPos, map, 1.4f, 2.5f);
            }
        }

        // ---- below 10%: the drowning dark
        int nextLastStand;

        void LastStand(int tick)
        {
            nextLastStand = tick + 2400;
            Play("OS_Leviathan_Wail"); Play("OS_Leviathan_Roar"); Play("OS_Leviathan_Slam");
            Shake(10f);
            if (Under) { DeepLastStand(tick); return; }       // no sea to drag down there: the water itself is set spinning
            Events ev = Events.For(map);
            if (ev != null)
            {
                ev.surgeUntil = tick + 1800; ev.surgeMult = 2.5f;          // the whole sea heaves
                int n = 0;
                foreach (Pawn p in new List<Pawn>(map.mapPawns.AllPawnsSpawned))
                {
                    if (n >= 6) break;
                    if (IsPart(p) || p.Dead || Favor.Has(p) || !Bands.InSea(map, p.Position) || !Sea.IsSeaWater(p.Position, map)) continue;
                    if ((p.DrawPos - head).sqrMagnitude > 35f * 35f) continue;
                    var w = new Whirlpool { center = p.Position, radius = 5f, clockwise = Rand.Bool };
                    w.totalTicks = w.ticksLeft = 900;
                    ev.whirlpools.Add(w);
                    n++;
                }
            }
            if (ValidTarget(target)) Converge(target.DrawPos, 4, 4);
            Messages.Message("Dying, the Devil Whale drags the whole sea down with it!", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatBig, false);
        }

        void GeyserBarrage(int from)
        {
            Vector3 c = ValidTarget(target) ? target.DrawPos : head;
            int n = 4 + Mathf.RoundToInt(7f * Rage);
            for (int i = 0; i < n; i++)
            {
                Vector3 at = c + new Vector3(Rand.Range(-7f, 7f), 0f, Rand.Range(-7f, 7f));
                if (i == 0) at = c;                                       // one always right under the target
                IntVec3 cell = at.ToIntVec3();
                if (!cell.InBounds(map) || !(Under ? DeepPrey(cell) : Powers.IsWater(cell, map))) continue;
                geysers.Add(new Geyser { at = at, fireTick = from + 70 + Mathf.RoundToInt(i * Mathf.Lerp(28f, 12f, Rage)), radius = 1.9f });
            }
            Play("OS_Leviathan_Groan");
        }

        void AbyssalTide()
        {
            if (Under) { DeepTide(); return; }                // no waves under the sea: currents
            Events ev = Events.For(map);
            if (ev == null || !ValidTarget(target)) return;
            Play("OS_Leviathan_Wail"); Play("OS_Leviathan_Roar");
            Shake(6f);
            Vector2 c = Bands.SeaCenter(map);
            Vector2 tp = new Vector2(target.DrawPos.x, target.DrawPos.z);
            float baseA = Rand.Range(0f, Mathf.PI * 2f);
            for (int k = 0; k < 3; k++)
            {
                float a = baseA + k * Mathf.PI * 2f / 3f;
                Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Swell s = SwellSystem.SpawnFrom(ev, tp - d * 40f, a, 4, 30f);
                s.speed = 0.14f;
            }
            Messages.Message("The sea rises at the Devil Whale's call.", new LookTargets(target), MessageTypeDefOf.ThreatBig, false);
        }

        // Swells converging on a point from every side.
        void Converge(Vector3 at, int tier, int dirs)
        {
            if (Under) { DeepConverge(at, tier, dirs); return; }
            Events ev = Events.For(map);
            if (ev == null) return;
            Vector2 c = Bands.SeaCenter(map);
            Vector2 tp = new Vector2(at.x, at.z);
            float spin = Rand.Range(0f, Mathf.PI * 2f);
            for (int k = 0; k < dirs; k++)
            {
                float a = spin + k * Mathf.PI * 2f / dirs;
                Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a));
                Swell s = SwellSystem.SpawnFrom(ev, tp - d * 18f, a, tier, 10f);
                s.speed = 0.15f;
                s.endPos = Vector2.Dot(tp - c, s.dir) + 2f;
            }
        }

        // Everything within `radius` of a point: hit and hurled outward. Damage grows with its rage.
        void Blast(Vector3 at, float radius, float pawnDmg, float hullDmg, int shove, int stun)
        {
            IntVec3 c = at.ToIntVec3();
            if (!c.InBounds(map)) return;
            float m = Might;
            foreach (Thing th in GenRadial.RadialDistinctThingsAround(c, map, radius, true))
            {
                if (th == null || !th.Spawned || IsPart(th)) continue;
                if (Under && DeepSheltered(at, th)) continue;         // rock and walls shelter what is behind them
                Pawn pw = th as Pawn;
                Vector3 outward = th.DrawPos - at;
                IntVec3 step = Mover.StepFor(new Vector2(outward.x, outward.z).sqrMagnitude < 0.01f ? new Vector2(1f, 0f) : new Vector2(outward.x, outward.z));
                if (pw != null && Mover.IsVehicle(pw))
                {
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, hullDmg * m * Rand.Range(0.8f, 1.2f), 0.5f, -1f, headPawn));
                    if (pw.Spawned) Mover.TryShove(pw, step, shove, true);
                }
                else if (pw != null)
                {
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Bite, pawnDmg * m * Rand.Range(0.8f, 1.2f), 0.6f, -1f, headPawn));
                    if (pw.Spawned && !pw.Dead)
                    {
                        if (pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(stun, headPawn, false, true, false);
                        Mover.TryShove(pw, step, shove, true);
                        if (Under) DeepCrush(pw, step);
                    }
                }
                else if (th.def.category == ThingCategory.Item) Mover.TryShove(th, step, shove, true);
            }
        }

        void Bubbles(Vector3 at, float r)
        {
            if (Under) { DeepChurn(at, r); return; }
            for (int i = 0; i < 2; i++)
            {
                Vector3 p = at + new Vector3(Rand.Range(-r, r), 0f, Rand.Range(-r, r));
                IntVec3 c = p.ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(0.8f, 1.6f), Rand.Range(1f, 2f));
            }
        }

        // Geysers erupt on time; shockwave rings spread and hit what they cross.
        void TickStrikes(int tick)
        {
            if (Under) DeepStrikes(tick);
            for (int i = geysers.Count - 1; i >= 0; i--)
            {
                Geyser g = geysers[i];
                if (tick < g.fireTick) continue;
                geysers.RemoveAt(i);
                IntVec3 c = g.at.ToIntVec3();
                if (!c.InBounds(map)) continue;
                if (i % 2 == 0) Play("OS_Leviathan_Splash");
                Shake(1.5f);
                if (Under) DeepBurst(g.at, g.radius);         // no geyser there: the water bursts where it stands
                else
                for (int k = 0; k < 6; k++)
                {
                    Vector3 p = g.at + new Vector3(Rand.Range(-1f, 1f), 0f, Rand.Range(-1f, 1f));
                    if (p.ToIntVec3().InBounds(map) && p.ToIntVec3().ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(p, map, Rand.Range(2.5f, 4.5f), Rand.Range(6f, 11f));
                }
                Blast(g.at, g.radius, 15f, 35f, 3, 70);
            }
            for (int i = rings.Count - 1; i >= 0; i--)
            {
                Shockwave r = rings[i];
                float prev = r.radius;
                r.radius += 0.45f;
                if (r.radius > r.maxRadius) { rings.RemoveAt(i); continue; }
                if (tick % 2 != 0) continue;
                float m = Might;
                foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
                {
                    if (IsPart(p) || p.Dead || r.hit.Contains(p.thingIDNumber)) continue;
                    if (Under && DeepIndoors(p.Position)) continue;      // (a sealed room keeps the pressure out)
                    float d = new Vector2(p.DrawPos.x - r.center.x, p.DrawPos.z - r.center.z).magnitude;
                    if (d < prev - 1.5f || d > r.radius + 0.5f) continue;
                    r.hit.Add(p.thingIDNumber);
                    Vector3 o = p.DrawPos - r.center;
                    IntVec3 step = Mover.StepFor(new Vector2(o.x, o.z));
                    if (Mover.IsVehicle(p))
                    {
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 30f * m, 0f, -1f, headPawn));
                        if (p.Spawned) Mover.TryShove(p, step, 2, true);
                    }
                    else
                    {
                        p.TakeDamage(new DamageInfo(DamageDefOf.Blunt, 13f * m, 0f, -1f, headPawn));
                        if (p.Spawned && !p.Dead)
                        {
                            if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(100, headPawn, false, true, false);
                            Mover.TryShove(p, step, 3, true);
                        }
                    }
                }
            }
        }

        // The end: no fleeing this time. It rears up one last time, roars, and sinks for good - leaving its heart.
        public void Slain()
        {
            if (mode == Mode.Dying) return;
            mode = Mode.Dying; modeTick = 0;
            geysers.Clear(); rings.Clear();
            OceanWorld w = OceanWorld.Get;
            if (w != null) w.leviathanSlain = true;
            Play("OS_Leviathan_Roar"); Play("OS_Leviathan_Wail");
            Shake(8f);
            if (headPawn != null && headPawn.mindState != null && headPawn.MentalState != null) headPawn.MentalState.RecoverFromState();
            foreach (Pawn p in segs) if (p != null && p.MentalState != null) p.MentalState.RecoverFromState();
            IntVec3 at = HeadCell();
            Find.LetterStack.ReceiveLetter("The Devil Whale is dead",
                (Under ? DeepDeathText() :
                "The Scarred Devil Whale rears up one last time, roars, and sinks into the deep it came from. It will not return.\n\n" +
                "Something glows in the water where it fell: the heart of the sea.")
                + "\n\nIts carcass will come to rest where it fell, with the heart still in it. The carcass will not rot and the sea will not carry it off. Select it and carve it, or break it open, when you are ready.",
                LetterDefOf.PositiveEvent, new LookTargets(at, map));
        }

        // Its carcass comes to rest where it sank, with the heart of the sea in it (Carcass.cs).
        void LayCarcass()
        {
            Vector3 headP, tailP, tanP;
            Spine(0f, out headP, out tanP); Spine(BodyLength, out tailP, out tanP);
            IntVec3 lieAt; float lieHeading;
            Carcass.Lie(headP, tailP, out lieAt, out lieHeading);
            LeviathanCarcass body = Carcass.Open(map, lieAt, "Whale", lieHeading, scarredRun);
            IntVec3 at = body != null ? body.Position : HeadCell();
            Thing heart = null;
            ThingDef heartDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_HeartOfTheSea");
            if (heartDef != null)
            {
                Thing h = ThingMaker.MakeThing(heartDef);
                Carcass.Place(h, at, map, out heart);
            }
            Carcass.Close();
            Messages.Message(body != null ? "The Devil Whale's carcass has come to rest. The heart of the sea is still in it." : "The heart of the sea has come up where the Devil Whale sank.",
                heart != null ? new LookTargets(heart) : new LookTargets(at, map), MessageTypeDefOf.PositiveEvent, false);
        }

        void LungeHits()
        {
            Vector3 front, t;
            Spine(0f, out front, out t);
            for (int k = 0; k < 3; k++)
            {
                Vector3 p;
                Spine(k * 2f, out p, out t);
                IntVec3 c = new IntVec3(Mathf.FloorToInt(p.x), 0, Mathf.FloorToInt(p.z));
                if (!c.InBounds(map)) continue;
                foreach (Thing th in GenRadial.RadialDistinctThingsAround(c, map, 3.4f, true))
                {
                    if (th == null || !th.Spawned || IsPart(th) || lungeHit.Contains(th.thingIDNumber)) continue;
                    Pawn pw = th as Pawn;
                    if (pw == null && th.def.category != ThingCategory.Item) continue;
                    if (Under && DeepSheltered(p, th)) continue;
                    lungeHit.Add(th.thingIDNumber);
                    Vector3 side = new Vector3(-lungeDir.z, 0f, lungeDir.x);
                    float sgn = Mathf.Sign(Vector3.Dot(th.DrawPos - p, side));
                    if (sgn == 0f) sgn = 1f;
                    IntVec3 shove = Mover.StepFor(new Vector2(side.x * sgn + lungeDir.x * 0.6f, side.z * sgn + lungeDir.z * 0.6f));
                    if (pw != null && Mover.IsVehicle(pw))
                    {
                        pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Rand.Range(55f, 95f), 0.4f, -1f, headPawn));
                        if (pw.Spawned) Mover.TryShove(pw, shove, Rand.RangeInclusive(3, 6), true);
                        Shake(4f);
                    }
                    else if (pw != null)
                    {
                        pw.TakeDamage(new DamageInfo(DamageDefOf.Bite, Rand.Range(18f, 34f), 0.5f, -1f, headPawn));
                        if (pw.Spawned && !pw.Dead)
                        {
                            if (pw.stances != null && pw.stances.stunner != null) pw.stances.stunner.StunFor(150, headPawn, false, true, false);
                            Mover.TryShove(pw, shove, Rand.RangeInclusive(3, 5), true);
                            if (Under) DeepCrush(pw, shove);
                        }
                    }
                    else Mover.TryShove(th, shove, Rand.RangeInclusive(2, 5), true);
                }
            }
        }

        void TailSlam()
        {
            if (Under) { DeepTailBlow(); return; }            // no wave to throw there: a blow, silt, and a surge of water
            Vector3 tp, tan;
            Spine(BodyLength, out tp, out tan);
            Play("OS_Leviathan_Slam");
            Shake(5f);
            IntVec3 tc = new IntVec3(Mathf.FloorToInt(tp.x), 0, Mathf.FloorToInt(tp.z));
            for (int i = 0; i < 10; i++)
            {
                Vector3 sp = tp + new Vector3(Rand.Range(-3f, 3f), 0f, Rand.Range(-3f, 3f));
                IntVec3 sc = sp.ToIntVec3();
                if (sc.InBounds(map) && sc.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(sp, map, Rand.Range(3f, 6f), Rand.Range(4f, 8f));
            }
            if (tc.InBounds(map))
                foreach (Thing th in GenRadial.RadialDistinctThingsAround(tc, map, 4.5f, true))
                {
                    Pawn pw = th as Pawn;
                    if (pw == null || IsPart(pw) || pw.Dead) continue;
                    pw.TakeDamage(new DamageInfo(DamageDefOf.Blunt, Mover.IsVehicle(pw) ? Rand.Range(35f, 60f) : Rand.Range(12f, 22f), 0f, -1f, headPawn));
                }
            // The wave it throws.
            Events ev = Events.For(map);
            Vector3 at = ValidTarget(target) ? target.DrawPos : head;
            Vector2 d = new Vector2(at.x - tp.x, at.z - tp.z);
            if (ev != null && d.sqrMagnitude > 0.01f)
            {
                float ang = Mathf.Atan2(d.y, d.x);
                SwellSystem.SpawnFrom(ev, new Vector2(tp.x, tp.z), ang, Rand.Chance(0.4f) ? 4 : 3, 26f);
            }
        }

        void WailAttack()
        {
            Play("OS_Leviathan_Wail");
            Play("OS_Leviathan_Roar");
            Shake(5f);
            jawTarget = 0.6f;
            Terrify(35f, 180);
            Messages.Message("The Devil Whale's wail freezes everyone near it in terror.", new LookTargets(HeadCell(), map), MessageTypeDefOf.ThreatSmall, false);
        }

        void Undertow()
        {
            if (Under) { DeepUndertow(); return; }            // no whirlpool on a surface there: a spinning current
            Events ev = Events.For(map);
            if (ev == null || !ValidTarget(target)) return;
            Play("OS_Leviathan_Groan");
            var w = new Whirlpool { center = target.Position, radius = Rand.Range(6f, 8f), clockwise = orbitDir > 0 };
            w.totalTicks = w.ticksLeft = Rand.RangeInclusive(1200, 2000);
            ev.whirlpools.Add(w);
            Messages.Message("The Devil Whale churns the sea into a whirlpool beneath " + target.LabelShort + "!", new LookTargets(target), MessageTypeDefOf.ThreatSmall, false);
        }

        void Terrify(float radius, int ticks)
        {
            Vector3 h = head;
            foreach (Pawn p in map.mapPawns.AllPawnsSpawned)
            {
                if (IsPart(p) || p.Dead || Mover.IsVehicle(p) || !Bands.InSea(map, p.Position)) continue;
                if ((p.DrawPos - h).sqrMagnitude > radius * radius) continue;
                if (p.stances != null && p.stances.stunner != null) p.stances.stunner.StunFor(ticks, headPawn, false, true, false);
            }
        }

        void Splashes(float alongLen, int count, float size)
        {
            if (Under) { DeepSplashes(alongLen, count, size); return; }      // bubbles and silt, where nothing can splash
            for (int i = 0; i < count; i++)
            {
                Vector3 p, t;
                Spine(Rand.Range(0f, alongLen), out p, out t);
                Vector3 side = new Vector3(-t.z, 0f, t.x) * Rand.Range(-3.2f, 3.2f);
                Vector3 at = p + side;
                IntVec3 c = at.ToIntVec3();
                if (c.InBounds(map) && c.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(at, map, Rand.Range(size * 0.7f, size * 1.3f), Rand.Range(2f, 5f));
            }
        }

        // ------------------------------------------------------------------ voice and screen
        void Calls(int tick)
        {
            if (tick < nextCall) return;
            bool fighting = mode != Mode.Passing && mode != Mode.Diving;
            if (fighting)
            {
                Play(Rand.Chance(0.35f) ? "OS_Leviathan_Wail" : "OS_Leviathan_Groan");
                nextCall = tick + Rand.RangeInclusive(300, 650);
            }
            else
            {
                Play(Rand.Chance(0.7f) ? "OS_Leviathan_Wail" : "OS_Leviathan_Groan");
                nextCall = tick + Rand.RangeInclusive(900, 1700);
            }
        }

        void Play(string def)
        {
            if (def == "OS_Leviathan_Splash" && Under) return;          // nothing splashes under the sea
            SoundDef sd = DefDatabase<SoundDef>.GetNamedSilentFail(def);
            if (sd != null && Find.CurrentMap == map) sd.PlayOneShotOnCamera(map);
            if (Find.CurrentMap == map)
            {
                if (def == "OS_Leviathan_Roar" || def == "OS_Leviathan_Slam") FightMusic.Duck(0.55f);
                else if (def == "OS_Leviathan_Wail") FightMusic.Duck(0.4f);
                else if (def == "OS_Leviathan_Splash") FightMusic.Duck(0.25f);
            }
        }

        void Shake(float mag)
        {
            if (Find.CurrentMap == map && Find.CameraDriver != null && Find.CameraDriver.shaker != null) Find.CameraDriver.shaker.DoShake(mag);
        }

        // THE SLICK: is this cell within the slick poured today on this map?
        public static bool SlickAt(Map map, IntVec3 c)
        {
            LeviathanSea s = map == null ? null : For(map);
            if (s == null || s.slickDay != GenDate.DaysPassed) return false;
            Vector3 mid = s.SlickPos;
            float dx = c.x + 0.5f - mid.x, dz = c.z + 0.5f - mid.z;
            return dx * dx + dz * dz <= 81f;
        }

        static Material slickMat;
        void DrawSlick()
        {
            if (slickMat == null && (slickDay == GenDate.DaysPassed || StainOn)) slickMat = MaterialPool.MatFrom("OpenSeas/Leviathan/Slick", ShaderDatabase.Transparent);
            if (StainOn)
            {
                // THE SLICK DRIFTS: the stained sand, small and still
                Vector3 sand = stainAt.ToVector3Shifted();
                sand.y = AltitudeLayer.Filth.AltitudeFor();
                Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(sand, Quaternion.AngleAxis(stainAt.x * 37f, Vector3.up), new Vector3(5f, 1f, 5f)), slickMat, 0);
            }
            if (slickDay != GenDate.DaysPassed) return;
            if (slickMat == null) slickMat = MaterialPool.MatFrom("OpenSeas/Leviathan/Slick", ShaderDatabase.Transparent);
            float t = Time.realtimeSinceStartup;
            float size = 18f + 0.6f * Mathf.Sin(t * 0.4f);
            Vector3 at = new Vector3(SlickPos.x, AltitudeLayer.Filth.AltitudeFor(), SlickPos.z);
            Graphics.DrawMesh(MeshPool.plane10, Matrix4x4.TRS(at, Quaternion.AngleAxis(t * 2f, Vector3.up), new Vector3(size, 1f, size)), slickMat, 0);
        }

        public override void MapComponentUpdate()
        {
            if (Find.CurrentMap != map) return;
            try { DrawSlick(); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the slick: " + e, 81223612); }
            if (!active) return;
            try { LeviathanDrawer.Draw(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] drawing the Devil Whale: " + e, 81223011); }
        }
    }

    public static class LeviathanDebug
    {
        [DebugAction("Open Seas", "Summon the Devil Whale", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Summon()
        {
            LeviathanSea s = LeviathanSea.For(Find.CurrentMap);
            if (s == null) return;
            if (s.active) { Messages.Message("The Devil Whale is already here.", MessageTypeDefOf.RejectInput, false); return; }
            s.Arrive(Find.CameraDriver.MapPosition);
        }

        [DebugAction("Open Seas", "Summon the Scarred Devil Whale", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void SummonScarred()
        {
            LeviathanSea s = LeviathanSea.For(Find.CurrentMap);
            if (s == null) return;
            if (s.active) { Messages.Message("The Devil Whale is already here.", MessageTypeDefOf.RejectInput, false); return; }
            s.Arrive(Find.CameraDriver.MapPosition, true);        // (leaves the world's memory alone: once slain, it never comes back by itself)
        }

        [DebugAction("Open Seas", "Spawn the heart of the sea", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void SpawnHeart()
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail("OS_HeartOfTheSea");
            if (d != null) GenPlace.TryPlaceThing(ThingMaker.MakeThing(d), Find.CameraDriver.MapPosition, Find.CurrentMap, ThingPlaceMode.Near);
        }

        [DebugAction("Open Seas", "Provoke the Devil Whale", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Provoke()
        {
            LeviathanSea s = LeviathanSea.For(Find.CurrentMap);
            if (s != null && s.active) s.Hurt(new DamageInfo(DamageDefOf.Blunt, 1f));
        }

        [DebugAction("Open Seas", "Make the Devil Whale leap", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Leap()
        {
            LeviathanSea s = LeviathanSea.For(Find.CurrentMap);
            if (s == null || !s.active) { Messages.Message("The Devil Whale isn't here.", MessageTypeDefOf.RejectInput, false); return; }
            if (s.mode == LeviathanSea.Mode.Passing) s.Hurt(new DamageInfo(DamageDefOf.Blunt, 1f));
            s.StartLeap();
        }

        [DebugAction("Open Seas", "Send a tsunami (now, through the view)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void TsunamiNow()
        {
            Map map = Find.CurrentMap;
            Events ev = Events.For(map);
            if (ev == null) return;
            float a = Rand.Range(0f, Mathf.PI * 2f);
            Vector2 d = new Vector2(Mathf.Cos(a), Mathf.Sin(a)), perp = new Vector2(-d.y, d.x);
            IntVec3 cam = Find.CameraDriver.MapPosition;
            Vector2 rel = new Vector2(cam.x + 0.5f, cam.z + 0.5f) - Bands.SeaCenter(map);
            Tsunami.Spawn(ev, a, Vector2.Dot(rel, perp), Tsunami.Width(Bands.SeaSize(map)), Rand.Range(0.85f, 1.25f));
        }

        [DebugAction("Open Seas", "Tsunami warning (strikes in ~10 s)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void TsunamiSoon()
        {
            Events ev = Events.For(Find.CurrentMap);
            if (ev != null) Tsunami.Warn(ev, true);
        }

        [DebugAction("Open Seas", "Tsunami warning (normal)", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void TsunamiWarn()
        {
            Events ev = Events.For(Find.CurrentMap);
            if (ev != null) Tsunami.Warn(ev, false);
        }

        [DebugAction("Open Seas", "Send a monstrous wave", false, false, false, false, false, 0, false, allowedGameStates = AllowedGameStates.PlayingOnMap)]
        static void Wave()
        {
            Map map = Find.CurrentMap;
            Events ev = Events.For(map);
            if (ev == null) return;
            SwellSystem.SpawnTier(ev, SwellField.Intensity(map), Bands.SeaCenter(map), 4, ev.prevailing, 0f);
        }
    }
}

namespace OpenSeas
{
    public class MentalState_LeviathanWrath : MentalState
    {
        public override RandomSocialMode SocialModeMax() { return RandomSocialMode.Off; }
    }
}

namespace OpenSeas
{
    public class Geyser : IExposable
    {
        public Vector3 at;
        public int fireTick;
        public float radius;
        public void ExposeData() { Scribe_Values.Look(ref at, "at"); Scribe_Values.Look(ref fireTick, "fireTick"); Scribe_Values.Look(ref radius, "radius"); }
    }

    public class Shockwave
    {
        public Vector3 center;
        public float radius, maxRadius;
        public HashSet<int> hit = new HashSet<int>();
    }
}
