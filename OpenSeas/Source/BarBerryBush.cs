// THE BERRY BUSH BY THE DOOR (14 Dec, backlog 384). One grown up who asked for the berry cup for old times' sake
// (BarBerryKeptBack.cs) promises a cutting of the berry bush from home, and CuttingDays later, when their people pass,
// it comes: planted in bare earth within BushNear cells of the bar (a wild berry bush, Plant_Berry, at BushGrowth
// grown), with a message. If there is no open earth that near, it cannot be planted, and the message says so. Once
// the bush bears (harvestable), a child who has a cup of shaved ice picks a berry off it for the top: their berry
// comes off the bush before any from the larder (on the day the berry cup was asked for, too), the cup is free, and it
// is worth BushStars. Up to BushPicks children a day; picking a berry or four does not spoil the harvest. If the bush
// is cut or dies, that is the end of it. Kept per bar: cuttingDue ("osCuttingDue"), cuttingFrom ("osCuttingFrom"),
// bushId ("osBushId"), bushPickDay and bushPicks ("osBushPickDay", "osBushPicks"), bushCups ("osBushCups").
// ErrorOnce 81241466 (the cutting), 81241467 (the picking), 81241468 (the pane). Not tested in the game. C# 5.
//
// THE CHILDREN'S HARVEST (14 Dec, backlog 387). Every child who picks a berry off the bush is remembered by name
// (bushPickers, "osBushPickers", the first PickerNames of them). One autumn day a year (HarvestFrom to HarvestTo
// o'clock), if the bush is bearing and children have picked from it, they are let pick the whole bush: it is picked
// bare (back to the growth a picked bush starts from) and the host boils the berries down into the children's jar,
// with their names on the label: HarvestMin to HarvestMax cups (half the bush's yield and two). Any diner the ice would
// not otherwise go out to gets a cup from it, red with berry, while it lasts: a child for nothing (HarvestStars better),
// a grown one at the price of a syrup cup, who is told whose berries they were and tips HarvestTip and gives
// HarvestStars better. Kept per bar: harvestYear ("osHarvestYear"), harvestJar ("osHarvestJar"), harvestNames
// ("osHarvestNames"), harvestCups ("osHarvestCups"). ErrorOnce 81241486 (the harvest), 81241487 (the cup).
//
// THE NAMES ON THE BUSH (14 Dec, backlog 390). A child who picked from the bush and comes back grown, if the bush
// still stands, asks to be shown it and ties a ribbon on it with their name (bushRibbons, "osBushRibbons"; a
// message, RibbonStars better). From then on, every autumn the children's harvest keeps a cup of the jar back for each
// name on a ribbon (ribbonKept, "osRibbonKept"), and the next time that grown picker comes it is poured for them over
// shaved ice, ahead of any other syrup: RibbonStars better, and they tip RibbonSilver on top of the bill. ErrorOnce
// 81241500.
// THE RIBBON THAT FADES (14 Dec, backlog 393): every ribbon remembers the year its name last came back (ribbonSeen,
// "osRibbonSeen", beside bushRibbons). At the children's harvest, a ribbon whose name has not come back for FadeAfter
// autumns is faded white by the weather, and the host chooses (a dialog): leave them on the bush (ribbonFaded,
// "osRibbonFaded"; the cup is still kept back), or take them down and keep them in the drawer behind the counter
// (ribbonDrawer, "osRibbonDrawer"; no cup kept). A faded name that comes back ties a new ribbon over the old one (half
// of RibbonStars). A name from the drawer that comes back is given its ribbon by the host, ties it on again beside the
// new ones (if the bush still stands), and stands the cup to everyone at the bar: RoundSilver more on the bill for each
// other diner or colonist within RoundNear cells (RoundMost at most), RibbonStars better, and every one of them takes
// OS_TheRibbonRound. A message. ErrorOnce 81241517.
// THE BUSH'S OWN BIRTHDAY (14 Dec, backlog 396): the bar remembers the day of the year the bush was planted (bushDay,
// "osBushDay"; bushYear, "osBushYear"; for a bush planted before this, the day it was first seen after). On that day
// every year, after LanternHour, the host hangs a paper lantern in it (lanternYear, "osLanternYear"; a message with the
// bush's age). That night every name on a ribbon who is served at the bar is given a berry off it for nothing
// (birthdayGiven, "osBirthdayGiven"): BirthdayStars better and OS_TheBushsBirthday (+3, two days). Any child who picks
// from it on its birthday is told whose ribbons those are, and the first of them each year asks for a ribbon of their
// own, years too early, and is let tie a little one on, low down (earlyRibbons, "osEarlyRibbons"; earlyAskedYear,
// "osEarlyAskedYear"; a message). When that child comes back grown to tie their ribbon, their little one is still there:
// EarlyStars more, and the message says so. ErrorOnce 81241536.
// THE LANTERN LEFT LIT (14 Dec, backlog 399): when the birthday night is over, up to WordMost of the names on ribbons who
// did not come send word by a passing trader that they could not (lanternLeftFor, "osLanternLeftFor"; the year done,
// lanternLeftYear), and the host leaves the lantern lit in the bush for them, all that night and the next
// (lanternLeftUntil, "osLanternLeftUntil"; a message naming them). One of them served at the bar before it burns out
// finds their berry waiting on the counter in a twist of paper: the birthday's own BirthdayStars and memory. When it
// burns out, the host eats the berries left for the rest at closing (berryEatenFor, "osBerryEatenFor"; a message), and
// the next time each is served the host tells them so, which they like nearly as well: EatenStars, and a memory
// (OS_TheBerryEatenForMe, +2, a day). The pane shows the lantern left lit and whose berries wait. ErrorOnce 81241557.
// THE CUTTING GOES TRAVELLING (14 Dec, backlog 402): a name on a ribbon (not in the drawer) who has not come back for
// TravelAfter years or more, while the bush stands, may one day (TravelChance a day) send by a passing trader a dried
// berry off a bush of their own, far off, grown from a berry of this one (travelFrom, "osTravelFrom"; travelLeft, the
// year they were last seen, "osTravelLeft"; a message). Once a bar. The host plants its seed in a pot on the counter,
// and SproutDays later it takes or it does not (TakeChance; potDue, "osPotDue"; potTook, "osPotTook"). If it takes,
// the pot goes by the window, and BearDays later the little second bush bears its first berry (bearDue, "osBearDue"),
// which the host keeps for one of the children who picked off the big bush while the traveller was still coming,
// the nearest the bar can say to whoever was a child at the bar the year they left (secondFor, "osSecondFor"; any
// child at all if none of them is left). The next time they are served it is put on their plate: SecondStars better,
// and OS_TheTravellersBerry (+3, two days); a message (secondGiven, "osSecondGiven"). The pane shows the pot, and then
// the second bush by the window. ErrorOnce 81241585.
// THE TRAVELLER'S NOTE ANSWERED (14 Dec, backlog 405): when the first berry off the little bush has been given, the child
// it went to writes back to the traveller, and the host gives the letter to the next trader (noteSent, "osNoteSent").
// HomeDays later (homeDay, "osHomeDay"), after dark, the traveller comes home for one night (homeNight, "osHomeNight"; a
// message): their ribbon is retied over the old one (seen again this year, no longer faded), they sit by the window
// beside the little bush their seed made, and the host stands the bar a round of berry cups from both bushes. Everyone
// served that night has one: HomeStars better, and OS_TheTravellerHome (+3, a day); homeCups counts them. Once a bar.
// The pane says so. ErrorOnce 81241606.
// A CUTTING GOES BACK WITH THEM (14 Dec, backlog 408): the morning after the traveller's night home, before they go,
// they ask for a cutting off the little bush by the window and take it with them, wrapped in wet moss (cuttingBack,
// "osCuttingBack"; a message). LeafDays later (a year; leafDue, "osLeafDue") a trader brings a letter from them with a
// pressed leaf in it: the cutting is a hedge round their door now, far off. The host frames the leaf by the door beside
// the ribbons (leafFramed, "osLeafFramed"). After that every ribbon tied on the bush, a grown picker's or a child's
// little one years too early, is told that the bush has a grandchild: OS_TheBushsGrandchild (+2, a day), and a grown
// picker's ribbon GrandStars better; grandTold ("osGrandTold") counts them. The pane shows the cutting gone and the
// framed leaf. ErrorOnce 81241609.
// THE HEDGE'S FIRST BERRIES COME BACK (14 Dec, backlog 409): the autumn after the leaf is framed (leafYear, "osLeafYear"),
// on the day of the children's harvest, a trader brings a little jar of berries off the far hedge with the traveller's
// name on its label, and the host pours it into the children's jar: HedgeCups more cups, and that year's cups taste of
// three bushes (hedgeYear, "osHedgeYear"; a message). Every cup of that jar is HedgeStars better; and each child whose
// name is on the label, served from it, is told whose berries are in it: OS_TheHedgesBerries (+2, a day; hedgeTold,
// "osHedgeTold"). Once a bar. The pane says so. ErrorOnce 81241618.
// THE JAR GOES BACK FULL (14 Dec, backlog 410): the spring after the hedge's berries came (JarFrom to JarTo o'clock), the
// children whose names were on that label (those told whose berries were in it, or else the year's pickers) fill the
// traveller's washed little jar with syrup off the big bush, JarBackCups out of the children's jar if it has any left,
// write all their names on it and send it back by trader (jarSentYear, "osJarSentYear"; a message). The next summer a
// trader from that way brings a child of the traveller's house, who has never been to the bar (jarChildDay,
// "osJarChildDay"; a message): they are let go out and pick a berry off the bush by the door for their ice, like any
// child of the bar, and tie a little ribbon on. All that day every child served picks theirs alongside them:
// JarChildStars better, and OS_TheTravellersChild (+3, a day); jarChildCups counts them. Once a bar. The pane keeps the
// little ribbon. ErrorOnce 81241628.
using System;
using System.Collections.Generic;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const int CuttingDays = 2, BushNear = 6, BushPicks = 4;
        public const float BushStars = 0.3f, BushGrowth = 0.15f;
        public const string BushPlant = "Plant_Berry";
        public const int HarvestFrom = 9, HarvestTo = 16, HarvestMin = 4, HarvestMax = 12, PickerNames = 6;
        public const float HarvestStars = 0.25f, HarvestTip = 0.2f, RibbonStars = 0.5f;
        public const int RibbonSilver = 10;
        public const int FadeAfter = 3, RoundSilver = 6, RoundMost = 8;      // THE RIBBON THAT FADES (backlog 393)
        public const float RoundNear = 10f;
        public const string RoundMemory = "OS_TheRibbonRound";
        public List<int> ribbonSeen = new List<int>();
        public List<string> ribbonFaded = new List<string>(), ribbonDrawer = new List<string>();
        public List<string> bushRibbons = new List<string>(), ribbonKept = new List<string>();
        int ribbonSilver;          // carried down to the bill (not saved)
        public const int LanternHour = 18;      // THE BUSH'S OWN BIRTHDAY (backlog 396)
        public const float BirthdayStars = 0.3f, EarlyStars = 0.25f;
        public const string BirthdayMemory = "OS_TheBushsBirthday";
        public int bushDay = -1, bushYear = -1, lanternYear = -1, earlyAskedYear = -1;
        public List<string> birthdayGiven = new List<string>(), earlyRibbons = new List<string>();
        public const int WordMost = 3, LeftTicks = 2 * 60000;      // THE LANTERN LEFT LIT (backlog 399)
        public const float EatenStars = 0.15f;
        public const string EatenMemory = "OS_TheBerryEatenForMe";
        public int lanternLeftUntil = -1, lanternLeftYear = -1;
        public List<string> lanternLeftFor = new List<string>(), berryEatenFor = new List<string>();
        public const int TravelAfter = 2, SproutDays = 6, BearDays = 12;      // THE CUTTING GOES TRAVELLING (backlog 402)
        public const float TravelChance = 0.08f, TakeChance = 0.75f, SecondStars = 0.35f;
        public const string SecondMemory = "OS_TheTravellersBerry";
        public string travelFrom, secondFor;
        public int travelLeft = -1, potDue = -1, bearDue = -1;
        public bool potTook, secondGiven;
        int travelDay = -1;        // the last day the traveller's chance was tried (not saved)
        public const int HomeDays = 15;      // THE TRAVELLER'S NOTE ANSWERED (backlog 405)
        public const float HomeStars = 0.2f;
        public const string HomeMemory = "OS_TheTravellerHome";
        public bool noteSent;
        public int homeDay = -1, homeNight = -1, homeCups;
        readonly List<string> homeServed = new List<string>();      // who has had tonight's round (not saved)
        public const int LeafDays = 60;      // A CUTTING GOES BACK WITH THEM (backlog 408)
        public const float GrandStars = 0.15f;
        public const string GrandMemory = "OS_TheBushsGrandchild";
        public bool cuttingBack, leafFramed;
        public int leafDue = -1, grandTold;
        public const int HedgeCups = 3;      // THE HEDGE'S FIRST BERRIES COME BACK (backlog 409)
        public const float HedgeStars = 0.1f;
        public const string HedgeMemory = "OS_TheHedgesBerries";
        public int leafYear = -1, hedgeYear = -1;
        public List<string> hedgeTold = new List<string>();
        public const int JarBackCups = 2, JarFrom = 9, JarTo = 16;      // THE JAR GOES BACK FULL (backlog 410)
        public const float JarChildStars = 0.15f;
        public const string JarChildMemory = "OS_TheTravellersChild";
        public int jarSentYear = -1, jarChildDay = -1, jarChildCups;
        public string hedgeJarNames;
        readonly List<string> jarChildServed = new List<string>();      // who has picked alongside them today (not saved)
        public int harvestYear = -1, harvestJar, harvestCups;
        public string harvestNames;
        public List<string> bushPickers = new List<string>();
        float harvestTip;          // carried down to the tip (not saved)
        public int cuttingDue = -1, bushId = -1, bushPickDay = -1, bushPicks, bushCups;
        public string cuttingFrom;
        int bushChecked = -99999;

        void BerryBushExpose()
        {
            Scribe_Values.Look(ref cuttingDue, "osCuttingDue", -1);
            Scribe_Values.Look(ref cuttingFrom, "osCuttingFrom");
            Scribe_Values.Look(ref bushId, "osBushId", -1);
            Scribe_Values.Look(ref bushPickDay, "osBushPickDay", -1);
            Scribe_Values.Look(ref bushPicks, "osBushPicks", 0);
            Scribe_Values.Look(ref bushCups, "osBushCups", 0);
            Scribe_Values.Look(ref harvestYear, "osHarvestYear", -1);
            Scribe_Values.Look(ref harvestJar, "osHarvestJar", 0);
            Scribe_Values.Look(ref harvestNames, "osHarvestNames");
            Scribe_Values.Look(ref harvestCups, "osHarvestCups", 0);
            Scribe_Collections.Look(ref bushPickers, "osBushPickers", LookMode.Value);
            if (bushPickers == null) bushPickers = new List<string>();
            Scribe_Collections.Look(ref bushRibbons, "osBushRibbons", LookMode.Value);
            Scribe_Collections.Look(ref ribbonKept, "osRibbonKept", LookMode.Value);
            if (bushRibbons == null) bushRibbons = new List<string>();
            if (ribbonKept == null) ribbonKept = new List<string>();
            Scribe_Collections.Look(ref ribbonSeen, "osRibbonSeen", LookMode.Value);      // THE RIBBON THAT FADES (backlog 393)
            Scribe_Collections.Look(ref ribbonFaded, "osRibbonFaded", LookMode.Value);
            Scribe_Collections.Look(ref ribbonDrawer, "osRibbonDrawer", LookMode.Value);
            Scribe_Values.Look(ref bushDay, "osBushDay", -1);      // THE BUSH'S OWN BIRTHDAY (backlog 396)
            Scribe_Values.Look(ref bushYear, "osBushYear", -1);
            Scribe_Values.Look(ref lanternYear, "osLanternYear", -1);
            Scribe_Values.Look(ref earlyAskedYear, "osEarlyAskedYear", -1);
            Scribe_Collections.Look(ref birthdayGiven, "osBirthdayGiven", LookMode.Value);
            Scribe_Collections.Look(ref earlyRibbons, "osEarlyRibbons", LookMode.Value);
            Scribe_Values.Look(ref lanternLeftUntil, "osLanternLeftUntil", -1);      // THE LANTERN LEFT LIT (backlog 399)
            Scribe_Values.Look(ref lanternLeftYear, "osLanternLeftYear", -1);
            Scribe_Collections.Look(ref lanternLeftFor, "osLanternLeftFor", LookMode.Value);
            Scribe_Collections.Look(ref berryEatenFor, "osBerryEatenFor", LookMode.Value);
            Scribe_Values.Look(ref travelFrom, "osTravelFrom");      // THE CUTTING GOES TRAVELLING (backlog 402)
            Scribe_Values.Look(ref travelLeft, "osTravelLeft", -1);
            Scribe_Values.Look(ref potDue, "osPotDue", -1);
            Scribe_Values.Look(ref potTook, "osPotTook", false);
            Scribe_Values.Look(ref bearDue, "osBearDue", -1);
            Scribe_Values.Look(ref secondFor, "osSecondFor");
            Scribe_Values.Look(ref secondGiven, "osSecondGiven", false);
            Scribe_Values.Look(ref noteSent, "osNoteSent", false);      // THE TRAVELLER'S NOTE ANSWERED (backlog 405)
            Scribe_Values.Look(ref homeDay, "osHomeDay", -1);
            Scribe_Values.Look(ref homeNight, "osHomeNight", -1);
            Scribe_Values.Look(ref homeCups, "osHomeCups", 0);
            Scribe_Values.Look(ref cuttingBack, "osCuttingBack", false);      // A CUTTING GOES BACK WITH THEM (backlog 408)
            Scribe_Values.Look(ref leafDue, "osLeafDue", -1);
            Scribe_Values.Look(ref leafFramed, "osLeafFramed", false);
            Scribe_Values.Look(ref grandTold, "osGrandTold", 0);
            Scribe_Values.Look(ref leafYear, "osLeafYear", -1);      // THE HEDGE'S FIRST BERRIES COME BACK (backlog 409)
            Scribe_Values.Look(ref hedgeYear, "osHedgeYear", -1);
            Scribe_Collections.Look(ref hedgeTold, "osHedgeTold", LookMode.Value);
            Scribe_Values.Look(ref jarSentYear, "osJarSentYear", -1);      // THE JAR GOES BACK FULL (backlog 410)
            Scribe_Values.Look(ref jarChildDay, "osJarChildDay", -1);
            Scribe_Values.Look(ref jarChildCups, "osJarChildCups", 0);
            Scribe_Values.Look(ref hedgeJarNames, "osHedgeJarNames");
            LettersExpose();      // THE TWO HOUSES' CHILDREN WRITE (BarChildrensLetters.cs, backlog 412)
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (birthdayGiven == null) birthdayGiven = new List<string>();
                if (earlyRibbons == null) earlyRibbons = new List<string>();
                if (lanternLeftFor == null) lanternLeftFor = new List<string>();
                if (berryEatenFor == null) berryEatenFor = new List<string>();
                if (hedgeTold == null) hedgeTold = new List<string>();
            }
            if (ribbonSeen == null) ribbonSeen = new List<int>();
            if (ribbonFaded == null) ribbonFaded = new List<string>();
            if (ribbonDrawer == null) ribbonDrawer = new List<string>();
            while (ribbonSeen.Count < bushRibbons.Count) ribbonSeen.Add(-1);
        }

        // The berry cup asked for again: a cutting promised, unless there is a bush by the door already.
        void CuttingPromised(Pawn diner)
        {
            if (diner == null || Bush() != null || cuttingDue >= 0) return;
            cuttingDue = GenDate.DaysPassed + CuttingDays;
            cuttingFrom = diner.LabelShort;
        }

        Plant Bush()
        {
            if (bushId < 0 || !Spawned) return null;
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(BushPlant);
            if (d == null) return null;
            List<Thing> all = Map.listerThings.ThingsOfDef(d);
            for (int i = 0; i < all.Count; i++)
                if (all[i].thingIDNumber == bushId && !all[i].Destroyed) return all[i] as Plant;
            bushId = -1;
            return null;
        }

        void BerryBushTick(int now)
        {
            if (now - bushChecked < 2500) return;
            bushChecked = now;
            try { ChildrenHarvest(); }      // THE CHILDREN'S HARVEST (backlog 387)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the children's harvest: " + e, 81241486); }
            try { BushBirthday(); }      // THE BUSH'S OWN BIRTHDAY (backlog 396)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bush's birthday: " + e, 81241536); }
            try { LanternLeft(now); }      // THE LANTERN LEFT LIT (backlog 399)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lantern left lit: " + e, 81241557); }
            try { CuttingTravels(); }      // THE CUTTING GOES TRAVELLING (backlog 402)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cutting goes travelling: " + e, 81241585); }
            try { TravellerHome(); }      // THE TRAVELLER'S NOTE ANSWERED (backlog 405)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the traveller's note answered: " + e, 81241606); }
            try { CuttingGoesBack(); }      // A CUTTING GOES BACK WITH THEM (backlog 408)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a cutting goes back with them: " + e, 81241609); }
            try { JarGoesBack(); }      // THE JAR GOES BACK FULL (backlog 410)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the jar goes back full: " + e, 81241628); }
            try { LettersTick(); }      // THE TWO HOUSES' CHILDREN WRITE (BarChildrensLetters.cs, backlog 412)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the two houses' children write: " + e, 81241694); }
            try { PenFriendTick(); }      // THE PEN FRIEND COMES (BarChildrensLetters.cs, backlog 421)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pen friend comes: " + e, 81241711); }
            try { LettersHomeTick(); }      // THE LETTERS GO HOME (BarChildrensLetters.cs, backlog 423)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the letters go home: " + e, 81241729); }
            if (!Spawned || cuttingDue < 0 || GenDate.DaysPassed < cuttingDue) return;
            cuttingDue = -1;
            string who = cuttingFrom ?? "someone";
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(BushPlant);
            if (d == null) return;
            IntVec3 at = IntVec3.Invalid;
            float best = 999f;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(Position, BushNear, true))
            {
                if (!c.InBounds(Map) || !c.Standable(Map) || c.Roofed(Map) || c.GetEdifice(Map) != null || c.GetPlant(Map) != null) continue;
                TerrainDef t = c.GetTerrain(Map);
                if (t == null || t.fertility < 0.5f) continue;
                float dd = c.DistanceTo(Position) + Rand.Range(0f, 1.5f);
                if (dd < best) { best = dd; at = c; }
            }
            if (!at.IsValid)
            {
                Messages.Message(who + "'s people passed " + Label + " and brought the berry bush cutting " + who + " promised, wrapped in wet moss; but there is no open earth within a few steps of the bar to plant it in, under the sky, and it would not keep. They took it home again.",
                    new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            Plant bush = ThingMaker.MakeThing(d) as Plant;
            if (bush == null) return;
            bush.Growth = BushGrowth;
            GenSpawn.Spawn(bush, at, Map);
            bushId = bush.thingIDNumber;
            bushDay = GenLocalDate.DayOfYear(Map); bushYear = GenLocalDate.Year(Map);      // THE BUSH'S OWN BIRTHDAY (backlog 396)
            Messages.Message(who + "'s people passed " + Label + " and brought the berry bush cutting " + who + " promised, from the bush at home, wrapped in wet moss, and planted it by the bar themselves. When it bears, the children will pick their berries off it for the top of their ice.",
                new LookTargets(bush), MessageTypeDefOf.PositiveEvent, false);
        }

        // A child with a cup of shaved ice, and the bush by the door bearing: they pick their own berry.
        bool ChildPicks(Pawn diner)
        {
            if (diner == null || diner.DevelopmentalStage != DevelopmentalStage.Child) return false;
            Plant b = Bush();
            if (b == null || !b.HarvestableNow) return false;
            return bushPickDay != GenDate.DaysPassed || bushPicks < BushPicks;
        }

        string BushPicked(Pawn diner, ref float stars)
        {
            if (bushPickDay != GenDate.DaysPassed) { bushPickDay = GenDate.DaysPassed; bushPicks = 0; }
            bushPicks++;
            bushCups++;
            if (bushPickers == null) bushPickers = new List<string>();
            if (bushPickers.Count < PickerNames && !bushPickers.Contains(diner.LabelShort)) bushPickers.Add(diner.LabelShort);
            stars = Mathf.Min(5f, stars + BushStars);
            Plant b = Bush();
            if (b != null) MoteMaker.ThrowText(b.DrawPos, Map, "*picked*", new Color(0.9f, 0.3f, 0.45f), 3f);
            if (bushCups == 1)
                Messages.Message("The berry bush by the door of " + Label + " is bearing, and " + diner.LabelShort + " went out and picked a berry off it for the top of their ice, and was given the cup for nothing, the way the host says it will always be for anyone who picks their own.",
                    new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            string told = "";
            try { told = EarlyRibbon(diner); }      // THE BUSH'S OWN BIRTHDAY (backlog 396)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bush's birthday: " + e, 81241536); }
            return ", with a berry on top that the child went out and picked off the bush by the door themselves, so the cup was free" + told;
        }

        // THE BUSH'S OWN BIRTHDAY (backlog 396)
        bool BushBirthdayToday()
        {
            return Spawned && bushDay >= 0 && Bush() != null && GenLocalDate.DayOfYear(Map) == bushDay && GenLocalDate.Year(Map) > bushYear;
        }

        bool LanternLit() { return BushBirthdayToday() && lanternYear == GenLocalDate.Year(Map); }

        void BushBirthday()
        {
            Plant b = Spawned ? Bush() : null;
            if (b == null) return;
            if (bushDay < 0) { bushDay = GenLocalDate.DayOfYear(Map); bushYear = GenLocalDate.Year(Map); return; }      // planted before the bar kept the day
            int year = GenLocalDate.Year(Map);
            if (!BushBirthdayToday() || lanternYear == year || GenLocalDate.HourOfDay(Map) < LanternHour) return;
            lanternYear = year;
            birthdayGiven.Clear();
            int age = year - bushYear;
            MoteMaker.ThrowText(b.DrawPos, Map, "*a paper lantern*", new Color(1f, 0.75f, 0.4f), 4f);
            Messages.Message("It is " + age + " year" + (age == 1 ? "" : "s") + " today since the berry bush by the door of " + Label + " was planted, and after dark the host has hung a paper lantern in it" + (bushRibbons.Count > 0 ? ", among the ribbons. Every name on a ribbon who comes to the bar tonight will be given a berry off it for nothing." : ". There are no ribbons on it yet to light."),
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        // a name on a ribbon, served on the bush's birthday night: a berry off it for nothing; and the traveller's berry
        string BirthdayBerry(Pawn diner, ref float stars)
        {
            string s = BirthdayBerryOnly(diner, ref stars);
            try { s += TravellersBerry(diner, ref stars); }      // THE CUTTING GOES TRAVELLING (backlog 402)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the cutting goes travelling: " + e, 81241585); }
            try { s += HomeRound(diner, ref stars); }      // THE TRAVELLER'S NOTE ANSWERED (backlog 405)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the traveller's note answered: " + e, 81241606); }
            try { s += JarChildBerry(diner, ref stars); }      // THE JAR GOES BACK FULL (backlog 410)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the jar goes back full: " + e, 81241628); }
            try { s += LetterReadOut(diner, ref stars); }      // THE TWO HOUSES' CHILDREN WRITE (backlog 412)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the two houses' children write: " + e, 81241694); }
            try { s += PenFriendStory(diner, ref stars); }      // THE PEN FRIEND COMES (backlog 421)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pen friend comes: " + e, 81241711); }
            try { s += LettersHomeStory(diner, ref stars); }      // THE LETTERS GO HOME (backlog 423)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the letters go home: " + e, 81241729); }
            try { s += PlaceStory(diner, ref stars); }      // THE PRESSED THING'S PLACE (backlog 425)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the pressed thing's place: " + e, 81241738); }
            return s;
        }

        string BirthdayBerryOnly(Pawn diner, ref float stars)
        {
            string later = "";
            try { later = LeftBerry(diner, ref stars); }      // THE LANTERN LEFT LIT (backlog 399)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the lantern left lit: " + e, 81241557); }
            if (later.Length > 0) return later;
            if (diner == null || !LanternLit() || !bushRibbons.Contains(diner.LabelShort) || birthdayGiven.Contains(diner.LabelShort)) return "";
            birthdayGiven.Add(diner.LabelShort);
            stars = Mathf.Min(5f, stars + BirthdayStars);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BirthdayMemory);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            Plant b = Bush();
            if (b != null) MoteMaker.ThrowText(b.DrawPos, Map, "*a berry for " + diner.LabelShort + "*", new Color(1f, 0.75f, 0.4f), 3f);
            return ", and because it was the berry bush's birthday and there was a paper lantern lit in it among the ribbons, the host went out and picked them a berry off it for nothing, from beside their own ribbon";
        }

        // THE LANTERN LEFT LIT (backlog 399): the night after, word from those who could not come; the lantern burns on
        bool LanternStillLit() { return lanternLeftUntil >= 0 && Find.TickManager.TicksGame < lanternLeftUntil && lanternLeftFor.Count > 0; }

        void LanternLeft(int now)
        {
            if (!Spawned) return;
            Plant b = Bush();
            if (lanternLeftUntil >= 0 && now >= lanternLeftUntil)
            {
                lanternLeftUntil = -1;
                if (lanternLeftFor.Count > 0)
                {
                    List<string> ate = new List<string>(lanternLeftFor);
                    foreach (string n in ate) if (!berryEatenFor.Contains(n)) berryEatenFor.Add(n);
                    lanternLeftFor.Clear();
                    Messages.Message("The paper lantern in the berry bush by the door of " + Label + " has burned out, and nobody came for the last berr" + (ate.Count == 1 ? "y" : "ies") + " waiting on the counter. So at closing the host ate " + (ate.Count == 1 ? "it" : "them") + ", one for each of " + string.Join(", ", ate.ToArray()) + ", slowly, and will tell them so next time.",
                        b != null ? new LookTargets(b) : new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                }
                return;
            }
            if (b == null || lanternYear < 0 || lanternLeftYear == lanternYear || BushBirthdayToday() || bushRibbons.Count == 0) return;
            lanternLeftYear = lanternYear;
            List<string> away = new List<string>();
            foreach (string n in bushRibbons)
                if (!birthdayGiven.Contains(n) && !ribbonDrawer.Contains(n)) away.Add(n);
            if (away.Count == 0) return;
            away.Shuffle();
            if (away.Count > WordMost) away.RemoveRange(WordMost, away.Count - WordMost);
            lanternLeftFor = away;
            lanternLeftUntil = now + LeftTicks;
            MoteMaker.ThrowText(b.DrawPos, Map, "*the lantern left lit*", new Color(1f, 0.75f, 0.4f), 4f);
            Messages.Message("Word came to " + Label + " today by a passing trader from " + string.Join(" and ", away.ToArray()) + ", whose name" + (away.Count == 1 ? " is on a ribbon" : "s are on ribbons") + " in the berry bush, that they could not come on its birthday. So the host has left the paper lantern lit in it for them, all tonight and tomorrow night, and put a berry by for each on the counter in a twist of paper, in case.",
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        // a name the lantern was left lit for, served before it burns out; or one whose berry the host ate for them
        string LeftBerry(Pawn diner, ref float stars)
        {
            if (diner == null) return "";
            string n = diner.LabelShort;
            if (LanternStillLit() && lanternLeftFor.Contains(n))
            {
                lanternLeftFor.Remove(n);
                if (!birthdayGiven.Contains(n)) birthdayGiven.Add(n);
                stars = Mathf.Min(5f, stars + BirthdayStars);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(BirthdayMemory);
                if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
                MoteMaker.ThrowText(diner.DrawPos, Map, "*a twist of paper*", new Color(1f, 0.75f, 0.4f), 3f);
                return ", and the paper lantern was still lit in the berry bush for them, a night late, and their birthday berry was waiting on the counter in a twist of paper with their name on it";
            }
            if (berryEatenFor.Contains(n))
            {
                berryEatenFor.Remove(n);
                stars = Mathf.Min(5f, stars + EatenStars);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(EatenMemory);
                if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
                return ", and the host told them, very seriously, that the lantern had burned out before they came, so the berry put by for them had been eaten at closing, on their behalf, and that it had been a good one; and they liked that very nearly as well";
            }
            return "";
        }

        // THE CUTTING GOES TRAVELLING (backlog 402): a berry from far off, a pot on the counter, a second bush by the window
        void CuttingTravels()
        {
            if (!Spawned) return;
            int day = GenDate.DaysPassed;
            Plant b = Bush();
            if (travelFrom == null)
            {
                if (b == null || day == travelDay || bushRibbons.Count == 0) return;
                travelDay = day;
                int year = GenLocalDate.Year(Map);
                List<string> gone = new List<string>();
                for (int i = 0; i < bushRibbons.Count && i < ribbonSeen.Count; i++)
                    if (ribbonSeen[i] >= 0 && year - ribbonSeen[i] >= TravelAfter && !ribbonDrawer.Contains(bushRibbons[i])) gone.Add(bushRibbons[i]);
                if (gone.Count == 0 || !Rand.Chance(TravelChance)) return;
                travelFrom = gone.RandomElement();
                travelLeft = ribbonSeen[bushRibbons.IndexOf(travelFrom)];
                potDue = day + SproutDays;
                MoteMaker.ThrowText(DrawPos, Map, "*a dried berry*", new Color(0.9f, 0.3f, 0.45f), 4f);
                Messages.Message("A passing trader left a little packet at " + Label + " from " + travelFrom + ", whose ribbon is on the berry bush by the door and who has not been back for " + (year - travelLeft) + " years. Inside, with a note, was a dried berry: off a bush of their own, far off, that they grew from a berry of this one. The host has planted its seed in a pot on the counter.",
                    new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (potDue >= 0 && day >= potDue)
            {
                potDue = -1;
                if (!Rand.Chance(TakeChance))
                {
                    Messages.Message("The seed from " + travelFrom + "'s berry, in its pot on the counter of " + Label + ", has not come up, and will not now. The host has kept the pot, and the note.",
                        new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    return;
                }
                potTook = true;
                bearDue = day + BearDays;
                MoteMaker.ThrowText(DrawPos, Map, "*a seedling*", new Color(0.5f, 0.85f, 0.4f), 4f);
                Messages.Message("The seed from " + travelFrom + "'s berry has come up in its pot on the counter of " + Label + ", two leaves and then four, and the host has moved it to the window. A second berry bush, a little one, grown from a bush grown from this bar's.",
                    new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (potTook && bearDue >= 0 && day >= bearDue)
            {
                bearDue = -1;
                List<string> kids = new List<string>();
                if (bushPickers != null) foreach (string n in bushPickers) if (n != travelFrom) kids.Add(n);
                secondFor = kids.Count > 0 ? kids.RandomElement() : null;
                MoteMaker.ThrowText(DrawPos, Map, "*the first berry*", new Color(0.9f, 0.3f, 0.45f), 4f);
                Messages.Message("The little berry bush by the window of " + Label + ", grown from " + travelFrom + "'s seed, has its first berry, one, red. The host has put it by in a saucer for " + (secondFor != null ? secondFor + ", who was one of the children picking off the big bush by the door when " + travelFrom + " was still coming to the bar." : "the next child at the bar, there being nobody left who was a child when " + travelFrom + " was still coming."),
                    new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
            }
        }

        string TravellersBerry(Pawn diner, ref float stars)
        {
            if (diner == null || !potTook || bearDue >= 0 || secondGiven || travelFrom == null) return "";
            if (secondFor != null ? diner.LabelShort != secondFor : diner.DevelopmentalStage != DevelopmentalStage.Child) return "";
            secondGiven = true;
            stars = Mathf.Min(5f, stars + SecondStars);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(SecondMemory);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText(diner.DrawPos, Map, "*the traveller's berry*", new Color(0.9f, 0.3f, 0.45f), 3f);
            noteSent = true;      // THE TRAVELLER'S NOTE ANSWERED (backlog 405)
            homeDay = GenDate.DaysPassed + HomeDays;
            Messages.Message(diner.LabelShort + " has been given the first berry off the little bush by the window of " + Label + ", the one grown from " + travelFrom + "'s seed, on a saucer of its own, and told whose it was. Afterwards they wrote " + travelFrom + " a letter at the counter, to say so, and the host has given it to the next trader going that way.",
                new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", and with it, on a saucer of its own, the first berry off the little bush by the window, grown from the seed " + travelFrom + " sent from far off, kept back for them";
        }

        // THE TRAVELLER'S NOTE ANSWERED (backlog 405): the traveller comes home for one night
        bool HomeTonight()
        {
            if (homeNight < 0 || !Spawned) return false;
            int day = GenDate.DaysPassed, hour = GenLocalDate.HourOfDay(Map);
            return (day == homeNight && hour >= LanternHour) || (day == homeNight + 1 && hour < 6);
        }

        void TravellerHome()
        {
            if (!Spawned || !noteSent || homeNight >= 0 || homeDay < 0 || travelFrom == null) return;
            if (GenDate.DaysPassed < homeDay || GenLocalDate.HourOfDay(Map) < LanternHour) return;
            homeNight = GenDate.DaysPassed;
            homeServed.Clear();
            int year = GenLocalDate.Year(Map);
            int i = bushRibbons.IndexOf(travelFrom);
            bool retied = false;
            if (i >= 0)
            {
                while (ribbonSeen.Count <= i) ribbonSeen.Add(-1);
                ribbonSeen[i] = year;
                ribbonFaded.Remove(travelFrom);
                retied = true;
            }
            MoteMaker.ThrowText(DrawPos + new Vector3(0f, 0f, 1f), Map, "*" + travelFrom + " is home*", new Color(0.9f, 0.3f, 0.45f), 4f);
            Messages.Message(travelFrom + " has come home to " + Label + " for one night, with the child's letter in their pocket" + (retied ? ", and has tied a new ribbon on the berry bush by the door, over their old one" : "") + ". They are sitting by the window beside the little bush their seed made, and the host is standing the whole bar a round of berry cups tonight, a berry off each bush in every cup.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        string HomeRound(Pawn diner, ref float stars)
        {
            if (diner == null || !HomeTonight() || homeServed.Contains(diner.LabelShort)) return "";
            homeServed.Add(diner.LabelShort);
            homeCups++;
            stars = Mathf.Min(5f, stars + HomeStars);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(HomeMemory);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            return ", and a berry cup on the house, a berry off each bush, because " + travelFrom + " was home for the night and sitting by the window beside the little bush";
        }

        // A CUTTING GOES BACK WITH THEM (backlog 408): a cutting off the little bush goes home with the traveller, and a
        // year later a pressed leaf comes back from the hedge it has grown into
        void CuttingGoesBack()
        {
            if (!Spawned || homeNight < 0 || travelFrom == null) return;
            int day = GenDate.DaysPassed;
            if (!cuttingBack)
            {
                if (day < homeNight + 1 || GenLocalDate.HourOfDay(Map) < 6) return;
                cuttingBack = true;
                leafDue = day + LeafDays;
                MoteMaker.ThrowText(DrawPos, Map, "*a cutting, in wet moss*", new Color(0.5f, 0.85f, 0.4f), 4f);
                Messages.Message("In the morning, before " + travelFrom + " left " + Label + " again, they asked for a cutting off the little berry bush by the window, the one grown from their own bush's seed, to take back with them. The host cut one and wrapped it in wet moss, and " + travelFrom + " has gone with it.",
                    new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (leafFramed || leafDue < 0 || day < leafDue) return;
            leafDue = -1;
            leafFramed = true;
            leafYear = GenLocalDate.Year(Map);      // THE HEDGE'S FIRST BERRIES COME BACK (backlog 409)
            MoteMaker.ThrowText(DrawPos, Map, "*a pressed leaf*", new Color(0.5f, 0.85f, 0.4f), 4f);
            Messages.Message("A trader stopping at " + Label + " brought a letter from " + travelFrom + ", and pressed flat inside it a leaf off the cutting they took home a year ago. It has grown into a hedge all round their door, far off, and bears. The host has framed the leaf and hung it by the door, beside the ribbons on the big bush.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // after the leaf is framed: whoever ties a ribbon is told the bush has a grandchild
        string GrandchildTold(Pawn diner)
        {
            if (!leafFramed || diner == null) return "";
            grandTold++;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(GrandMemory);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            return ", and was shown the pressed leaf framed by the door and told that the bush has a grandchild now, a hedge round a door far off";
        }

        // a child picking on the bush's birthday is told whose ribbons those are; the first each year asks for one
        string EarlyRibbon(Pawn diner)
        {
            if (!BushBirthdayToday() || bushRibbons.Count == 0) return "";
            int year = GenLocalDate.Year(Map);
            if (earlyAskedYear == year || earlyRibbons.Contains(diner.LabelShort))
                return ", and was told whose names were on the ribbons, because it was the bush's birthday";
            earlyAskedYear = year;
            earlyRibbons.Add(diner.LabelShort);
            Plant b = Bush();
            if (b != null) MoteMaker.ThrowText(b.DrawPos, Map, "*a little ribbon*", new Color(0.9f, 0.3f, 0.45f), 3f);
            Messages.Message("It is the berry bush's birthday at " + Label + ", and " + diner.LabelShort + ", picking their berry off it, asked whose ribbons those were, and was told: " + NameList(bushRibbons) + ", who picked from it when they were small. Then they asked for a ribbon of their own, years too early. The host let them tie a little one on, low down, with their name.",
                new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            string grand = "";
            try { grand = GrandchildTold(diner); }      // A CUTTING GOES BACK WITH THEM (backlog 408)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a cutting goes back with them: " + e, 81241609); }
            return ", and asked whose ribbons those were, and then for one of their own, years too early, and was let tie a little one on, low down" + grand;
        }

        // One autumn day the children who picked from the bush pick the whole of it, and the berries go into their jar.
        void ChildrenHarvest()
        {
            if (!Spawned || bushPickers == null || bushPickers.Count == 0 || BarProgress.SeasonIndex(Map) != 2) return;
            int year = GenLocalDate.Year(Map), hour = GenLocalDate.HourOfDay(Map);
            if (harvestYear == year || hour < HarvestFrom || hour > HarvestTo) return;
            Plant b = Bush();
            if (b == null || !b.HarvestableNow) return;
            harvestYear = year;
            int yield = b.YieldNow();
            b.Growth = b.def.plant != null ? b.def.plant.harvestAfterGrowth : 0.3f;
            b.DirtyMapMesh(Map);
            harvestJar = Mathf.Clamp(yield / 2 + 2, HarvestMin, HarvestMax);
            harvestNames = NameList(bushPickers);
            string kept = "";
            if (bushRibbons != null && bushRibbons.Count > 0)      // THE NAMES ON THE BUSH (backlog 390): a cup kept back for every ribbon
            {
                for (int i = 0; i < bushRibbons.Count; i++)
                    if (!ribbonKept.Contains(bushRibbons[i])) ribbonKept.Add(bushRibbons[i]);
                kept = " A cup is kept back on the shelf, too, for each name on a ribbon: " + NameList(bushRibbons) + ".";
                try { RibbonsFade(year); }      // THE RIBBON THAT FADES (backlog 393)
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the ribbon that fades: " + e, 81241517); }
            }
            string hedge = "";
            try { hedge = HedgeBerries(year); }      // THE HEDGE'S FIRST BERRIES COME BACK (backlog 409)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hedge's first berries: " + e, 81241618); }
            MoteMaker.ThrowText(b.DrawPos, Map, "*picked bare*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            Messages.Message("The berry bush by the door of " + Label + " has given its harvest, and the children who picked their berries off it all summer, " + harvestNames + ", were let pick the whole bush today, and did, and ate a good few. The host has boiled the rest down into a jar of syrup with their names on the label: " + harvestJar + " cups, the children's own, free to any child." + kept + hedge,
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        static string NameList(List<string> names)
        {
            if (names.Count == 1) return names[0];
            return string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
        }

        // Whether the children's jar goes out with this diner's ice (only when no other cup would).
        bool HarvestJarFor(Pawn diner)
        {
            return diner != null && harvestJar > 0 && InReach(IceName) != null;
        }

        string HarvestCup(Pawn diner, ref float stars)
        {
            harvestJar--;
            harvestCups++;
            stars = Mathf.Min(5f, stars + HarvestStars);
            string names = harvestNames ?? "the children";
            string three = "";
            try { three = HedgeCup(diner, ref stars); }      // THE HEDGE'S FIRST BERRIES COME BACK (backlog 409)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the hedge's first berries: " + e, 81241618); }
            if (diner.DevelopmentalStage == DevelopmentalStage.Child)
                return " from the children's jar, with " + names + " on the label, and free, the way it is to any child" + three;
            harvestTip = HarvestTip;
            return " from a jar with " + names + " on the label, and when they asked, they were told those were the children who picked the berries, and they tipped for it" + three;
        }

        // THE HEDGE'S FIRST BERRIES COME BACK (backlog 409): the autumn after the leaf is framed, a jar of berries off the
        // far hedge comes by trader on the day of the children's harvest, and goes into the children's jar
        string HedgeBerries(int year)
        {
            if (!leafFramed || hedgeYear >= 0 || travelFrom == null || year <= leafYear) return "";
            hedgeYear = year;
            harvestJar += HedgeCups;
            return " And a trader came by on the same day with a little jar of berries off " + travelFrom + "'s hedge, far off, the one grown from the cutting off the little bush, with " + travelFrom + "'s name on its label, sent for the children's jar. The host poured it in, " + HedgeCups + " cups more, so this year the children's syrup tastes of three bushes.";
        }

        bool HedgeYear() { return hedgeYear >= 0 && hedgeYear == harvestYear; }

        string HedgeCup(Pawn diner, ref float stars)
        {
            if (!HedgeYear() || diner == null) return "";
            stars = Mathf.Min(5f, stars + HedgeStars);
            string s = ", and it tasted of three bushes: the big one by the door, the little one by the window, and " + (travelFrom ?? "the traveller") + "'s hedge far off";
            if (bushPickers != null && bushPickers.Contains(diner.LabelShort) && !hedgeTold.Contains(diner.LabelShort))
            {
                hedgeTold.Add(diner.LabelShort);
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(HedgeMemory);
                if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
                s += "; and since " + diner.LabelShort + "'s own name is on the label, the host told them whose berries were in it, and showed them " + (travelFrom ?? "the traveller") + "'s little jar, washed and kept on the shelf";
            }
            return s;
        }

        // THE JAR GOES BACK FULL (backlog 410): in spring the children send the traveller's little jar back full; the next
        // summer a child of the traveller's house comes, and picks their berry off the bush by the door
        void JarGoesBack()
        {
            if (!Spawned || hedgeYear < 0 || travelFrom == null) return;
            int year = GenLocalDate.Year(Map), hour = GenLocalDate.HourOfDay(Map), season = BarProgress.SeasonIndex(Map);
            if (hour < JarFrom || hour > JarTo) return;
            if (jarSentYear < 0)
            {
                if (season != 0 || year <= hedgeYear) return;
                jarSentYear = year;
                hedgeJarNames = hedgeTold != null && hedgeTold.Count > 0 ? NameList(hedgeTold) : harvestNames ?? "the children";
                int poured = Mathf.Min(JarBackCups, harvestJar);
                harvestJar -= poured;
                MoteMaker.ThrowText(DrawPos, Map, "*sent back full*", new Color(0.9f, 0.3f, 0.45f), 4f);
                Messages.Message("The children at " + Label + " whose names were on last autumn's label, " + hedgeJarNames + ", have taken " + travelFrom + "'s little washed jar down off the shelf and filled it to the brim with syrup off the big bush by the door" + (poured > 0 ? ", " + poured + " cups out of their own jar" : ", boiled up fresh from the berries in the larder") + ", and written all their names round it, and the host has given it to a trader going " + travelFrom + "'s way. It is going back full.",
                    new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            if (jarChildDay >= 0 || season != 1 || year <= jarSentYear) return;
            jarChildDay = GenDate.DaysPassed;
            jarChildServed.Clear();
            Plant b = Bush();
            if (b != null) MoteMaker.ThrowText(b.DrawPos, Map, "*a little ribbon*", new Color(0.9f, 0.3f, 0.45f), 4f);
            Messages.Message("A trader from " + travelFrom + "'s way has stopped at " + Label + " with a child of " + travelFrom + "'s house beside them, who has never been here before and has come all that way because of a jar of syrup with children's names written round it. They have been let go out and pick a berry off the bush by the door for their ice, like any child of the bar" + (b != null && b.HarvestableNow ? "" : ", though they had to look hard for one") + ", and tie a little ribbon on it, low down, beside the others. All today, every child at the bar picks theirs alongside them.",
                new LookTargets(b != null ? (Thing)b : this), MessageTypeDefOf.PositiveEvent, false);
        }

        bool JarChildToday() { return jarChildDay >= 0 && GenDate.DaysPassed == jarChildDay; }

        string JarChildBerry(Pawn diner, ref float stars)
        {
            if (diner == null || !JarChildToday() || diner.DevelopmentalStage != DevelopmentalStage.Child || jarChildServed.Contains(diner.LabelShort)) return "";
            jarChildServed.Add(diner.LabelShort);
            jarChildCups++;
            stars = Mathf.Min(5f, stars + JarChildStars);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(JarChildMemory);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            return ", and picked their berry off the bush by the door alongside the child of " + (travelFrom ?? "the traveller") + "'s house, come all that way because of a jar with children's names on it";
        }

        // A child who picked from the bush, come back grown: if it still stands, they tie a ribbon on it with their name.
        string RibbonTied(Pawn diner, ref float stars)
        {
            if (diner == null || diner.DevelopmentalStage != DevelopmentalStage.Adult || bushPickers == null || harvestYear < 0) return "";
            string name = diner.LabelShort;
            if (!bushPickers.Contains(name)) return "";
            try      // THE RIBBON THAT FADES (backlog 393)
            {
                if (ribbonDrawer.Contains(name)) return RibbonBack(diner, ref stars);
                if (bushRibbons.Contains(name)) return RibbonSeenAgain(diner, ref stars);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the ribbon that fades: " + e, 81241517); return ""; }
            Plant b = Bush();
            if (b == null) return "";
            bushRibbons.Add(name);
            while (ribbonSeen.Count < bushRibbons.Count - 1) ribbonSeen.Add(-1);
            ribbonSeen.Add(GenLocalDate.Year(Map));
            stars = Mathf.Min(5f, stars + RibbonStars);
            bool early = earlyRibbons != null && earlyRibbons.Remove(name);      // THE BUSH'S OWN BIRTHDAY (backlog 396): their little ribbon is still there
            if (early) stars = Mathf.Min(5f, stars + EarlyStars);
            MoteMaker.ThrowText(b.DrawPos, Map, "*a ribbon*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            Messages.Message(name + " picked berries off the bush by the door of " + Label + " as a child, and was one of the names on the children's jar. They have come back grown, and asked to be shown the bush, and it still stands; they tied a ribbon on it with their name" + (early ? ", beside the little one they tied on low down, years too early, which is still there" : "") + ". " +
                (bushRibbons.Count == 1 ? "Every autumn from now on a cup of the jar will be kept back for them." : "That is " + bushRibbons.Count + " ribbons on it: " + NameList(bushRibbons) + ", and a cup kept back each autumn for every one."),
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
            string grand = "";
            try { grand = GrandchildTold(diner); if (grand.Length > 0) stars = Mathf.Min(5f, stars + GrandStars); }      // A CUTTING GOES BACK WITH THEM (backlog 408)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a cutting goes back with them: " + e, 81241609); }
            return ", and afterwards they asked to be shown the berry bush by the door, which they picked from as a child, and tied a ribbon on it with their name" + grand;
        }

        // THE RIBBON THAT FADES (backlog 393): at the harvest, the ribbons whose names have not come back are faded white
        void RibbonsFade(int year)
        {
            while (ribbonSeen.Count < bushRibbons.Count) ribbonSeen.Add(-1);
            List<string> faded = new List<string>();
            for (int i = 0; i < bushRibbons.Count; i++)
            {
                if (ribbonSeen[i] < 0) { ribbonSeen[i] = year; continue; }
                if (year - ribbonSeen[i] >= FadeAfter && !ribbonFaded.Contains(bushRibbons[i])) faded.Add(bushRibbons[i]);
            }
            if (faded.Count == 0) return;
            ribbonFaded.AddRange(faded);
            string names = NameList(faded);
            DiaNode root = new DiaNode((faded.Count == 1 ? "The ribbon with " + names + "'s name on it has" : "The ribbons with the names " + names + " on them have")
                + " hung on the berry bush by the door of " + Label + " through " + FadeAfter + " autumns and more without " + (faded.Count == 1 ? "them" : "any of them") + " coming back, and the weather has faded " + (faded.Count == 1 ? "it" : "them") + " white; you can hardly read the name" + (faded.Count == 1 ? "" : "s") + " now.\n\nThe host could leave " + (faded.Count == 1 ? "it" : "them") + " where " + (faded.Count == 1 ? "it hangs" : "they hang") + ", and go on keeping a cup back, or take " + (faded.Count == 1 ? "it" : "them") + " down and keep " + (faded.Count == 1 ? "it" : "them") + " in the drawer behind the counter, in case.");
            DiaOption leave = new DiaOption("Leave " + (faded.Count == 1 ? "it" : "them") + " on the bush");
            leave.resolveTree = true;
            root.options.Add(leave);
            DiaOption drawer = new DiaOption("Take " + (faded.Count == 1 ? "it" : "them") + " down and keep " + (faded.Count == 1 ? "it" : "them") + " in the drawer");
            drawer.action = delegate
            {
                foreach (string n in faded)
                {
                    int i = bushRibbons.IndexOf(n);
                    if (i < 0) continue;
                    bushRibbons.RemoveAt(i);
                    if (i < ribbonSeen.Count) ribbonSeen.RemoveAt(i);
                    ribbonKept.Remove(n);
                    ribbonFaded.Remove(n);
                    if (!ribbonDrawer.Contains(n)) ribbonDrawer.Add(n);
                }
            };
            drawer.resolveTree = true;
            root.options.Add(drawer);
            Find.WindowStack.Add(new Dialog_NodeTree(root, true, false, "The ribbon that fades"));
        }

        // a name on the bush comes back: its ribbon is seen this year (and, faded, a new one is tied over it)
        string RibbonSeenAgain(Pawn diner, ref float stars)
        {
            string name = diner.LabelShort;
            int i = bushRibbons.IndexOf(name);
            while (ribbonSeen.Count < bushRibbons.Count) ribbonSeen.Add(-1);
            ribbonSeen[i] = GenLocalDate.Year(Map);
            if (!ribbonFaded.Contains(name)) return "";
            ribbonFaded.Remove(name);
            stars = Mathf.Min(5f, stars + RibbonStars / 2f);
            Plant b = Bush();
            if (b != null) MoteMaker.ThrowText(b.DrawPos, Map, "*a new ribbon*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            Messages.Message(name + " has come back to " + Label + " after a long time away, and went out to the berry bush by the door and found their ribbon faded white by the weather, and tied a new one on over it, bright.",
                new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", and went out and tied a new ribbon on the berry bush over their old one, faded white";
        }

        // a name from the drawer comes back: the host gives them their ribbon, and they stand the cup to everyone
        string RibbonBack(Pawn diner, ref float stars)
        {
            string name = diner.LabelShort;
            ribbonDrawer.Remove(name);
            Plant b = Bush();
            if (b != null)
            {
                bushRibbons.Add(name);
                while (ribbonSeen.Count < bushRibbons.Count - 1) ribbonSeen.Add(-1);
                ribbonSeen.Add(GenLocalDate.Year(Map));
                MoteMaker.ThrowText(b.DrawPos, Map, "*a ribbon, again*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            }
            List<Pawn> round = new List<Pawn>();
            foreach (Pawn p in Map.mapPawns.AllPawnsSpawned)
            {
                if (round.Count >= RoundMost) break;
                if (p == diner || p.Dead || p.Downed || !p.RaceProps.Humanlike || p.HostileTo(Faction.OfPlayer) || !p.Position.InHorDistOf(Position, RoundNear)) continue;
                round.Add(p);
            }
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(RoundMemory);
            foreach (Pawn p in round)
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            ribbonSilver += RoundSilver * round.Count;
            stars = Mathf.Min(5f, stars + RibbonStars);
            MoteMaker.ThrowText(diner.DrawPos, Map, "*a cup for everyone*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            Messages.Message(name + " has come back to " + Label + " at last, and the host went to the drawer behind the counter and took out the ribbon with their name on it, faded white, that had come down off the berry bush by the door when nobody thought they would come back. " + name + (b != null ? " tied it on the bush again beside the new ones, and" : " held it a long time, and") + " stood a cup of berry ice to everyone at the bar" + (round.Count > 0 ? ", " + round.Count + " of them" : "") + ".",
                new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", and the host gave them the faded ribbon with their name on it, kept in the drawer behind the counter, and they " + (b != null ? "tied it on the bush again and " : "") + "stood a cup to everyone at the bar";
        }

        // A grown picker with a ribbon on the bush, and a cup of the jar kept back for them.
        bool RibbonCupFor(Pawn diner)
        {
            return diner != null && diner.DevelopmentalStage == DevelopmentalStage.Adult && ribbonKept != null && ribbonKept.Contains(diner.LabelShort) && InReach(IceName) != null;
        }

        string RibbonCup(Pawn diner, ref float stars)
        {
            ribbonKept.Remove(diner.LabelShort);
            harvestCups++;
            stars = Mathf.Min(5f, stars + RibbonStars);
            ribbonSilver = RibbonSilver;
            return " from the cup kept back on the shelf for them, out of the children's jar, the way it is every autumn for each name on a ribbon on the bush, and they tipped " + RibbonSilver + " silver for it";
        }

        // Taken once, by the bill.
        int RibbonSilverOut()
        {
            int s = ribbonSilver;
            ribbonSilver = 0;
            return s;
        }

        void BerryBushPane(StringBuilder sb)
        {
            Plant b = Spawned ? Bush() : null;
            if (b == null && cuttingDue < 0 && bushCups == 0 && harvestCups == 0) return;
            string line = cuttingDue >= 0 ? "A berry bush cutting is promised by " + (cuttingFrom ?? "someone") + "'s people."
                : b != null ? "The berry bush by the door: " + (b.HarvestableNow ? "bearing; children pick their own berry and the cup is free." : "growing (" + b.Growth.ToStringPercent() + ").")
                : "The berry bush by the door is gone.";
            sb.AppendLine(line + (bushCups > 0 ? " Cups with a berry picked off it: " + bushCups + "." : ""));
            if (harvestJar > 0) sb.AppendLine("The children's jar (" + (harvestNames ?? "the children") + "): " + harvestJar + " cups left.");
            else if (harvestCups > 0) sb.AppendLine("Cups from the children's jar: " + harvestCups + ".");
            if (bushRibbons != null && bushRibbons.Count > 0)
                sb.AppendLine("Ribbons on the bush: " + NameList(bushRibbons) + "." + (ribbonKept != null && ribbonKept.Count > 0 ? " Cups kept back for " + NameList(ribbonKept) + "." : "")
                    + (ribbonFaded != null && ribbonFaded.Count > 0 ? " Faded white: " + NameList(ribbonFaded) + "." : ""));
            if (ribbonDrawer != null && ribbonDrawer.Count > 0) sb.AppendLine("In the drawer behind the counter, the faded ribbons of " + NameList(ribbonDrawer) + ".");
            if (b != null && bushDay >= 0)      // THE BUSH'S OWN BIRTHDAY (backlog 396)
                sb.AppendLine((LanternStillLit() ? "The paper lantern is left lit in the bush for " + string.Join(", ", lanternLeftFor.ToArray()) + ", who could not come on its birthday; their berries wait on the counter." : LanternLit() ? "It is the bush's birthday: a paper lantern is lit in it tonight, and every name on a ribbon gets a berry for nothing." : "The bush's birthday is day " + (bushDay + 1) + " of the year; a paper lantern is hung in it after dark.")
                    + (earlyRibbons != null && earlyRibbons.Count > 0 ? " Little ribbons tied on low down, years too early: " + NameList(earlyRibbons) + "." : ""));
            if (travelFrom != null)      // THE CUTTING GOES TRAVELLING (backlog 402)
                sb.AppendLine(potDue >= 0 ? "In a pot on the counter, the seed of a berry " + travelFrom + " sent from a bush of their own, far off."
                    : !potTook ? "On the counter, an empty pot: " + travelFrom + "'s seed did not come up."
                    : bearDue >= 0 ? "By the window, a little second berry bush grown from " + travelFrom + "'s seed; not bearing yet."
                    : secondGiven ? "By the window, the little second berry bush grown from " + travelFrom + "'s seed. Its first berry has been given." + (homeNight >= 0 ? " " + travelFrom + " came home for a night and sat beside it (" + homeCups + " berry cups stood)." : noteSent ? " A letter has gone to " + travelFrom + " by trader." : "")
                        + (leafFramed ? " By the door, framed, a pressed leaf off the hedge its cutting grew into round " + travelFrom + "'s door, far off" + (grandTold > 0 ? " (" + grandTold + " told of the grandchild)." : ".") : cuttingBack ? " A cutting off it went home with " + travelFrom + "." : "")
                        + (HedgeYear() && harvestJar > 0 ? " This year's children's jar tastes of three bushes: a little jar of berries off " + travelFrom + "'s hedge went into it" + (hedgeTold.Count > 0 ? " (told: " + NameList(hedgeTold) + ")." : ".")
                            : jarChildDay >= 0 ? " Low on the bush by the door, a little ribbon tied by a child of " + travelFrom + "'s house, who came the summer after the jar went back full" + (jarChildCups > 0 ? " (" + jarChildCups + " children picked alongside them)." : ".")
                            : jarSentYear >= 0 ? " The little jar has gone back to " + travelFrom + " full of syrup, with " + (hedgeJarNames ?? "the children") + " written round it."
                            : hedgeYear >= 0 ? " On the shelf, washed, the little jar with " + travelFrom + "'s name on it that the hedge's first berries came in." : "")
                    : "By the window, the little second berry bush grown from " + travelFrom + "'s seed. Its first berry waits in a saucer for " + (secondFor ?? "the next child") + ".");
            try { LettersPane(sb); }      // THE TWO HOUSES' CHILDREN WRITE (backlog 412)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the two houses' children write: " + e, 81241694); }
        }
    }
}
