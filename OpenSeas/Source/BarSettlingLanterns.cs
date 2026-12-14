// SETTLING UP LANTERNS (14 Dec, backlog 62). If the bar's paper lanterns (OS_BarLantern) are up within reach on
// settling up day (Regulars.SettlingDay), the evening counts as a small festival: the bar keeps open an hour past its
// closing hour (Hours), every review under the lanterns is SettlingLanternStars better and says so (where a festival
// would have said so), and the festival stall, if there is one, sells to the evening's guests from five o'clock on
// even with no trader on the map (MarketStall). A message the first evening hour of each such day
// (lanternSettleDay, saved "osLanternSettleDay"). ErrorOnce 81241361. Not tested in the game. C# 5.
using System;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public int lanternSettleDay = -1;
        public const float SettlingLanternStars = 0.25f;

        public bool SettlingLanterns
        {
            get { return Spawned && !FestivalNow && Regulars.SettlingDay(Map) && BarProgress.LanternNear(this); }
        }

        void SettlingLanternsTold()
        {
            if (!Spawned || !open || lanternSettleDay == GenDate.DaysPassed) return;
            int h = GenLocalDate.HourOfDay(Map);
            if (h < 17 || h >= closeHour) return;
            if (!SettlingLanterns) return;
            lanternSettleDay = GenDate.DaysPassed;
            MoteMaker.ThrowText(DrawPos, Map, "*lanterns for settling up*", new Color(1f, 0.75f, 0.45f), 4f);
            Messages.Message("It is settling up day at " + Label + ", and the lanterns are up: the evening is a small festival. The bar will keep open an hour past its time, the guests are the happier under the lanterns, and the stall, if there is one, sells to them.",
                new LookTargets(this), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
