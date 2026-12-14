// THE EYE IN BRINE (13 Dec, backlog 346). The first time each cesspit leviathan is slain, one of its eyes is taken and
// put up in a jar of brine (OS_PitLeviathanEyeJar, a PitEyeJar that remembers whose eye it is, saved) where it fell,
// and a message says to keep it by the pit bar. At the pit bar, at night (EyeFrom to EyeTo), a diner who is served
// while the jar is in the bar's reach may notice it has turned to follow the host (EyeNotice): a diner of a hard nature
// (psychopath, bloodlust, steadfast or iron-willed nerves) or, failing a nature either way, one whose coin falls that
// way (by their id, so the same diner always takes it the same way) is thrilled: the evening is EyeThrill better,
// OS_Bar_EyeThrilled (+3, a day); a diner of a soft one (nervous, volatile, kind, wimp) or the other side of the coin
// is unsettled: EyeShudder worse, OS_Bar_EyeUnsettled (-3, a day). The review says which. ErrorOnce 81241247 (in
// PitLeviathans.cs) and 81241248 (in SushiBar.cs). Not tested in the game.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitEyeJar : ThingWithComps
    {
        public string levName = "";

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref levName, "levName", "");
        }

        public override string LabelNoCount
        {
            get { return string.IsNullOrEmpty(levName) ? base.LabelNoCount : "eye of " + levName + " in brine"; }
        }
    }

    public static class PitEyeInBrine
    {
        public const string EyeDef = "OS_PitLeviathanEyeJar";
        public const string Thrilled = "OS_Bar_EyeThrilled", Unsettled = "OS_Bar_EyeUnsettled";
        public const int EyeFrom = 20, EyeTo = 5;
        public const float EyeNotice = 0.3f, EyeThrill = 0.2f, EyeShudder = 0.1f;

        // at the slaying, before the record counts it: the first time only
        public static void Taken(Map map, PitLeviathan l, PitLeviathanRecord r, Corpse body)
        {
            if (map == null || l == null || r == null || r.slain > 0 || body == null) return;
            ThingDef jd = DefDatabase<ThingDef>.GetNamedSilentFail(EyeDef);
            if (jd == null) return;
            IntVec3 at = body.PositionHeld;
            if (!at.IsValid || !at.InBounds(map)) return;
            PitEyeJar jar = ThingMaker.MakeThing(jd) as PitEyeJar;
            if (jar == null) return;
            jar.levName = l.Name;
            Thing put;
            if (!GenPlace.TryPlaceThing(jar, at, map, ThingPlaceMode.Near, out put)) return;
            Messages.Message("One of the eyes of " + l.Name + " has been taken and put up in a jar of brine. Keep it by the pit bar: at night, they say, it turns to watch whoever is behind the counter.", new LookTargets(put), MessageTypeDefOf.PositiveEvent, false);
        }

        static bool Has(Pawn p, string trait, int degree)
        {
            if (p.story == null || p.story.traits == null) return false;
            TraitDef t = DefDatabase<TraitDef>.GetNamedSilentFail(trait);
            if (t == null || !p.story.traits.HasTrait(t)) return false;
            return degree == 0 || Math.Sign(p.story.traits.DegreeOfTrait(t)) == degree;
        }

        // in the review at the pit bar
        public static float Watch(Building_SushiBar bar, Pawn diner, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned || diner == null || bar.def.defName != PitBar.BarDef) return stars;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h < EyeFrom && h >= EyeTo) return stars;
            PitEyeJar jar = bar.InReach(EyeDef) as PitEyeJar;
            if (jar == null || !Rand.Chance(EyeNotice)) return stars;
            bool hard = Has(diner, "Psychopath", 0) || Has(diner, "Bloodlust", 0) || Has(diner, "Nerves", 1);
            bool soft = Has(diner, "Nerves", -1) || Has(diner, "Kind", 0) || Has(diner, "Wimp", 0);
            bool thrill = hard == soft ? diner.thingIDNumber % 2 == 0 : hard;
            string whose = string.IsNullOrEmpty(jar.levName) ? "a leviathan" : jar.levName;
            ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(thrill ? Thrilled : Unsettled);
            if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
            if (thrill)
            {
                why += ", and the eye of " + whose + " in its jar of brine turned in the dark to follow the host, and " + diner.LabelShort + " loved it";
                return stars + EyeThrill;
            }
            why += ", but the eye of " + whose + " in its jar of brine turned in the dark to follow the host, and " + diner.LabelShort + " could not finish for watching it";
            return stars - EyeShudder;
        }
    }
}
