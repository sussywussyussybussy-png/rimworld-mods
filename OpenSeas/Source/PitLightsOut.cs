// THE LIGHTS GO OUT (round 1554). On the twilight shelf at night the lumenfish are the only stars, and the sixgill shark
// comes up out of the dark to eat them (its diet, PitHunt). Now the lumenfish know it: every 250 ticks at night, from
// PitHunt, any lumenfish within Fear cells of a wild sixgill flashes once and puts every light out (Dark), and keeps them
// out for an hour after the shark was last that near. A lumenfish in the dark carries no light (PitLiveLight) and cannot
// be found to be hunted (PitHunt.Feed); a sixgill already after one that has gone dark loses it, and is left hungry where
// it is. A colonist awake within Seen cells of a school going dark sees it ("lights out"): a warning, a message (at most
// once in Rest ticks on a layer) and a thought, "the lights went out" (OS_PitThought_LightsOut, -2 for a fifth of a day).
// Per session, not saved (as the creatures' lights are not). ErrorOnce 81237543. Not tested in the game.
// C# 5.
using System.Collections.Generic;
using RimWorld;
using UnityEngine;
using Verse;

namespace OpenSeas
{
    public static class PitLightsOut
    {
        public const string Sixgill = "Fish_Pit_SixgillShark", Lumenfish = "Fish_Pit_Lumenfish", Thought = "OS_PitThought_LightsOut";
        public const float Fear = 10f, Seen = 18f;
        public const int DarkTicks = 2500, Rest = 2500;
        static readonly Dictionary<int, int> darkUntil = new Dictionary<int, int>();   // lumenfish id -> the tick its lights come back
        static readonly Dictionary<int, int> warned = new Dictionary<int, int>();      // layer map id -> the tick of the last warning

        // a lumenfish with its lights out
        public static bool Dark(Pawn f)
        {
            int until;
            return f != null && darkUntil.TryGetValue(f.thingIDNumber, out until) && Find.TickManager.TicksGame < until;
        }

        public static void Tick(Map map)
        {
            if (map == null || CesspitLayers.DepthOf(map) < 1 || !PitBiomes.NightNow()) return;
            var sharks = new List<FishPawn>();
            var lights = new List<FishPawn>();
            IReadOnlyList<Pawn> all = map.mapPawns.AllPawnsSpawned;
            for (int i = 0; i < all.Count; i++)
            {
                FishPawn f = all[i] as FishPawn;
                if (f == null || f.Dead || !f.Spawned || f.Fish == null) continue;
                if (f.Fish.defName == Lumenfish) lights.Add(f);
                else if (f.Fish.defName == Sixgill && !f.Downed && f.Faction == null) sharks.Add(f);
            }
            if (sharks.Count == 0 || lights.Count == 0) return;
            int now = Find.TickManager.TicksGame;
            if (darkUntil.Count > 1000) darkUntil.Clear();
            FishPawn first = null;
            for (int i = 0; i < lights.Count; i++)
            {
                FishPawn l = lights[i];
                bool near = false;
                for (int j = 0; j < sharks.Count && !near; j++) if (sharks[j].Position.InHorDistOf(l.Position, Fear)) near = true;
                if (!near) continue;
                if (!Dark(l))
                {
                    FleckMaker.ThrowLightningGlow(l.DrawPos, map, 0.9f);       // one flash, and out
                    if (first == null) first = l;
                }
                darkUntil[l.thingIDNumber] = now + DarkTicks;
            }
            // a sixgill after a lumenfish that has gone dark loses it
            for (int j = 0; j < sharks.Count; j++)
            {
                FishPawn s = sharks[j];
                Pawn prey = s.CurJob != null && s.CurJob.def != null && s.CurJob.def.defName == "PredatorHunt" ? s.CurJob.targetA.Thing as Pawn : null;
                if (prey == null || !Dark(prey) || s.jobs == null) continue;
                s.jobs.EndCurrentJob(Verse.AI.JobCondition.InterruptForced);
            }
            if (first != null) Warn(map, first, now);
        }

        static void Warn(Map map, FishPawn school, int now)
        {
            int last;
            if (warned.TryGetValue(map.uniqueID, out last) && now - last < Rest) return;
            IReadOnlyList<Pawn> ours = map.mapPawns.FreeColonistsSpawned;
            Pawn saw = null;
            for (int i = 0; i < ours.Count; i++)
            {
                Pawn p = ours[i];
                if (p.Dead || p.Downed || !p.Awake() || !p.Position.InHorDistOf(school.Position, Seen)) continue;
                if (saw == null) saw = p;
                PitThoughts.Give(p, Thought);
            }
            if (saw == null) return;
            warned[map.uniqueID] = now;
            MoteMaker.ThrowText(school.DrawPos, map, "lights out", new Color(0.66f, 0.86f, 1f), 3.5f);
            Messages.Message("Every little light in the lumenfish near " + saw.LabelShort + " has gone out at once. They do that when something big comes up out of the dark to feed.",
                new LookTargets(school), MessageTypeDefOf.ThreatSmall, false);
        }
    }
}
