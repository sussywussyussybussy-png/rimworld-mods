// THE CHOIRMASTER CONDUCTS (round 599). When the choirmaster angler (the bone choir's rare visitor) is on the layer
// and a diver is within 30 cells of it, every three hours or so it raises its bone baton and conducts: every
// chorister within 40 cells swims to gather round it, and for an hour the bone choir's hum turns into singing.
//  - Divers within 20 cells hear it: "the bone choir sang" (+6 for a day).
//  - Nothing on the layer hunts while it lasts (PitHunt.Watch asks Hushed), and whatever was already hunting within
//    25 cells of the choir stops and listens (its manhunting ends).
//  - A diver with a passion for art who hears it may be inspired (one chance in four, once a dive each).
// A chorister killed mid-song breaks it (Broken, round 1287).
// THE CHORISTER THAT HAS LOST ITS NOTE (round 1555). On most dives to the bone choir (LostChance) one chorister has lost
// the note: it drifts off from the others and stands with its mouth open and nothing coming out (it does not hum, and
// it does not go to the choirmaster). The first diver within LostSee of it gets a message saying so. While any awake
// diver stays within HumReach of it, it keeps still and they hum the note to it; after an hour of that (HumNeeded) it
// takes the note back: it swims home to the choir, the divers beside it get "gave a chorister its note" (+6, 3 days),
// the note it sings back shakes two singing bones (OS_PitSingingBone) loose from the bone sand at their feet, and for
// the rest of the dive the choir's hum is soothing to everyone who hears it (PitChorus.HumTick). ErrorOnce 81237550.
// Every 250 ticks, from PitHunt; what it remembers is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;
using Verse.AI;

namespace OpenSeas
{
    public static class PitChoir
    {
        public const string Key = "Bone", Master = "Fish_Pit_ChoirmasterAngler", Singer = "Fish_Pit_Chorister";
        public const int Length = 2500, Every = 7500;
        public const float Notice = 30f, Gather = 40f, Hear = 20f, Calm = 25f, InspireChance = 0.25f;

        public static bool Hushed(Map map)
        {
            PitMapMemory mem = PitMapMemory.Of(map);
            return mem != null && mem.concertUntil > Find.TickManager.TicksGame;
        }

