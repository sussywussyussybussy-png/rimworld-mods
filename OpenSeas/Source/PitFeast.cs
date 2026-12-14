// EATING THE PIT'S RARE ONES (round 591). A dish made from one of the cesspit's rare visitors (its sea specialty,
// Specialties.cs, or one of Bank's imagined dishes, PitImagine) does to whoever eats it what its tasting note says:
//   the immortal jelly: felt young again (+10)           the wishing tanuki: a wish (an inspiration, Wish)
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
// A REVIEWER ASKS FOR A RARE ONE (round 596): see RareAsk.
//
// CAVIAR ON THE SIDE (round 603): see Caviar.
//
// NAMED, AND THE FIRST (round 1632): any other rare visitor's dish names it in the thought ("ate the honeymoon whale",
// a Thought_PitRareDish on OS_PitFeast_Rare, +5); the first colonist ever to eat each rare one is kept
// (PitLog.rareEaten) and a message says so. A dish of the wishing tanuki is a wish made between mouthfuls (Wish): it
// no longer says the eater "cut up" the tanuki, and it is written in the wish book (PitWishes.Write), so if nothing
// comes of it then it may later. Not tested in the game. C# 5.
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

        // CAVIAR ON THE SIDE (round 603): a jar of the pit's roe kept in reach of a sushi bar (in its stock radius, not
        // forbidden) goes a spoonful at a time on the side of every plate: one jar a plate. The egg mother's gold roe
        // is a whole star more ("warm, and gold"); the asphalt sturgeon's pitch caviar half a star. The gold is used
        // first. Forbid the jars to keep them back. From Building_SushiBar.Finished, beside Judge.
        public const string Pitch = "OS_PitCaviar", Gold = "OS_PitGoldRoe";

        public static float Caviar(Building_SushiBar bar, ref string why) { return Caviar(bar, null, ref why); }

        // round 1295: the drowned reviewer pushes pitch caviar away (it tastes of the tar they drowned in); the jar is
        // not opened, and the plate is a little the worse for having been offered it. Gold roe they eat as anybody does.
        public static float Caviar(Building_SushiBar bar, Pawn diner, ref string why)
        {
            if (bar == null || !bar.Spawned) return 0f;
            Thing jar = Jar(bar, Gold);
            bool gold = jar != null;
            if (jar == null) jar = Jar(bar, Pitch);
            if (jar == null)
            {
                // round 610: no roe, then a pinch of cathedral salt
                Thing salt = Jar(bar, PitSalt.Salt);
                if (salt == null) return 0f;
                if (salt.stackCount > 1) salt.SplitOff(1).Destroy(DestroyMode.Vanish); else salt.Destroy(DestroyMode.Vanish);
                why += ", finished with a pinch of rose salt from the cathedral below the cesspit";
                return 0.25f;
            }
            bool drowned = false;
            try { drowned = diner != null && Reviewers.Drowned(diner); } catch (Exception) { }
            if (!gold && drowned)
            {
                why += ", and pushed the pitch caviar away untouched: it tasted, they said, of the tar they drowned in";
                return -0.5f;
            }
            if (jar.stackCount > 1) jar.SplitOff(1).Destroy(DestroyMode.Vanish); else jar.Destroy(DestroyMode.Vanish);
            why += gold ? ", with a spoon of the egg mother's gold roe on the side, still warm" : ", with a spoon of pitch caviar on the side";
            return gold ? 1f : 0.5f;
        }

        static Thing Jar(Building_SushiBar bar, string defName)
        {
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(defName);
            if (def == null) return null;
            List<Thing> all = bar.Map.listerThings.ThingsOfDef(def);
            for (int i = 0; i < all.Count; i++)
            {
                Thing t = all[i];
                if (t != null && t.Spawned && !t.IsForbidden(Faction.OfPlayer) && t.Position.InHorDistOf(bar.Position, Building_SushiBar.StockRadius)) return t;
            }
            return null;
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
            try { PitLeviathanDishes.Ate(p, eaten); }       // THE LEVIATHANS AT THE BARS: black broth (PitLeviathanDishes.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a leviathan's dish eaten: " + e, 81241068); }
            try { PitGlow.Ate(p, eaten); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a glowing dish eaten: " + e, 81224008); }
            try { PitSalt.Cracked(p, eaten); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the salt-baked dish: " + e, 81224006); }
            try { PitBankWord.Ate(p, eaten); }       // BANK'S WORD ON IT (round 1229)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] Bank's word on a dish: " + e, 81224455); }
            try { PitLayerTaste.Ate(p, eaten); }       // TASTING THE LAYERS (round 1232)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] tasting the layers: " + e, 81224456); }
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
            try { First(p, c); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the first to eat a rare one: " + e, 81237932); }
            if (c.defName == "Fish_Pit_WishingStar") { Wish(p); return; }
            string t;
            if (Thoughts.TryGetValue(c.defName, out t)) PitThoughts.Give(p, t);
            else Named(p, c);
            if (c.defName == "Fish_Pit_Bookworm") PitHistory.Learn(p, "tasted, in the bookworm,");      // the story on its skin (round 600)
        }

        // ------------------------------------------------------------------ named, and the first (round 1632)
        public const string RareThought = "OS_PitFeast_Rare";

        static void Named(Pawn p, ThingDef c)
        {
            ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail(RareThought);
            if (def == null) return;
            Thought_PitRareDish th = ThoughtMaker.MakeThought(def) as Thought_PitRareDish;
            if (th == null) { PitThoughts.Give(p, RareThought); return; }
            th.creature = c.label;
            p.needs.mood.thoughts.memories.RemoveMemoriesOfDef(def);      // a new one replaces the last, name and all
            p.needs.mood.thoughts.memories.TryGainMemory(th);
        }

        static void First(Pawn p, ThingDef c)
        {
            PitLog log = PitLog.Get;
            if (log == null || !p.IsColonist || log.rareEaten.ContainsKey(c.defName)) return;      // the bar's diners do not count
            log.rareEaten[c.defName] = p.LabelShort;
            Messages.Message(p.LabelShort + " is the first in the colony ever to have eaten the " + c.label + ". There cannot be many people alive who can say as much, and " + p.LabelShort + " will be saying it for a while.",
                p, MessageTypeDefOf.PositiveEvent, false);
        }

        // a dish of the wishing tanuki: a wish between mouthfuls (until round 1632 it said the eater had cut it up)
        static void Wish(Pawn p)
        {
            bool came = false;
            if (p.mindState != null && p.mindState.inspirationHandler != null && !p.mindState.inspirationHandler.Inspired)
            {
                InspirationDef d = p.mindState.inspirationHandler.GetRandomAvailableInspirationDef();
                came = d != null && p.mindState.inspirationHandler.TryStartInspiration(d, p.LabelShort + " ate a dish of the wishing tanuki, and made a wish between mouthfuls without meaning to.");
            }
            PitWishes.Write(p, null, "between mouthfuls of a dish of the wishing tanuki, without meaning to", -1, came);
            if (came) return;
            PitLog log = PitLog.Get;
            Messages.Message(p.LabelShort + " ate a dish of the wishing tanuki and made a wish between mouthfuls, without meaning to. Nothing has come of it yet."
                + (log != null && log.wishBookSent ? " It will be in the wish book, with the rest." : ""), p, MessageTypeDefOf.NeutralEvent, false);
        }
    }

    // "ate the honeymoon whale": the rare one's name on OS_PitFeast_Rare (round 1632)
    public class Thought_PitRareDish : Thought_Memory
    {
        public string creature;

        public override string LabelCap
        {
            get { return creature.NullOrEmpty() ? base.LabelCap : ("ate the " + creature).CapitalizeFirst(); }
        }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Values.Look(ref creature, "osRareCreature");
        }
    }
}

