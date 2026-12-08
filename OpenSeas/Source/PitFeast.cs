// EATING THE PIT'S RARE ONES (round 591). A dish made from one of the cesspit's rare visitors (its sea specialty,
// Specialties.cs, or one of Bank's imagined dishes, PitImagine) does to whoever eats it what its tasting note says:
//   the immortal jelly: felt young again (+10)           the wishing star: a wish (an inspiration, PitKeepsakes.Wish)
//   the aurora siren: humming all day (+4)               the drifting eye: it looked back from the plate (-5)
//   the phoenix fish: fire in the belly (+4)             the pacemaker jelly: a steady heart (+4)
//   the ghost whale: a cold meal (-2)                    the leviathan calf: ate the calf (-4, the guilt of it)
//   the bookworm: tasted a story (+3)
//   any other rare visitor: ate something rare (+5).
// From CompDish.PostIngested (Cooking.cs).
//
// ON THE BAR'S MENU (round 592): a diner at the sushi bar served a dish of a rare visitor marks it a star higher
// ("a dish of the golden manta, which hardly anybody alive has eaten") and tips 30% more; but the drifting eye's
// dish costs half a star, for it looks back.
//
// THE PUMICE PUFFER (round 593): only for a skilled cook. A dish of it below excellent may poison whoever eats it
// (35%: food poisoning). Excellent or better, it is a thrill: "ate the pumice puffer and lived" (+5, round 594). From the bar's review (SushiBar.cs, beside the reviewers' judgement)
// and its tip.
//
// A REVIEWER ASKS FOR A RARE ONE (round 596): see RareAsk. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class PitFeast
    {
        static readonly Dictionary<string, string> Thoughts = new Dictionary<string, string>
        {
            { "Fish_Pit_ImmortalJelly", "OS_PitFeast_Young" },
            { "Fish_Pit_AuroraSiren", "OS_PitFeast_Humming" },
            { "Fish_Pit_DriftingEye", "OS_PitFeast_Eye" },
            { "Fish_Pit_PhoenixFish", "OS_PitFeast_Fire" },
            { "Fish_Pit_PacemakerJelly", "OS_PitFeast_Steady" },
            { "Fish_Pit_GhostWhale", "OS_PitFeast_Cold" },
            { "Fish_Pit_LeviathanCalf", "OS_PitFeast_Calf" },
            { "Fish_Pit_Bookworm", "OS_PitFeast_Story" },
        };

        // the cesspit creature a dish was made from, or null
        public static ThingDef CreatureOf(ThingDef dish)
        {
            if (dish == null) return null;
            ThingDef i = Specialties.IngredientOf(dish);
            if (i != null && i.defName.StartsWith("Fish_Pit_")) return i;
            string n = dish.defName;
            if (!n.StartsWith(PitImagine.DishPrefix)) return null;
            int u = n.IndexOf('_', PitImagine.DishPrefix.Length);     // OS_PitDish_<tier>_<creature>
            return u < 0 ? null : DefDatabase<ThingDef>.GetNamedSilentFail(n.Substring(u + 1));
        }

        public static float Judge(ThingDef dish, ref string why)
        {
            ThingDef c = CreatureOf(dish);
            if (c == null || !PitBiomes.IsRare(c.defName)) return 0f;
            if (c.defName == "Fish_Pit_DriftingEye") { why += ", though the dish of the drifting eye looked back at them all through it"; return -0.5f; }
            why += ", a dish of the " + c.label + ", which hardly anybody alive has eaten";
            return 1f;
        }

        // A REVIEWER ASKS FOR A RARE ONE (round 596): word gets about. When a reviewer writes ahead to a bar whose map
        // has the meat of one of the cesspit's rare visitors in store, half the time they ask for its sea specialty
        // instead of what they would have asked for (never the drifting eye's, and only what they would eat). From
        // Reviewers.PickDish; the booking letter says why.
        public const float AskRareChance = 0.5f;

        public static ThingDef RareAsk(Pawn reviewer, Map map, ThingDef last)
        {
            if (map == null || !Rand.Chance(AskRareChance)) return null;
            var pool = new List<ThingDef>();
            List<ThingDef> all = DefDatabase<ThingDef>.AllDefsListForReading;
            for (int i = 0; i < all.Count; i++)
            {
                ThingDef d = all[i];
                if (!Specialties.Is(d) || d == last) continue;
                ThingDef c = Specialties.IngredientOf(d);
                if (c == null || !PitBiomes.IsRare(c.defName) || c.defName == "Fish_Pit_DriftingEye") continue;
                if (Specialties.Stocked(d, map)) pool.Add(d);
            }
            if (reviewer != null) BarMenu.DietPool(reviewer, pool);
            return pool.Count == 0 ? null : pool.RandomElement();
        }

        public static string AskedWhy(ThingDef dish)
        {
            ThingDef c = CreatureOf(dish);
            if (c == null || !PitBiomes.IsRare(c.defName)) return null;
            return "Word has got about that there is " + Find.ActiveLanguageWorker.WithIndefiniteArticle(c.label) + " from the cesspit in the bar's stores, and they mean to be one of the very few alive who have eaten it.";
        }

        public static float Tip(ThingDef dish)
        {
            ThingDef c = CreatureOf(dish);
            return c != null && PitBiomes.IsRare(c.defName) && c.defName != "Fish_Pit_DriftingEye" ? 0.3f : 0f;
        }

        public const float PufferPoison = 0.35f;

        public static void Ate(Pawn p, Thing eaten)
        {
            if (p == null || p.Dead || eaten == null) return;
            ThingDef c = CreatureOf(eaten.def);
            if (c != null && c.defName == "Fish_Pit_PumiceFish")
            {
                CompDish cd = eaten.TryGetComp<CompDish>();
                if (cd != null && cd.Quality < QualityCategory.Excellent && Rand.Chance(PufferPoison) && p.health != null)
                {
                    p.health.AddHediff(HediffDefOf.FoodPoisoning);
                    Messages.Message("The pumice puffer was not cut well enough: " + p.LabelShort + " has been poisoned by it.", p, MessageTypeDefOf.NegativeHealthEvent, false);
                }
                else if (cd != null && cd.Quality >= QualityCategory.Excellent) PitThoughts.Give(p, "OS_PitFeast_Puffer");      // round 594: and lived
                return;
            }
            if (p.needs == null || p.needs.mood == null) return;
            if (c == null || !PitBiomes.IsRare(c.defName)) return;
            if (c.defName == "Fish_Pit_WishingStar") { PitKeepsakes.Wish(p); return; }
            string t;
            PitThoughts.Give(p, Thoughts.TryGetValue(c.defName, out t) ? t : "OS_PitFeast_Rare");
            if (c.defName == "Fish_Pit_Bookworm") PitHistory.Learn(p, "tasted, in the bookworm,");      // the story on its skin (round 600)
        }
    }
}
