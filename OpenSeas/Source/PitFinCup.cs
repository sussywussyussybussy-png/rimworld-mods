// THE FIN'S OWN CUP (13 Dec, backlog 335). A diner who has had a kept fin in their cup (THE FIN SAVED FOR A FRIEND, 328)
// and has given one on themselves to a stranger at the counter (THE FIN THAT WENT ROUND, 332) has been both ends of the
// thing: the host lacquers a sake cup black for them, with a lid, and keeps it on the shelf behind the bar (finCupIds,
// saved osFinCupIds). From then on whenever they are poured hirezake at that bar, it is poured into their own cup,
// CupStars more, and the cup is lent to nobody else. Both halves are remembered per bar (finGot, finGave); the cup is
// set aside the evening the second half happens. ErrorOnce 81241210.
// TWO CUPS, ONE FIN (13 Dec, backlog 339). A diver poured into their own cup while another who has a cup of their own at
// that bar is at the counter (within StrangerReach, not hostile) may, one time in two and once a day at a bar, ask for
// the fin to be lifted out of their cup after it has burned and dropped into the other's for a second pour: ShareStars
// more, and the two think better of each other (OS_PitThought_TwoCupsOneFin, social +10, 30 days).
// THE CUP THAT WAITS (13 Dec, backlog 338). A diner with their own cup here who has died, or gone where no list of the
// living or the dead can find them: on the first evening after (19:00-22:00, the bar open), the host fills their cup with
// hirezake, sets it on the counter with the lid off and a fin in it, and lights it. Everyone at the counter (within
// StrangerReach, humanlike, not hostile to the colony) sees it burn off blue and takes a small sad memory together
// (OS_PitThought_CupThatWaits, -3, three days), and the cup goes back on the shelf turned down, never used again
// (finCupDone, saved osFinCupDone; shown on the bar). Checked from BarWorld every thousand ticks. ErrorOnce 81241221
// (in BarProgress.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public List<int> finGot = new List<int>(), finGave = new List<int>(), finCupIds = new List<int>();
        public List<string> finCupNames = new List<string>(), finCupDone = new List<string>();

        public void ExposeFinCups()
        {
            Scribe_Collections.Look(ref finGot, "osFinGot", LookMode.Value);
            Scribe_Collections.Look(ref finGave, "osFinGave", LookMode.Value);
            Scribe_Collections.Look(ref finCupIds, "osFinCupIds", LookMode.Value);
            Scribe_Collections.Look(ref finCupNames, "osFinCupNames", LookMode.Value);
            Scribe_Collections.Look(ref finCupDone, "osFinCupDone", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (finGot == null) finGot = new List<int>();
                if (finGave == null) finGave = new List<int>();
                if (finCupDone == null) finCupDone = new List<string>();
                if (finCupIds == null || finCupNames == null || finCupIds.Count != finCupNames.Count) { finCupIds = new List<int>(); finCupNames = new List<string>(); }
            }
        }
    }

    public static class PitFinCup
    {
        public const float CupStars = 0.25f, ShareStars = 0.25f, ShareChance = 0.5f;
        public const string ShareThought = "OS_PitThought_TwoCupsOneFin", WaitThought = "OS_PitThought_CupThatWaits";
        static readonly Dictionary<int, int> sharedOn = new Dictionary<int, int>();      // bar id -> the day a fin was last shared there

        // one half of the thing done by this diner at this bar: and if that makes both, their cup is set aside tonight
        public static void Mark(Building_SushiBar bar, Pawn diner, bool gave, ref string why)
        {
            try
            {
                if (bar == null || diner == null) return;
                List<int> half = gave ? bar.finGave : bar.finGot;
                if (half == null) return;
                int id = diner.thingIDNumber;
                if (!half.Contains(id)) half.Add(id);
                if (bar.finCupIds.Contains(id) || !bar.finGot.Contains(id) || !bar.finGave.Contains(id)) return;
                bar.finCupIds.Add(id); bar.finCupNames.Add(diner.LabelShort);
                why += "; and the host, who had seen a fin come to " + diner.LabelShort + " from a friend and go from them to a stranger, took down a sake cup that night and lacquered it black, with a lid, and put it on the shelf behind the bar with their name under it: theirs for hirezake, and lent to nobody";
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fin's own cup: " + e, 81241210); }
        }

        // hirezake poured for this diner: into their own cup, if they have one here
        public static float Pour(Building_SushiBar bar, Pawn diner, ref string why)
        {
            try
            {
                if (bar == null || diner == null || bar.finCupIds == null || !bar.finCupIds.Contains(diner.thingIDNumber)) return 0f;
                why += "; poured into " + diner.LabelShort + "'s own cup from the shelf behind the bar, black lacquer with the lid on, warm from standing in the hot water, the fumes lit under the lid and the lid lifted on the blue";
                return CupStars + Share(bar, diner, ref why);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the fin's own cup: " + e, 81241210); }
            return 0f;
        }

        // TWO CUPS, ONE FIN: the other one with a cup here tonight, and the fin passed over
        static float Share(Building_SushiBar bar, Pawn diner, ref string why)
        {
            int day = GenDate.DaysPassed, at;
            if (sharedOn.TryGetValue(bar.thingIDNumber, out at) && at == day) return 0f;
            if (bar.Map == null || bar.finCupIds.Count < 2) return 0f;
            Pawn other = null;
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn o = all[i];
                if (o == diner || o.Dead || o.Downed || !o.RaceProps.Humanlike || o.HostileTo(diner)) continue;
                if (!bar.finCupIds.Contains(o.thingIDNumber) || !o.Position.InHorDistOf(bar.Position, PitLeviathanDishes.StrangerReach)) continue;
                other = o; break;
            }
            if (other == null || !Rand.Chance(ShareChance)) return 0f;
            sharedOn[bar.thingIDNumber] = day;
            why += "; and " + other.LabelShort + " was at the counter with their own cup down from the shelf, so when the blue had gone out " + diner.LabelShort + " lifted the fin out with the chopsticks and dropped it into " + other.LabelShort + "'s cup instead of the bin, and the host poured over it again, and the two of them drank the second pour together";
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(ShareThought);
            if (t != null)
            {
                if (diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t, other);
                if (other.needs != null && other.needs.mood != null) other.needs.mood.thoughts.memories.TryGainMemory(t, diner);
            }
            return ShareStars;
        }

        // THE CUP THAT WAITS: from BarWorld, every thousand ticks
        public static void Waits()
        {
            List<Map> maps = Find.Maps;
            HashSet<int> living = null;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (!map.IsPlayerHome) continue;
                int hour = GenLocalDate.HourOfDay(map);
                if (hour < 19 || hour > 22) continue;
                foreach (Building_SushiBar bar in map.listerBuildings.AllBuildingsColonistOfClass<Building_SushiBar>())
                {
                    if (!bar.open || bar.finCupIds == null || bar.finCupIds.Count == 0) continue;
                    if (living == null) living = Living();
                    for (int i = bar.finCupIds.Count - 1; i >= 0; i--)
                    {
                        if (living.Contains(bar.finCupIds[i])) continue;
                        Light(bar, bar.finCupNames[i]);
                        bar.finCupIds.RemoveAt(i); bar.finCupNames.RemoveAt(i);
                        return;                         // one cup an evening, all the colony's bars together
                    }
                }
            }
        }

        // everybody the game still knows of and who is not dead
        static HashSet<int> Living()
        {
            HashSet<int> ids = new HashSet<int>();
            foreach (Pawn p in PawnsFinder.AllMapsWorldAndTemporary_AliveOrDead) if (p != null && !p.Dead) ids.Add(p.thingIDNumber);
            foreach (Pawn p in PawnsFinder.AllMapsCaravansAndTravellingTransporters_Alive) if (p != null) ids.Add(p.thingIDNumber);
            return ids;
        }

        static void Light(Building_SushiBar bar, string name)
        {
            if (bar.finCupDone == null) bar.finCupDone = new List<string>();
            bar.finCupDone.Add(name);
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(WaitThought);
            List<string> saw = new List<string>();
            IReadOnlyList<Pawn> all = bar.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                Pawn o = all[i];
                if (o.Dead || !o.RaceProps.Humanlike || o.HostileTo(Faction.OfPlayer) || !o.Position.InHorDistOf(bar.Position, PitLeviathanDishes.StrangerReach)) continue;
                if (o.needs == null || o.needs.mood == null) continue;
                if (t != null) o.needs.mood.thoughts.memories.TryGainMemory(t);
                saw.Add(o.LabelShort);
            }
            string who = saw.Count == 0 ? "There was nobody at the counter to see it but the host." : GenText.ToCommaList(saw, true) + (saw.Count == 1 ? " was" : " were") + " at the counter and watched it burn down, and nobody said much.";
            Messages.Message("At the bar tonight the host took " + name + "'s black lacquered cup down from the shelf, filled it with hot sake, set it on the counter by an empty stool with the lid off and a fin in it, and lit it. The blue flame stood up over the cup and went out. " + who + " The cup has gone back on the shelf turned down, and will not be used again.", new LookTargets(bar), MessageTypeDefOf.NeutralEvent, false);
        }
    }
}
