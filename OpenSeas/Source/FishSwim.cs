// SWIMMING FISH: every fish that can be caught also swims.
//
// There is one kind of animal, OS_Fish ("fish"), and each one of it IS some fish that can be caught: a tuna, a
// cod, whatever the game and its mods have (FishTiers.AllFish, sashimi excepted). Which fish it is, is chosen
// when it first comes onto a map (Pick): from the fish this map's waters list as a catch if there are any, the
// commoner tiers far more often than the rare. Nothing is listed by hand, so another mod's fish swim too.
//
//  - Its name is the fish's name ("tuna"), in labels and messages.
//  - Its picture is the fish item's own picture, put in place of the kind's plain one where the pawn's body is
//    drawn (FishGrade.Part_Post asks Base), and its specimen's look is painted over that as for any creature.
//  - It is a specimen like any sea creature (FishGrade.cs gives it a grade when it spawns).
//  - Butchered, it gives that fish and nothing else: no meat, no leather. How many follows its meat amount
//    (so its grade, and the butcher's skill), and the fish carry the creature's grade and look.
//  - A shoal is all one fish (those that arrive in the same tick are the same kind). A prize or legendary one
//    is announced when it comes up, and the catch board lists what is swimming now (SwimmingLine).
//  - It comes up with the rest of the sea's life (SeaLife.cs lists the kind as common; Surfacing.cs spawns it
//    in shoals of two to four) and goes down again after a while.
//
// The kind, its race and the hediff are in Source/staged/files/Defs/Cooking.xml. The race borrows the snake's
// body, the nearest thing in the game to a fish's. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class FishSwim
    {
        public const string KindName = "OS_Fish";

        static readonly object gate = new object();
        static readonly Dictionary<int, Material> baseMats = new Dictionary<int, Material>();
        static Material placeholder;
        static bool placeholderAsked;

        // The kind's own plain picture: the only material that is ever swapped for a fish's.
        public static Material Placeholder { get { return placeholder; } }

        // The fish's picture for this pawn, or null. Safe to call from the threads that prepare pawns for drawing.
        public static Material Base(int id)
        {
            lock (gate)
            {
                Material m;
                return baseMats.TryGetValue(id, out m) ? m : null;
            }
        }

        // Main thread only: remember which picture this fish is drawn with.
        public static void Note(FishPawn p)
        {
            if (p == null) return;
            try
            {
                if (!placeholderAsked)
                {
                    placeholderAsked = true;
                    PawnKindDef k = DefDatabase<PawnKindDef>.GetNamedSilentFail(KindName);
                    if (k != null && k.lifeStages != null && k.lifeStages.Count > 0 && k.lifeStages[0].bodyGraphicData != null)
                        placeholder = k.lifeStages[0].bodyGraphicData.Graphic.MatSingle;
                }
                Material m = p.fish == null || p.fish.graphic == null ? null : p.fish.graphic.MatSingle;
                lock (gate)
                {
                    if (m == null) baseMats.Remove(p.thingIDNumber);
                    else baseMats[p.thingIDNumber] = m;
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] a swimming fish's picture: " + e, 81223499); }
        }

        // Which fish a new one is. The waters' own fish if this map has any; the commoner, the likelier.
        // A shoal is one kind of fish: those that come onto the same map in the same tick are the same fish.
        static ThingDef shoalFish;
        static int shoalTick = -1, shoalMap = -1;

        public static ThingDef Pick(Map map)
        {
            int now = Find.TickManager.TicksGame;
            if (shoalFish != null && map != null && shoalTick == now && shoalMap == map.uniqueID) return shoalFish;
            ThingDef picked = PickFresh(map);
            shoalFish = picked; shoalTick = now; shoalMap = map == null ? -1 : map.uniqueID;
            return picked;
        }

        // What is swimming on this map now, for the catch board: "tuna x3 (one of them legendary, rainbow), cod x2".
        public static string SwimmingLine(Map map)
        {
            if (map == null) return null;
            var kinds = new List<ThingDef>();
            var counts = new List<int>();
            var bestGrade = new List<int>();
            var bestLook = new List<int>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.fish == null) continue;
                Hediff_FishGrade g = FishGrade.Of(f);
                int grade = g == null ? FishGrade.Ordinary : g.Grade, look = g == null ? FishGrade.Plain : g.look;
                int at = kinds.IndexOf(f.fish);
                if (at < 0) { kinds.Add(f.fish); counts.Add(1); bestGrade.Add(grade); bestLook.Add(look); }
                else { counts[at]++; if (grade > bestGrade[at]) { bestGrade[at] = grade; bestLook[at] = look; } }
            }
            if (kinds.Count == 0) return null;
            var sb = new System.Text.StringBuilder("Swimming here now: ");
            for (int i = 0; i < kinds.Count; i++)
            {
                if (i > 0) sb.Append(", ");
                sb.Append(kinds[i].label + " x" + counts[i]);
                if (bestGrade[i] >= FishGrade.Excellent) sb.Append(" (" + (counts[i] > 1 ? "one of them " : "") + FishGrade.Words(bestGrade[i], bestLook[i]) + ")");
            }
            sb.Append(".");
            return sb.ToString();
        }

        // A prize or legendary fish has come up: say so, once, when it does.
        public static void Announce(FishPawn p)
        {
            Hediff_FishGrade g = FishGrade.Of(p);
            if (g == null || g.Grade < FishGrade.Prize || p.fish == null || !p.Spawned) return;
            bool legend = g.Grade >= FishGrade.Legendary;
            Messages.Message((legend ? "A legendary " : "A prize ") + p.fish.label + " has come up (" + FishGrade.LookLabel(g.look) + "). Butchered, it is " + (legend ? "legendary" : "prize")
                + " fish for the kitchen; it will not stay at the surface long.", new LookTargets(p), MessageTypeDefOf.PositiveEvent, legend);
        }

        static ThingDef PickFresh(Map map)
        {
            var local = new List<ThingDef>();
            var any = new List<ThingDef>();
            List<ThingDef> all = FishTiers.AllFish;
            for (int i = 0; i < all.Count; i++)
            {
                ThingDef d = all[i];
                if (d == null || FishTiers.IsSashimi(d) || d.graphic == null) continue;
                any.Add(d);
                if (FishTiers.SwimsHere(d, map)) local.Add(d);
            }
            List<ThingDef> from = local.Count > 0 ? local : any;
            if (from.Count == 0) return null;
            return from.RandomElementByWeight(delegate(ThingDef d)
            {
                int tier = FishTiers.Of(d);
                return tier <= FishTiers.Common ? 6f : tier == FishTiers.Fine ? 3f : tier == FishTiers.Rare ? 1.2f : 0.3f;
            });
        }
    }

    public class FishPawn : Pawn
    {
        public ThingDef fish;       // the fish this one is; null only if there were no fish in the game to be

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Defs.Look(ref fish, "osFish");
            if (Scribe.mode == LoadSaveMode.PostLoadInit) FishSwim.Note(this);
        }

        public override void SpawnSetup(Map map, bool respawningAfterLoad)
        {
            if (fish == null)
            {
                try { fish = FishSwim.Pick(map); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] choosing what fish a fish is: " + e, 81223500); }
            }
            base.SpawnSetup(map, respawningAfterLoad);
            FishSwim.Note(this);
            if (!respawningAfterLoad)
            {
                try { FishSwim.Announce(this); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] announcing a fine fish: " + e, 81223502); }
            }
        }

        public override string LabelNoCount { get { return fish == null ? base.LabelNoCount : fish.label; } }
        public override string LabelShort { get { return fish == null ? base.LabelShort : fish.label; } }

        // Butchered, it is the fish it was: so many of them, of its own grade and look.
        public override IEnumerable<Thing> ButcherProducts(Pawn butcher, float efficiency)
        {
            if (fish == null) return base.ButcherProducts(butcher, efficiency);
            var made = new List<Thing>();
            try
            {
                int n = Mathf.Clamp(Mathf.RoundToInt(this.GetStatValue(StatDefOf.MeatAmount) * efficiency * 0.5f), 1, 40);
                Hediff_FishGrade g = FishGrade.Of(this);
                while (n > 0)
                {
                    Thing t;
                    CompFishGrade.nextGrade = g == null ? FishGrade.Ordinary : g.Grade;
                    CompFishGrade.nextLook = g == null ? FishGrade.Plain : g.look;
                    try { t = ThingMaker.MakeThing(fish); }
                    finally { CompFishGrade.nextGrade = -1; CompFishGrade.nextLook = -1; }
                    t.stackCount = Mathf.Min(n, Mathf.Max(1, fish.stackLimit));
                    n -= t.stackCount;
                    made.Add(t);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] butchering a fish: " + e, 81223501); }
            return made;
        }
    }
}
