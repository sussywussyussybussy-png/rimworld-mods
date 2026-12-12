// THROWN UP ON THE SAND (round 1638). The waves on the cesspit's own sea only ever lapped (PitDeepSounds) and never
// did anything. Now, on a windy day there (the map's wind at Windy or more) or in a thunderstorm
// (PitShallowsStorm.Thundery), each 250 ticks from PitHunt, one time in forty (one in sixteen in a storm), a wave
// throws one of the five fish of the shallows (glass minnow, prism perch, sunsucker, crystal ribbon, bubble carp) that
// is swimming beside the sand up on to it, and leaves it there, flapping, with a message. At most Most at a time.
// A stranded fish is any wild fish of the five on dry ground on the surface (so one left there over a reload is still
// stranded): it is kept where it is (a stun, no stars), flaps now and then ("*flap*", a puff of sand), and after Gasp
// ticks on the sand it dies there, to be butchered like any other.
// PUT IT BACK: selected, a stranded fish has a "Put it back" button (Pawn.GetGizmos, patched from Main): a selected
// colonist, else the nearest one who can get to it, walks over (the job OS_PitPutBack), scoops it up and puts it back
// in the nearest wadeable crystal water, with a splash. They have "put a fish back" (OS_PitThought_PutFishBack, +3 for
// a day), a stage for each of the five, each one going back its own way (the bubble carp blows a bubble at them).
// Not saved but the stranded fish themselves. ErrorOnce 81237961 to 81237963. Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using HarmonyLib;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitStranded
    {
        public const string JobName = "OS_PitPutBack", Thought = "OS_PitThought_PutFishBack";
        public const float Windy = 1.0f, Chance = 0.025f, StormChance = 0.06f;
        public const int Gasp = 5000, Most = 2, Still = 400;
        static readonly Dictionary<int, int> since = new Dictionary<int, int>();      // fish id -> tick it was left on the sand
        static Texture2D icon;

        public static void Patch(Harmony h, List<string> notes)
        {
            System.Reflection.MethodInfo giz = AccessTools.Method(typeof(Pawn), "GetGizmos");
            if (giz == null) return;
            h.Patch(giz, null, new HarmonyMethod(typeof(PitStranded), "Gizmos_Post"));
            notes.Add("fish thrown up on the cesspit's sand can be put back");
        }

        // every 250 ticks from PitHunt
        public static void Tick(Map map)
        {
            if (map == null || !Cesspit.IsSurface(map)) return;
            if (Flap(map) >= Most) return;
            bool storm = PitShallowsStorm.Thundery(map);
            if (!storm && (map.windManager == null || map.windManager.WindSpeed < Windy)) return;
            if (!Rand.Chance(storm ? StormChance : Chance)) return;
            Throw(map);
        }

        public static bool Shallows(FishPawn f)
        {
            return f != null && f.Fish != null && Array.IndexOf(CesspitFish.Shallows, f.Fish.defName) >= 0;
        }

        // one of the five, wild, alive, on dry ground on the cesspit's own sea
        public static bool Stranded(Pawn p)
        {
            FishPawn f = p as FishPawn;
            if (f == null || !f.Spawned || f.Dead || f.Faction != null || !Shallows(f) || !Cesspit.IsSurface(f.Map) || PitCatch.Lassoed(f)) return false;
            TerrainDef t = f.Position.GetTerrain(f.Map);
            return t != null && !t.IsWater && !CesspitFish.IsCrystal(f.Position, f.Map);
        }

        static bool Dry(IntVec3 c, Map map)
        {
            if (!c.InBounds(map) || !c.Standable(map) || CesspitFish.IsCrystal(c, map) || c.GetFirstPawn(map) != null) return false;
            TerrainDef t = c.GetTerrain(map);
            return t != null && !t.IsWater;
        }

        // the stranded ones gasp; the long-stranded die. How many there are.
        static int Flap(Map map)
        {
            int now = Find.TickManager.TicksGame, n = 0, at;
            List<Pawn> all = new List<Pawn>(map.mapPawns.AllPawnsSpawned);
            for (int i = 0; i < all.Count; i++)
            {
                Pawn f = all[i];
                if (!Stranded(f)) continue;
                if (!since.TryGetValue(f.thingIDNumber, out at) || at > now) { at = now; since[f.thingIDNumber] = now; }
                if (now - at >= Gasp)
                {
                    since.Remove(f.thingIDNumber);
                    IntVec3 c = f.Position;
                    string label = f.def.label;
                    f.Kill(null);
                    if (f.Dead && map.mapPawns.FreeColonistsSpawnedCount > 0)
                        Messages.Message("The " + label + " the waves left on the sand has stopped flapping.", new LookTargets(new TargetInfo(c, map)), MessageTypeDefOf.NeutralEvent, false);
                    continue;
                }
                n++;
                if (f.stances != null && f.stances.stunner != null && f.stances.stunner.StunTicksLeft < 260) f.stances.stunner.StunFor(Still, null, false, false, false);
                if (f.Position.ShouldSpawnMotesAt(map) && Rand.Chance(0.35f))
                {
                    FleckMaker.ThrowDustPuff(f.Position, map, 0.5f);
                    MoteMaker.ThrowText(f.DrawPos, map, "*flap*", new Color(0.9f, 0.88f, 0.75f), 1.6f);
                }
            }
            if (since.Count > 200) since.Clear();
            return n;
        }

        // a wave throws one up the sand
        static void Throw(Map map)
        {
            var can = new List<FishPawn>();
            var to = new List<IntVec3>();
            PitCarpBubbles bubbles = map.GetComponent<PitCarpBubbles>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || f.Faction != null || f.InMentalState || !Shallows(f) || !CesspitFish.IsCrystal(f.Position, map) || PitCatch.Lassoed(f)) continue;
                if (bubbles != null && bubbles.Has(f)) continue;            // hidden in its bubble, it believes
                for (int k = 0; k < 8; k++)
                {
                    IntVec3 c = f.Position + GenAdj.AdjacentCells[k];
                    if (!Dry(c, map)) continue;
                    can.Add(f);
                    to.Add(c);
                    break;
                }
            }
            if (can.Count == 0) return;
            int pick = Rand.Range(0, can.Count);
            FishPawn fish = can[pick];
            IntVec3 from = fish.Position, dest = to[pick];
            if (from.ShouldSpawnMotesAt(map)) FleckMaker.WaterSplash(from.ToVector3Shifted(), map, 1.4f, 3f);
            fish.Position = dest;
            fish.Notify_Teleported(true, true);
            since[fish.thingIDNumber] = Find.TickManager.TicksGame;
            if (fish.stances != null && fish.stances.stunner != null) fish.stances.stunner.StunFor(Still, null, false, false, false);
            if (dest.ShouldSpawnMotesAt(map)) MoteMaker.ThrowText(fish.DrawPos, map, "*flap*", new Color(0.9f, 0.88f, 0.75f), 2f);
            if (map.mapPawns.FreeColonistsSpawnedCount > 0)
                Messages.Message("A wave has thrown " + Find.ActiveLanguageWorker.WithIndefiniteArticle(fish.def.label) + " up on to the cesspit's sand and left it there, flapping. Someone could put it back before it dries out.",
                    new LookTargets(fish), MessageTypeDefOf.NeutralEvent, false);
        }

        // ---------------------------------------------------------------- put it back
        static IEnumerable<Gizmo> Gizmos_Post(IEnumerable<Gizmo> __result, Pawn __instance)
        {
            foreach (Gizmo g in __result) yield return g;
            Command c = null;
            try { c = Button(__instance); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the put-it-back button: " + e, 81237962); }
            if (c != null) yield return c;
        }

        static Command Button(Pawn fish)
        {
            if (!(fish is FishPawn) || !Stranded(fish)) return null;
            JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(JobName);
            if (jd == null) return null;
            if (icon == null) icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitPutBack", false) ?? BaseContent.BadTex;
            Pawn who = Who(fish);
            var cmd = new Command_Action
            {
                defaultLabel = "Put it back",
                defaultDesc = "Send " + (who != null ? who.LabelShort : "someone") + " to scoop up the " + fish.def.label + " the waves left on the sand and put it back in the water before it dries out. A colonist who is selected with it goes; otherwise the nearest who can get to it.",
                icon = icon,
                action = delegate
                {
                    Pawn p = Who(fish);
                    if (p == null || !Stranded(fish)) return;
                    Job job = JobMaker.MakeJob(jd, fish);
                    if (p.jobs.TryTakeOrderedJob(job, JobTag.Misc))
                        Messages.Message(p.LabelShort + " goes to put the " + fish.def.label + " back in the water.", new LookTargets(p), MessageTypeDefOf.SilentInput, false);
                }
            };
            if (who == null) cmd.Disable("Nobody can get to it.");
            return cmd;
        }

        // a selected colonist first, else the nearest free one who can get to it
        static Pawn Who(Pawn fish)
        {
            List<Pawn> sel = Find.Selector == null ? null : Find.Selector.SelectedPawns;
            if (sel != null)
                for (int i = 0; i < sel.Count; i++)
                    if (sel[i] != fish && sel[i].Map == fish.Map && Able(sel[i], fish)) return sel[i];
            Pawn best = null;
            float bestD = float.MaxValue;
            IReadOnlyList<Pawn> ours = fish.Map.mapPawns.FreeColonistsSpawned;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Drafted || !Able(p, fish)) continue;
                float d = (p.Position - fish.Position).LengthHorizontalSquared;
                if (d < bestD) { bestD = d; best = p; }
            }
            return best;
        }

        static bool Able(Pawn p, Pawn fish)
        {
            if (p == null || !p.Spawned || p.Dead || p.Downed || p.InMentalState || !p.IsColonistPlayerControlled || p.jobs == null) return false;
            if (p.health == null || p.health.capacities == null || !p.health.capacities.CapableOf(PawnCapacityDefOf.Manipulation)) return false;
            return p.CanReach(fish, PathEndMode.Touch, Danger.Deadly);
        }

        // scooped up and put back in the nearest wadeable crystal water
        public static void PutBack(Pawn p, Pawn fish)
        {
            FishPawn f = fish as FishPawn;
            if (p == null || !Stranded(f)) return;
            Map map = f.Map;
            IntVec3 to = IntVec3.Invalid;
            foreach (IntVec3 c in GenRadial.RadialCellsAround(f.Position, 6f, false))
                if (c.InBounds(map) && CesspitFish.IsCrystal(c, map) && c.Standable(map) && c.GetFirstPawn(map) == null) { to = c; break; }
            if (!to.IsValid) return;
            since.Remove(f.thingIDNumber);
            if (f.stances != null && f.stances.stunner != null) f.stances.stunner.StopStun();
            f.Position = to;
            f.Notify_Teleported(true, true);
            if (to.ShouldSpawnMotesAt(map))
            {
                FleckMaker.WaterSplash(to.ToVector3Shifted(), map, 1.2f, 2f);
                MoteMaker.ThrowText(f.DrawPos, map, f.Fish.defName == "Fish_Pit_BubbleCarp" ? "blub" : "*plop*", new Color(0.85f, 0.95f, 1f), 2.5f);
            }
            int stage = Array.IndexOf(CesspitFish.Shallows, f.Fish.defName);
            PitThoughts.Give(p, Thought, stage < 0 ? 0 : stage);
        }
    }

    // walking over to a fish the waves left on the sand, scooping it up and putting it back (target A: the fish)
    public class JobDriver_PitPutBack : JobDriver
    {
        public const int ScoopTicks = 90;

        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOn(delegate { return !PitStranded.Stranded(TargetA.Pawn); });
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil scoop = Toils_General.Wait(ScoopTicks, TargetIndex.A);
            scoop.WithProgressBarToilDelay(TargetIndex.A);
            yield return scoop;
            Toil put = ToilMaker.MakeToil("OS_PitPutBack");
            put.initAction = delegate
            {
                try { PitStranded.PutBack(pawn, TargetA.Pawn); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] putting a stranded fish back: " + e, 81237963); }
            };
            put.defaultCompleteMode = ToilCompleteMode.Instant;
            yield return put;
        }
    }
}
