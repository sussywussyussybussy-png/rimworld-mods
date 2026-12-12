// The cooking update: fish go in, dishes come out, and how good the dish is depends on who cooked it and what from.
//
// INGREDIENTS. Every fish there is counts: the game's own (Fish_*), any other mod's (whatever a biome lists as a
// catch, or sits in a "fish" category), and the seven leviathan sashimi (Carcass.cs). Each has a TIER: common, fine,
// rare or legendary. Sashimi is legendary. The rest are ranked by what they sell for (the dearest fifth are rare, the
// next three tenths fine), and anything a biome lists only among its uncommon catches is at least fine.
// FRESHNESS is how far the fish is from starting to rot (frozen fish do not age).
//
// DISHES (Defs\Cooking.xml) are made at the sushi counter, and the plainer ones at any stove. Their recipes are
// written with only the sashimi as ingredients; at startup every other fish is added to them here (Dishes.Init), so
// any fish from any mod works. A dish has a quality, like a weapon. The game gives it one from the cook's skill; then
// (a postfix on GenRecipe.MakeRecipeProducts) it is moved by the tier and freshness of the fish that went in, and
// capped by the tier: nothing made of common fish is better than excellent.
//
// WHAT QUALITY DOES. Eating a dish gives a mood thought by its quality, from "awful dish" to "legendary dish"
// (CompDish.PostIngested). Quality multiplies the dish's nutrition a little and its price a lot, steeply at the top
// (StatPart_DishQuality, added to the two stats at startup, on top of whatever the game already does for quality).
//
// SEASONAL FISH (FishTiers.BestSeason, InSeason; BarProgress.SeasonIndex). Every kind of fish below the legendary has
// one season of the four in which it is at its best, and the season opposite in which it is poor. Which is settled
// by the letters of its def name, so it is the same in every game and needs no saving. A dish whose main fish is at
// its best is a quality step better (within the tier's cap); one whose main fish is poor is a step worse. The map
// is the cook's. The catch board lists both.
//
// SIGNED BY THE COOK (CompDish.cook, Cooking.Signed, BarWorld.namers). The postfix also takes the call's arguments
// (as Harmony's __args, so that no parameter has to be named right) and the first pawn among them is the cook. A
// dish that is given a name is signed: its label reads  nigiri "The Quiet Tide" by Okoro.  The cook has a short
// good mood for it, and every fifth named dish from one cook is told to the colony and gives a longer one.
// INK (CompDish.inked; set in Judge when a pot of ink went in; Ink.cs): "ink-black" in the label, a quarter more
// in price (StatPart_DishQuality), and stacks only with its like.
//
// THE MIMIC ON THE PLATE (CompDish.restless; set in Judge; SushiBar.PlatesWalk). A dish made from a fish whose
// counterpart heals itself (mutant, hardy: Counterparts.Regenerates) or that was a phantom is "restless": its
// flesh has not understood that it is dead. It is labelled so, stacks only with its like, and at a sushi bar it
// may get up off the counter (SushiBar.cs).
//
// MISO-GLAZED FISH (OS_Dish_Make_GrilledFishMiso; CompDish.glazed; in Judge). At the sushi counter a fish can
// be grilled brushed with a tub of miso, young or aged. It is grilled fish still, labelled "miso-glazed", and
// one quality step finer than the same fish grilled plain, as stock makes a stew a step finer (the two do not
// add: one step for whichever is in it). Glazed and plain do not stack together.
// C# 5.
//
// RESERVED FOR THE BAR (CompDish.released; Cooking.WillEat_Post on FoodUtility.WillEat; a toggle on the dish). A
// dish fine enough to have a name is kept for the bar: the colony's own people, prisoners and animals will
// not choose it for a meal (the game's own question, "will this pawn eat this?", is answered no). It can
// still be hauled, sold, served at a bar, and eaten on a direct order. A named dish has a toggle, "Reserved
// for the bar", to release it to the colony's table; released and reserved plates do not stack together.
using System;
using System.Collections.Generic;
using System.Reflection;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class FishTiers
    {
        public const int Common = 0, Fine = 1, Rare = 2, Legendary = 3;
        static Dictionary<ThingDef, int> tiers;
        static List<ThingDef> all;
        static Dictionary<ThingDef, List<string>> waters;       // the biomes that list each fish as a catch

        public static string Label(int tier) { return tier <= Common ? "common" : tier == Fine ? "fine" : tier == Rare ? "rare" : "legendary"; }

        // The best quality a dish made of this tier can be.
        public static QualityCategory Cap(int tier)
        {
            return tier <= Common ? QualityCategory.Excellent : tier == Fine ? QualityCategory.Masterwork : QualityCategory.Legendary;
        }

        public static bool IsSashimi(ThingDef d) { return d != null && d.defName != null && d.defName.StartsWith("OS_Sashimi_"); }

        public static List<ThingDef> AllFish { get { Ensure(); return all; } }

        // Where this fish swims, for the catch board's alert: the biomes that list it as a catch, this map's own
        // first. A fish no biome lists comes some other way (the flesh of a great creature, or another mod's doing).
        public static string Where(ThingDef d, Map map)
        {
            if (d == null) return "";
            Ensure();
            if (IsSashimi(d)) return "cut from a great creature of the deep, not caught on a line";
            if (CesspitFish.IsPitFish(d)) return CesspitFish.Where(d);
            List<string> names;
            if (!waters.TryGetValue(d, out names) || names.Count == 0) return "no waters list it as a catch";
            string here = null;
            try { if (map != null && map.Biome != null) here = map.Biome.label; } catch (Exception) { }
            var sb = new System.Text.StringBuilder();
            bool local = here != null && names.Contains(here);
            if (local) sb.Append("these waters (" + here + ")");
            int shown = 0, more = 0;
            for (int i = 0; i < names.Count; i++)
            {
                if (local && names[i] == here) continue;
                if (shown >= 4) { more++; continue; }
                sb.Append(sb.Length == 0 ? "" : ", ");
                sb.Append(names[i]);
                shown++;
            }
            if (more > 0) sb.Append(" and " + more + " more");
            return (local ? "swims in " : "swims in the waters of ") + sb;
        }

        // NEAREST WATER (the catch board, CatchBoard.cs): for a fish that does not swim here, the nearest world tile whose
        // biome lists it, searched outward from this map's tile (up to three thousand tiles), with its distance and the
        // days' sail at about five tiles a day. Kept for the day, per fish and map. Null when there is none in reach.
        public const float SailTilesADay = 5f;
        static Dictionary<string, string> nearestKept = new Dictionary<string, string>();
        public static string NearestWater(ThingDef d, Map map)
        {
            if (d == null || map == null || IsSashimi(d) || SwimsHere(d, map)) return null;
            Ensure();
            List<string> names;
            if (!waters.TryGetValue(d, out names) || names.Count == 0) return null;
            string key = d.defName + "@" + map.uniqueID + "@" + GenDate.DaysPassed;
            string kept;
            if (nearestKept.TryGetValue(key, out kept)) return kept;
            if (nearestKept.Count > 200) nearestKept.Clear();
            string found = null;
            try
            {
                RimWorld.Planet.PlanetTile start = map.Tile;
                var seen = new HashSet<RimWorld.Planet.PlanetTile>();
                var frontier = new Queue<RimWorld.Planet.PlanetTile>();
                var near = new List<RimWorld.Planet.PlanetTile>();
                seen.Add(start); frontier.Enqueue(start);
                while (frontier.Count > 0 && seen.Count < 3000 && found == null)
                {
                    RimWorld.Planet.PlanetTile t = frontier.Dequeue();
                    BiomeDef b = Find.WorldGrid[t].PrimaryBiome;
                    if (t != start && b != null && names.Contains(b.label ?? b.defName))
                    {
                        float dist = Find.WorldGrid.ApproxDistanceInTiles(start, t);
                        float days = Mathf.Max(0.5f, Mathf.Round(dist / SailTilesADay * 2f) / 2f);
                        RimWorld.Planet.Settlement s = Find.WorldObjects.SettlementAt(t);
                        found = "nearest: " + (s != null ? s.LabelCap + "'s " : "") + b.label + " waters, " + Mathf.RoundToInt(dist) + " tiles off, about " + days.ToString("0.#") + (days == 1f ? " day's" : " days'") + " sail";
                        break;
                    }
                    near.Clear();
                    Find.WorldGrid.GetTileNeighbors(t, near);
                    for (int i = 0; i < near.Count; i++) if (seen.Add(near[i])) frontier.Enqueue(near[i]);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the nearest water: " + e, 81223903); }
            nearestKept[key] = found;
            return found;
        }

        // Do this map's waters list this fish as a catch?
        // THE WHALE'S PLATE, RETURNED (SushiBar.cs): a fish some biome lists as a catch, but not this map's
        public static bool FromOtherWaters(ThingDef d, Map map)
        {
            if (d == null || IsSashimi(d)) return false;
            Ensure();
            List<string> names;
            return waters.TryGetValue(d, out names) && names.Count > 0 && !SwimsHere(d, map);
        }

        public static bool SwimsHere(ThingDef d, Map map)
        {
            if (d == null || map == null || map.Biome == null) return false;
            Ensure();
            List<string> names;
            return waters.TryGetValue(d, out names) && names.Contains(map.Biome.label ?? map.Biome.defName);
        }

        // The season (0 spring to 3 winter) in which this fish is at its best; -1 for what has no season.
        public static int BestSeason(ThingDef d)
        {
            if (d == null || d.defName == null) return -1;
            int tier = Of(d);
            if (tier < 0 || tier >= Legendary) return -1;
            int h = 7;
            for (int i = 0; i < d.defName.Length; i++) h = (h * 31 + d.defName[i]) % 100003;
            return h % 4;
        }

        // +1 if this fish is at its best in that season, -1 if it is poor, 0 otherwise.
        public static int InSeason(ThingDef d, int season)
        {
            int best = BestSeason(d);
            if (best < 0 || season < 0) return 0;
            return best == season ? 1 : (best + 2) % 4 == season ? -1 : 0;
        }

        // -1 if it is not a fish at all.
        public static int Of(ThingDef d)
        {
            if (d == null) return -1;
            Ensure();
            int t;
            return tiers.TryGetValue(d, out t) ? t : -1;
        }

        // A fish kept in a tank has its rot held this far below nothing (BarProgress.KeepTanks); taken out, it is live
        // for as long as that takes to run off (an hour or so in the warm; on ice it does not run off at all).
        public const float LiveRot = 3000f;

        public static bool Live(Thing t)
        {
            if (t == null) return false;
            try
            {
                CompRottable rot = t.TryGetComp<CompRottable>();
                return rot != null && rot.RotProgress < -1f;
            }
            catch (Exception) { return false; }
        }

        public static float Freshness(Thing t)
        {
            if (t == null) return 1f;
            try
            {
                CompRottable rot = t.TryGetComp<CompRottable>();
                if (rot == null || rot.PropsRot == null || rot.PropsRot.TicksToRotStart <= 0) return 1f;
                return Mathf.Clamp01(1f - rot.RotProgress / rot.PropsRot.TicksToRotStart);
            }
            catch (Exception) { return 1f; }
        }

        static bool LooksLikeFish(ThingDef d)
        {
            if (d == null || d.category != ThingCategory.Item || d.ingestible == null || d.IsCorpse) return false;
            if (IsSashimi(d)) return true;
            if (d.defName.StartsWith("Fish_")) return true;
            if (d.thingCategories != null)
                for (int i = 0; i < d.thingCategories.Count; i++)
                {
                    ThingCategoryDef c = d.thingCategories[i];
                    if (c != null && c.defName != null && c.defName.IndexOf("Fish", StringComparison.OrdinalIgnoreCase) >= 0) return true;
                }
            return false;
        }

        static void Ensure()
        {
            if (tiers != null) return;
            tiers = new Dictionary<ThingDef, int>();
            all = new List<ThingDef>();
            waters = new Dictionary<ThingDef, List<string>>();
            var uncommon = new HashSet<ThingDef>();
            var listed = new HashSet<ThingDef>();
            try
            {
                // whatever any biome lists as a catch: every list of FishChance its fish types have
                foreach (BiomeDef b in DefDatabase<BiomeDef>.AllDefsListForReading)
                {
                    if (b == null || b.fishTypes == null) continue;
                    foreach (FieldInfo f in b.fishTypes.GetType().GetFields(BindingFlags.Public | BindingFlags.Instance))
                    {
                        var list = f.GetValue(b.fishTypes) as List<FishChance>;
                        if (list == null) continue;
                        bool un = f.Name.IndexOf("Uncommon", StringComparison.OrdinalIgnoreCase) >= 0;
                        foreach (FishChance fc in list)
                        {
                            if (fc == null || fc.fishDef == null) continue;
                            listed.Add(fc.fishDef);
                            List<string> ws;
                            if (!waters.TryGetValue(fc.fishDef, out ws)) { ws = new List<string>(); waters[fc.fishDef] = ws; }
                            string bl = b.label ?? b.defName;
                            if (bl != null && !ws.Contains(bl)) ws.Add(bl);
                            if (un) uncommon.Add(fc.fishDef);
                        }
                    }
                }
            }
            catch (Exception e) { Log.Warning("[Open Seas] reading the biomes' fish: " + e.Message); }
            var plain = new List<ThingDef>();
            foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
            {
                if (d == null || d.ingestible == null) continue;
                if (d.defName == Cooking.ScrapsName || d.defName == Cooking.FrameName) continue;        // trimmings and bones are not a fish to cook with
                if (!LooksLikeFish(d) && !listed.Contains(d)) continue;
                all.Add(d);
                if (IsSashimi(d)) tiers[d] = Legendary;
                else if (CesspitFish.IsPitFish(d)) tiers[d] = CesspitFish.Tier(d);     // the cesspit's own, ranked apart so they do not crowd the sea's
                else plain.Add(d);
            }
            plain.Sort(delegate(ThingDef a, ThingDef b) { return a.BaseMarketValue.CompareTo(b.BaseMarketValue); });
            for (int i = 0; i < plain.Count; i++)
            {
                float rank = plain.Count <= 1 ? 0f : i / (float)(plain.Count - 1);
                int t = rank >= 0.8f ? Rare : rank >= 0.5f ? Fine : Common;
                if (t == Common && uncommon.Contains(plain[i])) t = Fine;
                tiers[plain[i]] = t;
            }
        }
    }

    // On every dish: the thought for eating it, and a line saying what its quality does.
    public class CompProperties_Dish : CompProperties
    {
        public bool signature;          // a leviathan dish: its thought is stronger
        public CompProperties_Dish() { compClass = typeof(CompDish); }
    }

    public class CompDish : ThingComp
    {
        public CompProperties_Dish Props { get { return (CompProperties_Dish)props; } }
        public ThingDef fish;           // the fish most of it was made of (Dishes.Judge sets it); null on old dishes
        public bool live;               // made of nothing but live fish, straight from the tank
        public string name;             // a masterwork or better is given a name (Dishes.Name); null on the rest
        public string cook;             // who made a named dish, by their short name; null on the rest
        public bool released;           // RESERVED FOR THE BAR: a named dish the colony may eat at home after all
        public bool straggler;          // STAFF EAT THE STRAGGLERS (SushiBar.cs): released at closing, almost gone; eaten, it is not lost
        public string madeBy;           // who cooked it, named or not, for the tips jar; null on old dishes
        public bool boat;               // CATCH OF THE HOUR (SushiBar.cs): its fish was landed within the hour of cooking, and was not from a tank
        public float age = -1f;         // FRESHNESS ON THE PLATE: how many days landed its fish was when cooked; -1 on old dishes
        public bool glazed;             // MISO-GLAZED FISH: brushed with miso as it grilled
        public bool restless;           // THE MIMIC ON THE PLATE: cut from a fish that heals itself, or a phantom
        public bool inked;              // INK: made black with squid ink
        public bool breathed;           // THE SLICK IN THE SOUP (Leviathan.cs): its stock was breathed on by ambergris
        public string madeOn;           // CARD IN THE CASE (DisplayCase.cs): the day it was cooked, as written on the card; null on old dishes
        public int grade = FishGrade.Ordinary;  // the specimens it was made of, when that is worth telling: trash, prize or legendary (FishGrade.cs)

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Defs.Look(ref fish, "osFish");
            Scribe_Values.Look(ref live, "osLive");
            Scribe_Values.Look(ref name, "osName");
            Scribe_Values.Look(ref cook, "osCook");
            Scribe_Values.Look(ref madeBy, "osMadeBy");
            Scribe_Values.Look(ref released, "osReleased");
            Scribe_Values.Look(ref straggler, "osStraggler");
            Scribe_Values.Look(ref grade, "osSpecimen", FishGrade.Ordinary);
            Scribe_Values.Look(ref age, "osAge", -1f);
            Scribe_Values.Look(ref boat, "osBoat");
            Scribe_Values.Look(ref glazed, "osGlazed");
            Scribe_Values.Look(ref restless, "osRestless");
            Scribe_Values.Look(ref inked, "osInked");
            Scribe_Values.Look(ref breathed, "osBreathed");
            Scribe_Values.Look(ref madeOn, "osMadeOn");
        }

        // A named dish says so wherever it is labelled.
        public override string TransformLabel(string label)
        {
            if (glazed) label = "miso-glazed " + label;       // MISO-GLAZED FISH
            if (restless) label = "restless " + label;        // THE MIMIC ON THE PLATE
            if (inked) label = "ink-black " + label;          // INK
            if (breathed) label = "ambergris-breathed " + label;      // THE SLICK IN THE SOUP
            return name.NullOrEmpty() ? label : label + " \"" + name + "\"" + (cook.NullOrEmpty() ? "" : " by " + cook);
        }

        // Dishes of different fish are different dishes, and a plate taken off a stack is of the stack's fish.
        public override bool AllowStackWith(Thing other)
        {
            CompDish o = other == null ? null : other.TryGetComp<CompDish>();
            return o != null && o.fish == fish && o.name == name && o.cook == cook && o.grade == grade && o.released == released && o.glazed == glazed && o.restless == restless && o.inked == inked && o.breathed == breathed && o.straggler == straggler;
        }

        public override void PostSplitOff(Thing piece)
        {
            base.PostSplitOff(piece);
            CompDish o = piece == null ? null : piece.TryGetComp<CompDish>();
            if (o != null) { o.fish = fish; o.live = live; o.name = name; o.cook = cook; o.grade = grade; o.age = age; o.boat = boat; o.released = released; o.glazed = glazed; o.restless = restless; o.inked = inked; o.breathed = breathed; o.madeOn = madeOn; o.straggler = straggler; }
        }

        // FRESHNESS ON THE PLATE: a stack is as fresh as the oldest plate put on it, and live only if all were.
        public override void PreAbsorbStack(Thing otherStack, int count)
        {
            base.PreAbsorbStack(otherStack, count);
            CompDish o = otherStack == null ? null : otherStack.TryGetComp<CompDish>();
            if (o == null) return;
            if (!o.live) live = false;
            if (!o.boat) boat = false;
            if (age >= 0f && (o.age < 0f || o.age > age)) age = o.age;
        }

        // "live mackerel", "mackerel landed that day", "two-day-old cod".
        public string MadeOf()
        {
            if (fish == null) return null;
            if (live) return "live " + fish.label;
            if (boat) return fish.label + " straight off the boat";
            if (age < 0f) return fish.label;
            int days = Mathf.FloorToInt(age);
            if (days <= 0) return fish.label + " landed that day";
            if (days == 1) return "day-old " + fish.label;
            string[] n = { "", "", "two", "three", "four", "five", "six", "seven", "eight", "nine" };
            return (days < n.Length ? n[days] : days.ToString()) + "-day-old " + fish.label;
        }

        public QualityCategory Quality
        {
            get
            {
                CompQuality q = parent.TryGetComp<CompQuality>();
                return q == null ? QualityCategory.Normal : q.Quality;
            }
        }

        // RESERVED FOR THE BAR: is this plate kept from the colony's own meals?
        public bool Reserved { get { return !name.NullOrEmpty() && !released; } }

        public override IEnumerable<Gizmo> CompGetGizmosExtra()
        {
            foreach (Gizmo g in base.CompGetGizmosExtra()) yield return g;
            if (name.NullOrEmpty() || parent.Faction != null && parent.Faction != Faction.OfPlayer) yield break;
            yield return new Command_Toggle
            {
                defaultLabel = "Reserved for the bar",
                defaultDesc = "A named dish is kept for the bar: the colony's own people and animals will not take it for a meal. Untick to release this one to the colony's table. It can be eaten on a direct order either way.",
                icon = parent.def.uiIcon ?? BaseContent.BadTex,
                isActive = () => !released,
                toggleAction = delegate { released = !released; }
            };
        }

        public override void PostIngested(Pawn ingester)
        {
            base.PostIngested(ingester);
            try { Dishes.Ate(ingester, parent, Quality, Props.signature); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] eating a dish: " + e, 81223360); }
            try { PitFeast.Ate(ingester, parent); }       // EATING THE PIT'S RARE ONES (PitFeast.cs)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] eating a rare one of the pit: " + e, 81223989); }
            // LOST DISHES: a named dish eaten at home was never served (a bar does not have its plates eaten: it
            // takes them off the stock itself, so this is only ever somebody's dinner).
            try
            {
                BarWorld w = name.NullOrEmpty() ? null : BarWorld.Get;
                if (straggler && ingester != null && ingester.Faction == Faction.OfPlayer)      // STAFF EAT THE STRAGGLERS: the staff's, not lost
                {
                    if (ingester.Spawned) MoteMaker.ThrowText(ingester.DrawPos, ingester.Map, "The last of \"" + name + "\"", new Color(0.9f, 0.85f, 0.6f), 3.5f);
                    w = null;
                }
                if (w != null && ingester != null) w.Lost(name, "eaten by " + ingester.LabelShort);
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lost dish eaten: " + e, 81223469); }
        }

        // LOST DISHES: and one that rotted away on a shelf was never served either.
        public override void PostDestroy(DestroyMode mode, Map previousMap)
        {
            base.PostDestroy(mode, previousMap);
            try
            {
                if (name.NullOrEmpty() || mode != DestroyMode.Vanish) return;
                CompRottable rot = parent.TryGetComp<CompRottable>();
                if (rot == null || rot.PropsRot == null || rot.RotProgress < rot.PropsRot.TicksToRotStart) return;
                BarWorld w = BarWorld.Get;
                if (w != null) w.Lost(name, "left to rot");
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a lost dish rotted: " + e, 81223470); }
        }

        public override string CompInspectStringExtra()
        {
            QualityCategory q = Quality;
            string called = name.NullOrEmpty() ? "" : "Known as \"" + name + "\". A sushi bar that serves it is talked of. " + (released ? "Released to the colony's table." : "Reserved for the bar: the colony will not eat it unasked.") + "\n";
            string made = called + (fish == null ? "" : "Made of " + MadeOf() + (BarProgress.IsFishOfDay(fish) ? " (the fish of the day)" : "") + ".\n");
            // TWO QUALITIES: the dish's own (the cook, the freshness, the season) and its meat's (the rarity and kill of
            // what it was cut from). Each moves nutrition, price and mood on its own.
            made += "Dish quality: " + q.GetLabel() + " (nutrition x" + Dishes.NutritionFactor(q).ToString("0.##") + ", price x" + Dishes.PriceFactor(q).ToString("0.##") + ", mood " + Dishes.MoodText(q, Props.signature) + " when eaten).\n";
            int g = FishGrade.Clamp(grade);
            made += "Meat quality: " + FishGrade.GradeLabel(g) + " (nutrition x" + Dishes.MeatNutrition(g).ToString("0.##") + ", price x" + Dishes.MeatPrice(g).ToString("0.##") + (Dishes.MeatMood(g) > 0 ? ", mood +" + Dishes.MeatMood(g) + " more" : "") + ").";
            if (g >= FishGrade.Epic) made += "\nA sushi bar charges more for it, and its diners say so.";
            return made;
        }
    }

    // Quality on a dish: a little more to eat, a great deal more to sell. The dish's own quality and its meat's are
    // two factors, one after the other.
    public class StatPart_DishQuality : StatPart
    {
        public bool price;

        float DishFactor(CompDish d) { return d == null ? 1f : price ? Dishes.PriceFactor(d.Quality) : Dishes.NutritionFactor(d.Quality); }
        float MeatFactor(CompDish d) { return d == null ? 1f : price ? Dishes.MeatPrice(d.grade) : Dishes.MeatNutrition(d.grade); }

        static CompDish Of(StatRequest req) { return !req.HasThing || req.Thing == null ? null : req.Thing.TryGetComp<CompDish>(); }

        public override void TransformValue(StatRequest req, ref float val)
        {
            CompDish d = Of(req);
            if (d != null) val *= DishFactor(d) * MeatFactor(d) * (d.inked ? 1.25f : 1f);      // INK: a quarter more
        }

        public override string ExplanationPart(StatRequest req)
        {
            CompDish d = Of(req);
            if (d == null) return null;
            float a = DishFactor(d), b = MeatFactor(d);
            string s = null;
            if (a != 1f) s = "Dish quality (" + d.Quality.GetLabel() + "): x" + a.ToString("0.##");
            if (d.inked) s = (s == null ? "" : s + "\n") + "Squid ink: x1.25";
            if (b != 1f) s = (s == null ? "" : s + "\n") + "Meat quality (" + FishGrade.GradeLabel(FishGrade.Clamp(d.grade)) + "): x" + b.ToString("0.##");
            return s;
        }
    }

    // The patch is kept apart from Dishes: that class sets itself up when the game has loaded its defs, and must not
    // be woken before then (the mod's constructor, which calls this, runs much earlier).
    public static class Cooking
    {
        static bool patched;

        public static void Patch(Harmony h, List<string> notes)
        {
            if (patched) return;
            patched = true;
            try
            {
                MethodInfo make = AccessTools.Method(typeof(GenRecipe), "MakeRecipeProducts");
                if (make != null) { h.Patch(make, null, new HarmonyMethod(typeof(Cooking), "MakeProducts_Post")); notes.Add("cooking: fish tiers and freshness set a dish's quality"); }
                else notes.Add("cooking: GenRecipe.MakeRecipeProducts was not found, so a dish's quality comes from the cook alone");
            }
            catch (Exception e) { Log.Error("[Open Seas] the cooking setup: " + e); notes.Add("cooking: FAILED"); }
            try
            {
                MethodInfo says = AccessTools.Method(typeof(CompRottable), "CompInspectStringExtra");
                if (says != null) { h.Patch(says, null, new HarmonyMethod(typeof(Cooking), "RotInspect_Post")); notes.Add("cooking: fish in a tank or an ice box say so when selected"); }
                else notes.Add("cooking: CompRottable.CompInspectStringExtra was not found, so fish in a tank or ice box do not say so");
            }
            catch (Exception e) { Log.Error("[Open Seas] the ice box's inspect line: " + e); }
            try
            {
                // RESERVED FOR THE BAR
                MethodInfo will = null;
                foreach (MethodInfo m in typeof(FoodUtility).GetMethods(BindingFlags.Public | BindingFlags.NonPublic | BindingFlags.Static))
                {
                    if (m.Name != "WillEat") continue;
                    ParameterInfo[] ps = m.GetParameters();
                    if (ps.Length >= 2 && ps[0].ParameterType == typeof(Pawn) && ps[1].ParameterType == typeof(Thing)) { will = m; break; }
                }
                if (will != null) { h.Patch(will, null, new HarmonyMethod(typeof(Cooking), "WillEat_Post")); notes.Add("cooking: named dishes are reserved for the bar"); }
                else notes.Add("cooking: FoodUtility.WillEat was not found, so named dishes are not kept from the colony's own meals");
            }
            catch (Exception e) { Log.Error("[Open Seas] reserving named dishes: " + e); }
            try { FisherEye.Patch(h, notes); }           // FISHER'S EYE (FisherEye.cs)
            catch (Exception e) { Log.Error("[Open Seas] the fisher's eye patch: " + e); }
            try { SeasonBills.Patch(h, notes); }         // SEASON FILTER ON BILLS (SeasonBills.cs)
            catch (Exception e) { Log.Error("[Open Seas] the season box on bills: " + e); }
        }

        // RESERVED FOR THE BAR: the colony's own do not choose a reserved named dish for a meal.
        static void WillEat_Post(Pawn __0, Thing __1, ref bool __result)
        {
            if (!__result || __0 == null || __1 == null) return;
            try
            {
                if (__0.Faction != Faction.OfPlayer && !__0.IsPrisonerOfColony) return;
                CompDish d = __1.TryGetComp<CompDish>();
                if (d != null && d.Reserved) __result = false;
                else if ((d == null || !d.released) && Building_SushiBar.MasterKept(__1)) __result = false;      // RESERVE THE MASTERWORKS (SushiBar.cs)
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] reserved for the bar: " + e, 81223590); }
        }

        // THE ICE BOX SAYS SO. After the game has written a rotting thing's lines on the inspect pane, one more is
        // added for a thing the mod is keeping: "Live" for a fish whose rot is held below nothing (in a tank, or just
        // out of one), and "On ice" for anything lying in an ice box. Only spawned things are looked at.
        static void RotInspect_Post(CompRottable __instance, ref string __result)
        {
            try
            {
                Thing t = __instance == null ? null : __instance.parent;
                if (t == null || !t.Spawned || t.Map == null) return;
                string line = null;
                Building under = t.Position.GetFirstBuilding(t.Map);
                string where = under == null ? null : under.def.defName;
                if (FishTiers.Live(t))
                    line = where == "OS_FishTank" || where == BarProgress.ShowTankName ? "Live: swimming in the tank. It does not age here." : "Live: just out of the tank. A dish of nothing but live fish is a step better.";
                else if (where == "OS_IceBox")
                    line = t.def.defName == IceCutting.BlockName ? "In the ice box: melts at half the pace here." : BarProgress.Iced(under) ? "On cut ice: keeps four times as long here, while the ice lasts." : "On ice: keeps twice as long here. With a block of cut ice in the box it would be four times.";
                if (line == null) line = IceCutting.IceHouseLine(t);
                string season = SeasonOf(t);
                if (season != null) line = line == null ? season : line + "\n" + season;
                if (line == null) return;
                __result = __result.NullOrEmpty() ? line : __result.TrimEndNewlines() + "\n" + line;
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] saying a fish is on ice: " + e, 81223429); }
        }

        // SEASON ON THE FISH. The same postfix adds, for a raw fish that has a season (FishTiers.BestSeason), its
        // tier and where it stands now on this map: at its best (a dish of it a step finer), out of season (a step
        // worse), or neither, with the season it is best in. So the cook can choose at the shelf without the board.
        // It is on the inspect pane only: the label is left alone, since every list in the game draws labels.
        static readonly string[] seasonNames = { "spring", "summer", "autumn", "winter" };
        static string SeasonOf(Thing t)
        {
            int tier = FishTiers.Of(t.def);
            if (tier < 0) return null;
            int best = FishTiers.BestSeason(t.def);
            string kind = FishTiers.Label(tier).CapitalizeFirst() + " fish";
            if (best < 0) return kind + ". It has no season.";
            int now = BarProgress.SeasonIndex(t.Map);
            int s = now < 0 ? 0 : FishTiers.InSeason(t.def, now);
            string when = seasonNames[best % 4];
            if (s > 0) return kind + ". In season now (" + when + "): a dish of it is a step finer.";
            if (s < 0) return kind + ". Out of season: a dish of it is a step worse. Best in " + when + ".";
            return kind + ". Best in " + when + (now < 0 ? " (this place has no seasons to speak of)." : ".");
        }

        // After the game has made a recipe's products (and given each a quality from the cook's skill): a dish's
        // quality is moved by what went into it. The products come as a sequence that has not been walked yet, so it
        // is walked here and handed on.
        static IEnumerable<Thing> MakeProducts_Post(IEnumerable<Thing> __result, List<Thing> ingredients, object[] __args)
        {
            if (__result == null) yield break;
            bool dish = false;
            Pawn cook = null;
            if (__args != null)
                for (int i = 0; i < __args.Length; i++) { cook = __args[i] as Pawn; if (cook != null) break; }
            foreach (Thing product in __result)
            {
                Thing t = product;
                // SEA SPECIALTIES: the one bill's dish becomes the specialty of the creature it was made of
                if (t != null && Specialties.Pattern != null && t.def == Specialties.Pattern)
                {
                    try { Thing s = Specialties.Swap(t, ingredients); if (s != null) t = s; }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] cooking a sea specialty: " + e, 81223741); }
                }
                // IMAGINED DISHES (PitImagine.cs): the tier's pattern becomes the dish of the creature it was made of
                if (t != null && PitDishes.IsPattern(t.def))
                {
                    try { Thing s = PitDishes.Swap(t, ingredients); if (s != null) t = s; }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] cooking an imagined dish: " + e, 81223964); }
                }
                if (t != null)
                {
                    try { Dishes.Judge(t, ingredients, cook == null ? null : cook.MapHeld); if (Dishes.IsDish(t.def)) { dish = true; Building_SushiBar.SteadyDish(t, cook); Signed(t, cook); CompDish made = t.TryGetComp<CompDish>(); if (made != null && cook != null) { made.madeBy = cook.LabelShort; try { Building_SushiBar.DishCooked(cook); } catch (Exception) { } try { if (cook.MapHeld != null) made.madeOn = "day " + (GenLocalDate.DayOfYear(cook.MapHeld) + 1) + " of the year " + GenLocalDate.Year(cook.MapHeld); } catch (Exception) { } } try { if (made != null) Grudge.Cooked(made.fish, cook); } catch (Exception ge) { Log.ErrorOnce("[Open Seas] the grudge's count: " + ge, 81223812); } try { BarWorld.KitchenTalk(t, cook); } catch (Exception ke) { Log.ErrorOnce("[Open Seas] kitchen talk: " + ke, 81223920); } } }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] judging a dish: " + e, 81223361); }
                    try { HouseLabel.Mark(t, cook == null ? null : cook.MapHeld); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the house label: " + e, 81223528); }
                    try { if (cook != null && t.def.defName == "OS_StaffMeal") Building_SushiBar.StaffCooked(cook); }       // SECOND HELPING
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] a second helping, the cook: " + e, 81223738); }
                    try { if (cook != null && t.def.defName == Cooking.StockName) LeviathanSea.StockSimmered(t, cook.MapHeld); }      // THE SLICK IN THE SOUP
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the slick in the soup, the stock: " + e, 81223887); }
                    try { Picked.Carry(t, ingredients); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] picked this morning: " + e, 81223519); }
                }
                yield return t;
            }
            if (!dish) yield break;
            Thing scraps = null;
            try { scraps = Scraps(ingredients); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping the trimmings: " + e, 81223392); }
            if (scraps != null) yield return scraps;
            Thing frame = null;
            try { frame = Frame(ingredients); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] keeping the bones: " + e, 81223446); }
            if (frame != null) yield return frame;
        }

        // Cutting fine fish for a dish leaves trimmings: the better the best fish in it, the more of them (one for fine,
        // two for rare, three for legendary; common fish leave none worth keeping). They come off the board with the dish.
        // A dish that has just been given a name is signed by its cook, and the cook is glad of it.
        static void Signed(Thing dish, Pawn cook)
        {
            if (cook == null || dish == null) return;
            CompDish cd = dish.TryGetComp<CompDish>();
            if (cd == null || cd.name.NullOrEmpty() || !cd.cook.NullOrEmpty()) return;
            cd.cook = cook.LabelShort;
            BarWorld w = BarWorld.Get;
            int count = w == null ? 0 : w.Named(cook);
            if (cook.needs != null && cook.needs.mood != null)
            {
                ThoughtDef glad = DefDatabase<ThoughtDef>.GetNamedSilentFail(count > 0 && count % 5 == 0 ? "OS_MasterOfTheBoard" : "OS_NamedADish");
                if (glad != null) cook.needs.mood.thoughts.memories.TryGainMemory(glad);
            }
            if (count > 0 && count % 5 == 0 && cook.Faction == Faction.OfPlayer)
                Messages.Message(cook.LabelShort + " has now made " + count + " dishes fine enough to be given a name. The latest is " + dish.Label + ".", new LookTargets(cook), MessageTypeDefOf.PositiveEvent, false);
        }

        public const string ScrapsName = "OS_FishScraps";
        public const string FrameName = "OS_FishFrame";

        // BONES. Whatever fish goes into a dish, its frame is left on the board: head, backbone and tail with the meat
        // that would not come off. Fine fish and better always leave one worth keeping, common fish half the time. A
        // pot will take five frames where it takes ten trimmings (OS_SimmerFrames), and a frame salted and grilled
        // (OS_GrillFrames, OS_Dish_GrilledFrame) is the cheapest plate a bar can sell: paupers reach for it, and nobody
        // else will while there is anything better (where Building_SushiBar picks a diner's plate).
        static Thing Frame(List<Thing> ingredients)
        {
            if (ingredients == null) return null;
            int best = -1;
            for (int i = 0; i < ingredients.Count; i++)
                if (ingredients[i] != null && !FishTiers.IsSashimi(ingredients[i].def)) best = Mathf.Max(best, FishTiers.Of(ingredients[i].def));
            if (best < 0 || (best < FishTiers.Fine && !Rand.Chance(0.5f))) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(FrameName);
            return def == null ? null : ThingMaker.MakeThing(def);
        }
        public const string StockName = "OS_FishStock";        // a pot of it in a stew makes the stew a step finer

        static Thing Scraps(List<Thing> ingredients)
        {
            if (ingredients == null) return null;
            int best = -1;
            for (int i = 0; i < ingredients.Count; i++)
                if (ingredients[i] != null) best = Mathf.Max(best, FishTiers.Of(ingredients[i].def));
            if (best < FishTiers.Fine) return null;
            ThingDef def = DefDatabase<ThingDef>.GetNamedSilentFail(ScrapsName);
            if (def == null) return null;
            Thing t = ThingMaker.MakeThing(def);
            t.stackCount = best;
            return t;
        }
    }

    [StaticConstructorOnStartup]
    public static class Dishes
    {
        static readonly float[] nutrition = { 0.8f, 0.9f, 1f, 1.08f, 1.16f, 1.26f, 1.4f };
        static readonly float[] price = { 0.6f, 0.8f, 1f, 1.25f, 1.6f, 2.2f, 3.5f };
        static readonly int[] mood = { -8, -3, 3, 6, 9, 13, 18 };
        static Dishes()
        {
            try { Init(); }
            catch (Exception e) { Log.Error("[Open Seas] setting up the dishes: " + e); }
        }

        public static float NutritionFactor(QualityCategory q) { return nutrition[Mathf.Clamp((int)q, 0, 6)]; }
        public static float PriceFactor(QualityCategory q) { return price[Mathf.Clamp((int)q, 0, 6)]; }
        public static int Mood(QualityCategory q, bool signature) { int m = mood[Mathf.Clamp((int)q, 0, 6)]; return signature && m > 0 ? Mathf.RoundToInt(m * 1.5f) : m; }
        public static string MoodText(QualityCategory q, bool signature) { int m = Mood(q, signature); return (m > 0 ? "+" : "") + m; }

        // MEAT QUALITY (CompDish.grade, the rarity and kill of what it was cut from: FishGrade, common to legendary).
        // Apart from the dish's own quality, and on top of it.
        static readonly float[] meatNutrition = { 1f, 1f, 1f, 1.05f, 1.1f, 1.18f, 1.3f };
        static readonly float[] meatPrice = { 1f, 1f, 1f, 1.2f, 1.45f, 1.9f, 2.8f };
        static readonly int[] meatMood = { 0, 0, 0, 1, 2, 4, 6 };
        public static float MeatNutrition(int g) { return meatNutrition[FishGrade.Clamp(g)]; }
        public static float MeatPrice(int g) { return meatPrice[FishGrade.Clamp(g)]; }
        public static int MeatMood(int g) { return meatMood[FishGrade.Clamp(g)]; }

        // (the sea specialties' pattern is not a dish of its own: it is always swapped for one as it is made)
        public static bool IsDish(ThingDef d) { return d != null && d.defName != Specialties.PatternName && d.HasComp(typeof(CompDish)); }

        // Every fish there is goes into the recipes that take fish, and the two stats learn about dishes.
        static void Init()
        {
            List<ThingDef> fish = FishTiers.AllFish;
            int recipes = 0;
            List<ThingDef> seaMeat = FishGrade.SeaMeats;
            foreach (RecipeDef r in DefDatabase<RecipeDef>.AllDefsListForReading)
            {
                if (r == null || r.defName == null || !r.defName.StartsWith("OS_Dish_") || r.defName.StartsWith("OS_Dish_Signature")) continue;
                if (r.defName == Specialties.RecipeName)
                {
                    // SEA SPECIALTIES: exactly the meats and fish that have a dish (Specialties.cs fills it before the
                    // defs are resolved; this is in case that did not take)
                    List<ThingDef> own = Specialties.Ingredients;
                    for (int i = 0; i < own.Count; i++)
                    {
                        if (r.ingredients != null && r.ingredients.Count > 0 && r.ingredients[0].filter != null) r.ingredients[0].filter.SetAllow(own[i], true);
                        if (r.fixedIngredientFilter != null) r.fixedIngredientFilter.SetAllow(own[i], true);
                        if (r.defaultIngredientFilter != null) r.defaultIngredientFilter.SetAllow(own[i], true);
                    }
                    continue;
                }
                recipes++;
                // the first ingredient is the fish
                if (r.ingredients != null && r.ingredients.Count > 0 && r.ingredients[0].filter != null)
                    for (int i = 0; i < fish.Count; i++) r.ingredients[0].filter.SetAllow(fish[i], true);
                for (int i = 0; i < fish.Count; i++)
                {
                    if (r.fixedIngredientFilter != null) r.fixedIngredientFilter.SetAllow(fish[i], true);
                    if (r.defaultIngredientFilter != null) r.defaultIngredientFilter.SetAllow(fish[i], true);
                }
                // and the meat of the sea's other creatures: shark, crab, walrus, whale (FishGrade.SeaMeats)
                if (r.ingredients != null && r.ingredients.Count > 0 && r.ingredients[0].filter != null)
                    for (int i = 0; i < seaMeat.Count; i++) r.ingredients[0].filter.SetAllow(seaMeat[i], true);
                for (int i = 0; i < seaMeat.Count; i++)
                {
                    if (r.fixedIngredientFilter != null) r.fixedIngredientFilter.SetAllow(seaMeat[i], true);
                    if (r.defaultIngredientFilter != null) r.defaultIngredientFilter.SetAllow(seaMeat[i], true);
                }
            }
            AddPart(StatDefOf.MarketValue, true);
            AddPart(StatDefOf.Nutrition, false);
            try { StatPart_PitTickTimer.Add(); }      // a tick crab timer by the stove (PitClock.cs, round 1321)
            catch (Exception e) { Log.Error("[Open Seas] the tick timer stat: " + e); }
            try { StatPart_PitMegalodonTooth.Add(); }      // a megalodon's tooth by the butcher's block (PitMegalodonTooth.cs, round 1641)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the megalodon's tooth stat: " + e, 81237980); }
            try { StatPart_FameScroll.Add(); }
            catch (Exception e) { Log.Warning("[Open Seas] the scroll of names: " + e.Message); }
            try { StatPart_RunnerUp.Add(); }        // THE RUNNER-UP (SushiBar.cs)
            catch (Exception e) { Log.Warning("[Open Seas] the runner-up: " + e.Message); }
            try { StatPart_PitBoots.Add(); }        // WEIGHTED BOOTS (PitBoots.cs, round 1211)
            catch (Exception e) { Log.Warning("[Open Seas] weighted boots: " + e.Message); }
            try { StatPart_PitBountyBoard.Add(); }  // THE BOUNTY BOARD (PitBountyBoard.cs, round 1246)
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bounty board's beauty: " + e, 81224464); }
            int[] n = new int[4];
            for (int i = 0; i < fish.Count; i++) { int t = FishTiers.Of(fish[i]); if (t >= 0 && t < 4) n[t]++; }
            Log.Message("[Open Seas] cooking: " + fish.Count + " kinds of fish (" + n[0] + " common, " + n[1] + " fine, " + n[2] + " rare, " + n[3] + " legendary) and " + seaMeat.Count + " kinds of sea meat in " + recipes + " recipes.");
        }

        static void AddPart(StatDef stat, bool isPrice)
        {
            if (stat == null) return;
            if (stat.parts == null) stat.parts = new List<StatPart>();
            for (int i = 0; i < stat.parts.Count; i++) if (stat.parts[i] is StatPart_DishQuality) return;
            var p = new StatPart_DishQuality();
            p.price = isPrice;
            p.parentStat = stat;
            stat.parts.Add(p);
        }

        // The cook's own result, moved by the fish: a tier better than fine lifts it, fish going off drags it down, and
        // the tier caps it.
        public static void Judge(Thing dish, List<Thing> ingredients) { Judge(dish, ingredients, null); }

        // map: where it was cooked, for the season; null if not known.
        public static void Judge(Thing dish, List<Thing> ingredients, Map map)
        {
            if (dish == null || !IsDish(dish.def) || ingredients == null) return;
            CompQuality cq = dish.TryGetComp<CompQuality>();
            if (cq == null) return;
            SellThrough.Made(dish);
            float tierSum = 0f, freshSum = 0f, weight = 0f, mainW = 0f;
            ThingDef main = null;
            bool allLive = true;
            int best = -1;
            for (int i = 0; i < ingredients.Count; i++)
            {
                Thing ing = ingredients[i];
                if (ing == null) continue;
                int t = FishTiers.Of(ing.def);
                if (t < 0 && FishGrade.IsSeaMeat(ing.def)) t = FishTiers.Common;      // the meat of a sea creature counts as common fish
                if (t < 0) continue;
                float w = Mathf.Max(1, ing.stackCount);
                tierSum += t * w; freshSum += FishTiers.Freshness(ing) * w; weight += w;
                if (w > mainW) { mainW = w; main = ing.def; }
                if (!FishTiers.Live(ing)) allLive = false;
                CompFishGrade odd = ing.TryGetComp<CompFishGrade>();        // THE MIMIC ON THE PLATE
                if (odd != null && dish.TryGetComp<CompDish>() != null && (odd.look == FishGrade.Phantom || Counterparts.Has(odd.look, Counterparts.Regenerates))) dish.TryGetComp<CompDish>().restless = true;
                if (t > best) best = t;
            }
            if (weight <= 0f) return;
            CompDish dishComp = dish.TryGetComp<CompDish>();
            if (dishComp != null)
            {
                dishComp.fish = main; dishComp.live = allLive;
                // FRESHNESS ON THE PLATE: how long landed the oldest of its main fish was
                float oldest = 0f;
                for (int i = 0; i < ingredients.Count; i++)
                {
                    Thing ing = ingredients[i];
                    if (ing == null || ing.def != main) continue;
                    CompRottable rot = ing.TryGetComp<CompRottable>();
                    if (rot != null && rot.RotProgress / 60000f > oldest) oldest = rot.RotProgress / 60000f;
                }
                dishComp.age = oldest;
                dishComp.boat = !allLive && oldest < 1f / 24f;        // CATCH OF THE HOUR
            }
            int tier = Mathf.RoundToInt(tierSum / weight);
            float fresh = freshSum / weight;
            int q = (int)cq.Quality;
            if (tier >= FishTiers.Legendary) q += 2; else if (tier == FishTiers.Rare) q += 1;
            if (fresh < 0.2f) q -= 2; else if (fresh < 0.5f) q -= 1; else if (fresh > 0.9f && Rand.Chance(0.35f)) q += 1;
            if (allLive) q += 1;                 // cut from a fish that was swimming a moment ago
            // MEAT QUALITY: what grade of fish or meat went into it (FishGrade.cs). It is the dish's second quality,
            // kept on the dish and not folded into the cook's.
            float specimen = FishGrade.MeanGrade(ingredients);
            if (dishComp != null) dishComp.grade = FishGrade.Clamp(Mathf.RoundToInt(specimen));
            if (map != null) q += FishTiers.InSeason(main, BarProgress.SeasonIndex(map));       // at its best, or poor
            q = Mathf.Clamp(q, 0, (int)FishTiers.Cap(tier));
            // made with stock: one step finer than this fish could otherwise be
            for (int i = 0; i < ingredients.Count; i++)
            {
                if (ingredients[i] == null) continue;
                string dn = ingredients[i].def.defName;
                if (dn == Ink.InkName && dishComp != null) dishComp.inked = true;          // INK
                bool miso = dn == Building_SushiBar.MisoName || dn == Building_SushiBar.AgedMisoName;      // MISO-GLAZED FISH
                if (miso && dishComp != null) dishComp.glazed = true;
                if (dn == Cooking.StockName && map != null)
                {
                    try { if (LeviathanSea.Breathe(map)) { q = Mathf.Min(q + 1, (int)QualityCategory.Legendary); if (dishComp != null) dishComp.breathed = true; } }      // THE SLICK IN THE SOUP
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] the slick in the soup, the stew: " + e, 81223888); }
                }
                if (dn == Cooking.StockName || miso) { q = Mathf.Min(q + 1, (int)QualityCategory.Legendary); break; }
            }
            if (q != (int)cq.Quality) cq.SetQuality((QualityCategory)q, ArtGenerationContext.Colony);
            if (dishComp != null && q >= (int)QualityCategory.Masterwork && dishComp.name.NullOrEmpty()) dishComp.name = Name();
        }

        // A name for a dish fine enough to have one, as a work of art has: "The Quiet Tide", "Nine Lanterns".
        static readonly string[] nameFirst = { "Quiet", "Last", "Drowned", "Silver", "Winter", "Patient", "Hidden", "Morning", "Salt", "Lantern", "Pale", "Red", "Sleeping", "Thousand-Year", "Unhurried", "Black", "Glass", "Homeward", "Distant", "First" };
        static readonly string[] nameSecond = { "Tide", "Moon", "Harbour", "Current", "Reef", "Pearl", "Storm", "Garden", "Wave", "Lantern", "Shoal", "Deep", "Shore", "Blossom", "Mist", "Bell", "Knife", "Wake", "Rain", "Crossing" };
        static readonly string[] nameCount = { "Three", "Five", "Seven", "Nine", "A Hundred" };

        public static string Name()
        {
            string a = nameFirst.RandomElement(), b = nameSecond.RandomElement();
            if (a == b) b = "Sea";
            if (Rand.Chance(0.2f)) return nameCount.RandomElement() + " " + b + "s";
            return "The " + a + " " + b;
        }

        // ---- eating one
        // meat: the meat quality when there is no dish in hand (a plate eaten at the bar); -1 to read it off the dish
        public static void Ate(Pawn p, Thing dish, QualityCategory q, bool signature, int meat = -1)
        {
            if (p == null || p.needs == null || p.needs.mood == null || p.needs.mood.thoughts == null) return;
            ThoughtDef def = DefDatabase<ThoughtDef>.GetNamedSilentFail(signature ? "OS_AteSignatureDish" : "OS_AteDish");
            if (def == null || def.stages == null) return;
            int stage = Mathf.Clamp((int)q, 0, def.stages.Count - 1);
            Thought_Memory m = ThoughtMaker.MakeThought(def, stage);
            if (m != null) p.needs.mood.thoughts.memories.TryGainMemory(m, null);
            // MEAT QUALITY: fine meat is a pleasure of its own, whoever cooked it
            CompDish d = dish == null ? null : dish.TryGetComp<CompDish>();
            int g = meat >= 0 ? FishGrade.Clamp(meat) : d == null ? FishGrade.Common : FishGrade.Clamp(d.grade);
            if (g <= FishGrade.Common) return;
            ThoughtDef fine = DefDatabase<ThoughtDef>.GetNamedSilentFail("OS_AteFineMeat");
            if (fine == null || fine.stages == null) return;
            Thought_Memory f = ThoughtMaker.MakeThought(fine, Mathf.Clamp(g - FishGrade.Uncommon, 0, fine.stages.Count - 1));
            if (f != null) p.needs.mood.thoughts.memories.TryGainMemory(f, null);
        }
    }
}
