// THE STOOL KEPT (14 Dec, backlog 364). When the host sets a gone regular's cup out on the counter (A CUP LEFT OUT,
// BarCupLeftOut.cs), the stool it was set by is kept for them for a season (StoolKeptDays). A stranger the seating puts
// there is told whose stool it was and moves along to another open seat, if there is one; regulars may sit there. On
// the anniversary of the cup (every StoolKeptYear days after it), a regular who sits on that stool is stood a drink by the
// house (OS_StoolKeptToast) and the host says who for. Kept in stoolKeptFor / stoolKeptSeat / stoolKeptDay /
// stoolKeptToast (saved, "osStoolKept*"). ErrorOnce 81241382 (the seating), 81241383 (the cup). Not tested in the game. C# 5.
using System;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const int StoolKeptDays = 15;
        public const int StoolKeptYear = 60;
        string stoolKeptFor;
        int stoolKeptSeat = -1, stoolKeptDay = -1, stoolKeptToast = -1, stoolKeptToldDay = -1;

        void StoolKeptExpose()
        {
            Scribe_Values.Look(ref stoolKeptFor, "osStoolKeptFor");
            Scribe_Values.Look(ref stoolKeptSeat, "osStoolKeptSeat", -1);
            Scribe_Values.Look(ref stoolKeptDay, "osStoolKeptDay", -1);
            Scribe_Values.Look(ref stoolKeptToast, "osStoolKeptToast", -1);
        }

        bool StoolKeptNow { get { return !stoolKeptFor.NullOrEmpty() && stoolKeptSeat >= 0 && stoolKeptSeat < SeatCount && stoolKeptDay >= 0 && GenDate.DaysPassed - stoolKeptDay <= StoolKeptDays && !BanquetOn && !WeddingNow; } }

        bool StoolKeptAnniversary
        {
            get
            {
                if (stoolKeptFor.NullOrEmpty() || stoolKeptSeat < 0 || stoolKeptDay < 0) return false;
                int d = GenDate.DaysPassed - stoolKeptDay;
                return d > 0 && d % StoolKeptYear == 0;
            }
        }

        // The cup is out: keep the stool it stands by. Called from BarCupLeftOut.Tick. Returns which stool, from the door.
        public int StoolKeptStart(string who)
        {
            try
            {
                if (who.NullOrEmpty() || SeatCount < 3) return -1;
                int s = SeatCount / 2;      // a middle stool: not the corner, not the last (held, the whale's, the household's)
                stoolKeptFor = who; stoolKeptSeat = s; stoolKeptDay = GenDate.DaysPassed; stoolKeptToast = -1;
                return s;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stool kept, the cup: " + e, 81241383); return -1; }
        }

        // The seating has put guest on stool i. A stranger on the kept stool is told whose it was and moves along; a regular
        // on it on the anniversary is stood a drink. Returns the stool the guest really sits on.
        int StoolKeptSeat(Pawn guest, int i)
        {
            try
            {
                if (guest == null || i != stoolKeptSeat) return i;
                bool reg = Regulars.Is(guest);
                if (StoolKeptNow && !reg)
                {
                    int now = Find.TickManager.TicksGame;
                    int best = -1;
                    for (int k = 1; k < SeatCount && best < 0; k++)
                        for (int sgn = -1; sgn <= 1 && best < 0; sgn += 2)
                        {
                            int j = i + sgn * k;
                            if (j == i || !SeatOpen(j, now)) continue;
                            if (!guest.CanReach(SeatCell(j), PathEndMode.OnCell, Danger.Some)) continue;
                            best = j;
                        }
                    if (best < 0) return i;     // nowhere else: they sit, and nobody says anything
                    if (guest.Spawned) MoteMaker.ThrowText(guest.DrawPos, guest.Map, "*that's " + stoolKeptFor + "'s stool*", new Color(0.6f, 0.85f, 0.7f), 3.5f);
                    if (stoolKeptToldDay != GenDate.DaysPassed)
                    {
                        stoolKeptToldDay = GenDate.DaysPassed;
                        Messages.Message(guest.LabelShort + " went to sit on the stool by the cup at " + Label + ". The host told them, quietly, that it was " + stoolKeptFor + "'s, and " + guest.LabelShort + " moved along a seat without a word.",
                            new LookTargets(this), MessageTypeDefOf.NeutralEvent, false);
                    }
                    return best;
                }
                if (reg && StoolKeptAnniversary && stoolKeptToast != GenDate.DaysPassed)
                {
                    stoolKeptToast = GenDate.DaysPassed;
                    ThoughtDef toast = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_StoolKeptToast");
                    if (toast != null && guest.needs != null && guest.needs.mood != null) guest.needs.mood.thoughts.memories.TryGainMemory(toast);
                    if (guest.needs != null && guest.needs.joy != null) guest.needs.joy.GainJoy(0.15f, JoyKindDefOf.Social);
                    if (guest.Spawned) MoteMaker.ThrowText(guest.DrawPos, guest.Map, "*one for " + stoolKeptFor + "*", new Color(0.95f, 0.85f, 0.55f), 4f);
                    int years = (GenDate.DaysPassed - stoolKeptDay) / StoolKeptYear;
                    Messages.Message("A year" + (years > 1 ? " (" + years + " now)" : "") + " to the day since the host set " + stoolKeptFor + "'s cup out, " + guest.LabelShort + " came in and sat on that stool, on purpose. The house stood them a drink, and the host poured one more and left it on the counter.",
                        new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stool kept, seating: " + e, 81241382); }
            return i;
        }

        string StoolKeptLine()
        {
            if (StoolKeptNow) return "The " + Ordinal(stoolKeptSeat + 1) + " stool is kept for " + stoolKeptFor + " this season (" + (StoolKeptDays - (GenDate.DaysPassed - stoolKeptDay)) + " days more); strangers are moved along.";
            if (StoolKeptAnniversary) return "A year ago today the host set " + stoolKeptFor + "'s cup out. A regular on the " + Ordinal(stoolKeptSeat + 1) + " stool tonight drinks on the house.";
            return null;
        }

        static string Ordinal(int n)
        {
            int t = n % 100;
            if (t >= 11 && t <= 13) return n + "th";
            switch (n % 10) { case 1: return n + "st"; case 2: return n + "nd"; case 3: return n + "rd"; default: return n + "th"; }
        }
    }
}
