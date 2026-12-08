// THE GRUDGE (GrudgeWorld; Grudge.Cooked, from the cooking postfix in Cooking.cs; Grudge.Tick; Grudge.Line on the
// catch board). The world keeps count of how many dishes of each kind of fish the colony has cooked, and who cooked
// them. Once fifty of a kind have gone into the pot, the legendary ones of that kind know it. A legendary fish
// animal of that kind on a home map goes for whoever has cooked most of its kin, if they are on the same map and
// within forty cells: it drops what it was doing and attacks them, again and again while it can reach them. The
// first time a fish takes up its grudge a message says so, and while one is about the catch board says who it is
// after. Kill it and the grudge goes with it (the next legendary one of the kind takes it up again).
//
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using RimWorld.Planet;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class GrudgeWorld : WorldComponent
    {
        public List<string> keys = new List<string>();      // "fishDefName|cook's short name"
        public List<int> counts = new List<int>();
        public List<int> told = new List<int>();             // thingIDNumber of fish already announced

        public GrudgeWorld(World world) : base(world) { }
        public static GrudgeWorld Get { get { return Find.World == null ? null : Find.World.GetComponent<GrudgeWorld>(); } }

        public override void ExposeData()
        {
            base.ExposeData();
            Scribe_Collections.Look(ref keys, "keys", LookMode.Value);
            Scribe_Collections.Look(ref counts, "counts", LookMode.Value);
            Scribe_Collections.Look(ref told, "told", LookMode.Value);
            if (Scribe.mode == LoadSaveMode.PostLoadInit)
            {
                if (keys == null || counts == null || keys.Count != counts.Count) { keys = new List<string>(); counts = new List<int>(); }
                if (told == null) told = new List<int>();
            }
        }

        public override void WorldComponentTick()
        {
            if (Find.TickManager.TicksGame % 250 != 131) return;
            try { Grudge.Tick(this); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the grudge: " + e, 81223811); }
        }
    }

    public static class Grudge
    {
        public const int Threshold = 50;
        public const float Reach = 40f;

        public static void Cooked(ThingDef fish, Pawn cook)
        {
            GrudgeWorld w = GrudgeWorld.Get;
            if (w == null || fish == null || cook == null) return;
            string key = fish.defName + "|" + cook.LabelShort;
            int at = w.keys.IndexOf(key);
            if (at < 0) { w.keys.Add(key); w.counts.Add(0); at = w.keys.Count - 1; }
            w.counts[at]++;
        }

        static int Total(GrudgeWorld w, ThingDef fish)
        {
            int n = 0;
            string pre = fish.defName + "|";
            for (int i = 0; i < w.keys.Count; i++) if (w.keys[i].StartsWith(pre)) n += w.counts[i];
            return n;
        }

        // the colonist on this map who has cooked most of this fish, and how many
        static Pawn Worst(GrudgeWorld w, ThingDef fish, Map map, out int most)
        {
            most = 0;
            Pawn best = null;
            string pre = fish.defName + "|";
            List<Pawn> col = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < w.keys.Count; i++)
            {
                if (!w.keys[i].StartsWith(pre) || w.counts[i] <= most) continue;
                string name = w.keys[i].Substring(pre.Length);
                for (int k = 0; k < col.Count; k++)
                    if (col[k] != null && col[k].LabelShort == name) { most = w.counts[i]; best = col[k]; break; }
            }
            return best;
        }

        static bool Legendary(Pawn p)
        {
            Hediff_FishGrade h = FishGrade.Of(p);
            return h != null && h.Grade >= FishGrade.Legendary;
        }

        public static void Tick(GrudgeWorld w)
        {
            if (w.keys.Count == 0) return;
            List<Map> maps = Find.Maps;
            for (int m = 0; m < maps.Count; m++)
            {
                Map map = maps[m];
                if (map == null || !map.IsPlayerHome) continue;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int i = 0; i < all.Count; i++)
                {
                    FishPawn f = all[i] as FishPawn;
                    if (f == null || f.Dead || f.Downed || f.Faction != null || f.Fish == null || !Legendary(f)) continue;
                    int total = Total(w, f.Fish);
                    if (total < Threshold) continue;
                    int most;
                    Pawn cook = Worst(w, f.Fish, map, out most);
                    if (cook == null || cook.Dead || !cook.Spawned || !f.Position.InHorDistOf(cook.Position, Reach)) continue;
                    if (!w.told.Contains(f.thingIDNumber))
                    {
                        w.told.Add(f.thingIDNumber);
                        Find.LetterStack.ReceiveLetter("A grudge in the water", "The colony has cooked " + total + " " + f.Fish.label + ". The legendary " + f.LabelShort + " in these waters knows it, and it knows who: " + cook.LabelShort + ", who has cooked " + most + " of its kin. It is coming for them.", LetterDefOf.ThreatSmall, new LookTargets(f));
                    }
                    if (f.CurJobDef == JobDefOf.AttackMelee && f.CurJob != null && f.CurJob.targetA.Thing == cook) continue;
                    if (!f.CanReach(cook, PathEndMode.Touch, Danger.Deadly)) continue;
                    Job j = JobMaker.MakeJob(JobDefOf.AttackMelee, cook);
                    j.expiryInterval = 2500;
                    j.checkOverrideOnExpire = true;
                    f.jobs.StartJob(j, JobCondition.InterruptForced);
                }
            }
        }

        // for the catch board: who the legendary fish here are after; null if none
        public static string Line(Map map)
        {
            GrudgeWorld w = GrudgeWorld.Get;
            if (w == null || map == null || w.keys.Count == 0) return null;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Fish == null || !Legendary(f) || Total(w, f.Fish) < Threshold) continue;
                int most;
                Pawn cook = Worst(w, f.Fish, map, out most);
                if (cook == null) continue;
                return "A legendary " + f.Fish.label + " is in these waters, and it is after " + cook.LabelShort + ", who has cooked " + most + " of its kind. Keep them off the shore.";
            }
            return null;
        }
    }
}
