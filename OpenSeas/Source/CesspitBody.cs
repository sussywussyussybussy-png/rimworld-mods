// THE CESSPIT AND THE BODY: air, and pressure.
//
// Air. Under the crystal water nobody breathes (unless they can breathe water: the AC_WaterBreathing stat full;
// part of it, from a rebreather or a diving suit of Ocean Overhaul or Ocean Floor, makes the air last longer). A diver on a layer holds their
// breath: the "holding breath" hediff fills from nothing to full over their air, about four hours for anyone
// (10000 ticks) plus what their gear carries (PitGear.air), used faster the deeper they are (a sixth faster for
// every point of pressure past the first). Full, they start drowning: "drowning" grows to death in about an hour
// and a half unless they get up out of the cesspit, and goes off in a few hours once they breathe again. Breath
// comes back at once on the surface.
//
// Pressure. Each layer has a pressure (CesspitLayers.Pressure). What a diver can stand is 1 (the first layer), plus
// half for the Tough, plus what their gear gives (PitGear.pressure), plus Ocean Overhaul's depth rating. Past that, "crushing pressure" grows, faster
// the further past, and kills at full; it eases over a day or two once the diver is up.
//
// Temperature. Each layer's water has its own temperature (CesspitLayers.Temperature: from 48°C at the brine vents
// to freezing in the pressing dark and the unbottom). In the water, soaked clothes keep out only half what they do
// in air, and the water takes heat away four degrees sooner than air would (and scalds two degrees sooner); pit
// gear's warm and cool count in full. Past that, "pit chill" or "scalding water" grows with every degree, kills at
// full, and passes in most of a day once the diver is out.
//
// With the minute's wait at every layer on the way up, the deeper the party goes the more of its air it needs
// for the way back. CesspitBody.Status gives the numbers for the buttons and the hole.
//
// PitGear is a mod extension for apparel; the pit suits (next round) carry it.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public class PitGear : DefModExtension
    {
        public float pressure;          // added to what the wearer can stand
        public int air;                 // ticks of air carried
        public float warm, cool;        // degrees of shelter from the layers' cold and heat (CesspitBody, the temperature round)
    }

    public class Hediff_PitBreath : HediffWithComps
    {
        // out of the layers (however they got out), it goes
        public override void PostTick()
        {
            base.PostTick();
            if (pawn == null || !pawn.IsHashIntervalTick(250)) return;
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer == null || pawn.MapHeld != d.layer) Severity = 0f;
        }

        // The share left, and how long that is at this depth with what they wear (the user, 11 Dec: a percentage alone
        // never showed that a tank or a helmet makes the air last longer).
        public override string LabelInBrackets
        {
            get
            {
                string pct = Mathf.RoundToInt((1f - Severity) * 100f) + "% air";
                try
                {
                    CesspitDive d = CesspitDive.Get;
                    if (d == null || d.layer == null || pawn == null || pawn.MapHeld != d.layer) return pct;
                    int left = CesspitBody.AirLeft(pawn, d.depth);
                    if (left == int.MaxValue) return pct;
                    return pct + ", " + CesspitBody.Time(left) + " left";
                }
                catch { return pct; }
            }
        }
    }

    public class Hediff_PitCrush : HediffWithComps
    {
        public override string LabelInBrackets
        {
            get
            {
                CesspitDive d = CesspitDive.Get;
                if (d == null || pawn == null || d.layer == null || pawn.Map != d.layer) return base.LabelInBrackets;
                return "pressure " + CesspitLayers.Pressure(d.depth).ToString("0.#") + ", stands " + CesspitBody.Rating(pawn).ToString("0.#");
            }
        }
    }

    // The chill, scald and crush ease only once the diver is out of the layers. While they are down, the fading fought
    // the slow build of mild water (0.0015 a degree a step against 0.006 a step of fading), so the hediff fell to nothing
    // and came back every few seconds.
    public class HediffComp_PitEase : HediffComp_SeverityPerDay
    {
        public override float SeverityChangePerDay()
        {
            Pawn p = Pawn;
            if (p != null && p.Spawned && CesspitLayers.DepthOf(p.Map) >= 1) return 0f;
            return base.SeverityChangePerDay();
        }
    }

    public static class CesspitBody
    {
        public const int BaseAir = 10000;
        public const int Step = 250;            // how often (ticks) it is all worked out
        public const float DrownPerStep = 0.085f, CrushPerStep = 0.012f, TempPerStep = 0.0015f;
        public const float WaterDraws = 4f, WaterScalds = 2f;      // degrees: water takes heat out (and puts it in) faster than air

        static HediffDef breathDef, drownDef, crushDef, chillDef, scaldDef;
        static void Defs()
        {
            if (breathDef == null) breathDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitBreath");
            if (drownDef == null) drownDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitDrowning");
            if (crushDef == null) crushDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitCrush");
            if (chillDef == null) chillDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitChill");
            if (scaldDef == null) scaldDef = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitScald");
        }

        // What the pawn wears, and what is on them (a charm, a meal), that carries PitGear.
        public static IEnumerable<PitGear> Gear(Pawn p)
        {
            if (p.apparel != null)
            {
                List<Apparel> worn = p.apparel.WornApparel;
                for (int i = 0; i < worn.Count; i++)
                {
                    PitGear g = worn[i].def.GetModExtension<PitGear>();
                    if (g != null) yield return g;
                }
            }
            if (p.health != null)
            {
                List<Hediff> hs = p.health.hediffSet.hediffs;
                for (int i = 0; i < hs.Count; i++)
                {
                    PitGear g = hs[i].def.GetModExtension<PitGear>();
                    if (g != null) yield return g;
                }
            }
        }

        // What their gear adds, for the inspect line of gear and for the bench's descriptions.
        public static string GearLine(PitGear g)
        {
            var parts = new List<string>();
            if (g.pressure != 0f) parts.Add("pressure +" + g.pressure.ToString("0.#"));
            if (g.air != 0) parts.Add("air +" + Time(g.air));
            if (g.warm != 0f) parts.Add("warmth +" + g.warm.ToString("0") + "°");
            if (g.cool != 0f) parts.Add("cooling +" + g.cool.ToString("0") + "°");
            return string.Join(", ", parts.ToArray());
        }

        // WATER BREATHING, shared by Ocean Overhaul and Ocean Floor (through OceanBridge): the AC_WaterBreathing stat,
        // 0 to 1, from genes, races, hediffs and diving gear (rebreathers about 0.6, diving suits 0.9, hard suits 0.95).
        // Full (or Ocean Overhaul's own reckoning full) breathes down here freely; anything less makes the air last
        // longer: 1 / (1 - breathing), at most twelve times as long.
        static StatDef wbStat, depthStat;
        static bool statsLooked;
        static void Stats()
        {
            if (statsLooked) return;
            statsLooked = true;
            wbStat = DefDatabase<StatDef>.GetNamedSilentFail("AC_WaterBreathing");
            depthStat = DefDatabase<StatDef>.GetNamedSilentFail("AC_DepthRating");
        }

        public static float WaterBreathing(Pawn p)
        {
            float wb = 0f;
            try
            {
                Stats();
                if (wbStat != null) wb = p.GetStatValue(wbStat, true, 250);
            }
            catch { }
            if (wb < 0.999f && Diving.BreathesWater(p)) wb = 1f;
            return Mathf.Clamp01(wb);
        }

        // Ocean Overhaul's depth rating (0 to 3, from its dive and hard suits) adds to the pressure a diver stands.
        public static float DepthRating(Pawn p)
        {
            try
            {
                Stats();
                return depthStat == null ? 0f : Mathf.Max(0f, p.GetStatValue(depthStat, true, 250));
            }
            catch { return 0f; }
        }

        public static bool Breathes(Pawn p)
        {
            if (p == null || p.RaceProps == null) return true;
            if (!p.RaceProps.IsFlesh) return true;                  // mechanoids and the like
            if (FishKinds.OfRace(p.def) != null) return true;       // fish
            return WaterBreathing(p) >= 0.999f;
        }

        static TraitDef tough;
        public static float Rating(Pawn p)
        {
            float r = 1f;
            try
            {
                if (tough == null) tough = DefDatabase<TraitDef>.GetNamedSilentFail("Tough");
                if (tough != null && p.story != null && p.story.traits != null && p.story.traits.HasTrait(tough)) r += 0.5f;
            }
            catch { }
            foreach (PitGear g in Gear(p)) r += g.pressure;
            try { r += PitRefit.Bonus(p); } catch { }        // refitted at the pit gear bench (round 1237)
            r += DepthRating(p);
            return r;
        }

        public static int Air(Pawn p)
        {
            int a = BaseAir;
            foreach (PitGear g in Gear(p)) a += g.air;
            float wb = WaterBreathing(p);
            if (wb > 0f) a = Mathf.RoundToInt(a / Mathf.Max(1f - wb, 1f / 12f));
            return a;
        }

        // TEMPERATURE. The range a diver is comfortable in, in the water: clothes soaked through keep out half what they
        // would in air (the race's own range, and half of what the clothes add), and pit gear's warm and cool count
        // whole. Water takes heat away four degrees faster than air (and scalds two degrees sooner).
        public static float WetMin(Pawn p)
        {
            float bare = p.def.GetStatValueAbstract(StatDefOf.ComfyTemperatureMin);
            float worn = p.GetStatValue(StatDefOf.ComfyTemperatureMin);
            float warm = 0f;
            foreach (PitGear g in Gear(p)) warm += g.warm;
            if (CarriesSunsucker(p)) warm += SunsuckerWarmth;
            if (CompPitHeatedStone.Carries(p)) warm += CompPitHeatedStone.Warmth;        // a heated stone in the pack (round 1212)
            return bare + Mathf.Min(0f, worn - bare) * 0.5f - warm;
        }

        // THE SUNSUCKER'S WARM BELLY (round 1120b): a sunsucker carried down (in hand or in the pack) is still warm with the
        // surface's sun, and keeps a diver a few degrees warmer in the cold layers. One is enough; more do not add.
        public const string Sunsucker = "Fish_Pit_Sunsucker";
        public const float SunsuckerWarmth = 4f;
        public static bool CarriesSunsucker(Pawn p)
        {
            if (p == null) return false;
            if (p.carryTracker != null && p.carryTracker.CarriedThing != null && p.carryTracker.CarriedThing.def.defName == Sunsucker) return true;
            if (p.inventory == null) return false;
            ThingOwner inv = p.inventory.innerContainer;
            for (int i = 0; i < inv.Count; i++) if (inv[i].def.defName == Sunsucker) return true;
            return false;
        }

        public static float WetMax(Pawn p)
        {
            float bare = p.def.GetStatValueAbstract(StatDefOf.ComfyTemperatureMax);
            float worn = p.GetStatValue(StatDefOf.ComfyTemperatureMax);
            float cool = 0f;
            foreach (PitGear g in Gear(p)) cool += g.cool;
            return bare + Mathf.Max(0f, worn - bare) * 0.5f + cool;
        }

        // Degrees past what they can stand in this water: below zero when they are fine; cold is negative
        // from the other side (returns the larger of the two, signed: minus for cold, plus for heat).
        public static float Exposure(Pawn p, float water)
        {
            float cold = WetMin(p) - water + WaterDraws;
            float heat = water - WetMax(p) + WaterScalds;
            if (cold > 0f) return -cold;
            if (heat > 0f) return heat;
            return 0f;
        }

        public static float AirUse(int depth)
        {
            return 1f + Mathf.Max(0f, CesspitLayers.Pressure(depth) - 1f) / 6f;
        }

        // Air left, in ticks, at this depth's rate (int.MaxValue for one who breathes water).
        public static int AirLeft(Pawn p, int depth)
        {
            if (Breathes(p)) return int.MaxValue;
            Defs();
            Hediff h = breathDef == null ? null : p.health.hediffSet.GetFirstHediffOfDef(breathDef);
            float used = h == null ? 0f : h.Severity;
            return Mathf.RoundToInt((1f - used) * Air(p) / (AirUse(depth) * Buoyed(p) * PitSuitWear.Leak(p)));
        }

        // BELL KELP FLOATS (round 1122): a diver carrying ten or more bell kelp (in hand and pack together) is held up by
        // the golden floats, swims with less effort and uses a tenth less air.
        public const string BellKelp = "OS_PitHarvest_BellKelp";
        public const int FloatsNeeded = 10;
        public static float Buoyed(Pawn p) { return CountOf(p, BellKelp) >= FloatsNeeded ? 0.9f : 1f; }

        public static int CountOf(Pawn p, string defName)
        {
            if (p == null) return 0;
            int n = 0;
            if (p.carryTracker != null && p.carryTracker.CarriedThing != null && p.carryTracker.CarriedThing.def.defName == defName) n += p.carryTracker.CarriedThing.stackCount;
            if (p.inventory != null)
            {
                ThingOwner inv = p.inventory.innerContainer;
                for (int i = 0; i < inv.Count; i++) if (inv[i].def.defName == defName) n += inv[i].stackCount;
            }
            return n;
        }

        public static string Time(int ticks)
        {
            if (ticks == int.MaxValue) return "breathes water";
            if (ticks <= 0) return "none";
            float hours = ticks / 2500f;
            return hours >= 1f ? hours.ToString("0.#") + " h" : Mathf.CeilToInt(ticks / 60f) + "s";
        }

        // One line about a diver, for buttons and letters.
        public static string Status(Pawn p, int depth)
        {
            float pr = CesspitLayers.Pressure(depth), r = Rating(p);
            float t = CesspitLayers.Temperature(depth), x = Exposure(p, t);
            return p.LabelShort + ": air " + Time(AirLeft(p, depth)) + ", stands pressure " + r.ToString("0.#") + (pr > r ? " (crushing here: " + pr.ToString("0.#") + ")" : "")
                + (x < 0f ? ", chilled by " + t.ToString("0") + "°C water (" + (-x).ToString("0") + "° too cold)" : x > 0f ? ", scalded by " + t.ToString("0") + "°C water (" + x.ToString("0") + "° too hot)" : "")
                + (CarriesSunsucker(p) ? ", warmed by a sunsucker" : "")
                + (CompPitHeatedStone.Carries(p) ? ", warmed by a heated stone" : "")
                + (Buoyed(p) < 1f ? ", buoyed by bell kelp" : "")
                + (PitSuitWear.IsCracked(p) ? ", suit cracked and leaking" : "");
        }

        // Every Step ticks, for everyone of the colony on the layer.
        public static void Tick(Map layer, int depth)
        {
            if (layer == null) return;
            Defs();
            if (breathDef == null || drownDef == null || crushDef == null) return;
            float use = AirUse(depth), pressure = CesspitLayers.Pressure(depth);
            List<Pawn> pawns = new List<Pawn>(layer.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < pawns.Count; i++)
            {
                Pawn p = pawns[i];
                if (p == null || p.Dead || p.Faction != Faction.OfPlayer || p.health == null || Mover.IsVehicle(p)) continue;      // a vehicle does not breathe; its crew are inside
                try { One(p, use, pressure); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the cesspit, air and pressure: " + e, 81223949); }
            }
        }

        static void One(Pawn p, float use, float pressure)
        {
            if (!Breathes(p) && PitLandmarks.IsAir(p))
            {
                // an air pocket (PitLandmarks): breathing again, the air comes back and drowning eases
                Hediff b = p.health.hediffSet.GetFirstHediffOfDef(breathDef);
                if (b != null) { b.Severity -= 0.08f; if (b.Severity <= 0.001f) p.health.RemoveHediff(b); }
                Hediff dr = p.health.hediffSet.GetFirstHediffOfDef(drownDef);
                if (dr != null) { dr.Severity -= DrownPerStep * 2f; if (dr.Severity <= 0.001f) p.health.RemoveHediff(dr); }
            }
            else if (!Breathes(p))
            {
                Hediff b = p.health.hediffSet.GetFirstHediffOfDef(breathDef);
                if (b == null) { b = HediffMaker.MakeHediff(breathDef, p); b.Severity = 0.001f; p.health.AddHediff(b); }
                float before = b.Severity;
                b.Severity = Mathf.Min(1f, b.Severity + Step * use * Buoyed(p) * PitSuitWear.Leak(p) / Air(p));      // a cracked suit leaks (round 1210)
                if (before < 0.6f && b.Severity >= 0.6f && p.IsColonist)
                    Messages.Message(p.LabelShort + " is running short of air (" + Time(AirLeft(p, CesspitDive.Get.depth)) + " left).", p, MessageTypeDefOf.NegativeEvent, false);
                if (b.Severity >= 1f)
                {
                    Hediff dr = p.health.hediffSet.GetFirstHediffOfDef(drownDef);
                    if (dr == null)
                    {
                        dr = HediffMaker.MakeHediff(drownDef, p);
                        dr.Severity = DrownPerStep;
                        p.health.AddHediff(dr);
                        if (p.IsColonist) Messages.Message(p.LabelShort + " is out of air and drowning. Get them up!", p, MessageTypeDefOf.ThreatBig, false);
                    }
                    else dr.Severity += DrownPerStep;
                }
            }
            Temp(p);
            float excess = pressure - Rating(p);
            if (excess > 0f)
            {
                Hediff c = p.health.hediffSet.GetFirstHediffOfDef(crushDef);
                if (c == null)
                {
                    c = HediffMaker.MakeHediff(crushDef, p);
                    c.Severity = CrushPerStep * excess;
                    p.health.AddHediff(c);
                    if (p.IsColonist) Messages.Message("The water presses on " + p.LabelShort + ": this layer is past what they can stand (" + pressure.ToString("0.#") + " against " + Rating(p).ToString("0.#") + ").", p, MessageTypeDefOf.NegativeEvent, false);
                }
                else c.Severity += CrushPerStep * excess;
            }
        }

        static void Temp(Pawn p)
        {
            if (chillDef == null || scaldDef == null || !p.RaceProps.IsFlesh || FishKinds.OfRace(p.def) != null) return;
            float x = Exposure(p, p.AmbientTemperature);
            if (x == 0f) return;
            HediffDef def = x < 0f ? chillDef : scaldDef;
            Hediff h = p.health.hediffSet.GetFirstHediffOfDef(def);
            float add = TempPerStep * Mathf.Abs(x);
            if (h == null)
            {
                h = HediffMaker.MakeHediff(def, p);
                h.Severity = add;
                p.health.AddHediff(h);
                if (p.IsColonist) Messages.Message(x < 0f ? "The cold of the water is getting into " + p.LabelShort + "." : "The hot water is scalding " + p.LabelShort + ".", p, MessageTypeDefOf.NegativeEvent, false);
            }
            else h.Severity += add;
        }

        // A breath caught on a layer (the upside-down sea's falling bubbles, PitUnderside, round 597): some of the air
        // used comes back. False if they had none to get back (or breathe water).
        public static bool Gulp(Pawn p, float amount)
        {
            Defs();
            if (p == null || p.health == null || breathDef == null || Breathes(p)) return false;
            Hediff b = p.health.hediffSet.GetFirstHediffOfDef(breathDef);
            if (b == null || b.Severity < amount * 0.5f) return false;
            b.Severity -= amount;
            if (b.Severity <= 0.001f) p.health.RemoveHediff(b);
            return true;
        }

        // Out of the cesspit's layers: breath comes back at once.
        public static void Breathe(Pawn p)
        {
            Defs();
            if (p == null || p.health == null || breathDef == null) return;
            Hediff b = p.health.hediffSet.GetFirstHediffOfDef(breathDef);
            if (b != null) p.health.RemoveHediff(b);
        }
    }
}

