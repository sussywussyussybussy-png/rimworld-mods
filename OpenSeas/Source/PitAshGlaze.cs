// THE ASH GLAZE (13 Dec, backlog 336). Taking apart an ash drift on the lava field (or its night twin) gives a bag of its
// ash (OS_PitAsh, PitSalvage.cs); ten bags worked at a crafting spot make a jar of celadon ash glaze (OS_AshGlaze). At a
// tea ceremony made in the jade set (from Building_SushiBar.Finished, after ChipCup), if a jar of the glaze is in the
// bar's reach and this set has not been glazed yet, the host glazes the cups: the set rises a quality (not past
// legendary), one jar is used up, and a message says so. A set once glazed stays glazed (glazedSets, saved osGlazedSets,
// by thing id), and every ceremony made in it after says in the review that the green came from the pit. A set chipped
// later keeps its glaze. ErrorOnce 81241226 (in SushiBar.cs). Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public List<int> glazedSets = new List<int>();

        public void ExposeAshGlaze()
        {
            Scribe_Collections.Look(ref glazedSets, "osGlazedSets", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit && glazedSets == null) glazedSets = new List<int>();
        }
    }

    public static class PitAshGlaze
    {
        public const string GlazeDef = "OS_AshGlaze";

        // a ceremony in the jade set: glaze it if there is glaze and it is not glazed; say so if it is
        public static void Ceremony(Building_SushiBar bar, Pawn host, ref string why)
        {
            if (bar == null || !bar.Spawned) return;
            if (bar.glazedSets == null) bar.glazedSets = new List<int>();
            Thing set = bar.InReach(Building_SushiBar.TeaSetName);
            if (set == null) return;
            if (bar.glazedSets.Contains(set.thingIDNumber))
            {
                why += ", the cups glazed celadon green with ash from the pit's lava field";
                return;
            }
            Thing jar = bar.InReach(GlazeDef);
            CompQuality cq = set.TryGetComp<CompQuality>();
            if (jar == null || cq == null || cq.Quality >= QualityCategory.Legendary) return;
            QualityCategory was = cq.Quality;
            cq.SetQuality(was + 1, ArtGenerationContext.Colony);
            bar.glazedSets.Add(set.thingIDNumber);
            if (jar.stackCount > 1) jar.SplitOff(1).Destroy(DestroyMode.Vanish); else jar.Destroy(DestroyMode.Vanish);
            string who = host != null ? host.LabelShort : "The host";
            why += ", in cups " + who + " had glazed that day with a celadon of ash from the pit's lava field, the green of deep water";
            Messages.Message(who + " has glazed the jade tea set at " + bar.Label + " with the celadon ash glaze from the pit: a wash of grey-green over the cups that went the colour of deep water in the firing. The set is " + cq.Quality.GetLabel() + " now, and every ceremony made in it will say the green came from the pit.", new LookTargets(set), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
