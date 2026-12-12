// THE VELVET RAYS LIE UNDER THE SILT (round 1552). The velvet ray of the drowned garden "lies under a skin of silt and
// lifts off like a blanket when anyone steps near", and it never did: it wandered about like any fish, with nothing of
// its own but the silt cloud when hurt (PitWays.Ink). Now, each 250 ticks from PitHunt, on the drowned garden by day:
//  - SETTLING. An idle velvet ray, with no colonist within three cells, now and then settles into the silt (a small
//    puff of it) and lies still a while (a plain Wait, which PitLife leaves alone).
//  - STEPPED ON. A colonist who comes within Reach of a settled ray without meaning to lifts it: it rises off the floor
//    like a blanket in a cloud of silt and swims off.
//  - STROKED. A colonist within ButtonRange of a settled ray has "Stroke the velvet ray" (a contextual button, from
//    CesspitDive's colonist buttons): they go quietly to its side. Arrived, they stroke it. With the nap (WithNap) it
//    puts up with it and settles deeper: "stroked a velvet ray" (OS_PitThought_VelvetRayStroked, stage 0, +4, a day).
//    Against the nap it shivers and lifts off like the rest: stage 1, "rubbed a velvet ray the wrong way" (+1).
//  - WHAT IT LAY ON. Whenever a settled ray lifts off, one time in two there is something in the silt where it lay: a
//    velvet ray's purse (OS_PitVelvetRayPurse, an empty egg case, new art in PitArt_ShallowsGarden.py), sea glass, a
//    tide shell, or now and then a sea pearl; with a message.
// Each ray lifts or is stroked once. Kept per game session, not saved. ErrorOnce 81237532 to 81237533. Not tested in
// the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitVelvetRay
    {
        public const string Ray = "Fish_Pit_VelvetRay", Place = "Garden", Thought = "OS_PitThought_VelvetRayStroked", Purse = "OS_PitVelvetRayPurse";
        public const float Reach = 1.6f, ButtonRange = 16f, FindChance = 0.5f, WithNap = 0.65f, SettleChance = 0.4f;
        public const int LieTicks = 2000;
        static readonly HashSet<int> done = new HashSet<int>();                     // rays stroked or lifted, by id
        static readonly Dictionary<int, int> meant = new Dictionary<int, int>();     // colonist id -> the ray they were sent to stroke
        static readonly Color Silt = new Color(0.78f, 0.74f, 0.6f, 0.75f), Plum = new Color(0.8f, 0.6f, 0.95f);

        static bool Garden(Map map)
        {
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == Place;
        }

        static bool IsRay(Pawn p)
        {
            FishPawn f = p as FishPawn;
            return f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Fish.defName == Ray && f.Faction == null && f.jobs != null;
        }

        static bool Settled(Pawn f)
        {
            return IsRay(f) && !done.Contains(f.thingIDNumber) && f.CurJobDef == JobDefOf.Wait && !f.InMentalState;
        }

        public static void Tick(Map map)
        {
            if (map == null || !Garden(map)) return;
            bool day = !PitBiomes.NightNow();
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = all.Count - 1; i >= 0; i--)
            {
                Pawn f = all[i];
                if (!IsRay(f) || done.Contains(f.thingIDNumber)) continue;
                if (day && PitLife.Idle(f) && Rand.Chance(SettleChance) && Nearest(f, ours, 3f) == null) { Settle(f, LieTicks); continue; }
                if (!Settled(f)) continue;
                Pawn by = Nearest(f, ours, Reach);
                if (by == null) continue;
                int want;
                if (meant.TryGetValue(by.thingIDNumber, out want) && want == f.thingIDNumber) Stroke(by, f, map);
                else Lift(f, by, map, false);
            }
        }

        static Pawn Nearest(Pawn f, IReadOnlyList<Pawn> ours, float within)
        {
            Pawn best = null;
            float bestD = within * within;
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn c = ours[j];
                if (c.Dead || c.Map != f.Map) continue;
                float d = (c.Position - f.Position).LengthHorizontalSquared;
                if (d <= bestD) { best = c; bestD = d; }
            }
            return best;
        }

        static void Settle(Pawn f, int ticks)
        {
            Job lie = JobMaker.MakeJob(JobDefOf.Wait);
            lie.expiryInterval = ticks;
            f.jobs.StartJob(lie, JobCondition.InterruptForced);
            if (f.Position.ShouldSpawnMotesAt(f.Map)) FleckMaker.ThrowDustPuffThick(f.DrawPos, f.Map, 0.8f, Silt);
        }

        static void Stroke(Pawn by, Pawn f, Map map)
        {
            done.Add(f.thingIDNumber);
            meant.Remove(by.thingIDNumber);
            if (by.rotationTracker != null) by.rotationTracker.FaceTarget(f);
            if (f.Position.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(f.DrawPos, map, "*soft*", Plum, 2.5f);
            if (Rand.Chance(WithNap))
            {
                PitThoughts.Give(by, Thought, 0);
                Settle(f, LieTicks * 2);                                           // it settles a little deeper
                Messages.Message(by.LabelShort + " stroked the velvet ray the way its nap lies. It put up with it, and settled a little deeper into the silt.",
                    new LookTargets(f), MessageTypeDefOf.PositiveEvent, false);
                return;
            }
            PitThoughts.Give(by, Thought, 1);
            Lift(f, by, map, true);
        }

        // it rises off the floor like a blanket and goes; what it lay on may be left behind
        static void Lift(Pawn f, Pawn by, Map map, bool stroked)
        {
            done.Add(f.thingIDNumber);
            IntVec3 bed = f.Position;
            if (bed.ShouldSpawnMotesAt(map))
            {
                for (int k = 0; k < 5; k++)
                    FleckMaker.ThrowDustPuffThick(f.DrawPos + new Vector3(Rand.Range(-0.9f, 0.9f), 0f, Rand.Range(-0.9f, 0.9f)), map, Rand.Range(0.8f, 1.4f), Silt);
                MoteMaker.ThrowText(f.DrawPos, map, "*whump*", Plum, 2f);
            }
            IntVec3 to;
            if (CellFinder.TryFindRandomCellNear(bed, map, 10, delegate(IntVec3 c) { return c.Standable(map) && c.DistanceToSquared(by.Position) > 36; }, out to, 30))
            {
                Job j = JobMaker.MakeJob(JobDefOf.Flee, to, by);
                j.locomotionUrgency = LocomotionUrgency.Jog;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
            }
            Thing found = Rand.Chance(FindChance) ? Leave(bed, map) : null;
            if (!stroked && found == null) return;
            string s = stroked
                ? by.LabelShort + " stroked the velvet ray against the nap. It shivered, lifted off the silt like a blanket and swam off, offended."
                : by.LabelShort + " stepped too near a velvet ray lying under the silt. It lifted off the floor like a blanket and swam away.";
            if (found != null) s += " Where it had lain there was " + (found.stackCount > 1 ? found.LabelNoCount + " (" + found.stackCount + ")" : Find.ActiveLanguageWorker.WithIndefiniteArticle(found.LabelNoCount)) + ".";
            Messages.Message(s, found != null ? new LookTargets(found) : new LookTargets(f), MessageTypeDefOf.NeutralEvent, false);
        }

        static Thing Leave(IntVec3 bed, Map map)
        {
            float r = Rand.Value;
            string def = r < 0.4f ? Purse : r < 0.7f ? "OS_SeaGlass" : r < 0.9f ? "OS_TideShell" : "OS_SeaPearl";
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            if (td == null) return null;
            Thing t = ThingMaker.MakeThing(td);
            t.stackCount = def == "OS_SeaGlass" ? Rand.RangeInclusive(2, 4) : 1;
            return GenPlace.TryPlaceThing(t, bed, map, ThingPlaceMode.Near) ? t : null;
        }

        // from CesspitDive's colonist buttons
        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || p.Map == null || !Garden(p.Map)) return null;
            Pawn ray = null;
            float bestD = ButtonRange * ButtonRange;
            IReadOnlyList<Pawn> all = p.Map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                if (!Settled(all[i])) continue;
                float d = (all[i].Position - p.Position).LengthHorizontalSquared;
                if (d <= bestD) { ray = all[i]; bestD = d; }
            }
            if (ray == null) return null;
            Pawn target = ray;
            var c = new Command_Action
            {
                defaultLabel = "Stroke the velvet ray",
                defaultDesc = "Go quietly to the velvet ray lying under the silt and stroke it. With the nap, it will put up with it. Against the nap, it will not, and it may leave behind whatever it was lying on.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/Fish/" + Ray, false) ?? BaseContent.BadTex,
                action = delegate
                {
                    IntVec3 beside = IntVec3.Invalid;
                    float bd = float.MaxValue;
                    foreach (IntVec3 x in GenAdj.CellsAdjacent8Way(target))
                    {
                        if (!x.InBounds(p.Map) || !x.Standable(p.Map) || !p.CanReach(x, PathEndMode.OnCell, Danger.Deadly)) continue;
                        float dd = x.DistanceToSquared(p.Position);
                        if (dd < bd) { bd = dd; beside = x; }
                    }
                    if (!beside.IsValid) return;
                    meant[p.thingIDNumber] = target.thingIDNumber;
                    Job j = JobMaker.MakeJob(JobDefOf.Goto, beside);
                    j.locomotionUrgency = LocomotionUrgency.Walk;
                    p.jobs.TryTakeOrderedJob(j, JobTag.Misc);
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " is down.");
            return c;
        }
    }
}
