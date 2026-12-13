// THE LEVIATHANS AT THE SUSHI BARS (Design/PitLeviathans.md). Each cesspit leviathan's meat makes dishes found nowhere
// else, at either sushi counter (the pit counter takes the sushi counter's recipes), by a cook of Cooking 10:
//  - THE LANTERN THIEF: thief's lantern nigiri (OS_Dish_Signature_LanternThief, raw; it still glows blue on the plate,
//    a glower of its own) and black broth (OS_Dish_Signature_LanternBroth, cooked, also on a stove). Whoever drinks the
//    broth has the thief's eyes (OS_PitThiefsEyes) for a day: the dark neither slows nor troubles them and the layers'
//    hunters do not see them at night (PitGlow.SeesInDark), and a Lantern Thief looks straight through them (it does
//    not stalk them, lure them, count their lamp or swallow them).
//  - AT A BAR (Review, in the review chain): a diner served a leviathan's dish thinks DishStars better of it, and the
//    review names the leviathan. The first time each bar serves each leviathan's dishes, word goes round: its name
//    rises by FirstFame, and a message says so (barServed, saved in PitLeviathans).
//  - ITS LURE AT A BAR (LureDraw, in the seating chance): the Lantern Thief's lure (OS_PitLanternLure) in a bar's
//    reach after dark (18h to 6h) draws diners in as it drew divers: seats fill LureDraw times as fast.
//  - A diner's special request asks for a leviathan's dish only once that leviathan has been slain (Known).
// ErrorOnce 81241068-70. Not tested in game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLeviathanDishes
    {
        public const float DishStars = 0.75f, FirstFame = 4f, LureDraw = 1.4f;
        public const string ThiefsEyesDef = "OS_PitThiefsEyes", BrothDef = "OS_Dish_Signature_LanternBroth", LureDef = "OS_PitLanternLure";
        static readonly Dictionary<string, string> owner = new Dictionary<string, string>
        {
            { "OS_Dish_Signature_LanternThief", "LanternThief" },
            { "OS_Dish_Signature_LanternBroth", "LanternThief" },
        };

        public static PitLeviathan Of(ThingDef dish)
        {
            string key;
            if (dish == null || !owner.TryGetValue(dish.defName, out key)) return null;
            for (int i = 0; i < PitLeviathan.All.Count; i++) if (PitLeviathan.All[i].Key == key) return PitLeviathan.All[i];
            return null;
        }

        public static bool Known(ThingDef dish)
        {
            PitLeviathan l = Of(dish);
            if (l == null) return true;
            PitLeviathanRecord r = PitLeviathans.Rec(l.Key);
            return r != null && r.slain > 0;
        }

        public static float Review(Building_SushiBar bar, ThingDef dish, float stars, ref string why)
        {
            PitLeviathan l = Of(dish);
            if (l == null || bar == null) return stars;
            why += ", a dish of " + l.Name + ", which almost nobody alive has eaten";
            PitLeviathans g = PitLeviathans.Get;
            if (g != null)
            {
                if (g.barServed == null) g.barServed = new List<string>();
                string k = bar.thingIDNumber + ":" + l.Key;
                if (!g.barServed.Contains(k))
                {
                    g.barServed.Add(k);
                    bar.reputation = Mathf.Min(100f, bar.reputation + FirstFame);
                    Messages.Message(bar.LabelCap + " has served its first dish of " + l.Name + ". Word goes round faster than the plates: its name rises by " + FirstFame.ToString("0") + ".", new LookTargets(bar), MessageTypeDefOf.PositiveEvent, false);
                }
            }
            return stars + DishStars;
        }

        public static void Ate(Pawn p, Thing eaten)
        {
            if (p == null || eaten == null || eaten.def.defName != BrothDef || p.health == null) return;
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(ThiefsEyesDef);
            if (h == null) return;
            Hediff had = p.health.hediffSet.GetFirstHediffOfDef(h);
            if (had != null) p.health.RemoveHediff(had);
            p.health.AddHediff(h);
            if (p.Spawned) Messages.Message(p.LabelShort + " has the thief's eyes: for a day the dark is nothing to them, and a Lantern Thief would look straight through them.", new LookTargets(p), MessageTypeDefOf.NeutralEvent, false);
        }

        static HediffDef eyesDef;
        public static bool ThiefsEyes(Pawn p)
        {
            if (p == null || p.health == null) return false;
            if (eyesDef == null) eyesDef = DefDatabase<HediffDef>.GetNamedSilentFail(ThiefsEyesDef);
            return eyesDef != null && p.health.hediffSet.HasHediff(eyesDef);
        }

        public static float Lure(Building_SushiBar bar)
        {
            if (bar == null || !bar.Spawned) return 1f;
            int h = GenLocalDate.HourOfDay(bar.Map);
            if (h >= 6 && h < 18) return 1f;
            return bar.InReach(LureDef) != null ? LureDraw : 1f;
        }
    }
}
