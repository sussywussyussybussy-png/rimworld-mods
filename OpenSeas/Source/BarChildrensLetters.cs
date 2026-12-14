// THE TWO HOUSES' CHILDREN WRITE (14 Dec, backlog 412). After the child of the traveller's house has been to the bar and
// picked their berry off the bush by the door (BarBerryBush.cs, backlog 410), the children of the bar and the children
// of the far house write to each other by every trader that goes that way. Once a season (from the season after the
// visit) a letter comes back, in the day (KidsLetterFrom to KidsLetterTo o'clock, one check in KidsLetterOdds), with something
// pressed in it off the far hedge: a flower in spring, a leaf in summer, a dried berry in autumn, a twig with a bud on it
// in winter. The host pins it up behind the counter (kidsLetters, kidsPressed; a message naming the children of the
// colony who will write back). The first child served on a letter's day reads it out to the bar (KidsLetterStars better), and
// the bar goes quiet for it: everyone at the bar within RoundNear cells, the reader too, has OS_TheLetterReadOut (+2, a
// day). The pane counts the letters and what is pinned with them, and who read the last one out. Saved per bar
// (osLetterSeason, osLetterDay, osLettersPinned, osLetterPressed, osLetterReadBy). ErrorOnce 81241694.
//
// THE PEN FRIEND COMES (14 Dec, backlog 421). Every child who reads a letter out is remembered (kidsReaders, by id). The
// summer one of them is grown, in the early evening (PenFrom to PenTo o'clock, one check in PenOdds, once a summer), a
// young adult of the far house comes in with a trader going that way and asks at the counter for them by name: one of
// the children who wrote. The two sit together under the pinned letters all evening, with their old letters laid out
// between them by the host (a message; the grown reader has OS_PenFriendCame, +6 for three days). Every diner served
// that evening hears some of it and goes home with the story in their review (PenStars better). Each reader's pen friend
// comes once (penCame). The pane names those whose pen friends have come. Saved per bar (osLetterReaders, osPenCame,
// osPenNames, osPenDay, osPenFor, osPenYear). ErrorOnce 81241711.
//
// THE LETTERS GO HOME (14 Dec, backlog 423). When one of the grown readers whose pen friend came is gone (dead, or no
// longer one of the colony anywhere), the host takes down every letter pinned behind the counter, ties them in a bundle
// with a ribbon, and in the early evening (PenFrom to PenTo o'clock, one check in PenOdds) sends them back to the far
// house by a trader going that way, with one last letter on top written by the bar's newest reader if a child of the
// colony who has read one out is still a child, else by the host (a message; letHomeFor, letHomeWriter, letHomeBundle). No more
// letters come after that, and no more pen friends. The next season, in the day (KidsLetterFrom to KidsLetterTo, one
// check in KidsLetterOdds), a trader leaves a pressed thing from the far hedge with no letter at all, and the host pins it
// up alone where the bundle was (letHomeReturn): every reader of the colony still here has OS_TheLettersCameHome (+4,
// three days), and every diner served that day is told what it is (LetHomeStars better). The pane says so ever after.
// Saved per bar (osHomeFor, osHomeWriter, osHomeBundle, osHomeKey, osHomeReturn, osHomeDay). ErrorOnce 81241729.
//
// THE PRESSED THING'S PLACE (14 Dec, backlog 425). The pale square on the wall where the letters were never quite fades,
// and the one pressed thing stays pinned in the middle of it. Every year after, on the day of the year it came, in the
// morning (PlaceFrom to PlaceTo o'clock, one check in PlaceOdds, once a year), it is straightened on its pin and the
// frame round it dusted (a message): by the host, until the child who wrote the last letter is grown and here (found by
// id, letHomeWriterId, or else by name), and by them ever after, who have OS_ThePressedThingTended (+3, a day). Every
// diner served that day who asks about it is told the whole of it, from the berry by the door to the blank fold of
// paper (PlaceStars better). The pane counts the years it has been tended and by whom last. Saved per bar
// (osHomeWriterId, osPlaceYear, osPlaceTended, osPlaceBy, osPlaceDay). ErrorOnce 81241738.
// Not tested in the game. C# 5.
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
        public const int KidsLetterFrom = 10, KidsLetterTo = 15, KidsLetterOdds = 6;
        public const float KidsLetterStars = 0.2f;
        public const string KidsLetterMemory = "OS_TheLetterReadOut";
        public int kidsLetterSeason = -1, kidsLetterDay = -1, kidsLetters;
        public List<string> kidsPressed = new List<string>();
        public string kidsReadBy;
        public const int PenFrom = 16, PenTo = 19, PenOdds = 6;
        public const float PenStars = 0.05f;
        public const string PenMemory = "OS_PenFriendCame";
        public List<int> kidsReaders = new List<int>(), penCame = new List<int>();
        public List<string> penNames = new List<string>();
        public int penDay = -1, penYear = -1;
        public string penFor;
        public const float LetHomeStars = 0.1f;
        public const string LetHomeMemory = "OS_TheLettersCameHome";
        public string letHomeFor, letHomeWriter, letHomeReturn;
        public int letHomeBundle, letHomeKey = -1, letHomeDay = -1;
        public const int PlaceFrom = 8, PlaceTo = 12, PlaceOdds = 4;
        public const float PlaceStars = 0.1f;
        public const string PlaceMemory = "OS_ThePressedThingTended";
        public int letHomeWriterId = -1, placeYear = -1, placeTended, placeDay = -1;
        public string placeBy;

        void LettersExpose()
        {
            Scribe_Values.Look(ref kidsLetterSeason, "osLetterSeason", -1);
            Scribe_Values.Look(ref kidsLetterDay, "osLetterDay", -1);
            Scribe_Values.Look(ref kidsLetters, "osLettersPinned", 0);
            Scribe_Collections.Look(ref kidsPressed, "osLetterPressed", LookMode.Value);
            Scribe_Values.Look(ref kidsReadBy, "osLetterReadBy");
            Scribe_Collections.Look(ref kidsReaders, "osLetterReaders", LookMode.Value);      // THE PEN FRIEND COMES (backlog 421)
            Scribe_Collections.Look(ref penCame, "osPenCame", LookMode.Value);
            Scribe_Collections.Look(ref penNames, "osPenNames", LookMode.Value);
            Scribe_Values.Look(ref penDay, "osPenDay", -1);
            Scribe_Values.Look(ref penFor, "osPenFor");
            Scribe_Values.Look(ref penYear, "osPenYear", -1);
            Scribe_Values.Look(ref letHomeFor, "osHomeFor");      // THE LETTERS GO HOME (backlog 423)
            Scribe_Values.Look(ref letHomeWriter, "osHomeWriter");
            Scribe_Values.Look(ref letHomeBundle, "osHomeBundle", 0);
            Scribe_Values.Look(ref letHomeKey, "osHomeKey", -1);
            Scribe_Values.Look(ref letHomeReturn, "osHomeReturn");
            Scribe_Values.Look(ref letHomeDay, "osHomeDay", -1);
            Scribe_Values.Look(ref letHomeWriterId, "osHomeWriterId", -1);     // THE PRESSED THING'S PLACE (backlog 425)
            Scribe_Values.Look(ref placeYear, "osPlaceYear", -1);
            Scribe_Values.Look(ref placeTended, "osPlaceTended", 0);
            Scribe_Values.Look(ref placeBy, "osPlaceBy");
            Scribe_Values.Look(ref placeDay, "osPlaceDay", -1);
            if (kidsPressed == null) kidsPressed = new List<string>();
            if (kidsReaders == null) kidsReaders = new List<int>();
            if (penCame == null) penCame = new List<int>();
            if (penNames == null) penNames = new List<string>();
        }

        static readonly string[] KidsPressed = { "a pressed flower off the hedge, white, gone thin as paper", "a pressed leaf off the hedge, still green at the veins",
            "a dried berry off the hedge, dark and wrinkled, wrapped in a twist of paper", "a twig off the hedge with one fat bud on it, wrapped in moss" };
        static readonly string[] KidsWrites = {
            "the hedge is in flower and they have counted the bees in it, and lost count",
            "they have built a den inside the hedge where nobody grown can get in, and the leaves keep the rain off",
            "they have picked the hedge and boiled the syrup themselves this year, and burned the first lot, and want to know how it is done here",
            "the hedge is bare and they can see right through it to the sea, and the snow sits on it in lines" };

        void LettersTick()
        {
            if (!Spawned || jarChildDay < 0 || GenDate.DaysPassed <= jarChildDay || travelFrom == null || letHomeFor != null) return;
            int season = BarProgress.SeasonIndex(Map);
            if (season < 0) return;
            int key = GenLocalDate.Year(Map) * 4 + season;
            if (kidsLetterSeason < 0) { kidsLetterSeason = key; return; }      // the visit's own season: the first letter comes the next
            if (key == kidsLetterSeason) return;
            int hour = GenLocalDate.HourOfDay(Map);
            if (hour < KidsLetterFrom || hour > KidsLetterTo || !Rand.Chance(1f / KidsLetterOdds)) return;
            kidsLetterSeason = key;
            kidsLetterDay = GenDate.DaysPassed;
            kidsReadBy = null;
            kidsLetters++;
            kidsPressed.Add(KidsPressed[season]);
            var ours = new List<string>();
            List<Pawn> cols = Map.mapPawns.FreeColonists;
            for (int i = 0; i < cols.Count; i++)
                if (cols[i].DevelopmentalStage == DevelopmentalStage.Child) ours.Add(cols[i].LabelShort);
            MoteMaker.ThrowText(DrawPos, Map, "*a letter*", new Color(0.9f, 0.85f, 0.7f), 4f);
            Messages.Message("A trader from " + travelFrom + "'s way has left a letter at " + Label + " for the children of the bar, from the children of " + travelFrom + "'s house, with " + KidsPressed[season] + " in it. It says " + KidsWrites[season] + ". The host has pinned it up behind the counter with the others (" + kidsLetters + " now). The first child at the bar today will read it out."
                + (ours.Count > 0 ? " " + NameList(ours) + " have already started writing back, for the next trader going that way." : " There is no child at the colony now to write back, so the host will."),
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // the first child served on a letter's day reads it out to the bar, and the bar is quiet for it
        string LetterReadOut(Pawn diner, ref float stars)
        {
            if (diner == null || kidsLetterDay < 0 || GenDate.DaysPassed != kidsLetterDay || kidsReadBy != null || diner.DevelopmentalStage != DevelopmentalStage.Child || !Spawned) return "";
            kidsReadBy = diner.LabelShort;
            if (!kidsReaders.Contains(diner.thingIDNumber)) kidsReaders.Add(diner.thingIDNumber);
            stars = Mathf.Min(5f, stars + KidsLetterStars);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(KidsLetterMemory);
            int heard = 0;
            if (t != null)
            {
                IReadOnlyList<Pawn> all = Map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    Pawn p = all[i];
                    if (!p.RaceProps.Humanlike || p.Dead || p.needs == null || p.needs.mood == null || (p.Position - Position).LengthHorizontal > RoundNear) continue;
                    p.needs.mood.thoughts.memories.TryGainMemory(t);
                    heard++;
                }
            }
            MoteMaker.ThrowText(diner.DrawPos, Map, "*reads it out*", new Color(0.9f, 0.85f, 0.7f), 3.5f);
            return ", and before they ate, the host took down the letter that came today from the children of " + (travelFrom ?? "the far house") + "'s house and gave it to them to read out, and they stood on the rung of their stool and read it to the whole bar, slowly, " + (kidsPressed.Count > 0 ? kidsPressed[kidsPressed.Count - 1] : "the pressed thing") + " held up for everyone to see; nobody said a word until they had finished" + (heard > 1 ? " (" + heard + " listening)" : "");
        }

        void LettersPane(StringBuilder sb)
        {
            if (kidsLetters <= 0) { HomePane(sb); return; }
            string[] one = { "flower", "leaf", "berry", "budded twig" }, many = { "flowers", "leaves", "berries", "budded twigs" };
            int[] n = new int[4];
            for (int i = 0; i < kidsPressed.Count; i++)
                n[kidsPressed[i].Contains("flower") ? 0 : kidsPressed[i].Contains("leaf") ? 1 : kidsPressed[i].Contains("berry") ? 2 : 3]++;
            var parts = new List<string>();
            for (int k = 0; k < 4; k++) if (n[k] > 0) parts.Add(n[k] + " " + (n[k] == 1 ? one[k] : many[k]));
            sb.AppendLine("Pinned behind the counter, " + kidsLetters + " letter" + (kidsLetters == 1 ? "" : "s") + " from the children of " + (travelFrom ?? "the far house") + "'s house, pressed in them " + NameList(parts) + " off their hedge."
                + (kidsReadBy != null ? " The last was read out to the bar by " + kidsReadBy + "." : kidsLetterDay == GenDate.DaysPassed ? " Today's waits for the first child at the bar to read it out." : "")
                + (penNames.Count > 0 ? " Grown, " + NameList(penNames) + " " + (penNames.Count == 1 ? "has" : "have") + " had a pen friend from the far house come to sit with them under the letters." : ""));
            HomePane(sb);
        }

        // THE PEN FRIEND COMES (backlog 421): the summer a child who read a letter out is grown, one who wrote to them comes
        void PenFriendTick()
        {
            if (!Spawned || kidsReaders.Count == 0 || travelFrom == null || letHomeFor != null) return;
            if (BarProgress.SeasonIndex(Map) != 1) return;     // summer
            int year = GenLocalDate.Year(Map);
            if (penYear == year) return;
            int hour = GenLocalDate.HourOfDay(Map);
            if (hour < PenFrom || hour > PenTo || !Rand.Chance(1f / PenOdds)) return;
            Pawn grown = null;
            List<Pawn> cols = Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < cols.Count; i++)
            {
                Pawn p = cols[i];
                if (p.Dead || p.DevelopmentalStage != DevelopmentalStage.Adult || !kidsReaders.Contains(p.thingIDNumber) || penCame.Contains(p.thingIDNumber)) continue;
                grown = p; break;
            }
            if (grown == null) return;
            penYear = year;
            penDay = GenDate.DaysPassed;
            penFor = grown.LabelShort;
            penCame.Add(grown.thingIDNumber);
            penNames.Add(grown.LabelShort);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(PenMemory);
            if (t != null && grown.needs != null && grown.needs.mood != null) grown.needs.mood.thoughts.memories.TryGainMemory(t);
            MoteMaker.ThrowText(DrawPos, Map, "*asks for " + grown.LabelShort + "*", new Color(0.9f, 0.85f, 0.7f), 4f);
            Messages.Message("A trader going " + travelFrom + "'s way stopped at " + Label + " this evening, and with them came a young one of " + travelFrom + "'s house, grown, who came up to the counter and asked for " + grown.LabelShort + " by name. They were one of the children who wrote. " + grown.LabelShort.CapitalizeFirst() + " read their letters out at this bar standing on the rung of a stool. The two of them are sitting together under the pinned letters, and the host has taken the old letters down and laid them out between them (" + kidsLetters + " of them), and they will be there all evening.",
                new LookTargets(grown), MessageTypeDefOf.PositiveEvent, false);
        }

        // every diner served that evening hears some of it, and goes home with the story
        string PenFriendStory(Pawn diner, ref float stars)
        {
            if (diner == null || penDay < 0 || GenDate.DaysPassed != penDay || penFor == null || !Spawned || GenLocalDate.HourOfDay(Map) < PenFrom) return "";
            stars = Mathf.Min(5f, stars + PenStars);
            if (diner.LabelShort == penFor)
                return ", and they hardly ate it, for talking: the one who wrote to them all those years sat beside them under the pinned letters, and the old letters were laid out between them, and they kept picking one up and reading a line of it aloud and the two of them laughing";
            return ", and at the end of the counter all evening " + penFor + " sat with a young one from " + (travelFrom ?? "the far house") + "'s house who wrote to them as a child, their old letters laid out between them, reading bits out and laughing; everyone at the bar heard some of it, and it went home with them";
        }

        // THE LETTERS GO HOME (backlog 423): a grown reader whose pen friend came is gone, and the letters go back
        void LettersHomeTick()
        {
            if (!Spawned || travelFrom == null) return;
            if (letHomeFor == null)
            {
                if (penCame.Count == 0 || kidsLetters <= 0) return;
                var here = new HashSet<int>();
                foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive_FreeColonists) here.Add(p.thingIDNumber);
                string gone = null;
                for (int i = 0; i < penCame.Count; i++)
                    if (!here.Contains(penCame[i])) { gone = i < penNames.Count ? penNames[i] : "one of them"; break; }
                if (gone == null) return;
                int hour = GenLocalDate.HourOfDay(Map);
                if (hour < PenFrom || hour > PenTo || !Rand.Chance(1f / PenOdds)) return;
                string writer = null;
                List<Pawn> cols = Map.mapPawns.FreeColonistsSpawned;
                for (int i = kidsReaders.Count - 1; i >= 0 && writer == null; i--)
                    for (int j = 0; j < cols.Count; j++)
                        if (cols[j].thingIDNumber == kidsReaders[i] && cols[j].DevelopmentalStage == DevelopmentalStage.Child) { writer = cols[j].LabelShort; letHomeWriterId = cols[j].thingIDNumber; break; }
                letHomeFor = gone;
                letHomeWriter = writer;
                letHomeBundle = kidsLetters;
                int season = BarProgress.SeasonIndex(Map);
                letHomeKey = GenLocalDate.Year(Map) * 4 + Mathf.Max(0, season);
                MoteMaker.ThrowText(DrawPos, Map, "*the letters go home*", new Color(0.9f, 0.85f, 0.7f), 4f);
                Messages.Message("With " + gone + " gone, the host has taken down all " + kidsLetters + " of the letters pinned behind the counter at " + Label + ", every one with its pressed thing still in it, and tied them up in a bundle with a ribbon, and given them to a trader going " + travelFrom + "'s way this evening to take back to the far house. "
                    + (writer != null ? "On top is one last letter, written at the counter this afternoon by " + writer + ", the newest of the bar's readers, very carefully, in their best hand." : "On top is one last letter, written by the host, short.")
                    + " There is a pale square on the wall where they were.",
                    new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                return;
            }
            if (letHomeReturn != null)
            {
                try { PlaceTick(); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the pressed thing's place: " + e, 81241738); }
                return;
            }
            int s = BarProgress.SeasonIndex(Map);
            if (s < 0) return;
            int key = GenLocalDate.Year(Map) * 4 + s;
            if (key == letHomeKey) return;
            int h = GenLocalDate.HourOfDay(Map);
            if (h < KidsLetterFrom || h > KidsLetterTo || !Rand.Chance(1f / KidsLetterOdds)) return;
            letHomeReturn = KidsPressed[s];
            letHomeDay = GenDate.DaysPassed;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(LetHomeMemory);
            var readers = new List<string>();
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (!kidsReaders.Contains(p.thingIDNumber)) continue;
                readers.Add(p.LabelShort);
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            }
            MoteMaker.ThrowText(DrawPos, Map, "*no letter*", new Color(0.9f, 0.85f, 0.7f), 4f);
            Messages.Message("A trader from " + travelFrom + "'s way left something at " + Label + " today for the bar: " + letHomeReturn + ", in a fold of paper with nothing written on it at all. The host has pinned it up on its own in the middle of the pale square where the letters were."
                + (readers.Count > 0 ? " " + NameList(readers) + ", who read the letters out once, stood looking at it a long time." : ""),
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }

        // every diner served on the day it comes is told what the pressed thing on the wall is
        string LettersHomeStory(Pawn diner, ref float stars)
        {
            if (diner == null || letHomeDay < 0 || GenDate.DaysPassed != letHomeDay || letHomeReturn == null || !Spawned) return "";
            stars = Mathf.Min(5f, stars + LetHomeStars);
            return ", and asked what the one pressed thing was, pinned up alone in the middle of a pale square on the wall behind the counter, and the host told them about the letters, and where they had gone, and that this had come back today with no letter at all, and that none was needed";
        }

        // THE PRESSED THING'S PLACE (backlog 425): on the day of the year it came, it is straightened and its frame dusted
        void PlaceTick()
        {
            if (!Spawned || letHomeDay < 0 || letHomeReturn == null) return;
            int today = GenDate.DaysPassed;
            if (today <= letHomeDay || (today - letHomeDay) % GenDate.DaysPerYear != 0) return;
            int year = GenLocalDate.Year(Map);
            if (year == placeYear) return;
            int hour = GenLocalDate.HourOfDay(Map);
            if (hour < PlaceFrom || hour > PlaceTo || !Rand.Chance(1f / PlaceOdds)) return;
            Pawn writer = null;
            foreach (Pawn p in Map.mapPawns.FreeColonistsSpawned)
            {
                if (p.Dead || p.Downed || p.DevelopmentalStage == DevelopmentalStage.Child || p.DevelopmentalStage == DevelopmentalStage.Baby || p.DevelopmentalStage == DevelopmentalStage.Newborn) continue;
                if ((letHomeWriterId >= 0 && p.thingIDNumber == letHomeWriterId) || (letHomeWriterId < 0 && letHomeWriter != null && p.LabelShort == letHomeWriter)) { writer = p; break; }
            }
            placeYear = year;
            placeDay = today;
            placeTended++;
            int years = (today - letHomeDay) / GenDate.DaysPerYear;
            string ago = years == 1 ? "a year" : years + " years";
            if (writer != null)
            {
                placeBy = writer.LabelShort;
                ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(PlaceMemory);
                if (t != null && writer.needs != null && writer.needs.mood != null) writer.needs.mood.thoughts.memories.TryGainMemory(t);
                MoteMaker.ThrowText(DrawPos, Map, "*straightened*", new Color(0.9f, 0.85f, 0.7f), 4f);
                Messages.Message("It is " + ago + " today since " + letHomeReturn + " came back to " + Label + " from " + (travelFrom ?? "the far house") + "'s hedge with no letter. This morning " + writer.LabelShort + ", who wrote the last letter that went with the bundle when they were small, came in before the bar opened and straightened it on its pin and dusted the frame round the pale square, the way the host always did, and the host let them.",
                    new LookTargets(writer), MessageTypeDefOf.PositiveEvent, false);
            }
            else
            {
                placeBy = "the host";
                MoteMaker.ThrowText(DrawPos, Map, "*straightened*", new Color(0.9f, 0.85f, 0.7f), 4f);
                Messages.Message("It is " + ago + " today since " + letHomeReturn + " came back to " + Label + " from " + (travelFrom ?? "the far house") + "'s hedge with no letter. This morning the host straightened it on its pin and dusted the frame round the pale square on the wall, which has never quite faded.",
                    new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
            }
        }

        // every diner served on that day who asks about it is told the whole of it
        string PlaceStory(Pawn diner, ref float stars)
        {
            if (diner == null || placeDay < 0 || GenDate.DaysPassed != placeDay || letHomeReturn == null || !Spawned) return "";
            stars = Mathf.Min(5f, stars + PlaceStars);
            return ", and asked why the frame round the pale square on the wall was dusted so carefully today, and was told the whole of it, from the berry the traveller's child picked off the bush by the door to the blank fold of paper " + letHomeReturn + " came back in";
        }

        void HomePane(StringBuilder sb)
        {
            if (letHomeFor == null) return;
            sb.AppendLine("The letters from " + (travelFrom ?? "the far house") + "'s house went home, " + letHomeBundle + " of them in a bundle with a ribbon, when " + letHomeFor + " was gone"
                + (letHomeWriter != null ? ", with a last letter from " + letHomeWriter + " on top." : ".")
                + (letHomeReturn != null ? " Pinned alone where they were, " + letHomeReturn + ", that came back with no letter." : ""));
            if (placeTended > 0) sb.AppendLine("The pressed thing's place has been tended " + placeTended + " year" + (placeTended == 1 ? "" : "s") + " on its day, last by " + (placeBy ?? "the host") + ".");
        }
    }
}