namespace OpenSeas
{
    // THE MOTHER'S ROE HATCHES (round 603). Some of the egg mother's roe has something curled up in it. A jar of it lying
    // anywhere above freezing has a small chance every few hours (one in 3000 each 250 ticks: about once a fortnight)
    // of one jar hatching: a hatchling (the egg orchard's, the same that can grow up into anything) wriggles out
    // where it lay, and the jar is gone. Kept frozen, it keeps.
    public class CompProperties_RoeHatch : CompProperties
    {
        public float chance = 1f / 3000f;
        public CompProperties_RoeHatch() { compClass = typeof(CompRoeHatch); }
    }

    public class CompRoeHatch : ThingComp
    {
        public CompProperties_RoeHatch Props { get { return (CompProperties_RoeHatch)props; } }

        public override void CompTickRare()
        {
            base.CompTickRare();
            try
            {
                if (!parent.Spawned || parent.AmbientTemperature <= 0f || !Rand.Chance(Props.chance)) return;
                Pawn h = PitTricks.Make(PitOrchard.Hatchling);
                if (h == null) return;
                Map map = parent.Map;
                IntVec3 at = parent.Position;
                if (parent.stackCount > 1) parent.SplitOff(1).Destroy(DestroyMode.Vanish); else parent.Destroy(DestroyMode.Vanish);
                GenSpawn.Spawn(h, at, map, Rot4.Random);
                Messages.Message("A jar of the egg mother's roe has hatched: a hatchling has wriggled out of it and is flopping about. Roe kept frozen will keep.", new LookTargets(h), MessageTypeDefOf.NeutralEvent, false);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the mother's roe hatching: " + e, 81223998); }
        }
    }
}
