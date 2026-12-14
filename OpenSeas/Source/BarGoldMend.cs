// MENDED WITH GOLD (13 Dec, backlog 303). A cup of the jade set chipped (Building_SushiBar.ChipCup) is remembered with the
// quality the set had before it (chipSetIds, chipSetWas, saved osChipSetIds and osChipSetWas, by thing id; the best quality
// it fell from, if it was chipped twice). At the next tea ceremony in that set, before the pour, a host with Artistic of
// MendArt or more and MendGold gold in the bar's reach mends the cup with lacquer and gold: the gold is used, the set has
// its quality back (and a legendary set its name, which is always the same for the set), a message says so, and the host
// learns a little Artistic. A set once mended is in mendedSets (saved osMendedSets): every ceremony in it says so, and a
// legendary set mended is worth MendStars more at the ceremony, the gold seam in the review. The backlog had it as a job
// at the crafting spot; it is done at the bar, before the pour, as the ash glaze is. ErrorOnce 81241227 (in
// SushiBar.cs). Not tested in the game. C# 5.
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public partial class Building_SushiBar
    {
        public List<int> chipSetIds = new List<int>(), chipSetWas = new List<int>(), mendedSets = new List<int>();
        public int setsMended;

        public void ExposeGoldMend()
        {
            Scribe_Collections.Look(ref chipSetIds, "osChipSetIds", LookMode.Value);
            Scribe_Collections.Look(ref chipSetWas, "osChipSetWas", LookMode.Value);
            Scribe_Collections.Look(ref mendedSets, "osMendedSets", LookMode.Value);
            Scribe_Values.Look(ref setsMended, "osSetsMended", 0);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (chipSetIds == null) chipSetIds = new List<int>();
                if (chipSetWas == null || chipSetWas.Count != chipSetIds.Count) { chipSetIds = new List<int>(); chipSetWas = new List<int>(); }
                if (mendedSets == null) mendedSets = new List<int>();
            }
        }

        // from ChipCup: the set was this good before the chip
        public void RememberChip(Thing set, QualityCategory was)
        {
            if (set == null) return;
            if (chipSetIds == null || chipSetWas == null || chipSetWas.Count != chipSetIds.Count) { chipSetIds = new List<int>(); chipSetWas = new List<int>(); }
            int i = chipSetIds.IndexOf(set.thingIDNumber);
            if (i < 0) { chipSetIds.Add(set.thingIDNumber); chipSetWas.Add((int)was); }
            else if ((int)was > chipSetWas[i]) chipSetWas[i] = (int)was;
        }
    }

    public static class BarGoldMend
    {
        public const int MendArt = 8, MendGold = 5;
        public const float MendStars = 0.5f, MendXp = 400f;

        static int GoldInReach(Building_SushiBar bar, List<Thing> found)
        {
            int n = 0;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(ThingDefOf.Gold);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t == null || !t.Spawned || t.IsForbidden(Faction.OfPlayer) || !t.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) continue;
                found.Add(t); n += t.stackCount;
            }
            return n;
        }

        // before the pour: mend a chipped set if the host can and there is gold; the stars a mended legendary set adds
        public static float Ceremony(Building_SushiBar bar, Pawn host, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            if (bar.mendedSets == null) bar.mendedSets = new List<int>();
            Thing set = bar.InReach(Building_SushiBar.TeaSetName);
            CompQuality cq = set == null ? null : set.TryGetComp<CompQuality>();
            if (cq == null) return 0f;
            int i = bar.chipSetIds == null ? -1 : bar.chipSetIds.IndexOf(set.thingIDNumber);
            if (i >= 0 && host != null && host.skills != null && !host.Dead && bar.chipSetWas != null && i < bar.chipSetWas.Count)
            {
                SkillRecord art = host.skills.GetSkill(SkillDefOf.Artistic);
                List<Thing> gold = new List<Thing>();
                if (art != null && !art.TotallyDisabled && art.Level >= MendArt && GoldInReach(bar, gold) >= MendGold)
                {
                    QualityCategory back = (QualityCategory)bar.chipSetWas[i];
                    bar.chipSetIds.RemoveAt(i); bar.chipSetWas.RemoveAt(i);
                    if (back > cq.Quality)
                    {
                        int left = MendGold;
                        for (int g = 0; g < gold.Count && left > 0; g++)
                        {
                            Thing t = gold[g];
                            int take = t.stackCount < left ? t.stackCount : left;
                            left -= take;
                            if (take >= t.stackCount) t.Destroy(DestroyMode.Vanish); else t.SplitOff(take).Destroy(DestroyMode.Vanish);
                        }
                        cq.SetQuality(back, ArtGenerationContext.Colony);
                        if (!bar.mendedSets.Contains(set.thingIDNumber)) bar.mendedSets.Add(set.thingIDNumber);
                        bar.setsMended++;
                        art.Learn(MendXp, true);
                        Messages.Message(host.LabelShort + " has mended the chipped cup of the jade tea set at " + bar.Label + " with lacquer and gold dust before the ceremony: the break is a thin gold seam across the cup now, and the set is " + cq.Quality.GetLabel() + " again" + (back >= QualityCategory.Legendary ? ", and has its name back" : "") + ". It is thought the better for having been broken.", new LookTargets(set), MessageTypeDefOf.PositiveEvent, false);
                        why += ", the cup " + host.LabelShort + " had mended with gold that same evening still warm from the lacquer";
                        return 0f;
                    }
                }
            }
            if (!bar.mendedSets.Contains(set.thingIDNumber)) return 0f;
            if (cq.Quality >= QualityCategory.Legendary)
            {
                why += ", a gold seam across one cup where it had been broken and mended, which caught the light as it was lifted";
                return MendStars;
            }
            why += ", one cup with a gold seam across it where it had been mended";
            return 0f;
        }
    }
}
