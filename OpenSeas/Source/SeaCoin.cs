// PEARLS FOR SILVER (SeaCoin; StatPart_SeaCoin; OS_SeaGlass, OS_TideShell, OS_SeaPearl; SushiBar.PayInSea). Diners of
// an underwater people (UnderwaterGuests.IsSeaPeople) at a bar on the sea floor pay in what the sea has: a pearl for
// every sixty silver owed, a tide shell for every five of what is left, and sea glass for the rest, set down by
// the counter as silver would be and counted in the ledger the same. What they are worth depends on who is asked:
// to a trader of a sea people they are worth three times their face, to anybody else a quarter of it (a part on
// the market value, only while trading; the info card shows it then).
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class SeaCoin
    {
        public const string GlassName = "OS_SeaGlass", ShellName = "OS_TideShell", PearlName = "OS_SeaPearl";
        public const int PearlWorth = 60, ShellWorth = 5, GlassWorth = 1;

        public static bool Is(ThingDef d) { return d != null && (d.defName == GlassName || d.defName == ShellName || d.defName == PearlName); }

        // so much silver, in the sea's own coin
        public static List<Thing> Change(int silver)
        {
            var made = new List<Thing>();
            Add(made, PearlName, silver / PearlWorth); silver %= PearlWorth;
            Add(made, ShellName, silver / ShellWorth); silver %= ShellWorth;
            Add(made, GlassName, silver / GlassWorth);
            return made;
        }

        static void Add(List<Thing> made, string name, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(name);
            if (d == null || n <= 0) return;
            while (n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                made.Add(t);
            }
        }

        // the trader's view of the sea's coin, or 1 when nobody is trading
        public static float TradeFactor()
        {
            if (!TradeSession.Active || TradeSession.trader == null) return 1f;
            return UnderwaterGuests.IsSeaPeople(TradeSession.trader.Faction) ? 3f : 0.25f;
        }
    }

    [StaticConstructorOnStartup]
    public static class SeaCoinStartup
    {
        static SeaCoinStartup()
        {
            try
            {
                StatDef stat = StatDefOf.MarketValue;
                if (stat.parts == null) stat.parts = new List<StatPart>();
                for (int i = 0; i < stat.parts.Count; i++) if (stat.parts[i] is StatPart_SeaCoin) return;
                stat.parts.Add(new StatPart_SeaCoin { parentStat = stat });
            }
            catch (Exception e) { Log.Error("[Open Seas] pearls for silver: " + e); }
        }
    }

    public class StatPart_SeaCoin : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            ThingDef d = req.Def as ThingDef;
            if (!SeaCoin.Is(d)) return;
            val *= SeaCoin.TradeFactor();
        }

        public override string ExplanationPart(StatRequest req)
        {
            ThingDef d = req.Def as ThingDef;
            if (!SeaCoin.Is(d) || !TradeSession.Active) return null;
            float f = SeaCoin.TradeFactor();
            return f > 1f ? "The sea's own coin, to a sea people: x" + f.ToString("0.##") : "The sea's own coin, to land folk: x" + f.ToString("0.##");
        }
    }
}
