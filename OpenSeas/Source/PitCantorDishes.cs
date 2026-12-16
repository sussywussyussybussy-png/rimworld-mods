// THE CANTOR'S TABLE (15 Dec, the user: "Add a lot of food related to the castor. Make all foods the best relative to
// everything else ... Make the foods the tastiest and have them make the customers the happiest").
// Nine dishes of the Cantor (CesspitLeviathans.xml): the usuzukuri and the broth it always had, and choir nigiri, hymn
// tataki, pipe marrow, bone-choir nabe, ghost-light consomme, choir aspic and the requiem (nine courses of it). Each is
// worth more than any other dish in the mod and feeds more than any other leviathan's.
//  - EATEN (PitLeviathanDishes.AteDef): steadied and/or in tune for a day (the requiem both, for two), and a memory of
//    its own on top of the leviathan dish's: OS_AteCantorDish +24, three days; the requiem OS_AteCantorRequiem +40.
//  - AT A BAR (PitLeviathanDishes.Review, the bar's tip): over and above a leviathan dish's +0.75, ExtraStars (the
//    requiem RequiemStars) and a little name (Fame) for every plate, and the diner tips Tip more (RequiemTip).
// ErrorOnce 81241821. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using Verse;

namespace OpenSeas
{
    public static class CantorDishes
    {
        public const string Requiem = "OS_Dish_Signature_CantorRequiem", ThoughtDef_ = "OS_AteCantorDish", RequiemThought = "OS_AteCantorRequiem";
        public const float ExtraStars = 1f, RequiemStars = 1.75f, Tip_ = 0.35f, RequiemTip = 0.6f, Fame = 0.4f, RequiemFame = 1.2f;
        // 0 steadied, 1 in tune, 2 both
        static readonly Dictionary<string, int> dishes = new Dictionary<string, int>
        {
            { "OS_Dish_Signature_Cantor", 0 }, { "OS_Dish_Signature_ChoirBroth", 1 },
            { "OS_Dish_Signature_CantorNigiri", 0 }, { "OS_Dish_Signature_CantorTataki", 0 },
            { "OS_Dish_Signature_CantorMarrow", 1 }, { "OS_Dish_Signature_CantorNabe", 2 },
            { "OS_Dish_Signature_CantorConsomme", 1 }, { "OS_Dish_Signature_CantorAspic", 0 },
            { Requiem, 2 },
        };
        public static IEnumerable<string> All { get { return dishes.Keys; } }
        public static bool Is(string dn) { return dn != null && dishes.ContainsKey(dn); }

        // what eating it does (the old two keep their own messages, PitLeviathanDishes.CantorAte)
        public static void Ate(Pawn p, string dn, bool quiet)
        {
            int kind;
            if (p == null || !dishes.TryGetValue(dn, out kind)) return;
            try
            {
                bool req = dn == Requiem;
                if (dn != "OS_Dish_Signature_Cantor" && dn != "OS_Dish_Signature_ChoirBroth")
                {
                    if (kind == 0 || kind == 2) Give(p, PitLeviathanDishes.SteadiedDef, req);
                    if (kind == 1 || kind == 2) Give(p, PitLeviathanDishes.InTuneDef, req);
                    if (p.Spawned && !quiet)
                        Messages.Message(p.LabelShort + " has eaten " + DefDatabase<ThingDef>.GetNamed(dn).label + ", and for " + (req ? "two days" : "a day") + " they are " + (kind == 0 ? "steadied" : kind == 1 ? "in tune with the Cantor" : "steadied, and in tune with the Cantor") + ".", new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
                }
                RimWorld.ThoughtDef t = DefDatabase<RimWorld.ThoughtDef>.GetNamedSilentFail(req ? RequiemThought : ThoughtDef_);
                if (t != null && p.needs != null && p.needs.mood != null) p.needs.mood.thoughts.memories.TryGainMemory(t);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the Cantor's table: " + e, 81241821); }
        }

        static void Give(Pawn p, string def, bool twice)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(def);
            if (h == null || p.health == null) return;
            Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
            if (had != null) p.health.RemoveHediff(had);
            Hediff n = p.health.AddHediff(h);
            if (twice && n != null)
            {
                HediffComp_Disappears d = ((HediffWithComps)n).TryGetComp<HediffComp_Disappears>();
                if (d != null) d.ticksToDisappear *= 2;
            }
        }

        // a bar's review: a plate of the Cantor is the best thing on any menu
        public static float Review(Building_SushiBar bar, ThingDef dish, ref string why)
        {
            if (dish == null || !Is(dish.defName)) return 0f;
            bool req = dish.defName == Requiem;
            why += req ? ", and it was the requiem: the whole of the Cantor in nine courses, the order of its hymn, and a note of its bone at the end that rang when it was bitten. The diner sat a long time after"
                       : ", and it was the Cantor: the best thing on the menu, and the diner said so to everyone";
            if (bar != null) bar.reputation = UnityEngine.Mathf.Min(100f, bar.reputation + (req ? RequiemFame : Fame));
            return req ? RequiemStars : ExtraStars;
        }

        public static float Tip(ThingDef dish)
        {
            if (dish == null || !Is(dish.defName)) return 0f;
            return dish.defName == Requiem ? RequiemTip : Tip_;
        }
    }
}
