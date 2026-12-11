// THE BAIT LINE (round 1194). A bait line (OS_PitBaitLine: a hook and a lump of raw meat on a weighted line, two made
// at a butcher's table) carried in a colonist's pack gives them a button on a cesspit layer, "Throw a bait line": they
// throw it ten cells or so, as far from the hole as they can, and it lies there (OS_PitBait) for up to two hours.
// Every hunter of the layer within Pull cells of it (PitCreatures.Sight > 0), even one already hunting, leaves off
// and goes to it; while it is there no hunter within Pull of it turns on anyone (PitHunt). Once a hunter has been at
// it Eat ticks, the bait is gone, and the hunters with it are free again. Time for the party to gather at the hole.
// Kept per map, not saved (bait lying from before a load is cleared). ErrorOnce 81224437 and 81224438.
// Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;
using Verse.Sound;

namespace OpenSeas
{
    public static class PitBait
    {
        public const string LineDef = "OS_PitBaitLine", BaitDef = "OS_PitBait";
        public const float Pull = 18f, Throw = 11f;
        public const int Lasts = 5000, Eat = 1250;

        class Bait { public Thing t; public int until; public int eatingFrom = -1; }
        static readonly Dictionary<int, List<Bait>> byMap = new Dictionary<int, List<Bait>>();

        static Thing Carried(Pawn p)
        {
            if (p == null || p.inventory == null) return null;
            foreach (Thing t in p.inventory.innerContainer) if (t.def.defName == LineDef) return t;
            return null;
        }

        public static Command Button(Pawn p)
        {
            if (p == null || !p.Spawned || !p.IsColonistPlayerControlled || CesspitLayers.DepthOf(p.Map) < 1 || Carried(p) == null) return null;
            var c = new Command_Action
            {
                defaultLabel = "Throw a bait line",
                defaultDesc = "Throw the bait line out, away from the hole. The hunters nearby go after the meat instead, and leave the divers alone until it is eaten.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitBaitLine", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Cast(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] throwing a bait line: " + e, 81224437); }
                }
            };
            if (p.Downed) c.Disable(p.LabelShort + " cannot throw from the floor.");
            return c;
        }

        static void Cast(Pawn p)
        {
            Thing line = Carried(p);
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BaitDef);
            if (line == null || bd == null || !p.Spawned) return;
            Map map = p.Map;
            Thing hole = CesspitDiving.HoleOn(map);
            IntVec3 best = IntVec3.Invalid; float far = -1f;
            for (int k = 0; k < 30; k++)
            {
                IntVec3 c = p.Position + GenRadial.RadialPattern[Rand.Range(GenRadial.NumCellsInRadius(Throw - 3f), GenRadial.NumCellsInRadius(Throw))];
                if (!c.InBounds(map) || !c.Standable(map)) continue;
                float d = hole == null ? Rand.Value : (c - hole.Position).LengthHorizontalSquared;
                if (d > far) { far = d; best = c; }
            }
            if (!best.IsValid) { Messages.Message("There is nowhere clear to throw it.", p, MessageTypeDefOf.RejectInput, false); return; }
            if (line.stackCount > 1) line.SplitOff(1).Destroy(DestroyMode.Vanish); else line.Destroy(DestroyMode.Vanish);
            Thing bait = GenSpawn.Spawn(ThingMaker.MakeThing(bd), best, map);
            List<Bait> here;
            if (!byMap.TryGetValue(map.uniqueID, out here)) { here = new List<Bait>(); byMap[map.uniqueID] = here; }
            here.Add(new Bait { t = bait, until = Find.TickManager.TicksGame + Lasts });
            FleckMaker.ThrowDustPuffThick(best.ToVector3Shifted(), map, 1.2f, new Color(0.6f, 0.4f, 0.4f));
            MoteMaker.ThrowText(best.ToVector3Shifted(), map, "*plop*", 3f);
            SoundDef plop = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_BaitPlop");        // heard (round 1197, PitGearAudio.py)
            if (plop != null) try { plop.PlayOneShot(new TargetInfo(best, map)); } catch { }
            Pull_(map, here[here.Count - 1]);
        }

        static bool Hunter(FishPawn f)
        {
            return f != null && f.Spawned && !f.Dead && !f.Downed && f.Faction == null && f.Fish != null
                && (PitCreatures.Sight(f.Fish.defName, true) > 0f || PitCreatures.Sight(f.Fish.defName, false) > 0f);
        }

        // every hunter in reach leaves off and goes to the bait
        static void Pull_(Map map, Bait b)
        {
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (!Hunter(f) || !f.Position.InHorDistOf(b.t.Position, Pull)) continue;
                if (f.Position.InHorDistOf(b.t.Position, 1.9f)) continue;
                if (f.InMentalState) f.mindState.mentalStateHandler.CurState.RecoverFromState();
                if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell == b.t.Position) continue;
                if (!f.CanReach(b.t.Position, PathEndMode.Touch, Danger.Deadly)) continue;
                f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, b.t.Position), JobCondition.InterruptForced);
            }
        }

        // PitHunt: no hunter within reach of a bait turns on anyone
        public static bool Drawn(FishPawn f, Map map)
        {
            List<Bait> here;
            if (f == null || map == null || !byMap.TryGetValue(map.uniqueID, out here)) return false;
            for (int i = 0; i < here.Count; i++)
                if (here[i].t != null && here[i].t.Spawned && f.Position.InHorDistOf(here[i].t.Position, Pull)) return true;
            return false;
        }

        // from PitHunt's 250-tick list
        public static void Tick(Map map)
        {
            ThingDef bd = DefDatabase<ThingDef>.GetNamedSilentFail(BaitDef);
            if (map == null || bd == null) return;
            List<Bait> here;
            if (!byMap.TryGetValue(map.uniqueID, out here))
            {
                if (map.listerThings.ThingsOfDef(bd).Count == 0) return;
                List<Thing> old = new List<Thing>(map.listerThings.ThingsOfDef(bd));       // bait from before a load: nobody's
                for (int i = 0; i < old.Count; i++) old[i].Destroy(DestroyMode.Vanish);
                return;
            }
            int now = Find.TickManager.TicksGame;
            for (int i = here.Count - 1; i >= 0; i--)
            {
                Bait b = here[i];
                if (b.t == null || !b.t.Spawned || now > b.until) { Gone(b, map, false); here.RemoveAt(i); continue; }
                bool at = false;
                IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
                for (int j = 0; j < all.Count && !at; j++)
                {
                    FishPawn f = all[j] as FishPawn;
                    if (Hunter(f) && f.Position.InHorDistOf(b.t.Position, 1.9f)) at = true;
                }
                if (at)
                {
                    if (b.eatingFrom < 0) { b.eatingFrom = now; MoteMaker.ThrowText(b.t.DrawPos, map, "*tug*", 3f); }
                    else if (now - b.eatingFrom >= Eat) { Gone(b, map, true); here.RemoveAt(i); continue; }
                    FleckMaker.ThrowDustPuffThick(b.t.DrawPos, map, 0.8f, new Color(0.55f, 0.3f, 0.3f));
                }
                Pull_(map, b);
            }
        }

        static void Gone(Bait b, Map map, bool eaten)
        {
            if (b.t != null && b.t.Spawned)
            {
                if (eaten) Messages.Message("The bait is gone, line and all. The hunters are free again.", new LookTargets(b.t.Position, map), MessageTypeDefOf.NeutralEvent, false);
                b.t.Destroy(DestroyMode.Vanish);
            }
        }
    }
}
