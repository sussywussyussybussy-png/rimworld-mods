// THE LEATHERBACK ESCORT (round 1255). The leatherback eats jellies through the bloom at night, and a diver in its
// shadow is never stung (PitStings, round 589). Now a diver can go with it: a colonist within Near cells of one has
// "Swim with the leatherback" (follows it, close, and keeps following). While any colonist is within Slow cells of it,
// the old turtle lets itself be escorted and swims slowly (OS_PitEscorted: half speed), so a diver can keep up. A
// diver who stays beside it for Long ticks swims with it for good: "swam with the leatherback" (+5), once a dive.
// From PitHunt every 250 ticks. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitEscort
    {
        public const string Turtle = "Fish_Pit_Leatherback", Slowed = "OS_PitEscorted", Thought = "OS_PitSwamWithLeatherback";
        public const float Near = 10f, Slow = 5f;
        public const int Long = 2500;
        static readonly Dictionary<int, int> beside = new Dictionary<int, int>();     // diver id -> ticks beside it
        static readonly HashSet<string> swam = new HashSet<string>();                 // map id / diver id

        static FishPawn Nearest(Pawn p, float within)
        {
            FishPawn best = null; float bestD = within * within;
            IReadOnlyList<Pawn> all = p.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn t = all[i] as FishPawn;
                if (t == null || t.Dead || t.Downed || t.Fish == null || t.Fish.defName != Turtle) continue;
                float dd = (t.Position - p.Position).LengthHorizontalSquared;
                if (dd <= bestD) { best = t; bestD = dd; }
            }
            return best;
        }

        // from CesspitDive's colonist buttons
        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1) return null;
            FishPawn t = Nearest(p, Near);
            if (t == null) return null;
            FishPawn turtle = t;
            var c = new Command_Action
            {
                defaultLabel = "Swim with the leatherback",
                defaultDesc = "Go with the old turtle through the bloom, close beside it. It lets itself be escorted and swims slowly, and the jellies keep away from it.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/Fish/" + Turtle, false) ?? BaseContent.BadTex,
                action = delegate
                {
                    Job j = JobMaker.MakeJob(JobDefOf.FollowClose, turtle);
                    j.followRadius = 2.5f;
                    j.expiryInterval = 5000;
                    j.checkOverrideOnExpire = false;
                    p.jobs.TryTakeOrderedJob(j, JobTag.Misc);
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " is down.");
            return c;
        }

        // from PitHunt, each layer, every 250 ticks
        public static void Tick(Map map)
        {
            if (CesspitLayers.DepthOf(map) < 1) return;
            HediffDef slow = DefDatabase<HediffDef>.GetNamedSilentFail(Slowed);
            if (slow == null) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn t = all[i] as FishPawn;
                if (t == null || t.Dead || t.Fish == null || t.Fish.defName != Turtle || t.health == null) continue;
                Pawn by = null;
                for (int j = 0; j < ours.Count; j++)
                    if (!ours[j].Dead && !ours[j].Downed && ours[j].Position.InHorDistOf(t.Position, Slow)) { by = ours[j]; Beside(ours[j], map); }
                Hediff h = t.health.hediffSet.GetFirstHediffOfDef(slow);
                if (by != null && h == null) t.health.AddHediff(slow);
                else if (by == null && h != null) t.health.RemoveHediff(h);
            }
        }

        static void Beside(Pawn p, Map map)
        {
            int n;
            beside.TryGetValue(p.thingIDNumber, out n);
            n += 250;
            beside[p.thingIDNumber] = n;
            string key = map.uniqueID + "/" + p.thingIDNumber;
            if (n < Long || swam.Contains(key)) return;
            swam.Add(key);
            beside.Remove(p.thingIDNumber);
            PitThoughts.Give(p, Thought);
            Messages.Message(p.LabelShort + " has swum a long way beside the leatherback through the bloom, close enough to touch its ridged back. The jellies parted for it, and it did not mind the company.",
                new LookTargets(p), MessageTypeDefOf.PositiveEvent, false);
        }
    }
}
