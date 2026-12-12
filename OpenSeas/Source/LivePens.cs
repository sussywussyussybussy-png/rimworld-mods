// LIVE PENS (the user, 11 Dec: "make pens and capturing of fish come to life"). What makes each kind of cage worth
// building, and the fish in them something more than stock:
//  - WEIGHT. Every cage holds so many kilograms of fish (LiveFishPen.maxMass): a jar a few small fry, a cage a few
//    tuna, a shark pen a few sharks, a leviathan pen anything. A fish that would take a cage over its weight is not
//    let in (LiveFish.Accept_Post, Room). Live fish stack one to a stack, everywhere (LiveFish.MakeOne).
//  - TANK BEAUTY. A fish tank, a show tank, the crystal case and the lumen tank are as beautiful as the fish in them:
//    each adds a share of what it would be worth mounted on a wall (FishMounts.Score: bigger, rarer, a counterpart, a
//    pit fish), StatPart_TankFish.
//  - LIFE IN THE PEN (CompPenLife, on every cage, every 2000 ticks or so):
//     - A predator eats any fish in its cage small enough to be its prey (body size up to Prey of its own). The small
//       fish in a shark pen do not last.
//     - Big predators of too many kinds (MostSharks or more kinds of predator of body size 1 or more in one cage)
//       fight: now and then one kills another, and the dead one is thrown out over the side, a corpse beside the cage.
//     - A fish farm with more than MostKinds kinds in it breeds nothing (CompFishFarm.Breed).
//  - MIXED BROODS. In a fish farm, two fish of one kind breed whatever their rarity and look: the young's rarity falls
//    between its parents' (Cross), its look is one of theirs.
// ErrorOnce 81224501. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class LivePens
    {
        public const int MostKinds = 3, MostSharks = 3, LifeEvery = 2000;
        public const float Prey = 0.4f, BigPredator = 1f, EatChance = 0.3f, FightChance = 0.25f;
        static readonly HashSet<string> tanks = new HashSet<string> { "OS_FishTank", "OS_ShowTank", "OS_PitCrystalCase", "OS_PitLumenTank" };

        public static LiveFishPen Pen(Thing b) { return b == null || b.def == null ? null : b.def.GetModExtension<LiveFishPen>(); }

        public static float Mass(Thing t) { return t == null ? 0f : t.GetStatValue(StatDefOf.Mass) * t.stackCount; }

        // every live fish in this cage
        public static List<Thing> Fish(Building_Storage pen)
        {
            var list = new List<Thing>();
            if (pen == null || !pen.Spawned) return list;
            List<IntVec3> cells = pen.AllSlotCellsList();
            for (int i = 0; i < cells.Count; i++)
            {
                List<Thing> here = cells[i].GetThingList(pen.Map);
                for (int k = 0; k < here.Count; k++) if (here[k] != null && LiveFish.IsLive(here[k].def)) list.Add(here[k]);
            }
            return list;
        }

        public static float Load(Building_Storage pen, Thing except)
        {
            float m = 0f;
            List<Thing> fish = Fish(pen);
            for (int i = 0; i < fish.Count; i++) if (fish[i] != except) m += Mass(fish[i]);
            return m;
        }

        // room by weight for this fish (one already in this cage always has room)
        public static bool Room(Building_Storage pen, Thing t)
        {
            LiveFishPen ext = Pen(pen);
            if (ext == null || ext.maxMass <= 0f || t == null || !pen.Spawned) return true;
            if (t.Spawned && t.Map == pen.Map && pen.OccupiedRect().Contains(t.Position)) return true;
            return Load(pen, t) + Mass(t) <= ext.maxMass + 0.01f;
        }

        public static Dictionary<ThingDef, List<Thing>> BySpecies(Building_Storage pen)
        {
            var d = new Dictionary<ThingDef, List<Thing>>();
            List<Thing> fish = Fish(pen);
            for (int i = 0; i < fish.Count; i++)
            {
                List<Thing> l;
                if (!d.TryGetValue(fish[i].def, out l)) { l = new List<Thing>(); d[fish[i].def] = l; }
                for (int n = 0; n < fish[i].stackCount; n++) l.Add(fish[i]);
            }
            return d;
        }

        // a young's rarity from its parents': the same if they match, one or the other if a step apart, and in between
        // (never either end) if further apart: legendary and common give uncommon to epic
        public static int Cross(int a, int b)
        {
            int lo = Mathf.Min(a, b), hi = Mathf.Max(a, b);
            if (hi == lo) return lo;
            if (hi - lo == 1) return Rand.Bool ? lo : hi;
            return Rand.RangeInclusive(lo + 1, hi - 1);
        }

        public static FishInfo Info(Thing t) { return t == null ? null : FishKinds.OfFish(LiveFish.FishOf(t.def)); }

        public static bool Predator(Thing t)
        {
            FishInfo i = Info(t);
            return i != null && i.race != null && i.race.race != null && i.race.race.predator;
        }

        public static float Size(Thing t) { FishInfo i = Info(t); return i == null ? 0.5f : i.size; }

        public static bool IsTank(ThingDef d) { return d != null && tanks.Contains(d.defName); }

        // what the fish in a tank add to its beauty
        public static float TankBeauty(Thing tank)
        {
            Building_Storage b = tank as Building_Storage;
            if (b == null || !b.Spawned || !IsTank(b.def)) return 0f;
            float sum = 0f;
            List<Thing> fish = Fish(b);
            for (int i = 0; i < fish.Count; i++)
            {
                CompFishGrade g = fish[i].TryGetComp<CompFishGrade>();
                ThingDef f = LiveFish.FishOf(fish[i].def);
                sum += FishMounts.Score(f, Size(fish[i]), g == null ? FishGrade.Common : g.grade, g == null ? FishGrade.Plain : g.look) * 0.35f * fish[i].stackCount;
            }
            return sum;
        }

        // ---- life in the pen

        public static void Live(Building_Storage pen)
        {
            if (CompPitCrystalCase.Is(pen)) return;     // the crystal-water case's fish forget they were caught (round 1611)
            List<Thing> fish = Fish(pen);
            if (fish.Count < 2) return;
            Map map = pen.Map;
            // predators eat what is small enough
            for (int i = 0; i < fish.Count; i++)
            {
                Thing p = fish[i];
                if (p.Destroyed || !Predator(p) || !Rand.Chance(EatChance)) continue;
                float most = Size(p) * Prey;
                for (int k = 0; k < fish.Count; k++)
                {
                    Thing q = fish[k];
                    if (q == p || q.Destroyed || Size(q) > most) continue;
                    string who = q.LabelNoCount, by = p.LabelNoCount;
                    if (q.stackCount > 1) q.SplitOff(1).Destroy(); else q.Destroy();
                    MoteMaker.ThrowText(pen.DrawPos, map, "*eaten*", new Color(1f, 0.6f, 0.55f), 2.5f);
                    Messages.Message("The " + by + " in the " + pen.LabelNoCount + " has eaten the " + who + " kept in with it. Small fish do not last in a cage with something that hunts them.",
                        pen, MessageTypeDefOf.NegativeEvent, false);
                    break;
                }
            }
            // big predators of too many kinds fight
            var big = new List<Thing>();
            var kinds = new HashSet<ThingDef>();
            for (int i = 0; i < fish.Count; i++)
                if (!fish[i].Destroyed && Predator(fish[i]) && Size(fish[i]) >= BigPredator) { big.Add(fish[i]); kinds.Add(fish[i].def); }
            if (kinds.Count < MostSharks || !Rand.Chance(FightChance)) return;
            Thing a = big.RandomElement(), b = a;
            for (int t = 0; t < 10 && (b == a || b.def == a.def); t++) b = big.RandomElement();
            if (b == a || b.def == a.def) return;
            // the bigger usually wins
            Thing loser = Rand.Chance(Size(a) / (Size(a) + Size(b))) ? b : a, winner = loser == a ? b : a;
            ThrowOut(pen, loser, winner);
        }

        static void ThrowOut(Building_Storage pen, Thing loser, Thing winner)
        {
            Map map = pen.Map;
            FishInfo info = Info(loser);
            CompFishGrade g = loser.TryGetComp<CompFishGrade>();
            int grade = g == null ? FishGrade.Common : g.grade, look = g == null ? FishGrade.Plain : g.look;
            string who = loser.LabelNoCount, by = winner.LabelNoCount;
            if (loser.stackCount > 1) loser.SplitOff(1).Destroy(); else loser.Destroy();
            IntVec3 at = IntVec3.Invalid;
            CellRect r = pen.OccupiedRect();
            foreach (IntVec3 c in r.ExpandedBy(1).EdgeCells)
                if (c.InBounds(map) && c.Standable(map) && !r.Contains(c)) { at = c; break; }
            if (info != null && info.kind != null && at.IsValid)
            {
                Pawn body = PawnGenerator.GeneratePawn(info.kind, null);
                FishGrade.Give(body, grade, look);
                GenSpawn.Spawn(body, at, map, Rot4.Random);
                body.Kill(null);
            }
            try { FleckMaker.WaterSplash(pen.DrawPos, map, 1.6f, 4f); } catch (Exception) { }
            Messages.Message("The sharks in the " + pen.LabelNoCount + " have been fighting: the " + by + " has killed the " + who + ", and its body has gone over the side. Too many kinds of hunter in one pen.",
                new LookTargets(at.IsValid ? new TargetInfo(at, map) : new TargetInfo(pen)), MessageTypeDefOf.NegativeEvent, false);
        }
    }

    // on every cage (LivePensSetup): its weight, and life in it
    public class CompPenLife : ThingComp
    {
        int next = -1;

        public override void PostExposeData()
        {
            base.PostExposeData();
            Scribe_Values.Look(ref next, "osPenLifeNext", -1);
        }

        public override void CompTickRare()
        {
            base.CompTickRare();
            int now = Find.TickManager.TicksGame;
            if (next < 0) { next = now + LivePens.LifeEvery + Rand.Range(0, 1000); return; }
            if (now < next) return;
            next = now + LivePens.LifeEvery + Rand.Range(0, 1000);
            try { LivePens.Live(parent as Building_Storage); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] life in a fish pen: " + e, 81224501); }
        }

        public override string CompInspectStringExtra()
        {
            Building_Storage pen = parent as Building_Storage;
            LiveFishPen ext = LivePens.Pen(parent);
            if (pen == null || ext == null || !pen.Spawned) return null;
            string s = ext.maxMass > 0f ? "Fish: " + LivePens.Load(pen, null).ToString("0.#") + " / " + ext.maxMass.ToString("0") + " kg." : null;
            float beauty = LivePens.TankBeauty(pen);
            if (beauty > 0.5f) s = (s == null ? "" : s + "\n") + "The fish in it add " + beauty.ToString("0") + " beauty.";
            return s;
        }
    }

    public class StatPart_TankFish : StatPart
    {
        public override void TransformValue(StatRequest req, ref float val)
        {
            if (!req.HasThing || !LivePens.IsTank(req.Def as ThingDef)) return;
            val += LivePens.TankBeauty(req.Thing);
        }

        public override string ExplanationPart(StatRequest req)
        {
            if (!req.HasThing || !LivePens.IsTank(req.Def as ThingDef)) return null;
            float b = LivePens.TankBeauty(req.Thing);
            return b <= 0f ? null : "Fish in the tank: +" + b.ToString("0");
        }
    }

    [StaticConstructorOnStartup]
    public static class LivePensSetup
    {
        static LivePensSetup()
        {
            try
            {
                foreach (ThingDef d in DefDatabase<ThingDef>.AllDefsListForReading)
                {
                    if (d == null || d.building == null || d.GetModExtension<LiveFishPen>() == null) continue;
                    if (d.comps == null) d.comps = new List<CompProperties>();
                    d.comps.Add(new CompProperties { compClass = typeof(CompPenLife) });
                    if (d.tickerType == TickerType.Never) d.tickerType = TickerType.Rare;
                }
                StatDef beauty = StatDefOf.Beauty;
                if (beauty.parts == null) beauty.parts = new List<StatPart>();
                var part = new StatPart_TankFish();
                part.parentStat = beauty;
                beauty.parts.Add(part);
            }
            catch (Exception e) { Log.Error("[Open Seas] live pens: " + e); }
        }
    }
}