        public static void Tick(Map map)
        {
            CesspitDive d = CesspitDive.Get;
            if (d == null || d.layer != map || d.biome != Key) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            if (mem == null) return;
            try { LostNote(map, mem); }
            catch (Exception e) { Log.ErrorOnce("[Open Seas] the chorister that lost its note: " + e, 81237550); }
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            FishPawn master = null;
            for (int i = 0; i < all.Count && master == null; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Fish.defName == Master && f.Faction == null) master = f;
            }
            if (master == null) { mem.concertUntil = -1; return; }
            int now = Find.TickManager.TicksGame;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            if (mem.concertUntil <= now)
            {
                if (now < mem.nextConcert) return;
                Pawn near = null;
                for (int j = 0; j < ours.Count && near == null; j++) if (ours[j].Position.InHorDistOf(master.Position, Notice)) near = ours[j];
                if (near == null) return;
                mem.concertUntil = now + Length;
                mem.nextConcert = now + Every;
                int came = Gathers(map, master, all);
                Messages.Message("The choirmaster angler has raised its bone baton" + (came > 0 ? ", and " + came + " chorister" + (came == 1 ? " is" : "s are") + " gathering to it" : "") + ". The bone choir is going to sing.",
                    new LookTargets(master), MessageTypeDefOf.PositiveEvent, false);
            }
            // the concert
            for (int j = 0; j < ours.Count; j++)
            {
                Pawn p = ours[j];
                if (!p.Position.InHorDistOf(master.Position, Hear)) continue;
                PitThoughts.Give(p, "OS_PitThought_ChoirSang");
                if (mem.inspired.Contains(p.thingIDNumber)) continue;
                mem.inspired.Add(p.thingIDNumber);
                SkillRecord art = p.skills == null ? null : p.skills.GetSkill(SkillDefOf.Artistic);
                if (art == null || art.passion == Passion.None || !Rand.Chance(InspireChance) || p.mindState == null || p.mindState.inspirationHandler == null) continue;
                InspirationDef insp = p.mindState.inspirationHandler.GetRandomAvailableInspirationDef();
                if (insp != null) p.mindState.inspirationHandler.TryStartInspiration(insp, p.LabelShort + " has heard the bone choir sing, conducted by the choirmaster angler, and cannot get it out of their head.");
            }
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Faction != null || !f.InMentalState || !f.Position.InHorDistOf(master.Position, Calm)) continue;
                if (f.MentalStateDef == MentalStateDefOf.Manhunter || f.MentalStateDef == MentalStateDefOf.ManhunterPermanent) f.mindState.mentalStateHandler.CurState.RecoverFromState();
            }
        }

        // THE CONCERT BROKEN (round 1287): a chorister killed while the choir sings (from FishPawn.Kill) ends the concert
        // at once. The other choristers scatter from the choirmaster, and everything on the layer that hunts by sight
        // turns on the divers together: the hush was all that held it. ErrorOnce 81224503.
        public static void Broken(FishPawn dead)
        {
            if (dead == null || !dead.Spawned || dead.Fish == null || dead.Fish.defName != Singer || dead.Faction != null) return;
            Map map = dead.Map;
            if (!Hushed(map)) return;
            PitMapMemory mem = PitMapMemory.Of(map);
            int now = Find.TickManager.TicksGame;
            mem.concertUntil = now;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            bool night = PitBiomes.NightNow();
            int fled = 0, hunt = 0;
            FishPawn first = null;
            var them = new List<FishPawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && f != dead && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Faction == null) them.Add(f);
            }
            for (int i = 0; i < them.Count; i++)
            {
                FishPawn f = them[i];
                string n = f.Fish.defName;
                if (n == Singer)
                {
                    IntVec3 to;
                    IntVec3 c = dead.Position;
                    if (!RCellFinder.TryFindDirectFleeDestination(c, 18f, f, out to)) continue;
                    Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                    j.locomotionUrgency = LocomotionUrgency.Sprint;
                    f.jobs.StartJob(j, JobCondition.InterruptForced);
                    fled++;
                    continue;
                }
                if (n == Master || f.InMentalState || PitCreatures.Sight(n, night) <= 0f) continue;
                if (f.mindState.mentalStateHandler.TryStartMentalState(MentalStateDefOf.ManhunterPermanent, null, true, true, transitionSilently: true))
                { hunt++; if (first == null) first = f; }
            }
            Messages.Message("A chorister has been killed in the middle of the song, and the bone choir has broken off"
                + (fled > 0 ? ": the rest of it has scattered" : "") + "."
                + (hunt > 0 ? " In the silence, everything on the layer that hunts has turned on the divers at once (" + hunt + ")." : ""),
                new LookTargets(first != null ? (Thing)first : dead), MessageTypeDefOf.ThreatBig, false);
        }

        // ---------------------------------------------------------------- the chorister that has lost its note (round 1555)
        public const float LostChance = 0.6f, LostSee = 8f, HumReach = 3f, LostWander = 12f;
        public const int HumNeeded = 2500, Bones = 2;

        // the chorister on this layer that has lost its note and not yet been given it back
        public static bool StillLost(Pawn f)
        {
            if (f == null || !f.Spawned) return false;
            PitMapMemory mem = PitMapMemory.Of(f.Map);
            return mem != null && !mem.lostNoteFound && mem.lostNote == f.thingIDNumber;
        }

        static void LostNote(Map map, PitMapMemory mem)
        {
            if (mem.lostNoteFound) return;
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            var singers = new List<FishPawn>();
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f != null && !f.Dead && !f.Downed && f.Spawned && f.Fish != null && f.Fish.defName == Singer && f.Faction == null) singers.Add(f);
            }
            if (!mem.lostNotePicked)
            {
                if (singers.Count < 3) return;      // a choir first; wait for one to come
                mem.lostNotePicked = true;
                if (!Rand.Chance(LostChance)) return;
                // the one furthest from the rest of them, and it drifts further off
                float x = 0f, z = 0f;
                for (int i = 0; i < singers.Count; i++) { x += singers[i].Position.x; z += singers[i].Position.z; }
                IntVec3 mid = new IntVec3((int)(x / singers.Count), 0, (int)(z / singers.Count));
                FishPawn far = null;
                for (int i = 0; i < singers.Count; i++)
                    if (far == null || singers[i].Position.DistanceToSquared(mid) > far.Position.DistanceToSquared(mid)) far = singers[i];
                mem.lostNote = far.thingIDNumber;
                IntVec3 to;
                if (mid.InBounds(map) && RCellFinder.TryFindDirectFleeDestination(mid, LostWander, far, out to))
                {
                    Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                    j.locomotionUrgency = LocomotionUrgency.Walk;
                    far.jobs.StartJob(j, JobCondition.InterruptForced);
                }
                return;
            }
            FishPawn lost = null;
            for (int i = 0; i < singers.Count && lost == null; i++) if (singers[i].thingIDNumber == mem.lostNote) lost = singers[i];
            if (lost == null) return;       // gone, or killed: the note stays lost
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            var humming = new List<Pawn>();
            Pawn saw = null;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake()) continue;
                if (saw == null && p.Position.InHorDistOf(lost.Position, LostSee)) saw = p;
                if (p.Position.InHorDistOf(lost.Position, HumReach)) humming.Add(p);
            }
            if (!mem.lostNoteTold)
            {
                if (saw == null) return;
                mem.lostNoteTold = true;
                MoteMaker.ThrowText(lost.DrawPos, map, "*...*", new Color(0.9f, 0.9f, 0.85f), 4f);
                Messages.Message("One of the choristers is standing apart from the rest of the bone choir with its mouth open, and no sound is coming out of it. It has lost the note. Someone who stayed beside it a while, humming, might give it back.",
                    new LookTargets(lost), MessageTypeDefOf.NeutralEvent, false);
            }
            if (humming.Count == 0) return;
            if (lost.CurJobDef != JobDefOf.Wait_MaintainPosture)
            {
                Job w = JobMaker.MakeJob(JobDefOf.Wait_MaintainPosture);
                w.expiryInterval = 400;
                lost.jobs.StartJob(w, JobCondition.InterruptForced);
            }
            mem.lostNoteHum += 250;
            if (Rand.Chance(0.3f)) MoteMaker.ThrowText(humming[Rand.Range(0, humming.Count)].DrawPos, map, "mmmm", new Color(0.9f, 0.9f, 0.85f), 2f);
            if (mem.lostNoteHum < HumNeeded) return;
            // it has it
            mem.lostNoteFound = true;
            MoteMaker.ThrowText(lost.DrawPos, map, "MMMMMM", new Color(0.95f, 0.95f, 0.85f), 5f);
            for (int i = 0; i < humming.Count; i++) PitThoughts.Give(humming[i], "OS_PitThought_GaveNote");
            ThingDef boneDef = DefDatabase<ThingDef>.GetNamedSilentFail("OS_PitSingingBone");
            bool bones = false;
            if (boneDef != null)
            {
                Thing b = ThingMaker.MakeThing(boneDef);
                b.stackCount = Bones;
                bones = GenPlace.TryPlaceThing(b, humming[0].Position, map, ThingPlaceMode.Near);
            }
            FishPawn home = null;
            for (int i = 0; i < singers.Count; i++)
                if (singers[i] != lost && (home == null || singers[i].Position.DistanceToSquared(lost.Position) < home.Position.DistanceToSquared(lost.Position))) home = singers[i];
            IntVec3 back;
            if (home != null && CellFinder.TryFindRandomReachableNearbyCell(home.Position, map, 3, TraverseParms.For(lost), c => c.Standable(map), null, out back))
            {
                Job g = JobMaker.MakeJob(JobDefOf.Goto, back);
                g.locomotionUrgency = LocomotionUrgency.Walk;
                lost.jobs.StartJob(g, JobCondition.InterruptForced);
            }
            string who = humming.Count == 1 ? humming[0].LabelShort : humming.Count == 2 ? humming[0].LabelShort + " and " + humming[1].LabelShort : "the divers beside it";
            Messages.Message("The lost chorister has taken the note back from " + who + ", low and steady, and gone home to the choir with it. The whole bone choir sounds fuller for it."
                + (bones ? " The note it sang back shook two singing bones loose from the bone sand at their feet." : ""),
                new LookTargets(lost), MessageTypeDefOf.PositiveEvent, false);
        }

        static int Gathers(Map map, FishPawn master, IReadOnlyList<Pawn> all)
        {
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Singer || f.Faction != null) continue;
                if (!f.Position.InHorDistOf(master.Position, Gather) || StillLost(f)) continue;
                IntVec3 to;
                if (!CellFinder.TryFindRandomReachableNearbyCell(master.Position, map, 4, TraverseParms.For(f), c => c.Standable(map), null, out to)) continue;
                Job j = JobMaker.MakeJob(JobDefOf.Goto, to);
                j.locomotionUrgency = LocomotionUrgency.Walk;
                f.jobs.StartJob(j, JobCondition.InterruptForced);
                n++;
            }
            return n;
        }
    }
}
