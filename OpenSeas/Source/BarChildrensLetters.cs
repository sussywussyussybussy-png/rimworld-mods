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
            if (!Spawned || jarChildDay < 0 || GenDate.DaysPassed <= jarChildDay || travelFrom == null) return;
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
            if (kidsLetters <= 0) return;
            string[] one = { "flower", "leaf", "berry", "budded twig" }, many = { "flowers", "leaves", "berries", "budded twigs" };
            int[] n = new int[4];
            for (int i = 0; i < kidsPressed.Count; i++)
                n[kidsPressed[i].Contains("flower") ? 0 : kidsPressed[i].Contains("leaf") ? 1 : kidsPressed[i].Contains("berry") ? 2 : 3]++;
            var parts = new List<string>();
            for (int k = 0; k < 4; k++) if (n[k] > 0) parts.Add(n[k] + " " + (n[k] == 1 ? one[k] : many[k]));
            sb.AppendLine("Pinned behind the counter, " + kidsLetters + " letter" + (kidsLetters == 1 ? "" : "s") + " from the children of " + (travelFrom ?? "the far house") + "'s house, pressed in them " + NameList(parts) + " off their hedge."
                + (kidsReadBy != null ? " The last was read out to the bar by " + kidsReadBy + "." : kidsLetterDay == GenDate.DaysPassed ? " Today's waits for the first child at the bar to read it out." : "")
                + (penNames.Count > 0 ? " Grown, " + NameList(penNames) + " " + (penNames.Count == 1 ? "has" : "have") + " had a pen friend from the far house come to sit with them under the letters." : ""));
        }

        // THE PEN FRIEND COMES (backlog 421): the summer a child who read a letter out is grown, one who wrote to them comes
        void PenFriendTick()
        {
            if (!Spawned || kidsReaders.Count == 0 || travelFrom == null) return;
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
    }
}