namespace OpenSeas
{
    // THE PRESSURE CHARM: used, it gives its user the "charmed against pressure" hediff for a day, whose PitGear
    // counts as gear (CesspitBody.Gear).
    public class CompUseEffect_PitCharm : CompUseEffect
    {
        public override void DoEffect(Pawn usedBy)
        {
            base.DoEffect(usedBy);
            HediffDef def = DefDatabase<HediffDef>.GetNamedSilentFail("OS_PitCharmed");
            if (usedBy == null || usedBy.health == null || def == null) return;
            Hediff h = usedBy.health.hediffSet.GetFirstHediffOfDef(def);
            if (h != null) usedBy.health.RemoveHediff(h);
            usedBy.health.AddHediff(def);
            Messages.Message(usedBy.LabelShort + " is charmed against the pressure for a day.", usedBy, MessageTypeDefOf.PositiveEvent, false);
        }
    }

    // A line on every piece of pit gear: what it is worth below.
    [StaticConstructorOnStartup]
    public static class PitGearInfo
    {
        static PitGearInfo()
        {
            try { AddDescriptions(); }
            catch (Exception e) { Log.Warning("[Open Seas] describing the pit gear: " + e.Message); }
        }

        public static void AddDescriptions()
        {
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                PitGear g = d.GetModExtension<PitGear>();
                if (g == null || d.description == null || d.description.Contains("In the cesspit:")) continue;
                d.description += "\n\nIn the cesspit: " + CesspitBody.GearLine(g) + ".";
            }
        }
    }
}
