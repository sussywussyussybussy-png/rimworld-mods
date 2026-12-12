// THE BAIT LINE (round 1194). A bait line (OS_PitBaitLine: a hook and a lump of raw meat on a weighted line, two made
// at a butcher's table) carried in a colonist's pack gives them a button on a cesspit layer, "Throw a bait line": they
// throw it ten cells or so, as far from the hole as they can, and it lies there (OS_PitBait) for up to two hours.
// Every hunter of the layer within Pull cells of it (PitCreatures.Sight > 0), even one already hunting, leaves off
// and goes to it; while it is there no hunter within Pull of it turns on anyone (PitHunt). Once a hunter has been at
// it Eat ticks, the bait is gone, and the hunters with it are free again. Time for the party to gather at the hole.
// Kept per map, not saved (bait lying from before a load is cleared). ErrorOnce 81224437 and 81224438.
// SOMETHING ON THE LINE (round 1635). It is a hook and a line, after all. When nothing that hunts is within Pull of a
// bait that has lain Quiet ticks, and whoever threw it is still on the layer and on their feet, the small wild things
// that do not hunt and could be caught alive (body up to PitCatch.SmallMax, a live twin) come in to the meat, one look
// in three each. One that has been at it Nibble ticks, with no hunter there, takes the hook ("*hooked*"), and the
// thrower hauls it in on the line, alive, into their pack (PitCatch.Bag): a message and OS_PitThought_BaitLineCatch
// (+3, a day). A hunter that comes still takes the bait first. The lists now belong to one game: loading another
// forgets them (a reload used to keep bait from the game before). ErrorOnce 81237950.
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
        public const int Quiet = 1250, Nibble = 500;          // round 1635: left alone half an hour, the small things come
        public const float NibbleChance = 1f / 3f;

        class Bait { public Thing t; public int until; public int eatingFrom = -1; public Pawn by; public int laid; public int nibbleFrom = -1; }
        static readonly Dictionary<int, List<Bait>> byMap = new Dictionary<int, List<Bait>>();
        static Game game;                                       // round 1635: the game the lists belong to

        static void Fresh()
        {
            if (Current.Game != game) { game = Current.Game; byMap.Clear(); }
        }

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
                defaultDesc = "Throw the bait line out, away from the hole. The hunters nearby go after the meat instead, and leave the divers alone until it is eaten. If nothing that hunts comes for it, something small may take the hook, and " + p.LabelShort + " hauls it in alive.",
                icon = ContentFinder<Texture2D>.Get("OpenSeas/Cesspit/PitBaitLine", false) ?? BaseContent.BadTex,
                action = delegate
                {
                    try { Cast(p); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] throwing a bait line: " + e, 81237045); }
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
            Fresh();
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
            here.Add(new Bait { t = bait, until = Find.TickManager.TicksGame + Lasts, by = p, laid = Find.TickManager.TicksGame });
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
            Fresh();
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
                if (!at)
                {
                    bool hooked = false;
                    try { hooked = Fishing(map, b, now); }
                    catch (Exception e) { Log.ErrorOnce("[Open Seas] something on the bait line: " + e, 81237950); }
                    if (hooked) { Gone(b, map, false); here.RemoveAt(i); continue; }
                }
            }
        }

        // round 1635: the small things that cannot hunt, and could be brought up alive
        static bool Small(FishPawn f)
        {
            return f != null && f.Spawned && !f.Dead && !f.Downed && f.Faction == null && f.Fish != null && !f.InMentalState
                && PitCatch.Small(f) && !PitCatch.Lassoed(f) && !PitAmbush.Hidden(f) && LiveFish.HasLive(f.Fish)
                && PitCreatures.Sight(f.Fish.defName, true) <= 0f && PitCreatures.Sight(f.Fish.defName, false) <= 0f;
        }

        // round 1635: no hunter about, and the thrower still holding the other end: something small comes to the meat,
        // nibbles, and takes the hook. True if it has (the bait is spent).
        static bool Fishing(Map map, Bait b, int now)
        {
            Pawn by = b.by;
            if (now - b.laid < Quiet || by == null || by.Dead || by.Downed || !by.Spawned || by.Map != map) { b.nibbleFrom = -1; return false; }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn at = null;
            var near = new List<FishPawn>();
            for (int j = 0; j < all.Count; j++)
            {
                FishPawn f = all[j] as FishPawn;
                if (f == null || !f.Position.InHorDistOf(b.t.Position, Pull)) continue;
                if (Hunter(f)) { b.nibbleFrom = -1; return false; }        // something that hunts is about: it is the hunters' bait
                if (!Small(f)) continue;
                if (f.Position.InHorDistOf(b.t.Position, 1.9f)) { if (at == null) at = f; }
                else near.Add(f);
            }
            if (at == null)
            {
                b.nibbleFrom = -1;
                for (int j = 0; j < near.Count; j++)
                {
                    FishPawn f = near[j];
                    if (f.CurJob != null && f.CurJob.def == JobDefOf.Goto && f.CurJob.targetA.Cell == b.t.Position) continue;
                    if (!Rand.Chance(NibbleChance) || !f.CanReach(b.t.Position, PathEndMode.Touch, Danger.Deadly)) continue;
                    f.jobs.StartJob(JobMaker.MakeJob(JobDefOf.Goto, b.t.Position), JobCondition.InterruptForced);
                }
                return false;
            }
            if (b.nibbleFrom < 0) { b.nibbleFrom = now; MoteMaker.ThrowText(b.t.DrawPos, map, "*nibble*", 2.5f); return false; }
            if (now - b.nibbleFrom < Nibble) { if (Rand.Chance(0.5f)) MoteMaker.ThrowText(b.t.DrawPos, map, "*twitch*", 2f); return false; }
            string what = at.LabelShort;
            Vector3 there = at.DrawPos;
            if (!PitCatch.Bag(at, by)) return false;
            MoteMaker.ThrowText(there, map, "*hooked*", new Color(0.75f, 0.95f, 1f), 3f);
            MoteMaker.ThrowText(by.DrawPos, map, "Landed: " + what, new Color(0.75f, 0.95f, 1f), 3f);
            SoundDef plop = DefDatabase<SoundDef>.GetNamedSilentFail("OS_Pit_BaitPlop");
            if (plop != null) try { plop.PlayOneShot(new TargetInfo(b.t.Position, map)); } catch { }
            Messages.Message("Nothing that hunts came for " + by.LabelShort + "'s bait line, but a little " + what + " did, and took the hook. "
                + by.LabelShort + " has hauled it in hand over hand, still alive.", new LookTargets(by), MessageTypeDefOf.PositiveEvent, false);
            PitThoughts.Give(by, "OS_PitThought_BaitLineCatch");
            return true;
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
