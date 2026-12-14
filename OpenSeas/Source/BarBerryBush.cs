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
//
// THE CHILDREN'S HARVEST (14 Dec, backlog 387). Every child who picks a berry off the bush is remembered by name
// (bushPickers, "osBushPickers", the first PickerNames of them). One autumn day a year (HarvestFrom to HarvestTo
// o'clock), if the bush is bearing and children have picked from it, they are let pick the whole bush: it is picked
// bare (back to the growth a picked bush starts from) and the host boils the berries down into the children's jar,
// with their names on the label: HarvestMin to HarvestMax cups (half the bush's yield and two). Any diner the ice would
// not otherwise go out to gets a cup from it, red with berry, while it lasts: a child for nothing (HarvestStars better),
// a grown one at the price of a syrup cup, who is told whose berries they were and tips HarvestTip and gives
// HarvestStars better. Kept per bar: harvestYear ("osHarvestYear"), harvestJar ("osHarvestJar"), harvestNames
// ("osHarvestNames"), harvestCups ("osHarvestCups"). ErrorOnce 81241486 (the harvest), 81241487 (the cup).
//
// THE NAMES ON THE BUSH (14 Dec, backlog 390). A child who picked from the bush and comes back grown, if the bush
// still stands, asks to be shown it and ties a ribbon on it with their name (bushRibbons, "osBushRibbons"; a
// message, RibbonStars better). From then on, every autumn the children's harvest keeps a cup of the jar back for each
// name on a ribbon (ribbonKept, "osRibbonKept"), and the next time that grown picker comes it is poured for them over
// shaved ice, ahead of any other syrup: RibbonStars better, and they tip RibbonSilver on top of the bill. ErrorOnce
// 81241500.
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
        public const int HarvestFrom = 9, HarvestTo = 16, HarvestMin = 4, HarvestMax = 12, PickerNames = 6;
        public const float HarvestStars = 0.25f, HarvestTip = 0.2f, RibbonStars = 0.5f;
        public const int RibbonSilver = 10;
        public List<string> bushRibbons = new List<string>(), ribbonKept = new List<string>();
        int ribbonSilver;          // carried down to the bill (not saved)
        public int harvestYear = -1, harvestJar, harvestCups;
        public string harvestNames;
        public List<string> bushPickers = new List<string>();
        float harvestTip;          // carried down to the tip (not saved)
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
            Scribe_Values.Look(ref harvestYear, "osHarvestYear", -1);
            Scribe_Values.Look(ref harvestJar, "osHarvestJar", 0);
            Scribe_Values.Look(ref harvestNames, "osHarvestNames");
            Scribe_Values.Look(ref harvestCups, "osHarvestCups", 0);
            Scribe_Collections.Look(ref bushPickers, "osBushPickers", LookMode.Value);
            if (bushPickers == null) bushPickers = new List<string>();
            Scribe_Collections.Look(ref bushRibbons, "osBushRibbons", LookMode.Value);
            Scribe_Collections.Look(ref ribbonKept, "osRibbonKept", LookMode.Value);
            if (bushRibbons == null) bushRibbons = new List<string>();
            if (ribbonKept == null) ribbonKept = new List<string>();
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
            try { ChildrenHarvest(); }      // THE CHILDREN'S HARVEST (backlog 387)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the children's harvest: " + e, 81241486); }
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
            if (bushPickers == null) bushPickers = new List<string>();
            if (bushPickers.Count < PickerNames && !bushPickers.Contains(diner.LabelShort)) bushPickers.Add(diner.LabelShort);
            stars = Mathf.Min(5f, stars + BushStars);
            Plant b = Bush();
            if (b != null) MoteMaker.ThrowText(b.DrawPos, Map, "*picked*", new Color(0.9f, 0.3f, 0.45f), 3f);
            if (bushCups == 1)
                Messages.Message("The berry bush by the door of " + Label + " is bearing, and " + diner.LabelShort + " went out and picked a berry off it for the top of their ice, and was given the cup for nothing, the way the host says it will always be for anyone who picks their own.",
                    new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", with a berry on top that the child went out and picked off the bush by the door themselves, so the cup was free";
        }

        // One autumn day the children who picked from the bush pick the whole of it, and the berries go into their jar.
        void ChildrenHarvest()
        {
            if (!Spawned || bushPickers == null || bushPickers.Count == 0 || BarProgress.SeasonIndex(Map) != 2) return;
            int year = GenLocalDate.Year(Map), hour = GenLocalDate.HourOfDay(Map);
            if (harvestYear == year || hour < HarvestFrom || hour > HarvestTo) return;
            Plant b = Bush();
            if (b == null || !b.HarvestableNow) return;
            harvestYear = year;
            int yield = b.YieldNow();
            b.Growth = b.def.plant != null ? b.def.plant.harvestAfterGrowth : 0.3f;
            b.DirtyMapMesh(Map);
            harvestJar = Mathf.Clamp(yield / 2 + 2, HarvestMin, HarvestMax);
            harvestNames = NameList(bushPickers);
            string kept = "";
            if (bushRibbons != null && bushRibbons.Count > 0)      // THE NAMES ON THE BUSH (backlog 390): a cup kept back for every ribbon
            {
                for (int i = 0; i < bushRibbons.Count; i++)
                    if (!ribbonKept.Contains(bushRibbons[i])) ribbonKept.Add(bushRibbons[i]);
                kept = " A cup is kept back on the shelf, too, for each name on a ribbon: " + NameList(bushRibbons) + ".";
            }
            MoteMaker.ThrowText(b.DrawPos, Map, "*picked bare*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            Messages.Message("The berry bush by the door of " + Label + " has given its harvest, and the children who picked their berries off it all summer, " + harvestNames + ", were let pick the whole bush today, and did, and ate a good few. The host has boiled the rest down into a jar of syrup with their names on the label: " + harvestJar + " cups, the children's own, free to any child." + kept,
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
        }

        static string NameList(List<string> names)
        {
            if (names.Count == 1) return names[0];
            return string.Join(", ", names.GetRange(0, names.Count - 1).ToArray()) + " and " + names[names.Count - 1];
        }

        // Whether the children's jar goes out with this diner's ice (only when no other cup would).
        bool HarvestJarFor(Pawn diner)
        {
            return diner != null && harvestJar > 0 && InReach(IceName) != null;
        }

        string HarvestCup(Pawn diner, ref float stars)
        {
            harvestJar--;
            harvestCups++;
            stars = Mathf.Min(5f, stars + HarvestStars);
            string names = harvestNames ?? "the children";
            if (diner.DevelopmentalStage == DevelopmentalStage.Child)
                return " from the children's jar, with " + names + " on the label, and free, the way it is to any child";
            harvestTip = HarvestTip;
            return " from a jar with " + names + " on the label, and when they asked, they were told those were the children who picked the berries, and they tipped for it";
        }

        // A child who picked from the bush, come back grown: if it still stands, they tie a ribbon on it with their name.
        string RibbonTied(Pawn diner, ref float stars)
        {
            if (diner == null || diner.DevelopmentalStage != DevelopmentalStage.Adult || bushPickers == null || harvestYear < 0) return "";
            string name = diner.LabelShort;
            if (!bushPickers.Contains(name) || bushRibbons.Contains(name)) return "";
            Plant b = Bush();
            if (b == null) return "";
            bushRibbons.Add(name);
            stars = Mathf.Min(5f, stars + RibbonStars);
            MoteMaker.ThrowText(b.DrawPos, Map, "*a ribbon*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            Messages.Message(name + " picked berries off the bush by the door of " + Label + " as a child, and was one of the names on the children's jar. They have come back grown, and asked to be shown the bush, and it still stands; they tied a ribbon on it with their name. " +
                (bushRibbons.Count == 1 ? "Every autumn from now on a cup of the jar will be kept back for them." : "That is " + bushRibbons.Count + " ribbons on it: " + NameList(bushRibbons) + ", and a cup kept back each autumn for every one."),
                new LookTargets(b), MessageTypeDefOf.PositiveEvent, false);
            return ", and afterwards they asked to be shown the berry bush by the door, which they picked from as a child, and tied a ribbon on it with their name";
        }

        // A grown picker with a ribbon on the bush, and a cup of the jar kept back for them.
        bool RibbonCupFor(Pawn diner)
        {
            return diner != null && diner.DevelopmentalStage == DevelopmentalStage.Adult && ribbonKept != null && ribbonKept.Contains(diner.LabelShort) && InReach(IceName) != null;
        }

        string RibbonCup(Pawn diner, ref float stars)
        {
            ribbonKept.Remove(diner.LabelShort);
            harvestCups++;
            stars = Mathf.Min(5f, stars + RibbonStars);
            ribbonSilver = RibbonSilver;
            return " from the cup kept back on the shelf for them, out of the children's jar, the way it is every autumn for each name on a ribbon on the bush, and they tipped " + RibbonSilver + " silver for it";
        }

        // Taken once, by the bill.
        int RibbonSilverOut()
        {
            int s = ribbonSilver;
            ribbonSilver = 0;
            return s;
        }

        void BerryBushPane(StringBuilder sb)
        {
            Plant b = Spawned ? Bush() : null;
            if (b == null && cuttingDue < 0 && bushCups == 0 && harvestCups == 0) return;
            string line = cuttingDue >= 0 ? "A berry bush cutting is promised by " + (cuttingFrom ?? "someone") + "'s people."
                : b != null ? "The berry bush by the door: " + (b.HarvestableNow ? "bearing; children pick their own berry and the cup is free." : "growing (" + b.Growth.ToStringPercent() + ").")
                : "The berry bush by the door is gone.";
            sb.AppendLine(line + (bushCups > 0 ? " Cups with a berry picked off it: " + bushCups + "." : ""));
            if (harvestJar > 0) sb.AppendLine("The children's jar (" + (harvestNames ?? "the children") + "): " + harvestJar + " cups left.");
            else if (harvestCups > 0) sb.AppendLine("Cups from the children's jar: " + harvestCups + ".");
            if (bushRibbons != null && bushRibbons.Count > 0)
                sb.AppendLine("Ribbons on the bush: " + NameList(bushRibbons) + "." + (ribbonKept != null && ribbonKept.Count > 0 ? " Cups kept back for " + NameList(ribbonKept) + "." : ""));
        }
    }
}
