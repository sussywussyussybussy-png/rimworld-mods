// THE JAR RUNS DRY (14 Dec, backlog 378). A child at a bar that keeps the red cup's jar (BarRedCupJar.cs, backlog 368),
// in winter, when the jar is empty and there is no berry syrup in reach either, is not sent away with nothing: with
// ice and a few raw berries in reach the host gives them a cup of ice with a single berry on top. It is sold at the
// ice's own price and is worth BerryStars, where the red cup is worth half a star. The child remembers the berry, and
// the bar remembers the child (berryOwed). In spring, the first cup of syrup that child is given, from the shelf or
// from the jar, is poured for them before anyone and on the house: OwedStars more, and the review says why.
// Kept per bar: berryOwed (children's ids, saved "osBerryOwed"), berryCups ("osBerryCups"). Called from the bar's
// shaved ice and its pane (SushiBar.cs). Not tested in the game. C# 5.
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
        public const string BerryName = "RawBerries";
        public const float BerryStars = 0.25f, OwedStars = 0.25f;
        public List<int> berryOwed = new List<int>();
        public int berryCups;

        void JarRunsDryExpose()
        {
            Scribe_Collections.Look(ref berryOwed, "osBerryOwed", LookMode.Value);
            Scribe_Values.Look(ref berryCups, "osBerryCups", 0);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && berryOwed == null) berryOwed = new List<int>();
        }

        // In winter, a child, the red cup's jar kept here but empty, no syrup on the shelf: is there ice and a berry?
        bool BerryCupFor(Pawn diner, int season)
        {
            if (diner == null || season != 3 || diner.DevelopmentalStage != DevelopmentalStage.Child) return false;
            if (!RedJarKept || redJar > 0 || InReach(SyrupName) != null) return false;
            return InReach(IceName) != null && InReach(BerryName) != null;
        }

        string BerryCup(Pawn diner, ref float price, ref float stars)
        {
            Thing ice = InReach(IceName), berry = InReach(BerryName);
            if (ice == null || berry == null) return "";
            price += ice.MarketValue * (1.1f + 0.9f * reputation / 100f);
            UseNote(ice);
            Thing oneIce = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
            if (!oneIce.Destroyed) oneIce.Destroy(DestroyMode.Vanish);
            Thing oneBerry = berry.stackCount > 1 ? berry.SplitOff(1) : berry;
            if (!oneBerry.Destroyed) oneBerry.Destroy(DestroyMode.Vanish);
            berryCups++;
            stars = Mathf.Min(5f, stars + BerryStars);
            if (berryOwed == null) berryOwed = new List<int>();
            if (!berryOwed.Contains(diner.thingIDNumber)) berryOwed.Add(diner.thingIDNumber);
            MoteMaker.ThrowText(DrawPos, Map, "*one berry, on the ice*", new Color(0.9f, 0.3f, 0.45f), 3.5f);
            if (berryCups == 1)
                Messages.Message("The red cup's jar at " + Label + " is empty and there is no syrup anywhere this winter, so when " + diner.LabelShort + " asked for it the host gave them a cup of ice with a single berry on top instead. The child held it like a jewel. The host says the first of the spring's syrup is theirs.",
                    new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", and a cup of ice with a single berry on top, because the red cup's jar was empty";
        }

        // In spring: is this child owed the first of the syrup?
        bool OwedSpring(Pawn diner, int season)
        {
            return diner != null && season == 0 && berryOwed != null && berryOwed.Contains(diner.thingIDNumber);
        }

        string PaidOwed(Pawn diner, ref float stars)
        {
            berryOwed.Remove(diner.thingIDNumber);
            stars = Mathf.Min(5f, stars + OwedStars);
            return ", the first of the spring's syrup, poured for them before anyone and on the house, for the berry they were given in the winter";
        }

        void JarRunsDryPane(StringBuilder sb)
        {
            if (berryCups == 0 && (berryOwed == null || berryOwed.Count == 0)) return;
            sb.AppendLine("Winter cups with a single berry: " + berryCups + (berryOwed != null && berryOwed.Count > 0 ? "; " + berryOwed.Count + (berryOwed.Count == 1 ? " child is" : " children are") + " owed the first of the spring's syrup." : "."));
        }
    }
}
