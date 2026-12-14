// THE GLOW CUP (14 Dec, backlog 377). The moon thorn on the moonlit hollow (PitPlacesH.cs, round 296) bears sloes that
// have drunk the hollow's light: taken from a thicket they come up as moon sloes (OS_PitMoonSloes, PitSalvage.cs), and
// ten of them boiled down make four jars of glow syrup (OS_BoilGlowSyrup, OS_PitGlowSyrup), which shines faintly blue in
// the jar. After dark (from GlowFrom to GlowTo), with glow syrup and ice both in reach and no other cup of ice going out,
// one diner in GlowCurious is curious enough to have a cup of shaved ice with it on, at three times the ice's price: a
// quarter star more, a blue glow on the counter, and the diner sees the bar's lanterns ringed with light until morning
// (OS_PitGlowCupDrunk, a memory). The pane says when it can go out and how many have.
// Kept per bar: glowCups (saved "osGlowCups"). Called from the bar's shaved ice and its pane (SushiBar.cs). Not tested
// in the game. C# 5.
using System;
using System.Text;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public const string GlowName = "OS_PitGlowSyrup", GlowMemory = "OS_PitGlowCupDrunk";
        public const int GlowFrom = 19, GlowTo = 5;
        public const float GlowCurious = 0.5f, GlowPrice = 3f, GlowStars = 0.25f;
        public int glowCups;

        void GlowCupExpose() { Scribe_Values.Look(ref glowCups, "osGlowCups", 0); }

        bool GlowHour()
        {
            int h = GenLocalDate.HourOfDay(Map);
            return h >= GlowFrom || h < GlowTo;
        }

        // A cup of shaved ice with the glow syrup on it, after dark, for the curious. Returns what the review says of it.
        string GlowCup(Pawn diner, ref float price, ref float stars) { return GlowCup(diner, ref price, ref stars, false); }

        // onHouse: the thorn-cutter's apprentice's own cup (BarThornCutter.cs): not left to curiosity, and not charged.
        string GlowCup(Pawn diner, ref float price, ref float stars, bool onHouse)
        {
            if (diner == null || !Spawned || !GlowHour() || (!onHouse && !Rand.Chance(GlowCurious))) return "";
            Thing glow = InReach(GlowName);
            if (glow == null) return "";
            Thing ice = InReach(IceName);
            if (ice == null) return "";
            if (!onHouse) price += ice.MarketValue * (1.1f + 0.9f * reputation / 100f) * GlowPrice;
            UseNote(ice);
            Thing oneIce = ice.stackCount > 1 ? ice.SplitOff(1) : ice;
            if (!oneIce.Destroyed) oneIce.Destroy(DestroyMode.Vanish);
            bool mended = false;
            try { mended = CutOnMended(); }      // THE STONE'S TWO HALVES (BarThornCutter.cs, backlog 404): tonight the cup spares its jar
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the stone's two halves: " + e, 81241603); }
            if (!mended)
            {
                UseNote(glow);
                Thing oneJar = glow.stackCount > 1 ? glow.SplitOff(1) : glow;
                if (!oneJar.Destroyed) oneJar.Destroy(DestroyMode.Vanish);
            }
            glowCups++;
            stars = Mathf.Min(5f, stars + GlowStars);
            ThoughtDef memory = DefDatabase<ThoughtDef>.GetNamedSilentFail(GlowMemory);
            if (memory != null && diner.needs != null && diner.needs.mood != null) diner.needs.mood.thoughts.memories.TryGainMemory(memory);
            MoteMaker.ThrowText(DrawPos, Map, "*a glow on the counter*", new Color(0.6f, 0.78f, 1f), 3.5f);
            if (glowCups == 1)
                Messages.Message("The first glow cup has gone out at " + Label + ": shaved ice with the moon sloes' syrup on it, shining blue on the counter in the dark. " + diner.LabelShort + " drank it slowly, and says the lanterns have rings of light round them now.",
                    new LookTargets(diner), MessageTypeDefOf.PositiveEvent, false);
            return ", and a cup of shaved ice after with the glow syrup on it, shining blue in the dark, so that the lanterns had rings of light round them" + (mended ? ", the sloes cut on the mended whetstone so fine that the cup took no jar of its own" : "");
        }

        void GlowCupPane(StringBuilder sb)
        {
            bool can = Spawned && InReach(GlowName) != null && InReach(IceName) != null;
            if (!can && glowCups == 0) return;
            sb.AppendLine((can ? "Glow syrup and ice in reach: after dark the curious have the glow cup, at triple." : "No glow syrup or no ice in reach for the glow cup.") + (glowCups > 0 ? " Glow cups gone out: " + glowCups + "." : ""));
        }
    }
}
