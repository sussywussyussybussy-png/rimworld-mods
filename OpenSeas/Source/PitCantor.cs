// THE CANTOR (Design/PitLeviathans.md, the fourteenth leviathan; the bone choir's, 14 Dec). The hum of the bone choir,
// that never stops, is something under the floor singing in its sleep: a great pale fish as long as the choir, its skin
// thin enough to see the ribs through, a throat that swells like an organ's bellows, and down its back a row of hollow
// bone spines that sound like organ pipes when it breathes. The bone organ at the head of the choir was built by people
// who heard it, to answer it.
//
//  THE OVERHAUL (16 Dec, the user: "only during night when everything is candle lit, ghosts appear on the chairs and they
//    look at the pawn ... the strongest of all cesspit leviathans ... more attacks ... ghastly and scary ... huge and
//    more akin to the feeder"). Its head is a ghastly horse-like skull with violet light in its sockets (the framework's
//    pawn, CantorHealth, the most of any); its body, longer than the choir, is drawn behind it and hit through invisible
//    parts like the Feeder's (PitCantorBody.cs: CantorBody, CantorPart); the choir's ghosts sit in the stalls watching
//    whoever played the note until it is dead or gone (PitChoirGhost).
//  IT IS SUMMONED (the user: "make it summonable by playing the bone organ"). Nothing a diver does by accident brings
//    it now. A colonist on the layer is ordered to the bone organ at the head of the choir (right-click it with the
//    colonist selected: CompPitBoneOrgan) and plays it, PlayTicks, the one note the choir hums, the note written over
//    and over in the book on the choirmaster's lectern (JobDriver_PitPlayBoneOrgan). Only at night, when the candles on
//    the stalls are lit (CantorBody.CandlesLit). 15 Dec (the user): while it is played the organ's music takes over
//    (CantorMusic) and the ghosts sit down in the stalls one by one AS it plays, turning to the player
//    (CantorBody.GhostsRising); when the note is finished (Played) the hum takes it up and stops, and ComeTicks later
//    it rises through the floor. Only while it sleeps; never
//    again once it is dead.
//  THE PAGES (PitLoreNotes, OS_PitFeature_ChoirPages): five loose pages of the choirmaster's music lie in the aisles and
//    round the dais (BoneChoirLayout), and give the summoning away a page at a time.
//  THE RUMBLING (15 Dec, the user): ComeTicks (ten seconds) of the floor shaking, dust coming off the stalls and a
//    rumble under the music (CantorBody.Rumble, CantorMusic), and then it comes up at the edge of the choir (Arrive;
//    the framework's Spawn picks an edge cell out of the divers' sight) and swims in.
//  ITS FIGHT IS A BULLET HELL (15 Dec, the user: "more like a bullet hell with the castor not attacking by itself and
//    rather only flailing about"): OwnFight, so the framework adds no blows; the Cantor strikes at nobody and only
//    thrashes about the choir (Present: Goto jobs from side to side, sometimes right past a diver, in the leviathans'
//    own wrath so the divers fight it but it hunts nobody), and the choir sings for it: PitCantorHell.cs.
//  ITS DISHES (PitLeviathanDishes.cs): choir usuzukuri steadies its eater for a day (blunt armour, against its notes);
//    choir broth puts them in tune with it (its hymn hurts them less; they sing better).
//  SLAIN: one of its back spines (OS_PitCantorPipe, a trophy that hums), and what lay under the choir in its belly
//    (silver 60-130, gold 8-20, jade 10-25).
//
// ErrorOnce 81241797 (playing the organ), 81241397 (the choir answers); 81241398 its dishes. Not tested in the game.
// C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public class Cantor : PitLeviathan
    {
        public override string Key { get { return "Cantor"; } }
        public override string Biome { get { return "Bone"; } }
        public override string Fish { get { return FishDef; } }
        public override string Name { get { return "the Cantor"; } }
        public override bool Summoned { get { return true; } }
        public override float Health { get { return CantorHealth; } }      // the strongest of the pit's leviathans
        public const float CantorHealth = 32f;
        public const string Key_ = "Cantor", OrganDef = "OS_PitFeature_BoneOrgan", PlayJob = "OS_PitPlayBoneOrgan";
        public const int PlayTicks = 2400, ComeTicks = 600;      // 15 Dec: played for longer, to music (CantorMusic); then ten seconds of rumbling (CantorBody.Rumble) before it rises at the edge
        public override string BroodCall { get { return "sings one low note, and the choir's own creatures come up out of the bone sand to it"; } }

        public const string FishDef = "Fish_Pit_Cantor", PipeDef = "OS_PitCantorPipe", ShellDef = "OS_PitFeature_HummingShells";
        static readonly Color Bone = new Color(0.95f, 0.9f, 0.78f), Hum = new Color(0.85f, 0.78f, 1f);

        // whoever has eaten its broth today: its intake cannot draw them
        public static bool InTune(Pawn v)
        {
            HediffDef h = DefDatabase<HediffDef>.GetNamedSilentFail(PitLeviathanDishes.InTuneDef);
            return h != null && v != null && v.health != null && v.health.hediffSet.HasHediff(h);
        }

        public static bool InChoir(Map map) { return Choir(map); }

        static bool Choir(Map map)
        {
            if (map == null) return false;
            int depth = CesspitLayers.DepthOf(map);
            if (depth < 1) return false;
            PitBiome b = PitBiomes.Of(depth);
            return b != null && b.key == "Bone";
        }

        // Why the organ cannot be played for it now, or null if it can.
        public static string NotNow(Map map)
        {
            if (!Choir(map)) return "it only answers in the bone choir";
            PitLeviathanRecord r = PitLeviathans.Rec(Key_);
            if (r == null) return "the hum does not take the note up";
            if (r.slain > 0) return "nothing under the floor answers now";
            if (r.state != PitLeviathanRecord.Asleep) return "the Cantor is already singing";
            if (!CantorBody.CandlesLit(map)) return "only at night, when the candles on the stalls are lit";
            return null;
        }

        // From JobDriver_PitPlayBoneOrgan: the one note played to the end. The hum takes it up, and then stops.
        public static void Played(Pawn by, Thing organ)
        {
            Map map = organ != null ? organ.Map : null;
            if (by == null || map == null || NotNow(map) != null) return;
            PitLeviathanRecord r = PitLeviathans.Rec(Key_);
            int now = Find.TickManager.TicksGame;
            r.build = 0f;
            r.state = PitLeviathanRecord.Omen;
            r.omenTick = now - OmenTicks + ComeTicks;           // summoned: no hour's grace, it has been called
            List<Thing> shells = Of(map, ShellDef);
            for (int i = 0; i < shells.Count && i < 12; i++)
                MoteMaker.ThrowText(shells[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*silent*", Bone, 3f);
            MoteMaker.ThrowText(organ.DrawPos + new Vector3(0f, 0f, 1.6f), map, "*the hum takes the note up*", Hum, 4f);
            PitThoughts.Give(by, "OS_PitThought_PlayedTheOrgan");
            CantorBody body = CantorBody.For(map);
            if (body != null)
            {
                try { body.GhostsUp(by); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] the ghosts of the choir: " + e, 81241799); }
            }
            Find.LetterStack.ReceiveLetter("The note",
                by.LabelShort + " has sat down at the bone organ and played the one note on it, the note the choir hums, the note written over and over in the book on the lectern, and held it until the keyboard of teeth was too cold to touch.\n\n"
                + "Under the floor, the hum took it up. Louder, and louder, until the bone sand shivered on the stalls. And then it stopped.\n\n"
                + "For the first time since anyone came down the choir is silent, and every humming shell on the sand with it, and the quiet rings in the divers' ears.\n\n"
                + "And while the note sounded the stalls filled, one by one, in the candlelight. In every one of them, where there was nobody, there is somebody now: a singer in a long grey robe, hooded, as thin as smoke, the candle showing through them. They sang with the organ while it played. Now none of them sings. Every one of them has turned to look at " + by.LabelShort + ", and they do not look away.\n\n"
                + "Something under the floor has woken up. The floor of the choir has begun to shake, and it is coming up to answer." + (r.scarred ? " It has been hurt before. It remembers who by." : ""),
                LetterDefOf.ThreatBig, new LookTargets(organ));
        }

        static List<Thing> Of(Map map, string def)
        {
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            return td == null ? new List<Thing>() : map.listerThings.ThingsOfDef(td);
        }

        // ITS OWN FIGHT (15 Dec): the framework keeps its health, phases and death; the blows are the hymn's (CantorHell)
        public override bool OwnFight { get { return true; } }

        public static Pawn HeadOn(Map map) { return CantorBody.Head(map); }

        public override void BuildUp(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            if (r.state == PitLeviathanRecord.Omen && Find.TickManager.TicksGame - r.omenTick >= OmenTicks) Arrive(map, r);
        }

        // the rumbling is over (CantorBody counts it down to the tick): it comes up at the edge of the choir
        public static void Arrive(Map map, PitLeviathanRecord r)
        {
            if (r == null || r.state != PitLeviathanRecord.Omen || map == null) return;
            Cantor self = null;
            foreach (PitLeviathan l in All) if (l is Cantor) self = (Cantor)l;
            if (self == null) return;
            Pawn p = self.Spawn(map, r);
            if (p == null) { r.state = PitLeviathanRecord.Asleep; r.build = 0f; return; }
            r.build = 0f; r.bareUntil = -1;
            Provoke(r);
            CantorHell h = CantorHell.For(map);
            if (h != null) h.Clear();
            FleckMaker.ThrowDustPuffThick(p.DrawPos, map, 4f, new Color(0.85f, 0.8f, 0.7f));
            Find.LetterStack.ReceiveLetter(r.scarred ? "The Cantor comes again" : "The Cantor",
                (r.scarred
                    ? "The Cantor has come up through the floor at the edge of the bone choir again: the great pale singer your divers hurt, one of the pipes down its back still broken off short.\n\n"
                    : "The rumbling stopped, and at the edge of the choir the bone sand heaved and broke, and it came up out of the floor: a head like a horse's skull the size of a boat, the hide on it gone thin and grey and torn so the bone shows, no eyes in the sockets but a cold violet light down in them. And behind it, coil after coil, the rest of it, longer than the choir: a body you can see the ribs through, hollow bone pipes leaning back down its spine with the same light in them. The hum was it, singing in its sleep. The organ was built to call it, and you have called it.\n\n")
                + "It does not strike at anyone. It thrashes about the choir, blind, and the choir sings for it: the organ plays on by itself, the ghosts in the stalls sing, its pipes shriek. Every note of the hymn is a shot across the floor. They are slow: watch them, and walk your divers through the gaps. When it is hurt the hymn grows: walls of notes sweep across the choir, and rings of bone close in.\n\n"
                + "It is all one beast: a blow anywhere on that long body goes home, and it never hits back. Only the hymn does.",
                LetterDefOf.ThreatBig, new LookTargets(p));
        }

        static MentalStateDef wrath;

        // hostile, so the divers fight it, but it hunts nobody (the leviathans' own wrath, not a manhunter)
        static void Provoke(PitLeviathanRecord r)
        {
            if (r.pawn == null) return;
            r.provoked = true;
            Wrath(r.pawn);
        }

        static void Wrath(Pawn p)
        {
            if (wrath == null) wrath = DefDatabase<MentalStateDef>.GetNamedSilentFail("OS_LeviathanWrath");
            if (wrath == null || p.mindState == null || p.mindState.mentalStateHandler == null || p.MentalStateDef == wrath) return;
            if (p.InMentalState) p.mindState.mentalStateHandler.Reset();
            p.mindState.mentalStateHandler.TryStartMentalState(wrath, null, true, true, false, null, true, false, false);
        }

        static Job flail;

        // IT THRASHES: never at anyone; from one side of the choir to the other, sometimes right past a diver
        public override void Present(Map map, PitLeviathanRecord r, PitLeviathanMap m)
        {
            Pawn p = r.pawn;
            int now = Find.TickManager.TicksGame;
            r.lastHp = Hp(p);
            if (r.state == PitLeviathanRecord.Fleeing || r.state == PitLeviathanRecord.Leaving)
            {
                if (p.Position.InHorDistOf(r.moveA.ToIntVec3(), 3f) || now > r.moveEnd)
                {
                    p.Destroy();
                    r.pawn = null; r.lastLeft = now;
                    r.state = PitLeviathanRecord.Asleep; r.build = 0f;
                    CantorBody gb = CantorBody.For(map);
                    if (gb != null) gb.GhostsGone();
                    Messages.Message("The Cantor has sunk back under the bone sand, and after a while, very low, the choir begins to hum again. For now.", MessageTypeDefOf.PositiveEvent, false);
                }
                return;
            }
            if (r.state != PitLeviathanRecord.Here) return;
            Wrath(p);
            if (p.Downed || p.jobs == null) return;
            if (p.mindState != null) p.mindState.enemyTarget = null;
            bool moving = p.CurJob != null && p.CurJob == flail && p.pather != null && p.pather.Moving;
            if (moving) return;
            IntVec3 to;
            if (!FlailTo(map, p, out to)) return;
            Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
            j.locomotionUrgency = r.phase >= 3 ? LocomotionUrgency.Sprint : LocomotionUrgency.Jog;
            j.expiryInterval = 900;
            j.checkOverrideOnExpire = false;
            p.jobs.StartJob(j, JobCondition.InterruptForced);
            flail = j;
        }

        static bool FlailTo(Map map, Pawn p, out IntVec3 to)
        {
            IntVec3 centre = p.Position;
            ThingDef od = DefDatabase<ThingDef>.GetNamedSilentFail(OrganDef);
            List<Thing> os = od == null ? null : map.listerThings.ThingsOfDef(od);
            if (os != null && os.Count > 0) centre = os[0].Position;
            List<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (ours.Count > 0 && Rand.Chance(0.35f))
            {
                Pawn t = ours.RandomElement();
                centre = t.Position + IntVec3.FromVector3(Vector3Utility.FromAngleFlat(Rand.Range(0f, 360f)) * Rand.Range(5f, 8f));
            }
            IntVec3 from = p.Position;
            return CellFinder.TryFindRandomCellNear(centre, map, 16, delegate(IntVec3 c)
            {
                return c.InBounds(map) && c.Standable(map) && !c.InHorDistOf(from, 7f) && map.reachability.CanReach(from, c, PathEndMode.OnCell, TraverseParms.For(p));
            }, out to);
        }

        // the hymn hurts whoever has eaten its broth less: they are in tune with it (CantorHell)
        public override void EveryTick(Map map, PitLeviathanRecord r, PitLeviathanMap m) { }

        public override void Slain(Map map, PitLeviathanRecord r, Corpse body)
        {
            IntVec3 at = body != null && body.Spawned ? body.Position : IntVec3.Invalid;
            Thing pipe = null;
            ThingDef td = DefDatabase<ThingDef>.GetNamedSilentFail(PipeDef);
            if (td != null && at.IsValid)
            {
                Thing made = ThingMaker.MakeThing(td);
                pipe = td.Minifiable ? (Thing)MinifyUtility.MakeMinified(made) : made;
                if (pipe == null || !GenPlace.TryPlaceThing(pipe, at, map, ThingPlaceMode.Near)) pipe = null;
            }
            if (at.IsValid)
            {
                Drop(map, at, "Silver", Rand.RangeInclusive(60, 130));
                Drop(map, at, "Gold", Rand.RangeInclusive(8, 20));
                Drop(map, at, "Jade", Rand.RangeInclusive(10, 25));
            }
            List<Thing> shells = Of(map, ShellDef);
            for (int i = 0; i < shells.Count && i < 12; i++) MoteMaker.ThrowText(shells[i].DrawPos + new Vector3(0f, 0f, 0.8f), map, "*one last note*", Hum, 3f);
            CantorBody gb = CantorBody.For(map);
            if (gb != null) gb.GhostsGone();
            Find.LetterStack.ReceiveLetter("The Cantor is dead",
                "It has sung its last note. The long body went down into the bone sand like a rope into water, coil after coil, until only the great skull of a head was left lying in the aisle with its throat gone slack, and the light in its sockets went out. Every humming shell on the sand gave one last note with it and was silent, and in the stalls the ghosts turned away from the one they had watched all through the fight, and were not there. The choir does not hum any more.\n\n"
                + "In its belly, gathered up from under the choir over a long time, was what lies under it: silver, gold, green jade."
                + (pipe != null ? " One of the bone pipes down its back has come away whole, as long as a man and hollow, and when the water moves through it it still sounds, very low." : "")
                + "\n\nIts flesh is white and dense, like the throat of a great cod, and its bones would make a broth.",
                LetterDefOf.PositiveEvent, pipe != null ? new LookTargets(pipe) : (body != null ? new LookTargets(body) : LookTargets.Invalid));
        }

        static void Drop(Map map, IntVec3 at, string def, int n)
        {
            ThingDef d = DefDatabase<ThingDef>.GetNamedSilentFail(def);
            while (d != null && n > 0)
            {
                Thing t = ThingMaker.MakeThing(d);
                t.stackCount = Mathf.Min(n, d.stackLimit);
                n -= t.stackCount;
                GenPlace.TryPlaceThing(t, at, map, ThingPlaceMode.Near);
            }
        }
    }

    // the bone organ at the head of the choir: right-click it with a colonist to play the note that calls the Cantor
    public class CompProperties_PitBoneOrgan : CompProperties { public CompProperties_PitBoneOrgan() { compClass = typeof(CompPitBoneOrgan); } }

    public class CompPitBoneOrgan : ThingComp
    {
        public override IEnumerable<FloatMenuOption> CompFloatMenuOptions(Pawn selPawn)
        {
            foreach (FloatMenuOption o in base.CompFloatMenuOptions(selPawn)) yield return o;
            if (selPawn == null || !selPawn.IsColonistPlayerControlled || parent.Map == null) yield break;
            FloatMenuOption opt = null;
            try
            {
                string why = Cantor.NotNow(parent.Map);
                JobDef jd = DefDatabase<JobDef>.GetNamedSilentFail(Cantor.PlayJob);
                if (jd == null) yield break;
                if (why != null) opt = new FloatMenuOption("Play the bone organ (" + why + ")", null);
                else if (selPawn.Downed || !selPawn.CanReach(parent, PathEndMode.Touch, Danger.Deadly)) opt = new FloatMenuOption("Play the bone organ (cannot reach it)", null);
                else
                {
                    Pawn who = selPawn; Thing organ = parent;
                    opt = new FloatMenuOption("Play the bone organ: the one note (calls up the Cantor)", delegate
                    {
                        who.jobs.TryTakeOrderedJob(JobMaker.MakeJob(jd, organ), JobTag.Misc);
                    }, MenuOptionPriority.Default, null, organ);
                }
            }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the bone organ's menu: " + e, 81241797); }
            if (opt != null) yield return opt;
        }
    }

    // playing the one note on the bone organ (16 Dec)
    public class JobDriver_PitPlayBoneOrgan : JobDriver
    {
        public override bool TryMakePreToilReservations(bool errorOnFailed)
        {
            return pawn.Reserve(job.targetA, job, 1, -1, null, errorOnFailed);
        }

        protected override IEnumerable<Toil> MakeNewToils()
        {
            this.FailOnDespawnedOrNull(TargetIndex.A);
            yield return Toils_Goto.GotoThing(TargetIndex.A, PathEndMode.Touch);
            Toil play = ToilMaker.MakeToil("PlayBoneOrgan");
            play.defaultCompleteMode = ToilCompleteMode.Delay;
            play.defaultDuration = Cantor.PlayTicks;
            // the ghosts and the motes while it plays are CantorBody.WatchOrgan's: a toil's tick did not run here (15 Dec)
            play.tickAction = delegate
            {
                pawn.rotationTracker.FaceTarget(job.targetA);
            };
            play.tickIntervalAction = delegate(int delta) { pawn.rotationTracker.FaceTarget(job.targetA); };
            play.handlingFacing = true;
            play.WithProgressBarToilDelay(TargetIndex.A);
            yield return play;
            Toil done = ToilMaker.MakeToil("BoneOrganPlayed");
            done.defaultCompleteMode = ToilCompleteMode.Instant;
            done.initAction = delegate
            {
                try { Cantor.Played(pawn, job.targetA.Thing); }
                catch (Exception e) { Log.ErrorOnce("[Open Seas] playing the bone organ: " + e, 81241797); }
            };
            yield return done;
        }
    }
}
