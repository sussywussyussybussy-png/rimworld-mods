// THE CHOIRMASTER CONDUCTS (round 599). When the choirmaster angler (the bone choir's rare visitor) is on the layer
// and a diver is within 30 cells of it, every three hours or so it raises its bone baton and conducts: every
// chorister within 40 cells swims to gather round it, and for an hour the bone choir's hum turns into singing.
//  - Divers within 20 cells hear it: "the bone choir sang" (+6 for a day).
//  - Nothing on the layer hunts while it lasts (PitHunt.Watch asks Hushed), and whatever was already hunting within
//    25 cells of the choir stops and listens (its manhunting ends).
//  - A diver with a passion for art who hears it may be inspired (one chance in four, once a dive each).
// A chorister killed mid-song breaks it (Broken, round 1287).
// Every 250 ticks, from PitHunt; what it remembers is kept with the layer (PitMapMemory). Not tested in the game. C# 5.
using System;
using System.Collections.Generic;
using RimWorld;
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

        static int Gathers(Map map, FishPawn master, IReadOnlyList<Pawn> all)
        {
            int n = 0;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || f.Downed || !f.Spawned || f.Fish == null || f.Fish.defName != Singer || f.Faction != null) continue;
                if (!f.Position.InHorDistOf(master.Position, Gather)) continue;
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
