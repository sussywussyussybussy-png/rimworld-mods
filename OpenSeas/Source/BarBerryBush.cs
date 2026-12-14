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
            stars = Mathf.Min(5f, stars + BushStars);
            Plant b = Bush();
            if (b != null) MoteMaker.ThrowText(b.DrawPos, Map, "*picked*", new Color(0.9f, 0.3f, 0.45f), 3f);
            if (bushCups == 1)
                Messages.Message("The berry bush by the door of " + Label + " is bearing, and " + diner.LabelShort + " went out and picked a berry off it for the top of their ice, and was given the cup for nothing, the way the host says it will always be for anyone who picks their own.",
                    new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", with a berry on top that the child went out and picked off the bush by the door themselves, so the cup was free";
        }

        void BerryBushPane(StringBuilder sb)
        {
            Plant b = Spawned ? Bush() : null;
            if (b == null && cuttingDue < 0 && bushCups == 0) return;
            string line = cuttingDue >= 0 ? "A berry bush cutting is promised by " + (cuttingFrom ?? "someone") + "'s people."
                : b != null ? "The berry bush by the door: " + (b.HarvestableNow ? "bearing; children pick their own berry and the cup is free." : "growing (" + b.Growth.ToStringPercent() + ").")
                : "The berry bush by the door is gone.";
            sb.AppendLine(line + (bushCups > 0 ? " Cups with a berry picked off it: " + bushCups + "." : ""));
        }
    }
}
