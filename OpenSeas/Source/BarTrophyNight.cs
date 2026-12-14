// THE TROPHY'S NIGHT (14 Dec, backlog 350). A year to the day after a cesspit leviathan was first slain, and every
// year after, a bar with that leviathan's trophy in reach keeps the night. Its dishes of that leviathan are better
// that day (AnnivStars, the review says so); the first one served there that day raises the bar's name by AnnivFame
// and a message tells the story again ("Anniv:<bar id>:<leviathan>:<year>" in PitLeviathans.barServed, saved). If the
// diner reviewed is the one who slew it, every diner in the place stands them a drink: StoodStars, joy +StoodJoy and a
// memory (OS_Bar_StoodADrink, +5, a day), once that day. In the review after the slayer at the counter. ErrorOnce
// 81241273 (in SushiBar.cs). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class BarTrophyNight
    {
        public const float AnnivStars = 0.5f, AnnivFame = 1f, StoodStars = 0.5f, StoodJoy = 0.3f;
        public const string StoodThought = "OS_Bar_StoodADrink";
        static readonly Dictionary<string, string> trophyOf = new Dictionary<string, string>
        {
            { "LanternThief", PitLeviathanDishes.LureDef }, { "GrottoBull", PitLeviathanDishes.TusksDef }, { "Ironfoot", PitLeviathanDishes.OperculumDef },
            { "AmberSleeper", PitLeviathanDishes.LivingAmberDef }, { "WreckBorer", PitLeviathanDishes.BladesDef }, { "LashViper", PitLeviathanDishes.ViperHeadDef },
            { "SteepleCrab", PitLeviathanDishes.SteepleBellDef }, { "OldJaw", PitLeviathanDishes.JawHelmDef }, { "Listener", PitLeviathanDishes.ListenerEarDef },
            { "ZodiacRay", PitLeviathanDishes.ZodiacChartDef }, { "TheOther", PitLeviathanDishes.OtherFaceDef },
            { "Hoardmother", Hoardmother.BeakDef }, { "Stormwing", Stormwing.BarbDef }, { "Cantor", Cantor.PipeDef }, { "Lightcatcher", Lightcatcher.LensDef }, { "PitchWyrm", PitchWyrm.SkullDef }, { "Smasher", Smasher.ClubDef }, { "Shroud", Shroud.StatolithDef }, { "Vesper", Vesper.LensDef }, { "Clearblood", Clearblood.JawDef }, { "Fleeceworm", Fleeceworm.CrownDef }, { "Skygazer", Skygazer.SkullDef }, { "Barrenmaker", Barrenmaker.LanternDef }, { "CinderIguana", CinderIguana.CrestDef }, { "Chainmother", Chainmother.FloatDef }, { "Quern", Quern.PlateDef }, { "Glory", Glory.CombDef }, { "Undertaker", Undertaker.HarpoonsDef }, { "Fourlegs", Fourlegs.CrownDef }, { "Widower", Widower.VeilDef }, { "Tongue", Tongue.HuskDef }, { "Groundskeeper", Groundskeeper.TopiaryDef }, { "Skyhorn", Skyhorn.TuskDef }, { "Sounder", Sounder.LeadDef }, { "RoadMother", RoadMother.ScaleDef }, { "Bloodletter", Bloodletter.JawsDef }, { "Shusher", Shusher.QuillsDef }, { "Midnight", Midnight.DialDef }, { "OldBlue", OldBlue.ClawDef }, { "LastExpress", LastExpress.LampDef }, { "OldLight", OldLight.LensDef }, { "Knell", Knell.ClapperDef }, { "Showcase", Showcase.CastleDef }, { "OldSoak", OldSoak.TusksDef }, { "HighDiver", HighDiver.HornsDef }, { "LeadingLady", LeadingLady.FanDef }, { "PaintedMare", PaintedMare.HeadDef }, { "OrchardFather", OrchardFather.HeadDef }, { "Chaperone", Chaperone.HeadDef }, { "Mourner", Mourner.HeadDef }, { "Bishop", Bishop.HeadDef }, { "Glazier", Glazier.HeadDef }, { "Swallow", Swallow.HeadDef }, { "Unclaimed", Unclaimed.HeadDef }, { "Firmament", Firmament.HeadDef }, { "OldBogey", OldBogey.HeadDef }, { "ReturnToSender", ReturnToSender.HeadDef }
        };

        // every leviathan's trophy, for the hall of the deep (BarHallOfTheDeep.cs, bar 427)
        public static IEnumerable<string> AllTrophies { get { return trophyOf.Values; } }

        // one leviathan's trophy, by its key; null if it has none (the empty hook, BarHallOfTheDeep.cs, bar 428)
        public static string TrophyOf(string key)
        {
            string t;
            return key != null && trophyOf.TryGetValue(key, out t) ? t : null;
        }

        // how many years it has been, today, since it was first slain; 0 if today is not the day
        public static int YearsToday(PitLeviathanRecord r, int now)
        {
            if (r == null || r.firstSlainTick < 0) return 0;
            int since = now - r.firstSlainTick;
            if (since < GenDate.TicksPerYear) return 0;
            return since % GenDate.TicksPerYear < GenDate.TicksPerDay ? since / GenDate.TicksPerYear : 0;
        }

        public static float Review(Building_SushiBar bar, Pawn diner, ThingDef dish, float stars, ref string why)
        {
            if (bar == null || !bar.Spawned) return stars;
            PitLeviathan l = PitLeviathanDishes.Of(dish);
            if (l == null) return stars;
            string trophy;
            if (!trophyOf.TryGetValue(l.Key, out trophy) || bar.InReach(trophy) == null) return stars;
            PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
            int now = Find.TickManager.TicksGame;
            int years = YearsToday(r, now);
            if (years <= 0) return stars;
            stars += AnnivStars;
            why += years == 1 ? ", on the night a year to the day since " + l.Name + " was slain, with its trophy on the wall" : ", on the night " + years + " years to the day since " + l.Name + " was slain, with its trophy on the wall";
            PitLeviathans g = PitLeviathans.Get;
            if (g == null) return stars;
            if (g.barServed == null) g.barServed = new List<string>();
            string k = "Anniv:" + bar.thingIDNumber + ":" + l.Key + ":" + years;
            if (!g.barServed.Contains(k))
            {
                g.barServed.Add(k);
                bar.reputation = Mathf.Min(100f, bar.reputation + AnnivFame);
                Messages.Message("It is " + (years == 1 ? "a year" : years + " years") + " to the day since " + l.Name + " was slain, and " + bar.LabelCap + " is keeping the night: its trophy has been taken down and polished and put back, the dishes of it are on the board, and the story is being told again at every table" + (r != null && !r.slayerName.NullOrEmpty() ? ", with " + r.slayerName + "'s name in it" : "") + ". The bar's name has risen.", new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
            }
            if (diner != null && r != null && r.slayerId > 0 && diner.thingIDNumber == r.slayerId)
            {
                string sk = k + ":Stood";
                if (!g.barServed.Contains(sk))
                {
                    g.barServed.Add(sk);
                    stars += StoodStars;
                    why += ", and everyone in the place stood " + diner.LabelShort + " a drink for it";
                    if (diner.needs != null && diner.needs.joy != null) diner.needs.joy.CurLevel = Mathf.Min(1f, diner.needs.joy.CurLevel + StoodJoy);
                    ThoughtDef t = DefDatabase<ThoughtDef>.GetNamedSilentFail(StoodThought);
                    if (t != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(t);
                    Messages.Message(diner.LabelShort + ", who slew " + l.Name + ", came into " + bar.LabelCap + " on the night of it, and every diner in the place stood up and stood them a drink. There were a great many drinks.", new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            return stars;
        }
    }
}
